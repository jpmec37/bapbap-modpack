using System;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.Player;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    [HarmonyPatch(typeof(CharAbilities), "OnTick")]
    internal static class ZookMinesAimInputPatch
    {
        [ThreadStatic] internal static IntPtr Entity;
        [ThreadStatic] internal static int Tick;
        [ThreadStatic] internal static Vector3 Point;

        private static void Prefix(CharAbilities __instance, Command __1)
        {
            var entity = __instance.entityManager;
            Entity = entity != null ? entity.Pointer : IntPtr.Zero;
            Tick = __1.predTickNum;
            Point = __1.worldMousePos;
            ZookMinesGroundPreview.SetAim(Entity, Point, __1.GetKeyHold((int)CommandId.Ability1));
        }
    }

    [HarmonyPatch(typeof(WaitForInputSubroutine), "OnTick")]
    internal static class ZookLmbMinesReleasePatch
    {
        private static void Prefix(WaitForInputSubroutine __instance)
        {
            var rocket = __instance.ability?.TryCast<RocketAbility>();
            if (rocket == null)
            {
                return;
            }

            InputType inputType = rocket.P_ZOOK_LMBMINES != null ? InputType.Up : rocket.inputType;
            if (__instance.inputType != inputType)
            {
                __instance.inputType = inputType;
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines), "ShootMines")]
    internal static class ZookLmbMinesCastPatch
    {
        internal const float MaxRange = 6f;
        [ThreadStatic] internal static IntPtr Passive;
        [ThreadStatic] internal static int Tick;
        [ThreadStatic] internal static Vector3 Offset;
        private static int _loggedCasts;

        private static void Prefix(P_CharAugment_Zook_LmbMines __instance, Vector3 direction, int predTickNum)
        {
            Passive = IntPtr.Zero;
            var entity = __instance.entityManager;
            var config = __instance.config;
            if (entity == null || config == null || ZookMinesAimInputPatch.Entity != entity.Pointer ||
                ZookMinesAimInputPatch.Tick != predTickNum)
            {
                return;
            }

            Vector3 origin = entity.transform.position;
            Vector3 aim = ZookMinesAimInputPatch.Point - origin;
            aim.y = 0f;
            direction.y = 0f;
            if (!float.IsFinite(aim.x) || !float.IsFinite(aim.z) || direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Vector3 aimedOffset = Vector3.ClampMagnitude(aim, MaxRange);
            Offset = aimedOffset - direction.normalized * config.spawnDistance;
            Tick = predTickNum;
            Passive = __instance.Pointer;

            if (_loggedCasts++ < 8)
            {
                MelonLogger.Msg($"[FiveAugments.Zook] Lmb Mines aimed {aim.magnitude:F2}, " +
                    $"landing center {aimedOffset.magnitude:F2}, range limit {MaxRange:F2}, native distance {config.spawnDistance:F2}.");
            }
        }

        private static void Postfix()
        {
            Passive = IntPtr.Zero;
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines), "SpawnMine")]
    internal static class ZookLmbMineLandingPatch
    {
        private static void Prefix(P_CharAugment_Zook_LmbMines __instance, ref Vector3 landingPoint, int predTickNum)
        {
            if (ZookLmbMinesCastPatch.Passive == __instance.Pointer && ZookLmbMinesCastPatch.Tick == predTickNum)
            {
                landingPoint += ZookLmbMinesCastPatch.Offset;
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines.Config), "GetDescription")]
    internal static class ZookLmbMinesDescriptionPatch
    {
        private static void Postfix(ref string __result)
        {
            __result += " Hold Basic Attack to aim and release to lob all three mines, up to 6 units away.";
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines), "ActivatePassive")]
    internal static class ZookMinesPreviewActivatePatch
    {
        private static void Postfix(P_CharAugment_Zook_LmbMines __instance)
        {
            ZookMinesGroundPreview.Activate(__instance);
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines), "DeactivatePassive")]
    internal static class ZookMinesPreviewDeactivatePatch
    {
        private static void Postfix(P_CharAugment_Zook_LmbMines __instance)
        {
            ZookMinesGroundPreview.Deactivate(__instance);
        }
    }

    internal static class ZookMinesGroundPreview
    {
        private static P_CharAugment_Zook_LmbMines _mines;
        private static EntityManager _owner;
        private static Vector3 _point;
        private static float _lastAimTime = float.NegativeInfinity;
        private static bool _aimHeld;
        private static bool _logged;

        internal static void Activate(P_CharAugment_Zook_LmbMines mines)
        {
            var owner = mines.entityManager;
            var local = PlayerManager.LocalInstance;
            if (owner == null || local == null)
            {
                return;
            }

            var primary = local.primaryCharManager;
            var player = owner.playerManager;
            if ((primary != null && primary.Pointer == owner.Pointer) ||
                (player != null && player.Pointer == local.Pointer))
            {
                _mines = mines;
                _owner = owner;
                _lastAimTime = float.NegativeInfinity;
                MelonLogger.Msg("[FiveAugments.Zook] Local Lmb Mines preview activated.");
            }
        }

        internal static void Deactivate(P_CharAugment_Zook_LmbMines mines)
        {
            if (_mines != null && _mines.Pointer == mines.Pointer)
            {
                _mines = null;
                _owner = null;
                _lastAimTime = float.NegativeInfinity;
            }
        }

        internal static void SetAim(IntPtr entity, Vector3 point, bool aimHeld)
        {
            if (_owner != null && _owner.Pointer == entity && float.IsFinite(point.x) && float.IsFinite(point.z))
            {
                _point = point;
                _aimHeld = aimHeld;
                _lastAimTime = Time.unscaledTime;
            }
        }

        internal static void Draw()
        {
            if (!_aimHeld || Event.current?.type != EventType.Repaint || _mines == null || _owner == null ||
                Time.unscaledTime - _lastAimTime > 0.75f)
            {
                return;
            }

            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            Vector3 origin = _owner.transform.position;
            Vector3 delta = _point - origin;
            delta.y = 0f;
            float range = ZookLmbMinesCastPatch.MaxRange;
            Vector3 target = origin + Vector3.ClampMagnitude(delta, range);
            float radius = Mathf.Max(0.5f, _mines.config?.mineLandingAreaRadius ?? 0.5f);
            Color previousColor = GUI.color;
            Matrix4x4 previousMatrix = GUI.matrix;
            try
            {
                DrawRing(camera, target, radius, previousMatrix);
            }
            finally
            {
                GUI.matrix = previousMatrix;
                GUI.color = previousColor;
            }

            if (!_logged)
            {
                _logged = true;
                MelonLogger.Msg("[FiveAugments.Zook] Ground preview rendered.");
            }
        }

        private static void DrawRing(Camera camera, Vector3 center, float radius, Matrix4x4 baseMatrix)
        {
            const int segments = 48;
            Texture2D white = Texture2D.whiteTexture;
            Vector3 previous = camera.WorldToScreenPoint(center + Vector3.right * radius);
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * (2f * Mathf.PI / segments);
                Vector3 world = center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                Vector3 screen = camera.WorldToScreenPoint(world);
                if (previous.z > 0f && screen.z > 0f)
                {
                    Vector2 start = new Vector2(previous.x, Screen.height - previous.y);
                    Vector2 end = new Vector2(screen.x, Screen.height - screen.y);
                    Vector2 delta = end - start;
                    float length = delta.magnitude;
                    GUI.matrix = baseMatrix;
                    GUIUtility.RotateAroundPivot(Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, start);
                    GUI.color = new Color(0.12f, 0.08f, 0.02f, 0.85f);
                    GUI.DrawTexture(new Rect(start.x - 0.5f, start.y - 2f, length + 1f, 4f), white);
                    GUI.color = new Color(1f, 0.81f, 0.36f, 0.95f);
                    GUI.DrawTexture(new Rect(start.x - 0.25f, start.y - 1f, length + 0.5f, 2f), white);
                }

                previous = screen;
            }
        }
    }
}
