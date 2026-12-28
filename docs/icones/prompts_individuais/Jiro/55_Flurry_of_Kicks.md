# Prompt para o ChatGPT — ícone 55 "Flurry of Kicks" (Jiro / BAPBAP)

## O que eu quero

O ícone do augment **55 – "Flurry of Kicks"** (Jiro, BAPBAP). Descrição oficial no jogo:
*"On hit with your Basic Attack, gain 30% Attack Speed. Resets after not attacking for 3 seconds."*.

A ideia é a que eu tive olhando o ícone da habilidade de LMB (**"Chop-Kicks"**), que é a base visual:
o Chop-Kicks é um chute único com um rastro de velocidade — o augment dá velocidade de ataque a cada acerto; a ideia é multiplicar o chute numa enxurrada de chutes rápidos, com setas de velocidade.

- **Base (arte nativa do jogo):** o ícone da habilidade de LMB **"Chop-Kicks"** — um chute reto: um bloco azul horizontal com uma ponta/rastro cinza-claro saindo para a esquerda (como fumaça de velocidade), parecendo uma perna chutando para a direita.
- **A mudança:** o chute azul do Chop-Kicks repetido três vezes em sequência (em alturas diferentes), com duas setas de velocidade curvas para cima e faíscas cinza-claras.
- **Estilo:** o mesmo traço chapado dos ícones nativos do Jiro (2 cores: `#2396FF` (azul) e `#D6DCED` (cinza-claro)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Primary Attack* é o **LMB** ("Chop-Kicks"). O augment 55 cita o Basic Attack — **o cartão do LMB ("Chop-Kicks")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Jiro.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Jiro no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Chop-Kicks"** está destacado com o selo **"BASE DE #55"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Jiro_Lmb_Chop_Kicks.png` | Opcional. A arte nativa do "Chop-Kicks" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Jiro.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Jiro — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Chop-Kicks** — *Perform a two-hit combo: a powerful kick dealing damage, then two fast kicks dealing damage.* · **Q · Broth Blast** — *Perform a jump kick, dealing damage and inflicting Stun for a short time.* · **Espaço · Miso Dash** — *Dash in a direction dealing damage to targets hit.* · **E · Express Delivery** — *Deliver a spinning kick in a cone, dealing damage and applying Push to targets.*
- **Augments do Jiro no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Jiro (parte de baixo):** está lá o cartão **#55 Flurry of Kicks** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#2396FF` (azul) e `#D6DCED` (cinza-claro), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Jiro, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de chute ou de velocidade, não invente um chute novo e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Jiro chamado "Flurry of Kicks" (ID 55). Descrição oficial dele no jogo: "On hit with your Basic Attack, gain 30% Attack Speed. Resets after not attacking for 3 seconds."

A BASE VISUAL é o ícone da habilidade de LMB "Chop-Kicks" (Ataque Básico: "Perform a two-hit combo: a powerful kick dealing damage, then two fast kicks dealing damage."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": um chute reto: um bloco azul horizontal com uma ponta/rastro cinza-claro saindo para a esquerda (como fumaça de velocidade), parecendo uma perna chutando para a direita. O chute do Chop-Kicks (bloco azul com o rastro cinza-claro saindo para a esquerda) tem que continuar sendo imediatamente reconhecido como o ícone do "Chop-Kicks" da folha.

A minha ideia é que o Chop-Kicks é um chute único com um rastro de velocidade — o augment dá velocidade de ataque a cada acerto; a ideia é multiplicar o chute numa enxurrada de chutes rápidos, com setas de velocidade. — então transforme-o em uma enxurrada de chutes rápidos do Chop-Kicks com setas de velocidade de ataque:
- O chute do Chop-Kicks continua fiel à folha: o bloco azul #2396FF com a ponta/rastro cinza-claro #D6DCED saindo para a esquerda.
- Repita o chute 3 vezes, deslocado em alturas diferentes (como quadros de um mesmo chute em sequência), para dar a sensação de enxurrada.
- Duas SETAS DE VELOCIDADE curvas (cinza-claro, apontando para cima) ao lado dos chutes, mais 2 ou 3 faíscas curtas.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Jiro, chapadas: azul #2396FF (massa) e cinza-claro #D6DCED (contraste). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Jiro na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de uma enxurrada de chutes rápidos:
- A (cima-esquerda): três chutes do Chop-Kicks empilhados na diagonal (de baixo para cima), cada um um pouco maior, com duas setas de velocidade para cima à direita.
- B (cima-direita): um chute do Chop-Kicks grande no centro + dois menores atrás/à direita, com setas de velocidade saindo em leque.
- C (baixo-esquerda): o chute do Chop-Kicks fiel com 3 rastros cinza-claros paralelos atrás e 3 setas de velocidade para cima.
- D (baixo-direita): a sua melhor interpretação de "uma enxurrada de chutes rápidos" mantendo o chute do Chop-Kicks como base.

Capriche no acabamento: bordas limpas, curvas suaves, pontas bem desenhadas, equilíbrio entre as cores. O resultado tem que parecer um ícone oficial do jogo, não um desenho amador.
```

---

## PROMPT 2 — refinar a variação escolhida (ícone único, fundo transparente)

Use depois de escolher a letra (A, B, C ou D). Troque o `X` pela letra escolhida.

```text
Perfeito. Agora gere SOMENTE a variação X, como um único ícone:
- Imagem quadrada 1024x1024, PNG com FUNDO TRANSPARENTE (sem fundo cinza, sem quadrado atrás, sem moldura).
- O ícone centralizado, ocupando cerca de 88% da largura.
- Somente as cores chapadas da paleta de Jiro: azul #2396FF (massa) e cinza-claro #D6DCED (contraste). Sem gradiente, sem sombra, sem contorno, sem textura, sem 3D.
- Mantenha exatamente a mesma composição e o mesmo traço da variação X, só que maior, mais limpo e centralizado.
- A base tem que continuar igual à do "Chop-Kicks" na folha de referência: o chute/bloco azul com a ponta/rastro cinza-claro saindo para a esquerda.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Jiro: azul #2396FF (massa) e cinza-claro #D6DCED (contraste). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o chute do Chop-Kicks (bloco azul com o rastro cinza-claro saindo para a esquerda) do "Chop-Kicks" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): o bloco azul com a ponta/rastro cinza-claro saindo para a esquerda. Não redesenhe o chute de outro jeito e não o substitua por um chute genérico.
- Deixe as setas de velocidade bem grandes e os três chutes em sequência bem separados.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é o chute do Chop-Kicks (o do selo "BASE DO ÍCONE" na folha), e não um chute genérico?
- [ ] Tem vários chutes em sequência e setas de velocidade (velocidade de ataque)?
- [ ] Só as cores da paleta de Jiro (`#2396FF` (azul) e `#D6DCED` (cinza-claro)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `55` depois que você aprovar.
