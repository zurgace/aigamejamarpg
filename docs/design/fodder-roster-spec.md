# Fodder robot roster — Dog, Bear, Spider, Knight, Boar and Hawk — PROPOSED tuning

> **v0.7.8 — REX MODE's decisions (Jan 2, 2027).** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**:
>
> 1. Sector 4 is **cut entirely**: Lantern Ward, Lantern Span, its three squads and the fight. The cut is final.
> 2. Miyako is a **stationary healer at the rest stops and the infirmary, with voiced lines**.
> 3. Her kit is **retired with no replacement**.
> 4. **Ending A:** Miyako stays out, and the bride's mask slip is unchanged.
> 5. **Add the two held final-approach squads now.** `FINAL_P1` and `FINAL_P2` are in every run and every build: 18 robots, about **+2.0 min skilled / +3.2 min first-timer**, **no XP and no scrap**. Total stays **842**.
> 6. The Pairing Lounge is the **engagement setting**; picking a girl means picking the House the hero marries into (`docs/lore.md:117`).
>
> **Run time (skilled / first-timer, min):** MVP **33.3 / 54.4**, Target **33.3 / 54.3**. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The 30+ minute floor and 45–60 minute target are our own, not jam rules.
>
> **This v0.7.8 block overrides any older line in this document, including the v0.7.7 block.** GDD v0.7.8 is the main reference.

> **v0.7.7 — Miyako companion (Jan 1, 2027).** **DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss. She is the hero's bodyguard and healer, the champion of his own House (`docs/lore.md:64-68`, `:112-116`; `docs/boss-art-answers.md:35-40`). GDD v0.7.7.
>
> - **S4 slots retired:** the Sector 4 squads S4-S1, S4-S2 and S4-S3 are off the route with Sector 4 (permanent cut, v0.7.8). Their v0.7.4 substitutions (Dog, Spider, Knight, Bear) and v0.7.6 substitutions (Boar, Hawk) are removed with them. Every new robot is still introduced by the end of Sector 3, and each still repeats in the final approach, so no robot loses its introduction.
> - **Optional Spider side branch:** only the **S3-D** cache branch remains; S4-O1 is cut.
> - **Totals:** **842** XP/scrap on every route in both builds. Level 10 (840) still arrives at final-approach squad 2.
> - **Run time (skilled / first-timer, min):** MVP **31.3 / 51.2**, Target **31.3 / 51.1**, the old picked-route figures.
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

> **Status:** REX MODE requested four new non-human fodder robots for the hallways. **All new tuning, behaviour, squad placements, colours and animation priorities are PROPOSED** unless marked decided. **DECIDED (REX MODE, 4:48 PM ET, and the coordinator):** every fodder robot dies at 0 HP; its deathblow is an optional bonus. Only bosses are deathblow-only.
> **v0.7.6 addendum:** R-11 Boar and R-12 Hawk are specified in §12. Their placeholder models are on `claude-mode` at `8fd54a9` under `Assets/_Game/Art/Characters/Placeholders/Fodder/Boar` and `.../Hawk`.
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
| **R-11 Boar** `r11_boar`, **BO** | Momentum charger. Outbound and return white passes | 45 | 45 | 8 | Approach 3.5 m/s, circle 2.0 m/s, turn 200°/s; prefers 3–5 m | 23-bone quadruped, Generic; 1.0 m at the shoulder |
| **R-12 Hawk** `r12_hawk`, **HK** | Flying diver. Hittable while diving and when landed | 30 | 30 | 8 | Fly 4.5 m/s at 2.6 m; prefers 4–6 m | 33-bone avian, Generic; 1.6 m wingspan |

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

Placement is **hallway walls and ceilings**, because REX MODE decided that robots fight only in the hallways ([sector-structure-spec.md](sector-structure-spec.md) §1, rule 2). See §4 for the disabled jump-quest option.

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

**DECIDED (coordinator), open to change if REX MODE objects:** the Spider stays **hallway-only**. No Spider, or any other new robot, spawns in jump quests, rest rooms, printer rooms or post-boss routes. This preserves REX MODE's hallway-only combat rule.

The following **disabled** option is kept as documentation only. **Do not build or enable it** unless REX MODE changes this decision.

- Place at most **one** Spider in the whole run on an optional side branch: the **S3-D** optional cache branch in the Sector 3 spiral descent, or **S4-O1** beside L1 in Sector 4. Use only one of these two sites. It replaces no required enemy and drops **0 scrap**, so neither total changes.
- It fights only while the player is standing inside the clearly bounded optional zone. The zone must be at least **6 m** from every required takeoff, landing pad and wall-run lane.
- It may use only **Filament bolt** and **Foreleg stab** (parry or dodge) and, on a wide optional platform, **Drop** (dodge). Do not start any attack while the player is airborne, wall-running, grabbing a ledge, riding a lift or outside the optional zone.
- If the player leaves the optional zone or becomes airborne before contact, cancel the telegraph and destroy the hostile projectile on that frame. Projectiles expire at the zone boundary.
- The Spider never blocks the entrance or exit of the optional zone, never becomes a required kill, and never locks a barrier. The player can leave at any time.
- Use fall recovery for any fall: return to the last safe platform, applying the existing Sector 3/4 fall rule (Sector 4: −10% max HP, `sector4-miyako-stretch-spec.md` §3.3), and clear all Spider attacks. Grant **1.5 s** of protection from the Spider after recovery. Because none of its attacks displaces the player, a hit on a platform leaves the player on that platform.

**Required-route guarantee, if the optional design is ever extended:** attacks remain dodge/parry-only or dodge-only as above, with the same fall recovery. A Spider must never start an attack during a required gap. If a Spider-related fall nevertheless occurs, return the player to the last safe platform with **no fall damage** and refill stamina.

**Stamina soft-lock guard** ([resources-spec.md](resources-spec.md) §3): entering a jump quest, standing on a landing pad for 0.25 s, fall recovery, death and Retry all refill stamina as already specified. A required traversal move is never refused for low stamina. No Spider attack drains or blocks any of these. Avoiding a Spider never requires an air dash, double jump or wall run; the free ground dodge is sufficient. Each required chain still costs at most 60 stamina.

## 5. Breaks and deaths

