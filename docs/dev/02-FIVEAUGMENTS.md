# 02 — FiveAugments: arquitetura e funcionamento

> Módulo de augments de `BAPBAPModpack.dll`. Harmony ID `gg.bapbap.fiveaugments`. Código em [`src/FiveAugments/`](../../src/FiveAugments/).

O build experimental da Kat acrescenta 10 classes às 49 da beta unificada. O log esperado é `Ready (59/59 patch classes applied)`. `KatBalance.cs` ajusta o Attack Speed base e os augments `58`, `59` e `60`. `KatTrainingUlt.cs` adiciona Gato de Resgate ao dropdown local da Kat no Training e aplica o efeito no primeiro acerto do E. O protótipo não usa ID de augment nem altera as tabelas de pool. [Ajustes e testes da Kat](08-KAT-PROPOSTAS.md)

---

## 1. Arquivos

| Arquivo | Linhas | Função |
|---|---:|---|
| [FiveAugmentsMod.cs](../../src/FiveAugments/FiveAugmentsMod.cs) | 549 | Módulo de augments: carrega config, `AugmentRules.WarmUp()`, registra as **59 classes de patch** uma a uma, aplica `EnsureFive`/`EnsureCardSlots`/`SyncCardVisibility`. Contém os patches das 5 cartas e da UI da seleção. As classes da Kat ficam em `KatBalance.cs`/`KatTrainingUlt.cs`. |
| [AugmentRules.cs](../../src/FiveAugments/AugmentRules.cs) | 1986 | **Núcleo das regras.** Tabelas estáticas do catálogo (`StaticGenericIds`, `StaticCharIds`, `HiddenDevIds`, …), `CheckAllowedId`, `FilterTailoredPool`, `SanitizeSelection`, `CanRepeatOwnedAugment`, `IsAvailableForPlayer`, cache de pool, `RunSelfTest`. |
| [AugmentConfig.cs](../../src/FiveAugments/AugmentConfig.cs) | 126 | `FiveAugmentsConfig` — lê/cria `UserData\FiveAugments.json`. |
| [SecretAugmentsModule.cs](../../src/FiveAugments/SecretAugmentsModule.cs) | 352 | Catálogo dos **33 segredos** por personagem, `IsSecretAllowed`, `GetAllowedSecretsForChar`, config `secretAugments`, `LogAudit`. |
| [ArenaSettingsGrouping.cs](../../src/FiveAugments/ArenaSettingsGrouping.cs) | 610 | Injeta segredos nas grades do Customize (`GetAugmentIdsForChar`, `AddAugmentCustomizationGrid`) e nos dropdowns do Training; `AfterCustomizeGridBuilt` (só log), `ResolveCharIdForGrid`. |
| [AugmentBalancePatches.cs](../../src/FiveAugments/AugmentBalancePatches.cs) | 788 | Tunes idempotentes em 23 `PassiveSO`s + reescrita das descrições numéricas das cartas (`BalanceConfigGetDescPatch`). |
| [SofiaCombustionNerf.cs](../../src/FiveAugments/SofiaCombustionNerf.cs) | 363 | Nerf configurável do `123` (Combustion): máx. 2 ultimates por carga, countdown 3 s (mín. 1 s). |
| [StatStackPatch.cs](../../src/FiveAugments/StatStackPatch.cs) | 88 | Torna `377` (Crit Chance) e `378` (Crit Dmg) empilháveis duplicando o nível em `levelStats.levels`. |
| [UltimateRecastFix.cs](../../src/FiveAugments/UltimateRecastFix.cs) | 358 | Salvaguarda/diagnóstico do `359` (Ultimate Recast): descrições seguras sem crashar o card loop. Hoje o `359` está sempre bloqueado. |
| [VaultedAugmentPolish.cs](../../src/FiveAugments/VaultedAugmentPolish.cs) | 1349 | Polimento dos vaulted/secretos: tornado `393`, escala `118`, VFX `23`, log `136`, reveal Kiddo `69`, blind Bishop `396`, limites Zook `403` / Sashimi `107`, Clone Bomb, Scythe Storm sem melee. |
| [CloneBombAudioFix.cs](../../src/FiveAugments/CloneBombAudioFix.cs) | 789 | Clone Bomb (`133`) da Teevee: limpa áudio da Eve do prefab, troca VFX pelo VFX do clone da Teevee, toca SFX da Teevee + explosão de barril. |
| [IconOverrideModule.cs](../../src/FiveAugments/IconOverrideModule.cs) | 148 | Carrega `UserData\FiveAugments\Icons\<id>.png` e aplica em `PassiveSO.config.icon`/`smallIcon`. |
| [IconAuditModule.cs](../../src/FiveAugments/IconAuditModule.cs) | 356 | Gera `UserData\FiveAugments\ICON_AUDIT.txt` + exports `Icons_Ref\`/`Icons_Abilities\`. |
| [LayoutFix.cs](../../src/FiveAugments/LayoutFix.cs) | 475 | Layout da fileira de 5 cartas (espaçamento/centralização) + diagnósticos com `FIVEAUGMENTS_LAYOUT_AUDIT=1`; helpers `ClassName`, `DescribeRect`, `DescribeLayoutComponents`. |
| [CatalogDump.cs](../../src/FiveAugments/CatalogDump.cs) | 407 | Dump do catálogo vivo quando `FIVEAUGMENTS_DUMP=<arquivo>`. |
| [KatBalance.cs](../../src/FiveAugments/KatBalance.cs) | 266 | Ajustes da Kat: Attack Speed base 1,00 → 1,15, Hissing Cats `58` 20% → 22%, Twin Kittens `60` 75% → 80%, Polymorph Heal `59` +15% na cura do gato gerado e descrições. |
| [KatTrainingUlt.cs](../../src/FiveAugments/KatTrainingUlt.cs) | 188 | Protótipo **Gato de Resgate** no Training: opção local no dropdown da Kat, projétil do E ×0,5, gato no primeiro acerto e limpeza. Sem ID no catálogo. |
| [BAPBAPModpack.csproj](../../src/BAPBAPModpack/BAPBAPModpack.csproj) | — | Projeto unificado `net6.0` e referências do MelonLoader. |

Documentação irmã: [../../src/FiveAugments/README.md](../../src/FiveAugments/README.md) (resumo por arquivo), [../../src/FiveAugments/BALANCE.md](../../src/FiveAugments/BALANCE.md) (ideias de balance; nota do `359` corrigida em 2026-12-28), [../AUGMENTS.md](../AUGMENTS.md) (catálogo; corrigido em 2026-12-28 quanto a `359` e `82/33/65/148/138/50`).

---

## 2. Ciclo de vida

### `Initialize()` chamado pela entrada do modpack

```text
1. MelonLogger.Msg("[FiveAugments] Initializing (target = 5 augment choices).")
2. AugmentConfig.Load()            -> cria/lê UserData\FiveAugments.json
3. AugmentRules.WarmUp()
   ├─ loga "Rules active: goodOnly=..., blockIncompatible=..., onlyCharAugments=..., allowHiddenDev=..., defaultWeakBlocklist=0, hiddenDevCatalog=29."
   ├─ SecretAugmentsModule.LogAudit()   -> loga os 33 IDs por personagem (15 chars)
   └─ RunSelfTest()                     -> "SelfTest PASS: live=160 (generic=64, chars=15), hidden=29, allowedLivePerChar=[...]"
