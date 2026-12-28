# Prompt para o ChatGPT — ícone 140 "Ultimate Clone" (Teevee / BAPBAP)

## O que eu quero

O ícone do augment **140 – "Ultimate Clone"** (Teevee, BAPBAP). Descrição oficial no jogo:
*"Your Ultimate clone does extra damage and has increased duration."*.

A ideia é a que eu tive olhando o ícone da habilidade de E (**"memcpy"**), que é a base visual:
o memcpy já é um clone do Teevee — o augment deixa esse clone mais forte e durar mais; a ideia é o bonequinho do memcpy maior, com uma aura de dano (chamas/estrelas em volta) e um brilho de duração (ampulheta ou seta circular)

- **Base (arte nativa do jogo):** o ícone da habilidade de E **"memcpy"** — o bonequinho do memcpy: um humanoide branco-menta #F4FFFF de chapéu pontudo, com os braços abertos, sozinho (o ícone nativo tem cara de pixel, mas o redesenho é chapado: formas lisas, sem pixel art).
- **A mudança:** o bonequinho do memcpy fiel, ampliado e mais imponente, com uma aura de dano em volta (estrelas de 4 pontas vermelhas e azuis) e uma seta circular de duração (ou ampulheta) ao lado
- **Estilo:** o mesmo traço chapado dos ícones nativos do Teevee (4 cores: `#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Ultimate Ability* é o **E** ("memcpy"). O augment 140 fala do Ultimate clone — **o cartão do E ("memcpy")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Teevee.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Teevee no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"memcpy"** está destacado com o selo **"BASE DE #140"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Teevee_E_memcpy.png` | Opcional. A arte nativa do "memcpy" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Teevee.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Teevee — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Hello World** — *Shoot out a digital wave, dealing damage. Clones also attack.* · **Q · Raycast** — *Shoot out a beam, dealing damage and applying Slow on hit. Clones also copy the ability.* · **Espaço · Ctrl+C & Ctrl+V** — *Teleport to a location and create a clone at your original position. Recast to swap positions with your clone.* · **E · memcpy** — *Create a clone at a location. Recast to swap positions with your clone.*
- **Augments do Teevee no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Teevee (parte de baixo):** está lá o cartão **#140 Ultimate Clone** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Teevee, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de robô ou de aura, não invente um personagem novo e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Teevee chamado "Ultimate Clone" (ID 140). Descrição oficial dele no jogo: "Your Ultimate clone does extra damage and has increased duration."

A BASE VISUAL é o ícone da habilidade de E "memcpy" (Habilidade Ultimate: "Create a clone at a location. Recast to swap positions with your clone."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": o bonequinho do memcpy: um humanoide branco-menta #F4FFFF de chapéu pontudo, com os braços abertos, sozinho (o ícone nativo tem cara de pixel, mas o redesenho é chapado: formas lisas, sem pixel art). O bonequinho do memcpy (humanoide branco-menta de chapéu) tem que continuar sendo imediatamente reconhecido como o ícone do "memcpy" da folha.

A minha ideia é que o memcpy já é um clone do Teevee — o augment deixa esse clone mais forte e durar mais; a ideia é o bonequinho do memcpy maior, com uma aura de dano (chamas/estrelas em volta) e um brilho de duração (ampulheta ou seta circular) — então transforme-o em o clone do memcpy maior e mais forte, cercado por uma aura de dano e duração:
- O bonequinho do memcpy continua fiel à folha: o humanoide branco-menta #F4FFFF de chapéu, redesenhado com formas lisas (sem pixel art), agora MAIOR e mais imponente no centro do quadro.
- Em volta dele, uma AURA DE DANO: 3 ou 4 estrelas de 4 pontas (vermelho #EC063C e azul #3CA1FC) e faíscas curtas, como um poder extra.
- Ao lado do clone, uma SETA CIRCULAR (quase um círculo completo, verde-menta) ou uma ampulheta simples, indicando que ele também dura mais.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Teevee, chapadas: verde-menta #B4FFD3, branco-menta #F4FFFF, vermelho #EC063C e azul #3CA1FC (cada forma num bloco sólido). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Teevee na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de um clone maior, com aura de dano e duração:
- A (cima-esquerda): o bonequinho do memcpy ampliado no centro + 4 estrelas de 4 pontas vermelhas e azuis em volta (aura de dano) + uma seta circular verde-menta ao lado.
- B (cima-direita): o bonequinho do memcpy grande, com uma auréola de raios em volta da cabeça e uma ampulheta grande (verde-menta com areia azul) no canto.
- C (baixo-esquerda): o bonequinho do memcpy com uma cópia fantasma atrás dele (o clone crescendo) e 3 estrelas de dano em volta.
- D (baixo-direita): a sua melhor interpretação de "um clone maior, com aura de dano e duração" mantendo o bonequinho do memcpy como base.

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
- A base tem que continuar igual à do "memcpy" na folha de referência: o humanoide branco-menta de chapéu pontudo, com os braços abertos.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Teevee: verde-menta #B4FFD3, branco-menta #F4FFFF, vermelho #EC063C e azul #3CA1FC (cada forma num bloco sólido). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o bonequinho do memcpy (humanoide branco-menta de chapéu pontudo) do "memcpy" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): o humanoide branco-menta #F4FFFF de chapéu pontudo, com os braços abertos. Não redesenhe o bonequinho de outro jeito e não o substitua por um robô genérico.
- Deixe o clone visivelmente maior, com a aura de dano (estrelas) e a seta circular (ou ampulheta) de duração bem evidentes.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é o bonequinho do memcpy (o do selo "BASE DO ÍCONE" na folha), e não um robô genérico?
- [ ] O clone está maior, com aura de dano (estrelas) e uma marca de duração (seta circular ou ampulheta)?
- [ ] Só as cores da paleta de Teevee (`#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `140` depois que você aprovar.
