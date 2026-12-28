# Catálogo completo de augments — BAPBAP 0.1.2

Gerado a partir do dump em runtime do build atual (fontes `PassiveSO` + `AugmentManager`, antes de qualquer injeção de outros mods).

## Legenda de status

| Status | Significado |
|---|---|
| **BOM** | Está no pool ativo do jogo e é oferecido pelo mod (se for genérico ou do personagem certo). |
| **BLOQUEADO (fraco)** | Está no pool ativo, mas seria removido por `onlyGoodAugments`. Atualmente nenhum genérico está nessa lista (todos liberados). |
| **BLOQUEADO (quebrado)** | `Broken=true` no build (preview/config quebrados). Sempre bloqueado, mesmo com `onlyGoodAugments=false`. |
| **NÃO ATIVO (vaulted)** | `ShowUI=true` porém fora do pool ativo (`InAll=false`). Não aparece por padrão; só entra via `extraAllowedIds` ou pelo catálogo de **secretos por personagem** (33 IDs em 11 personagens — só o dono pode rolar). Os vaulted sem descrição (`82, 33, 65, 148, 138, 50`) ficam sempre bloqueados. |
| **OCULTO/DEV** | `ShowUI=false` (augments ocultos/dev/legado). Só entram com `allowHiddenDev=true` ou `extraAllowedIds`. |

## Resumo

| Categoria | Qtd |
|---|---:|
| Total no catálogo | 418 |
| Ativos no pool atual (InAll=true) | 160 |
| — Genéricos ativos | 64 |
| — Por personagem, ativos | 96 |
| Não ativos / vaulted (ShowUI=true, InAll=false) | 229 |
| Ocultos / dev (ShowUI=false) | 29 |
| Bloqueados por fracos (entre os ativos) | 0 |
| Quebrados (`Broken=true`, sempre bloqueados) | 1 (304) |
| Vaulted liberados como secretos por personagem | 33 IDs em 11 personagens (só o dono pode rolar) |
| Vaulted sem descrição (sempre bloqueados) | 6 (82, 33, 65, 148, 138, 50) |
| Oferecidos por padrão (onlyGoodAugments=true, blockIncompatibleCharacters=true) | 160 ativos (64 genéricos + 96 por personagem; cada boneco vê 64 + os seus) + os 33 secretos do dono |

## Como o mod filtra (padrão)

- `onlyGoodAugments=true`: a lista de genéricos fracos/trap está vazia — todos os 64 genéricos ativos do jogo são oferecidos (`235` Life For Power e os outros 8 foram liberados).
- `blockIncompatibleCharacters=true`: um personagem só recebe os 64 genéricos + os augments ativos do próprio personagem (nada de augment ativo de outro boneco).
- `allowHiddenDev=false`: os 29 ocultos/dev ficam fora, exceto se liberados por config.
- `304` (`Broken=true`, sem nome/descrição) e `359` Ultimate Recast nunca aparecem (`AlwaysBlockedBrokenIds` no `AugmentRules.cs`: o `304` é quebrado e o `359` foi removido por balanceamento — forte demais em certos personagens; o `UltimateRecastFix` existe só como salvaguarda da descrição).
- Os vaulted sem descrição no build (`82, 33, 65, 148, 138, 50`) também são sempre bloqueados (`NoDescriptionVaultedIds`), no pool e fora do catálogo de secretos.
- Os **33 augments secretos por personagem** (vaulted com dono identificado, ex.: `83` Kitsu, `393` Anna, `133` Teevee, `401` Sofia, `396` Bishop) entram no pool **só para o personagem dono**, com 1 stack. A lista completa está no `README.md` e em `src/FiveAugments/SecretAugmentsModule.cs`.
- Config em `BAPBAP\UserData\FiveAugments.json` (`extraAllowedIds` libera ids específicos; `extraBlockedIds` bloqueia ids específicos).

---

## Genéricos (64 ativos)

