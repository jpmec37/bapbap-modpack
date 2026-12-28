using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using MelonLoader;
using UnityEngine;

namespace BlackHpNumbers
{
    public sealed class BlackHpConfigData
    {
        /// <summary>Order from bottom to top: "bar-hp-name" (default) or "bar-name-hp".</summary>
        [JsonPropertyName("layout")]
        public string Layout { get; set; } = "bar-hp-name";

        /// <summary>"HpOverMax" (1200/1500), "HpOnly" (1200), or "HpAndPercent" (1200 (80%)).</summary>
        [JsonPropertyName("format")]
        public string Format { get; set; } = "HpOverMax";

        [JsonPropertyName("textColor")]
        public string TextColor { get; set; } = "#000000";

        [JsonPropertyName("shieldColor")]
        public string ShieldColor { get; set; } = "#002B80";

        [JsonPropertyName("outlineColor")]
        public string OutlineColor { get; set; } = "#FFFFFF";

        [JsonPropertyName("outlineEnabled")]
        public bool OutlineEnabled { get; set; } = true;

        [JsonPropertyName("outlineThickness")]
        public float OutlineThickness { get; set; } = 0.8f;

        [JsonPropertyName("fontSize")]
        public float FontSize { get; set; } = 11f;

        [JsonPropertyName("hpOffsetY")]
        public float HpOffsetY { get; set; } = -12f;

        [JsonPropertyName("nameLiftY")]
        public float NameLiftY { get; set; } = 15f;

        /// <summary>"brackets" ([300]), "parens" ((300)), or "plus" (+300).</summary>
        [JsonPropertyName("shieldStyle")]
        public string ShieldStyle { get; set; } = "brackets";

        [JsonPropertyName("showShield")]
        public bool ShowShield { get; set; } = true;

        [JsonPropertyName("showForAllBars")]
        public bool ShowForAllBars { get; set; } = true;

        [JsonPropertyName("hideWhenBarHidden")]
        public bool HideWhenBarHidden { get; set; } = true;
    }

    internal static class BlackHpConfig
    {
        private static readonly string ConfigDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
        private static readonly string ConfigPath = Path.Combine(ConfigDir, "BlackHpNumbers.json");

        public static BlackHpConfigData Current { get; private set; } = new BlackHpConfigData();
        public static Color TextColor { get; private set; } = Color.black;
        public static Color OutlineColor { get; private set; } = Color.white;

        public static void Load()
        {
            try
            {
                Directory.CreateDirectory(ConfigDir);
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    BlackHpConfigData parsed = JsonSerializer.Deserialize<BlackHpConfigData>(json);
                    if (parsed != null)
                    {
                        Current = parsed;
                    }
                }
                else
                {
                    Current = new BlackHpConfigData();
                    Save();
                }

                TextColor = ParseColor(Current.TextColor, Color.black);
                OutlineColor = ParseColor(Current.OutlineColor, Color.white);

                MelonLogger.Msg(
                    $"[BlackHpNumbers] Config loaded: layout={Current.Layout}, format={Current.Format}, " +
                    $"text={Current.TextColor}, outline={Current.OutlineColor}({Current.OutlineEnabled}), " +
                    $"fontSize={Current.FontSize}, hpOffsetY={Current.HpOffsetY}, nameLiftY={Current.NameLiftY}");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[BlackHpNumbers] Failed to load config, using defaults: {ex.Message}");
                Current = new BlackHpConfigData();
                TextColor = Color.black;
                OutlineColor = Color.white;
            }
        }

        private static void Save()
        {
            try
            {
                var opts = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(ConfigPath, JsonSerializer.Serialize(Current, opts));
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[BlackHpNumbers] Failed to save default config: {ex.Message}");
            }
        }

        private static Color ParseColor(string hex, Color fallback)
        {
            if (string.IsNullOrWhiteSpace(hex))
            {
                return fallback;
            }

            string s = hex.Trim().TrimStart('#');
            if (s.Length == 6 &&
                byte.TryParse(s.Substring(0, 2), System.Globalization.NumberStyles.HexNumber, null, out byte r) &&
                byte.TryParse(s.Substring(2, 2), System.Globalization.NumberStyles.HexNumber, null, out byte g) &&
                byte.TryParse(s.Substring(4, 2), System.Globalization.NumberStyles.HexNumber, null, out byte b))
            {
                return new Color(r / 255f, g / 255f, b / 255f, 1f);
            }

            if (s.Length == 8 &&
                byte.TryParse(s.Substring(0, 2), System.Globalization.NumberStyles.HexNumber, null, out byte r8) &&
                byte.TryParse(s.Substring(2, 2), System.Globalization.NumberStyles.HexNumber, null, out byte g8) &&
                byte.TryParse(s.Substring(4, 2), System.Globalization.NumberStyles.HexNumber, null, out byte b8) &&
                byte.TryParse(s.Substring(6, 2), System.Globalization.NumberStyles.HexNumber, null, out byte a8))
            {
                return new Color(r8 / 255f, g8 / 255f, b8 / 255f, a8 / 255f);
            }

            return fallback;
        }
    }
}
