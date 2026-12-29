using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.UI;
using Il2CppTMPro;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;

namespace FiveAugments
{
    [HarmonyPatch(typeof(UIPassives), "Awake")]
    internal static class PassiveHudToggle
    {
        private static readonly List<(RectTransform Panel, RectTransform Hint)> Panels = new();
        private static bool _collapsed;
        private static bool _jWasHeld;

        [HarmonyPostfix]
        private static void Postfix(UIPassives __instance)
        {
            Object parent = __instance.passiveElementsParent;
            GameObject panelObject = parent is GameObject gameObject ? gameObject : (parent as Component)?.gameObject;
            RectTransform panel = panelObject != null ? panelObject.GetComponent<RectTransform>() : null;
            if (panel == null || Panels.Exists(entry => entry.Panel == panel))
            {
                return;
            }

            Panels.RemoveAll(entry => entry.Panel == null);
            RectTransform hint = CreateHint(panel);
            Panels.Add((panel, hint));
            UpdateVisibility(panel, hint);
        }

        private static RectTransform CreateHint(RectTransform panel)
        {
            const float height = 30;
            const float width = 192;
            const float captionOffset = 33;
            const float rightPadding = 10;
            var rect = CreateRect(panel.parent, "ShowAugmentsHint", new Vector2(width, height));
            rect.gameObject.SetActive(false);
            rect.anchorMin = panel.anchorMin;
            rect.anchorMax = panel.anchorMin;
            rect.pivot = new Vector2(0, 0.5f);
            rect.localScale = panel.localScale;
            rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var background = rect.gameObject.AddComponent<Image>();
            background.color = new Color32(11, 29, 47, 232);
            background.raycastTarget = false;

            var key = CreateRect(rect, "Keycap", new Vector2(22, 20));
            key.anchorMin = key.anchorMax = key.pivot = new Vector2(0, 0.5f);
            key.anchoredPosition = new Vector2(5, 0);
            var keyBackground = key.gameObject.AddComponent<Image>();
            keyBackground.color = new Color32(57, 77, 97, 255);
            keyBackground.raycastTarget = false;

            var hudText = panel.parent.GetComponentInChildren<TextMeshProUGUI>(true);
            TMP_FontAsset font = hudText != null ? hudText.font : null;
            var keyLabel = CreateRect(key, "Key", new Vector2(22, 20));
            AddLabel(keyLabel, font, "J", TextAlignmentOptions.Center);

            var caption = CreateRect(rect, "Caption", new Vector2(width - captionOffset - rightPadding, height));
            caption.anchorMin = caption.anchorMax = caption.pivot = new Vector2(0, 0.5f);
            caption.anchoredPosition = new Vector2(captionOffset, 0);
            AddLabel(caption, font, "· Mostrar augments", TextAlignmentOptions.MidlineLeft);
            return rect;
        }

        private static RectTransform CreateRect(Transform parent, string name, Vector2 size)
        {
            var rect = new GameObject(name).AddComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            return rect;
        }

        private static void AddLabel(RectTransform rect, TMP_FontAsset font, string text, TextAlignmentOptions alignment)
        {
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                label.font = font;
            }

            label.text = text;
            label.fontSize = 14;
            label.fontStyle = FontStyles.Bold;
            label.alignment = alignment;
            label.enableWordWrapping = false;
            label.raycastTarget = false;
        }

        private static void UpdateVisibility(RectTransform panel, RectTransform hint)
        {
            if (_collapsed && hint != null)
            {
                RectTransform origin = panel;
                for (int i = 0; i < panel.childCount; i++)
                {
                    var child = panel.GetChild(i).GetComponent<RectTransform>();
                    if (child != null && child.gameObject.activeSelf)
                    {
                        origin = child;
                        break;
                    }
                }

                Rect bounds = origin.rect;
                hint.position = origin.TransformPoint(new Vector3(bounds.xMin, bounds.center.y, 0));
            }

            panel.gameObject.SetActive(!_collapsed);
            if (hint != null)
            {
                hint.gameObject.SetActive(_collapsed);
            }
        }

        internal static void Tick()
        {
            bool jHeld = Keyboard.current?.jKey?.isPressed == true;
            bool pressed = jHeld && !_jWasHeld;
            _jWasHeld = jHeld;
            if (!pressed || Panels.Count == 0)
            {
                return;
            }

            Panels.RemoveAll(entry => entry.Panel == null);
            if (Panels.Count == 0)
            {
                return;
            }

            _collapsed = !_collapsed;
            foreach (var (panel, hint) in Panels)
            {
                UpdateVisibility(panel, hint);
            }
        }
    }
}
