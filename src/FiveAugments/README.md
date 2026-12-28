# FiveAugments (BAPBAP)

Mod para MelonLoader que faz a tela de augment oferecer **5 opções em vez de 3**, libera os **augments secretos (vaulted) por personagem**, filtra a seleção para só oferecer augments ativos/compatíveis, corrige o layout da fileira e aplica ajustes de balanceamento (nerf da Combustão da Sofia, stacks etc.).

> Módulo de augments de `BAPBAPModpack.dll`.

## Arquivos

| Arquivo | Função |
|---|---|
| `FiveAugmentsMod.cs` | Módulo de augments (chamado por `BAPBAPModpackMod.cs`): registra as 59 classes de patch, carrega config e aplica `EnsureFive`/`EnsureCardSlots`/`SyncCardVisibility`. Contém os patches Harmony das 5 cartas / UI de seleção. |
| `AugmentRules.cs` | Catálogo estático do build (64 genéricos + 96 por personagem), regras de pool, sanitização da seleção, injeção e `CheckAllowedId` dos segredos, listas de stack e autoteste. |
| `AugmentConfig.cs` | Leitura/criação do `UserData\FiveAugments.json`. |
| `SecretAugmentsModule.cs` | Catálogo de augments secretos/vaulted **por personagem** (15 personagens; 33 IDs no total). |
| `ArenaSettingsGrouping.cs` | Agrupa os vaulted liberados direto na grade de cada personagem no `UIArenaSettings` e em `AugmentManager.GetAugmentIdsForChar`. |
| `LayoutFix.cs` | Espaçamento das 5 cartas + centralização (só aplicada quando o container estabiliza, largura ≥ 1000 px). Diagnóstico opcional com `FIVEAUGMENTS_LAYOUT_AUDIT=1`. |
| `SofiaCombustionNerf.cs` | Nerf configurável da Combustão da Sofia (`123`). |
| `StatStackPatch.cs` | Torna Crit Chance (`377`) e Crit Dmg (`378`) empilháveis como os outros estatísticos nativos (aumenta o `MaxLevel` para 2). |
| `AugmentBalancePatches.cs` | Ajustes de balanceamento em `PassiveSO` vivos + reescrita dos números nas descrições das cartas. |
| `CloneBombAudioFix.cs` | Corrige áudio/VFX da Clone Bomb (`133`, Teevee), que reutilizava o prefab da Eve. |
| `VaultedAugmentPolish.cs` | Polimento pontual: `393` (VFX do tornado da Anna), `118` (escala da Scythe Storm), `23` (escala do VFX do Big Mouth), `136` (log de tempo de conjuração). |
| `UltimateRecastFix.cs` | Corrige a descrição quebrada do `359` Ultimate Recast (o ID continua bloqueado pelo pool; ver abaixo). |
| `IconOverrideModule.cs` | Troca o ícone das cartas pelos PNGs em `UserData\FiveAugments\Icons\<id>.png`. |
| `IconAuditModule.cs` | Auditoria única dos ícones carregados; grava `UserData\FiveAugments\ICON_AUDIT.txt`. |
| `CatalogDump.cs` | Dump opcional do catálogo em runtime, só com a variável de ambiente `FIVEAUGMENTS_DUMP=<arquivo>`. |
| `KatBalance.cs` | Ajustes da Kat: Attack Speed base 1,00 → 1,15, Hissing Cats (`58`) 22%, Twin Kittens (`60`) 80%, Polymorph Heal (`59`) +15% na cura do gato e descrições. |
| `KatTrainingUlt.cs` | Protótipo Gato de Resgate no Training: opção local no dropdown da Kat, projétil do E ×0,5 e gato no primeiro acerto. |
| `BALANCE.md` | Notas de balanceamento (parcialmente histórico — a lista atual de regras está neste README e em `AugmentRules.cs`). |
| [`BAPBAPModpack.csproj`](../BAPBAPModpack/BAPBAPModpack.csproj) | Projeto net6.0; referências em `$(BapbapDir)\MelonLoader\net6` e `Il2CppAssemblies` (padrão `C:\Program Files (x86)\Steam\steamapps\common\BAPBAP`). |

Saída do build: `src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll`.

## Como funciona

### 5 opções e correção visual

