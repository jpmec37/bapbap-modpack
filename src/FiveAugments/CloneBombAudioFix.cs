using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Local;
using Il2CppFMODUnity;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// Fixes Teevee's vaulted Clone Bomb (id=133) which reuses Eve's Hitbox_Blitz_AOE_Teevee prefab:
    /// - Clears Eve's AudioPlayFmod and StudioEventEmitter components on the bomb prefab.
    /// - Replaces Eve's VFXSpawn slots (VFXCastPrefab / VFXFollowPrefab / VFXDestroyPrefab / VFXImpactPrefab)
    ///   with Teevee's own Clone AOE VFX prefab (from P_CharAugment_Teevee_CloneAOE_SO), scaled to match
    ///   CloneBomb.config.hitboxRadius.
    /// - Plays Teevee's Space/clone SFX (DigitalCloneAbility.sfxTeleportIn) blended with the barrel
    ///   explosion SFX (resolved from PhysicsPropDestroy.sfxDestroy).
    /// </summary>
    internal static class CloneBombAudioFix
    {
        private static EventReference _cloneSfx;
        private static bool _hasCloneSfx;
        private static EventReference _cloneOutSfx;
        private static bool _hasCloneOutSfx;
        private static GameObject _cloneVfxPrefab;

        private static GameObject _explosionVfxPrefab;
        private static bool _searchedExplosionVfx;

        private static GameObject _cloneAoePrefab;
        private static float _cloneAoeRadius;
        private static GameObject _cloneAoeVfxPrefab;
        private static float _cloneAoeVfxScale = 1f;
        private static bool _searchedCloneAoe;

        private static EventReference _barrelExplosionSfx;
        private static bool _hasBarrelSfx;
        private static bool _searchedBarrelSfx;

        internal static void ResolveExplosionVfxPublic()
        {
            if (_searchedExplosionVfx)
            {
                return;
            }

            _searchedExplosionVfx = true;
            try
            {
                Il2CppArrayBase<GameObject> all = Resources.FindObjectsOfTypeAll<GameObject>();
                if (all == null)
                {
                    return;
                }

                GameObject best = null;
                GameObject fallback = null;
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < all.Length; i++)
                {
                    GameObject go = all[i];
                    if (go == null) continue;
                    string name = go.name ?? string.Empty;
                    if (!name.StartsWith("VFX_", StringComparison.OrdinalIgnoreCase)) continue;
                    if (name.Contains("(Clone)", StringComparison.OrdinalIgnoreCase)) continue;

                    string lower = name.ToLowerInvariant();
                    if (lower.Contains("eve") || lower.Contains("blitz") || lower.Contains("ice") || lower.Contains("timer"))
                    {
                        continue;
                    }

                    if (lower.Contains("explos") || lower.Contains("explod") || lower.Contains("boom") || lower.Contains("blast") || (lower.Contains("barrel") && lower.Contains("destroy")))
                    {
                        if (seen.Add(name))
                        {
                            MelonLogger.Msg($"[FiveAugments.CloneBomb] Explosion VFX candidate: '{name}'");
                        }

                        // Grab real explosion SFX from any explosion VFX prefab if we don't have barrel SFX yet.
                        if (!_hasBarrelSfx)
                        {
                            TryExtractSfxFromPrefab(go, name);
                        }

                        if (lower.Contains("slime"))
                        {
                            if (fallback == null) fallback = go;
                            continue;
                        }

                        // Prefer Bumper / Meteor / Kate / Barrel explosions for a clean punchy blast.
                        if (lower.Contains("barrel") || lower.Contains("bumper") || lower.Contains("meteor") || lower.Contains("kate"))
                        {
                            if (best == null || lower.Contains("barrel") || lower.Contains("bumper"))
                            {
                                best = go;
                            }
                        }
                        else if (fallback == null)
                        {
                            fallback = go;
                        }
                    }
                }

                if (!_hasBarrelSfx)
                {
                    Il2CppArrayBase<AudioPlayFmod> allAudio = Resources.FindObjectsOfTypeAll<AudioPlayFmod>();
                    if (allAudio != null)
                    {
                        for (int i = 0; i < allAudio.Length; i++)
                        {
                            AudioPlayFmod a = allAudio[i];
                            if (a == null || IsEmptyEvent(a._startEvent)) continue;
                            string n = a.gameObject != null ? a.gameObject.name ?? string.Empty : string.Empty;
                            string nl = n.ToLowerInvariant();
                            if (nl.Contains("eve") || nl.Contains("blitz") || nl.Contains("slime") || nl.Contains("timer")) continue;
                            if (nl.Contains("explos") || nl.Contains("boom") || nl.Contains("barrel") || nl.Contains("bomb") || nl.Contains("meteor") || nl.Contains("bumper") || nl.Contains("grenade") || nl.Contains("rocket"))
                            {
                                _barrelExplosionSfx = a._startEvent;
                                _hasBarrelSfx = true;
                                MelonLogger.Msg($"[FiveAugments.CloneBomb] Found explosion AudioPlayFmod on '{n}': {SafeEventText(a._startEvent)}");
                                break;
                            }
                        }
                    }
                }

                _explosionVfxPrefab = best ?? fallback;
                MelonLogger.Msg(
                    $"[FiveAugments.CloneBomb] Selected explosion VFX: {(_explosionVfxPrefab != null ? _explosionVfxPrefab.name : "none")}, " +
                    $"explosionSfx={_hasBarrelSfx} ({(_hasBarrelSfx ? SafeEventText(_barrelExplosionSfx) : "none")})");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.CloneBomb] ResolveExplosionVfx failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void TryExtractSfxFromPrefab(GameObject go, string label)
        {
            if (go == null || _hasBarrelSfx) return;
            try
            {
                Il2CppArrayBase<AudioPlayFmod> audioFmods = go.GetComponentsInChildren<AudioPlayFmod>(true);
                if (audioFmods != null)
                {
                    for (int i = 0; i < audioFmods.Length; i++)
                    {
                        AudioPlayFmod a = audioFmods[i];
                        if (a == null) continue;
                        if (!IsEmptyEvent(a._startEvent))
                        {
                            _barrelExplosionSfx = a._startEvent;
                            _hasBarrelSfx = true;
                            MelonLogger.Msg($"[FiveAugments.CloneBomb] Extracted explosion SFX from AudioPlayFmod on '{label}': {SafeEventText(a._startEvent)}");
                            return;
                        }
                        if (!IsEmptyEvent(a._destroyEvent))
                        {
                            _barrelExplosionSfx = a._destroyEvent;
                            _hasBarrelSfx = true;
                            MelonLogger.Msg($"[FiveAugments.CloneBomb] Extracted explosion SFX from AudioPlayFmod.destroy on '{label}': {SafeEventText(a._destroyEvent)}");
                            return;
                        }
                    }
                }

                Il2CppArrayBase<StudioEventEmitter> emitters = go.GetComponentsInChildren<StudioEventEmitter>(true);
                if (emitters != null)
                {
                    for (int i = 0; i < emitters.Length; i++)
                    {
                        StudioEventEmitter em = emitters[i];
                        if (em == null || IsEmptyEvent(em.EventReference)) continue;
                        _barrelExplosionSfx = em.EventReference;
                        _hasBarrelSfx = true;
                        MelonLogger.Msg($"[FiveAugments.CloneBomb] Extracted explosion SFX from StudioEventEmitter on '{label}': {SafeEventText(em.EventReference)}");
                        return;
                    }
                }
            }
            catch
            {
            }
        }

        internal static void OnDetonate(Vector3 pos)
        {
            try
            {
                ResolveExplosionVfxPublic();

                if (!_searchedBarrelSfx)
                {
                    ResolveBarrelExplosionSfx();
                }

                // Clone pop effect right at the exact detonation position & moment.
                if (_cloneVfxPrefab != null)
                {
                    try
                    {
                        GameObject vfx = UnityEngine.Object.Instantiate(_cloneVfxPrefab, pos, Quaternion.identity);
                        if (vfx != null)
                        {
                            UnityEngine.Object.Destroy(vfx, 1.5f);
                        }
                    }
                    catch
                    {
                    }
                }

                // Explosion VFX synchronized with the real damage tick and scaled to match the ground AoE.
                if (_explosionVfxPrefab != null)
                {
                    try
                    {
                        GameObject boom = UnityEngine.Object.Instantiate(_explosionVfxPrefab, pos, Quaternion.identity);
                        if (boom != null)
                        {
                            float scale = ComputeBombScalePublic(4.0f);
                            boom.transform.localScale = _explosionVfxPrefab.transform.localScale * scale;
                            Il2CppArrayBase<ParticleSystem> systems = boom.GetComponentsInChildren<ParticleSystem>(true);
                            if (systems != null)
                            {
                                for (int i = 0; i < systems.Length; i++)
                                {
                                    ParticleSystem ps = systems[i];
                                    if (ps == null) continue;
                                    ParticleSystem.MainModule main = ps.main;
                                    main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                                }
                            }
                            UnityEngine.Object.Destroy(boom, 2.0f);
                        }
                    }
                    catch
                    {
                    }
                }

                // Explosion SFX (barrel if loaded, otherwise Teevee's clone teleport-out SFX).
                if (_hasBarrelSfx)
                {
                    try { RuntimeManager.PlayOneShot(_barrelExplosionSfx, pos); } catch { }
                }
                else if (_hasCloneOutSfx)
                {
                    try { RuntimeManager.PlayOneShot(_cloneOutSfx, pos); } catch { }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.CloneBomb] OnDetonate failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static GameObject CloneAoeVfxPrefabPublic => _cloneAoeVfxPrefab;

        internal static void ResolveCloneAoeAssetsPublic() => ResolveCloneAoeAssets();

        internal static float ComputeBombScalePublic(float bombRadius)
        {
            float ratio = (_cloneAoeRadius > 0.01f && bombRadius > 0.01f) ? (bombRadius / _cloneAoeRadius) : 1f;
            return _cloneAoeVfxScale * ratio;
        }

        private static bool _loggedSetup;
        private static readonly HashSet<int> PatchedPrefabIds = new HashSet<int>();

        internal static void OnActivate(P_CharAugment_Teevee_CloneBomb instance)
        {
            try
            {
                if (instance == null)
                {
                    return;
                }

                ResolveCloneAssets(instance);
                ResolveCloneAoeAssets();
                ResolveBarrelExplosionSfx();

                P_CharAugment_Teevee_CloneBomb.Config cfg = instance.config;
                if (cfg != null && cfg.spellPrefab != null)
                {
                    float bombRadius = cfg.hitboxRadius;
                    SanitizeAndReplaceSpellPrefab(cfg.spellPrefab, bombRadius);
                }

                if (!_loggedSetup)
                {
                    _loggedSetup = true;
                    float bombRadius = cfg != null ? cfg.hitboxRadius : 0f;
                    float bombTtl = cfg != null ? cfg.ttl : 0f;
                    MelonLogger.Msg(
                        $"[FiveAugments.CloneBomb] Setup complete: " +
                        $"bombRadius={bombRadius:F2}, bombTtl={bombTtl:F2}, " +
                        $"cloneAoeVfx={(_cloneAoeVfxPrefab != null ? _cloneAoeVfxPrefab.name : "none")} (baseR={_cloneAoeRadius:F2}, baseScale={_cloneAoeVfxScale:F2}), " +
                        $"cloneSfx={_hasCloneSfx} ({(_hasCloneSfx ? SafeEventText(_cloneSfx) : "none")}), " +
                        $"cloneVfx={(_cloneVfxPrefab != null ? _cloneVfxPrefab.name : "none")}, " +
                        $"barrelSfx={_hasBarrelSfx} ({(_hasBarrelSfx ? SafeEventText(_barrelExplosionSfx) : "none")})");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.CloneBomb] OnActivate failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static void OnSpawnHitbox(P_CharAugment_Teevee_CloneBomb instance, Transform target)
        {
            try
            {
                if (target == null)
                {
                    return;
                }

                if (!_hasCloneSfx || _cloneVfxPrefab == null)
                {
                    ResolveCloneAssets(instance);
                }

                if (!_searchedCloneAoe)
                {
                    ResolveCloneAoeAssets();
                }

                if (!_searchedBarrelSfx)
                {
                    ResolveBarrelExplosionSfx();
                }

                P_CharAugment_Teevee_CloneBomb.Config cfg = instance != null ? instance.config : null;
                if (cfg != null && cfg.spellPrefab != null)
                {
                    SanitizeAndReplaceSpellPrefab(cfg.spellPrefab, cfg.hitboxRadius);
                }

                Vector3 pos = target.position;

                // Layer 1: Teevee's Space/clone SFX only on cast (explosion SFX fires in OnDetonate).
                if (_hasCloneSfx)
                {
                    try
                    {
                        RuntimeManager.PlayOneShot(_cloneSfx, pos);
                    }
                    catch
                    {
                    }
                }

                // Small native-size clone spawn VFX (1.0x, not inflated) for instant visual feedback.
                if (_cloneVfxPrefab != null)
                {
                    try
                    {
                        GameObject vfx = UnityEngine.Object.Instantiate(_cloneVfxPrefab, pos, Quaternion.identity);
                        if (vfx != null)
                        {
                            UnityEngine.Object.Destroy(vfx, 1.5f);
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.CloneBomb] OnSpawnHitbox failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void ResolveCloneAssets(P_CharAugment_Teevee_CloneBomb instance)
        {
            if (_hasCloneSfx && _cloneVfxPrefab != null)
            {
                return;
            }

            try
            {
                DigitalCloneAbility ability = null;
                if (instance != null && instance.beamAbility != null)
                {
                    ability = instance.beamAbility.GetComponentInParent<DigitalCloneAbility>();
                    if (ability == null)
                    {
                        ability = instance.beamAbility.GetComponentInChildren<DigitalCloneAbility>(true);
                    }
                }

                if (ability == null)
                {
                    Il2CppArrayBase<DigitalCloneAbility> all = UnityEngine.Object.FindObjectsOfType<DigitalCloneAbility>(true);
                    if (all != null && all.Length > 0)
                    {
                        ability = all[0];
                    }
                }

                if (ability != null)
                {
                    if (!_hasCloneSfx && !IsEmptyEvent(ability.sfxTeleportIn))
                    {
                        _cloneSfx = ability.sfxTeleportIn;
                        _hasCloneSfx = true;
                    }

                    if (!_hasCloneOutSfx && !IsEmptyEvent(ability.sfxTeleportOut))
                    {
                        _cloneOutSfx = ability.sfxTeleportOut;
                        _hasCloneOutSfx = true;
                    }

                    if (_cloneVfxPrefab == null && ability.vfxTeleportPrefab != null)
                    {
                        _cloneVfxPrefab = ability.vfxTeleportPrefab;
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.CloneBomb] ResolveCloneAssets failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void ResolveCloneAoeAssets()
        {
            if (_searchedCloneAoe)
            {
                return;
            }

            _searchedCloneAoe = true;
            try
            {
                Il2CppArrayBase<P_CharAugment_Teevee_CloneAOE_SO> sos = Resources.FindObjectsOfTypeAll<P_CharAugment_Teevee_CloneAOE_SO>();
                if (sos == null)
                {
                    return;
                }

                for (int i = 0; i < sos.Length; i++)
                {
                    P_CharAugment_Teevee_CloneAOE_SO so = sos[i];
                    if (so == null || so.configuration == null || so.configuration.spellPrefab == null)
                    {
                        continue;
                    }

                    _cloneAoePrefab = so.configuration.spellPrefab;
                    _cloneAoeRadius = so.configuration.hitboxRadius;

                    VFXSpawn vfxSpawn = _cloneAoePrefab.GetComponentInChildren<VFXSpawn>(true);
                    if (vfxSpawn != null)
                    {
                        _cloneAoeVfxScale = vfxSpawn.vfxScale > 0.01f ? vfxSpawn.vfxScale : 1f;
                        MelonLogger.Msg(
                            $"[FiveAugments.CloneBomb] CloneAOE VFXSpawn on '{_cloneAoePrefab.name}': " +
                            $"cast={NameOf(vfxSpawn.VFXCastPrefab)}, follow={NameOf(vfxSpawn.VFXFollowPrefab)}, " +
                            $"destroy={NameOf(vfxSpawn.VFXDestroyPrefab)}, impact={NameOf(vfxSpawn.VFXImpactPrefab)}, " +
                            $"vfxScale={vfxSpawn.vfxScale:F2}, radius={_cloneAoeRadius:F2}");

                        // Prefer follow prefab (VFX_Augment_Teevee_Clone_AOE_Spawn) to match CloneAOE's real ring/effect.
                        _cloneAoeVfxPrefab =
                            vfxSpawn.VFXFollowPrefab ??
                            vfxSpawn.VFXCastPrefab ??
                            vfxSpawn.VFXDestroyPrefab ??
                            vfxSpawn.VFXImpactPrefab;
                    }
                    else
                    {
                        MelonLogger.Msg($"[FiveAugments.CloneBomb] CloneAOE prefab '{_cloneAoePrefab.name}' has no VFXSpawn.");
                    }

                    return;
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.CloneBomb] ResolveCloneAoeAssets failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void ResolveBarrelExplosionSfx()
        {
            if (_searchedBarrelSfx)
            {
                return;
            }

            _searchedBarrelSfx = true;
            try
            {
                Il2CppArrayBase<PhysicsPropDestroy> props = Resources.FindObjectsOfTypeAll<PhysicsPropDestroy>();
                if (props != null && props.Length > 0)
                {
                    int logged = 0;
                    EventReference fallbackProp = default;
                    bool hasFallbackProp = false;
                    string fallbackLabel = string.Empty;

                    for (int i = 0; i < props.Length; i++)
                    {
                        PhysicsPropDestroy p = props[i];
                        if (p == null || IsEmptyEvent(p.sfxDestroy))
                        {
                            continue;
                        }

                        string goName = p.gameObject != null ? p.gameObject.name ?? string.Empty : string.Empty;
                        string rootName = (p.transform != null && p.transform.root != null) ? p.transform.root.name ?? string.Empty : string.Empty;
                        string label = $"{rootName}/{goName}";
                        string lower = label.ToLowerInvariant();

                        if (logged < 12)
                        {
                            logged++;
                            MelonLogger.Msg($"[FiveAugments.CloneBomb] PropDestroy candidate: '{label}' sfx={SafeEventText(p.sfxDestroy)}");
                        }

                        if (lower.Contains("barrel") || lower.Contains("explod") || lower.Contains("bomb") || lower.Contains("drum"))
                        {
                            _barrelExplosionSfx = p.sfxDestroy;
                            _hasBarrelSfx = true;
                            MelonLogger.Msg($"[FiveAugments.CloneBomb] Selected barrel SFX from '{label}': {SafeEventText(p.sfxDestroy)}");
                            return;
                        }

                        if (!hasFallbackProp)
                        {
                            fallbackProp = p.sfxDestroy;
                            fallbackLabel = label;
                            hasFallbackProp = true;
                        }
                    }

                    if (hasFallbackProp)
                    {
                        _barrelExplosionSfx = fallbackProp;
                        _hasBarrelSfx = true;
                        MelonLogger.Msg($"[FiveAugments.CloneBomb] Using fallback PropDestroy SFX from '{fallbackLabel}': {SafeEventText(fallbackProp)}");
                        return;
                    }
                }
                else
                {
                    MelonLogger.Msg("[FiveAugments.CloneBomb] No PhysicsPropDestroy objects loaded in memory yet.");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments.CloneBomb] ResolveBarrelExplosionSfx failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void SanitizeAndReplaceSpellPrefab(GameObject prefab, float bombRadius)
        {
            if (prefab == null)
            {
                return;
            }

            int id = prefab.GetInstanceID();
            if (!PatchedPrefabIds.Add(id))
            {
                return;
            }

            // 1. Disable AudioPlayFmod directly on prefab & children.
            int mutedAudioFmod = 0;
            Il2CppArrayBase<AudioPlayFmod> audioFmods = prefab.GetComponentsInChildren<AudioPlayFmod>(true);
            if (audioFmods != null)
            {
                for (int i = 0; i < audioFmods.Length; i++)
                {
                    AudioPlayFmod a = audioFmods[i];
                    if (a == null) continue;
                    ClearAudioPlayFmod(a, prefab.name);
                    mutedAudioFmod++;
                }
            }

            // 2. Disable StudioEventEmitter directly on prefab & children.
            int mutedEmitters = 0;
            Il2CppArrayBase<StudioEventEmitter> emitters = prefab.GetComponentsInChildren<StudioEventEmitter>(true);
            if (emitters != null)
            {
                for (int i = 0; i < emitters.Length; i++)
                {
                    StudioEventEmitter em = emitters[i];
                    if (em == null) continue;
                    em.PlayEvent = EmitterGameEvent.None;
                    em.StopEvent = EmitterGameEvent.None;
                    em.enabled = false;
                    mutedEmitters++;
                }
            }

            // 3. Replace Eve's VFXSpawn prefabs (and mute any AudioPlayFmod/StudioEventEmitter inside them!).
            int patchedVfxSpawns = 0;
            Il2CppArrayBase<VFXSpawn> vfxSpawns = prefab.GetComponentsInChildren<VFXSpawn>(true);
            if (vfxSpawns != null)
            {
                float ratio = (_cloneAoeRadius > 0.01f && bombRadius > 0.01f) ? (bombRadius / _cloneAoeRadius) : 1f;
                for (int i = 0; i < vfxSpawns.Length; i++)
                {
                    VFXSpawn vs = vfxSpawns[i];
                    if (vs == null) continue;

                    MelonLogger.Msg(
                        $"[FiveAugments.CloneBomb] Eve VFXSpawn on '{prefab.name}/{vs.gameObject.name}' BEFORE: " +
                        $"cast={NameOf(vs.VFXCastPrefab)}, follow={NameOf(vs.VFXFollowPrefab)}, " +
                        $"destroy={NameOf(vs.VFXDestroyPrefab)}, impact={NameOf(vs.VFXImpactPrefab)}, " +
                        $"vfxScale={vs.vfxScale:F2}, applyTransformScale={vs.applyTransformScale}");

                    // Mute audio inside Eve's original referenced VFX prefabs in case anything else plays them.
                    MuteAudioInsidePrefab(vs.VFXCastPrefab);
                    MuteAudioInsidePrefab(vs.VFXFollowPrefab);
                    MuteAudioInsidePrefab(vs.VFXDestroyPrefab);
                    MuteAudioInsidePrefab(vs.VFXImpactPrefab);

                    // Clear Eve's ground/cast/impact/destroy VFX completely and put Teevee's Clone AOE
                    // into VFXFollowPrefab (the same slot CloneAOE and Eve's timer ring use).
                    vs.VFXCastPrefab = null;
                    vs.VFXImpactPrefab = null;
                    vs.VFXDestroyPrefab = null;
                    vs.VFXFollowPrefab = _cloneAoeVfxPrefab;
                    vs.vfxScale = _cloneAoeVfxScale * ratio;
                    patchedVfxSpawns++;
                }
            }

            MelonLogger.Msg(
                $"[FiveAugments.CloneBomb] Sanitized '{prefab.name}': " +
                $"mutedAudioFmod={mutedAudioFmod}, mutedEmitters={mutedEmitters}, patchedVfxSpawns={patchedVfxSpawns}.");
        }

        private static void MuteAudioInsidePrefab(GameObject subPrefab)
        {
            if (subPrefab == null) return;
            try
            {
                Il2CppArrayBase<AudioPlayFmod> audioFmods = subPrefab.GetComponentsInChildren<AudioPlayFmod>(true);
                if (audioFmods != null)
                {
                    for (int i = 0; i < audioFmods.Length; i++)
                    {
                        if (audioFmods[i] != null) ClearAudioPlayFmod(audioFmods[i], subPrefab.name);
                    }
                }

                Il2CppArrayBase<StudioEventEmitter> emitters = subPrefab.GetComponentsInChildren<StudioEventEmitter>(true);
                if (emitters != null)
                {
                    for (int i = 0; i < emitters.Length; i++)
                    {
                        StudioEventEmitter em = emitters[i];
                        if (em == null) continue;
                        em.PlayEvent = EmitterGameEvent.None;
                        em.StopEvent = EmitterGameEvent.None;
                        em.enabled = false;
                    }
                }
            }
            catch
            {
            }
        }

        private static void ClearAudioPlayFmod(AudioPlayFmod a, string owner)
        {
            MelonLogger.Msg(
                $"[FiveAugments.CloneBomb] Clearing AudioPlayFmod on '{owner}/{a.gameObject.name}': " +
                $"start={SafeEventText(a._startEvent)}, follow={SafeEventText(a._followEvent)}, " +
                $"impact={SafeEventText(a._impactEvent)}, destroy={SafeEventText(a._destroyEvent)}");
            a._playOnStart = false;
            a.PlayOnStart = false;
            a._startEvent = default;
            a._followEvent = default;
            a._impactEvent = default;
            a._destroyEvent = default;
            a.enabled = false;
        }

        private static string NameOf(GameObject go) => go != null ? go.name : "null";

        private static bool IsEmptyEvent(EventReference ev)
        {
            try
            {
                return ev.IsNull;
            }
            catch
            {
                return true;
            }
        }

        private static string SafeEventText(EventReference ev)
        {
            try
            {
                return ev.ToString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Teevee_CloneBomb), "ActivatePassive")]
    internal static class CloneBombActivatePassivePatch
    {
        [HarmonyPostfix]
        private static void Postfix(P_CharAugment_Teevee_CloneBomb __instance)
        {
            CloneBombAudioFix.OnActivate(__instance);
        }
    }

    [HarmonyPatch(typeof(P_CharAugment_Teevee_CloneBomb), "SpawnHitbox")]
    internal static class CloneBombSpawnHitboxPatch
    {
        [HarmonyPostfix]
        private static void Postfix(P_CharAugment_Teevee_CloneBomb __instance, Transform target)
        {
            CloneBombAudioFix.OnSpawnHitbox(__instance, target);
        }
    }

    /// <summary>
    /// Hard-blocks Eve's misplaced Clone Bomb AudioPlayFmod event GUID inside DoStart()
    /// so it can never fire even from pooled or networked runtime prefab instances.
    /// </summary>
    [HarmonyPatch(typeof(AudioPlayFmod), "DoStart")]
    internal static class CloneBombMuteEveAudioPatch
    {
        private const string EveCloneBombAudioGuid = "83b4d6cd-589d-47b3-9377-80c189511c88";
        private static int _blockLogs;

        [HarmonyPrefix]
        private static bool Prefix(AudioPlayFmod __instance)
        {
            try
            {
                if (__instance == null)
                {
                    return true;
                }

                string start = __instance._startEvent.ToString() ?? string.Empty;
                string goName = __instance.gameObject != null ? __instance.gameObject.name ?? string.Empty : string.Empty;
                if (start.Contains(EveCloneBombAudioGuid, StringComparison.OrdinalIgnoreCase) ||
                    goName.Contains("Hitbox_Blitz_AOE_Teevee", StringComparison.OrdinalIgnoreCase) ||
                    goName.Contains("VFX_Teevee_AOE_Timer_Spawn", StringComparison.OrdinalIgnoreCase))
                {
                    __instance._playOnStart = false;
                    __instance.PlayOnStart = false;
                    __instance._startEvent = default;
                    __instance._followEvent = default;
                    __instance._impactEvent = default;
                    __instance._destroyEvent = default;
                    if (_blockLogs < 5)
                    {
                        _blockLogs++;
                        MelonLogger.Msg($"[FiveAugments.CloneBomb] BLOCKED Eve AudioPlayFmod.DoStart on '{goName}' ({start}).");
                    }
                    return false;
                }
            }
            catch
            {
            }

            return true;
        }
    }

    /// <summary>
    /// Replaces Eve's VFXSpawn slots on every runtime instance of Hitbox_Blitz_AOE_Teevee
    /// right before VFXSpawn.DoStart() runs (catches pooled and networked instances).
    /// </summary>
    [HarmonyPatch(typeof(VFXSpawn), "DoStart")]
    internal static class CloneBombSwapVfxPatch
    {
        private static int _swapLogs;

        [HarmonyPrefix]
        private static void Prefix(VFXSpawn __instance)
        {
            try
            {
                if (__instance == null)
                {
                    return;
                }

                string goName = __instance.gameObject != null ? __instance.gameObject.name ?? string.Empty : string.Empty;
                string followName = __instance.VFXFollowPrefab != null ? __instance.VFXFollowPrefab.name ?? string.Empty : string.Empty;
                if (!goName.Contains("Hitbox_Blitz_AOE_Teevee", StringComparison.OrdinalIgnoreCase) &&
                    !followName.Contains("VFX_Teevee_AOE_Timer_Spawn", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                CloneBombAudioFix.ResolveCloneAoeAssetsPublic();
                GameObject cloneAoeVfx = CloneBombAudioFix.CloneAoeVfxPrefabPublic;
                float scale = CloneBombAudioFix.ComputeBombScalePublic(4.0f);

                __instance.VFXCastPrefab = null;
                __instance.VFXImpactPrefab = null;
                __instance.VFXDestroyPrefab = null;
                __instance.VFXFollowPrefab = cloneAoeVfx;
                __instance.vfxScale = scale;

                if (_swapLogs < 5)
                {
                    _swapLogs++;
                    MelonLogger.Msg($"[FiveAugments.CloneBomb] SWAPPED runtime VFXSpawn.DoStart on '{goName}': follow={(cloneAoeVfx != null ? cloneAoeVfx.name : "null")}, scale={scale:F2}.");
                }
            }
            catch
            {
            }
        }
    }

    /// <summary>
    /// Fires at the EXACT moment Hitbox_Blitz_AOE_Teevee detonates (VFXSpawn.DoDestroy),
    /// spawning Teevee's clone pop VFX + explosion VFX + explosion/teleport-out SFX
    /// synchronized with the real damage tick.
    /// </summary>
    [HarmonyPatch(typeof(VFXSpawn), "DoDestroy")]
    internal static class CloneBombDetonateVfxPatch
    {
        private static int _detLogs;

        [HarmonyPostfix]
        private static void Postfix(VFXSpawn __instance, Vector3 destroyPos)
        {
            try
            {
                if (__instance == null)
                {
                    return;
                }

                string goName = __instance.gameObject != null ? __instance.gameObject.name ?? string.Empty : string.Empty;
                if (!goName.Contains("Hitbox_Blitz_AOE_Teevee", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                CloneBombAudioFix.OnDetonate(destroyPos);
                if (_detLogs < 5)
                {
                    _detLogs++;
                    MelonLogger.Msg($"[FiveAugments.CloneBomb] DETONATED synced VFX/SFX on '{goName}' at {destroyPos}.");
                }
            }
            catch
            {
            }
        }
    }
}