**DECIDED (REX MODE, 4:48 PM ET, and the coordinator):** every fodder robot dies at **0 HP**. This covers R-1–R-6, including Striker, Gunner, Lancer and all their arsenal variants, R-7–R-10 Dog, Bear, Spider and Knight, and R-11 Boar and R-12 Hawk (§12). A deathblow on a broken fodder robot is an **optional bonus** that kills it faster and looks flashier. Only **bosses** are deathblow-only: a boss at 0 HP still enters a forced break that never times out. Presentation details and the Bear's range below are **PROPOSED**.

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
| **Boar** | 2.2 m | 1.3 m | Front legs buckle; neck latch exposed. See §12.6 |
| **Hawk** | 2.2 m | 1.1 m | Falls harmlessly to the floor first; 3.0 s break starts on landing. See §12.6 |

- Measure range horizontally to a floor-level anchor under the body centre, with maximum vertical difference 2.0 m. Use the existing 0.12 s approach. Fodder robots do not get the bosses' 6.0 m forced-break range.
- For the Bear, the hero approaches from the **side or rear** if possible; otherwise use the nearest safe side. The hero stays outside walls and edges.
- At the 0.40 s cut, use the existing **0.12 s hit-stop**, camera shake and deathblow sting, with a **larger** burst of warm-white sparks and metal plates flying farther than in a normal death. No gore.
- Other squad robots may continue their existing attacks; the player is invulnerable during the deathblow. A broken robot that is still alive does not count as defeated.

### 5.3 Rewards
| Kill | XP / scrap | Mana |
|---|---:|---:|
| Fodder robot reaches 0 HP | Its normal drop | **0** directly |
| Bonus deathblow on any fodder robot (R-1–R-12) | Its normal drop; **no extra scrap** | **+15**, as in [resources-spec.md](resources-spec.md) §1.3 |
| Boss segment deathblow | Existing boss rewards | **+15**, unchanged |

**Yes, a fodder deathblow grants +15 mana**, once, at the 0.40 s cut, capped at max mana. Perfect parries still give **+6**. Both fodder kills roll the existing ~25% refill drop once. There is no bonus scrap, so XP/scrap remains **1,129 / 842**. Collect scrap with the existing astral-hand intake; do not use the boss gear-tear. These robots do not drain mana or stamina.

Each robot dies and pays out exactly once through its existing slot ID. If normal damage kills a broken robot before a deathblow starts, remove the prompt. Once a deathblow starts, ignore other damage to that target until the deathblow ends. If a deathblow is interrupted before its cut, it grants no deathblow mana. Resetting or unloading a squad destroys remaining robots without awarding scrap.

## 6. Placement, XP and time (PROPOSED)

Keep T0 and all of Sector 1 unchanged, preserving the white, red and Lancer teaching fights. Introduce every new robot **before the end of Sector 3**, so a player who picks Miyako and skips Sector 4 still meets all four. All four new robots are **in MVP**, and in Target: **DECIDED (coordinator), open to change if REX MODE objects**. If one is unavailable, each slot falls back to its original robot.

Each substitution keeps the existing squad ID, `slotId`, wave trigger, spawn position and wave sizes in both builds. The squad count and robot count do not change. At most one Bear, one Spider and one Knight appear in any squad.
### 6.1 Squad compositions

The table below records the v0.7.4 roster substitutions. Apply the **v0.7.6 Boar and Hawk swaps in §12.7** after these. The current compositions for both builds are in §12.7 and [robot-arsenal-spec.md](robot-arsenal-spec.md) §6.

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
- **Boar and Hawk (v0.7.6):** see §12.7. Both are in both builds and introduced in `S3-S3`. **DECIDED (REX MODE, 5:20 PM, via designer chat).**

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

**Added run time: DECIDED (coordinator), open to change if REX MODE objects.** The added run time of the four new robots is fine. A first-timer who fights Miyako remains slightly above our own 45–60 target; the skilled picked-Miyako run still clears our own 30-minute floor. Our own targets, not jam rules, are **30+ minutes** and **45–60 minutes**. If timed playtests run too long, restore the original robots in MVP `S4-S3` Bear slot and `FINAL_S1` Bear slot, and in Target `S4-S2` Bear slot; these are repeat appearances, so every robot is still introduced before Sector 4.

Check, MVP fought: 71 × 0.5 × 1.02 = 36.2 s skilled; 71 × 0.5 × 1.52 = 54.0 s first-timer. The columns are calculated from unrounded v0.7.4 values.

**v0.7.6:** the above records v0.7.5. Current estimates after adding the Boar and Hawk are in §12.8.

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

**Dimmer accent colours: proposals for Elf.** **DECIDED (coordinator), open to change if REX MODE objects:** the dimmer colours below go to Elf as proposals; Elf decides the final art.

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

The v0.7.6 Boar and Hawk clips and rig cleanup are listed separately in §12.10–§12.11.

## 10. Unity notes

See [unity-brief-fodder-roster.md](unity-brief-fodder-roster.md) for build order, prefab and AI setup, acceptance tests and fallbacks.

## 11. Open questions

### For REX MODE
1. **Closed:** the Spider stays hallway-only, and the jump-quest Spider remains a documented but disabled option (§4). **DECIDED (coordinator), open to change if REX MODE objects.**
2. **Closed:** every fodder robot, R-1–R-10, dies at 0 HP. A deathblow on a broken robot is an optional bonus. Only bosses are deathblow-only (§5). **DECIDED (REX MODE, 4:48 PM ET, and the coordinator).**
3. **Closed:** all four new robots are in MVP. **DECIDED (coordinator), open to change if REX MODE objects.**
4. **Closed:** the added run time is fine (§6.5). **DECIDED (coordinator), open to change if REX MODE objects.**

### For Elf
1. **Proposal for Elf:** dim the Knight's visor and chest core and the Bear's and Dog's eyes to the colours in §8. **DECIDED (coordinator), open to change if REX MODE objects:** these go to Elf as proposals.
2. Do the proposed silhouettes and mechanical break-apart pieces work with the final art?

## 12. v0.7.6 addendum — R-11 Boar and R-12 Hawk (PROPOSED)

REX MODE asked for a couple more mobs. This addendum adds two robots to the same hallway roster, including MVP. All new stats, timings, placements and colours are **PROPOSED**. Code references in this section are from `claude-mode` **`c485b09`**.

**Assets:** the models were **not yet pushed** when this addendum started at **`c485b09`**. At **`8fd54a9`**, `Assets/_Game/Art/Characters/Placeholders/Fodder/Boar` and `.../Fodder/Hawk` each contain a placeholder FBX and README. Both READMEs say the models are not wired into squads yet and describe the same rig issues noted below. This spec uses the turnarounds, the staged FBX/GLB files and the previews. The staged GLBs contain no animation clips.

