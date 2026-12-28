using System;
using System.Collections.Generic;
using System.IO;
using Il2CppBAPBAP.Entities;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// Loads custom high-resolution PNG icons from UserData\FiveAugments\Icons\&lt;id&gt;.png
    /// and applies them to matching PassiveSO.config.icon / smallIcon sprites.
    /// Any player can replace any icon simply by dropping a new &lt;id&gt;.png in that folder.
    /// </summary>
    internal static class IconOverrideModule
    {
        private static readonly Dictionary<int, Sprite> SpriteCache = new Dictionary<int, Sprite>();
        private static readonly HashSet<int> AppliedSoIds = new HashSet<int>();
        private static bool _scannedDisk;
        private static int _lastSoCount;

        internal static string IconsDirectory =>
            Path.Combine(MelonEnvironment.UserDataDirectory, "FiveAugments", "Icons");

        internal static void ApplyIfNeeded()
        {
            try
            {
                if (!_scannedDisk)
                {
                    _scannedDisk = true;
                    LoadAllSpritesFromDisk();
                }

                if (SpriteCache.Count == 0 || AppliedSoIds.Count >= SpriteCache.Count)
                {
                    return;
                }

                Il2CppArrayBase<PassiveSO> all = Resources.FindObjectsOfTypeAll<PassiveSO>();
                if (all == null || all.Length < 50)
                {
                    return;
                }

                if (all.Length == _lastSoCount)
                {
                    return;
                }

                _lastSoCount = all.Length;
                int appliedNow = 0;

                foreach (PassiveSO so in all)
                {
                    if (so == null)
                    {
                        continue;
                    }

                    int id;
                    Passive.PassiveConfiguration cfg;
                    try
                    {
                        id = so.id;
                        cfg = so.config;
                    }
                    catch
                    {
                        continue;
                    }

                    if (cfg == null || !SpriteCache.TryGetValue(id, out Sprite customSprite) || customSprite == null)
                    {
                        continue;
                    }

                    try
                    {
                        cfg.icon = customSprite;
                        cfg.smallIcon = customSprite;
                        if (AppliedSoIds.Add(id))
                        {
                            appliedNow++;
                        }
                    }
                    catch (Exception ex)
                    {
                        MelonLogger.Warning($"[FiveAugments] IconOverride apply {id} failed: {ex.GetType().Name}: {ex.Message}");
                    }
                }

                if (appliedNow > 0)
                {
                    MelonLogger.Msg(
                        $"[FiveAugments] IconOverride applied {appliedNow} custom icon(s) (total={AppliedSoIds.Count}/{SpriteCache.Count}).");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] IconOverrideModule failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void LoadAllSpritesFromDisk()
        {
            string dir = IconsDirectory;
            if (!Directory.Exists(dir))
            {
                return;
            }

            string[] files = Directory.GetFiles(dir, "*.png", SearchOption.TopDirectoryOnly);
            if (files.Length == 0)
            {
                return;
            }

            int loaded = 0;
            foreach (string path in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(path);
                if (!int.TryParse(fileName, out int id))
                {
                    continue;
                }

                try
                {
                    byte[] bytes = File.ReadAllBytes(path);
                    if (bytes == null || bytes.Length == 0)
                    {
                        continue;
                    }

                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    tex.name = $"FiveAugments_Icon_{id}";
                    tex.filterMode = FilterMode.Bilinear;
                    tex.wrapMode = TextureWrapMode.Clamp;

                    bool ok = ImageConversion.LoadImage(tex, bytes, false);
                    if (!ok || tex.width <= 0 || tex.height <= 0)
                    {
                        UnityEngine.Object.Destroy(tex);
                        continue;
                    }

                    var rect = new Rect(0f, 0f, tex.width, tex.height);
                    var pivot = new Vector2(0.5f, 0.5f);
                    Sprite sprite = Sprite.Create(tex, rect, pivot, 100f);
                    sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
                    sprite.name = $"FiveAugments_Sprite_{id}";

                    SpriteCache[id] = sprite;
                    loaded++;
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning($"[FiveAugments] IconOverride load '{fileName}.png' failed: {ex.GetType().Name}: {ex.Message}");
                }
            }

            MelonLogger.Msg($"[FiveAugments] IconOverride loaded {loaded} PNG(s) from {dir}.");
        }
    }
}
