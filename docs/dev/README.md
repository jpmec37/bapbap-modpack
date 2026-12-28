# Guia de desenvolvimento e handoff — BAPBAP Modpack (FiveAugments + BlackHpNumbers)

> Documentação técnica completa do modpack: como o **BAPBAP** funciona por dentro, como o **FiveAugments** e o **BlackHpNumbers** são construídos, **receitas** para criar/ajustar augments, **roteiro de atualização** quando o jogo muda, **diagnóstico** e **checklist de release**. Escrita para servir de handoff a um desenvolvedor ou a um assistente (ex.: ChatGPT) que vá continuar o projeto.
>
> Estado em **2026-12-28**: BAPBAP **0.1.2**, `BAPBAPModpack` **`1.0.0-beta`** (FiveAugments + BlackHpNumbers numa DLL só, 59/59 patches), zip candidato `v1.0-beta-kat` (34 ícones, 77,4 MB; SHA-256 na [tabela de evidências](07-CHECKLIST-RELEASE.md#evidências-da-beta-kat)). **Ainda não é 1.0** — ver [07-CHECKLIST-RELEASE.md](07-CHECKLIST-RELEASE.md#1-estado-atual-2026-12-28).

---

## Como ler

| Documento | Conteúdo | Leia se… |
|---|---|---|
| [01-LOGICA-BAPBAP.md](01-LOGICA-BAPBAP.md) | Stack (MelonLoader/Il2CppInterop/Harmony/.NET 6 portátil), tipologias IL2CPP e armadilhas, catálogo (418/160/64/96/229/29/33), fluxo de seleção de augment, Customize/CustomizeGrid, Training, `UIHpBar`, Mirror, metadump e logs. | Vai mexer em qualquer patch ou precisa entender o jogo. |
| [02-FIVEAUGMENTS.md](02-FIVEAUGMENTS.md) | Arquitetura do FiveAugments: arquivos, ciclo de vida, 5 cartas, `LayoutFix`, **regras de pool** (`CheckAllowedId`, `FilterTailoredPool`, `SanitizeSelection`, stacks, ordem), segredos, Customize/Training, balance, nerf Sofia, `StatStackPatch`, `359`, polimentos vaulted, ícones, `CatalogDump`, config, **tabela das 59 classes de patch** (inclui os ajustes da Kat e o Gato de Resgate) e logs. | Vai alterar o FiveAugments. |
| [03-BLACKHPNUMBERS.md](03-BLACKHPNUMBERS.md) | Arquitetura do mod de HP: 6 patches em `UIHpBar`, layout, formatos, config JSON. | Vai alterar os números de HP. |
| [04-CRIAR-AUGMENTS.md](04-CRIAR-AUGMENTS.md) | Ambiente de build (PS 5.1), regras invioláveis, **receitas A–G** (liberar vaulted como secreto, `extraAllowedIds`, rebalancear, stack, ícone, descrição, novo augment de verdade), testes e erros comuns. | Vai criar/liberar/ajustar augments. |
| [05-ATUALIZAR-JOGO.md](05-ATUALIZAR-JOGO.md) | Passo a passo quando o BAPBAP atualiza: regenerar assemblies, recompilar, corrigir `Patch FAILED`, regenerar catálogo/tabelas, revalidar, empacotar, versionar, rollback. | O jogo atualizou ou vai sair uma versão nova. |
| [06-DIAGNOSTICO.md](06-DIAGNOSTICO.md) | Onde ficam os logs, boot saudável, tabela sintoma → causa → ação, verificação de integridade do zip, variáveis de ambiente, como coletar diagnóstico. | Algo não funciona. |
| [07-CHECKLIST-RELEASE.md](07-CHECKLIST-RELEASE.md) | Checklist de código, interface, testes em jogo, pacote, documentação, versão/publicação e pós-release; pendências da 1.0. | Vai fechar uma versão (beta → 1.0). |

Documentos existentes (fora de `docs/dev/`):

- [../../README.md](../../README.md) — visão do jogador: instalar, o que vem no pacote, configs, limitações.
- [../AUGMENTS.md](../AUGMENTS.md) — catálogo de augments do build (IDs, status, descrições). Notas de status corrigidas em 2026-12-28 (`359` é sempre bloqueado; `82/33/65/148/138/50` são bloqueados; os 33 secretos por personagem entram só para o dono).
- [../../src/FiveAugments/README.md](../../src/FiveAugments/README.md) — resumo por arquivo do FiveAugments.
- [../../src/FiveAugments/BALANCE.md](../../src/FiveAugments/BALANCE.md) — ideias de balanceamento da comunidade (nota sobre `359` corrigida em 2026-12-28; vale o código).
- [../../src/BlackHpNumbers/README.md](../../src/BlackHpNumbers/README.md) — resumo do mod de HP.
- [../PUBLICAR.md](../PUBLICAR.md) — como publicar no GitHub (pela web; **não** há `gh` CLI).
- [../icones/prompts_individuais/LEIA-ME.md](../icones/prompts_individuais/LEIA-ME.md) — 33 prompts individuais de ícones (status atualizado em 2026-12-28: os 34 PNGs já estão no pacote).
- [../../CHANGELOG.md](../../CHANGELOG.md) — histórico (`[Não lançado]`, `[1.0.0-beta]`).

---

## Handoff rápido para o ChatGPT (TL;DR)

### O projeto em 10 linhas

1. Modpack para **BAPBAP** (Unity IL2CPP, Steam) carregado por **MelonLoader 0.7.3** + **Harmony**, com runtime **.NET 6.0.25 portátil** embutido (`.NET 6` do sistema não é necessário).
2. **FiveAugments** (`src\FiveAugments`, Harmony ID `gg.bapbap.fiveaugments`): 5 cartas na seleção, filtro/sanitização do pool, **33 augments secretos/vaulted por personagem** (só o dono rola), ícones PNG customizados (`UserData\FiveAugments\Icons\<id>.png`), correção de layout das 5 cartas, agrupamento dos segredos no Customize/Training, nerf da Sofia `123`, stacks especiais, tunes de balance + descrições, polimentos de vaulted.
3. **BlackHpNumbers** (`src\BlackHpNumbers`, Harmony ID `gg.bapbap.blackhpnumbers`): números de vida em preto com contorno acima da barra de HP.
4. **Pacote:** `src\BAPBAPModpack` gera a DLL única e contém a entrada do MelonLoader. `installer\` (`INSTALAR.bat`, `DESINSTALAR.bat`, `LEIA-ME.txt`, `files\Mods\BAPBAPModpack.dll`, `files\UserData\*` com configs + 34 ícones) + `tools\empacotar.ps1` (compila, copia MelonLoader/`version.dll` da instalação local e o .NET 6 portátil, gera `release\BAPBAP-Modpack-v<Versão>.zip`).
5. **Configs:** `UserData\FiveAugments.json`, `UserData\BlackHpNumbers.json`, `UserData\Loader.cfg` (`hide_console = true`, `harmony_log_level = "Warn"`).
6. **Catálogo do build (0.1.2):** 418 augments; 160 ativos (64 genéricos + 96 por personagem); 229 vaulted; 29 hidden/dev; 33 secretos curados em 11 personagens.
7. **Regras invioláveis:** nunca oferecer `304` e `359`; bloquear `82, 33, 65, 148, 138, 50`; `onlyCharacterAugments = false`; 1 stack `191, 23, 376, 384`; empilham `375, 377, 378, 379, 381, 382` (+`307, 324, 346`); fillers `389/390/391` por último; segredo = 1 stack, só o dono, nunca em Customize/build; Sofia `123` 2 casts/3 s/mín. 1 s.
8. **Não fazer:** patch `AugmentManager.Awake` (é `ret` vazio) nem stubs de vtable; ler `manager.genericAugmentIds`/`allAugmentIds` como catálogo (poluídos por outros mods); reintroduzir compressão da grade "Generic Augments"; `MoreCustomSettings.dll` em `Mods\`; editar `Icons_Ref/`/`Icons_Abilities/` ou assets nativos.
9. **Outros mods:** `[HarmonyAfter]` em `com.bapbap.standalone.pool.randomizer` e `com.bapbap.standalone.hidden.dev.arguments` (a sanitização do FiveAugments vence).
10. **Status:** a beta atual passou no boot local (`1 Mod loaded`, `59/59` e `6/6` patches, `SelfTest PASS`, ícones `34/34` e grade nativa `tileScale=1`) e o log confirmou os tunes da Kat (`58` 22%, `60` 80%, Attack Speed base 1,15) e o Gato de Resgate gerando um gato no primeiro acerto. Falta o teste em jogo do Polymorph Heal (`59`, log `[FiveAugments.Kat] Polymorph Heal: ...`) e a medição dos buffs. Para a 1.0 ainda faltam os testes em Training e partida privada, o teste do amigo com o zip e o `Latest.log`, as decisões de licença e identidade Git e a publicação.

### Fluxo de trabalho (comandos)

```powershell
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$root = "C:\Users\jpmec\OneDrive\" + [char]0xC1 + "rea de Trabalho\Nova pasta"
$repo = "$root\github\bapbap-modpack"
$game = "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"
$env:DOTNET_ROOT = "C:\Users\jpmec\AppData\Local\Temp\opencode\dotnet"

# compilar e atualizar uma instalação já migrada para a DLL unificada
& "$env:DOTNET_ROOT\dotnet.exe" build "$repo\src\BAPBAPModpack\BAPBAPModpack.csproj" -c Release --nologo -v q
Copy-Item -LiteralPath "$repo\src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll" -Destination "$game\Mods\BAPBAPModpack.dll" -Force

# log
Get-Content -LiteralPath "$game\MelonLoader\Latest.log" -Encoding UTF8 |
  Select-String -Pattern 'FiveAugments|BlackHpNumbers|SelfTest|Patch (OK|FAILED)|IconOverride|Customize grid' | Select-Object -Last 80

# empacotar release
powershell -ExecutionPolicy Bypass -File "$repo\tools\empacotar.ps1" -Version 1.0-beta-kat
```

Detalhes de ambiente (PS 5.1, `get-filehash`, zip com `\`, GDI+ não abre `.webp`) em [04-CRIAR-AUGMENTS.md](04-CRIAR-AUGMENTS.md#0-ambiente-de-trabalho-windows--powershell-51).

### Onde mexer (mapa de 1 linha)

| Tarefa | Arquivo |
|---|---|
| 5 cartas / patches de UI da seleção | `src\FiveAugments\FiveAugmentsMod.cs` (+ lista `patchTypes`), `LayoutFix.cs` |
| Regras de pool, tabelas estáticas, stacks, ordem, SelfTest | `src\FiveAugments\AugmentRules.cs` |
| Liberar vaulted como secreto / desligar personagem | `src\FiveAugments\SecretAugmentsModule.cs`, `UserData\FiveAugments.json` → `secretAugments` |
| Segredos no Customize/Training | `src\FiveAugments\ArenaSettingsGrouping.cs` |
| Rebalancear números + descrição | `src\FiveAugments\AugmentBalancePatches.cs` (`BalanceTargetIds`, `TuneXX`, `case` de descrição) |
| Nerf Sofia `123` | `src\FiveAugments\SofiaCombustionNerf.cs` (+ config) |
| Stack `377/378` | `src\FiveAugments\StatStackPatch.cs` |
| Polimento de vaulted (VFX/áudio/limites) | `src\FiveAugments\VaultedAugmentPolish.cs`, `CloneBombAudioFix.cs` |
| Ajustes da Kat (`58`, `59`, `60`, Attack Speed base) e descrições | `src\FiveAugments\KatBalance.cs` (+ `case` de descrição em `FiveAugmentsMod.cs`) |
| Gato de Resgate (protótipo só no Training) | `src\FiveAugments\KatTrainingUlt.cs` (+ chamadas em `ArenaSettingsGrouping.cs` e `FiveAugmentsMod.cs`) |
| Ícones | `UserData\FiveAugments\Icons\<id>.png` (jogo e `installer\files\UserData\FiveAugments\Icons\`) |
| Números de HP | `src\BlackHpNumbers\BlackHpNumbersMod.cs`, `BlackHpConfig.cs` |
| Empacotar | `tools\empacotar.ps1`; versões em `MelonInfo`, `installer\LEIA-ME.txt`, `installer\INSTALAR.bat`, `CHANGELOG.md`, `README.md` |

### O que ainda está pendente (não fazer sem o usuário decidir)

- **Teste do amigo** com o zip atual + `Latest.log` dele.
- **Licença** do repositório (sem `LICENSE` = todos os direitos reservados) e **identidade git** (`user.name`/`user.email`).
- **Commit/push/Release** (0 commits até 2026-12-28; `git add -A` já foi feito; `release\` é gitignored; sem `gh` CLI — usar a web conforme [../PUBLICAR.md](../PUBLICAR.md)).
- **Subir para 1.0.0:** mudar `MelonInfo` (`"1.0.0-beta"` → `"1.0.0"`), `LEIA-ME.txt`, `INSTALAR.bat`, `CHANGELOG.md`, `README.md`, e gerar `BAPBAP-Modpack-v1.0.zip` (`-Version 1.0`).
- Manter em dia as notas de status (já atualizadas em 2026-12-28): `docs/AUGMENTS.md` (`359`, `82/33/65/148/138/50`, 33 secretos), `src/FiveAugments/BALANCE.md` (nota do `359`) e `docs/icones/prompts_individuais/LEIA-ME.md` (os 34 PNGs aplicados).

---

## Fatos do build atual (para não redescobrir)

- **API do jogo (metadump):** `AugmentManager` (`augmentChoicesNum` padrão 3; `GetTailoredAugmentPool`, `GetAugmentSelection`, `GetRandAugmentSelection`, `GetRandAugmentSelectionData`, `GetAugmentIdsForChar`, `SetAugmentVaulted`/`IsAugmentVaulted`, `AugmentReachedMaxLevel`, `IsAugmentTreeRootAvailable`, `IsDependencyAugmentAvailable`, `GetAllAugmentIds`/`GetGenericAugmentIds`/`GetAllAugments`); `PassiveSO { id, config, NewInstance(EntityManager) }`; `Passive.PassiveConfiguration.GetDescription()` (sem args = corpo real; sobrecarga `(int)` é stub); `PlayerAugments` (`augments`, `CmdSelectAugment`, `CmdUseReroll`, `NewRandAugmentSelection`, `InitializeAugmentSelection`, `ActivateAugment`, `ApplyAugment`); `PlayerManager` (`charId`, `teamId`, `playerId`, `playerAugments`, `LocalInstance`); `UIArenaSettings` (`contentMask`, `contentScrollRect`, `contentObj`, `augmentManager`, `canvas`, `sectionGeneralText`, `customPresetsDropdown`, `AddAugmentCustomizationGrid`); `UICustomizationGrid` (`_label`, `_gridParent`, `_flipButton`, `_selectAllButton`, `_unselectAllButton`, `Grid`, `Build`); `UITraining` (`genericAugmentsDropdown`, `charAugmentsDropdown`, `augmentGenericAddButton`/`RemoveButton`, `augmentCharAddButton`/`RemoveButton`, `trainingGamemode`, `PopulateAugmentsDropdown`, `OnAddCharAugment`, `OnRemoveCharAugment`); `UIHpBar` (`nameText`, `hpBar`, `healthContainerRoot`, `barVisibilityRoot`, `rootObj`, `uiHpBarCasting`, `Initialise`, `InitialiseHp`, `UpdateHpShield`, `ToggleHidden`, `UpdateName`, `Dispose`); `CharPassives` (`IsPassiveActive`, `GetPassiveStacks`, `ActivatePassive`, `TryInitializeAugment`); `EntityManager` (`playerManager`, `charPassives`, `charAbilities`, `charStatusEffects`, `charHpBar`).
- **Layout nativo verificado:** canvas `ConstantPixelSize` 1920×1080 scale 1; `Panel` 1152×864; `Viewport` 1080×634; `Contents` 1052 de largura (CSF PreferredSize) × ~7453; grade "Generic Augments" 1042×761 (grid 1042×707; `GLG[cell=120x80 sp=5x5 c=Flexible#2 pad=(10,0,22,10)]`; `tileScale=1`; 8 colunas × 8 linhas); 15 seções de personagem 1–2 linhas empilhadas com gap 12; `ScrollRect` Clamped movendo.
- **Pegadinhas de UI:** `Canvas_ArenaSettings` e os `RectMask2D` de Viewport/ScrollRect ficam `enabled=False` até `OpenWindow()`; `Resources.FindObjectsOfTypeAll<UIArenaSettings>()` devolve 2 instâncias; o jogo chama `AddAugmentCustomizationGrid` 2× por grade; medir layout antes de abrir dá valores transitórios (ex.: 432 px) — foi a causa do bug de fileira deslocada.
- **Ferramentas:** metadump em `C:\Users\jpmec\AppData\Local\Temp\opencode\metadump\bin\Release\net6.0\metadump.dll`; .NET portátil em `C:\Users\jpmec\AppData\Local\Temp\opencode\dotnet\dotnet.exe`; `FIVEAUGMENTS_DUMP=<arquivo>` (catálogo), `FIVEAUGMENTS_LAYOUT_AUDIT=1` (layout).
- **Versões:** MelonLoader 0.7.3 (`.bapbap-melonloader.json` marcado `0.7.2-ci.2388` de propósito), .NET 6.0.25 portátil, BAPBAP 0.1.2.

---

## Convenções deste repositório

- Idioma: documentação e comentários-chave em **PT-BR**; nomes de augments/IDs como no jogo (inglês).
- `docs/dev/` é a fonte de verdade técnica; `README.md` raiz é a vitrine do jogador; `CHANGELOG.md` registra o que mudou (seção `[Não lançado]` acumula até o release).
- Nunca commitar/definir licença/identidade git pelo usuário; `release\` não vai para o git.
- Sempre que mudar um comportamento, atualize o doc correspondente em `docs/dev/` e registre no `CHANGELOG.md`.
