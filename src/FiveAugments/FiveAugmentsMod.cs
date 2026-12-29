using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.Player;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;
using Il2CppAction = Il2CppSystem.Action;

namespace FiveAugments
{
    /// <summary>
    /// Makes the augment selection screen offer 5 cards instead of 3.
    ///
    /// How the current game build (BAPBAP 0.1.2) builds the augment screen:
    ///   - AugmentManager..ctor sets augmentChoicesNum = 3 (offset 0x20).
    ///   - AugmentManager.GetAugmentSelection allocates AugmentData[augmentChoicesNum]
    ///     and rolls that many options. GetRandAugmentSelection wraps its result.
    ///   - UIAugments.Awake reads augmentManager.augmentChoicesNum and creates that many
    ///     UIAugmentElement instances from augmentElementPrefab inside augmentElementsContainer,
    ///     wiring each element's OnSubmitAction to call UIAugments.ClSelectAugment(index).
    ///   - UIAugments.ClSetupAugmentSelection fills elements i &lt; min(elements, selectionIds)
    ///     with selectionIds[i] and activates them.
    ///   - Clicking a card calls UIAugments.ClSelectAugment(index) -> PlayerAugments.CmdSelectAugment(index)
    ///     -> (host) validates index against augmentChoicesNum and selectionIds.Length, activates
    ///     selectionIds[index] and starts the next selection. Nothing in that path hardcodes 3.
    ///
    /// Strategy (same as the community Boss Rush QoL "5 choices" mod, adapted to the current build):
    ///   1. Force augmentChoicesNum = 5 right before every selection roll, so the host generates 5 options.
    ///   2. Make sure UIAugments.augmentElements has 5 cards: expand the array right after UIAugments.Awake
    ///      (in case it ran before the count was raised) and before ClSetupAugmentSelection.
    ///   3. Hide/disable leftover cards after ClSetupAugmentSelection so a 3-option selection still shows 3.
    ///
    /// Note: do NOT patch AugmentManager.Awake. In this build it is an empty `ret` method, and detouring
    /// it through Harmony/Il2CppInterop breaks (NullReferenceException spam). It is not needed anyway.
    /// </summary>
    internal static class FiveAugmentsMod
    {
        public const int ChoiceCount = 5;

        private static readonly HashSet<string> LoggedSources = new HashSet<string>();
        private static bool _loggedExpansion;
        private static bool _loggedSetupOnce;

        internal static void Tick()
        {
            PassiveHudToggle.Tick();
            VaultedAugmentPolish.TickTornadoPull(Time.deltaTime);
            VaultedAugmentPolish.TickKiddoReveal(Time.deltaTime);
            VaultedAugmentPolish.TickBishopBlind(Time.deltaTime);
            try
            {
                KatBalance.PrunePolymorphCats();
                KatTrainingUlt.ResetIfTrainingEnded();
            }
            catch (Exception ex) { KatBalance.WarnOnce("limpeza da Kat", ex); }
        }

