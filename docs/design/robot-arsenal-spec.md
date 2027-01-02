# Robot squad arsenal spec — PROPOSED tuning

> **Status:** REX MODE requested different weapons for the three robot girls on Jan 1, 2027 at 3:32 PM ET, and added a gigantic chainsaw-sword Striker at 3:34 PM ET. This spec supports GDD v0.7.0 §9.1. The weapons themselves follow REX MODE's request; **all new numbers, names, squad placements and behaviour details are PROPOSED** until tuned.
> **Baseline:** `zurgace/aigamejamarpg`, `claude-mode` at **`6c0b4da`** (newer than `c17d05b`), read only. Code paths below are relative to `Assets/_Game/Scripts/`.
> **Content:** all robots are clearly adult, fully armoured and livestream-safe. Hits produce sparks, armour chips and shutdowns only. Every weapon is an original placeholder design. Elf owns final robot and weapon art. Nothing comes from `zurgace/placeholder-mmo`.
> **Naming:** "Sector 1 squad 2" means the second fight in Sector 1. The existing Sector 1 docs and Unity IDs call that fight `S2`, which is not Sector 2.

## 1. Loadouts

Each robot spawns with one fixed loadout and never swaps weapons mid-fight. Variants keep their base archetype's HP, posture, scrap and refill chance, except the Heavy Striker's HP and posture.

| Robot / loadout ID | Weapon name | Placeholder look | Attack set | Stats (PROPOSED) |
|---|---|---|---|---|
| **R-1 Striker — base** `r1_striker` | **Shardline Edge**, energy blade (light saber) | Three separate flat trapezoid segments of energy along a rigid dark ceramic spine. The grip is a flat rectangular forearm bracer. Idle colour: dim teal-cyan #1FC79A | Existing 2-hit white string, delayed white cut and red low sweep, unchanged | 40 HP, 40 posture, 8 scrap; 3.5 m/s |
| **R-1 Striker — sidearm** `r1_sidearm` | **Shardline Edge + Flickerpump P35**, plasma pistol | Same blade in the right hand; boxy square-barrel pistol in the left hand, with two stacked cooling vents | Same blade moves in melee; mid-range 3-shot white burst | 40 HP, 40 posture, 8 scrap; 3.5 m/s |
| **R-1 Heavy Striker** `r1_heavy` | **Gristmill Saw**, oversized chainsaw greatsword | 2.6 m industrial demolition wedge. A single toothed conveyor belt runs along the lower edge; a boxy motor and counterweight sit behind two carrying handles. Brushed grey steel with a small teal-cyan motor strip. No skulls, seals or emblems | White overhead rev-slam, red horizontal grind sweep, red grab lunge | **60 HP, 60 posture**, 8 scrap; approach **2.2 m/s**, turn **240°/s**. At most one per squad |
| **R-3 Gunner — base** `r3_gunner` | **Longspur Projector**, plasma rifle | Long rifle with an open forked barrel and three stacked capacitor slabs. Idle colour: dim cyan-blue #25AEF5 | Existing Aimed shot becomes the white plasma bolt; new red charged beam; existing close shove | 30 HP, 30 posture, 10 scrap; stays 8–12 m away |
| **R-3 Gunner — twin pistols** `r3_twin` | **Skipjack Pair**, twin plasma pistols | Two identical Flickerpump-style pistols, one in each hand | 4-shot white burst at close range; existing shove within 2 m | 30 HP, 30 posture, 10 scrap; prefers **2.5–4 m** |
| **R-2 Lancer — base** `r2_lancer` | **Returnwheel**, chakram | Flat 0.7 m ring with three rounded lobes and one open gap, carried on the hip. Idle colour: dim gold #E8C35A | New thrown chakram with outbound and return; existing close Lancer moves performed with the ring; cloak unchanged | 50 HP, 50 posture, 10 scrap; 4.8 m/s |
| **R-2 Lancer — techno-sorcery** `r2_sorcerer` | **Tessera Loom**, projector gauntlet | Hexagonal bracer on the left forearm that projects original geometric circuit diagrams. Idle colour: translucent gold #E8C35A with scan lines | Red floor glyph, white slow homing orbs, white close swipe; cloak unchanged | 50 HP, 50 posture, 10 scrap; prefers **5–8 m** |

**Newer decision (Jan 2):** REX MODE requires the Striker to hold and swing its sword with both hands at all times, so the base Striker uses a flat two-handed grip. See the decisions log in [PROJECT_CONTEXT.md](../PROJECT_CONTEXT.md).

The energy blade has no cylindrical hilt, no crossguard and no constant low musical hum. Its swing is a dry electronic zip over a short mechanical click. Do not use Star Wars names, shapes or sounds.

R-6 Captain also gets the Shardline Edge as a visual reskin only, since it uses the Striker moveset. R-4 Bulwark, R-5 Drone and Captain gameplay are otherwise unchanged.

### 1.1 Existing moves kept

Data: `Enemies/EnemyContentFactory.cs:52-58` (Striker), `:79-86` (Lancer), `:108-116` (Gunner). Posture and counters: [sector1-encounters-spec.md](sector1-encounters-spec.md) §1.4–1.7.

| Robot | Retained moves | Change |
|---|---|---|
| Striker, sidearm Striker | Slash 1: white, 48/6/0f, 8 HP. Slash 2: white, 30/6/48f, 10 HP. Delayed cut: white, 60/8/60f, 12 HP. Low sweep: red, 48/10/54f, 12 HP | Visual and sound only |
| Rifle Gunner | Aimed shot: white, 60/1/36f, 8 HP, 12 posture base. Carbine shove: white, 36/6/42f, 6 HP | Rename display to **Plasma bolt** and **Rifle shove**, keeping IDs `aimed_shot` and `carbine_shove`. Perfect parry reflects the bolt for 16 |
| Rifle Gunner | Legacy `twin_shot` | Retire once the rifle beam is enabled; the Skipjack Pair takes over multi-shot pressure. Keep it available as a fallback |
| Twin-pistol Gunner | Carbine shove | Display as **Pistol shove**; same data |
| Chakram Lancer | Long thrust: white, 42/6/42f, 10 HP, line 4 × 1 m. Lunging stab: red, 48/12/60f, 16 HP. Spear sweep: red, 54/10/54f, 14 HP | Keep IDs and data. Display as **Ring thrust**, **Ring lunge** and **Ring sweep**. Use these when the player is close or the throw is on cooldown or blocked |

## 2. Shared combat and colour rules

- **White #FFFFFF** = parryable, diamond icon, bright chime. **Red #E0402F** = unparryable, triangle icon, low alarm. No new colour meanings.
- Show the colour on the first startup frame. Warning time is measured to the earliest possible contact. **White ≥ 20f (0.33 s); red ≥ 48f (0.80 s).** The shortest new white startup is 29f (0.483 s); the shortest new red startup is 60f (1.00 s).
- During a telegraph, the visor, weapon and projectile switch immediately to the telegraph colour, with no blending (GDD §9.1). This includes the orbs.
- Idle weapon effects use only the robot's own dim visor colour. Never use astral hand #00F0FF, printer purple #8E5BD8 or curse chartreuse #B6FF3B. Lancer gold #E8C35A identifies Lancer weapons only outside telegraphs. Keep idle emission low so bloom does not turn any idle effect white. The Gunner's crimson plating stays matte.
- Techno-sorcery deals damage only. It does not apply curses, heals, slows or printer effects.
- All timings use the 60 Hz combat clock (`Combat/CombatClock.cs:12`). A non-final hit with 0 recovery goes straight into the next hit's startup. Each hit damages the player at most once.
- Posture follows [sector1-encounters-spec.md](sector1-encounters-spec.md) §1.4. **Robot** posture is the amount added to the robot when the player parries. Avoided attacks add no posture. The Heavy Striker's slam is the only exception to the standard multipliers.
- Parry: perfect 0–0.10 s, normal to 0.20 s, 140° frontal arc. Dash: 5.0 m in 0.18 s, 0.20 s i-frames, 0.45 s cooldown ([player-controller-tuning.md](player-controller-tuning.md), lines 218–230 and 311–317). Every red attack can be avoided by dashing, in both MVP and Target.
- Direction locks for the final 12f of a white attack and the final 18f of a red attack, unless a behaviour below locks earlier.
- Cooldowns apply to the whole move and start when the move ends or is interrupted.
- On first sight of each new loadout, show a non-blocking hint.

## 3. Frame data (PROPOSED)

For pistol and orb rows, Active is the firing frame; flight continues afterwards. Chakram Active is the flight itself.

### 3.1 R-1 Sidearm Striker — Flickerpump P35

