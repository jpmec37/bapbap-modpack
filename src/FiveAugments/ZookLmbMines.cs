using HarmonyLib;
using Il2CppBAPBAP.Entities;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines), "ShootMines")]
    internal static class ZookLmbMinesCastPatch
    {
        private const float RangeMultiplier = 1.25f;
        private static bool _logged;

        private static void Prefix(P_CharAugment_Zook_LmbMines __instance,
            out (float range, float height, float duration)? __state)
        {
            __state = null;
            var config = __instance.config;
            if (config == null)
            {
                return;
            }

            __state = (config.spawnDistance, config.height, config.interpDuration);
            config.spawnDistance *= RangeMultiplier;
            config.height = Mathf.Max(config.height, 2f);
            config.interpDuration = Mathf.Max(config.interpDuration, 0.45f);

            if (!_logged)
            {
                _logged = true;
                MelonLogger.Msg($"[FiveAugments.Zook] Lmb Mines: {config.mineNumber} mines, " +
                    $"range {__state.Value.range:F2} -> {config.spawnDistance:F2}, " +
                    $"arc height {config.height:F2}, flight {config.interpDuration:F2}s.");
            }
        }

        private static void Postfix(P_CharAugment_Zook_LmbMines __instance,
            (float range, float height, float duration)? __state)
        {
            if (__state is not { } original)
            {
                return;
            }

            var config = __instance.config;
            config.spawnDistance = original.range;
            config.height = original.height;
            config.interpDuration = original.duration;
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines.Config), "GetDescription")]
    internal static class ZookLmbMinesDescriptionPatch
    {
        private static void Postfix(ref string __result)
        {
            __result += " Mines arc toward the aim direction and travel 25% farther.";
        }
    }
}
