# Prompt para o ChatGPT — ícone 124 "Crushing Blow" (Sofia / BAPBAP)

## O que eu quero

O ícone do augment **124 – "Crushing Blow"** (Sofia, BAPBAP). Descrição oficial no jogo:
*"Your Primary Attack combo finisher is slower, but does more damage."*.

A ideia é a que eu tive olhando o ícone da habilidade de LMB (**"Fire Slash"**), que é a base visual:
o Fire Slash já é um corte em crescente que termina com um terceiro golpe mais forte — o augment deixa esse golpe finalizador mais lento, porém mais devastador; a ideia é o mesmo corte em crescente, só que MUITO maior, mais grosso e descendo com peso, cercado de fogo e com uma explosão de impacto embaixo

- **Base (arte nativa do jogo):** o ícone da habilidade de LMB **"Fire Slash"** — um corte em crescente: uma lâmina curva vermelho-rosa com a borda interna rosa-claro (o fio da katana), abrindo-se de cima para a direita como um arco de sabre.
- **A mudança:** o crescente do Fire Slash ampliado no centro, com uma linha de fogo ao longo da borda, descendo sobre uma explosão de impacto em estrela embaixo, e 2 marcas de "peso" (setas curtas para baixo) ao lado
- **Estilo:** o mesmo traço chapado dos ícones nativos do Sofia (3 cores: `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), seguindo a paleta e as regras que estão na imagem de referência.
- **Tamanho final no jogo:** 256×256 (aparece a ~64 px, então tem que ser legível pequeno).

> **Observação de terminologia (para não confundir):** no jogo, *Primary Attack* é o **LMB** ("Fire Slash"). O augment 124 fala do "combo finisher" (o terceiro golpe do combo) — **o cartão do LMB ("Fire Slash")** é o marcado como "BASE DO ÍCONE" na folha.

---

## Imagens para anexar no ChatGPT

**Obrigatória:** a folha de referência. As outras duas são opcionais:

| # | Arquivo | Para que serve |
|---|---------|----------------|
| **0** | `0_referencia_Sofia.png` | **OBRIGATÓRIA.** Folha única de referência: habilidades e augments do Sofia no jogo (ícones nativos + nome + descrição), paleta e regras de estilo. O cartão **"Fire Slash"** está destacado com o selo **"BASE DE #124"** = **BASE DO ÍCONE**. |
| 1 | `1_base_Sofia_Lmb_Fire_Slash.png` | Opcional. A arte nativa do "Fire Slash" ampliada (o mesmo cartão do selo, em zoom) — só para o ChatGPT ver as formas da base de perto. |
| 2 | `../2_exemplo_kiddo_69.png` | Opcional. O ícone **69 do Kiddo** que ficou pronto: serve só como **exemplo de acabamento** (formas grossas, curvas suaves, cor chapada). **Não copie** o olho, o redemoinho nem as cores dele — é de outro personagem. |

**Como anexar:** anexe a imagem `0_` e cole o **PROMPT 1** na mesma mensagem (se quiser, anexe também a `1_` e a `2_`).

### O que tem na folha de referência (`0_referencia_Sofia.png`)

- **Traço nativo (topo):** a faixa "TRAÇO NATIVO — COPIE ISTO" com os ícones nativos do Sofia — é o estilo que o ícone novo tem que imitar.
- **Habilidades do jogo (ícones nativos + nome + descrição):** **LMB · Fire Slash** — *Performs two quick slashes dealing damage, and a third powerful strike dealing extra damage.* · **Q · Reflect Stance** — *Becomes invulnerable and performs Counter. While countering, reflects projectiles and counterattacks melee attacks, inflicting Stun.* · **Espaço · Fiery Dash** — *Dash forward, dealing damage and inflicting Slow to targets. Hitting a target recharges the dash and empowers your next Fire Slash with Burn. Recast up to 3 times.* · **E · Flamestrike** — *Hurl a fiery projectile with your katana, dealing damage and inflicting Slow to targets. Flamestrike is charged by hitting opponents with Fire Slash.*
- **Augments do Sofia no jogo:** os cartões com ícone nativo, nome e descrição (mais referência de estilo — compare com eles).
- **Augments secretos do Sofia (parte de baixo):** está lá o cartão **#124 Crushing Blow** com efeito oficial, arte base, ideia e o ícone atual — **o ícone atual é só referência: não copie**.
- **Paleta:** somente `#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim), mais branco nos pontos de luz.
- **Regras de estilo:** cor chapada, sem gradiente/sombra/brilho/textura/contorno preto/3D/pixel art, formas grossas, curvas suaves, legível a 64×64 px, sem texto/moldura/números, ícone centralizado (~85% da área).

---

## PROMPT 1 — gerar as opções (copiar e colar junto com a imagem `0_`)

```text
Você é um designer de ícones de jogos, especializado em arte vetorial chapada (flat) para ícones de habilidade.

Anexei a folha de referência do personagem Sofia, do jogo BAPBAP: os ícones nativos de cada habilidade e de cada augment dele, com nome e descrição, além da paleta e das regras de estilo. Use SOMENTE essa folha como base do estilo e das formas. Não use nenhum ícone genérico de explosão ou de corte, não invente um corte novo e não copie nenhuma tentativa minha anterior.

TAREFA: criar o ícone de um augment secreto do Sofia chamado "Crushing Blow" (ID 124). Descrição oficial dele no jogo: "Your Primary Attack combo finisher is slower, but does more damage."

A BASE VISUAL é o ícone da habilidade de LMB "Fire Slash" (Ataque Básico: "Performs two quick slashes dealing damage, and a third powerful strike dealing extra damage."). Na folha de referência, é o cartão destacado com o selo "BASE DO ÍCONE": um corte em crescente: uma lâmina curva vermelho-rosa com a borda interna rosa-claro (o fio da katana), abrindo-se de cima para a direita como um arco de sabre. O corte em crescente do Fire Slash (lâmina curva vermelho-rosa com a borda interna rosa-claro) tem que continuar sendo imediatamente reconhecido como o ícone do "Fire Slash" da folha.

A minha ideia é que o Fire Slash já é um corte em crescente que termina com um terceiro golpe mais forte — o augment deixa esse golpe finalizador mais lento, porém mais devastador; a ideia é o mesmo corte em crescente, só que MUITO maior, mais grosso e descendo com peso, cercado de fogo e com uma explosão de impacto embaixo — então transforme-o em o corte finalizador do Fire Slash ampliado, descendo com peso e uma explosão de impacto em chamas:
- O crescente do Fire Slash continua fiel à folha (lâmina curva vermelho-rosa #FF2458 com a borda interna rosa-claro #FFDAE7), só que bem MAIOR e mais grosso, ocupando o centro do quadro.
- Ao longo da borda de fora do crescente, uma camada de FOGO: 2 ou 3 línguas de chama vermelho-rosa com as pontas em carmim #EC063C.
- Embaixo do corte, uma EXPLOSÃO DE IMPACTO em estrela (6 a 8 pontas, rosa-claro com miolo carmim) — o golpe chegando com peso. Ao lado do crescente, 2 setas curtas e grossas apontando para baixo (o golpe é mais lento e pesado).

REGRAS DE ESTILO DA FOLHA (obrigatórias):
- Use SOMENTE as cores da paleta de Sofia, chapadas: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Nada de gradiente, sombra, brilho, textura, contorno preto, efeito 3D ou pixel art.
- Fundo cinza-escuro uniforme #343846.
- Formas grossas, ousadas, com curvas fluidas — o mesmo traço dos ícones nativos do Sofia na folha (compare com a faixa "TRAÇO NATIVO — COPIE ISTO" e com os cartões dos augments).
- O ícone será usado em 64x64 px no jogo: tem que continuar legível e impactante nesse tamanho. Sem detalhes finos.
- Sem texto, sem letras, sem moldura, sem números.
- Ícone centralizado, ocupando cerca de 85% da área.

SAÍDA: uma única imagem 1024x1024 com 4 VARIAÇÕES do mesmo ícone em uma grade 2x2, sem rótulos e sem texto, cada célula com o fundo #343846 e uma interpretação diferente de um corte finalizador gigante e pesado em chamas:
- A (cima-esquerda): o crescente do Fire Slash ampliado descendo na diagonal + línguas de chama na borda de fora + explosão de impacto em estrela embaixo + 2 setas curtas para baixo ao lado.
- B (cima-direita): close no crescente gigante ocupando quase todo o quadro, com a borda de fogo e uma única explosão de impacto grande no canto de baixo à direita.
- C (baixo-esquerda): o crescente do Fire Slash fiel no centro, com 2 anéis de impacto concêntricos embaixo e 3 línguas de chama saindo da borda.
- D (baixo-direita): a sua melhor interpretação de "um corte finalizador gigante e pesado em chamas" mantendo o corte em crescente do Fire Slash como base.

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
- A base tem que continuar igual à do "Fire Slash" na folha de referência: o corte em crescente vermelho-rosa com a borda interna rosa-claro.
- Bordas nítidas e suaves (sem serrilhado).
- Sem texto.
```

---

## PROMPT 3 — correções (use se a imagem fugir do estilo)

```text
Corrija a imagem mantendo a mesma composição:
- Use SOMENTE as cores chapadas da paleta de Sofia: vermelho-rosa #FF2458 (massa), rosa-claro #FFDAE7 (contraste) e carmim #EC063C (blocos de acento). Remova qualquer gradiente, sombra, brilho, textura, contorno preto ou efeito 3D.
- A base tem que ser o corte em crescente do Fire Slash (lâmina curva vermelho-rosa com a borda interna rosa-claro) do "Fire Slash" (o cartão com o selo "BASE DO ÍCONE" na folha de referência): a lâmina curva vermelho-rosa com a borda interna rosa-claro, abrindo-se como um arco de sabre. Não redesenhe o crescente de outro jeito e não o substitua por uma explosão genérica.
- Deixe o corte maior e mais grosso, com as línguas de chama na borda e a explosão de impacto embaixo bem visíveis.
- Fundo transparente (ou cinza #343846, se não for possível), sem texto e sem moldura.
```

---

## Checklist antes de me mandar o resultado

- [ ] A base é o corte em crescente do Fire Slash (o do selo "BASE DO ÍCONE" na folha), e não uma explosão genérica?
- [ ] O corte está maior, com fogo na borda e uma explosão de impacto embaixo (golpe mais pesado)?
- [ ] Só as cores da paleta de Sofia (`#FF2458` (vermelho-rosa), `#FFDAE7` (rosa-claro) e `#EC063C` (carmim)), tudo chapado (sem gradiente, sombra, contorno preto ou 3D)?
- [ ] Ficou bom e legível de longe (imagine em 64×64 px)?
- [ ] Sem texto, sem moldura, sem números?

## Depois de gerar

Me manda aqui no chat o PNG gerado (pode ser a grade 2x2 ou a versão final; se o ChatGPT entregar em
1024x1024 com fundo cinza, sem problema). Eu recorto, limpo as cores para os tons exatos, converto
para 256×256 PNG transparente, mostro o antes e depois e só aplico no `124` depois que você aprovar.