| Attack (PROPOSED) | Tier | Telegraph and tell | Startup / Active / Recovery | Response | HP damage | Posture damage | Range and shape | Projectile speed | Reflect damage | Cooldown |
|---|---|---|---|---|---:|---|---|---|---|---|
| **Sidearm shot 1 `sidearm_1`** | MVP | **White `#FFFFFF`.** Raises pistol(s); white diamond. | S: 42f (0.70 s)<br>A: 1f (0.017 s)<br>R: 0f (0.00 s) | Parry; perfect parry reflects | 4 | **Player:** perfect 0; normal 1.5; guard 3.6; hit 6<br>**Robot:** perfect 9; normal 6; guard/hit 0 | 4–9 m; straight projectile, 0.25 m diameter | 12 m/s | 10 | 240f (4.00 s) |
| **Sidearm shot 2 `sidearm_2`** | MVP | **White `#FFFFFF`.** Fresh white glint on the firing pistol. | S: 35f (0.583 s)<br>A: 1f (0.017 s)<br>R: 0f (0.00 s) | Parry; perfect parry reflects | 4 | **Player:** perfect 0; normal 1.5; guard 3.6; hit 6<br>**Robot:** perfect 9; normal 6; guard/hit 0 | 4–9 m; straight projectile, 0.25 m diameter | 12 m/s | 10 | 240f (4.00 s) |
| **Sidearm shot 3 `sidearm_3`** | MVP | **White `#FFFFFF`.** Fresh white glint on the firing pistol. | S: 35f (0.583 s)<br>A: 1f (0.017 s)<br>R: 54f (0.90 s) | Parry; perfect parry reflects | 4 | **Player:** perfect 0; normal 1.5; guard 3.6; hit 6<br>**Robot:** perfect 9; normal 6; guard/hit 0 | 4–9 m; straight projectile, 0.25 m diameter | 12 m/s | 10 | 240f (4.00 s) |

### 3.2 R-1 Heavy Striker — Gristmill Saw

| Attack (PROPOSED) | Tier | Telegraph and tell | Startup / Active / Recovery | Response | HP damage | Posture damage | Range and shape | Projectile speed | Reflect damage | Cooldown |
|---|---|---|---|---|---:|---|---|---|---|---|
| **Overhead rev-slam `saw_slam`** | MVP | **White `#FFFFFF`.** Lifts the saw vertically overhead; rev-up whine | S: 66f (1.10 s)<br>A: 8f (0.133 s)<br>R: 72f (1.20 s) | Parry to stagger her, or dash sideways | 16 | **Player:** perfect 0; normal 6; guard 14.4; hit 24<br>**Robot:** perfect 45; normal 30; guard/hit 0 | 0–3.6 m; straight lane 3.6 × 1.8 m | — | — | 180f (3.00 s) |
| **Horizontal grind sweep `saw_grind`** | MVP | **Red `#E0402F`.** Saw at her right hip; red low arc on the floor; rev-up whine | S: 60f (1.00 s)<br>A: 24f (0.40 s)<br>R: 66f (1.10 s) | Jump over it, or dash out of the arc | 14 | **Player:** hit 22<br>**Robot:** 0 | 0–3.2 m; frontal 180° arc, radius 3.2 m; height 0–0.65 m | — | — | 300f (5.00 s) |
| **Rev grab lunge `saw_grab`** | MVP | **Red `#E0402F`.** Half-raises saw, then reaches with open left hand; red throughout; red lane; rev-up whine | S: 60f (1.00 s)<br>A: 18f (0.30 s)<br>R: 72f (1.20 s) | Dash sideways | 16 | **Player:** hit 24<br>**Robot:** 0 | 3–6 m; lunge line up to 6 × 1.4 m; height 0–2 m | — | — | 360f (6.00 s) |

The overhead slam's robot posture is a **PROPOSED exception**: 45 on a perfect parry and 30 on a normal parry.

### 3.3 R-3 Gunner — Longspur Projector and Skipjack Pair

| Attack (PROPOSED) | Tier | Telegraph and tell | Startup / Active / Recovery | Response | HP damage | Posture damage | Range and shape | Projectile speed | Reflect damage | Cooldown |
|---|---|---|---|---|---:|---|---|---|---|---|
| **Charged beam `rifle_beam`** | MVP | **Red `#E0402F`.** Red dashed sight sweeps across the player, then locks into a solid red lane | S: 72f (1.20 s)<br>A: 12f (0.20 s)<br>R: 60f (1.00 s) | Dash sideways or step behind cover | 14 | **Player:** hit 20<br>**Robot:** 0 | 4–24 m; straight lane 24 × 1.2 m; height 0–3 m | Hitscan | Cannot reflect | 300f (5.00 s) |
| **Twin pistol shot 1 `twinpistols_1`** | MVP | **White `#FFFFFF`.** Raises pistol(s); white diamond. | S: 36f (0.60 s)<br>A: 1f (0.017 s)<br>R: 0f (0.00 s) | Parry; perfect parry reflects | 3 | **Player:** perfect 0; normal 1.25; guard 3; hit 5<br>**Robot:** perfect 7.5; normal 5; guard/hit 0 | 2–5 m; straight projectile, 0.25 m diameter | 10 m/s | 8 | 240f (4.00 s) |
| **Twin pistol shot 2 `twinpistols_2`** | MVP | **White `#FFFFFF`.** Fresh white glint on the firing pistol. | S: 29f (0.483 s)<br>A: 1f (0.017 s)<br>R: 0f (0.00 s) | Parry; perfect parry reflects | 3 | **Player:** perfect 0; normal 1.25; guard 3; hit 5<br>**Robot:** perfect 7.5; normal 5; guard/hit 0 | 2–5 m; straight projectile, 0.25 m diameter | 10 m/s | 8 | 240f (4.00 s) |
| **Twin pistol shot 3 `twinpistols_3`** | MVP | **White `#FFFFFF`.** Fresh white glint on the firing pistol. | S: 29f (0.483 s)<br>A: 1f (0.017 s)<br>R: 0f (0.00 s) | Parry; perfect parry reflects | 3 | **Player:** perfect 0; normal 1.25; guard 3; hit 5<br>**Robot:** perfect 7.5; normal 5; guard/hit 0 | 2–5 m; straight projectile, 0.25 m diameter | 10 m/s | 8 | 240f (4.00 s) |
| **Twin pistol shot 4 `twinpistols_4`** | MVP | **White `#FFFFFF`.** Fresh white glint on the firing pistol. | S: 29f (0.483 s)<br>A: 1f (0.017 s)<br>R: 60f (1.00 s) | Parry; perfect parry reflects | 3 | **Player:** perfect 0; normal 1.25; guard 3; hit 5<br>**Robot:** perfect 7.5; normal 5; guard/hit 0 | 2–5 m; straight projectile, 0.25 m diameter | 10 m/s | 8 | 240f (4.00 s) |

### 3.4 R-2 Lancer — Returnwheel and Tessera Loom

| Attack (PROPOSED) | Tier | Telegraph and tell | Startup / Active / Recovery | Response | HP damage | Posture damage | Range and shape | Projectile speed | Reflect damage | Cooldown |
|---|---|---|---|---|---:|---|---|---|---|---|
| **Chakram outbound `chakram_out`** | Target | **White `#FFFFFF`.** Draws chakram back; dashed white curved floor line | S: 48f (0.80 s)<br>A: Flight, up to 90f (1.50 s)<br>R: 0f (0.00 s) | Parry or guard to knock it down | 10 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Robot:** perfect 18; normal 12; guard/hit 0 | 4–10 m; curved path ending 2 m past locked target; width 0.9 m; chest height | 10 m/s | 0; knocked down, no return | 300f (5.00 s) |
| **Chakram return `chakram_return`** | Target | **Red `#E0402F`.** Hovers at far point, drops low, turns red; red chevrons and edge indicator | S: 60f (1.00 s)<br>A: Flight, up to 90f (1.50 s)<br>R: 42f (0.70 s) | Jump or dash sideways | 12 | **Player:** hit 18<br>**Robot:** 0 | Fixed straight line back to the Lancer; width 1.0 m; height 0–0.6 m | 10 m/s | Cannot reflect | 300f (5.00 s) |
| **Glyph circle `glyph`** | Target | **Red `#E0402F`.** Raises gauntlet; one red floor circle fills from edge inward | S: 72f (1.20 s)<br>A: 8f (0.133 s)<br>R: 54f (0.90 s) | Walk or dash out of the circle | 12 | **Player:** hit 18<br>**Robot:** 0 | 4–14 m; one fixed circle, radius 1.8 m; height 0–3 m | — | — | 300f (5.00 s) |
| **Homing orb 1 `orb_1`** | Target | **White `#FFFFFF`.** Raises pistol(s); white diamond. | S: 48f (0.80 s)<br>A: 1f (0.017 s)<br>R: 0f (0.00 s) | Parry; perfect parry reflects | 8 | **Player:** perfect 0; normal 2.5; guard 6; hit 10<br>**Robot:** perfect 15; normal 10; guard/hit 0 | 3–14 m; orb diameter 0.45 m | 5 m/s | 16 | 240f (4.00 s) |
| **Homing orb 2 `orb_2`** | Target | **White `#FFFFFF`.** Fresh white glint on the new orb. | S: 35f (0.583 s)<br>A: 1f (0.017 s)<br>R: 48f (0.80 s) | Parry; perfect parry reflects | 8 | **Player:** perfect 0; normal 2.5; guard 6; hit 10<br>**Robot:** perfect 15; normal 10; guard/hit 0 | 3–14 m; orb diameter 0.45 m | 5 m/s | 16 | 240f (4.00 s) |
| **Gauntlet swipe `lattice_swipe`** | Target | **White `#FFFFFF`.** Draws gauntlet across her body; white diamond | S: 42f (0.70 s)<br>A: 6f (0.10 s)<br>R: 48f (0.80 s) | Parry | 8 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Robot:** perfect 18; normal 12; guard/hit 0 | 0–2.5 m; 90° arc | — | — | 150f (2.50 s) |

