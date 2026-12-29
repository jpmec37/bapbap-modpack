using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using MelonLoader;

namespace FiveAugments
{
    /// <summary>
    /// Character-only Secret Augments ("Sonic Mod" fork).
    /// Unlocks vaulted augments PER CHARACTER, and only the owning character can roll them.
    /// No generic vaulted augments are included.
    /// </summary>
    internal static class SecretAugmentsModule
    {
        // ===== CATALOGO DE SECRETOS POR PERSONAGEM =====
        // Apenas vaulted com dono identificado (P_CharAugment_<Char>_*).
        // Fora de proposito:
        //   19  (Anna, High Speed)        - tira o dash da Anna (build-breaking)
        //   137 (Teevee, Little Big Laser) - tira o LMB da Teevee (build-breaking)
        //   127 (Sofia, old pyro blast)   - hidden/dev, texto incompleto
        //   241 (Chuck, Gigantic)         - hidden/dev
        //   304                           - quebrado (sem nome/descricao), sempre bloqueado em AugmentRules
        //   82, 33, 65, 148, 138, 50      - sem descricao no AUGMENTS.md (ex: 138 quebrava o botao direito do Teevee)

        // Vaulted sem dono de personagem: liberado para todo personagem habilitado com allowVaulted.
        // 359 Ultimate Recast foi removido por decisao de balanceamento (muito forte em certos bonecos).
        internal static readonly (int Id, string Name, string Desc)[] GlobalVaulted = Array.Empty<(int Id, string Name, string Desc)>();

        internal static bool IsGlobalVaulted(int id)
        {
            foreach ((int gid, _, _) in GlobalVaulted)
            {
                if (gid == id)
                {
                    return true;
                }
            }

            return false;
        }

        private static readonly Dictionary<int, SecretCharData> SecretCatalog = new Dictionary<int, SecretCharData>
        {
            [0] = new SecretCharData
            {
                CharName = "Kitsu",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (83, "Repel", "Habilidade de movimento empurra inimigos."),
                },
            },

            [1] = new SecretCharData
            {
                CharName = "Anna",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (18, "Flaming Dash", "Dash deixa trilha de fogo: 100 de dano a cada 0,5s."),
                    (393, "Tornado Blast", "Ultimate puxa inimigos e aplica Stun no inicio."),
                },
            },

            [2] = new SecretCharData
            {
                CharName = "Chuck",
                Vaulted = new (int Id, string Name, string Desc)[0],
            },

