using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Local;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    internal sealed class ZookMinesCast
    {
        internal const float Range = 6f;
        private const byte Confirm = 250;
        private const byte Cancel = 251;
        internal static readonly Dictionary<IntPtr, ZookMinesCast> Active = new Dictionary<IntPtr, ZookMinesCast>();

        private readonly RocketAbility _rocket;
        private readonly WaitForInputSubroutine _wait;
        private readonly WaitForInputSubroutine _start;
        private readonly AimSubroutine _aim;
        private readonly AimConstraintSubroutine _constraint;
        private readonly MouseIndicatorSubroutine _indicator;
        private bool _aiming;

        internal Vector3? Target { get; private set; }
        internal IntPtr Owner => _rocket.entityManager.Pointer;

        private ZookMinesCast(RocketAbility rocket, WaitForInputSubroutine wait, MineFieldAbility ultimate,
            WaitForInputSubroutine ultimateWait, AimConstraintSubroutine ultimateConstraint)
        {
            _rocket = rocket;
            _wait = wait;
            _start = new WaitForInputSubroutine(rocket, Confirm, ultimateWait.inputType,
                wait.blockedCastFlags, ultimateWait.inputSource, rocket.TRIGGER_NONE);
            _aim = new AimSubroutine(rocket, Confirm, Cancel);
            if (ultimateConstraint != null)
            {
                _constraint = new AimConstraintSubroutine(rocket, ultimateConstraint.aimed, ultimateConstraint.assist,
                    ultimateConstraint.cardinal, ultimateConstraint.move, Range, ultimateConstraint.source);
            }

            var nativeIndicator = ultimate.indicatorSubroutine?.GetIndicatorObject();
            _indicator = new MouseIndicatorSubroutine(rocket, ultimate.indicatorPrefab,
                ultimate.indicatorMouseHalfScale, ultimate.indicatorBaseHalfScale, ultimate.indicatorOffset,
                Range, nativeIndicator != null ? nativeIndicator.angleSpread : 0f,
                ultimate.indicatorRotateWithDirection, nativeIndicator != null && nativeIndicator.collidesWithObstacles);
        }

        internal static ZookMinesCast Create(RocketAbility rocket, WaitForInputSubroutine wait)
        {
            MineFieldAbility ultimate = null;
            var abilities = rocket.charAbilities?.abilities;
            if (abilities != null)
            {
                for (int i = 0; i < abilities.Length && ultimate == null; i++)
                {
                    ultimate = abilities[i]?.TryCast<MineFieldAbility>();
                }
            }

            var nativeRoutines = ultimate?.fsm?.allSubroutines;
            if (nativeRoutines == null || ultimate.indicatorPrefab == null)
            {
                return null;
            }

            WaitForInputSubroutine ultimateWait = null;
            AimConstraintSubroutine ultimateConstraint = null;
            for (int i = 0; i < nativeRoutines.Count; i++)
            {
                var routine = nativeRoutines[i];
                ultimateWait ??= routine?.TryCast<WaitForInputSubroutine>();
                ultimateConstraint ??= routine?.TryCast<AimConstraintSubroutine>();
            }

            return ultimateWait == null ? null : new ZookMinesCast(rocket, wait, ultimate, ultimateWait, ultimateConstraint);
        }

        internal bool IsNativeStarter(WaitForInputSubroutine wait) => wait.Pointer == _start.Pointer;

        internal byte Tick(float dt, Command command, bool resim)
        {
            if (!_aiming)
            {
                if (_start.OnTick(dt, command, resim) != Confirm)
                {
                    return _rocket.TRIGGER_NONE;
                }

                Target = null;
                _aiming = true;
                _aim.OnEnter(dt, command, resim);
                _constraint?.OnEnter(dt, command, resim);
                _indicator.OnEnter(dt, command, resim);
            }

            byte transition = _aim.OnTick(dt, command, resim);
            if (transition == Confirm)
            {
                Vector3 origin = _rocket.entityManager.transform.position;
                Vector3 direction = command.worldMousePos - origin;
                direction.y = 0f;
                Target = origin + Vector3.ClampMagnitude(direction, Range);
                Leave(dt, command, resim);
                return _wait.trigger;
            }

            if (transition == Cancel)
            {
                Leave(dt, command, resim);
            }

            return _rocket.TRIGGER_NONE;
        }

        internal void Leave(float dt, Command command, bool resim)
        {
            if (!_aiming)
            {
                return;
            }

            _aiming = false;
            _indicator.OnExit(dt, command, resim);
            _constraint?.OnExit(dt, command, resim);
            _aim.OnExit(dt, command, resim);
        }

        internal void Dispose()
        {
            _indicator.DeBuild();
        }
    }

    [HarmonyPatch(typeof(WaitForInputSubroutine), "OnTick")]
    internal static class ZookMinesNativeAimPatch
    {
        private static bool Prefix(WaitForInputSubroutine __instance, float __0, Command __1, bool __2, ref byte __result)
        {
            var rocket = __instance.ability?.TryCast<RocketAbility>();
            if (rocket == null || __1 == null)
            {
                return true;
            }

            ZookMinesCast.Active.TryGetValue(rocket.Pointer, out ZookMinesCast cast);
            if (cast != null && cast.IsNativeStarter(__instance))
            {
                return true;
            }

            if (rocket.charPassives == null || !rocket.charPassives.IsPassiveActive(145))
            {
                cast?.Leave(__0, __1, __2);
                return true;
            }

            if (cast == null)
            {
                cast = ZookMinesCast.Create(rocket, __instance);
                if (cast == null)
                {
                    return true;
                }

                ZookMinesCast.Active.Add(rocket.Pointer, cast);
            }

            __result = cast.Tick(__0, __1, __2);
            return false;
        }
    }

    [HarmonyPatch(typeof(WaitForInputSubroutine), "OnExit")]
    internal static class ZookMinesAimExitPatch
    {
        private static void Prefix(WaitForInputSubroutine __instance, float __0, Command __1, bool __2)
        {
            var ability = __instance.ability;
            if (ability != null && ZookMinesCast.Active.TryGetValue(ability.Pointer, out ZookMinesCast cast))
            {
                cast.Leave(__0, __1, __2);
            }
        }
    }

    [HarmonyPatch(typeof(Ability), "OnDestroy")]
    internal static class ZookMinesAimCleanupPatch
    {
        private static void Prefix(Ability __instance)
        {
            if (ZookMinesCast.Active.Remove(__instance.Pointer, out ZookMinesCast cast))
            {
                cast.Dispose();
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines), "ShootMines")]
    internal static class ZookMinesFlightPatch
    {
        [ThreadStatic] internal static IntPtr Shooting;
        [ThreadStatic] internal static Vector3 Offset;

        private static void Prefix(P_CharAugment_Zook_LmbMines __instance, Vector3 direction)
        {
            Shooting = IntPtr.Zero;
            var entity = __instance.entityManager;
            var config = __instance.config;
            if (entity == null || config == null)
            {
                return;
            }

            foreach (ZookMinesCast cast in ZookMinesCast.Active.Values)
            {
                if (cast.Owner != entity.Pointer || cast.Target is not Vector3 target)
                {
                    continue;
                }

                Vector3 origin = entity.transform.position;
                direction.y = 0f;
                Vector3 nativeCenter = origin + direction.normalized * config.spawnDistance;
                Offset = target - nativeCenter;
                Offset.y = 0f;
                Shooting = __instance.Pointer;
                break;
            }
        }

        private static void Postfix() => Shooting = IntPtr.Zero;
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines), "SpawnMine")]
    internal static class ZookMinesLandingPatch
    {
        private static void Prefix(P_CharAugment_Zook_LmbMines __instance, ref Vector3 landingPoint)
        {
            if (ZookMinesFlightPatch.Shooting == __instance.Pointer)
            {
                landingPoint += ZookMinesFlightPatch.Offset;
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Zook_LmbMines.Config), "GetDescription")]
    internal static class ZookMinesDescriptionPatch
    {
        private static void Postfix(ref string __result)
        {
            __result += " Hold Basic Attack to aim, then release to lob the mines up to 6 units away.";
        }
    }
}
