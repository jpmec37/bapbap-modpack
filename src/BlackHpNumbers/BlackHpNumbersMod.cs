using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.UI;
using Il2CppTMPro;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace BlackHpNumbers
{
    /// <summary>
    /// Custom overhead HP numbers mod for BAPBAP.
    /// Renders bold black HP numbers (with an optional crisp white halo for contrast)
    /// cleanly stacked relative to the health bar and player name:
    ///   default ("bar-hp-name"): bar -> HP -> name (bottom to top)
    ///   optional ("bar-name-hp"): bar -> name -> HP (bottom to top)
    /// </summary>
    internal static class BlackHpNumbersMod
    {
        private sealed class BarEntry
        {
            public GameObject Container;
            public RectTransform ContainerRect;
            public TextMeshProUGUI MainText;
            public TextMeshProUGUI[] OutlineTexts = Array.Empty<TextMeshProUGUI>();
            public RectTransform NameRect;
            public Vector2 OriginalNamePos;
            public bool NamePosSaved;
            public RectTransform CastRect;
            public Vector2 OriginalCastPos;
            public bool CastPosSaved;
            public RectTransform CastResultRect;
            public Vector2 OriginalCastResultPos;
            public bool CastResultPosSaved;
            public bool IsPlayerBar;
            public bool Hidden;
            public int LastHp = int.MinValue;
            public int LastMaxHp = int.MinValue;
            public int LastShield = int.MinValue;
        }

        private const string ContainerName = "BlackHpNumbers_Root";
        private static readonly Vector2[] OutlineDirs =
        {
            new Vector2(-1f, 0f),
            new Vector2(1f, 0f),
            new Vector2(0f, -1f),
            new Vector2(0f, 1f),
        };

        private static readonly Dictionary<long, BarEntry> Bars = new Dictionary<long, BarEntry>();
        private static readonly HashSet<string> LoggedErrors = new HashSet<string>();
        private static bool _loggedLayoutDiag;

        internal static void Initialize()
        {
            BlackHpConfig.Load();

            var harmony = new HarmonyLib.Harmony("gg.bapbap.blackhpnumbers");
            Type[] patchTypes =
            {
                typeof(UIHpBarInitialisePatch),
                typeof(UIHpBarInitialiseHpPatch),
                typeof(UIHpBarUpdateHpShieldPatch),
                typeof(UIHpBarToggleHiddenPatch),
                typeof(UIHpBarUpdateNamePatch),
                typeof(UIHpBarDisposePatch),
            };

            int ok = 0;
            foreach (Type t in patchTypes)
            {
                try
                {
                    harmony.CreateClassProcessor(t).Patch();
                    ok++;
                }
                catch (Exception ex)
                {
                    MelonLogger.Error($"[BlackHpNumbers] Patch FAILED {t.Name}: {ex.Message}");
                }
            }

            MelonLogger.Msg($"[BlackHpNumbers] Ready ({ok}/{patchTypes.Length} patches applied).");
        }

        internal static void Deinitialize()
        {
            foreach (BarEntry entry in Bars.Values)
            {
                RestoreNamePos(entry);
                DestroyContainer(entry);
            }

            Bars.Clear();
        }

        internal static void OnInitialise(UIHpBar bar, Transform followTransform, string playerName)
        {
            try
            {
                if (bar == null)
                {
                    return;
                }

                long key = bar.Pointer.ToInt64();
                BarEntry entry = EnsureEntry(bar, key);
                if (entry == null)
                {
                    return;
                }

                entry.IsPlayerBar = !string.IsNullOrEmpty(playerName);
                entry.Hidden = false;
                ApplyLayout(bar, entry);
                ApplyVisibility(entry);
            }
            catch (Exception ex)
            {
                LogErrorOnce("OnInitialise", ex);
            }
        }

        internal static void OnInitialiseHp(UIHpBar bar, int maxHp)
        {
            try
            {
                if (bar == null)
                {
                    return;
                }

                OnUpdateHpShield(bar, maxHp, maxHp, 0);
            }
            catch (Exception ex)
            {
                LogErrorOnce("OnInitialiseHp", ex);
            }
        }

        internal static void OnUpdateHpShield(UIHpBar bar, int hp, int maxHp, int shield)
        {
            try
            {
                if (bar == null)
                {
                    return;
                }

                long key = bar.Pointer.ToInt64();
                BarEntry entry = EnsureEntry(bar, key);
                if (entry == null || entry.MainText == null)
                {
                    return;
                }

                if (entry.LastHp != hp || entry.LastMaxHp != maxHp || entry.LastShield != shield)
                {
                    entry.LastHp = hp;
                    entry.LastMaxHp = maxHp;
                    entry.LastShield = shield;

                    FormatHp(hp, maxHp, shield, out string richText, out string plainText);
                    entry.MainText.text = richText;
                    for (int i = 0; i < entry.OutlineTexts.Length; i++)
                    {
                        if (entry.OutlineTexts[i] != null)
                        {
                            entry.OutlineTexts[i].text = plainText;
                        }
                    }
                }

                ApplyLayout(bar, entry);
                ApplyVisibility(entry);
            }
            catch (Exception ex)
            {
                LogErrorOnce("OnUpdateHpShield", ex);
            }
        }

        internal static void OnToggleHidden(UIHpBar bar, bool isHidden)
        {
            try
            {
                if (bar == null)
                {
                    return;
                }

                long key = bar.Pointer.ToInt64();
                if (Bars.TryGetValue(key, out BarEntry entry))
                {
                    entry.Hidden = isHidden;
                    ApplyVisibility(entry);
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("OnToggleHidden", ex);
            }
        }

        internal static void OnUpdateName(UIHpBar bar, string playerName)
        {
            try
            {
                if (bar == null)
                {
                    return;
                }

                long key = bar.Pointer.ToInt64();
                if (Bars.TryGetValue(key, out BarEntry entry))
                {
                    if (!string.IsNullOrEmpty(playerName))
                    {
                        entry.IsPlayerBar = true;
                    }

                    ApplyLayout(bar, entry);
                    ApplyVisibility(entry);
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("OnUpdateName", ex);
            }
        }

        internal static void OnDispose(UIHpBar bar)
        {
            try
            {
                if (bar == null)
                {
                    return;
                }

                long key = bar.Pointer.ToInt64();
                if (Bars.TryGetValue(key, out BarEntry entry))
                {
                    RestoreNamePos(entry);
                    DestroyContainer(entry);
                    Bars.Remove(key);
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("OnDispose", ex);
            }
        }

        private static BarEntry EnsureEntry(UIHpBar bar, long key)
        {
            if (Bars.TryGetValue(key, out BarEntry existing) &&
                existing.Container != null &&
                existing.MainText != null)
            {
                return existing;
            }

            if (existing != null)
            {
                RestoreNamePos(existing);
                DestroyContainer(existing);
            }

            TMP_Text nameText = bar.nameText;
            Transform parent = null;
            if (nameText != null && nameText.transform != null && nameText.transform.parent != null)
            {
                parent = nameText.transform.parent;
            }
            else if (bar.healthContainerRoot != null && bar.healthContainerRoot.transform.parent != null)
            {
                parent = bar.healthContainerRoot.transform.parent;
            }
            else if (bar.barVisibilityRoot != null)
            {
                parent = bar.barVisibilityRoot.transform;
            }
            else if (bar.rootObj != null)
            {
                parent = bar.rootObj.transform;
            }

            if (parent == null)
            {
                return null;
            }

            // Clean up any leftover object from a previous pool reuse.
            Transform stale = parent.Find(ContainerName);
            if (stale != null)
            {
                UnityEngine.Object.Destroy(stale.gameObject);
            }

            var container = new GameObject(ContainerName);
            var containerRect = container.AddComponent<RectTransform>();
            container.transform.SetParent(parent, false);
            containerRect.anchorMin = new Vector2(0.5f, 0.5f);
            containerRect.anchorMax = new Vector2(0.5f, 0.5f);
            containerRect.pivot = new Vector2(0.5f, 0f);
            containerRect.sizeDelta = new Vector2(220f, 20f);
            containerRect.localScale = Vector3.one;

            BlackHpConfigData cfg = BlackHpConfig.Current;
            TMP_FontAsset font = nameText != null ? nameText.font : null;

            TextMeshProUGUI[] outlines = Array.Empty<TextMeshProUGUI>();
            if (cfg.OutlineEnabled && cfg.OutlineThickness > 0.05f)
            {
                outlines = new TextMeshProUGUI[OutlineDirs.Length];
                float d = cfg.OutlineThickness;
                for (int i = 0; i < OutlineDirs.Length; i++)
                {
                    Vector2 offset = OutlineDirs[i] * d;
                    outlines[i] = CreateLabel(container.transform, $"Outline_{i}", font, BlackHpConfig.OutlineColor, offset, cfg.FontSize, useRichText: false);
                }
            }

            TextMeshProUGUI mainText = CreateLabel(container.transform, "Main", font, BlackHpConfig.TextColor, Vector2.zero, cfg.FontSize, useRichText: true);

            var entry = new BarEntry
            {
                Container = container,
                ContainerRect = containerRect,
                MainText = mainText,
                OutlineTexts = outlines,
            };

            if (nameText != null && nameText.rectTransform != null)
            {
                entry.NameRect = nameText.rectTransform;
                entry.OriginalNamePos = entry.NameRect.anchoredPosition;
                entry.NamePosSaved = true;
            }

            if (bar.uiHpBarCasting != null)
            {
                if (bar.uiHpBarCasting.castingBarGroup != null)
                {
                    var cr = bar.uiHpBarCasting.castingBarGroup.transform as RectTransform;
                    if (cr != null)
                    {
                        entry.CastRect = cr;
                        entry.OriginalCastPos = cr.anchoredPosition;
                        entry.CastPosSaved = true;
                    }
                }

                if (bar.uiHpBarCasting.castingResultBarGroup != null)
                {
                    var crr = bar.uiHpBarCasting.castingResultBarGroup.transform as RectTransform;
                    if (crr != null)
                    {
                        entry.CastResultRect = crr;
                        entry.OriginalCastResultPos = crr.anchoredPosition;
                        entry.CastResultPosSaved = true;
                    }
                }
            }

            // Place after health bar, before name if both share parent.
            if (nameText != null && nameText.transform.parent == parent)
            {
                container.transform.SetAsLastSibling();
            }

            Bars[key] = entry;
            return entry;
        }

        private static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            TMP_FontAsset font,
            Color color,
            Vector2 localOffset,
            float fontSize,
            bool useRichText)
        {
            var go = new GameObject(name);
            var rect = go.AddComponent<RectTransform>();
            go.transform.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0f);
            rect.offsetMin = localOffset;
            rect.offsetMax = localOffset;
            rect.localScale = Vector3.one;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                tmp.font = font;
            }

            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Bottom;
            tmp.color = color;
            tmp.enableWordWrapping = false;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            tmp.richText = useRichText;
            tmp.text = string.Empty;
            return tmp;
        }

        private static void ApplyLayout(UIHpBar bar, BarEntry entry)
        {
            if (entry.ContainerRect == null)
            {
                return;
            }

            BlackHpConfigData cfg = BlackHpConfig.Current;
            bool nameOnTop = !string.Equals(cfg.Layout, "bar-name-hp", StringComparison.OrdinalIgnoreCase);

            float anchorX = entry.NamePosSaved ? entry.OriginalNamePos.x : 0f;
            float baseY = entry.NamePosSaved ? entry.OriginalNamePos.y : 0f;

            // Try to align directly above the actual health bar image top edge.
            var parentRect = entry.ContainerRect.parent as RectTransform;
            Image hpImg = bar.hpBar;
            if (parentRect != null && hpImg != null && hpImg.rectTransform != null)
            {
                RectTransform barRect = hpImg.rectTransform;
                Vector3 barTopWorld = barRect.TransformPoint(new Vector3(barRect.rect.center.x, barRect.rect.yMax, 0f));
                Vector3 barTopLocal = parentRect.InverseTransformPoint(barTopWorld);
                anchorX = barTopLocal.x;
                baseY = barTopLocal.y;
            }

            if (nameOnTop)
            {
                // Bottom to top: Bar -> HP (black) -> Name
                float hpY = baseY + cfg.HpOffsetY;
                entry.ContainerRect.anchoredPosition = new Vector2(anchorX, hpY);

                float targetNameY = entry.NamePosSaved ? entry.OriginalNamePos.y : hpY;
                if (entry.NameRect != null && entry.NamePosSaved)
                {
                    float nameHalfHeight = Math.Min(Math.Max(0f, entry.NameRect.pivot.y * entry.NameRect.rect.height), 12f);
                    float minNameY = hpY + cfg.NameLiftY + nameHalfHeight;
                    targetNameY = Math.Max(entry.OriginalNamePos.y, minNameY);
                    entry.NameRect.anchoredPosition = new Vector2(entry.OriginalNamePos.x, targetNameY);
                }

                // Lift the casting / Recast countdown bar above our HP text so it never overlaps.
                float castLift = Math.Max(14f, cfg.NameLiftY);
                if (entry.CastRect != null && entry.CastPosSaved)
                {
                    entry.CastRect.anchoredPosition = new Vector2(entry.OriginalCastPos.x, entry.OriginalCastPos.y + castLift);
                }

                if (entry.CastResultRect != null && entry.CastResultPosSaved)
                {
                    entry.CastResultRect.anchoredPosition = new Vector2(entry.OriginalCastResultPos.x, entry.OriginalCastResultPos.y + castLift);
                }

                if (!_loggedLayoutDiag && entry.IsPlayerBar && entry.NameRect != null)
                {
                    _loggedLayoutDiag = true;
                    string parentName = parentRect != null ? parentRect.name : "null";
                    bool hasLayout = parentRect != null && parentRect.GetComponent<LayoutGroup>() != null;
                    TMP_Text nt = bar.nameText;
                    float nfs = nt != null ? nt.fontSize : -1f;
                    MelonLogger.Msg(
                        $"[BlackHpNumbers] Layout diag: parent={parentName} hasLayoutGroup={hasLayout} " +
                        $"nameFont={nfs} origNamePos={entry.OriginalNamePos} namePivot={entry.NameRect.pivot} " +
                        $"nameRectH={entry.NameRect.rect.height:F1} barTopY={baseY:F1} hpY={hpY:F1} targetNameY={targetNameY:F1}");
                }
            }
            else
            {
                // Bottom to top: Bar -> Name -> HP (black)
                if (entry.NameRect != null && entry.NamePosSaved)
                {
                    entry.NameRect.anchoredPosition = entry.OriginalNamePos;
                }

                float hpY = (entry.NamePosSaved ? entry.OriginalNamePos.y : baseY) + cfg.NameLiftY + cfg.HpOffsetY;
                entry.ContainerRect.anchoredPosition = new Vector2(anchorX, hpY);
            }
        }

        private static void ApplyVisibility(BarEntry entry)
        {
            if (entry.Container == null)
            {
                return;
            }

            BlackHpConfigData cfg = BlackHpConfig.Current;
            bool show = (cfg.ShowForAllBars || entry.IsPlayerBar) &&
                        (!cfg.HideWhenBarHidden || !entry.Hidden) &&
                        entry.LastMaxHp > 0;

            if (entry.Container.activeSelf != show)
            {
                entry.Container.SetActive(show);
            }
        }

        private static void FormatHp(int hp, int maxHp, int shield, out string richText, out string plainText)
        {
            BlackHpConfigData cfg = BlackHpConfig.Current;
            int clampedHp = Math.Max(0, hp);
            int clampedMax = Math.Max(1, maxHp);

            string baseText;
            if (string.Equals(cfg.Format, "HpOnly", StringComparison.OrdinalIgnoreCase))
            {
                baseText = clampedHp.ToString();
            }
            else if (string.Equals(cfg.Format, "HpAndPercent", StringComparison.OrdinalIgnoreCase))
            {
                int pct = (int)Math.Round(clampedHp * 100.0 / clampedMax);
                baseText = $"{clampedHp} ({pct}%)";
            }
            else
            {
                baseText = $"{clampedHp}/{clampedMax}";
            }

            if (cfg.ShowShield && shield > 0)
            {
                string shieldToken;
                if (string.Equals(cfg.ShieldStyle, "parens", StringComparison.OrdinalIgnoreCase))
                {
                    shieldToken = $" ({shield})";
                }
                else if (string.Equals(cfg.ShieldStyle, "plus", StringComparison.OrdinalIgnoreCase))
                {
                    shieldToken = $" +{shield}";
                }
                else
                {
                    shieldToken = $" [{shield}]";
                }

                string hex = string.IsNullOrWhiteSpace(cfg.ShieldColor) ? "#0077DD" : cfg.ShieldColor.Trim();
                if (!hex.StartsWith("#"))
                {
                    hex = "#" + hex;
                }

                plainText = baseText + shieldToken;
                richText = $"{baseText}<color={hex}>{shieldToken}</color>";
                return;
            }

            plainText = baseText;
            richText = baseText;
        }

        private static void RestoreNamePos(BarEntry entry)
        {
            try
            {
                if (entry != null && entry.NamePosSaved && entry.NameRect != null)
                {
                    entry.NameRect.anchoredPosition = entry.OriginalNamePos;
                }

                if (entry != null && entry.CastPosSaved && entry.CastRect != null)
                {
                    entry.CastRect.anchoredPosition = entry.OriginalCastPos;
                }

                if (entry != null && entry.CastResultPosSaved && entry.CastResultRect != null)
                {
                    entry.CastResultRect.anchoredPosition = entry.OriginalCastResultPos;
                }
            }
            catch
            {
            }
        }

        private static void DestroyContainer(BarEntry entry)
        {
            try
            {
                if (entry?.Container != null)
                {
                    UnityEngine.Object.Destroy(entry.Container);
                }
            }
            catch
            {
            }
        }

        private static void LogErrorOnce(string context, Exception ex)
        {
            string key = $"{context}:{ex.GetType().Name}";
            if (LoggedErrors.Add(key))
            {
                MelonLogger.Warning($"[BlackHpNumbers] {context} error: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    [HarmonyPatch(typeof(UIHpBar), "Initialise")]
    internal static class UIHpBarInitialisePatch
    {
        [HarmonyPostfix]
        private static void Postfix(UIHpBar __instance, Transform followTransform, string playerName)
        {
            BlackHpNumbersMod.OnInitialise(__instance, followTransform, playerName);
        }
    }

    [HarmonyPatch(typeof(UIHpBar), "InitialiseHp")]
    internal static class UIHpBarInitialiseHpPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UIHpBar __instance, int maxHp)
        {
            BlackHpNumbersMod.OnInitialiseHp(__instance, maxHp);
        }
    }

    [HarmonyPatch(typeof(UIHpBar), "UpdateHpShield")]
    internal static class UIHpBarUpdateHpShieldPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UIHpBar __instance, int hp, int maxHp, int shield)
        {
            BlackHpNumbersMod.OnUpdateHpShield(__instance, hp, maxHp, shield);
        }
    }

    [HarmonyPatch(typeof(UIHpBar), "ToggleHidden")]
    internal static class UIHpBarToggleHiddenPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UIHpBar __instance, bool isHidden)
        {
            BlackHpNumbersMod.OnToggleHidden(__instance, isHidden);
        }
    }

    [HarmonyPatch(typeof(UIHpBar), "UpdateName")]
    internal static class UIHpBarUpdateNamePatch
    {
        [HarmonyPostfix]
        private static void Postfix(UIHpBar __instance, string playerName)
        {
            BlackHpNumbersMod.OnUpdateName(__instance, playerName);
        }
    }

    [HarmonyPatch(typeof(UIHpBar), "Dispose")]
    internal static class UIHpBarDisposePatch
    {
        [HarmonyPrefix]
        private static void Prefix(UIHpBar __instance)
        {
            BlackHpNumbersMod.OnDispose(__instance);
        }
    }
}
