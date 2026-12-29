using HarmonyLib;
using Il2CppBAPBAP.Game;
using Il2CppBAPBAP.UI;
using Il2CppMirror;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    [HarmonyPatch(typeof(PlayerAugments), nameof(PlayerAugments.UserCode_CmdSelectAugment__Int32))]
    internal static class SkipAugmentSelectionPatch
    {
        // UIAugments.ClSkipAugments sends -1 via Mirror's existing owner-only command.
        internal const int SkipIndex = -1;

        private static bool Prefix(PlayerAugments __instance, int __0)
        {
            if (__0 != SkipIndex)
                return true;

            ConsumeSelection(__instance);
            return false;
        }

        internal static void ConsumeSelection(PlayerAugments player)
        {
            if (player == null || !player.isServer || player.SelectionsCount <= 0 || player.CurrentSelection == null)
                return;

            // Follow the native selection completion path without granting a card.
            int before = player.SelectionsCount;
            player.ClearCurrentSelection();
            player.InitializeNextAugmentSelection();
            if (player.isClient && player.uiAugments != null)
                player.uiAugments.UpdateRemainingSelectionsCounter();

            MelonLogger.Msg($"[FiveAugments] Augment skipped. Selections remaining: {before} -> {player.SelectionsCount}.");
        }
    }

    [HarmonyPatch(typeof(PlayerAugments), nameof(PlayerAugments.InvokeUserCode_CmdSelectAugment__Int32))]
    internal static class SkipAugmentCommandPatch
    {
        // This build inlines the command body into the Mirror receive handler.
        private static bool Prefix(NetworkBehaviour __0, NetworkReader __1, NetworkConnectionToClient __2)
        {
            if (!NetworkServer.active || __1 == null || __1.Remaining < sizeof(int))
                return true;

            int position = __1.Position;
            if (__1.ReadInt() != SkipAugmentSelectionPatch.SkipIndex)
            {
                __1.Position = position;
                return true;
            }

            var player = __0?.TryCast<PlayerAugments>();
            var owner = player?.connectionToClient;
            if (owner != null && __2 != null && owner.Pointer == __2.Pointer)
                SkipAugmentSelectionPatch.ConsumeSelection(player);

            return false;
        }
    }

    [HarmonyPatch(typeof(UIAugments), nameof(UIAugments.ClShowAugmentUI))]
    internal static class SkipAugmentButtonPatch
    {
        private const float Gap = 10f;
        private static RectTransform _skipRect;
        private static RectTransform _rerollRect;

        private static void Postfix(UIAugments __instance)
        {
            // Awake already wires this button to ClSkipAugments and its selection animation.
            var skip = __instance._skipButton;
            var reroll = __instance._rerollButton;
            if (skip == null || reroll == null)
                return;

            _skipRect = skip.GetComponent<RectTransform>();
            _rerollRect = reroll.GetComponent<RectTransform>();
            skip.interactable = true;
            skip.gameObject.SetActive(true);
            AlignButton();
        }

        // The opening animation can move the controls after ClShowAugmentUI returns.
        internal static void AlignButton()
        {
            if (_skipRect == null || _rerollRect == null || !_skipRect.gameObject.activeInHierarchy)
                return;

            Rect rerollBounds = _rerollRect.rect;
            Rect skipBounds = _skipRect.rect;
            var rerollRight = new Vector3(rerollBounds.xMax + Gap, rerollBounds.center.y);
            var skipLeft = new Vector3(skipBounds.xMin, skipBounds.center.y);
            Vector3 offset = _rerollRect.TransformPoint(rerollRight) - _skipRect.TransformPoint(skipLeft);
            if (offset.sqrMagnitude > 0.0001f)
                _skipRect.position += offset;
        }
    }
}
