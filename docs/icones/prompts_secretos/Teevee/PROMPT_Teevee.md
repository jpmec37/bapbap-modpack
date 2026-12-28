# Teevee — prompts dos augments secretos

**Folha de referência (anexar sempre):** `0_referencia_Teevee.png`
**Augments secretos deste personagem:** 6 — ids 131, 133, 135, 136, 139, 140
Formato da imagem do Prompt 1: 4×6 (6 augments × 4 variações) · proporção 2:3 em pé

> Nada foi aplicado no jogo. Você gera as imagens, escolhe as variações e me manda os PNGs; eu recorto, limpo, mostro o resultado e só aplico depois que você aprovar.

## Passo a passo
1. Abra o ChatGPT em uma **conversa nova** (sem anexar gerações antigas) e **anexe `0_referencia_Teevee.png`** (obrigatório: é dela que saem a paleta, o traço chapado e a ordem dos augments).
2. Selecione a proporção indicada em **Formato da imagem** e cole o **Prompt 1**.
3. Gostou de uma variação? Use o **Prompt 2** (troque `[A/B/C/D]` pela letra e `[Linha L, coluna C]` pela posição) para gerar só aquele ícone, 1024×1024 com fundo transparente. Se algo sair errado, use o **Prompt 3**.
4. Me envie os PNGs finais (a folha de variações + o ícone escolhido).

## Augments secretos de Teevee — ordem das linhas da imagem
| Linha | id | Nome | Efeito (texto oficial, EN) | Arte base (ícone da habilidade) | Ideia visual |
|---|---|---|---|---|---|
| 1 | 131 | Clone Tether | Spawn tethers to your clones that deal 75 Damage to enemies. | Espaço · Ctrl+C & Ctrl+V | Cabos/feixes de energia ligando você ao clone, causando dano em quem encostar. |
| 2 | 133 | Clone Bomb | Your Secondary Ability now places bombs on you and your clone: 350 Damage, 4 radius, 1s delay. | Q (botão direito) · Raycast | Bomba com pavio aceso no clone (e em você) com anel de raio de explosão. |
| 3 | 135 | Laser Stun | Hitting an enemy with your laser 3 times within 3 seconds stuns them for 1 seconds. | Q (botão direito) · Raycast | O laser do Raycast com estrelas de atordoamento (3 acertos = Stun). |
| 4 | 136 | More Lasers | Your Secondary Ability is now faster, and can be recast, but it does less damage. | Q (botão direito) · Raycast | Vários lasers rápidos em sequência (recarregável). |
| 5 | 139 | Swap Dmg | When swapping with a clone, deal damage to targets in between you and your destination. | Espaço · Ctrl+C & Ctrl+V | A troca de posição com o clone cortando com dano o caminho entre os dois pontos. |
| 6 | 140 | Ultimate Clone | Your Ultimate clone does extra damage and has increased duration. | E · memcpy | O clone da memcpy maior/mais forte, com aura de dano e duração. |

Os **augments ativos** (seção do meio da folha) e as **habilidades** servem só de referência de estilo e de arte base — não desenhe ícones para eles.

## Paleta e estilo de Teevee
- **Cores permitidas:** `#B4FFD3`, `#F4FFFF`, `#EC063C`, `#3CA1FC` — use só estas, mais branco nos pontos de luz. Nada de contorno preto/escuro e nada de tom inventado.
- **Traço:** o mesmo dos ícones nativos (faixa **TRAÇO NATIVO — COPIE ISTO** no topo da folha): cor chapada em blocos sólidos, **sem contorno**, sem degradê nem sombreamento 3D, 2 a 4 formas grandes; **sem glow/aura** (borda dura e limpa, nada de halo vazando para o fundo). Leitura fácil em 256 px.
- **Este personagem:** use cor chapada — verde-menta #B4FFD3 com #F4FFFF, vermelho #EC063C e azul #3CA1FC, cada forma num bloco sólido; sem contorno.
- **Não é:** pixel art, render 3D, realismo, anime/mangá, cartoon com contorno gordo, ícone detalhado demais. **Não tem:** texto, letras, números, moldura, marca d'água.

## Prompt 1 — folha com todas as variações (uma imagem só)
Anexe `0_referencia_Teevee.png` e cole:

