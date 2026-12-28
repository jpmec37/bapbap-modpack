using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Il2CppBAPBAP.Entities;
using Il2CppBAPBAP.Local;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace FiveAugments
{
    /// <summary>
    /// Debug aid: when the environment variable FIVEAUGMENTS_DUMP is set to a file path,
    /// dumps the live augment catalog (characters, pools, trees, dependencies, descriptions)
    /// to that file the first time UIAugments wakes up. Normal gameplay never runs this.
    /// </summary>
    internal static class CatalogDump
    {
        private static bool _done;

        internal static void TryDump(AugmentManager manager)
        {
            if (_done || manager == null)
            {
                return;
            }

            string path = Environment.GetEnvironmentVariable("FIVEAUGMENTS_DUMP");
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            _done = true;
            try
            {
                var sb = new StringBuilder(1 << 20);
                DumpCharacters(sb);
                DumpManager(sb, manager);
                DumpPassives(sb);
                File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
                MelonLogger.Msg($"[FiveAugments] Catalog dump written: {path} ({sb.Length} chars)");
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"[FiveAugments] Catalog dump failed: {ex}");
            }
        }

        private static void DumpCharacters(StringBuilder sb)
        {
            try
            {
                UICharactersConfiguration[] configs = Resources.FindObjectsOfTypeAll<UICharactersConfiguration>();
                if (configs == null)
                {
                    return;
                }

                foreach (UICharactersConfiguration cfg in configs)
                {
                    if (cfg == null)
                    {
                        continue;
                    }

                    Il2CppReferenceArray<UICharactersConfiguration.CharacterConfiguration> chars;
                    try
                    {
                        chars = cfg.Characters;
                    }
                    catch
                    {
                        continue;
                    }

                    if (chars == null)
                    {
                        continue;
                    }

                    sb.AppendLine($"CHARCONFIG\t{cfg.name}\t{chars.Length}");
                    for (int i = 0; i < chars.Length; i++)
                    {
                        var c = chars[i];
                        if (c == null)
                        {
                            continue;
                        }

                        sb.AppendLine($"CHAR\t{c.charId}\t{Esc(c.name)}\tlobby={c.enabledInLobby}\tdev={c.enabledInDevLobby}");
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"CHAR_ERROR\t{ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void DumpManager(StringBuilder sb, AugmentManager m)
        {
            sb.AppendLine($"MANAGER\tchoices={m.augmentChoicesNum}\tall={Len(m.allAugmentIds)}\tgeneric={Len(m.genericAugmentIds)}\tcharAugIds={Len(m.charAugmentIds)}");

            AppendInts(sb, "ALL", m.allAugmentIds);
            AppendInts(sb, "GENERIC", m.genericAugmentIds);

            var charAugIds = m.charAugmentIds;
            if (charAugIds != null)
            {
                for (int i = 0; i < charAugIds.Length; i++)
                {
                    AppendInts(sb, $"CHARIDS\t{i}", charAugIds[i]);
                }
            }

            try
            {
                var charAugs = m.CharAugments;
                if (charAugs != null)
                {
                    for (int i = 0; i < charAugs.Length; i++)
                    {
                        var arr = charAugs[i];
                        sb.AppendLine($"CHARDEPSET\t{i}\t{((arr != null && arr.augments != null) ? arr.augments.Length : -1)}");
                        if (arr != null && arr.augments != null)
                        {
                            for (int j = 0; j < arr.augments.Length; j++)
                            {
                                DumpDependency(sb, $"CHARDEPS\t{i}\t{j}", arr.augments[j]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"CHARDEPS_ERROR\t{ex.GetType().Name}: {ex.Message}");
            }

            try
            {
                var groups = m.dependencyAugments;
                if (groups != null)
                {
                    for (int i = 0; i < groups.Length; i++)
                    {
                        var g = groups[i];
                        if (g == null)
                        {
                            continue;
                        }

                        sb.AppendLine($"DEPGROUP\t{i}\t{Esc(g.name)}\t{((g.augments != null) ? g.augments.Length : -1)}");
                        if (g.augments != null)
                        {
                            for (int j = 0; j < g.augments.Length; j++)
                            {
                                DumpDependency(sb, $"DEPGROUPITEM\t{i}\t{j}", g.augments[j]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"DEPGROUP_ERROR\t{ex.GetType().Name}: {ex.Message}");
            }

            AppendTrees(sb, "START", m.startingAugmentTrees);
            AppendTrees(sb, "TREE", m.augmentTrees);
            AppendTrees(sb, "WILD", m.wildCardAugmentTrees);
            AppendTrees(sb, "WILDRARE", m.wildCardRareAugmentTrees);

            try
            {
                if (m.augmentPool != null)
                {
                    var sbIds = new StringBuilder();
                    for (int i = 0; i < m.augmentPool.Count; i++)
                    {
                        if (i > 0) sbIds.Append(',');
                        sbIds.Append(m.augmentPool[i]);
                    }
                    sb.AppendLine($"AUGMENTPOOL\t{sbIds}");
                }
            }
            catch { }

            try
            {
                if (m.blacklist != null)
                {
                    var sbIds = new StringBuilder();
                    for (int i = 0; i < m.blacklist.Count; i++)
                    {
                        if (i > 0) sbIds.Append(',');
                        sbIds.Append(m.blacklist[i]);
                    }
                    sb.AppendLine($"BLACKLIST\t{sbIds}");
                }
            }
            catch { }
        }

        private static void AppendTrees(StringBuilder sb, string kind, Il2CppReferenceArray<AugmentManager.AugmentTree> trees)
        {
            if (trees == null)
            {
                return;
            }

            for (int i = 0; i < trees.Length; i++)
            {
                var t = trees[i];
                if (t == null)
                {
                    continue;
                }

                try
                {
                    string line = $"TREEDEF\t{kind}\t{i}\troot={IdOf(t.augment)}\treqChars={JoinChars(t.requiredCharacters)}\tblackChars={JoinChars(t.blacklistedCharacters)}\tincompat={JoinPassives(t.incompatibleAugments)}\tblacklist={JoinPassives(t.blacklistedAugments)}\tchildren={(t.childrenAugments != null ? t.childrenAugments.Length : -1)}";
                    sb.AppendLine(line);
                    if (t.childrenAugments != null)
                    {
                        for (int j = 0; j < t.childrenAugments.Length; j++)
                        {
                            DumpDependency(sb, $"TREECHILD\t{kind}\t{i}\t{j}", t.childrenAugments[j]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"TREEDEF_ERROR\t{kind}\t{i}\t{ex.GetType().Name}: {ex.Message}");
                }
            }
        }

        private static void DumpDependency(StringBuilder sb, string prefix, AugmentManager.DependencyAugment d)
        {
            if (d == null)
            {
                sb.AppendLine($"{prefix}\tnull");
                return;
            }

            try
            {
                sb.AppendLine($"{prefix}\taug={IdOf(d.augment)}\trepeats={d.allowRepeats}\treq={JoinPassives(d.requiredAugments)}\tanyReq={JoinPassives(d.anyRequiredAugments)}\tincompat={JoinPassives(d.incompatibleAugments)}\tblacklist={JoinPassives(d.blacklistedAugments)}\treqChars={JoinChars(d.requiredCharacters)}\tblackChars={JoinChars(d.blacklistedCharacters)}");
            }
            catch (Exception ex)
            {
                sb.AppendLine($"{prefix}\tERROR\t{ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void DumpPassives(StringBuilder sb)
        {
            var seen = new HashSet<int>();
            try
            {
                Il2CppArrayBase<PassiveSO> all = Resources.FindObjectsOfTypeAll<PassiveSO>();
                if (all == null)
                {
                    return;
                }

                var list = new List<PassiveSO>();
                foreach (PassiveSO p in all)
                {
                    if (p != null && seen.Add(p.id))
                    {
                        list.Add(p);
                    }
                }
                list.Sort((a, b) => a.id.CompareTo(b.id));

                foreach (PassiveSO p in list)
                {
                    string name = Safe(() => p.name);
                    string cfgType = "?";
                    string cfgName = "ERR";
                    string desc0 = "ERR";
                    string descPid = "ERR";
                    string shortDesc = "ERR";
                    string props = "";
                    string levelDescs = "";
                    try
                    {
                        var cfg = p.config;
                        if (cfg != null)
                        {
                            cfgType = cfg.GetType().Name;
                            cfgName = Safe(() => cfg.GetName());
                            desc0 = Safe(() => cfg.GetDescription());
                            descPid = Safe(() => cfg.GetDescription(0));
                            shortDesc = Safe(() => cfg.GetShortDescription());
                            props = SafeProps(cfg);
                            var parts = new List<string>();
                            for (int lvl = 0; lvl < 6; lvl++)
                            {
                                int lv = lvl;
                                try
                                {
                                    string dl = cfg.GetDescription(lv);
                                    parts.Add(dl ?? "<null>");
                                }
                                catch (Exception ex)
                                {
                                    parts.Add("<ERR:" + ex.GetType().Name + ">");
                                    break;
                                }
                            }
                            levelDescs = string.Join(" || ", parts);
                        }
                    }
                    catch (Exception ex)
                    {
                        cfgType = "CONFIG_ERR:" + ex.GetType().Name;
                    }

                    sb.AppendLine($"PASSIVE\t{p.id}\t{Esc(name)}\t{Esc(cfgType)}\t{Esc(cfgName)}\t{Esc(desc0)}\t{Esc(descPid)}\t{Esc(shortDesc)}\t{Esc(props)}\t{Esc(levelDescs)}");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"PASSIVE_ERROR\t{ex.GetType().Name}: {ex.Message}");
            }
        }

        private static string Safe(Func<string> f)
        {
            try
            {
                string v = f();
                return v ?? "<null>";
            }
            catch (Exception ex)
            {
                return $"<ERR:{ex.GetType().Name}:{ex.Message}>";
            }
        }

        private static string SafeProps(object cfg)
        {
            var sb = new StringBuilder();
            try
            {
                foreach (PropertyInfo prop in cfg.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (prop.GetIndexParameters().Length != 0)
                    {
                        continue;
                    }
                    Type pt = prop.PropertyType;
                    if (!(pt.IsPrimitive || pt.IsEnum || pt == typeof(string)))
                    {
                        continue;
                    }
                    try
                    {
                        object v = prop.GetValue(cfg);
                        if (sb.Length > 0) sb.Append(';');
                        sb.Append(prop.Name).Append('=').Append(v);
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }
            return sb.ToString();
        }

        private static int IdOf(PassiveSO p)
        {
            try { return p != null ? p.id : -1; } catch { return -1; }
        }

        private static int Len<T>(T arr) where T : class
        {
            try
            {
                if (arr == null) return -1;
                var prop = arr.GetType().GetProperty("Length");
                return prop != null ? Convert.ToInt32(prop.GetValue(arr)) : -1;
            }
            catch { return -1; }
        }

        private static string JoinPassives(Il2CppReferenceArray<PassiveSO> arr)
        {
            if (arr == null) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(IdOf(arr[i]));
            }
            return sb.ToString();
        }

        private static string JoinChars(Il2CppStructArray<UICharactersConfiguration.CharIdWrapper> arr)
        {
            if (arr == null) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(arr[i].charId);
            }
            return sb.ToString();
        }

        private static void AppendInts(StringBuilder sb, string prefix, Il2CppStructArray<int> arr)
        {
            if (arr == null)
            {
                sb.AppendLine($"{prefix}\t<null>");
                return;
            }

            sb.Append(prefix).Append('\t');
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(arr[i]);
            }
            sb.AppendLine();
        }

        private static string Esc(string s)
        {
            if (s == null) return "<null>";
            return s.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\r", "\\r").Replace("\n", "\\n");
        }
    }
}