            [3] = new SecretCharData
            {
                CharName = "Sashimi",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (103, "Big Boom", "Finalizador do basico fica maior e aplica Slow."),
                    (105, "Clap Clap", "Secundario perde o Stun, mas da dano extra a voce e aliados por 3s."),
                    (107, "Macro Module", "Ultimate maior e com mais dano, mas sem knock-up."),
                },
            },

            [4] = new SecretCharData
            {
                CharName = "Kiddo",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (69, "Visions in the Flames", "Secundario revela inimigos."),
                },
            },

            [5] = new SecretCharData
            {
                CharName = "Zook",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (142, "Bigger Explosions", "Explosoes do basico ficam maiores."),
                    (144, "Evacuate", "Movimento empurra inimigos e da Sprint."),
                    (145, "Lmb Mines", "Segure o basico para mirar como na ultimate e solte para arremessar 3 minas ate 6 unidades. Cada mina causa 200 de dano; +1s de cooldown."),
                    (150, "Super Powered Mine", "Ultimate cria uma mina gigante."),
                    (403, "Big Jump", "Tatica causa mais dano, tem mais alcance e tem tempo de cast de 0,30 s."),
                },
            },

            [6] = new SecretCharData
            {
                CharName = "Skinny",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (115, "Master of Shadows", "Invisivel no inicio de cada rodada e ao matar."),
                    (118, "Scythe Storm", "Ataque basico vira projetil a distancia, mas -20% de dano."),
                },
            },

            [7] = new SecretCharData
            {
                CharName = "Froggy",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (47, "One Two Dagger", "Terceiro ataque basico atinge todos os alvos."),
                    (49, "Yuck", "Lingua na parede da +100 de dano no proximo basico e aplica Snare. Froggy fica vermelho enquanto o bonus estiver pronto."),
                },
            },

            [8] = new SecretCharData
            {
                CharName = "Teevee",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (131, "Clone Tether", "Cabos nos clones causam 75 de dano em inimigos."),
                    (133, "Clone Bomb", "Secundario poe bombas em voce e no clone: 350 de dano, raio 4, 1s de delay."),
                    (135, "Laser Stun", "3 lasers em 3s atordoam por 1s."),
                    (136, "More Lasers", "Secundario mais rapido e recastavel, mas com menos dano."),
                    (139, "Swap Dmg", "Trocar com clone causa dano nos alvos entre voce e o destino."),
                    (140, "Ultimate Clone", "Clone da ultimate causa mais dano e dura mais."),
                },
            },

            [9] = new SecretCharData
            {
                CharName = "Sofia",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (124, "Crushing Blow", "Finalizador do basico e mais lento, mas causa mais dano."),
                    (128, "Revenge", "Apos counter, +50 de dano por hit que o counter recebeu, por 3s."),
                    (129, "Stacking Dash", "Acertar o dash da +20 de dano a todos os dashes futuros na rodada."),
                    (401, "Parry Blast", "Especial explode: 200 de dano + Stun."),
                },
            },

            [10] = new SecretCharData
            {
                CharName = "Jiro",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (54, "You dropped this", "Ultimate faz os alvos derrubarem um consumivel."),
                    (55, "Flurry of Kicks", "Acertar o basico da 30% de attack speed; reseta apos 3s sem atacar."),
                },
            },

            [11] = new SecretCharData
            {
                CharName = "Bishop",
                Vaulted = new (int Id, string Name, string Desc)[]
                {
                    (23, "Big Mouth", "Aumenta o tamanho da boca em 15%."),
                    (27, "Tether of Agony", "Tethers aplicam 20% de Amplify."),
                    (394, "Bad Breath", "Especial deixa fumaca: 600 de dano em 6s."),
                    (395, "Fear Blast", "Ultimate aplica Fear por 0,75s no inicio."),
                    (396, "Shiny Teeth", "Especial aplica Blind por 4s."),
                },
            },

            // Sem vaulted proprio (397/398 da Eve ja sao live; Kat e Rocky nao tem vaulted).
            [12] = new SecretCharData
            {
                CharName = "Eve",
                Vaulted = new (int Id, string Name, string Desc)[0],
            },

            [13] = new SecretCharData
            {
                CharName = "Kat",
                Vaulted = new (int Id, string Name, string Desc)[0],
            },

            [14] = new SecretCharData
            {
                CharName = "Rocky",
                Vaulted = new (int Id, string Name, string Desc)[0],
            },
        };

        // ===== ESTADO RUNTIME =====
        private static SecretAugmentsConfig _config;
        private static bool _initialized;

        // Conjunto POR PERSONAGEM. Nunca usar um HashSet global em IsSecretAllowed.
        private static readonly Dictionary<int, HashSet<int>> _allowedByChar = new Dictionary<int, HashSet<int>>();

        internal static void Initialize(SecretAugmentsConfig config)
        {
            _config = config ?? new SecretAugmentsConfig();
            _config.EnsureDefaults();
            _initialized = true;
            RebuildAllowedSets();

            MelonLogger.Msg(
                $"[FiveAugments.Secret] Initialized: globalEnabled={_config.GlobalEnabled}, " +
                $"charsEnabled={CountEnabledCharacters()}, totalAllowed={TotalAllowed()}");
        }

        private static void RebuildAllowedSets()
        {
            _allowedByChar.Clear();

            if (_config == null || !_config.GlobalEnabled)
            {
                return;
            }

            foreach (KeyValuePair<int, SecretCharConfig> kvp in _config.EnabledCharacters)
            {
                int charId = kvp.Key;
                SecretCharConfig charCfg = kvp.Value;
                if (charCfg == null || !charCfg.Enabled)
                {
                    continue;
                }

                var set = new HashSet<int>();

                if (charCfg.AllowVaulted)
                {
                    if (SecretCatalog.TryGetValue(charId, out SecretCharData data))
                    {
                        foreach ((int id, _, _) in data.Vaulted)
                        {
                            set.Add(id);
                        }
                    }

                    // Vaulted global (sem dono): liberado para todo personagem habilitado.
                    foreach ((int id, _, _) in GlobalVaulted)
                    {
                        set.Add(id);
                    }
                }

                if (charCfg.ExtraAllowedIds != null)
                {
                    foreach (int id in charCfg.ExtraAllowedIds)
                    {
                        set.Add(id);
                    }
                }

                // Broken or descriptionless ids are filtered out of the usable set so injection never even tries.
                set.RemoveWhere(AugmentRules.AlwaysBlockedBrokenIds.Contains);
                set.RemoveWhere(AugmentRules.NoDescriptionVaultedIds.Contains);
                _allowedByChar[charId] = set;
            }
        }

        private static int CountEnabledCharacters()
        {
            return _config?.EnabledCharacters?.Count(k => k.Value != null && k.Value.Enabled) ?? 0;
        }

        private static int TotalAllowed()
        {
            return _allowedByChar.Values.Sum(s => s.Count);
        }

        // ===== API PARA AugmentRules =====

        /// <summary>True only when this exact augment is unlocked for this exact character.</summary>
        internal static bool IsSecretAllowed(int charId, int augmentId)
        {
            if (!_initialized || _config == null || !_config.GlobalEnabled)
            {
                return false;
            }

            return _allowedByChar.TryGetValue(charId, out HashSet<int> set) && set.Contains(augmentId);
        }

        /// <summary>IDs unlocked for this character (own vaulted + optional per-char extras).</summary>
        internal static List<int> GetAllowedSecretsForChar(int charId)
        {
            if (!_initialized || _config == null || !_config.GlobalEnabled)
            {
                return new List<int>();
            }

            if (!_allowedByChar.TryGetValue(charId, out HashSet<int> set))
            {
                return new List<int>();
            }

            return new List<int>(set);
        }

        /// <summary>All unlocked secret ids across every character (for audit/self-test only).</summary>
        internal static HashSet<int> GetAllAllowedSecretIds()
        {
            var all = new HashSet<int>();
            foreach (HashSet<int> set in _allowedByChar.Values)
            {
                all.UnionWith(set);
            }
            return all;
        }

        internal static string GetCharName(int charId)
        {
            return SecretCatalog.TryGetValue(charId, out SecretCharData data) ? data.CharName : $"char{charId}";
        }

        /// <summary>True only when the id is in this character's own vaulted catalog (not an extra).</summary>
        internal static bool IsOwnCatalogSecret(int charId, int id)
        {
            if (!SecretCatalog.TryGetValue(charId, out SecretCharData data))
            {
                return false;
            }

            foreach ((int vaultedId, _, _) in data.Vaulted)
            {
                if (vaultedId == id)
                {
                    return true;
                }
            }

            return false;
        }

        internal static void LogAudit()
        {
            MelonLogger.Msg("[FiveAugments.Secret] === CHARACTER SECRETS AUDIT ===");
            if (_config == null)
            {
                MelonLogger.Msg("  config=null");
                return;
            }

            MelonLogger.Msg($"  GlobalEnabled={_config.GlobalEnabled} EnabledChars={CountEnabledCharacters()} TotalAllowed={TotalAllowed()}");
            for (int charId = 0; charId < 15; charId++)
            {
                if (!_allowedByChar.TryGetValue(charId, out HashSet<int> set) || set.Count == 0)
                {
                    continue;
                }

                MelonLogger.Msg($"  {GetCharName(charId)}({charId}): {string.Join(",", set.OrderBy(x => x))}");
            }
        }

        private class SecretCharData
        {
            public string CharName;
            public (int Id, string Name, string Desc)[] Vaulted = new (int, string, string)[0];
        }
    }

    /// <summary>Configuracao do modulo de secretos (serializada em FiveAugments.json).</summary>
    [Serializable]
    public class SecretAugmentsConfig
    {
        [JsonPropertyName("globalEnabled")]
        public bool GlobalEnabled { get; set; } = true;

        [JsonPropertyName("enabledCharacters")]
        public Dictionary<int, SecretCharConfig> EnabledCharacters { get; set; } = new Dictionary<int, SecretCharConfig>();

        public SecretAugmentsConfig()
        {
            EnsureDefaults();
        }

        /// <summary>Garante que os 15 personagens existam no dicionario apos o load do JSON.</summary>
        public void EnsureDefaults()
        {
            EnabledCharacters ??= new Dictionary<int, SecretCharConfig>();
            for (int i = 0; i < 15; i++)
            {
                if (!EnabledCharacters.TryGetValue(i, out SecretCharConfig cfg) || cfg == null)
                {
                    EnabledCharacters[i] = new SecretCharConfig();
                }
            }
        }
    }

    [Serializable]
    public class SecretCharConfig
    {
        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; } = true;

        [JsonPropertyName("allowVaulted")]
        public bool AllowVaulted { get; set; } = true;

        /// <summary>IDs extras só para este personagem. Default vazio; quebra-galho manual.</summary>
        [JsonPropertyName("extraAllowedIds")]
        public List<int> ExtraAllowedIds { get; set; } = new List<int>();
    }
}
