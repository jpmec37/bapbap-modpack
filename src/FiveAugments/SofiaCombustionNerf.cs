using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.UI;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// Balance nerf for Sofia's "Combustion" (augment 123).
    ///
    /// Vanilla Combustion: the Ultimate (E) costs 1 stack instead of 3 and deals 70% damage.
    /// Because Sofia casts the ult directly from stacks while Combustion is active, a full
    /// charge (3 stacks) yields up to 3 ultimates in a row with no delay.
    ///
    /// Nerf (configurable in FiveAugments.json: combustionMaxCasts / combustionCountdownSeconds):
    ///   - at most 2 ultimates per charge cycle (a new charge built by the normal ult cooldown
    ///     resets the budget);
    ///   - a countdown between the two ultimates: 3s base, reduced by the game's cooldown
    ///     reduction (same factor as the ult cooldown), never below 1s. Shown on the ability
    ///     cooldown sweep.
    ///
    /// Mechanics used:
    ///   - FireyChargedProjectileAbility.CustomWaitForChargesSubroutine.OnTick is the state the
    ///     ability waits in before casting; returning 0 keeps the cast waiting (same as "no
    ///     charge yet"). We keep it waiting while the countdown / 2-cast budget blocks the cast.
    ///   - FireyChargedProjectileAbility.CustomConsumeChargeSubroutine.OnEnter runs once per
    ///     ultimate cast (charge + stack consumed): we count the cast there.
    /// </summary>
    internal static class SofiaCombustionNerf
    {
        internal const int CombustionAugmentId = 123;

        // The countdown between the two ultimates is 3s base and is reduced by the same cooldown
        // reduction the game applies to Sofia's ultimate cooldown, but never drops below 1s.
        internal const float MinCountdownSeconds = 1f;

        private sealed class AbilityState
        {
            public int CastsUsed;
            public float NextCastTime;
            public float CountdownTotal;
            public int ChargesAfterLastCast;
            public float LastSeen;
        }

        private static readonly Dictionary<long, AbilityState> States = new Dictionary<long, AbilityState>();
        private static readonly HashSet<string> LoggedOnce = new HashSet<string>();
        private static float _lastPruneTime;
        private static bool _loggedAnyCast;

        internal static int MaxCasts
        {
            get
            {
                try
                {
                    return Math.Max(1, Math.Min(10, AugmentConfig.Current.CombustionMaxCasts));
                }
                catch
                {
                    return 2;
                }
            }
        }

        /// <summary>Base countdown (seconds) before cooldown-reduction, from FiveAugments.json.</summary>
        internal static float BaseCountdownSeconds
        {
            get
            {
                try
                {
                    return Math.Max(0f, Math.Min(60f, AugmentConfig.Current.CombustionCountdownSeconds));
                }
                catch
                {
                    return 3f;
                }
            }
        }

        /// <summary>
        /// Effective countdown between the two ultimates for this ability instance:
        /// base (default 3s) scaled by the game's own cooldown-reduction factor
        /// (CooldownSubroutine.GetAdjustedCooldownDuration() / Duration), floored at 1s.
        /// </summary>
        internal static float GetCountdown(FireyChargedProjectileAbility ability)
        {
            float baseSeconds = BaseCountdownSeconds;
            if (baseSeconds <= 0f)
            {
                return 0f;
            }

            float factor = 1f;
            try
            {
                CooldownSubroutine cd = ability != null ? ability.cooldownSubroutine : null;
                if (cd != null)
                {
                    float duration = cd.Duration;
                    if (duration > 0.01f)
                    {
                        float adjusted = cd.GetAdjustedCooldownDuration();
                        if (adjusted > 0f && !float.IsNaN(adjusted))
                        {
                            factor = adjusted / duration;
                        }
                    }
                }
            }
            catch
            {
                factor = 1f;
            }

            // Keep the reduction factor in (0, 1]: never slower than base, never negative/zero.
            if (float.IsNaN(factor) || float.IsInfinity(factor) || factor <= 0.01f)
            {
                factor = 1f;
            }
            else if (factor > 1f)
            {
                factor = 1f;
            }

            float effective = baseSeconds * factor;
            return Math.Max(MinCountdownSeconds, effective);
        }

        private static void LogOnce(string key, string message)
        {
            if (LoggedOnce.Add(key))
            {
                MelonLogger.Msg("[FiveAugments] " + message);
            }
        }

        private static void LogErrorOnce(string key, Exception ex)
        {
            if (LoggedOnce.Add("err-" + key))
            {
                MelonLogger.Warning($"[FiveAugments] SofiaCombustionNerf.{key} failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static bool IsCombustionActive(FireyChargedProjectileAbility ability)
        {
            if (ability == null)
            {
                return false;
            }

            try
            {
                P_CharAugment_Sofia_Combustion_SO so = ability.P_SOFIA_COMBUSTION;
                if (so == null)
                {
                    return false;
                }

                CharPassives passives = ability.charPassives;
                if (passives == null)
                {
                    return false;
                }

                return passives.IsPassiveActive(so.id);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Called from CustomConsumeChargeSubroutine.OnEnter (one ultimate cast).</summary>
        internal static void OnUltCast(FireyChargedProjectileAbility ability, bool isResim)
        {
            try
            {
                if (isResim || ability == null || !IsCombustionActive(ability))
                {
                    return;
                }

                long key = ability.Pointer.ToInt64();
                float now = Time.time;
                if (!States.TryGetValue(key, out AbilityState st))
                {
                    st = new AbilityState { ChargesAfterLastCast = ability.currentCharges };
                    States[key] = st;
                }

                float countdown = GetCountdown(ability);
                st.CastsUsed++;
                st.NextCastTime = now + countdown;
                st.CountdownTotal = countdown;
                st.ChargesAfterLastCast = ability.currentCharges;
                st.LastSeen = now;

                if (!_loggedAnyCast)
                {
                    _loggedAnyCast = true;
                    MelonLogger.Msg(
                        $"[FiveAugments] Sofia Combustion (123) nerf active: max {MaxCasts} ultimate(s) per charge, " +
                        $"{BaseCountdownSeconds:0.#}s countdown between them (reduced by cooldown reduction, floor {MinCountdownSeconds:0.#}s).");
                }

                MelonLogger.Msg(
                    $"[FiveAugments] Sofia Combustion (123): ultimate cast {st.CastsUsed}/{MaxCasts} " +
                    $"(next cast allowed in {countdown:0.##}s, charges={ability.currentCharges}, stacks={ability.stacks}).");
                PruneIfNeeded(now);
            }
            catch (Exception ex)
            {
                LogErrorOnce("OnUltCast", ex);
            }
        }

        /// <summary>
        /// True while the Combustion nerf blocks the ultimate. remaining/total describe the
        /// countdown to show on the ability cooldown sweep.
        /// </summary>
        internal static bool TryBlockCast(FireyChargedProjectileAbility ability, out float remaining, out float total)
        {
            remaining = 0f;
            total = 0f;
            if (ability == null)
            {
                return false;
            }

            try
            {
                if (!IsCombustionActive(ability))
                {
                    return false;
                }

                long key = ability.Pointer.ToInt64();
                float now = Time.time;
                if (!States.TryGetValue(key, out AbilityState st))
                {
                    st = new AbilityState { ChargesAfterLastCast = ability.currentCharges, LastSeen = now };
                    States[key] = st;
                    return false;
                }

                st.LastSeen = now;

                // The normal ult cooldown finished and granted a new charge: fresh budget of casts.
                if (st.CastsUsed > 0 && ability.currentCharges > st.ChargesAfterLastCast)
                {
                    LogOnce(
                        $"reset-{key}-{st.CastsUsed}-{ability.currentCharges}",
                        $"Sofia Combustion (123): new charge ready (charges={ability.currentCharges}) -> cast budget reset ({st.CastsUsed} -> 0).");
                    st.CastsUsed = 0;
                    st.ChargesAfterLastCast = ability.currentCharges;
                }

                if (st.CastsUsed >= MaxCasts)
                {
                    // Budget exhausted: blocked until the next charge is built. Keep the sweep empty ("not ready").
                    float cd = GetCountdown(ability);
                    remaining = cd;
                    total = cd;
                    return true;
                }

                if (now < st.NextCastTime)
                {
                    remaining = st.NextCastTime - now;
                    total = Math.Max(st.CountdownTotal, remaining);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                LogErrorOnce("TryBlockCast", ex);
                return false;
            }
        }

        internal static void ShowCooldown(FireyChargedProjectileAbility ability, Command cmd, float remaining, float total)
        {
            try
            {
                if (ability == null || cmd == null || total <= 0.05f)
                {
                    return;
                }

                // Only the local player's own Sofia writes to the local HUD cooldown sweep.
                if (!ability.isLocalPlayer)
                {
                    return;
                }

                UIManager manager = UIManager.Instance;
                UIAbilities uiAbilities = manager != null ? manager.uiAbilities : null;
                if (uiAbilities == null)
                {
                    return;
                }

                int cmdId = (int)ability.cmdId;
                uiAbilities.SetCooldown(cmd.predTickNum, cmdId, Math.Max(0f, remaining), total);
            }
            catch (Exception ex)
            {
                LogErrorOnce("ShowCooldown", ex);
            }
        }

        private static void PruneIfNeeded(float now)
        {
            if (now - _lastPruneTime < 30f)
            {
                return;
            }

            _lastPruneTime = now;
            var stale = new List<long>();
            foreach (KeyValuePair<long, AbilityState> kv in States)
            {
                if (now - kv.Value.LastSeen > 120f)
                {
                    stale.Add(kv.Key);
                }
            }

            foreach (long k in stale)
            {
                States.Remove(k);
            }
        }

        internal static void ResetState()
        {
            States.Clear();
        }
    }

    [HarmonyPatch(typeof(FireyChargedProjectileAbility.CustomWaitForChargesSubroutine), "OnTick")]
    internal static class SofiaCombustionWaitForChargesPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(
            FireyChargedProjectileAbility.CustomWaitForChargesSubroutine __instance,
            float fixedDt,
            Command cmd,
            bool isResim,
            ref byte __result)
        {
            try
            {
                if (__instance == null)
                {
                    return true;
                }

                FireyChargedProjectileAbility ability = __instance.ability;
                if (!SofiaCombustionNerf.TryBlockCast(ability, out float remaining, out float total))
                {
                    return true;
                }

                // Keep the cast waiting exactly like the native "no charge yet" state and keep the
                // ability cooldown sweep in sync with the remaining countdown.
                __result = 0;
                SofiaCombustionNerf.ShowCooldown(ability, cmd, remaining, total);
                return false;
            }
            catch
            {
                return true;
            }
        }
    }

    [HarmonyPatch(typeof(FireyChargedProjectileAbility.CustomConsumeChargeSubroutine), "OnEnter")]
    internal static class SofiaCombustionConsumeChargePatch
    {
        [HarmonyPostfix]
        private static void Postfix(
            FireyChargedProjectileAbility.CustomConsumeChargeSubroutine __instance,
            float fixedDt,
            Command cmd,
            bool isResim)
        {
            if (__instance == null)
            {
                return;
            }

            SofiaCombustionNerf.OnUltCast(__instance.ability, isResim);
        }
    }
}
