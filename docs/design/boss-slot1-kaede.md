# Boss #1 — Sector 1 Skybridge: Kaede, Slot 1 Substitute — Build Spec

> **Engine:** Unity URP. **Source:** GDD v0.6.4, especially §2.2, §4, §6.1, §6.4, §7.2, §8, §8.1, §9.1, §10.2 and §10.5; shared slot rules from `boss1-duelist-spec.md`; arena from `sector1-greybox-spec.md`. Checked against `claude-mode` at `132d539`. If this spec and the GDD disagree, the GDD wins.
> **Values:** new timings, damage values, staging and other implementation details in this document are **PROPOSED**. Slot stats, the red circle, the teleport distance and Foldstep Draw come from the GDD.
> **Scope:** **MVP and Target.** Kaede replaces Lian in slot 1 when the player picks Lian. Mireille is the next reserve. **Kaede has no Titan phase and no spectral blades.** Boss budget: **5.5 min**, including learning and retries, the same as Lian.
> **XP/scrap:** 1 scrap = 1 XP. Her defeat grants **80 XP/scrap**. Printer refinements are free.

## Build readiness

Checked read-only against `claude-mode` at **`9490059`**; Unity was not run. Kaede's controller and archetype asset are unchanged since the first version at `eb4072c`. **BUILD-READY** means the rules can be coded and tested now; **NEEDS ART** means the finished presentation needs art or animation; **OPEN** means a design question remains. Every difference from the current build is listed below as a **Unity fix** or a **doc fix**.

| Part | Status | Current build and next step |
|---|---|---|
| Stats | **BUILD-READY** | 2 × 300 HP, posture 100, 2.5 s break and 1.0 s armor match. Add posture regeneration, three-perfect stagger and approach movement |
| K1 Low Reed | **BUILD-READY** | Exists as the Phase 1 draw. Restore 0.60 s in Phase 2, add active frames and use the 100° arc |
| K2 Paired Draw | **NEEDS ART** | Missing. Use a new draw and resheath clip; temporary: Lian's Blade combo hits 1 and 2 |
| K3 Sidefold Draw | **BUILD-READY** | Missing front and side teleports. Reuse K1's draw once the shared teleport is built |
| K4 Held Breath | **BUILD-READY** | Red 3.5 m circle, 1.0 s startup and damage match |
| K5 Backstep Draw | **NEEDS ART** | A rear teleport exists, but its warning and cues must be corrected. Needs the destination diamond, afterimage and HUD arrow |
| K6 Patient Edge (Target) | **BUILD-READY** | Missing. Reuse the draw and hold its starting pose |
| Armor | **BUILD-READY** | The 1.0 s armor after transition or break timeout exists. No super armor |
| Phase transition | **BUILD-READY** | Both transitions exist; correct the total time to 2.67 s and reuse Lian's transition |
| Arena use | **BUILD-READY** | Add NavMesh movement and valid teleport destinations on the Skybridge |
| Gear-tear | **NEEDS ART** | `Girls/Kaede.asset` uses `sword_guard`; rewards grant double jump, `FoldstepDraw` and 80 XP/scrap. Needs the detachable sheath rig and teleport sash, and the usable Foldstep Draw attack |
| Character model | **NEEDS ART** | Current boss is a white capsule |
| Banter | **BUILD-READY** | Lines are in `Girls/Kaede.asset`. Show intro and phase-change subtitles; the gear-tear already shows its lines |
| Audio events | **BUILD-READY** | Only `OnEnemyAttackStarted` is emitted by the controller. Add the events in §10.3 |
| Art direction | **OPEN** | Elf's questions in §12 remain open; they do not block building the fight |

### Stub-replacement order for Unity

Keep `KaedeBossController` and keep K1 and K4 available throughout. After every step, finish both phases, check the gear-tear and test a retry.

1. Add Kaede to `KatanaCombatController`'s deathblow search, connect parries through `ParryResolver.OnParryResolved`, and show her telegraphs and health in `CombatHud`. Until then, a forced break has no deathblow target in that search.
2. Load `Boss/KaedeArchetype` into `KaedeBossController`, add K1 recovery and active frames, and keep K4 on its current values.
3. Correct the existing Phase 2 rear teleport before relying on it: full pre-warning, transit, rear cues and correct recovery. If the cues cannot be shown, use K1 and K4 only.
4. Add movement, posture regeneration and the three-perfect stagger.
5. Add K2 and then K3, one move at a time, followed by §5 selection weights.
6. Correct intro and transition timing, events and banter; implement Foldstep Draw.
7. Add Target K6 and the optional Phase 2 link.
8. Swap in Kaede's model, final animations, detachable gear and specific audio.

### Animation clip list — details in §9

| Kaede clip | Source | New clips |
|---|---|---:|
| Locomotion | Lian's idle, walk, run, strafe and backstep. Clip ids: `girl_shared_idle_combat`, `girl_shared_walk`, `girl_shared_walk_back`, `girl_shared_strafe_l`, `girl_shared_strafe_r`, `girl_shared_run`, `girl_shared_backstep` | 0 |
| Single draw: K1, K2a, K2c, K3, K5, K6 | New draw clip; use a longer hold for K2c, K5 and K6. Clip ids: `kaede_draw` | 1 |
| Resheath | New resheath clip. Clip ids: `kaede_resheath` | 1 |
| K2b returning draw | Prefer `kaede_draw`, retimed, with the blade kept in the right hand | 0 |
| Teleport | Lian's Dash charge crouch, then combat idle. Clip ids: `lian_charge_start`, `girl_shared_idle_combat` | 0 |
| K4 red area slash | Lian's low spinning sweep, retimed to Kaede's 1.0 s warning. Clip ids: `lian_glaive_low_sweep` | 0 |
| Intro and phase transition | Shared clips plus the resheath clip. Clip ids: `girl_shared_intro_salute`, `girl_shared_phase_transition`, `kaede_resheath` | 0 |
| Reactions, break, deathblow, defeat | Shared Duelist clips. Clip ids: `girl_shared_parry_recoil`, `girl_shared_hitreact_light`, `girl_shared_stagger`, `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover`, `girl_shared_deathblow_victim`, `girl_shared_deathblow_victim_final`, `girl_shared_defeat_kneel`, `girl_shared_defeat_loop` | 0 |
| Hero Foldstep Draw | Hero's existing draw animation. Clip ids: `hero_ability_foldstep`, counted under Hero | 0 |
| **MVP total** | | **2** |
| Target additions | Reverse draw, spinning area slash, rear-arrival pose, bow/sheathing pose. Clip ids: `kaede_reverse_draw`, `kaede_spin_slash`, `kaede_rear_arrival`, `kaede_bow` | 4 |

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

### Differences between the current code and this spec

**Timing units:** `BossHitData` stores whole frames at 60 FPS and converts them with `StartupSeconds()`. `KaedeBossController` ignores that asset and stores seconds directly. Converted values agree for K1 in Phase 1 (36f = 0.60 s), K4 (60f = 1.0 s) and K5's attack after arrival (54f = 0.90 s). Using seconds is not itself a mismatch; the controller should read the asset so there is one source. No value was stored in the wrong unit.

