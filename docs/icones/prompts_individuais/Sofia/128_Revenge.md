# Prompt para o ChatGPT — ícone 128 "Revenge" (Sofia / BAPBAP)

## O que eu quero

O ícone do augment **128 – "Revenge"** (Sofia, BAPBAP). Descrição oficial no jogo:
*"For 3 seconds after countering, gain 50 damage for each time your counter was hit."*.

A ideia é a que eu tive olhando o ícone da habilidade de Q (**"Reflect Stance"**), que é a base visual:
a Reflect Stance já é um disco de parry com um X no meio — o augment transforma cada golpe aparado em dano acumulado; a ideia é o disco do parry cercado por chamas de vingança que crescem a cada acerto, com marcas de acúmulo

- **Base (arte nativa do jogo):** o ícone da habilidade de Q **"Reflect Stance"** — a postura de contra-ataque: um disco vermelho-rosa com um X rosa-claro no centro (o parry), pontas claras em forma de coração em cima e embaixo, e uma pequena estrela de 4 pontas saindo do topo.
- **A mudança:** o disco da Reflect Stance fiel no centro, com 3 línguas de chama de vingança saindo de trás dele em leque e 3 pequenas chamas-marca alinhadas em arco do lado, cada vez maiores (o acúmulo)
- **Estilo:** o mesmo traço chapado dos ícones nativos do Sofia (3 cores: `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** o augment 128 fala do counter (o contra-ataque da **Q**, "Reflect Stance"). **O cartão da Q ("Reflect Stance")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Sofia.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Sofia no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Reflect Stance"** está destacado com o selo **"BASE DE #128"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Sofia_Q_Reflect_Stance.png` | Opcional. A arte nativa do "Reflect Stance" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Sofia.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Sofia — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Fire Slash** — *Performs two quick slashes dealing damage, and a third powerful strike dealing extra damage.* · **Q · Reflect Stance** — *Becomes invulnerable and performs Counter. While countering, reflects projectiles and counterattacks melee attacks, inflicting Stun.* · **Espaço · Fiery Dash** — *Dash forward, dealing damage and inflicting Slow to targets. Hitting a target recharges the dash and empowers your next Fire Slash with Burn. Recast up to 3 times.* · **E · Flamestrike** — *Hurl a fiery projectile with your katana, dealing damage and inflicting Slow to targets. Flamestrike is charged by hitting opponents with Fire Slash.*
- **Augments do Sofia no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Sofia (parte de baixo):** está lá o cartão **#128 Revenge** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Sofia, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de escudo ou de fogo, não invente um escudo novo e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Sofia chamado "Revenge" (ID 128). Descrição oficial dele no jogo: "For 3 seconds after countering, gain 50 damage for each time your counter was hit."

A BASE VISUAL é o ícone da habilidade de Q "Reflect Stance" (Habilidade Secundária: "Becomes invulnerable and performs Counter. While countering, reflects projectiles and counterattacks melee attacks, inflicting Stun."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": a postura de contra-ataque: um disco vermelho-rosa com um X rosa-claro no centro (o parry), pontas claras em forma de coração em cima e embaixo, e uma pequena estrela de 4 pontas saindo do topo. O disco da Reflect Stance (círculo vermelho-rosa com o X rosa-claro, as pontas em coração e a estrela de 4 pontas no topo) tem que continuar sendo imediatamente reconhecido como o ícone da "Reflect Stance" da folha.

A minha ideia é que a Reflect Stance já é um disco de parry com um X no meio — o augment transforma cada golpe aparado em dano acumulado; a ideia é o disco do parry cercado por chamas de vingança que crescem a cada acerto, com marcas de acúmulo — então transforme-o em o disco do parry (Reflect Stance) acumulando chamas de vingança a cada golpe aparado:
- O disco da Reflect Stance continua fiel à folha: o círculo vermelho-rosa #FF2458 com o X rosa-claro #FFDAE7 no centro, as pontas em coração e a pequena estrela de 4 pontas no topo.
- Atrás do disco, 3 LÍNGUAS DE CHAMA DE VINGANÇA saindo em leque para cima (vermelho-rosa com miolo rosa-claro e pontas carmim #EC063C), como se o fogo crescesse a cada golpe aparado.
- Do lado, 3 MARCAS DE ACÚMULO: três chamas pequenas alinhadas em arco, da menor para a maior (rosa-claro), mostrando o dano aumentando a cada vez que o contra-ataque foi atingido.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Sofia, chapadas: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Sofia na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de um parry acumulando chamas de vingança:
- A (cima-esquerda): o disco da Reflect Stance fiel no centro + 3 línguas de chama de vingança em leque atrás dele + 3 chamas-marca crescentes em arco do lado.
- B (cima-direita): o disco da Reflect Stance com uma auréola de chamas (um anel de fogo ao redor do disco) e 3 chamas-marca grandes em volta.
- C (baixo-esquerda): o disco da Reflect Stance fiel inclinado, com as chamas de vingança subindo pelo lado direito e as 3 marcas de acúmulo empilhadas no canto esquerdo.
- D (baixo-direita): a sua melhor interpretação de "um parry acumulando chamas de vingança" mantendo o disco da Reflect Stance como base.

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
- A base tem que continuar igual à da "Reflect Stance" na folha de referência: o disco vermelho-rosa com o X rosa-claro no centro, as pontas em coração e a pequena estrela de 4 pontas no topo.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Sofia: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o disco da Reflect Stance (círculo vermelho-rosa com o X rosa-claro, as pontas em coração e a estrela de 4 pontas no topo) do "Reflect Stance" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): o disco vermelho-rosa com o X rosa-claro no centro, as pontas claras em forma de coração e a pequena estrela de 4 pontas saindo do topo. Não redesenhe o disco de outro jeito e não o substitua por um escudo genérico.
- Deixe as chamas de vingança e as 3 marcas de acúmulo bem visíveis em volta do disco — tem que dar a ideia de fogo que cresce a cada golpe aparado.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é o disco da Reflect Stance (o do selo "BASE DO ÍCONE" na folha), e não um escudo genérico?
- [ ] Tem chamas de vingança saindo de trás do disco e marcas de acúmulo crescentes?
- [ ] Só as cores da paleta de Sofia (`#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `128` depois que você aprovar.
