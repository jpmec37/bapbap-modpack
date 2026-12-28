using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppInterop.Runtime;
using Il2CppMirror;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    internal static class KatBalance
    {
        internal const int KatId = 13;
        private const float BaseAttackSpeedMultiplier = 1.15f;
        private const float PolymorphHealMultiplier = 1.15f;
        private const string PrimaryDescription = "Velocidade de ataque base +15%.";
        private const string PolymorphDescription = "Healing cats spawned by Polymorph heal 15% more.";
        private static readonly HashSet<string> LoggedErrors = new HashSet<string>();
        private static readonly Dictionary<int, HitboxBase> PolymorphCats = new Dictionary<int, HitboxBase>();
        private static readonly List<int> ExpiredCats = new List<int>();
        private static float _nextCleanup;
        private static bool _loggedAttackSpeed;
        private static bool _loggedHeal;
        private static bool _tunedHissingCats;
        private static bool _tunedTwinKittens;

        [ThreadStatic] internal static CatStompAbility PolymorphCast;
        [ThreadStatic] internal static CatStompAbility PolymorphCatSpawn;

        internal static void ApplyCardTuning()
        {
            try { TuneHissingCats(); }
            catch (Exception ex) { WarnOnce("Hissing Cats", ex); }

            try { TuneTwinKittens(); }
            catch (Exception ex) { WarnOnce("Twin Kittens", ex); }
        }

        private static void TuneHissingCats()
        {
            if (_tunedHissingCats)
                return;

            var catConfig = AugmentBalancePatches.FindLoadedConfig(58)?.TryCast<P_CharAugment_Kat_AggroCats.Config>();
            if (catConfig == null)
                return;

            catConfig.damagePercent = 0.22f;
            _tunedHissingCats = true;
            MelonLogger.Msg("[FiveAugments.Kat] Balance 58: dano do gato agressivo = 22% do HP máximo.");
        }

        private static unsafe void TuneTwinKittens()
        {
            if (_tunedTwinKittens)
                return;

            var catConfig = AugmentBalancePatches.FindLoadedConfig(60);
            if (catConfig == null || catConfig.ObjectClass == IntPtr.Zero)
                return;

            // A inicialização do wrapper do Config de recast falha no runtime portátil.
            // Use o campo da classe nativa já carregada e confira o tipo antes de gravar.
            IntPtr type = catConfig.ObjectClass;
            IntPtr declaringType = IL2CPP.il2cpp_class_get_declaring_type(type);
            if (declaringType == IntPtr.Zero || IL2CPP.il2cpp_class_get_name_(declaringType) != "P_CharAugment_Kat_RecastDmg")
                return;

            IntPtr field = IL2CPP.il2cpp_class_get_field_from_name(type, "damagePercent");
            if (field == IntPtr.Zero || IL2CPP.il2cpp_type_get_name_(IL2CPP.il2cpp_field_get_type(field)) != "System.Single")
                return;

            float multiplier = 0.80f;
            IL2CPP.il2cpp_field_set_value(catConfig.Pointer, field, &multiplier);
            _tunedTwinKittens = true;
            MelonLogger.Msg("[FiveAugments.Kat] Balance 60: multiplicador de dano = 80%.");
        }

        internal static string AppendPolymorphDescription(string text) => Append(text, PolymorphDescription);

        internal static string AppendPrimaryDescription(string text) => Append(text, PrimaryDescription);

        internal static void TuneBaseAttackSpeed(CharAbilities abilities)
        {
            if (abilities == null || !Mathf.Approximately(abilities.attackSpeed, 1f))
                return;

            // O Start nativo aplica o valor ao controlador depois de inicializá-lo.
            // O setter AttackSpeed anteciparia essa atualização durante PreAwake.
            float previous = abilities.attackSpeed;
            abilities.attackSpeed = previous * BaseAttackSpeedMultiplier;
            if (!_loggedAttackSpeed)
            {
                _loggedAttackSpeed = true;
                MelonLogger.Msg($"[FiveAugments.Kat] Attack Speed base {previous:0.###} -> {abilities.attackSpeed:0.###} (teto {abilities.maxAttackSpeed:0.###}).");
            }
        }

        private static string Append(string text, string addition)
        {
            if (string.IsNullOrWhiteSpace(text))
                return addition;

            return text.Contains(addition, StringComparison.Ordinal) ? text : text.TrimEnd() + "\n" + addition;
        }

        internal static void TrackPolymorphCat(GameObject spawned)
        {
            if (PolymorphCatSpawn == null || spawned == null)
                return;

            var hitbox = spawned.GetComponent<HitboxBase>();
            if (hitbox != null && hitbox.ability != null && hitbox.ability.Pointer == PolymorphCatSpawn.Pointer)
                PolymorphCats[hitbox.GetInstanceID()] = hitbox;
        }

        internal static void BoostPolymorphHeal(HitboxBase hitbox, ref float percent, ref int amount)
        {
            if (hitbox == null || !PolymorphCats.TryGetValue(hitbox.GetInstanceID(), out HitboxBase tracked) ||
                tracked == null || tracked.Pointer != hitbox.Pointer)
                return;

            percent *= PolymorphHealMultiplier;
            amount = Mathf.RoundToInt(amount * PolymorphHealMultiplier);
            if (!_loggedHeal)
            {
                _loggedHeal = true;
                MelonLogger.Msg("[FiveAugments.Kat] Polymorph Heal: cura do gato aumentada em 15%.");
            }
        }

        internal static void ForgetPolymorphCat(HitboxBase hitbox) => PolymorphCats.Remove(hitbox.GetInstanceID());

        internal static void PrunePolymorphCats()
        {
            if (PolymorphCats.Count == 0 || Time.unscaledTime < _nextCleanup)
                return;

            _nextCleanup = Time.unscaledTime + 5f;
            foreach (var entry in PolymorphCats)
            {
                if (entry.Value == null || entry.Value.Destroyed)
                    ExpiredCats.Add(entry.Key);
            }

            foreach (int id in ExpiredCats)
                PolymorphCats.Remove(id);
            ExpiredCats.Clear();
        }

        internal static void WarnOnce(string scope, Exception ex)
        {
            if (LoggedErrors.Add(scope))
                MelonLogger.Warning($"[FiveAugments.Kat] {scope}: {ex.GetType().Name}: {ex.Message}");
        }
    }

    [HarmonyPatch(typeof(CatThrowAbility), nameof(CatThrowAbility.PreAwake))]
    internal static class KatBaseAttackSpeedPatch
    {
        private static void Postfix(CatThrowAbility __instance)
        {
            try { KatBalance.TuneBaseAttackSpeed(__instance.charAbilities); }
            catch (Exception ex) { KatBalance.WarnOnce("Attack Speed base", ex); }
        }
    }

    [HarmonyPatch]
    internal static class KatPrimaryTooltipPatch
    {
        private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            yield return AccessTools.DeclaredMethod(typeof(CatThrowAbility), nameof(CatThrowAbility.GetTooltipDescription));
            yield return AccessTools.DeclaredMethod(typeof(CatThrowAbility), nameof(CatThrowAbility.GetTooltipExpandedDescription));
        }

        private static void Postfix(ref string __result)
        {
            try { __result = KatBalance.AppendPrimaryDescription(__result); }
            catch (Exception ex) { KatBalance.WarnOnce("descrição do M1", ex); }
        }
    }

    [HarmonyPatch(typeof(CatPolymorphAbility.CustomTargetSubroutine), "OnTick")]
    internal static class KatPolymorphCastPatch
    {
        private static void Prefix(CatPolymorphAbility.CustomTargetSubroutine __instance, bool __2, out CatStompAbility __state)
        {
            __state = KatBalance.PolymorphCast;
            try
            {
                var ability = __instance.ability;
                if (!__2 && NetworkServer.active && ability != null && ability.entityManager != null &&
                    ability.entityManager.charId == KatBalance.KatId && ability.AugmentSpawnHealCat != null &&
                    ability.charPassives != null && ability.charPassives.IsPassiveActive(ability.AugmentSpawnHealCat.id))
                    KatBalance.PolymorphCast = ability.catStompAbility;
            }
            catch (Exception ex) { KatBalance.WarnOnce("Polymorph Heal", ex); }
        }

        private static Exception Finalizer(CatStompAbility __state, Exception __exception)
        {
            KatBalance.PolymorphCast = __state;
            return __exception;
        }
    }

    [HarmonyPatch(typeof(CatStompAbility), nameof(CatStompAbility.SpawnHealCat))]
    internal static class KatPolymorphCatSpawnPatch
    {
        private static void Prefix(CatStompAbility __instance, out CatStompAbility __state)
        {
            __state = KatBalance.PolymorphCatSpawn;
            try
            {
                var source = KatBalance.PolymorphCast;
                KatBalance.PolymorphCatSpawn = source != null && source.Pointer == __instance.Pointer ? source : null;
            }
            catch (Exception ex) { KatBalance.WarnOnce("origem do gato do Polymorph", ex); }
        }

        private static Exception Finalizer(CatStompAbility __state, Exception __exception)
        {
            KatBalance.PolymorphCatSpawn = __state;
            return __exception;
        }
    }

    [HarmonyPatch(typeof(NetworkServer), nameof(NetworkServer.Spawn), typeof(GameObject), typeof(NetworkConnection))]
    internal static class KatPolymorphCatTrackPatch
    {
        private static void Postfix(GameObject __0)
        {
            if (KatBalance.PolymorphCatSpawn == null)
                return;

            try { KatBalance.TrackPolymorphCat(__0); }
            catch (Exception ex) { KatBalance.WarnOnce("registro do gato do Polymorph", ex); }
        }
    }

    [HarmonyPatch(typeof(CatStompAbility), nameof(CatStompAbility.DoCatHeal))]
    internal static class KatPolymorphHealPatch
    {
        private static void Prefix(HitboxBase __1, ref float __2, ref int __3)
        {
            try { KatBalance.BoostPolymorphHeal(__1, ref __2, ref __3); }
            catch (Exception ex) { KatBalance.WarnOnce("bônus de cura do Polymorph", ex); }
        }
    }

    [HarmonyPatch(typeof(HitboxBase), nameof(HitboxBase.OnDespawn))]
    internal static class KatHitboxDespawnPatch
    {
        private static void Prefix(HitboxBase __instance)
        {
            try
            {
                KatBalance.ForgetPolymorphCat(__instance);
                KatTrainingUlt.ForgetProjectile(__instance);
            }
            catch (Exception ex) { KatBalance.WarnOnce("limpeza do projétil", ex); }
        }
    }
}
