# Fodder robot roster — Dog, Bear, Spider and Knight — PROPOSED tuning

> **Status:** Peter requested four new non-human fodder robots for the hallways. **All new tuning, behaviour, squad placements, colours and animation priorities are PROPOSED** unless marked decided. **DECIDED (Peter, 4:48 PM ET, and the coordinator):** every fodder robot dies at 0 HP; its deathblow is an optional bonus. Only bosses are deathblow-only.
> **Baseline:** `zurgace/aigamejamarpg`, `claude-mode` at **`f716ecc`**, read only. Death-handling code was rechecked at **`86fc257`**. Code paths are relative to `Assets/_Game/Scripts/`.
> **Assets:** all four placeholders are already present in `Assets/_Game/Art/Characters/Placeholders/Fodder/`. Each folder's README ends with "Not wired into any scene." The GLB copies contain no animation clips.
> **Content:** original archetypes, livestream-safe, no gore. The Knight is a fully armoured adult male robot with a closed helmet. Nothing comes from `zurgace/placeholder-mmo`. Elf owns final art.
> **Companions:** [unity-brief-fodder-roster.md](unity-brief-fodder-roster.md), [robot-arsenal-spec.md](robot-arsenal-spec.md).

## 1. Roster

| Robot / data ID | Role | HP | Posture | Scrap (XP) | Movement | Rig and size |
|---|---|---:|---:|---:|---|---|
| **R-7 Dog** `r7_dog`, **D** | Fast flanker. Moves to the player's side and pressures with short white chains | 30 | 30 | 8 | Approach 6.0 m/s, circle 4.0 m/s, turn 540°/s; prefers 1.4–2.0 m | 24-bone quadruped, Generic; 0.8 m tall |
| **R-8 Bear** `r8_bear`, **BR** | Armoured tank. Holds the centre and rewards moving behind it | 60 | 60 | 8 | Approach 2.0 m/s, circle 1.2 m/s, turn 120°/s; prefers 2.0–2.8 m | 28-bone quadruped, Generic; 1.6 m tall |
| **R-9 Spider** `r9_spider`, **WS** | Ranged harasser on hallway walls and ceilings; drops to the floor between volleys | 35 | 35 | 10 | Floor 4.0 m/s, climb 3.0 m/s, turn 360°/s; floor prefers 1.4–2.0 m | 30-bone octopod, Generic; GLB about 0.65 m tall × 1.19 m × 1.50 m |
| **R-10 Knight** `r10_knight`, **K** | Shielded duelist. Blocks frontal light attacks, then opens during its own attacks | 50 | 50 | 8 | Approach 3.0 m/s, circle 1.8 m/s, turn 240°/s; prefers 1.8–2.4 m | 67-bone adult male biped, Humanoid; 2.0 m tall |

New type numbers start at R-7 because GDD §9.1 already uses R-1 to R-6. **B** is already the Bulwark in the arsenal tables, so the Bear is **BR**; **S** is the Striker, so the Spider is **WS**. Each robot drops the same scrap as the unit it replaces, except in Target S2-S1; see §6.4.

**Original design (PROPOSED, for Elf):** keep the existing faceted industrial silhouettes. The Dog has a segmented tail and blunt metal jaws; the Bear has stacked back plates that hinge open when it breaks; the Spider has eight blunt mechanical gripping legs; the Knight carries a straight sword in his right hand and an angular shield on his left arm. No crests, seals, branded shapes or lines from existing franchises.

For comparison, the existing robots are Striker 40 HP / 40 posture / 8 scrap, Gunner 30 / 30 / 10, Lancer 50 / 50 / 10, Bulwark 80 / 80 / 15 and Captain 120 / 90 / 30 (GDD §9.1; `Enemies/EnemyContentFactory.cs:57-131`). The four new robots keep the existing ~25% refill chance (GDD §9.1).

## 2. Shared combat rules (PROPOSED)

- **White `#FFFFFF`** = parryable, diamond icon, bright chime. **Red `#E0402F`** = unparryable, triangle icon, low alarm. Minimum warning: **white 20f (0.33 s), red 48f (0.80 s)**. Show the colour, icon and sound on the first startup frame, and measure to the earliest possible contact. Each hit of a chain gets its own full telegraph.
- All timings use the 60 Hz combat clock. Frames below are **startup / active / recovery**. A hit with 0 recovery continues directly into the next hit's startup. Each hit damages the player once.
- **P** is the attack's base posture. White: player gains perfect 0, normal 0.25P, guard 0.60P, hit P; robot gains perfect 1.5P, normal P, guard or hit 0. Red: the player gains P on a hit; guarding or attempting to parry does not reduce it; the robot gains 0. Avoided attacks add no posture (`player-controller-tuning.md` §7.2).
- Parry covers a 140° frontal arc with up to 45° facing assist. Perfect parry is 0–0.10 s, normal to 0.20 s. Ground dodge is 5.0 m in 0.18 s, with 0.20 s i-frames and 0.45 s cooldown, and costs **no stamina** (`resources-spec.md` §2.3). Parry and guard are free.
- Direction locks for the final **12f** of white attacks and **18f** of red attacks unless stated otherwise. Walls, cover and deck edges stop every moving attack. Keep at least 1.0 m between an attacking robot's end position and any open edge.
- **No new attack knocks back, pulls, trips, slows or restrains the player.** Bodies separate softly and never shove the player. This removes any risk of an enemy pushing the player off a hallway edge.
- Contact is sparks and armour chips only. Use `Combat/ParryResolver.cs` for every contact.
- Use per-move cooldowns, starting when the move ends or is interrupted, plus a **30f** global pause after each move. The current `_cooldown` is global (`Enemies/SquadRobot.cs:460-463`).
- Flinch: Dog, Spider and Knight follow existing flinch rules (`Enemies/SquadRobot.cs:752-768`): 12f flinch, 60f immunity, no flinch during active frames or the last 12f of startup. Bear armour is described below.
- Posture recovers at 8/s after 2 s. No robot cloaks.

### 2.1 Attack tokens

Keep every rule in [robot-arsenal-spec.md](robot-arsenal-spec.md) §5.

1. At most **2** attackers across the whole squad and all waves, or 1 where the fight uses 1. Keep each wave's existing gap: 45f, 36f or 30f as listed in `Enemies/SquadTrigger.cs`.
2. Classify by move. Every melee attack here uses one normal token. The Spider's **Filament bolt** atomically takes a normal token **and the single scene-wide ranged token**.
3. Every red attack atomically takes a normal token and the **single red slot**, which is already scene-wide (`Enemies/SquadDirector.cs:21-31`). If either is unavailable, choose another valid move or wait. Never fire a red move on a plain token.
4. Choose a valid move by distance, cooldown, line of sight and token availability **before** acquiring tokens. Prefer the eligible robot that waited longest. At most one token holder may be outside the camera view; use `camera-spec.md` §2.4 to show or delay the attack.
5. Hold tokens through startup, active frames, chained hits and recovery, and for the Filament bolt until its hostile projectile ends. Release immediately on interruption, break, death at 0 HP, deathblow or reset. Release is idempotent.
6. **First appearance:** the new robot gets the next token and makes its opening white attack alone. Other robots may finish attacks already in progress; then hold further tokens until the new robot's opening attack and its effects end. Show a non-blocking hint. Only one previously unseen threat enters per wave.
7. No robot uses two red moves in a row. A move that is not valid does not acquire a token. Dog flanking and Spider climbing or harmless descent are token-free because they cannot damage the player.
8. Player death, squad reset, squad clear and boss intro clear all tokens and hostile effects.

