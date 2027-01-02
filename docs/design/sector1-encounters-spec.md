# Sector 1 Enemy Encounter Spec — Robot-Girl Squads

> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

> **GDD v0.6.1:** fixed boss order **Lian → Iris → Astra → Heptarch Engine**, with replacement chains in GDD §7.2. The hero starts with the minimal kit in GDD §4.7; dash strike, air attacks and other extra moves unlock through levels or boss steals (GDD §10.5). Robots still drop scrap.

> **Engine:** Unity URP. **Sources:** GDD v0.5 (`docs/GDD.md`, source of truth), `sector1-greybox-spec.md`, `player-controller-tuning.md`, `boss1-duelist-spec.md` and the robot-girl placeholder files on `claude-mode`.
> **Values:** Unmarked values come from those sources. **(proposed)** marks a new value or behavior. A table, subsection or bullet marked **proposed** applies that mark to everything in it except values identified as GDD or greybox. Posture results derived from GDD multipliers are shown in the proposed move tables.
> **Content:** All three robot types are clearly adult, fully covered in opaque armor, and original. Defeats are stylized sparks, loose parts and shutdowns. No gore, no copyrighted characters, nothing from `zurgace/placeholder-mmo`.

**Summary:** three fights, 9 robots, **45 + 50 + 55 = 150 s** of squad combat within Sector 1's 5.0 min. Main-path XP/scrap from robot drops before the boss is **78**; the optional caches add 30 and 35 XP/scrap, and three squad clears add **30**.

## 1. Archetypes

### 1.1 Naming **(proposed mapping)**

Use the **GDD names** in gameplay, data and UI. The art folder `concept-art/placeholders/2027-01-01/robot-girls/` uses the filenames below. Those files are Git LFS pointers only, with no sidecar text; appearance notes come from the matching local generation prompts for the same files. All three placeholder designs were generated without weapons, so weapons must be added.

| Name used here and in GDD | Data ID | Art folder file | Reason |
|---|---|---|---|
| **R-1 Striker** | `r1_striker` | `combat-android_r3_pick.jpg` (combat android) | Standard unit → basic melee |
| **R-3 Gunner** | `r3_gunner` | `assault-robot_r3_pick.jpg` (assault) | Broad-shouldered unit → carbine and ranged pressure |
| **R-2 Lancer** | `r2_lancer` | `infiltrator_final_r2v2.jpg` (infiltrator) | Flanker → reach attacks and the GDD Lancer's red moves |

This mapping keeps the GDD and greybox compositions. R-4 Bulwark, R-5 Drone and R-6 Captain do not appear in Sector 1.

### 1.2 Roles and silhouettes

| Type | Role | Silhouette and readability |
|---|---|---|
| **R-1 Striker** | Slow basic melee; teaches parrying | From art prompts: white-and-black armor, bob-shaped white helmet, teal-cyan `#1FC79A` visor (§1.9). **(proposed)** One short, wide arm-blade, held low; upright, squared stance. Neutral armor means the weapon flash carries the telegraph. |
| **R-3 Gunner** | Ranged support; uses raised pads and forces cover use | From art prompts: gunmetal-and-crimson armor, crimson mask, split cyan-blue `#25AEF5` visor (§1.9), shoulder armor, long mechanical cable ponytail. **(proposed)** Long horizontal carbine; stays upright on pads. Crimson plating is cosmetic and matte: never let it pulse or glow like a red telegraph. If playtesters confuse it, mute the crimson. |
| **R-2 Lancer** | Flanker; red attacks and cloaking | From art prompts: matte black-and-gold armor, mask face plate, gold `#E8C35A` visor (§1.9). **(proposed)** Spear about 2.6 m long, held diagonally, so the reach reads from across the arena. Add a subtle cyan rim so the dark body stays visible on dark tunnel and city backgrounds; the rim is not a telegraph. |

### 1.3 Stats

| Type | HP | Posture | Approach speed **(proposed)** | Circle speed **(proposed)** | Aggro range **(proposed)** | XP/scrap |
|---|---:|---:|---:|---:|---:|---:|
| R-1 Striker | 40 | 40 | 3.5 m/s | 2.0 m/s | 25 m | 8 |
| R-3 Gunner | 30 | 30 | 3.8 m/s | 2.5 m/s | 25 m | 10 |
| R-2 Lancer | 50 | 50 | 4.8 m/s | 2.8 m/s | 25 m | 10 |

- **(proposed)** Aggro is measured horizontally inside the robot's own arena. The greybox trigger starts every fight and activates wave 1; aggro never starts a fight before that trigger. Once activated, robots track the player throughout the locked arena. All robots use 420°/s turning and a 0.4 m NavMesh radius.
- Robot posture fills upward and recovers at **8/s after 2 s** (GDD). Player: 100 HP, 100 posture.
- Player reference: light reach **2.2 m**, heavy **2.5 m**, front arc 100°; Dash Strike **4 m**; dash **5.0 m** in 0.18 s, i-frames **0.00–0.20 s**, cooldown **0.45 s**. Parry: perfect **0–0.10 s** (frames 1–6), normal **>0.10–0.20 s** (frames 7–12), then guard while held; 140° frontal arc.

### 1.4 Shared attack rules

