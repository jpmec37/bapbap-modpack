# 04 — Receitas: criar, liberar e ajustar augments

> Guia de trabalho para você (ou para o ChatGPT) que vai **criar/ajustar augments** no modpack. Leia antes [02-FIVEAUGMENTS.md](02-FIVEAUGMENTS.md) (arquitetura e regras) e [01-LOGICA-BAPBAP.md](01-LOGICA-BAPBAP.md) (API do jogo). Cada receita termina com **como testar** e **o que conferir no log**.

---

## 0. Ambiente de trabalho (Windows + PowerShell 5.1)

```powershell
# 1) Sempre no começo de cada sessão PowerShell (acentos/UTF-8):
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

# 2) Caminhos (note o "Á" de "Área" — em PS 5.1 evite colar literal e monte com [char]0xC1):
$root = "C:\Users\jpmec\OneDrive\" + [char]0xC1 + "rea de Trabalho\Nova pasta"
$repo = "$root\github\bapbap-modpack"
$game = "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"
$dotnetRoot = "C:\Users\jpmec\AppData\Local\Temp\opencode\dotnet"
$dotnet = "$dotnetRoot\dotnet.exe"

# 3) Compilar o modpack e atualizar uma instalacao ja migrada para a DLL unificada:
$env:DOTNET_ROOT = $dotnetRoot
& $dotnet build "$repo\src\BAPBAPModpack\BAPBAPModpack.csproj" -c Release --nologo -v q
Copy-Item -LiteralPath "$repo\src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll" -Destination "$game\Mods\BAPBAPModpack.dll" -Force

# 4) Fechar e reabrir o BAPBAP pela Steam e olhar o log:
Get-Content -LiteralPath "$game\MelonLoader\Latest.log" -Encoding UTF8 | Select-String -Pattern 'FiveAugments|SelfTest|Patch (OK|FAILED)|IconOverride|Customize grid' | Select-Object -Last 60
```

Outras regras do ambiente:

- Leia arquivos **sempre** com `-Encoding UTF8` (`Get-Content -LiteralPath ... -Encoding UTF8`).
- Hashes: `Get-FileHash -LiteralPath <arquivo> -Algorithm SHA256`.
- Para inspecionar tipos do jogo: metadump (§8 de [01-LOGICA-BAPBAP.md](01-LOGICA-BAPBAP.md#8-ferramentas-de-inspeção)).
- GDI+ (`System.Drawing`) **não abre `.webp`** — para converter imagens use WIC (`Windows.Graphics.Imaging`) ou gere PNG direto.
- Entradas de zip usam `\` como separador (ex.: `BAPBAP-Modpack\files\Mods\BAPBAPModpack.dll`).
- O jogo em execução trava o DLL; feche o BAPBAP antes de copiar `BAPBAPModpack.dll` para `Mods\`.
- **Não** commitar, escolher licença ou identidade git pelo usuário sem ele pedir.

### Regras invioláveis do modpack (resumo)

| Regra | Valor |
|---|---|
| Nunca oferecer | `304` (quebrado), `359` (Ultimate Recast, removido por balanceamento) |
| Vaulted sem descrição bloqueados | `82, 33, 65, 148, 138, 50` |
| `onlyCharacterAugments` padrão | `false` (genéricos ativos no pool) |
| 1 stack | `191, 23, 376, 384` (+ todo segredo/vaulted liberado) |
| Empilham | `375, 377, 378, 379, 381, 382` (+ `307, 324, 346`); `377/378` via `StatStackPatch` |
| Fillers nativos | `389/390/391` sempre por último |
| Segredos | só o dono rola; 1 stack; nunca em Customize/build; nunca duplicam na seleção |
| Sofia `123` | nerf: máx. 2 casts/carga, countdown 3 s, mín. 1 s |
| Ícones | só `UserData\FiveAugments\Icons\<id>.png`; nunca editar `Icons_Ref/`/`Icons_Abilities/` nem assets nativos |
| Outros mods | `[HarmonyAfter]` PoolRandomizer/HiddenDevArguments; `MoreCustomSettings.dll` não pode existir |
| Não patchar | `AugmentManager.Awake`; stubs de vtable (`PassiveConfiguration.GetDescription(int)`, `AugmentConfiguration.GetDescription/GetShortDescription`) |
| DLLs em `Mods\` | só `BAPBAPModpack.dll` |

---

## 1. Onde cada tipo de mudança mexe

| Quero… | Arquivo / lugar | Receita |
|---|---|---|
| Liberar um vaulted existente como **secreto** de um personagem | `SecretAugmentsModule.cs` (`SecretCatalog`) | [A](#receita-a--liberar-um-vaulted-existente-como-secreto-de-um-personagem) |
| Liberar/bloquear IDs sem recompilar (config do jogador) | `FiveAugments.json` (`extraAllowedIds`/`extraBlockedIds`) | [B](#receita-b--liberar-ou-bloquear-ids-pela-config-do-jogador) |
| **Rebalancear** um augment existente (números + descrição) | `AugmentBalancePatches.cs` (`BalanceTargetIds`, `TuneXX`, descrição) | [C](#receita-c--rebalancear-um-augment-existente) |
| Mudar **stack** (1 stack ou repetível) | `AugmentRules.cs` (`SingleStackCapIds`, `RepeatableStatFillerIds`), `StatStackPatch.cs` | [D](#receita-d--mudar-stack) |
| Trocar o **ícone** de um augment | `UserData\FiveAugments\Icons\<id>.png` (+ `installer\files\UserData\FiveAugments\Icons`) | [E](#receita-e--ícone-customizado) |
| Mudar só a **descrição** exibida | `AugmentBalancePatches.cs` (reescrita de tokens) | [F](#receita-f--descrição-exibida) |
| **Criar um augment novo de verdade** (mecânica inédita) | SO clonado + patch de comportamento + descrição + ícone | [G](#receita-g--novo-augment-de-verdade-mecânica-inédita) |
| Bloquear um vaulted que quebra | `AugmentRules.NoDescriptionVaultedIds` ou `DefaultBlockedGoodIds` | [B](#receita-b--liberar-ou-bloquear-ids-pela-config-do-jogador) / [C](#receita-c--rebalancear-um-augment-existente) |

---

## Receita A — Liberar um vaulted existente como secreto de um personagem

É o caminho **mais simples e 100% suportado**: o augment já existe no jogo (carta, arte nativa, comportamento), só está fora do pool (`InAll=false`). O mod o transforma em "secreto" do dono.

1. **Descubra o ID e o dono.** Rode o jogo com `FIVEAUGMENTS_DUMP` apontando para um arquivo (ver 01-LOGICA-BAPBAP §8.2) ou consulte [../AUGMENTS.md](../AUGMENTS.md) (seções "Por personagem" → "não ativos"). Confirme o nome do asset (`P_CharAugment_<Char>_*`) e que **não** está na lista proibida (`19, 137, 127, 241, 304, 359, 82, 33, 65, 148, 138, 50`).
2. **Edite `SecretAugmentsModule.cs`** → `SecretCatalog` → entrada `[charId] = new SecretCharData { CharName = "...", Vaulted = new[] { (id, "Nome", "Descrição curta em PT-BR.") } }`. Mantenha a ordem `(Id, Name, Desc)`.
3. **Ícone (opcional):** se quiser arte própria, coloque `Icons\<id>.png` (256×256, fundo transparente) — ver [E](#receita-e--ícone-customizado). Sem PNG, o jogo usa o ícone nativo do SO.
4. **Comportamento específico:** se o vaulted tiver bug/abraço (áudio errado, VFX desalinhado, dano excessivo), adicione um polimento como os de `VaultedAugmentPolish.cs` (ex.: `393`, `23`, `133`, `403`, `107`).
5. **Recompile e instale** (bloco do §0).
6. **Teste no Training:** abra o treino, escolha o personagem, veja o dropdown de augments do personagem (via `ArenaSettingsGrouping`) e adicione o secreto. Depois teste numa **partida privada** (host com o mod): o secreto deve aparecer entre as opções só para o dono.
7. **Confira no log:**
   - `SecretAugments audit (globalEnabled=True, 34 id(s) across 11 char(s)): ... Personagem(id): ...` (o total sobe de 33 para 34);
   - `SelfTest PASS: ...` (o SelfTest valida que o segredo é permitido para o dono e **não vaza** para os outros 14);
   - `Secret pool char=<id> (Nome) type=Character: +N [...]`;
   - `Training dropdown grouped for Nome(id): antes -> depois (+1 [id])`.

**Atenção:** `GlobalVaulted` está vazio de propósito (não usar para segredos de personagem). Um segredo novo é **sempre 1 stack** e **nunca** aparece no Customize/build.

---

## Receita B — Liberar ou bloquear IDs pela config do jogador

Sem recompilar. Em `BAPBAP\UserData\FiveAugments.json`:

```json
{
  "extraAllowedIds": [ 359 ],
  "extraBlockedIds": [ 230 ]
}
```

- `extraAllowedIds` fura as regras de catálogo/hidden/`onlyCharacterAugments`/`onlyGoodAugments`/`blockIncompatibleCharacters` **mas não** fura `304`/`359`? — **Cuidado:** `AlwaysBlockedBrokenIds` (`304, 359`) é checado **antes** do `extraAllowed`; então esses dois continuam bloqueados mesmo em `extraAllowedIds`. Use `extraAllowedIds` para vaulted **com descrição** que você quer testar, ou hidden/dev.
- `extraBlockedIds` bloqueia qualquer ID (exceto os que já são bloqueados antes, que continuam bloqueados).
- Por personagem: `secretAugments.enabledCharacters.<charId>.extraAllowedIds` (quebra-galho manual, ver §5 de [02-FIVEAUGMENTS.md](02-FIVEAUGMENTS.md#5-segredos-vaulted-por-personagem--secretaugmentsmodule)).
- No jogo, o log `Pool guard (...)` mostra `blockedByUser=[...]` e `poolBlacklist=...` para confirmar que os toggles do Customize estão sendo respeitados.
- **Não** edite o `FiveAugments.json` do `installer\` para isso; config de jogador é do jogador. Se a mudança for padrão do pacote, altere o código (Receita A/C) ou o JSON default do instalador.

---

## Receita C — Rebalancear um augment existente

1. **Ache o ID e o config.** Nome/ID em [../AUGMENTS.md](../AUGMENTS.md) (ou dump). O SO é `P_..._SO`; o tune nativo vive em `PassiveSO.config` (`Augment.AugmentConfiguration`: `levelStats.levels`, campos de dano/cooldown/raio etc.).
2. **Inspecione o config real** com o metadump do tipo do config (ex.: `& $dotnet $md $asm P_AugmentStats` ou o nome do SO) e/ou logs temporários via `MelonLogger.Msg` — nunca chute campo.
3. **Crie o tune em `AugmentBalancePatches.cs`:**
   - adicione o ID em `BalanceTargetIds` (23 IDs hoje);
   - crie um método **pequeno** `private static string TuneXX(Passive.PassiveConfiguration baseCfg)` que altera os valores de forma **idempotente** e devolve uma string de log (ou `null`). Não faça um `switch` gigante: método grande derruba o JIT do CoreCLR 6.0.36 (AV `0xc0000005`/`80131506`);
   - adicione `XX => TuneXX(baseCfg),` no `DispatchTune`;
   - se o número exibido na carta mudar, adicione/ajuste o `case XX:` na reescrita de descrição (`RewriteDescription`/tokens) — veja [F](#receita-f--descrição-exibida). O `BalanceConfigGetDescPatch` sincroniza o catálogo/tooltip.
   - se o augment escala por nível/cópias, verifique o dicionário de descrições por nível (os getters nativos só mostram o tier base).
4. **Comportamento que não é número** (ex.: limitar pull, remover áudio, trocar VFX, limitar bônus a +25%): coloque em `VaultedAugmentPolish.cs` (patches sobre o método do jogo) ou em um módulo novo seguindo o padrão (`Tick...` + patches registrados em `patchTypes`).
5. **Casos especiais já resolvidos:**
   - Sofia `123` → `SofiaCombustionNerf.cs` (`combustionMaxCasts`/`combustionCountdownSeconds`).
   - `133` Clone Bomb → `CloneBombAudioFix.cs` + `VaultedAugmentPolish.cs`.
   - `377`/`378` stack → `StatStackPatch.cs`.
   - `359` → sempre bloqueado; não reabrir sem decisão explícita.
6. **Recompile, teste no Training e em partida privada** olhando o log `[FiveAugments]` e o `SelfTest PASS`.

> Antes de tunar, confira se o augment é realmente oferecido (está em `StaticGenericIds`/`StaticCharIds` ou no catálogo de segredos). Tunar um vaulted que não está liberado não tem efeito visível.

---

## Receita D — Mudar stack

| Objetivo | Onde |
|---|---|
| Forçar 1 stack | `AugmentRules.SingleStackCapIds` (`191, 23, 376, 384`) |
| Permitir repetição de estatístico | `AugmentRules.RepeatableStatFillerIds` (`375, 377, 378, 379, 381, 382`) |
| Novo estatístico de 1 nível que deve empilhar | `StatStackPatch.SingleLevelStackableIds` (`377, 378`) — duplica o nível em `levelStats.levels` para `TargetLevels = 2` |
| Bloquear repetição de segredo | automático (`IsSecretAllowed` → `CanRepeatOwnedAugment` devolve `false`) |

Regras: o `MaxLevel` configurado manda (`GetConfiguredMaxLevel`); se `MaxLevel <= 1`, **não** repete (proteção contra `MaxLevel<=0`). Os fillers nativos `389/390/391` sempre podem repetir e só entram quando o pool seca. Depois de mudar, rode o SelfTest e teste no Training (adicionar o mesmo augment 2–3×).

---

## Receita E — Ícone customizado

1. Gere a arte: **256×256, PNG, fundo transparente** (os prompts em [../icones/prompts_individuais/LEIA-ME.md](../icones/prompts_individuais/LEIA-ME.md) seguem o formato do jogo: 1024×1024 → recorte/limpeza → 256×256).
2. Salve como `UserData\FiveAugments\Icons\<id>.png` **no jogo** e em `installer\files\UserData\FiveAugments\Icons\<id>.png` **no repositório** (é dessa pasta que o instalador/zip copia).
3. O `IconOverrideModule` aplica automaticamente em `PassiveSO.config.icon`/`smallIcon` (cache de sprites por ID) — sem recompilar.
4. Confira no `Latest.log`: `IconOverride loaded N PNG(s) from ...` e `IconOverride applied N custom icon(s) (total=N/N)`. O `total` é o número de SOs carregados que casaram com os PNGs.
5. Auditoria: `UserData\FiveAugments\ICON_AUDIT.txt` (ausente, <128×128, sprite duplicado). Os exports `Icons_Ref\`/`Icons_Abilities\` são só referência — **não** os edite nem os use como destino.
6. Ao adicionar/remover ícone, atualize a contagem no `README.md` raiz, `installer\LEIA-ME.txt` e `CHANGELOG.md` (hoje: 34 = 33 secretos + `123`).

---

## Receita F — Descrição exibida

- O texto da carta vem de `PassiveConfiguration.GetDescription()` (corpo real) e de sobrescritas específicas (ex.: `CustomDescription` do 359). **Não** patchar as sobrecargas stub de vtable.
- Para augments tunados, o `BalanceConfigGetDescPatch` chama a reescrita que troca **apenas os tokens numéricos** por ID (`case XX:`), preservando cores, `<sprite=…>` e o idioma. Ajuste o `case` do ID quando mudar um número (ex.: `case 123:`, `case 157:`).
- Se a descrição depende do número de cópias, use o dicionário de descrições por nível (`PerLevelDescriptionOverrides`).
- Descrição de vaulted/secretos que não têm texto no build é sinal de problema: mantenha esses IDs fora do catálogo (`NoDescriptionVaultedIds`) em vez de "consertar" a descrição.
- Textos de UI do mod (logs, auditoria) são em PT-BR; nomes/descrições de augments em [../AUGMENTS.md](../AUGMENTS.md) estão em inglês (nomes do jogo) + descrição.

---

## Receita G — Novo augment "de verdade" (mecânica inédita)

O BAPBAP é IL2CPP: **não existe** (para nós) o projeto Unity/editor para criar um `PassiveSO` novo do zero. Um "augment novo" feito por mod é uma das combinações abaixo — da mais segura para a mais ambiciosa. **Toda etapa precisa de validação em runtime** (dump/metadump/log/Training); não pule direto para partida multiplayer.

### G.1 Escolha o veículo

| Estratégia | Como | Risco |
|---|---|---|
| **1. Reaproveitar um vaulted liberado** e mudar comportamento + texto + ícone (ex.: pegar um secreto existente e transformá-lo em outro conceito) | Receita A + patch de comportamento + `case` de descrição + PNG. | Baixo — o SO, a carta e a rede já funcionam. |
| **2. Reaproveitar um ID live** (genérico/do personagem) e sobrescrever o efeito via Harmony + nova descrição + ícone | Patch no evento do jogo (ex.: `CharAbilities`, `CharStatusEffects`, subrotinas) + `BalanceConfigGetDescPatch` + PNG. | Médio — não quebrar o augment original para quem não usa o "novo". |
| **3. Clonar um `PassiveSO` em runtime** com ID novo e registrá-lo | `UnityEngine.Object.Instantiate(soOriginal)` (ou `ScriptableObject.CreateInstance`), ajustar `id`/`config`, registrar no `AugmentManager` e liberar no `CheckAllowedId` (tabela estática ou catálogo de segredos) e na injeção de pool (`FilterTailoredPool` já injeta segredos). | Alto — exige descobrir onde o jogo resolve `id → PassiveSO` (`GetAllAugments`, `TryInitializeAugment`, `PassiveSO.NewInstance`) e como o Mirror serializa; validar em host + cliente. |

Para as estratégias 1 e 2 o mod já tem todos os ganchos (pool, sanitização, descrição, ícone, Training). Para a 3, comece com um **dump** (`FIVEAUGMENTS_DUMP`) e metadump de `AugmentManager`, `PassiveSO`, `CharPassives` e `PlayerAugments` para achar o dicionário usado na ativação.

### G.2 Passo a passo (estratégia 2 — recomendada para o primeiro "augment novo")

1. **Defina o conceito** em uma frase: gatilho (ex.: "ao acertar o básico"), efeito (ex.: "+30% de dano por 3 s"), custo/limite (1 stack? cooldown interno?), personagem (dono) ou genérico.
2. **Ache o gatilho no jogo:** metadump do tipo envolvido (`CharAbilities`, `CharStatusEffects`, `PlayerManager`…) e escolha um método com **corpo real** (não stub de vtable). Se possível, reaproveite um hook já usado em `VaultedAugmentPolish.cs`/`CloneBombAudioFix.cs`.
3. **Implemente o patch** em um arquivo novo `src/FiveAugments/MeuAugmentNovo.cs` (namespace `FiveAugments`), com prefix/postfix defensivo (`try/catch` + `WarnOnce`), e registre a(s) classe(s) na lista `patchTypes` de `FiveAugmentsMod.cs`. Se precisar de tick, adicione a chamada em `OnUpdate`.
4. **Escolha o ID veículo** (um vaulted liberado na Receita A — preferível — ou um live) e **ajuste a descrição** com o `case` do ID (Receita F) para o texto bater com o novo efeito. Se o efeito substitui o original, descreva o novo efeito por inteiro.
5. **Ícone próprio:** `Icons\<id>.png` (Receita E).
6. **Se for só do personagem X:** mantenha o ID como secreto do X (Receita A); se for genérico, ele precisa estar em `StaticGenericIds` (ou ser vaulted liberado globalmente — hoje `GlobalVaulted` está vazio e `onlyCharacterAugments=false`).
7. **Teste:** Training (adicionar/remover) → partida privada sozinho → partida privada com 2 clientes (host e cliente com o mesmo DLL) → confira `SelfTest PASS`, ausência de `Patch FAILED`, e que o augment **não** aparece para outros personagens.
8. **Atualize a documentação:** linha no `CHANGELOG.md` `[Não lançado]`; se virar secreto, atualize a tabela do §5 de [02-FIVEAUGMENTS.md](02-FIVEAUGMENTS.md) e o `README.md`.

### G.3 Checklist de qualidade para qualquer augment novo/ajustado

- [ ] Não é `304` nem `359`; não está em `NoDescriptionVaultedIds` (se for vaulted sem descrição, conserte o texto **ou** não libere).
- [ ] `CheckAllowedId` permite exatamente para quem deve (SelfTest PASS).
- [ ] `CanRepeatOwnedAugment` está correto (1 stack por padrão para segredo/vaulted).
- [ ] `OrderedBlockedAfterOwned` cobre incompatibilidades com M1/`293`, `118/113`, `133/135/136`, `146/150` se o efeito tocar essas mecânicas.
- [ ] Descrição da carta (e tooltip/catálogo) mostra os números certos.
- [ ] Funciona no Training e não vaza em Customize/build.
- [ ] Em partida privada: host e cliente veem o mesmo; nenhum erro no `Latest.log`; `Patch OK` para todas as classes.

### G.4 O que **não** fazer

- Não patchar `AugmentManager.Awake` nem métodos que só encaminham para a vtable.
- Não ler `manager.genericAugmentIds`/`allAugmentIds` para decidir catálogo.
- Não criar `PassiveSO` novo sem validar antes onde o jogo indexa por `id` (estratégia 3 é pesquisa, não receita fechada).
- Não empilhar lógica em um método gigante (JIT do CoreCLR estoura).
- Não colocar arquivo novo em `Mods\` (o pacote só leva a DLL unificada) nem mexer em assets nativos do jogo.
- Não alterar `onlyCharacterAugments` default nem reativar `359`/`304` por conta própria.

---

## 2. Teste rápido (resumo)

```text
1. Compilar (dotnet build -c Release) e copiar BAPBAPModpack.dll -> BAPBAP\Mods\
2. Abrir o jogo (Steam) e conferir no Latest.log:
   - "BAPBAPModpack v1.0.0-beta" / "Initializing (target = 5 augment choices)."
   - "SelfTest PASS: live=160 (generic=64, chars=15), hidden=29, allowedLivePerChar=[...]"
   - "Ready (59/59 patch classes applied)."   (ou N/N com o seu patch novo)
   - "IconOverride loaded N PNG(s)" / "IconOverride applied N custom icon(s) (total=N/N)"
3. Training: dropdown do personagem lista o secreto; adicionar/remover funciona.
4. Customize Augments: grade "Generic Augments" nativa (cartas 120×80, 8 colunas, tileScale=1) e
   seção do personagem com o secreto; toggle desligado -> "vaulted-by-user" no log da seleção.
5. Partida privada (host com o mod): 5 cartas; o secreto só aparece para o dono; sem duplicatas.
6. Partida com 2 jogadores (ambos com o mesmo pacote): host e cliente iguais; sem exceções no log.
```

## 3. Erros comuns e onde olhar

| Sintoma | Causa provável | Onde olhar |
|---|---|---|
| Augment novo não aparece | ID não está no catálogo de segredos / `StaticGenericIds` / `StaticCharIds`; ou `CheckAllowedId` reprova | `Tailored pool ... removed <motivo>=n` e `Selection sanitized` no log |
| `SelfTest FAIL` | Tabela estática/regra inconsistente (ex.: segredo vazando para outro char) | Mensagem `SelfTest FAIL (n): ...` (mostra char/id/motivo) |
| `Patch FAILED: <Classe>` | Assinatura do método-alvo mudou (update do jogo) | `Latest.log` + metadump do tipo |
| Jogo trava/crasha ao abrir a seleção | Patch em método stub/`Awake` ou tune grande demais | 01-LOGICA-BAPBAP §1 |
| Carta sem ícone novo | PNG com nome errado (não é `<id>.png`), resolvido errado, ou não copiado | `IconOverride loaded N PNG(s)` e `ICON_AUDIT.txt` |
| Descrição com número antigo | Faltou o `case XX` na reescrita de descrição | `AugmentBalancePatches.cs` |
| Grade "Generic Augments" minúscula | Alguém reintroduziu compressão | `AfterCustomizeGridBuilt` deve logar `tileScale=1 (native layout kept, no resize)` |