### Genéricos bons (55)

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 77 | Explosive Tactics | BOM | Using your Tactical Ability spawns a explosive barrel. |
| 79 | Tactile Trap | BOM | Spawn a Bear Trap when using your Tactical Ability . |
| 94 | Stop Hitting Yourself | BOM | Your Basic Attack gains 175% Attack Speed, but you deal 56 Damage to yourself. |
| 96 | Recoil Blast | BOM | Store up to 1500 Damage taken. Use your Special Ability to deal 25% of the stored damage as extra Damage. +150 Health |
| 157 | Fireball | BOM | Your Abilities spawns a piercing fire ball that deals 220 Damage. 2,5s Cooldown. |
| 158 | Fire Wave | BOM | Your Basic Attack spawns a piercing fire ball that deals 220 Damage. 4,5s Cooldown. |
| 160 | Fire Wave Burn | BOM | Add a 4s second Burn to your Fire Wave. |
| 161 | Fire Wave Cooldown | BOM | Reduce the Fire Wave cooldown by 2s. |
| 166 | Fire Wave Range | BOM | Increase the Fire Wave projectile duration. |
| 175 | Lightning Sprint | BOM | When activating Lightning Strike, get Sprint for 2,2s. |
| 177 | Lightning Abilities | BOM | Your Abilities apply a 100 Damage Lightning Strike. +20 Cooldown Reduction -15% Attack Speed |
| 179 | Lightning Strike | BOM | Basic Attack has a 33% chance to apply a 100 Damage Lightning Strike. Crits will always trigger this effect. +15% Attack Speed -10 Cooldown Reduction |
| 191 | Blood Rune of Damage | BOM | Deals 50% additional damage but lower your Max HP by 700. Any bonus HP is transformed into bonus Damage. |
| 203 | Blood Hunt | BOM | Upon dealing damage, cause the target to Bleed. Gain Sprint and a damage buff when walking over blood. |
| 208 | Lock.down | BOM | Replace a Consumable Slot with an Ability: Apply chains to nearby targets and deal damage to them. |
| 209 | Dash.zip | BOM | Replace a Consumable Slot with an Ability: Dash a short distance in the direction you're moving. |
| 213 | Knock.bak | BOM | Replace a Consumable Slot with an Ability: Knock back nearby enemies. |
| 214 | Protec.zone | BOM | Replace a Consumable Slot with an Ability: Grants 500 Shield to you and nearby allies. |
| 215 | Reboot.exe | BOM | Replace a Consumable Slot with an Ability: Reset your cooldowns, but take 300 self damage. |
| 217 | Ally Slime | BOM | Summons an ally Royal Slime. |
| 230 | Berserk | BOM | For every 1% of missing Health, gains 1% Attack Speed and 0,4% Lifesteal. Caps at 20% Health. |
| 235 | Life For Power | BOM | Gain 1000 Health, but lose 33% Damage. |
| 236 | Slow But Sturdy | BOM | Gain 600 Health, but lose 50 Movement Speed. |
| 237 | Hp Regen | BOM | Regen 4% of your Max HP every second. |
| 252 | Damaging Blow | BOM | After using an ability, imbues your Basic Attack with additional 90% Damage. +25 Damage -150 Health |
| 263 | Explosive Charm | BOM | After killing a target, spawn an explosion that deals 100 Damage + 40% of opponents Max HP. +25 Damage |
| 267 | Firey Cape | BOM | Spawn fire around you, dealing 3% of your Max HP as Damage. +25 Movement Speed -10 Cooldown Reduction |
| 278 | Healing Skills | BOM | Upon hitting players with an ability, heal for 15% Max HP. 2.5s Cooldown. +150 Health -15% Attack Speed |
| 282 | Hitty Witty | BOM | Your Basic Attack reduces your Cooldown by 1,8s. Critical hits reduce it by 3s. +15% Attack Speed |
| 286 | Jelly Splash | BOM | Upon damaging a target, spawns a slowing jelly puddle. +15% Attack Speed -150 Health |
| 290 | Kamikaze | BOM | Self explode when killed, dealing 75% of the target's Max HP. +20 Cooldown Reduction |
| 293 | Primary For Ult | BOM | You cant use your Basic Attack , but your Ultimate Ability (E) has 2s Cooldown. |
| 295 | Lucky Dance | BOM | On Crit, gain Sprint for 2s. +25% Crit Chance -150 Health |
| 299 | Metal Made | BOM | Using your Tactical Ability makes you metal, causing you to take 15% less Damage and immune to cc for 5s. |
| 303 | Ability Damage | BOM | Gain 1 Damage when you use an ability. |
| 307 | Ultimate Damage | BOM | Your Ultimate Ability (E) deals an additional 40% Damage. |
| 315 | Primary Charging | BOM | Every 2 Basic Attack , empower the next one with an extra 250 Damage. -150 Health +15% Attack Speed |
| 318 | Protective Bubble | BOM | Blocks an incoming attack. 6s Cooldown. |
| 322 | Rapid Fire | BOM | After using an ability, your next 4 Basic Attack within 5s gain 90% Attack Speed. +20 Cooldown Reduction -20 Movement Speed |
| 324 | Recharging Shield | BOM | Gain 450 Shield after not taking damage for 4s. |
| 342 | Speedy Weedy | BOM | You cant use your Tactical Ability but you gain 110 Movement Speed. |
| 346 | Sticky Bomb | BOM | Every 7s, dealing damage applies a sticky bomb to your target, dealing 250 Damage and applying Slow. |
| 351 | Thorns | BOM | Reflect 20% of damage taken. -25 Damage +150 Health |
| 347 | Style Factor | BOM | On player kill, reset your cooldowns and gain Sprint. |
| 350 | Takedown Tonic | BOM | On player kill or assist, gain 20 Damage. Loses 50% of the buff on death. +25 Cooldown Reduction |
| 353 | Toxic Tempo | BOM | Using an Ability adds 3 stacks of Poison to your next Basic Attack . +20 Cooldown Reduction -150 Health |
| 356 | Ultimate Hitty Witty | BOM | Your Ultimate Ability (E) hits reduces its Cooldown by 80%. |
| 361 | Vengeance | BOM | For every 1% of missing Health, gains 2 Damage. Caps at 20% Health. |
| 365 | Workbench | BOM | Every 15s, generate a random consumable. |
| 369 | Zombie Turrets | BOM | Gain a Turret every 30s. Killing a player spawns a Turret. -150 Health |
| 375 | Attack Speed | BOM | +40% Attack Speed |
| 376 | Cooldown Reduction | BOM | +60 Cooldown Reduction |
| 377 | Crit Chance | BOM | +35% Crit Chance |
| 378 | Crit Dmg | BOM | +35% Crit Dmg +15% Crit Chance |
| 379 | Damage | BOM | +60 Damage |
| 381 | Health | BOM | +350 Health |
| 382 | Lifesteal | BOM | +25% Lifesteal |
| 384 | Movement Speed | BOM | +40 Movement Speed |
| 404 | Swapp.er | BOM | Replace a Consumable Slot with an Ability: Projectile that swaps positions with its target, doing damage to enemies or healing allies. |
| 405 | Tank | BOM | Spawn a tank? |
| 407 | Double Random | BOM | Gain 2 random augments for the price of 1! -10 Cooldown Reduction |
| 408 | Dronenator | BOM | Gives a drone consumable every 25s seconds. |
| 415 | Precise Immunity | BOM | Once every round, after 20s gain Invulnerability for 5s. |
| 417 | Push and Pull | BOM | Every 25s, gain either a baseball bat or a harpoon. |

### Genéricos bloqueados por fracos (0)

Nenhum — todos os genéricos ativos do jogo são oferecidos (só `304`, quebrado, e `359` Ultimate Recast, removido por balanceamento, continuam sempre fora).

---

## Por personagem

### Kitsu (charId 0) — 10 ativos, 2 não ativos, 0 ocultos

**Ativos no pool (10)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 75 | Bounce Shot | BOM | Your Basic Attack can bounce up to 5 times on walls. |
| 76 | Bouncy Ult | BOM | Your Ultimate Ability (E) now bounces 15 times, and no longer goes through walls. |
| 78 | Extra Mileage | BOM | Increase your Basic Attack range by 160%. |
| 81 | Charge Pulsar | BOM | Your Special Ability increase the size over time. +25 Damage |
| 84 | Trilunar Barrage | BOM | Your Special Ability creates a barrier of arrows. +20 Cooldown Reduction |
| 85 | Ult Trail | BOM | Your Ultimate Ability (E) leaves a trail dealing 60 Damage and applying Slow. |
| 86 | Vanish | BOM | After using your Tactical Ability , become invisible and gain Sprint for 2s. +20 Cooldown Reduction |
| 88 | Scatter Shot | BOM | Your Basic Attack fires 2 extra projectiles but deals 70% of the Damage. |
| 89 | Scatter Shot | BOM | Add 2 extra projectiles to your Basic Attack that deal 70% of the Damage. |
| 93 | Ultra Violet | BOM | Your Basic Attack goes through targets. +15% Attack Speed |

**Não ativos / vaulted do personagem (2) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 82 | Healing Shot | NÃO ATIVO (vaulted) | — |
| 83 | Repel | NÃO ATIVO (vaulted) | Your Movement Ability knocks back opponents |

### Anna (charId 1) — 5 ativos, 3 não ativos, 0 ocultos

**Ativos no pool (5)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 16 | Dash Overdrive | BOM | Your Tactical Ability dash goes further. |
| 17 | DIE, DIE, DIE! | BOM | Ultimate Ability (E) radius increased. |
| 20 | Machine Gun | BOM | Increase the amount of bullets on your Basic Attack to 31, but the recharge time is also increased. |
| 21 | Precision Shot | BOM | Your Special Ability is a single shot and has a really long range. +25 Damage |
| 22 | Reset Bullets | BOM | Hitting 3 Basic Attack bullets in quick succession resets the Cooldown of your Tactical Ability . |

**Não ativos / vaulted do personagem (3) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 18 | Flaming Dash | NÃO ATIVO (vaulted) | Your Tactical Ability leaves behind a trail of fire dealing 100 Damage every 0,5s. |
| 19 | High Speed | NÃO ATIVO (vaulted) | Gain movement speed, but you can't use your Movement Ability anymore. |
| 393 | Tornado Blast | NÃO ATIVO (vaulted) | Your Ultimate Ability (E) now pulls enemies in and inflicts Stun at the start. |

### Chuck (charId 2) — 9 ativos, 1 não ativos, 1 ocultos