- Prefixos em `AugmentManager.GetRandAugmentSelectionData`, `GetRandAugmentSelection` e `GetAugmentSelection` forçam `augmentChoicesNum = 5` antes de rolar as opções (o host gera 5).
- Postfix em `UIAugments.Awake`: garante `augmentChoicesNum = 5` e expande `augmentElements` de 3 para 5 (instancia o `augmentElementPrefab`, liga o clique em `ClSelectAugment(i)`).
- Prefix/Postfix em `UIAugments.ClSetupAugmentSelection`: garante cartas suficientes para `selectionIds.Length`, sincroniza a visibilidade (esconde cartas sobrando em seleções menores) e registra no log a primeira seleção gerada.
- **Correção do bug "aparece só 2 cartas e depois sobe o resto"**: um `[HarmonyFinalizer]` em `UIAugmentElement.InitializeAugment` captura exceções (por exemplo, um augment com preview/config quebrado), registra `InitializeAugment failed for id=...` (até 3 vezes por id) e deixa o loop de inicialização continuar, ativando todas as cartas.
- Prefix em `UIAugmentElement.SelectedAugment`: fallback caso alguma carta fique sem `OnSubmitAction`.
- `AugmentManager.Awake` é um método vazio (`ret`) neste build e **não** é patchado.

### Layout (`LayoutFix.cs`)

- Calcula o espaçamento horizontal para caber `N` cartas (5) e centraliza a fileira dentro do container.
- **Bug do "pro lado"**: durante a abertura do painel o container fica transitório em ~432 px por alguns instantes; o mod aplicava o deslocamento de centralização nesse estado e depois desfazia, fazendo a fileira "pular" para o lado. Agora a centralização só roda quando `containerWidth >= 1000f` (container estabilizado).
- Diagnóstico: com a variável de ambiente `FIVEAUGMENTS_LAYOUT_AUDIT=1`, o mod registra no log as medições de layout (útil para investigar outros casos).

### Filtro de pool e sanitização (lado do host)

- Postfix em `AugmentManager.GetTailoredAugmentPool` (com `[HarmonyAfter]` em `com.bapbap.standalone.pool.randomizer` e `com.bapbap.standalone.hidden.dev.arguments`): filtra o pool in-place e guarda um cache dos ids sobreviventes por jogador.
- Postfix em `GetAugmentSelection` e postfix final em `GetRandAugmentSelection` (também depois dos outros mods): sanitiza a seleção in-place. Qualquer slot proibido (inclusive IDs injetados por outros mods) é trocado por um candidato válido do pool filtrado + catálogo permitido do personagem, respeitando:
  - `DependencyAugment` (`requiredCharacters`, `blacklistedCharacters`, `requiredAugments`, `anyRequiredAugments`, `incompatibleAugments`, `blacklistedAugments`);
  - `AugmentTree` (mesmos campos);
  - augments já possuídos (`playerAugments.augments`), excluídos e duplicatas na mesma seleção;
  - `levelId = 0` e o `tier` do slot original.
- As regras usam o **catálogo estático do build** (tabelas em `AugmentRules.cs`, extraídas de um dump limpo) e não `manager.genericAugmentIds`/`allAugmentIds`, porque outros mods (ex.: *Hidden Dev Arguments*) mutam esses arrays em runtime.

Regras atuais:

| Regra | Valor | Efeito |
|---|---|---|
| Genéricos ativos | 64 | Todos oferecidos (`DefaultBlockedGoodIds` vazio). |
| `blockIncompatibleCharacters` | `true` | Só os 64 genéricos + augments ativos do próprio personagem; ativos de outro boneco são removidos/substituídos. |
| `onlyCharacterAugments` | `false` | Genéricos ativos continuam no pool. |
| `allowHiddenDev` | `false` | Augments com `ShowUI=false` (hidden/dev) ficam fora do pool. |
| **Sempre bloqueados** | `304`, `359` | `304` não tem nome/descrição (`AlwaysBlockedBrokenIds`); `359` Ultimate Recast foi removido por balanceamento (forte demais em alguns personagens). |
| Vaulted sem descrição | `82, 33, 65, 148, 138, 50` | Bloqueados no pool e fora do catálogo de segredos (`NoDescriptionVaultedIds`). |
| Stack máx. 1 | `191, 23, 376, 384` | `191` Blood Rune of Damage (evita bugs/disconnect), `23` Big Mouth, `376` Cooldown Reduction, `384` Movement Speed (`SingleStackCapIds`). |
| Estatísticos que empilham | `375, 377, 378, 379, 381, 382` | Attack Speed, Crit Chance, Crit Dmg, Damage, Health, Lifesteal (`RepeatableStatFillerIds`). |
| Fillers menores nativos | `389, 390, 391` | Attack Speed +7%, Damage +10, Health +60 (`NativeMinorFillerIds`): entram por último, quando o pool acaba, e podem repetir. |
| Outros repetíveis | conforme o jogo | Qualquer augment com `MaxLevel > 1` no `PassiveSO` (ex.: `307` Ultimate Damage, `324` Recharging Shield, `346` Sticky Bomb) pode repetir até o limite nativo. |
| Segredos | sempre 1 stack | `SecretAugmentsModule.IsSecretAllowed` → não repete. |

