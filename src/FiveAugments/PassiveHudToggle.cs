using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.UI;
using UnityEngine.InputSystem;
using UnityEngine;

namespace FiveAugments
{
    [HarmonyPatch(typeof(UIPassives), "Awake")]
    internal static class PassiveHudToggle
    {
        private static readonly List<GameObject> Panels = new List<GameObject>();
        private static bool _collapsed;

        [HarmonyPostfix]
        private static void Postfix(UIPassives __instance)
        {
            Object parent = __instance.passiveElementsParent;
            GameObject panel = parent is GameObject gameObject ? gameObject : (parent as Component)?.gameObject;
            if (panel == null || Panels.Contains(panel))
            {
                return;
            }

            Panels.RemoveAll(item => item == null);
            Panels.Add(panel);
            panel.SetActive(!_collapsed);
        }

        internal static void Tick()
        {
            if (Panels.Count == 0 || Keyboard.current?.f8Key?.wasPressedThisFrame != true)
            {
                return;
            }

            Panels.RemoveAll(panel => panel == null);
            if (Panels.Count == 0)
            {
                return;
            }

            _collapsed = !_collapsed;
            foreach (GameObject panel in Panels)
            {
                panel.SetActive(!_collapsed);
            }
        }
    }
}
