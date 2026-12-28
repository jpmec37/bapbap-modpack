# 05 — Como atualizar o modpack quando o BAPBAP atualizar

> Roteiro para quando a Steam baixar uma versão nova do BAPBAP (hoje o build validado é **0.1.2**, `Assembly-CSharp.dll` de 17/12/2026). Siga na ordem; cada etapa tem um sinal de "passou" e um de "falhou".
>
> Ambiente (PowerShell 5.1): `[Console]::OutputEncoding = [System.Text.Encoding]::UTF8`; `$root = "C:\Users\jpmec\OneDrive\" + [char]0xC1 + "rea de Trabalho\Nova pasta"`; `$repo = "$root\github\bapbap-modpack"`; `$game = "C:\Program Files (x86)\Steam\steamapps\common\BAPBAP"`; `$dotnetRoot = "C:\Users\jpmec\AppData\Local\Temp\opencode\dotnet"`; `$dotnet = "$dotnetRoot\dotnet.exe"`.

---

## 0. Antes de começar (backup e estado)

- [ ] Guarde o zip atual (`release\BAPBAP-Modpack-v1.0-beta.zip`, SHA-256 `3D92051FE94B275413210128A14B1844A7E3D7B604AB1091A9850EC020D22C96`, 645 arquivos/646 entradas, 77,4 MB) — é o **rollback**.
- [ ] Copie `BAPBAP\MelonLoader\Latest.log` para um arquivo à parte (comparar antes/depois).
- [ ] Anote a versão nova do jogo (canto da tela/Steam) e a data/tamanho de `BAPBAP\MelonLoader\Il2CppAssemblies\Assembly-CSharp.dll`.
- [ ] Confirme que `BAPBAP\Mods\` tem só `BAPBAPModpack.dll` (nada de `MoreCustomSettings.dll`, nada de `BAPBAPHpNumbers.dll`).
- [ ] Confira `git -C "$repo" status --short` para saber o que já estava alterado antes de mexer.

---

## 1. Primeiro boot depois do update (deixar o MelonLoader regenerar)

1. Feche o jogo e abra pela Steam **normalmente** (com os mods ainda instalados).
2. O MelonLoader detecta o `GameAssembly.dll`/`unity` novos e **regenera** `MelonLoader\Il2CppAssemblies\`. O primeiro boot demora mais (~20–40 s ou mais). Se o MelonLoader 0.7.3 não for mais compatível, o jogo pode abrir sem mods ou pedir atualização do loader — nesse caso pare e avalie atualizar o MelonLoader (o `.bapbap-melonloader.json` fica marcado como `0.7.2-ci.2388` de propósito, para o BapHub não reinstalar o loader antigo; **não** mexa nisso sem entender).
3. Sinal de que regenerou: data/hora de `Il2CppAssemblies\Assembly-CSharp.dll` mudou.
4. Abra `MelonLoader\Latest.log` e procure `[FiveAugments]` e `[BlackHpNumbers]`:

| Sinal | Significa |
|---|---|
| `Ready (59/59 patch classes applied).` | Todos os patches ainda casam com os métodos. |
| `Ready (N/59 ...)` com N < 59 | Alguma classe falhou: veja as linhas `Patch FAILED: <Classe>: ...`. |
| Nada de `[FiveAugments]` no log | O DLL nem carregou (loader incompatível, `.NET 6` portátil ausente, DLL travado etc.) — ver [06-DIAGNOSTICO.md](06-DIAGNOSTICO.md). |
| `SelfTest PASS: ...` | As tabelas estáticas ainda batem com o catálogo. |
| `SelfTest FAIL (n): ...` | O catálogo do jogo mudou (IDs novos/removidos) — etapa 4. |

---

## 2. Recompilar contra os assemblies novos

As referências do `BAPBAPModpack.csproj` vêm de `$(BapbapDir)\MelonLoader\Il2CppAssemblies\` (e `MelonLoader\net6\*.dll`). Recompile **depois** que o MelonLoader regenerou:

```powershell
$env:DOTNET_ROOT = $dotnetRoot
& $dotnet build "$repo\src\BAPBAPModpack\BAPBAPModpack.csproj" -c Release --nologo -v q
```

- Erro de compilação apontando tipo/membro inexistente = o jogo renomeou/removeu aquilo. Veja qual arquivo/classe e confira o tipo com o metadump (01-LOGICA-BAPBAP §8).
- Erro de compilação em `obj\`/`bin\` antigo: apague as pastas `obj\` e `bin\` de `src\BAPBAPModpack` e recompile.
- **Nunca** contorne um erro de compilação removendo um patch crítico (ex.: sanitização) sem substituí-lo por outro equivalente.

---

## 3. Corrigir patches que falharam (`Patch FAILED`)

Para cada `Patch FAILED: <Classe>: ...`:

1. Identifique o alvo na tabela do §15 de [02-FIVEAUGMENTS.md](02-FIVEAUGMENTS.md#15-tabela-das-59-classes-de-patch-ordem-de-registro) (ou no `[HarmonyPatch(...)]` da classe).
2. Rode o metadump do tipo (`& $dotnet $md $asm <Tipo>`) e veja a nova assinatura/nome.
3. Ajuste o `[HarmonyPatch]`/parâmetros. Lembrete: **não** patchar `AugmentManager.Awake` nem stubs de vtable.
4. Recompile, reinstale, reabra e confirme `Patch OK: <Classe>` e o total `59/59` (ou N/N com patches novos).

Patches mais sensíveis a update (ordem de risco): `UIArenaSettings.AddAugmentCustomizationGrid`, `UITraining.*`, `UIAugments.*`, `UIAugmentElement.*`, `UIHpBar.*` (BlackHpNumbers), métodos dos `PassiveSO`/configs (balance), métodos das subrotinas da Sofia (`123`), `AugmentManager.GetTailoredAugmentPool`/`GetAugmentSelection`/`GetRandAugmentSelection`.

---

## 4. Regenerar o catálogo e as tabelas estáticas

Se `SelfTest FAIL` ou se o dump mostrar mudanças (IDs novos, removidos, `ShowUI` diferente, vaulted a mais/menos):

1. **Dump limpo:** rode o jogo com a variável `FIVEAUGMENTS_DUMP` apontando para um arquivo, **de preferência com só `BAPBAPModpack.dll` em `Mods\`** (para o dump não vir poluído por `HiddenDevArguments`/`PoolRandomizer`):

   ```powershell
   # no mesmo contexto que abre o jogo (ex.: via atalho/linha de comando com a variável definida):
   #   set FIVEAUGMENTS_DUMP=C:\Temp\catalogo_novo.txt
   # e abra o jogo; o arquivo é gravado na primeira UIAugments.Awake.
   ```

   Saída: personagens, pools, árvores, dependências e descrições (formato em `CatalogDump.cs`).
2. **Compare com as tabelas atuais** em `AugmentRules.cs`:
   - `StaticGenericIds` (64 IDs genéricos ativos);
   - `StaticCharIds` (15 chars, 96 IDs live);
   - `HiddenDevIds` (29 IDs `ShowUI=false`);
   - `HiddenDevCharOwner` (`127→9`, `241→2`);
   - `AlwaysBlockedBrokenIds` (`304, 359` — reavalie se o `304` ganhou nome/descrição e se o `359` continua forte demais);
   - `NoDescriptionVaultedIds` (`82, 33, 65, 148, 138, 50` — reavalie cada um: "sem descrição" pode ter mudado);
   - `SingleStackCapIds` (`191, 23, 376, 384`), `RepeatableStatFillerIds` (`375, 377, 378, 379, 381, 382`), `NativeMinorFillerIds` (`389, 390, 391`) — confira se os IDs ainda são os mesmos (Attack Speed, Damage, HP etc.);
   - `OrderedBlockedAfterOwned` (`293→…`, `118→113`, `133↔{135,136}`, `146↔150`) — confira se os IDs-alvo ainda existem e se as incompatibilidades continuam;
   - `DefaultBlockedGoodIds` (vazia — não preencher sem pedido).
3. **Atualize o catálogo de segredos** (`SecretAugmentsModule.SecretCatalog`): IDs que sumiram/ganharam dono novo; mantenha fora os "fora de propósito" (`19, 137, 127, 241, 304, 82/33/65/148/138/50`).
4. **Atualize `docs/AUGMENTS.md`** a partir do dump (contagens no topo: total, ativos `InAll`, genéricos 64, por personagem 96, vaulted 229, hidden 29, secretos 33 — os números mudam se o build mudar).
5. Rode o jogo: `SelfTest PASS` é o critério de aceite. Se falhar, a mensagem diz exatamente `charX:idY[motivo]` — cruze com `CheckAllowedId` (02-FIVEAUGMENTS §4.2) e com a tabela errada.

---

## 5. Revalidar balance, descrições e polimentos

- **Tunes (`AugmentBalancePatches.cs`):** para cada ID em `BalanceTargetIds`, confirme que o config novo ainda tem os mesmos campos/valores (metadump do SO ou log temporário) e que `TuneXX` não está sobrescrevendo algo que o update mudou de sentido. Ajuste os números nos `case` de descrição (`case 94:`, `case 123:`, …).
- **Descrição:** `BalanceConfigGetDescPatch` continua em `PassiveConfiguration.GetDescription()` **sem argumentos** e com corpo real? Se o update mudou a assinatura, o patch falha na etapa 3 — não aponte para a sobrecarga `(int)` (stub).
- **Nerf Sofia `123`:** confirme que `CustomWaitForChargesSubroutine.OnTick` e `CustomConsumeChargeSubroutine.OnEnter` ainda existem e que o comportamento (2 casts, 3 s, mín. 1 s) continua; teste no Training/partida.
- **Stack `377`/`378`:** `StatStackPatch.SingleLevelStackableIds` ainda aponta para SOs de 1 nível? Se o update já tornou empilháveis, o patch vira inofensivo (duplica para 2) — confira `MaxLevel`.
- **Polimentos vaulted (`VaultedAugmentPolish.cs`/`CloneBombAudioFix.cs`):** prefabs, SFX e nomes de subrotinas podem mudar. Os logs `[FiveAugments.Polish] ... failed`/`... error` indicam o que ajustar. Teste visualmente `393`, `118`, `23`, `133`, `136`, `69`, `396`, `403`, `107`.
- **`359` / `UltimateRecastFix`:** continua `AlwaysBlockedBrokenIds {304, 359}`; não reabrir sem decisão explícita.

---

## 6. Revalidar UI (5 cartas, Customize, Training, ícones, HP)

- [ ] **5 cartas:** abrir uma partida privada e confirmar 5 opções; log `augmentChoicesNum 3 -> 5 (...)`.
- [ ] **Layout da fileira:** se as cartas abrirem deslocadas, rode uma vez com `FIVEAUGMENTS_LAYOUT_AUDIT=1` e confira as medidas (o estado transitório de 432 px não pode ser usado para centralizar; `LayoutFix` só centraliza com largura ≥ 1000 px).
- [ ] **Customize Augments:** abrir e conferir no log `Customize grid 'Generic Augments': ids=64, items=64, ... GLG[cell=120x80 sp=5x5 c=Flexible#2 pad=(10,0,22,10)], tileScale=1 (native layout kept, no resize).` e as seções dos personagens com os segredos agrupados.
- [ ] **Training:** dropdown do personagem lista os segredos (`Training dropdown grouped for ...`), adicionar/remover funciona.
- [ ] **Ícones:** `IconOverride loaded 34 PNG(s)` e `IconOverride applied 34 custom icon(s) (total=34/34)`; abrir `UserData\FiveAugments\ICON_AUDIT.txt` e ver se não surgiram ícones ausentes/duplicados novos.
- [ ] **BlackHpNumbers:** `[BlackHpNumbers] Ready (6/6 patches applied).` e números visíveis no treino/partida (barra → vida → nome).
- [ ] **Outros mods:** se o amigo usa `PoolRandomizer`/`HiddenDevArguments`, confirme que os ids de `[HarmonyAfter]` continuam iguais (`com.bapbap.standalone.pool.randomizer`, `com.bapbap.standalone.hidden.dev.arguments`) e que `MoreCustomSettings.dll` não existe em `Mods\`.

---

## 7. Sincronizar DLLs, empacotar e versionar

1. **DLL unificada:** o `empacotar.ps1` compila o projeto `src\BAPBAPModpack` e inclui seu build em `files\Mods\BAPBAPModpack.dll`.
2. **Versão:** suba em todos os lugares (ver [../PUBLICAR.md](../PUBLICAR.md) §4):
   - `src/BAPBAPModpack/BAPBAPModpackMod.cs` → `[assembly: MelonInfo(..., "1.0.0-beta", ...)]` (ex.: `"1.0.0"` quando sair da beta);
   - `installer/LEIA-ME.txt` (cabeçalho e "NOVIDADES DA ...");
   - `installer/INSTALAR.bat` (cabeçalho com a versão);
   - `CHANGELOG.md` (nova seção) e `README.md` (status).
3. **Empacotar:**

   ```powershell
   powershell -ExecutionPolicy Bypass -File "$repo\tools\empacotar.ps1" -Version 1.0-beta-kat -Dotnet "$dotnet"
   ```

   O script compila o projeto unificado em Release e copia o instalador, a DLL, `MelonLoader\{Dependencies,Documentation,net35,net472,net6}` e `version.dll` do jogo, extrai o .NET 6.0.25 portátil (SHA-256 `5C5426532311AC569ACDE59858A2E341648662ECFDC6CF0DE004F6424398C073`) em `files\MelonLoader\Dependencies\dotnet` e gera `release\BAPBAP-Modpack-v<Version>.zip`. `-OutDir` muda o destino; `-DotnetPortableZip` usa um zip já baixado.
4. **Conferir o zip** (sem listar todos os `.dll`):
   - entradas com `\` (ex.: `BAPBAP-Modpack\files\Mods\BAPBAPModpack.dll`, `BAPBAP-Modpack\files\UserData\FiveAugments\Icons\123.png`);
   - 34 PNGs em `files\UserData\FiveAugments\Icons\`;
   - A DLL do zip deve conferir byte a byte com `src\BAPBAPModpack\bin\Release\net6.0\BAPBAPModpack.dll` (compare SHA-256 usando `Get-FileHash`).
   - `release\` é **gitignored** — o zip vai como asset da Release, não para o commit.
5. **Instalar e revalidar:** rode `INSTALAR.bat` , abra o jogo, repita o checklist do §6. Copie o zip também para `Distribuicao\` (fora do repo) para enviar ao amigo.
6. **Git/Release:** só depois de o usuário decidir licença/identidade; `git add -A` (sem commit se ele não pediu); publicação em [../PUBLICAR.md](../PUBLICAR.md) (o GitHub é pela web; **não** há `gh` CLI no ambiente).

---

## 8. Se der errado (rollback)

1. Feche o jogo.
2. Reinstale o zip anterior (o backup do §0) ou copie de volta os DLLs antigos para `BAPBAP\Mods\`.
3. Se o problema for o MelonLoader/Il2CppAssemblies (jogo não abre com mod nenhum), rode `DESINSTALAR.bat` e reinstale o pacote anterior; as assemblies são regeneradas no próximo boot.
4. Registre o que aconteceu no `CHANGELOG.md` (seção `[Não lançado]`) e no `Latest.log` salvo.

---

## 9. Checklist rápido de atualização

- [ ] Backup do zip e do `Latest.log` feitos
- [ ] Primeiro boot pós-update deixou o MelonLoader regenerar `Il2CppAssemblies\`
- [ ] `dotnet build` de `BAPBAPModpack.csproj` sem erro
- [ ] `Patch OK` para todas as classes (`Ready (59/59 ...)` / `(6/6 ...)`)
- [ ] Dump novo (`FIVEAUGMENTS_DUMP`) comparado; tabelas de `AugmentRules.cs` e catálogo de segredos atualizados
- [ ] `SelfTest PASS: live=… (generic=…, chars=15), hidden=…, allowedLivePerChar=[…]`
- [ ] Tunes/descrições/polimentos revalidados
- [ ] 5 cartas, Customize (grade nativa), Training, ícones (34/34), BlackHpNumbers (6/6) conferidos
- [ ] Versão subida em `MelonInfo`, `LEIA-ME.txt`, `INSTALAR.bat`, `CHANGELOG.md`, `README.md`
- [ ] `empacotar.ps1` rodado; DLL do zip = build
- [ ] `git add -A` feito (commit/Release só com decisão do usuário)
