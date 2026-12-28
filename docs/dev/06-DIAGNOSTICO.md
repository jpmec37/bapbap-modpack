# 06 — Diagnóstico e solução de problemas

> Onde olhar quando algo não funciona. Ordem recomendada: **1) `Latest.log`** → **2) config** → **3) arquivos instalados**. Ambiente (PS 5.1): sempre `[Console]::OutputEncoding = [System.Text.Encoding]::UTF8` e `Get-Content -LiteralPath ... -Encoding UTF8`; `$game = "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"`.

---

## 1. Onde ficam os logs e o que ler primeiro

| Arquivo | Conteúdo |
|---|---|
| `BAPBAP\MelonLoader\Latest.log` | Log da última sessão (o principal). |
| `BAPBAP\MelonLoader\Logs\` | Histórico (até 10 arquivos). |
| `BAPBAP\UserData\FiveAugments\ICON_AUDIT.txt` | Auditoria de ícones (ausente, <128×128, sprite duplicado). |
| `BAPBAP\UserData\FiveAugments.json` | Config do FiveAugments (efetiva). |
| `BAPBAP\UserData\BlackHpNumbers.json` | Config do BlackHpNumbers. |
| `BAPBAP\UserData\Loader.cfg` | `hide_console`, `harmony_log_level`. |

Filtro rápido do log:

```powershell
$log = "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP\MelonLoader\Latest.log"
Get-Content -LiteralPath $log -Encoding UTF8 |
  Select-String -Pattern 'FiveAugments|BlackHpNumbers|SelfTest|Patch (OK|FAILED)|IconOverride|Customize grid|Secret|Tailored pool|Pool guard|Sanitized|Selection |Exception|Error' |
  Select-Object -Last 120
```

Para ver o console do MelonLoader ao vivo, mude `hide_console = true` → `false` em `UserData\Loader.cfg` (volte para `true` no pacote depois).

---

## 2. Boot saudável (o que deve aparecer no `Latest.log`)

```text
[FiveAugments] Initializing (target = 5 augment choices).
[FiveAugments] Rules active: goodOnly=True, blockIncompatible=True, onlyCharAugments=False, allowHiddenDev=False, defaultWeakBlocklist=0, hiddenDevCatalog=29.
[FiveAugments] SecretAugments audit (globalEnabled=True, 33 id(s) across 11 char(s)):
   Kitsu(0): 83
   ...
