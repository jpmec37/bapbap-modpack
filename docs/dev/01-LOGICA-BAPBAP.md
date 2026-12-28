# 01 — Como o BAPBAP funciona por dentro (base para mods)

> Base técnica levantada no build **BAPBAP 0.1.2** (Steam, `gg.bapbap`), com `Assembly-CSharp.dll` gerada pelo Il2CppInterop em 17/12/2026 (17,5 MB). Tudo aqui foi conferido nos fontes do mod (`../../src/FiveAugments`, `../../src/BlackHpNumbers`) e no metadump dos tipos do jogo. Quando o jogo atualizar, comece por [05-ATUALIZAR-JOGO.md](05-ATUALIZAR-JOGO.md).

---

## 1. Stack de execução

| Peça | O que é | Onde fica |
|---|---|---|
| **MelonLoader 0.7.3** | Loader de mods para jogos Unity IL2CPP. Carrega os `.dll` de `BAPBAP\Mods\` antes da cena principal. | `BAPBAP\MelonLoader\` + `BAPBAP\version.dll` |
| **Il2CppInterop** | Gera assemblies C# (`Il2Cpp*.dll`) que espelham as classes do jogo. Na primeira execução o MelonLoader roda o Cpp2IL e cria `MelonLoader\Il2CppAssemblies\`. | `BAPBAP\MelonLoader\Il2CppAssemblies\` |
| **Harmony (0Harmony)** | Prefix/Postfix em métodos do jogo e dos mods. | `MelonLoader\net6\0Harmony.dll` |
| **.NET 6 portátil 6.0.25** | Runtime usado pelo MelonLoader **antes** do .NET do Windows. Vai embutido no zip do modpack (por isso o pack funciona sem .NET 6 instalado e sem internet). | `BAPBAP\MelonLoader\Dependencies\dotnet\` |
| **FiveAugments** | Mod principal (5 cartas, pool, segredos, layout, ícones, nerfs). | `BAPBAP\Mods\BAPBAPModpack.dll` |
| **BlackHpNumbers** | Números de vida em preto acima da barra de HP. | `BAPBAP\Mods\BAPBAPModpack.dll` |

Configs do usuário ficam em `BAPBAP\UserData\` (fora de `Mods\`):

```text
BAPBAP\
├─ Mods\                         BAPBAPModpack.dll
├─ UserData\
│  ├─ Loader.cfg                 hide_console = true, harmony_log_level = "Warn"
│  ├─ FiveAugments.json          config do FiveAugments
│  ├─ BlackHpNumbers.json        config do BlackHpNumbers
│  └─ FiveAugments\
│     ├─ Icons\<id>.png          34 ícones customizados (33 secretos + 123)
│     ├─ ICON_AUDIT.txt          relatório de auditoria de ícones (gerado)
│     ├─ Icons_Ref\              export de referência de ícones de augments (gerado)
│     └─ Icons_Abilities\        export de referência de ícones de habilidades (gerado)
└─ MelonLoader\
   ├─ Latest.log                 log da última execução (o principal para diagnóstico)
   ├─ Logs\                      histórico de logs
   └─ Il2CppAssemblies\          assemblies geradas a partir do jogo
