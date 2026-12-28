# BAPBAP Modpack — FiveAugments + BlackHpNumbers

Modpack para **BAPBAP** (Steam) que deixa a escolha de augments com **5 cartas**, libera os **augments secretos (vaulted) por personagem** e mostra os **números de vida em preto** acima da barra de HP.

Modificação do mod original de **Sonic0810**, mantida por **Jpmec37**.

> **Status: `v1.0.0-beta.1`** — primeira versão para teste com amigos. Veja o [CHANGELOG](CHANGELOG.md) e as limitações conhecidas.

---

## O que vem no pacote

| Item | Descrição |
|---|---|
| **MelonLoader 0.7.3** | Loader embutido no instalador (o `.bapbap-melonloader.json` fica marcado como `0.7.2-ci.2388` de propósito, para o BapHub não reinstalar o loader antigo). |
| **.NET 6 portátil** (`MelonLoader\Dependencies\dotnet\`) | Runtime 6.0.25 (LavaGang/PortableDotnet, o mesmo que o MelonLoader baixaria do GitHub). O MelonLoader usa esse runtime **antes** do .NET do Windows — não é preciso instalar o .NET 6 nem ter internet. |
| **BAPBAPModpack.dll** | 5 cartas, filtro de pool, 33 augments secretos, ícones customizados, ajustes de balanceamento e números de vida em preto acima da barra. |
| **34 ícones** (`UserData\FiveAugments\Icons\<id>.png`) | Ícones 256×256 dos augments do mod: os 33 secretos + o `123` (Sofia). |
| **Configs prontas** (`UserData\`) | `FiveAugments.json`, `BlackHpNumbers.json` e `Loader.cfg` (com `hide_console = true`). |

---

## Baixar e instalar (jogador)

1. Baixe o [ZIP da beta](https://github.com/Jpmec37/bapbap-modpack/releases/download/v1.0.0-beta.1/BAPBAP-Modpack-v1.0.0-beta.1.zip) na [página da versão](https://github.com/Jpmec37/bapbap-modpack/releases/tag/v1.0.0-beta.1).
2. Feche o BAPBAP.
3. Extraia **todo** o conteúdo do zip para uma pasta qualquer (não execute direto de dentro do WinRAR/7-Zip).
4. Dê dois cliques em **`INSTALAR.bat`**.
   - Ele acha a pasta do BAPBAP na Steam sozinho (ou pede o caminho).
   - Ao atualizar, o instalador guarda as DLLs anteriores em `BAPBAPModpack-Backups\` e preserva os JSONs existentes.
5. Abra o BAPBAP pela Steam. Na primeira vez pode demorar ~20–40 s a mais (o MelonLoader gera os arquivos internos do jogo).

O zip tem ~77 MB porque leva junto o runtime .NET 6 portátil e o MelonLoader completo; não é preciso instalar o .NET 6 no Windows.

Para remover: rode **`DESINSTALAR.bat`** e responda se quer remover também o MelonLoader.

> Aviso: em lobby privado, **todos** os jogadores precisam estar com o mesmo pacote — principalmente o **host**.

---

## O que o FiveAugments faz

- **F8** recolhe ou expande a grade de augments adquiridos durante a partida.

- **Kat:** Attack Speed base +15% dentro do teto nativo. O M1 usa os valores nativos de velocidade e tempo de vida do projétil. Hissing Cats, Polymorph Heal e Twin Kittens receberam ajustes com descrições atualizadas. No Training, selecione **Gato de Resgate** no dropdown da Kat para testar uma ult que causa metade do dano e gera um gato no primeiro acerto.
- **5 cartas em vez de 3** na tela de augment (o host gera 5 opções; quem não tem o mod vê 3).
- **Pool:** 64 augments genéricos ativos + augments ativos do seu personagem + os augments secretos do dono + (quando o pool acaba) fillers nativos `389`/`390`/`391` por último.
- **33 augments secretos/vaulted por personagem** — só o personagem dono pode recebê-los, nunca aparecem em Customize/build e nunca se repetem na mesma seleção.
- **Nunca oferecidos:** `304` (quebrado, sem nome/descrição) e `359` (Ultimate Recast, removido por balanceamento).
- **Vaulted sem descrição bloqueados:** `82`, `33`, `65`, `148`, `138`, `50`.
- **Stacks:** `191`, `23`, `376` e `384` ficam limitados a 1 stack; os estatísticos nativos `375`, `377`, `378`, `379`, `381` e `382` continuam empilhando; fillers menores `307`, `324`, `346` também.
- **Combustão da Sofia (`123`) nerfada:** no máximo 2 ultimates por carga, com countdown de 3 s entre elas reduzido pela redução de cooldown (mínimo 1 s). Configurável em `FiveAugments.json`.
- **Ícones:** o mod troca o ícone da carta pelo PNG em `UserData\FiveAugments\Icons\<id>.png` (256×256, fundo transparente).
- **Layout:** espaçamento das 5 cartas calculado automaticamente e fileira centralizada quando o painel termina de abrir.

### Augments secretos por personagem (33)

| Personagem | IDs |
|---|---|
| Kitsu | 83 |
| Anna | 18, 393 |
| Sashimi | 103, 105, 107 |
| Kiddo | 69 |
| Zook | 142, 144, 145, 150, 403 |
| Skinny | 115, 118 |
| Froggy | 47, 49 |
| Teevee | 131, 133, 135, 136, 139, 140 |
| Sofia | 124, 128, 129, 401 |
| Jiro | 54, 55 |
| Bishop | 23, 27, 394, 395, 396 |

(Chuck, Eve, Kat e Rocky não têm vaulted próprio incluído.)

---

## Configuração

### `UserData\FiveAugments.json`

| Campo | Padrão | Efeito |
|---|---|---|
| `onlyGoodAugments` | `true` | Lista de genéricos fracos vazia: todos os 64 genéricos ativos são oferecidos. |
| `blockIncompatibleCharacters` | `true` | Só genéricos + ativos do próprio personagem; ativos de outro boneco são removidos/substituídos. |
| `onlyCharacterAugments` | `false` | `false` = genéricos ativos continuam no pool (comportamento atual). |
| `allowHiddenDev` | `false` | Oculta augments com `ShowUI=false` (hidden/dev). |
| `extraAllowedIds` / `extraBlockedIds` | `[]` | IDs extras manuais / bloqueados manualmente. |
| `combustionMaxCasts` | `2` | Máximo de ultimates por carga da Sofia (`123`). |
| `combustionCountdownSeconds` | `3` | Countdown base entre elas (mínimo 1 s após redução de cooldown). |
| `secretAugments.globalEnabled` | `true` | Liga/desliga todos os secretos. |
| `secretAugments.enabledCharacters.<id>` | `enabled: true`, `allowVaulted: true` | Liga/desliga um personagem e seus vaulted. |

### `UserData\BlackHpNumbers.json`

`layout` (`bar-hp-name`), `format` (`HpOverMax`), `textColor`, `shieldColor`, `outlineColor`, `outlineEnabled`, `outlineThickness`, `fontSize`, `hpOffsetY`, `nameLiftY`, `shieldStyle` (`brackets`), `showShield`, `showForAllBars`, `hideWhenBarHidden`.

### `UserData\Loader.cfg`

`hide_console = true` (console do MelonLoader escondido), `harmony_log_level = "Warn"`.

---

## Estrutura do repositório

```
src/FiveAugments/        codigo-fonte do mod principal (C#, net6.0)
src/BlackHpNumbers/      codigo-fonte do mod de numeros de HP (C#, net6.0)
installer/               INSTALAR.bat, DESINSTALAR.bat, LEIA-ME.txt e arquivos do pacote
  files/Mods/            BAPBAPModpack.dll
  files/UserData/        configs prontas + 34 icones
docs/AUGMENTS.md         catalogo completo de augments do jogo (IDs, status, descricoes)
docs/dev/                guia de desenvolvimento: logica do BAPBAP, arquitetura dos mods, receitas de augments, update do jogo, diagnostico e checklist de release
docs/icones/prompts_individuais/  prompts individuais (1 por augment) usados para gerar os icones
docs/icones/prompts_secretos/     prompts em grupo e folhas de referencia anteriores
docs/PUBLICAR.md         passo a passo para publicar uma nova versao no GitHub
tools/empacotar.ps1      gera o zip de release a partir do codigo + MelonLoader local
release/                 (gerado; ignorado pelo git) zip pronto para anexar na Release
```

## Documentação para desenvolvedores

Para quem vai continuar o projeto (humano ou assistente de IA), o guia completo está em **[docs/dev/README.md](docs/dev/README.md)**:

- [Lógica do BAPBAP](docs/dev/01-LOGICA-BAPBAP.md) — como o jogo carrega augments, Customize, Training, barra de HP e rede;
- [FiveAugments](docs/dev/02-FIVEAUGMENTS.md) — arquitetura, regras de pool, segredos, stacks, balanceamento, tabela de patches;
- [BlackHpNumbers](docs/dev/03-BLACKHPNUMBERS.md) — patches da barra de HP e config;
- [Criar augments](docs/dev/04-CRIAR-AUGMENTS.md) — receitas passo a passo (liberar vaulted, rebalancear, stack, ícone, descrição, novo augment);
- [Atualizar o jogo](docs/dev/05-ATUALIZAR-JOGO.md) — o que fazer quando o BAPBAP atualizar;
- [Diagnóstico](docs/dev/06-DIAGNOSTICO.md) e [Checklist de release](docs/dev/07-CHECKLIST-RELEASE.md).

---

## Compilar e empacotar

Precisa de:

- [.NET SDK 8](https://dotnet.microsoft.com/download) (o projeto compila para `net6.0`);
- BAPBAP instalado pela Steam com o MelonLoader (as referências `MelonLoader\Il2CppAssemblies\*.dll` vêm da instalação do jogo).

```powershell
# compilar (ajuste o caminho do jogo se precisar)
dotnet build src\BAPBAPModpack\BAPBAPModpack.csproj -c Release -p:BapbapDir="C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"

# gerar o zip de validação da beta
powershell -ExecutionPolicy Bypass -File tools\empacotar.ps1 -Version 1.0.0-beta.1
```

O zip de validação sai em `release\BAPBAP-Modpack-v1.0.0-beta.1.zip`. Ao atualizar uma instalação, o `INSTALAR.bat` guarda as DLLs anteriores em `BAPBAPModpack-Backups\` na pasta do jogo e mantém os dois JSONs em `UserData\`.

O script também baixa (e guarda em cache no `%TEMP%`, conferindo o SHA-256) o runtime .NET 6 portátil do repositório [LavaGang/PortableDotnet](https://github.com/LavaGang/PortableDotnet) e o extrai em `files\MelonLoader\Dependencies\dotnet\`. Para usar um zip já baixado, passe `-DotnetPortableZip <caminho>`.

---

## Limitações conhecidas (beta)

- **Todos os 33 augments secretos + o `123` (Sofia) têm ícone próprio** (34 PNGs em `UserData\FiveAugments\Icons\`, refeitos em 2026-12-28, incluindo os 4 que antes usavam o ícone nativo: `27`, `393`, `394` e `401`).
- A correção do layout das cartas (v1.0-beta) precisa de validação em partidas reais.
- Só funciona com o jogo em **lobby privado/custom com host usando o mod**; em lobby público com host vanilla a seleção continua com 3 cartas.

---

## Créditos e licença

**Jpmec37** mantém o BAPBAP Modpack. **Sonic0810** criou o mod original que deu origem a esta modificação. O projeto é independente da equipe do BAPBAP.

As contribuições de Jpmec37 estão sob a [licença MIT](LICENSE). Veja os [créditos e avisos de terceiros](THIRD-PARTY-NOTICES.md) para as licenças dos componentes incluídos.