### Augments secretos por personagem (`SecretAugmentsModule.cs`)

Ideia: desbloquear augments **vaulted (guardados)** do jogo, mas só para o personagem dono. Não existe lista global de segredos — cada personagem tem seu próprio conjunto (`_allowedByChar[charId]`), e `IsSecretAllowed(charId, id)` só retorna `true` se o ID pertence àquele personagem exato. Os IDs liberados são injetados no pool nativo (pools `Character` e `All`) antes do sorteio.

33 IDs incluídos (todos com descrição real no build):

| Personagem (id) | IDs |
|---|---|
| Kitsu (0) | 83 Repel |
| Anna (1) | 18 Flaming Dash, 393 Tornado Blast |
| Chuck (2) | — |
| Sashimi (3) | 103 Big Boom, 105 Clap Clap, 107 Macro Module |
| Kiddo (4) | 69 Visions in the Flames |
| Zook (5) | 142 Bigger Explosions, 144 Evacuate, 145 Lmb Mines, 150 Super Powered Mine, 403 Big Jump |
| Skinny (6) | 115 Master of Shadows, 118 Scythe Storm |
| Froggy (7) | 47 One Two Dagger, 49 Yuck |
| Teevee (8) | 131 Clone Tether, 133 Clone Bomb, 135 Laser Stun, 136 More Lasers, 139 Swap Dmg, 140 Ultimate Clone |
| Sofia (9) | 124 Crushing Blow, 128 Revenge, 129 Stacking Dash, 401 Parry Blast |
| Jiro (10) | 54 You dropped this, 55 Flurry of Kicks |
| Bishop (11) | 23 Big Mouth, 27 Tether of Agony, 394 Bad Breath, 395 Fear Blast, 396 Shiny Teeth |
| Eve (12), Kat (13), Rocky (14) | — (sem vaulted próprio) |

Os 6 vaulted sem descrição (`82` Healing Shot/Kitsu, `33` Rage Wade/Chuck, `65` Heating Up/Kiddo, `148` Multi-Missile/Zook, `138` Scatter Shot/Teevee — quebrava o botão direito — e `50` Broth Wave/Jiro) ficaram de fora.

### Nerf da Combustão da Sofia (`SofiaCombustionNerf.cs`)

- Vanilla: a Combustão (`123`) faz a ultimate custar 1 carga em vez de 3 (70% de dano), permitindo até 3 ultimates seguidas sem intervalo.
- Nerf: no máximo **2 ultimates por ciclo de carga** (uma nova carga construída pelo cooldown normal da ultimate reinicia o orçamento) e um **countdown de 3 s** entre elas, reduzido pela redução de cooldown do jogo (mesmo fator do cooldown da ultimate), **mínimo 1 s**, mostrado na varredura de cooldown da habilidade.
- Configurável em `FiveAugments.json`: `combustionMaxCasts` (padrão 2, limitado a 1–10) e `combustionCountdownSeconds` (padrão 3, limitado a 0–60).

### Ícones (`IconOverrideModule.cs`)

- Carrega PNGs de `UserData\FiveAugments\Icons\<id>.png` (o pacote traz 34 ícones 256×256 com fundo transparente) e aplica em `PassiveSO.config.icon` / `smallIcon` dos augments correspondentes.
- Para trocar um ícone, basta soltar outro `<id>.png` na pasta (o nome do arquivo é o ID numérico do augment).
- `ICON_AUDIT.txt` (gerado na inicialização) lista ícones ausentes, de baixa resolução (< 128×128) e sprites duplicados entre augments diferentes.

### Configuração — `UserData\FiveAugments.json`

O arquivo é criado com os valores padrão na primeira execução (o pacote já traz uma cópia pronta). Edite com o jogo fechado; as mudanças valem ao reiniciar o jogo.