4. new Harmony("gg.bapbap.fiveaugments")
5. Para cada uma das 59 classes em patchTypes:
      harmony.CreateClassProcessor(tipo).Patch();
      OK    -> "Patch OK: <Nome>"
      falha -> "Patch FAILED: <Nome>: <TipoExcecao>: <mensagem>"   (não derruba as demais)
6. "Ready (59/59 patch classes applied)."
```

**Regra:** toda classe nova de patch precisa ser adicionada à lista `patchTypes` em `FiveAugmentsMod.cs`. O registro individual faz um patch incompatível (ex.: método mudou depois de update do jogo) falhar sozinho, sem desligar o resto — mas o log `Patch FAILED` é o primeiro lugar a olhar quando algo "sumiu".

### `Tick()` chamado pelo `OnUpdate()` do modpack

```text
VaultedAugmentPolish.TickTornadoPull(Time.deltaTime);   // 393: pull suave contínuo (2,4 m/s)
VaultedAugmentPolish.TickKiddoReveal(Time.deltaTime);   // 69: mantém o reveal dos inimigos
VaultedAugmentPolish.TickBishopBlind(Time.deltaTime);   // 396: overlay de blind
KatBalance.PrunePolymorphCats();                         // limpa o rastro dos gatos do Polymorph que sumiram
KatTrainingUlt.ResetIfTrainingEnded();                   // desliga o Gato de Resgate ao sair do Training
```

Não há mais sonda de layout no `OnUpdate` (a antiga `TickProbe` foi removida junto com a compressão da grade).

---

## 3. As 5 cartas

| Peça | O que faz |
|---|---|
| `FiveAugmentsMod.ChoiceCount = 5` | Constante usada em todo o mod. |
| `EnsureFive(manager, source)` | Se `manager.augmentChoicesNum != 5`, grava 5 e loga `augmentChoicesNum 3 -> 5 (<source>)` (uma vez por source). |
| `EnsureCardSlots(ui, count, source)` | Garante `UIAugments.augmentElements.Length >= count`: se o `Awake` rodou antes do count subir, instancia os cards que faltam a partir de `augmentElementPrefab` no `augmentElementsContainer` e liga `OnSubmitAction` → `ClSelectAugment(i)` (igual ao `Awake` nativo). |
| `SyncCardVisibility(ui, activeCount)` | Esconde/desativa elementos além de `activeCount` (seleção veio com 3, mostra 3). |
| `GetRandAugmentSelectionPatch`, `GetRandAugmentSelectionDataPatch`, `GetAugmentSelectionPatch` | Prefix: `EnsureFive` antes de cada rolagem (host gera 5). |
| `UIAugmentsAwakePatch` | Postfix: `EnsureFive` + `EnsureCardSlots(5)`. |
| `ClSetupAugmentSelectionPatch` | Prefix/Postfix: `EnsureFive`, `EnsureCardSlots(max(selectionIds.Length, 5))`, `SyncCardVisibility`. |
| `ClShowAugmentUIPatch` | Postfix: `SyncCardVisibility(active)`. |
| `SelectedAugmentFallbackPatch` | Fallback do clique em carta. |
| `UIAugmentElementInitializeAugmentPatch` | Proteção na inicialização de carta (relata falha via `ReportCardInitFailure`, não derruba a seleção). |
| `UIAugmentsUpdateLayoutPatch` + `LayoutFix` | Espaçamento/centralização da fileira de 5 cartas: só aplica a centralização depois que o container estabiliza (largura ≥ 1000 px; o estado transitório de 432 px causava o deslocamento da beta). Auditoria extra só com `FIVEAUGMENTS_LAYOUT_AUDIT=1`. |

> **Não patchar `AugmentManager.Awake`** (é `ret` vazio; ver 01-LOGICA-BAPBAP §1).

---

## 4. Regras de pool e sanitização (`AugmentRules.cs`)

### 4.1 Tabelas estáticas (fonte da verdade)

| Tabela | Conteúdo | Para quê |
|---|---|---|
| `StaticGenericIds` | 64 IDs genéricos ativos (lista na §2 de 01-LOGICA-BAPBAP) | Decide "genérico legítimo" sem ler `manager.genericAugmentIds` (poluído por outros mods). |
| `StaticCharIds` | `Dictionary<int,int[]>`: 15 personagens (0–14) com seus 96 IDs live | Decide "do personagem certo" e identifica a grade no Customize. |
| `HiddenDevIds` | 29 IDs `ShowUI=false` | Só entram com `allowHiddenDev=true` ou `extraAllowedIds`. |
| `HiddenDevCharOwner` | `{127 → 9 (Sofia), 241 → 2 (Chuck)}` | Com `allowHiddenDev=true`, hidden de dono conhecido ainda é bloqueado para os outros personagens. |
| `DefaultBlockedGoodIds` | **vazio** | "Genéricos fracos/trap" — esvaziado a pedido: todos os 64 genéricos ativos são oferecidos. |
| `AlwaysBlockedBrokenIds` | `{304, 359}` | `304` = `P_OnUse_Lmb_OnHit_Poison_FFA` sem nome/descrição; `359` = Ultimate Recast (removido por balanceamento). Nunca oferecidos, mesmo com `extraAllowedIds`. |
| `NoDescriptionVaultedIds` | `{82, 33, 65, 148, 138, 50}` | Vaulted sem descrição no build (ex.: `138` Scatter Shot quebra o botão direito da Teevee). Bloqueados no pool **e** fora do catálogo de secretos. |
| `SingleStackCapIds` | `{191, 23, 376, 384}` | 1 stack só: `191` Blood Rune of Damage (evita bug/disconnect ao empilhar), `23` Big Mouth, `376` Cooldown Reduction, `384` Movement Speed. |
| `RepeatableStatFillerIds` | `{375, 377, 378, 379, 381, 382}` | Attack Speed, Crit Chance, Crit Dmg, Damage, Health, Lifesteal — repetem enquanto o jogo permitir. |
| `NativeMinorFillerIds` | `{389, 390, 391}` | Fillers menores nativos (Attack Speed, Damage, HP): o jogo só os anexa quando o pool seca; ficam **por último**. |
| `OrderedBlockedAfterOwned` | `293 → {M1s…}`, `118 → {113}`, `133 ↔ {135,136}`, `136 → {133}`, `146 ↔ {150}` | Incompatibilidades **unidirecionais** (ver 4.4). |

### 4.2 `CheckAllowedId(charId, id, rules, cfg, extraAllowed, extraBlocked, manager)` — ordem exata

| # | Condição | Retorno (motivo) |
|---:|---|---|
| 1 | `id < 0` | `invalid-id` |
| 2 | `AlwaysBlockedBrokenIds` (`304, 359`) | `broken-preview` |
| 3 | `UltimateRecastFix.IsRuntimeBlocked(id)` | `recast-unusable` |
| 4 | `NoDescriptionVaultedIds` (`82,33,65,148,138,50`) | `no-description` |
| 5 | `extraBlocked` (config) | `config-blocked` |
| 6 | `manager != null` e `IsBlockedByUserVault` (desmarcado no Customize) | `vaulted-by-user` |
| 7 | `manager != null` e `IsBlockedByPoolBlacklist` | `pool-blacklist` |
| 8 | `manager != null` e `NativeMinorFillerIds` (`389/390/391`) | **permitido** (`null`) — só com manager vivo (SelfTest passa `manager == null` e continua rejeitando) |
| 9 | `SecretAugmentsModule.IsSecretAllowed(charId, id)` | **permitido** |
| 10 | não é live, nem hidden, nem extra | `not-in-catalog` |
| 11 | hidden e `allowHiddenDev=false` e não é extra | `hidden-dev` |
| 12 | `onlyCharacterAugments && genérico && !extra` | `generic-blocked` |
| 13 | `onlyGoodAugments && live && DefaultBlockedGoodIds` (vazio) | `weak-blocklist` |
| 14 | `blockIncompatibleCharacters`: é genérico ou do char → **permitido**; hidden/extra com dono conhecido de outro char → `other-character`; live de outro char → `other-character` | |

Observações: `extraAllowed` fura só as regras 10–13 (não fura 1–7, nem `broken-preview`/`no-description`). `IsBlockedByUserVault` e `IsBlockedByPoolBlacklist` respeitam o que o jogador desmarcou no Customize e a blacklist do jogo.

### 4.3 `FilterTailoredPool` (Postfix de `AugmentManager.GetTailoredAugmentPool`)

1. Resolve o player (`player ?? PlayerManager.LocalInstance`), lê `charId`, config e sets `extraAllowed`/`extraBlocked`.
2. Roda `UltimateRecastFix.RunDiagnosticOnce()`, `AugmentBalancePatches.ApplyBalanceIfNeeded()`, `IconAuditModule.TryAuditOnce()`, `IconOverrideModule.ApplyIfNeeded()` (tudo idempotente).
3. **Injeção dos segredos:** se `type` é `PoolType.Character` ou `PoolType.All`, pega `SecretAugmentsModule.GetAllowedSecretsForChar(charId)` e acrescenta ao `pool` os que passam por: não `AlwaysBlockedBrokenIds`, não runtime-blocked, não `extraBlocked`, não vaulted pelo usuário, não na blacklist, não já possuído, não bloqueado por ordem, não já no pool. Loga `Secret pool char=… (Nome) type=…: +N [ids] (pool=…)`. Em outros `PoolType`, loga `skipped (not a normal pool; N unlocked)` uma vez por (char, tipo).
4. **Filtragem:** percorre o pool de trás para frente e remove o que `CheckAllowedId` reprovar, o que já é possuído e não pode repetir (`already-owned` via `CanRepeatOwnedAugment`), o que está bloqueado por ordem (`order-blocked-by-<id>`) e duplicatas. O que o jogo pôs no pool (inclusive os fillers `389/390/391` quando o pool secou) fica — sem reordenar nem adiar.
5. Guarda os IDs sobreviventes no cache por (player, charId) — usado depois para escolher substitutos "nativos-válidos".
6. Loga `Tailored pool char=… type=…: antes -> depois (removed <motivo>=n, …)` (limitado a 12 logs).

### 4.4 `CanRepeatOwnedAugment` e `OrderedBlockedAfterOwned`

`CanRepeatOwnedAugment` (pode repetir um augment que o jogador já tem?):

```text
1. Se é segredo/vaulted liberado (SecretAugmentsModule.IsSecretAllowed) -> NÃO (sempre 1 stack)
2. SingleStackCapIds (191, 23, 376, 384)                                 -> NÃO
3. manager.AugmentReachedMaxLevel(player, id)                            -> NÃO
4. RepeatableStatFillerIds ou NativeMinorFillerIds                       -> SIM
5. GetConfiguredMaxLevel(id) <= 1                                        -> NÃO
   (AugmentReachedMaxLevel devolve false para MaxLevel <= 0; sem isso, augments de 1 nível sem MaxLevel repetiriam para sempre)