| Area | Code at `9490059` | This spec | Resolution |
|---|---|---|---|
| Deathblow | `KatanaCombatController` does not include `KaedeBossController` when choosing a deathblow target | Only deathblows remove segments | **Unity fix** |
| Attack list | Only Draw, Circle and Phase 2 Rear | K1–K5, plus Target K6 | **Unity fix:** add K2, K3 and K6 |
| K1 Phase 2 | Startup 0.50 s | 36f (0.60 s) in both phases | **Unity fix** |
| Hit resolution | Instant circle hit at startup's end; no active window and no forward step; then 0.85 s recovery for every white hit | 6f active windows, shaped arcs, forward steps where listed; recovery K1 0.80 s, K5 1.00 s | **Unity fix** |
| Rear attack K5 | 12 damage / 20 posture, like K1 | 14 damage / 22 posture, matching K5 in the asset | **Unity fix:** use K5's damage and its separate parry posture |
| Teleport tells | Rear only: 0.40 s small indigo cube behind the player, then an immediate jump. No transit or departure afterimage. The destination is recalculated at arrival, 2.4 m behind the player; the cube is 1.6 m behind | 0.40 s pre-warning + 0.25 s transit, destination locked from the first frame, 2.2 m preferred distance, diamond, afterimage, double click and "Behind" HUD arrow. Rear impact at 1.55 s; code reaches it at 1.30 s | **Unity fix** |
| Other teleports | No front or side teleport, cooldown, repeat limit or NavMesh validation | §4.1 | **Unity fix** |
| Archetype asset | `Resources/Boss/KaedeArchetype.asset` exists with three moves: K1, K4 and K5. Their frame values match. `aiWeights` is empty, and no script loads the asset | All six moves and AI weights | **Unity fix:** add missing moves and weights and load the asset |
| Move id | K1's move id in that asset is `sword_guard`, which is also Kaede's gear id | K1–K6 | **Unity fix:** rename the move to `low_reed` (**PROPOSED**). Do not rename the gear |
| Gear-tear | `Girls/Kaede.asset` has `gearId = sword_guard`. `Sector1Flow` starts the gear-tear for `G5`; it grants double jump, `FoldstepDraw` and 80 XP/scrap | Keep `sword_guard` and the display name "Sheath Rig and Teleport Sash" | Matches. Keep the id |
| Foldstep Draw | `RunState.GrantSignature()` stores the ability name; no usable Foldstep Draw attack was found | Usable hero ability | **Unity fix** |
| Events | Controller emits only `CombatEvents.OnEnemyAttackStarted(gameObject, 1, telegraph)`. No `OnEnemyAttackActive`, `OnKaedeTeleport`, `OnKaedeSheathed` or `OnKaedeBanter`. `NotifyParried()` exists, but nothing in the current scripts calls Kaede's parry handler | Unique id per hit, active and teleport events, parry posture through `ParryResolver` (§10.3) | **Unity fix** |
| HUD | `CombatHud` shows telegraphs for test dummies and Duelist, Conductor and Heptarch bosses only | White and red warnings for every hit | **Unity fix** |
| Fairness floor | White draws: 0.60 s, 0.50 s and 0.90 s. Red circle: 1.0 s | White ≥ 0.33 s (20f), red ≥ 0.80 s (48f) | The durations pass in both code and this spec; shortest doc attack is 21f (K2b Phase 2). Keep the full warnings. The missing rear cues are a separate **Unity fix** |
| Movement and posture | Kaede turns and teleports but never walks. No posture regeneration and no three-perfect stagger. Phase 2 neutral interval is 0.80 s | §2, §5 and §6; Phase 2 neutral 0.50 s | **Unity fix** |
| Intro and transition | Every intro lasts 2.67 s. Transition lasts 1.2 s after the deathblow, about 2.1 s total | First intro 5.33 s; retry 2.67 s; transition 2.67 s total | **Unity fix** |
| Spawning | If a `DuelistBossController` already exists, `GreyboxArenaBootstrap.EnsureDuelist()` reconfigures it as Lian before checking the lineup | Read the saved lineup | **Unity fix:** check the lineup first |
| Controller design | Separate `KaedeBossController`, already connected to spawning, retry, camera, death screen and `Sector1Flow` | §10.1 previously proposed extending `DuelistBossController` or adding a component, and called the archetype new | **Doc fix, applied:** keep and extend the existing controller, because replacing a working controller and its connections would add risk without improving the fight |
| Gear event order | At 1.30 s, `GearTearSequence` emits ability events, then scrap intake, then `OnBossGearAcquired` and `OnBossRewardsGranted` | §7.3 lists gear acquired, rewards, abilities, then scrap | **Doc fix, deferred:** aligning the docs to the existing shared sequence would be simpler, but GDD §2.2 owns this order. Align the GDD and all boss specs together in a later pass; the rewards themselves match |

## 1. Modular framework

| Layer | Data | What it holds for Kaede |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 1 | HP, segments, posture, XP/scrap, slot double-jump reward |
| Fighting style | Separate `BossArchetypeData` → `BossMoveData[]` for Kaede | Kaede iaido attacks, teleports, timing, hitboxes, damage, AI and telegraph colours |
| Girl presentation | `GirlData` → Kaede (`G5`) | Model, curved blade, sheath rig, teleport sash, palette, cosmetic VFX/audio, portraits and banter |

- Spawn the saved lineup's Sector 1 boss: **Lian → Kaede → Mireille**, skipping the picked girl. In the standard run, Kaede fights here when **Lian is picked**. In the optional all-girls route (Option A), use the same fight for Kaede. Retries and reloads keep the same girl.
- Build on `DuelistBossController` and reuse the shared HP, posture, parry, break, deathblow, retry and gear-tear systems. Kaede has her own moveset; do not copy it over Lian's asset.
- Presentation data cannot change timings, hitboxes, damage or telegraph colours. Kaede's different timings belong to her own `BossArchetypeData`.
- Kaede is a clearly adult original woman, about **35 years old (PROPOSED)**, on the shared adult humanoid rig. She is a **calm, stoic, polite iaido swordswoman**. She fights with **quick draws from her own sheath and teleport dashes**, standing still between attacks rather than pressing forward continuously.
- **No spectral blades, projected slashes, floating swords, delayed echoes or clones.** An afterimage is a harmless fading silhouette left where she departed; it never attacks or moves.
- Original design only; inspiration references stay internal. Livestream-safe throughout; no gore. Damage and shutdown show sparks, broken mechanical parts and dimming lights.

### 1.1 Kaede presentation

| Field | Kaede (G5) |
|---|---|
| Weapon | One long curved blade, drawn by her right hand from a physical sheath at her **left hip**. She returns it to the sheath after every cut, including between hits of a string |
| Mechanical gear | A rigid **sheath rig** with a locking mount, coupled to a **teleport sash**: a wide, articulated band of segmented metal plates and teleport cells around her waist. The sash hangs at a slight diagonal on the left. Grips are hard mechanical parts (**PROPOSED**) |
| Sockets | Existing `SignatureGear` on the sheath-rig connector; the sash and sheath rig are one detachable assembly under that root |
| Palette | White and indigo (GDD §6.1). Proposed: matte ivory `#D8D6CC` and indigo `#343A78`. Keep clothing matte so pure white warning light remains distinct |
| Look | Straight dark hair and split-tail coat (GDD §6.1), with the left side kept clear of her sheath. Her full-coverage opaque plug suit remains underneath |
| VFX | Indigo whole-body afterimages and small indigo diamond markers for teleports. A brief indigo trail follows her physical blade only during the cut and disappears within 0.10 s. Only telegraphs use **white `#FFFFFF`** and **red `#E0402F`** |
| Audio | Sheath click, fast draw ring, teleport whoosh with a short air snap, delayed slash release (GDD §6.6) |
| Label | **Kaede — Sector 1**; gear label **"Salvaged from Kaede"** |

### 1.2 Fixed boss assignment

| Girl | Role | Reward |
|---|---|---|
| **Lian** | Default slot 1 boss | Double jump + Command Sweep |
| **Kaede** | Replaces Lian if Lian is picked | Double jump + **Foldstep Draw** |
| **Mireille** | Next reserve | Double jump + Second Step |

All three share the Skybridge arena, Sector 1 stats and retry rules. Do not build a second copy of this arena for Kaede. Until Kaede is ready, use the interim substitute fallback in `parallel-work-breakdown.md`.

### 1.3 How Kaede differs from Lian

| Aspect | Lian | Kaede |
|---|---|---|
| Character | Proud, formal general | Calm, stoic and polite; speaks briefly |
| Weapon and stance | Crescent glaive, kept in both hands | Curved blade that returns to its sheath after each cut |
| Movement | Walks and runs into range; red charge crosses up to 10 m | Mostly frontal pressure gives way to marked teleports of up to 6 m; Phase 2 adds a telegraphed rear attack |
| White attacks | Wide glaive sweeps and spins; thrust flurry in Phase 2 | Narrower draw cuts, 90–120° and up to 3.0 m; the click of resheathing starts the next hit |
| Red attacks | Charge and low sweep, which can be jumped; leaping overhead in Phase 2 | One stationary delayed circle, 1.0 s, 3.5 m radius; must leave the area or use dodge i-frames |
| Player lesson | Parry a long weapon's wide combinations and learn jump counters | Reorient after a teleport, parry each draw, then punish the moment she resheathes |
| Stolen ability | Command Sweep | Foldstep Draw |

