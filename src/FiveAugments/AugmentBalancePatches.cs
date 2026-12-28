using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// Applies real, idempotent balance tuning directly to live base-game PassiveSO configs,
    /// AND rewrites the displayed numbers inside card descriptions so players never see
    /// stale vanilla values that contradict the tuned mechanics.
    /// Each augment tuner is its own small method so CoreCLR 6.0.36 never hits the large-method
    /// JIT/generic AV (0xc0000005 / 80131506) that triggered on the old monolithic switch.
    /// </summary>
    internal static class AugmentBalancePatches
    {
        private static readonly HashSet<long> TunedConfigs = new HashSet<long>();
        private static readonly Dictionary<long, int> ConfigPtrToId = new Dictionary<long, int>();
        private static readonly Dictionary<int, Passive.PassiveConfiguration> ConfigById = new Dictionary<int, Passive.PassiveConfiguration>();
        private static readonly HashSet<int> LoggedEmptyDescIds = new HashSet<int>();
        private static bool _balancePassDone;
        private static int _lastSoCount;

        private static readonly HashSet<int> BalanceTargetIds = new HashSet<int>
        {
            94, 157, 158, 161, 191, 235, 236, 237, 278, 282, 290, 293,
            299, 307, 318, 324, 346, 350, 351, 356, 361, 365, 415,
        };

        internal static void ApplyBalanceIfNeeded()
        {
            if (_balancePassDone)
            {
                return;
            }

            try
            {
                StatStackPatch.ApplyIfNeeded();

                Il2CppArrayBase<PassiveSO> all = Resources.FindObjectsOfTypeAll<PassiveSO>();
                if (all == null || all.Length == 0)
                {
                    return;
                }

                // Skip full scan if we already ran against this exact set of loaded SOs.
                if (TunedConfigs.Count > 0 && all.Length == _lastSoCount)
                {
                    _balancePassDone = true;
                    return;
                }

                _lastSoCount = all.Length;
                int applied = 0;

                foreach (PassiveSO so in all)
                {
                    if (so == null)
                    {
                        continue;
                    }

                    int id;
                    Passive.PassiveConfiguration baseCfg;
                    try
                    {
                        id = so.id;
                        baseCfg = so.config;
                    }
                    catch
                    {
                        continue;
                    }

                    if (baseCfg == null)
                    {
                        continue;
                    }

                    long ptr = baseCfg.Pointer.ToInt64();
                    if (!ConfigPtrToId.ContainsKey(ptr))
                    {
                        ConfigPtrToId[ptr] = id;
                    }

                    if (!ConfigById.ContainsKey(id))
                    {
                        ConfigById[id] = baseCfg;
                    }

                    if (TunedConfigs.Contains(ptr) || !BalanceTargetIds.Contains(id))
                    {
                        continue;
                    }

                    string summary = null;
                    if (id == 94) summary = Tune94(baseCfg);
                    else if (id == 157) summary = Tune157(baseCfg);
                    else if (id == 158) summary = Tune158(baseCfg);
                    else if (id == 161) summary = Tune161(baseCfg);
                    else if (id == 191) summary = Tune191(baseCfg);
                    else if (id == 235) summary = Tune235(baseCfg);
                    else if (id == 236) summary = Tune236(baseCfg);
                    else if (id == 237) summary = Tune237(baseCfg);
                    else if (id == 278) summary = Tune278(baseCfg);
                    else if (id == 282) summary = Tune282(baseCfg);
                    else if (id == 290) summary = Tune290(baseCfg);
                    else if (id == 293) summary = Tune293(baseCfg);
                    else if (id == 299) summary = null;
                    else if (id == 307) summary = Tune307(baseCfg);
                    else if (id == 318) summary = Tune318(baseCfg);
                    else if (id == 324) summary = Tune324(baseCfg);
                    else if (id == 346) summary = Tune346(baseCfg);
                    else if (id == 350) summary = Tune350(baseCfg);
                    else if (id == 351) summary = Tune351(baseCfg);
                    else if (id == 356) summary = Tune356(baseCfg);
                    else if (id == 361) summary = null;
                    else if (id == 365) summary = null;
                    else if (id == 415) summary = Tune415(baseCfg);
                    if (summary != null)
                    {
                        TunedConfigs.Add(ptr);
                        applied++;
                        MelonLogger.Msg($"[FiveAugments] Balance {id}: {summary}");
                    }
                }

                if (applied > 0)
                {
                    _balancePassDone = true;
                    MelonLogger.Msg($"[FiveAugments] Balance pass complete: {applied} augment config(s) tuned (total={TunedConfigs.Count}).");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] AugmentBalancePatches failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static Passive.PassiveConfiguration FindLoadedConfig(int id)
        {
            ConfigById.TryGetValue(id, out var config);
            return config;
        }

        internal static void ApplyBalancedDescriptionForConfig(Passive.PassiveConfiguration cfg, ref string text)
        {
            if (cfg == null || string.IsNullOrEmpty(text))
            {
                return;
            }

            if (ConfigPtrToId.TryGetValue(cfg.Pointer.ToInt64(), out int id))
            {
                text = ApplyBalancedDescription(id, text);
            }
        }

        internal static void TrySyncCardDescription(UIAugmentElement elem, int id, int level = 0)
        {
            if (elem == null)
            {
                return;
            }

            try
            {
                var desc = elem.descriptionText;
                if (desc == null)
                {
                    return;
                }

                string original = desc.text;
                if (string.IsNullOrEmpty(original))
                {
                    if (LoggedEmptyDescIds.Add(id))
                    {
                        string title = elem.titleText != null ? elem.titleText.text : "<no-title>";
                        MelonLogger.Msg($"[FiveAugments] Empty card description detected: id={id} title=\"{title}\"");
                    }
                    return;
                }

                string updated = original;

                // Make Defense crystal clear on base Defense (380)
                if (id == 380 &&
                    updated.IndexOf("reduces", StringComparison.OrdinalIgnoreCase) < 0 &&
                    updated.IndexOf("reduz", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    updated = updated.TrimEnd() + "\n<size=85%>Reduces damage taken</size>";
                }

                updated = ApplyBalancedDescription(id, updated);
                updated = ApplyLevelDescription(id, updated, level);
                if (!ReferenceEquals(updated, original) && updated != original)
                {
                    desc.text = updated;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] TrySyncCardDescription({id}) failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Per-level description overrides for augments whose displayed numbers depend on how many
        /// copies the player already owns (the native card getters only show the base tier).
        /// </summary>
        internal static string ApplyLevelDescription(int id, string text, int level)
        {
            if (id != 346 || level <= 0 || string.IsNullOrEmpty(text))
            {
                return text;
            }

            try
            {
                if (!ConfigById.TryGetValue(346, out Passive.PassiveConfiguration baseCfg) || baseCfg == null)
                {
                    return text;
                }

                var cfg = baseCfg.TryCast<P_OnUse_StickyBomb.Config>();
                if (cfg == null || cfg.levelStats == null || cfg.levelStats.levels == null)
                {
                    return text;
                }

                var levels = cfg.levelStats.levels;
                if (levels.Length == 0)
                {
                    return text;
                }

                // Tune346 stores the tuned values in the level tiers: level 0 is the base bomb
                // (250 dmg / 7s) and every level above it is a cumulative delta (+170 dmg, -2s).
                int totalDamage = 0;
                float totalCd = 0f;
                int last = Math.Min(level, levels.Length - 1);
                for (int lvl = 0; lvl <= last; lvl++)
                {
                    var lv = levels[lvl];
                    if (lv == null || lv.tiers == null || lv.tiers.Length == 0 || lv.tiers[0] == null)
                    {
                        continue;
                    }

                    totalDamage += lv.tiers[0].damage;
                    totalCd += lv.tiers[0].baseCooldown;
                }

                if (totalDamage <= 0)
                {
                    return text;
                }

                if (totalCd < 1f)
                {
                    totalCd = 1f;
                }

                string dmgStr = totalDamage.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string cdStr = totalCd.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
                string updated = System.Text.RegularExpressions.Regex.Replace(
                    text, @"(<color=#5FD1FF>)[^<]*(</color>)", "${1}" + cdStr + "${2}", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                updated = System.Text.RegularExpressions.Regex.Replace(
                    updated, @"(<color=#FF625A><b>)[^<]*(</b>)", "${1}" + dmgStr + "${2}", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                return updated;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] ApplyLevelDescription({id}, L{level}) failed: {ex.GetType().Name}: {ex.Message}");
                return text;
            }
        }

        internal static string ApplyBalancedDescriptionForConfig(Passive.PassiveConfiguration cfg, string text)
        {
            if (cfg == null || string.IsNullOrEmpty(text))
            {
                return text;
            }

            try
            {
                if (ConfigPtrToId.TryGetValue(cfg.Pointer.ToInt64(), out int id))
                {
                    return ApplyBalancedDescription(id, text);
                }
            }
            catch
            {
            }

            return text;
        }

        /// <summary>
        /// Replaces only the tuned numeric tokens inside the localized description text so all
        /// colors, icons (&lt;sprite=...&gt;), and languages are preserved cleanly.
        /// </summary>
        internal static string ApplyBalancedDescription(int id, string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            switch (id)
            {
                case 58:
                    return text.Replace("20%", "22%");
                case 59:
                    return KatBalance.AppendPolymorphDescription(text);
                case 60:
                    return text.Replace("75%", "80%");
                case 94:
                    return text;
                case 123:
                {
                    // Sofia Combustion nerf (see SofiaCombustionNerf): only 2 ultimates per charge with a
                    // countdown between them. Idempotent: strip our own suffix before re-adding the numbers.
                    const string marker = "<size=90%>Only ";
                    string body = text;
                    int cut = body.IndexOf("\n" + marker, StringComparison.Ordinal);
                    if (cut >= 0)
                    {
                        body = body.Substring(0, cut);
                    }

                    int maxCasts = SofiaCombustionNerf.MaxCasts;
                    string noun = maxCasts == 1 ? "ultimate" : "ultimates";
                    float countdown = SofiaCombustionNerf.BaseCountdownSeconds;
                    return body.TrimEnd() +
                           $"\n{marker}{maxCasts} {noun} per charge, with a {countdown:0.#}s countdown between them " +
                           "(reduced by Cooldown Reduction, min 1s).</size>";
                }
                case 157:
                    return text.Replace("220", "165").Replace("2.52", "3.52").Replace(">2.5<", ">3.5<");
                case 158:
                    return text.Replace("220", "169").Replace(">4.5<", ">5.5<");
                case 23:
                    return "Increases the mouth's size by 15%.";
                case 69:
                {
                    string body = text;
                    if (!body.Contains("up to 5s", StringComparison.OrdinalIgnoreCase))
                    {
                        body = body.Replace("reveals enemies.", "reveals enemies for up to 5s.");
                    }

                    return body;
                }
                case 118:
                {
                    const string marker = "<size=85%>Storm cooldown";
                    string body = text;
                    int cut = body.IndexOf("\n" + marker, StringComparison.Ordinal);
                    if (cut >= 0)
                    {
                        body = body.Substring(0, cut);
                    }

                    return body.TrimEnd() + "\n" + marker + " +75% and bonus size growth -25%.</size>";
                }
                case 161:
                    return text.Replace(">2<", ">1<").Replace("by 2", "by 1").Replace("em 2", "em 1");
                case 191:
                    return text.Replace("50%", "38%");
                case 235:
                    return text.Replace("33%", "25%");
                case 236:
                    return text.Replace("600", "500").Replace(">50<", ">35<").Replace("-50", "-35");
                case 237:
                    return text.Replace("4%", "2.5%");
                case 278:
                    return text.Replace("15% Max", "9% Max").Replace("15% ", "9% ").Replace("2.5s", "4s").Replace("2.52s", "4s");
                case 282:
                    return text.Replace(">1.8<", ">1<").Replace(">1.75<", ">0.98<").Replace(">3<", ">1.8<");
                case 290:
                    return text.Replace("75%", "45%");
                case 293:
                    return text.Replace(">2<", ">4<").Replace("has 2", "has 4");
                case 299:
                    return text;
                case 307:
                    return text.Replace("40%", "30%");
                case 318:
                    // Tune318 never applies (config cast fails), so the native 7s description is already correct.
                    return text;
                case 324:
                    return text.Replace("450", "320").Replace(">4<", ">6<");
                case 346:
                    // Level 0 keeps the native base text; L1+ totals are handled by ApplyLevelDescription.
                    return text;
                case 350:
                {
                    const string marker = "<size=85%>Bonus damage is capped at";
                    string body = text.Replace(" (max 120)", string.Empty);
                    int cut = body.IndexOf("\n" + marker, StringComparison.Ordinal);
                    if (cut >= 0)
                    {
                        body = body.Substring(0, cut);
                    }

                    return body.TrimEnd().Replace(">20<", ">12<") + "\n" + marker + " 120.</size>";
                }
                case 403:
                    return text.Replace("is larger, and can go further.", "is up to 25% larger, and can go up to 25% further.");
                case 351:
                    return text.Replace("20%", "28%");
                case 356:
                    return text.Replace("80%", "50%");
                case 361:
                    return text.Replace(">2<", ">3<");
                case 365:
                    return text.Replace(">15<", ">24<");
                case 415:
                    return text.Replace("5s", "3s");
                default:
                    return text;
            }
        }

        private static string DispatchTune(int id, Passive.PassiveConfiguration baseCfg)
        {
            try
            {
                return id switch
                {
                    94 => Tune94(baseCfg),
                    157 => Tune157(baseCfg),
                    158 => Tune158(baseCfg),
                    161 => Tune161(baseCfg),
                    191 => Tune191(baseCfg),
                    235 => Tune235(baseCfg),
                    236 => Tune236(baseCfg),
                    237 => Tune237(baseCfg),
                    278 => Tune278(baseCfg),
                    282 => Tune282(baseCfg),
                    290 => Tune290(baseCfg),
                    293 => Tune293(baseCfg),
                    299 => Tune299(baseCfg),
                    307 => Tune307(baseCfg),
                    318 => Tune318(baseCfg),
                    324 => Tune324(baseCfg),
                    346 => Tune346(baseCfg),
                    350 => Tune350(baseCfg),
                    351 => Tune351(baseCfg),
                    356 => Tune356(baseCfg),
                    361 => Tune361(baseCfg),
                    365 => Tune365(baseCfg),
                    415 => Tune415(baseCfg),
                    _ => null,
                };
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] Balance {id} failed: {ex.GetType().Name}: {ex.Message}");
                return null;
            }
        }

        private static string Tune94(Passive.PassiveConfiguration baseCfg)
        {
            // Temporarily skipped: referencing P_Buff_AtkSpeed_Lmb_HpLoss+Config triggers a deterministic
            // CoreCLR 6.0.36 internal error (coreclr.dll+0x9685A / 0xc0000005) on this build layout.
            return null;
        }

        private static string Tune157(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnUse_SpawnFireball.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                int od = ts.damage;
                float oc = ts.baseCooldown;
                ts.damage = (int)Math.Round(od * 0.75f);
                ts.baseCooldown = Math.Max(oc, oc + 1.0f);
                if (sample == null) sample = $"dmg {od}->{ts.damage}, cd {oc:0.##}->{ts.baseCooldown:0.##}s";
            });
            return $"Fireball {sample} ({changed} tiers)";
        }

        private static string Tune158(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnUse_SpawnFireWave.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                int od = ts.damage;
                float oc = ts.baseCooldown;
                ts.damage = (int)Math.Round(od * 0.77f);
                ts.baseCooldown = Math.Max(oc, oc + 1.0f);
                if (sample == null) sample = $"dmg {od}->{ts.damage}, cd {oc:0.##}->{ts.baseCooldown:0.##}s";
            });
            return $"Fire Wave {sample} ({changed} tiers)";
        }

        private static string Tune161(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Firewave_Cooldown.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float oc = ts.cooldown;
                ts.cooldown = oc * 0.5f;
                if (sample == null) sample = $"cdDelta {oc:0.##}->{ts.cooldown:0.##}s";
            });
            return $"Fire Wave Cooldown {sample} ({changed} tiers)";
        }

        private static string Tune191(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Blood_ExtraDmg.Config>();
            if (cfg == null) return null;
            float o = cfg.dmgModifier;
            cfg.dmgModifier = o > 1f ? Math.Min(o, 1.38f) : Math.Min(o, 0.38f);
            return $"Blood Rune dmgModifier {o:0.###}->{cfg.dmgModifier:0.###}";
        }

        private static string Tune235(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Buff_HP_LoseDmg.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o = ts.damagePercent;
                ts.damagePercent = o * 0.75f;
                if (sample == null) sample = $"dmgPct {o:0.###}->{ts.damagePercent:0.###}";
            });
            return $"Life For Power {sample} ({changed} tiers)";
        }

        private static string Tune236(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Buff_HP_LoseMS.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                int oh = ts.healthAmount;
                float om = ts.movementSpeed;
                ts.healthAmount = (int)Math.Round(oh * 0.833f);
                ts.movementSpeed = om * 0.70f;
                if (sample == null) sample = $"hp {oh}->{ts.healthAmount}, ms {om:0.##}->{ts.movementSpeed:0.##}";
            });
            return $"Slow But Sturdy {sample} ({changed} tiers)";
        }

        private static string Tune237(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Buff_HpRegen.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float oldPct = ts.percentHpAmount;
                if (oldPct > 0f)
                {
                    ts.percentHpAmount = oldPct * 0.625f;
                    if (sample == null) sample = $"pct {oldPct:0.###}->{ts.percentHpAmount:0.###}";
                }
            });
            return sample != null ? $"HP Regen {sample} ({changed} tiers)" : null;
        }

        private static string Tune278(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnCd_OnHitHeal.Config>();
            if (cfg == null) return null;
            float oldCd = cfg.baseCooldown;
            cfg.baseCooldown = Math.Max(oldCd, 4.0f);
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float oldPct = ts.healMaxHpPercentage;
                if (oldPct > 0f)
                {
                    ts.healMaxHpPercentage = oldPct * 0.60f;
                    if (sample == null) sample = $"healPct {oldPct:0.###}->{ts.healMaxHpPercentage:0.###}";
                }
            });
            return $"Healing Skills cd {oldCd:0.##}->{cfg.baseCooldown:0.##}s, {sample ?? "flat"} ({changed} tiers)";
        }

        private static string Tune282(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnHit_Lmb_LowerCd.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o1 = ts.cdReductionAmount;
                float o2 = ts.cdReductionCritAmount;
                ts.cdReductionAmount = o1 * 0.56f;
                ts.cdReductionCritAmount = o2 * 0.60f;
                if (sample == null) sample = $"cd {o1:0.##}->{ts.cdReductionAmount:0.##}, crit {o2:0.##}->{ts.cdReductionCritAmount:0.##}";
            });
            return $"Hitty Witty {sample} ({changed} tiers)";
        }

        private static string Tune290(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Kamikaze.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o = ts.percentHpDmg;
                if (o > 0f)
                {
                    ts.percentHpDmg = o * 0.60f;
                    if (sample == null) sample = $"pctHp {o:0.###}->{ts.percentHpDmg:0.###}";
                }
            });
            return sample != null ? $"Kamikaze {sample} ({changed} tiers)" : null;
        }

        private static string Tune293(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_LmbForUlt.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o = ts.ultCooldown;
                ts.ultCooldown = Math.Max(o, 4.0f);
                if (sample == null) sample = $"ultCd {o:0.##}->{ts.ultCooldown:0.##}s";
            });
            return $"Primary For Ult {sample} ({changed} tiers)";
        }

        private static string Tune299(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnUse_Metal.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float oc = ts.baseCooldown;
                if (oc > 0f)
                {
                    ts.baseCooldown = oc + 2.0f;
                    if (sample == null) sample = $"cd {oc:0.##}->{ts.baseCooldown:0.##}s";
                }
            });
            return sample != null ? $"Metal Made {sample} ({changed} tiers)" : null;
        }

        private static string Tune307(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnUse_Ult_Dmg.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o = ts.damageIncreasePercent;
                ts.damageIncreasePercent = o * 0.75f;
                if (sample == null) sample = $"ultDmgPct {o:0.###}->{ts.damageIncreasePercent:0.###}";
            });
            return $"Ultimate Damage {sample} ({changed} tiers)";
        }

        private static string Tune318(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnCd_BubbleModule.Config>();
            if (cfg == null) return null;
            float oc = cfg.baseCooldown;
            cfg.baseCooldown = Math.Max(oc, 10.0f);
            return $"Protective Bubble cd {oc:0.##}->{cfg.baseCooldown:0.##}s";
        }

        private static string Tune324(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OoC_Shield.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                int os = ts.shieldAmount;
                float oc = ts.baseCooldown;
                ts.shieldAmount = (int)Math.Round(os * 0.71f);
                ts.baseCooldown = Math.Max(oc, oc + 2.0f);
                if (sample == null) sample = $"shield {os}->{ts.shieldAmount}, cd {oc:0.##}->{ts.baseCooldown:0.##}s";
            });
            return $"Recharging Shield {sample} ({changed} tiers)";
        }

        private static string Tune346(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnUse_StickyBomb.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (lvl, __, ts) =>
            {
                if (lvl > 0)
                {
                    int od = ts.damage;
                    float oc = ts.baseCooldown;
                    if (od < 170) ts.damage = 170;
                    if (oc > -2.0f && oc < 0f) ts.baseCooldown = -2.0f;
                    if (sample == null) sample = $"L{lvl} delta dmg {od}->{ts.damage}, cd {oc:0.##}->{ts.baseCooldown:0.##}s";
                }
            });
            return sample != null ? $"Sticky Bomb {sample} ({changed} tiers)" : null;
        }

        private static string Tune350(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnKill_Dmg.Config>();
            if (cfg == null) return null;
            int oldMax = cfg.maxDamage;
            cfg.maxDamage = 120;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                ts.bonusDmg = Math.Min(ts.bonusDmg, 12);
            });
            return $"Takedown Tonic maxDamage {oldMax}->120, bonusDmg capped at 12 ({changed} tiers)";
        }

        private static string Tune351(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Thorns.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o = ts.thornsAmount;
                if (o > 0f)
                {
                    ts.thornsAmount = o * 1.40f;
                    if (sample == null) sample = $"reflect {o:0.###}->{ts.thornsAmount:0.###}";
                }
            });
            return sample != null ? $"Thorns {sample} ({changed} tiers)" : null;
        }

        private static string Tune356(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnHit_Ult_LowerCd.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o = ts.cdReductionPercent;
                ts.cdReductionPercent = o * 0.625f;
                if (sample == null) sample = $"ultCdrPct {o:0.###}->{ts.cdReductionPercent:0.###}";
            });
            return $"Ultimate Hitty Witty {sample} ({changed} tiers)";
        }

        private static string Tune361(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_Buff_DamageOnHPLoss2.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float o = ts.damage;
                if (o > 0f)
                {
                    ts.damage = o * 1.50f;
                    if (sample == null) sample = $"dmgPerPct {o:0.##}->{ts.damage:0.##}";
                }
            });
            return sample != null ? $"Vengeance {sample} ({changed} tiers)" : null;
        }

        private static string Tune365(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_WorkBench.Config>();
            if (cfg == null) return null;
            string sample = null;
            int changed = ForEachTier(cfg.levelStats, (_, __, ts) =>
            {
                float oc = ts.baseCooldown;
                if (oc > 0f)
                {
                    ts.baseCooldown = Math.Max(oc, 24.0f);
                    if (sample == null) sample = $"cd {oc:0.##}->{ts.baseCooldown:0.##}s";
                }
            });
            return sample != null ? $"Workbench {sample} ({changed} tiers)" : null;
        }

        private static string Tune415(Passive.PassiveConfiguration baseCfg)
        {
            var cfg = baseCfg.TryCast<P_OnTimer_Invulnerable.Config>();
            if (cfg == null) return null;
            float od = cfg.invulnerabilityDuration;
            cfg.invulnerabilityDuration = Math.Min(od, 3.0f);
            return $"Precise Immunity dur {od:0.##}->{cfg.invulnerabilityDuration:0.##}s";
        }

        private static int ForEachTier<T>(
            Augment.AugmentConfiguration.TieredConfig<T> tiered,
            Action<int, int, T> apply)
            where T : Augment.AugmentConfiguration.TierStatsBase
        {
            if (tiered == null || tiered.levels == null)
            {
                return 0;
            }

            int count = 0;
            var levels = tiered.levels;
            for (int lvl = 0; lvl < levels.Length; lvl++)
            {
                var level = levels[lvl];
                if (level == null || level.tiers == null)
                {
                    continue;
                }

                var tiers = level.tiers;
                for (int t = 0; t < tiers.Length; t++)
                {
                    T ts = tiers[t];
                    if (ts == null)
                    {
                        continue;
                    }

                    apply(lvl, t, ts);
                    count++;
                }
            }

            return count;
        }
    }

    /// <summary>
    /// Config-level description sync: PassiveConfiguration.GetDescription() (real body; the
    /// 1-arg overload and AugmentConfiguration.GetDescription are pure vtable stubs and must not
    /// be patched). Keeps catalog/tooltips in line with the tuned numbers so they match the cards.
    /// </summary>
    [HarmonyPatch(typeof(Passive.PassiveConfiguration), "GetDescription", new Type[0])]
    internal static class BalanceConfigGetDescPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Passive.PassiveConfiguration __instance, ref string __result)
        {
            try
            {
                if (__instance == null || string.IsNullOrEmpty(__result))
                {
                    return;
                }

                __result = AugmentBalancePatches.ApplyBalancedDescriptionForConfig(__instance, __result);
            }
            catch
            {
            }
        }
    }
}