**Ativos no pool (9)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 29 | Final Reset | BOM | Your Ultimate Ability (E) resets all ability cooldowns. |
| 30 | Ducky Jump | BOM | Increase the range on your Tactical Ability by 200%. |
| 31 | Chuck Hug | BOM | Your Tactical Ability impact radius is increased to 4,5 and pulls targets. |
| 32 | Locker Slam | BOM | Your Special Ability pushes targets away and applies Stun if they hit a wall. |
| 34 | Raidboss | BOM | While your Ultimate Ability (E) is active, gains 500 Health and become twice as big. +150 Health |
| 239 | Titan's Tradeoff | BOM | Gain Damage but lose Movement Speed based on how big you are. +150 Health |
| 271 | Vitality Growth | BOM | Regen 2% of your Max HP every second. You grow your size based on your Max HP. +150 Health |
| 274 | Gravitational Orbit | BOM | Become bigger and get an orbit around you that pulls targets. The pull force increases based on how big you are. +150 Health |
| 305 | Push Punch | BOM | Your Basic Attack pushes enemies back, and gives you a brief Sprint. |

**Não ativos / vaulted do personagem (1) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 33 | Rage Wade | NÃO ATIVO (vaulted) | — |

**Ocultos/dev do personagem (1) — só com allowHiddenDev=true ou extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 241 | Gigantic | OCULTO/DEV | Become gigantic |

### Sashimi (charId 3) — 9 ativos, 3 não ativos, 0 ocultos

**Ativos no pool (9)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 102 | Jelly Fishing | BOM | Randomly Spawn Bouncy Jelly Fish around the map. If you or allies hit them, heal for 15% of Max HP. |
| 104 | Bounce and Roll | BOM | Your Tactical Ability now bounces on walls. |
| 106 | Earthquake | BOM | Your Ultimate Ability (E) creates a delayed earthquake that deals 125 Damage per 1s and lasts for 4s. |
| 108 | Bubble Module | BOM | When you use an ability, grant a bubble shield to you and your nearby allies. |
| 109 | Overcharge | BOM | Your Tactical Ability can now be overcharged, increasing the range and damage by up to 100%. |
| 110 | Shield Roll | BOM | Your Tactical Ability grants you a 300 Shield when hitting enemies. When passing through allies, shields both of you. |
| 111 | Slam Stun | BOM | Your Basic Attack combo finisher applies Stun. |
| 112 | Teleportation Module | BOM | Your Ultimate Ability (E) can now be recasted to teleport to the starting jump location. |
| 362 | Water Shield | BOM | Upon taking damage gains Water Shield: 15% Max HP shield and applies Slow to opponents around you. 4s Cooldown. |

**Não ativos / vaulted do personagem (3) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 103 | Big Boom | NÃO ATIVO (vaulted) | Your Basic Attack combo finisher is bigger and slows. |
| 105 | Clap Clap | NÃO ATIVO (vaulted) | Your Secondary Ability no longer stuns, but gives allies and yourself extra damage for 3 seconds. |
| 107 | Macro Module | NÃO ATIVO (vaulted) | Your Ultimate is now larger and does more damage, but doesnt knock up. |

### Kiddo (charId 4) — 6 ativos, 2 não ativos, 0 ocultos

**Ativos no pool (6)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 62 | Auto Shield | BOM | Your Tactical Ability is automatically casted. Increase Shield amount by 200, Cooldown is reduced by 6s and you sprint faster. |
| 63 | Blazing Crator | BOM | Using Tactical Ability or Ultimate Ability (E) will automatically trigger your Special Ability . |
| 64 | Calamity Meteor | BOM | Your Ultimate Ability (E) radius is massive and deals an additional 300 Damage but the cast time is increased. |
| 66 | Meteor Shower | BOM | Your Ultimate Ability (E) now launches 5 smaller meteors in a wider area. |
| 67 | Rising Flame | BOM | Your Tactical Ability now launches you into the air for a short period of time. |
| 68 | Thorny Shield | BOM | Your Tactical Ability grants 75% Thorns. |

**Não ativos / vaulted do personagem (2) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 65 | Heating Up | NÃO ATIVO (vaulted) | — |
| 69 | Visions in the Flames | NÃO ATIVO (vaulted) | Your Secondary Ability reveals enemies. |

### Zook (charId 5) — 4 ativos, 6 não ativos, 0 ocultos

**Ativos no pool (4)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 143 | Charged Shot | BOM | Your Special Ability can now be charged, increasing range, rocket speed and damage by up to 200%. |
| 146 | Central Turret | BOM | Your Ultimate Ability (E) spawns an ally turret in the center. |
| 147 | More Mines | BOM | Your Ultimate Ability (E) can be recasted. |
| 149 | Perma Homing | BOM | Special Ability lasts forever but is slower. +25 Damage |

**Não ativos / vaulted do personagem (6) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 142 | Bigger Explosions | NÃO ATIVO (vaulted) | Primary Attack explosions are bigger. |
| 144 | Evacuate | NÃO ATIVO (vaulted) | Your Movement Ability knocks enemies away and grants Sprint. |
| 145 | Lmb Mines | NÃO ATIVO (vaulted) | Your Basic Attack now spawns 3 mines that deal 200 Damage. Adds 1s Cooldown. |
| 148 | Multi-Missile | NÃO ATIVO (vaulted) | — |
| 150 | Super Powered Mine | NÃO ATIVO (vaulted) | Your Ultimate creates one big mine. |
| 403 | Big Jump | NÃO ATIVO (vaulted) | Your Tactical Ability deals more damage, is larger, and can go further. |

### Skinny (charId 6) — 8 ativos, 2 não ativos, 0 ocultos

**Ativos no pool (8)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 113 | 360 Scythe | BOM | Your Basic Attack now hits in a 360 around you. +15% Attack Speed |
| 114 | Big Scythe | BOM | Your Basic Attack is now bigger. +15% Attack Speed |
| 116 | Longcon Ambush | BOM | For every 0,1s you are in stealth, increase your next Basic Attack or Ability damage by 2,5%, up to 300%. |
| 117 | Restealth | BOM | Using an ability while stealth is active retriggers stealth one time. -150 Health |
| 119 | Seismic Slash | BOM | You no longer dash when using Ultimate Ability (E) and the cast time is longer, but the area it hits is massive. |
| 120 | Sleep Touch | BOM | While Tactical Ability is active, your Special Ability applies Sleep for 1,5s. |
| 121 | Sneaky | BOM | Tactical Ability duration increased by 5s. |
| 238 | Walking Boots | BOM | You're no longer slowed while using Basic Attack . +15% Attack Speed |

**Não ativos / vaulted do personagem (2) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 115 | Master of Shadows | NÃO ATIVO (vaulted) | At the start of each round and on kill go invisible. |
| 118 | Scythe Storm | NÃO ATIVO (vaulted) | Your Primary Attack is now a ranged projectile, but does 20% less damage. |

### Froggy (charId 7) — 9 ativos, 2 não ativos, 0 ocultos

**Ativos no pool (9)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 40 | Big Swamp | BOM | Ultimate Ability (E) is now wider and goes through obstacles. |
| 41 | Execute Dash | BOM | Your Ultimate Ability (E) executes players under 20% Health. On kill, heals you for 25% of your Health. -25 Movement Speed |
| 42 | Healing Hop | BOM | Using your Tactical Ability spawns a healing zone that heals 8% of your Max HP per 0,5s. |
| 43 | Healthy Leap | BOM | Your Tactical Ability now does 15% of your Max HP as additional damage and heals you for 10% of your Max HP. +150 Health -25 Movement Speed |
| 44 | Healthy Tongue | BOM | Your Special Ability now deals an additional 15% of your Health as Damage, and applies Stun for 0,5s. +150 Health |
| 45 | Hippity Hop | BOM | Your leap can be recasted, but deals 75% less Damage. |
| 46 | Licky Wicky | BOM | Your Special Ability doesn't pull froggy, but deals an extra 250 Damage. On hit, lowers 3,5s Cooldown. +25 Movement Speed |
| 48 | Tongue Pull | BOM | Your Special Ability now pulls targets toward you. |
| 399 | Extendo Tongue | BOM | Extends your Special Ability range by 33%. |