6. ownedLevel < maxLevel - 1
```

`OrderedBlockedAfterOwned` (se o jogador **já tem** a chave, o valor não pode mais ser oferecido; a ordem inversa é permitida):

| Já possui | Bloqueia depois | Motivo |
|---|---|---|
| `293` (Primary For Ult) | `94, 158, 160, 161, 166, 179, 252, 282, 315, 322, 353, 375` (genéricos M1/AS/Fire Wave), `103, 142, 145, 118, 47, 124, 55` (vaulted M1), `75, 78, 88, 89, 93` (Kitsu), `20, 22` (Anna), `305` (Chuck), `111` (Sashimi), `113, 114, 238` (Skinny), `56` (Jiro) | `293` desliga o ataque básico (M1). |
| `118` (Skinny Scythe Storm) | `113` | `118` troca o M1 corpo a corpo por projétil. |
| `133` (Teevee Clone Bomb) | `135`, `136` | `133` troca o secundário; `133 + 136` congela o movimento da Teevee. |
| `136` (Teevee More Lasers) | `133` | mutual com `133`. |
| `146` (Zook Central Turret) | `150` | torre sobrepõe a mina gigante. |
| `150` (Zook Super Powered Mine) | `146` | mutual com `146`. |

### 4.5 `SanitizeSelection` (pós-processamento da seleção devolvida)

Chamado pelos patches `SanitizeGetAugmentSelectionPatch` e `SanitizeGetRandAugmentSelectionPatch` sobre o array `AugmentData[]` que o host devolveu. Garantias:

1. **Valida cada slot:** `CheckAllowedId`; não pode estar em `excludedIds` (já oferecidos na mesma rodada); não pode duplicar; precisa passar em `IsAvailableForPlayer` (dono, dependências, árvores, max level) — **exceto** fillers nativos `389/390/391`, que são fallback puro e só são filtrados por vault/blacklist/duplicata.
2. **Filler-last:** se um filler nativo (`389/390/391`) entrou na seleção enquanto ainda existe candidato regular, ele é trocado por um regular sorteado (`BuildReplacementCandidates`) — o filler volta para o pool. Só fica filler quando não há mais regular.
3. **Reposição:** slots inválidos são preenchidos com candidatos regulares em ordem de preferência: (1) cache do pool tailorado filtrado, (2) catálogo (live do char + genéricos + segredos permitidos + extras), (3) fillers nativos. O nível (`nextLevel`) é `ownedLevel + 1` (ou 0 se não possui); o `tier` do slot original é preservado (`< 0` vira 0).
4. **Drop de slot:** se não há nenhum candidato válido, o slot é **removido** (nunca fica carta inválida, repetida, já possuída ou de outro boneco na tela). Loga `dropped slot i (id=…, reason=…)`.
5. **Multiplayer guard (pad até 5):** se sobrarem menos de `ChoiceCount` (ex.: host/outro caminho mandou 3 ou 4), completa com regulares e depois fillers até 5; se não houver mais nada, loga `selection has N/5 options`.
6. **Logs:** `Selection sanitized (fonte, char=…, tierParam=…): slot 2: 304 -> 230/L0 (regular, broken-preview, tier=0) => [...]` (até 40) ou `Selection OK (...)` (até 8, só `GetRandAugmentSelection`).

`BuildReplacementCandidates` monta a lista de substitutos na ordem: cache do pool → catálogo estático (genéricos/live do char/segredos/extras) → hidden (se permitido) → fillers nativos (sempre por último, separados em `minorFallback`).

### 4.6 Interação com outros mods

- `[HarmonyAfter(PoolRandomizerHarmonyId, HiddenDevHarmonyId)]` nos patches de seleção/pool: `com.bapbap.standalone.pool.randomizer` (BAPBAPPoolRandomizer) e `com.bapbap.standalone.hidden.dev.arguments` (BAPBAPHiddenDevArguments) rodam **antes**; a sanitização do FiveAugments vence.
- `genericAugmentIds`/`allAugmentIds` do `AugmentManager` **não** são usados para decidir o que é live (o HiddenDevArguments injeta IDs neles).
- `MoreCustomSettings.dll` não deve existir em `Mods\` (o instalador guarda as DLLs antigas em backup e deixa só `BAPBAPModpack.dll`).

### 4.7 `RunSelfTest` (roda no boot, sem objetos de jogo)

Para cada `charId` 0–14, com config padrão:

- live permitido ⇔ (genérico e `onlyCharacterAugments=false` **ou** é do char) **e** não está nas blocklists;
- todo `HiddenDevIds` é negado (com config padrão);
- todo segredo do char é permitido **e** não vaza para nenhum outro char (checa `IsSecretAllowed(other, secret)` para todos os 15);
- todo ID 0–600 fora do catálogo/hidden/segredos é negado (`outsider`);
- com `AllowHiddenDev = true`: hidden passa, exceto dono estrangeiro conhecido (`127`/`241`);
- com `OnlyCharacterAugments = false`: todo genérico "bom" passa.

Saída: `SelfTest PASS: live=160 (generic=64, chars=15), hidden=29, allowedLivePerChar=[...]` ou `SelfTest FAIL (n): ...`. **Se o SelfTest falhar após um update do jogo, as tabelas estáticas estão erradas** (ver [05-ATUALIZAR-JOGO.md](05-ATUALIZAR-JOGO.md)).

---

## 5. Segredos (vaulted) por personagem — `SecretAugmentsModule`

Catálogo curado (33 IDs em 11 personagens). **Só o dono pode rolar** (`IsSecretAllowed(charId, id)` é um conjunto por personagem; nunca global). `GlobalVaulted` está **vazio**.

| charId | Personagem | IDs secretos |
|---:|---|---|
| 0 | Kitsu | `83` Repel |
| 1 | Anna | `18` Flaming Dash, `393` Tornado Blast |
| 2 | Chuck | — |
| 3 | Sashimi | `103` Big Boom, `105` Clap Clap, `107` Macro Module |
| 4 | Kiddo | `69` Visions in the Flames |
| 5 | Zook | `142` Bigger Explosions, `144` Evacuate, `145` Lmb Mines, `150` Super Powered Mine, `403` Big Jump |
| 6 | Skinny | `115` Master of Shadows, `118` Scythe Storm |
| 7 | Froggy | `47` One Two Dagger, `49` Yuck |
| 8 | Teevee | `131` Clone Tether, `133` Clone Bomb, `135` Laser Stun, `136` More Lasers, `139` Swap Dmg, `140` Ultimate Clone |
| 9 | Sofia | `124` Crushing Blow, `128` Revenge, `129` Stacking Dash, `401` Parry Blast |
| 10 | Jiro | `54` You dropped this, `55` Flurry of Kicks |
| 11 | Bishop | `23` Big Mouth, `27` Tether of Agony, `394` Bad Breath, `395` Fear Blast, `396` Shiny Teeth |
| 12 | Eve | — (`397`/`398` já são live) |
| 13 | Kat | — |
| 14 | Rocky | — |

**Fora de propósito** (não adicionar sem revisar): `19` (Anna High Speed — tira o dash), `137` (Teevee Little Big Laser — tira o LMB), `127` (Sofia, hidden/dev com texto incompleto), `241` (Chuck, hidden/dev), `304` (quebrado), `82, 33, 65, 148, 138, 50` (vaulted sem descrição). `359` está sempre bloqueado.

**Config (`FiveAugments.json` → `secretAugments`):**

```json
"secretAugments": {
  "globalEnabled": true,
  "enabledCharacters": {
    "9": { "enabled": true, "allowVaulted": true, "extraAllowedIds": [] }
  }
}
```

- `globalEnabled`: liga/desliga todos.
- `enabledCharacters.<charId>.enabled`: liga/desliga o personagem.
- `allowVaulted`: libera os vaulted do catálogo daquele personagem.
- `extraAllowedIds`: IDs extras manuais só para aquele personagem (quebra-galho).
- `EnsureDefaults()` garante as 15 entradas após o load do JSON.

**Como o segredo entra no jogo:** `CheckAllowedId` permite (regra 9) **e** `FilterTailoredPool` anexa os IDs ao pool nativo (o pool tailorado nunca contém vaulted, pois `InAll=false`), só em `PoolType.Character`/`All`. Segredo é sempre 1 stack (`CanRepeatOwnedAugment`), nunca aparece em Customize/build, e nunca duplica na mesma seleção (`seen`).

**Onde mais aparece:** nas grades do Customize e nos dropdowns do Training (via `ArenaSettingsGrouping`, §6). `LogAudit` loga no boot:

```text
[FiveAugments] SecretAugments audit (globalEnabled=..., 33 id(s) across 11 char(s)):
 Kitsu(0): 83
 Anna(1): 18,393
 ...