Both teach parrying and dodge decisions as the first boss. Shared stats, tempo and cinematics stay identical.

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **2** |
| HP per segment | **300** in both MVP and Target, 600 total. A deathblow removes whatever remains in the current segment |
| Posture max | **100** in both phases; fills toward a break |
| Posture regen | **6/s**, after **3.0 s** without gaining posture |
| Low-HP regen | **3/s** while current segment HP is **below 30%**, i.e. below **90 HP**. At exactly 90 HP, still 6/s |
| Regen paused | For 3.0 s after any posture gain; never during break, stagger, Intro, transition, deathblow, player death or after a final deathblow |
| Phase 2 | No posture multiplier, matching Lian. Move damage stays the same |
| Posture break | **2.5 s**; timeout resets posture to 0 and grants 1.0 s armor |
| Forced break | At 0 HP: clamp HP at 0, cancel the attack and wait for a deathblow. The prompt never expires |
| Movement speed | Strafe/walk **3.0 m/s**, approach run **6.5 m/s**, turn rate **540°/s**, plus the teleports in §4.1 |
| Armor | **1.0 s** after a phase transition or normal-break timeout. No flinch, no three-perfect stagger and no posture gain during armor; HP damage still applies, and reaching 0 HP still forces a break. No super armor |

Kaede cannot be killed by HP damage, abilities or falls; **only a deathblow on segment 2 ends the fight**.

### Player posture by defense result

| Defense | Player HP | Player posture | Boss posture |
|---|---|---|---|
| Perfect parry | 0; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 |
| Red attack, any parry or guard | Full damage if connected; guard ends | 100% of attack posture | 0 |
| Successful dodge | 0 | 0 | 0 |

Player base stats remain 100 HP and 100 posture, plus level gains. Player posture recovers at 15/s after 1.5 s. A player posture break staggers for 1.2 s; the existing +25% vulnerability applies. MVP does not require Focus. Keep fractional posture values.

### Player damage reference (GDD)

| Player move | HP damage | Posture damage |
|---|---|---:|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy — Rising Cut | 25 | 30 |
| Reversed Tide quick draw | 20 | 22 |
| Dash strike, level 2 | 12 | 10 |
| Light 4, level 3 | 16 | 14 |
| Charged heavy, level 4 | 35 | 40 |

### Progression and reach

- On the main path the hero reaches slot 1 at **138 XP/scrap, level 3**, in both MVP and Target. The first friends playtest build may reach this fight with only the starter kit.
- The hero has **no double jump, no air attacks, no wall run and no stolen abilities** during this fight. **Both phases must be beatable with the starter kit alone:** single jump, light and heavy strings, Reversed Tide, dodge dash, parry, guard and deathblow. Kaede's AI never checks the player's level.
- Kaede always fights on the floor. Every recovery leaves her within reach after a short run: light attacks reach 2.2 m, heavy 2.5 m and Reversed Tide 3.0 m.
- Four perfect parries on 20-posture cuts break a fresh meter: 30 → 60 → 90, with a 1.5 s stagger on the third consecutive perfect parry, → 100. Five normal parries do the same.

## 3. Timing and parry rules

- **60 gameplay frames = 1 s.** Use scaled gameplay time for attacks. Hit-stop: light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s; see `player-controller-tuning.md` §7.5.
- Each hit runs **Startup → Active → Recovery**. The next hit of a combo starts immediately after the previous active frames. Each hit damages the player at most once.
- **Perfect parry:** 0–0.10 s. **Normal parry:** >0.10–0.20 s. **Guard:** holding beyond 0.20 s. Parry and guard cover a **140° frontal arc**. Pressing Parry turns the hero up to 45° toward the locked target. Repeated presses use the shared spam penalty in GDD §4.2.
- **Aerial parry is disabled in MVP.** Every attack is designed for a grounded player.
- **Telegraphs (GDD §8 and §9.1):** white **`#FFFFFF`** = parryable; red **`#E0402F`** = unparryable. Purple `#8E5BD8` is interaction only.
- **Music:** Sector 1 and this fight stay at **180 BPM, 4/4**: one beat = 1/3 s, one bar = 4/3 s. Intro, retry and phase transition use Lian's exact timing. Attack starts are chosen by the AI and are not locked to the beat. If music is unavailable or not yet produced, run the same timers on the pause-aware game clock.

### 3.1 Attack warnings

- **Fairness floor:** every white hit has at least **20f (0.333 s, usually written 0.33 s)** of visible and audible warning; every red hit has at least **48f (0.80 s)**. This applies to combo follow-ups, linked moves, anti-turtle attacks and both phases. Kaede's actual minimums are **0.35 s white** and **1.00 s red**.
- After a teleport, measure the white startup **from her arrival**, when she is fully visible. Teleport tells do not count toward the attack's startup.
- On startup frame 0 of each hit, fire `OnEnemyAttackStarted` and the design-level `OnTelegraphStarted`. Turn her blade, sheath mouth and a floor marker to the warning colour immediately, with no blending. White uses a diamond and `telegraph_white`; red uses a triangle and `telegraph_red`. Keep the warning until the active frames end or the attack is interrupted.
- Fire `OnTelegraphFlash` **12f (0.20 s)** before impact.
- The red circle appears fixed at startup frame 0. An inner fill reaches the outer edge at impact, so the player can read the delay. Kaede does not move, track or teleport until the attack ends.
- Show an edge-of-screen indicator whenever she is off-screen. Keep warning audio un-ducked.
- Clear telegraphs on break, stagger, player death or reset. Never change an attack's colour and never use a fake telegraph.

## 4. Shared attack table

