using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.Player;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using MelonLoader;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace FiveAugments
{
    /// <summary>
    /// Groups each character's unlocked vaulted augments ("Sonic Mod" fork) directly into
    /// that character's own toggle grid in UIArenaSettings (alongside their normal augments).
    /// Also patches AugmentManager.GetAugmentIdsForChar so any caller querying a character's
    /// augment list sees their grouped augments.
    /// </summary>
    internal static class ArenaSettingsGrouping
    {
        private static int _gridLogs;
        private static int _charIdLogs;
        private static int _trainingLogs;
        internal static int ActiveTrainingCharId = -1;
        internal static int[] LastTrainingCharAugmentIds = Array.Empty<int>();
        private static readonly HashSet<int> TrainingActiveSecrets = new HashSet<int>();
        private static IntPtr _trainingUiPointer;
        private static int _trainingSecretsCharId = -1;
        private static long _lastAddTicks;
        private static int _lastAddId = -1;

        internal static bool IsTrainingSecretActive(int charId, int augmentId)
        {
            return _trainingSecretsCharId == charId && TrainingActiveSecrets.Contains(augmentId);
        }

        internal static void SyncTrainingSecretScope(UITraining ui, int charId)
        {
            if (_trainingUiPointer == ui.Pointer && _trainingSecretsCharId == charId)
            {
                return;
            }

            _trainingUiPointer = ui.Pointer;
            _trainingSecretsCharId = charId;
            TrainingActiveSecrets.Clear();
            _lastAddId = -1;
        }

        internal static void MarkTrainingSecretAdded(int augmentId)
        {
            TrainingActiveSecrets.Add(augmentId);
        }

        internal static void MarkTrainingSecretRemoved(int charId, int augmentId)
        {
            if (_trainingSecretsCharId == charId)
            {
                TrainingActiveSecrets.Remove(augmentId);
            }
        }

        internal static bool ShouldDebounceTrainingAdd(int augmentId)
        {
            long now = DateTime.UtcNow.Ticks;
            if (_lastAddId == augmentId && (now - _lastAddTicks) < TimeSpan.FromMilliseconds(150).Ticks)
            {
                return true;
            }

            _lastAddId = augmentId;
            _lastAddTicks = now;
            return false;
        }

        internal static Il2CppStructArray<int> AppendOwnSecrets(int charId, Il2CppStructArray<int> original, string source)
        {
            if (original == null)
            {
                return null;
            }

            List<int> secrets = SecretAugmentsModule.GetAllowedSecretsForChar(charId);
            if (secrets.Count == 0)
            {
                return original;
            }

            var seen = new HashSet<int>();
            var merged = new List<int>(original.Length + secrets.Count);
            for (int i = 0; i < original.Length; i++)
            {
                int id = original[i];
                if (seen.Add(id))
                {
                    merged.Add(id);
                }
            }

            int added = 0;
            var addedIds = new List<int>();
            foreach (int secretId in secrets)
            {
                if (AugmentRules.AlwaysBlockedBrokenIds.Contains(secretId) ||
                    UltimateRecastFix.IsRuntimeBlocked(secretId))
                {
                    continue;
                }

                if (seen.Add(secretId))
                {
                    merged.Add(secretId);
                    added++;
                    addedIds.Add(secretId);
                }
            }

            if (added == 0)
            {
                return original;
            }

            var result = new Il2CppStructArray<int>(merged.Count);
            for (int i = 0; i < merged.Count; i++)
            {
                result[i] = merged[i];
            }

            if (source == "grid" && _gridLogs < 30)
            {
                _gridLogs++;
                MelonLogger.Msg(
                    $"[FiveAugments] UI grid grouped for {SecretAugmentsModule.GetCharName(charId)}({charId}): " +
                    $"{original.Length} -> {result.Length} (+{added} [{string.Join(",", addedIds)}])");
            }
            else if (source == "GetAugmentIdsForChar" && _charIdLogs < 20)
            {
                _charIdLogs++;
                MelonLogger.Msg(
                    $"[FiveAugments] GetAugmentIdsForChar({charId}): {original.Length} -> {result.Length} (+{added})");
            }
            else if (source == "training" && _trainingLogs < 30)
            {
                _trainingLogs++;
                MelonLogger.Msg(
                    $"[FiveAugments] Training dropdown grouped for {SecretAugmentsModule.GetCharName(charId)}({charId}): " +
                    $"{original.Length} -> {result.Length} (+{added} [{string.Join(",", addedIds)}])");
            }

            return result;
        }

        // ------------------------------------------------------------------------------------
        // "Customize Augments" grids
        //
        // The native section (Section_ItemCustomization clone) already lays its tiles out with a
        // GridLayoutGroup (120x80 cells, Flexible) inside a VerticalLayoutGroup chain that ends at
        // the UIArenaSettings ScrollRect (Contents uses a ContentSizeFitter with PreferredSize).
        // Left alone it uses the full section width, keeps the authored tile size and grows in
        // height while the page scrolls. The previous "compression" shrank the tiles to fit a
        // fixed 400 px section, which turned the 64-item "Generic Augments" grid into 64x43 cards
        // (scale 0.533, unreadable labels). So nothing is resized here anymore: this method only
        // logs the native state for support.
        // ------------------------------------------------------------------------------------

        private static int _customizeGridLogs;

        private static string ComponentsOf(Transform t)
        {
            try
            {
                var comps = t.gameObject.GetComponents<Component>();
                if (comps == null || comps.Length == 0)
                {
                    return "none";
                }

                var sb = new StringBuilder();
                for (int i = 0; i < comps.Length; i++)
                {
                    Component c = comps[i];
                    if (c == null)
                    {
                        continue;
                    }

                    if (sb.Length > 0) sb.Append(',');
                    sb.Append(LayoutFix.ClassName(c));
                }

                return sb.ToString();
            }
            catch (Exception ex)
            {
                return "err:" + ex.GetType().Name;
            }
        }

        private static string RectOf(Transform t)
        {
            RectTransform rt = t.TryCast<RectTransform>();
            if (rt == null)
            {
                return "(no rect)";
            }

            return $"pos={rt.anchoredPosition.x:0.#},{rt.anchoredPosition.y:0.#} size={rt.rect.width:0.#}x{rt.rect.height:0.#} sd={rt.sizeDelta.x:0.#}x{rt.sizeDelta.y:0.#} anchors={rt.anchorMin.x:0.##}..{rt.anchorMax.x:0.##}";
        }

        /// <summary>
        /// Runs right after UIArenaSettings.AddAugmentCustomizationGrid built a grid (called twice
        /// per grid by the game). The native layout is left untouched; this only logs the state
        /// once per grid.
        /// </summary>
        internal static void AfterCustomizeGridBuilt(UIArenaSettings settings, Transform parent, string title, int idCount)
        {
            if (parent == null)
            {
                return;
            }

            int childCount = parent.childCount;
            if (childCount == 0)
            {
                return;
            }

            Transform root = parent.GetChild(childCount - 1);
            if (root == null)
            {
                return;
            }

            var grid = root.GetComponent<Il2Cpp.UICustomizationGrid>();
            if (grid == null)
            {
                if (_customizeGridLogs < 4)
                {
                    _customizeGridLogs++;
                    MelonLogger.Warning($"[FiveAugments] Customize grid '{title}': last child '{root.name}' has no UICustomizationGrid (comps={ComponentsOf(root)}).");
                }

                return;
            }

            Transform content = grid.Grid;
            if (content == null)
            {
                return;
            }

            try
            {
                int count = content.childCount;
                if (_customizeGridLogs < 6)
                {
                    _customizeGridLogs++;
                    GridLayoutGroup glg = content.GetComponent<GridLayoutGroup>();
                    string glgInfo = glg != null
                        ? $"cell={glg.cellSize.x:0.#}x{glg.cellSize.y:0.#} spacing={glg.spacing.x:0.#}x{glg.spacing.y:0.#} constraint={glg.constraint}#{glg.constraintCount}"
                        : "none";
                    float tileScale = 1f;
                    if (count > 0)
                    {
                        RectTransform t0 = content.GetChild(0).TryCast<RectTransform>();
                        if (t0 != null)
                        {
                            tileScale = t0.localScale.x;
                        }
                    }

                    MelonLogger.Msg(
                        $"[FiveAugments] Customize grid '{title}': ids={idCount}, items={count}, root='{root.name}' {RectOf(root)}, " +
                        $"content='{content.name}' {RectOf(content)}, GLG[{glgInfo}], tileScale={tileScale:0.###} (native layout kept, no resize).");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] Customize grid '{title}' inspect failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Identifies which character owns a UIArenaSettings augment grid by matching its live IDs
        /// against AugmentRules.StaticCharIds (language-independent) with a fallback on the grid title.
        /// </summary>
        internal static int ResolveCharIdForGrid(string title, Il2CppStructArray<int> augmentIds)
        {
            if (augmentIds != null && augmentIds.Length > 0 && augmentIds.Length <= 30)
            {
                var present = new HashSet<int>();
                for (int i = 0; i < augmentIds.Length; i++)
                {
                    present.Add(augmentIds[i]);
                }

                int bestChar = -1;
                int bestHits = 0;
                int bestTotal = 0;

                foreach (KeyValuePair<int, int[]> kvp in AugmentRules.StaticCharIds)
                {
                    int hits = 0;
                    foreach (int id in kvp.Value)
                    {
                        if (present.Contains(id))
                        {
                            hits++;
                        }
                    }

                    // Require a clear majority of the character's live augments to match.
                    if (hits >= 2 && hits * 2 >= kvp.Value.Length && hits > bestHits)
                    {
                        bestChar = kvp.Key;
                        bestHits = hits;
                        bestTotal = kvp.Value.Length;
                    }
                }

                if (bestChar >= 0)
                {
                    return bestChar;
                }
            }

            if (!string.IsNullOrEmpty(title))
            {
                for (int charId = 0; charId < 15; charId++)
                {
                    string name = SecretAugmentsModule.GetCharName(charId);
                    if (string.Equals(title.Trim(), name, StringComparison.OrdinalIgnoreCase))
                    {
                        return charId;
                    }
                }
            }

            return -1;
        }
    }

    [HarmonyPatch(typeof(AugmentManager), "GetAugmentIdsForChar")]
    internal static class AugmentManagerGetAugmentIdsForCharPatch
    {
        [HarmonyPostfix]
        private static void Postfix(int charId, ref Il2CppStructArray<int> __result)
        {
            try
            {
                __result = ArenaSettingsGrouping.AppendOwnSecrets(charId, __result, "GetAugmentIdsForChar");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] GetAugmentIdsForChar patch failed (char={charId}): {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    [HarmonyPatch(typeof(UIArenaSettings), "AddAugmentCustomizationGrid")]
    internal static class UIArenaSettingsAddAugmentCustomizationGridPatch
    {
        [HarmonyPrefix]
        private static void Prefix(string title, ref Il2CppStructArray<int> augmentIds)
        {
            try
            {
                if (augmentIds == null || augmentIds.Length == 0)
                {
                    return;
                }

                int charId = ArenaSettingsGrouping.ResolveCharIdForGrid(title, augmentIds);
                if (charId < 0)
                {
                    return;
                }

                augmentIds = ArenaSettingsGrouping.AppendOwnSecrets(charId, augmentIds, "grid");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] AddAugmentCustomizationGrid patch failed (title={title}): {ex.GetType().Name}: {ex.Message}");
            }
        }

        [HarmonyPostfix]
        private static void Postfix(UIArenaSettings __instance, Transform parent, string title, Il2CppStructArray<int> augmentIds)
        {
            try
            {
                ArenaSettingsGrouping.AfterCustomizeGridBuilt(__instance, parent, title, augmentIds != null ? augmentIds.Length : 0);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] AddAugmentCustomizationGrid postfix failed (title={title}): {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Adds each character's unlocked vaulted augments directly to the Training Mode
    /// character augment dropdown so every new augment can be selected and tested directly.
    /// </summary>
    [HarmonyPatch(typeof(UITraining), "PopulateAugmentsDropdown")]
    internal static class UITrainingPopulateAugmentsDropdownPatch
    {
        [HarmonyPrefix]
        private static void Prefix(
            UITraining __instance,
            CustomTMP_Dropdown dropdown,
            ref Il2CppStructArray<int> augmentIds)
        {
            ArenaSettingsGrouping.ActiveTrainingCharId = -1;
            try
            {
                if (__instance == null || dropdown == null || __instance.charAugmentsDropdown == null)
                {
                    return;
                }

                if (dropdown.Pointer != __instance.charAugmentsDropdown.Pointer)
                {
                    return;
                }

                int charId = -1;
                try
                {
                    PlayerManager local = PlayerManager.LocalInstance;
                    if (local != null)
                    {
                        charId = local.charId;
                    }
                }
                catch
                {
                }

                if (charId < 0)
                {
                    charId = ArenaSettingsGrouping.ResolveCharIdForGrid(null, augmentIds);
                }

                if (charId < 0)
                {
                    return;
                }

                ArenaSettingsGrouping.ActiveTrainingCharId = charId;
                ArenaSettingsGrouping.SyncTrainingSecretScope(__instance, charId);
                augmentIds = ArenaSettingsGrouping.AppendOwnSecrets(charId, augmentIds, "training");

                if (augmentIds != null)
                {
                    var ids = new int[augmentIds.Length];
                    for (int i = 0; i < augmentIds.Length; i++)
                    {
                        ids[i] = augmentIds[i];
                    }

                    ArenaSettingsGrouping.LastTrainingCharAugmentIds = ids;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] UITraining.PopulateAugmentsDropdown prefix failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        [HarmonyPostfix]
        private static void Postfix(UITraining __instance, CustomTMP_Dropdown __0)
        {
            ArenaSettingsGrouping.ActiveTrainingCharId = -1;
            try { KatTrainingUlt.AppendOption(__instance, __0); }
            catch (Exception ex) { KatBalance.WarnOnce("lista de augments do Training", ex); }
        }
    }

    /// <summary>
    /// When clicking "Add" on a character augment in Training Mode, apply any newly added
    /// vaulted character augment directly via PlayerAugments.ActivateAugment so the game's
    /// internal training list doesn't block or ignore it.
    /// </summary>
    [HarmonyPatch(typeof(UITraining), "OnAddCharAugment")]
    internal static class UITrainingOnAddCharAugmentPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(UITraining __instance)
        {
            try
            {
                if (KatTrainingUlt.TryToggle(__instance, true))
                    return false;

                if (__instance == null || __instance.charAugmentsDropdown == null)
                {
                    return true;
                }

                PlayerManager local = PlayerManager.LocalInstance;
                if (local == null || local.playerAugments == null)
                {
                    return true;
                }

                int charId = local.charId;
                ArenaSettingsGrouping.SyncTrainingSecretScope(__instance, charId);
                int idx = __instance.charAugmentsDropdown.value;
                int[] ids = ArenaSettingsGrouping.LastTrainingCharAugmentIds;
                if (ids == null || idx < 0 || idx >= ids.Length)
                {
                    return true;
                }

                int augmentId = ids[idx];

                // Block adding 360 Scythe (113) AFTER Scythe Storm (118) in Training Mode.
                // Must run BEFORE IsSecretAllowed() because 113 is a normal (non-vaulted) augment.
                // (Adding 113 first and then 118 is allowed, and 118 deactivates 113's effect.)
                if (augmentId == 113)
                {
                    HashSet<int> currentOwned = AugmentRules.CollectOwnedIds(local);
                    if (currentOwned.Contains(118) || ArenaSettingsGrouping.IsTrainingSecretActive(charId, 118))
                    {
                        MelonLogger.Msg($"[FiveAugments] Training blocked 113 (360 Scythe) after 118 (Scythe Storm) for Skinny.");
                        return false;
                    }
                }

                if (!SecretAugmentsModule.IsSecretAllowed(charId, augmentId))
                {
                    return true;
                }

                // Debounce double-click / duplicate UI event firing within 150ms.
                if (ArenaSettingsGrouping.ShouldDebounceTrainingAdd(augmentId))
                {
                    return false;
                }

                // Prevent stacking a second copy of the same vaulted augment in Training Mode.
                HashSet<int> owned = AugmentRules.CollectOwnedIds(local);
                if (owned.Contains(augmentId) || ArenaSettingsGrouping.IsTrainingSecretActive(charId, augmentId))
                {
                    MelonLogger.Msg($"[FiveAugments] Training blocked duplicate secret augment id={augmentId} for {SecretAugmentsModule.GetCharName(charId)}({charId}).");
                    return false;
                }

                // Block mutually incompatible Teevee Clone Bomb (133) + More Lasers (136) in Training Mode.
                if ((augmentId == 133 && (owned.Contains(136) || ArenaSettingsGrouping.IsTrainingSecretActive(charId, 136))) ||
                    (augmentId == 136 && (owned.Contains(133) || ArenaSettingsGrouping.IsTrainingSecretActive(charId, 133))))
                {
                    MelonLogger.Msg($"[FiveAugments] Training blocked incompatible pair 133 (Clone Bomb) + 136 (More Lasers) for Teevee.");
                    return false;
                }

                // Block mutually incompatible Zook Central Turret (146) + Super Powered Mine (150) in Training Mode.
                if ((augmentId == 146 && (owned.Contains(150) || ArenaSettingsGrouping.IsTrainingSecretActive(charId, 150))) ||
                    (augmentId == 150 && (owned.Contains(146) || ArenaSettingsGrouping.IsTrainingSecretActive(charId, 146))))
                {
                    MelonLogger.Msg($"[FiveAugments] Training blocked incompatible pair 146 (Central Turret) + 150 (Super Powered Mine) for Zook.");
                    return false;
                }

                // Prefer GameModeTraining.AddPassive so training tracks it and RemovePassive works cleanly.
                if (__instance.trainingGamemode != null)
                {
                    int prev = ArenaSettingsGrouping.ActiveTrainingCharId;
                    ArenaSettingsGrouping.ActiveTrainingCharId = charId;
                    try
                    {
                        __instance.trainingGamemode.AddPassive(augmentId);
                    }
                    finally
                    {
                        ArenaSettingsGrouping.ActiveTrainingCharId = prev;
                    }
                }
                else
                {
                    local.playerAugments.ActivateAugment(augmentId, 0, 0);
                }

                ArenaSettingsGrouping.MarkTrainingSecretAdded(augmentId);
                if (augmentId == 118 && __instance.trainingGamemode != null)
                {
                    // If 113 (360 Scythe) was added before 118, deactivate 113's effect immediately.
                    try
                    {
                        __instance.trainingGamemode.RemovePassive(113);
                        MelonLogger.Msg("[FiveAugments] Training: 118 (Scythe Storm) deactivated prior 113 (360 Scythe) effect.");
                    }
                    catch
                    {
                    }
                }
                if (augmentId == 136)
                {
                    VaultedAugmentPolish.LogReducedLaserTiming(null);
                }

                MelonLogger.Msg($"[FiveAugments] Training added secret augment id={augmentId} for {SecretAugmentsModule.GetCharName(charId)}({charId}) (idx={idx}).");
                return false;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] UITraining.OnAddCharAugment prefix failed: {ex.GetType().Name}: {ex.Message}");
                return true;
            }
        }
    }

    /// <summary>
    /// When clicking "Remove" on a character augment in Training Mode, remove the selected
    /// augment directly via GameModeTraining.RemovePassive using our synced dropdown ID list
    /// so vaulted (and normal) augments can always be removed reliably.
    /// </summary>
    [HarmonyPatch(typeof(UITraining), "OnRemoveCharAugment")]
    internal static class UITrainingOnRemoveCharAugmentPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(UITraining __instance)
        {
            try
            {
                if (KatTrainingUlt.TryToggle(__instance, false))
                    return false;

                if (__instance == null || __instance.charAugmentsDropdown == null || __instance.trainingGamemode == null)
                {
                    return true;
                }

                PlayerManager local = PlayerManager.LocalInstance;
                if (local == null)
                {
                    return true;
                }

                int charId = local.charId;
                ArenaSettingsGrouping.SyncTrainingSecretScope(__instance, charId);
                int idx = __instance.charAugmentsDropdown.value;
                int[] ids = ArenaSettingsGrouping.LastTrainingCharAugmentIds;
                if (ids == null || idx < 0 || idx >= ids.Length)
                {
                    return true;
                }

                int augmentId = ids[idx];
                int prev = ArenaSettingsGrouping.ActiveTrainingCharId;
                ArenaSettingsGrouping.ActiveTrainingCharId = charId;
                try
                {
                    __instance.trainingGamemode.RemovePassive(augmentId);
                }
                finally
                {
                    ArenaSettingsGrouping.ActiveTrainingCharId = prev;
                }

                ArenaSettingsGrouping.MarkTrainingSecretRemoved(charId, augmentId);
                MelonLogger.Msg($"[FiveAugments] Training removed augment id={augmentId} for {SecretAugmentsModule.GetCharName(charId)}({charId}) (idx={idx}).");
                return false;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] UITraining.OnRemoveCharAugment prefix failed: {ex.GetType().Name}: {ex.Message}");
                return true;
            }
        }
    }

    /// <summary>
    /// Only while UITraining is populating the character augment dropdown, report that
    /// character's own unlocked secret augments as non-vaulted so the dropdown includes them.
    /// </summary>
    [HarmonyPatch(typeof(AugmentManager), "IsAugmentVaulted")]
    internal static class AugmentManagerIsAugmentVaultedTrainingPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(int augmentId, ref bool __result)
        {
            int charId = ArenaSettingsGrouping.ActiveTrainingCharId;
            if (charId < 0)
            {
                return true;
            }

            if (SecretAugmentsModule.IsSecretAllowed(charId, augmentId))
            {
                __result = false;
                return false;
            }

            return true;
        }
    }
}
