# prompts_secretos — ícones dos augments secretos (1 pasta por personagem)

Cada pasta tem 2 arquivos:
- `0_referencia_<Char>.png` — **folha de referência para anexar no ChatGPT**: personagem + paleta, habilidades nativas (LMB, Q, Espaço, E), augments ativos (só estilo) e os augments secretos que devem virar ícone (id, nome, efeito oficial em EN, arte base, ideia visual e o ícone "atual no jogo", que é só referência).
- `PROMPT_<Char>.md` — prompts prontos em PT-BR: **Prompt 1** = uma imagem só com todos os secretos do personagem (1 linha por augment × 4 colunas A–D), **Prompt 2** = a variação escolhida sozinha (1024×1024, fundo transparente), **Prompt 3** = correções.

São **33 augments secretos** em **11 personagens** (Chuck, Eve, Kat e Rocky não têm secretos). O total de imagens a gerar é 11 (uma folha de variações por personagem) + 1 imagem final por augment que você quiser aproveitar.

## Índice
| Personagem | Secretos | Ids (ordem das linhas) | Formato da imagem do Prompt 1 | Arquivos |
|---|---|---|---|---|
| [Kitsu](Kitsu/PROMPT_Kitsu.md) | 1 | 83 | 2×2 (1 augment × 4 variações) | `0_referencia_Kitsu.png` + `PROMPT_Kitsu.md` |
| [Anna](Anna/PROMPT_Anna.md) | 2 | 18, 393 | 4×2 (2 augments × 4 variações) | `0_referencia_Anna.png` + `PROMPT_Anna.md` |
| [Sashimi](Sashimi/PROMPT_Sashimi.md) | 3 | 103, 105, 107 | 4×3 (3 augments × 4 variações) | `0_referencia_Sashimi.png` + `PROMPT_Sashimi.md` |
| [Kiddo](Kiddo/PROMPT_Kiddo.md) | 1 | 69 | 2×2 (1 augment × 4 variações) | `0_referencia_Kiddo.png` + `PROMPT_Kiddo.md` |
| [Zook](Zook/PROMPT_Zook.md) | 5 | 142, 144, 145, 150, 403 | 4×5 (5 augments × 4 variações) | `0_referencia_Zook.png` + `PROMPT_Zook.md` |
| [Skinny](Skinny/PROMPT_Skinny.md) | 2 | 115, 118 | 4×2 (2 augments × 4 variações) | `0_referencia_Skinny.png` + `PROMPT_Skinny.md` |
| [Froggy](Froggy/PROMPT_Froggy.md) | 2 | 47, 49 | 4×2 (2 augments × 4 variações) | `0_referencia_Froggy.png` + `PROMPT_Froggy.md` |
| [Teevee](Teevee/PROMPT_Teevee.md) | 6 | 131, 133, 135, 136, 139, 140 | 4×6 (6 augments × 4 variações) | `0_referencia_Teevee.png` + `PROMPT_Teevee.md` |
| [Sofia](Sofia/PROMPT_Sofia.md) | 4 | 124, 128, 129, 401 | 4×4 (4 augments × 4 variações) | `0_referencia_Sofia.png` + `PROMPT_Sofia.md` |
| [Jiro](Jiro/PROMPT_Jiro.md) | 2 | 54, 55 | 4×2 (2 augments × 4 variações) | `0_referencia_Jiro.png` + `PROMPT_Jiro.md` |
| [Bishop](Bishop/PROMPT_Bishop.md) | 5 | 23, 27, 394, 395, 396 | 4×5 (5 augments × 4 variações) | `0_referencia_Bishop.png` + `PROMPT_Bishop.md` |

## Como usar (resumo)
1. Escolha um personagem e abra a pasta dele.
2. No ChatGPT, anexe `0_referencia_<Char>.png`, selecione a proporção indicada e cole o **Prompt 1** do `PROMPT_<Char>.md`.
3. Escolha a variação (A–D) de cada augment e use o **Prompt 2** para gerar o ícone escolhido sozinho, em 1024×1024 com fundo transparente. O **Prompt 3** serve para pedir correções.
4. Me mande os PNGs. Eu recorto cada ícone, limpo as bordas, padronizo em 256×256 e mostro o antes/depois — **só aplico no jogo depois da sua confirmação**. Nada foi alterado no jogo.

## Regras que valem para todos
- **Uma imagem por personagem**: 1 linha por augment secreto, na mesma ordem da seção "AUGMENTS SECRETOS" da folha, e 4 colunas de variações (A–D). Para personagem com 1 só secreto (Kitsu e Kiddo), a grade é 2×2 (A, B em cima; C, D embaixo).
- **Fundo `#343846` liso**, sem texto, letras, números, molduras ou grade — assim eu consigo recortar cada célula.
- **Paleta do próprio personagem** (cada um tem a sua; nada de vermelho/dourado do Kiddo fora do Kiddo), imitando o traço dos ícones nativos daquela folha: **cor chapada, sem contorno preto/escuro, sem degradê nem sombreamento 3D, sem glow/halo vazando para fora do ícone**, poucas formas grandes.
- **Sempre em conversa nova**: anexe só a folha de referência. Não anexe gerações antigas como referência (o modelo copia o estilo delas) e, se um resultado sair com contorno escuro ou cor fora da paleta, corrija com o Prompt 3 ou gere de novo.
- **Arte base**: cada ícone parte da habilidade indicada na coluna "Arte base" e acrescenta o elemento visual do efeito. O quadradinho "atual no jogo" é apenas o que está instalado hoje — não é para copiar.
- **Textos**: nomes e efeitos dos augments vêm das strings oficiais do jogo; os nomes das habilidades também. Números de dano/recarga mudam com o patch, por isso a folha descreve só o efeito.
- **Kiddo #69**: o efeito fala da Habilidade Secundária (Q, It's Lit), mas a arte base do ícone é o redemoinho da Habilidade Tática (Espaço, Flame on) — está destacado na folha do Kiddo.
- **Sofia #123 (Combustion)** aparece na folha como augment ativo, só para contexto: não é secreto e não entra na geração.