| Robot / data ID | Role | HP | Posture | Scrap (XP) | Movement | Rig and size |
|---|---|---:|---:|---:|---|---|
| **R-11 Boar** `r11_boar`, **BO** | Momentum charger. Makes an outbound pass and a return pass; parrying the first pass cancels the second | 45 | 45 | 8 | Approach 3.5 m/s, circle 2.0 m/s, turn 200°/s; prefers 3–5 m | 23-bone quadruped, Generic; **1.0 m** at the shoulder; gold **#E8C35A** |
| **R-12 Hawk** `r12_hawk`, **HK** | Flying diver. Fragile and out of reach in high flight; vulnerable while diving and after landing | 30 | 30 | 8 | Fly 4.5 m/s at **2.6 m** body height, turn 360°/s; prefers 4–6 m | 33-bone avian, Generic; **1.6 m** wingspan; cyan-blue **#25AEF5** |

The Boar is a long, heavy graphite machine with a blocky front bumper. The Hawk has segmented metal wings and mechanical talons. Keep both original and mechanical. Neither has additional armour. Both follow §2 flinch, posture recovery and refill rules, with no flinch during their own active movement.

### 12.1 Boar moveset and counters

- At most one Boar per squad.
- Open with **Pass 1 → Pass 2**, at 3–6 m. The first-ever Boar uses only this white pair for its first two attacks.
- After that: at 0–2 m prefer **Bumper toss** or, from Sector 3, **Vent stamp**; at 3–7 m prefer Pass. Never use two Pass pairs in a row without another move or a **120f** wait.

| Attack | Token | Telegraph and tell | Startup / Active / Recovery | Response | HP | P | Range and shape | Cooldown |
|---|---|---|---|---|---:|---:|---|---|
| **Pass 1** `boar_pass_1` | Normal | **White `#FFFFFF`.** Raises its head and lifts the bumper, then drops the bumper into line. Engine gives two rising pulses; white diamond. A white lane shows **two chevrons**: one forward, one smaller return chevron | 60 / 24 / 0f (1.00 s startup) | Parry to cancel the return pass, or dash sideways | 12 | 18 | Start 3–7 m; lane up to **8 × 1.2 m**; height 0–1.2 m | 240f |
| **Pass 2** `boar_pass_2` | Same token | **White `#FFFFFF`.** Plants its hind feet and pivots in place; fresh white glint and chime. A separate white lane points back toward the player | 42 / 18 / 84f (0.70 s startup) | Parry again or dash sideways | 10 | 16 | Return lane up to **6 × 1.2 m**; height 0–1.2 m | Shared |
| **Bumper toss** `boar_toss` | Normal | **White `#FFFFFF`.** Dips its snout; bumper turns white; white diamond | 42 / 6 / 54f (0.70 s startup) | Parry or dash sideways | 9 | 14 | Start 0–2.2 m; 70° arc, radius 2.5 m; no knock-up | 120f |
| **Vent stamp** `boar_stamp` | Normal + red | **Red `#E0402F`.** Spreads all four feet and raises its back plates; red triangle. Fixed red circle around the Boar | 60 / 8 / 72f (1.00 s startup) | Walk or dash out of the circle | 13 | 20 | Start 0–2.5 m; radius **2.2 m**, height 0–2.0 m | 300f |

- **Pass 1:** the lane follows the player until the final **24f**, then locks and becomes solid. The Boar runs through the locked player position and continues **2.0 m** beyond it, within the 8 m limit. The player's position when the lane locks determines the endpoint.
- **Pass 2:** starts only if Pass 1 was not parried. The Boar turns during the 42f startup, tracks the player's position, and locks its return lane for the final **18f**. It stops at the locked position or at cover or an edge.
- Parrying either pass cancels the rest of the move. The Boar slides to a stop within **0.5 m** in soft contact and staggers for **60f** after a perfect parry or **36f** after a normal parry. A posture break takes priority.
- If a pass hits cover, the Boar stops, cancels any remaining pass and recovers for **90f**. If its path reaches the 1.0 m edge margin, it brakes there safely and may still start Pass 2 if a safe return lane exists.
- Vent stamp is disabled in Sector 2, where Target introduces the Boar. If fewer than two safe exits remain outside its circle, do not use it.
- No Boar attack displaces the player or damages other robots.

**Difference from the other charges**
| Robot | Warning and pose | Path | Answer |
|---|---|---|---|
| Dog — Low rush | **Red.** Flattens against the floor | Single narrow, low lane, 6 × 1.0 m, up to 0.6 m high | Jump or dash sideways |
| Bear — Shoulder charge | **Red.** Lowers its head and scrapes a forefoot | Single broad lane, up to 8 × 1.8 m | Dash sideways; cannot parry |
| Boar — Pass | **White pair.** Raises its head first, then lowers the bumper; double-chevron lane | Outbound pass through the player's position, pivot, then a separately telegraphed return pass | Parry Pass 1 to cancel Pass 2, or dodge each pass |

**Counter:** stand where you can face it and parry Pass 1. A perfect parry of Pass 1 adds 27 posture; a perfect Pass 2 adds 24. Attack its side or rear during recovery. If Vent stamp shows red, leave the circle and hit the Boar during its recovery. A posture break always interrupts it.

### 12.2 Hawk moveset and counters

- At most **one Hawk per squad**. It fights only in hallway combat volumes.
- **Cycle:** hover and circle on the far side of the hero, within 70° of the camera's forward direction → one dive → land and remain on the floor during recovery → optional **Wing swipe** → take off over **30f**. Takeoff is harmless.
- After a dive, the Hawk stands on the floor or on an authored low perch no higher than **0.6 m**. If no low perch is nearby, land on the floor. No high or ceiling perches are needed.
- The first-ever Hawk attack is **Talon dive**. Use alternating Talon dive and Crashing stoop when available; never use two Crashing stoops in a row.
- If it has flown for **180f (3.0 s)** without starting an attack, land harmlessly over **30f** on a safe floor point **1.5–2.5 m** from the player and stay for **120f**. **When it is the last living robot in its squad**, it lands harmlessly and stays on the floor for the rest of the fight.