- **White = parryable**, **red = unparryable**. Any attack can be avoided with dash i-frames; jumping clears only the low sweeps. Parrying or guarding a red attack gives no protection, ends guard and applies full damage.
- **(proposed)** Show the color from the first startup frame. Use the Boss #1 cues: white diamond icon and bright chime, red triangular icon and low alarm. A white flash plays **12f (0.20 s)** before melee impact or before an expected projectile impact.
- **(proposed)** Timings are 60 gameplay frames per second, scaled time. Each hit runs Startup → Active → Recovery. A non-final combo hit shows recovery **0f**: the next hit's startup begins immediately. Each hit damages the player at most once.
- **(proposed)** Cooldowns start when the whole move ends or is interrupted. Recovery is the player's punish window.
- **(proposed)** Track the player during startup until the final **12f (0.20 s)**, then lock direction. Red lunges and sweeps lock for the final **18f (0.30 s)**.
- **(proposed)** Perfect parry recoil follows the Boss #1 rule and starts when the robot receives `OnParryResolved` from the player-side `ParryResolver`: 0.4 s (GDD). On a non-final hit, close that hitbox and play recoil on the upper body while the next hit continues on schedule. On a final hit, recoil replaces the first 0.4 s of recovery. If the parry breaks posture, the break takes priority.
- Posture: for white attack posture P, perfect parry → player 0 / robot 1.5P; normal → player 0.25P / robot P; guard → player 0.60P / robot 0; hit → player P / robot 0. Avoided attacks give both sides 0. Keep fractions.

### 1.5 R-1 Striker moves

| Attack (**proposed**) | Telegraph and tell | Startup / Active / Recovery | Range | Player response | HP damage | Posture damage | Cooldown |
|---|---|---|---|---|---|---|---|
| **Slash 1** | **White.** Short blade over right shoulder; bright chime | 48f / 6f / 0f<br>0.8 / 0.1 / 0 s | 2.4 m, 100° arc; step 0.6 m | Parry | 8 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Robot:** perfect 18; normal 12; guard/hit 0 | whole string 120f (2.00 s) |
| **Slash 2** | **White.** Draws blade across to the opposite side; second chime | 30f / 6f / 48f<br>0.5 / 0.1 / 0.8 s | 2.4 m, 100° arc; step 0.4 m | Parry again | 10 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Robot:** perfect 24; normal 16; guard/hit 0 | same string |
| **Delayed cut** | **White.** Holds blade overhead, then downward cut; rising tone. S2 onward | 60f / 8f / 60f<br>1 / 0.133 / 1 s | 2.6 m, 80° arc | Wait, then parry | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Robot:** perfect 30; normal 20; guard/hit 0 | 240f (4.00 s) |
| **Low sweep** | **Red.** Crouches, blade near floor; red ring and low alarm. S2 onward | 48f / 10f / 54f<br>0.8 / 0.167 / 0.9 s | 360°, radius 2.5 m; height 0–0.6 m | Dash sideways or jump | 12 | **Player:** 20 if hit, including parry/guard attempt<br>**Robot:** 0 | 300f (5.00 s) |

- **(proposed)** S1 Strikers use only the two-hit Slash string, the GDD's basic pattern. Slash impacts are 36f (0.60 s) apart, outside the 0.30 s parry-spam threshold.
- **(proposed)** From S2, the Striker adds Delayed cut and Low sweep. Do not use Low sweep twice in a row.

### 1.6 R-3 Gunner moves

| Attack (**proposed**) | Telegraph and tell | Startup / Active / Recovery | Range | Player response | HP damage | Posture damage | Cooldown |
|---|---|---|---|---|---|---|---|
| **Aimed shot** | **White.** Raises carbine; thin dashed white laser and steady rising tone | 60f / 1f / 36f<br>1 / 0.017 / 0.6 s | 3–20 m projectile | Parry; perfect parry reflects | 8 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Robot:** perfect 18; normal 12; guard/hit 0 | 90f (1.50 s) |
| **Twin shot 1** | **White.** Carbine cycles with two clicks; dashed white laser | 48f / 1f / 0f<br>0.8 / 0.017 / 0 s | 3–20 m projectile | Parry or take cover | 6 | **Player:** perfect 0; normal 2.5; guard 6; hit 10<br>**Robot:** perfect 15; normal 10; guard/hit 0 | whole string 180f (3.00 s) |
| **Twin shot 2** | **White.** Second white glint and click | 35f / 1f / 48f<br>0.583 / 0.017 / 0.8 s | 3–20 m projectile | Parry or take cover | 6 | **Player:** perfect 0; normal 2.5; guard 6; hit 10<br>**Robot:** perfect 15; normal 10; guard/hit 0 | same string |
| **Carbine shove** | **White.** Pulls carbine across chest; short chime | 36f / 6f / 42f<br>0.6 / 0.1 / 0.7 s | 2.0 m, 90° arc | Parry | 6 | **Player:** perfect 0; normal 2.5; guard 6; hit 10<br>**Robot:** perfect 15; normal 10; guard/hit 0 | 150f (2.50 s) |

- **(proposed)** Projectile active time of 1f is the firing frame; the projectile then continues. Projectiles travel straight at **12 m/s**, last up to **2.0 s**, and are stopped by B5 cover. Gunner starts a shot only with line of sight.
- **(proposed)** Aimed shot and twin shots: aim locks 12f before firing; the projectile does not home. Twin-shot firings are **36f (0.60 s)** apart. Both shots share one token.
- Projectiles can be parried; a perfect parry reflects them at the shooter (GDD). A normal parry or guard destroys the projectile (controller spec).
- **(proposed)** A reflected projectile travels at **18 m/s** toward its shooter, deals **2× its HP damage** to that Gunner, and deals no additional posture damage beyond the perfect-parry posture. If the shooter is already down, the reflected projectile disappears. Reflected projectiles can kill a Gunner at 0 HP.
- **(proposed)** Twin shot is enabled in S3 only. Carbine shove is used only when the player is within 2.0 m.

