using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Game;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.Player;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// Targeted polish patches for vaulted character augments:
    /// - 393 (Anna - Tornado Blast): spawns a visual-only tornado VFX at the start of the ult.
    /// - 118 (Skinny - Scythe Storm): reduces bonus size-scaling growth by 25%.
    /// - 23 (Bishop - Big Mouth): syncs the AoE VFXSpawn scale with the real hitbox radius.
    /// - 136 (Teevee - More Lasers): logs castingTime vs augCastingTime for animation sync verification.
    /// </summary>
    internal static class VaultedAugmentPolish
    {
        private static GameObject _tornadoVfxPrefab;
        private static bool _searchedTornadoVfx;
        private static readonly HashSet<IntPtr> _softenedTornadoConfigs = new HashSet<IntPtr>();
        private static GameObject _activeTornadoVfx;
        private static EntityManager _activeTornadoEm;
        private static TornadoAbility _activeTornadoAbility;
        private static int _activeTornadoAnnaPlayerId = -1;
        private static int _activeTornadoAnnaTeamId = -1;
        private static float _activeTornadoRadius = 5.0f;
        private static float _activeTornadoRemaining;
        private static long _lastTornadoStartTicks;
        private static readonly List<EntityManager> _cachedEnemies = new List<EntityManager>();
        private const float TornadoPullSpeed = 2.4f;
        private const float TornadoMinStopDist = 0.65f;
        private static bool _adjustedSeismicScale;
        private static int _bigMouthLogs;
        private static bool _loggedReducedLaser;

        internal static bool IsPulsingTornado => false;

        private const float KiddoRevealMaxDuration = 5.0f;
        private sealed class ActiveRevealEntry
        {
            public SE_Revealed Effect;
            public float Remaining;
        }
        private static readonly List<ActiveRevealEntry> _activeReveals = new List<ActiveRevealEntry>();

        internal static void OnRevealActivated(SE_Revealed instance, ref float duration, int otherPlayerId, string source)
        {
            if (instance == null)
            {
                return;
            }

            try
            {
                float origDur = duration;
                // Keep the reveal active for 5.0s after the LAST tick (secondary/burn damage refreshes it).
                duration = KiddoRevealMaxDuration;

                // Track this reveal so even if revealedLocks gets stuck, it ALWAYS turns off 5s after the last hit.
                IntPtr ptr = instance.Pointer;
                bool found = false;
                for (int i = 0; i < _activeReveals.Count; i++)
                {
                    var e = _activeReveals[i];
                    if (e.Effect != null && e.Effect.Pointer == ptr)
                    {
                        e.Remaining = KiddoRevealMaxDuration;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    _activeReveals.Add(new ActiveRevealEntry { Effect = instance, Remaining = KiddoRevealMaxDuration });
                }

                MelonLogger.Msg(
                    $"[FiveAugments.Polish] SE_Revealed.{source}: dur={origDur:F2}s -> {duration:F2}s, " +
                    $"locks={instance.revealedLocks}, owner={otherPlayerId} (countdown reset to 5.0s).");
            }
            catch
            {
            }
        }

        internal static void TickKiddoReveal(float dt)
        {
            if (_activeReveals.Count == 0)
            {
                return;
            }

            for (int i = _activeReveals.Count - 1; i >= 0; i--)
            {
                var e = _activeReveals[i];
                if (e == null || e.Effect == null)
                {
                    _activeReveals.RemoveAt(i);
                    continue;
                }

                e.Remaining -= dt;
                if (e.Remaining <= 0f)
                {
                    try
                    {
                        if (e.Effect.active || e.Effect.revealedLocks > 0)
                        {
                            // Force-clear stuck lock count so x-ray turns off cleanly after 5s.
                            e.Effect.revealedLocks = 1;
                            e.Effect.duration = 0f;
                            e.Effect.Deactivate();
                            MelonLogger.Msg("[FiveAugments.Polish] SE_Revealed expired after 5.0s -> forced Deactivate() to clear x-ray.");
                        }
                    }
                    catch
                    {
                    }
                    _activeReveals.RemoveAt(i);
                }
            }
        }

        private const float BishopBlindMaxDuration = 4.0f;
        private static UICanvasEffect _activeBlindUi;
        private static float _activeBlindRemaining;
        private static bool _blindClearing;

        internal static void OnBlindEffectChanged(UICanvasEffect ui, bool isActive)
        {
            if (_blindClearing)
            {
                return;
            }

            if (isActive && ui != null)
            {
                _activeBlindUi = ui;
                _activeBlindRemaining = BishopBlindMaxDuration;
                MelonLogger.Msg($"[FiveAugments.Polish] Bishop Blind (396) overlay activated -> max {BishopBlindMaxDuration:F1}s safety timer started.");
            }
            else
            {
                _activeBlindUi = null;
                _activeBlindRemaining = 0f;
            }
        }

        internal static void OnBlindReset()
        {
            _activeBlindUi = null;
            _activeBlindRemaining = 0f;
        }

        internal static void TickBishopBlind(float dt)
        {
            if (_activeBlindUi == null || _activeBlindRemaining <= 0f)
            {
                return;
            }

            bool forceClear = false;
            try
            {
                PlayerManager local = PlayerManager.LocalInstance;
                if (local == null || local.isDead || local.spectatorOnly)
                {
                    forceClear = true;
                }
            }
            catch
            {
            }

            _activeBlindRemaining -= dt;
            if (forceClear || _activeBlindRemaining <= 0f)
            {
                try
                {
                    _blindClearing = true;
                    _activeBlindUi.ApplyBlindEffect(false);
                    if (_activeBlindUi.blindEffectCanvasGroup != null)
                    {
                        _activeBlindUi.blindEffectCanvasGroup.alpha = 0f;
                    }
                    MelonLogger.Msg($"[FiveAugments.Polish] Bishop Blind (396) overlay cleared (reason={(forceClear ? "death/spectate" : "4.0s timeout")}).");
                }
                catch
                {
                }
                finally
                {
                    _blindClearing = false;
                    _activeBlindUi = null;
                    _activeBlindRemaining = 0f;
                }
            }
        }

        private const float CloneBombMinimumCooldownSeconds = 0.25f;
        private static readonly long CloneBombMinimumCooldownTicks =
            (long)Math.Ceiling(CloneBombMinimumCooldownSeconds * System.Diagnostics.Stopwatch.Frequency);
        private static readonly Dictionary<IntPtr, long> _cloneBombNextReadyTicks = new Dictionary<IntPtr, long>();

        internal static bool CanShootCloneBomb(HeavyDigitalBeamAbility ability)
        {
            if (ability == null)
            {
                return true;
            }

            long now = System.Diagnostics.Stopwatch.GetTimestamp();
            IntPtr pointer = ability.Pointer;
            if (_cloneBombNextReadyTicks.TryGetValue(pointer, out long readyTicks))
            {
                if (now < readyTicks)
                {
                    return false;
                }

                _cloneBombNextReadyTicks.Remove(pointer);
            }

            if (ability.IsOnCooldown())
            {
                return false;
            }

            // Reserve before the native call so repeated casts in the same tick cannot pass.
            _cloneBombNextReadyTicks[pointer] = now + CloneBombMinimumCooldownTicks;
            return true;
        }

        internal static void OnCloneBombShot(HeavyDigitalBeamAbility ability)
        {
            if (ability == null)
            {
                return;
            }

            try
            {
                var cooldown = ability.cooldownSubroutine;
                float seconds = cooldown != null
                    ? cooldown.GetAdjustedCooldownDuration()
                    : ability.GetAbilityCooldownTime();

                if (cooldown != null)
                {
                    cooldown.SetTimeElapsed(0f);
                    cooldown.ResetCooldownOnEnter(true);
                }

                if (!float.IsFinite(seconds) || seconds < 0f)
                {
                    seconds = ability.baseCooldownTime;
                }

                if (seconds > CloneBombMinimumCooldownSeconds && float.IsFinite(seconds))
                {
                    long ticks = (long)Math.Ceiling(seconds * (double)System.Diagnostics.Stopwatch.Frequency);
                    _cloneBombNextReadyTicks[ability.Pointer] = System.Diagnostics.Stopwatch.GetTimestamp() + ticks;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.Polish] OnCloneBombShot cooldown failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static bool _loggedZookBigJumpBalance;
        private static bool _loggedSashimiMacroBalance;
        private const float JumpAoeCapMult = 1.25f;
        private const float BigJumpCastTimeMultiplier = 1.15f;

        internal static void BalanceZookBigJump(RocketJumpAbility ability)
        {
            if (ability == null || ability.hitboxRadius <= 0.1f)
            {
                return;
            }

            try
            {
                float origR = ability.bigJumpHitboxRadius;
                float origD = ability.bigJumpDistance;
                float originalCastTime = ability.bigJumpJumpCastTime;
                ability.bigJumpJumpCastTime = ability.castingTime * BigJumpCastTimeMultiplier;
                float targetR = ability.hitboxRadius * JumpAoeCapMult;
                float targetD = ability.maxJumpDistance > 0.1f ? ability.maxJumpDistance * JumpAoeCapMult : origD;

                if (origR > targetR)
                {
                    ability.bigJumpHitboxRadius = targetR;
                }
                if (origD > targetD)
                {
                    ability.bigJumpDistance = targetD;
                }

                if (!_loggedZookBigJumpBalance)
                {
                    _loggedZookBigJumpBalance = true;
                    MelonLogger.Msg(
                        $"[FiveAugments.Polish] Zook Big Jump (403) balanced to +25%: " +
                        $"baseR={ability.hitboxRadius:F2}, bigR {origR:F2} -> {ability.bigJumpHitboxRadius:F2}, " +
                        $"baseDist={ability.maxJumpDistance:F2}, bigDist {origD:F2} -> {ability.bigJumpDistance:F2}, " +
                        $"baseCastTime={ability.castingTime:F2}, bigCastTime {originalCastTime:F2} -> {ability.bigJumpJumpCastTime:F2}s.");
                }
            }
            catch
            {
            }
        }

        internal static void SyncZookBigJumpGroundIndicator(RocketJumpAbility ability, ref float radius)
        {
            if (ability == null)
            {
                return;
            }

            try
            {
                bool hasBigJump = false;
                if (ability.entityManager != null && ability.entityManager.playerManager != null)
                {
                    var owned = AugmentRules.CollectOwnedIds(ability.entityManager.playerManager);
                    hasBigJump = owned != null && owned.Contains(403);
                }

                if (hasBigJump && ability.hitboxRadius > 0.1f)
                {
                    radius = ability.hitboxRadius * JumpAoeCapMult;
                }
            }
            catch
            {
            }
        }

        internal static void SyncZookBigJumpIndicatorScale(RocketJumpAbility ability)
        {
            if (ability == null || ability.visibleIndicator == null || ability.hitboxRadius <= 0.1f)
            {
                return;
            }

            try
            {
                bool hasBigJump = false;
                if (ability.entityManager != null && ability.entityManager.playerManager != null)
                {
                    var owned = AugmentRules.CollectOwnedIds(ability.entityManager.playerManager);
                    hasBigJump = owned != null && owned.Contains(403);
                }

                float mult = hasBigJump ? JumpAoeCapMult : 1.0f;
                Vector3 baseScale = ability.visibleIndicatorPrefab != null
                    ? ability.visibleIndicatorPrefab.transform.localScale
                    : Vector3.one;
                ability.visibleIndicator.transform.localScale = new Vector3(
                    baseScale.x * mult,
                    baseScale.y,
                    baseScale.z * mult);
            }
            catch
            {
            }
        }

        internal static void BalanceSashimiMacroModule(JumpDropAbility ability)
        {
            if (ability == null)
            {
                return;
            }

            try
            {
                Vector2 baseMouse = ability.indicatorMouseHalfScale;
                Vector2 origAug = ability.indicatorAugMouseHalfScale;
                if (baseMouse.x > 0.01f || baseMouse.y > 0.01f)
                {
                    Vector2 targetAug = baseMouse * JumpAoeCapMult;
                    if (origAug.x > targetAug.x || origAug.y > targetAug.y)
                    {
                        ability.indicatorAugMouseHalfScale = targetAug;
                    }
                }

                if (!_loggedSashimiMacroBalance)
                {
                    _loggedSashimiMacroBalance = true;
                    MelonLogger.Msg(
                        $"[FiveAugments.Polish] Sashimi Macro Module (107) ground indicator balanced to +25%: " +
                        $"baseMouse=({baseMouse.x:F2},{baseMouse.y:F2}), augMouse ({origAug.x:F2},{origAug.y:F2}) -> " +
                        $"({ability.indicatorAugMouseHalfScale.x:F2},{ability.indicatorAugMouseHalfScale.y:F2}), baseR={ability.hitboxRadius:F2}.");
                }
            }
            catch
            {
            }
        }

        internal static void SyncSashimiJumpIndicatorScale(JumpDropAbility ability)
        {
            if (ability == null || ability.visibleIndicator == null)
            {
                return;
            }

            try
            {
                bool hasMacro = false;
                if (ability.entityManager != null && ability.entityManager.playerManager != null)
                {
                    var owned = AugmentRules.CollectOwnedIds(ability.entityManager.playerManager);
                    hasMacro = owned != null && owned.Contains(107);
                }

                float mult = hasMacro ? JumpAoeCapMult : 1.0f;
                Vector3 baseScale = ability.visibleIndicatorPrefab != null
                    ? ability.visibleIndicatorPrefab.transform.localScale
                    : Vector3.one;
                ability.visibleIndicator.transform.localScale = new Vector3(
                    baseScale.x * mult,
                    baseScale.y,
                    baseScale.z * mult);
            }
            catch
            {
            }
        }

        internal static bool ShouldDebounceTornadoStart()
        {
            long now = DateTime.UtcNow.Ticks;
            if ((now - _lastTornadoStartTicks) < TimeSpan.FromMilliseconds(200).Ticks)
            {
                return true;
            }

            _lastTornadoStartTicks = now;
            return false;
        }

        internal static void ScaleTornadoPullTick(SE_Pulled instance, ref float dt)
        {
            // Native SE_Pulled is disabled for Anna's 393 (replaced by our smooth AoE pull in TickTornadoPull).
            // Kept as a no-op safety guard in case an existing SE_Pulled from Anna is still ticking.
            try
            {
                if (instance != null && _activeTornadoRemaining > 0f && _activeTornadoAnnaPlayerId >= 0 &&
                    instance.otherPlayerId == _activeTornadoAnnaPlayerId)
                {
                    dt = 0f;
                }
            }
            catch
            {
            }
        }

        internal static void SoftenTornadoPull(P_CharAugment_Anna_TornadoPull instance)
        {
            try
            {
                if (instance == null || instance.config == null)
                {
                    return;
                }

                IntPtr cfgPtr = instance.config.Pointer;
                if (cfgPtr == IntPtr.Zero || !_softenedTornadoConfigs.Add(cfgPtr))
                {
                    return;
                }

                // Remove native SE_Pulled from 393 so it doesn't even run a single instant tick on cast.
                // Our smooth AoE pull in TickTornadoPull handles enemy players/bots inside/entering the radius.
                var effects = instance.config.statusEffects;
                if (effects != null)
                {
                    for (int i = effects.Count - 1; i >= 0; i--)
                    {
                        StatusEffectInfo info = effects[i];
                        if (info == null) continue;
                        string seName = info.statusEffect != null ? (info.statusEffect.name ?? string.Empty) : string.Empty;
                        bool isPull =
                            seName.IndexOf("pull", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            (info.statusEffect != null && info.statusEffect.TryCast<SE_Pulled_SO>() != null);
                        if (isPull)
                        {
                            effects.RemoveAt(i);
                            MelonLogger.Msg($"[FiveAugments.Polish] Anna TornadoBlast (393) removed native '{seName}' (replaced with smooth player-only AoE pull at {TornadoPullSpeed:F1} m/s).");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.Polish] SoftenTornadoPull failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static float GetAnnaUltDuration(P_CharAugment_Anna_TornadoPull instance)
        {
            float ultDuration = 3.0f;
            try
            {
                if (instance != null && instance.entityManager != null)
                {
                    TornadoAbility ta = instance.entityManager.GetComponentInChildren<TornadoAbility>(true);
                    if (ta != null && ta.tornadoTime > 0.3f)
                    {
                        ultDuration = ta.tornadoTime;
                    }
                }
            }
            catch
            {
            }

            return ultDuration;
        }

        private static bool _searchedDieDieDie;
        private static readonly HashSet<int> _dieDieDieIds = new HashSet<int>();

        private static void EnsureDieDieDieIds(int configId)
        {
            if (_searchedDieDieDie)
            {
                return;
            }
            _searchedDieDieDie = true;
            if (configId >= 0)
            {
                _dieDieDieIds.Add(configId);
            }

            try
            {
                Il2CppArrayBase<PassiveSO> all = Resources.FindObjectsOfTypeAll<PassiveSO>();
                if (all == null)
                {
                    return;
                }

                for (int i = 0; i < all.Length; i++)
                {
                    PassiveSO p = all[i];
                    if (p == null) continue;
                    string n = p.name ?? string.Empty;
                    if (n.IndexOf("diediedie", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        n.IndexOf("die die die", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        _dieDieDieIds.Add(p.id);
                        MelonLogger.Msg($"[FiveAugments.Polish] Found Die Die Die PassiveSO: id={p.id}, name='{n}'.");
                    }
                }
            }
            catch
            {
            }
        }

        internal static void BeginContinuousTornadoPull(P_CharAugment_Anna_TornadoPull instance)
        {
            if (instance == null)
            {
                return;
            }

            _activeTornadoEm = instance.entityManager;
            _activeTornadoAbility = null;
            _activeTornadoAnnaPlayerId = -1;
            _activeTornadoAnnaTeamId = -1;
            float baseR = (instance.config != null && instance.config.explosionRadius > 0.5f)
                ? instance.config.explosionRadius
                : 5.0f;
            _activeTornadoRadius = baseR;

            try
            {
                if (instance.entityManager != null && instance.entityManager.playerManager != null)
                {
                    _activeTornadoAnnaPlayerId = instance.entityManager.playerManager.playerId;
                    _activeTornadoAnnaTeamId = instance.entityManager.playerManager.teamId;
                }
            }
            catch
            {
            }

            float ultDuration = GetAnnaUltDuration(instance);
            _activeTornadoRemaining = ultDuration;

            float taAreaRadius = -1f;
            float taTornadoTime = -1f;
            float dddMult = instance.config != null ? instance.config.diediedieMult : -1f;
            int dddId = (instance.config != null && instance.config.diediedie != null) ? instance.config.diediedie.id : -1;
            bool hasDdd = false;

            // Match Die Die Die (bigger ult radius & duration) when active.
            try
            {
                if (instance.entityManager != null)
                {
                    TornadoAbility ta = instance.entityManager.GetComponentInChildren<TornadoAbility>(true);
                    if (ta != null)
                    {
                        _activeTornadoAbility = ta;
                        taAreaRadius = ta.areaRadius;
                        taTornadoTime = ta.tornadoTime;
                        if (ta.areaRadius > _activeTornadoRadius)
                        {
                            _activeTornadoRadius = ta.areaRadius;
                        }
                    }
                }

                if (instance.config != null && instance.config.diediedie != null && instance.config.diediedieMult > 1.0f)
                {
                    EnsureDieDieDieIds(dddId);
                    if (instance.entityManager != null && instance.entityManager.playerManager != null)
                    {
                        var ownedIds = AugmentRules.CollectOwnedIds(instance.entityManager.playerManager);
                        if (ownedIds != null)
                        {
                            foreach (int oid in ownedIds)
                            {
                                if (_dieDieDieIds.Contains(oid))
                                {
                                    hasDdd = true;
                                    dddId = oid;
                                    break;
                                }
                            }
                        }

                        if (hasDdd)
                        {
                            float scaledR = baseR * instance.config.diediedieMult;
                            if (scaledR > _activeTornadoRadius)
                            {
                                _activeTornadoRadius = scaledR;
                            }
                        }
                    }
                }

                float hitboxR = TryReadTornadoHitboxRadius(_activeTornadoAbility);
                if (hitboxR > _activeTornadoRadius)
                {
                    _activeTornadoRadius = hitboxR;
                }
            }
            catch
            {
            }

            // Scan enemies ONCE at ult start (never inside TickTornadoPull) to avoid FPS drops.
            RefreshEnemyCache();
            MelonLogger.Msg(
                $"[FiveAugments.Polish] Anna TornadoBlast (393) smooth AoE pull started: " +
                $"dur={ultDuration:F2}s, radius={_activeTornadoRadius:F2}m (base={baseR:F2}, taArea={taAreaRadius:F2}, taTime={taTornadoTime:F2}, dddId={dddId}, hasDdd={hasDdd}, dddMult={dddMult:F2}), " +
                $"speed={TornadoPullSpeed:F1} m/s, enemies={_cachedEnemies.Count}.");
        }

        private static float TryReadTornadoHitboxRadius(TornadoAbility ta)
        {
            if (ta == null || ta.currentHitbox == null)
            {
                return -1f;
            }

            try
            {
                GameObject hb = ta.currentHitbox;
                Vector3 ls = hb.transform != null ? hb.transform.lossyScale : Vector3.one;
                float scaleMax = Mathf.Max(Mathf.Abs(ls.x), Mathf.Abs(ls.z));

                SphereCollider sc = hb.GetComponentInChildren<SphereCollider>(true);
                if (sc != null)
                {
                    return sc.radius * scaleMax;
                }

                CapsuleCollider cc = hb.GetComponentInChildren<CapsuleCollider>(true);
                if (cc != null)
                {
                    return cc.radius * scaleMax;
                }
            }
            catch
            {
            }

            return -1f;
        }

        private static void RefreshEnemyCache()
        {
            _cachedEnemies.Clear();
            if (_activeTornadoEm == null)
            {
                return;
            }

            try
            {
                // 1) All real players & bots (PlayerManager objects), skipping self and teammates.
                Il2CppArrayBase<PlayerManager> players = UnityEngine.Object.FindObjectsOfType<PlayerManager>();
                if (players != null)
                {
                    for (int i = 0; i < players.Length; i++)
                    {
                        PlayerManager pm = players[i];
                        if (pm == null || pm.playerId == _activeTornadoAnnaPlayerId) continue;
                        if (_activeTornadoAnnaTeamId >= 0 && pm.teamId == _activeTornadoAnnaTeamId) continue;

                        EntityManager em = pm.GetComponentInChildren<EntityManager>(true) ?? pm.GetComponentInParent<EntityManager>();
                        if (em != null && em.Pointer != _activeTornadoEm.Pointer && em.transform != null)
                        {
                            _cachedEnemies.Add(em);
                        }
                    }
                }

                // 2) Fallback: EntityManagers that have movement (bots/NPCs/dummies) but NOT map props (fishing machine, crates, etc.).
                if (_cachedEnemies.Count == 0)
                {
                    Il2CppArrayBase<EntityManager> all = UnityEngine.Object.FindObjectsOfType<EntityManager>();
                    if (all != null)
                    {
                        for (int i = 0; i < all.Length; i++)
                        {
                            EntityManager em = all[i];
                            if (em == null || em.Pointer == _activeTornadoEm.Pointer || em.transform == null) continue;
                            if (_activeTornadoAnnaTeamId >= 0 && em.playerManager != null && em.playerManager.teamId == _activeTornadoAnnaTeamId) continue;

                            string n = em.gameObject != null ? (em.gameObject.name ?? string.Empty) : string.Empty;
                            string nl = n.ToLowerInvariant();
                            if (nl.Contains("fish") || nl.Contains("prop") || nl.Contains("crate") || nl.Contains("barrel") || nl.Contains("box") || nl.Contains("tree"))
                            {
                                continue;
                            }

                            // Require EntityMovement or CharAbilities so static map props are never pulled.
                            if (em.GetComponent<EntityMovement>() != null || em.GetComponent<CharAbilities>() != null)
                            {
                                _cachedEnemies.Add(em);
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        internal static void TickTornadoPull(float dt)
        {
            if (_activeTornadoRemaining <= 0f)
            {
                return;
            }

            if (_activeTornadoEm == null || _activeTornadoEm.transform == null)
            {
                _activeTornadoRemaining = 0f;
                _activeTornadoEm = null;
                _activeTornadoAnnaPlayerId = -1;
                _cachedEnemies.Clear();
                if (_activeTornadoVfx != null)
                {
                    UnityEngine.Object.Destroy(_activeTornadoVfx);
                    _activeTornadoVfx = null;
                }
                return;
            }

            Vector3 annaPos = _activeTornadoEm.transform.position;

            // Keep the tornado VFX following Anna for the entire ult duration.
            if (_activeTornadoVfx != null)
            {
                _activeTornadoVfx.transform.position = annaPos;
            }

            // Expand pull radius automatically if Die Die Die scaled the active ult hitbox after frame 0.
            float liveHitboxR = TryReadTornadoHitboxRadius(_activeTornadoAbility);
            if (liveHitboxR > _activeTornadoRadius + 0.05f)
            {
                _activeTornadoRadius = liveHitboxR;
            }

            float radiusSqr = _activeTornadoRadius * _activeTornadoRadius;
            float maxStep = TornadoPullSpeed * dt;

            for (int i = 0; i < _cachedEnemies.Count; i++)
            {
                EntityManager em = _cachedEnemies[i];
                if (em == null || em.transform == null)
                {
                    continue;
                }

                Vector3 ePos = em.transform.position;
                Vector3 toAnna = annaPos - ePos;
                toAnna.y = 0f;
                float distSqr = toAnna.sqrMagnitude;

                if (distSqr > radiusSqr)
                {
                    continue;
                }

                float dist = Mathf.Sqrt(distSqr);
                if (dist <= TornadoMinStopDist)
                {
                    continue;
                }

                float step = Mathf.Min(maxStep, dist - TornadoMinStopDist);
                Vector3 newPos = ePos + (toAnna / dist) * step;
                em.transform.position = newPos;
            }

            _activeTornadoRemaining -= dt;
            if (_activeTornadoRemaining <= 0f)
            {
                _activeTornadoEm = null;
                _activeTornadoAbility = null;
                _activeTornadoAnnaPlayerId = -1;
                _cachedEnemies.Clear();
                if (_activeTornadoVfx != null)
                {
                    UnityEngine.Object.Destroy(_activeTornadoVfx);
                    _activeTornadoVfx = null;
                }
            }
        }

        internal static void SpawnTornadoStartVfx(P_CharAugment_Anna_TornadoPull instance)
        {
            try
            {
                if (instance == null)
                {
                    return;
                }

                if (!_searchedTornadoVfx)
                {
                    _searchedTornadoVfx = true;
                    ResolveTornadoVfx();
                }

                if (_tornadoVfxPrefab == null)
                {
                    return;
                }

                if (instance.entityManager == null || instance.entityManager.transform == null)
                {
                    return;
                }

                if (_activeTornadoVfx != null)
                {
                    UnityEngine.Object.Destroy(_activeTornadoVfx);
                    _activeTornadoVfx = null;
                }

                float ultDuration = GetAnnaUltDuration(instance);
                Vector3 pos = instance.entityManager.transform.position;

                GameObject vis = UnityEngine.Object.Instantiate(_tornadoVfxPrefab, pos, Quaternion.identity);
                if (vis != null)
                {
                    vis.SetActive(true);
                    float radius = (instance.config != null && instance.config.explosionRadius > 0.1f)
                        ? instance.config.explosionRadius
                        : 4.5f;
                    if (_activeTornadoRadius > radius)
                    {
                        radius = _activeTornadoRadius;
                    }
                    float scale = Mathf.Clamp(radius / 2.25f, 1.3f, 4.0f);
                    vis.transform.localScale = _tornadoVfxPrefab.transform.localScale * scale;
                    SetParticleScalingHierarchy(vis);
                    Il2CppArrayBase<ParticleSystem> systems = vis.GetComponentsInChildren<ParticleSystem>(true);
                    if (systems != null)
                    {
                        for (int i = 0; i < systems.Length; i++)
                        {
                            ParticleSystem ps = systems[i];
                            if (ps != null)
                            {
                                ps.loop = true;
                                ps.Play(true);
                            }
                        }
                    }

                    _activeTornadoVfx = vis;
                    MelonLogger.Msg($"[FiveAugments.Polish] Spawned Anna TornadoBlast VFX '{_tornadoVfxPrefab.name}' at {pos} (scale={scale:F2}, dur={ultDuration:F2}s, loop=true, following=true).");
                    UnityEngine.Object.Destroy(vis, ultDuration + 0.1f);
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.Polish] TornadoBlast VFX failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void ResolveTornadoVfx()
        {
            try
            {
                Il2CppArrayBase<GameObject> gos = Resources.FindObjectsOfTypeAll<GameObject>();
                GameObject preferred = null;
                int loggedCandidates = 0;

                if (gos != null)
                {
                    // Prefer the spinning-pole / map tornado VFX (Cache) over Anna's subtle spawn burst.
                    for (int i = 0; i < gos.Length; i++)
                    {
                        GameObject go = gos[i];
                        if (go == null) continue;
                        string n = go.name ?? string.Empty;
                        if (n.Contains("(Clone)", StringComparison.OrdinalIgnoreCase)) continue;
                        string nl = n.ToLowerInvariant();

                        bool isTornadoLike =
                            nl.Contains("tornado") || nl.Contains("whirl") ||
                            nl.Contains("vortex") || nl.Contains("cyclone") || nl.Contains("swirl");
                        if (!isTornadoLike) continue;

                        if (loggedCandidates < 12)
                        {
                            loggedCandidates++;
                            MelonLogger.Msg($"[FiveAugments.Polish] Tornado VFX candidate: '{n}'.");
                        }

                        if (!n.StartsWith("VFX_", StringComparison.OrdinalIgnoreCase)) continue;

                        // Prefer non-Anna (map/env/spin/pole/cache) tornado VFX first.
                        if (!nl.Contains("anna") && (nl.Contains("tornado") || nl.Contains("vortex") || nl.Contains("whirl")))
                        {
                            preferred = go;
                            break;
                        }

                        if (preferred == null)
                        {
                            preferred = go;
                        }
                    }
                }

                if (preferred != null)
                {
                    _tornadoVfxPrefab = preferred;
                    MelonLogger.Msg($"[FiveAugments.Polish] Selected Tornado VFX: '{_tornadoVfxPrefab.name}'.");
                    return;
                }

                Il2CppArrayBase<TornadoAbility> abilities = Resources.FindObjectsOfTypeAll<TornadoAbility>();
                if (abilities != null)
                {
                    for (int i = 0; i < abilities.Length; i++)
                    {
                        TornadoAbility ta = abilities[i];
                        if (ta == null || ta.spellPrefab == null) continue;
                        VFXSpawn vs = ta.spellPrefab.GetComponentInChildren<VFXSpawn>(true);
                        if (vs != null)
                        {
                            _tornadoVfxPrefab = vs.VFXFollowPrefab ?? vs.VFXCastPrefab ?? vs.VFXDestroyPrefab;
                            if (_tornadoVfxPrefab != null)
                            {
                                MelonLogger.Msg($"[FiveAugments.Polish] Fallback Tornado VFX from TornadoAbility: '{_tornadoVfxPrefab.name}'.");
                                return;
                            }
                        }
                    }
                }

                MelonLogger.Msg("[FiveAugments.Polish] No Tornado VFX prefab found in memory yet.");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.Polish] ResolveTornadoVfx failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static void AdjustSeismicSlashScale(P_CharAugment_Skinny_SeismicSlash instance)
        {
            if (_adjustedSeismicScale || instance == null || instance.config == null)
            {
                return;
            }

            try
            {
                float raw = instance.config.scaleMult;
                if (raw > 1.0f)
                {
                    // Reduce bonus size-scaling growth by 25%.
                    float adjusted = 1.0f + (raw - 1.0f) * 0.75f;
                    instance.config.scaleMult = adjusted;
                    _adjustedSeismicScale = true;
                    MelonLogger.Msg($"[FiveAugments.Polish] Skinny ScytheStorm (118) scaleMult adjusted: {raw:F2} -> {adjusted:F2} (-25% bonus growth).");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.Polish] AdjustSeismicSlashScale failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static bool _loggedBigMouthTiming;

        internal static void SyncBigMouthTiming(P_CharAugment_Bishop_BigMouth instance)
        {
            if (instance == null)
            {
                return;
            }

            try
            {
                SpriestSnareAbility snare = instance.snareAbility;
                if (snare == null || snare.impactTime <= 0f)
                {
                    return;
                }

                float origBig = snare.bigSnareImpactTime;
                snare.bigSnareImpactTime = snare.impactTime;
                if (instance.config != null)
                {
                    instance.config.impactTime = snare.impactTime;
                }

                if (!_loggedBigMouthTiming)
                {
                    _loggedBigMouthTiming = true;
                    MelonLogger.Msg(
                        $"[FiveAugments.Polish] Bishop BigMouth (23) cast/impact time reset to original: " +
                        $"bigSnareImpactTime {origBig:F3} -> {snare.impactTime:F3}.");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.Polish] SyncBigMouthTiming failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static void SyncBigMouthAoe(P_CharAugment_Bishop_BigMouth instance, GameObject hitboxObj)
        {
            try
            {
                if (instance == null || hitboxObj == null)
                {
                    return;
                }

                SpriestSnareAbility snare = instance.snareAbility;
                if (snare == null)
                {
                    return;
                }

                VFXSpawn vs = hitboxObj.GetComponentInChildren<VFXSpawn>(true);
                Vector3 origHitScale = hitboxObj.transform != null ? hitboxObj.transform.localScale : Vector3.one;
                float origVfxScale = vs != null ? vs.vfxScale : -1f;

                // Keep Big Mouth at exactly +15% size (never double-scale hitbox x vfxScale).
                const float BigMouthScale = 1.15f;
                if (hitboxObj.transform != null)
                {
                    hitboxObj.transform.localScale = new Vector3(BigMouthScale, BigMouthScale, BigMouthScale);
                }
                if (vs != null)
                {
                    vs.vfxScale = 1.0f;
                }

                if (_bigMouthLogs < 5)
                {
                    _bigMouthLogs++;
                    MelonLogger.Msg(
                        $"[FiveAugments.Polish] Bishop BigMouth (23) hitbox='{hitboxObj.name}' " +
                        $"hitScale {origHitScale} -> ({BigMouthScale:F2}, {BigMouthScale:F2}, {BigMouthScale:F2}) " +
                        $"vfxScale {origVfxScale:F2} -> 1.00.");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.Polish] SyncBigMouthAoe failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static void LogReducedLaserTiming(P_CharAugment_Teevee_ReducedLaser instance)
        {
            if (_loggedReducedLaser)
            {
                return;
            }

            _loggedReducedLaser = true;
            try
            {
                HeavyDigitalBeamAbility beam = UnityEngine.Object.FindObjectOfType<HeavyDigitalBeamAbility>();
                if (beam != null)
                {
                    MelonLogger.Msg(
                        $"[FiveAugments.Polish] Teevee MoreLasers (136) timing: castingTime={beam.castingTime:F2}, " +
                        $"augCastingTime={beam.augCastingTime:F2}, augMaxRecasts={beam.augMaxRecasts}, recoveryTime={beam.recoveryTime:F2}.");
                }
                else
                {
                    MelonLogger.Msg("[FiveAugments.Polish] Teevee MoreLasers (136): HeavyDigitalBeamAbility not found in scene.");
                }
            }
            catch
            {
            }
        }

        private static void SetParticleScalingHierarchy(GameObject root)
        {
            if (root == null) return;
            Il2CppArrayBase<ParticleSystem> systems = root.GetComponentsInChildren<ParticleSystem>(true);
            if (systems == null) return;
            for (int i = 0; i < systems.Length; i++)
            {
                ParticleSystem ps = systems[i];
                if (ps == null) continue;
                ParticleSystem.MainModule main = ps.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Anna_TornadoPull), "SpawnHitbox")]
    internal static class AnnaTornadoPullVfxPatch
    {
        [HarmonyPrefix]
        private static void Prefix(P_CharAugment_Anna_TornadoPull __instance)
        {
            VaultedAugmentPolish.SoftenTornadoPull(__instance);
        }

        [HarmonyPostfix]
        private static void Postfix(P_CharAugment_Anna_TornadoPull __instance)
        {
            if (VaultedAugmentPolish.IsPulsingTornado || VaultedAugmentPolish.ShouldDebounceTornadoStart())
            {
                return;
            }

            VaultedAugmentPolish.BeginContinuousTornadoPull(__instance);
            VaultedAugmentPolish.SpawnTornadoStartVfx(__instance);
        }
    }

    /// <summary>
    /// Scales SE_Pulled.OnTick(dt) down during Anna's Tornado Blast (393) ult because SE_Pulled
    /// uses a strong constant config.force (20.0). Scaling dt only for Anna's ult gives a gentle,
    /// continuous pull without affecting any other character's pull abilities.
    /// </summary>
    [HarmonyPatch(typeof(SE_Pulled), "OnTick")]
    internal static class AnnaTornadoSoftPullPatch
    {
        [HarmonyPrefix]
        private static void Prefix(SE_Pulled __instance, ref float dt)
        {
            VaultedAugmentPolish.ScaleTornadoPullTick(__instance, ref dt);
        }
    }

    /// <summary>
    /// Ensures Kiddo's Visions in the Flames (69) x-ray/reveal effect turns off cleanly after 5 seconds
    /// instead of staying stuck active forever (either via long/zero duration or stuck revealedLocks).
    /// </summary>
    [HarmonyPatch(typeof(SE_Revealed), "Activate")]
    internal static class KiddoRevealActivatePatch
    {
        [HarmonyPrefix]
        private static void Prefix(SE_Revealed __instance, ref float _duration, int _otherPlayerId)
        {
            VaultedAugmentPolish.OnRevealActivated(__instance, ref _duration, _otherPlayerId, "Activate");
        }
    }

    [HarmonyPatch(typeof(SE_Revealed), "Reactivate")]
    internal static class KiddoRevealReactivatePatch
    {
        [HarmonyPrefix]
        private static void Prefix(SE_Revealed __instance, ref float _duration, int _otherPlayerId)
        {
            VaultedAugmentPolish.OnRevealActivated(__instance, ref _duration, _otherPlayerId, "Reactivate");
        }
    }

    /// <summary>
    /// Prevents Bishop's Shiny Teeth (396) blind screen overlay from staying stuck permanently
    /// after dying, respawning, switching spectate target, or exceeding its 4.0s duration.
    /// </summary>
    [HarmonyPatch(typeof(UICanvasEffect), "ApplyBlindEffect")]
    internal static class BishopBlindOverlayPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UICanvasEffect __instance, bool isActive)
        {
            VaultedAugmentPolish.OnBlindEffectChanged(__instance, isActive);
        }
    }

    [HarmonyPatch(typeof(UICanvasEffect), "ResetCanvasEffects")]
    internal static class BishopBlindResetPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            VaultedAugmentPolish.OnBlindReset();
        }
    }

    /// <summary>
    /// Enforces the real ability cooldown on Teevee's Clone Bomb (133) so it cannot be spammed.
    /// </summary>
    [HarmonyPatch(typeof(HeavyDigitalBeamAbility), "ShootBomb")]
    internal static class CloneBombCooldownPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(HeavyDigitalBeamAbility __instance)
        {
            return VaultedAugmentPolish.CanShootCloneBomb(__instance);
        }

        [HarmonyPostfix]
        private static void Postfix(HeavyDigitalBeamAbility __instance, bool __runOriginal)
        {
            if (__runOriginal)
            {
                VaultedAugmentPolish.OnCloneBombShot(__instance);
            }
        }
    }

    /// <summary>
    /// Caps Zook's Big Jump (403) AoE and distance bonus at +25% and keeps the ground AoE indicator accurate.
    /// </summary>
    [HarmonyPatch(typeof(RocketJumpAbility), "PreAwake")]
    internal static class ZookBigJumpBalancePatch
    {
        [HarmonyPostfix]
        private static void Postfix(RocketJumpAbility __instance)
        {
            VaultedAugmentPolish.BalanceZookBigJump(__instance);
        }
    }

    [HarmonyPatch(typeof(RocketJumpAbility), "UserCode_RpcSpawnVisibleIndicator__Vector3__Single")]
    internal static class ZookBigJumpIndicatorPatch
    {
        [HarmonyPrefix]
        private static void Prefix(RocketJumpAbility __instance, ref float radius)
        {
            VaultedAugmentPolish.SyncZookBigJumpGroundIndicator(__instance, ref radius);
        }

        [HarmonyPostfix]
        private static void Postfix(RocketJumpAbility __instance)
        {
            VaultedAugmentPolish.SyncZookBigJumpIndicatorScale(__instance);
        }
    }

    /// <summary>
    /// Caps Sashimi's Macro Module (107) jump ground AoE indicator at +25% so it matches the balanced AoE.
    /// </summary>
    [HarmonyPatch(typeof(JumpDropAbility), "PreAwake")]
    internal static class SashimiMacroBalancePatch
    {
        [HarmonyPostfix]
        private static void Postfix(JumpDropAbility __instance)
        {
            VaultedAugmentPolish.BalanceSashimiMacroModule(__instance);
        }
    }

    [HarmonyPatch(typeof(JumpDropAbility), "UserCode_RpcSpawnVisibleIndicator__Vector3")]
    internal static class SashimiMacroIndicatorPatch
    {
        [HarmonyPostfix]
        private static void Postfix(JumpDropAbility __instance)
        {
            VaultedAugmentPolish.SyncSashimiJumpIndicatorScale(__instance);
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Skinny_SeismicSlash), "ActivatePassive")]
    internal static class SkinnySeismicSlashScalePatch
    {
        [HarmonyPrefix]
        private static void Prefix(P_CharAugment_Skinny_SeismicSlash __instance)
        {
            VaultedAugmentPolish.AdjustSeismicSlashScale(__instance);
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Bishop_BigMouth), "OnHitboxSpawned")]
    internal static class BishopBigMouthAoePatch
    {
        [HarmonyPostfix]
        private static void Postfix(P_CharAugment_Bishop_BigMouth __instance, GameObject hitboxObj)
        {
            VaultedAugmentPolish.SyncBigMouthAoe(__instance, hitboxObj);
            VaultedAugmentPolish.SyncBigMouthTiming(__instance);
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Bishop_BigMouth), "ActivatePassive")]
    internal static class BishopBigMouthActivatePatch
    {
        [HarmonyPostfix]
        private static void Postfix(P_CharAugment_Bishop_BigMouth __instance)
        {
            VaultedAugmentPolish.SyncBigMouthTiming(__instance);
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Bishop_BigMouth), "GetImpactTime")]
    internal static class BishopBigMouthImpactTimePatch
    {
        [HarmonyPostfix]
        private static void Postfix(P_CharAugment_Bishop_BigMouth __instance, ref float __result)
        {
            if (__instance != null && __instance.snareAbility != null && __instance.snareAbility.impactTime > 0f)
            {
                __result = __instance.snareAbility.impactTime;
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Bishop_BigMouth), "GetDescription")]
    internal static class BishopBigMouthDescPatch
    {
        [HarmonyPostfix]
        private static void Postfix(ref string __result)
        {
            __result = "Increases the mouth's size by 15%.";
        }
    }

    [HarmonyPatch(typeof(SpriestSnareAbility), "SetBigSnare")]
    internal static class BishopSetBigSnarePatch
    {
        [HarmonyPostfix]
        private static void Postfix(SpriestSnareAbility __instance)
        {
            if (__instance != null && __instance.impactTime > 0f)
            {
                __instance.bigSnareImpactTime = __instance.impactTime;
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Teevee_ReducedLaser), "ActivatePassive")]
    internal static class TeeveeReducedLaserDiagPatch
    {
        [HarmonyPostfix]
        private static void Postfix(P_CharAugment_Teevee_ReducedLaser __instance)
        {
            VaultedAugmentPolish.LogReducedLaserTiming(__instance);
        }
    }

    /// <summary>
    /// Zeroes out Skinny's melee damage whenever Scythe Storm (id=118) is owned, while letting
    /// DoAttack run normally so the ranged storm projectile still fires.
    /// </summary>
    [HarmonyPatch(typeof(AssassinMeleeAbility), "DoAttack")]
    internal static class SkinnyScytheStormNoMeleePatch
    {
        private static int _blockLogs;
        private static bool _dampenedStormPrefabs;
        private static readonly HashSet<IntPtr> _tunedStormAbilities = new HashSet<IntPtr>();
        private static readonly HashSet<IntPtr> _cancelled360Abilities = new HashSet<IntPtr>();

        [HarmonyPrefix]
        private static bool Prefix(
            AssassinMeleeAbility __instance,
            GameObject spellPrefab)
        {
            try
            {
                if (__instance == null || spellPrefab == null || __instance.entityManager == null)
                {
                    return true;
                }

                PlayerManager pm = __instance.entityManager.playerManager;
                if (pm == null)
                {
                    return true;
                }

                bool has118 =
                    AugmentRules.CollectOwnedIds(pm).Contains(118) ||
                    ArenaSettingsGrouping.IsTrainingSecretActive(pm.charId, 118);
                if (!has118)
                {
                    return true;
                }

                // Do NOT zero damage or return false in DoAttack — the ranged storm projectile shares this call/damage.
                // 1) Dampen the storm projectile prefab scale growth by 25% once so it doesn't grow oversized.
                if (!_dampenedStormPrefabs)
                {
                    _dampenedStormPrefabs = true;
                    DampenStormPrefab(__instance.spellAttackStorm);
                    DampenStormPrefab(__instance.spellAttackStormRed);
                }

                // 2) Increase Scythe Storm cooldown (1.75x) so it isn't overly spammable.
                IntPtr abPtr = __instance.Pointer;
                if (abPtr != IntPtr.Zero && _tunedStormAbilities.Add(abPtr))
                {
                    float origStormCd = __instance.stormCdTime;
                    float newStormCd = origStormCd * 1.75f;
                    __instance.stormCdTime = newStormCd;
                    MelonLogger.Msg($"[FiveAugments.Polish] Skinny ScytheStorm (118) stormCdTime: {origStormCd:F2}s -> {newStormCd:F2}s.");
                }

                // 3) Always deactivate 360 Scythe (113) passive while 118 is active (allowed to pick 113 first
                //    then 118, but 118 cancels 113's effect so the ranged projectile doesn't get an oversized radius).
                //    IMPORTANT: Do NOT null out __instance.P_SKINNY_360 — DoAttack checks that reference.
                try
                {
                    if (__instance.entityManager != null && __instance.entityManager.TryGetComponent<CharPassives>(out var cp) && cp != null)
                    {
                        cp.DeactivatePassiveAll(113);
                    }
                }
                catch
                {
                }

                if (_blockLogs < 3)
                {
                    _blockLogs++;
                    MelonLogger.Msg($"[FiveAugments.Polish] Skinny ScytheStorm (118) kept ranged damage active for '{spellPrefab.name}'.");
                }
            }
            catch
            {
            }

            return true;
        }

        private static void DampenStormPrefab(GameObject prefab)
        {
            if (prefab == null)
            {
                return;
            }

            try
            {
                Vector3 origScale = prefab.transform != null ? prefab.transform.localScale : Vector3.one;
                if (prefab.transform != null)
                {
                    Vector3 s = new Vector3(
                        origScale.x > 1.0f ? 1.0f + (origScale.x - 1.0f) * 0.75f : origScale.x * 0.75f,
                        origScale.y > 1.0f ? 1.0f + (origScale.y - 1.0f) * 0.75f : origScale.y * 0.75f,
                        origScale.z > 1.0f ? 1.0f + (origScale.z - 1.0f) * 0.75f : origScale.z * 0.75f);
                    prefab.transform.localScale = s;
                }

                VFXSpawn vs = prefab.GetComponentInChildren<VFXSpawn>(true);
                float origVfx = vs != null ? vs.vfxScale : -1f;
                if (vs != null && vs.vfxScale > 0.1f)
                {
                    vs.vfxScale = vs.vfxScale > 1.0f
                        ? 1.0f + (vs.vfxScale - 1.0f) * 0.75f
                        : vs.vfxScale * 0.75f;
                }

                MelonLogger.Msg(
                    $"[FiveAugments.Polish] Skinny ScytheStorm (118) dampened prefab '{prefab.name}': " +
                    $"scale {origScale} -> {(prefab.transform != null ? prefab.transform.localScale : origScale)}, " +
                    $"vfxScale {origVfx:F2} -> {(vs != null ? vs.vfxScale : -1f):F2}.");
            }
            catch
            {
            }
        }
    }
}