```

> **Regra de ouro:** nunca editar/sobrescrever arquivos nativos do jogo (inclusive ícones nativos e as pastas de referência `Icons_Ref`/`Icons_Abilities`, que são somente leitura/export). Tudo que os mods alteram é feito em memória, via Harmony, sobre objetos carregados.

### Tipos IL2CPP no C#

- Namespaces do jogo têm prefixo `Il2CppBAPBAP.*` (ex.: `Il2CppBAPBAP.Local.AugmentManager`, `Il2CppBAPBAP.Entities.PassiveSO`, `Il2CppBAPBAP.UI.UIAugments`, `Il2CppBAPBAP.Player.PlayerManager`). TMP vira `Il2CppTMPro`.
- Arrays de struct viram `Il2CppStructArray<T>` (ex.: `Il2CppStructArray<int>`, `Il2CppStructArray<AugmentManager.AugmentSelection.AugmentData>`); arrays de referência viram `Il2CppReferenceArray<T>`; listas nativas viram `Il2CppSystem.Collections.Generic.List<T>`.
- Structs vindas do jogo (ex.: `AugmentData`) são copiadas por valor: para alterar uma seleção é preciso montar um array novo ou reatribuir a posição.
- Campos que no C# puro seriam `List<int>` às vezes aparecem como `Il2CppReferenceArray<int>` — confira sempre no metadump (seção 8) antes de assumir a assinatura.

### Armadilhas do Il2CppInterop/Harmony (aprendidas na dor)

1. **Não patchar `AugmentManager.Awake`.** Nesse build ele é um `ret` vazio; o detour via Harmony/Il2CppInterop gera enxurrada de `NullReferenceException`. (O `FiveAugments` não precisa dele: força `augmentChoicesNum` antes de cada rolagem.)
2. **Não patchar stubs de vtable.** O IL2CPP gera métodos "encaminhadores" sem corpo real para alguns virtuais: `PassiveConfiguration.GetDescription(int)`, `AugmentConfiguration.GetDescription`, `AugmentConfiguration.GetShortDescription` e outros. Patchar esses estoura ou entra em loop. **Só patchar métodos com corpo real** — por exemplo `PassiveConfiguration.GetDescription()` **sem argumentos** tem corpo real e é o usado pelo `BalanceConfigGetDescPatch`.
3. **`[Il2CppInterop] Class::Init signatures have been exhausted, using a substitute!`** é um *warning* conhecido do Il2CppInterop, inofensivo. Não é erro do mod.
4. **Métodos grandes demais quebram o JIT.** O `AugmentBalancePatches` foi quebrado em um método `TuneXX` por augment porque um `switch` monolítico disparava Access Violation (`0xc0000005` / `80131506`) no CoreCLR 6.0.36. Regra prática: método de patch/tune pequeno, sem genéricos pesados.
5. **Outros mods poluem os arrays do `AugmentManager`.** `BAPBAPHiddenDevArguments` (`com.bapbap.standalone.hidden.dev.arguments`) acrescenta IDs em `genericAugmentIds`/`allAugmentIds` em runtime; `BAPBAPPoolRandomizer` (`com.bapbap.standalone.pool.randomizer`) patcha `GetRandAugmentSelection` e `GetTailoredAugmentPool`. Por isso o FiveAugments **não lê** esses arrays como verdade — usa tabelas estáticas do catálogo limpo e se declara `[HarmonyAfter(...)]` esses dois mods para a sanitização final vencer.
6. **`MoreCustomSettings.dll` não deve existir em `Mods\`** — conflita com o conjunto. O instalador deve garantir que `Mods\` tenha só `BAPBAPModpack.dll`.
7. **Config do MelonLoader para desenvolvimento:** `Loader.cfg` com `hide_console = true` esconde o console; para depurar, mude temporariamente para `false` (ou leia `MelonLoader\Latest.log`). `harmony_log_level = "Warn"` evita o spam de Info do Harmony.

---

## 2. Catálogo de augments do build

Números do catálogo limpo (dump em runtime antes de qualquer injeção de outros mods; detalhes em [../AUGMENTS.md](../AUGMENTS.md)):

| Categoria | Qtd | Observação |
|---|---:|---|
| Total de `PassiveSO` no catálogo | 418 | inclui vaulted e hidden/dev |
| **Ativos no pool** (`InAll=true`) | **160** | 64 genéricos + 96 por personagem |
| Vaulted com `ShowUI=true` (fora do pool ativo) | 229 | só entram via `extraAllowedIds` ou pelos **secretos** |
| Hidden/dev (`ShowUI=false`) | 29 | `HiddenDevIds`; só com `allowHiddenDev=true` ou `extraAllowedIds` |
| **Secretos por personagem** (curados pelo mod) | **33** | 11 personagens; só o dono pode rolar |

- **Genéricos ativos (64 IDs):** `230, 315, 179, 299, 278, 351, 94, 381, 376, 324, 214, 208, 282, 267, 286, 346, 158, 161, 160, 166, 252, 378, 322, 377, 375, 295, 384, 209, 213, 379, 350, 307, 382, 361, 191, 175, 177, 215, 318, 290, 353, 347, 365, 217, 369, 237, 303, 157, 342, 263, 235, 236, 408, 203, 407, 417, 404, 415, 405, 77, 96, 356, 293, 79` (`AugmentRules.StaticGenericIds`).
- **Por personagem (96 IDs):** `AugmentRules.StaticCharIds` (charId 0–14 na ordem Kitsu, Anna, Chuck, Sashimi, Kiddo, Zook, Skinny, Froggy, Teevee, Sofia, Jiro, Bishop, Eve, Kat, Rocky). Os segredos/vaulted por personagem estão em [02-FIVEAUGMENTS.md](02-FIVEAUGMENTS.md#4-segredos-vaulted-por-personagem).
- **Estruturas de dados nativas** (`Il2CppBAPBAP.Entities.PassiveSO`):
  - `PassiveSO { int id; Passive.PassiveConfiguration config; Passive NewInstance(EntityManager) }`
  - `config` é um `Passive.PassiveConfiguration`; para augments é `Augment.AugmentConfiguration` (via `cfg.TryCast<Augment.AugmentConfiguration>()`), que expõe `MaxLevel`, `levelStats` (lista de níveis), `icon`, `smallIcon`, textos/descrições e, em alguns casos, `CustomDescription`.
  - `Resources.FindObjectsOfTypeAll<PassiveSO>()` devolve **todos** os SOs carregados (inclusive inativos) — é como os mods acham os configs para auditar ícones e aplicar tunes.

---

## 3. Fluxo de seleção de augment (partida)

O `AugmentManager` (`Il2CppBAPBAP.Local.AugmentManager`) é o cérebro. Campos relevantes:

| Campo | Papel |
|---|---|
| `augmentChoicesNum` | Quantas opções a seleção oferece. **Padrão 3** (setado no construtor). |
| `vaultAugmentsEnabled`, `vaultedAugmentIds` | Toggles do jogador ("Customize Augments") que escondem augments; `vaultedAugmentIds` contém os IDs desmarcados. |
| `blacklist` | Lista negra do próprio jogo (ex.: pools específicos). |
| `startingAugmentTrees`, `augmentTrees`, `wildCardAugmentTrees`, `wildCardRareAugmentTrees` | Árvores (`AugmentTree`) que pré-requisitam augments. |
| `charAugments` / `CharAugments` | Mapa personagem → `DependencyAugment[]`. |
| `dependencyAugments` | Dependências globais entre augments. |
| `augmentPool`, `selectionFallbackAugments` | Pool e fallbacks nativos. |
| `allAugmentIds`, `genericAugmentIds`, `charAugmentIds` | Listas montadas em runtime (**poluíveis por outros mods** — não confiar nelas para decidir o que é "live"). |

Métodos relevantes (assinaturas conferidas no metadump):

```text
Il2CppReferenceArray<...> GetRandAugmentSelectionData(AugmentSelectionChances ...)
... GetRandAugmentSelection(OptionPool[] ..., int ..., PlayerManager ..., int[] ...)
... GetAugmentSelection(int ..., OptionPool[] ..., PlayerManager ..., int[] ...)
void GetTailoredAugmentPool(ref List<int> pool, PoolType type, PlayerManager player)
... GetAugmentIdsForChar(int charId)
void SetAugmentVaulted(...) / bool IsAugmentVaulted(int augmentId)
bool AugmentReachedMaxLevel(PlayerManager player, int augmentId)
bool IsAugmentTreeRootAvailable(...) / bool IsDependencyAugmentAvailable(...)
GetAllAugmentIds() / GetGenericAugmentIds() / GetAllAugments()
```

### Passo a passo da seleção

```text
1. GetTailoredAugmentPool(pool, PoolType, player)
   └─ monta a lista de IDs elegíveis para AQUELE personagem/jogador
      (dono, árvores, dependências, augmentPool, blacklist, vaultedAugmentIds).
      PoolType tem valores como Character e All.