The Gunner token is held from telegraph until its last projectile ends, so projectiles still count toward the two-attacker limit **(proposed)**.

### 1.7 R-2 Lancer moves

| Attack (**proposed**) | Telegraph and tell | Startup / Active / Recovery | Range | Player response | HP damage | Posture damage | Cooldown |
|---|---|---|---|---|---|---|---|
| **Long thrust** | **White.** Draws spear back; white point and chime | 42f / 6f / 42f<br>0.7 / 0.1 / 0.7 s | line 4.0 m × 1.0 m | Parry | 10 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Robot:** perfect 24; normal 16; guard/hit 0 | 120f (2.00 s) |
| **Lunging stab** | **Red.** Low stance; solid red floor lane, triangular icon, low alarm | 48f / 12f / 60f<br>0.8 / 0.2 / 1 s | lunge up to 6 m; width 1.4 m | Dash sideways | 16 | **Player:** 24 if hit, including parry/guard attempt<br>**Robot:** 0 | 240f (4.00 s) |
| **Spear sweep** | **Red.** Spear lowered to floor; red ring and scraping alarm | 54f / 10f / 54f<br>0.9 / 0.167 / 0.9 s | 360°, radius 3.5 m; height 0–0.6 m | Jump or dash away | 14 | **Player:** 20 if hit, including parry/guard attempt<br>**Robot:** 0 | 300f (5.00 s) |

- **(proposed)** Lunging stab crosses its lane during the 12 active frames and stops at arena boundaries and cover. It has a full-height hitbox and should be dodged sideways.
- **(proposed)** Prefer Long thrust; roughly every second or third attack is red. Never chain two red attacks from the same Lancer. Its cloak behavior is in §2.3.

### 1.8 Armor and finishing regular enemies

| Player attack | HP damage | Posture to robot |
|---|---:|---:|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy (Rising Cut) | 25 | 30 |
| Aerial light (each) | 8 | 6 |
| Aerial plunge | 22 | 25 |
| Dash strike | 12 | 10 |

Player hits give the player 0 posture **(proposed, same as the boss matrix)**.

- **Armor (proposed):** none of the three Sector 1 types has gameplay armor or a shield. Their plating is visual only. A Heavy launches all three slightly, using the GDD's light-robot launch.
- **Flinch (proposed):** a player hit interrupts a robot for **12f (0.20 s)** and cancels its attack, unless the robot is in the final 12f of startup or in active frames. After one light-hit interrupt, light attacks cause no flinch for **60f (1.00 s)**; Heavy and plunge still interrupt outside active frames. This limits permanent stun without adding armor.
- **HP 0:** regular robots shut down immediately (GDD). The deathblow-only rule is for bosses.
- **Posture break:** at max posture, the robot is broken for **3.0 s (180f)**. A fresh Deathblow press within **2.2 m** starts a **0.9 s (54f)** deathblow, during which the player is invulnerable. It kills that robot.
- **Deathblow timing:** The cut applies at **0.40 s (frame 24)**, the impact frame, through the hero's animation event `OnDeathblowImpact`. That event removes the HP segment (or kills the squad robot) exactly once and fires the 0.12 s hit-stop, camera shake and audio sting together. The animation continues from 0.40 s to **0.90 s (frame 54)** as follow-through and recovery. Player and target stay locked until 0.90 s. Ending the animation only releases the lock; it must not apply the cut. The prototype's call to `ReceiveDeathblow()` at 0.90 s must move to this impact event. Place the event only on the hero's clip. Any approach alignment reads the 0.12 s `deathblowApproachTime` from [`player-controller-tuning.md`](player-controller-tuning.md) §7.4.
- **(proposed)** Entering Broken cancels the attack, telegraphs and token immediately, reveals a cloaked Lancer, and removes hostile projectiles already fired by that robot. Damage during Broken still applies and can kill it. If the 3.0 s expires, posture resets to 0 and the robot returns to circling with no armor.
- **(proposed)** Deathblow adds 0 posture. Both death methods give the same scrap. Play the GDD's stylized flash, cut and shutdown; no gore.

### 1.9 Robot visor base colors **(proposed)**

Based on the Character Artist's visor-state sheets. The sheets specify color names but no hex values, so the hexes and the Gunner's split-visor adjustment below are **(proposed)**.

| Robot | Base visor color (sRGB) | Visor shape and silhouette |
|---|---|---|
| **R-1 Striker** | **Teal-cyan `#1FC79A`** (hue 164°) | One continuous, wide, smoothly curved arc on a large black face plate, framed by the rounded white bob helmet |
| **R-2 Lancer** | **Gold `#E8C35A`** (hue 44°) | Angular shallow V below the non-emissive gold brow trim, on the narrow tapered black helmet with swept-back fins |
| **R-3 Gunner** | **Cyan-blue `#25AEF5`** (hue 201°) | Two separate horizontal cyan-blue bars with a clear dark gap in the center, on the narrow pointed crimson mask with the cable ponytail. This splits the single line shown on the current Gunner visor sheet |