| Attack | Token | Telegraph and tell | Startup / Active / Recovery | Response | HP | P | Range and shape | Cooldown |
|---|---|---|---|---|---:|---:|---|---|
| **Talon dive** `hawk_talon` | Normal | **White `#FFFFFF`.** Folds both wings into a narrow V and extends its talons; white diamond and white floor lane. Metallic screech under the white chime | 60 / 12 / 90f (1.00 s startup) | Face it and parry, or dash sideways | 10 | 16 | Start 3–7 m, airborne; lane up to **7 × 1.1 m**; approaching contact at height 0–2.0 m | 180f |
| **Wing swipe** `hawk_wing` | Normal | **White `#FFFFFF`.** On the floor, opens its right wing; wing edge turns white; white diamond | 36 / 6 / 48f (0.60 s startup) | Parry or dash backward | 7 | 12 | Start 0–2.0 m; 100° arc, radius 2.2 m | 120f |
| **Crashing stoop** `hawk_stoop` | Normal + red | **Red `#E0402F`.** Spreads both wings wide and holds them still at **3.0 m**; red triangle and fixed red circle at the player's position when the telegraph starts | 72 / 8 / 96f (1.20 s startup) | Walk or dash out of the circle | 14 | 22 | Start 0–8 m, airborne; circle radius **1.5 m**, height 0–2.5 m | 300f |

- **Talon dive:** stay at flight height for the first **42f** while tracking the player. Lock the lane for the final **18f** and descend during those frames. The attack damages the player only during its 12 active frames. The player parries when the Hawk reaches the hero; the floor lane turns from dashed to solid at the lock.
- After contact or a miss, the Hawk peels away **1.2 m to the side**, staying on the far side of the hero relative to the camera, and lands there. It never flies through the hero or toward the camera. If that side is unsafe, choose the other side.
- A perfect parry of Talon dive grounds the Hawk for an additional **30f**, giving **120f** of recovery. A normal parry gives the standard **90f**. A posture break replaces recovery with the normal break.
- **Crashing stoop:** the circle never moves after the first frame. Descend during the final **18f** of startup, and enable damage when it lands. Require at least two safe walkable exits 1 m outside the circle; otherwise use Talon dive or land harmlessly. Do not overlap a Lancer glyph.
- No grab, carry, knockback or projectile.

**Counter:** wait for the dive and parry Talon dive, then attack while the Hawk is on the floor. A perfect Talon dive parry adds 24 posture; one light attack or any further attack then breaks its 30 posture. Leave the red circle with the free ground dodge. Do not spend time trying to hit it during high flight.

### 12.3 Tokens for both robots
- Use §2.1 unchanged: at most two attackers, or one where the fight uses one. Every attack here is **melee**, so neither robot takes the ranged token.
- Vent stamp and Crashing stoop atomically take a normal token and the single red slot. Hold the Boar's one token across both passes, including the gap between them, and through recovery.
- Across overlapping squads, allow only **one travelling attack** among Boar Pass, Hawk Talon dive, Hawk Crashing stoop, Dog Pounce, Dog Low rush and Bear Shoulder charge. The second robot chooses a stationary attack or waits. This keeps crossing lanes readable.
- Both opening attacks follow the first-appearance rule. The Hawk must be visible before it receives a token.

### 12.4 Hawk reach, lock-on and camera
**Katana reach:**
- **High flight:** hovering, circling, takeoff and the early part of a dive windup. The Hawk cannot be hit by ground or aerial katana attacks, signature moves, area abilities or reflected shots. Disable its hurtbox; incoming damage and posture are ignored.
- **Descending:** enable its hurtbox during the final **18f** of Talon dive and Crashing stoop startup, when its body descends from 2.6–3.0 m toward the floor. A ground attack can reach it once it is low enough; the final part of the descent is within reach.
- **Active dive:** the hurtbox stays enabled throughout both dives' active frames.
- **Landed or perched:** the hurtbox stays enabled while standing on the floor or a low perch, during Wing swipe, and while broken.
- Enable no other hittable state. Damage is applied normally when the hurtbox is active; hitting does not make the Hawk invulnerable, and reaching 0 HP kills it immediately.

**Lock-on:**
- The Hawk's LockAnchor is its body centre. It can always be selected manually within 12 m, including in high flight.
- Automatic acquisition and automatic switching after a kill prefer a hittable robot. Select a high-flying Hawk automatically only if no other live robot is available.
- Use an **open, dark-outlined grey ring** while the Hawk is out of reach, and the normal lock reticle when it is hittable. Keep the same lock through dive, landing and takeoff.
- Measure lock release distance on the ground projection, as in §7.

**Camera:**
- Airborne: distance **4.8–5.4 m**, pivot **1.55 m**, pitch **0–12°**, FOV **66°**. Look at a point between the hero and the Hawk, with the hero's feet and the floor telegraph taking priority.
- Blend to floor framing over **0.25 s** as the Hawk descends: distance **4.2 m**, pivot **1.30 m**, pitch **20–24°**. Blend back on takeoff over **0.35 s**. Do not follow each wing flap.
- With several enemies, keep the existing limits of 6.2 m and 78° FOV. Honour `camera-spec.md` §2.4.

**Parry and dodge readability with the close camera:**
- Start every dive from within **70°** of the camera's forward direction, with the Hawk fully in the safe frame. Otherwise reposition before taking a token.
- Put the telegraph icon **0.5 m above** the Hawk, with a dark outline and a minimum size readable on screen, at least **40 px at 1080p**. Repeat a smaller matching icon at the hero's side of the floor telegraph, without covering the hero.
- White dive: a narrow lane with an arrow and a **diamond**. Red stoop: a wide circle with a **triangle**. Outline both shapes in dark grey so they remain distinct on bright floors.
- When the Hawk passes within 1.5 m of the camera or blocks the hero, fade only its body mesh to 30% opacity. Keep its telegraph icon and floor marker fully visible.
- No camera shake at the start of a dive, no slow motion and no camera cut during dives. Lock-on turns the hero toward the Hawk for the white parry; without lock-on, the existing parry facing rules apply.
- The red stoop always gives at least **1.20 s**, enough for the free ground dodge. Jumping does not avoid its 2.5 m height.

### 12.5 Hallway and fall safety
- Boar and Hawk spawn and fight **only in hallway combat decks**. Never place either in a jump quest, rest room, printer room or post-boss route. The Spider's disabled jump-quest option does not extend to them.
- Before starting a Hawk dive, validate the entire flight path and its ground projection. The path must stay above continuous walkable floor on the **same hallway combat deck**, at least **1.5 m** from every open edge, and must not cross or end in a jump-quest gap. Boar paths keep the existing **1.0 m** edge margin.
- Do not start an attack if the player is outside that deck, airborne, wall-running, grabbing a ledge or riding a lift, or if the player is within **1.5 m** of an open edge. The Hawk waits or lands on a safe point farther inside the deck.
- If the player leaves the deck or enters a traversal move before contact, cancel the attack, remove its telegraph and release tokens. Cancel a Hawk's active movement too and return it harmlessly to a safe deck point.
- Neither robot knocks back, pulls, grabs or carries the player. Death debris never causes damage.
- Use existing fall recovery. If either robot is involved in a fall nevertheless, return the player to the **last safe platform with no fall damage**, refill stamina, clear that robot's attacks and grant **1.5 s** of protection from it. Other falls keep their existing rules.
- Avoiding either robot never requires double jump, air dash or wall run. The free ground dodge or walking is always sufficient.