| Campo | Padrão | Efeito |
|---|---|---|
| `onlyGoodAugments` | `true` | Lista de genéricos fracos/trap vazia: todos os 64 genéricos ativos são oferecidos (inclusive `235` Life For Power, `236`, `290`, `342`, `351`, `361`, `405`, `407`, `417`). |
| `blockIncompatibleCharacters` | `true` | Só permite os 64 genéricos + ativos do próprio personagem. |
| `onlyCharacterAugments` | `false` | `true` remove todos os genéricos (inclusive os ativos), sobrando só os ativos do personagem + segredos. |
| `allowHiddenDev` | `false` | Libera os ocultos/dev (`ShowUI=false`) que estiverem no pool. |
| `extraAllowedIds` | `[]` | IDs extras manuais: tiram o ID da blocklist padrão e permitem IDs fora do pool ativo (não fura `blockIncompatibleCharacters` nem os sempre bloqueados). |
| `extraBlockedIds` | `[]` | IDs que nunca devem aparecer. |
| `combustionMaxCasts` | `2` | Nerf da Sofia: máximo de ultimates por carga. |
| `combustionCountdownSeconds` | `3` | Nerf da Sofia: countdown base entre as ultimates (segundos). |
| `secretAugments.globalEnabled` | `true` | Liga/desliga todo o módulo de segredos. |
| `secretAugments.enabledCharacters.<charId>.enabled` | `true` | Liga/desliga os segredos de um personagem. |
| `secretAugments.enabledCharacters.<charId>.allowVaulted` | `true` | Inclui os vaulted próprios do personagem. |
| `secretAugments.enabledCharacters.<charId>.extraAllowedIds` | `[]` | IDs extras só para aquele personagem. |

### Outros mods

`BAPBAPPoolRandomizer` e `BAPBAPHiddenDevArguments` (se instalados) continuam carregando, mas as regras do FiveAugments são aplicadas depois deles (`[HarmonyAfter]`) e substituem qualquer slot inválido injetado. O `MoreCustomSettings.dll` **não** deve estar na pasta `Mods\` (ele spawna bots até no treinamento).

## Como testar

1. Abra o BAPBAP pela Steam (ou pelo `bapbap.exe` gerado pelo MelonLoader).
2. Inicie uma partida como **host** (lobby custom/privado/treinamento). Todos na lobby devem ter o mod para ver as 5 cartas.
3. Na primeira seleção de augment, a tela deve mostrar 5 cartas já centralizadas e sem cartas faltando.
4. Confira `BAPBAP\MelonLoader\Latest.log`:
   - `[FiveAugments] SelfTest PASS: live=160 (generic=64, chars=15), hidden=29, ...`
   - `[FiveAugments] Ready (N/N patch classes applied).`
   - `[FiveAugments] augmentChoicesNum 3 -> 5 (UIAugments.Awake)` / `Expanded augmentElements 3 -> 5`
   - `[FiveAugments.Secret] Initialized: ...` e o `CHARACTER SECRETS AUDIT`
   - `[FiveAugments] Selection sanitized (...)` ou `Selection OK (...)` com 5 opções

## Compilar

Requer .NET SDK 8 (o projeto compila para `net6.0`) e o BAPBAP instalado com MelonLoader (`MelonLoader\Il2CppAssemblies\*.dll`, `MelonLoader\net6\*.dll`).

```powershell
# a partir da raiz do repositorio (ajuste BapbapDir se o jogo estiver em outro lugar)
dotnet build src\BAPBAPModpack\BAPBAPModpack.csproj -c Release -p:BapbapDir="C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"

# instalar manualmente no jogo (feche o BAPBAP antes)
Copy-Item "src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll" "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP\Mods\BAPBAPModpack.dll" -Force
```

No pacote completo (`tools\empacotar.ps1`), o projeto unificado compila `src\FiveAugments` e `src\BlackHpNumbers` numa única `BAPBAPModpack.dll`, que entra no zip de release em `files\Mods\`.

## Observações

- O MelonLoader do jogo está em `0.7.3` (o `0.7.2-ci.2388` usa um Cpp2IL antigo que falha com o metadata atual). O `.bapbap-melonloader.json` continua dizendo `0.7.2-ci.2388` de propósito, para o BapHub não reinstalar o loader antigo.
- Atualizações do jogo podem mudar offsets/assinaturas e o catálogo; se o mod parar de aplicar ou o `SelfTest` falhar, é preciso recompilar/atualizar as tabelas de `AugmentRules.cs`.
- Use em lobbies privados/custom com amigos; em lobby público com host vanilla a seleção continua com 3 opções.
- `docs\AUGMENTS.md` (na raiz do repositório) traz o catálogo da extração original (418 entradas). Algumas anotações dele estão desatualizadas em relação às regras atuais (ex.: `359` Ultimate Recast aparece como liberado, mas hoje é bloqueado; `82/33/65/148/138/50` aparecem como incluídos, mas foram removidos). Vale o que está neste README e em `AugmentRules.cs`.