The current director counts total attackers per squad (`Enemies/SquadDirector.cs:116-141`), while ranged and red ownership are checked across directors (`:21-62`). The new robots join the same director; do not create a separate attack pool for them.

## 3. Movesets (PROPOSED)

### 3.1 Dog — fast flanker

- Flank to a point **60–75°** to either side of the camera-to-hero direction, keeping the Dog on screen. It never starts an attack directly behind the camera. Its telegraph follows the camera visibility rules; the player can turn to face it or dodge.
- Place **at most one Dog in each squad**.
- Open with **Snap bite** if within 1.8 m; otherwise use **Pounce**. The first-ever Dog attack is **Snap bite 1 → Snap bite 2**; the Dog approaches to 1.8 m first.
- After that: at 0–1.8 m prefer Snap bite; at 2.5–5 m use Pounce; from Sector 3 onward, alternate in **Low rush** at 2–6 m when available. Never use Pounce three times in a row.

| Attack | Token | Telegraph and tell | Startup / Active / Recovery | Response | HP | P | Range and shape | Cooldown |
|---|---|---|---|---|---:|---:|---|---|
| **Snap bite 1** `dog_snap_1` | Normal | **White `#FFFFFF`.** Crouches; jaws and eyes turn white; white diamond | 36 / 6 / 0f (0.60 s startup) | Parry or dash sideways | 7 | 10 | Start 0–1.8 m; 90° arc, radius 2.1 m; 0.5 m forward step | 150f |
| **Snap bite 2** `dog_snap_2` | Same token | **White `#FFFFFF`.** Fresh white glint and second chime | 30 / 6 / 48f (0.50 s startup) | Parry again or dash sideways | 8 | 12 | 90° arc, radius 2.1 m; 0.4 m forward step | Shared |
| **Pounce** `dog_pounce` | Normal | **White `#FFFFFF`.** Hips sink, shoulders rise; white dashed floor lane becomes solid on lock | 42 / 12 / 54f (0.70 s startup) | Parry or dash sideways | 10 | 16 | Start 2.5–5 m; lane up to 5 × 1.0 m; height 0–1.6 m | 180f |
| **Low rush** `dog_low_rush` | Normal + red | **Red `#E0402F`.** Flattens against the floor; red triangle and red lane | 60 / 18 / 60f (1.00 s startup) | Dash sideways or jump | 11 | 16 | Start 2–6 m; lane 6 × 1.0 m; height 0–0.6 m | 300f |

- Snap hits connect **36f** apart (6 active + 30 startup), enough for separate parries.
- Pounce travel is locked at the end of tracking: move to 0.8 m before the player's locked position, never beyond 5 m. Low rush runs the full lane unless stopped by cover or an edge.
- Low rush is disabled in Sector 2 so the introduction stays readable.

**Counter:** face the Dog and parry. Two perfect Pounce parries deal 48 posture, and one perfect Pounce plus any light attack breaks 30. A perfect Snap bite 2 gives 18. Dodging avoids damage but adds no posture. Use light attacks to interrupt its early windup.

### 3.2 Bear — armoured tank

- **Frontal armour:** within its front **100°**, light attacks, dash strikes, aerial lights and reflected shots deal **50% HP and 50% posture**. Side and rear hits deal full damage. The starter Heavy, charged Heavy, aerial plunge and signature moves deal full damage from every direction.
- During startup and active frames the Bear does not flinch, but still takes the damage above. A posture break always interrupts it. During recovery, stagger and break, **all** hits deal full damage.
- Turn speed is only 120°/s, so the player can circle behind it. It occupies the middle of the deck and does not body-block a doorway.
- Open with **Paw swipe**. Then use **Shoulder charge** at 3.5–8 m when available; at close range alternate Paw swipe and **Rearing slam**. Never use two charges in a row.
- At most one Bear per squad.

| Attack | Token | Telegraph and tell | Startup / Active / Recovery | Response | HP | P | Range and shape | Cooldown |
|---|---|---|---|---|---:|---:|---|---|
| **Paw swipe** `bear_paw` | Normal | **White `#FFFFFF`.** Raises right forepaw; white diamond | 54 / 8 / 60f (0.90 s startup) | Parry or dash sideways | 14 | 18 | Start 0–3 m; 120° arc, radius 3.2 m | 150f |
| **Rearing slam** `bear_slam` | Normal | **White `#FFFFFF`.** Rears onto hind legs; white diamond; white lane | 66 / 8 / 78f (1.10 s startup) | Parry to stagger it, or dash sideways | 16 | 24 | Start 0–3.2 m; lane 3.6 × 2.0 m; height 0–2 m | 240f |
| **Shoulder charge** `bear_charge` | Normal + red | **Red `#E0402F`.** Lowers head and scrapes a forefoot; red triangle and red lane. Direction locks for the final **24f** | 72 / 30 / 84f (1.20 s startup) | Dash sideways | 16 | 24 | Start 3.5–8 m; lane up to 8 × 1.8 m; height 0–1.8 m | 300f |

- Parrying Rearing slam staggers the Bear for **60f** (perfect) or **36f** (normal), replacing the remaining recovery. If the parry fills posture, the normal 3.0 s break takes priority.
- If a Shoulder charge reaches cover before travelling 8 m, the Bear stops and adds **30f** to its recovery. It never damages other robots.
- Shoulder charge lasts 30f, longer than dodge i-frames, so the player must leave the lane. Walking sideways also works after the lock.

**Counter:** dash behind it and use light attacks, hit the front with Heavy, or parry. A perfect parry of Rearing slam adds 36 posture; two perfect parries of Paw swipe add 54. A Reversed Tide (22 posture) from the side or rear also works.

### 3.3 Spider — wall and ceiling harasser

Placement is **hallway walls and ceilings**, because Peter decided that robots fight only in the hallways ([sector-structure-spec.md](sector-structure-spec.md) §1, rule 2). See §4 for the disabled jump-quest option.

- Spawn at an authored hallway anchor: a wall point **2.4–3.2 m** above the floor, or a ceiling point no higher than **3.6 m**. World adds two anchors per Spider deck, both visible from the entrance. If there is no valid anchor, the Spider fights entirely on the floor.
- **Cycle:** one Filament bolt from the perch → either **Drop** or a harmless descent → stay on the floor for at least **120f (2.0 s)** and until it has completed one **Foreleg stab**, or until **240f (4.0 s)** have passed → climb back over **45f**, harmless throughout. Repeat.
- The first-ever Spider attack is a Filament bolt. After that first bolt, use a harmless descent so a new player can reach it. Later cycles use Drop if the red slot is free when the bolt ends; otherwise descend harmlessly.
- A harmless descent takes **36f** and lands on a safe floor point **2.5–4 m** from the player. Climbing and harmless descent have no hitbox. The Spider remains vulnerable to reflected shots and area abilities while perched.
- If perched for **300f (5.0 s)** without starting an attack, descend harmlessly. **When it is the last living robot in its squad**, it descends harmlessly and stays on the floor for the rest of the fight, so the player can always finish it with basic attacks.
- At most one Spider per squad.

