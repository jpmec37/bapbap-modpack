# Prompt para o ChatGPT — ícone 131 "Clone Tether" (Teevee / BAPBAP)

## O que eu quero

O ícone do augment **131 – "Clone Tether"** (Teevee, BAPBAP). Descrição oficial no jogo:
*"Spawn tethers to your clones that deal 75 Damage to enemies."*.

A ideia é a que eu tive olhando o ícone da habilidade de Espaço (**"Ctrl+C & Ctrl+V"**), que é a base visual:
o Ctrl+C & Ctrl+V já é um bonequinho do Teevee (você/clone) — o augment liga você aos clones com cabos de energia que machucam quem encostar; a ideia é dois bonequinhos (você e o clone) ligados por um cabo grosso que solta faíscas de dano

- **Base (arte nativa do jogo):** o ícone da habilidade de Espaço **"Ctrl+C & Ctrl+V"** — o bonequinho do Teevee: um humanoide verde-menta de chapéu pontudo, sozinho (o ícone nativo tem cara de pixel, mas o redesenho é chapado: formas lisas, sem pixel art).
- **A mudança:** o bonequinho do Ctrl+C & Ctrl+V fiel à esquerda + o clone à direita, ligados por um cabo grosso e ondulado de energia (verde-menta com listras branco-menta) com uma estrela de dano no meio
- **Estilo:** o mesmo traço chapado dos ícones nativos do Teevee (4 cores: `#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Tactical Ability* é o **Espaço** ("Ctrl+C & Ctrl+V"). O augment cita o clone/troca — **o cartão do Espaço ("Ctrl+C & Ctrl+V")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Teevee.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Teevee no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Ctrl+C & Ctrl+V"** está destacado com o selo **"BASE DE #131"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Teevee_Space_Ctrl_CV.png` | Opcional. A arte nativa do "Ctrl+C & Ctrl+V" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Teevee.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Teevee — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Hello World** — *Shoot out a digital wave, dealing damage. Clones also attack.* · **Q · Raycast** — *Shoot out a beam, dealing damage and applying Slow on hit. Clones also copy the ability.* · **Espaço · Ctrl+C & Ctrl+V** — *Teleport to a location and create a clone at your original position. Recast to swap positions with your clone.* · **E · memcpy** — *Create a clone at a location. Recast to swap positions with your clone.*
- **Augments do Teevee no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Teevee (parte de baixo):** está lá o cartão **#131 Clone Tether** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Teevee, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de robô ou de cabo, não invente um personagem novo e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Teevee chamado "Clone Tether" (ID 131). Descrição oficial dele no jogo: "Spawn tethers to your clones that deal 75 Damage to enemies."

A BASE VISUAL é o ícone da habilidade de Espaço "Ctrl+C & Ctrl+V" (Habilidade Tática: "Teleport to a location and create a clone at your original position. Recast to swap positions with your clone."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": o bonequinho do Teevee: um humanoide verde-menta de chapéu pontudo, sozinho (o ícone nativo tem cara de pixel, mas o redesenho é chapado: formas lisas, sem pixel art). O bonequinho do Ctrl+C & Ctrl+V (humanoide verde-menta de chapéu) tem que continuar sendo imediatamente reconhecido como o ícone do "Ctrl+C & Ctrl+V" da folha.

A minha ideia é que o Ctrl+C & Ctrl+V já é um bonequinho do Teevee (você/clone) — o augment liga você aos clones com cabos de energia que machucam quem encostar; a ideia é dois bonequinhos (você e o clone) ligados por um cabo grosso que solta faíscas de dano — então transforme-o em dois bonequinhos do Teevee ligados por um cabo de energia que solta faíscas de dano:
- O bonequinho do Ctrl+C & Ctrl+V continua fiel à folha: o humanoide verde-menta #B4FFD3 de chapéu, redesenhado com formas lisas (sem pixel art).
- À direita, um clone igualzinho (o mesmo bonequinho, com uma listra ou detalhe azul #3CA1FC no chapéu para diferenciar de você).
- Ligando os dois, um CABO DE ENERGIA grosso e ondulado (verde-menta com listras branco-menta #F4FFFF) e, no meio dele, 1 estrela de dano (estrela de 4 pontas com acento vermelho #EC063C).

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Teevee, chapadas: verde-menta #B4FFD3, branco-menta #F4FFFF, vermelho #EC063C e azul #3CA1FC (cada forma num bloco sólido). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Teevee na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de dois bonequinhos ligados por um cabo de energia:
- A (cima-esquerda): dois bonequinhos do Ctrl+C & Ctrl+V (você à esquerda, clone à direita) ligados por um cabo de energia ondulado com listras branco-menta, e uma estrela de dano no meio.
- B (cima-direita): um bonequinho grande à esquerda e dois clones menores à direita, cada um ligado a ele por um cabo de energia (dois feixes em leque), com faíscas.
- C (baixo-esquerda): close no cabo de energia: os dois bonequinhos pequenos nos cantos (cima-esquerda e baixo-direita) e o feixe grosso atravessando o quadro na diagonal, com 2 estrelas de dano.
- D (baixo-direita): a sua melhor interpretação de "dois bonequinhos ligados por um cabo de energia" mantendo o bonequinho do Ctrl+C & Ctrl+V como base.

Capriche no acabamento: bordas limpas, curvas suaves, pontas bem desenhadas, equilíbrio entre as cores. O resultado tem que parecer um ícone oficial do jogo, não um desenho amador.
```

---

## PROMPT 2 — refinar a variação escolhida (ícone único, fundo transparente)

Use depois de escolher a letra (A, B, C ou D). Troque o `X` pela letra escolhida.

```text
Perfeito. Agora gere SOMENTE a variação X, como um único ícone:
- Imagem quadrada 1024x1024, PNG com FUNDO TRANSPARENTE (sem fundo cinza, sem quadrado atrás, sem moldura).
- O ícone centralizado, ocupando cerca de 88% da largura.
- Somente as cores chapadas da paleta de Teevee: verde-menta #B4FFD3, branco-menta #F4FFFF, vermelho #EC063C e azul #3CA1FC (cada forma num bloco sólido). Sem gradiente, sem sombra, sem contorno, sem textura, sem 3D.
- Mantenha exatamente a mesma composição e o mesmo traço da variação X, só que maior, mais limpo e centralizado.
- A base tem que continuar igual à do "Ctrl+C & Ctrl+V" na folha de referência: o humanoide verde-menta de chapéu.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Teevee: verde-menta #B4FFD3, branco-menta #F4FFFF, vermelho #EC063C e azul #3CA1FC (cada forma num bloco sólido). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o bonequinho do Ctrl+C & Ctrl+V (humanoide verde-menta de chapéu) do "Ctrl+C & Ctrl+V" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): o humanoide verde-menta #B4FFD3 de chapéu (o bonequinho do Ctrl+C & Ctrl+V). Não redesenhe o bonequinho de outro jeito e não o substitua por um robô genérico.
- Deixe o cabo de energia e a estrela de dano bem visíveis ligando os dois bonequinhos.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é o bonequinho do Ctrl+C & Ctrl+V (o do selo "BASE DO ÍCONE" na folha), e não um robô genérico?
- [ ] Tem dois bonequinhos (você e o clone) ligados por um cabo de energia com faísca/estrela de dano?
- [ ] Só as cores da paleta de Teevee (`#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `131` depois que você aprovar.