[FiveAugments] SelfTest PASS: live=160 (generic=64, chars=15), hidden=29, allowedLivePerChar=[...].
[FiveAugments] Patch OK: GetRandAugmentSelectionPatch
... (59 linhas "Patch OK: <Classe>")
[FiveAugments] Ready (59/59 patch classes applied).
[BlackHpNumbers] Config loaded: layout=bar-hp-name, format=HpOverMax, text=#000000, outline=#FFFFFF(True), fontSize=11, hpOffsetY=-12, nameLiftY=15
[BlackHpNumbers] Ready (6/6 patches applied).
... (ao abrir uma seleção / Customize / Training:)
[FiveAugments] augmentChoicesNum 3 -> 5 (GetRandAugmentSelection)
[FiveAugments] Tailored pool char=9 type=Character: 21 -> 20 (removed other-character=1)
[FiveAugments] Secret pool char=9 (Sofia) type=Character: +4 [124,128,129,401] (pool=20)
[FiveAugments] Selection OK (GetRandAugmentSelection, char=9, tierParam=0): [...]
[FiveAugments] IconOverride loaded 34 PNG(s) from C:\Program Files (x86)\Steam\steamapps\common\BAPBAP\UserData\FiveAugments\Icons.
[FiveAugments] IconOverride applied 34 custom icon(s) (total=34/34)
[FiveAugments] Customize grid 'Generic Augments': ids=64, items=64, root='Section_ItemCustomization(Clone)' pos=..., size=1042x761 ..., content='Grid' ..., GLG[cell=120x80 sp=5x5 c=Flexible#2 pad=(10,0,22,10)], tileScale=1 (native layout kept, no resize).
```

Warnings que **não** são problema:

- `[Il2CppInterop] Class::Init signatures have been exhausted, using a substitute!` — conhecido do Il2CppInterop.
- Linhas de outros mods (`BAPBAPPoolRandomizer`, `BAPBAPHiddenDevArguments`, `BapHub`) — só importam se coincidirem com erros dos nossos (`[FiveAugments]`, `[BlackHpNumbers]`).

---

## 3. Tabela sintoma → causa → ação

### 3.1 O jogo abre sem mod nenhum (3 cartas, sem números de HP, sem `[FiveAugments]` no log)

| Causa provável | Como confirmar | Ação |
|---|---|---|
| MelonLoader não instalado / `version.dll` ausente do jogo | `Test-Path "$game\version.dll"` é `False`; não existe `$game\MelonLoader\` | Reinstalar com `INSTALAR.bat` (ou copiar `files\MelonLoader` e `files\version.dll` do pacote). |
| Runtime .NET 6 ausente e MelonLoader tentando baixar da internet | `Test-Path "$game\MelonLoader\Dependencies\dotnet\dotnet.exe"` é `False`; log do loader reclama de runtime | Reinstalar o pacote (o zip leva o .NET 6.0.25 portátil) ou copiar `files\MelonLoader\Dependencies\dotnet\` do zip. |
| DLL unificada ausente em `Mods\` | `Get-ChildItem "$game\Mods"` vazio ou sem `BAPBAPModpack.dll` | Reinstalar / copiar `files\Mods\*.dll`. |
| Jogo aberto pelo BapHub ou com `--no-mods` | — | Abrir pela Steam, sem argumentos. |
| `.bapbap-melonloader.json` trocado por engano | — | O arquivo do pacote deve dizer `0.7.2-ci.2388` (é proposital, para o BapHub não reinstalar o loader antigo). Restaure do zip. |
| Loader 0.7.3 incompatível com um update novo do jogo | Log do MelonLoader com erro de versão/geração | Ver [05-ATUALIZAR-JOGO.md](05-ATUALIZAR-JOGO.md) §1. |

### 3.2 O mod carrega mas algum patch não aplica

| Log | Significado | Ação |
|---|---|---|
| `Patch FAILED: <Classe>: <Tipo>: <msg>` (e `Ready (N/59 ...)`) | O método-alvo mudou de assinatura/nome (update) ou houve exceção no registro | Metadump do tipo; ajustar o `[HarmonyPatch]`; recompilar (05-ATUALIZAR-JOGO §3). |
| `Ready (59/59 patch classes applied).` mas um comportamento não funciona | Patch aplicou, mas a lógica/condição não bate | Olhar os logs específicos daquele fluxo (§3.4/§3.5/§3.6; na Kat, `[FiveAugments.Kat]`). |
| `[BlackHpNumbers] Patch FAILED <Classe>: ...` | `UIHpBar.*` mudou | Metadump de `UIHpBar` e ajustar os 6 patches. |

### 3.3 SelfTest falhou

`SelfTest FAIL (n): charX:idY[motivo] ...` → alguma regra/tabela está inconsistente com `CheckAllowedId`:

- `outsiderN-allowed` / `hiddenN-allowed` / `genN(allow)` → tabela errada ou regra nova mal configurada.
- `secretN-blocked` / `charOther:leaks-secretN-fromX` → segredo no catálogo errado ou `IsSecretAllowed` permitindo para outro personagem (nunca use conjunto global; é por personagem).
- Após update do jogo: regenere o dump e revise as tabelas (05-ATUALIZAR-JOGO §4).

### 3.4 Seleção de augment com problema

| Sintoma | O que olhar no log | Ação |
|---|---|---|
| Menos de 5 cartas em partida privada | `augmentChoicesNum 3 -> 5 (...)` apareceu? `EnsureFive`/`EnsureCardSlots` rodaram? | Host precisa estar com o FiveAugments; em lobby público o host vanilla manda 3 (limitação conhecida). |
| Carta de outro personagem / augment fraco / `304` / vaulted sem descrição | `Selection sanitized (...)` com `reason` | Se aparecer, é bug: conferir `CheckAllowedId`/tabelas; o motivo deve estar mapeado em 02-FIVEAUGMENTS §4.2. |
| Segredo não aparece para o dono | `Secret pool char=… type=…: +N [...]` / `skipped (not a normal pool)` | Se `skipped`: o `PoolType` não é `Character`/`All` (comportamento esperado em pools especiais); se não há linha: segredo não está liberado (config `secretAugments` ou catálogo). |
| Segredo aparece para outro personagem | `SelfTest` deve falhar (`leaks-secret`) | Corrigir catálogo/`IsSecretAllowed`. |
| Seleção com carta repetida / já possuída | `Selection sanitized ... duplicate/already-owned` | Deve ser trocada sozinha; se sobrar, ver `dropped slot` e `selection has N/5`. |
| Augment desmarcado no Customize continua aparecendo | `Pool guard (...): vaultAugmentsEnabled=…, blockedByUser=N [...]` | Confirmar que o ID está em `blockedByUser`; se não estiver, o toggle do jogo não gravou (não é o mod). |
| `order-blocked-by-<id>` em log | Regra unidirecional de `OrderedBlockedAfterOwned` | Esperado (ex.: pegou `293` e depois tentou M1). |
| Fileira de 5 cartas deslocada | Medidas no `FIVEAUGMENTS_LAYOUT_AUDIT=1` | `LayoutFix` só centraliza com largura ≥ 1000 px; se o layout transitório mudou, revisar `LayoutFix`. |

### 3.5 Customize Augments (grade)

| Sintoma | O que olhar no log | Ação |
|---|---|---|
| Grade "Generic Augments" minúscula (cartas 64×43) | `Customize grid 'Generic Augments': ... tileScale=0.533` | Regressão: alguém reintroduziu compressão. O comportamento atual é `tileScale=1 (native layout kept, no resize)` — remover a compressão (ver 02-FIVEAUGMENTS §6). |
| `last child '<nome>' has no UICustomizationGrid` | Estrutura da seção mudou no jogo | Metadump/inspeção de `UIArenaSettings.AddAugmentCustomizationGrid`; ajustar `AfterCustomizeGridBuilt`. |
| Secretos não aparecem na grade do personagem | `Customize grid '<Char>': ids=…` | `Prefix` do `AddAugmentCustomizationGrid` injeta segredos via `ResolveCharIdForGrid`; ver se o título/ids casam com `StaticCharIds`/nomes. |
| Grade não rola | — | O scroll é o `ScrollRect` nativo (`Contents` com `ContentSizeFitter PreferredSize`); verificar `Viewport`/`Contents` no probe. |

### 3.6 Training

| Sintoma | Log | Ação |
|---|---|---|
| Secreto não aparece no dropdown do personagem | `Training dropdown grouped for Nome(id): antes -> depois (+N [ids])` | Se não houver a linha, o populate não passou pelo patch (método mudou) ou o personagem não tem segredo habilitado. |
| Adicionar/remover secreto não funciona | linhas de `Add`/`Remove`/debounce | Ver `UITrainingOnAddCharAugmentPatch`/`OnRemoveCharAugmentPatch`; testar com um secreto conhecido (`69` Kiddo, `83` Kitsu). |
| Secreto aparece marcado como "vaulted" no dropdown | `AugmentManagerIsAugmentVaultedTrainingPatch` | Só vale durante o populate; se o jogo mudou a ordem, revisar o patch. |

### 3.7 Ícones

| Sintoma | Log / arquivo | Ação |
|---|---|---|
| Ícone antigo/nativo em vez do PNG | `IconOverride loaded N PNG(s)` (N < 34?) | PNG fora de `UserData\FiveAugments\Icons\`, nome errado (precisa ser `<id>.png`, só dígitos), ou não copiado pelo instalador. |
| `IconOverride apply <id> failed: ...` | — | PNG inválido/corrompido ou grande demais; regere 256×256 e recopie. |
| `IconOverride applied 34 custom icon(s) (total=34/34)` mas a carta mostra outro | cache de sprite de outra origem | Conferir se o ID do PNG é o ID certo do augment (ver `docs/dev/02-FIVEAUGMENTS.md` §5). |
| `ICON_AUDIT.txt` com "low resolution" / "duplicate" | relatório | Esperado para ícones nativos antigos; só vira problema se o seu PNG novo aparecer. |

### 3.8 BlackHpNumbers

| Sintoma | Log | Ação |
|---|---|---|
| Sem números de HP | `[BlackHpNumbers] Ready (6/6 ...)`? `Config loaded`? | Se `Patch FAILED` → 05-ATUALIZAR-JOGO §3. Se config: `showForAllBars`/`hideWhenBarHidden`/`layout`. |
| Números com posição errada | — | Ajustar `hpOffsetY`/`nameLiftY`/`fontSize`/`layout` no `BlackHpNumbers.json`. |
| Dois números sobrepostos (um antigo, um novo) | — | `BAPBAPHpNumbers.dll` antigo ainda em `Mods\` — remova (o `INSTALAR.bat` faz isso). |
| `Failed to load config, using defaults` | JSON inválido | Corrigir sintaxe do `UserData\BlackHpNumbers.json` (ou apagar para recriar os defaults). |

### 3.9 Outros mods / pacote

| Sintoma | Causa | Ação |
|---|---|---|
| Conflito com `PoolRandomizer`/`HiddenDevArguments` | IDs `[HarmonyAfter]` mudaram ou versão do mod diferente | Conferir os ids `com.bapbap.standalone.pool.randomizer` e `com.bapbap.standalone.hidden.dev.arguments`; a sanitização do FiveAugments roda depois. |
| `MoreCustomSettings.dll` em `Mods\` | Resto de instalação antiga | Rodar o instalador para guardar a DLL antiga em backup. |
| Amigo vê 3 cartas / não vê os números | Zip diferente ou não reinstalou | Todos (principalmente o host) com o **mesmo** pacote; conferir hash do zip e `Ready (59/59)` no log dele. |
| `Latest.log` com `Class::Init signatures have been exhausted` | Warning normal | Ignorar. |

---

## 4. Verificação de integridade do pacote

```powershell
$zip = "C:\...\BAPBAP-Modpack-v1.0-beta-kat.zip"
Get-FileHash -LiteralPath $zip -Algorithm SHA256      # beta kat: B8CFCE26...D231A5D
Add-Type -AssemblyName System.IO.Compression.FileSystem
$z = [System.IO.Compression.ZipFile]::OpenRead($zip)
$z.Entries.Count                                      # beta kat: 645 entradas (644 arquivos + a pasta raiz)
($z.Entries | Where-Object { $_.FullName -like '*\UserData\FiveAugments\Icons\*.png' }).Count   # 34
$z.Entries | Where-Object { $_.FullName -like '*\Mods\*.dll' } | ForEach-Object { $_.FullName + '  ' + $_.Length }
$z.Dispose()
```

- `BAPBAPModpack.dll` no zip deve conferir byte a byte com o build de `src\BAPBAPModpack\bin\Release\net6.0\`.
- Referência histórica da beta de duas DLLs: `FiveAugments.dll` 186368 bytes / SHA-256 `3024ECA2859D92A1DCE56C7D8408E99C020AF789703EC5D1BBCF6696D56B9FF7`; `BlackHpNumbers.dll` 22016 bytes / `393CE2598EFE9CA17F65CDBC22ECD7EC451668576822907D30D15AB00BB26313`.
- No jogo instalado: `BAPBAP\Mods\` deve conter **só** `BAPBAPModpack.dll`; `UserData\FiveAugments\Icons\` deve ter os 34 PNGs; `UserData\` deve ter `FiveAugments.json`, `BlackHpNumbers.json` e `Loader.cfg`.

---

## 5. Variáveis de ambiente e ferramentas de diagnóstico

| Variável | Efeito |
|---|---|
| `FIVEAUGMENTS_DUMP=<arquivo>` | Na 1ª `UIAugments.Awake`, grava o catálogo vivo (personagens, pools, árvores, dependências, descrições). Sem a variável, nada acontece. |
| `FIVEAUGMENTS_LAYOUT_AUDIT=1` | Liga os diagnósticos extras de layout do `LayoutFix` (RectMask2D, Mask, ScrollRect, LayoutElement). |
| `ICON_AUDIT.txt` | Gerado uma vez por sessão pelo `IconAuditModule` (chamado no `FilterTailoredPool`). |

Metadump para conferir tipos/assinaturas: ver [01-LOGICA-BAPBAP.md](01-LOGICA-BAPBAP.md#8-ferramentas-de-inspeção).

---

## 6. Como coletar um diagnóstico para pedir ajuda

1. Feche o jogo e copie `BAPBAP\MelonLoader\Latest.log`.
2. Informe: versão do jogo (canto da tela), se o lobby era privado e quem era o host, o personagem e o augment envolvidos.
3. Anexe (se existirem) `Latest.log`, `UserData\FiveAugments.json`, `UserData\BlackHpNumbers.json` e `UserData\FiveAugments\ICON_AUDIT.txt` — **nunca** anexe credenciais ou dados pessoais.
4. No log, as linhas que mais ajudam: `Rules active`, `SelfTest`, `Patch FAILED`, `Tailored pool`, `Secret pool`, `Selection sanitized`, `Pool guard`, `Customize grid`, `IconOverride`, `[BlackHpNumbers]`.
