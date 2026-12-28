# Prompt para o ChatGPT — ícone 18 "Flaming Dash" (Anna / BAPBAP)

## O que eu quero

O ícone do augment **18 – "Flaming Dash"** (Anna, BAPBAP). Descrição oficial no jogo:
*"Your Tactical Ability leaves behind a trail of fire dealing 100 Damage every 0,5s."*.

A ideia é a que eu tive olhando o ícone da habilidade de Espaço (**"CYA!"**), que é a base visual:
o CYA! já é uma seta de dash com um rastro de velocidade atrás — só falta esse rastro virar fogo.

- **Base (arte nativa do jogo):** o ícone da habilidade de Espaço **"CYA!"** — um dash horizontal: uma seta grossa apontando para a direita, em turquesa com miolo quase-branco, e três riscos de velocidade (caudas) saindo atrás, à esquerda.
- **A mudança:** os riscos de velocidade atrás da seta viram um rastro de fogo: línguas de chama turquesa com miolo quase-branco, pontas vermelhas e faíscas soltas.
- **Estilo:** o mesmo traço chapado dos ícones nativos do Anna (3 cores: `#12F3E5` (turquesa), `#D6FFF7` (quase-branco) e `#EC063C` (vermelho)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Tactical Ability* é o **Espaço** ("CYA!") e *Movement Ability* é como alguns textos chamam esse mesmo dash. O augment 18 cita a Tactical Ability e a base visual é o Espaço — **o cartão do Espaço ("CYA!")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Anna.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Anna no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"CYA!"** está destacado com o selo **"BASE DE #18"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Anna_Space_CYA.png` | Opcional. A arte nativa do "CYA!" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Anna.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Anna — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Run N' Gun** — *Fire 4 small bullets, each dealing damage.* · **Q · Eat Lead** — *Fire 3 big bullets at once, each dealing damage. Resets CYA! on hit.* · **Espaço · CYA!** — *Perform a quick dash.* · **E · Bullet Hell** — *Spin and shoot everything around you, dealing damage. Applies Slow on hit.*
- **Augments do Anna no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Anna (parte de baixo):** está lá o cartão **#18 Flaming Dash** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#12F3E5` (turquesa), `#D6FFF7` (quase-branco) e `#EC063C` (vermelho), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Anna, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de fogo ou de chama, não invente um dash novo e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Anna chamado "Flaming Dash" (ID 18). Descrição oficial dele no jogo: "Your Tactical Ability leaves behind a trail of fire dealing 100 Damage every 0,5s."

A BASE VISUAL é o ícone da habilidade de Espaço "CYA!" (Habilidade Tática: "Perform a quick dash."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": um dash horizontal: uma seta grossa apontando para a direita, em turquesa com miolo quase-branco, e três riscos de velocidade (caudas) saindo atrás, à esquerda. A seta do CYA! (a seta turquesa com miolo quase-branco e os três riscos de velocidade atrás) tem que continuar sendo imediatamente reconhecida como o ícone do "CYA!" da folha.

A minha ideia é que o CYA! já é uma seta de dash com um rastro de velocidade atrás — só falta esse rastro virar fogo. — então transforme-o em um dash que deixa um rastro de fogo para trás:
- A seta do CYA! continua sendo o corpo do dash, apontando para a direita e idêntica à da folha (turquesa com miolo quase-branco).
- Atrás dela (à esquerda), os riscos de velocidade viram um RASTRO DE FOGO: 2 a 3 línguas de chama estilizadas em turquesa #12F3E5 e quase-branco #D6FFF7, com as pontas em vermelho #EC063C.
- Algumas faíscas vermelhas pequenas (gotas ou chamas curtas) soltas ao longo do rastro.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Anna, chapadas: turquesa #12F3E5 (massa), quase-branco #D6FFF7 (contraste) e vermelho #EC063C (só em acentos pequenos: pontas de chama, faíscas). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Anna na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de um dash deixando um rastro de fogo:
- A (cima-esquerda): seta do CYA! fiel + três línguas de fogo saindo atrás (uma maior no meio, duas menores), com as pontas vermelhas e faíscas soltas.
- B (cima-direita): seta do CYA! fiel + o rastro vira uma única cauda de fogo longa, em fita ondulada, atravessando o quadro para trás.
- C (baixo-esquerda): seta do CYA! fiel + três pequenas chamas alinhadas para trás, diminuindo de tamanho, como um rastro de fogo deixado no caminho, com faíscas.
- D (baixo-direita): a sua melhor interpretação de "um dash deixando um rastro de fogo" mantendo a seta do CYA! como base.

Capriche no acabamento: bordas limpas, curvas suaves, pontas bem desenhadas, equilíbrio entre as cores. O resultado tem que parecer um ícone oficial do jogo, não um desenho amador.
```

---

## PROMPT 2 — refinar a variação escolhida (ícone único, fundo transparente)

Use depois de escolher a letra (A, B, C ou D). Troque o `X` pela letra escolhida.

```text
Perfeito. Agora gere SOMENTE a variação X, como um único ícone:
- Imagem quadrada 1024x1024, PNG com FUNDO TRANSPARENTE (sem fundo cinza, sem quadrado atrás, sem moldura).
- O ícone centralizado, ocupando cerca de 88% da largura.
- Somente as cores chapadas da paleta de Anna: turquesa #12F3E5 (massa), quase-branco #D6FFF7 (contraste) e vermelho #EC063C (só em acentos pequenos: pontas de chama, faíscas). Sem gradiente, sem sombra, sem contorno, sem textura, sem 3D.
- Mantenha exatamente a mesma composição e o mesmo traço da variação X, só que maior, mais limpo e centralizado.
- A base tem que continuar igual à do "CYA!" na folha de referência: a seta do dash apontando para a direita, com os três riscos de velocidade atrás.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Anna: turquesa #12F3E5 (massa), quase-branco #D6FFF7 (contraste) e vermelho #EC063C (só em acentos pequenos: pontas de chama, faíscas). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser a seta do CYA! (seta turquesa com miolo quase-branco e três riscos de velocidade atrás) do "CYA!" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): a seta grossa turquesa com miolo quase-branco e os três riscos de velocidade saindo atrás. Não redesenhe a seta de outro jeito e não o substitua por um dash genérico.
- Deixe o rastro de fogo (as línguas de chama com pontas vermelhas e as faíscas) maior e mais evidente atrás da seta.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é a seta do CYA! (o do selo "BASE DO ÍCONE" na folha), e não um dash genérico?
- [ ] Tem um rastro de fogo visível atrás do dash (línguas de chama e faíscas)?
- [ ] Só as cores da paleta de Anna (`#12F3E5` (turquesa), `#D6FFF7` (quase-branco) e `#EC063C` (vermelho)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `18` depois que você aprovar.