The two chakram rows share one 5.00 s cooldown. If the outbound chakram is knocked down, the Lancer uses 54f (0.90 s) of recovery instead.


## 4. Attack behaviour (PROPOSED)

### 4.1 Pistol bursts

- **Sidearm:** fires at 4–9 m with line of sight. At 2.2 m or closer the sidearm Striker uses her blade. Between bursts she walks toward the player like a normal Striker, so she does not become a permanent ranged unit. Do not fire two sidearm bursts in a row; use a blade move between them unless the player stays beyond 4 m for 3 s.
- **Twin pistols:** fires at 2–5 m, alternating hands. Within 2 m she uses Pistol shove. She approaches to 2.5–4 m rather than holding the rifle Gunner's 8–12 m.
- **Spacing:** sidearm shots are **36f (0.60 s)** apart: 1 firing frame + 35 startup frames. Twin-pistol shots are **30f (0.50 s)** apart: 1 + 29. No burst may space shots closer than **30f**. This is longer than the 0.20 s parry window and the 0.30 s spam-penalty threshold ([player-controller-tuning.md](player-controller-tuning.md), line 224), so each shot can receive its own full parry.
- Every shot raises its own white telegraph, with a minimum of 29f (0.483 s), and its own flash 12f before arrival.
- **Keep arrival spacing constant:** lock the aim 12f before the first shot and fire every shot of that burst along the same straight line at the same speed. Do not re-aim between shots, because a moving player could otherwise make successive shots arrive together. Stepping out of the line avoids the remaining shots; parrying each one earns reflections.
- If the player is hit or the Striker is interrupted before a shot is fired, cancel the remaining unfired shots. Flinch rules stay as in `sector1-encounters-spec.md` §1.8.
- A perfect or normal parry of a non-final shot plays upper-body recoil only; the burst continues. Cap robot posture gained from parrying one burst at **24**, so a four-shot twin burst (4 × 7.5 = 30 on perfect parries) does not automatically break a 30-posture Gunner by itself.
- At point blank, the twin pistols still refuse to fire inside 2 m.

### 4.2 Reflections

- A **perfect** parry reflects a plasma bolt, pistol shot or orb at **18 m/s**. A normal parry or guard destroys it, applying the usual posture.
- The reflected shot damages **the first living robot of any type** in its path. If the original sender is still alive, aim at the sender. If the sender is down, aim at the nearest living robot in the same squad within 60° of the reflection direction and 24 m away. If there is none, the shot disappears.
- Reflected shots damage Bulwarks from the side and rear; a Bulwark's frontal shield still blocks them. Cover stops them.
- A reflected shot never damages the player. It has a dim base-colour dashed trail with a ring-shaped outline and no telegraph icon.
- Reflected shots deal the HP damage in the tables and no extra posture. They persist if their original sender breaks or shuts down.
- The red rifle beam, chakram return and glyph cannot be reflected.

### 4.3 Rifle beam

- 24 m is the longest squad range; other projectiles reach at most 20 m. Start only with line of sight.
- Frames 0–42: the red dashed sight sweeps laterally across the player by ±10° while generally tracking them. Frames 42–72: **the sight locks for 30f (0.50 s)** and draws a solid red lane. Only the sight sweeps. The beam itself is straight, so leaving the locked lane is enough.
- The beam hits at most once during its 12 active frames. It is 3 m high, so jumping does not clear it.
- Cover clips the lane preview and stops the beam. If the player breaks line of sight during startup, the Gunner still fires once along the locked lane into the cover.
- The rifle Gunner alternates between the white Plasma bolt and the red beam. Her first attack when the beam is introduced is the beam, alone (see §6). Never fire two beams in a row.
- If the player is within 2 m, use Rifle shove.

### 4.4 Chakram

