# Prompt para o ChatGPT — ícone 129 "Stacking Dash" (Sofia / BAPBAP)

## O que eu quero

O ícone do augment **129 – "Stacking Dash"** (Sofia, BAPBAP). Descrição oficial no jogo:
*"Hitting an enemy with your Movement Ability dash grants 20 damage to all future dashes this round."*.

A ideia é a que eu tive olhando o ícone da habilidade de Espaço (**"Fiery Dash"**), que é a base visual:
o Fiery Dash já é uma pessoa virando borrão em chamas — o augment faz cada inimigo atingido deixar o dash mais forte; a ideia é o mesmo dash com um rastro de fogo e impulso, mais três marcas de acúmulo (chamas que ficam maiores a cada golpe)

- **Base (arte nativa do jogo):** o ícone da habilidade de Espaço **"Fiery Dash"** — a figura do dash: um borrão vermelho-rosa de uma pessoa deslizando na diagonal para baixo e para a esquerda, com um risco/rastro rosa-claro saindo para trás.
- **A mudança:** a figura do Fiery Dash fiel, com um rastro de fogo atrás (2 línguas de chama vermelho-rosa com pontas carmim), duas setas de impulso e 3 chamas-marca crescentes no canto (o acúmulo de dano)
- **Estilo:** o mesmo traço chapado dos ícones nativos do Sofia (3 cores: `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Movement Ability* é como o texto chama a **Espaço** ("Fiery Dash"). **O cartão do Espaço ("Fiery Dash")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Sofia.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Sofia no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Fiery Dash"** está destacado com o selo **"BASE DE #129"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Sofia_Space_Fiery_Dash.png` | Opcional. A arte nativa do "Fiery Dash" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Sofia.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Sofia — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Fire Slash** — *Performs two quick slashes dealing damage, and a third powerful strike dealing extra damage.* · **Q · Reflect Stance** — *Becomes invulnerable and performs Counter. While countering, reflects projectiles and counterattacks melee attacks, inflicting Stun.* · **Espaço · Fiery Dash** — *Dash forward, dealing damage and inflicting Slow to targets. Hitting a target recharges the dash and empowers your next Fire Slash with Burn. Recast up to 3 times.* · **E · Flamestrike** — *Hurl a fiery projectile with your katana, dealing damage and inflicting Slow to targets. Flamestrike is charged by hitting opponents with Fire Slash.*
- **Augments do Sofia no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Sofia (parte de baixo):** está lá o cartão **#129 Stacking Dash** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Sofia, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de chama ou de seta, não invente um dash novo e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Sofia chamado "Stacking Dash" (ID 129). Descrição oficial dele no jogo: "Hitting an enemy with your Movement Ability dash grants 20 damage to all future dashes this round."

A BASE VISUAL é o ícone da habilidade de Espaço "Fiery Dash" (Habilidade Tática: "Dash forward, dealing damage and inflicting Slow to targets. Hitting a target recharges the dash and empowers your next Fire Slash with Burn. Recast up to 3 times."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": a figura do dash: um borrão vermelho-rosa de uma pessoa deslizando na diagonal para baixo e para a esquerda, com um risco/rastro rosa-claro saindo para trás. A figura do Fiery Dash (o borrão vermelho-rosa da pessoa deslizando na diagonal com o risco rosa-claro) tem que continuar sendo imediatamente reconhecida como o ícone do "Fiery Dash" da folha.

A minha ideia é que o Fiery Dash já é uma pessoa virando borrão em chamas — o augment faz cada inimigo atingido deixar o dash mais forte; a ideia é o mesmo dash com um rastro de fogo e impulso, mais três marcas de acúmulo (chamas que ficam maiores a cada golpe) — então transforme-o em o Fiery Dash com rastro de fogo e impulso, acumulando força a cada inimigo atingido:
- A figura do Fiery Dash continua fiel à folha: o borrão vermelho-rosa #FF2458 da pessoa deslizando na diagonal para baixo à esquerda, com o risco rosa-claro #FFDAE7 saindo para trás.
- Atrás da figura, um RASTRO DE FOGO: 2 línguas de chama vermelho-rosa com miolo rosa-claro e pontas carmim #EC063C, e 2 setas curtas de impulso apontando para a direção do dash.
- Num canto, 3 MARCAS DE ACÚMULO: três chamas pequenas alinhadas, da menor para a maior (rosa-claro com ponta carmim), mostrando que o dano dos próximos dashes vai aumentando.

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Sofia, chapadas: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Sofia na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de um dash em chamas que acumula força:
- A (cima-esquerda): a figura do Fiery Dash fiel + rastro de fogo atrás (2 línguas de chama) + 2 setas de impulso + 3 chamas-marca crescentes no canto superior direito.
- B (cima-direita): a figura do Fiery Dash fiel no centro, com o rastro de fogo virando uma cauda longa em fita e as 3 marcas de acúmulo empilhadas no canto inferior esquerdo.
- C (baixo-esquerda): a figura do Fiery Dash fiel saindo de um anel de fogo (a propulsão do dash) com 3 faíscas de chama e as 3 marcas de acúmulo em arco do lado.
- D (baixo-direita): a sua melhor interpretação de "um dash em chamas que acumula força" mantendo a figura do dash do Fiery Dash como base.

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
- A base tem que continuar igual à do "Fiery Dash" na folha de referência: a figura/borrão vermelho-rosa deslizando na diagonal para baixo e para a esquerda, com o risco rosa-claro saindo para trás.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Sofia: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser a figura do Fiery Dash (borrão vermelho-rosa deslizando na diagonal para baixo à esquerda, com o risco rosa-claro saindo para trás) do "Fiery Dash" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): a figura/borrão vermelho-rosa de uma pessoa deslizando na diagonal para baixo e para a esquerda, com o risco rosa-claro saindo para trás. Não redesenhe a figura do dash de outro jeito e não o substitua por uma seta genérica.
- Deixe o rastro de fogo e as 3 marcas de acúmulo crescentes bem visíveis — tem que dar a ideia de um dash que fica mais forte a cada inimigo atingido.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é a figura do dash do Fiery Dash (o do selo "BASE DO ÍCONE" na folha), e não uma seta genérica?
- [ ] Tem rastro de fogo no dash e marcas de acúmulo crescentes (as 3 chamas)?
- [ ] Só as cores da paleta de Sofia (`#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `129` depois que você aprovar.