### 12.6 Breaks and deaths
The v0.7.5 rules in §5 apply to both robots.
- **At 0 HP:** each dies immediately, gives its normal **8 XP/scrap**, and gives **0 direct mana**. The Boar's bumper and back plates separate and its legs fold. The Hawk's wing feathers separate into grey metal pieces, and its visual parts fall harmlessly to the safe floor below. No gore.
- **Posture break:** lasts **3.0 s**. If the Hawk breaks in the air, it falls harmlessly within **20f** to a safe floor point and starts the 3.0 s window on landing.
- **Optional bonus deathblow:** fresh E / RB, range **2.2 m**, hero stand distance **1.3 m** for the Boar and **1.1 m** for the Hawk. The cut remains at **0.40 s**, total **0.90 s**. It gives the same **8 XP/scrap** and **+15 mana**, once. No extra scrap.
- Both keep the existing ~25% refill drop.
### 12.7 Sectors and slot swaps
Both robots are in **both builds**, and both are **introduced in `S3-S3`**. **DECIDED (REX MODE, 5:20 PM, via designer chat).** In both builds, introduce the Boar in **Sector 3, `S3-S3`, wave 1**, and the Hawk in **wave 2** of the same squad. This is the only MVP squad before Sector 4 whose waves do not already introduce another threat. The player has already learned the Dog, Bear, Spider and Knight, and both new robots appear even if the player picks Miyako.

Target uses the same `S3-S3` introductions. **DECIDED (REX MODE, 5:20 PM, via designer chat).**

Repeats:
- **Boar:** MVP Sector 4 (`S4-S3`) and final approach (`FINAL_S1`); Target Sector 4 (`S4-S2`) and final approach (`FINAL_S2`).
- **Hawk:** MVP Sector 4 (`S4-S1`) and final approach (`FINAL_S2`); Target Sector 4 (`S4-S3`) and final approach (`FINAL_S1`).
- Neither appears in T0 or Sector 1.

Apply these swaps **after** the v0.7.5 substitutions. Keep each slot ID, wave, spawn position and wave size.

| Build | Squad | Wave | Existing slot ID | v0.7.5 robot | v0.7.6 robot | Scrap before → after |
|---|---|---:|---|---|---|---:|
| MVP | S3-S3 | 1 | `S3_S3_Striker_A` | sidearm Striker (SP) | Boar — introduction | 8 → 8 |
| MVP | S3-S3 | 2 | `S3_S3_Striker_D` | sidearm Striker (SP) | Hawk — introduction | 8 → 8 |
| MVP | S4-S1 | 2 | `S4_S1_Striker_C` | plain Striker (S) | Hawk | 8 → 8 |
| MVP | S4-S3 | 2 | `S4_S3_Striker_E` | plain Striker (S) | Boar | 8 → 8 |
| MVP | FINAL_S1 | 2 | `FINAL_S1_Striker_D` | plain Striker (S) | Boar | 8 → 8 |
| MVP | FINAL_S2 | 1 | `FINAL_S2_Striker_A` | sidearm Striker (SP) | Hawk | 8 → 8 |
| Target | S2-S2 | 2 | `S2_S2_Striker_B` | plain Striker (S) | Boar — introduction | 8 → 8 |
| Target | S3-S2 | 2 | `S3_S2_Striker_B` | plain Striker (S) | Hawk — introduction | 8 → 8 |
| Target | S4-S2 | — | `S4_S2_Striker_A` | Heavy Striker (SH) | Boar | 8 → 8 |
| Target | S4-S3 | — | `S4_S3_Striker_B` | Knight (K) | Hawk | 8 → 8 |
| Target | FINAL_S1 | — | `FINAL_S1_Striker_B` | sidearm Striker (SP) | Hawk | 8 → 8 |
| Target | FINAL_S2 | — | `FINAL_S2_Striker_A` | Heavy Striker (SH) | Boar | 8 → 8 |

**Composition, v0.7.5 → v0.7.6**
| Squad | MVP | Target |
|---|---|---|
| S2-S2 | Unchanged | 1 B / **1 SP** + 1 S → 1 B / **1 SP** + **1 BO** |
| S3-S2 | Unchanged | 1 C / **1 SH** + 1 S + 1 D → 1 C / **1 SH** + **1 HK** + 1 D |
| S3-S3 | 1 SP + 1 D + 1 G / 1 SH + 1 SP + 1 K → **1 BO** + 1 D + 1 G / 1 SH + **1 HK** + 1 K | Unchanged |
| S4-S1 | 1 SP + 1 D + 1 GT / 1 S + 1 SP + 1 WS → 1 SP + 1 D + 1 GT / 1 HK + 1 SP + 1 WS | Unchanged |
| S4-S2 | Unchanged | 1 B + 1 SH + 1 BR + 1 G → 1 B + 1 BO + 1 BR + 1 G |
| S4-S3 | 1 SP + 1 BR + 1 G / 1 SH + 1 SP + 1 S + 1 WS → 1 SP + 1 BR + 1 G / 1 SH + 1 SP + 1 BO + 1 WS | 1 C + 1 SH + 1 K + 1 GT → 1 C + 1 SH + 1 HK + 1 GT |
| FINAL_S1 | 1 SH + 1 SP + 1 BR + 1 G + 1 GT / 1 S → 1 SH + 1 SP + 1 BR + 1 G + 1 GT / 1 BO | 1 SH + 1 SP + 1 D + 1 WS + 1 GT → 1 SH + 1 HK + 1 D + 1 WS + 1 GT |
| FINAL_S2 | 1 SP + 1 SH + 1 WS + 1 GT + 1 G / 1 D → 1 HK + 1 SH + 1 WS + 1 GT + 1 G / 1 D | 1 SH + 1 K + 1 B + 1 GT + 1 G → 1 BO + 1 K + 1 B + 1 GT + 1 G |

