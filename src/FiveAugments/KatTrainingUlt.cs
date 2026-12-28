using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Game;
using Il2CppBAPBAP.Player;
using Il2CppBAPBAP.UI;
using Il2CppMirror;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    internal static class KatTrainingUlt
    {
        private const string Label = "Gato de Resgate";
        private const string Tooltip = "Gato de Resgate (Training): o projétil causa 50% do dano e gera um gato de cura no primeiro inimigo atingido. Com Hissing Cats, o gato é agressivo.";
        private static readonly HashSet<int> Projectiles = new HashSet<int>();
        private static CustomTMP_Dropdown _dropdown;
        private static int _optionIndex = -1;
        private static EntityManager _owner;
        private static GameModeTraining _mode;

        internal static void AppendOption(UITraining ui, CustomTMP_Dropdown dropdown)
        {
            if (ui == null || dropdown == null || ui.charAugmentsDropdown == null ||
                dropdown.Pointer != ui.charAugmentsDropdown.Pointer)
                return;

            _dropdown = null;
            _optionIndex = -1;
            var player = PlayerManager.LocalInstance;
            if (player == null || player.charId != KatBalance.KatId || !IsCurrentTraining(ui.trainingGamemode))
                return;

            var currentOptions = dropdown.options;
            for (int i = 0; i < currentOptions.Count; i++)
            {
                if (currentOptions[i].text != Label)
                    continue;

                _optionIndex = i;
                _dropdown = dropdown;
                return;
            }

            int index = currentOptions.Count;
            var options = new Il2CppSystem.Collections.Generic.List<string>();
            options.Add(Label);
            dropdown.AddOptions(options);
            _optionIndex = index;
            _dropdown = dropdown;
            MelonLogger.Msg("[FiveAugments.Kat] Gato de Resgate disponível só no Training.");
        }

        internal static bool TryToggle(UITraining ui, bool enable)
        {
            if (_dropdown == null || _optionIndex < 0 || ui == null || ui.charAugmentsDropdown == null ||
                ui.charAugmentsDropdown.Pointer != _dropdown.Pointer || _dropdown.value != _optionIndex)
                return false;

            try
            {
                var player = PlayerManager.LocalInstance;
                if (player == null || player.charId != KatBalance.KatId || player.primaryCharManager == null ||
                    !IsCurrentTraining(ui.trainingGamemode))
                    return true;

                if (enable == IsEnabledFor(player.primaryCharManager))
                    return true;

                Projectiles.Clear();
                _owner = enable ? player.primaryCharManager : null;
                _mode = enable ? ui.trainingGamemode : null;
                MelonLogger.Msg($"[FiveAugments.Kat] Gato de Resgate {(enable ? "ativado" : "removido")} no Training.");
            }
            catch (Exception ex) { KatBalance.WarnOnce("seleção do Gato de Resgate", ex); }
            return true;
        }

        private static bool IsCurrentTraining(GameModeTraining training)
        {
            var game = GameManager.Instance;
            var current = game != null ? game.currentGameMode : null;
            return training != null && current != null && current.Pointer == training.Pointer;
        }

        private static bool IsEnabledFor(EntityManager owner)
        {
            return _owner != null && owner != null && owner.Pointer == _owner.Pointer &&
                owner.charId == KatBalance.KatId && IsCurrentTraining(_mode);
        }

        internal static void ResetIfTrainingEnded()
        {
            if (_mode == null && _owner == null && Projectiles.Count == 0)
                return;

            var player = PlayerManager.LocalInstance;
            if (player != null && player.charId == KatBalance.KatId && IsEnabledFor(player.primaryCharManager))
                return;

            _owner = null;
            _mode = null;
            Projectiles.Clear();
        }

        internal static void TrackProjectile(GameObject spawned, EntityManager owner)
        {
            if (_owner == null || !NetworkServer.active || !IsEnabledFor(owner) || spawned == null)
                return;

            var hitbox = spawned.GetComponent<HitboxBase>();
            if (hitbox == null || hitbox.ability == null || hitbox.ability.TryCast<CatMissileAbility>() == null)
                return;

            if (Projectiles.Add(hitbox.GetInstanceID()))
                hitbox.damage = Mathf.RoundToInt(hitbox.damage * 0.5f);
        }

        internal static void SpawnCatOnFirstHit(HitboxBase hitbox, EntityManager target)
        {
            if (Projectiles.Count == 0 || target == null || !NetworkServer.active || hitbox.ability == null)
                return;

            var owner = hitbox.ability.entityManager;
            if (!IsEnabledFor(owner) || owner.GetTeamId() == target.GetTeamId() ||
                !Projectiles.Remove(hitbox.GetInstanceID()))
                return;

            var abilities = owner.charAbilities.abilities;
            foreach (var ability in abilities)
            {
                var catStomp = ability?.TryCast<CatStompAbility>();
                if (catStomp == null)
                    continue;

                catStomp.SpawnHealCat(target);
                MelonLogger.Msg("[FiveAugments.Kat] Gato de Resgate gerou um gato no primeiro acerto.");
                return;
            }
        }

        internal static void ForgetProjectile(HitboxBase hitbox) => Projectiles.Remove(hitbox.GetInstanceID());

        internal static void UpdateTooltip(CatMissileAbility ability, ref string text)
        {
            if (IsEnabledFor(ability.entityManager))
                text = Tooltip;
        }
    }

    [HarmonyPatch(typeof(CharPassives), nameof(CharPassives.OnHitboxSpawned))]
    internal static class KatTrainingUltProjectilePatch
    {
        private static void Postfix(GameObject __0, EntityManager __1)
        {
            try { KatTrainingUlt.TrackProjectile(__0, __1); }
            catch (Exception ex) { KatBalance.WarnOnce("projétil do Gato de Resgate", ex); }
        }
    }

    [HarmonyPatch(typeof(HitboxBase), nameof(HitboxBase.OnHitSuccess))]
    internal static class KatTrainingUltImpactPatch
    {
        private static void Postfix(HitboxBase __instance, EntityManager __0)
        {
            try { KatTrainingUlt.SpawnCatOnFirstHit(__instance, __0); }
            catch (Exception ex) { KatBalance.WarnOnce("acerto do Gato de Resgate", ex); }
        }
    }

    [HarmonyPatch]
    internal static class KatTrainingUltTooltipPatch
    {
        private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            yield return AccessTools.DeclaredMethod(typeof(CatMissileAbility), nameof(CatMissileAbility.GetTooltipDescription));
            yield return AccessTools.DeclaredMethod(typeof(CatMissileAbility), nameof(CatMissileAbility.GetTooltipExpandedDescription));
        }

        private static void Postfix(CatMissileAbility __instance, ref string __result)
        {
            try { KatTrainingUlt.UpdateTooltip(__instance, ref __result); }
            catch (Exception ex) { KatBalance.WarnOnce("descrição da ult de treino", ex); }
        }
    }
}