- Striker and Gunner are **37°** apart in hue (minimum 30°), and their visor shapes differ as well.
- **Idle and alert:** idle visors are dim; alert visors are brighter and slightly narrower. Both keep the same base hue. These base lights are identification only.
- **Telegraph override:** during a telegraph, the whole visor switches immediately to **white `#FFFFFF`** for a parryable attack or **red `#E0402F`** for an attack to dodge, and the weapon or attack shows the same telegraph. The override lasts until the attack's active frames end or the attack is interrupted; then the visor returns to its base color for the current state. Each following hit in a combo uses its own telegraph color. Do not blend a telegraph color with the base color.
- **Hurt / stunned:** broken, flickering segments in the base color. Entering Broken clears any telegraph. The Gunner's crimson plating stays matte and never glows.
- **Cloaked Lancer:** a faint gold `#E8C35A` visor glint, in addition to the existing shimmer, dotted cyan outline and looping electronic warble. The glint is faint and never white or red. A cloaked Lancer still reveals fully for 0.40 s before any telegraph. **Reveal timing (v0.5.4):** the reveal starts a 24f (0.40 s) Reveal state and fires `OnEnemyCloakChanged(enemyId, Revealing)` on its first frame. That's the cloak-out audio and VFX hook, not `OnEnemyAttackStarted`. It always lands **at least** 0.40 s before `OnEnemyAttackStarted`, or longer if the Lancer then waits for an attack token. A player hit also reveals it through the same event, with no attack following.

## 2. Squad AI

### 2.1 Attack tokens

- **Hard limit: 2 robots attacking at once**, across the whole squad and all waves (GDD). Lower per-fight caps are in §4.
- **(proposed)** A robot requests a token only when in range, off cooldown and, for Gunners, in line of sight. Grant the token before starting the telegraph. Hold it through startup, active frames, combo gaps, recovery and recoil; release it on completion, interrupt, break, death or reset. Gunner tokens also last until hostile projectiles end.
- **(proposed)** Give the next token to the eligible robot that has waited longest. Do not give one robot three turns in a row while another is waiting. Leave at least the fight's minimum gap between the start of attacks by different robots (§4).
- **(proposed)** At most one red attack is in startup or active frames at a time. At most one token holder may be outside the camera view.
- **(proposed)** While the player performs a deathblow, existing attacks continue but no new tokens are granted. On player death, clear all tokens.

### 2.2 Spacing and flanking **(proposed)**

| Type | Attack distance | Without a token |
|---|---|---|
| Striker | Approach to 1.8 m; start within 2.2 m | Circle at 4.0–5.0 m |
| Gunner | Hold 8–12 m; prefers its raised pad | Stay on pad or move to restore line of sight; back away if player is within 5 m, unless using Carbine shove |
| Lancer | Hold 3.0 m; Long thrust within 4.0 m, Lunging stab within 6 m | Circle at 4.5–6.0 m and seek a side angle |

- Keep robots at least **2.0 m** apart. Assign circling slots around the player and change slots at most every **1.5 s**.
- Stop movement at arena edges and cover. Use NavMesh ramps for raised pads. Robots never leave their arena.
- **S1:** all robots stay within 140° of the camera's forward direction relative to the player where possible; no rear attacks.
- **S2:** one Striker may move to either side, up to about 100° from the player's facing.
- **S3:** at most one robot may take a rear position. Other robots stay in front or to the sides.

### 2.3 Lancer cloaking **(proposed)**

The GDD Lancer does not cloak; this adds cloaking only to the second Lancer in S3. The first Lancer remains visible throughout so the player can learn its attacks.

1. After at least **3.0 s** visible and without a token, the Lancer may cloak while moving to a flank.
2. Cloaking lasts up to **3.0 s**. The tell is a **faint gold `#E8C35A` visor glint** plus the existing distorted shimmer, dotted cyan outline and soft looping electronic warble. It is never fully invisible.
3. A cloaked Lancer cannot attack or hold a token. Any player hit reveals it immediately.
4. To attack, it first spends **24f (0.40 s)** becoming fully visible, with a rising synthetic chime. Only then may it request a token and begin a full white or red telegraph.
5. Cooldown between cloaks: **6.0 s**. Only one robot may be cloaked at a time. Show the same off-screen cue if it reveals behind the camera.
6. MVP has no Lancer and no cloaking.

### 2.4 Off-screen attacks

- Off-screen attacks get an audio cue and an indicator (GDD).
- **(proposed)** The indicator sits at the screen edge in the attacker's direction and uses the white diamond or red triangle. Show it from the first telegraph frame until the attack ends. Use the same cue for an attacker hidden behind cover.
- **(proposed)** If a robot is off-screen or occluded when it receives a token, show its indicator and play the directional cue for **18f (0.30 s)** before starting the full telegraph. If it leaves the view during an attack, show the indicator immediately.
- **(proposed)** Pair every audio cue with a visual, so muted play remains readable.

## 3. The three fights

**Coordinates:** local **(x, z)**, where the origin is the center of the arena entrance and +z is forward. World position = **(x, Y, entrance Z + z)**. S1–S3 floors are Y = −10. World X, Z are listed for verification. All spawn coordinates are on the 2 m grid; raised pads keep the greybox's +1 m height.

**Common trigger:** full-width volume 2 m inside the entrance. On activation, close both gates and spawn after the greybox's **0.8 s (48f)** warning. Clear every robot in every wave to reopen both gates.

