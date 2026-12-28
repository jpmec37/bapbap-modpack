# Prompt para o ChatGPT — ícone 103 "Big Boom" (Sashimi / BAPBAP)

## O que eu quero

O ícone do augment **103 – "Big Boom"** (Sashimi, BAPBAP). Descrição oficial no jogo:
*"Your Basic Attack combo finisher is bigger and slows."*.

A ideia é a que eu tive olhando o ícone da habilidade de LMB (**"Chop Chop"**), que é a base visual:
o Chop Chop é um combo de socos que termina com uma pancada no chão — o augment deixa o golpe finalizador MAIOR e com Slow; a ideia é o golpe gigante descendo com uma explosão de impacto e o símbolo de lentidão.

- **Base (arte nativa do jogo):** o ícone da habilidade de LMB **"Chop Chop"** — um golpe em arco: um crescente azul-claro (o corte) curvando de cima para a direita, com um bloco rosa (o corpo do golpe) embaixo à esquerda.
- **A mudança:** o golpe do Chop Chop ampliado no centro, uma explosão de impacto em estrela embaixo (rosa com miolo azul-claro e acento vinho) e um caracol pequeno de Slow num canto.
- **Estilo:** o mesmo traço chapado dos ícones nativos do Sashimi (3 cores: `#FF499E` (rosa), `#AAE7F4` (azul-claro) e `#BA3D79` (vinho-rosa)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Primary Attack* é o **LMB** ("Chop Chop"). O augment 103 cita o combo finisher do Basic Attack — **o cartão do LMB ("Chop Chop")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Sashimi.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Sashimi no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Chop Chop"** está destacado com o selo **"BASE DE #103"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Sashimi_Lmb_Chop_Chop.png` | Opcional. A arte nativa do "Chop Chop" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Sashimi.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Sashimi — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Chop Chop** — *Punch for a 3-hit combo, dealing damage. On the third hit, smash the ground dealing extra damage.* · **Q · Ginger Aftertaste** — *Clap enemies in front of you, dealing damage and inflicting Stun and Weaken.* · **Espaço · Sushi Roll** — *Charge a dash, dealing damage and applying Slow to targets along the way.* · **E · Tempura Shock** — *Jump and slam into an area, dealing damage to opponents and applying Knock Up. Shields allies and yourself.*
- **Augments do Sashimi no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Sashimi (parte de baixo):** está lá o cartão **#103 Big Boom** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#FF499E` (rosa), `#AAE7F4` (azul-claro) e `#BA3D79` (vinho-rosa), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Sashimi, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de explosão, não invente uma explosão nova e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Sashimi chamado "Big Boom" (ID 103). Descrição oficial dele no jogo: "Your Basic Attack combo finisher is bigger and slows."

A BASE VISUAL é o ícone da habilidade de LMB "Chop Chop" (Ataque Básico: "Punch for a 3-hit combo, dealing damage. On the third hit, smash the ground dealing extra damage."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": um golpe em arco: um crescente azul-claro (o corte) curvando de cima para a direita, com um bloco rosa (o corpo do golpe) embaixo à esquerda. O golpe do Chop Chop (crescente azul-claro com o bloco rosa) tem que continuar sendo imediatamente reconhecido como o ícone do "Chop Chop" da folha.

A minha ideia é que o Chop Chop é um combo de socos que termina com uma pancada no chão — o augment deixa o golpe finalizador MAIOR e com Slow; a ideia é o golpe gigante descendo com uma explosão de impacto e o símbolo de lentidão. — então transforme-o em o soco finalizador gigante, com uma explosão de impacto e efeito de Slow (lentidão):
- A base é o golpe do Chop Chop fiel à folha: o crescente azul-claro #AAE7F4 com o bloco rosa #FF499E, agora bem maior no centro do quadro.
- Embaixo do golpe, uma EXPLOSÃO DE IMPACTO (estrela de 6 a 8 pontas, rosa com miolo azul-claro e acento vinho-rosa #BA3D79) — a pancada no chão.
- Num canto, o símbolo de SLOW (lentidão): um caracol simples (casco em espiral azul-claro, corpo rosa), em bloco sólido.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Sashimi, chapadas: rosa #FF499E (massa), azul-claro #AAE7F4 (contraste) e vinho-rosa #BA3D79 (só em acentos pequenos). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Sashimi na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de um soco finalizador gigante com impacto e lentidão:
- A (cima-esquerda): o golpe do Chop Chop ampliado no centro + explosão de impacto em estrela embaixo + caracol pequeno de Slow no canto superior direito.
- B (cima-direita): o crescente do Chop Chop descendo com um punho rosa grande no meio + estrelas de impacto e ondas de choque curtas em volta + uma ampulheta azul-clara pequena no canto.
- C (baixo-esquerda): o golpe do Chop Chop fiel, com 3 anéis de impacto concêntricos (onda de choque) saindo da base do soco + o caracol de Slow em cima.
- D (baixo-direita): a sua melhor interpretação de "um soco finalizador gigante com impacto e lentidão" mantendo o golpe do Chop Chop como base.

Capriche no acabamento: bordas limpas, curvas suaves, pontas bem desenhadas, equilíbrio entre as cores. O resultado tem que parecer um ícone oficial do jogo, não um desenho amador.
```

---

## PROMPT 2 — refinar a variação escolhida (ícone único, fundo transparente)

Use depois de escolher a letra (A, B, C ou D). Troque o `X` pela letra escolhida.

```text
Perfeito. Agora gere SOMENTE a variação X, como um único ícone:
- Imagem quadrada 1024x1024, PNG com FUNDO TRANSPARENTE (sem fundo cinza, sem quadrado atrás, sem moldura).
- O ícone centralizado, ocupando cerca de 88% da largura.
- Somente as cores chapadas da paleta de Sashimi: rosa #FF499E (massa), azul-claro #AAE7F4 (contraste) e vinho-rosa #BA3D79 (só em acentos pequenos). Sem gradiente, sem sombra, sem contorno, sem textura, sem 3D.
- Mantenha exatamente a mesma composição e o mesmo traço da variação X, só que maior, mais limpo e centralizado.
- A base tem que continuar igual à do "Chop Chop" na folha de referência: o corte em crescente azul-claro com o bloco rosa.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Sashimi: rosa #FF499E (massa), azul-claro #AAE7F4 (contraste) e vinho-rosa #BA3D79 (só em acentos pequenos). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o golpe do Chop Chop (crescente azul-claro com o bloco rosa) do "Chop Chop" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): o crescente azul-claro com o bloco rosa (o golpe do Chop Chop). Não redesenhe o golpe de outro jeito e não o substitua por uma explosão genérica.
- Deixe a explosão de impacto e o caracol de Slow bem visíveis, e o golpe maior que o normal.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é o golpe do Chop Chop (o do selo "BASE DO ÍCONE" na folha), e não uma explosão genérica?
- [ ] O golpe está maior, com uma explosão de impacto e o símbolo de lentidão (caracol ou ampulheta)?
- [ ] Só as cores da paleta de Sashimi (`#FF499E` (rosa), `#AAE7F4` (azul-claro) e `#BA3D79` (vinho-rosa)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `103` depois que você aprovar.