| Attack | Token | Telegraph and tell | Startup / Active / Recovery | Response | HP | P | Range and shape | Cooldown |
|---|---|---|---|---|---:|---:|---|---|
| **Filament bolt** `spider_bolt` | Normal + ranged | **White `#FFFFFF`.** Raises front legs; eyes and a small filament knot turn white; white diamond. Fresh flash **12f before arrival** | 54 / 1 / 48f (0.90 s startup; flight adds more) | Parry; perfect parry reflects for **16 HP**. Or dash sideways | 8 | 12 | Start 3–12 m with line of sight; straight projectile, 0.30 m diameter, **10 m/s**, lifetime 1.6 s | 150f |
| **Drop** `spider_drop` | Normal + red | **Red `#E0402F`.** Curls its legs; red triangle. Place one fixed red circle on the floor at the player's position when the telegraph starts | 72 / 8 / 72f (1.20 s startup) | Walk or dash out of the circle | 12 | 18 | Start 0–10 m, perched only; fixed circle radius **1.6 m**, height 0–2.5 m | 300f |
| **Foreleg stab** `spider_stab` | Normal | **White `#FFFFFF`.** Raises right foreleg; white diamond | 42 / 6 / 42f (0.70 s startup) | Parry or dash sideways | 8 | 12 | Floor only; start 0–2.2 m; lane 2.6 × 0.9 m | 120f |

- The Filament bolt locks aim 12f before firing. A normal parry or guard destroys it and applies the normal parry posture where appropriate. Reflection follows robot-arsenal-spec.md §4.2 and must travel in 3D back to a perched Spider.
- Drop descends during the final **18f** of its startup, which are already part of the 72f warning; the circle must not become active earlier. Its active frames begin only when it reaches the floor. The danger circle is 2.5 m high, so jumping is not the intended answer.
- Before starting Drop, require at least two walkable exits 1 m outside the circle. Otherwise descend harmlessly. Drop never overlaps a Lancer glyph; if a glyph is active, descend harmlessly.
- The Spider leaves **no webs**, sticky floors or lingering zones. Its attacks do not drain mana or stamina.

**Counter:** reflect or parry the Filament bolt from below. Two perfect bolt parries add 36 posture, breaking 35. On the floor, parry Foreleg stab or use light attacks. Leave the red Drop circle and punish the 72f recovery.

### 3.4 Knight — shielded adult male duelist

- **Shield:** raised while idle, circling and during startup. It blocks frontal light attacks, dash strikes and aerial lights within **100°**: 0 HP, and the Knight gains **25%** of that attack's posture damage. Use a dull metal clink and a few grey-white sparks.
- **Lowered shield:** during the Knight's active frames and recovery, and whenever its guard is open. Side and rear attacks always deal full damage.
- **Open guard:** a perfect or normal parry of any **final or single** white Knight attack opens its guard for **72f (1.20 s)**. A Heavy, charged Heavy or aerial plunge deals full damage through the shield and opens the guard for **90f (1.50 s)**. Reversed Tide is blocked by the raised shield, consistent with the Bulwark; other signature moves deal full damage but do not open the guard.
- The Knight does not counter or parry the player's attacks. Unlike the passive Bulwark, it offers openings during every recovery.
- Open with **Two cuts**. Then use **Line thrust** at 3–5 m when available; at close range alternate Two cuts and **Shield bash**. Never use Line thrust twice in a row.
- At most one Knight per squad.

| Attack | Token | Telegraph and tell | Startup / Active / Recovery | Response | HP | P | Range and shape | Cooldown |
|---|---|---|---|---|---:|---:|---|---|
| **Two cuts 1** `knight_cut_1` | Normal | **White `#FFFFFF`.** Sword at right shoulder; sword and visor white; white diamond | 42 / 6 / 0f (0.70 s startup) | Parry or dash sideways | 9 | 12 | Start 0–2.4 m; 100° arc, radius 2.6 m; 0.4 m step | 150f |
| **Two cuts 2** `knight_cut_2` | Same token | **White `#FFFFFF`.** Fresh white glint; holds sword overhead, then cuts down | 54 / 8 / 54f (0.90 s startup) | Wait for the delayed cut, then parry or dash away | 12 | 18 | 90° arc, radius 2.8 m; 0.5 m step | Shared |
| **Shield bash** `knight_bash` | Normal | **White `#FFFFFF`.** Pulls left shoulder back; shield edge turns white; white diamond | 48 / 6 / 48f (0.80 s startup) | Parry or dash sideways | 8 | 16 | Start 0–2 m; 80° arc, radius 2.2 m; 0.5 m step | 180f |
| **Line thrust** `knight_thrust` | Normal + red | **Red `#E0402F`.** Sword held low behind the shield; red triangle and red lane | 60 / 12 / 66f (1.00 s startup) | Dash sideways | 14 | 20 | Start 3–5 m; lane up to 5.5 × 1.1 m; height 0–2 m | 300f |

- Parrying the first cut does not cancel the second, matching the existing combo rule (`Enemies/SquadRobot.cs:277-299`). The second cut still needs its own defence. Parrying a final or single white attack ends the move with the normal 24f recoil; the shield stays open for the full 72f, including the following neutral time.
- The second cut connects 60f after the first cut begins its active frames (6 + 54), so the player has time to reset the parry input.

**Counter:** parry the cuts or Shield bash to open the guard, use Heavy to break the guard, or dash to its side. A perfect parry of the second cut adds 27 posture. Mashing light attacks into the raised shield is slow but still adds a little posture.

## 4. Spider and jump-quest safety

**DECIDED (coordinator), open to change if Peter objects:** the Spider stays **hallway-only**. No Spider, or any other new robot, spawns in jump quests, rest rooms, printer rooms or post-boss routes. This preserves Peter's hallway-only combat rule.

The following **disabled** option is kept as documentation only. **Do not build or enable it** unless Peter changes this decision.

- Place at most **one** Spider in the whole run on an optional side branch: the **S3-D** optional cache branch in the Sector 3 spiral descent, or **S4-O1** beside L1 in Sector 4. Use only one of these two sites. It replaces no required enemy and drops **0 scrap**, so neither total changes.
- It fights only while the player is standing inside the clearly bounded optional zone. The zone must be at least **6 m** from every required takeoff, landing pad and wall-run lane.
- It may use only **Filament bolt** and **Foreleg stab** (parry or dodge) and, on a wide optional platform, **Drop** (dodge). Do not start any attack while the player is airborne, wall-running, grabbing a ledge, riding a lift or outside the optional zone.
- If the player leaves the optional zone or becomes airborne before contact, cancel the telegraph and destroy the hostile projectile on that frame. Projectiles expire at the zone boundary.
- The Spider never blocks the entrance or exit of the optional zone, never becomes a required kill, and never locks a barrier. The player can leave at any time.
- Use fall recovery for any fall: return to the last safe platform, applying the existing Sector 3/4 fall rule (Sector 4: −10% max HP, `sector4-miyako-stretch-spec.md` §3.3), and clear all Spider attacks. Grant **1.5 s** of protection from the Spider after recovery. Because none of its attacks displaces the player, a hit on a platform leaves the player on that platform.