2. GetAugmentSelection(...) / GetRandAugmentSelection(...)   [HOST]
   └─ rola augmentChoicesNum opções e devolve AugmentData[]
      (struct com id, level/nextLevel, tier).

3. PlayerAugments (PlayerManager.playerAugments)
   └─ NewRandAugmentSelection / InitializeAugmentSelection distribuem a seleção
      e sincronizam por RPC do Mirror (rede). O host é quem gera.

4. UIAugments (UI)
   ├─ Awake(): lê augmentManager.augmentChoicesNum, instancia essa quantidade de
   │  UIAugmentElement a partir de augmentElementPrefab em augmentElementsContainer
   │  e liga cada card.OnSubmitAction -> UIAugments.ClSelectAugment(i).
   ├─ ClSetupAugmentSelection(selection): preenche elements[i] com selectionIds[i].
   └─ ClShowAugmentUI(): mostra o painel.

5. Clique na carta
   └─ UIAugmentElement.SelectedAugment / OnSubmitAction
      -> UIAugments.ClSelectAugment(index)
      -> PlayerAugments.CmdSelectAugment(index)   [comando Mirror; valida no host]
         host: confere index contra augmentChoicesNum e selectionIds.Length,
         ativa selectionIds[index] (ActivateAugment/ApplyAugment/TryInitializeAugment
         em CharPassives) e dispara a próxima seleção.
      -> reroll: PlayerAugments.CmdUseReroll(...).
