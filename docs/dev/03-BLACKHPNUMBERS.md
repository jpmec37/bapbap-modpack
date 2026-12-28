# 03 — BlackHpNumbers: arquitetura e funcionamento

> Módulo da barra de HP de `BAPBAPModpack.dll`. Harmony ID `gg.bapbap.blackhpnumbers`. Código em [`src/BlackHpNumbers/`](../../src/BlackHpNumbers/).

---

## 1. Arquivos

| Arquivo | Linhas | Função |
|---|---:|---|
| [BlackHpNumbersMod.cs](../../src/BlackHpNumbers/BlackHpNumbersMod.cs) | 599 | Criação/posicionamento dos textos + **6 patches Harmony** em `UIHpBar`. |
| [BlackHpConfig.cs](../../src/BlackHpNumbers/BlackHpConfig.cs) | 121 | `BlackHpConfigData` (JSON) + load/save de `UserData\BlackHpNumbers.json` + parse de cores hex. |
| [BAPBAPModpack.csproj](../../src/BAPBAPModpack/BAPBAPModpack.csproj) | — | Projeto unificado `net6.0` e referências do MelonLoader. |

Doc irmã: [../../src/BlackHpNumbers/README.md](../../src/BlackHpNumbers/README.md).

---

## 2. Como funciona

