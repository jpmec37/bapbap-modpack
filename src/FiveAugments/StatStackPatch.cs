using System;
using System.Collections.Generic;
using Il2CppBAPBAP.Entities;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// Makes Crit Chance (377) and Crit Dmg (378) stackable like the other base-game stat
    /// augments. Both ship with a single level in their P_AugmentStats.Config, so their
    /// MaxLevel is 1 and the game refuses a second copy. Duplicating the existing level in
    /// levelStats.levels raises MaxLevel to 2 and makes the second copy sum the same stats.
    /// This runs once, before any selection or repeatability audit reads MaxLevel.
    /// </summary>
    internal static class StatStackPatch
    {
        private const int TargetLevels = 2;

        // Stat augments that should stack but only define one level natively.
        private static readonly int[] SingleLevelStackableIds = { 377, 378 };

        private static bool _applied;

        internal static void ApplyIfNeeded()
        {
            if (_applied)
            {
                return;
            }

            try
            {
                Il2CppArrayBase<PassiveSO> all = Resources.FindObjectsOfTypeAll<PassiveSO>();
                if (all == null || all.Length == 0)
                {
                    return;
                }

                var done = new HashSet<int>();
                foreach (PassiveSO so in all)
                {
                    if (so == null)
                    {
                        continue;
                    }

                    try
                    {
                        int id = so.id;
                        if (Array.IndexOf(SingleLevelStackableIds, id) < 0 || !done.Add(id))
                        {
                            continue;
                        }

                        Passive.PassiveConfiguration baseCfg = so.config;
                        var cfg = baseCfg != null ? baseCfg.TryCast<P_AugmentStats.Config>() : null;
                        if (cfg == null)
                        {
                            continue;
                        }

                        var tiered = cfg.levelStats;
                        if (tiered == null || tiered.levels == null || tiered.levels.Length == 0)
                        {
                            continue;
                        }

                        int before = cfg.MaxLevel;
                        var src = tiered.levels;
                        if (src.Length >= TargetLevels)
                        {
                            continue;
                        }

                        var expanded = new Il2CppReferenceArray<Augment.AugmentConfiguration.TieredConfig<Augment.AugmentConfiguration.TierStatsBase>.Level<Augment.AugmentConfiguration.TierStatsBase>>(TargetLevels);
                        for (int i = 0; i < TargetLevels; i++)
                        {
                            int from = Math.Min(i, src.Length - 1);
                            expanded[i] = src[from];
                        }

                        tiered.levels = expanded;
                        MelonLogger.Msg($"[FiveAugments] Stat stack {id}: levels {src.Length}->{expanded.Length}, MaxLevel {before}->{cfg.MaxLevel}");
                    }
                    catch (Exception ex)
                    {
                        MelonLogger.Warning($"[FiveAugments] Stat stack failed for passive: {ex.GetType().Name}: {ex.Message}");
                    }
                }

                _applied = done.Count > 0;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] StatStackPatch: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }
}
