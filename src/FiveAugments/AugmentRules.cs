using System;
using System.Collections.Generic;
using System.Text;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Game;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.Player;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;

namespace FiveAugments
{
    /// <summary>
    /// Host-side rules that keep augment selections to "good" augments that are actually
    /// compatible with the receiving character. Every entry point is defensive: a failure
    /// here must never break the game's selection flow.
    ///
    /// Note: other installed mods (PoolRandomizer / HiddenDevArguments) patch
    /// GetRandAugmentSelection and GetTailoredAugmentPool. Our patches are declared
    /// [HarmonyAfter(...)] those mods so the final sanitization always wins.
    /// </summary>
    internal static class AugmentRules
    {
        internal const string PoolRandomizerHarmonyId = "com.bapbap.standalone.pool.randomizer";
        internal const string HiddenDevHarmonyId = "com.bapbap.standalone.hidden.dev.arguments";

        // Curated "weak / trap" generic augments that should not be offered when OnlyGoodAugments is on.
        // Emptied by request: every live base-game augment (generic + character) is offered again.
        // Only AlwaysBlockedBrokenIds (304) stays out because it has no name/description at all.
        internal static readonly HashSet<int> DefaultBlockedGoodIds = new HashSet<int>();

        // Stackable base-game stat augments (repeat while the game's own max-level check allows).
        // 375 Attack Speed, 377 Crit Chance, 378 Crit Dmg, 379 Damage, 381 Health, 382 Lifesteal.
        // 376 Cooldown Reduction and 384 Movement Speed are capped at 1 stack (SingleStackCapIds).
        internal static readonly HashSet<int> RepeatableStatFillerIds = new HashSet<int>
        {
            375, 377, 378, 379, 381, 382,
        };

        // Native base-game minor fallback fillers (389 Attack Speed, 390 Damage, 391 HP).
        private static readonly HashSet<int> NativeMinorFillerIds = new HashSet<int>
        {
            389, 390, 391,
        };

        // Live base-game augments explicitly capped at 1 stack even if the SO config permits more.
        // 191 Blood Rune of Damage (prevents stacking bugs/disconnects), 23 Big Mouth (user rule),
        // 376 Cooldown Reduction and 384 Movement Speed (user rule: not stackable).
        internal static readonly HashSet<int> SingleStackCapIds = new HashSet<int>
        {
            191, 23, 376, 384,
        };

        private static Dictionary<int, int> _maxLevelCache;

        private static int GetConfiguredMaxLevel(int id)
        {
            if (_maxLevelCache == null)
            {
                var cache = new Dictionary<int, int>();
                try
                {
                    Il2CppArrayBase<PassiveSO> all = UnityEngine.Resources.FindObjectsOfTypeAll<PassiveSO>();
                    if (all != null)
                    {
                        foreach (PassiveSO p in all)
                        {
                            if (p == null)
                            {
                                continue;
                            }

                            try
                            {
                                int pid = p.id;
                                if (cache.ContainsKey(pid))
                                {
                                    continue;
                                }

                                Passive.PassiveConfiguration cfg = p.config;
                                Augment.AugmentConfiguration augCfg = cfg != null ? cfg.TryCast<Augment.AugmentConfiguration>() : null;
                                if (augCfg != null)
                                {
                                    cache[pid] = augCfg.MaxLevel;
                                }
                            }
                            catch
                            {
                            }
                        }
                    }
                }
                catch
                {
                }

                // Only lock in the cache once SOs are actually loaded.
                if (cache.Count > 0)
                {
                    _maxLevelCache = cache;
                }
                else
                {
                    return -1;
                }
            }

            return _maxLevelCache.TryGetValue(id, out int maxLvl) ? maxLvl : -1;
        }

        private static bool CanRepeatOwnedAugment(AugmentManager manager, PlayerManager player, int charId, int id, int ownedLevel = 0)
        {
            // Newly added vaulted/secret augments (incl. 359 Ultimate Recast) are always capped at 1 stack.
            if (SecretAugmentsModule.IsSecretAllowed(charId, id))
            {
                return false;
            }

            if (SingleStackCapIds.Contains(id))
            {
                return false;
            }

            if (manager == null || player == null)
            {
                return false;
            }

            try
            {
                if (manager.AugmentReachedMaxLevel(player, id))
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

            // Pure stat fillers and native minor fallback fillers are always allowed to repeat.
            if (RepeatableStatFillerIds.Contains(id) || NativeMinorFillerIds.Contains(id))
            {
                return true;
            }

            // AugmentReachedMaxLevel returns false when MaxLevel <= 0, which would let single-level
            // augments with unconfigured MaxLevel repeat forever. Only allow live base-game augments
            // whose AugmentConfiguration explicitly defines multiple levels (MaxLevel > 1).
            int maxLevel = GetConfiguredMaxLevel(id);
            if (maxLevel <= 1)
            {
                return false;
            }

            return ownedLevel < maxLevel - 1;
        }

        // Augments whose runtime preview/config is broken in the current build (would throw while
        // initializing the card) - never offered.
        // 304 P_OnUse_Lmb_OnHit_Poison_FFA has no name/description at all, so it stays out.
        // 359 Ultimate Recast was removed for balance (too strong on certain characters).
        internal static readonly HashSet<int> AlwaysBlockedBrokenIds = new HashSet<int> { 304, 359 };

        // Vaulted character augments that have no description in the current build (e.g. 138 Scatter
        // Shot breaks Teevee's right-click). Blocked from both the pool and secret catalog.
        internal static readonly HashSet<int> NoDescriptionVaultedIds = new HashSet<int> { 82, 33, 65, 148, 138, 50 };

        // Pristine live catalog of this build (captured from a clean dump before other mods
        // inject anything): 64 generic + 96 character-specific augments = 160 live ids.
        // These tables are authoritative for the "is this a real live augment / who owns it"
        // decisions because other mods mutate AugmentManager.genericAugmentIds at runtime.
        internal static readonly int[] StaticGenericIds =
        {
            230, 315, 179, 299, 278, 351, 94, 381, 376, 324, 214, 208, 282, 267, 286, 346,
            158, 161, 160, 166, 252, 378, 322, 377, 375, 295, 384, 209, 213, 379, 350, 307,
            382, 361, 191, 175, 177, 215, 318, 290, 353, 347, 365, 217, 369, 237, 303, 157,
            342, 263, 235, 236, 408, 203, 407, 417, 404, 415, 405, 77, 96, 356, 293, 79,
        };

        internal static readonly Dictionary<int, int[]> StaticCharIds = new Dictionary<int, int[]>
        {
            { 0, new[] { 84, 86, 85, 78, 88, 89, 75, 76, 81, 93 } },        // Kitsu
            { 1, new[] { 20, 21, 17, 16, 22 } },                            // Anna
            { 2, new[] { 30, 34, 29, 305, 31, 239, 274, 32, 271 } },        // Chuck
            { 3, new[] { 109, 110, 108, 111, 112, 104, 102, 106, 362 } },   // Sashimi
            { 4, new[] { 63, 66, 67, 64, 62, 68 } },                        // Kiddo
            { 5, new[] { 143, 147, 149, 146 } },                            // Zook
            { 6, new[] { 120, 121, 114, 119, 116, 117, 238, 113 } },        // Skinny
            { 7, new[] { 45, 46, 40, 42, 48, 41, 44, 43, 399 } },           // Froggy
            { 8, new[] { 134, 130, 132, 141 } },                            // Teevee
            { 9, new[] { 402, 122, 123, 125, 126, 412 } },                  // Sofia
            { 10, new[] { 51, 56, 57, 53, 52, 410 } },                      // Jiro
            { 11, new[] { 24, 28, 26, 25 } },                               // Bishop
            { 12, new[] { 37, 38, 36, 39, 397, 398 } },                     // Eve
            { 13, new[] { 58, 59, 60, 400, 61 } },                          // Kat
            { 14, new[] { 100, 97, 98, 99, 101 } },                         // Rocky
        };

        // ShowUI=false augments (hidden/dev + legacy alternate-object cards) found in the catalog.
        internal static readonly HashSet<int> HiddenDevIds = new HashSet<int>
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9, 127, 196, 197, 223, 241, 254, 257, 262, 289, 297,
            312, 320, 344, 383, 385, 392, 411, 413, 416, 418,
        };