O jogo tem uma barra flutuante por personagem (`Il2CppBAPBAP.UI.UIHpBar`, ver [01-LOGICA-BAPBAP.md](01-LOGICA-BAPBAP.md#6-barra-de-hp-uihpbar--alvo-do-blackhpnumbers)). O BlackHpNumbers **não altera** a barra nativa: ele cria um `TextMeshProUGUI` próprio (com cópias de contorno via `outlineEnabled`/`outlineThickness`) dentro do container da barra e o reposiciona conforme o layout escolhido:

```text
layout "bar-hp-name" (padrão)          layout "bar-name-hp"
┌──────────────┐                        ┌──────────────┐
│    Nome      │  ← nameText nativo     │   1200/1500  │  ← texto do mod (acima)
│  1200/1500   │  ← texto do mod        │    Nome      │  ← nameText nativo
│  ▓▓▓▓▓▓▓▓▓▓  │  ← hpBar               │  ▓▓▓▓▓▓▓▓▓▓  │
└──────────────┘                        └──────────────┘
```

- **Ordem padrão:** barra → HP → nome (de baixo para cima).
- **Escudo:** quando `showShield=true` e há escudo, o valor entra no mesmo texto conforme `shieldStyle`:
  - `brackets` (padrão): `1200/1500 [300]`
  - `parens`: `1200/1500 (300)`
  - `plus`: `1200/1500 +300`
- **Formatos (`format`):**
  - `HpOverMax` (padrão): `1200/1500`
  - `HpOnly`: `1200`
  - `HpAndPercent`: `1200 (80%)`
- **Cores:** `textColor` (preto `#000000`), `shieldColor` (`#002B80`), `outlineColor` (branco `#FFFFFF`). O texto é montado em rich text (por isso `richText` + `plainText` em `FormatHp`).
- **Posição:** `hpOffsetY` (-12) e `nameLiftY` (15) deslocam o texto do mod e o `nameText` nativo; o layout é reaplicado em `ApplyLayout` e as posições originais são restauradas em `RestoreNamePos`/`Dispose`.
- **Visibilidade:** `showForAllBars` (todas as barras ou só a do jogador local), `hideWhenBarHidden` (esconde junto com a barra nativa em `ToggleHidden`).
- **Ciclo de vida por barra:** `EnsureEntry(bar, key)` cria/recupera a entrada (`BarEntry`: `Container`, `ContainerRect`, `MainText`, texto de contorno, posições salvas do nome/cast, `IsPlayerBar`, `Hidden`); `CreateLabel` cria os TMPs; `DestroyContainer` limpa no `Dispose`.

---

## 3. Patches (registrados um a um em `Initialize`)

| Classe | Alvo | Tipo | Ação |
|---|---|---|---|
| `UIHpBarInitialisePatch` | `UIHpBar.Initialise(Transform followTransform, string playerName)` | Postfix | `OnInitialise` — cria a entrada/texto da barra. |
| `UIHpBarInitialiseHpPatch` | `UIHpBar.InitialiseHp(int maxHp)` | Postfix | `OnInitialiseHp` — chama `OnUpdateHpShield(bar, maxHp, maxHp, 0)`. |
| `UIHpBarUpdateHpShieldPatch` | `UIHpBar.UpdateHpShield(int hp, int maxHp, int shield)` | Postfix | `OnUpdateHpShield` — formata e atualiza o texto. |
| `UIHpBarToggleHiddenPatch` | `UIHpBar.ToggleHidden(bool isHidden)` | Postfix | `OnToggleHidden` — aplica `hideWhenBarHidden`. |
| `UIHpBarUpdateNamePatch` | `UIHpBar.UpdateName(string playerName)` | Postfix | `OnUpdateName` — reaplica o layout quando o nome muda. |
| `UIHpBarDisposePatch` | `UIHpBar.Dispose()` | Prefix | `OnDispose` — destrói o container e remove a entrada. |

Se um patch falhar, o log mostra `[BlackHpNumbers] Patch FAILED <Classe>: <mensagem>` e os demais continuam; no fim, `[BlackHpNumbers] Ready (6/6 patches applied).`

---

## 4. Configuração — `UserData\BlackHpNumbers.json`

O caminho é resolvido por `Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData", "BlackHpNumbers.json")`. Se o arquivo não existe, é criado com os defaults.

| Campo JSON | Padrão | Efeito |
|---|---|---|
| `layout` | `"bar-hp-name"` | `bar-hp-name` (barra→HP→nome) ou `bar-name-hp` (barra→nome→HP). |
| `format` | `"HpOverMax"` | `HpOverMax`, `HpOnly`, `HpAndPercent`. |
| `textColor` | `"#000000"` | Cor do número. |
| `shieldColor` | `"#002B80"` | Cor do escudo. |
| `outlineColor` | `"#FFFFFF"` | Cor do contorno. |
| `outlineEnabled` | `true` | Liga o contorno. |
| `outlineThickness` | `0.8` | Espessura do contorno. |
| `fontSize` | `11` | Tamanho da fonte. |
| `hpOffsetY` | `-12` | Deslocamento vertical do número. |
| `nameLiftY` | `15` | Levantamento do nome nativo (para abrir espaço). |
| `shieldStyle` | `"brackets"` | `brackets`, `parens` ou `plus`. |
| `showShield` | `true` | Mostra o escudo no texto. |
| `showForAllBars` | `true` | `false` = só a barra do jogador local. |
| `hideWhenBarHidden` | `true` | Esconde o número quando a barra nativa está escondida. |

Log de boot: `[BlackHpNumbers] Config loaded: layout=…, format=…, text=…, outline=…(…), fontSize=…, hpOffsetY=…, nameLiftY=…`. Em erro de parse, usa defaults e avisa `Failed to load config, using defaults`.

---

## 5. Armadilhas

- **Não** patchar nada de `UIHpBar` além desses 6 métodos sem conferir o metadump: a barra é recriada/descartada com frequência (respawn, treino, troca de cena) e um postfix que guarde referência sem remover no `Dispose` vaza objeto ou age em barra destruída.
- O texto do mod vive **dentro** do container da barra; se o jogo mudar a hierarquia (`healthContainerRoot`/`barVisibilityRoot`/`rootObj`), o layout pode sair do lugar — use `[BlackHpNumbers]` no log e o modo `showForAllBars=false` para isolar.
- O antigo `BAPBAPHpNumbers.dll` (outro mod, mesma função) **não pode** coexistir: os dois desenham número e brigam por posição. O instalador guarda a DLL antiga no backup.
- BlackHpNumbers e FiveAugments têm registros Harmony próprios dentro de `BAPBAPModpack.dll`.
- O `BlackHpNumbers.json` do jogador é do jogador: ao atualizar o pacote, não sobrescrever configs existentes (ver [05-ATUALIZAR-JOGO.md](05-ATUALIZAR-JOGO.md)).

---

## 6. Logs úteis

| Log | Significado |
|---|---|
| `[BlackHpNumbers] Config loaded: ...` | Config lida. |
| `[BlackHpNumbers] Ready (6/6 patches applied).` | Todos os patches aplicados. |
| `[BlackHpNumbers] Patch FAILED <Classe>: ...` | Alvo mudou no update do jogo. |
| `[BlackHpNumbers] <contexto> error: <Tipo>: <msg>` | Erro pontual em uma barra (não derruba o mod). |