        internal static void Initialize()
        {
            MelonLogger.Msg($"[FiveAugments] Initializing (target = {ChoiceCount} augment choices).");
            AugmentConfig.Load();
            AugmentRules.WarmUp();

            // Apply patch classes one by one so a single mismatch never disables the rest.
            HarmonyLib.Harmony harmony = new HarmonyLib.Harmony("gg.bapbap.fiveaugments");
            Type[] patchTypes =
            {
                typeof(GetRandAugmentSelectionPatch),
                typeof(GetRandAugmentSelectionDataPatch),
                typeof(GetAugmentSelectionPatch),
                typeof(UIAugmentsAwakePatch),
                typeof(ClSetupAugmentSelectionPatch),
                typeof(ClShowAugmentUIPatch),
                typeof(SkipAugmentSelectionPatch),
                typeof(SkipAugmentCommandPatch),
                typeof(SkipAugmentButtonPatch),
                typeof(SelectedAugmentFallbackPatch),
                typeof(GetTailoredAugmentPoolPatch),
                typeof(SanitizeGetAugmentSelectionPatch),
                typeof(SanitizeGetRandAugmentSelectionPatch),
                typeof(UIAugmentElementInitializeAugmentPatch),
                typeof(UIAugmentsUpdateLayoutPatch),
                typeof(AugmentManagerGetAugmentIdsForCharPatch),
                typeof(UIArenaSettingsAddAugmentCustomizationGridPatch),
                typeof(UITrainingPopulateAugmentsDropdownPatch),
                typeof(UITrainingOnAddCharAugmentPatch),
                typeof(UITrainingOnRemoveCharAugmentPatch),
                typeof(AugmentManagerIsAugmentVaultedTrainingPatch),
                typeof(CloneBombActivatePassivePatch),
                typeof(CloneBombSpawnHitboxPatch),
                typeof(CloneBombMuteEveAudioPatch),
                typeof(CloneBombSwapVfxPatch),
                typeof(CloneBombDetonateVfxPatch),
                typeof(AnnaTornadoPullVfxPatch),
                typeof(AnnaTornadoSoftPullPatch),
                typeof(SkinnySeismicSlashScalePatch),
                typeof(SkinnyScytheStormNoMeleePatch),
                typeof(BishopBigMouthAoePatch),
                typeof(BishopBigMouthActivatePatch),
                typeof(BishopBigMouthImpactTimePatch),
                typeof(BishopBigMouthDescPatch),
                typeof(BishopSetBigSnarePatch),
                typeof(BishopBlindOverlayPatch),
                typeof(BishopBlindResetPatch),
                typeof(CloneBombCooldownPatch),
                typeof(PassiveHudToggle),
                typeof(ZookBigJumpBalancePatch),
                typeof(ZookBigJumpIndicatorPatch),
                typeof(ZookMinesNativeAimPatch),
                typeof(ZookMinesAimExitPatch),
                typeof(ZookMinesAimCleanupPatch),
                typeof(ZookMinesFlightPatch),
                typeof(ZookMinesLandingPatch),
                typeof(ZookMinesDescriptionPatch),
                typeof(SashimiMacroBalancePatch),
                typeof(SashimiMacroIndicatorPatch),
                typeof(TeeveeReducedLaserDiagPatch),
                typeof(UltimateRecastEntityGetDescPatch),
                typeof(UltimateRecastConfigLevelDescPatch),
                typeof(UltimateRecastConfigCustomDescPatch),
                typeof(UltimateRecastConfigTotalAddedPatch),
                typeof(UltimateRecastConfigMaxLevelPatch),
                typeof(UltimateRecastConfigTierStatsPatch),
                typeof(SofiaCombustionWaitForChargesPatch),
                typeof(SofiaCombustionConsumeChargePatch),
                typeof(BalanceConfigGetDescPatch),
                typeof(KatBaseAttackSpeedPatch),
                typeof(KatPrimaryTooltipPatch),
                typeof(KatPolymorphCastPatch),
                typeof(KatPolymorphCatSpawnPatch),
                typeof(KatPolymorphCatTrackPatch),
                typeof(KatPolymorphHealPatch),
                typeof(KatHitboxDespawnPatch),
                typeof(KatTrainingUltProjectilePatch),
                typeof(KatTrainingUltImpactPatch),
                typeof(KatTrainingUltTooltipPatch),
            };

            int applied = 0;
            foreach (Type patchType in patchTypes)
            {
                try
                {
                    harmony.CreateClassProcessor(patchType).Patch();
                    applied++;
                    MelonLogger.Msg($"[FiveAugments] Patch OK: {patchType.Name}");
                }
                catch (Exception ex)
                {
                    MelonLogger.Error($"[FiveAugments] Patch FAILED: {patchType.Name}: {ex.GetType().Name}: {ex.Message}");
                }
            }

            MelonLogger.Msg($"[FiveAugments] Ready ({applied}/{patchTypes.Length} patch classes applied).");
        }

