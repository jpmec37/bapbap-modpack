# Prompt para o ChatGPT — ícone 123 "Combustion" (Sofia / BAPBAP)

## O que eu quero

O ícone do augment **123 – "Combustion"** (Sofia, BAPBAP). Descrição oficial no jogo:
*"Your Ultimate Ability (E) costs 1 stack instead of 3, but deals 70% of its Damage."*.

A ideia é a que eu tive olhando o ícone da habilidade de E (**"Flamestrike"**), que é a base visual:
o Flamestrike já é uma espiral de fogo que normalmente precisaria de 3 cargas para ficar completa — o augment deixa o ultimate custar só 1 carga (mas com 70% do dano); a ideia é mostrar o Flamestrike com UMA única chama acesa, em vez de um conjunto de chamas, girando como um projétil

- **Base (arte nativa do jogo):** o ícone da habilidade de E **"Flamestrike"** — uma chama em espiral: um redemoinho vermelho-rosa em forma de C aberto para a esquerda (como uma onda), com pontas de fogo afiadas em cima e embaixo e um fio rosa-claro na borda de dentro, à direita.
- **A mudança:** a espiral do Flamestrike fiel à folha, com uma única língua de chama grande no topo (a carga única), um rastro/arco de lançamento curto saindo dela e 2 ou 3 faíscas de chama soltas
- **Estilo:** o mesmo traço chapado dos ícones nativos do Sofia (3 cores: `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Ultimate Ability (E)* é o **E** ("Flamestrike"). O **#123 Combustion** é o único augment **ativo (não secreto)** entre estes prompts: é a primeira exceção à regra de que só os secretos iam ganhar ícone novo. A base visual é o cartão do **E ("Flamestrike")** — o mesmo marcado com o selo **"BASE DE 124, 128, 129, 401"** na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Sofia.png` | **OBRIGATÓRIA.** Folha única de referência do Sofia (habilidades e augments ativos no jogo, ícones nativos + nome + descrição, paleta e regras de estilo). O cartão **"Flamestrike"** é o marcado com o selo **"BASE DE 124, 128, 129, 401"** = **BASE DO ÍCONE**. O **#123 Combustion** (augment ativo, não secreto) aparece em **"AUGMENTS ATIVOS DE SOFIA"** só com o ícone nativo, como contexto. |
| 1 | `1_base_Sofia_E_Flamestrike.png` | Opcional. A arte nativa do "Flamestrike" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Sofia.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Sofia — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Fire Slash** — *Performs two quick slashes dealing damage, and a third powerful strike dealing extra damage.* · **Q · Reflect Stance** — *Becomes invulnerable and performs Counter. While countering, reflects projectiles and counterattacks melee attacks, inflicting Stun.* · **Espaço · Fiery Dash** — *Dash forward, dealing damage and inflicting Slow to targets. Hitting a target recharges the dash and empowers your next Fire Slash with Burn. Recast up to 3 times.* · **E · Flamestrike** — *Hurl a fiery projectile with your katana, dealing damage and inflicting Slow to targets. Flamestrike is charged by hitting opponents with Fire Slash.*
- **Augments do Sofia no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments ativos do Sofia (seção do meio, "AUGMENTS ATIVOS DE SOFIA"):** está lá o cartão **#123 Combustion** com o ícone nativo — é só contexto (não é secreto). O ícone novo deste prompt não está na folha.
- **Paleta:** somente `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Sofia, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de fogo ou de bola de fogo, não invente uma espiral nova e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment do Sofia chamado "Combustion" (ID 123). Descrição oficial dele no jogo: "Your Ultimate Ability (E) costs 1 stack instead of 3, but deals 70% of its Damage."

A BASE VISUAL é o ícone da habilidade de E "Flamestrike" (Habilidade Ultimate: "Hurl a fiery projectile with your katana, dealing damage and inflicting Slow to targets. Flamestrike is charged by hitting opponents with Fire Slash."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": uma chama em espiral: um redemoinho vermelho-rosa em forma de C aberto para a esquerda (como uma onda), com pontas de fogo afiadas em cima e embaixo e um fio rosa-claro na borda de dentro, à direita. A chama em espiral do Flamestrike (o redemoinho vermelho-rosa em forma de C aberto para a esquerda, com o fio rosa-claro na borda de dentro) tem que continuar sendo imediatamente reconhecida como o ícone do "Flamestrike" da folha.

A minha ideia é que o Flamestrike já é uma espiral de fogo que normalmente precisaria de 3 cargas para ficar completa — o augment deixa o ultimate custar só 1 carga (mas com 70% do dano); a ideia é mostrar o Flamestrike com UMA única chama acesa, em vez de um conjunto de chamas, girando como um projétil — então transforme-o em um Flamestrike de carga única: a espiral de fogo com uma só chama acesa e um rastro de lançamento:
- A chama em espiral do Flamestrike continua fiel à folha (redemoinho vermelho-rosa #FF2458 em forma de C aberto para a esquerda, com o fio rosa-claro #FFDAE7 na borda de dentro), agora com UMA única língua de chama grande e acesa no topo, em vez de várias chamas.
- Saindo da espiral, um RASTRO DE LANÇAMENTO curto em arco (rosa-claro #FFDAE7), como se a espiral fosse o projétil de fogo arremessado pela katana.
- 2 ou 3 faíscas de chama pequenas (vermelho-rosa com ponta carmim #EC063C) soltas em volta.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Sofia, chapadas: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Sofia na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de um Flamestrike de uma só carga:
- A (cima-esquerda): a espiral do Flamestrike fiel no centro + uma única língua de chama grande no topo (rosa-claro com ponta carmim) + um rastro em arco curto saindo para a direita + 2 faíscas.
- B (cima-direita): a espiral do Flamestrike deitada na horizontal, virando um projétil: cauda de fogo para a esquerda e a chama única na ponta direita, com faíscas.
- C (baixo-esquerda): a espiral do Flamestrike fiel + 3 marcas de carga em arco ao lado: uma acesa (rosa-claro) e duas apagadas (carmim #EC063C), mostrando 1 carga em vez de 3.
- D (baixo-direita): a sua melhor interpretação de "um Flamestrike de uma só carga" mantendo a espiral do Flamestrike como base.

Capriche no acabamento: bordas limpas, curvas suaves, pontas bem desenhadas, equilíbrio entre as cores. O resultado tem que parecer um ícone oficial do jogo, não um desenho amador.
```

---

## PROMPT 2 — refinar a variação escolhida (ícone único, fundo transparente)

Use depois de escolher a letra (A, B, C ou D). Troque o `X` pela letra escolhida.

```text
Perfeito. Agora gere SOMENTE a variação X, como um único ícone:
- Imagem quadrada 1024x1024, PNG com FUNDO TRANSPARENTE (sem fundo cinza, sem quadrado atrás, sem moldura).
- O ícone centralizado, ocupando cerca de 88% da largura.
- Somente as cores chapadas da paleta de Sofia: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Sem gradiente, sem sombra, sem contorno, sem textura, sem 3D.
- Mantenha exatamente a mesma composição e o mesmo traço da variação X, só que maior, mais limpo e centralizado.
- A base tem que continuar igual à do "Flamestrike" na folha de referência: a chama em espiral vermelho-rosa em forma de C aberto para a esquerda, com o fio rosa-claro na borda de dentro.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Sofia: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser a chama em espiral do Flamestrike (redemoinho vermelho-rosa em forma de C aberto para a esquerda, com o fio rosa-claro na borda de dentro) do "Flamestrike" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): a chama em espiral vermelho-rosa em forma de C aberto para a esquerda, com pontas de fogo afiadas e o fio rosa-claro na borda de dentro. Não redesenhe a espiral de outro jeito e não o substitua por uma bola de fogo genérica.
- Deixe a chama única acesa no topo da espiral e o rastro de lançamento bem visíveis — tem que dar a ideia de um Flamestrike com uma só carga.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é a espiral do Flamestrike (o do selo "BASE DO ÍCONE" na folha), e não uma bola de fogo genérica?
- [ ] Tem UMA única chama acesa saindo da espiral e um rastro de lançamento (o projétil de fogo)?
- [ ] Só as cores da paleta de Sofia (`#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `123` depois que você aprovar.