**Não ativos / vaulted do personagem (2) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 47 | One Two Dagger | NÃO ATIVO (vaulted) | Your third Basic Attack hits all targets |
| 49 | Yuck | NÃO ATIVO (vaulted) | Using your Special Ability tonge in a wall gives your next Basic Ability an extra 100 Damage and applies Snare |

### Teevee (charId 8) — 4 ativos, 8 não ativos, 0 ocultos

**Ativos no pool (4)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 130 | Clone Duration | BOM | Increase clones duration by 2,5s. |
| 132 | Clone Dps | BOM | Your clones deal damage around themselves. |
| 134 | Extra Swap | BOM | Your Tactical Ability can swap clones one additional time. |
| 141 | Extra Clone | BOM | Your Tactical Ability and Ultimate Ability (E) now spawn an extra clone, but they deal 30% less Damage. |

**Não ativos / vaulted do personagem (8) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 131 | Clone Tether | NÃO ATIVO (vaulted) | Spawn tethers to your clones that deal 75 Damage to enemies. |
| 133 | Clone Bomb | NÃO ATIVO (vaulted) | Your Secondary Ability now places bombs on you and your clone dealing 350 Damage 1 damage scaling. 4 radius. After a delay of 1 seconds. |
| 135 | Laser Stun | NÃO ATIVO (vaulted) | Hitting an enemy with your laser 3 times within 3 seconds stuns them for 1 seconds. |
| 136 | More Lasers | NÃO ATIVO (vaulted) | Your Secondary Ability is now faster, and can be recast, but it does less damage. |
| 137 | Little Big Laser | NÃO ATIVO (vaulted) | Your Secondary Ability is now faster, and has its cooldown reduced, but you can no longer use LMB. |
| 138 | Scatter Shot | NÃO ATIVO (vaulted) | — |
| 139 | Swap Dmg | NÃO ATIVO (vaulted) | When swapping with a clone, deal damage to targets in between you and your destination. |
| 140 | Ultimate Clone | NÃO ATIVO (vaulted) | Your Ultimate clone does extra damage and has increased duration. |

### Sofia (charId 9) — 6 ativos, 4 não ativos, 1 ocultos

**Ativos no pool (6)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 122 | Burning Dash | BOM | You can recast your Tactical Ability up to 5 times. |
| 123 | Combustion | BOM | Your Ultimate Ability (E) costs 1 stack instead of 3, but deals 70% of its Damage. |
| 125 | Fiery Counter | BOM | If your counter is hit, you gain a full charge for your Ultimate Ability (E). |
| 126 | Flame Portal | BOM | Your Ultimate Ability (E) hits now teleport you to the target. |
| 402 | Pyroblast | BOM | Your Ultimate Ability (E) deals 200 additional damage and pierce walls, but requires 5 stacks to charge. |
| 412 | Thousand Cuts | BOM | Apply a stacking debuff to enemies upon damaging them, increasing your damage by 10% on the target for each stack. |

**Não ativos / vaulted do personagem (4) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 124 | Crushing Blow | NÃO ATIVO (vaulted) | Your Primary Attack combo finisher is slower, but does more damage. |
| 128 | Revenge | NÃO ATIVO (vaulted) | For 3 seconds after countering, gain 50 damage for each time your counter was hit. |
| 129 | Stacking Dash | NÃO ATIVO (vaulted) | Hitting an enemy with your Movement Ability dash grants 20 damage to all future dashes this round. |
| 401 | Parry Blast | NÃO ATIVO (vaulted) | Your Special Ability explodes dealing 200 Damage and inflicting Stun. |

**Ocultos/dev do personagem (1) — só com allowHiddenDev=true ou extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 127 | old pyro blast | OCULTO/DEV | — |

### Jiro (charId 10) — 6 ativos, 3 não ativos, 0 ocultos

**Ativos no pool (6)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 51 | Concuss | BOM | Enemies knocked into a wall by your Ultimate Ability (E) take bonus damage and applies Stun |
| 52 | Deflecting Kick | BOM | Your Ultimate Ability (E) creates a shield in front of you that reflects projectiles and lasts for 4s. |
| 53 | Door Dash | BOM | Hitting an enemy with your Tactical Ability resets its Cooldown. Can't hit the same target twice. |
| 56 | Starter Dish | BOM | Your initial Basic Attack kick now has an impulse dash and deals an extra 100 Damage |
| 57 | Send Noods | BOM | Hitting opponents with Abilities will spawn a Tasty Ramen that heals 300 Health. |
| 410 | Noodle Combo | BOM | Hitting an enemy with 3 abilities within 2 seconds deals an additional 25% of their max HP as damage. |

**Não ativos / vaulted do personagem (3) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 50 | Broth Wave | NÃO ATIVO (vaulted) | — |
| 54 | You dropped this | NÃO ATIVO (vaulted) | Hitting targets with ult, makes them drop a consumable |
| 55 | Flurry of Kicks | NÃO ATIVO (vaulted) | On hit with your Basic Attack, gain 30% Attack Speed. Resets after not attacking for 3 seconds. |

### Bishop (charId 11) — 4 ativos, 5 não ativos, 0 ocultos

**Ativos no pool (4)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 24 | Life Bind | BOM | Gain 50 Max HP whenever your counter is hit. Resets per round. |
| 25 | Hunger Range | BOM | Your Special Ability range is drastically increased |
| 26 | Munch | BOM | Your Special Ability now pulls enemies to the center, and applies a tether to them. |
| 28 | Retribution Link | BOM | Your counter now applies a tether to enemies that hit it. |

**Não ativos / vaulted do personagem (5) — só com extraAllowedIds**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 23 | Big Mouth | NÃO ATIVO (vaulted) | Increases the mouth's size by 15%. |
| 27 | Tether of Agony | NÃO ATIVO (vaulted) | Your tethers now applies a 20% Amplify. |
| 394 | Bad Breath | NÃO ATIVO (vaulted) | Your Special Ability now leaves behind a smoke bomb that deals 600 Damage over 6,0s. |
| 395 | Fear Blast | NÃO ATIVO (vaulted) | Your Ultimate Ability (E) now inflicts Fear for 0.75s at the start. |
| 396 | Shiny Teeth | NÃO ATIVO (vaulted) | Your Special Ability now applies a blind for 4s. |

### Eve (charId 12) — 6 ativos, 0 não ativos, 0 ocultos

**Ativos no pool (6)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 36 | Explosive Ice Block | BOM | Your Tactical Ability now explodes after 1,5s, dealing 30% of the target's Max HP and inflicting Stun. |
| 37 | Freezing Heal | BOM | Applying Freeze will grant you a 100 Health + 11% of Max HP heal. |
| 38 | Glacial Slide | BOM | Your Tactical Ability makes you slide and spawns frozen floor underneath |
| 39 | Ice Skating | BOM | Taking damage grants you Sprint for 2,5s leaving a ice trail. 5s Cooldown. |
| 397 | Frost Detonation | BOM | Freezing a target will detonate an explosive on them dealing 250 Damage when it ends. |
| 398 | Long Shot | BOM | Special Ability has increased range and deals up to 100% more damage based on distance traveled, but the base damage is reduced by 60. |

