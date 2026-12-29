using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Player;
using UnityEngine;

namespace FiveAugments
{
    internal static class FroggyYuckFeedback
    {
        private const int YuckAugmentId = 49;
        private const float RefreshInterval = 0.1f;
        private const float TintDuration = 0.16f;
        private static float _nextRefresh;
        private static CharMaterial _tintedMaterial;

        internal static void Tick()
        {
            var entity = PlayerManager.LocalInstance?.primaryCharManager;
            var passives = entity != null ? entity.charPassives : null;
            var yuck = passives != null && passives.IsPassiveActive(YuckAugmentId)
                ? passives.GetPassiveInstance(YuckAugmentId)?.TryCast<P_CharAugment_Froggy_Yuck>()
                : null;
            var material = yuck != null && yuck.buffActive ? entity.charMaterial : null;
            if (material == null || !material.initialized)
            {
                _tintedMaterial = null;
                return;
            }

            if (_tintedMaterial != material || Time.time >= _nextRefresh)
            {
                // Let the game's timed color expire as soon as Yuck is consumed.
                material.SetBaseColorTimed(Color.red, TintDuration);
                _tintedMaterial = material;
                _nextRefresh = Time.time + RefreshInterval;
            }
        }
    }
}