        internal static void EnsureFive(AugmentManager manager, string source)
        {
            if (manager == null)
            {
                return;
            }

            try
            {
                if (manager.augmentChoicesNum != ChoiceCount)
                {
                    int old = manager.augmentChoicesNum;
                    manager.augmentChoicesNum = ChoiceCount;
                    if (LoggedSources.Add(source))
                    {
                        MelonLogger.Msg($"[FiveAugments] augmentChoicesNum {old} -> {ChoiceCount} ({source})");
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"[FiveAugments] EnsureFive failed in {source}: {ex.GetType().Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Makes sure UIAugments.augmentElements has at least <paramref name="count"/> card objects.
        /// Normally UIAugments.Awake already creates 5 because augmentChoicesNum is 5 by then;
        /// if the UI was built before the count was raised this instantiates the missing cards
        /// and wires each new card's OnSubmitAction exactly like UIAugments.Awake does.
        /// </summary>
        internal static void EnsureCardSlots(UIAugments ui, int count, string source)
        {
            if (ui == null || count <= 0)
            {
                return;
            }

            try
            {
                Il2CppReferenceArray<UIAugmentElement> elements = ui.augmentElements;
                int current = elements != null ? elements.Length : 0;
                if (current >= count)
                {
                    return;
                }

                UIAugmentElement prefab = ui.augmentElementPrefab;
                Transform container = ui.augmentElementsContainer;
                if (prefab == null || container == null)
                {
                    MelonLogger.Warning($"[FiveAugments] Cannot expand cards ({source}): prefab or container is null.");
                    return;
                }

                var expanded = new Il2CppReferenceArray<UIAugmentElement>(count);
                for (int i = 0; i < current; i++)
                {
                    expanded[i] = elements[i];
                }

                for (int i = current; i < count; i++)
                {
                    UIAugmentElement element = UnityEngine.Object.Instantiate<UIAugmentElement>(prefab, container);
                    int index = i;
                    element.OnSubmitAction = (Il2CppAction)(global::System.Action)(() => ui.ClSelectAugment(index));
                    expanded[i] = element;
                }

                ui.augmentElements = expanded;
                if (!_loggedExpansion)
                {
                    _loggedExpansion = true;
                    MelonLogger.Msg($"[FiveAugments] Expanded augmentElements {current} -> {count} ({source})");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"[FiveAugments] EnsureCardSlots failed in {source}: {ex.GetType().Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Shows exactly the cards that have a valid option and hides/disables any extras
        /// left over from a previous selection with more options.
        /// </summary>
        internal static void SyncCardVisibility(UIAugments ui, int activeCount)
        {
            if (ui == null)
            {
                return;
            }

            try
            {
                Il2CppReferenceArray<UIAugmentElement> elements = ui.augmentElements;
                if (elements == null)
                {
                    return;
                }

                for (int i = 0; i < elements.Length; i++)
                {
                    UIAugmentElement element = elements[i];
                    if (element == null)
                    {
                        continue;
                    }

                    bool active = i < activeCount;
                    element.gameObject.SetActive(active);

                    Button button = element.Button;
                    if (button != null)
                    {
                        ((Selectable)button).interactable = active;
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"[FiveAugments] SyncCardVisibility failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static void LogSelectionOnce(UIAugments ui, AugmentManager.AugmentSelection selection)
        {
            if (_loggedSetupOnce || selection == null || selection.selectionIds == null)
            {
                return;
            }

            try
            {
                _loggedSetupOnce = true;
                Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData> ids = selection.selectionIds;
                string list = string.Empty;
                for (int i = 0; i < ids.Length; i++)
                {
                    list += (i == 0 ? string.Empty : ", ") + ids[i].id;
                }

                MelonLogger.Msg($"[FiveAugments] First selection ready: {ids.Length} option(s) [{list}] (tier {selection.tierId}).");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] LogSelectionOnce failed: {ex.Message}");
            }
        }
    }

    [HarmonyPatch(typeof(AugmentManager), "GetRandAugmentSelectionData")]
    internal static class GetRandAugmentSelectionDataPatch
    {
        [HarmonyPrefix]
        private static void Prefix(AugmentManager __instance)
        {
            FiveAugmentsMod.EnsureFive(__instance, "GetRandAugmentSelectionData");
        }
    }

    [HarmonyPatch(typeof(AugmentManager), "GetRandAugmentSelection")]
    internal static class GetRandAugmentSelectionPatch
    {
        [HarmonyPrefix]
        private static void Prefix(AugmentManager __instance)
        {
            FiveAugmentsMod.EnsureFive(__instance, "GetRandAugmentSelection");
        }
    }

    [HarmonyPatch(typeof(AugmentManager), "GetAugmentSelection")]
    internal static class GetAugmentSelectionPatch
    {
        [HarmonyPrefix]
        private static void Prefix(AugmentManager __instance)
        {
            FiveAugmentsMod.EnsureFive(__instance, "GetAugmentSelection");
        }
    }

    /// <summary>
    /// Drops weak / hidden-dev / other-character augments from the native tailored pool and
    /// caches the surviving candidates so replacements always come from options the game itself
    /// considers valid for this character. Runs after other mods' pool postfixes.
    /// </summary>
    [HarmonyPatch(typeof(AugmentManager), "GetTailoredAugmentPool")]
    internal static class GetTailoredAugmentPoolPatch
    {
        [HarmonyPostfix]
        [HarmonyAfter(AugmentRules.PoolRandomizerHarmonyId, AugmentRules.HiddenDevHarmonyId)]
        private static void Postfix(
            AugmentManager __instance,
            ref Il2CppSystem.Collections.Generic.List<int> augmentPool,
            AugmentManager.SelectionData.PoolType type,
            PlayerManager player)
        {
            AugmentRules.FilterTailoredPool(__instance, augmentPool, type, player);
        }
    }

    /// <summary>
    /// Sanitizes the raw option array produced by GetAugmentSelection (in place).
    /// </summary>
    [HarmonyPatch(typeof(AugmentManager), "GetAugmentSelection")]
    internal static class SanitizeGetAugmentSelectionPatch
    {
        [HarmonyPostfix]
        [HarmonyAfter(AugmentRules.PoolRandomizerHarmonyId, AugmentRules.HiddenDevHarmonyId)]
        private static void Postfix(
            AugmentManager __instance,
            int tierId,
            PlayerManager player,
            Il2CppStructArray<int> excludedAugments,
            ref Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData> __result)
        {
            __result = AugmentRules.SanitizeSelection(
                __instance, player, tierId, __result, excludedAugments, "GetAugmentSelection");
        }
    }

    /// <summary>
    /// Final host-side guard. Other installed mods (PoolRandomizer / HiddenDevArguments) patch
    /// GetRandAugmentSelection too; [HarmonyAfter] makes this postfix run last so invalid slots
    /// they injected are replaced before the UI receives the selection.
    /// </summary>
    [HarmonyPatch(typeof(AugmentManager), "GetRandAugmentSelection")]
    internal static class SanitizeGetRandAugmentSelectionPatch
    {
        [HarmonyPostfix]
        [HarmonyAfter(AugmentRules.PoolRandomizerHarmonyId, AugmentRules.HiddenDevHarmonyId)]
        private static void Postfix(
            AugmentManager __instance,
            int tierId,
            PlayerManager player,
            Il2CppStructArray<int> excludedIds,
            ref AugmentManager.AugmentSelection __result)
        {
            if (__result == null || __result.selectionIds == null)
            {
                return;
            }

            __result.selectionIds = AugmentRules.SanitizeSelection(
                __instance, player, tierId, __result.selectionIds, excludedIds, "GetRandAugmentSelection");
        }
    }

    /// <summary>
    /// A single card whose preview/description throws aborts the whole setup loop in
    /// UIAugments.ClSetupAugmentSelection, leaving the remaining cards inactive (the
    /// "only 2 cards, rest appear later" bug). Swallowing the per-card exception here lets
    /// the loop finish and activate every card.
    /// </summary>
    [HarmonyPatch(typeof(UIAugmentElement), "InitializeAugment")]
    internal static class UIAugmentElementInitializeAugmentPatch
    {
        [HarmonyPostfix]
        private static void Postfix(
            UIAugmentElement __instance,
            AugmentManager.AugmentSelection.AugmentData data)
        {
            if (__instance == null)
            {
                return;
            }

            AugmentBalancePatches.TrySyncCardDescription(__instance, data.id, data.levelId);
        }

        [HarmonyFinalizer]
        private static Exception Finalizer(
            UIAugmentElement __instance,
            AugmentManager.AugmentSelection.AugmentData data,
            Exception __exception)
        {
            if (__exception == null)
            {
                return null;
            }

            AugmentRules.ReportCardInitFailure(data, __instance, __exception);
            return null;
        }
    }

    [HarmonyPatch(typeof(UIAugments), "Awake")]
    internal static class UIAugmentsAwakePatch
    {
        [HarmonyPostfix]
        private static void Postfix(UIAugments __instance)
        {
            AugmentManager manager = __instance.augmentManager;
            if (manager != null)
            {
                FiveAugmentsMod.EnsureFive(manager, "UIAugments.Awake");
            }

            FiveAugmentsMod.EnsureCardSlots(__instance, FiveAugmentsMod.ChoiceCount, "UIAugments.Awake");
            LayoutFix.ScheduleAudit(__instance, FiveAugmentsMod.ChoiceCount);
            UltimateRecastFix.RunDiagnosticOnce();
            AugmentBalancePatches.ApplyBalanceIfNeeded();
            KatBalance.ApplyCardTuning();
            CatalogDump.TryDump(manager);
            AugmentRules.LogRepeatablesNow();
            IconAuditModule.TryAuditOnce();
            IconOverrideModule.ApplyIfNeeded();
        }
    }

    [HarmonyPatch(typeof(UIAugments), "ClSetupAugmentSelection")]
    internal static class ClSetupAugmentSelectionPatch
    {
        [HarmonyPrefix]
        private static void Prefix(UIAugments __instance, AugmentManager.AugmentSelection augmentSel)
        {
            if (augmentSel == null || augmentSel.selectionIds == null)
            {
                return;
            }

            FiveAugmentsMod.EnsureFive(__instance.augmentManager, "ClSetupAugmentSelection");
            FiveAugmentsMod.EnsureCardSlots(__instance, Math.Max(augmentSel.selectionIds.Length, FiveAugmentsMod.ChoiceCount), "ClSetupAugmentSelection");
        }

        [HarmonyPostfix]
        private static void Postfix(UIAugments __instance, AugmentManager.AugmentSelection augmentSel)
        {
            if (augmentSel == null || augmentSel.selectionIds == null)
            {
                return;
            }

            // Native ClSetupAugmentSelection early-returns while its select coroutine is running
            // (click fade-out / reroll). In that window nothing was re-initialized, so touching
            // visibility or layout here would fight the running animation and make cards pop
            // back (the "4 then 3" glitch during the fade-out). Only sync after a real setup.
            try
            {
                if (__instance.selectCoroutine != null)
                {
                    return;
                }
            }
            catch
            {
            }

            int count = augmentSel.selectionIds.Length;
            LayoutFix.LastActiveCount = count;
            FiveAugmentsMod.SyncCardVisibility(__instance, count);
            FiveAugmentsMod.LogSelectionOnce(__instance, augmentSel);
            LayoutFix.OnSelectionShown(__instance, count);
        }
    }

    /// <summary>
    /// Native ClShowAugmentUI (phase 2 of the selection sequence) calls SetActive(true) on EVERY
    /// element in augmentElements, including the extra slots beyond the current selection count
    /// (which still hold the previous selection's stale card). It then fades in the panel and
    /// starts AugmentShowSequence. Re-apply our visibility sync + layout right after it so only
    /// the valid cards for this selection are ever visible and the row stays centered.
    /// </summary>
    [HarmonyPatch(typeof(UIAugments), "ClShowAugmentUI")]
    internal static class ClShowAugmentUIPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UIAugments __instance)
        {
            if (__instance == null)
            {
                return;
            }

            int count = LayoutFix.LastActiveCount;
            if (count <= 0)
            {
                return;
            }

            try
            {
                int total = __instance.augmentElements != null ? __instance.augmentElements.Length : 0;
                int active = Math.Min(count, total);
                FiveAugmentsMod.SyncCardVisibility(__instance, active);
                LayoutFix.OnSelectionShown(__instance, active);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] ClShowAugmentUI postfix failed: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Safety net: if an extra card ever ends up with no OnSubmitAction (e.g. an element created
    /// outside our expansion path), resolve its UIAugments parent and forward the click by index.
    /// </summary>
    [HarmonyPatch(typeof(UIAugmentElement), "SelectedAugment")]
    internal static class SelectedAugmentFallbackPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(UIAugmentElement __instance)
        {
            if (__instance == null)
            {
                return true;
            }

            try
            {
                if (__instance.OnSubmitAction != null)
                {
                    return true;
                }

                UIAugments ui = __instance.GetComponentInParent<UIAugments>(true);
                if (ui == null)
                {
                    return true;
                }

                Il2CppReferenceArray<UIAugmentElement> elements = ui.augmentElements;
                if (elements == null)
                {
                    return true;
                }

                long target = __instance.Pointer.ToInt64();
                for (int i = 0; i < elements.Length; i++)
                {
                    UIAugmentElement element = elements[i];
                    if (element != null && element.Pointer.ToInt64() == target)
                    {
                        ui.ClSelectAugment(i);
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] SelectedAugment fallback failed: {ex.GetType().Name}: {ex.Message}");
                return true;
            }
        }
    }
}