### Kat (charId 13) — 5 ativos, 0 não ativos, 0 ocultos

**Ativos no pool (5)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 58 | Hissing Cats | BOM | Seus gatos passam a perseguir inimigos e causam dano equivalente a 22% da sua vida máxima com o mod (20% no jogo base). |
| 59 | Polymorph Heal | BOM | Ao aplicar Polymorph, gera um gato de cura. Esse gato cura 15% a mais com o mod. |
| 60 | Twin Kittens | BOM | O especial ganha uma reconjuração e usa multiplicador de dano de 80% com o mod (75% no jogo base). |
| 61 | Feline Surge | BOM | Spawn healing cats when hitting targets with your Ultimate. The power of your spawned cats is increased by 33%. |
| 400 | Telecat | BOM | Your Ultimate Ability (E) can now be recasted to teleport to the cats location. |

No Training, **Gato de Resgate** é uma opção experimental do mod fora do catálogo do jogo. O projétil do E causa 50% do dano e gera um gato no primeiro inimigo atingido. Com Hissing Cats, o gato é agressivo.

### Rocky (charId 14) — 5 ativos, 0 não ativos, 0 ocultos

**Ativos no pool (5)**

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 97 | Big Rock | BOM | Increases your size, and the size of your Ultimate Ability (E). +150 Health |
| 98 | Charged Rock | BOM | Your Special Ability can now be charged, increasing range, rock speed and damage by up to 125%. |
| 99 | More Rocks More Muscle | BOM | Your Ultimate Ability (E) deals bonus damage based on how much bonus HP you have. 10 Bonus HP = 7 Bonus Damage. +150 Health |
| 100 | Valley Trick | BOM | Your Tactical Ability can be recasted. |
| 101 | Mountain Shield | BOM | Upon taking damage gain a Mountain Shield: 15% Max HP shield and recharges your Special ability. |

---

## Não ativos sem dono identificado (188)

Augments `ShowUI=true` e `InAll=false` (vaulted/legado) cujo asset não traz o nome de um personagem (`P_CharAugment_<Boneco>_...`). Inclui o quebrado 304, o 359 Ultimate Recast e vários augments antigos/genéricos. Não aparecem por padrão; só entram via `extraAllowedIds` (e nunca os sempre bloqueados: `304`, `359` e os sem descrição `82, 33, 65, 148, 138, 50`). Os vaulted com dono identificado que o mod libera são os 33 secretos por personagem (ver `README.md`).