Times are seconds (and frames). For teleported attacks, this table starts when Kaede arrives; add the teleport time from §4.1 before it. Posture values are the same in both phases.

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | HP damage | Posture damage | Counterplay | Range | Combo follow-up |
|---|---|---|---|---|---|---|---|---|
| **K1 Low Reed** — single horizontal draw | 1, 2 | **White `#FFFFFF`**. Thumb presses the sheath mouth; she lowers her right shoulder. | S: 36f (0.6 s)<br>A: 6f (0.1 s)<br>R: 48f (0.8 s) | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Parry, guard, or dodge | Step 0.6 m; 100° arc, 3.0 m | End |
| **K2a Paired Draw 1** — left-to-right draw | 1, 2 | **White `#FFFFFF`**. Crouches slightly; right hand closes on the hilt. | S: 33f (0.55 s)<br>A: 6f (0.1 s)<br>R: — | 10 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** perfect 24; normal 16; guard/hit 0 | Parry | Step 0.5 m; 90° arc, 2.8 m | K2b |
| **K2b Paired Draw 2** — returning draw | 1 | **White `#FFFFFF`**. Resheathes and pivots; second white cue. | S: 24f (0.4 s)<br>A: 6f (0.1 s)<br>R: 48f (0.8 s) | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Parry again with a fresh press | Step 0.5 m; 120° arc, 3.0 m | End |
| **K2b Paired Draw 2** — returning draw | 2 | **White `#FFFFFF`**. Same as Phase 1. | S: 21f (0.35 s)<br>A: 6f (0.1 s)<br>R: — | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Parry again with a fresh press | Step 0.5 m; 120° arc, 3.0 m | K2c |
| **K2c Paired Draw 3** — held diagonal draw | 2 | **White `#FFFFFF`**. Resheathes, holds with the sash lowered, then draws upward. | S: 39f (0.65 s)<br>A: 6f (0.1 s)<br>R: 54f (0.9 s) | 14 | **Player:** perfect 0; normal 5.5; guard 13.2; hit 22<br>**Boss:** perfect 33; normal 22; guard/hit 0 | Wait for the flash, then parry | Step 0.8 m; 110° arc, 3.0 m | End |
| **K3 Sidefold Draw** — front or side teleport into a draw | 1 | **White `#FFFFFF`**. Starts after arrival (§4.1); she squares her hips and draws. | S: 42f (0.7 s)<br>A: 6f (0.1 s)<br>R: 51f (0.85 s) | 14 | **Player:** perfect 0; normal 5.5; guard 13.2; hit 22<br>**Boss:** perfect 33; normal 22; guard/hit 0 | Parry, guard, or dodge sideways | No step; 100° arc, 3.0 m | End |
| **K3 Sidefold Draw** — front or side teleport | 2 | **White `#FFFFFF`**. Same as Phase 1. | S: 36f (0.6 s)<br>A: 6f (0.1 s)<br>R: 51f (0.85 s) | 14 | **Player:** perfect 0; normal 5.5; guard 13.2; hit 22<br>**Boss:** perfect 33; normal 22; guard/hit 0 | Parry, guard, or dodge sideways | No step; 100° arc, 3.0 m | End |
| **K4 Held Breath** — delayed area slash | 1, 2 | **Red `#E0402F`**. She sheathes and stands perfectly still; a red circle forms around her and fills over 1.0 s. | S: 60f (1 s)<br>A: 6f (0.1 s)<br>R: 66f (1.1 s) | 22 | **Player:** hit 30<br>**Boss:** 0 | Run or dodge out of the circle; a timely dodge through the hit also works | 360°, fixed radius **3.5 m** (GDD), height 0–3.0 m | End |
| **K5 Backstep Draw** — rear teleport into a draw | 2 | **White `#FFFFFF`**. Rear cues (§4.1); after arrival she holds a low stance and draws. | S: 54f (0.9 s)<br>A: 6f (0.1 s)<br>R: 60f (1 s) | 14 | **Player:** perfect 0; normal 5.5; guard 13.2; hit 22<br>**Boss:** perfect 33; normal 22; guard/hit 0 | Turn toward her and parry, or dodge | No step; 100° arc, 3.0 m | End |
| **K6 Patient Edge** — delayed single draw (**Target**) | 2 | **White `#FFFFFF`**. White from the first frame; she draws only partway, holds, then completes the cut. | S: 51f (0.85 s)<br>A: 6f (0.1 s)<br>R: 54f (0.9 s) | 16 | **Player:** perfect 0; normal 6; guard 14.4; hit 24<br>**Boss:** perfect 36; normal 24; guard/hit 0 | Do not parry on the first cue; wait for the flash | Step 0.6 m; 110° arc, 3.0 m | End |

- White hitboxes are **0–2.0 m** high, or **0–2.4 m** for K2c. A single jump is not a reliable counter; parry or dodge.
- K4 keeps the GDD's **radius 3.5 m** and **1.0 s** delay. Its 3.0 m height means the hero's 2.2 m single jump cannot clear it.
- K4 escape check: the hero runs at 8 m/s. A player standing 0.7 m from Kaede needs to cover about 3.15 m to clear the circle with a 0.35 m capsule, which takes about **0.49 s**; a 5 m dodge takes **0.18 s**. Before starting K4, require at least one escape path from the player's position that clears the circle in under **0.80 s** of running without crossing Kaede or the boundary. If none exists, choose another move.
- Impact gaps inside K2: **30f (0.50 s)** from hit 1 to hit 2 in Phase 1, **27f (0.45 s)** in Phase 2, and **45f (0.75 s)** from hit 2 to hit 3. All exceed the 0.30 s parry-spam threshold when the player parries close to each impact.

### 4.1 Teleport rules

GDD §6.4: Kaede vanishes and reappears **up to 6 m away in 0.25 s**, with no hitbox, to reposition before a draw. The visible warning below comes before those 0.25 s.

| Teleport | Phase | Visible pre-warning | Transit | Following attack |
|---|---|---|---|---|
| Front or side | 1 | **0.40 s** | **0.25 s** | K3, **0.70 s** white startup |
| Front or side | 2 | **0.30 s** | **0.25 s** | K3, **0.60 s** white startup |
| Rear | 2 only | **0.40 s**, with rear cues | **0.25 s** | K5, **0.90 s** white startup |

**Timeline, from the first pre-warning frame:**
1. **Select and lock the destination.** Show the destination immediately as an indigo diamond outline on the floor with a small downward chevron. It has no triangle, no white or red colour and no fill, and it never moves after this frame.
2. **Pre-warning.** Kaede remains fully visible and returns her blade to the sheath. Play one sheath click and light the indigo cells on her sash. For a rear teleport, play the distinct **double click**, two sharp clicks **0.10 s** apart, and immediately show the rear indicator.
3. **Transit, 0.25 s.** She fades out over the first **0.10 s**, leaving an indigo **whole-body afterimage** at the departure point, and fades in over the last **0.05 s** at the destination. Play the teleport whoosh. Transfer her root at **0.10 s** into the transit. The afterimage fades completely **0.50 s** after departure.
4. **Arrival.** Play a short air snap. Kaede is fully visible and grounded. Only now start the attack's full white warning. Rear total from first cue to impact: **0.40 + 0.25 + 0.90 = 1.55 s**.

**Placement:**
- **Maximum distance is 6.0 m**, measured horizontally from Kaede's departure root to her arrival root. Validate the destination again at transfer. If the player now occupies it, cancel the teleport, restore Kaede visibly at her departure point and return to neutral; she may choose another move after the neutral interval.
- Every destination must be on the main floor NavMesh, **within 10.5 m of the arena centre**, with a clear capsule and no overlap with the player.
- Prefer a point **2.2 m** from the player. Front candidates are at 0°, ±30° from the player's facing; side candidates are at ±60°, still within the player's 140° frontal arc. Choose a valid candidate with a preference for alternating sides, then for the point nearer the arena centre.
- **Rear** means any destination outside the player's current 140° frontal arc. K5 tries 180°, then ±150°. Treat a destination as rear, too, if it is outside the camera view or closer than 2.0 m to the camera. Reject candidates within 1.5 m of the camera.
- If no attack-position candidate is within 6 m, perform one **approach teleport**: move at most 6 m straight toward the player, stopping at least 2.2 m away, to a valid floor point. If the result would be behind the player, apply all rear cues and extend the pre-warning to 0.40 s; in Phase 1, do not use that route and run instead. On arrival, use K3 if the player is within 2.8 m and Kaede is in front, K5 if she is behind and it is Phase 2, or run into range without attacking. An approach teleport counts against the same limits.
- **The player may turn during the teleport.** Check again at arrival. If the player has turned away so that a front or side destination is now behind them, or if the player moved and Kaede is off-screen, play the rear double click, show the rear indicator and start a **0.90 s** white startup before the cut. This conversion does not count as a second K5 for the cooldown, but it still follows the same cue rules.
- **Rear cues are mandatory.** Every rear arrival uses all of: the double sheath click, the departure afterimage, the destination diamond, and a HUD arrow on the screen edge pointing toward the destination with a short label **"Behind"** (default bottom-centre for a direct rear arrival). Add the optional sound caption **"[Double click: Kaede behind you]"**. The arrow stays until the attack ends. Play the double click mostly as a centred warning so mono audio and either stereo channel still carry it.
- Never arrive behind the player without these cues. If the HUD or cue cannot be shown, use a front destination.

**Restrictions:**
- A teleport has **no damage hitbox and no contact damage**. The afterimage has no collision and deals no damage.
- Kaede is fully vulnerable during the pre-warning and after arrival. She is not targetable only during the short hidden part of the transit, **0.15 s**. Her lock-on target remains the same boss throughout. Do not use a teleport as a dodge: she never starts one in reaction to a player attack.
- A posture break or forced break during transit restores her immediately at her current logical root, visible and grounded, and clears the teleport.
- Teleport cooldown, measured from arrival: **Phase 1: 4.0 s; Phase 2: 2.5 s**. One teleport per move.
- **Phase 1:** no rear teleports, and never two teleport-led moves in a row.
- **Phase 2:** at most two teleport-led moves in a row; never two rear teleports in a row. K5 cooldown is **6.0 s**.
- No teleport during recovery, recoil, stagger, break, deathblow, phase transition, defeat or the red attack.

### 4.2 Tracking and movement during attacks