**Required-route guarantee, if the optional design is ever extended:** attacks remain dodge/parry-only or dodge-only as above, with the same fall recovery. A Spider must never start an attack during a required gap. If a Spider-related fall nevertheless occurs, return the player to the last safe platform with **no fall damage** and refill stamina.

**Stamina soft-lock guard** ([resources-spec.md](resources-spec.md) §3): entering a jump quest, standing on a landing pad for 0.25 s, fall recovery, death and Retry all refill stamina as already specified. A required traversal move is never refused for low stamina. No Spider attack drains or blocks any of these. Avoiding a Spider never requires an air dash, double jump or wall run; the free ground dodge is sufficient. Each required chain still costs at most 60 stamina.

## 5. Breaks and deaths

**DECIDED (Peter, 4:48 PM ET, and the coordinator):** every fodder robot dies at **0 HP**. This covers R-1–R-6, including Striker, Gunner, Lancer and all their arsenal variants, and R-7–R-10 Dog, Bear, Spider and Knight. A deathblow on a broken fodder robot is an **optional bonus** that kills it faster and looks flashier. Only **bosses** are deathblow-only: a boss at 0 HP still enters a forced break that never times out. Presentation details and the Bear's range below are **PROPOSED**.

| State | Behaviour |
|---|---|
| Posture break | Fill posture while HP remains above 0 → cancel attack and telegraph, release all tokens, destroy its hostile projectiles. Broken for **3.0 s**. Optional prompt: **"E / RB: optional deathblow (+15 mana)"**. The player may keep attacking normally. If the robot survives the window, it recovers, resets posture to 0 and returns to waiting |
| HP reaches 0 | Die immediately on the same frame, including during a posture break. Any source of HP damage counts: basic attacks, signature moves, reflected projectiles or hazards. No forced break and no deathblow prompt. Cancel attacks and telegraphs, release tokens, destroy its hostile projectiles, disable combat colliders and count it as defeated at once |
| Bonus deathblow | Fresh **E / RB** press while the robot is broken. Player and target are invulnerable and locked for **0.90 s**. The existing cut kills it at **0.40 s (frame 24)**, on `OnDeathblowImpact`. Pause the break timer while the deathblow plays. The rest of the 0.90 s is follow-through and recovery |

### 5.1 0-HP death (PROPOSED presentation)
The robot's lights go dark, its outer armour plates pop apart, and its joints fold as the body collapses. Use a small burst of grey metal chips **#55585C** and brief warm-white sparks **#FFF1D6**, with a short mechanical clatter. The player keeps control; there is no camera cut or extra hit-stop beyond the normal hit. A reflected shot that kills a perched Spider also kills it immediately: its visual parts fall harmlessly and cannot damage anyone.

- **Striker, Gunner, Lancer, Bulwark and Captain:** chest and shoulder plates separate, the weapon powers down, and the robot kneels or folds onto the floor.
- **Drone:** rotor housings separate and it drops to the floor.
- **Dog:** head plate and back plates pop off; leg servos fold.
- **Bear:** back plates separate and the body settles flat.
- **Spider:** dorsal shell splits and its legs fold inward.
- **Knight:** shield and sword drop, chest plate separates, and the armoured body kneels and powers down. He remains a closed mechanical suit.

Debris has no blocking collision and fades out **2.0 s** after death. No blood, fluids, organic parts or dismemberment of flesh. Waves and barriers proceed as soon as the squad is defeated.

### 5.2 Bonus deathblow
| Robot | Deathblow range | Hero stand distance | Broken pose and deathblow |
|---|---|---|---|
| **R-1–R-6** | 2.2 m | Existing | Existing broken pose and standard hero deathblow |
| **Dog** | 2.2 m | 1.1 m | Front legs buckle; it lowers onto its chest. Hero makes a low downward cut through the neck latch. Head plate and back plates pop apart; leg servos fold |
| **Bear** | 2.8 m | 1.6 m | Collapses forward; back plates hinge open to expose a central latch. Hero cuts the back latch. Back plates separate and slide off; the body settles flat |
| **Spider** | 2.2 m | 1.2 m | On a wall or ceiling, fall harmlessly within **20f** to a safe floor point below or the nearest safe floor point. No damage on landing. Start the normal 3.0 s break window when it lands; the prompt appears only then. Legs fold inward; hero cuts the dorsal shell latch. The shell splits and the legs fold completely |
| **Knight** | 2.2 m | 1.2 m | Drops to one knee; shield arm hangs down. Reuse the standard hero deathblow through the chest armour latch. Shield drops flat, chest plate separates, and the Knight shuts down kneeling |

- Measure range horizontally to a floor-level anchor under the body centre, with maximum vertical difference 2.0 m. Use the existing 0.12 s approach. Fodder robots do not get the bosses' 6.0 m forced-break range.
- For the Bear, the hero approaches from the **side or rear** if possible; otherwise use the nearest safe side. The hero stays outside walls and edges.
- At the 0.40 s cut, use the existing **0.12 s hit-stop**, camera shake and deathblow sting, with a **larger** burst of warm-white sparks and metal plates flying farther than in a normal death. No gore.
- Other squad robots may continue their existing attacks; the player is invulnerable during the deathblow. A broken robot that is still alive does not count as defeated.

### 5.3 Rewards
| Kill | XP / scrap | Mana |
|---|---:|---:|
| Fodder robot reaches 0 HP | Its normal drop | **0** directly |
| Bonus deathblow on any fodder robot (R-1–R-10) | Its normal drop; **no extra scrap** | **+15**, as in [resources-spec.md](resources-spec.md) §1.3 |
| Boss segment deathblow | Existing boss rewards | **+15**, unchanged |

**Yes, a fodder deathblow grants +15 mana**, once, at the 0.40 s cut, capped at max mana. Perfect parries still give **+6**. Both fodder kills roll the existing ~25% refill drop once. There is no bonus scrap, so XP/scrap remains **1,129 / 842**. Collect scrap with the existing astral-hand intake; do not use the boss gear-tear. These robots do not drain mana or stamina.

Each robot dies and pays out exactly once through its existing slot ID. If normal damage kills a broken robot before a deathblow starts, remove the prompt. Once a deathblow starts, ignore other damage to that target until the deathblow ends. If a deathblow is interrupted before its cut, it grants no deathblow mana. Resetting or unloading a squad destroys remaining robots without awarding scrap.

## 6. Placement, XP and time (PROPOSED)

Keep T0 and all of Sector 1 unchanged, preserving the white, red and Lancer teaching fights. Introduce every new robot **before the end of Sector 3**, so a player who picks Miyako and skips Sector 4 still meets all four. All four new robots are **in MVP**, and in Target: **DECIDED (coordinator), open to change if Peter objects**. If one is unavailable, each slot falls back to its original robot.

Each substitution keeps the existing squad ID, `slotId`, wave trigger, spawn position and wave sizes in both builds. The squad count and robot count do not change. At most one Bear, one Spider and one Knight appear in any squad.
### 6.1 Squad compositions

Apply these substitutions to the current [robot-arsenal-spec.md](robot-arsenal-spec.md) §6 compositions. `/` separates waves. **Bold** in the resulting composition marks an introduction.

