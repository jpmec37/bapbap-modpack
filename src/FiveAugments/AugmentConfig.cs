using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using MelonLoader;
using MelonLoader.Utils;

namespace FiveAugments
{
    /// <summary>
    /// User-editable settings stored in BAPBAP\UserData\FiveAugments.json.
    /// The file is created with defaults on first run.
    /// </summary>
    internal sealed class FiveAugmentsConfig
    {
        /// <summary>Only offer "good" augments (hides the curated weak/trap generic augments).</summary>
        public bool OnlyGoodAugments { get; set; } = true;

        /// <summary>Block augments that belong to another character (keeps only generic + own character augments).</summary>
        public bool BlockIncompatibleCharacters { get; set; } = true;

        /// <summary>Block ALL generic augments (even live ones), leaving only character-specific live + vaulted augments.</summary>
        public bool OnlyCharacterAugments { get; set; } = false;

        /// <summary>Allow hidden/dev augments (ShowUI=false) when they are present in the candidate pool.</summary>
        public bool AllowHiddenDev { get; set; } = false;

        /// <summary>IDs removed from the default weak blocklist (and allowed even if outside the normal active pool).</summary>
        public int[] ExtraAllowedIds { get; set; } = Array.Empty<int>();

        /// <summary>Additional IDs that must never be offered.</summary>
        public int[] ExtraBlockedIds { get; set; } = Array.Empty<int>();

        /// <summary>Nerf: how many ultimates Sofia's Combustion (123) allows per charge (default 2).</summary>
        public int CombustionMaxCasts { get; set; } = 2;

        /// <summary>Nerf: base countdown in seconds between those ultimates (scaled by cooldown reduction, floor 1s; default 3).</summary>
        public float CombustionCountdownSeconds { get; set; } = 3f;

        /// <summary>Secret Augments Module config (Sonic-style per-character unlocks).</summary>
        [JsonPropertyName("secretAugments")]
        public SecretAugmentsConfig SecretAugments { get; set; } = new SecretAugmentsConfig();
    }

    internal static class AugmentConfig
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };

        internal static FiveAugmentsConfig Current { get; private set; } = new FiveAugmentsConfig();
        internal static string ConfigPath { get; private set; } = string.Empty;
        internal static HashSet<int> ExtraAllowedSet { get; private set; } = new HashSet<int>();
        internal static HashSet<int> ExtraBlockedSet { get; private set; } = new HashSet<int>();

        internal static void Load()
        {
            try
            {
                ConfigPath = ResolvePath();
                FiveAugmentsConfig cfg;
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    cfg = JsonSerializer.Deserialize<FiveAugmentsConfig>(json, JsonOptions) ?? new FiveAugmentsConfig();
                }
                else
                {
                    cfg = new FiveAugmentsConfig();
                    string dir = Path.GetDirectoryName(ConfigPath);
                    if (!string.IsNullOrEmpty(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    File.WriteAllText(ConfigPath, JsonSerializer.Serialize(cfg, JsonOptions));
                    MelonLogger.Msg($"[FiveAugments] Config created: {ConfigPath}");
                }

                cfg.ExtraAllowedIds ??= Array.Empty<int>();
                cfg.ExtraBlockedIds ??= Array.Empty<int>();
                cfg.SecretAugments ??= new SecretAugmentsConfig();
                cfg.SecretAugments.EnsureDefaults();
                Current = cfg;
                ExtraAllowedSet = new HashSet<int>(cfg.ExtraAllowedIds);
                ExtraBlockedSet = new HashSet<int>(cfg.ExtraBlockedIds);

                // Initialize Character Secret Augments ("Sonic Mod" fork)
                SecretAugmentsModule.Initialize(cfg.SecretAugments);

                MelonLogger.Msg(
                    $"[FiveAugments] Config: {ConfigPath} (onlyGoodAugments={cfg.OnlyGoodAugments}, " +
                    $"blockIncompatibleCharacters={cfg.BlockIncompatibleCharacters}, onlyCharacterAugments={cfg.OnlyCharacterAugments}, " +
                    $"allowHiddenDev={cfg.AllowHiddenDev}, " +
                    $"extraAllowed={cfg.ExtraAllowedIds.Length}, extraBlocked={cfg.ExtraBlockedIds.Length}, " +
                    $"sofiaCombustionMaxCasts={cfg.CombustionMaxCasts}, sofiaCombustionCountdown={cfg.CombustionCountdownSeconds:0.#}s)");
            }
            catch (Exception ex)
            {
                Current = new FiveAugmentsConfig();
                Current.SecretAugments ??= new SecretAugmentsConfig();
                Current.SecretAugments.EnsureDefaults();
                ExtraAllowedSet = new HashSet<int>();
                ExtraBlockedSet = new HashSet<int>();
                SecretAugmentsModule.Initialize(Current.SecretAugments);
                MelonLogger.Error($"[FiveAugments] Config load failed ({ConfigPath}): {ex.GetType().Name}: {ex.Message}. Using defaults.");
            }
        }

        private static string ResolvePath()
        {
            string dir = null;
            try
            {
                dir = MelonEnvironment.UserDataDirectory;
            }
            catch
            {
            }

            if (string.IsNullOrEmpty(dir))
            {
                try
                {
                    dir = Path.Combine(MelonEnvironment.GameRootDirectory, "UserData");
                }
                catch
                {
                }
            }

            if (string.IsNullOrEmpty(dir))
            {
                dir = Path.Combine(AppContext.BaseDirectory, "UserData");
            }

            return Path.Combine(dir, "FiveAugments.json");
        }
    }
}