MVP slot IDs are verified in `Enemies/SquadTrigger.cs:177-190,266-340` at `c485b09`. Loadouts follow the existing rule that assigns the first slot of the matching archetype within a wave (robot-arsenal-spec.md §6). Target `S2-S2` and `S3-S2` IDs come from the Target wave tables in [sector2-encounters-spec.md](sector2-encounters-spec.md) §3.2 and [sector3-encounters-spec.md](sector3-encounters-spec.md) §3.2. The Target Sector 4 and final-approach IDs are **proposed**, numbering each archetype in listed order; verify them against those slots' actual robots and loadouts when building Target. Use separate MVP and Target mappings.

**Totals:** all 12 swaps replace an 8-scrap robot with an 8-scrap robot. No clear bonus changes. XP/scrap remains **1,129** when Miyako is fought and **842** when she is picked, in both builds. If a Boar or Hawk is disabled, restore the v0.7.5 robot in that slot.

Hints:
- **Boar:** "Boar: parry its white first pass to stop the return."
- **Hawk:** "Hawk: parry or dodge its dive, then strike while it is on the floor."
- Boar lock-on and camera: LockAnchor **0.75 m** above the floor; distance **4.4 m**, pivot **1.35 m**, pitch **16–20°**, FOV **62°**. Put its reticle and telegraph icon 0.3 m above its back.

### 12.8 Run-time impact
Static estimates, not timed runs. Start from the unrounded v0.7.5 totals and use the same rates: **6.0 s skilled / 9.6 s first-timer per 40 HP** and **2 / 5 s** of learning per new threat. Add **1 / 2 s per Hawk** for waiting until it can be hit. The Boar adds no extra time beyond its HP. Robot counts are unchanged, so the v0.7.5 optional-deathblow saving is unchanged.

| Build and route | Net HP | Time change, skilled / first-timer | v0.7.5, min | **v0.7.6, min** |
|---|---:|---:|---:|---:|
| MVP, Miyako fought | −15 | +4.8 / +12.4 s | 37.4 / 60.7 | **37.5 / 60.9** |
| MVP, Miyako picked | −10 | +4.5 / +11.6 s | 31.2 / 51.0 | **31.3 / 51.2** |
| Target, Miyako fought | −65 | −2.8 / +0.4 s | 37.5 / 60.7 | **37.4 / 60.7** |
| Target, Miyako picked | −30 | +1.5 / +6.8 s | 31.3 / 51.0 | **31.3 / 51.1** |

Check, MVP fought: −15 HP × 6.0 / 40 + 4 s learning + 3 s for Hawks = **+4.8 s** skilled; −15 × 9.6 / 40 + 10 + 6 = **+12.4 s** first-timer. Target saves more time because several swaps replace Heavy Strikers or a Knight. All picked-Miyako runs remain above our own 30-minute floor. First-timer runs with Miyako fought remain slightly above our own 45–60 minute target. These are our own targets, not jam rules.

### 12.9 Colours
**Flag: Hawk #25AEF5.** The nominal colour is only moderately close by CIE76: **ΔE 43.9** from astral cyan **#00F0FF** and **46.5** from mana HUD **#4F7CFF**, both above our proposed minimum of 30. Visually, however, it is a bright, saturated blue between those two hues. The Hawk's back preview shows glowing wing strips; sampled groups around **#68C8F8** are about **ΔE 30.8** from astral cyan, and bloom would bring them closer. This is the strongest reserved-colour conflict in the two new models.

**Proposal for Elf:** make the Hawk's eyes and wing accents matte **slate blue #3F647D**, non-emissive. It is **ΔE 58.4** from astral cyan and **62.9** from mana HUD, and at least **58.4** from every reserved colour. Keep the body graphite **#3A3D42**. This also lets its white and red telegraphs stand out.

**Boar:** #E8C35A is **ΔE 31.9** from stamina HUD **#FF9F1C**, and farther from the other reserved colours. It also repeats the Lancer's and Spider's gold. Optionally change only the Boar's eyes and small trim to non-emissive brass **#A88D52** (**ΔE 48.1** from stamina HUD), keeping its heavier silhouette distinct from the Spider. Both changes are proposals; Elf owns final art.

Audio: the Boar has a low engine growl and heavy hoofbeats; the Hawk has metallic wing beats. Keep both under the standard telegraph sounds.

### 12.10 Rig cleanup
Clean both rigs **before** authoring or retargeting animation. Neither rig is ready for direct reuse.

**Boar, 23 bones:**
- Rename mixed names such as `tripo::…` and `bone_6`, `bone_8`–`bone_11` to a consistent left/right front/rear leg scheme, matching the cleaned Bear where possible.
- `tripo::1_Left_Limb_0–2` is attached to `tripo::Root` at the rear and runs upward instead of down a leg. Keep it as a separate rear-plate or tail control if useful, or transfer its weights and remove it; do not map it to a leg.
- The legs hang partly from `tripo::Spine_1` (`bone_8` and `bone_11` chains) and partly from `tripo::Root`. Parent each leg to the appropriate spine or pelvis bone without changing its bind pose.
- Align head and leg joints, check the bumper and back-plate weights, and test both passes and the pivot. The model is 1.00 m high and 1.856 m long.

**Hawk, 33 bones:**
- Most wing and tail bones have generic names, `bone_2`–`bone_32`. Rename them as left and right wing, tail and leg chains.
- The extra three-bone chain `bone_30 → bone_31 → bone_32` runs from `tripo::Root` along one wing. Transfer its weights to the main wing chain and remove it, or reparent it under that wing, so the two chains do not tear the feathers apart.
- The FBX has **32 vertex groups for 33 bones**; confirm that the unweighted bone is the root or another non-deforming bone.
- Check the parent links of the tail and legs, which currently start under `tripo::Root`, and attach them to the body if needed. Test full wing spread, folded dive, floor landing and folded broken pose. No wing may pass through the body. The model is 1.60 m across the wings.

For both, apply transforms, correct the models' existing **+X** facing to the prefab's forward direction, set the Unity rig to **Generic**, and create a separate avatar. Add LockAnchor, hurtbox and deathblow anchors to the prefab.

### 12.11 Animation clips
All clips are in place with no root motion. **P0–P4** follow §9. Retargeted clips below are baked after cleaning the rigs and after their source clips exist.

