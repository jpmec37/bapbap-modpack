using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Il2CppBAPBAP.Entities;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// One-shot audit of all loaded PassiveSO icons: flags missing, low-resolution (&lt; 128x128),
    /// and duplicate sprites shared across multiple distinct augments.
    /// Writes a human-readable report to UserData\FiveAugments\ICON_AUDIT.txt.
    /// </summary>
    internal static class IconAuditModule
    {
        private const int MinPreferredSize = 128;
        private static bool _audited;

        private sealed class IconEntry
        {
            public int Id;
            public string SoName;
            public string SpriteKey;
            public string SpriteName;
            public int RectW;
            public int RectH;
            public int TexW;
            public int TexH;
            public string TexName;
            public bool Missing;
            public bool LowRes;
            public bool IsSecret;
            public bool IsBlocked;
        }

        internal static void TryAuditOnce()
        {
            if (_audited)
            {
                return;
            }

            try
            {
                Il2CppArrayBase<PassiveSO> all = Resources.FindObjectsOfTypeAll<PassiveSO>();
                if (all == null || all.Length < 50)
                {
                    return;
                }

                _audited = true;

                HashSet<int> secretIds = SecretAugmentsModule.GetAllAllowedSecretIds();
                var byId = new Dictionary<int, IconEntry>();
                foreach (PassiveSO so in all)
                {
                    if (so == null)
                    {
                        continue;
                    }

                    int id;
                    Passive.PassiveConfiguration cfg;
                    string soName;
                    try
                    {
                        id = so.id;
                        cfg = so.config;
                        soName = so.name ?? string.Empty;
                    }
                    catch
                    {
                        continue;
                    }

                    if (cfg == null || byId.ContainsKey(id))
                    {
                        continue;
                    }

                    var entry = new IconEntry
                    {
                        Id = id,
                        SoName = soName,
                        IsSecret = secretIds.Contains(id),
                        IsBlocked = AugmentRules.AlwaysBlockedBrokenIds.Contains(id),
                    };

                    Sprite sprite = null;
                    try
                    {
                        sprite = cfg.icon != null ? cfg.icon : cfg.smallIcon;
                    }
                    catch
                    {
                        sprite = null;
                    }

                    if (sprite == null)
                    {
                        entry.Missing = true;
                        entry.SpriteKey = "<MISSING>";
                        entry.SpriteName = "<MISSING>";
                    }
                    else
                    {
                        try
                        {
                            Rect r = sprite.rect;
                            entry.RectW = (int)Math.Round(r.width);
                            entry.RectH = (int)Math.Round(r.height);
                            entry.SpriteName = sprite.name ?? "<unnamed>";
                            Texture2D tex = sprite.texture;
                            if (tex != null)
                            {
                                entry.TexW = tex.width;
                                entry.TexH = tex.height;
                                entry.TexName = tex.name ?? "<unnamed>";
                                entry.SpriteKey = $"{entry.TexName}::{entry.SpriteName}@{entry.RectW}x{entry.RectH}";
                            }
                            else
                            {
                                entry.SpriteKey = $"<no-tex>::{entry.SpriteName}@{entry.RectW}x{entry.RectH}";
                            }

                            entry.LowRes = entry.RectW < MinPreferredSize || entry.RectH < MinPreferredSize;
                        }
                        catch
                        {
                            entry.Missing = true;
                            entry.SpriteKey = "<ERROR>";
                            entry.SpriteName = "<ERROR>";
                        }
                    }

                    byId[id] = entry;
                }

                List<IconEntry> entries = byId.Values.OrderBy(e => e.Id).ToList();
                List<IconEntry> missing = entries.Where(e => e.Missing).ToList();
                List<IconEntry> lowRes = entries.Where(e => !e.Missing && e.LowRes).ToList();
                var dupGroups = entries
                    .Where(e => !e.Missing)
                    .GroupBy(e => e.SpriteKey, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1)
                    .OrderByDescending(g => g.Count())
                    .ToList();

                var sb = new StringBuilder();
                sb.AppendLine($"FiveAugments Icon Audit ({DateTime.Now:yyyy-MM-dd HH:mm:ss})");
                sb.AppendLine($"Total unique PassiveSO audited: {entries.Count}");
                sb.AppendLine($"Missing icons: {missing.Count}");
                sb.AppendLine($"Low-res icons (rect < {MinPreferredSize}x{MinPreferredSize}): {lowRes.Count}");
                sb.AppendLine($"Duplicate sprite groups: {dupGroups.Count} ({dupGroups.Sum(g => g.Count())} entries total)");
                sb.AppendLine();

                sb.AppendLine("=== MISSING ICONS ===");
                foreach (var e in missing)
                {
                    sb.AppendLine($"  {e.Id,3} | {e.SoName} | secret={e.IsSecret} blocked={e.IsBlocked}");
                }
                sb.AppendLine();

                sb.AppendLine($"=== LOW-RES ICONS (< {MinPreferredSize}x{MinPreferredSize}) ===");
                foreach (var e in lowRes.OrderBy(x => Math.Min(x.RectW, x.RectH)).ThenBy(x => x.Id))
                {
                    sb.AppendLine($"  {e.Id,3} | {e.RectW}x{e.RectH} (tex {e.TexW}x{e.TexH}) | {e.SpriteName} | {e.SoName} | secret={e.IsSecret} blocked={e.IsBlocked}");
                }
                sb.AppendLine();

                sb.AppendLine("=== DUPLICATE SPRITE GROUPS ===");
                foreach (var g in dupGroups)
                {
                    var sample = g.First();
                    sb.AppendLine($"  [{g.Count()}x] {sample.SpriteName} ({sample.RectW}x{sample.RectH}, tex={sample.TexName})");
                    foreach (var e in g.OrderBy(x => x.Id))
                    {
                        sb.AppendLine($"       - {e.Id,3} | {e.SoName} | secret={e.IsSecret} blocked={e.IsBlocked}");
                    }
                }

                string dir = Path.Combine(MelonEnvironment.UserDataDirectory, "FiveAugments");
                Directory.CreateDirectory(dir);
                string outPath = Path.Combine(dir, "ICON_AUDIT.txt");
                File.WriteAllText(outPath, sb.ToString(), Encoding.UTF8);

                MelonLogger.Msg(
                    $"[FiveAugments] Icon audit saved to {outPath}: total={entries.Count}, missing={missing.Count}, lowRes={lowRes.Count}, dupGroups={dupGroups.Count}");

                ExportReferenceIcons(all, secretIds);
                ExportAbilityIcons();
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] IconAuditModule failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void ExportReferenceIcons(Il2CppArrayBase<PassiveSO> all, HashSet<int> secretIds)
        {
            string refDir = Path.Combine(MelonEnvironment.UserDataDirectory, "FiveAugments", "Icons_Ref");
            Directory.CreateDirectory(refDir);

            // Export all 33 original secret icons + a sample of high-res regular character/ability icons
            var exportedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int exported = 0;
            int refSamples = 0;

            foreach (PassiveSO so in all)
            {
                if (so == null) continue;
                int id;
                Passive.PassiveConfiguration cfg;
                string soName;
                try { id = so.id; cfg = so.config; soName = so.name ?? ""; }
                catch { continue; }
                if (cfg == null) continue;

                Sprite sprite = null;
                try { sprite = cfg.icon != null ? cfg.icon : cfg.smallIcon; }
                catch { continue; }
                if (sprite == null || sprite.texture == null) continue;

                bool isSecret = secretIds.Contains(id);
                Rect r = sprite.textureRect;
                int w = Mathf.RoundToInt(r.width);
                int h = Mathf.RoundToInt(r.height);
                if (w < 4 || h < 4) continue;

                bool isHighResSample = !isSecret && soName.StartsWith("P_CharAugment_", StringComparison.OrdinalIgnoreCase) && Math.Max(w, h) >= 100;
                if (!isSecret && !isHighResSample) continue;

                string sName = (sprite.name ?? "unnamed").Replace(' ', '_').Replace(':', '_').Replace('/', '_').Replace('\\', '_');
                string key = $"{id}_{sName}";
                if (!exportedKeys.Add(key)) continue;

                try
                {
                    Texture2D tex = sprite.texture;
                    int tw = tex.width;
                    int th = tex.height;
                    RenderTexture rt = RenderTexture.GetTemporary(tw, th, 0, RenderTextureFormat.ARGB32);
                    RenderTexture prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    GL.Clear(true, true, new Color(0f, 0f, 0f, 0f));
                    Graphics.Blit(tex, rt);
                    RenderTexture.active = rt;

                    var crop = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    crop.ReadPixels(new Rect(r.x, r.y, w, h), 0, 0);
                    crop.Apply();

                    RenderTexture.active = prev;
                    RenderTexture.ReleaseTemporary(rt);

                    byte[] png = ImageConversion.EncodeToPNG(crop);
                    UnityEngine.Object.Destroy(crop);

                    if (png != null && png.Length > 0)
                    {
                        string prefix = isSecret ? "secret" : "ref";
                        string file = Path.Combine(refDir, $"{prefix}_{id}_{sName}.png");
                        File.WriteAllBytes(file, png);
                        exported++;
                        if (isHighResSample) refSamples++;
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning($"[FiveAugments] ExportRef {id} failed: {ex.GetType().Name}: {ex.Message}");
                }
            }

            MelonLogger.Msg($"[FiveAugments] Exported {exported} real reference icon(s) to {refDir}");
        }

        private static readonly string[] HeroNames =
        {
            "Anna", "Bishop", "Froggy", "Jiro", "Kiddo", "Kitsu",
            "Sashimi", "Skinny", "Sofia", "Teevee", "Zook"
        };

        private static readonly string[] AbilityTokens =
        {
            "Lmb", "Rmb", "Space", "Shift", "Dash", "Jump", "Passive",
            "_Q", "_E", "_R", "_M1", "_M2", "Q_", "E_", "R_", "Ult",
            "Ability", "Skill", "Sprite", "Icon", "Attack", "Basic", "Special"
        };

        private static void ExportAbilityIcons()
        {
            string outDir = Path.Combine(MelonEnvironment.UserDataDirectory, "FiveAugments", "Icons_Abilities");
            Directory.CreateDirectory(outDir);

            Il2CppArrayBase<Sprite> sprites = Resources.FindObjectsOfTypeAll<Sprite>();
            if (sprites == null || sprites.Length == 0)
            {
                MelonLogger.Warning("[FiveAugments] ExportAbilityIcons: no loaded sprites found.");
                return;
            }

            var exportedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var perHero = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int exported = 0;

            foreach (Sprite sprite in sprites)
            {
                if (sprite == null) continue;
                string rawName;
                Texture2D tex;
                Rect r;
                try
                {
                    rawName = sprite.name ?? string.Empty;
                    tex = sprite.texture;
                    r = sprite.textureRect;
                }
                catch
                {
                    continue;
                }

                if (tex == null || rawName.Length == 0) continue;

                // Match sprites belonging to one of the 11 playable heroes
                string matchedHero = null;
                foreach (string h in HeroNames)
                {
                    if (rawName.IndexOf(h, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        matchedHero = h;
                        break;
                    }
                }
                if (matchedHero == null) continue;

                // Keep ability/skill/sprite/icon assets; skip huge portraits/splash arts and tiny noise
                bool looksLikeAbility = false;
                foreach (string tok in AbilityTokens)
                {
                    if (rawName.IndexOf(tok, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        looksLikeAbility = true;
                        break;
                    }
                }
                if (!looksLikeAbility) continue;

                // Skip augment cards already in Icons_Ref (those have " - " in name)
                if (rawName.IndexOf(" - ", StringComparison.OrdinalIgnoreCase) >= 0) continue;

                int w = Mathf.RoundToInt(r.width);
                int hgt = Mathf.RoundToInt(r.height);
                if (w < 16 || hgt < 16 || w > 512 || hgt > 512) continue;

                string safeName = rawName
                    .Replace(' ', '_')
                    .Replace(':', '_')
                    .Replace('/', '_')
                    .Replace('\\', '_');
                string key = $"{matchedHero}_{safeName}_{w}x{hgt}";
                if (!exportedKeys.Add(key)) continue;

                try
                {
                    int tw = tex.width;
                    int th = tex.height;
                    RenderTexture rt = RenderTexture.GetTemporary(tw, th, 0, RenderTextureFormat.ARGB32);
                    RenderTexture prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    GL.Clear(true, true, new Color(0f, 0f, 0f, 0f));
                    Graphics.Blit(tex, rt);
                    RenderTexture.active = rt;

                    var crop = new Texture2D(w, hgt, TextureFormat.RGBA32, false);
                    crop.ReadPixels(new Rect(r.x, r.y, w, hgt), 0, 0);
                    crop.Apply();

                    RenderTexture.active = prev;
                    RenderTexture.ReleaseTemporary(rt);

                    byte[] png = ImageConversion.EncodeToPNG(crop);
                    UnityEngine.Object.Destroy(crop);

                    if (png != null && png.Length > 0)
                    {
                        string file = Path.Combine(outDir, $"{matchedHero}_{safeName}_{w}x{hgt}.png");
                        File.WriteAllBytes(file, png);
                        exported++;
                        perHero[matchedHero] = perHero.TryGetValue(matchedHero, out int cnt) ? cnt + 1 : 1;
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Warning($"[FiveAugments] ExportAbility {rawName} failed: {ex.GetType().Name}: {ex.Message}");
                }
            }

            string summary = string.Join(", ", perHero.OrderBy(kv => kv.Key).Select(kv => $"{kv.Key}={kv.Value}"));
            MelonLogger.Msg($"[FiveAugments] Exported {exported} ability icon(s) to {outDir} ({summary})");
        }
    }
}
