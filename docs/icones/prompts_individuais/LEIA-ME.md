# prompts_individuais — ícones novos dos augments (1 prompt por augment)

Aqui está **um prompt individual por augment**: cada `.md` gera do zero o ícone de um augment só, no mesmo formato do modelo do Kiddo #69 (`prompt_icone_69/PROMPT_ICONE_69.md`): **PROMPT 1** (grade 2×2 com 4 variações A–D, 1024×1024, fundo `#343846`), **PROMPT 2** (a variação escolhida sozinha, 1024×1024 com fundo transparente) e **PROMPT 3** (correções).

**São 33 prompts, em 10 personagens:**
- **32 augments secretos** — todos, menos o **#69 do Kiddo**, que foi mantido (o emblema do olho em chamas).
- **+ #123 Combustion (Sofia)** — é o único augment **ativo (não secreto)** da lista: entrou porque o ícone dele também é customizado e vai ser refeito. Está marcado na tabela.

**Status (2026-12-28): os 34 ícones já foram gerados, aprovados e aplicados no pacote** — `UserData\FiveAugments\Icons\` (no jogo) e `installer\files\UserData\FiveAugments\Icons\` (no repositório): os 33 secretos + o `123` da Sofia. A coluna "Situação" da tabela abaixo registra como cada um estava **antes** desta leva. Para trocar um ícone no futuro, substitua o `<id>.png` correspondente (256×256, PNG transparente).

## Estrutura

```text
prompts_individuais/
├─ LEIA-ME.md                    (este arquivo)
├─ 2_exemplo_kiddo_69.png        (o ícone 69 mantido — só exemplo de acabamento)
└─ <Personagem>/
   ├─ 0_referencia_<Personagem>.png   (obrigatória: folha de referência)
   ├─ 1_base_<...>.png                (opcional: sprite nativo da habilidade-base em zoom, 512×512)
   └─ <id>_<Nome>.md                  (o prompt do augment)
```

## Como usar (passo a passo)

1. Abra a pasta do personagem e escolha o augment pelo ID (tabela abaixo).
2. Abra uma **conversa nova** no ChatGPT e anexe `0_referencia_<Personagem>.png`. Opcional: anexe também o `1_base_...png` do augment e o `../2_exemplo_kiddo_69.png`.
3. Cole o **PROMPT 1** do `.md` na mesma mensagem. Ele gera uma imagem 1024×1024 com 4 variações (A, B, C, D) do ícone.
4. Escolha a letra que mais gostou e cole o **PROMPT 2**, trocando o `X` pela letra escolhida.
5. Se a imagem fugir do estilo (contorno, gradiente, cor fora da paleta, base redesenhada), use o **PROMPT 3**.
6. Me mande o PNG (a grade 2×2 ou a versão final). Eu recorto, limpo as cores para os tons exatos da paleta, converto para **256×256 PNG transparente**, mostro o antes/depois e **só aplico no `<id>.png` depois que você aprovar**.

## Arquivos de cada pasta

- `0_referencia_<Personagem>.png` — **obrigatória**. É a mesma folha de referência dos prompts em grupo (`docs/icones/prompts_secretos`): traço nativo, habilidades, augments ativos (estilo), augments secretos com o cartão de cada um, paleta e regras de estilo. O cartão da habilidade que é a **base do ícone** vem destacado com o selo "BASE DE #id". Na folha da Sofia, o cartão do E (Flamestrike) tem o selo "BASE DE 124, 128, 129, 401" e o #123 aparece em "AUGMENTS ATIVOS DE SOFIA" só como contexto.
- `1_base_<Personagem>_<Slot>_<Habilidade>.png` — opcional. O sprite nativo da habilidade-base ampliado (nearest-neighbor, 512×512, fundo `#343846`), para o ChatGPT ver as formas de perto. É o mesmo cartão do selo, em zoom.
- `2_exemplo_kiddo_69.png` — opcional. O emblema do **Kiddo #69** aprovado (olho dourado com pupila em chama e redemoinho vermelho), limpo em 256×256 com fundo transparente. Serve só como **exemplo de acabamento**; o prompt avisa para não copiar o olho, o redemoinho nem as cores dele.

## Regras que valem para todos