```text
A imagem anexada é a folha de referência de Teevee no jogo BAPBAP: personagem, habilidades, augments ativos, paleta e os augments secretos que devem virar ícone.

TAREFA: gerar UMA ÚNICA IMAGEM com os 6 ícones dos augments secretos de Teevee, cada um com 4 variações (A, B, C, D).

LAYOUT (obrigatório):
- grade de 4 colunas × 6 linhas (24 células). Em cada linha, da esquerda para a direita: coluna 1 = variação A, coluna 2 = B, coluna 3 = C, coluna 4 = D
- Ordem das linhas (a mesma da seção AUGMENTS SECRETOS da folha): Linha 1 = id 131 "Clone Tether"; Linha 2 = id 133 "Clone Bomb"; Linha 3 = id 135 "Laser Stun"; Linha 4 = id 136 "More Lasers"; Linha 5 = id 139 "Swap Dmg"; Linha 6 = id 140 "Ultimate Clone".
- 1 célula = 1 ícone completo, centralizado, ocupando cerca de 80% da célula, sem encostar nas bordas e sem invadir a célula vizinha.
- Fundo do quadro inteiro: cinza-azulado escuro liso #343846, uniforme (sem grade, sem linhas divisórias, sem moldura, sem sombra, sem texto).

ESTILO (o mais importante — siga a faixa "TRAÇO NATIVO" da folha anexada):
- O ícone tem que parecer desenhado pelo MESMO ARTISTA dos ícones nativos de Teevee na folha (a faixa "TRAÇO NATIVO — COPIE ISTO", as habilidades e os augments ativos). Copie o tipo de forma, a grossura das formas e as faíscas internas deles (sem aura em volta).
- Cor CHAPADA (blocos de cor sólida): use SÓ as cores da paleta de Teevee — #B4FFD3, #F4FFFF, #EC063C, #3CA1FC — mais branco em pontos de luz. Qualquer outra cor é proibida (nada de roxo, azul ou vermelho inventado, nada de "quase parecido").
- SEM CONTORNO: proibido contorno preto, marrom, cinza ou de qualquer cor escura em volta das formas. As formas se separam só pela troca de cor entre os tons da paleta (claro sobre escuro ou escuro sobre claro).
- SEM volume: proibido degradê, sombreamento 3D, brilho plástico ou molhado, textura, ruído, efeito de adesivo.
- SEM glow/aura: proibido halo, brilho difuso, aura ou sombra em volta do ícone ou das formas — o ícone tem que terminar numa borda dura e limpa, sem nada vazando para o fundo. Quando o efeito pedir brilho ou energia, sugira com faíscas ou formas claras chapadas dentro do próprio ícone, nunca com resplendor em volta.
- Poucas formas grandes e limpas: 2 a 4 elementos no ícone. Nada de detalhe miúdo (dente por dente, gengiva, língua, reflexo em cada dente, textura) que some em 256×256.
- Jeito de ícone de jogo pequeno: silhueta forte, leitura instantânea de longe.
- ESTE PERSONAGEM: use cor chapada — verde-menta #B4FFD3 com #F4FFFF, vermelho #EC063C e azul #3CA1FC, cada forma num bloco sólido; sem contorno.
- NÃO use o vermelho e o dourado do Kiddo: este personagem tem paleta própria (a da lista acima).
- Cada ícone parte da arte base indicada (o ícone da habilidade correspondente na folha) e acrescenta o elemento visual do efeito do augment. NÃO copie o ícone "atual no jogo" da folha.
- Nada de pixel art, render 3D, realismo, anime/mangá, cartoon com contorno gordo, texto, letras, números, logotipo, marca d'água ou moldura.
- Se um ícone sair com contorno escuro, cor fora da paleta, glow/aura em volta ou cara de adesivo cartoon, ele está ERRADO: refaça no estilo chapado dos ícones nativos antes de entregar.

O QUE DESENHAR EM CADA LINHA:
- Linha 1 — id 131 "Clone Tether" (arte base: Espaço · Ctrl+C & Ctrl+V): Cabos/feixes de energia ligando você ao clone, causando dano em quem encostar. Efeito oficial: "Spawn tethers to your clones that deal 75 Damage to enemies."
- Linha 2 — id 133 "Clone Bomb" (arte base: Q (botão direito) · Raycast): Bomba com pavio aceso no clone (e em você) com anel de raio de explosão. Efeito oficial: "Your Secondary Ability now places bombs on you and your clone: 350 Damage, 4 radius, 1s delay."
- Linha 3 — id 135 "Laser Stun" (arte base: Q (botão direito) · Raycast): O laser do Raycast com estrelas de atordoamento (3 acertos = Stun). Efeito oficial: "Hitting an enemy with your laser 3 times within 3 seconds stuns them for 1 seconds."
- Linha 4 — id 136 "More Lasers" (arte base: Q (botão direito) · Raycast): Vários lasers rápidos em sequência (recarregável). Efeito oficial: "Your Secondary Ability is now faster, and can be recast, but it does less damage."
- Linha 5 — id 139 "Swap Dmg" (arte base: Espaço · Ctrl+C & Ctrl+V): A troca de posição com o clone cortando com dano o caminho entre os dois pontos. Efeito oficial: "When swapping with a clone, deal damage to targets in between you and your destination."
- Linha 6 — id 140 "Ultimate Clone" (arte base: E · memcpy): O clone da memcpy maior/mais forte, com aura de dano e duração. Efeito oficial: "Your Ultimate clone does extra damage and has increased duration."

VARIAÇÕES (A–D):
- As 4 variações da mesma linha representam o MESMO conceito, mas com composições claramente diferentes entre si: A = a mais próxima do ícone base com o elemento novo; B = foco no objeto/símbolo do efeito; C = ação/impacto em movimento; D = composição mais ousada e chamativa.
- Mantenha o mesmo "temperamento" em todas as linhas (A mais fiel à base, D mais ousada).
- Todas as variações precisam servir como ícone final: sem célula vazia, sem rascunho, sem repetir a mesma composição.

RESOLUÇÃO: 2:3 em pé — ex.: 1024×1536 (ou 2K/4K em pé, se disponível). Se o modelo permitir 2K/4K, use a maior resolução disponível nessa proporção. Se não aceitar a proporção exata, use a mais próxima mantendo a grade.
```