| Squad | MVP: before → after | Target: before → after |
|---|---|---|
| S2-S1 (Sector 2, squad 1) | 2 S + **1 G** / 2 S + 1 G → 2 S + **1 G** / 1 S + **1 D** + 1 G | 1 L0 + **1 G** / 1 L0 → 1 L0 + **1 G** / **1 D** |
| S2-S2 (Sector 2, squad 2) | 2 S + 1 G / **1 SP** + 2 S + 1 G → 1 S + **1 BR** + 1 G / **1 SP** + 2 S + 1 G | 1 B / **1 SP** + 1 S (unchanged) |
| S2-S3 (Sector 2, squad 3) | Removed in MVP (unchanged) | 1 S + **1 GT** / 1 SP + 1 G → 1 S + **1 GT** / **1 BR** + 1 G |
| S3-S1 (Sector 3, squad 1) | **1 SH** + 1 S / 1 SP + 1 G + 1 S → **1 SH** + 1 S / 1 SP + **1 WS** + 1 S | 1 B + **1 L** / **1 LM** (unchanged) |
| S3-S2 (Sector 3, squad 2) | 1 S + 1 G + **1 GT** / 1 SP + 2 S + 1 G → 1 S + 1 G + **1 GT** / 1 SP + 1 S + **1 K** + 1 G | 1 C / **1 SH** + 2 S → 1 C / **1 SH** + 1 S + 1 D |
| S3-S3 (Sector 3, squad 3) | 1 SP + 1 S + 1 G / 1 SH + 1 SP + 1 S → 1 SP + 1 D + 1 G / 1 SH + 1 SP + 1 K | 1 B + 1 G / 1 SP + 1 GT → 1 B + **1 WS** / **1 K** + 1 GT |
| S4-S1 (Sector 4, squad 1) | 1 SP + 1 S + 1 GT / 1 S + 1 SP + 1 G → 1 SP + 1 D + 1 GT / 1 S + 1 SP + 1 WS | 1 L + 1 LM + 1 G + 1 GT → 1 WS + 1 LM + 1 G + 1 GT |
| S4-S2 (Sector 4, squad 2) | 1 SH + 1 G / 1 SP + 1 S + 1 GT → 1 SH + 1 G / 1 SP + 1 K + 1 GT | 1 B + 1 SH + 1 SP + 1 G → 1 B + 1 SH + 1 BR + 1 G |
| S4-S3 (Sector 4, squad 3) | 1 SP + 1 S + 1 G / 1 SH + 1 SP + 1 S + 1 GT → 1 SP + 1 BR + 1 G / 1 SH + 1 SP + 1 S + 1 WS | 1 C + 1 SH + 1 SP + 1 GT → 1 C + 1 SH + 1 K + 1 GT |
| FINAL_S1 (Final approach, squad 1) | 1 SH + 1 SP + 1 S + 1 G + 1 GT / 1 S → 1 SH + 1 SP + 1 BR + 1 G + 1 GT / 1 S | 1 SH + 1 SP + 1 S + 1 L + 1 GT → 1 SH + 1 SP + 1 D + 1 WS + 1 GT |
| FINAL_S2 (Final approach, squad 2) | 1 SP + 1 SH + 1 G + 1 GT + 1 G / 1 S → 1 SP + 1 SH + 1 WS + 1 GT + 1 G / 1 D | 1 SH + 1 SP + 1 B + 1 GT + 1 G → 1 SH + 1 K + 1 B + 1 GT + 1 G |

Unchanged: T0; Sector 1 squads `S1`, `S2` and `S3`. Design IDs use hyphens (`S2-S1`); Unity IDs use underscores (`S2_S1`). Sector 1's squad `S2` is not Sector 2.

Per robot, in both builds unless noted:
- **Dog:** Sector 2 hallway A (`S2-S1`, introduction); Sector 3 (MVP `S3-S3`; Target `S3-S2`); Sector 4 (MVP `S4-S1`); final approach (MVP `FINAL_S2`; Target `FINAL_S1`).
- **Bear:** Sector 2 hallway B (MVP `S2-S2`, introduction; Target `S2-S3`, introduction); Sector 4 (MVP `S4-S3`; Target `S4-S2`); final approach (MVP `FINAL_S1`).
- **Spider:** Sector 3 (MVP `S3-S1` hallway A, introduction; Target `S3-S3` hallway B, introduction); Sector 4 (MVP `S4-S1` and `S4-S3`; Target `S4-S1`); final approach (MVP `FINAL_S2`; Target `FINAL_S1`).
- **Knight:** Sector 3 hallway B (MVP `S3-S2`, introduction; Target `S3-S3`, introduction); Sector 4 (MVP `S4-S2`; Target `S4-S3`); final approach (Target `FINAL_S2`).

### 6.2 MVP slot mapping

Apply these substitutions **after** assigning the existing arsenal loadouts to their slots. Slot names keep their original robot names because they store kills and scrap.

| Squad | Wave | Existing slot ID | Replace | With |
|---|---|---|---|---|
| S2-S1 | 2 | `S2_S1_Striker_C` | S | Dog — introduction |
| S2-S2 | 1 | `S2_S2_Striker_A` | S | Bear — introduction |
| S3-S1 | 2 | `S3_S1_Gunner_A` | G | Spider — introduction |
| S3-S2 | 2 | `S3_S2_Striker_B` | S | Knight — introduction |
| S3-S3 | 1 | `S3_S3_Striker_B` | S | Dog |
| S3-S3 | 2 | `S3_S3_Striker_E` | S | Knight |
| S4-S1 | 1 | `S4_S1_Striker_B` | S | Dog |
| S4-S1 | 2 | `S4_S1_Gunner_B` | G | Spider |
| S4-S2 | 2 | `S4_S2_Striker_C` | S | Knight |
| S4-S3 | 1 | `S4_S3_Striker_B` | S | Bear |
| S4-S3 | 2 | `S4_S3_Gunner_B` | GT | Spider |
| FINAL_S1 | 1 | `FINAL_S1_Striker_C` | S | Bear |
| FINAL_S2 | 1 | `FINAL_S2_Gunner_A` | G | Spider |
| FINAL_S2 | 2 | `FINAL_S2_Striker_C` | S | Dog |

### 6.3 First-time hints

- **Dog:** "Dog: face it and parry its white bites and pounce."
- **Bear:** "Armoured front: circle behind it, use Heavy, or parry."
- **Spider:** "Spider on the wall: parry its white bolt. It drops to the floor afterwards."
- **Knight:** "Shield: parry to open its guard, use Heavy, or strike from the side."

Show each hint only once per run, as a non-blocking message.

### 6.4 XP and scrap

- Every MVP substitution replaces a robot with the same scrap value. Every Sector 4 substitution in both builds does the same, leaving Sector 4's existing clear bonuses untouched, including `S4_S1`'s bonus of 0.
- **Target `S2-S1` only:** the Dog drops **8** instead of the Lancer's **10**. Raise that squad's clear bonus from **10 to 12**. Drops plus clear bonus change from 30 + 10 to 28 + 12, still **40**.
- All other clear bonuses stay unchanged. Every squad therefore gives the same XP/scrap as before.
- **Totals remain 1,129 when Miyako is fought and 842 when she is picked**, in MVP and Target. Level 10 (840) still arrives before the Heptarch.
- If Target `S2-S1` reverts to its original Lancer, restore its clear bonus to 10 at the same time.
- Both death types give the same scrap; a bonus deathblow gives only the existing +15 mana (§5.3).
- Preserve existing Sector 4 fixes separately; this roster does not change Sector 4 spawn heights for existing robots or fix its clear-bonus issue.

