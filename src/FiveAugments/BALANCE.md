# Lista de balanceamento de augments (BAPBAP)

Nomes em inglês seguidos da tradução aproximada; números baseados na wiki da comunidade (wikiwiki.jp/bapbap e kaiketuu.com) — confira os valores no jogo antes de alterar.

> Nota (mod FiveAugments): por padrão (`onlyGoodAugments=true`) nenhum genérico ativo fica bloqueado — **Life For Power, Slow But Sturdy, Kamikaze, Speedy Weedy, Thorns, Vengeance, Tank, Double Random e Push and Pull** também são oferecidos. Só o quebrado `304` e o `359` Ultimate Recast (removido por balanceamento) nunca aparecem; os vaulted sem descrição (`82, 33, 65, 148, 138, 50`) também ficam de fora, e os 33 augments secretos por personagem entram só para o dono. Catálogo completo, status e config ficam em `docs/AUGMENTS.md` e `README.md`.

## 1. Ajustes prioritários (abusos / overtuned)

1. **Fire Wave + Fireball + Fire Wave Burn / Cooldown / Range** — pacote de dano em área que atravessa obstáculos e alvos, dispara em ataque básico (4,5 s, 220 de dano) e em habilidade (Fireball, 2,5 s, 220), e ainda herda os buffs de Fire Wave. Vira dano passivo constante e escala com crítico e efeitos on-hit. Sugestão: Fire Wave 160–170 de dano e 5,5 s de CD; Fire Wave Cooldown reduzir 1 s (não 2 s); Fireball herdar só 50% dos buffs de Fire Wave; burn escalando com o dano do projétil.
2. **Stop Hitting Yourself** — +175% de velocidade de ataque com 56 de auto-dano por ataque básico. O dano é trivial com lifesteal/escudo/regen e a velocidade alimenta todos os efeitos on-hit. Sugestão: +100–120% de velocidade; auto-dano = 2–2,5% da vida máxima (ou 30% do dano causado) e -30% de cura recebida enquanto ativo.
3. **Hitty Witty** — cada ataque básico reduz 1,8 s do CD de todas as habilidades (3 s no crítico), incluindo habilidades em slots de consumível. Com AS alta, habilidades ficam quase sem CD. Sugestão: 0,8–1,0 s (1,5–2 s no crítico), com CD interno de 0,5 s e sem afetar habilidades de item.
4. **HP Regen (4%/s) e Healing Skills (15% da vida máxima a cada 2,5 s)** — sustain demais, anula poke e DoT. Sugestão: HP Regen 2,5–3%/s (ou 4%/s só após 3 s sem tomar dano); Healing Skills 8–10% da vida máxima com 4 s de CD.
5. **Pacote defensivo: Recharging Shield, Protective Bubble, Precise Immunity, Metal Made** — Recharging Shield dá 450 de escudo a cada 4 s sem tomar dano (700 a cada 8 s com 2 stacks); Protective Bubble bloqueia um ataque a cada 6 s; Precise Immunity dá 5 s de invencibilidade por rodada; Metal Made dá 15% de redução e imunidade a CC por 5 s. Sugestão: Recharging Shield 300/6 s (2º stack 500/10 s); Protective Bubble 10–12 s; Precise Immunity 2,5–3 s; Metal Made 12% ou 4 s de duração.
6. **Takedown Tonic** — +20 de dano permanente por kill/assist, sem limite de stacks (perde só 50% ao morrer). Snowball em partidas longas. Sugestão: +10–12 por stack, teto de 10 stacks, ou perder 50% ao morrer e 25% ao fim da rodada.
7. **Invocações de valor garantido: Tank, Zombie Turrets, Workbench, Dronenator, Push and Pull, Ally Slime** — geram recursos/dano sem custo de ação. Sugestão: Tank com 200/450/200 de dano e revive a cada 2 rodadas; Zombie Turrets 30 s → 40 s e máximo de 2 torres; Workbench 15 s → 22–25 s com pool limitado; Ally Slime revive a cada 2 rodadas ou com menos HP.
8. **Ultimate Damage / Ultimate Hitty Witty / Primary For Ult** — multiplicadores de ultimate. Sugestão: Ultimate Damage +30% por stack (máx. 60%); Ultimate Hitty Witty reduzir 45–50% (ou 1x por rodada); Primary For Ult: CD da ultimate 2 s → 4–5 s e -20–25% de dano da ultimate.
9. **Firy Cape** — 3% da vida máxima por segundo em área favorece builds de HP. Sugestão: 1,5–2% da vida máxima (ou dano fixo + bônus de HP) e no máximo 1 tick por segundo por alvo.
10. **Blood Rune of Damage** — +50% de dano com apenas -700 de HP, aplicando até em dano fixo (Lightning Strike etc.). Sugestão: +35–40% e não aplicar a dano fixo/proc, ou teto de +40% de dano.
11. **Life For Power / Slow But Sturdy em personagens que convertem HP em dano (ex.: Chuck)** — +1000 HP com -33% de dano e +600 HP com -50 de velocidade viram só bônus em quem escala com HP. Sugestão: "o HP extra deste augment não é convertido em dano" (ou 50%); Life For Power -25% de dano; Slow But Sturdy +450 HP ou -35 de velocidade.
12. **Sticky Bomb** — 2º stack dá 370 de dano a cada 12,5 s (29,6 DPS), menos que o 1º (250 a cada 7 s = 35,7 DPS). Ajustar para 400–420 de dano ou 10 s de CD para manter a progressão.
13. **Kamikaze** — 75% da vida máxima do alvo em área ao morrer; troca barata por dano massivo. Sugestão: 40–50% da vida máxima (ou 300–400 fixo + 25% da vida máxima) e 1x por rodada.