## Prompt 2 — variação escolhida sozinha (1024×1024, fundo transparente)
Anexe a folha de referência **e** a folha de variações gerada; troque `[A/B/C/D]` pela letra escolhida, `[Linha L, coluna C]` pela posição na grade e ajuste o id/nome se for outro augment (ex.: 131):

```text
Anexei duas imagens: (1) a folha de referência de Teevee e (2) a folha de variações que você gerou.

Quero SOMENTE a variação [A/B/C/D] do augment id 131 "Clone Tether", que está na [Linha L, coluna C] da folha de variações.

Gere UMA ÚNICA IMAGEM 1024×1024, PNG com fundo TRANSPARENTE de verdade (canal alpha), com um único ícone quadrado:
- O mesmo ícone da célula escolhida, na mesma composição, redesenhado limpo e em alta qualidade: formas chapadas (blocos de cor sólida), SEM contorno preto ou escuro, sem degradê nem sombreamento 3D, só as cores da paleta de Teevee (#B4FFD3, #F4FFFF, #EC063C, #3CA1FC) mais branco nos pontos de luz, e o mesmo traço dos ícones nativos da folha de referência (faixa "TRAÇO NATIVO — COPIE ISTO"). Para este personagem: use cor chapada — verde-menta #B4FFD3 com #F4FFFF, vermelho #EC063C e azul #3CA1FC, cada forma num bloco sólido; sem contorno.
- Não invente detalhes novos nem mude o estilo: é o mesmo ícone, só mais limpo e nítido.
- Centralizado, ocupando cerca de 85% do quadro, sem cortar nenhuma ponta.
- Sem fundo, sem chão, sem sombra externa, sem glow/halo/aura em volta do ícone, sem moldura, sem texto, sem letras, sem números, sem marca d'água.
- Se a ferramenta não gerar transparência real, use fundo liso #343846 (eu removo depois) — nunca quadriculado.
```

## Prompt 3 — correções (só se precisar)
Anexe o ícone (ou a folha) com problema:

```text
Anexei o ícone (ou a folha de variações) que você gerou. Preciso de correções:

[ESCREVA AQUI O QUE QUER MUDAR — exemplos:]
- a cor X está fora da paleta: troque por uma das cores permitidas (#B4FFD3, #F4FFFF, #EC063C, #3CA1FC)
- apareceu contorno preto/escuro em volta das formas: remova o contorno; as formas devem se separar só pela troca de cor da paleta
- ficou com cara de adesivo/cartoon 3D: achate — cor sólida, sem degradê, sem sombreamento, sem brilho plástico
- apareceu glow/halo/aura em volta do ícone ou das formas: remova; as formas devem terminar numa borda dura e limpa, sem brilho vazando para o fundo
- o traço ficou diferente dos ícones nativos da faixa "TRAÇO NATIVO": copie o tipo de forma e o brilho deles
- tem detalhe pequeno demais que some em 256×256: simplifique para 2 a 4 formas grandes
- sobrou fundo ou ficou um halo em volta do ícone: o fundo deve ser transparente de verdade (ou liso #343846)
- apareceu texto, letra, número, moldura ou marca d'água: remova
- ficou parecido com o ícone "atual no jogo": siga a arte base + a ideia visual da folha
- a ordem está errada: a ordem é Linha 1 id 131 "Clone Tether"; Linha 2 id 133 "Clone Bomb"; Linha 3 id 135 "Laser Stun"; Linha 4 id 136 "More Lasers"; Linha 5 id 139 "Swap Dmg"; Linha 6 id 140 "Ultimate Clone"; em cada linha, colunas 1–4 = A, B, C, D
- a ponta do ícone está cortada: diminua para caber com margem

Mantenha tudo o que já está bom e altere SÓ o que eu pedi.

Se o problema for na folha de variações inteira, gere de novo a folha inteira corrigida (mesma grade, fundo #343846 liso, sem texto). Se for em um ícone só, gere de novo só aquele ícone 1024×1024 com fundo transparente.
```

## Checklist antes de me mandar
- [ ] A imagem tem 6 linhas × 4 colunas, na ordem dos ids 131, 133, 135, 136, 139, 140, e o fundo é #343846 liso.
- [ ] Não apareceu texto, letra, número, moldura ou marca d'água.
- [ ] As cores são só as da paleta de Teevee (#B4FFD3, #F4FFFF, #EC063C, #3CA1FC).
- [ ] Cada ícone está inteiro (nada cortado) e legível de longe.
- [ ] A variação escolhida foi gerada sozinha em 1024×1024 com transparência real (ou fundo #343846 liso).
- [ ] Você me mandou os PNGs. Eu recorto, limpo e mostro o resultado antes de aplicar qualquer coisa no jogo.