### 6.5 Run-time impact

Static estimates, not timed runs. All time values are skilled / first-timer. The v0.7.4 estimates started from [sector-structure-spec.md](sector-structure-spec.md) §7 and added the robot substitutions: **6.0 s skilled / 9.6 s first-timer per 40 HP**, **2 / 5 s** of learning per new threat, and **1 / 2 s** for each Bear, Spider and Knight. Those additions were +28.5 / +56.8 s for MVP with Miyako fought, +20.0 / +41.6 s for MVP with Miyako picked, +16.8 / +37.2 s for Target with Miyako fought, and +11.5 / +27.6 s for Target with Miyako picked. They did not add separate time for forced deathblows.

**v0.7.5 saving (PROPOSED):** the baseline combat time already included the earlier parry → posture break → deathblow loop. Assume players previously finished about three quarters of hallway fodder with deathblows and now use the optional bonus on about one quarter. Thus **half of all hallway robots**, old and new, avoid a deathblow. A deathblow takes **0.90 s + 0.12 s hit-stop = 1.02 s**; a first-timer adds **0.50 s** to react and approach, giving **1.52 s**. Saved seconds = hallway robots × 0.5 × 1.02, or × 1.52. Counts come from [robot-arsenal-spec.md](robot-arsenal-spec.md) §6 and exclude T0, boss adds and bosses. The actual saving may be smaller if players spend extra attacks on a broken robot instead.

| Build and route | Hallway robots | v0.7.4, min | Time saved, skilled / first-timer | **v0.7.5, min** |
|---|---:|---:|---:|---:|
| MVP, Miyako fought | 71 | 38.0 / 61.6 | −36.2 / −54.0 s | **37.4 / 60.7** |
| MVP, Miyako picked | 53 | 31.7 / 51.7 | −27.0 / −40.3 s | **31.2 / 51.0** |
| Target, Miyako fought | 52 | 37.9 / 61.4 | −26.5 / −39.5 s | **37.5 / 60.7** |
| Target, Miyako picked | 40 | 31.6 / 51.5 | −20.4 / −30.4 s | **31.3 / 51.0** |

**Added run time: DECIDED (coordinator), open to change if Peter objects.** The added run time of the four new robots is fine. A first-timer who fights Miyako remains slightly above our own 45–60 target; the skilled picked-Miyako run still clears our own 30-minute floor. Our own targets, not jam rules, are **30+ minutes** and **45–60 minutes**. If timed playtests run too long, restore the original robots in MVP `S4-S3` Bear slot and `FINAL_S1` Bear slot, and in Target `S4-S2` Bear slot; these are repeat appearances, so every robot is still introduced before Sector 4.

Check, MVP fought: 71 × 0.5 × 1.02 = 36.2 s skilled; 71 × 0.5 × 1.52 = 54.0 s first-timer. The columns are calculated from unrounded v0.7.4 values.

## 7. Lock-on and camera (PROPOSED)

Keep the existing 25 m squad lock-on range and the acquisition and switching rules in [camera-spec.md](camera-spec.md) §0.2. Give each robot a **LockAnchor** for lock-on scoring, the lock reticle and camera framing.

| Target | LockAnchor height | Camera while locked, 1–2 enemies | Notes |
|---|---|---|---|
| **Dog** | **0.55 m** above floor | Distance **4.2 m**, pivot **1.30 m**, downward pitch **18–22°**, FOV **62°** | Put the reticle and telegraph icon **0.35 m above the Dog's back**, about 1.15 m above the floor, so the hero does not cover them |
| **Spider on floor** | **0.45 m** above floor | Same as Dog; downward pitch **20–24°** | Include the whole floor footprint. Lowered framing must still show the hero's feet and nearby floor telegraphs |
| **Bear** | **1.05 m** above floor | Distance **4.6 m**, pivot **1.40 m**, downward pitch **14–18°**, FOV **64°** | Frame the whole body. If the Bear is between camera and hero, fade the Bear with the existing obstruction treatment, keeping its telegraph visible |
| **Spider perched** | Body centre, **2.4–3.6 m** above floor | Distance **4.6–5.4 m**, pivot **1.65 m**, pitch **−8° to 12°**, FOV **68°** | Keep the hero, the Spider and the Drop circle in frame. The hero and floor telegraph take priority over part of the Spider |
| **Knight** | **1.40 m** above floor | Standard combat framing: 3.8–4.6 m, pivot 1.40 m, FOV 62° | Include the raised sword during Two cuts 2 |

- With 3 or more enemies, use the larger values from `camera-spec.md` §2.1 and blend toward the low-target pitch. Do not add the two pull-backs together. Emergency limits remain 6.2 m and 78° FOV.
- Keep the hero's pivot at least **1.20 m** above the floor. Lower the aim point, not the camera through the floor. Use the existing 0.25 s blend and 0.20 s pitch smoothing. The current rig allows −25° to 55°.
- If the hero and a low target are closer than **1.5 m**, raise the low-target pitch toward **24–28°** so the hero does not hide the target. Below 0.75 m horizontal distance, hold the previous yaw as already specified.
- Lock-on acquisition uses the LockAnchor in screen space; release distance remains horizontal to the root. A Spider high on a wall is still within the same release rules.
- Extend ground katana hit volumes downward for these robots: each low robot has a hurtbox from **0.1 to 1.05 m** above the floor, separate from its movement collider. Light attacks must hit the Dog and floor Spider at any allowed standing distance. Rotate the hero's upper body slightly downward on contact; do not change attack timing.
- On a Spider drop, blend camera from perched to floor framing over **0.25 s**. If the player is locked on, keep the same target.
- Every telegraph still obeys `camera-spec.md` §2.4. Dog attacks from the side use the existing edge cue only if they leave the safe frame.
- **Deathblow camera for low targets:** when the full last-robot sequence plays, lower the first shot to **1.10 m** high and the impact shot to **0.85 m**, aiming at the mechanical latch. Otherwise stay in gameplay and apply the existing FOV −5° and distance −0.4 m at impact. Keep the dog, spider or bear and the hero visible; never mirror the hero.

## 8. Colours and effects (PROPOSED)

Never use these reserved colours on enemy bodies, idle lights, weapons, projectiles, debris or other enemy VFX: astral hand **#00F0FF**, chosen magenta **#E83BD0**, printer purple **#8E5BD8**, curse chartreuse **#B6FF3B**, heal jade **#7FE0B0**, mana HUD **#4F7CFF**, stamina HUD **#FF9F1C**.

**Dimmer accent colours: proposals for Elf.** **DECIDED (coordinator), open to change if Peter objects:** the dimmer colours below go to Elf as proposals; Elf decides the final art.

