# Prompt para o ChatGPT — ícone 133 "Clone Bomb" (Teevee / BAPBAP)

## O que eu quero

O ícone do augment **133 – "Clone Bomb"** (Teevee, BAPBAP). Descrição oficial no jogo:
*"Your Secondary Ability now places bombs on you and your clone: 350 Damage, 4 radius, 1s delay."*.

A ideia é a que eu tive olhando o ícone da habilidade de Q (**"Raycast"**), que é a base visual:
o Raycast é um feixe grosso de luz — o augment faz esse disparo plantar bombas em você e no clone; a ideia é o feixe do Raycast apontando para uma bomba redonda com o pavio aceso, cercada por um anel de raio de explosão

- **Base (arte nativa do jogo):** o ícone da habilidade de Q **"Raycast"** — um feixe grosso e inclinado: uma barra verde-menta com o miolo branco-menta, como um clarão de luz na diagonal.
- **A mudança:** o feixe do Raycast fiel saindo de cima à esquerda + uma bomba redonda azul com pavio aceso e faísca vermelha no centro + um anel tracejado de raio de explosão em volta + um clone pequeno ao lado
- **Estilo:** o mesmo traço chapado dos ícones nativos do Teevee (4 cores: `#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Secondary Ability* é a **Q** ("Raycast"). O augment cita a Secondary Ability e a base visual é o Q — **o cartão do Q ("Raycast")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Teevee.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Teevee no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Raycast"** está destacado com o selo **"BASE DE #133"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Teevee_Q_Raycast.png` | Opcional. A arte nativa do "Raycast" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Teevee.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Teevee — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Hello World** — *Shoot out a digital wave, dealing damage. Clones also attack.* · **Q · Raycast** — *Shoot out a beam, dealing damage and applying Slow on hit. Clones also copy the ability.* · **Espaço · Ctrl+C & Ctrl+V** — *Teleport to a location and create a clone at your original position. Recast to swap positions with your clone.* · **E · memcpy** — *Create a clone at a location. Recast to swap positions with your clone.*
- **Augments do Teevee no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Teevee (parte de baixo):** está lá o cartão **#133 Clone Bomb** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Teevee, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de bomba, não invente uma bomba nova e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Teevee chamado "Clone Bomb" (ID 133). Descrição oficial dele no jogo: "Your Secondary Ability now places bombs on you and your clone: 350 Damage, 4 radius, 1s delay."

A BASE VISUAL é o ícone da habilidade de Q "Raycast" (Habilidade Secundária: "Shoot out a beam, dealing damage and applying Slow on hit. Clones also copy the ability."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": um feixe grosso e inclinado: uma barra verde-menta com o miolo branco-menta, como um clarão de luz na diagonal. O feixe do Raycast (o feixe do Raycast (barra grossa e inclinada em verde-menta com miolo branco-menta)) tem que continuar sendo imediatamente reconhecido como o ícone do "Raycast" da folha.

A minha ideia é que o Raycast é um feixe grosso de luz — o augment faz esse disparo plantar bombas em você e no clone; a ideia é o feixe do Raycast apontando para uma bomba redonda com o pavio aceso, cercada por um anel de raio de explosão — então transforme-o em o feixe do Raycast plantando uma bomba com pavio aceso e anel de raio de explosão:
- O feixe do Raycast continua fiel à folha, saindo de cima à esquerda: a barra grossa e inclinada em verde-menta #B4FFD3 com miolo branco-menta #F4FFFF.
- O feixe aponta para uma BOMBA redonda no centro: bolinha azul #3CA1FC com um brilho branco-menta e um pavio aceso com faísca vermelha #EC063C.
- Em volta da bomba, um ANEL DE RAIO DE EXPLOSÃO (círculo tracejado grosso em verde-menta) e, ao lado, um clone pequeno (bonequinho verde-menta de chapéu) com a bomba em cima — a bomba também é plantada em você e no clone.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Teevee, chapadas: verde-menta #B4FFD3, branco-menta #F4FFFF, vermelho #EC063C e azul #3CA1FC (cada forma num bloco sólido). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Teevee na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de uma bomba com pavio aceso e anel de explosão:
- A (cima-esquerda): o feixe do Raycast fiel saindo de cima à esquerda + bomba redonda azul com pavio aceso no centro + anel tracejado de raio ao redor + um clone pequeno à direita.
- B (cima-direita): a bomba redonda grande em primeiro plano (pavio aceso com faísca vermelha) + o feixe do Raycast tocando nela + anel de raio e um clone pequeno atrás.
- C (baixo-esquerda): dois clones pequenos (um de cada lado), cada um com uma bomba em cima, e o feixe do Raycast no meio apontando para cima, com 2 anéis de raio.
- D (baixo-direita): a sua melhor interpretação de "uma bomba com pavio aceso e anel de explosão" mantendo o feixe do Raycast como base.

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
- A base tem que continuar igual à do "Raycast" na folha de referência: o feixe grosso e inclinado em verde-menta com miolo branco-menta.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Teevee: verde-menta #B4FFD3, branco-menta #F4FFFF, vermelho #EC063C e azul #3CA1FC (cada forma num bloco sólido). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o feixe do Raycast (barra grossa e inclinada em verde-menta com miolo branco-menta) do "Raycast" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): a barra grossa e inclinada em verde-menta #B4FFD3 com miolo branco-menta #F4FFFF. Não redesenhe o feixe de outro jeito e não o substitua por uma bomba genérica.
- Deixe a bomba (com o pavio aceso) e o anel de raio de explosão bem visíveis, junto com o feixe do Raycast.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é o feixe do Raycast (o do selo "BASE DO ÍCONE" na folha), e não uma bomba genérica?
- [ ] Tem uma bomba com pavio aceso e um anel de raio de explosão, junto com o feixe do Raycast?
- [ ] Só as cores da paleta de Teevee (`#B4FFD3` (verde-menta), `#F4FFFF` (branco-menta), `#EC063C` (vermelho) e `#3CA1FC` (azul)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `133` depois que você aprovar.