- During the first hit's startup, Kaede turns toward the player until the last **12f (0.20 s)**, then locks direction.
- K2 follow-ups turn up to **45°** per hit and lock for the final **6f (0.10 s)**.
- K4 is fixed from its first frame.
- Forward steps happen during the active frames and stop **1.0 m** before the player or at the arena boundary.
- If the player moves out of range, Kaede still completes the cut and its recovery. She does not retarget with a new teleport.

### 4.3 Perfect-parry recoil inside combos

Use Lian's rules from `boss1-duelist-spec.md` §4.
- **Non-final hit:** close the hitbox immediately. Play the 0.4 s recoil on an upper-body layer while the next hit starts on schedule.
- **Final or single hit:** recoil for 0.4 s as the first part of recovery; total recovery does not change.
- **Third consecutive perfect parry:** overrides both and causes the stagger in §6.2.

### 4.4 Posture damage matrix — player and Kaede

The blade table and player-attack values in `boss1-duelist-spec.md` §4.1 apply unchanged: each player hit adds the posture listed in §2 above. Kaede does not block. The per-attack defense values are in §4 of this document. Normal contact events remain the single source for posture and audio.

## 5. AI behavior

### 5.1 Spacing

Measure horizontal distance between character roots.

| Band | Distance | Behavior |
|---|---|---|
| Close | 0–1.5 m | Attack normally, or backstep during neutral |
| Preferred | 1.5–3.0 m | Stand mostly still, with slow steps; choose attacks |
| Mid | 3.0–6.0 m | Walk in or use a teleport |
| Far | 6.0 m+ | Teleport closer or run |

- Neutral interval before each attack: **Phase 1: 48f (0.80 s); Phase 2: 30f (0.50 s)**. A teleport's pre-warning starts after this interval. If no attack is valid, reposition and recheck every 10f.
- Kaede turns to face the player during neutral. Within 2 m of the arena edge, step toward the centre.
- **Phase 1 opener:** K1 Low Reed if the player is within 3.0 m; otherwise walk into range. This gives a readable standing white attack.
- **Phase 2 opener:** K2 Paired Draw, walking into range if needed. The **second Phase 2 move** is K5 if a valid rear destination exists; otherwise run toward the centre and use K5 at the next selection point.
- Kaede summons no adds.

### 5.2 Selection weights and cooldowns

Filter out moves that are on cooldown, out of range, unavailable in the current phase or blocked by teleport rules, then roll. Cooldown starts when the move ends or is interrupted.

| Move | Selection range | Phase 1 weight | Phase 2 weight | Cooldown |
|---|---|---:|---:|---|
| K1 Low Reed | 0–3.2 m | 35 | 20 | 1.0 s |
| K2 Paired Draw | 0–3.0 m | 30 | 30 | Phase 1: 1.5 s; Phase 2: 1.0 s |
| K3 Sidefold Draw | 2.0–8.2 m, plus approach teleports beyond | 25 | 20 | Shared teleport cooldown |
| K4 Held Breath | 0–3.0 m | 20 | 20 | 5.0 s |
| K5 Backstep Draw | 0–8.0 m, valid rear point within 6 m of Kaede | 0 | 20 | 6.0 s |
| K6 Patient Edge (**Target**) | 0–3.2 m | 0 | 15 | 4.0 s |

- Do not use the same move more than twice in a row unless it is the only valid move. Never use two red attacks in a row; put at least one white move between them.
- Use a combat RNG separate from the lineup RNG.
- The first teleport of the fight is always a Phase 1 front or side K3. If Kaede has not teleported after three completed Phase 1 moves, choose K3 at the next valid selection point.

### 5.3 Linking moves in Phase 2

- **MVP:** no links. Every move plays its full recovery.
- **Target:** after K2c, if the player did not perfect-parry it, roll **25%** to link into K4 only if the player is within 3.0 m and K4 is valid. After **0.20 s** of recovery, start K4 with its full **1.0 s** red warning. Otherwise finish recovery.
- No link starts another link. A perfect parry on the final hit, any stagger or any break cancels the link.

### 5.4 Punish windows

| Opportunity | Safe punish time |
|---|---|
| K1 Low Reed | 0.80 s |
| K2 Paired Draw | Phase 1: 0.80 s; Phase 2: 0.90 s, unless linked |
| K3 Sidefold Draw | 0.85 s |
| K4 Held Breath | **1.10 s**, longest recovery |
| K5 Backstep Draw | 1.00 s |
| K6 Patient Edge | 0.90 s |
| Three-perfect stagger | 1.50 s |
| Posture break | 2.50 s; deathblow available |
| Forced break | Until deathblow |

Player attacks do **not** interrupt an active boss move or its recovery unless they cause a posture break or HP 0. Show a small additive flinch. Kaede recovers by returning the blade to its sheath; the final click marks the end of recovery.

### 5.5 Anti-turtle

- **Guarding:** if the player holds guard continuously for **1.5 s** and is within 6 m, queue K4 if within 3.0 m. If farther away, walk into range or use a front teleport that ends in K3.
- **Passive distancing:** if the player stays beyond 8 m for **3.0 s**, queue a front teleport or approach teleport, or run toward the player if teleport is unavailable.
- Anti-turtle never interrupts a current move or a punish, stagger or break window. It takes priority at the next selection point. Cooldown **6.0 s**; it may bypass K4's own cooldown but not teleport limits, alternating colours or escape checks. Always show the full warning.

## 6. Phases and stagger

### 6.1 Phase trigger

The fight starts in Phase 1 with K1, K2 (two hits), K3 and K4. **Phase 2 starts only when a deathblow removes segment 1**, from either a posture break or 0 HP. Reaching 0 HP alone does not change phase.

**Phase 2 escalation:**

| Element | Phase 1 | Phase 2 |
|---|---|---|
| Paired Draw | 2 hits; second startup 0.40 s | 3 hits; second startup 0.35 s; third is a 0.65 s held draw |
| Teleport destinations | Front and side only | Front, side and cued rear |
| Teleport pre-warning, front/side | 0.40 s | 0.30 s; rear stays 0.40 s |
| K3 startup | 0.70 s | 0.60 s |
| Teleport cooldown | 4.0 s | 2.5 s |
| Neutral interval | 0.80 s | 0.50 s |
| Target additions | — | K6 Patient Edge and the optional K2 → K4 link |
| VFX | Single faint indigo afterimage | Brighter indigo sash cells and a slightly stronger indigo afterimage; still one harmless silhouette |

Damage, posture values, parry windows and the red attack's 1.0 s delay and 3.5 m radius stay the same. **No Titan growth, giant punch, size change, spectral blades or adds.**

### 6.2 Three perfect parries in a row

- Three consecutive perfect parries cause a **1.5 s** stagger.
- Count across moves. A normal parry, guard or received hit resets the count. A dodge or miss leaves it unchanged. Reset on stagger, break, phase change and retry.
- Apply posture first; a break overrides stagger. During armor, perfect parries protect the player and give Focus but do not add to the count.
- A stagger cancels remaining hits, teleports and markers. Restore Kaede visibly if needed. Stagger alone does not allow a deathblow.

### 6.3 Phase transition event

Use Lian's exact **180 BPM** timing. Store exact fractions: **2.67 s = 8/3 s (160f, 2 bars)**.

| Item | Behavior |
|---|---|
| Duration | **2.67 s total**, from the **start of the non-final deathblow** to the start of Phase 2 |
| Clock | Deathblow animation and lock: **0–0.90 s**, impact at **0.40 s**. The 0.12 s hit-stop is absorbed into the remaining transition, which lasts about **1.65 s** (1.77 s without hit-stop). Use the pause-aware music clock |
| Action | Kaede hops back **2.5 m** toward the arena centre, sheathes her blade and presses the sheath into its mount with one click. The sash cells brighten. No teleport is needed |
| Invulnerability | Both fighters are invulnerable for the whole 2.67 s. No boss hitboxes. The player can move but cannot attack |
| Banter | `phaseChange`: **"A fine blade. Now show me more."** |
| Arena | No new hazards or geometry. Perimeter lights switch to the same brighter pulse as Lian's fight |
| Reset | Posture 0; segment 2 filled to **300 HP**; perfect-parry counter 0; cooldowns and teleport counters cleared |
| End | At **2.67 s**, fire `OnPhaseChanged`, start Phase 2 music and **1.0 s armor**, ending at **3.67 s**. Reuse Lian's transition music scheduling |