**Flag: some placeholder accents are too close to astral cyan #00F0FF.** The dark graphite bodies are distinct, and the matte teal and blue plates are darker than #00F0FF, but the glowing accents are not. In the committed turnaround images, the **Knight's visor and hexagonal chest core are the closest**, followed by the **Bear's glowing eyes**. The Dog's teal eyes are less bright but share a similar hue. Sampled bright pixels reach a minimum CIE76 colour difference of about **7.7** for the Knight, **11.5** for the Bear and **19.2** for the Dog. These are samples from the 2D turnarounds, not a lighting test in Unity.

| Robot | Proposed body and trim | Proposed idle eyes / visor |
|---|---|---|
| **Dog** | Graphite **#3A3D42**, matte dark teal plates **#246F68** | Dim teal-green **#3E7568**, non-emissive or very low emission |
| **Bear** | Graphite **#3A3D42**, matte slate-blue plates **#315B78** | Dim slate **#52758A** |
| **Spider** | Graphite **#3A3D42**, matte antique gold plates **#8A7040** | Dim brass **#A88D52**. Its eight-leg silhouette distinguishes it from the gold Lancer |
| **Knight** | Graphite **#3A3D42**, matte dark teal plates **#246F68**; grey steel sword and shield | Dim teal-green **#3E7568**; replace the bright chest core with the same dim colour |

- Check materials under combat lighting and low bloom. Proposed check: dominant body colours and idle accents should be at least **ΔE 30** (CIE76) from every reserved colour. The proposed values above meet that numerical check; verify the rendered result.
- During a telegraph, switch only the eyes, visor, weapon edge and attacking limb marker instantly to exact white or red. The whole body keeps its dark material, so an entire robot does not become a white flash. Use separate overlay indicators for every attack.
- Broken state: show a dark-outlined white ring and the text prompt above the latch, rather than tinting the gold Spider yellow.
- Debris is grey metal **#55585C**; impact sparks are brief warm-white **#FFF1D6**. Filament bolts become white for their entire hostile flight. No magenta on combat floors.
- Audio: Dog has a dry double servo click; Bear a low motor rumble and heavy footfalls; Spider light tapping metal feet; Knight a steel scrape. These sit underneath the standard white chime or red alarm and never replace it.

## 9. Animation clips (PROPOSED)

**Clean up the Bear and Spider rigs before authoring or retargeting any animation.** The Bear's `Spine_0` is parented under a limb chain (`tripo::0_Right_Limb_1`), and some bones sit off the expected joints. The Spider's hierarchy and bone names are mixed, and its `Spine_0` hangs under `tripo::0_Left_Limb_0`. Reparent both spines under the root or pelvis, align joints, give bones consistent names, fix skin weights and test deformation. The Dog is usable as a placeholder; normalize its mixed bone names before production if possible, and check its imported scale. Sources: `Assets/_Game/Art/Characters/Placeholders/Fodder/*/README.md`.

Use the naming and P0–P4 tiers in [animation-clip-list.md](animation-clip-list.md). Squad robots are outside that list's main scope, so these clips are additional and do not rewrite its existing 278-entry inventory. All clips are in place, with **no root motion**. Split attacks into startup, active and recovery segments; gameplay timers remain authoritative. Never mirror hero clips.

| Character | Shared reuse | Reused with adaptation | New |
|---|---|---|---|
| Dog | 0 | 0 | 14 |
| Bear | 0 | 8 | 5 |
| Spider | 0 | 0 | 12 |
| Knight | 12 | 4 | 2 |
| Hero additions | 1 | 1 | 0 |
| **Total** | 13 | 13 | 33 |

### Dog

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `robot_dog_idle` | UNIQUE — new | Low four-foot idle, tail and head servo movement | P1 | Modeler authors new clip |
| `robot_dog_run` | UNIQUE — new | Fast quadruped gallop loop | P1 | Modeler authors new clip |
| `robot_dog_strafe_l` | UNIQUE — new | Left sidestep loop | P1 | Modeler authors new clip |
| `robot_dog_strafe_r` | UNIQUE — new | Right sidestep loop, counterpart to robot_dog_strafe | P1 | Modeler authors new clip |
| `robot_dog_snap_1` | UNIQUE — new | Bite 1: crouch, jaw opens at 36f | P1 | Modeler authors new clip |
| `robot_dog_snap_2` | UNIQUE — new | Bite 2 and recovery | P1 | Modeler authors new clip |
| `robot_dog_pounce` | UNIQUE — new | Crouch, airborne pounce, landing recovery | P1 | Modeler authors new clip |
| `robot_dog_low_rush` | UNIQUE — new | Flattened rush along the floor, then skid | P2 | Modeler authors new clip |
| `robot_dog_hit` | UNIQUE — new | Additive light flinch | P1 | Modeler authors new clip |
| `robot_dog_recoil` | UNIQUE — new | Head and forelegs recoil after a parry | P1 | Modeler authors new clip |
| `robot_dog_break_enter` | UNIQUE — new | Front legs buckle onto chest | P1 | Modeler authors new clip |
| `robot_dog_break_loop` | UNIQUE — new | Hold collapsed pose, neck latch exposed | P1 | Modeler authors new clip |
| `robot_dog_break_recover` | UNIQUE — new | Push back onto four feet | P1 | Modeler authors new clip |
| `robot_dog_deathblow` | UNIQUE — new | Hold for cut at 0.40 s, then separate armour and fold | P1 | Modeler authors new clip |

### Bear

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `robot_bear_idle` | REUSED-WITH-RETARGET | robot_dog_idle; bake to cleaned bear rig, heavier shoulders | P1 | Bake after the source Dog clip exists |
| `robot_bear_walk` | UNIQUE — new | Heavy four-beat walk loop; dog gallop reads too light | P1 | Modeler authors new clip |
| `robot_bear_strafe_l` | REUSED-WITH-RETARGET | robot_dog_strafe_l; bake, shorten and slow | P2 | Bake after the source Dog clip exists |
| `robot_bear_strafe_r` | REUSED-WITH-RETARGET | robot_dog_strafe_r; bake, shorten and slow | P2 | Bake after the source Dog clip exists |
| `robot_bear_paw_swipe` | UNIQUE — new | Raise right forepaw, broad horizontal swipe | P1 | Modeler authors new clip |
| `robot_bear_rear_slam` | UNIQUE — new | Rear onto hind legs, slam both forepaws | P1 | Modeler authors new clip |
| `robot_bear_charge` | UNIQUE — new | Lower head, scrape forefoot, charge, skid | P1 | Modeler authors new clip |
| `robot_bear_hit` | REUSED-WITH-RETARGET | robot_dog_hit; reduced-amplitude additive flinch | P1 | Bake after the source Dog clip exists |
| `robot_bear_recoil` | REUSED-WITH-RETARGET | robot_dog_recoil; slower, larger body | P1 | Bake after the source Dog clip exists |
| `robot_bear_break_enter` | UNIQUE — new | Collapse forward, back plates hinge open | P1 | Modeler authors new clip |
| `robot_bear_break_loop` | REUSED-WITH-RETARGET | robot_dog_break_loop; adjust contact with floor | P1 | Bake after the source Dog clip exists |
| `robot_bear_break_recover` | REUSED-WITH-RETARGET | robot_dog_break_recover; close back plates while rising | P1 | Bake after the source Dog clip exists |
| `robot_bear_deathblow` | REUSED-WITH-RETARGET | robot_dog_deathblow; keep cut at 0.40 s, open back plate | P1 | Bake after the source Dog clip exists |

