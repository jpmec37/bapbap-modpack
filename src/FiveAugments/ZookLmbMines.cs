using System;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.Player;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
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

    /// <summary>
    /// World-space landing-area preview for the aimed Lmb Mines. The ring lives in the 3D scene
    /// (it uses the game's own ground indicator for Big Jump, or a LineRenderer as fallback),
    /// so it sits on the ground and never draws over the HUD or in-game menus like the old IMGUI preview did.
    /// </summary>
    internal static class ZookMinesGroundPreview
    {
        private const float AimGraceSeconds = 0.3f;
        private const float GroundLift = 0.06f;
        private const int LineSegments = 64;
        private static readonly Color LandingColor = new Color(1f, 0.83f, 0.32f, 1f);

        private static P_CharAugment_Zook_LmbMines _mines;
        private static EntityManager _owner;
        private static Vector3 _point;
        private static float _lastAimTime = float.NegativeInfinity;
        private static bool _aimHeld;
        private static bool _logged;
        private static bool _warned;

        private static bool _rendererPrepared;
        private static float _rendererRetryAt;
        private static GameObject _ringPrefab;
        private static Vector3 _ringPrefabScale = Vector3.one;
        private static float _ringBaseRadius = -1f;
        private static Shader _fallbackShader;
        private static Material _fallbackMaterial;

        private static GameObject _landingRing;
        private static bool _landingIsNative;
        private static float _shownRadius = -1f;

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
                bool changed = _mines == null || _mines.Pointer != mines.Pointer;
                _mines = mines;
                _owner = owner;
                if (changed)
                {
                    _lastAimTime = float.NegativeInfinity;
                    _aimHeld = false;
                    MelonLogger.Msg("[FiveAugments.Zook] Local Lmb Mines preview activated.");
                }
            }
        }

        internal static void Deactivate(P_CharAugment_Zook_LmbMines mines)
        {
            if (_mines != null && _mines.Pointer == mines.Pointer)
            {
                _mines = null;
                _owner = null;
                _lastAimTime = float.NegativeInfinity;
                _aimHeld = false;
                DestroyLandingRing();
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

        internal static void Tick()
        {
            try
            {
                if (_mines == null || _owner == null)
                {
                    DestroyLandingRing();
                    return;
                }

                if (!_aimHeld || Time.unscaledTime - _lastAimTime > AimGraceSeconds)
                {
                    HideLandingRing();
                    return;
                }

                Vector3 origin = _owner.transform.position;
                Vector3 delta = _point - origin;
                delta.y = 0f;
                if (!float.IsFinite(delta.x) || !float.IsFinite(delta.z))
                {
                    HideLandingRing();
                    return;
                }

                float range = ZookLmbMinesCastPatch.MaxRange;
                Vector3 landing = origin + Vector3.ClampMagnitude(delta, range);
                float groundY = float.IsFinite(_point.y) ? _point.y : origin.y;
                landing.y = groundY + GroundLift;
                float radius = Mathf.Max(0.5f, _mines.config?.mineLandingAreaRadius ?? 0.5f);

                if (!EnsureLandingRing())
                {
                    HideLandingRing();
                    return;
                }

                GameObject ring = _landingRing;
                if (!ring.activeSelf)
                {
                    ring.SetActive(true);
                }

                if (_landingIsNative)
                {
                    Transform t = ring.transform;
                    t.position = landing;
                    Vector3 forward = _owner.transform.forward;
                    if (forward.sqrMagnitude > 0.0001f)
                    {
                        t.forward = forward;
                    }

                    if (Mathf.Abs(_shownRadius - radius) > 0.001f)
                    {
                        float k = radius / _ringBaseRadius;
                        t.localScale = _ringPrefabScale * k;
                        _shownRadius = radius;
                    }

                    ApplyRingColor(ring, LandingColor);
                }
                else
                {
                    UpdateLineRing(ring, landing, radius, LandingColor);
                }

                if (!_logged)
                {
                    _logged = true;
                    MelonLogger.Msg($"[FiveAugments.Zook] Ground preview active ({(_landingIsNative ? "native" : "line")} ring), " +
                        $"landing radius {radius:F2}, range {range:F2}.");
                }
            }
            catch (Exception ex)
            {
                if (!_warned)
                {
                    _warned = true;
                    MelonLogger.Warning($"[FiveAugments.Zook] Ground preview failed: {ex.GetType().Name}: {ex.Message}");
                }

                HideLandingRing();
            }
        }

        private static void HideLandingRing()
        {
            try
            {
                if (_landingRing != null && _landingRing.activeSelf)
                {
                    _landingRing.SetActive(false);
                }
            }
            catch
            {
            }
        }

        private static void DestroyLandingRing()
        {
            try
            {
                if (_landingRing != null)
                {
                    UnityEngine.Object.Destroy(_landingRing);
                }
            }
            catch
            {
            }

            _landingRing = null;
            _landingIsNative = false;
            _shownRadius = -1f;
        }

        private static bool EnsureLandingRing()
        {
            if (_landingRing != null)
            {
                return true;
            }

            if (!_rendererPrepared)
            {
                if (Time.unscaledTime < _rendererRetryAt)
                {
                    return false;
                }

                PrepareRenderers();
            }

            if (_ringPrefab != null)
            {
                GameObject ring = UnityEngine.Object.Instantiate(_ringPrefab);
                if (ring != null)
                {
                    ring.name = "FiveAugments_LmbMinesLandingRing";
                    IndicatorProgress progress = ring.GetComponentInChildren<IndicatorProgress>(true);
                    if (progress != null)
                    {
                        progress.enabled = false;
                    }

                    CircleShapeSprite shape = ring.GetComponentInChildren<CircleShapeSprite>(true);
                    float baseRadius = shape != null ? MeasureRadius(ring) : 0f;
                    if (baseRadius > 0.01f && float.IsFinite(baseRadius))
                    {
                        _ringBaseRadius = baseRadius;
                        _landingRing = ring;
                        _landingIsNative = true;
                        _shownRadius = -1f;
                        return true;
                    }

                    UnityEngine.Object.Destroy(ring);
                    _ringPrefab = null;
                    _rendererPrepared = false;
                    _rendererRetryAt = Time.unscaledTime + 5f;
                }
            }

            if (_fallbackShader != null)
            {
                GameObject line = CreateLineRing();
                if (line != null)
                {
                    _landingRing = line;
                    _landingIsNative = false;
                    _shownRadius = -1f;
                    return true;
                }
            }

            return false;
        }

        private static void PrepareRenderers()
        {
            _rendererPrepared = true;
            _ringPrefab = null;
            _fallbackShader = null;
            _fallbackMaterial = null;
            try
            {
                _ringPrefab = FindNativeIndicatorPrefab();
                if (_ringPrefab != null)
                {
                    Vector3 scale = _ringPrefab.transform.localScale;
                    _ringPrefabScale = (scale.x > 0.0001f && scale.y > 0.0001f && scale.z > 0.0001f) ? scale : Vector3.one;
                }
            }
            catch (Exception ex)
            {
                _ringPrefab = null;
                MelonLogger.Warning($"[FiveAugments.Zook] Native indicator lookup failed: {ex.GetType().Name}: {ex.Message}");
            }

            if (_ringPrefab == null)
            {
                try
                {
                    _fallbackShader = Shader.Find("Sprites/Default");
                    if (_fallbackShader != null)
                    {
                        _fallbackMaterial = new Material(_fallbackShader);
                    }
                }
                catch
                {
                    _fallbackShader = null;
                    _fallbackMaterial = null;
                }
            }

            if (_ringPrefab == null && _fallbackShader == null)
            {
                _rendererPrepared = false;
                _rendererRetryAt = Time.unscaledTime + 5f;
                MelonLogger.Warning("[FiveAugments.Zook] No world-space renderer available for the Lmb Mines preview.");
            }
        }

        private static GameObject FindNativeIndicatorPrefab()
        {
            Il2CppArrayBase<RocketJumpAbility> abilities = Resources.FindObjectsOfTypeAll<RocketJumpAbility>();
            if (abilities == null)
            {
                return null;
            }

            for (int i = 0; i < abilities.Length; i++)
            {
                RocketJumpAbility ability = abilities[i];
                if (ability == null)
                {
                    continue;
                }

                GameObject prefab = ability.visibleIndicatorPrefab;
                if (prefab != null)
                {
                    return prefab;
                }
            }

            return null;
        }

        private static float MeasureRadius(GameObject ring)
        {
            float radius = 0f;
            Renderer[] renderers = ring.GetComponentsInChildren<Renderer>(true);
            if (renderers == null)
            {
                return 0f;
            }

            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null || !renderer.enabled || renderer is ParticleSystemRenderer || renderer is TrailRenderer)
                {
                    continue;
                }

                Vector3 extents = renderer.bounds.extents;
                float candidate = Mathf.Max(extents.x, extents.z);
                if (candidate > radius)
                {
                    radius = candidate;
                }
            }

            return radius;
        }

        private static void ApplyRingColor(GameObject ring, Color color)
        {
            CircleShapeSprite shape = ring.GetComponentInChildren<CircleShapeSprite>(true);
            if (shape != null)
            {
                shape.SetColor(color);
                return;
            }

            SpriteRenderer sprite = ring.GetComponentInChildren<SpriteRenderer>(true);
            if (sprite != null)
            {
                sprite.color = color;
            }
        }

        private static GameObject CreateLineRing()
        {
            if (_fallbackMaterial == null)
            {
                return null;
            }

            GameObject go = new GameObject("FiveAugments_LmbMinesLandingRing");
            LineRenderer line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.loop = true;
            line.alignment = LineAlignment.TransformZ;
            line.textureMode = LineTextureMode.Stretch;
            line.numCornerVertices = 2;
            line.numCapVertices = 2;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.sharedMaterial = _fallbackMaterial;
            line.positionCount = LineSegments;
            return go;
        }

        private static void UpdateLineRing(GameObject ring, Vector3 center, float radius, Color color)
        {
            LineRenderer line = ring.GetComponent<LineRenderer>();
            if (line == null)
            {
                return;
            }

            float width = Mathf.Clamp(radius * 0.08f, 0.08f, 0.35f);
            line.startWidth = width;
            line.endWidth = width;
            line.startColor = color;
            line.endColor = color;
            for (int i = 0; i < LineSegments; i++)
            {
                float angle = i * (2f * Mathf.PI / LineSegments);
                line.SetPosition(i, new Vector3(
                    center.x + Mathf.Cos(angle) * radius,
                    center.y,
                    center.z + Mathf.Sin(angle) * radius));
            }
        }
    }
}