## 7. Intro, deathblow and defeat

### 7.1 Intro

1. The player crosses the boss gate; activate **CP2**, close the gate, disable squad combat and initialize from the saved lineup.
2. Place the fighters **8 m apart** on Lian's markers. Arena centre is **(0, −26, 660)**. Proposed matching placement: player **(0, −26, 652)**, Kaede at centre **(0, −26, 660)**; if the scene's existing markers differ, use Lian's existing markers.
3. On the first encounter, fade Sector 1 music out until its next downbeat (at most 1.33 s, outside the intro), then start the shared intro.
4. **First intro: 5.33 s (exactly 16/3 s, 320f, 4 bars).**
   - **0–2.67 s:** Kaede takes a few slow steps forward, hands resting on her sheathed blade.
   - **2.67 s:** `OnBossNameplate`, **Kaede — Sector 1**.
   - **2.67–5.33 s:** she gives a small standing bow and settles into her draw stance.
   - Play `bossIntro`: **"I will stand between you and {chosen}. Please draw."** Let the subtitle continue over gameplay if needed.
5. Blend to the lock-on camera over the last **0.40 s**. At the end, start Phase 1 music and combat, with both fighters facing each other.
6. The first intro is skippable only after the first viewing. **Retry intro: 2.67 s (160f, 2 bars)**, nameplate at start, no repeated line, skippable after **0.50 s**. A skip starts combat once.
7. On an **instant retry** from the death screen, skip the already viewed retry intro and start combat **0.30 s** after re-entering, following GDD §4.8.
8. Both fighters are invulnerable during the intro. Pausing pauses music and Timeline together.

### 7.2 Break and deathblow

1. **Posture break:** at 100 posture with HP remaining, cancel all attacks and teleport markers. Kaede drops to one knee for **2.5 s**. If the player does not use a deathblow, she recovers, posture resets and she gains 1.0 s armor.
2. **Forced break:** at 0 HP, clamp HP, cancel everything and wait until deathblow. Damage during a normal break that reaches 0 HP converts it to a forced break.
3. Deathblow ranges: normal break **2.2 m**; forced break dashes from within **6.0 m**, with a marker pointing to her beyond that range.
4. Only a fresh **E / RB / R1** press starts the deathblow. Duration **0.90 s**: approach **0–0.12 s**, impact at **0.40 s (24f)** through `OnDeathblowImpact`, unlock at **0.90 s**. Reuse the shared hero deathblow. The cut strikes the outer lock of her sheath rig and throws sparks.
5. Segment 1 deathblow → Phase 2, without removing gear. Segment 2 deathblow → final defeat.
6. If one player hit fills posture and reduces HP to 0, use ForcedBroken. If the player and Kaede reach 0 HP on the same tick, resolve the boss's hit on the player first; if the player dies, the encounter ends in player death.

### 7.3 Defeat and gear

1. On the final deathblow, disable AI and all attacks. Clear afterimages, destination markers and telegraphs. At **0.90 s**, start the shared **2.50 s** gear-tear beat. There is no shrink.
2. **What comes off:** the hero's astral left hand grips the connector at Kaede's left hip and tears free her **mechanical sheath rig and rigid segmented teleport sash** as one assembly. Her physical blade comes away inside the locked sheath and is released with the rig. This replaces the current GDD §2.2 description, "armored sword-guard and pauldron rig", for this fight. Keep existing `gearId = sword_guard` in `Assets/_Game/Resources/Girls/Kaede.asset` for save compatibility; change only the display name to **"Sheath Rig and Teleport Sash"**.
3. **Refit:** attach a modified compact version of the teleport cells around the hero's existing left-hip scabbard, keeping his own katana on his left hip. It must not cover or enlarge his astral left hand. This grants **double jump** and **Foldstep Draw**. Label: **"Salvaged from Kaede"**. The double jump uses Kaede's quick turning step; physics are the same for every slot 1 girl: **1.6 m** extra jump, once per airtime, no i-frames.
4. **Beat timeline:**
   - **0.00 s:** `OnBossGearTearStarted(G5, sword_guard)`.
   - **0.50 s:** the astral hand closes on the connector.
   - **0.90 s:** `OnBossGearTear`; the rig and sash come free in sparks and cyan light, and remaining outer armor breaks away. Swap Kaede in one step to her opaque full-coverage plug suit, neck to gloves and boots, with no cut-outs. Fire `OnBossStrippedState(G5, true)` and `OnScrapIntake` for `BossGear`, which gives **no XP**.
   - **1.00 s:** Kaede: **"Keep it. A weapon is only a weapon."**
   - **1.30 s:** save the gear and grant **80 XP/scrap** once. Fire `OnBossGearAcquired`, then `OnBossRewardsGranted`, then `OnAbilityAcquired` in order: **`DoubleJump` (G5, 1)**, then **`FoldstepDraw` (G5, 1)**, and the scrap intake. Set `DoubleJumpUnlocked`. Follow the existing shared acquisition order in GDD §2.2.
   - **1.80 s:** Kaede: **"She asked us to be gentle with you. I wonder why."**
   - **2.00–2.50 s:** return to gameplay camera; at **2.50 s**, fire `OnBossGearTearEnded`.
5. Frame only the hand and mechanical gear. Remove armor and tech, never fabric. Kaede kneels, fully clothed, with a composed expression.
6. Skipping and save recovery follow GDD §2.2: grant all rewards exactly once. Do not spawn a second collectable.
7. Open the exit to the post-boss printer, create the post-boss checkpoint and continue with the shared operator comm and the chosen girl's foreshadowing message.

**Hero ability — Foldstep Draw (GDD §10.2, MVP):**

| | **Reversed Tide** — starter quick draw | **Foldstep Draw** — stolen from Kaede |
|---|---|---|
| Input | **V / D-pad Right** | MVP: **F / RT / R2**, auto-equipped in Ability 1. Target: any of the three ability slots |
| Movement | Forward step of 1.5 m; no teleport | Blink up to **5 m** to a safe point behind the targeted enemy, then turn to face it |
| Target | Needs no target | Requires a target |
| Hit | 3.0 m long, 1.5 m wide area in front; up to 3 enemies | One quick-draw cut with the hero's own katana on the target; total action **0.35 s** |
| Damage / posture | 20 / 22 | 28 / 30 |
| Cooldown | 4.0 s; separate cooldown | 7.0 s |
| Invulnerability | None | **0.15 s** during the blink only; not a replacement for dodging red attacks |
| Bulwark shield | Blocked by the frontal shield | Reaches behind the shield |
| Availability | From the start | After Kaede's final deathblow and gear-tear |

- With no target in range, Foldstep Draw does not fire and uses no cooldown. Use the locked enemy first, otherwise the nearest visible enemy in front. Stop at walls and never end over a void. If there is no safe point behind the target, the hero stays put and cuts only if the target is within 2 m; otherwise cancel without cooldown.
- Limit the hero's actual displacement to **5 m**, including the distance to the point behind the target.
- Neither move grants another teleport through traversal gates. Foldstep Draw requires a target and cannot cross gaps. Use indigo and cyan hero VFX, no enemy telegraph and **no spectral blades**. After the cut, the hero can immediately start a normal heavy from behind the target (GDD §4.8).

### 7.4 Player death and retry

Respawn at **CP2**, the boss gate checkpoint **(0, −26, 646)**. Instant retry returns control within **1.5 s**, maximum **2.0 s**. Reset Kaede completely to Phase 1, both segments **300 HP**, posture 0, and clear teleports, afterimages, markers, cooldowns and AI counters. Restore her full outfit. Keep the hero's XP/scrap, levels and abilities. No rewards are granted for a death or reset.

## 8. Arena requirements

Use Lian's **Skybridge Causeway** arena without changing its geometry.