**(proposed)** Later waves use the same 0.8 s warning. Spawn warnings are cyan pillars with a mechanical power-up sound, not white or red combat telegraphs. If the player is within **3 m** of a spawn point, or another robot occupies it, use the free fallback point farthest from the player. Never spawn behind the player when a forward fallback is free.

### 3.1 S1 — Beat 6, Overpass plaza

- **Arena:** greybox §4.4 and §5; Z 350–368, **18 × 18 m**, local x −9 to 9. Trigger Z 352 (local z 2).
- **Layout:** cover at local (−6, 6) and (6, 6); raised pad at (0, 16), +1 m.
- **Lesson:** teach white parry, posture break and deathblow. Target **45 s**.

| Wave **(proposed)** | Trigger | Enemy and spawn, local (x, z) | World (X, Z) | Drops |
|---|---|---|---|---|
| 1 | Arena trigger | Striker A: (0, 12) | (0, 362) | 8 |
| 2 | Striker A down | Striker B: (−4, 10) | (−4, 360) | 8 |
| 2 | Same | Striker C: (4, 10) | (4, 360) | 8 |

- **Fight XP/scrap from robot drops: 24.** Cumulative: 24.
- **(proposed)** Fallback points: (−4, 16), (4, 16), (0, 6). The last point, (0, 6), is clear of both cover blocks.
- **(proposed)** Non-blocking hint on wave 1: "White attack: parry. Face the attacker." On first posture break: "Press Deathblow." Hide hints after the player succeeds once.

### 3.2 S2 — Beat 8, Parking deck

- **Arena:** greybox §4.4 and §5; Z 428–448, **20 × 20 m**, local x −10 to 10. Trigger Z 430 (local z 2).
- **Layout:** cover at local (−6, 6), (6, 6), (−6, 14); Gunner deck at (0, 16), +1 m, with side ramp.
- **Lesson:** teach **dodge red**, then projectile parry, reflection and cover. Target **50 s**.

| Wave **(proposed)** | Trigger | Enemy and spawn, local (x, z) | World (X, Z) | Drops |
|---|---|---|---|---|
| 1 | Arena trigger | Striker A: (−4, 8) | (−4, 436) | 8 |
| 2 | Striker A down | Striker B: (4, 8) | (4, 436) | 8 |
| 2 | Same | Gunner A: (0, 16), Y −9 | (0, 444) | 10 |

- **Fight XP/scrap from robot drops: 26.** Cumulative: 50.
- **(proposed)** Striker A opens with Low sweep. Hint: "Red attack: dash sideways or jump. Cannot parry." If Striker A dies before showing a red attack, Striker B opens with Low sweep instead.
- **(proposed)** Gunner A opens with Aimed shot. Hint: "White shot: parry. A perfect parry sends it back. Barricades block shots."
- **(proposed)** Fallback points: (8, 14), (8, 10), (2, 4). Keep fallbacks clear of the side ramp.

### 3.3 S3 — Beat 10, Interchange deck

- **Arena:** greybox §4.4 and §5; Z 476–498, **22 × 22 m**, local x −11 to 11. Trigger Z 478 (local z 2).
- **Layout:** cover at local (−6, 6), (6, 6), (0, 8); raised pads at (−6, 18) and (6, 18), +1 m, each with a ramp. Keep the center open.
- **Lesson:** **mixed test** of white parries, red dodges and jumps, flanking and cloaking. Target **55 s**.

| Wave **(proposed)** | Trigger | Enemy and spawn, local (x, z) | World (X, Z) | Drops |
|---|---|---|---|---|
| 1 | Arena trigger | Lancer A: (−4, 12) | (−4, 488) | 10 |
| 1 | Same | Striker A: (0, 16) | (0, 492) | 8 |
| 2 | First wave-1 enemy down | Lancer B: (4, 12) | (4, 488) | 10 |

- **Fight XP/scrap from robot drops: 28.** Cumulative: 78.
- **(proposed)** Lancer A never cloaks and opens with Long thrust, followed by Lunging stab. Lancer B starts visible and cloaks after its first 3.0 s, following §2.3.
- **(proposed)** Fallback points: (−8, 12), (8, 12), (0, 14).

### 3.4 XP/scrap and persistence

**Decided:** 1 XP/scrap = 1 XP. `OnScrapIntake` credits every collected unit to XP.

| Fight | Target main path XP/scrap | MVP main path XP/scrap |
|---|---:|---:|
| S1 | 3 × 8 = **24** | **24** |
| S2 | 8 + 8 + 10 = **26** | **26** |
| S3 | 10 + 8 + 10 = **28** | Striker 8 + Gunner 10 + Gunner 10 = **28** |
| **Robot drops before boss** | **78** | **78** |
| Squad-clear bonuses | 3 × 10 = **30** | **30** |
| **Main path before boss, including clears** | **108** | **108** |
| O1 floating cache | 30 | 30 |
| O2 tunnel cache | 35 | 35 |
| **With both caches and clear bonuses** | **173** | **173** |
| Sector 1 boss, additional | 80 | 80 |