```

**Consequência prática:** nada no caminho fixa "3" com exceção de `augmentChoicesNum` (e do tamanho do array `augmentElements` na UI). Para oferecer 5 opções basta: (a) garantir `augmentChoicesNum = 5` antes de cada rolagem no host; (b) garantir que `UIAugments.augmentElements` tenha 5 elementos; (c) esconder cartas sobrando se a seleção vier com menos de 5. É exatamente a estratégia do `FiveAugments` (e do mod da comunidade "Boss Rush QoL 5 choices").

**Multiplayer:** em lobby privado, quem gera a seleção é o **host**. Cliente sem o mod vê 3 cartas; cliente com o mod em lobby de host vanilla continua vendo 3 (o host vanilla só manda 3). Por isso todos precisam do mesmo pacote e o host precisa tê-lo.

### Estruturas auxiliares

- `AugmentManager.AugmentSelection.AugmentData` — struct `{ int id; byte/int level; int tier }` (o `FiveAugments` cria `new AugmentData(pick, nextLevel, tier)`; `tier < 0` é normalizado para `0`).
- `AugmentManager.DependencyAugment` — regra de dependência (exigir todos/qualquer/nenhum de uma lista de `PassiveSO`, ou árvore disponível).
- `AugmentManager.AugmentTree` — árvore com raiz e filhos.
- `AugmentManager.SelectionData.PoolType` — `Character`, `All` (e outros; os secretos só são injetados em `Character`/`All`).

---

## 4. Customize Augments (`UIArenaSettings`)

Tela "Customize Augments" dentro das configurações de arena/lobby (`UIArenaSettings`, `Il2CppBAPBAP.UI`). É onde o jogador liga/desliga augments por personagem; o que fica desligado vai para `AugmentManager.vaultedAugmentIds` (via `SetAugmentVaulted`) e é respeitado pelo `FiveAugments` (`IsBlockedByUserVault`).

### Hierarquia e medidas (medidas em runtime, canvas `ConstantPixelSize` ref 1920×1080, scale 1)

```text
Canvas_ArenaSettings                 (Canvas.enabled = False até abrir)
└─ Panel                             1152×864, anchors 0.2..0.8 / 0.1..0.9
   │  componentes: [RectTransform, CanvasRenderer, Image, UIPosLerpFade]
   └─ Viewport                       1080×634, RectMask2D (enabled=False até OpenWindow())
      │  [RectTransform, CanvasRenderer, Image, CustomScrollRect, RectMask2D]
      │  ScrollRect: Clamped, soft=16
      └─ Contents                    1052 de largura, altura = PreferredSize
         │  ContentSizeFitter (PreferredSize), VerticalLayoutGroup
         ├─ Section_Augments         pad=(10,0,46,10)
         │  ├─ "Generic Augments"    seção 1042×761 (clone de Section_ItemCustomization)
         │  │  └─ UICustomizationGrid
         │  │     └─ Grid (content)  GridLayoutGroup 120×80, spacing 5×5, Flexible,
         │  │        pad=(10,0,22,10)  → 8 colunas a 1042 px; 64 itens = 8 linhas
         │  │        707 de altura; tileScale = 1
         │  └─ <Personagem> (15 seções)   1–2 linhas cada, empilhadas com gap 12
         └─ ... (outras seções do UIArenaSettings)