| Item | Kaede's use |
|---|---|
| Floor | **24 m** circular platform, **12 m** radius, flat. Inner **20 m** free of obstacles. Kaede prefers teleport destinations toward the centre |
| Entries | Existing entrance and opposite exit, which opens after defeat |
| Edges | Low rail and 4 m invisible wall. No pit falls. Kaede's teleports stay within **10.5 m** of centre |
| Rim | Decorative nonblocking pylons on the outer **2 m** only. She never uses them |
| Hazards and adds | **None** |
| Decoration | Optionally switch the existing swappable girl-accent material and banners to indigo. Do not add floor decals that resemble telegraphs |
| Traversal | No wall run, wall jump or double jump required |
| Lighting | Neutral cool floor; white and red warnings must read clearly. Avoid red emissive floor decoration |
| Reset | Existing encounter reset for gate, boss and camera |

**Edge behavior:** if the player is near the perimeter, choose Kaede's teleport destination on the centre side of the player when that candidate is valid. If the chosen rear point fails validation, try the ±150° alternatives; if those fail, use a front K3 or approach on foot. The red attack still requires an escape path (§4).

### 8.1 Lock-on and camera

- Lock onto Kaede's **torso anchor**, never an afterimage. Keep lock-on through the hidden transit; exempt the 0.25 s transit from the hidden-target release timer. Release only beyond **25 m**; the arena is 24 m across.
- Use the existing gameplay camera: ground distance **4.5 m**, lock-on distance **5.0 m**, FOV **70** at idle, as in `player-controller-tuning.md` §8.
- On a front or side teleport, move the camera toward the new position over **0.25 s**, without a cut, roll or FOV kick.
- On a **rear teleport**, do not whip the unlocked camera around. Show the rear indicator. With lock-on, turn the camera by the shorter horizontal direction over **0.35 s**, keeping the hero visible; respect reduced-motion settings by using the same smooth turn without extra shake. The locked hero turns toward the target at up to **900°/s**. An unlocked player turns manually; the 0.90 s rear startup allows this, and dodging remains available.
- No teleport camera shake. Use the shared deathblow camera and restore the gameplay camera on retry.

## 9. Animation list

Reuse Lian's shared adult humanoid rig and an **Animator Override Controller**. Counts are planning estimates. Lian's glaive clips can supply timing and lower-body movement immediately; the katana needs its own hand placement to read clearly as iaido.

| Group | Kaede MVP implementation | New clips |
|---|---|---:|
| Locomotion | Reuse Lian's idle, walk, run, strafe and backstep; mirror strafes if needed | 0 |
| Intro and phase transition | Reuse shared intro and transition. A new upper-body sheathing pose can serve both | 0 |
| Single draw | One new draw clip: hand to hilt, draw, cut. Reuse for K1, K2a and K3 | 1 |
| Resheath | One short resheath clip, retimed inside every follow-up startup and recovery | 1 |
| Reverse draw | Mirror the new draw clip for K2b, with the sheath kept at the left hip; if mirroring puts the blade in the wrong hand, reuse the original draw slightly retimed | 0 |
| Third and rear draws | Reuse the new draw; hold its starting pose longer for K2c and K5 | 0 |
| Teleport | Reuse Lian's low crouch from Dash charge startup, then combat idle on arrival; VFX does the rest | 0 |
| Red area slash | Reuse Lian's low spinning sweep, retimed, with the blade held in the right hand; hold the first pose during the 1.0 s delay | 0 |
| Reactions, break, deathblow, defeat | Reuse shared Duelist recoil, flinch, stagger, break, deathblow, kneel and shutdown clips | 0 |
| Hero | Reuse the hero's existing draw animation for Foldstep Draw, plus a short blink (GDD §10.2) | 0 |
| **MVP total** | | **2** |

- **Interim MVP fallback animation:** before those two clips exist, use Lian's Blade combo hits 1 and 2, retimed, and switch the sword between hand and sheath sockets. Do not change hit timings.
- **Target additions:** **4 additional clips**: a reverse draw, a spinning area slash, a rear-arrival pose and a bow/sheathing pose shared by the intro and transition.
- Facial poses: calm neutral and calm defeated, using shared blend shapes. Keep hair and coat tails clear of the blade and warnings.
- Attach the blade to the left-hip sheath socket when sheathed and to the right-hand socket when drawn. Weapon attachment is cosmetic and never opens hitboxes.

### 9.1 MVP vs Target scope

REX MODE's schedule decision is **full scope, no cuts**. MVP here means the first complete playable version; Target adds the remaining polish in parallel work. Neither tier reduces the two phases or removes the rear attack.

| Area | MVP | Target |
|---|---|---|
| Fight | Both phases; K1, K2 including the Phase 2 third hit, K3, K4 and K5 | Same, plus K6 and the optional Phase 2 link |
| Teleports | All rules, front, side and cued rear; simple indigo afterimage and destination marker | Same, plus refined fade and sash effects |
| Art and animation | Lian's rig and locomotion; 2 new clips; placeholder model allowed | Final Kaede model and the additional clips in §9 |
| Telegraphs, stats, rewards | Full fairness rules, 2 × 300 HP, double jump and Foldstep Draw | Identical |
| Banter | Existing lines as subtitles | Optional extra subtitles |
| Audio | Shared telegraph sounds plus the core sheath, draw and teleport cues | Additional audio variation |

Kaede is scheduled for the **Jan 15** substitute checkpoint in `parallel-work-breakdown.md`.

## 10. Unity implementation notes

### 10.1 ScriptableObjects and assets

| Asset | Fields / use |
|---|---|
| `Assets/_Game/Resources/Boss/Sector1.asset` (`SectorData`) | Keep `id = sector1`, `healthSegments = 2`, `hpPerSegment = 300`, `posturePerPhase = [100,100]`, `scrap = 80`, `lockOnReleaseDistance = 25` |
| `Assets/_Game/Resources/Boss/KaedeArchetype.asset` (**exists** at `9490059`) | Extend the existing asset, keep Duelist style, add the missing moves and AI weights. Neutral **0.80 / 0.50 s**. Do not mutate Lian's asset |
| `GirlData` → `Assets/_Game/Resources/Girls/Kaede.asset` | Preserve `id = G5` and `gearId = sword_guard`. Add an optional archetype override, or map G5 to Kaede's archetype in the roster, so spawning reads the saved lineup |
| `BossMoveData` / `BossHitData` | K1–K6 timings, posture, shapes, telegraph and lock frames. Add teleport prefix fields: enabled, front/side/rear, pre-warning frames per phase, transit **15f**, max distance **6 m** |
| `KaedeBossController` | **Doc fix:** keep and extend the existing `KaedeBossController`, which already handles Kaede's spawning, retry, camera and gear-tear connections. Make it read `Boss/KaedeArchetype`. Any procedural fallback must produce the same Kaede data, never Lian's moves |
| `GreyboxArenaBootstrap.cs` | `EnsureDuelist()` already spawns `KaedeBossController` for `G5`. Pass `Boss/KaedeArchetype` to it there, and make the existing-controller branch respect the saved lineup |
| Telegraph and VFX | Pool one URP decal or mesh each for the destination diamond, afterimage, white attack arc and red circle. Keep telegraph materials separate from girl tints |
| Hero ability | Add Foldstep Draw to the ability inventory; no existing Foldstep implementation was found in the checked commit |

- Derive telegraph colour from `parryable`: true → white, false → red.
- Runtime state must not write back into ScriptableObjects.
- **Validation:** every white startup ≥ **20f**; every red startup ≥ **48f**; K4 exactly 1.0 s and radius 3.5 m; every teleport ≤ 6 m with a valid destination; every rear arrival has rear cues; no spectral-blade or projectile spawns; no Titan module; only the final deathblow ends the fight.

### 10.2 State machine

| State | Enter / exit |
|---|---|
| Dormant → Intro → Idle | Gate trigger → intro ends → combat |
| Idle / Approach | Neutral interval → Telegraph, or TeleportWarning |
| TeleportWarning | Pre-warning → Teleport |
| Teleport | 0.25 s transit → arrival check → Telegraph; approach teleport out of range → Approach |
| Telegraph → Attack | Startup → active hit → next hit or Recovery |
| Recovery / Recoil | Punish window → Idle, or Target link → Telegraph |
| Staggered | 1.5 s → Idle |
| Broken / ForcedBroken | Deathblow, or normal-break timeout → Approach with armor |
| Deathblow | Segment 1 → PhaseTransition; segment 2 → gear-tear → Shutdown |
| PhaseTransition | Fixed end at 2.67 s → Idle with 1.0 s armor |