## 2. Buffs / reworks (picks fracos ou mal desenhados)

- **Vengeance** — +2 de dano por 1% de vida perdida (máx. +40) é dominado por Damage (+60/+120). Subir para +3–4 por 1% (máx. 60–80) ou escalar com a vida máxima.
- **Thorns** — 20% refletido, mas com -25 de dano e +150 de HP. Subir para 25–30% do dano sofrido como dano verdadeiro ou remover o -25 de dano.
- **Speedy Weedy** — perde a habilidade tática por +110 de velocidade de movimento. Permitir a tática com 50% de eficácia ou subir para +130–140 de velocidade.
- **Metal Made** — 15% de redução e imunidade a CC por 5 s após a tática é nichado. Subir para 20% de redução + escudo de 100–150 ou 6 s de duração.
- **Double Random** — dois aleatórios têm variância altíssima (dois ótimos ou dois inúteis). Trocar por "escolha 2 entre 4" ou "2 aleatórios de tier inferior + 1 reroll grátis".
- **Duplicatas de estatísticas (Attack Speed, Damage, Health, Crit Damage, Lifesteal)** — retorno linear/cheio no 2º e 3º stack incentiva empilhar o mesmo augment. Aplicar retorno decrescente (ex.: 75% no 2º, 50% no 3º) para premiar variedade.

## 3. Ideias de novos augments (contra-jogo)

1. **Open Wound / Ferida Aberta** — habilidades aplicam 40% de redução de cura por 3 s (counter a HP Regen, Healing Skills e lifesteal).
2. **Shield Breaker / Quebra-Escudo** — ataques básicos causam +50% de dano em escudos e reduzem escudos recebidos em 30% por 2 s.
3. **Proportional Blade / Lâmina Proporcional** — ataques básicos causam +1,5–2% da vida máxima do alvo (com teto contra monstros/torres) para frear empilhamento de HP e Tanques.
4. **Construct Hunter / Caçador de Constructos** — +30% de dano contra invocações (turrets, slime, tank, armadilhas) e cura ou ouro ao destruí-las.
5. **Cold Blood / Sangue Frio** — -30% de cura e lifesteal recebidos, +15% de dano (tradeoff para builds de sustain).
6. **Free Step / Passo Livre** — -25% de duração de CC e uma limpeza de CC por rodada (counter a Lockdown, Tank e knockbacks).
7. **Execution / Execução** — +15–20% de dano contra alvos abaixo de 30% de vida, para fechar rodadas em vez de prolongar stall.
8. **Opportunist / Oportunista** — +20% de dano contra alvos atingidos por aliados nos últimos 2 s, incentivando jogo em equipe.