| ID | Nome | Status | Descrição |
|---:|---|---|---|
| 10 | Cooldown Reduction Buff | NÃO ATIVO (vaulted) | Gain a persistent Cooldown Reduction |
| 11 | Damage Buff | NÃO ATIVO (vaulted) | Gain a persistent Damage |
| 12 | Health Buff | NÃO ATIVO (vaulted) | Gain a persistent Health Percent |
| 13 | Move Speed Buff | NÃO ATIVO (vaulted) | Gain a persistent Movement Speed |
| 14 | Berserker Cap | NÃO ATIVO (vaulted) | Increases berserkers cap to 50%. |
| 15 | Vengeance | NÃO ATIVO (vaulted) | Gain an additional 2 Damage per percent of hp lost. |
| 35 | Chuck Screen Snare | NÃO ATIVO (vaulted) | Inflicts a Snare for 0,3s seconds when you use your Secondary Ability. |
| 70 | Kitsu Heavy Critter | NÃO ATIVO (vaulted) | Any attack speed is converted into damage. Gain 100% crit chance. +100% Crit Chance |
| 71 | Big Shot 1 | NÃO ATIVO (vaulted) | #Bullet size increased by 60% |
| 72 | Big Shot 2 | NÃO ATIVO (vaulted) | Bullet size increased by 80%, and pushes back targets |
| 73 | Big Shot 3 | NÃO ATIVO (vaulted) | Bullet size increased by 100%, and pushes back targets |
| 74 | Blind Shot | NÃO ATIVO (vaulted) | Increases the damage of your projectile by 30%, but adds random spread by 16%. +34% Crit Chance |
| 80 | Hawk Shot | NÃO ATIVO (vaulted) | Projectile damage scales with distance traveled. Ranges from 150 - 1000 Damage based on distance. |
| 87 | MoonCall Plus | NÃO ATIVO (vaulted) | Increases the duration of your MoonCall by 5s seconds. |
| 90 | Scatter Shot 3 | NÃO ATIVO (vaulted) | — |
| 91 | Arrow Split | NÃO ATIVO (vaulted) | Arrows split into 2 on impact |
| 92 | Multi Shot | NÃO ATIVO (vaulted) | — |
| 95 | Weakening Aura | NÃO ATIVO (vaulted) | Weaken enemies for 20% within 5 range. |
| 151 | Damage Cap | NÃO ATIVO (vaulted) | Cap any damage taken to a max of 700. +150 Health -25 Damage |
| 152 | Damage Cap Stun | NÃO ATIVO (vaulted) | When Damage Cap has triggered, apply Stun to the attacker. 5s Cooldown. |
| 153 | Money Is Health | NÃO ATIVO (vaulted) | Gain 1 Health for every 1 you have. Bonus caps at 400 (400 Health). |
| 154 | On Damaged Delay | NÃO ATIVO (vaulted) | Once taking damage, apply Delay for 0,5s seconds to the attacker. |
| 155 | On Damaged Stun | NÃO ATIVO (vaulted) | — |
| 156 | Xtra Xtra Bulk | NÃO ATIVO (vaulted) | For every bonus 10 Health, gain an additional 4 Health. |
| 159 | Fire Wave AoE | NÃO ATIVO (vaulted) | Spawn an explosion dealing 50 Damage when fire wave hits. 0,2 damage scaling. 2 radius. |
| 162 | Fire Wave Damage | NÃO ATIVO (vaulted) | +220 Damage. +0,3 Dmg Scaling. |
| 163 | Fire Wave Pure | NÃO ATIVO (vaulted) | +120 Damage, +0,3 damage scaling, +0,2 range, -1,5s cooldown. You cannot use abilities anymore. 1 |
| 164 | Fire Wave Through | NÃO ATIVO (vaulted) | Fire wave passes through enemies |
| 165 | Fire Wave Obstacle | NÃO ATIVO (vaulted) | Fire wave passes through obstacles |
| 167 | Fire Wave Size | NÃO ATIVO (vaulted) | Your fire wave becomes +1,5% bigger |
| 168 | Fire Wave Stun | NÃO ATIVO (vaulted) | Fire wave now applies a +0,5s second Stun |
| 169 | Lightning Abilities | NÃO ATIVO (vaulted) | Your Abilities apply a 0,1s Lightning Strike. |
| 170 | Lightning Basic Attacks | NÃO ATIVO (vaulted) | Chain lighting can be applied from basic attacks, every 3,5s seconds. |
| 171 | Lightning Crit | NÃO ATIVO (vaulted) | #Lighting Strike can deal critical hits. |
| 172 | Lightning Damage | NÃO ATIVO (vaulted) | Lighting Strike deals an extra 120 Damage. |
| 173 | Lightning Expose | NÃO ATIVO (vaulted) | Applies Exposed to lighting targets for 2,5s seconds. |
| 174 | Lightning Range | NÃO ATIVO (vaulted) | Chain lighting area increased by 5 meters. |
| 176 | Winsoo's Lighting Blade | NÃO ATIVO (vaulted) | Get an extra 50% Attack Speed for 3s seconds as you hit the same target. Stacks to a max of 2 times. |
| 178 | Lightning Strike | NÃO ATIVO (vaulted) | — |
| 180 | Critical Poison | NÃO ATIVO (vaulted) | Applying a stack of poison with a crit, makes the poison deal 2x damage. |
| 181 | Poison Dmg | NÃO ATIVO (vaulted) | Increases Poison Damage by 5 Damage |
| 182 | Poison Duration | NÃO ATIVO (vaulted) | Increases Poison duration by 2,5 seconds. -25 Damage +25 Movement Speed |
| 183 | Poison Explosion | NÃO ATIVO (vaulted) | Applying a poison has a 10% chance to inflict an additional 150 Damage. |
| 184 | Poison Hit | NÃO ATIVO (vaulted) | Your primary attacks will deal 5% Damage% extra damage to poison targets. |
| 185 | Poison Shield | NÃO ATIVO (vaulted) | Poison shields you for 100% of its damage for 5 seconds. -25 Damage +20 Cooldown Reduction |
| 186 | Poison Slow | NÃO ATIVO (vaulted) | Poison now slows by 10% |
| 187 | Close Quarters Reduction | NÃO ATIVO (vaulted) | Gain 3% mitigation for each enemy nearby. |
| 188 | Exposing Hit | NÃO ATIVO (vaulted) | When your shield recharges, your next damaging ability will also inflict a 25% expose for 2s seconds. |
| 189 | Shield Stun | NÃO ATIVO (vaulted) | When your shield recharges, your next damaging ability will also stun for 0,5s seconds. |
| 190 | Weakening Hit | NÃO ATIVO (vaulted) | When your shield recharges, your next damaging ability will also inflict a 20% weaken for 1s seconds. |
| 192 | Blood Rune of Lifestealing | NÃO ATIVO (vaulted) | Lowers max HP by 600, but gains +85% lifesteal. |
| 193 | Blood Rune of Explosions | NÃO ATIVO (vaulted) | On kill, explode. |
| 194 | Blood Rune of Gold | NÃO ATIVO (vaulted) | On kill, gain gold. |
| 195 | Blood Rune of Shield | NÃO ATIVO (vaulted) | On kill, gain a shield |
| 198 | Sin Damage | NÃO ATIVO (vaulted) | +10 extra damage |
| 199 | Fish and Rips | NÃO ATIVO (vaulted) | You are under water. |
| 200 | Pixel | NÃO ATIVO (vaulted) | Pixel |
| 201 | Black & Blood | NÃO ATIVO (vaulted) | Bleed for the next 4 sec after taking damage, or constantly while below 40% HP. You are able to dive into blood. Charge up your dive meter by dealing damage. |
| 202 | Bleeding | NÃO ATIVO (vaulted) | You are Bleeding! |
| 204 | SinLives | NÃO ATIVO (vaulted) | Once dying, you will respawn in a random place. |
| 205 | iTile | NÃO ATIVO (vaulted) | Can't be effected by iTile for 30s. |
| 206 | Invulnerable | NÃO ATIVO (vaulted) | Invulnerable |
| 207 | Atk.Speed | NÃO ATIVO (vaulted) | Gain an Ability. Empower your next fire wave to be bigger and hit multiple targets. |
| 210 | Emp.Fire | NÃO ATIVO (vaulted) | Gain an Ability. Empower your next fire wave to be bigger and hit multiple targets. |
| 211 | Grav.it | NÃO ATIVO (vaulted) | Replace a Consumable Slot with an Ability: For 3.5s, create a gravity zone that pulls enemies towards you. |
| 212 | Hp.Bonus | NÃO ATIVO (vaulted) | Gain an Ability. Gain a buff that increases your max HP for 5 seconds. |
| 216 | Virus.exe | NÃO ATIVO (vaulted) | Replace a Consumable Slot with an Ability: For 2.5s, any damage you deal applies 2 stacks of Poison. |
| 218 | 52 Pickup | NÃO ATIVO (vaulted) | Picking up a power up permanently increases your HP |
| 219 | Acid Reload | NÃO ATIVO (vaulted) | #Every 5s, dealing damage inflicts Poison. |
| 220 | Aggro Shield | NÃO ATIVO (vaulted) | #On Shield, gain a 25% damage buff. |
| 221 | Applied Burn | NÃO ATIVO (vaulted) | Every 4 seconds, Basic attack applies Burn for Burn seconds. |
| 222 | Applied Poison | NÃO ATIVO (vaulted) | On cd, apply poison |
| 224 | Atk Speed x Move Speed | NÃO ATIVO (vaulted) | Gain 20% of your extra Attack Speed as move speed, and 200% of your Movement Speed as attack speed. |
| 225 | Atmas Bag | NÃO ATIVO (vaulted) | Gain 2.5% of your health as damage. |
| 226 | Orbiting Stars | NÃO ATIVO (vaulted) | Stars that deal Damage damage orbit around you. |
| 227 | Bank2Win | NÃO ATIVO (vaulted) | #Gain some damage reduction per gold you have. |
| 228 | BAP Coin | NÃO ATIVO (vaulted) | Win the game with this equipped and take a screenshot to earn a BAP Coin! |
| 229 | Bapper Slayer | NÃO ATIVO (vaulted) | Hitting the same target will add stacks for 3s seconds. When reaching 3 stacks, inflict 50 Damage to the target. |
| 231 | Berserk | NÃO ATIVO (vaulted) | For every 1% of missing Health, gains 0,5% Attack Speed and 0,2% Lifesteal. Caps at 30% Health. |
| 232 | Blood Berserk | NÃO ATIVO (vaulted) | Berserking |
| 233 | Death Skull | NÃO ATIVO (vaulted) | Hit someone else to give them the Skull. |
| 234 | Box | NÃO ATIVO (vaulted) | #Spawn 3 Rare or better items. |
| 240 | Chosen Shovel | NÃO ATIVO (vaulted) | Basic Attack spawn a shovel that hits enemies. |
| 242 | Cooldown Tradeoff | NÃO ATIVO (vaulted) | Gain 60% Attack Speed but your Special Ability has an additional 6s Cooldown. |
| 243 | Cooldown Tradeoff | NÃO ATIVO (vaulted) | Gain 60% Attack Speed but your Movement Ability has an additional 8s Cooldown. |
| 244 | Cooldown Tradeoff | NÃO ATIVO (vaulted) | Gain 60% Attack Speed but your Ultimate Ability has an additional 20s Cooldown. |
| 245 | Crit Atk Spd | NÃO ATIVO (vaulted) | On Crit, gain 10% Attack Speed for 2s seconds. |
| 246 | Crit Expose | NÃO ATIVO (vaulted) | On Crit, apply Exposed to the target for 2s seconds. +25% Crit Chance |
| 247 | Critical Ability | NÃO ATIVO (vaulted) | Enable abilities to crit. Gain 18% Crit Chance. |
| 248 | Critical Ability | NÃO ATIVO (vaulted) | Enable abilities to crit. Gain 18% Crit Chance. |
| 249 | Crit KnockBack | NÃO ATIVO (vaulted) | On Crit, apply Push to the target for 2s seconds. +25% Crit Chance |
| 250 | Crit Shield | NÃO ATIVO (vaulted) | On Crit, gain Shield for 2s seconds. +25% Crit Chance |
| 251 | Damage Stacks | NÃO ATIVO (vaulted) | Gain 15 Dmg per stack. |
| 253 | Damaging Blow | NÃO ATIVO (vaulted) | — |
| 255 | Defensive Bear Trap | NÃO ATIVO (vaulted) | — |
| 256 | Digger's Curse | NÃO ATIVO (vaulted) | You are not the chosen one. |
| 258 | Emergency Freeze | NÃO ATIVO (vaulted) | At less than 25% health, apply Frozen to everything around you for 3. |
| 259 | Emergency Heal | NÃO ATIVO (vaulted) | When your hp drops below 20%, heal for 200 Health. 5s Cooldown. |
| 260 | Empowering Freeze | NÃO ATIVO (vaulted) | #After using your Movement Ability, your next Basic Attack applies Freeze. |
| 261 | Executioner | NÃO ATIVO (vaulted) | On damaging an enemy below 10% hp, kill them |
| 264 | Falling Immunity | NÃO ATIVO (vaulted) | On death, revive with 20% hp. One time use. |
| 265 | Falling Immunity | NÃO ATIVO (vaulted) | On death, revive with 20% hp. One time use. |
| 266 | Fire Wave | NÃO ATIVO (vaulted) | — |
| 268 | Free Fishing | NÃO ATIVO (vaulted) | Fishing Rods are unable to break. |
| 269 | Front Damage Mitigate | NÃO ATIVO (vaulted) | Reduces incoming damage from the front by 25%. |
| 270 | Shieldy Wieldy | NÃO ATIVO (vaulted) | #Gain a one time 1000 HP Shield. |
| 272 | Gigantic | NÃO ATIVO (vaulted) | Become gigantic |
| 273 | Gold Rock | NÃO ATIVO (vaulted) | You are a gold rock. |
| 275 | Gravity Aura | NÃO ATIVO (vaulted) | Gravity Aura |
| 276 | Gravity | NÃO ATIVO (vaulted) | Gravity |
| 277 | Healing Rain | NÃO ATIVO (vaulted) | After taking damage, spawn a big healing zone that heals for 15% HP per second for 5 seconds. This can only be triggered once every 20s. |
| 279 | Healing Skills | NÃO ATIVO (vaulted) | — |
| 280 | Healthy Fishing | NÃO ATIVO (vaulted) | Gain 35 Max HP per fishing level. |
| 281 | Heavy Hitter | NÃO ATIVO (vaulted) | +20% Damage. Lower your attack speed by 25%. Any additional attack speed you have is transformed into attack. |
| 283 | Hitty Witty | NÃO ATIVO (vaulted) | — |
| 284 | Hitty Witty | NÃO ATIVO (vaulted) | — |
| 285 | Hot Heals | NÃO ATIVO (vaulted) | Damaging a burned target heals you |
| 287 | Jelly Splash | NÃO ATIVO (vaulted) | Upon damaging a target, spawns a jelly puddle every {0} seconds. |
| 288 | Jump Buff | NÃO ATIVO (vaulted) | — |
| 291 | Knockback Pilled | NÃO ATIVO (vaulted) | Adds Push to your abilities. |
| 292 | Lightning Strike | NÃO ATIVO (vaulted) | — |
| 294 | Lone Wolf | NÃO ATIVO (vaulted) | While there are no allies with 9m of you, gain a 25% damage buff. |
| 296 | Lucky Dance | NÃO ATIVO (vaulted) | +25% Crit Chance |
| 298 | Metal Boots | NÃO ATIVO (vaulted) | Immune to crowd control, take 5% less damage. |
| 300 | Mobility Upgrade | NÃO ATIVO (vaulted) | Gain speed out of combat |
| 301 | Money Is Power | NÃO ATIVO (vaulted) | Gain 0 Damage for every 10 you have. Bonus caps at 1000 Gold 200 Damage. |
| 302 | Knocking Hits | NÃO ATIVO (vaulted) | Every 3 primary attacks on a target will knock them up for 1 second. |
| 304 | (sem nome) | BLOQUEADO (quebrado) | — (config quebrada no build) |
| 306 | Knock Dash | NÃO ATIVO (vaulted) | Your heavy punch dashes forward. |
| 308 | OverHeal | NÃO ATIVO (vaulted) | All overheals converts to shield |
| 309 | (sem nome) | NÃO ATIVO (vaulted) | Occult Pages |
| 310 | Perma Burned | NÃO ATIVO (vaulted) | #You are perma burned. Too bad. |
| 311 | Poison Rush | NÃO ATIVO (vaulted) | When applying poison, gain sprint +20 Cooldown Reduction -150 Health |
| 313 | Protective Aura | NÃO ATIVO (vaulted) | Reduce incoming damage by 7% for you and nearby allies. |
| 314 | Potion Boost | NÃO ATIVO (vaulted) | When using a potion, become invurnerable for 5 seconds. |
| 316 | Primary Charging | NÃO ATIVO (vaulted) | — |
| 317 | Protective Aura | NÃO ATIVO (vaulted) | Reduce incoming damage by 7% for you and nearby allies. |
| 319 | Protective Bubble | NÃO ATIVO (vaulted) | Blocks an incoming attack. Once used, recharges after 10s Cooldown seconds. |
| 321 | Raging Sprint | NÃO ATIVO (vaulted) | Every 7 seconds, after taking damage, gain Sprint for 2s. |
| 323 | Rapid Fire | NÃO ATIVO (vaulted) | — |
| 325 | Recharging Shield 2 | NÃO ATIVO (vaulted) | Gain a 25% Shield of your current max hp after not taking damage for 5s seconds. |
| 326 | Recharging Shield | NÃO ATIVO (vaulted) | Gain a 200 Shield after not taking damage for 15s seconds. |
| 327 | Rejuvination | NÃO ATIVO (vaulted) | Gain Damage Reduction on Heal |
| 328 | Scavenger | NÃO ATIVO (vaulted) | +500 HP. When in the zone, takes 33% less damage and gains 250 movement speed. +500 Health |
| 329 | Shield | NÃO ATIVO (vaulted) | Gained a Shield. |
| 330 | Secondary Vamp | NÃO ATIVO (vaulted) | Your secondary has 100% bonus lifesteal. |
| 331 | Shield Rush | NÃO ATIVO (vaulted) | On Shield gain Sprint |
| 332 | Sin of Berserk | NÃO ATIVO (vaulted) | On Kill Berserk. |
| 333 | Skull Shield | NÃO ATIVO (vaulted) | After killing a player, gain a 350 HP Shield for 3.5s and 100 Max HP permanently. |
| 334 | Slowing Hit | NÃO ATIVO (vaulted) | On cd, LMB applies a slow |
| 335 | SnapCrit's Sodium | NÃO ATIVO (vaulted) | For every extra 2% Attack Speed you have, gain 1% Crit Dmg. +12% Crit Chance |
| 336 | SnapCrit's Sodium | NÃO ATIVO (vaulted) | For every extra 3,5% Attack Speed you have, gain 1% Crit Dmg. |
| 337 | Snow Cap | NÃO ATIVO (vaulted) | Freeze opponents on hit. |
| 338 | Soul Stealer | NÃO ATIVO (vaulted) | When you get a kill, permanently take the target's passives |
| 339 | Speed is Attack Speed | NÃO ATIVO (vaulted) | Gain 1% Attack Speed for every 1 Movement Speed you have (caps at 100 Movement Speed). Current bonus: 0% Attack Speed. |
| 340 | Speed Pellet | NÃO ATIVO (vaulted) | Speed Pellet |
| 341 | Speedy Berserk | NÃO ATIVO (vaulted) | For every 1% of missing Health, gains 1,5% Attack Speed and 0% Lifesteal. Caps at 70% Health. |
| 343 | Spirit Aura | NÃO ATIVO (vaulted) | Heal allies within 2m of you. |
| 345 | Sprinting Armor | NÃO ATIVO (vaulted) | On Sprint gain a 100 HP + 20% of your Max HP Shield for 3s. |
| 348 | Style Factor | NÃO ATIVO (vaulted) | — |
| 349 | Swifting Poison | NÃO ATIVO (vaulted) | Your Q now applies Poison. Reapplying poison grants Sprint |
| 352 | Timed Stats | NÃO ATIVO (vaulted) | Gain stats for the first 20s of each round. +50 Damage +70 Cooldown Reduction +100 Movement Speed |
| 354 | Toxic Tempo | NÃO ATIVO (vaulted) | — |
| 355 | Toxic Wave | NÃO ATIVO (vaulted) | #After every 4 abilities you use, spawn a Poison wave around you. |
| 357 | Ultimate Speed | NÃO ATIVO (vaulted) | Ultimate grants sprint |
| 358 | Ultimatum | NÃO ATIVO (vaulted) | You can only use your Ultimate ability +500 Cooldown Reduction +250 Damage |
| 359 | Ultimate Recast | NÃO ATIVO (vaulted) — BLOQUEADO (removido por balanceamento) | Your Ultimate ability can be recasted once. |
| 360 | Vampiric Backup | NÃO ATIVO (vaulted) | Gain Extra Damage and Lifesteal after using SPACE |
| 363 | Weakening Hit | NÃO ATIVO (vaulted) | On cd, LMB applies weaken |
| 364 | Winsoo's Blade | NÃO ATIVO (vaulted) | Your attack speed increases by 10% Attack Speed for 3s seconds as you hit the same target. Stacks to a max of 5 times. |
| 366 | Workbench | NÃO ATIVO (vaulted) | Every 35s seconds, generate one of the following consumables: bear trap, shield, drone, or jetpack. |
| 367 | Xtra Bulk | NÃO ATIVO (vaulted) | For every 10 Health, gain an additional 1 Health. |
| 368 | Xtra Bulk | NÃO ATIVO (vaulted) | For every bonus 10 Health, gain an additional 4 Health. |
| 370 | Zombie Turrets | NÃO ATIVO (vaulted) | Gain a Turret every 35s seconds. After killing a player, spawn a Turret on his position. |
| 371 | Cooldown Core | NÃO ATIVO (vaulted) | +50 Cooldown Reduction |
| 372 | Damage Core | NÃO ATIVO (vaulted) | +100 Damage |
| 373 | Health Core | NÃO ATIVO (vaulted) | +500 Health |
| 374 | Vamp Core | NÃO ATIVO (vaulted) | +33% Lifesteal |
| 380 | Defense | NÃO ATIVO (vaulted) | +6% Defense |
| 386 | (sem nome) | NÃO ATIVO (vaulted) | — |
| 387 | Pablo's Timer | NÃO ATIVO (vaulted) | Gain stats every x seconds |
| 388 | (sem nome) | NÃO ATIVO (vaulted) | — |
| 389 | Attack Speed | NÃO ATIVO (vaulted) | +7% Attack Speed |
| 390 | Damage | NÃO ATIVO (vaulted) | +10 Damage |
| 391 | Health | NÃO ATIVO (vaulted) | +60 Health |
| 406 | HP to Shield | NÃO ATIVO (vaulted) | Converts HP to Shield at a 110% rate. Increases all Shield duration by 10s. |
| 409 | Freeze Shot | NÃO ATIVO (vaulted) | Your Special Ability now applies Frozen for 1,5. |
| 414 | Hiding in Plain Sight | NÃO ATIVO (vaulted) | Standing still for 4 seconds transforms you into a random object. |