- **Base = arte nativa**: cada ícone parte do ícone da habilidade indicada na coluna "Base" (o cartão com o selo na folha) e acrescenta o elemento visual do efeito do augment.
- **Paleta do personagem**: só as cores da folha, chapadas — sem gradiente, sombra, brilho, textura, contorno preto, 3D ou pixel art (os nativos do Teevee têm cara de pixel, mas o redesenho é chapado, com formas lisas).
- **Uma conversa nova por ícone** e sem anexar gerações antigas como referência (o modelo tende a copiar o estilo delas).
- **Nada de texto, letras, números ou moldura** na imagem — por isso as marcas de "acúmulo" e de "1 carga em vez de 3" são desenhadas com chamas e pontos, nunca com números.
- **Terminologia**: os textos dos augments usam nomes como *Tactical Ability* (Espaço), *Special Ability* / *Secondary Ability* (Q), *Movement Ability* (Espaço), *Ultimate Ability* (E), *Primary/Basic Attack* (LMB). Quando o texto e o cartão-base podem confundir, o `.md` traz uma "Observação de terminologia".
- **O ícone atual não é referência**: os cartões "atual no jogo" das folhas são só o que está instalado hoje; os prompts pedem para não copiá-los.

## Índice

| Personagem | ID | Nome | Base (habilidade) | Arquivo | Situação (antes desta leva) |
|---|---|---|---|---|---|
| Anna | 18 | Flaming Dash | Espaço · CYA! | [18_Flaming_Dash.md](Anna/18_Flaming_Dash.md) | já tem ícone aprovado (refazer) |
| Anna | 393 | Tornado Blast | E · Bullet Hell | [393_Tornado_Blast.md](Anna/393_Tornado_Blast.md) | sem ícone no pacote (criar do zero) |
| Bishop | 23 | Big Mouth | Q · Root Canal | [23_Big_Mouth.md](Bishop/23_Big_Mouth.md) | já tem ícone aprovado (refazer) |
| Bishop | 27 | Tether of Agony | LMB · Shadowball | [27_Tether_of_Agony.md](Bishop/27_Tether_of_Agony.md) | sem ícone no pacote (criar do zero) |
| Bishop | 394 | Bad Breath | Q · Root Canal | [394_Bad_Breath.md](Bishop/394_Bad_Breath.md) | sem ícone no pacote (criar do zero) |
| Bishop | 395 | Fear Blast | E · Divine Manifestation | [395_Fear_Blast.md](Bishop/395_Fear_Blast.md) | já tem ícone aprovado (refazer) |
| Bishop | 396 | Shiny Teeth | Q · Root Canal | [396_Shiny_Teeth.md](Bishop/396_Shiny_Teeth.md) | já tem ícone aprovado (refazer) |
| Froggy | 47 | One Two Dagger | LMB · Ribbhit | [47_One_Two_Dagger.md](Froggy/47_One_Two_Dagger.md) | já tem ícone aprovado (refazer) |
| Froggy | 49 | Yuck | Q · MLEM | [49_Yuck.md](Froggy/49_Yuck.md) | já tem ícone aprovado (refazer) |
| Jiro | 54 | You dropped this | E · Express Delivery | [54_You_dropped_this.md](Jiro/54_You_dropped_this.md) | já tem ícone aprovado (refazer) |
| Jiro | 55 | Flurry of Kicks | LMB · Chop-Kicks | [55_Flurry_of_Kicks.md](Jiro/55_Flurry_of_Kicks.md) | já tem ícone aprovado (refazer) |
| Kitsu | 83 | Repel | Espaço · Foxtrot | [83_Repel.md](Kitsu/83_Repel.md) | já tem ícone aprovado (refazer) |
| Sashimi | 103 | Big Boom | LMB · Chop Chop | [103_Big_Boom.md](Sashimi/103_Big_Boom.md) | já tem ícone aprovado (refazer) |
| Sashimi | 105 | Clap Clap | Q · Ginger Aftertaste | [105_Clap_Clap.md](Sashimi/105_Clap_Clap.md) | já tem ícone aprovado (refazer) |
| Sashimi | 107 | Macro Module | E · Tempura Shock | [107_Macro_Module.md](Sashimi/107_Macro_Module.md) | já tem ícone aprovado (refazer) |
| Skinny | 115 | Master of Shadows | Espaço · Shadow Walk | [115_Master_of_Shadows.md](Skinny/115_Master_of_Shadows.md) | já tem ícone aprovado (refazer) |
| Skinny | 118 | Scythe Storm | LMB · Reap | [118_Scythe_Storm.md](Skinny/118_Scythe_Storm.md) | já tem ícone aprovado (refazer) |
| Sofia | 123 | Combustion | E · Flamestrike | [123_Combustion.md](Sofia/123_Combustion.md) | **ativo (não secreto)**; já tem ícone aprovado (refazer) |
| Sofia | 124 | Crushing Blow | LMB · Fire Slash | [124_Crushing_Blow.md](Sofia/124_Crushing_Blow.md) | já tem ícone aprovado (refazer) |
| Sofia | 128 | Revenge | Q · Reflect Stance | [128_Revenge.md](Sofia/128_Revenge.md) | já tem ícone aprovado (refazer) |
| Sofia | 129 | Stacking Dash | Espaço · Fiery Dash | [129_Stacking_Dash.md](Sofia/129_Stacking_Dash.md) | já tem ícone aprovado (refazer) |
| Sofia | 401 | Parry Blast | Q · Reflect Stance | [401_Parry_Blast.md](Sofia/401_Parry_Blast.md) | sem ícone no pacote (criar do zero) |
| Teevee | 131 | Clone Tether | Espaço · Ctrl+C & Ctrl+V | [131_Clone_Tether.md](Teevee/131_Clone_Tether.md) | já tem ícone aprovado (refazer) |
| Teevee | 133 | Clone Bomb | Q · Raycast | [133_Clone_Bomb.md](Teevee/133_Clone_Bomb.md) | já tem ícone aprovado (refazer) |
| Teevee | 135 | Laser Stun | Q · Raycast | [135_Laser_Stun.md](Teevee/135_Laser_Stun.md) | já tem ícone aprovado (refazer) |
| Teevee | 136 | More Lasers | Q · Raycast | [136_More_Lasers.md](Teevee/136_More_Lasers.md) | já tem ícone aprovado (refazer) |
| Teevee | 139 | Swap Dmg | Espaço · Ctrl+C & Ctrl+V | [139_Swap_Dmg.md](Teevee/139_Swap_Dmg.md) | já tem ícone aprovado (refazer) |
| Teevee | 140 | Ultimate Clone | E · memcpy | [140_Ultimate_Clone.md](Teevee/140_Ultimate_Clone.md) | já tem ícone aprovado (refazer) |
| Zook | 142 | Bigger Explosions | LMB · Bazooka | [142_Bigger_Explosions.md](Zook/142_Bigger_Explosions.md) | já tem ícone aprovado (refazer) |
| Zook | 144 | Evacuate | Espaço · Gotta Blast | [144_Evacuate.md](Zook/144_Evacuate.md) | já tem ícone aprovado (refazer) |
| Zook | 145 | Lmb Mines | LMB · Bazooka | [145_Lmb_Mines.md](Zook/145_Lmb_Mines.md) | já tem ícone aprovado (refazer) |
| Zook | 150 | Super Powered Mine | E · Mine your step | [150_Super_Powered_Mine.md](Zook/150_Super_Powered_Mine.md) | já tem ícone aprovado (refazer) |
| Zook | 403 | Big Jump | Espaço · Gotta Blast | [403_Big_Jump.md](Zook/403_Big_Jump.md) | já tem ícone aprovado (refazer) |

## Observações

- **Kiddo #69** — mantido (não tem prompt aqui): o ícone final é o emblema do olho em chamas, salvo em `2_exemplo_kiddo_69.png`.
- **#123 Combustion (Sofia)** — único augment ativo (não secreto) desta lista; a base visual do ícone é o **E · Flamestrike**.
- **#27, #393, #394 e #401** — não tinham ícone próprio no pacote antes desta leva; foram criados do zero com os prompts acima.
- **Status atual (2026-12-28):** os 34 PNGs (33 secretos + #123) já estão aplicados em `UserData\FiveAugments\Icons\` e em `installer\files\UserData\FiveAugments\Icons\` — os 30 anteriores foram refeitos do zero com estes prompts e os 4 que faltavam entraram junto.
- Resumo por personagem: Anna (18, 393) · Bishop (23, 27, 394, 395, 396) · Froggy (47, 49) · Jiro (54, 55) · Kitsu (83) · Sashimi (103, 105, 107) · Skinny (115, 118) · Sofia (123, 124, 128, 129, 401) · Teevee (131, 133, 135, 136, 139, 140) · Zook (142, 144, 145, 150, 403).