#### Boar

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `robot_boar_idle` | REUSED-WITH-RETARGET | robot_bear_idle; lower the head slightly and slow the breathing | P1 | Bake after rig cleanup and source clip |
| `robot_boar_run` | REUSED-WITH-RETARGET | robot_dog_run; shorten the stride; use for approach | P1 | Bake after rig cleanup and source clip |
| `robot_boar_hit` | REUSED-WITH-RETARGET | robot_bear_hit; keep feet planted | P1 | Bake after rig cleanup and source clip |
| `robot_boar_recoil` | REUSED-WITH-RETARGET | robot_bear_recoil; lift the bumper on recoil | P1 | Bake after rig cleanup and source clip |
| `robot_boar_break_enter` | REUSED-WITH-RETARGET | robot_bear_break_enter; front legs buckle; keep bumper above floor | P1 | Bake after rig cleanup and source clip |
| `robot_boar_break_loop` | REUSED-WITH-RETARGET | robot_bear_break_loop; expose the neck latch | P1 | Bake after rig cleanup and source clip |
| `robot_boar_break_recover` | REUSED-WITH-RETARGET | robot_bear_break_recover; push back onto four feet | P1 | Bake after rig cleanup and source clip |
| `robot_boar_deathblow` | REUSED-WITH-RETARGET | robot_bear_deathblow; keep the cut at 0.40 s | P1 | Bake after rig cleanup and source clip |
| `robot_boar_toss` | REUSED-WITH-RETARGET | robot_dog_snap_1; replace the bite with dipping snout and lifting bumper | P2 | Bake after rig cleanup and source clip |
| `robot_boar_pass_1` | UNIQUE — new | Raise head, lower bumper, run forward, skid | P1 | Modeler authors new clip |
| `robot_boar_pass_2` | UNIQUE — new | Pivot on hind feet, return run, long skid | P1 | Modeler authors new clip |
| `robot_boar_stamp` | UNIQUE — new | Spread feet, raise back plates, stamp with all four feet | P2 | Modeler authors new clip |

#### Hawk

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `robot_hawk_hit` | REUSED-WITH-RETARGET | robot_dog_hit; copy only body and head motion; author the wing response on the copied clip | P2 | Bake after rig cleanup and source clip |
| `robot_hawk_recoil` | REUSED-WITH-RETARGET | robot_dog_recoil; copy body and head recoil; flare the wings | P2 | Bake after rig cleanup and source clip |
| `robot_hawk_break_loop` | REUSED-WITH-RETARGET | robot_dog_break_loop; copy grounded body pose; fold wings and expose the back latch | P2 | Bake after rig cleanup and source clip |
| `robot_hawk_deathblow` | REUSED-WITH-RETARGET | robot_dog_deathblow; adapt grounded body pose; keep the cut at 0.40 s and separate the wings | P1 | Bake after rig cleanup and source clip |
| `robot_hawk_hover` | UNIQUE — new | Airborne flapping hover loop | P1 | Modeler authors new clip |
| `robot_hawk_fly` | UNIQUE — new | Directional flight loop | P1 | Modeler authors new clip |
| `robot_hawk_takeoff` | UNIQUE — new | Spring from floor into flight, 30f | P1 | Modeler authors new clip |
| `robot_hawk_perched` | UNIQUE — new | Standing idle on floor or low perch | P1 | Modeler authors new clip |
| `robot_hawk_talon` | UNIQUE — new | Fold wings, dive, peel aside, land | P1 | Modeler authors new clip |
| `robot_hawk_wing_swipe` | UNIQUE — new | Open and swing right wing on the floor | P1 | Modeler authors new clip |
| `robot_hawk_stoop` | UNIQUE — new | Spread wings and hold, descend, land hard | P1 | Modeler authors new clip |
| `robot_hawk_break_enter` | UNIQUE — new | Drop from flight or collapse on floor | P1 | Modeler authors new clip |
| `robot_hawk_break_recover` | UNIQUE — new | Rise from broken pose to standing | P2 | Modeler authors new clip |

#### Hero

| Clip / Animator state | Type | Source or motion | Tier | Availability |
|---|---|---|---|---|
| `hero_deathblow_low` | SHARED — reuse | Reuse the existing low hero deathblow for both Boar and Hawk without changes | P1 | Existing clip from §9 |

| Character | Shared reuse | Reused with adaptation | New |
|---|---|---|---|
| Boar | 0 | 9 | 3 |
| Hawk | 0 | 4 | 9 |
| Hero additions | 1 | 0 | 0 |
| **v0.7.6 total** | **1** | **13** | **12** |

These clips are additional to §9. Procedural break-apart handles 0-HP death without another clip. Until clips exist, use procedural transforms on the whole model or on primitive fallbacks.

### 12.12 Open questions
1. **Closed:** both robots are in both builds. **DECIDED (REX MODE, 5:20 PM, via designer chat).**
2. **Closed:** both are introduced in the two waves of `S3-S3`, in both builds. **DECIDED (REX MODE, 5:20 PM, via designer chat).**
3. **Elf:** approve or adjust the proposed Hawk accent **#3F647D** and optional Boar accent **#A88D52**.

## 13. v0.7.8 — final-approach patrol squads

**DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** add these two squads now, in **MVP and Target**, for every pick. They are required, not a fallback. Slot mapping and placement are **PROPOSED** tuning.

| Squad ID | Wave 1 — starts 0.8 s after the player enters the arena trigger | Wave 2 — starts when every wave-1 robot is defeated | Total |
|---|---|---|---:|
| **`FINAL_P1`** | 1 Dog + 3 Strikers + 1 Gunner (5) | 1 Spider + 1 Knight + 1 Dog + 1 Gunner (4) | 9 robots, 325 HP |
| **`FINAL_P2`** | 1 Bear + 1 Dog + 2 Strikers + 1 Gunner (5) | 1 Boar + 1 Hawk + 1 Dog + 1 Striker (4) | 9 robots, 345 HP |

- **Composition limits:** at most one Bear, one Spider, one Knight, one Boar and one Hawk per squad. Together the two squads use all six new fodder types. Every one of them has already been introduced by the end of Sector 3, so no new introduction is needed.
- **Tokens:** both waves use `maxAttackers` 2 and a 30-frame gap, with one attack pool per squad across both waves. At most **2** attackers at once; at most **1** ranged attacker and at most **1** red attack, both scene-wide. A Spider Filament bolt takes a normal token and the ranged token. Each red attack takes a normal token and the red slot. No robot uses two red moves in a row. At most one token holder may be outside the camera view.
- **Travelling attacks:** only one at a time among Boar Pass, Hawk Talon dive and Crashing stoop, Dog Pounce and Low rush, and Bear Shoulder charge. The Boar holds its token across both passes. The Hawk must be visible before it receives a token.
- **Cleanup:** clearing a squad, player death and reset release all tokens and clear hostile effects. The two squads never run at the same time.
- **Death:** every robot dies at 0 HP. A posture-broken robot still offers the optional bonus deathblow.

**Slots.** Build the base robots, then apply these substitutions in `FodderRoster` for both builds. If a new robot is disabled, its slot uses the base robot; rewards remain zero either way.