1. **Start:** only at 4–10 m, only while the Lancer is fully visible and on screen, and only one chakram per Lancer. If she is off-screen, she uses no throw and waits or repositions.
2. **Path:** lock the whole path 12f before release. The outbound path is a quadratic curve that bows **1.0 m sideways** at its midpoint (always to the Lancer's right; use the left only if the right side is blocked) and ends **2 m past** the player's locked position. It travels at 1.0 m height through the target point. Show the dashed white path during startup. The Lancer stays planted at her throwing position until the chakram is caught or destroyed.
3. **Blocked path:** if cover, an arena edge or a drop blocks any part of either path, do not start the throw. Use a close move instead.
4. **Outbound:** hits at most once. After hitting or missing, the chakram continues to the far endpoint.
5. **Return:** at the far endpoint the chakram **hovers harmless for 60f (1.00 s)**, lowers, and turns red. Draw a fixed red lane with chevrons in a **straight line back to the Lancer**. It never tracks the player. It then returns at 10 m/s along that lane, 0–0.6 m high. Jump over it, walk out of the lane or dash sideways.
6. **Indicators:** show the edge indicator **toward the chakram itself**, not toward the Lancer, whenever the chakram is off-screen or behind cover: white diamond outbound, red triangle on return. Pair it with a directional sound. The whole 1.00 s return warning remains available even if the player moved behind the chakram. The return cannot hit during the hover.
7. **Knocked down:** a perfect parry, normal parry or guard on the outbound chakram knocks it to the floor in sparks. **There is no return.** Remove its lane and indicator, give the Lancer 54f recovery, and restore a fresh ring to her hand at the end of that recovery. A perfect parry deals posture only; it does not reflect the chakram.
8. **Cover or owner interruption:** if cover stops the outbound chakram, it shatters and does not return. If the owner flinches, breaks or shuts down, the chakram disappears immediately. An interruption after the throw therefore also ends the return.
9. **Cloak:** keep the existing rules: fully visible for **0.40 s (24f)** before requesting a token and starting a telegraph (GDD §9.1). A cloaked Lancer cannot attack. No Lancer may cloak while her chakram is out. Keep all existing cloaking assignments; this arsenal adds no new cloaking instances. Magic Lancers follow the same cloak rules.

### 4.5 Techno-sorcery

- **Glyph:** place one circle at the player's feet when the telegraph starts. It does not move or follow. Before placing it, check that at least two directions lead to walkable floor 1 m outside the circle, with no gap through which the player would fall. If not, use orbs instead.
- **No stacking:** at most **one glyph** exists at a time. A glyph may start only when **no other robot holds a token and no hostile projectile is active**. While it is active, no other robot may start an attack. This also excludes every other red attack, including beams, sweeps and chakram returns. After the glyph ends, wait **30f (0.50 s)** before granting another red attack.
- The glyph reaches 3 m high, so the player must leave the circle. Interrupting, breaking or killing the caster before eruption removes it.
- **Orbs:** two per cast, 36f apart. Each orb is white from the moment its telegraph begins until contact or expiry. Before the cast, the idle gauntlet may show a dim gold hologram; switch every part of the effect instantly to white on startup.
- Each orb turns toward the player at up to **45°/s** during its first **48f (0.80 s)** of flight, then flies straight. It also stops homing when within **2.5 m** of the player, whichever comes first. Lifetime 2.5 s. Delay orb 2 if needed so the two expected arrivals are at least 30f apart; if a delay would exceed 12f, cancel orb 2.
- The magic Lancer alternates glyph and orbs. Her first attack when introduced is the glyph. Within 2.5 m she uses Gauntlet swipe.

### 4.6 Heavy Striker — Gristmill Saw

- **Role:** slow bruiser who punishes button mashing. She walks at 2.2 m/s and leaves long recovery windows. She uses a **melee token**, never the ranged token.
- **Armour:** during startup and active frames, player attacks still deal full HP and posture damage but **do not flinch her**. Reflected shots likewise deal damage without interrupting. A posture break always interrupts. Parrying the white slam interrupts it. During recovery she flinches normally, so the punish window is real.
- **Overhead rev-slam:** a perfect parry staggers her for **72f (1.20 s)**; a normal parry staggers her for **48f (0.80 s)**. This replaces her remaining recovery. If the parry fills her posture, the 3.0 s break takes priority. Guarding gives no stagger.
- **Horizontal grind sweep:** the saw stays active for 24f (0.40 s), longer than the dash's 0.20 s i-frames. The player must dash **out of the 180° arc** or jump over the low blade; dashing in place against a wall is not protection for the whole sweep. One hit only. Lock direction for the final 18f.
- **Rev grab lunge:** this move is **red from its first frame**. For the first 18f she half-raises the saw, echoing the slam pose, then lowers it and reaches out. She does not show a white telegraph, because a white telegraph promises a parry. The full lead is **60f (1.00 s)** of red. On contact she grabs the hero's forearm for 30f and shoves them 2 m away; the 16 damage applies once. She stops at cover and arena edges. The shove never pushes the hero off an edge.
- **Selection:** open with the overhead slam. At 3–6 m use the grab if off cooldown; otherwise approach. At close range prefer the slam, occasionally the grind sweep. Never use two red moves in a row. After any move, wait for her cooldown.
- **Saw audio:** the rev-up whine starts on the **same frame** as the normal white or red telegraph and plays underneath the normal chime or alarm. It is audio only and never replaces a visual or audio telegraph. Do not use a different rev sound to imply a different colour.
- Contact with the hero or the floor produces sparks and armour chips only.

## 5. Attack-token rules (PROPOSED)

1. **Two attackers maximum.** Keep the existing cap of 2 robots across the whole squad and all waves, or 1 where the fight already uses 1.
2. **One ranged attacker maximum.** Every attack whose token type is ranged takes both a normal attack token and the **single ranged token**, atomically, before `OnEnemyAttackStarted`. This includes the rifle's Plasma bolt and **charged beam**, legacy twin shot, Striker sidearm, twin pistols, **both legs of the chakram**, glyphs and orbs.
3. **Scope.** Enforce the ranged limit across all active squads in the scene, so overlapping squads cannot each grant one. If a squad and a boss were ever active together, the boss fight's existing rule still clears squad combat.
4. **Duration.** Hold the ranged token through startup, firing, gaps between shots, every hostile projectile in flight, the chakram's hover and return, and the glyph's eruption. Release it when recovery ends and no hostile effect remains, or immediately on interruption, break, death or reset. Release is idempotent.
5. **Rifle beam.** The beam is ranged and red. It requires the ranged token **and** the red slot before its sight appears. If a sidearm Striker, twin Gunner or Lancer is already using a ranged attack, the rifle Gunner cannot start charging. She may not start the beam on a melee token. No other ranged attacker may telegraph until the beam has ended and her recovery is complete.
6. **Melee tokens.** The energy-blade attacks, the **Heavy Striker's entire kit**, Gunner shoves, Lancer close moves and the magic Lancer's Gauntlet swipe use only a normal token. Classify by the **move**, not by robot type: a sidearm Striker using her blade is melee.
7. **One red attack.** At most one red attack may be telegraphing or active. The chakram reserves the red slot **before throwing**, together with its ranged and normal tokens, and keeps it through the return or until knocked down. If another red is active, wait before throwing. Bulwark and Captain red attacks count too.
8. **Glyph exclusivity.** See §4.5.
9. **Spacing.** Keep each fight's existing gap between attack starts. Prefer the eligible robot that has waited longest. At most one token holder may be outside the camera view.
10. **Introduction.** The first time a new loadout or new attack appears, give that robot the next token and let its first attack run with no other attacker active. Show its hint at that moment.
11. **Choose before acquiring.** Select a valid move for the current distance, cooldown, line of sight and available token types first; then acquire the tokens. If no move is valid, do not take a token.
12. **Cleanup.** Player death, squad reset, squad clear and boss intro clear all tokens, hostile projectiles, glyphs and indicators.

### 5.1 Current Unity gaps to fix

| Area | Current state at `6c0b4da` | Required change |
|---|---|---|
| Tokens | `Enemies/SquadDirector.cs:83-104` counts only total attackers. There is no ranged token | Add ranged and red reservations to token acquisition |
| Red tracking | `SquadDirector.cs:20-31` reads the robot's current telegraph. `SquadRobot.cs:378-380` clears it when recovery begins, while a projectile may still fly | Store red and ranged ownership on the director until the hostile effect ends |
| Move selection | `SquadRobot.cs:294-307` acquires a token before choosing. `SquadRobot.cs:475-494` picks the highest weight and does not check `minRange` or `maxRange` | Filter by range, line of sight, cooldown and token availability; rotate between valid moves |
| Hard-coded openers and movement | `SquadRobot.cs:296-298` limits Gunner attacks to 3–20 m. `SquadRobot.cs:447-473` forces openers and Gunner shove | Add 24 m for the rifle, 2–5 m for twin pistols, and per-loadout openers |
| Projectile storage | `SquadRobot.cs:86` stores one `_liveShot`; `SquadRobot.cs:577-585` overwrites and ticks only that one | Use a director-owned list and tick every projectile and reflected projectile |
| Reflection | `Enemies/GunnerProjectile.cs:42-51` damages only the owner, for double damage. The reflected projectile is aimed in `:83-90`. `SquadRobot.cs:680-695` expires the live shot on break or shutdown, including a reflected one | Support explicit reflected damage, any robot as a target, and reflected shots that outlive the sender. Extend `ReceiveReflectedShot` (`SquadRobot.cs:224-233`) with optional per-shot values |
| Projectile colour | `GunnerProjectile.cs:67-77` always marks a projectile white | Pass the hit's actual telegraph type |
| Telegraph colour | `SquadRobot.cs:339` uses `Color.red` | Use #E0402F |
| Audio | `Audio/PrototypeAudio.cs:471-480` chooses attack sounds by robot type; `:949-951` plays reflection audio only for Gunners | Choose weapon sounds by loadout and hit, and play reflection audio for every reflected robot projectile |
| Off-screen HUD | No squad off-screen indicator was found in `Assets/_Game/Scripts`; `UI/CombatHud.cs:122-124` and `:172-176` show dummy and boss indicators | Add the edge indicator in §4.4 |
| Fight index | Sector 2, Sector 4 and the final approach set `fightIndex` to 1 (`Greybox/Sector2FoundryBootstrap.cs:321`, `Greybox/Sector4LanternWardBootstrap.cs:357`, `Greybox/CradleChamberBootstrap.cs:154`). `SquadRobot.cs:481` disables moves above that index | Enable new loadout moves through an explicit per-slot loadout and introduction stage, without changing `fightIndex`, which also selects hints (`SquadDirector.cs:53-57`). Report the existing later-sector move gating to QA |

## 6. Squad compositions (PROPOSED)

**MVP** is the set of squads currently placed in Unity at `6c0b4da` ([fifteen-minute-check.md](fifteen-minute-check.md) §2), with loadouts changed only. **Target** follows the Target compositions in [sector1-encounters-spec.md](sector1-encounters-spec.md), [sector2-encounters-spec.md](sector2-encounters-spec.md), [sector3-encounters-spec.md](sector3-encounters-spec.md), [sector4-miyako-stretch-spec.md](sector4-miyako-stretch-spec.md) §3.4 and GDD §10.5. The older encounter docs list some smaller MVP waves; do not remove the robots already added in Unity.

Legend:
- **S** = plain energy-blade Striker; **SP** = sidearm Striker; **SH** = Heavy Striker.
- **G** = plasma-rifle Gunner; **GT** = twin-pistol Gunner.
- **L** = chakram Lancer; **LM** = magic Lancer.
- **G0** = plasma-rifle Gunner using only the existing white Plasma bolt and shove; **L0** = chakram Lancer using only the existing close Lancer moves.
- **B** = Bulwark; **C** = Captain.
- **D** = R-7 Dog; **BR** = R-8 Bear; **WS** = R-9 Spider; **K** = R-10 Knight; **BO** = R-11 Boar; **HK** = R-12 Hawk ([fodder-roster-spec.md](fodder-roster-spec.md)).
- **/** separates wave 1 and wave 2. **Bold** marks the first appearance of a new threat.

| Squad | MVP | Target | New threat and first-time hint |
|---|---|---|---|
| T0 tutorial | 1 training S | 1 training S | Existing white and red lessons |
| Sector 1, squad 1 (`S1`) | 1 S / 2 S | 1 S / 2 S | Existing white parry lesson |
| Sector 1, squad 2 (`S2`) | 1 S / 1 S + 1 G0 | 1 S / 1 S + 1 G0 | Existing red dodge and projectile reflection lessons |
| Sector 1, squad 3 (`S3`) | 1 L0 + 1 S / 1 L0 (cloaking) + 1 S | 1 L0 + 1 S / 1 L0 (cloaking) | Existing Lancer and cloak lessons |
| Sector 2, squad 1 | 2 S + **1 G** / 1 S + **1 D** + 1 G | 1 L0 + **1 G** / **1 D** | **Rifle beam:** "Red beam: leave the marked lane." Both: **Dog**, wave 2 |
| Sector 2, squad 2 | 1 S + **1 BR** + 1 G / **1 SP** + 2 S + 1 G | 1 B / **1 SP** + **1 BO** | **Sidearm:** "White shots: parry each one. Perfect parries send them back." Target wave 1 keeps the existing Bulwark introduction. MVP: **Bear**, wave 1; Target: **Boar**, wave 2. |
| Sector 2, squad 3 | Removed in MVP | 1 S + **1 GT** / **1 BR** + 1 G | **Twin pistols** (Target). Target: **Bear**, wave 2 |
| Sector 3, squad 1 | **1 SH** + 1 S / 1 SP + **1 WS** + 1 S | 1 B + **1 L** / **1 LM** | MVP: **Heavy Striker.** Target: **Chakram** in wave 1, **magic** in wave 2. MVP: **Spider**, wave 2 |
| Sector 3, squad 2 | 1 S + 1 G + **1 GT** / 1 SP + 1 S + **1 K** + 1 G | 1 C / **1 SH** + **1 HK** + 1 D | MVP: **Twin pistols:** "Four white shots: parry each or step out of line." Target wave 1 keeps the existing Captain introduction; **Heavy Striker** enters in wave 2. MVP: **Knight**, wave 2; Target: **Hawk**, wave 2. |
| Sector 3, squad 3 | **1 BO** + 1 D + 1 G / 1 SH + **1 HK** + 1 K | 1 B + **1 WS** / **1 K** + 1 GT | Target: **Spider**, wave 1; Target: **Knight**, wave 2; all of its earlier threats are known; MVP: **Boar**, wave 1; **Hawk**, wave 2. |
| Sector 4, squad 1 | 1 SP + 1 D + 1 GT / 1 HK + 1 SP + 1 WS | 1 WS + 1 LM + 1 G + 1 GT | None |
| Sector 4, squad 2 | 1 SH + 1 G / 1 SP + 1 K + 1 GT | 1 B + 1 BO + 1 BR + 1 G | None |
| Sector 4, squad 3 | 1 SP + 1 BR + 1 G / 1 SH + 1 SP + 1 BO + 1 WS | 1 C + 1 SH + 1 HK + 1 GT | None |
| Final approach, squad 1 | 1 SH + 1 SP + 1 BR + 1 G + 1 GT / 1 BO | 1 SH + 1 HK + 1 D + 1 WS + 1 GT | None |
| Final approach, squad 2 | 1 HK + 1 SH + 1 WS + 1 GT + 1 G / 1 D | 1 BO + 1 K + 1 B + 1 GT + 1 G | None |

Target Sector 4 and final-approach rows list totals because their source docs do not split those squads into waves. Every weapon type is introduced **by the end of Sector 3**, because picking Miyako skips Sector 4.

Other first-time hints:
- **Heavy Striker:** "Heavy blade: don't mash. Parry white, dodge or jump red."
- **Twin pistols in Target:** same hint as MVP.
- **Chakram:** "Parry the white throw to knock it down. Jump or dash away from the red return."
- **Magic:** "Leave red circles. Parry white orbs."

Rules for introductions:
- Every Striker in Sector 1 is a **plain Shardline Edge Striker**. No sidearm, Heavy Striker, beam, thrown chakram or magic appears there.
- Keep the existing Sector 1 Gunner and Lancers in their existing teaching fights. They receive the new weapon props but keep their old moves in Sector 1. The first Sector 1 fight is Strikers only.
- Only **one previously unseen threat enters in a given wave**. Target has eight new threats to introduce across six squads before Sector 4 when the existing Bulwark and Captain are counted. Where a Target squad has two introductions, they are in different waves. The second starts only after current attacks finish, and its first attack is exclusive (§5, rule 10).
- Within a wave, replace the **first slot of the matching archetype** unless the row makes another assignment necessary. Keep existing `SquadSlot.slotId` values, spawn positions, wave triggers and cloaking flags, because slot IDs store kills and scrap.
- Apply the fodder substitutions **after** assigning arsenal loadouts. Exact MVP slots are in [fodder-roster-spec.md](fodder-roster-spec.md) §6.2. Dog, Bear and Knight drop 8 scrap; Spider drops 10. Only Target Sector 2 squad 1 changes its clear bonus, from **10 to 12**.
- At most one Heavy Striker per squad.
- MVP remains Strikers and Gunners after Sector 1, following GDD §12. Chakrams and magic are Target features with the Lancer. The existing Sector 1 Lancers in Unity remain.
- Loadouts are fixed per slot, never random.

Sources: `Enemies/SquadTrigger.cs:137-338` defines the Unity waves; placements are `Greybox/Sector1SkybridgeBootstrap.cs:117-119`, `Greybox/Sector2FoundryBootstrap.cs:311-312`, `Greybox/Sector3ApproachBootstrap.cs:280-282`, `Greybox/Sector4LanternWardBootstrap.cs:332-334` and `Greybox/CradleChamberBootstrap.cs:144-145`. Leave the removed extra `BuildS3MvpS4` unplaced.

## 7. VFX and SFX hooks (PROPOSED)

Unity events exist in `Combat/CombatEvents.cs:27-51` and `Combat/ParryResolver.cs:19`. Look up the weapon from the robot's loadout, `CurrentMoveId` and `CurrentHitId` (`Enemies/SquadRobot.cs:34-44`), and store that information with each projectile because the robot may have moved on before contact.

| Event | Status | Use |
|---|---|---|
| `CombatEvents.OnEnemyAttackStarted(enemy, attackId, telegraphColor)` | Existing | Startup frame 0: set visor and weapon to white or red, show floor shape and edge indicator, play the standard white chime or red alarm. For the chakram return, fire a **new** attack ID with red when the hover begins. Heavy Striker adds her rev whine on the same frame |
| `CombatEvents.OnEnemyAttackActive(enemy, attackId)` | Existing | First active frame: swing trail, muzzle flash, beam, glyph eruption, chakram launch or chakram return. Stop the charging VFX |
| `ParryResolver.OnParryResolved(result, attacker, defender, attackId)` | Existing | Sole source for contact audio and VFX: parry, reflection, guard, player hit and chakram knockdown. Do not play a second contact sound from projectile events |
| `CombatEvents.OnPlayerAttackResolved` | Existing | Hero hits the robot. Heavy Striker armour shows armour-chip sparks and a dull clang, with no flinch |
| `CombatEvents.OnEnemyCloakChanged` | Existing | Unchanged cloak and reveal effects for both Lancer loadouts; hide and restore the weapon with the body |
| `CombatEvents.OnTelegraphFlash(GameObject enemy, int attackId)` | Existing design hook; **new in Unity code** | White flash 12f before each melee impact or expected projectile arrival. Reuse the design name from the boss docs. For red attacks, do not use a white flash |
| `CombatEvents.OnEnemyAttackEnded(GameObject enemy, int attackId, EnemyAttackEnd reason)` | **New** | Once per attack: cleanup of trails, loops, decals and indicators. Reasons: Completed, Interrupted, KnockedDown, Reflected, OwnerDown, Reset. This also covers the projectile-ended behaviour in the Sector 1 design doc. |

Do not reuse `OnEnergyRingWarning` / `OnEnergyRingActivated` for glyphs: those events belong to the level's energy rings.

Weapon sounds use the SFX bus. Stingers use **`SFX/Stingers`**, not Music (GDD §6.6). Looping sounds stop on `OnEnemyAttackEnded`, shutdown, death and reset. Limit saw idle loops to the Heavy Strikers within 12 m.

Suggested audio IDs are **PROPOSED**. Fallback names are fields of `Audio/AudioClipBank.cs`.

| Weapon / moment | Hook | VFX | Suggested audio ID | Fallback |
|---|---|---|---|---|
| All white / red warnings | `OnEnemyAttackStarted` | White diamond or red triangle; weapon and visor override | Existing white chime / red alarm | `telegraphWhiteProjectile`, `telegraphWhiteRobotSlash`, `telegraphWhiteRing`, `telegraphRedLaser`, `telegraphRedSweep`, `telegraphRedTrap`, `telegraphRedCharge` |
| Shardline Edge, power-on | Existing spawn | Three flat segments extend from the bracer | `robot_eblade_on_01` | No sound, or a very short quiet mechanical click |
| Shardline Edge, swing | `OnEnemyAttackActive` | Flat segmented trail in the telegraph colour | `robot_eblade_swing_01`–`03`; delayed cut `robot_eblade_swing_heavy_01` | `strikerSwing`, `strikerSwingDelayed` |
| Shardline Edge, hit | `OnParryResolved` | Sparks | Existing hit sound | `strikerHit`, `strikerHitDelayed` |
| Longspur, plasma bolt | Start / active | Thin dashed sight; oval bolt | `robot_plasma_charge_01` / `robot_plasma_rifle_fire_01` | `gunnerChargeAimed` / `gunnerShot` |
| Longspur, beam charge | `OnEnemyAttackStarted` | Sweeping red dashed sight, then solid red lane; red capacitor slabs | `robot_plasma_beam_charge_01` | `telegraphRedLaser` plus `astraLanceTell` underneath |
| Longspur, beam fire | `OnEnemyAttackActive` → `OnEnemyAttackEnded` | Straight red beam for 12f, sparks on cover | `robot_plasma_beam_fire_01` | `heptarchLaserActive`, shortened and quieter |
| Flickerpump and Skipjack Pair | Start / active per shot | Small white muzzle pulse; white bolt | `robot_plasma_pistol_tell_01` / `robot_plasma_pistol_fire_01`–`03` | `telegraphWhiteProjectile` / `gunnerShot` at pitch 1.15 |
| Any reflected shot or orb | `OnParryResolved`, then reflected hit on robot | Existing parry spark; dim dashed return trail | `robot_plasma_reflect_01`; robot impact `robot_plasma_reflect_hit_01` | `gunnerShotReflect`, `robotEnemyHit` |
| Returnwheel, throw | Start / active | Dashed white curve; spinning white ring; loop during flight | `robot_chakram_throw_01`, `robot_chakram_loop_01` | `irisRingThrow`, `irisRingWhirLoop` |
| Returnwheel, return | `OnEnemyAttackStarted` (red) | Red chevron lane; red ring; edge indicator | `robot_chakram_return_01`, `robot_offscreen_cue_01` | `irisRingReturnFlutter` plus `telegraphRedSweep` |
| Returnwheel, knockdown | `OnParryResolved` | Ring drops and breaks into sparks | `robot_chakram_knockdown_01` | `irisRingReflect` |
| Returnwheel, catch | `OnEnemyAttackEnded` | Dim gold ring returns to hand | `robot_chakram_catch_01` | `irisRingCatch` |
| Tessera Loom, glyph | Start / active | Gold idle gauntlet → red circle with geometric pattern; vertical red eruption | `robot_glyph_charge_01` / `robot_glyph_erupt_01` | `telegraphRedTrap`, `irisRingTrapArm` / `irisRingTrapTrigger` |
| Tessera Loom, orbs | Start / active | Each orb fully white, scan lines remain white; no gold during telegraph | `robot_orb_charge_01` / `robot_orb_launch_01`, loop `robot_orb_loop_01` | `astraLanceTell` / `astraBoltLaunch` |
| Tessera Loom, swipe | Start / active | Short white arc from gauntlet | `robot_loom_swipe_01` | `strikerSwing` |
| Gristmill Saw, idle | Robot spawn/enable; stop on shutdown or reset | Spinning belt; no telegraph glow | `robot_saw_idle_loop_01` | Silent until a dedicated motor loop exists; the rev and grind sounds still play |
| Gristmill Saw, rev | `OnEnemyAttackStarted`, same frame | None additional; keep the normal white or red telegraph | `robot_saw_rev_01` | `lowSweepScrape` raised in pitch; the standard chime or alarm still plays |
| Gristmill Saw, slam | `OnEnemyAttackActive` | Floor sparks and a few armour-coloured chips | `robot_saw_slam_01` | `robotEnemyHit` |
| Gristmill Saw, grind | `OnEnemyAttackActive` → end of active frames | Low red arc and sparks along the floor | `robot_saw_grind_loop_01` | `lowSweepScrape` |
| Gristmill Saw, grab | `OnEnemyAttackActive`; contact through `OnParryResolved` | Red lane during startup; saw trail during lunge; sparks on shove | `robot_saw_lunge_01`, `robot_saw_grab_shove_01` | `robot_saw_rev_01` tail / `robotEnemyHit` |
| Gristmill Saw, armour and stagger | `OnPlayerAttackResolved`; `OnParryResolved` | Grey armour chips; stagger stops the saw | `robot_saw_armor_clang_01`, `robot_saw_stall_01` | `enemyArmoredHit` / `enemyBlock` |
| Any weapon, off-screen | Start and while off-screen | Edge diamond or triangle | `robot_offscreen_cue_01` | The existing directional white or red warning sound |

## 8. Animation clips

Squad robots are outside the main scope of [animation-clip-list.md](animation-clip-list.md) (line 493). Reuse its shared girl-rig clips first. The capsule placeholders in `Enemies/SquadDirector.cs:172-183` can keep using procedural poses until animated models are wired in. The 12 mob clips in `hero-animation-mockup/fbx/MobRobot.fbx` are a mockup only (`animation-clip-list.md` line 424). Gameplay timers remain authoritative; no root motion.

| Action | Clip | Existing tier | Adaptation | Delivery tier for arsenal |
|---|---|---|---|---|
| Idle, walk, run, strafe, back off | `girl_shared_idle_combat`, `girl_shared_walk`, `girl_shared_walk_back`, `girl_shared_strafe_l`, `girl_shared_strafe_r`, `girl_shared_run`, `girl_shared_backstep` | P0 | SHARED; weapon grip IK. Heavy Striker plays locomotion at lower speed | P0 / existing |
| Energy blade: Slash 1, Slash 2, Delayed cut, Low sweep | `lian_glaive_combo_1`, `lian_glaive_combo_2`, `lian_glaive_combo_3`, `lian_glaive_low_sweep` | P0 | SHARED, retimed to Striker data | P0 / existing |
| Rifle plasma bolt and beam aim | `conductor_lance_aim` | P2 | REUSED-WITH-RETARGET: two-handed rifle grip | **P1**, because the rifle starts in Sector 2 |
| Rifle fire | `conductor_lance_fire` | P2 | REUSED-WITH-RETARGET: hold aim during the 12f beam | **P1** |
| Sidearm burst | `noa_quickdraw_shot`; until Noa clips exist, `conductor_bolt_launch` | P3; P2 | REUSED-WITH-RETARGET: left-arm upper-body layer, blade held in right hand. Create a separate left-arm version; do not mirror the whole body | **P1** |
| Twin-pistol burst | `noa_quickdraw_shot`, `noa_twin_shot_left` | P3 | REUSED-WITH-RETARGET: alternating upper-body shots, retimed to 30f spacing. Fallback: `conductor_bolt_launch` | **P2** |
| Rifle or pistol shove | `lian_thrust_start` | P0 | SHARED, retimed to 36/6/42f | P0 / existing |
| Heavy overhead slam | `rhea_ground_slam` | P3 | REUSED-WITH-RETARGET: two-handed saw grip, retime to 66/8/72f. Fallback: `lian_glaive_combo_3` (P0) | **P2** |
| Heavy grind sweep | `lian_glaive_low_sweep` | P0 | REUSED-WITH-RETARGET: two-handed grip; stretch active sweep to 24f | **P2** |
| Heavy grab lunge | `rhea_grab_start` | P3 | REUSED-WITH-RETARGET: combine with `lian_charge_loop` (P0) for the lunge movement | **P2** |
| Heavy stagger and break | `girl_shared_stagger`, `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover` | P0 | SHARED | P0 / existing |
| Chakram throw | `iris_ring_throw` | P1 | SHARED, retimed to 48f startup | P1 / existing |
| Chakram catch | `girl_shared_idle_combat` | P0 | REUSED-WITH-RETARGET: short procedural hand lift at the catch | P1 |
| Chakram close moves | `lian_thrust_start`, `lian_charge_start`, `lian_charge_loop`, `lian_charge_recover`, `lian_glaive_low_sweep` | P0 | SHARED, retimed | P0 / existing |
| Magic glyph | `conductor_overhead_cast` | P1 | SHARED, retimed to 72/8/54f | P2 |
| Magic orbs | `conductor_bolt_charge`, `conductor_bolt_launch`, `conductor_bolt_recover` | P2 | REUSED-WITH-RETARGET: left forearm projector | P2 |
| Magic close swipe | `lian_glaive_combo_1` | P0 | SHARED, retimed to 42/6/48f | P2 |
| Hit, recoil, break, shutdown | `girl_shared_hitreact_light`, `girl_shared_parry_recoil`, `girl_shared_break_*`, `girl_shared_defeat_kneel` | P0 | SHARED | P0 / existing |

No new clip is required to ship. Optional polish clips, all **P4** and not counted until approved: `robot_r1_heavy_slam`, `robot_r1_heavy_grind`, `robot_r1_heavy_grab`, `robot_r3_twin_fire` and `robot_r2_chakram_catch`. The current 278-clip total therefore stays unchanged. Follow the mirroring rule in `animation-clip-list.md`.

## 9. Time and XP impact (PROPOSED estimates)

These are static design estimates, not timed runs. Baseline: [fifteen-minute-check.md](fifteen-minute-check.md) and [sector4-miyako-stretch-spec.md](sector4-miyako-stretch-spec.md) §6.

- The energy-blade reskin adds **0 s**.
- Each new threat adds a one-time learning allowance: **2 s skilled / 5 s first-timer**. MVP introduces 4 new threats (rifle beam, sidearm, Heavy Striker, twin pistols): **8 / 20 s**. Target adds chakram and magic, for 6: **12 / 30 s**.
- Each Heavy Striker has **20 HP** more than the Striker she replaces. At the existing rate of **6.0 s skilled / 9.6 s first-timer per 40 HP Striker**, that is **+3.0 / +4.8 s** per Heavy Striker. Her armour may add a little time and her parry stagger may remove some; assume these offset until playtests.
- All other variants keep their base HP.
- No time is subtracted for damage from reflected shots.

| Build and route | Heavy Strikers | Added seconds, skilled / first-timer | Before, skilled / first-timer | After, skilled / first-timer |
|---|---:|---:|---:|---:|
| **MVP, Miyako fought** | 6 | 8 + 18 = **26 s** / 20 + 28.8 = **48.8 s** | 33.7 / 53.9 min | **34.1 / 54.7 min** |
| **MVP, Miyako picked** | 4 | 8 + 12 = **20 s** / 20 + 19.2 = **39.2 s** | 28.3 / 45.6 min | **28.6 / 46.3 min** |
| **Target, Miyako fought** | 5 | 12 + 15 = **27 s** / 30 + 24 = **54 s** | 33.7 / 53.9 min | **34.2 / 54.8 min** |
| **Target, Miyako picked** | 3 | 12 + 9 = **21 s** / 30 + 14.4 = **44.4 s** | 28.3 / 45.6 min | **28.7 / 46.3 min** |

The Target rows apply the Target arsenal's added time to the same baseline for comparison; they are not a separate estimate of the whole Target run.

Both routes still clear the jam's 15-minute minimum. A skilled run when Miyako is picked is still below our own 30-minute floor, by about **1.3–1.4 min**. Do not add enemies or inflate HP in this arsenal just to close that gap.

**XP/scrap: unchanged.** Each variant keeps its base archetype's drop, including the Heavy Striker at **8**. Keep every squad-clear bonus and slot ID. The main path still ends at **1,129** when Miyako is fought and **842** when she is picked. Level 10 needs **840**: it arrives at the third Sector 4 squad (**894**) when Miyako is fought, and at the second final-approach squad (**842**) when she is picked. Either way, the player reaches the Heptarch at level 10.

Known existing Unity issue, separate from this arsenal: the current Sector 4 route gives **1,139** XP/scrap because a clear bonus of 0 falls back to 10 (`Enemies/SquadDirector.cs:151`; GDD §13.1). Sector 4 robots also spawn below the level. Fix those existing issues before integrating arsenal loadouts there; this arsenal neither causes nor changes them.

### Fodder roster addition (v0.7.4; deaths and run time updated in v0.7.5, PROPOSED tuning)

The Dog, Bear, Spider and Knight are separate robot types, not weapon loadouts. Stats, movesets, tokens, counters, deathblows and clips are in [fodder-roster-spec.md](fodder-roster-spec.md); the Unity build is in [unity-brief-fodder-roster.md](unity-brief-fodder-roster.md). §6 above includes their substitutions. All four are in MVP (**DECIDED (coordinator), open to change if REX MODE objects**). The Spider stays hallway-only and the jump-quest Spider remains documented but disabled (**DECIDED (coordinator), open to change if REX MODE objects**). The dimmer accent colours go to Elf as proposals (**DECIDED (coordinator), open to change if REX MODE objects**).

**Fodder deaths — DECIDED (REX MODE, 4:48 PM ET, and the coordinator):** every fodder robot, including Striker, Gunner, Lancer and all arsenal variants, dies immediately at **0 HP** and breaks apart mechanically, with no gore. A deathblow during a 3.0 s posture break is an optional bonus. Its cut remains at **0.40 s** and its total remains **0.90 s**. Both kills give the robot's normal scrap. Only the deathblow gives **+15 mana** ([resources-spec.md](resources-spec.md) §1.3); there is no extra scrap. Only bosses are deathblow-only. XP/scrap remains **1,129 / 842**.

| Build and route | Hallway robots | v0.7.4, min | Time saved, skilled / first-timer | **v0.7.5, min** |
|---|---:|---:|---:|---:|
| MVP, Miyako fought | 71 | 38.0 / 61.6 | −36.2 / −54.0 s | **37.4 / 60.7** |
| MVP, Miyako picked | 53 | 31.7 / 51.7 | −27.0 / −40.3 s | **31.2 / 51.0** |
| Target, Miyako fought | 52 | 37.9 / 61.4 | −26.5 / −39.5 s | **37.5 / 60.7** |
| Target, Miyako picked | 40 | 31.6 / 51.5 | −20.4 / −30.4 s | **31.3 / 51.0** |

The time estimates above include the arsenal and sector-structure changes and subtract the estimated savings from optional fodder deathblows; see [fodder-roster-spec.md](fodder-roster-spec.md) §6.5. Added run time is fine (**DECIDED (coordinator), open to change if REX MODE objects**). First-time hints are in [fodder-roster-spec.md](fodder-roster-spec.md) §6.3.

### v0.7.6 addendum — Boar and Hawk (PROPOSED)

R-11 Boar and R-12 Hawk are separate robot types, like the Dog, Bear, Spider and Knight, not weapon loadouts. The Boar (**BO**, 45 HP / 45 posture / 8 scrap) makes a **white** outbound pass and a **white** return pass, with a **red** Vent stamp. The Hawk (**HK**, 30 HP / 30 posture / 8 scrap) makes a **white** Talon dive and **white** Wing swipe, and a **red** Crashing stoop. Full rules: [fodder-roster-spec.md](fodder-roster-spec.md) §12.

The compositions in §6 now include six swaps in MVP and six in Target. Both robots are in both builds and are introduced in **`S3-S3`**. **DECIDED (REX MODE, 5:20 PM, via designer chat).** Every swap keeps 8 scrap, and no clear bonus changes: XP/scrap remains **1,129 / 842**. Both die at 0 HP with no direct mana; an optional deathblow during a 3.0 s break gives **+15 mana**.

Static estimates, not timed runs. Start from the unrounded v0.7.5 totals and use the same rates: **6.0 s skilled / 9.6 s first-timer per 40 HP** and **2 / 5 s** of learning per new threat. Add **1 / 2 s per Hawk** for waiting until it can be hit. The Boar adds no extra time beyond its HP. Robot counts are unchanged, so the v0.7.5 optional-deathblow saving is unchanged.

| Build and route | Net HP | Time change, skilled / first-timer | v0.7.5, min | **v0.7.6, min** |
|---|---:|---:|---:|---:|
| MVP, Miyako fought | −15 | +4.8 / +12.4 s | 37.4 / 60.7 | **37.5 / 60.9** |
| MVP, Miyako picked | −10 | +4.5 / +11.6 s | 31.2 / 51.0 | **31.3 / 51.2** |
| Target, Miyako fought | −65 | −2.8 / +0.4 s | 37.5 / 60.7 | **37.4 / 60.7** |
| Target, Miyako picked | −30 | +1.5 / +6.8 s | 31.3 / 51.0 | **31.3 / 51.1** |

Check, MVP fought: −15 HP × 6.0 / 40 + 4 s learning + 3 s for Hawks = **+4.8 s** skilled; −15 × 9.6 / 40 + 10 + 6 = **+12.4 s** first-timer. Target saves more time because several swaps replace Heavy Strikers or a Knight. All picked-Miyako runs remain above our own 30-minute floor. First-timer runs with Miyako fought remain slightly above our own 45–60 minute target. These are our own targets, not jam rules.

## 10. Unity build order

Add an optional loadout field to `SquadSlot` (`Enemies/SquadDirector.cs:231-239`), defaulting to the base weapon, and clone or load separate variant data rather than editing shared `EnemyData` instances (`SquadDirector.cs:172`). Select MVP or Target through `BuildProfile.Target` (`Flow/BuildProfile.cs:14`). All weapon props are placeholders until Elf approves final art.

| Step | Work | Done when | Placeholder fallback |
|---:|---|---|---|
| **1** | **Energy-blade reskin.** Replace the Striker blade with the Shardline Edge in every sector, preserving all timings. Set robot red telegraphs to #E0402F | Sector 1 route is playable; Striker timings match `EnemyContentFactory.cs:52-58`; idle blade is dim teal-cyan and switches to exact white or red during attacks | Elongated flat cube with an emissive edge, attached to the existing capsule |
| **2** | **Ranged and red token enforcement, plus plasma rifle.** Add multi-projectile storage, the token rules in §5, range-aware move selection, the charged beam and its floor lane. Enable the beam from Sector 2 | With two rifle Gunners and another ranged test attacker, only one ranged telegraph occurs at a time; the beam cannot start while any other ranged token is held; dashing sideways avoids it; cover stops it; Sector 1 Gunner still fires only white shots | Existing carbine cube; a `LineRenderer` for the sight and beam. If the beam fails, use the existing Aimed shot |
| **3** | **Pistols and reflections.** Sidearm Striker and twin-pistol Gunner share one burst implementation | Each shot in a 3-shot and 4-shot burst can be parried separately; arrival spacing is at least 30f; perfect parries reflect into the sender or another robot in the path; normal parries destroy shots; reflected shots survive the sender's shutdown | Small cubes for pistols and existing `GunnerShot` spheres. Fallback loadout: plain Striker or rifle Gunner |
| **4** | **Heavy Striker with Gristmill Saw.** Add her from Sector 3 as placed in §6, with armour, stagger, all three attacks and saw audio | Light attacks deal HP and posture without interrupting her windup; posture break interrupts; parrying the slam staggers her; jump and dash clear the grind sweep; the grab is red for at least 0.80 s; she never takes the ranged token; all saw loops stop on death | Oversized grey slab with a scrolling dark stripe, or the plain Striker if the whole variant is not ready |
| **5** | **Chakram Lancer.** Add outbound and return paths, knockdown, off-screen indicator and cloak integration (Target) | Throwing from several angles produces a fixed return lane; rotating the camera away shows the indicator on the chakram; parrying or guarding the outbound throw prevents the return; jumping or dashing clears the return; cloak still reveals for 0.40 s before any telegraph | Flat rotating cylinder, or the Lancer's existing close moves |
| **6** | **Techno-sorcery Lancer.** Add glyphs and homing orbs (Target) | Only one glyph exists; it never overlaps another red attack; at least two exits remain near arena edges; orbs are gold only while idle and entirely white while attacking; perfect parry reflects an orb and damages a robot | Flat red cylinder decal and existing spheres, or the base Lancer |
| **7** | **Full route integration.** Apply §6 to MVP and Target, add hints, audio and reused animations; clean up on reset | Run both builds with a main-girl pick and a Miyako pick; no softlocks after death or reset; XP is unchanged and level 10 is reached before the Heptarch; record timed runs for comparison with §9 | Disable any unfinished loadout per slot and substitute its base robot |

## 11. Push-back and changes from the coordinator's mapping

| Coordinator proposal | Decision | Reason |
|---|---|---|
| Sector 1 gets only plain saber Strikers | **Read as applying to Strikers.** Every Sector 1 Striker is a plain energy-blade Striker. Keep the existing Sector 1 Gunner and Lancers with their existing moves, giving them the new props only | Removing them would delete the existing reflection, reach and cloak lessons and change XP. No new weapon attack is added to Sector 1 |
| Chakram outbound is white; return is red | **Keep the colours, constrain the path.** Fixed paths, a planted Lancer, a 1.00 s harmless hover, and an indicator that follows the chakram | A returning red attack can come from behind. Parry only covers 140° in front, and a dodge also needs a visible direction |
| Knocked-down chakram | **Any parry or guard ends the chakram; no return.** No reflected damage | Matches "parry to knock it down" and rewards the parry with a punish window |
| Twin-pistol fast white burst | **4 shots, 0.50 s apart; sidearm 3 shots, 0.60 s apart.** Lock aim for the whole burst | Faster shots would trigger the parry-spam penalty or break the 0.33 s white minimum. Moving players could otherwise receive two shots close together |
| Glyph circles | **One circle, exclusive attack.** No other robot attacks during a glyph | Overlapping red floor attacks can remove the safe exit |
| Rifle charged beam and sweeping sight | **Only the sight sweeps; the beam is straight and locks for 0.50 s.** The beam takes the ranged token and the red slot | A sweeping damaging beam would make a single sideways dodge unreliable. The current director has no ranged limit |
| Weapon replacement as listed | **Keep existing white rifle shots as Plasma bolt, and keep Lancer close moves with the chakram** | The rifle needs a white attack to alternate with red beams and to allow reflections. Lancers still need an answer when the player is close |
| Magic orbs holographic gold, with telegraph override | **Accept, and make the whole orb white during the attack** | A gold core or gold trail could hide the telegraph. Reflected orbs use a distinct dim dashed trail |
| Reflected shots damage robots | **Reflect into the first robot hit, not only the owner** | Current code damages only the original shooter, so a reflected shot can pass through another robot without damaging it |
| Heavy Striker: revving lunge with a white grab-feint | **Use a pose-only feint; show red for the entire 1.00 s** | A white telegraph must remain parryable. Changing white to red would make the colours unreliable |
| Heavy Striker: optional heavy armour | **Include armour during startup and active frames.** Hits still deal HP and posture; recovery remains interruptible | Punishes button mashing while preserving a clear punish window |
| Chakrams and magic for the Lancer | **Target only**, matching the existing Lancer scope | MVP is defined as Strikers and Gunners. REX MODE can move them into MVP if he wants every weapon in that build |
| Target introductions, one new threat at a time | **One new threat per wave**, rather than always one per squad, in three Target squads | Target already introduces the Bulwark and Captain, and all weapons must appear before Sector 4 can be skipped |
| Build order guess: saber, rifle, pistols, then chakram and magic | **Accept, insert the Heavy Striker after the pistols**, and fix tokens with the rifle | The rifle beam is the first new ranged attack and needs the token rule immediately |

## 12. Open questions

### For REX MODE
1. Is the Sector 1 interpretation correct: keep the existing Gunner and Lancers with their old teaching moves? The strict alternative removes those robot types from Sector 1 and needs XP compensation.
2. Should chakrams and magic stay Target-only, or should MVP also include Lancer loadouts so every player sees all of the requested weapons?
3. Is the Heavy Striker acceptable at 60 HP and 60 posture, with full interruption immunity during windups, and no XP change?

### For Elf
1. Do the placeholder weapon silhouettes work with the robot bodies: the segmented Shardline Edge, the boxy pistols, the forked Longspur rifle, the three-lobed Returnwheel, the Tessera Loom gauntlet and the oversized Gristmill Saw?
2. Can the idle weapon colours follow each robot's visor colour without conflicting with the final materials?
3. Does the Heavy Striker need a broader armour silhouette, and can the 2.6 m saw fit her rig and the existing shared animations?

## AI tools used

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: robot arsenal design and documentation. Add to `AI_DISCLOSURE.md` when committed.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: folded in the Dog, Bear, Spider and Knight fodder roster. Add to `AI_DISCLOSURE.md` when committed.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: updated fodder deaths and run-time estimates for GDD v0.7.5. Add to `AI_DISCLOSURE.md` when committed.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: v0.7.6 Boar and Hawk slot swaps and run-time estimates. Add to `AI_DISCLOSURE.md` when committed.