        // Hidden augments known to belong to a specific character (asset-name based).
        private static readonly Dictionary<int, int> HiddenDevCharOwner = new Dictionary<int, int>
        {
            { 127, 9 }, // old Pyro Blast (Sofia)
            { 241, 2 }, // Gigantic (Chuck)
        };

        /// <summary>
        /// One-way (order-dependent) incompatibility rules:
        /// If the player ALREADY OWNS the key augment ID, none of the value augment IDs
        /// may be offered afterwards because the owned augment replaced/disabled the mechanic
        /// those later augments depend on. The reverse order is intentionally allowed.
        /// </summary>
        private static readonly Dictionary<int, HashSet<int>> OrderedBlockedAfterOwned = new Dictionary<int, HashSet<int>>
        {
            // 293 (Primary For Ult): disables Basic Attack (M1/LMB).
            // Taking M1 augments first and then 293 is allowed; taking M1 augments after 293 is blocked.
            [293] = new HashSet<int>
            {
                // Generic M1 / Attack Speed / Fire Wave chain
                94, 158, 160, 161, 166, 179, 252, 282, 315, 322, 353, 375,
                // Vaulted character M1 augments
                103, 142, 145, 118, 47, 124, 55,
                // Live character M1 augments
                75, 78, 88, 89, 93, // Kitsu
                20, 22,             // Anna
                305,                // Chuck
                111,                // Sashimi
                113, 114, 238,      // Skinny
                56,                 // Jiro
            },

            // 118 (Skinny - Scythe Storm, vaulted): replaces melee Primary Attack with a ranged projectile.
            // Taking 113 (360 Scythe) first and then 118 is allowed; offering 113 after 118 is blocked.
            [118] = new HashSet<int>
            {
                113,
            },

            // 133 (Teevee - Clone Bomb, vaulted): Secondary Ability places bombs instead of firing lasers.
            // Incompatible with 135 (Laser Stun) after 133, and mutually incompatible with 136 (More Lasers)
            // because combining Clone Bomb + More Lasers breaks the laser and freezes Teevee's movement.
            [133] = new HashSet<int>
            {
                135,
                136,
            },

            // 136 (Teevee - More Lasers, vaulted): mutually incompatible with 133 (Clone Bomb).
            [136] = new HashSet<int>
            {
                133,
            },

            // 146 (Zook - Central Turret) x 150 (Zook - Super Powered Mine, vaulted):
            // Central Turret overlaps Super Powered Mine; mutually block so picking one inhibits the other.
            [146] = new HashSet<int>
            {
                150,
            },
            [150] = new HashSet<int>
            {
                146,
            },
        };

        private static bool IsBlockedByOwnedOrder(HashSet<int> ownedIds, int candidateId, out int blockerId)
        {
            blockerId = -1;
            if (ownedIds == null || ownedIds.Count == 0)
            {
                return false;
            }

            foreach (KeyValuePair<int, HashSet<int>> rule in OrderedBlockedAfterOwned)
            {
                if (ownedIds.Contains(rule.Key) && rule.Value.Contains(candidateId))
                {
                    blockerId = rule.Key;
                    return true;
                }
            }

            return false;
        }

        private static readonly Random Rng = new Random(unchecked(Environment.TickCount * 397 ^ Guid.NewGuid().GetHashCode()));
        private static readonly Dictionary<string, int> ErrorCounts = new Dictionary<string, int>();
        private static readonly object ErrorGate = new object();
        private static int _poolLogs;
        private static int _okLogs;
        private static int _changeLogs;
        private static int _secretPoolLogs;
        private static readonly HashSet<string> SecretPoolTypesSeen = new HashSet<string>();

        private sealed class LiveRules
        {
            public readonly HashSet<int> GenericIds = new HashSet<int>();
            public readonly Dictionary<int, HashSet<int>> CharIds = new Dictionary<int, HashSet<int>>();
            public readonly HashSet<int> AllLiveIds = new HashSet<int>();
        }

        private sealed class PoolCacheEntry
        {
            public int CharId;
            public DateTime UpdatedUtc;
            public readonly HashSet<int> Ids = new HashSet<int>();
        }

        private static readonly Dictionary<long, PoolCacheEntry> PoolCache = new Dictionary<long, PoolCacheEntry>();
        private static readonly object PoolCacheGate = new object();

        private sealed class PlayerContext
        {
            public AugmentManager Manager;
            public PlayerManager Player;
            public int CharId;
            public LiveRules Rules;
            public FiveAugmentsConfig Config;
            public readonly HashSet<int> OwnedIds = new HashSet<int>();
            public readonly Dictionary<int, int> OwnedLevels = new Dictionary<int, int>();
            public Dictionary<int, List<AugmentManager.DependencyAugment>> CharDeps;
            public Dictionary<int, List<AugmentManager.DependencyAugment>> GlobalDeps;
            public Dictionary<int, List<AugmentManager.AugmentTree>> TreeRoots;
        }

        // ------------------------------------------------------------------------------------
        // Catalog / rules
        // ------------------------------------------------------------------------------------

        internal static void WarmUp()
        {
            try
            {
                FiveAugmentsConfig cfg = AugmentConfig.Current;
                MelonLogger.Msg(
                    $"[FiveAugments] Rules active: goodOnly={cfg.OnlyGoodAugments}, " +
                    $"blockIncompatible={cfg.BlockIncompatibleCharacters}, onlyCharAugments={cfg.OnlyCharacterAugments}, " +
                    $"allowHiddenDev={cfg.AllowHiddenDev}, " +
                    $"defaultWeakBlocklist={DefaultBlockedGoodIds.Count}, hiddenDevCatalog={HiddenDevIds.Count}.");
            }
            catch (Exception ex)
            {
                LogErrorOnce("WarmUp", ex);
            }

            // Secret Augments Module audit
            SecretAugmentsModule.LogAudit();

            RunSelfTest();
        }