- No wave bonuses or loose scrap. Each cleared squad grants **10 XP/scrap**. Two-squad variant: disable S3 enemies and barriers, leaving **50** robot-drop XP/scrap plus **20** clear bonuses, or **135** with both caches; compensate as in GDD §10.5.
- **(proposed)** Credit scrap automatically on each shutdown and show a small scrap VFX, so nothing is lost behind a closed gate.
- Refills remain the GDD's ~25% chance of HP +30 or Focus +30. **(proposed)** Split successful refills 50/50 between HP and Focus.
- Cleared squads stay cleared. Scrap is kept on death. If the player dies mid-fight, the uncleared squad resets and already killed robots do not drop scrap again (greybox).
- **(proposed)** On reset, do not respawn slots already killed in that run. Resume at the earliest wave that still has unkilled enemies; overlapping S3 resumes both waves if wave 2 had started. If that leaves no living enemy in a partially started wave, trigger the next wave normally. Save each kill under a stable slot ID such as `S2_Striker_A`.

## 4. Difficulty ramp

| Fight **(proposed caps and gaps)** | Max attackers | Minimum gap between different robots' attack starts | What changes |
|---|---:|---:|---|
| S1 wave 1 | 1 | — | One slow melee enemy; white two-hit string |
| S1 wave 2 | 1 | — | Two enemies; practice switching targets and deathblows |
| S2 wave 1 | 1 | — | First red attack, alone with the player |
| S2 wave 2 | 2 | 45f (0.75 s) | Ranged fire, cover, reflection |
| S3 | 2 | 30f (0.50 s) | Reach, red lunge and sweep, rear flank, cloak |
| Boss #1 | 1 boss | — | Faster combos and longer strings; the same white/red language |

- S1–S3 damage stays below Boss #1's heaviest attacks: max squad hit **16 HP** versus the Duelist's **25 HP** Dash charge, and max red squad posture **24** versus **35**.
- Between S3 and Boss #1, the tunnel is a combat-free break, followed by the printer. The player has already received the **108** main-path XP/scrap there, plus any cache and home-base XP/scrap, and can review stolen gear and levels at the printer.
- The boss intro disables squad combat. Clear all squad tokens, projectiles and indicators when the last squad ends.
- **Pacing risk (proposed tuning):** the GDD HP values are low. For example, Light 1 + Light 2 + Light 3 deal 34 HP and 28 posture, and a Heavy deals 30 posture. First-time players may clear these fights in well under 45–55 s. Keep GDD stats for the first playtest. If median fight times are under 30 s, test **1.5× HP and 1.25× posture** for Sector 1 robots (**proposed**: Striker 60 HP / 50 posture, Gunner 45 HP / 37.5 posture, Lancer 75 HP / 62.5 posture). Do not enable those multipliers by default.

### 4.1 MVP variant

MVP has only Strikers and Gunners (GDD §12). Keep S1 and S2 as above, including the proposed Striker Low sweep so MVP still teaches red attacks. Aerial parry is disabled in MVP; all red attacks remain avoidable by dashing.

| Fight | Composition by wave **(proposed waves)** | Spawns, local (x, z) → world (X, Z) | Target | XP/scrap |
|---|---|---|---:|---:|
| S1 | Same as target | Same as target | 45 s | 24 |
| S2 | Same as target | Same as target | 50 s | 26 |
| S3 | Wave 1: Striker A + Gunner A, on arena trigger. Wave 2: Gunner B, when the first wave-1 enemy is down | Striker A (0, 16) → (0, 492); Gunner A (−4, 12) → (−4, 488); Gunner B (4, 12) → (4, 488) | 55 s | 8 + 10 + 10 = **28** |

- **Decided by REX MODE, Jan 1 (v0.6.4):** the former extra MVP squad **S4** is removed now that Sector 2 ships. Both builds keep the original printer and boss-gate coordinates.
- **(proposed)** In MVP S3, Gunners may move up to the raised pads at local (−6, 18) and (6, 18) after spawning.
- MVP combat target: 45 + 50 + 55 = **150 s**, the same as the Target build.

## 5. Unity notes **(proposed)**

### 5.1 Data

`EnemyData` ScriptableObject, one asset per type: `EnemyData_R1_Striker`, `EnemyData_R2_Lancer`, `EnemyData_R3_Gunner`.

| Group | Fields |
|---|---|
| Identity | `id`, `displayName`, `buildTier`, `prefab`, `animatorController`, `weaponPrefab`, `weaponSocket` |
| Stats | `maxHP`, `maxPosture`, `postureRegenPerSecond = 8`, `postureRegenDelay = 2`, `brokenDuration = 3` |
| Movement | `approachSpeed`, `circleSpeed`, `turnSpeed = 420`, `aggroRange = 25`, `preferredMinDistance`, `preferredMaxDistance`, `circleMinDistance`, `circleMaxDistance`, `separation = 2` |
| Combat | `moves: EnemyMoveData[]`, `hasArmor = false`, `flinchFrames = 12`, `flinchImmunityFrames = 60`, `canCloak`, cloak duration, reveal frames and cloak cooldown |
| Rewards | `scrap`, `refillChance = 0.25`, `hpRefill = 30`, `focusRefill = 30` |