Drive hitboxes and teleports from the fixed 60 Hz combat clock. Animation events are cosmetic except the hero's `OnDeathblowImpact`. Breaks take priority over attacks. On reset, clear all teleport effects and restore time scale.

### 10.3 Events for audio, VFX, UI and camera

Reuse the events and payloads in `boss1-duelist-spec.md` §10.3 for intro, nameplate, combat start, telegraphs, parries, health, posture, stagger, break, deathblow, phase, shutdown and reset. **ParryResolver remains the only source of contact audio.**

| Event | Payload | Kaede hook |
|---|---|---|
| `OnEnemyAttackStarted` | Existing Unity signature: `GameObject, int, TelegraphKind` | Primary white diamond or red triangle warning; existing `telegraph_white` or `telegraph_red` |
| `OnTelegraphStarted` / `OnTelegraphFlash` | As in the Lian spec | Floor marker; flash and short bright tick 0.20 s before impact. Keep to one primary warning sound per hit |
| `OnEnemyAttackActive` | Existing: `GameObject, int` | Fast draw ring; K4 plays the delayed slash release |
| `OnKaedeSheathed` (**new, PROPOSED**) | `bossId, moveId, hitIndex` | Single sheath click at the start of each draw's startup and at the end of recovery. During a rear pre-warning, play only the rear double click |
| `OnKaedeTeleport` (**new, PROPOSED**) | `bossId, state, isRear, from, to`; state: Warning, Departed, Arrived, Cancelled | **Warning:** destination diamond; front/side single click or rear double click and rear indicator. **Departed:** whoosh and afterimage. **Arrived:** air snap and camera retarget. **Cancelled:** clear effects |
| `OnBossBroken` / `OnBossStaggered` | As in the Lian spec | Clear teleports and markers; restore visibility |
| `OnKaedeBanter` (**new, PROPOSED**) | `girlId, hookId, subtitle` | Portrait subtitle. Subtitles alone are sufficient for MVP |
| `OnBossGearTearStarted` / `OnBossGearTear` / `OnBossStrippedState` | Existing gear events, GDD §2.2 | Tear sheath rig and teleport sash |
| `OnScrapIntake` | Existing: `string, int, string` | Gear intake, then boss scrap |
| `OnBossGearAcquired` / `OnAbilityAcquired` | Existing gear event; `abilityId, girlId, slot` | `DoubleJump`, then `FoldstepDraw` |
| `OnAbilityUsed` | `abilityId, slot` | Hero's Foldstep Draw blink and draw |
| `OnEncounterReset` | reason | Stop Kaede audio, clear afterimages and indicators, restore camera |

- Suggested new audio IDs: `kaede_sheath_click`, `kaede_sheath_double_click`, `kaede_draw`, `kaede_teleport_out`, `kaede_teleport_in`, `kaede_delayed_slash`.
- Mix the sheath clicks below the shared white and red warning sounds, but keep them audible. The rear cue must remain distinguishable when music is muted.

### 10.4 Banter hooks

Keep the existing lines from `Kaede.asset` and GDD §2.2 and §6.3. New lines below are **PROPOSED**. The first rear teleport may show a non-dialogue tutorial hint once per run: **"Rear attack: turn to parry, or dodge."**

| Hook | Trigger | Line | Limit |
|---|---|---|---|
| `kidnapping` | Intro kidnapping | "Forgive us. This is how it must be." | Once |
| `bossIntro` | First intro | "I will stand between you and {chosen}. Please draw." | Once per fight |
| `phaseChange` | Phase transition | "A fine blade. Now show me more." | Once |
| `gearTearReaction` | Gear-tear 1.00 s | "Keep it. A weapon is only a weapon." | Once |
| `defeat` | Gear-tear 1.80 s | "She asked us to be gentle with you. I wonder why." | Once |
| `kaedeFirstParry` (**PROPOSED**) | First perfect parry | "Well timed." | Once per attempt |
| `kaedeRedAvoided` (**PROPOSED**) | First avoided K4 | "You saw it coming. Good." | Once per attempt |
| `kaedeBreak` (**PROPOSED**) | First non-final posture break | "Then finish the exchange." | Once per attempt |
| `finalOperator` | If Kaede is a final-engine operator | "Please turn back. It isn't too late." | Shared operator rules |

General optional-banter cooldown is **20 s**. Phase, gear-tear and defeat lines take priority. Use `{chosen}` for any reference to the chosen girl and never name another rival. Keep her voice calm and respectful; all lines are livestream-safe and written for an adult character. If the player picked Lian, the existing intro line automatically uses Lian as `{chosen}`.

## 11. Tuning and playtest checklist

- [ ] Pick Lian → Kaede spawns in the same Skybridge arena. Pick any other girl → Lian spawns in the standard run. Debug Mireille still uses the same arena.
- [ ] Beat both phases with a level 1 starter kit; repeat at level 3.
- [ ] Verify all frame timings, colours and parry windows. Check that no white warning is shorter than 0.33 s and no red warning shorter than 0.80 s, including after teleports.
- [ ] Confirm K4 lasts 1.0 s, has radius 3.5 m, cannot be parried or jumped, and can be escaped at the centre and at the arena edge.
- [ ] Test teleports at the centre, edge and long range: never more than 6 m, never outside the floor, never damaging during transit.
- [ ] Turn the player and camera during teleports. Confirm every rear arrival shows the double click, afterimage, destination marker and indicator, with at least 0.90 s to respond after arrival.
- [ ] Test rear cues with muted music, mono audio and reduced motion.
- [ ] Break or stagger Kaede during teleport warning, transit, K2 and K4; confirm she is visible and all effects clear.
- [ ] Confirm three perfect parries stagger her; confirm armor, regeneration and the 90 HP low-health threshold.
- [ ] Remove each segment by posture break and by forced break. Confirm damage alone never kills her.
- [ ] Confirm 180 BPM timing: intro 5.33 s with nameplate at 2.67 s, retry 2.67 s, transition 2.67 s, also without music.
- [ ] Die during a rear teleport; retry at CP2 and confirm a clean reset to Kaede.
- [ ] Complete and skip the gear-tear; quit and continue during it. Confirm one grant of 80 XP/scrap, double jump and Foldstep Draw, and that she remains in her full plug suit.
- [ ] Test Foldstep Draw against a Bulwark, with no target, at a wall and beyond 5 m. Confirm Reversed Tide still works independently on V.
- [ ] Confirm there are no spectral blades, projectiles or Titan phase.

## 12. Locked fighting style and open questions

Kaede retains her locked style: **calm, stoic iaido swordswoman; white quick-draw slashes, teleport dashes and a red delayed area slash**. Her blade is a single physical curved sword. **No spectral blades.** All move names in this document are original working names.

### Questions for Elf (The Nose Knows)

1. Should the rigid teleport sash and sheath rig read as one assembly, with the sash made of segmented indigo metal plates? The GDD currently lists a sword-guard and pauldron rig, so the concept art needs to follow the new gear.
2. Can her white-and-indigo outfit stay matte enough that the pure white `#FFFFFF` draw warnings remain obvious?
3. Is an indigo diamond on the floor plus a whole-body afterimage clear enough as a harmless teleport cue, especially beside the cyan astral hand and Vela's indigo effects?
4. Should her split-tail coat be shortened slightly at the hips so the sheath rig and resheathing motion remain visible during every cut?
5. Are two new MVP clips enough for her character, or should a dedicated reverse draw move into the MVP set?
6. Does the refitted teleport cell assembly fit around the hero's left-hip scabbard without clipping his astral left hand in the guard pose?
7. For the Phase 2 transition, is the quiet hop back and single sheath click strong enough, with brighter sash cells as the spectacle?

*Written with Grok Bot, Jan 1, 2027.*