```

- `Contents` fica com ~1052×7453 px no estado atual e a página rola pelo `ScrollRect` nativo (arrastando/rolando). `Viewport` tem ~1080×634.
- **Não comprimir a grade.** A versão anterior do FiveAugments forçava a grade "Generic Augments" para caber em 400 px de altura: as cartas viravam 64×43 (scale 0.533) e o texto ficava ilegível. A correção (2026-12-28) **removeu** compressão, escala, toggle "Hide/Show" e redimensionamento de fonte; o `AfterCustomizeGridBuilt` só **loga** o estado nativo (uma vez por grade).
- O jogo chama `AddAugmentCustomizationGrid` **duas vezes por grade** — qualquer efeito colateral no patch precisa ser idempotente (o `AfterCustomizeGridBuilt` só loga e tem contador próprio).

### API da UI

| Tipo | Membros relevantes |
|---|---|
| `UIArenaSettings` | campos `contentMask`, `contentScrollRect`, `contentObj`, `augmentManager`, `canvas`, `sectionGeneralText`, `customPresetsDropdown`; método `AddAugmentCustomizationGrid(string title, Il2CppStructArray<int> augmentIds, Transform parent, ...)` (cria a seção clonando `Section_ItemCustomization` e o `UICustomizationGrid`). |
| `UICustomizationGrid` (`Il2Cpp.UICustomizationGrid`) | `_label`, `_gridParent`, `_flipButton`, `_selectAllButton`, `_unselectAllButton`; `Transform Grid` (o container das cartas); `Build(string title, UnityAction onFlip, UnityAction onSelectAll, UnityAction onUnselectAll)`. |
| `UIAugmentElement` | card da seleção de augment; `InitializeAugment(...)`; `SelectedAugment(...)`. |
| `UIAugments` | `Awake`, `ClSetupAugmentSelection`, `ClShowAugmentUI`, `UpdateLayout`/layout das cartas; campos `augmentElements`, `augmentElementPrefab`, `augmentElementsContainer`, `augmentManager`. |

### Comportamentos que pegam de surpresa

- **`Resources.FindObjectsOfTypeAll<UIArenaSettings>()` devolve 2 instâncias** (menu e cena de jogo/treino). Não guardar referência estática sem validar `gameObject`/cena; o código do mod age sempre via os parâmetros do patch (`__instance`, `parent`, `title`).
- **`Canvas.enabled` e `RectMask2D.enabled` começam `False`** até `OpenWindow()`. Medir layout antes disso devolve valores transitórios (ex.: largura 432) — foi a causa do bug de "fileira de cartas deslocada" na beta.
- A grade de cada personagem tem o título = nome do personagem (ou tradução); para não depender do idioma, `ResolveCharIdForGrid` casa os IDs da grade com `StaticCharIds` (exige ≥ 2 acertos e maioria) e só depois cai no nome.
- O estado ligado/desligado da grade é do jogo; o mod apenas injeta IDs extras (segredos) na lista exibida e traduz o toggle em `IsAugmentVaulted` durante o populate do dropdown do Training.

---

## 5. Training (`UITraining` / `GameModeTraining`)

Modo treino tem uma tela própria para adicionar augments (`UITraining`, `Il2CppBAPBAP.UI`) — é o melhor lugar para testar augments novos ou secretos sem depender de sorte na partida.

| Membro | Uso |
|---|---|
| `genericAugmentsDropdown`, `charAugmentsDropdown` | Dropdowns de augments genéricos e do personagem. |
| `augmentGenericAddButton` / `augmentGenericRemoveButton` | Adicionar/remover genérico. |
| `augmentCharAddButton` / `augmentCharRemoveButton` | Adicionar/remover do personagem. |
| `trainingGamemode` | Referência ao modo treino. |
| `PopulateAugmentsDropdown()` | Popula os dropdowns. |
| `OnAddCharAugment()` / `OnRemoveCharAugment()` | Ações dos botões. |

O `FiveAugments` patcha esses quatro métodos (via `ArenaSettingsGrouping`) para que os segredos do personagem apareçam nos dropdowns e possam ser adicionados/removidos como qualquer outro augment; `AugmentManager.IsAugmentVaulted` é interceptado **apenas durante o populate do dropdown do Training** para que um secreto não apareça como "vaulted" ali. Fora disso o comportamento nativo permanece.

---

## 6. Barra de HP (`UIHpBar`) — alvo do BlackHpNumbers

`Il2CppBAPBAP.UI.UIHpBar` é a barra de vida flutuante sobre cada personagem:

| Membro | Papel |
|---|---|
| `nameText` | `TextMeshProUGUI` do nome do jogador. |
| `hpBar` | Barra de HP (Image). |
| `healthContainerRoot` | Container do conjunto barra/nome. |
| `barVisibilityRoot` | Raiz de visibilidade da barra. |
| `rootObj` | Objeto raiz da barra. |
| `uiHpBarCasting` | Indicador de conjuração/cast. |
| `Initialise(...)` / `InitialiseHp(...)` | Criação e inicialização dos valores. |
| `UpdateHpShield(...)` | Atualiza HP e escudo. |
| `ToggleHidden(...)` | Esconde/mostra a barra. |
| `UpdateName(...)` | Atualiza o nome. |
| `Dispose()` | Destrói a barra. |

O `BlackHpNumbers` cria um `TextMeshProUGUI` próprio (texto + cópias de contorno) por barra, posicionado entre a barra e o nome (ou acima do nome, conforme `layout`) e atualiza em `InitialiseHp`/`UpdateHpShield`/`UpdateName`. Detalhes em [03-BLACKHPNUMBERS.md](03-BLACKHPNUMBERS.md).

`EntityManager` (`Il2CppBAPBAP.Entities`) expõe `playerManager`, `charPassives`, `charAbilities`, `charStatusEffects`, `charHpBar` e afins; `PlayerManager` tem `charId`, `teamId`, `playerId`, `playerAugments`, `LocalInstance`; `CharPassives` tem `IsPassiveActive`, `GetPassiveStacks`, `ActivatePassive`, `TryInitializeAugment`. Esses são os pontos de leitura usados por patches de comportamento (ex.: nerf da Sofia lê cargas/cooldown).

---

## 7. Rede (Mirror) e comandos

- O jogo usa **Mirror** para sincronizar `PlayerAugments`: `CmdSelectAugment(index)` e `CmdUseReroll(...)` são comandos de cliente→servidor (host); `NewRandAugmentSelection`/`InitializeAugmentSelection` distribuem a seleção.
- `UIAugments.ClSetupAugmentSelection` é o "Cl" (client) que recebe a seleção e preenche as cartas; `ClShowAugmentUI` exibe.
- Regra do modpack: o **host** precisa estar com o FiveAugments para gerar 5 opções; a sanitização roda no host (onde `GetAugmentSelection`/`GetRandAugmentSelection`/`GetTailoredAugmentPool` rodam). O "multiplayer guard" (`pad` até `ChoiceCount` quando chegam menos de 5) cobre o caso de outro caminho/host mandar 3 ou 4.

---

## 8. Ferramentas de inspeção

### 8.1 metadump (listar campos/métodos de um tipo do jogo)

Build já compilado em `C:\Users\jpmec\AppData\Local\Temp\opencode\metadump\bin\Release\net6.0\metadump.dll` (usa o runtime portátil em `...\Temp\opencode\dotnet`):

```powershell
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$env:DOTNET_ROOT = "C:\Users\jpmec\AppData\Local\Temp\opencode\dotnet"
$asm = "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP\MelonLoader\Il2CppAssemblies\Assembly-CSharp.dll"
$md  = "C:\Users\jpmec\AppData\Local\Temp\opencode\metadump\bin\Release\net6.0\metadump.dll"
& "$env:DOTNET_ROOT\dotnet.exe" $md $asm AugmentManager
& "$env:DOTNET_ROOT\dotnet.exe" $md $asm UIArenaSettings
& "$env:DOTNET_ROOT\dotnet.exe" $md $asm UICustomizationGrid
```

A saída lista `field NativeFieldInfoPtr_*` (ignore), `prop ...` e `method ...`. Use para conferir nomes/assinaturas **antes** de escrever um patch.

### 8.2 Dump do catálogo em runtime (`FIVEAUGMENTS_DUMP`)

Definindo a variável de ambiente `FIVEAUGMENTS_DUMP=<caminho do arquivo>` antes de abrir o jogo (ou via `Set-Item Env:FIVEAUGMENTS_DUMP ...` no mesmo processo), o `CatalogDump` grava, na primeira `UIAugments.Awake`, o catálogo vivo: personagens, pools, árvores, dependências e descrições. É a fonte para regenerar `docs/AUGMENTS.md` e as tabelas estáticas. **Só roda quando a variável existe** (em uso normal não faz nada).

### 8.3 Auditoria de layout (`FIVEAUGMENTS_LAYOUT_AUDIT=1`)

Liga os diagnósticos extras do `LayoutFix` (RectMask2D, Mask, ScrollRect, LayoutElement, etc.). Em uso normal fica desligado.

### 8.4 Auditoria de ícones

`IconAuditModule.TryAuditOnce()` roda uma vez (chamado no `FilterTailoredPool`) e escreve `UserData\FiveAugments\ICON_AUDIT.txt` sinalizando ícone ausente, resolução < 128×128 e sprites duplicados entre augments distintos. Também exporta referências para `Icons_Ref\` (ícones reais de augments) e `Icons_Abilities\` (ícones de habilidades) — **pastas geradas, não editar**.

### 8.5 Logs

- `BAPBAP\MelonLoader\Latest.log` — log da última sessão.
- `BAPBAP\MelonLoader\Logs\` — histórico (máx. 10).
- Linhas-chave do FiveAugments no boot: `Initializing (target = 5 augment choices).`, `Rules active: ...`, `SelfTest PASS: ...`, `Patch OK: <Classe>` (59×), `Ready (59/59 patch classes applied).`, `IconOverride loaded 34 PNG(s)`, `IconOverride applied 34 custom icon(s) (total=34/34)`, `Customize grid 'Generic Augments': ... (native layout kept, no resize).`, `[FiveAugments.Kat] ...` (tunes da Kat e Gato de Resgate).
- Linhas-chave do BlackHpNumbers: `[BlackHpNumbers]` (config carregada, etc.).

---

## 9. Resumo das APIs usadas pelos mods

| Tipo do jogo | Quem usa | Para quê |
|---|---|---|
| `AugmentManager` | FiveAugments | 5 cartas, pool, sanitização, vaulted, árvores/deps. |
| `UIAugments`, `UIAugmentElement` | FiveAugments | 5 cards, layout, inicialização de carta. |
| `UIArenaSettings`, `UICustomizationGrid` | FiveAugments | Agrupar segredos nas grades do Customize. |
| `UITraining` | FiveAugments | Testar segredos no treino. |
| `PassiveSO`, `Passive.PassiveConfiguration`, `Augment.AugmentConfiguration` | FiveAugments | Tunes de balance, stack de 377/378, ícones, descrições. |
| `AugmentManager.SelectionData.PoolType` | FiveAugments | Injetar segredos só em pools normais. |
| `PlayerManager`, `PlayerAugments`, `CharPassives`, `EntityManager` | FiveAugments | Ler dono/cartas/cargas; ctx de regras. |
| `UIHpBar` | BlackHpNumbers | Desenhar número de HP acima da barra. |
| `Il2CppTMPro.TextMeshProUGUI` | BlackHpNumbers | Texto e contorno. |
| `UnityEngine.Resources`, `UnityEngine.UI.*`, `Il2Cpp.UICustomizationGrid` | ambos | Encontrar SOs, medir/criar UI. |