- `EnemyMoveData`: `id`, `animatorState`, `minRange`, `maxRange`, `weight`, `cooldownFrames`, `enabledFromFight`, `lockBeforeActiveFrames`, `hits: EnemyHitData[]`.
- `EnemyHitData`: `startupFrames`, `activeFrames`, `recoveryFrames`, `parryable`, `damage`, `postureDamage`, hitbox shape and dimensions, `forwardDistance`, projectile prefab/speed/lifetime, telegraph audio and VFX IDs.
- Derive telegraph color from `parryable`. Read parry windows, posture multipliers and deathblow rules from `CombatTuning`. Runtime HP, posture, cooldowns and tokens stay on instances.
- Use a fixed 60 Hz combat clock for hitboxes, as in the Boss #1 spec. Animation Events trigger cosmetic effects only, except the hero's `OnDeathblowImpact` at 0.40 s (§1.8). Use the central `TimeController`.
- Apply cosmetic colors with MaterialPropertyBlock and keep telegraphs on a separate URP shader channel.

### 5.2 State machine

| State | Enter / exit |
|---|---|
| Dormant | Waiting for its wave → Spawning |
| Spawning | 0.8 s warning; noninteractive → Chase |
| Chase | Move to preferred distance → WaitingForToken, or Telegraph after receiving a token |
| WaitingForToken | Circle in assigned slot → Chase if out of range; Telegraph; Cloaked |
| Cloaked | Flank while shimmering → Reveal on timeout or attack intent; hit → Flinch and reveal |
| Reveal | 24f, fully visible at end → WaitingForToken |
| Telegraph | Token held; startup → Attack. Break overrides |
| Attack | Active hitbox or projectile fire → next Telegraph, or Recovery |
| Recovery | Punish window → release token → WaitingForToken |
| Recoil | 0.4 s perfect-parry reaction, handled as part of recovery or as upper-body layer |
| Flinch | Interrupted attack; token released → WaitingForToken |
| Broken | 3.0 s; deathblow → Deathblow; HP 0 → Shutdown; timeout → WaitingForToken |
| Deathblow | Player finisher in progress; robot shuts down on `OnDeathblowImpact` at 0.40 s; player remains locked until 0.90 s → Shutdown |
| Shutdown | Disable hitboxes, collider and agent; award drops once; terminal |

HP 0 and posture break override every active state. Regular robots do not use the boss's ForcedBroken state.

### 5.3 SquadDirector and tokens

- One `SquadDirector` per arena owns waves, circling slots, tokens, barriers and persistence.
- `TryAcquireToken(enemy)` grants a token only if active tokens < `min(fightCap, 2)` and spacing, red-attack and off-screen constraints pass. `ReleaseToken(enemy)` is idempotent.
- `EncounterData` ScriptableObject: `squadId`, target and MVP waves, token cap per wave, minimum attack gap, flanking profile, target duration and hints. Each wave stores slots `{slotId, EnemyData, spawnPointId}` and a trigger: `OnArenaTrigger`, `OnWaveCleared`, or `OnFirstDeathInWave`.
- Add a debug overlay showing active tokens and slot IDs.

### 5.4 Spawn trigger prefabs

- Extend the existing greybox **`SquadTrigger`** prefab (`SquadTrigger_S1..S3`). Keep `squadId`, `composition`, `mvpComposition`, `spawnPoints`, `entryBarrier`, `exitBarrier`, `spawnDelay = 0.8`, `maxAttackers = 2`, `persistCleared = true`. Add `encounterData`, `squadDirector`, `fallbackSpawnPoints`, `arenaBounds`, `buildTier`.
- BoxCollider trigger: full arena width, **2 m deep**, centered 2 m inside the entrance. Respond only to the player. Latch on first activation.
- Child **`EnemySpawnPoint`** prefab: `spawnPointId`, `snapModule = 2`, `isRaisedPad`, `warningVfx`, fallback list. Editor validation snaps X/Z to 2 m and checks NavMesh, arena bounds and overlaps with cover.
- Reactivate nothing after a cleared encounter. On player death, destroy active enemies and projectiles, clear tokens, reopen barriers and rebuild from saved slot state when the player returns. Save killed slot IDs and cleared encounter IDs in run state.

### 5.5 Audio and VFX events

| Event | Payload | Hook up |
|---|---|---|
| `OnSquadStarted` | squad ID | Combat music layer, barriers close, enable lock-on |
| `OnWaveWarning` | squad ID, wave, spawn points | Cyan spawn pillars, power-up sound |
| `OnEnemySpawned` | enemy ID, slot ID, type | Registration, lock-on target |
| `OnEnemyTelegraphStarted` | enemy ID, move ID, hit index, white/red, duration | Colored weapon/overlay, floor decal, chime or alarm, off-screen indicator |
| `OnEnemyTelegraphFlash` | enemy ID, hit index | White pre-impact flash |
| `OnParryResolved` | `result: Perfect, Normal, Guard or Hit`, attacker, defender, attackId | Emitted only by the player-side `ParryResolver`. Sole contact audio and VFX source: parry sound and ring, guard spark, player hit feedback, hit-stop |
| `OnEnemyAttackStarted` | enemy ID, attackId, telegraphColor | Fires on startup frame 0, the same frame the robot enters its Attack state. Tell sound plus the white or red telegraph VFX (v0.5.3) |
| `OnEnemyAttackActive` | enemy ID, attackId | Fires on the first active frame. Swing whoosh (v0.5.3) |
| `OnPlayerAttackResolved` | `result: Hit, Blocked or Armored`, target, attackId | Player hits that connect with a robot. No Sector 1 robot blocks, so `Blocked` / `enemy_block` is unused here (v0.5.3) |
| `OnEnemyParried` | enemy ID, attackId | Optional internal, non-audio reaction hook derived only from a Perfect or Normal result. No audio or VFX; enemies listen directly to `OnParryResolved` by default |
| `OnProjectileFired` / `OnProjectileEnded` | projectile ID, shooter ID, result | Shot sound and trail; stop the trail when the projectile ends. Contact sounds, parry and reflection VFX come only from `OnParryResolved` |
| `OnEnemyDamaged` | enemy ID, HP, posture | `robot_enemy_hit_01..03`, sparks, HUD |
| `OnEnemyCloakChanged` | enemy ID, cloaking/revealing/visible (Revealing fires on Reveal frame 0, ≥0.40 s before `OnEnemyAttackStarted`; this is the cloak-out hook) | Distortion material, dotted outline, faint gold `#E8C35A` visor glint, warble loop, reveal chime |
| `OnEnemyBroken` | enemy ID | `posture_break_01..02`, deathblow prompt |
| `OnDeathblowImpact` | segment, isFinal; target enemy | Hero animation event at **0.40 s (frame 24)**: kill once, hit-stop, camera shake, `deathblow_finisher_01..02`, flash and sparks |
| `OnEnemyShutdown` | enemy ID, slot ID | `robot_enemy_destroy_01..02`, parts and dimming lights |
| `OnEnemyReward` | slot ID, scrap, refill type | `scrap_pickup_01..03`, refill VFX, HUD |
| `OnSquadCleared` | squad ID, scrap total | Barriers open, end music layer, release lock-on |
| `OnSquadReset` | squad ID | Stop all squad audio, VFX, projectiles and indicators |

