# 07 — Checklist de release (beta → 1.0)

> Use este checklist antes de chamar qualquer versão de "pronta" e principalmente antes de sair da beta e anunciar a **1.0**. Marque apenas o que foi **verificado de fato** (com log/captura/hash), não o que "deve funcionar".
>
> Contexto: [../PUBLICAR.md](../PUBLICAR.md) (publicação no GitHub), [05-ATUALIZAR-JOGO.md](05-ATUALIZAR-JOGO.md) (update do jogo), [06-DIAGNOSTICO.md](06-DIAGNOSTICO.md) (logs).

---

## 1. Estado atual (2026-12-28)

- **Versão:** `BAPBAPModpack` `1.0.0-beta` (`[MelonInfo]` em `src/BAPBAPModpack/BAPBAPModpackMod.cs`), zip candidato `BAPBAP-Modpack-v1.0-beta-kat.zip` (ver evidências abaixo). O boot passou localmente com 59/59 patches, incluindo os buffs da Kat e o Gato de Resgate no Training. Treino, validação visual e partida privada continuam no checklist.
- **Jogo:** BAPBAP 0.1.2, `Assembly-CSharp.dll` de 17/12/2026, MelonLoader 0.7.3, .NET 6.0.25 portátil.
- **Repositório:** 0 commits; primeiro commit depende de decisão do usuário (licença + identidade git). `release\` está no `.gitignore`.
- **Pendências para a 1.0:** teste do amigo com o zip novo + `Latest.log`; validação das 5 cartas/layout em partidas reais; decisão de licença; commit/push/Release (o GitHub é pela web — não há `gh` CLI no ambiente); subir a versão para `1.0.0` em todos os lugares.

### Escopo proposto para a 1.0

- Consolidar o que já está na beta unificada. Uma DLL, dois JSONs preservados na atualização, cinco cartas com host usando o mod, números de HP, 33 secretos e 34 ícones. O pacote deve funcionar em instalação limpa e em atualização da beta.
- Corrigir a presença dos secretos no Customize/build antes de fechar a versão. O código atual chama `AppendOwnSecrets` ao montar as grades de personagem, e o log da beta mostrou Kitsu passando de 10 para 11 itens com o ID `83`. O aceite é manter o secreto no Training e no pool do dono e preservar a grade nativa de 120×80, 8 colunas e `tileScale=1`.
- Validar os ajustes da Kat e o isolamento de Gato de Resgate no Training. As demais mecânicas da Kat seguem como propostas. [Ajustes e propostas da Kat](08-KAT-PROPOSTAS.md)

### Evidências da beta Kat

| Verificação | Resultado observado (2026-12-28) |
|---|---|
| Build Release | Zero erros e avisos (`BAPBAPModpack.dll` 214528 bytes, SHA-256 `96A42B86D2238FA06707F81224E5EA84B64042F9BAA22D47AF5E2C93C32E4187`). |
| Boot pela Steam | Reboot às 13:20 com a DLL do zip em `Mods\` (só ela): `Melon Assembly loaded: '.\Mods\BAPBAPModpack.dll'` com o mesmo SHA-256, `BAPBAPModpack v1.0.0-beta`, `1 Mod loaded`, `SelfTest PASS`, `59` linhas `Patch OK`, `Ready (59/59 patch classes applied)` e `Ready (6/6 patches applied)`, sem `Patch FAILED` nem exceções. |
| Kat (buffs) | Sessão 12:49–12:51 (Kat selecionada no Training): `Attack Speed base 1 -> 1.15 (teto 10).`, `Balance 58: dano do gato agressivo = 22% do HP máximo.` e `Balance 60: multiplicador de dano = 80%.`. Reboot de 13:20 (lobby): `58` e `60` confirmados de novo. Falta medir dano/cura em jogo. |
| Kat (Training) | Sessão 12:49–12:51: `Gato de Resgate disponível só no Training.`, `Gato de Resgate ativado no Training.` e `Gato de Resgate gerou um gato no primeiro acerto.` (2×). Falta conferir dano pela metade, o E errando e a ausência no Customize/partida privada. |
| Polymorph Heal (`59`) | Hooks conferidos no metadump e no ISIL (`SpawnHealCat` chamado no `OnTick` do Polymorph; `DoCatHeal(EntityManager, HitboxBase, float, int)` bate com o prefixo). Falta ver em jogo o log `[FiveAugments.Kat] Polymorph Heal: cura do gato aumentada em 15%.` ao curar. |
| Ícones e grade | `IconOverride applied 34 custom icon(s) (total=34/34)` e grade genérica nativa; a conferência visual continua pendente. |
| Training (segredos) | O log confirmou a inclusão do secreto `83` no dropdown de Kitsu (sessão anterior). Adicionar/remover e conferir a barra de HP continuam pendentes. |
| Pacote para distribuição | `BAPBAP-Modpack-v1.0-beta-kat.zip` com o instalador corrigido para ler `libraryfolders.vdf`. Contém 644 arquivos, uma DLL em `files\Mods\` conferida contra o build e o runtime .NET 6 portátil. SHA-256 do zip `9E5FED162BF1CF2891328316D01A3CDF5065142AC4034F2A703AF67BA8F38286`. |
| Instalação | A beta unificada passou por instalação limpa, migração e desinstalação em pastas de teste. O ZIP de distribuição atualizado passou por instalação limpa simulada. A leitura da biblioteca Steam em caminho com espaços foi verificada separadamente. |

Repita as verificações no pacote candidato a `1.0.0`. A decisão de publicação vem depois do teste em partida privada com dois jogadores usando o mesmo ZIP e do recebimento do `Latest.log` do amigo.

---

## 2. Código e regras

- [ ] `SelfTest PASS: live=160 (generic=64, chars=15), hidden=29, allowedLivePerChar=[…]` no boot.
- [ ] `Ready (59/59 patch classes applied).` (FiveAugments) e `Ready (6/6 patches applied).` (BlackHpNumbers).
- [ ] Nenhum `Patch FAILED` nem `SelfTest FAIL` no `Latest.log` (fora o warning conhecido `Class::Init signatures have been exhausted`).
- [ ] `304` e `359` continuam em `AlwaysBlockedBrokenIds` (nunca oferecidos).
- [ ] `82, 33, 65, 148, 138, 50` continuam bloqueados (pool + catálogo de segredos).
- [ ] `onlyCharacterAugments` padrão `false` (genéricos ativos no pool).
- [ ] Stacks: `191, 23, 376, 384` em 1 stack; `375, 377, 378, 379, 381, 382` (+`307, 324, 346`) empilham; `377/378` via `StatStackPatch`; fillers `389/390/391` por último.
- [ ] Segredos: 33 IDs em 11 personagens; só o dono rola; 1 stack; sem duplicata na seleção; nunca em Customize/build.
- [ ] Sofia `123`: 2 casts por carga, countdown 3 s (mín. 1 s), configurável.
- [ ] Tunes de `AugmentBalancePatches` (23 IDs) e descrições batendo com a carta (sem número antigo).
- [ ] Polimentos vaulted (`393`, `118`, `23`, `136`, `69`, `396`, `133`, `403`, `107`) sem erros `[FiveAugments.Polish]` no log.
- [ ] `order-blocked` (`293`, `118`, `133/136`, `146/150`) testado ao menos uma vez no Training/partida.

## 3. Interface

- [ ] **5 cartas** na seleção em partida privada com host usando o mod (`augmentChoicesNum 3 -> 5`).
- [ ] Fileira de 5 cartas sem deslocamento quando o painel abre pela 1ª vez na rodada.
- [ ] **Customize Augments:** grade "Generic Augments" nativa — `GLG[cell=120x80 sp=5x5 c=Flexible#2 pad=(10,0,22,10)], tileScale=1 (native layout kept, no resize)`, 8 colunas, seção ~1042×761, página rolando pelo scroll nativo.
- [ ] Customize/build: confirmar que os secretos ficam fora das grades de personagem. Desmarcar um augment comum no Customize e confirmar `vaulted-by-user` no log.
- [ ] **Training:** dropdown do personagem lista os segredos (`Training dropdown grouped for …`); adicionar/remover funciona.
- [ ] **Ícones:** `IconOverride loaded 34 PNG(s)` e `IconOverride applied 34 custom icon(s) (total=34/34)`; `ICON_AUDIT.txt` sem problemas novos; os 34 PNGs em `UserData\FiveAugments\Icons\` (33 secretos + `123`).
- [ ] **BlackHpNumbers:** números visíveis, ordem barra → vida → nome, contorno, escudo, `showForAllBars`/`hideWhenBarHidden` conforme config.
- [ ] `UserData\Loader.cfg` com `hide_console = true` e `harmony_log_level = "Warn"` no pacote (e console escondido no jogo padrão).

## 4. Testes em jogo (registrar data e resultado)

- [ ] Partida privada solo (host com o mod): 5 cartas, pool sem estranhos/duplicatas, segredo do personagem aparece.
- [ ] Partida privada com 2 jogadores (ambos com o mesmo pacote): cada jogador recebe 5 opções para seu personagem, a escolha feita no cliente é aplicada corretamente pelo host, os segredos aparecem só para o dono e os dois logs ficam sem exceções do mod.
- [ ] **Kat (Training/partida):** Attack Speed base mais rápido; Hissing Cats `58` em 22% da vida máxima; Twin Kittens `60` em 80% (primeiro cast e recast); Polymorph Heal `59` com o log `[FiveAugments.Kat] Polymorph Heal: cura do gato aumentada em 15%.` ao curar; Gato de Resgate (E com metade do dano, gato no 1º acerto, log por disparo) só no Training.
- [ ] **Teste do amigo** com o zip atual: `Latest.log` do amigo sem `Patch FAILED`/exceções; confirmar que abriu com 5 cartas e números de HP.
- [ ] Lobby público / host vanilla: continua 3 cartas (limitação conhecida — documentar, não é bug).
- [ ] Abrir/fechar o jogo 2–3 vezes (ícones e configs persistem; nenhum erro de arquivo travado).
- [ ] Trocar de personagem no lobby/Customize e voltar (grade do personagem certa, sem vazamento de segredos).

## 5. Pacote e artefatos

- [ ] `dotnet build` Release de `BAPBAPModpack.csproj` sem warnings/erros novos (avisos de nullable/`CS` antigos, se houver, não pioraram).
- [ ] `files\Mods\BAPBAPModpack.dll` do zip = build atual (SHA-256 confere).
- [ ] `installer\files\UserData\FiveAugments\Icons\` com 34 PNGs 256×256 (os mesmos do jogo).
- [ ] `installer\files\UserData\FiveAugments.json`, `BlackHpNumbers.json`, `Loader.cfg` com os defaults atuais; `installer\files\.bapbap-melonloader.json` com `0.7.2-ci.2388`.
- [ ] `tools\empacotar.ps1 -Version <versão>` rodado com sucesso (`-Dotnet` apontando para o dotnet portátil; .NET 6.0.25 portátil embutido, SHA-256 `5C542653…8C073`).
- [ ] Zip gerado em `release\BAPBAP-Modpack-v<versão>.zip`; contagem de arquivos/entradas e 34 ícones conferidos; DLL do zip = build (byte a byte).
- [ ] Cópia atualizada do zip em `Distribuicao\` (para enviar ao amigo).
- [ ] `INSTALAR.bat` guarda as DLLs anteriores em backup, preserva os JSONs existentes e deixa só `BAPBAPModpack.dll` em `Mods\`.
- [ ] Instalação limpa testada (numa máquina/VM sem .NET 6, se possível) e instalação por cima da beta anterior.

## 6. Documentação

- [ ] `README.md` raiz: status/versão, o que vem no pacote, tabela de secretos, configs, estrutura (com link para `docs/dev/`), limitações.
- [ ] `CHANGELOG.md`: seção `[Não lançado]` com tudo o que entrou desde a beta (34 ícones, correção da grade, documentação de dev) e, no release, a seção `[1.0.0] — <data>`.
- [x] `docs/AUGMENTS.md` corrigido nos pontos que estavam desatualizados em 2026-12-28 (`359` não é liberado; `82/33/65/148/138/50` estão bloqueados; 33 secretos por personagem) — regenerar se o catálogo mudar.
- [x] `src/FiveAugments/BALANCE.md`: nota sobre `359` corrigida em 2026-12-28.
- [x] `docs/icones/prompts_individuais/LEIA-ME.md`: status atualizado em 2026-12-28 (os 34 PNGs já estão no pacote).
- [x] `docs/dev/` (este guia) atualizado em 2026-12-28: 59 classes de patch, `KatBalance.cs`/`KatTrainingUlt.cs`, DLL unificada, logs da Kat e zip `v1.0-beta-kat`.
- [ ] `installer/LEIA-ME.txt` e `installer/INSTALAR.bat`: versão e novidades atualizadas.
- [ ] `docs/PUBLICAR.md` segue batendo com o processo real.

## 7. Versão e publicação (só com decisão do usuário)

- [ ] **Decisão de licença** do usuário (se for usar MIT/Apache etc., criar `LICENSE` antes do 1º commit; sem `LICENSE` = todos os direitos reservados).
- [ ] **Identidade git** configurada (`git config --global user.name/user.email`) — não escolher pelo usuário.
- [ ] Versão `1.0.0` (sair da beta) em: `src/BAPBAPModpack/BAPBAPModpackMod.cs` (`MelonInfo`), `installer/LEIA-ME.txt`, `installer/INSTALAR.bat`, `CHANGELOG.md`, `README.md`.
- [ ] `tools\empacotar.ps1 -Version 1.0` → zip `BAPBAP-Modpack-v1.0.zip` (o nome do arquivo muda junto com a versão; atualizar `README.md`/`PUBLICAR.md` se citarem o nome).
- [ ] `git add -A`; commit (mensagem ex.: `v1.0: ...`); `git init -b main` se ainda não houver repo; remote e `git push -u origin main`.
- [ ] GitHub → Release: tag `v1.0`, título, descrição = seção `[1.0.0]` do `CHANGELOG.md`, anexar o zip; **não** marcar "pre-release" (é a 1.0).
- [ ] Aviso no release: em lobby privado todos (principalmente o host) precisam do mesmo pacote; projeto de fã não afiliado; créditos (MelonLoader, Harmony, LavaGang/PortableDotnet).
- [ ] `release\` continua fora do git (zip vai só como asset da Release).

## 8. Pós-release

- [ ] Confirmar o link do zip na página de Releases abrindo-o numa aba anônima.
- [ ] Avisar o amigo/usuários com o link da Release e o aviso do host.
- [ ] Abrir a seção `[Não lançado]` no `CHANGELOG.md` para a próxima leva.
- [ ] Guardar o `Latest.log` da verificação final e o hash do zip liberado.