---

## Ocultos / dev (29)

Todos com `ShowUI=false`. Por padrão ficam fora; `allowHiddenDev=true` libera os que estiverem no pool (respeitando `blockIncompatibleCharacters` pelo dono conhecido).

| ID | Asset | Nome | Dono conhecido | Status | Descrição |
|---:|---|---|---|---|---|
| 1 | P_AO_Flamethrower | Flamethrower | — | OCULTO/DEV | Useful for frying aliens. |
| 2 | P_AO_Harpoon | Harpoon Gun | — | OCULTO/DEV | Pulls in prey |
| 3 | P_AO_MachineGun | Tommy Gun | — | OCULTO/DEV | Good ol' tommy gun with a drum magazine |
| 4 | P_AO_Pistol | Pistol | — | OCULTO/DEV | A ranged fire arm that goes pew pew |
| 5 | P_AO_Revolver | Revolver | — | OCULTO/DEV | A ranged fire arm that goes pew pew |
| 6 | P_AO_RPG | RPG | — | OCULTO/DEV | Equipable one time use rocket launcher |
| 7 | P_AO_SawedOffShotgun | Sawed Off Shotgun | — | OCULTO/DEV | Sawed off shotgun with quite some recoil |
| 8 | P_AO_Shotgun | Shotgun | — | OCULTO/DEV | A shotgun packing quite the punch |
| 9 | P_AO_FearSkull | Death Skull | — | OCULTO/DEV | Hit someone else to give them the Skull. |
| 127 | P_CharAugment_Sofia_Pyroblast | old pyro blast | Sofia (charId 9) | OCULTO/DEV | — |
| 196 | P_BloodDive | (sem nome) | — | OCULTO/DEV | — |
| 197 | P_Buff_BloodHunter | Blood Hunter | — | OCULTO/DEV | — |
| 223 | P_ApplyPoisonToHitboxes | (sem nome) | — | OCULTO/DEV | — |
| 241 | P_Chuck_Gigantic | Gigantic | Chuck (charId 2) | OCULTO/DEV | Become gigantic |
| 254 | P_DeadTurret | Dead Turret | — | OCULTO/DEV | On kill, spawns a turret |
| 257 | P_Dmg_Mod | (sem nome) | — | OCULTO/DEV | — |
| 262 | P_ExpertFishing | Expert Fishing | — | OCULTO/DEV | Gain 35 Max HP per fishing level. |
| 289 | P_JumpSprint | Jump Sprint | — | OCULTO/DEV | Gain a Jump Pad every 30s. Place Jump Pads instantly and gain a sprint after using one. |
| 297 | P_MetalBoots | Metal Boots | — | OCULTO/DEV | 15% Immune to crowd control. |
| 312 | P_PolymorphCrystal | (sem nome) | — | OCULTO/DEV | — |
| 320 | P_ProtectiveBubble_Temp | Temporary Bubble | — | OCULTO/DEV | — |
| 344 | P_Spriest_Disperse | (sem nome) | — | OCULTO/DEV | — |
| 383 | P_Stat_Luck | Luck | — | OCULTO/DEV | — |
| 385 | P_Stat_Shred | Shred | — | OCULTO/DEV | — |
| 392 | P_AO_Sniper | Sniper | — | OCULTO/DEV | I hardly... |
| 411 | P_OnDamage_NoodleCombo_Debuff | (sem nome) | — | OCULTO/DEV | — |
| 413 | P_OnDamage_ThousandCuts_Debuff | (sem nome) | — | OCULTO/DEV | — |
| 416 | P_Polymorph1 | (sem nome) | — | OCULTO/DEV | — |
| 418 | P_Stat_NegativeCDR | Double Random Negative CDR | — | OCULTO/DEV | -10 Cooldown Reduction |