### Spider

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `robot_spider_idle` | UNIQUE — new | Eight-leg idle; also used inverted on wall and ceiling | P2 | Modeler authors new clip |
| `robot_spider_crawl` | UNIQUE — new | Alternating four-leg crawl loop for floor, wall and ceiling | P2 | Modeler authors new clip |
| `robot_spider_bolt` | UNIQUE — new | Lift front body and open forelegs, fire a filament bolt | P2 | Modeler authors new clip |
| `robot_spider_drop` | UNIQUE — new | Curl legs, fall, land and hold recovery | P2 | Modeler authors new clip |
| `robot_spider_stab` | UNIQUE — new | Raise and drive right foreleg forward | P2 | Modeler authors new clip |
| `robot_spider_climb` | UNIQUE — new | Climb floor-to-wall and wall-to-ceiling; reverse for harmless descent | P2 | Modeler authors new clip |
| `robot_spider_hit` | UNIQUE — new | Additive body twitch | P2 | Modeler authors new clip |
| `robot_spider_recoil` | UNIQUE — new | Front legs recoil after a parry | P2 | Modeler authors new clip |
| `robot_spider_break_enter` | UNIQUE — new | Fold legs and rotate to upright floor pose | P2 | Modeler authors new clip |
| `robot_spider_break_loop` | UNIQUE — new | Folded legs, dorsal latch exposed | P2 | Modeler authors new clip |
| `robot_spider_break_recover` | UNIQUE — new | Unfold and stand | P2 | Modeler authors new clip |
| `robot_spider_deathblow` | UNIQUE — new | Hold for cut at 0.40 s, then fold and separate shell | P2 | Modeler authors new clip |

### Knight

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `robot_knight_idle` | SHARED — reuse | girl_shared_idle_combat; shield and sword grip IK | P2 | `girl_shared_idle_combat` present |
| `robot_knight_walk` | SHARED — reuse | girl_shared_walk; shield and sword grip IK | P2 | `girl_shared_walk` present |
| `robot_knight_walk_back` | SHARED — reuse | girl_shared_walk_back; shield and sword grip IK | P2 | `girl_shared_walk_back` planned in animation-clip-list.md, not in Unity |
| `robot_knight_run` | SHARED — reuse | girl_shared_run; shield and sword grip IK | P2 | `girl_shared_run` present |
| `robot_knight_strafe_l` | SHARED — reuse | girl_shared_strafe_l; keep sword right, shield left | P2 | `girl_shared_strafe_l` present |
| `robot_knight_strafe_r` | SHARED — reuse | girl_shared_strafe_r; keep sword right, shield left | P2 | `girl_shared_strafe_r` present |
| `robot_knight_cut_1` | REUSED-WITH-RETARGET | lian_glaive_combo_1; one-handed sword, shield held left | P2 | `lian_glaive_combo_1` present |
| `robot_knight_cut_2` | REUSED-WITH-RETARGET | lian_glaive_combo_3; one-handed delayed downward cut | P2 | `lian_glaive_combo_3` present |
| `robot_knight_shield_bash` | UNIQUE — new | Draw left shoulder back, drive shield forward | P2 | Modeler authors new clip |
| `robot_knight_thrust` | REUSED-WITH-RETARGET | lian_thrust_start + lian_thrust_final; low red windup, then lunge | P2 | `lian_thrust_start` present; `lian_thrust_final` present |
| `robot_knight_block` | UNIQUE — new | Shield absorbs a frontal light hit | P2 | Modeler authors new clip |
| `robot_knight_guard_open` | REUSED-WITH-RETARGET | girl_shared_stagger; shield arm hangs open | P2 | `girl_shared_stagger` present |
| `robot_knight_hit` | SHARED — reuse | girl_shared_hitreact_light | P2 | `girl_shared_hitreact_light` present |
| `robot_knight_recoil` | SHARED — reuse | girl_shared_parry_recoil | P2 | `girl_shared_parry_recoil` present |
| `robot_knight_break_enter` | SHARED — reuse | girl_shared_break_enter | P2 | `girl_shared_break_enter` present |
| `robot_knight_break_loop` | SHARED — reuse | girl_shared_break_loop | P2 | `girl_shared_break_loop` present |
| `robot_knight_break_recover` | SHARED — reuse | girl_shared_break_recover | P2 | `girl_shared_break_recover` present |
| `robot_knight_deathblow` | SHARED — reuse | girl_shared_deathblow_victim_final; cut remains at 0.40 s | P2 | `girl_shared_deathblow_victim_final` present |

### Hero additions

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `hero_deathblow` | SHARED — reuse | Reuse the existing hero_deathblow for the Knight | P0 | `hero_deathblow` present |
| `hero_deathblow_low` | REUSED-WITH-RETARGET | hero_deathblow; bend torso and lower the cut toward Dog, Bear and Spider latches. Never mirror | P1 | `hero_deathblow` present |

- The three animal rigs are Generic. Humanoid clips cannot drive them. The Bear adaptations require baking the Dog clips onto the cleaned Bear rig in Blender and correcting foot contact.
- The Knight's shared and adapted clips use Humanoid retargeting. Keep the sword in his right hand and the shield in his left.
- Spawning reuses each robot's idle with the existing spawn effect. Break recovery and deathblow clips are separate because the existing shared set separates those states.
- **0-HP death:** use the procedural mechanical break-apart in §5.1 for all four robots. No new animation clip is required, so the clip counts above are unchanged. The deathblow clips are used only for the optional bonus deathblow.
- If a planned source clip is missing when integration starts, use the procedural fallback in the Unity brief.

## 10. Unity notes

See [unity-brief-fodder-roster.md](unity-brief-fodder-roster.md) for build order, prefab and AI setup, acceptance tests and fallbacks.

## 11. Open questions

### For Peter
1. **Closed:** the Spider stays hallway-only, and the jump-quest Spider remains a documented but disabled option (§4). **DECIDED (coordinator), open to change if Peter objects.**
2. **Closed:** every fodder robot, R-1–R-10, dies at 0 HP. A deathblow on a broken robot is an optional bonus. Only bosses are deathblow-only (§5). **DECIDED (Peter, 4:48 PM ET, and the coordinator).**
3. **Closed:** all four new robots are in MVP. **DECIDED (coordinator), open to change if Peter objects.**
4. **Closed:** the added run time is fine (§6.5). **DECIDED (coordinator), open to change if Peter objects.**

### For Elf
1. **Proposal for Elf:** dim the Knight's visor and chest core and the Bear's and Dog's eyes to the colours in §8. **DECIDED (coordinator), open to change if Peter objects:** these go to Elf as proposals.
2. Do the proposed silhouettes and mechanical break-apart pieces work with the final art?

## AI tools used

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: fodder roster design, balance calculations and documentation. Add to `AI_DISCLOSURE.md` when these documents are committed. The placeholder models are already disclosed in the repository's `AI_DISCLOSURE.md` at `f716ecc`.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: updated fodder deaths to 0 HP, optional deathblows, coordinator decisions and run-time estimates for GDD v0.7.5. Add to `AI_DISCLOSURE.md` when committed.
