using System;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// 359 Ultimate Recast (P_UltRecast / P_AbilityRecast).
    /// The vaulted SO ships with an incomplete description config: P_AbilityRecast.Config.CustomDescription
    /// calls GetLevelTierDescription with a TierStats that has null stats, and PassiveConfiguration.GetDescription
    /// throws when stats is null. The prefixes below return a fixed description / safe values for this single
    /// augment so it can be offered without breaking the card loop. Every other augment falls through untouched.
    ///
    /// IMPORTANT: only methods with a real body are patched. IL2CPP emits pure vtable-forwarding stubs for
    /// some virtual methods (e.g. PassiveConfiguration.GetDescription(int), AugmentConfiguration.GetDescription,
    /// AugmentConfiguration.GetShortDescription) and functions that tail-dispatch through the vtable
    /// (PassiveConfiguration.GetShortDescription). Patching those with a pass-through prefix makes the virtual
    /// dispatch land back on the patched entry and overflow the native stack. Those stubs are left alone; the
    /// real implementations they dispatch to (PassiveConfiguration.GetDescription / P_AbilityRecast.Config.*)
    /// are what gets patched here.
    /// </summary>
    internal static class UltimateRecastFix
    {
        internal const string FixedDescription = "Your Ultimate ability can be recasted once.";

        private static bool _diagDone;
        private static volatile int _blocked359;
        [ThreadStatic] private static int _fixDepth;

        /// <summary>
        /// True when the runtime diagnostic found that the 359 SO cannot be activated safely
        /// (null configuration / unreadable fields / invalid target ability). Until the diagnostic
        /// runs the augment stays allowed.
        /// </summary>
        internal static bool IsRuntimeBlocked(int id)
        {
            return id == 359 && _blocked359 != 0;
        }

        private static void MarkRuntimeBlocked()
        {
            _blocked359 = 1;
        }

        /// <summary>
        /// Re-entrancy guard: true when the current thread is not already inside a patched method's
        /// original body. If a patched method ever dispatches back into one of our prefixes while the
        /// original is still on the stack we would be in a native stack-overflow loop; the prefixes then
        /// return the safe fallback instead of letting the original run again.
        /// </summary>
        internal static bool BeginFix()
        {
            if (_fixDepth > 0)
            {
                return false;
            }

            _fixDepth = 1;
            return true;
        }

        internal static void EndFix()
        {
            _fixDepth = 0;
        }

        internal static bool IsUltimateRecastConfig(Passive.PassiveConfiguration cfg)
        {
            try
            {
                if (cfg == null)
                {
                    return false;
                }

                string descKey = cfg.descriptionTrKey;
                if (!string.IsNullOrEmpty(descKey) &&
                    descKey.IndexOf("recasted once", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }

                string nameKey = cfg.nameTrKey;
                if (!string.IsNullOrEmpty(nameKey) &&
                    nameKey.IndexOf("Ultimate Recast", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            catch
            {
            }

            return false;
        }

        internal static bool IsUltimateRecastConfig(P_AbilityRecast.Config cfg)
        {
            if (cfg == null)
            {
                return false;
            }

            return IsUltimateRecastConfig((Passive.PassiveConfiguration)cfg);
        }

        /// <summary>One-shot diagnostic so the runtime log shows whether the 359 SO config is usable.</summary>
        internal static void RunDiagnosticOnce()
        {
            if (_diagDone)
            {
                return;
            }

            _diagDone = true;
            try
            {
                Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppArrayBase<PassiveSO> all =
                    Resources.FindObjectsOfTypeAll<PassiveSO>();
                if (all == null)
                {
                    return;
                }

                PassiveSO found = null;
                foreach (PassiveSO p in all)
                {
                    if (p != null && p.id == 359)
                    {
                        found = p;
                        break;
                    }
                }

                if (found == null)
                {
                    MelonLogger.Warning("[FiveAugments] 359 diag: PassiveSO 359 (P_UltRecast) not found in Resources.");
                    return;
                }

                P_AbilityRecast_SO so = found.TryCast<P_AbilityRecast_SO>();
                if (so == null)
                {
                    MelonLogger.Warning($"[FiveAugments] 359 diag: SO 359 is not P_AbilityRecast_SO (found {found.GetType().Name}).");
                    return;
                }

                Passive.PassiveConfiguration baseCfg = null;
                try
                {
                    baseCfg = so.config;
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning($"[FiveAugments] 359 diag: so.config threw {ex.GetType().Name}: {ex.Message}");
                }

                P_AbilityRecast.Config cfg = null;
                try
                {
                    cfg = so.configuration;
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning($"[FiveAugments] 359 diag: so.configuration threw {ex.GetType().Name}: {ex.Message}");
                }

                string baseInfo = baseCfg == null ? "null" : $"ptr=0x{baseCfg.Pointer.ToInt64():X}";
                if (cfg == null)
                {
                    MarkRuntimeBlocked();
                    MelonLogger.Warning($"[FiveAugments] 359 diag: configuration=NULL (base config={baseInfo}) -> P_AbilityRecast cannot initialize; 359 disabled.");
                    return;
                }

                string recast = "?";
                string ability = "?";
                string useDmg = "?";
                string levelStats = "?";
                string typeName = "?";
                int abilityId = -1;
                bool hardError = false;
                try { typeName = cfg.GetType().Name; } catch { }
                try { recast = cfg.recastDuration.ToString(); } catch (Exception ex) { recast = "ERR:" + ex.GetType().Name; hardError = true; }
                try { abilityId = (int)cfg.targetAbility; ability = cfg.targetAbility.ToString(); } catch (Exception ex) { ability = "ERR:" + ex.GetType().Name; hardError = true; }
                try { useDmg = cfg.useDmg.ToString(); } catch (Exception ex) { useDmg = "ERR:" + ex.GetType().Name; }
                try { levelStats = cfg.levelStats == null ? "null" : "ok"; } catch (Exception ex) { levelStats = "ERR:" + ex.GetType().Name; }

                if (hardError || abilityId < 0 || abilityId > 7)
                {
                    MarkRuntimeBlocked();
                    MelonLogger.Warning(
                        $"[FiveAugments] 359 diag: configuration unusable ptr=0x{cfg.Pointer.ToInt64():X} type={typeName} " +
                        $"recastDuration={recast} targetAbility={ability} useDmg={useDmg} levelStats={levelStats} -> 359 disabled.");
                    return;
                }

                MelonLogger.Msg(
                    $"[FiveAugments] 359 diag: configuration OK ptr=0x{cfg.Pointer.ToInt64():X} type={typeName} " +
                    $"recastDuration={recast} targetAbility={ability} useDmg={useDmg} levelStats={levelStats} (base config={baseInfo}).");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] 359 diag failed: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// PassiveConfiguration.GetDescription() has a real body (LocalisePhrase + GetStatsDescription + Concat),
    /// no virtual self-dispatch. Patched so the 359 config returns the fixed text instead of throwing on
    /// stats == null.
    /// </summary>
    [HarmonyPatch(typeof(Passive.PassiveConfiguration), "GetDescription", new Type[0])]
    internal static class UltimateRecastPassiveGetDescPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Passive.PassiveConfiguration __instance, ref string __result)
        {
            bool fresh = UltimateRecastFix.BeginFix();
            bool is359 = UltimateRecastFix.IsUltimateRecastConfig(__instance);
            if (is359 || !fresh)
            {
                UltimateRecastFix.EndFix();
                __result = is359 ? UltimateRecastFix.FixedDescription : string.Empty;
                return false;
            }

            return true;
        }

        [HarmonyFinalizer]
        private static Exception Cleanup(Exception __exception)
        {
            UltimateRecastFix.EndFix();
            return __exception;
        }
    }

    /// <summary>
    /// Entity-level description of the 359 passive. Real body (calls Config.CustomDescription directly).
    /// Always skipped: the only instance of P_AbilityRecast in the game is augment 359.
    /// </summary>
    [HarmonyPatch(typeof(P_AbilityRecast), "GetDescription")]
    internal static class UltimateRecastEntityGetDescPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(ref string __result)
        {
            __result = UltimateRecastFix.FixedDescription;
            return false;
        }
    }

    [HarmonyPatch(typeof(P_AbilityRecast.Config), "GetLevelDescription")]
    internal static class UltimateRecastConfigLevelDescPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(P_AbilityRecast.Config __instance, ref string __result)
        {
            if (!UltimateRecastFix.IsUltimateRecastConfig(__instance))
            {
                return true;
            }

            __result = UltimateRecastFix.FixedDescription;
            return false;
        }
    }

    [HarmonyPatch(typeof(P_AbilityRecast.Config), "CustomDescription")]
    internal static class UltimateRecastConfigCustomDescPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(P_AbilityRecast.Config __instance, ref string __result)
        {
            if (!UltimateRecastFix.IsUltimateRecastConfig(__instance))
            {
                return true;
            }

            __result = UltimateRecastFix.FixedDescription;
            return false;
        }
    }

    [HarmonyPatch(typeof(P_AbilityRecast.Config), "GetTotalAddedLevelsDescription")]
    internal static class UltimateRecastConfigTotalAddedPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(P_AbilityRecast.Config __instance, ref string __result)
        {
            if (!UltimateRecastFix.IsUltimateRecastConfig(__instance))
            {
                return true;
            }

            __result = UltimateRecastFix.FixedDescription;
            return false;
        }
    }

    [HarmonyPatch(typeof(P_AbilityRecast.Config), "get_MaxLevel")]
    internal static class UltimateRecastConfigMaxLevelPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(P_AbilityRecast.Config __instance, ref int __result)
        {
            if (__instance == null)
            {
                return true;
            }

            bool fresh = UltimateRecastFix.BeginFix();
            bool needFallback = !fresh;
            if (needFallback)
            {
                UltimateRecastFix.EndFix();
                __result = 1;
                return false;
            }

            try
            {
                if (__instance.levelStats == null)
                {
                    needFallback = true;
                }
            }
            catch
            {
                needFallback = true;
            }

            if (needFallback)
            {
                UltimateRecastFix.EndFix();
                __result = 1;
                return false;
            }

            return true;
        }

        [HarmonyFinalizer]
        private static Exception Cleanup(Exception __exception)
        {
            UltimateRecastFix.EndFix();
            return __exception;
        }
    }

    [HarmonyPatch(typeof(P_AbilityRecast.Config), "GetTierStats")]
    internal static class UltimateRecastConfigTierStatsPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(P_AbilityRecast.Config __instance, ref Augment.AugmentConfiguration.TierStatsBase __result)
        {
            if (__instance == null)
            {
                return true;
            }

            bool fresh = UltimateRecastFix.BeginFix();
            bool needFallback = !fresh;
            if (needFallback)
            {
                UltimateRecastFix.EndFix();
                __result = null;
                return false;
            }

            try
            {
                if (__instance.levelStats == null)
                {
                    needFallback = true;
                }
            }
            catch
            {
                needFallback = true;
            }

            if (needFallback)
            {
                UltimateRecastFix.EndFix();
                __result = null;
                return false;
            }

            return true;
        }

        [HarmonyFinalizer]
        private static Exception Cleanup(Exception __exception)
        {
            UltimateRecastFix.EndFix();
            return __exception;
        }
    }
}