```

---

## 6. `ArenaSettingsGrouping` — Customize e Training

| Patch / método | Alvo | O que faz |
|---|---|---|
| `AugmentManagerGetAugmentIdsForCharPatch` | `AugmentManager.GetAugmentIdsForChar` (Postfix) | `AppendOwnSecrets(charId, result)`: quem pedir a lista de augments do personagem (ex.: montar a grade) recebe os live + os segredos do dono. |
| `UIArenaSettingsAddAugmentCustomizationGridPatch` | `UIArenaSettings.AddAugmentCustomizationGrid` (Prefix + Postfix) | **Prefix:** se o título/ids identificam um personagem (`ResolveCharIdForGrid`), injeta os segredos dele na lista `augmentIds` da grade. **Postfix:** `AfterCustomizeGridBuilt(...)` — **só loga** uma vez por grade (contador `_customizeGridLogs < 6`): `Customize grid 'Generic Augments': ids=64, items=64, root='Section_ItemCustomization(Clone)' pos=… size=1042x761 …, content='Grid' …, GLG[cell=120x80 sp=5x5 c=Flexible#2 pad=(10,0,22,10)], tileScale=1 (native layout kept, no resize).` |
| `UITrainingPopulateAugmentsDropdownPatch` | `UITraining.PopulateAugmentsDropdown` (Prefix + Postfix) | Injeta os segredos do personagem ativo no dropdown do Training; loga `Training dropdown grouped for Nome(id): antes -> depois (+N [ids])`. |
| `UITrainingOnAddCharAugmentPatch` | `UITraining.OnAddCharAugment` (Prefix) | Trata o clique de adicionar quando o selecionado é um segredo (com debounce `ShouldDebounceTrainingAdd`/`MarkTrainingSecretAdded`). |
| `UITrainingOnRemoveCharAugmentPatch` | `UITraining.OnRemoveCharAugment` (Prefix) | idem para remover (`MarkTrainingSecretRemoved`). |
| `AugmentManagerIsAugmentVaultedTrainingPatch` | `AugmentManager.IsAugmentVaulted` (Prefix) | **Só durante o populate do dropdown do Training**: devolve `false` para o segredo ativo daquele personagem; fora disso cai no nativo. |

`ResolveCharIdForGrid(title, ids)`: casa os IDs da grade com `StaticCharIds` (exige `hits >= 2 && hits*2 >= total` e pega o melhor); se não achar, compara o título com `GetCharName(charId)` (case-insensitive). `AppendOwnSecrets`/`IsTrainingSecretActive`/`LastTrainingCharAugmentIds` mantêm o estado do Training.

**A grade NÃO é redimensionada.** A versão anterior comprimia (tile 120×80 → 64×43, scale 0.533, seção fixa de 400 px, toggle "Hide/Show", label-fit). Tudo isso foi removido em 2026-12-28. Estado nativo verificado: `Generic Augments` 1042×761, grid 1042×707 (8 colunas × 8 linhas), 15 seções de personagem 1–2 linhas empilhadas com gap 12, `Contents` 1052×7453 rolável pelo `ScrollRect` nativo.

---

## 7. Balanceamento (`AugmentBalancePatches.cs`)

- `BalanceTargetIds` (23): `94, 157, 158, 161, 191, 235, 236, 237, 278, 282, 290, 293, 299, 307, 318, 324, 346, 350, 351, 356, 361, 365, 415`.
- `ApplyBalanceIfNeeded()` é idempotente (guarda configs já tunados por ponteiro) e é chamado em `UIAugments.Awake` e em `FilterTailoredPool`.
- Para cada `PassiveSO` cujo `id` está em `BalanceTargetIds`, chama `DispatchTune(id, baseCfg)` → `TuneXX(baseCfg)`. **Cada augment tem seu próprio método pequeno** (o `switch` monolítico antigo derrubava o JIT do CoreCLR 6.0.36). `Tune94` retorna `null` (evita crash).
- `BalanceConfigGetDescPatch` patcha `Passive.PassiveConfiguration.GetDescription()` **sem argumentos** (corpo real; a sobrecarga `(int)` é stub de vtable e **não** deve ser patchada). Ele reescreve **apenas os tokens numéricos** das descrições tunadas, preservando cores, `<sprite=…>` e o idioma — assim a carta, o catálogo e o tooltip mostram os números novos.
- Há um dicionário de descrições por nível (`PerLevelDescriptionOverrides`) para augments cujo texto exibido depende de quantas cópias o jogador já tem (os getters nativos só mostram o tier base).
- Tunes de vaulted/secretos ficam em `VaultedAugmentPolish` (Zook `403`, Sashimi `107`, etc.) e `SofiaCombustionNerf` (`123`).

> Ao adicionar um tune novo: adicione o ID em `BalanceTargetIds`, crie `TuneXX` (pequeno, sem genéricos), adicione o `case` no `DispatchTune` e, se o texto mudar, o `case` na reescrita de descrição (`case 94:`, `case 123:`, …). O catálogo de nomes/descrições fica em [../AUGMENTS.md](../AUGMENTS.md).

---

## 8. Nerf da Combustão da Sofia (`123`) — `SofiaCombustionNerf.cs`

- **Vanilla:** o ultimate (E) custa 1 carga em vez de 3 e dá 70% do dano; com a Combustão ativa a Sofia solta até 3 ultimates seguidos sem atraso.
- **Nerf:** no máximo **`combustionMaxCasts` = 2** ultimates por ciclo de carga (uma nova carga pelo cooldown normal do ult reseta o orçamento); countdown entre as duas de **`combustionCountdownSeconds` = 3 s** base, reduzido pelo mesmo fator de redução de cooldown do ult, **nunca abaixo de 1 s**, mostrado no sweep de cooldown da habilidade.
- **Patches:** `SofiaCombustionWaitForChargesPatch` (Prefix de `CustomWaitForChargesSubroutine.OnTick`) e `SofiaCombustionConsumeChargePatch` (Postfix de `CustomConsumeChargeSubroutine.OnEnter`).
- Configurável em `FiveAugments.json` (`combustionMaxCasts`, `combustionCountdownSeconds`).

---

## 9. Stack de estatísticas (`StatStackPatch.cs`)

`377` (Crit Chance) e `378` (Crit Dmg) vêm com 1 nível em `P_AugmentStats.Config` (`MaxLevel = 1`), então o jogo recusa a segunda cópia. O `ApplyIfNeeded` duplica o nível existente em `levelStats.levels` (`TargetLevels = 2`) e roda uma vez antes de qualquer leitura de `MaxLevel`. Com isso o 2º stack soma os mesmos atributos. (Os demais estatísticos `375/379/381/382` já tinham mais níveis; `376/384` ficam em 1 stack por `SingleStackCapIds`.)

---

## 10. Ultimate Recast (`359`) — `UltimateRecastFix.cs`

- O SO `359` (`P_UltRecast`/`P_AbilityRecast`) vem com `CustomDescription` chamando `GetLevelTierDescription` com `TierStats` de `stats` nulo → `PassiveConfiguration.GetDescription` explode e quebra o loop das cartas.
- O arquivo contém prefixes que devolvem descrição/valores seguros **só para o 359** (`UltimateRecastEntityGetDescPatch`, `UltimateRecastConfigLevelDescPatch`, `UltimateRecastConfigCustomDescPatch`, `UltimateRecastConfigTotalAddedPatch`, `UltimateRecastConfigMaxLevelPatch`, `UltimateRecastConfigTierStatsPatch`) e um `RunDiagnosticOnce()`.
- **Porém:** o `359` está em `AlwaysBlockedBrokenIds` (removido por balanceamento — forte demais em certos personagens), então `CheckAllowedId` sempre o bloqueia com `broken-preview` e ele nunca é oferecido. O fix é a salvaguarda caso outro caminho tente ler a descrição; **não** remover `359` de `AlwaysBlockedBrokenIds` sem decisão explícita.

---

## 11. Polimento dos vaulted (`VaultedAugmentPolish.cs` + `CloneBombAudioFix.cs`)

| ID | Personagem | O que o patch faz |
|---:|---|---|
| `393` | Anna — Tornado Blast | VFX de tornado no início do ult; **pull suave** (2,4 m/s) via `TickTornadoPull`, sem o `SE_Pulled` nativo. Patches `AnnaTornadoPullVfxPatch`, `AnnaTornadoSoftPullPatch`. |
| `118` | Skinny — Scythe Storm | Escala do bônus reduzida em 25% (`SkinnySeismicSlashScalePatch`); sem melee (`SkinnyScytheStormNoMeleePatch`). |
| `23` | Bishop — Big Mouth | VFX de AoE acompanha o raio real do hitbox (`BishopBigMouthAoePatch`, `…ActivatePatch`, `…ImpactTimePatch`, `…DescPatch`). |
| `136` | Teevee — More Lasers | Diagnóstico: loga `castingTime` vs `augCastingTime` para conferir sync da animação (`TeeveeReducedLaserDiagPatch`). |
| `69` | Kiddo — Visions in the Flames | `TickKiddoReveal` mantém o reveal dos inimigos. |
| `396` | Bishop — Shiny Teeth | `BishopBlindOverlayPatch`, `BishopBlindResetPatch`, `TickBishopBlind` (overlay de blind). |
| `…` (Set Big Snare) | Bishop | `BishopSetBigSnarePatch`. |
| `403` | Zook — Big Jump | Bônus de raio/distância limitado a **+25%** (`JumpAoeCapMult = 1.25`; `ZookBigJumpBalancePatch`, `ZookBigJumpIndicatorPatch`). |
| `107` | Sashimi — Macro Module | Bônus limitado a **+25%** (`SashimiMacroBalancePatch`, `SashimiMacroIndicatorPatch`). |
| `133` | Teevee — Clone Bomb | `CloneBombAudioFix` + `VaultedAugmentPolish`: limpa `AudioPlayFmod`/`StudioEventEmitter` da Eve no prefab `Hitbox_Blitz_AOE_Teevee`, troca os slots de VFX pelo VFX do clone da Teevee na escala de `hitboxRadius`, toca `sfxTeleportIn` da Teevee + explosão de barril (`PhysicsPropDestroy.sfxDestroy`), cooldown (`CloneBombCooldownPatch`). Patches `CloneBombActivatePassivePatch`, `…SpawnHitboxPatch`, `…MuteEveAudioPatch`, `…SwapVfxPatch`, `…DetonateVfxPatch`. |

Todos os patches dessa família são registrados na lista `patchTypes` e falham isoladamente se o método-alvo mudar.

---

## 12. Ícones (`IconOverrideModule.cs`, `IconAuditModule.cs`)

- **Override:** lê `UserData\FiveAugments\Icons\*.png` (arquivos `<id>.png`), cria `Sprite` em cache e aplica em `PassiveSO.config.icon` e `smallIcon` dos SOs carregados. Qualquer jogador pode trocar qualquer ícone só colocando um `<id>.png` novo (256×256, fundo transparente) na pasta. Logs: `IconOverride loaded 34 PNG(s) from …` e `IconOverride applied 34 custom icon(s) (total=34/34)`.
- **Conteúdo atual (34 PNGs):** os 33 secretos + `123` (Sofia). `69` é o emblema do olho em chamas (mantido); `27`, `393`, `394`, `401` antes usavam o ícone nativo e agora têm arte própria. Prompts em [../icones/prompts_individuais/LEIA-ME.md](../icones/prompts_individuais/LEIA-ME.md) (status atualizado em 2026-12-28: os 34 já estão no pacote).
- **Auditoria:** `ICON_AUDIT.txt` lista ícones ausentes, < 128×128 e sprites duplicados; `ExportReferenceIcons`/`ExportAbilityIcons` geram `UserData\FiveAugments\Icons_Ref\` (ícones reais dos augments) e `Icons_Abilities\` (ícones de habilidades) — **referência gerada, não editar nem confundir com ícones nativos do jogo**.
- O `ICON_AUDIT.txt` e os exports são gerados na primeira vez que o módulo roda (chamado no `FilterTailoredPool`). Não afetam o jogo.

---

## 13. `CatalogDump` (`FIVEAUGMENTS_DUMP`)

Com `FIVEAUGMENTS_DUMP=<arquivo>` definido, na primeira `UIAugments.Awake` grava o catálogo vivo (personagens, pools, árvores, dependências, descrições). Sem a variável, não faz nada. É a ferramenta para regenerar `docs/AUGMENTS.md` e as tabelas estáticas após update do jogo.

---

## 14. Configuração (`UserData\FiveAugments.json`)

Criado com defaults no primeiro boot (`MelonEnvironment.UserDataDirectory` = `BAPBAP\UserData`).

| Campo | Padrão | Efeito |
|---|---|---|
| `onlyGoodAugments` | `true` | Com `DefaultBlockedGoodIds` vazia, todos os 64 genéricos ativos são oferecidos. |
| `blockIncompatibleCharacters` | `true` | Só genéricos + ativos do próprio personagem; live de outro char é removido/substituído. |
| `onlyCharacterAugments` | **`false`** | `false` = genéricos ativos continuam no pool. **Não mudar o padrão sem pedido.** |
| `allowHiddenDev` | `false` | Libera os 29 hidden/dev (exceto dono estrangeiro conhecido). |
| `extraAllowedIds` | `[]` | Fura regras 10–13 para os IDs listados. |
| `extraBlockedIds` | `[]` | Bloqueia os IDs listados. |
| `combustionMaxCasts` | `2` | Nerf Sofia `123`. |
| `combustionCountdownSeconds` | `3` | Nerf Sofia `123` (mín. 1 s após redução de cooldown). |
| `secretAugments` | ver §5 | `globalEnabled`, `enabledCharacters.<id>` (`enabled`, `allowVaulted`, `extraAllowedIds`). |

---

## 15. Tabela das 59 classes de patch (ordem de registro)

| # | Classe | Arquivo | Alvo (resumo) |
|---:|---|---|---|
| 1 | `GetRandAugmentSelectionPatch` | FiveAugmentsMod.cs | `AugmentManager.GetRandAugmentSelection` — `EnsureFive` |
| 2 | `GetRandAugmentSelectionDataPatch` | FiveAugmentsMod.cs | `GetRandAugmentSelectionData` — `EnsureFive` |
| 3 | `GetAugmentSelectionPatch` | FiveAugmentsMod.cs | `GetAugmentSelection` — `EnsureFive` |
| 4 | `UIAugmentsAwakePatch` | FiveAugmentsMod.cs | `UIAugments.Awake` — `EnsureFive` + `EnsureCardSlots` |
| 5 | `ClSetupAugmentSelectionPatch` | FiveAugmentsMod.cs | `ClSetupAugmentSelection` — cards + visibilidade |
| 6 | `ClShowAugmentUIPatch` | FiveAugmentsMod.cs | `ClShowAugmentUI` — visibilidade |
| 7 | `SelectedAugmentFallbackPatch` | FiveAugmentsMod.cs | `UIAugmentElement.SelectedAugment` — fallback do clique |
| 8 | `GetTailoredAugmentPoolPatch` | AugmentRules.cs | `GetTailoredAugmentPool` — `FilterTailoredPool` |
| 9 | `SanitizeGetAugmentSelectionPatch` | AugmentRules.cs | `GetAugmentSelection` — `SanitizeSelection` |
| 10 | `SanitizeGetRandAugmentSelectionPatch` | AugmentRules.cs | `GetRandAugmentSelection` — `SanitizeSelection` |
| 11 | `UIAugmentElementInitializeAugmentPatch` | FiveAugmentsMod.cs | `UIAugmentElement.InitializeAugment` — proteção/relato |
| 12 | `UIAugmentsUpdateLayoutPatch` | LayoutFix.cs | layout da fileira de 5 |
| 13 | `AugmentManagerGetAugmentIdsForCharPatch` | ArenaSettingsGrouping.cs | `GetAugmentIdsForChar` — `AppendOwnSecrets` |
| 14 | `UIArenaSettingsAddAugmentCustomizationGridPatch` | ArenaSettingsGrouping.cs | `AddAugmentCustomizationGrid` — injeta segredos + log |
| 15 | `UITrainingPopulateAugmentsDropdownPatch` | ArenaSettingsGrouping.cs | dropdown do Training — injeta segredos |
| 16 | `UITrainingOnAddCharAugmentPatch` | ArenaSettingsGrouping.cs | adicionar secreto no Training |
| 17 | `UITrainingOnRemoveCharAugmentPatch` | ArenaSettingsGrouping.cs | remover secreto no Training |
| 18 | `AugmentManagerIsAugmentVaultedTrainingPatch` | ArenaSettingsGrouping.cs | `IsAugmentVaulted` só no populate do Training |
| 19–23 | `CloneBombActivatePassivePatch`, `CloneBombSpawnHitboxPatch`, `CloneBombMuteEveAudioPatch`, `CloneBombSwapVfxPatch`, `CloneBombDetonateVfxPatch` | CloneBombAudioFix.cs / VaultedAugmentPolish.cs | Clone Bomb `133` |
| 24–25 | `AnnaTornadoPullVfxPatch`, `AnnaTornadoSoftPullPatch` | VaultedAugmentPolish.cs | Tornado `393` |
| 26–27 | `SkinnySeismicSlashScalePatch`, `SkinnyScytheStormNoMeleePatch` | VaultedAugmentPolish.cs | Scythe Storm `118` |
| 28–32 | `BishopBigMouthAoePatch`, `…ActivatePatch`, `…ImpactTimePatch`, `…DescPatch`, `BishopSetBigSnarePatch` | VaultedAugmentPolish.cs | Big Mouth `23` / Set Big Snare |
| 33–34 | `BishopBlindOverlayPatch`, `BishopBlindResetPatch` | VaultedAugmentPolish.cs | Shiny Teeth `396` |
| 35 | `CloneBombCooldownPatch` | VaultedAugmentPolish.cs | Clone Bomb `133` |
| 36–37 | `ZookBigJumpBalancePatch`, `ZookBigJumpIndicatorPatch` | VaultedAugmentPolish.cs | Big Jump `403` (+25%) |
| 38–39 | `SashimiMacroBalancePatch`, `SashimiMacroIndicatorPatch` | VaultedAugmentPolish.cs | Macro Module `107` (+25%) |
| 40 | `TeeveeReducedLaserDiagPatch` | VaultedAugmentPolish.cs | More Lasers `136` (log) |
| 41–46 | `UltimateRecastEntityGetDescPatch`, `UltimateRecastConfigLevelDescPatch`, `UltimateRecastConfigCustomDescPatch`, `UltimateRecastConfigTotalAddedPatch`, `UltimateRecastConfigMaxLevelPatch`, `UltimateRecastConfigTierStatsPatch` | UltimateRecastFix.cs | `359` (salvaguarda) |
| 47–48 | `SofiaCombustionWaitForChargesPatch`, `SofiaCombustionConsumeChargePatch` | SofiaCombustionNerf.cs | nerf `123` |
| 49 | `BalanceConfigGetDescPatch` | AugmentBalancePatches.cs | `PassiveConfiguration.GetDescription()` — descrições tunadas (inclui `58`, `59` e `60` da Kat) |
| 50 | `KatBaseAttackSpeedPatch` | KatBalance.cs | `CatThrowAbility.PreAwake` — Attack Speed base da Kat 1,00 → 1,15 (teto nativo) |
| 51 | `KatPrimaryTooltipPatch` | KatBalance.cs | `CatThrowAbility.GetTooltipDescription`/`GetTooltipExpandedDescription` — descrição do M1 |
| 52 | `KatPolymorphCastPatch` | KatBalance.cs | `CatPolymorphAbility.CustomTargetSubroutine.OnTick` — marca o cast do Polymorph |
| 53 | `KatPolymorphCatSpawnPatch` | KatBalance.cs | `CatStompAbility.SpawnHealCat` — registra o gato gerado pelo Polymorph |
| 54 | `KatPolymorphCatTrackPatch` | KatBalance.cs | `NetworkServer.Spawn(GameObject, NetworkConnection)` — rastreia o hitbox do gato |
| 55 | `KatPolymorphHealPatch` | KatBalance.cs | `CatStompAbility.DoCatHeal` — `59`: +15% na cura do gato do Polymorph |
| 56 | `KatHitboxDespawnPatch` | KatBalance.cs | `HitboxBase.OnDespawn` — tira o gato rastreado quando o hitbox some |
| 57 | `KatTrainingUltProjectilePatch` | KatTrainingUlt.cs | `CharPassives.OnHitboxSpawned` — Gato de Resgate: projétil do E ×0,5 |
| 58 | `KatTrainingUltImpactPatch` | KatTrainingUlt.cs | `HitboxBase.OnHitSuccess` — Gato de Resgate: gera o gato no primeiro acerto |
| 59 | `KatTrainingUltTooltipPatch` | KatTrainingUlt.cs | `CatMissileAbility.GetTooltipDescription`/`GetTooltipExpandedDescription` — descrição da ult no Training |

---

## 16. Linhas de log para diagnóstico rápido

| Log | Significado |
|---|---|
| `Initializing (target = 5 augment choices).` | Mod começou. |
| `Rules active: goodOnly=True, blockIncompatible=True, onlyCharAugments=False, allowHiddenDev=False, defaultWeakBlocklist=0, hiddenDevCatalog=29.` | Config aplicada. |
| `SelfTest PASS: live=160 (generic=64, chars=15), hidden=29, allowedLivePerChar=[…].` | Tabelas estáticas batem com as regras. |
| `SelfTest FAIL (n): ...` | Regressão nas tabelas/regras — ver motivo. |
| `Patch OK: <Classe>` / `Patch FAILED: <Classe>: ...` | Patch aplicado ou alvo mudou. |
| `Ready (59/59 patch classes applied).` | Todos os patches aplicados. |
| `[FiveAugments.Kat] Balance 58: dano do gato agressivo = 22% do HP máximo.` | Tune do Hissing Cats (`58`) aplicado. |
| `[FiveAugments.Kat] Balance 60: multiplicador de dano = 80%.` | Tune do Twin Kittens (`60`) aplicado. |
| `[FiveAugments.Kat] Attack Speed base 1 -> 1.15 (teto 10).` | Attack Speed base da Kat ajustado. |
| `[FiveAugments.Kat] Polymorph Heal: cura do gato aumentada em 15%.` | Primeiro heal com o `59` ativo (só aparece ao curar com o gato do Polymorph). |
| `[FiveAugments.Kat] Gato de Resgate disponível só no Training.` / `... ativado no Training.` / `... removido no Training.` | Opção local de Training registrada, ligada ou desligada no dropdown da Kat. |
| `[FiveAugments.Kat] Gato de Resgate gerou um gato no primeiro acerto.` | Uma linha por disparo do E que acertou com a opção ativa. |
| `[FiveAugments.Kat] <escopo>: <TipoExcecao>: <mensagem>` | Erro capturado em um dos hooks da Kat (via `WarnOnce`, logado uma vez por escopo). |
| `augmentChoicesNum 3 -> 5 (<source>)` | 5 cartas forçadas pela primeira vez. |
| `Tailored pool char=9 type=Character: 21 -> 20 (removed other-character=1)` | Filtro de pool agiu. |
| `Secret pool char=9 (Sofia) type=Character: +4 [124,128,129,401] (pool=…)` | Segredos injetados no pool. |
| `Selection sanitized (...)` / `Selection OK (...)` | Sanitização trocou/validou slots. |
| `SecretAugments audit (...)` | Catálogo de segredos ativo. |
| `IconOverride loaded 34 PNG(s)` / `IconOverride applied 34 custom icon(s) (total=34/34)` | Ícones aplicados. |
| `Customize grid 'Generic Augments': ids=64, items=64, … tileScale=1 (native layout kept, no resize).` | Grade nativa intacta. |
| `Training dropdown grouped for …` | Dropdown do Training recebeu segredos. |
| `Pool guard (...): vaultAugmentsEnabled=…, blockedByUser=N [...], poolBlacklist=…` | Toggles do jogador sendo respeitados. |
| `[Il2CppInterop] Class::Init signatures have been exhausted, using a substitute!` | Warning conhecido, ignorar. |

---

## 17. Armadilhas e regras ao mexer no FiveAugments

1. **Nunca** patch `AugmentManager.Awake`; **nunca** patch stubs de vtable (ver 01-LOGICA-BAPBAP §1).
2. **Nunca** use `manager.genericAugmentIds`/`allAugmentIds` como catálogo (poluídos). Use as tabelas estáticas.
3. **Não** oferecer `304` nem `359`; **não** liberar `82, 33, 65, 148, 138, 50`.
4. `onlyCharacterAugments` padrão é **`false`** (genéricos ativos no pool).
5. `SingleStackCapIds` = `191, 23, 376, 384`; `RepeatableStatFillerIds` = `375, 377, 378, 379, 381, 382` (+`307, 324, 346`); fillers nativos `389/390/391` sempre por último.
6. Segredo é **sempre 1 stack**, **só o dono** rola, **nunca** aparece em Customize/build, **nunca** duplica na seleção.
7. Novo patch → adicionar à lista `patchTypes`; tune → método pequeno; descrição nova → `BalanceConfigGetDescPatch` (só tokens numéricos).
8. **Não** reintroduzir compressão/escala/toggle/label-fit da grade do Customize. O `AfterCustomizeGridBuilt` só loga.
9. **Não** criar arquivos em `Icons_Ref/`/`Icons_Abilities/` manualmente; são exports. Ícones aplicados são só `Icons\<id>.png`.
10. `MoreCustomSettings.dll` não deve existir em `Mods\`.
11. `FiveAugments.json` do jogador é do jogador: não sobrescrever configs existentes no instalador (o `INSTALAR.bat`/script decide; ver [05-ATUALIZAR-JOGO.md](05-ATUALIZAR-JOGO.md)).
12. Falhas em patches são isoladas por classe — mas sempre confira `Patch FAILED` no log.