        /// <summary>
        /// Pure-logic audit of the filter rules against the pristine catalog. Runs once at
        /// startup (no game objects needed) and logs a compact PASS/FAIL summary so regressions
        /// in the blocklists/compatibility rules are visible directly in Latest.log.
        /// </summary>
        internal static void RunSelfTest()
        {
            try
            {
                LiveRules rules = BuildLiveRules(null);
                var none = new HashSet<int>();
                int failures = 0;
                var ownAllowed = new List<string>();
                var problems = new StringBuilder();

                for (int charId = 0; charId < 15; charId++)
                {
                    if (!rules.CharIds.TryGetValue(charId, out HashSet<int> own))
                    {
                        failures++;
                        problems.Append($"char{charId}:no-own-list ");
                        continue;
                    }

                    var cfg = new FiveAugmentsConfig();

                    int allowedLive = 0;
                    foreach (int id in rules.AllLiveIds)
                    {
                        string reason = CheckAllowedId(charId, id, rules, cfg, none, none);
                        bool generic = rules.GenericIds.Contains(id);
                        bool ownId = own.Contains(id);
                        bool good = !DefaultBlockedGoodIds.Contains(id) && !AlwaysBlockedBrokenIds.Contains(id);
                        bool allowedGeneric = generic && !cfg.OnlyCharacterAugments;
                        bool shouldAllow = (allowedGeneric || ownId) && good;
                        if ((reason == null) != shouldAllow)
                        {
                            failures++;
                            problems.Append($"char{charId}:id{id}[{reason ?? "allowed"}] ");
                        }

                        if (reason == null)
                        {
                            allowedLive++;
                        }
                    }

                    ownAllowed.Add($"{charId}={allowedLive}");

                    foreach (int hidden in HiddenDevIds)
                    {
                        string reason = CheckAllowedId(charId, hidden, rules, cfg, none, none);
                        if (reason == null)
                        {
                            failures++;
                            problems.Append($"char{charId}:hidden{hidden}-allowed ");
                        }
                    }

                    // Ids outside the live catalog and the hidden list (vaulted, dev-only, gaps)
                    // are rejected by default, except the owner's unlocked character secrets.
                    // This also catches cross-character leaks: if a secret is (wrongly) allowed
                    // for the wrong char, IsSecretAllowed(charId, id) is true there and the skip
                    // below would not hide the leak - so check the owner-only property explicitly.
                    foreach (int secretId in SecretAugmentsModule.GetAllowedSecretsForChar(charId))
                    {
                        if (CheckAllowedId(charId, secretId, rules, cfg, none, none) != null)
                        {
                            failures++;
                            problems.Append($"char{charId}:secret{secretId}-blocked ");
                        }

                        // Global vaulted ids (e.g. 359) are intentionally shared by every enabled char.
                        if (SecretAugmentsModule.IsGlobalVaulted(secretId))
                        {
                            continue;
                        }

                        for (int other = 0; other < 15; other++)
                        {
                            if (other != charId && SecretAugmentsModule.IsSecretAllowed(other, secretId))
                            {
                                failures++;
                                problems.Append($"char{other}:leaks-secret{secretId}-from{charId} ");
                            }
                        }
                    }

                    for (int id = 0; id <= 600; id++)
                    {
                        if (rules.AllLiveIds.Contains(id) || HiddenDevIds.Contains(id))
                        {
                            continue;
                        }

                        if (SecretAugmentsModule.IsSecretAllowed(charId, id))
                        {
                            continue;
                        }

                        if (CheckAllowedId(charId, id, rules, cfg, none, none) == null)
                        {
                            failures++;
                            problems.Append($"char{charId}:outsider{id}-allowed ");
                        }
                    }

                    // With allowHiddenDev=true, hidden ids must pass except known foreign owners.
                    var cfgHidden = new FiveAugmentsConfig { AllowHiddenDev = true };
                    foreach (int hidden in HiddenDevIds)
                    {
                        string reason = CheckAllowedId(charId, hidden, rules, cfgHidden, none, none);
                        bool foreignOwner = HiddenDevCharOwner.TryGetValue(hidden, out int owner) && owner != charId;
                        if ((reason == null) == foreignOwner)
                        {
                            failures++;
                            problems.Append($"char{charId}:hidden{hidden}(allow)={reason ?? "allowed"} ");
                        }
                    }

                    // With onlyCharacterAugments=false, live generic good ids must pass.
                    var cfgWithGeneric = new FiveAugmentsConfig { OnlyCharacterAugments = false };
                    foreach (int gid in rules.GenericIds)
                    {
                        string reason = CheckAllowedId(charId, gid, rules, cfgWithGeneric, none, none);
                        bool good = !DefaultBlockedGoodIds.Contains(gid) && !AlwaysBlockedBrokenIds.Contains(gid);
                        if ((reason == null) != good)
                        {
                            failures++;
                            problems.Append($"char{charId}:gen{gid}(allow)={reason ?? "allowed"} ");
                        }
                    }
                }

                if (failures == 0)
                {
                    MelonLogger.Msg(
                        $"[FiveAugments] SelfTest PASS: live={rules.AllLiveIds.Count} (generic={rules.GenericIds.Count}, chars={rules.CharIds.Count}), " +
                        $"hidden={HiddenDevIds.Count}, allowedLivePerChar=[{string.Join(",", ownAllowed)}].");
                }
                else
                {
                    MelonLogger.Error(
                        $"[FiveAugments] SelfTest FAIL ({failures}): {problems.ToString(0, Math.Min(problems.Length, 600))}");
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("RunSelfTest", ex);
            }
        }

        private static LiveRules _cachedLiveRules;

        private static LiveRules BuildLiveRules(AugmentManager manager)
        {
            if (_cachedLiveRules != null)
            {
                LogRepeatableIdsOnce(_cachedLiveRules);
                return _cachedLiveRules;
            }

            // IMPORTANT: do NOT read manager.genericAugmentIds / allAugmentIds here.
            // Other installed mods (BAPBAP Hidden Dev Arguments) append hidden/vaulted
            // ids into those manager arrays at runtime ("Injected N IDs into
            // genericAugmentIds"). Those arrays are therefore polluted and cannot be
            // used to decide what is a legitimate live augment. The static tables
            // below are the pristine catalog of the current build, captured from a
            // clean runtime dump: 64 generic + 96 character-specific = 160 live ids.
            var rules = new LiveRules();
            try
            {
                foreach (int id in StaticGenericIds)
                {
                    rules.GenericIds.Add(id);
                }

                foreach (KeyValuePair<int, int[]> kv in StaticCharIds)
                {
                    var set = new HashSet<int>();
                    foreach (int id in kv.Value)
                    {
                        set.Add(id);
                    }

                    if (set.Count > 0)
                    {
                        rules.CharIds[kv.Key] = set;
                    }
                }

                foreach (KeyValuePair<int, HashSet<int>> kv in rules.CharIds)
                {
                    foreach (int id in kv.Value)
                    {
                        rules.AllLiveIds.Add(id);
                    }
                }

                foreach (int id in rules.GenericIds)
                {
                    rules.AllLiveIds.Add(id);
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("BuildLiveRules", ex);
            }

            _cachedLiveRules = rules;
            LogRepeatableIdsOnce(rules);
            return rules;
        }

        internal static void LogRepeatablesNow()
        {
            BuildLiveRules(null);
        }

        private static bool _repeatableLogged;

        private static void LogRepeatableIdsOnce(LiveRules rules)
        {
            if (_repeatableLogged || rules == null)
            {
                return;
            }

            try
            {
                var repeatable = new List<int>();
                var singleStack = new List<int>();
                foreach (int id in rules.AllLiveIds)
                {
                    int maxLevel = GetConfiguredMaxLevel(id);
                    if (maxLevel > 1)
                    {
                        repeatable.Add(id);
                    }
                    else
                    {
                        singleStack.Add(id);
                    }
                }

                if (repeatable.Count == 0)
                {
                    return;
                }

                repeatable.Sort();
                singleStack.Sort();
                _repeatableLogged = true;
                MelonLogger.Msg($"[FiveAugments] Repeatable live augments (MaxLevel>1, {repeatable.Count}): {string.Join(",", repeatable)}");
                MelonLogger.Msg($"[FiveAugments] Single-level live augments (MaxLevel<=1, {singleStack.Count}): {string.Join(",", singleStack)}");
            }
            catch (Exception ex)
            {
                LogErrorOnce("LogRepeatableIdsOnce", ex);
            }
        }

        /// <summary>
        /// True when the user disabled this augment in the arena settings grid ("Customize Augments").
        /// Those ids live in AugmentManager.vaultedAugmentIds (only honoured while vaultAugmentsEnabled
        /// is true, exactly like the native IsAugmentVaulted/AddToPool check). The native pool
        /// builder already skips them, but ids injected afterwards by other mods (or pulled from our
        /// own catalog fallback) would otherwise bring blocked augments back.
        /// </summary>
        private static bool IsBlockedByUserVault(AugmentManager manager, int id)
        {
            if (manager == null)
            {
                return false;
            }

            try
            {
                if (!manager.vaultAugmentsEnabled)
                {
                    return false;
                }

                var vaulted = manager.vaultedAugmentIds;
                return vaulted != null && vaulted.Count > 0 && vaulted.Contains(id);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// True when the id is in the manager's pool blacklist (ids the game itself excluded while
        /// building the tailored pool because of dependency/tree rules).
        /// </summary>
        private static bool IsBlockedByPoolBlacklist(AugmentManager manager, int id)
        {
            if (manager == null)
            {
                return false;
            }

            try
            {
                var blacklist = manager.blacklist;
                return blacklist != null && blacklist.Count > 0 && blacklist.Contains(id);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Returns null when the id is allowed for this character, otherwise a short reason string.
        /// This covers the good-augment filter, hidden/dev filter, character compatibility,
        /// secret augments module (Sonic-style per-character unlocks) and the user's own pool
        /// selection (arena settings grid toggles stored as vaulted augments).
        /// </summary>
        private static string CheckAllowedId(
            int charId,
            int id,
            LiveRules rules,
            FiveAugmentsConfig cfg,
            HashSet<int> extraAllowed,
            HashSet<int> extraBlocked,
            AugmentManager manager = null)
        {
            if (id < 0)
            {
                return "invalid-id";
            }

            if (AlwaysBlockedBrokenIds.Contains(id))
            {
                return "broken-preview";
            }

            if (UltimateRecastFix.IsRuntimeBlocked(id))
            {
                return "recast-unusable";
            }

            if (NoDescriptionVaultedIds.Contains(id))
            {
                return "no-description";
            }

            if (extraBlocked.Contains(id))
            {
                return "config-blocked";
            }

            // Pool selection made by the player in the arena settings ("Customize Augments"):
            // augments toggled off (vaulted) and ids excluded by the game's own pool blacklist
            // must never come back through another mod's injection or our catalog fallback.
            if (manager != null)
            {
                if (IsBlockedByUserVault(manager, id))
                {
                    return "vaulted-by-user";
                }

                if (IsBlockedByPoolBlacklist(manager, id))
                {
                    return "pool-blacklist";
                }
            }

            // Native minor fallback fillers (389 Attack Speed, 390 Damage, 391 HP) are NOT part of the
            // live catalog: the game only appends them to the pool when it runs dry (pure native
            // fallback). They must stay usable so the pool/selection keeps them exactly like the
            // native algorithm does, instead of us stripping them and ending with -1/dropped slots.
            // Honoured only after the player's own vault/blacklist checks above, and only with a live
            // manager (the SelfTest / catalog probes pass manager == null and must keep rejecting them).
            if (manager != null && NativeMinorFillerIds.Contains(id))
            {
                return null;
            }

            bool isExtra = extraAllowed.Contains(id);
            bool isLive = rules.AllLiveIds.Contains(id);
            bool isHidden = HiddenDevIds.Contains(id);

            // ===== SECRET AUGMENTS MODULE CHECK (before catalog checks) =====
            // If SecretAugmentsModule allows this ID for this character, it's permitted
            // regardless of catalog status (vaulted/hidden), as long as not broken/blocked.
            if (SecretAugmentsModule.IsSecretAllowed(charId, id))
            {
                return null; // Secret augment explicitly allowed for this char
            }

            if (!isLive && !isHidden && !isExtra)
            {
                return "not-in-catalog";
            }

            if (isHidden && !isLive && !(cfg.AllowHiddenDev || isExtra))
            {
                return "hidden-dev";
            }

            if (cfg.OnlyCharacterAugments && rules.GenericIds.Contains(id) && !isExtra)
            {
                return "generic-blocked";
            }

            if (cfg.OnlyGoodAugments && isLive && DefaultBlockedGoodIds.Contains(id) && !isExtra)
            {
                return "weak-blocklist";
            }

            if (cfg.BlockIncompatibleCharacters)
            {
                bool isGeneric = rules.GenericIds.Contains(id);
                bool isOwnChar = rules.CharIds.TryGetValue(charId, out HashSet<int> own) && own.Contains(id);
                if (isGeneric || isOwnChar)
                {
                    return null;
                }

                if (!isLive)
                {
                    // Hidden or explicitly allowed id: only enforce a known character owner.
                    if (HiddenDevCharOwner.TryGetValue(id, out int owner) && owner != charId)
                    {
                        return "other-character";
                    }

                    return null;
                }

                // Live id, not generic and not in this character's list: it belongs to another character.
                return "other-character";
            }

            return null;
        }

        private static PlayerManager ResolvePlayer(PlayerManager player)
        {
            if (player != null)
            {
                return player;
            }

            try
            {
                return PlayerManager.LocalInstance;
            }
            catch
            {
                return null;
            }
        }

        private static string _lastPoolGuardSignature;

        /// <summary>
        /// Logs the pool-selection state (arena settings toggles) whenever it changes, so the
        /// runtime log shows exactly which ids the player blocked and that they are enforced.
        /// Only scans the id range when the cheap part of the signature changes, so the hot
        /// selection path pays almost nothing.
        /// </summary>
        private static void LogPoolGuardState(AugmentManager manager, string source)
        {
            try
            {
                if (manager == null)
                {
                    return;
                }

                bool enabled = manager.vaultAugmentsEnabled;
                var vaulted = manager.vaultedAugmentIds;
                int vaultCount = vaulted != null ? vaulted.Count : 0;
                int blacklistCount = 0;
                try
                {
                    var blacklist = manager.blacklist;
                    if (blacklist != null)
                    {
                        blacklistCount = blacklist.Count;
                    }
                }
                catch
                {
                }

                long managerPtr = 0;
                try
                {
                    managerPtr = manager.Pointer.ToInt64();
                }
                catch
                {
                }

                string baseSig = $"{managerPtr}|{enabled}|{vaultCount}|{blacklistCount}";
                if (baseSig == _lastPoolGuardSignature)
                {
                    return;
                }

                _lastPoolGuardSignature = baseSig;
                var ids = new List<int>();
                if (enabled && vaulted != null && vaultCount > 0)
                {
                    for (int id = 0; id <= 500; id++)
                    {
                        try
                        {
                            if (vaulted.Contains(id))
                            {
                                ids.Add(id);
                            }
                        }
                        catch
                        {
                            break;
                        }
                    }
                }

                MelonLogger.Msg(
                    $"[FiveAugments] Pool guard ({source}): vaultAugmentsEnabled={enabled}, " +
                    $"blockedByUser={vaultCount} [{string.Join(",", ids)}], poolBlacklist={blacklistCount}.");
            }
            catch (Exception ex)
            {
                LogErrorOnce("LogPoolGuardState", ex);
            }
        }

        // ------------------------------------------------------------------------------------
        // GetTailoredAugmentPool postfix: drop disallowed ids from the pool and cache the
        // surviving pool so selections can pick replacements from native-valid candidates.
        // ------------------------------------------------------------------------------------

        internal static void FilterTailoredPool(
            AugmentManager manager,
            Il2CppSystem.Collections.Generic.List<int> pool,
            AugmentManager.SelectionData.PoolType type,
            PlayerManager player)
        {
            try
            {
                if (manager == null || pool == null)
                {
                    return;
                }

                player = ResolvePlayer(player);
                if (player == null)
                {
                    return;
                }

                int charId = player.charId;
                FiveAugmentsConfig cfg = AugmentConfig.Current;
                HashSet<int> extraAllowed = AugmentConfig.ExtraAllowedSet;
                HashSet<int> extraBlocked = AugmentConfig.ExtraBlockedSet;
                LiveRules rules = BuildLiveRules(manager);
                HashSet<int> ownedIds = CollectOwnedIds(player);
                LogPoolGuardState(manager, $"pool char={charId} type={type}");

                // Make sure the 359 (Ultimate Recast) safety diagnostic and balance pass have run.
                UltimateRecastFix.RunDiagnosticOnce();
                AugmentBalancePatches.ApplyBalanceIfNeeded();
                IconAuditModule.TryAuditOnce();
                IconOverrideModule.ApplyIfNeeded();

                // ===== CHARACTER-ONLY SECRET AUGMENTS ("Sonic Mod" fork) =====
                // The native tailored pool never contains vaulted ids (InAll=false), so merely
                // whitelisting them in CheckAllowedId is not enough: they must be appended to
                // the pool the native roller actually reads. Only the owning character's own
                // catalog is appended, and only to the normal character/all pools.
                List<int> secretIds = SecretAugmentsModule.GetAllowedSecretsForChar(charId);
                if (secretIds.Count > 0)
                {
                    bool injectPool = type == AugmentManager.SelectionData.PoolType.Character ||
                                      type == AugmentManager.SelectionData.PoolType.All;

                    if (injectPool)
                    {
                        var existing = new HashSet<int>();
                        for (int i = 0; i < pool.Count; i++)
                        {
                            try
                            {
                                existing.Add(pool[i]);
                            }
                            catch
                            {
                            }
                        }

                        int addedSecrets = 0;
                        var addedIds = new List<int>();
                        foreach (int secretId in secretIds)
                        {
                            if (AlwaysBlockedBrokenIds.Contains(secretId) ||
                                UltimateRecastFix.IsRuntimeBlocked(secretId) ||
                                extraBlocked.Contains(secretId) ||
                                IsBlockedByUserVault(manager, secretId) ||
                                IsBlockedByPoolBlacklist(manager, secretId) ||
                                ownedIds.Contains(secretId) ||
                                IsBlockedByOwnedOrder(ownedIds, secretId, out _) ||
                                existing.Contains(secretId))
                            {
                                continue;
                            }

                            try
                            {
                                pool.Add(secretId);
                                existing.Add(secretId);
                                addedSecrets++;
                                addedIds.Add(secretId);
                            }
                            catch (Exception ex)
                            {
                                LogErrorOnce("FilterTailoredPool.AddSecret", ex);
                                break;
                            }
                        }

                        if (addedSecrets > 0 && _secretPoolLogs < 40)
                        {
                            _secretPoolLogs++;
                            MelonLogger.Msg(
                                $"[FiveAugments] Secret pool char={charId} ({SecretAugmentsModule.GetCharName(charId)}) " +
                                $"type={type}: +{addedSecrets} [{string.Join(",", addedIds)}] (pool={pool.Count})");
                        }
                    }
                    else if (SecretPoolTypesSeen.Add($"{charId}:{type}") && _secretPoolLogs < 40)
                    {
                        _secretPoolLogs++;
                        MelonLogger.Msg(
                            $"[FiveAugments] Secret pool char={charId} type={type}: skipped (not a normal pool; {secretIds.Count} unlocked)");
                    }
                }

                int before = pool.Count;
                var removed = new Dictionary<string, int>();
                var kept = new List<int>();
                var seen = new HashSet<int>();

                for (int i = before - 1; i >= 0; i--)
                {
                    int id;
                    try
                    {
                        id = pool[i];
                    }
                    catch
                    {
                        continue;
                    }

                    string reason = CheckAllowedId(charId, id, rules, cfg, extraAllowed, extraBlocked, manager);
                    if (reason == null)
                    {
                        if (ownedIds.Contains(id) && !CanRepeatOwnedAugment(manager, player, charId, id))
                        {
                            reason = "already-owned";
                        }
                        else if (IsBlockedByOwnedOrder(ownedIds, id, out int blockerId))
                        {
                            reason = $"order-blocked-by-{blockerId}";
                        }
                        else if (!seen.Add(id))
                        {
                            reason = "duplicate";
                        }
                    }

                    if (reason == null)
                    {
                        // Everything the game itself put in the pool (including native minor
                        // fallback fillers 389/390/391 when the pool ran dry) stays in the pool
                        // exactly like the native algorithm: no deferral, no reordering.
                        kept.Add(id);
                    }
                    else
                    {
                        removed[reason] = removed.TryGetValue(reason, out int c) ? c + 1 : 1;
                        try
                        {
                            pool.RemoveAt(i);
                        }
                        catch (Exception ex)
                        {
                            LogErrorOnce("FilterTailoredPool.RemoveAt", ex);
                        }
                    }
                }

                if (kept.Count > 0)
                {
                    AddToPoolCache(player, charId, kept);
                }

                if (removed.Count > 0 && _poolLogs < 12)
                {
                    _poolLogs++;
                    MelonLogger.Msg(
                        $"[FiveAugments] Tailored pool char={charId} type={type}: {before} -> {pool.Count} " +
                        $"(removed {FormatCounts(removed)})");
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("FilterTailoredPool", ex);
            }
        }

        private static void AddToPoolCache(PlayerManager player, int charId, List<int> ids)
        {
            try
            {
                long key = player.Pointer.ToInt64();
                DateTime now = DateTime.UtcNow;
                lock (PoolCacheGate)
                {
                    if (!PoolCache.TryGetValue(key, out PoolCacheEntry entry) ||
                        entry.CharId != charId ||
                        (now - entry.UpdatedUtc) > TimeSpan.FromSeconds(15))
                    {
                        entry = new PoolCacheEntry { CharId = charId };
                        PoolCache[key] = entry;
                    }

                    foreach (int id in ids)
                    {
                        entry.Ids.Add(id);
                    }

                    entry.UpdatedUtc = now;
                    if (PoolCache.Count > 64)
                    {
                        var stale = new List<long>();
                        foreach (KeyValuePair<long, PoolCacheEntry> kv in PoolCache)
                        {
                            if ((now - kv.Value.UpdatedUtc) > TimeSpan.FromSeconds(30))
                            {
                                stale.Add(kv.Key);
                            }
                        }

                        foreach (long k in stale)
                        {
                            PoolCache.Remove(k);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("AddToPoolCache", ex);
            }
        }

        private static List<int> GetCachedPoolIds(PlayerManager player, int charId)
        {
            var result = new List<int>();
            try
            {
                long key = player.Pointer.ToInt64();
                DateTime now = DateTime.UtcNow;
                lock (PoolCacheGate)
                {
                    if (PoolCache.TryGetValue(key, out PoolCacheEntry entry) &&
                        entry.CharId == charId &&
                        (now - entry.UpdatedUtc) <= TimeSpan.FromSeconds(30))
                    {
                        result.AddRange(entry.Ids);
                    }
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("GetCachedPoolIds", ex);
            }

            return result;
        }

        // ------------------------------------------------------------------------------------
        // Selection sanitization (called from GetAugmentSelection and GetRandAugmentSelection)
        // ------------------------------------------------------------------------------------

        internal static Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData> SanitizeSelection(
            AugmentManager manager,
            PlayerManager player,
            int tierId,
            Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData> ids,
            Il2CppStructArray<int> excludedIds,
            string source)
        {
            try
            {
                if (manager == null || ids == null || ids.Length == 0)
                {
                    return ids;
                }

                player = ResolvePlayer(player);
                if (player == null)
                {
                    WarnOnce("no-player", $"{source}: no player available; selection left untouched.");
                    return ids;
                }

                int charId = player.charId;
                FiveAugmentsConfig cfg = AugmentConfig.Current;
                HashSet<int> extraAllowed = AugmentConfig.ExtraAllowedSet;
                HashSet<int> extraBlocked = AugmentConfig.ExtraBlockedSet;
                LiveRules rules = BuildLiveRules(manager);
                LogPoolGuardState(manager, $"selection {source} char={charId}");
                var ctx = BuildPlayerContext(manager, player, charId, rules, cfg);
                var excluded = new HashSet<int>();
                if (excludedIds != null)
                {
                    for (int i = 0; i < excludedIds.Length; i++)
                    {
                        excluded.Add(excludedIds[i]);
                    }
                }

                int n = ids.Length;
                var seen = new HashSet<int>();
                var slotReasons = new string[n];
                var needSlots = new List<int>();

                for (int i = 0; i < n; i++)
                {
                    AugmentManager.AugmentSelection.AugmentData d = ids[i];
                    string reason = CheckAllowedId(charId, d.id, rules, cfg, extraAllowed, extraBlocked, manager);
                    if (reason == null)
                    {
                        if (excluded.Contains(d.id))
                        {
                            reason = "excluded";
                        }
                        else if (seen.Contains(d.id))
                        {
                            reason = "duplicate";
                        }
                        else if (!NativeMinorFillerIds.Contains(d.id) && !IsAvailableForPlayer(ctx, d.id, out string availReason))
                        {
                            // Native minor fillers (389-391) are pure fallback cards: the game appends
                            // them when the regular pool is dry, so they bypass the max-level/availability
                            // check here. Vault/blacklist checks above still apply, and the seen-set
                            // below still de-duplicates them so one selection never shows a filler twice.
                            reason = availReason ?? "unavailable";
                        }
                    }

                    if (reason == null)
                    {
                        seen.Add(d.id);
                    }
                    else
                    {
                        slotReasons[i] = reason;
                        needSlots.Add(i);
                    }
                }

                var changes = new List<string>();
                var dropSlots = new HashSet<int>();

                // Filler-last pass: native fillers (389/390/391) may only appear once every regular
                // augment for this character is exhausted. If the native roller slipped a filler in
                // while regular candidates were still available, swap it for a regular one (the
                // filler returns to the pool for a later draw).
                if (needSlots.Count < n)
                {
                    for (int i = 0; i < n; i++)
                    {
                        int id = ids[i].id;
                        if (!NativeMinorFillerIds.Contains(id) || !seen.Contains(id))
                        {
                            continue;
                        }

                        seen.Remove(id);
                        List<int> regular = BuildReplacementCandidates(ctx, seen, excluded, extraAllowed, extraBlocked, n);
                        if (regular.Count == 0)
                        {
                            seen.Add(id);
                            continue;
                        }

                        int pick = regular[Rng.Next(regular.Count)];
                        int tier = ids[i].tier < 0 ? 0 : ids[i].tier;
                        int nextLevel = ctx.OwnedLevels.TryGetValue(pick, out int curLevel) ? Math.Min(curLevel + 1, byte.MaxValue) : 0;
                        ids[i] = new AugmentManager.AugmentSelection.AugmentData(pick, nextLevel, tier);
                        seen.Add(pick);
                        changes.Add($"slot {i}: filler {id} -> {pick}/L{nextLevel} (regular-first, tier={tier})");
                    }
                }

                if (needSlots.Count > 0)
                {
                    // Regular candidates first; native fillers only when no regular candidate is left.
                    List<int> candidates = BuildReplacementCandidates(ctx, seen, excluded, extraAllowed, extraBlocked, needSlots.Count);
                    foreach (int slot in needSlots)
                    {
                        int pick = -1;
                        if (candidates.Count > 0)
                        {
                            int pickIndex = Rng.Next(candidates.Count);
                            pick = candidates[pickIndex];
                            candidates[pickIndex] = candidates[candidates.Count - 1];
                            candidates.RemoveAt(candidates.Count - 1);
                        }
                        else
                        {
                            List<int> fillers = BuildFillerCandidates(ctx, seen, excluded, extraAllowed, extraBlocked);
                            if (fillers.Count > 0)
                            {
                                pick = fillers[Rng.Next(fillers.Count)];
                            }
                        }

                        if (pick < 0)
                        {
                            // Never leave an invalid, duplicate, already-owned, or foreign-character card
                            // on screen when the pool runs dry. Drop the slot instead so the UI shows only
                            // valid unique options for this character.
                            dropSlots.Add(slot);
                            WarnOnce(
                                $"drop-slot-{charId}",
                                $"{source}: dropped slot {slot} (id={ids[slot].id}, reason={slotReasons[slot]}) char={charId} (no valid replacement left).");
                            changes.Add($"slot {slot}: {ids[slot].id} DROPPED (no replacement, {slotReasons[slot]})");
                            continue;
                        }

                        AugmentManager.AugmentSelection.AugmentData oldData = ids[slot];
                        int tier = oldData.tier;
                        if (tier < 0)
                        {
                            tier = 0;
                        }

                        int nextLevel = ctx.OwnedLevels.TryGetValue(pick, out int curLevel) ? Math.Min(curLevel + 1, byte.MaxValue) : 0;
                        bool fillerPick = NativeMinorFillerIds.Contains(pick);
                        ids[slot] = new AugmentManager.AugmentSelection.AugmentData(pick, nextLevel, tier);
                        seen.Add(pick);
                        changes.Add($"slot {slot}: {oldData.id} -> {pick}/L{nextLevel} ({(fillerPick ? "filler" : "regular")}, {slotReasons[slot]}, tier={tier})");
                    }
                }

                Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData> finalIds = ids;
                if (dropSlots.Count > 0)
                {
                    int keepCount = n - dropSlots.Count;
                    var shrunk = new Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData>(keepCount);
                    int dst = 0;
                    for (int i = 0; i < n; i++)
                    {
                        if (!dropSlots.Contains(i))
                        {
                            shrunk[dst++] = ids[i];
                        }
                    }

                    finalIds = shrunk;
                }

                // Multiplayer guard: if fewer than ChoiceCount slots survived (e.g. a host/other path
                // sent only 3 or 4 options), pad up to ChoiceCount with valid unique candidates.
                if (finalIds.Length < FiveAugmentsMod.ChoiceCount)
                {
                    int missing = FiveAugmentsMod.ChoiceCount - finalIds.Length;
                    List<int> extras = BuildReplacementCandidates(ctx, seen, excluded, extraAllowed, extraBlocked, missing);
                    List<int> fillerExtras = extras.Count < missing
                        ? BuildFillerCandidates(ctx, seen, excluded, extraAllowed, extraBlocked)
                        : new List<int>();
                    if (extras.Count + fillerExtras.Count > 0)
                    {
                        int defaultTier = finalIds.Length > 0 && finalIds[0].tier >= 0 ? finalIds[0].tier : 0;
                        int addCount = Math.Min(missing, extras.Count + fillerExtras.Count);
                        var padded = new Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData>(finalIds.Length + addCount);
                        for (int i = 0; i < finalIds.Length; i++)
                        {
                            padded[i] = finalIds[i];
                        }

                        for (int i = 0; i < addCount; i++)
                        {
                            // Regular candidates first; native fillers only after those run out.
                            List<int> padSource = extras.Count > 0 ? extras : fillerExtras;
                            int pickIndex = Rng.Next(padSource.Count);
                            int pick = padSource[pickIndex];
                            padSource[pickIndex] = padSource[padSource.Count - 1];
                            padSource.RemoveAt(padSource.Count - 1);
                            int nextLevel = ctx.OwnedLevels.TryGetValue(pick, out int curLevel) ? Math.Min(curLevel + 1, byte.MaxValue) : 0;
                            padded[finalIds.Length + i] = new AugmentManager.AugmentSelection.AugmentData(pick, nextLevel, defaultTier);
                            seen.Add(pick);
                            bool fillerPick = NativeMinorFillerIds.Contains(pick);
                            changes.Add($"pad slot {finalIds.Length + i}: +{pick}/L{nextLevel} ({(fillerPick ? "filler" : "regular")}, tier={defaultTier})");
                        }

                        finalIds = padded;
                    }
                    else
                    {
                        WarnOnce(
                            $"short-sel-{charId}",
                            $"{source}: selection has {finalIds.Length}/{FiveAugmentsMod.ChoiceCount} options for char={charId} (no extra valid candidates left).");
                    }
                }

                if (changes.Count > 0)
                {
                    if (_changeLogs < 40)
                    {
                        _changeLogs++;
                        MelonLogger.Msg(
                            $"[FiveAugments] Selection sanitized ({source}, char={charId}, tierParam={tierId}): " +
                            $"{string.Join("; ", changes)} => [{FormatSelection(finalIds)}]");
                    }
                }
                else if (source == "GetRandAugmentSelection" && _okLogs < 8)
                {
                    _okLogs++;
                    MelonLogger.Msg(
                        $"[FiveAugments] Selection OK ({source}, char={charId}, tierParam={tierId}): [{FormatSelection(finalIds)}]");
                }

                return finalIds;
            }
            catch (Exception ex)
            {
                LogErrorOnce($"SanitizeSelection.{source}", ex);
                return ids;
            }
        }

        private static List<int> BuildReplacementCandidates(
            PlayerContext ctx,
            HashSet<int> alreadySelected,
            HashSet<int> excluded,
            HashSet<int> extraAllowed,
            HashSet<int> extraBlocked,
            int wanted)
        {
            var result = new List<int>();
            var minorFallback = new List<int>();
            var added = new HashSet<int>();
            var rules = ctx.Rules;
            var cfg = ctx.Config;

            void AddOne(int id)
            {
                if (!CanUseAsReplacement(ctx, id, alreadySelected, excluded, added, extraAllowed, extraBlocked))
                {
                    return;
                }

                added.Add(id);
                if (NativeMinorFillerIds.Contains(id))
                {
                    minorFallback.Add(id);
                }
                else
                {
                    result.Add(id);
                }
            }

            // 1. Candidates observed in the filtered native tailored pool for this player.
            foreach (int id in GetCachedPoolIds(ctx.Player, ctx.CharId))
            {
                AddOne(id);
            }

            if (result.Count >= wanted)
            {
                return result;
            }

            // 2. Fallback: enumerate the allowed catalog for this character.
            if (!cfg.OnlyCharacterAugments)
            {
                AddCatalogCandidates(ctx, rules.GenericIds, alreadySelected, excluded, added, result, minorFallback, extraAllowed, extraBlocked);
            }
            if (cfg.BlockIncompatibleCharacters)
            {
                if (rules.CharIds.TryGetValue(ctx.CharId, out HashSet<int> own))
                {
                    AddCatalogCandidates(ctx, own, alreadySelected, excluded, added, result, minorFallback, extraAllowed, extraBlocked);
                }
            }
            else
            {
                foreach (KeyValuePair<int, HashSet<int>> kv in rules.CharIds)
                {
                    AddCatalogCandidates(ctx, kv.Value, alreadySelected, excluded, added, result, minorFallback, extraAllowed, extraBlocked);
                }
            }

            if (cfg.AllowHiddenDev)
            {
                AddCatalogCandidates(ctx, HiddenDevIds, alreadySelected, excluded, added, result, minorFallback, extraAllowed, extraBlocked);
            }

            // Character-only secrets unlocked by the Sonic-style module for this exact char.
            AddCatalogCandidates(
                ctx,
                SecretAugmentsModule.GetAllowedSecretsForChar(ctx.CharId),
                alreadySelected,
                excluded,
                added,
                result,
                minorFallback,
                extraAllowed,
                extraBlocked);

            AddCatalogCandidates(ctx, extraAllowed, alreadySelected, excluded, added, result, minorFallback, extraAllowed, extraBlocked);

            // Only use native minor fallback fillers (389-391) as a last resort when fewer than wanted remain.
            if (result.Count < wanted && minorFallback.Count > 0)
            {
                result.AddRange(minorFallback);
            }

            return result;
        }

        private static void AddCatalogCandidates(
            PlayerContext ctx,
            IEnumerable<int> source,
            HashSet<int> alreadySelected,
            HashSet<int> excluded,
            HashSet<int> added,
            List<int> result,
            List<int> minorFallback,
            HashSet<int> extraAllowed,
            HashSet<int> extraBlocked)
        {
            if (source == null)
            {
                return;
            }

            foreach (int id in source)
            {
                if (CanUseAsReplacement(ctx, id, alreadySelected, excluded, added, extraAllowed, extraBlocked))
                {
                    added.Add(id);
                    if (NativeMinorFillerIds.Contains(id))
                    {
                        minorFallback.Add(id);
                    }
                    else
                    {
                        result.Add(id);
                    }
                }
            }
        }

        private static bool CanUseAsReplacement(
            PlayerContext ctx,
            int id,
            HashSet<int> alreadySelected,
            HashSet<int> excluded,
            HashSet<int> added,
            HashSet<int> extraAllowed,
            HashSet<int> extraBlocked)
        {
            // Native minor fillers are handled exclusively by BuildFillerCandidates: regular
            // candidate lists must never contain them so fillers only show up after the regular
            // pool is exhausted.
            if (NativeMinorFillerIds.Contains(id))
            {
                return false;
            }

            if (alreadySelected.Contains(id) || excluded.Contains(id) || added.Contains(id))
            {
                return false;
            }

            if (CheckAllowedId(ctx.CharId, id, ctx.Rules, ctx.Config, extraAllowed, extraBlocked, ctx.Manager) != null)
            {
                return false;
            }

            return IsAvailableForPlayer(ctx, id, out _);
        }

        /// <summary>
        /// Native minor fallback fillers (389/390/391) that may still be shown, in random order.
        /// They are never "owned" in a blocking sense (the game hands them out repeatedly once
        /// everything else is maxed), so only the player's vault/blacklist rules and the
        /// per-selection uniqueness set are checked here.
        /// </summary>
        private static List<int> BuildFillerCandidates(
            PlayerContext ctx,
            HashSet<int> alreadySelected,
            HashSet<int> excluded,
            HashSet<int> extraAllowed,
            HashSet<int> extraBlocked)
        {
            var result = new List<int>();
            if (ctx.Manager == null)
            {
                return result;
            }

            var added = new HashSet<int>();
            foreach (int id in NativeMinorFillerIds)
            {
                if (alreadySelected.Contains(id) || excluded.Contains(id) || !added.Add(id))
                {
                    continue;
                }

                if (CheckAllowedId(ctx.CharId, id, ctx.Rules, ctx.Config, extraAllowed, extraBlocked, ctx.Manager) != null)
                {
                    continue;
                }

                result.Add(id);
            }

            return result;
        }

        // ------------------------------------------------------------------------------------
        // Availability checks (owned / dependencies / trees), mirroring the game rules.
        // ------------------------------------------------------------------------------------

        internal static HashSet<int> CollectOwnedIds(PlayerManager player)
        {
            var result = new HashSet<int>();
            foreach (KeyValuePair<int, int> kv in CollectOwnedLevels(player))
            {
                result.Add(kv.Key);
            }

            return result;
        }

        internal static Dictionary<int, int> CollectOwnedLevels(PlayerManager player)
        {
            var result = new Dictionary<int, int>();
            if (player == null)
            {
                return result;
            }

            try
            {
                PlayerAugments playerAugments = player.playerAugments;
                if (playerAugments != null)
                {
                    Il2CppSystem.Collections.Generic.List<PlayerAugments.AugmentData> owned = playerAugments.augments;
                    if (owned != null)
                    {
                        int count = owned.Count;
                        for (int i = 0; i < count; i++)
                        {
                            try
                            {
                                PlayerAugments.AugmentData d = owned[i];
                                int lvl = d.levelId;
                                if (!result.TryGetValue(d.augmentId, out int existing) || lvl > existing)
                                {
                                    result[d.augmentId] = lvl;
                                }
                            }
                            catch
                            {
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("CollectOwnedLevels", ex);
            }

            return result;
        }

        private static PlayerContext BuildPlayerContext(
            AugmentManager manager,
            PlayerManager player,
            int charId,
            LiveRules rules,
            FiveAugmentsConfig cfg)
        {
            var ctx = new PlayerContext
            {
                Manager = manager,
                Player = player,
                CharId = charId,
                Rules = rules,
                Config = cfg,
            };

            foreach (KeyValuePair<int, int> kv in CollectOwnedLevels(player))
            {
                ctx.OwnedIds.Add(kv.Key);
                ctx.OwnedLevels[kv.Key] = kv.Value;
            }

            try
            {
                ctx.CharDeps = new Dictionary<int, List<AugmentManager.DependencyAugment>>();
                Il2CppReferenceArray<AugmentManager.DependencyAugmentArray> charAugments = null;
                try
                {
                    charAugments = manager.charAugments;
                }
                catch
                {
                }

                if (charAugments != null)
                {
                    if (charId >= 0 && charId < charAugments.Length)
                    {
                        AugmentManager.DependencyAugmentArray arr = charAugments[charId];
                        if (arr != null)
                        {
                            AddDeps(ctx.CharDeps, arr.augments);
                        }
                    }
                }

                Il2CppReferenceArray<AugmentManager.DependencyAugmentArray> charAugmentsProp = null;
                try
                {
                    charAugmentsProp = manager.CharAugments;
                }
                catch
                {
                }

                if (charAugmentsProp != null && charId >= 0 && charId < charAugmentsProp.Length)
                {
                    AugmentManager.DependencyAugmentArray arr = charAugmentsProp[charId];
                    if (arr != null)
                    {
                        AddDeps(ctx.CharDeps, arr.augments);
                    }
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("BuildPlayerContext.CharDeps", ex);
            }

            try
            {
                ctx.GlobalDeps = new Dictionary<int, List<AugmentManager.DependencyAugment>>();
                Il2CppReferenceArray<AugmentManager.DependencyAugmentGroup> groups = manager.dependencyAugments;
                if (groups != null)
                {
                    for (int i = 0; i < groups.Length; i++)
                    {
                        AugmentManager.DependencyAugmentGroup group = groups[i];
                        if (group != null)
                        {
                            AddDeps(ctx.GlobalDeps, group.augments);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("BuildPlayerContext.GlobalDeps", ex);
            }

            try
            {
                ctx.TreeRoots = new Dictionary<int, List<AugmentManager.AugmentTree>>();
                AddTrees(ctx.TreeRoots, manager.startingAugmentTrees);
                AddTrees(ctx.TreeRoots, manager.augmentTrees);
                AddTrees(ctx.TreeRoots, manager.wildCardAugmentTrees);
                AddTrees(ctx.TreeRoots, manager.wildCardRareAugmentTrees);
            }
            catch (Exception ex)
            {
                LogErrorOnce("BuildPlayerContext.Trees", ex);
            }

            return ctx;
        }

        private static void AddDeps(Dictionary<int, List<AugmentManager.DependencyAugment>> map, Il2CppReferenceArray<AugmentManager.DependencyAugment> arr)
        {
            if (map == null || arr == null)
            {
                return;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                AugmentManager.DependencyAugment d = null;
                try
                {
                    d = arr[i];
                }
                catch
                {
                }

                if (d == null)
                {
                    continue;
                }

                int id = -1;
                try
                {
                    PassiveSO p = d.augment;
                    if (p != null)
                    {
                        id = p.id;
                    }
                }
                catch
                {
                }

                if (id < 0)
                {
                    continue;
                }

                if (!map.TryGetValue(id, out List<AugmentManager.DependencyAugment> list))
                {
                    list = new List<AugmentManager.DependencyAugment>();
                    map[id] = list;
                }

                list.Add(d);
            }
        }

        private static void AddTrees(
            Dictionary<int, List<AugmentManager.AugmentTree>> map,
            Il2CppReferenceArray<AugmentManager.AugmentTree> trees)
        {
            if (map == null || trees == null)
            {
                return;
            }

            for (int i = 0; i < trees.Length; i++)
            {
                AugmentManager.AugmentTree tree = null;
                try
                {
                    tree = trees[i];
                }
                catch
                {
                }

                if (tree == null)
                {
                    continue;
                }

                int id = -1;
                try
                {
                    PassiveSO p = tree.augment;
                    if (p != null)
                    {
                        id = p.id;
                    }
                }
                catch
                {
                }

                if (id < 0)
                {
                    continue;
                }

                if (!map.TryGetValue(id, out List<AugmentManager.AugmentTree> list))
                {
                    list = new List<AugmentManager.AugmentTree>();
                    map[id] = list;
                }

                list.Add(tree);
            }
        }

        private static bool IsAvailableForPlayer(PlayerContext ctx, int id, out string reason)
        {
            reason = null;
            if (ctx.OwnedIds.Contains(id))
            {
                int ownedLevel = ctx.OwnedLevels.TryGetValue(id, out int lvl) ? lvl : 0;
                if (!CanRepeatOwnedAugment(ctx.Manager, ctx.Player, ctx.CharId, id, ownedLevel))
                {
                    reason = "already-owned";
                    return false;
                }
            }

            if (IsBlockedByOwnedOrder(ctx.OwnedIds, id, out int blockerId))
            {
                reason = $"order-blocked-by-{blockerId}";
                return false;
            }

            if (ctx.CharDeps != null && ctx.CharDeps.TryGetValue(id, out List<AugmentManager.DependencyAugment> deps) && deps != null)
            {
                for (int i = 0; i < deps.Count; i++)
                {
                    if (!DependencyAvailable(ctx, deps[i], out reason))
                    {
                        return false;
                    }
                }
            }

            if (ctx.GlobalDeps != null && ctx.GlobalDeps.TryGetValue(id, out List<AugmentManager.DependencyAugment> globalDeps) && globalDeps != null)
            {
                for (int i = 0; i < globalDeps.Count; i++)
                {
                    if (!DependencyAvailable(ctx, globalDeps[i], out reason))
                    {
                        return false;
                    }
                }
            }

            if (ctx.TreeRoots != null && ctx.TreeRoots.TryGetValue(id, out List<AugmentManager.AugmentTree> trees) && trees != null)
            {
                for (int i = 0; i < trees.Count; i++)
                {
                    if (!TreeAvailable(ctx, trees[i], out reason))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool DependencyAvailable(PlayerContext ctx, AugmentManager.DependencyAugment d, out string reason)
        {
            reason = null;
            if (d == null)
            {
                return true;
            }

            // Character requirements / blacklists.
            try
            {
                if (!CharacterListAllows(d.requiredCharacters, ctx.CharId, required: true))
                {
                    reason = "dependency-char-requirement";
                    return false;
                }

                if (!CharacterListAllows(d.blacklistedCharacters, ctx.CharId, required: false))
                {
                    reason = "dependency-char-blacklist";
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("DependencyAvailable.Chars", ex);
            }

            try
            {
                if (!AllOwned(ctx, d.requiredAugments, out reason))
                {
                    return false;
                }

                if (!AnyOwned(ctx, d.anyRequiredAugments, out reason))
                {
                    return false;
                }

                if (!NoneOwned(ctx, d.incompatibleAugments, out reason))
                {
                    return false;
                }

                if (!NoneOwned(ctx, d.blacklistedAugments, out reason))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("DependencyAvailable.Lists", ex);
            }

            return true;
        }

        private static bool CharacterListAllows(
            Il2CppStructArray<UICharactersConfiguration.CharIdWrapper> list,
            int charId,
            bool required)
        {
            if (list == null || list.Length == 0)
            {
                return true;
            }

            bool contains = false;
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i].charId == charId)
                {
                    contains = true;
                    break;
                }
            }

            return required ? contains : !contains;
        }

        private static bool AllOwned(PlayerContext ctx, Il2CppReferenceArray<PassiveSO> arr, out string reason)
        {
            reason = null;
            if (arr == null || arr.Length == 0)
            {
                return true;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                PassiveSO p = arr[i];
                if (p == null)
                {
                    continue;
                }

                int id = p.id;
                if (!ctx.OwnedIds.Contains(id))
                {
                    reason = $"missing-required({id})";
                    return false;
                }
            }

            return true;
        }

        private static bool AnyOwned(PlayerContext ctx, Il2CppReferenceArray<PassiveSO> arr, out string reason)
        {
            reason = null;
            if (arr == null || arr.Length == 0)
            {
                return true;
            }

            bool any = false;
            for (int i = 0; i < arr.Length; i++)
            {
                PassiveSO p = arr[i];
                if (p != null && ctx.OwnedIds.Contains(p.id))
                {
                    any = true;
                    break;
                }
            }

            if (!any)
            {
                reason = "missing-any-required";
                return false;
            }

            return true;
        }

        private static bool NoneOwned(PlayerContext ctx, Il2CppReferenceArray<PassiveSO> arr, out string reason)
        {
            reason = null;
            if (arr == null || arr.Length == 0)
            {
                return true;
            }

            for (int i = 0; i < arr.Length; i++)
            {
                PassiveSO p = arr[i];
                if (p != null)
                {
                    int id = p.id;
                    if (ctx.OwnedIds.Contains(id))
                    {
                        reason = $"owns-conflict({id})";
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool TreeAvailable(PlayerContext ctx, AugmentManager.AugmentTree tree, out string reason)
        {
            reason = null;
            if (tree == null)
            {
                return true;
            }

            try
            {
                if (!CharacterListAllows(tree.requiredCharacters, ctx.CharId, required: true))
                {
                    reason = "tree-char-requirement";
                    return false;
                }

                if (!CharacterListAllows(tree.blacklistedCharacters, ctx.CharId, required: false))
                {
                    reason = "tree-char-blacklist";
                    return false;
                }

                if (!NoneOwned(ctx, tree.incompatibleAugments, out reason))
                {
                    return false;
                }

                if (!NoneOwned(ctx, tree.blacklistedAugments, out reason))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("TreeAvailable", ex);
            }

            return true;
        }

        // ------------------------------------------------------------------------------------
        // Formatting / logging helpers
        // ------------------------------------------------------------------------------------

        private static string FormatCounts(Dictionary<string, int> counts)
        {
            var sb = new StringBuilder();
            foreach (KeyValuePair<string, int> kv in counts)
            {
                if (sb.Length > 0)
                {
                    sb.Append(", ");
                }

                sb.Append(kv.Key).Append('=').Append(kv.Value);
            }

            return sb.ToString();
        }

        private static string FormatSelection(Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData> ids)
        {
            var sb = new StringBuilder();
            if (ids == null)
            {
                return string.Empty;
            }

            for (int i = 0; i < ids.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }

                AugmentManager.AugmentSelection.AugmentData d = ids[i];
                sb.Append(d.id).Append("/L").Append(d.levelId).Append("/T").Append(d.tier);
            }

            return sb.ToString();
        }

        internal static void ReportCardInitFailure(
            AugmentManager.AugmentSelection.AugmentData data,
            UIAugmentElement element,
            Exception ex)
        {
            try
            {
                string key = "card-init:" + data.id;
                int count;
                lock (ErrorGate)
                {
                    ErrorCounts.TryGetValue(key, out count);
                    if (count >= 3)
                    {
                        return;
                    }

                    ErrorCounts[key] = count + 1;
                }

                string elementName = "<null>";
                try
                {
                    if (element != null)
                    {
                        elementName = element.name;
                    }
                }
                catch
                {
                }

                MelonLogger.Warning(
                    $"[FiveAugments] InitializeAugment failed for id={data.id} level={data.levelId} tier={data.tier} " +
                    $"(element={elementName}): {ex.GetType().Name}: {ex.Message}; exception suppressed so the remaining cards still load.");
            }
            catch
            {
            }
        }

        private static void WarnOnce(string key, string message)
        {
            int count;
            lock (ErrorGate)
            {
                ErrorCounts.TryGetValue("warn:" + key, out count);
                if (count >= 5)
                {
                    return;
                }

                ErrorCounts["warn:" + key] = count + 1;
            }

            MelonLogger.Warning($"[FiveAugments] {message}");
        }

        private static void LogErrorOnce(string key, Exception ex)
        {
            int count;
            lock (ErrorGate)
            {
                ErrorCounts.TryGetValue("err:" + key, out count);
                if (count >= 5)
                {
                    return;
                }

                ErrorCounts["err:" + key] = count + 1;
            }

            MelonLogger.Error($"[FiveAugments] {key} failed: {ex.GetType().Name}: {ex.Message}");
        }
    }
}