**Single contact authority:** a player-side `ParryResolver` decides the result of every parry, guard or hit contact between an enemy attack and the player, and fires a single `OnParryResolved(result: Perfect|Normal|Guard|Hit, attacker, defender, attackId)` event per contact. `attacker` is the boss or enemy (the shooter for a projectile), `defender` is the player, and `attackId` identifies the individual hit. The resolver first applies the player's damage, posture and Focus changes, then fires the event. Bosses and enemies listen to it and apply their own recoil and posture changes exactly once. Audio and VFX for these contacts hook only `OnParryResolved`; bosses and enemies do not fire their own parry audio event. A red attack that connects resolves as `Hit`. A dodge, jump or miss with no contact fires no contact event and plays no impact sound. The separate hits the player lands on enemies keep their own damage events, and deathblows use `OnDeathblowImpact`. This replaces the former `OnBossAttackResolved` and `OnEnemyHitResolved` events; the prototype's `PlayerVitals.AttackResolved` must be migrated to the resolver too.

Subscribe and unsubscribe with the encounter lifetime. Emit each event once. Existing audio files are in `audio/sfx/2027-01-01-set2/`; telegraph, cloak and spawn sounds need new clips.

## 6. Playtest checklist

- [ ] From 10 m, testers distinguish Striker, Gunner and Lancer by silhouette, and never read the Gunner's crimson armor as a red telegraph.
- [ ] Each defensive contact fires one `OnParryResolved` and one sound. A robot deathblow kills at 0.40 s and unlocks the player at 0.90 s.
- [ ] S1 testers can parry both hits of a Slash string and perform a deathblow on a broken Striker.
- [ ] S2 testers identify the red sweep and avoid it by dashing or jumping; parrying it fails.
- [ ] Gunner shots are blocked by cover; perfect parries reflect them; normal parries and guards destroy them.
- [ ] Testers hear and see the Lancer shimmer and the faint gold visor glint, and every cloak ends with a full reveal before the attack telegraph.
- [ ] Testers distinguish Striker, Lancer and Gunner by visor color and shape, and each visor turns white or red during its telegraphs before returning to its base color.
- [ ] Every off-screen attack shows an indicator and audio cue before impact; repeat with audio muted.
- [ ] Active attackers never exceed the per-wave cap or the hard limit of 2, including projectile flight and wave overlap.
- [ ] All enemies spawn on valid NavMesh, clear of cover and the player; fallback points work when the player camps a spawn point.
- [ ] Gates stay closed between waves and open after the final enemy dies.
- [ ] In both Target and MVP, robot drops are exactly **24 / 26 / 28 = 78 XP/scrap**; squad clears add **30** and caches add **30 + 35**. Confirm that `OnScrapIntake` increases XP by these amounts.
- [ ] Dying mid-fight preserves scrap and does not duplicate drops or reopen a cleared squad.
- [ ] Robot HP 0 shuts it down immediately; robots recover after an unused 3.0 s posture break.
- [ ] Record median fight times against **45 / 50 / 55 s** and total Sector 1 time against **5 min**. Apply the §4 tuning only if needed.
- [ ] Testers carry the same white/red reading into Boss #1.
- [ ] Run both MVP and Target through S1–S3 and confirm the same printer and boss-gate coordinates, then reach Sector 2 from the post-boss K1.
- [ ] All characters and finishers remain clearly adult and livestream-safe.

## 7. Proposed changes to other documents

- **Done in GDD v0.5 §9.1:** added the art mapping, the proposed Striker Delayed cut and red Low sweep from S2 onward, and Lancer cloaking. Values remain marked proposed. Existing stats, compositions and scrap stay unchanged.
- **Greybox §5 and §12:** extend `SquadTrigger` to support waves while retaining its existing spawn positions and fields.
- **Art:** add a short blade to the combat android, a carbine to the assault robot and a spear to the infiltrator.

AI note: written with Grok Bot, Jan 1, 2027.
