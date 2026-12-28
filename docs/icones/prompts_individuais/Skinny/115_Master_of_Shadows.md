# Prompt para o ChatGPT — ícone 115 "Master of Shadows" (Skinny / BAPBAP)

## O que eu quero

O ícone do augment **115 – "Master of Shadows"** (Skinny, BAPBAP). Descrição oficial no jogo:
*"At the start of each round and on kill go invisible."*.

A ideia é a que eu tive olhando o ícone da habilidade de Espaço (**"Shadow Walk"**), que é a base visual:
o Shadow Walk já é uma criatura sombria com olhos brilhantes — o augment te deixa invisível no começo da rodada e a cada abate; a ideia é a silhueta se desmanchando nas sombras, com só os olhos brilhando.

- **Base (arte nativa do jogo):** o ícone da habilidade de Espaço **"Shadow Walk"** — um par de olhos brilhantes: duas marcas ciano-claras em forma de chama/folha com pupilas azuis, dentro de uma silhueta ciano com chifres e pontas (como uma criatura das sombras espiando), com duas linguinhas de fogo em cima.
- **A mudança:** os olhos ciano do Shadow Walk fiéis e grandes no centro, com a silhueta em volta se desmanchando para os lados em 2 ou 3 fitas/fiapos de sombra azul e gotas pequenas.
- **Estilo:** o mesmo traço chapado dos ícones nativos do Skinny (3 cores: `#5C77FF` (azul), `#ADFFFF` (ciano-claro) e `#EC063C` (vermelho)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Tactical Ability* é o **Espaço** ("Shadow Walk"). O augment 115 fala de ficar invisível — **o cartão do Espaço ("Shadow Walk")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Skinny.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Skinny no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Shadow Walk"** está destacado com o selo **"BASE DE #115"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Skinny_Space_Shadow_Walk.png` | Opcional. A arte nativa do "Shadow Walk" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Skinny.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Skinny — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Reap** — *Slash for a 2-hit combo, dealing damage to multiple targets.* · **Q · Claw** — *Slice the ground, dealing damage and inflicting Exposed. If used while Shadow Walk is active, heal for a portion of the damage dealt.* · **Espaço · Shadow Walk** — *Become invisible for a short time, increasing movement speed.* · **E · RIP** — *Dash forward and slash in front of you, dealing damage.*
- **Augments do Skinny no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Skinny (parte de baixo):** está lá o cartão **#115 Master of Shadows** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#5C77FF` (azul), `#ADFFFF` (ciano-claro) e `#EC063C` (vermelho), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Skinny, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de fantasma ou de olhos, não invente uma criatura nova e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Skinny chamado "Master of Shadows" (ID 115). Descrição oficial dele no jogo: "At the start of each round and on kill go invisible."

A BASE VISUAL é o ícone da habilidade de Espaço "Shadow Walk" (Habilidade Tática: "Become invisible for a short time, increasing movement speed."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": um par de olhos brilhantes: duas marcas ciano-claras em forma de chama/folha com pupilas azuis, dentro de uma silhueta ciano com chifres e pontas (como uma criatura das sombras espiando), com duas linguinhas de fogo em cima. O par de olhos brilhantes do Shadow Walk (marcas ciano em forma de chama com pupilas azuis, dentro da silhueta com chifres) tem que continuar sendo imediatamente reconhecido como o ícone do "Shadow Walk" da folha.

A minha ideia é que o Shadow Walk já é uma criatura sombria com olhos brilhantes — o augment te deixa invisível no começo da rodada e a cada abate; a ideia é a silhueta se desmanchando nas sombras, com só os olhos brilhando. — então transforme-o em a silhueta sombria se desfazendo em sombras, com os olhos brilhando (invisibilidade):
- Os dois olhos ciano-claros #ADFFFF com as pupilas azuis do Shadow Walk continuam no centro, grandes e brilhantes, idênticos aos da folha.
- A silhueta ciano em volta dos olhos vira SOMBRA: em vez de um contorno fechado, ela se desmancha para os lados em 2 ou 3 fitas/fiapos azul #5C77FF (formas onduladas), como fumaça que se dissipa.
- Algumas gotas/faíscas azuis pequenas se desprendendo das fitas — a criatura ficando invisível.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Skinny, chapadas: azul #5C77FF (massa), ciano-claro #ADFFFF (contraste) e vermelho #EC063C (só em acento raro). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Skinny na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de uma criatura das sombras invisível, só com os olhos brilhando:
- A (cima-esquerda): os dois olhos ciano fiéis + a silhueta se desmanchando em 3 fitas de sombra azul para os lados e gotas pequenas.
- B (cima-direita): só os dois olhos ciano + os chifres/pontas da silhueta em azul, com o resto do corpo virando fumaça em espiral para baixo.
- C (baixo-esquerda): os olhos ciano dentro de uma mancha oval de sombra azul, com fitas de fumaça saindo pelos cantos, como uma capa esvoaçante.
- D (baixo-direita): a sua melhor interpretação de "uma criatura das sombras invisível, só com os olhos brilhando" mantendo os olhos e a silhueta do Shadow Walk como base.

Capriche no acabamento: bordas limpas, curvas suaves, pontas bem desenhadas, equilíbrio entre as cores. O resultado tem que parecer um ícone oficial do jogo, não um desenho amador.
```

---

## PROMPT 2 — refinar a variação escolhida (ícone único, fundo transparente)

Use depois de escolher a letra (A, B, C ou D). Troque o `X` pela letra escolhida.

```text
Perfeito. Agora gere SOMENTE a variação X, como um único ícone:
- Imagem quadrada 1024x1024, PNG com FUNDO TRANSPARENTE (sem fundo cinza, sem quadrado atrás, sem moldura).
- O ícone centralizado, ocupando cerca de 88% da largura.
- Somente as cores chapadas da paleta de Skinny: azul #5C77FF (massa), ciano-claro #ADFFFF (contraste) e vermelho #EC063C (só em acento raro). Sem gradiente, sem sombra, sem contorno, sem textura, sem 3D.
- Mantenha exatamente a mesma composição e o mesmo traço da variação X, só que maior, mais limpo e centralizado.
- A base tem que continuar igual à do "Shadow Walk" na folha de referência: os dois olhos ciano brilhantes com pupilas azuis dentro da silhueta com chifres e pontas.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Skinny: azul #5C77FF (massa), ciano-claro #ADFFFF (contraste) e vermelho #EC063C (só em acento raro). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o Shadow Walk (os dois olhos ciano brilhantes com pupilas azuis dentro da silhueta com chifres) do "Shadow Walk" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): o par de olhos ciano em forma de chama com pupilas azuis, dentro da silhueta ciano com chifres e pontas. Não redesenhe os olhos/silhueta de outro jeito e não o substitua por um fantasma genérico.
- Deixe as fitas de sombra se desmanchando e os olhos brilhando bem evidentes — a silhueta tem que parecer estar sumindo.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é os olhos/silhueta do Shadow Walk (o do selo "BASE DO ÍCONE" na folha), e não um fantasma genérico?
- [ ] A silhueta está se desmanchando em sombras, com os olhos brilhando (invisibilidade)?
- [ ] Só as cores da paleta de Skinny (`#5C77FF` (azul), `#ADFFFF` (ciano-claro) e `#EC063C` (vermelho)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `115` depois que você aprovar.