| Squad | Wave | Slot ID | Base robot | Robot spawned (both builds) | Offset from spawn origin (x, z) |
|---|---:|---|---|---|---|
| `FINAL_P1` | 1 | `FINAL_P1_Striker_A` | Striker | Dog | (-4, 2) |
| `FINAL_P1` | 1 | `FINAL_P1_Striker_B` | Striker | Striker | (0, 2) |
| `FINAL_P1` | 1 | `FINAL_P1_Striker_C` | Striker | Striker | (4, 2) |
| `FINAL_P1` | 1 | `FINAL_P1_Striker_D` | Striker | Striker | (-2, 5) |
| `FINAL_P1` | 1 | `FINAL_P1_Gunner_A` | Gunner | Gunner | (6, 8) |
| `FINAL_P1` | 2 | `FINAL_P1_Gunner_B` | Gunner | Spider | (-6, 6) |
| `FINAL_P1` | 2 | `FINAL_P1_Striker_E` | Striker | Knight | (0, 4) |
| `FINAL_P1` | 2 | `FINAL_P1_Striker_F` | Striker | Dog | (4, 5) |
| `FINAL_P1` | 2 | `FINAL_P1_Gunner_C` | Gunner | Gunner | (6, 8) |
| `FINAL_P2` | 1 | `FINAL_P2_Striker_A` | Striker | Bear | (0, 2) |
| `FINAL_P2` | 1 | `FINAL_P2_Striker_B` | Striker | Dog | (-4, 2) |
| `FINAL_P2` | 1 | `FINAL_P2_Striker_C` | Striker | Striker | (4, 2) |
| `FINAL_P2` | 1 | `FINAL_P2_Striker_D` | Striker | Striker | (-2, 5) |
| `FINAL_P2` | 1 | `FINAL_P2_Gunner_A` | Gunner | Gunner | (6, 8) |
| `FINAL_P2` | 2 | `FINAL_P2_Striker_E` | Striker | Boar | (0, 6) |
| `FINAL_P2` | 2 | `FINAL_P2_Striker_F` | Striker | Hawk | (-4, 4) |
| `FINAL_P2` | 2 | `FINAL_P2_Striker_G` | Striker | Dog | (4, 3) |
| `FINAL_P2` | 2 | `FINAL_P2_Striker_H` | Striker | Striker | (2, 8) |

**Placement and triggers**

- **Deck:** extend the approach backward in `Cradle_Chamber`, for every pick and both builds. Add a flat deck **22 × 44 m**, X −11 to 11 and **Z −124 to −80**, floor top Y = 0; it joins the existing approach floor at Z −80 (`Greybox/CradleChamberBootstrap.cs:124`). Close the back at Z −124 and close the two shoulder gaps where the 22 m deck meets the existing 16 m corridor. Side walls are 8 m tall. There are no open edges and no traversal requirement.
- **Start:** the player now starts at **(0, 0.9, −120.5)**, checkpoint **`FINAL_START`**.

| Squad | Arena (entry → exit barrier) | Arena trigger centre (size 22 × 12 × 3 m) | Spawn origin |
|---|---|---|---|
| `FINAL_P1` | Z −117 → −101 (16 m) | (0, 4, −113.5) | (0, 0, −111) |
| `FINAL_P2` | Z −97 → −81 (16 m) | (0, 4, −93.5) | (0, 0, −91) |

- **Spider anchors:** two wall anchors in the `FINAL_P1` arena, at X −10.8 and +10.8, Y 2.8, Z −106 and −103 respectively, visible from its entrance.
- **Triggers:** each squad's exit barrier is closed before the fight starts, so the squad cannot be skipped. Entering the full-width arena trigger closes the entry barrier and starts wave 1 after 0.8 s. Wave 2 uses `OnWaveCleared`. Clearing wave 2 opens both barriers and records the squad as cleared. `FINAL_P2` also requires `FINAL_P1` to be cleared before it can latch.
- **Between the squads:** checkpoint **`FINAL_P_MID`** at Z −99.5, with the player respawning at (0, 0.9, −99.5). Use 22 m-wide checkpoint triggers on this deck.
- **After `FINAL_P2`:** restore **30 HP** once, capped at max HP, with no XP. Then the player walks onto the existing approach at Z −80 and continues through `FINAL_S1` → `FINAL_S2` → FINAL-RC (Miyako) → Cradle. The existing checkpoint `FINAL_APPROACH` at Z −74 stays as it is.
- **Retry:** death restarts only an uncleared squad, from `FINAL_START` or `FINAL_P_MID`. A cleared squad stays cleared and is not respawned.
- **Story:** no new cutscene. The old Miyako lines about her ward patrols are retired. The squads are patrols of the seven rival Houses.

**Rewards**

- **No XP and no scrap.** Neither squad drops scrap, and neither gives a clear bonus, on a normal 0-HP kill or on a bonus deathblow. Use `SquadDirector.SuppressScrap`, because the game credits scrap and XP together (`Flow/RunState.cs:402-408`).
- **Total unchanged: 842 XP/scrap** on every route in MVP and Target. The player enters the final approach with 727, stays at 727 after both new squads, reaches level 9 at `FINAL_S1` (781) and level 10 at `FINAL_S2` (842).
- **Hypothetical:** if these squads paid normal scrap, they would add **172** (78 + 74 from robots, plus two clear bonuses of 10), for **1,014**. This is not used.
- **Wallet and tiers unchanged:** 842 without optional caches, 937 with optional caches, 1,032 with the Sector 3 pickups too. Printer tiers cost 100 / 160 / 310 and resin caster tiers 90 / 150 / 330, 1,140 for all six. The player can still buy **5 of 6**, not all six.
- **Other combat drops:** perfect parries (+6 mana), bonus deathblows (+15 mana) and the existing ~25% refill drop stay as for other fodder. None of these is XP or scrap.

## AI tools used

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: fodder roster design, balance calculations and documentation. Add to `AI_DISCLOSURE.md` when these documents are committed. The placeholder models are already disclosed in the repository's `AI_DISCLOSURE.md` at `f716ecc`.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: updated fodder deaths to 0 HP, optional deathblows, coordinator decisions and run-time estimates for GDD v0.7.5. Add to `AI_DISCLOSURE.md` when committed.
- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: v0.7.6 Boar and Hawk roster addendum. Add to `AI_DISCLOSURE.md` when committed.

- Grok Bot (Jam Game & Boss Designer): v0.7.8 final-approach patrol squads, Jan 2, 2027.
