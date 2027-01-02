# Boss #2 — Sector 2 Foundry: Iris, Default Slot 2 Boss — Build Spec

> **Engine:** Unity URP. **Source:** GDD v0.6.3, especially §2.2, §4, §6.4, §8, §8.2, §8.6, §9.1, §10.2 and §10.5; arena from `sector2-greybox-spec.md`. If this spec and the GDD disagree, the GDD wins.
> **Values:** new timings, damage values, staging and other implementation details in this document are **PROPOSED**. Slot stats and the existing Iris kit come from the GDD.
> **Scope:** **MVP and Target.** Iris is the default Sector 2 boss. Rhea and Noa are slot 2 substitutes, covered by `boss-sector2-rhea.md`. **Iris has no Titan phase.** Boss budget: **5.5 min Target / 4.0 min MVP (PROPOSED)**, including learning and retries.
> **XP/scrap:** 1 scrap = 1 XP. Her defeat grants **100 XP/scrap**. Printer refinements are free.

## Build readiness

Checked read-only against `claude-mode` at **`9490059`**; Unity was not run. Iris uses `IrisBossController`, which also runs Rhea and Noa until their own kits land. **BUILD-DONE** means the code already implements that part as specified; it still needs a playtest. **BUILD-READY** means the rules can be coded now. **NEEDS ART** means the finished presentation needs art or animation. **OPEN** means a design question remains. A part that exists only partly is not marked BUILD-DONE.

| Part | Status | Current build and next step |
|---|---|---|
| Fixed slot selection | **BUILD-DONE** | `Sector2FoundryBootstrap.ResolveGirl()` reads the saved lineup or `BossSlotResolver`; picking Rhea gives Iris, and picking Iris gives Rhea |
| Stats | **BUILD-READY** | MVP **2 × 280 HP**, posture 120, Phase 2 ×1.2 posture and breaks exist. Target **2 × 360 HP**, posture regeneration and three-perfect stagger are missing |
| I1 Boomerang ring | **BUILD-READY** | White 0.80 s outbound throw, 12 damage / 20 posture and 12 m/s flight match. Return pause and warning, correct reflected damage and parries are incomplete |
| I2 Cobalt Cartwheel | **NEEDS ART** | All three hits are present with matching damage and posture. Impact times differ, hit shapes are simplified, and the three clips are missing |
| I3 Thruster dive kick | **BUILD-READY** | Red 1.00 s, 3 m radius, 26 damage / 35 posture and 1.30 s recovery match. Iris does not rise, move or land for it |
| I4 Wall-kick rebound | **BUILD-READY** | White 1.00 s warning exists. Iris moves instantly to the floor near the wall; the hit is a short white lane dealing 18 / 26 |
| I5 Ring trap | **BUILD-READY** | Phase 2 only; red 1.20 s, 2.5 m radius, 22 damage / 30 posture match |
| Platform perches | **BUILD-READY** | Missing |
| Armor | **BUILD-DONE** | Separate 1.0 s armor after transition or break timeout: HP damage applies, posture gain does not. No super armor |
| Parries and deathblows | **BUILD-READY** | Controller methods exist, but the current player code does not reach them (§ mismatch list) |
| Intro and phase transition | **BUILD-READY** | Two phases and segment refill exist; timings are shorter than specified |
| Arena geometry | **BUILD-DONE** | `Sector2FoundryBootstrap.BuildArena()` places the 28 m floor, four wall panels, two platforms and ramps, and two vent sockets |
| Steam vents | **BUILD-READY** | Vent sockets only; no active Phase 2 damage cycle was found |
| Gear-tear rewards | **BUILD-DONE** | For `G6` and `thruster_fins`, `GearTearSequence` calls `UnlockAcrobatics()` and emits `WallRun`, `WallJump`, `CliffDiveSelfCatch`, then `WheelstepRhythm`, with 100 XP/scrap. Triggering this in normal play depends on fixing deathblows |
| Gear-tear art and signature ability | **NEEDS ART** | The tear targets a placeholder cube unless `SignatureGear` exists. Needs detachable thruster fins and ring launchers. No usable Wheelstep Rhythm attack was found |
| Character model | **NEEDS ART** | Current boss is a tinted capsule |
| Banter data | **BUILD-DONE** | `Girls/Iris.asset` contains the intro, phase change, defeat and gear-tear reaction |
| Intro and phase banter display | **BUILD-READY** | `GearTearSequence` shows the reaction and defeat lines; `IrisBossController` does not display intro or phase-change lines |
| Audio events | **BUILD-READY** | `OnEnemyAttackStarted` reaches `PrototypeAudio`. Follow-up cartwheel hits and `OnEnemyAttackActive` are missing |
| Retry | **BUILD-READY** | Retry resets HP, posture, phase and rings at the fixed boss position. Steam vents and perches must be cleared once added |
| Art direction | **OPEN** | Elf's questions in §12 remain open; they do not block completing the fight |

### Completion order for Unity

Iris already has her own controller, so complete it in place. Keep at least I1 or I2 and one red attack available throughout. **Do not remove Rhea's and Noa's shared fallback:** either gate each Iris-only change or give those two their own controllers before changing shared behavior. After every step, run both phases, the gear-tear, the exit and a retry.

1. Add Iris to `KatanaCombatController`'s deathblow search and connect `ParryResolver.OnParryResolved` to her parry handler; show her in `CombatHud`.
2. Add Target HP of 360 per segment while keeping MVP at 280; verify the acrobatics grant after a real victory.
3. Correct I3 and I5 presentation, then I2 timing and hit shapes, one move at a time.
4. Fix the boomerang return and reflection, then the Phase 2 second ring.
5. Add platform perches and the actual dive, wall kick and landings.
6. Add steam vents, posture regeneration, three-perfect stagger and §5 AI.
7. Set intro and transition timing, banter and remaining events; implement Wheelstep Rhythm.
8. Swap in Iris's model, final animations, detachable gear and specific audio.

### Animation clip list — details in §9

| Iris clip | Source | New clips |
|---|---|---:|
| Locomotion | Shared idle, walk, run, strafe and backstep. Clip ids: `girl_shared_idle_combat`, `girl_shared_walk`, `girl_shared_walk_back`, `girl_shared_strafe_l`, `girl_shared_strafe_r`, `girl_shared_run`, `girl_shared_backstep` | 0 |
| Intro ring toss | Shared intro plus a new upper-body toss. Clip ids: `iris_intro_ring_toss` over `girl_shared_intro_salute` | 1 |
| I1 boomerang | New throw; mirror for the second ring. Clip ids: `iris_ring_throw`, `iris_ring_throw_left` (`iris_ring_throw_left` can be a Unity mirror state) | 2 |
| I2 Cobalt Cartwheel | New low sweep, palm-supported spin and rising heel. Clip ids: `iris_cartwheel_low_sweep`, `iris_cartwheel_palm_spin`, `iris_cartwheel_rising_heel` | 3 |
| I3 dive kick | Shared jump rise plus new downward kick and landing. Clip ids: `iris_dive_kick`, after `lian_leap_rise` | 1 |
| I4 wall-kick rebound | Shared jump plus new wall-plant pose; reuse spinning kick for launch. Clip ids: `iris_wall_plant`, with `lian_leap_rise` and launch `iris_cartwheel_palm_spin` | 1 |
| Hover and perch | New hover loop. Clip ids: `iris_hover` | 1 |
| I5 ring trap | Conductor overhead cast, retimed. Clip ids: `conductor_overhead_cast`, counted under Astra | 0 |
| Landings, reactions, break, deathblow, transition, defeat | Shared landing, break and Duelist reaction clips. Clip ids: `lian_leap_land`, `girl_shared_parry_recoil`, `girl_shared_hitreact_light`, `girl_shared_stagger`, `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover`, `girl_shared_deathblow_victim`, `girl_shared_deathblow_victim_final`, `girl_shared_phase_transition`, `girl_shared_defeat_kneel`, `girl_shared_defeat_loop` | 0 |
| Hero Wheelstep Rhythm | Iris's palm-supported spin and rising heel, retimed. Clip ids: `hero_ability_wheelstep_1`, `hero_ability_wheelstep_2`, counted under Hero | 0 |
| **MVP total** | | **9** |
| Target additions | Perch pose, taunt pose, unique intro or phase pose. Clip ids: `iris_perch`, `iris_taunt`, `iris_pose_unique` | 3 |

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

### Code mismatches

| Part | Code at `9490059` | This spec |
|---|---|---|
| HP | `Resources/Boss/Sector2.asset` stores 2 segments × **280 HP**, used for every run | **2 × 280 MVP / 2 × 360 Target (decided)**. Add Target selection |
| Deathblow | `KatanaCombatController` does not search for `IrisBossController` | Deathblows remove each segment |
| Parries | No script subscribes Iris to `ParryResolver.OnParryResolved`, and no external call to her `NotifyParried()` was found | Parries give Iris posture and deflect rings |
| Wall kick | Moves instantly to an anchor at Y 0.9, or stays put if none is valid. Hit is within 2.8 m in a frontal cone | Leap, plant, then travel along a lane up to 12 m and land. Wall anchors should be 1 m inward; code places them on the wall centre line |
| Cartwheel | Hits at 0.60, 1.10 and 1.60 s, all with the same frontal cone. Only the first hit emits a start event | Spec spacing gives hits at **0.60, 1.20 and 2.03 s**: 36f, then 6f active + 30f, then 8f active + 42f. Separate arcs and a warning for each hit |
| Dive | Marks the player's position immediately; Iris stays where she is | Track for 36f, lock, rise, dive and land; show the landing circle |
| Boomerang | Flies to the player's captured position and returns immediately. Throws only on the ground | Fly 3 m beyond the player, pause 0.50 s with a white return warning, then return. Throw from platform perches too |
| Ring recovery | Iris enters Recovery as soon as she throws, so she can start another move while the ring is flying | Recover after the ring returns |
| Reflected ring | A reflected ring always deals 5 HP + 5 posture on reaching Iris. A perfect parry also deals 5 HP + 10 posture immediately, for a perfect total of 10 HP + 15 posture plus parry posture. While any ring is out, `NotifyParried()` sends every parry to the ring handler | On impact: perfect **10 HP + 10 posture**, normal **5 HP + 5 posture**, plus the parry's own posture. The normal reflection matches |
| Second ring | The second Phase 2 ring is thrown immediately after the first returns, without a new 0.80 s warning | New I1c warning of 0.80 s |
| Active and recovery | Contact is instantaneous and recovery is clamped to 1.10–1.30 s | Use §4 active frames; this clamp already contains I2–I5 recoveries |
| Events and HUD | Start events use id 1; no `OnEnemyAttackActive`. No floor decals; `CombatHud` does not read Iris | Unique id and start/active events per hit; white and red floor markers |
| Intro and transition | Every intro 2.67 s; transition 1.2 s after the deathblow | First intro 6.00 s, retry 3.00 s, transition 3.00 s total |
| Gear-tear | Rewards and `thruster_fins` id match. Gear-tear starts when `Sector2Flow` sees that Iris is no longer alive | Keep the rewards. Add final gear art and Wheelstep Rhythm |

**Fairness:** the current Iris attacks meet the duration floor. White starts are 0.60, 0.80 and 1.00 s, with cartwheel hits 0.50 s apart; red starts are 1.00 and 1.20 s. The returning ring and the second Phase 2 ring have no separate warning, which is the remaining readability problem.
## 1. Modular framework

| Layer | Data | What it holds for Iris |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 2 | HP, segments, posture, XP/scrap, slot acrobatics reward |
| Fighting style | `BossArchetypeData` → `BossMoveData[]` | Iris acrobat attacks, timing, hitboxes, damage, AI and telegraph colors |
| Girl presentation | `GirlData` → Iris (`G6`) | Model, twin rings, thruster rig, palette, cosmetic VFX/audio, portraits and banter |

- Spawn the saved lineup's Sector 2 boss: **Iris → Rhea → Noa**, skipping the picked girl. Retries and reloads keep the same girl.
- Reuse the shared boss framework for HP, posture, parries, breaks, deathblows, retries and the gear-tear. Build Iris's movement on `ConductorBossController` as the existing base, but **do not enable Titan growth** and do not spawn Conductor turrets or adds.
- Presentation data cannot change timings, hitboxes, damage or telegraph colors.
- Iris is a clearly adult original woman, about **30 years old (PROPOSED)**, on the shared adult humanoid rig. She is a playful, showy acrobat who treats the fight like a performance and taunts through dialogue and brief harmless bows. She never gives a fake or false-colored telegraph.
- Original design only. Livestream-safe throughout; no gore. Damage and shutdown show sparks, broken mechanical parts and dimming lights.

### 1.1 Iris presentation

| Field | Iris (G6) |
|---|---|
| Weapon | Twin hovering rings with a shallow crescent gap, each **0.7 m** across. The gap distinguishes them from a plain halo |
| Mechanical gear | A **back thruster rig** with two compact silver fins, and **two armored forearm ring launchers**. The rig and both launchers share one mechanical connector assembly |
| Sockets | Existing `SignatureGear` on the back; left and right launcher sockets on the forearms, all under one detachable gear root |
| Palette | Sky blue `#6FB7E8`, silver `#C8CDD4` |
| Look | Short swept hair, sky-blue athletic jacket, armored trousers and boots. Her full-coverage opaque plug suit remains underneath |
| VFX | Thin sky-blue thruster traces and a sky-blue floor shadow while airborne. Only telegraphs use **white `#FFFFFF`** and **red `#E0402F`** |
| Audio | Ring spin whir, boomerang return flutter, thruster burst, light taunt sting |
| Label | **Iris — Sector 2**; gear label **"Salvaged from Iris"** |

### 1.2 Fixed boss assignment

| Girl | Role | Reward |
|---|---|---|
| **Iris** | Default slot 2 boss | Acrobatics pack + **Wheelstep Rhythm** |
| **Rhea** | Replaces Iris if Iris is picked | Acrobatics pack + Foundry Piston |
| **Noa** | Next reserve | Acrobatics pack + Catchline Draw |

All three share the Foundry arena, Sector 2 stats and retry rules. Do not build a second copy of this arena for Iris.

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **2** |
| HP per segment | **360** in Target, 720 total. **MVP: 280 (decided by REX MODE, Jan 1)**, 560 total. A deathblow removes whatever remains in the current segment |
| Posture max | **120** in both phases; fills toward a break |
| Posture regen | **6/s**, after **3.0 s** without gaining posture |
| Low-HP regen | **3/s** while current segment HP is **below 30%**: below **108 HP** in Target or **84 HP** in MVP |
| Regen paused | For 3.0 s after any posture gain; never during break, stagger, transition, deathblow, player death or after a final deathblow |
| Phase 2 | **+20% posture damage taken**, like the other slot 2 bosses. Move damage stays the same |
| Posture break | **2.5 s**; knockdown to the floor (§7.2) |
| Forced break | At 0 HP: clamp HP at 0, knock her down and wait for a deathblow. The prompt never expires |
| Movement speed | Ground run **5.0 m/s**, strafe **3.0 m/s**, scripted aerial travel as defined by each move |
| Armor | **1.0 s** after a phase transition or normal-break timeout. No posture gain during armor; HP damage still applies. No other super armor |

These slot stats apply to Iris, Rhea and Noa within the same build. Iris cannot be killed by HP damage, reflected rings or falls; **only a deathblow on segment 2 ends the fight**.

### Player posture by defense result

| Defense | Player HP | Player posture | Boss posture |
|---|---|---|---|
| Perfect parry | 0; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 |
| Red attack, any parry or guard | Full damage if connected | 100% of attack posture | 0 |
| Successful dodge or jump | 0 | 0 | 0 |

Boss posture values in this defense table are before the Phase 2 multiplier. Player base stats remain 100 HP and 100 posture, plus level gains. A player posture break staggers for 1.2 s; the existing +25% vulnerability applies. MVP does not require Focus.

### Player damage reference (GDD)

| Player move | HP damage | Posture damage |
|---|---|---:|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy — Rising Cut | 25 | 30 |
| Charged heavy, level 4 | 35 | 40 |
| Reversed Tide quick draw | 20 | 22 |
| Dash strike, level 2 | 12 | 10 |
| Aerial light, level 5 | 8 each | 6 |
| Aerial plunge, level 5 | 22 | 25 |

### Progression and reach

Air attacks unlock at **level 5, 290 XP/scrap**, and also require double jump (GDD §10.5). The hero enters Sector 2 with double jump from slot 1.

- **Target main path:** Sector 2 starts at 218; S1 gives 258; S2 gives **299**, reaching level 5 before Iris.
- **MVP main path:** Sector 2 starts at 218; S1 gives 277; S2 gives **345**, also reaching level 5 before Iris.
- Optional caches can unlock level 5 earlier. Under the normal route, the hero therefore has air attacks before Iris. A debug start or test loadout may skip the Sector 2 squads, and a player may simply never use air attacks. **The entire Iris fight must be beatable using only grounded starter attacks, parries, dodges and movement.** Iris's AI never checks the player's level.

| Iris state | Iris feet height | Starter kit and other ground attacks | Double jump without air attacks | Level 5 air attacks |
|---|---|---|---|---|
| **Grounded** | 0 m | Light attacks reach 2.2 m, heavy 2.5 m, Reversed Tide 3.0 m. All are effective | Close distance or evade | Optional |
| **Perched** on P1 or P2 | +1 m | Effective if the hero stands on the same platform, reached by its ramp or a jump. From the floor, standing starter attacks do not reach her | Jump or double jump onto the platform, then use ground attacks | Can hit her |
| **Low hover** | +1.5 m | Not effective from the floor | Double jump carries the hero up to her height but does not create an attack; use it to evade rings or move across the arena | Can hit her |
| **Wall contact or dive apex** | +2.5 m / +4.0 m | Not effective | Evasion and positioning only | Can hit her only if the hero's attack overlaps her; never required |

- Starter light, heavy and quick-draw attacks are **ground attacks**. Before level 5, pressing Attack in the air does nothing. Do not unlock air attacks early for this fight.
- **Air/ground rule:** Iris starts every fight and both phases grounded. She may perform only **one airborne move** before landing. Maximum continuous time above the floor is **2.5 s**; if exceeded, she descends without damage to the nearest safe floor point.
- A perched ring throw counts as one elevated move. Iris drops to the floor immediately after releasing the ring, before her recovery begins. Perch time totals **1.00 s** plus the **0.80 s** throw startup and **0.25 s** drop = **2.05 s**.
- Every airborne move ends **on the main floor**, within 2.5 m of the player's locked position where the arena allows, except the boomerang's return landing (§4). Her minimum grounded time after landing is **1.10 s**, including recovery.
- Her body has no contact damage while jumping, perching or landing. Neutral leaps between walls, platforms and floor are harmless.
- The hero cannot wall-run or wall-jump during this fight; that pack unlocks after Iris is defeated.

## 3. Timing and parry rules

- **60 gameplay frames = 1 s.** Use scaled gameplay time for attacks. Hit-stop: light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s.
- Each hit runs **Startup → Active → Recovery**. The next hit of a combo starts immediately after the previous active frames. Each hit, or each projectile pass, damages the player at most once.
- **Perfect parry:** 0–0.10 s. **Normal parry:** >0.10–0.20 s. **Guard:** holding beyond 0.20 s. Parry covers a **140° frontal arc**. Repeated presses use the shared spam penalty in GDD §4.2.
- **Aerial parry is disabled in MVP.** A grounded player can parry every white Iris attack. In the air, the MVP player uses double jump or air dash to evade instead.
- **Telegraphs (GDD §8 and §9.1):** white **`#FFFFFF`** = parryable; red **`#E0402F`** = unparryable. The colors are the same for every Iris attack. Purple `#8E5BD8` is interaction only.
- Sector 2 ambience may be a **160 BPM swing groove**, but **attacks are not beat-locked**. Intro, retry and phase transition use fixed seconds, as for Rhea.

### 3.1 Attack warnings

- On startup frame 0 of each hit, fire `OnEnemyAttackStarted(bossId, attackId, telegraphColor)`. Override the color of her rings, boots or thrusters according to the attack, show the floor marker and icon, and play the warning sound. White uses a diamond and `telegraph_white`; red uses a triangle and `telegraph_red`.
- White startups are at least **30f (0.50 s)**; red startups are at least **60f (1.00 s)**, above the shared red minimum of **30f (0.50 s)**.
- Fire `OnTelegraphFlash` **12f (0.20 s)** before impact. For a boomerang, fire it 12f before the ring reaches the player's locked position on each pass, if the timing of that pass allows; the pass's initial warning always still plays.
- Show an edge-of-screen indicator for an off-screen boss or returning ring. Keep warning audio un-ducked.
- Clear telegraphs and hostile effects on break, stagger, player death or reset. Never change an attack's color. Taunts never resemble telegraphs.

## 4. Shared attack table

Posture values list player posture and boss posture. Phase 2 boss values include ×1.2. Keep fractional values.

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | Perfect and normal parry windows | Correct response | HP damage | Posture damage | Range | Combo follow-up |
|---|---|---|---|---|---|---|---|---|---|
| **I1a Boomerang ring — outbound** | 1, 2 | **White `#FFFFFF`**. Iris pulls the right ring behind her shoulder; white ring and chime. | S: 48f (0.80 s)<br>A: projectile flight<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry, or jump over it | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** P1 perfect 30, normal 20; P2 perfect 36, normal 24 | Straight flight toward the locked point; width 1.2 m, height 0.4–1.8 m above floor | Return pass |
| **I1b Boomerang ring — return** | 1, 2 | **White `#FFFFFF`**. Ring turns with a white flash and flutter; a thin white return line appears. | S: 30f (0.50 s)<br>A: projectile flight<br>R: 66f (1.10 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry again with a fresh press, dodge sideways, or jump | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** P1 perfect 30, normal 20; P2 perfect 36, normal 24 | Return flight to Iris; same width and height | Phase 2: I1c; otherwise end |
| **I1c Second boomerang** — outbound; return follows | 2 | **White `#FFFFFF`**. Left ring rises behind her shoulder. Each pass repeats the I1a or I1b warning. | S: 48f (0.80 s)<br>A: projectile flight<br>R: 66f (1.10 s), after return | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry each pass separately | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** P1 perfect 30, normal 20; P2 perfect 36, normal 24 | Same as I1a and I1b; its own return pass has a 30f warning and the same damage | End |
| **I2a Cobalt Cartwheel 1 — low sweep** | 1, 2 | **White `#FFFFFF`**. Iris steps sideways and dips; white glint on her right boot. | S: 36f (0.60 s)<br>A: 6f (0.10 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry or jump over the sweep | 10 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | 120° arc, 2.6 m, height 0–0.6 m | I2b |
| **I2b Cobalt Cartwheel 2 — palm-supported spin** | 1, 2 | **White `#FFFFFF`**. She plants her left palm and swings both legs around; white glint. | S: 30f (0.50 s)<br>A: 8f (0.13 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry | 12 | **Player:** perfect 0; normal 4.5; guard 10.8; hit 18<br>**Boss:** P1 perfect 27, normal 18; P2 perfect 32.4, normal 21.6 | 180° arc, 2.8 m, height 0–1.4 m | I2c |
| **I2c Cobalt Cartwheel 3 — rising heel** | 1, 2 | **White `#FFFFFF`**. She springs upright and holds one heel cocked; white glint. | S: 42f (0.70 s)<br>A: 6f (0.10 s)<br>R: 72f (1.20 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry | 16 | **Player:** perfect 0; normal 6; guard 14.4; hit 24<br>**Boss:** P1 perfect 36, normal 24; P2 perfect 43.2, normal 28.8 | 90° arc, 2.8 m, height 0–2.6 m | End |
| **I3 Thruster dive kick** | 1, 2 | **Red `#E0402F`**. Thrusters flare, her left knee rises, and a red landing circle appears on the floor. | S: 60f (1.00 s)<br>A: 12f (0.20 s)<br>R: 78f (1.30 s) | None | Dodge out of the circle; jumping does not avoid it | 26 | **Player:** hit 35<br>**Boss:** 0 | Landing circle radius **3 m**, damage height 0–4.5 m; travel up to 12 m | End |
| **I4 Wall-kick rebound** | 1, 2 | **White `#FFFFFF`**. Iris leaps to a marked wall, plants her boot and coils; white glint and an inward white lane. | S: 60f (1.00 s)<br>A: 18f (0.30 s)<br>R: 72f (1.20 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry or dodge sideways | 18 | **Player:** perfect 0; normal 6.5; guard 15.6; hit 26<br>**Boss:** P1 perfect 39, normal 26; P2 perfect 46.8, normal 31.2 | Lane 1.8 m wide, up to 12 m long; height from 0–3 m during travel; ends grounded | End |
| **I5 Ring trap** | 2 | **Red `#E0402F`**. Both rings lift overhead; a red circle drops around the player and contracts. | S: 72f (1.20 s)<br>A: 6f (0.10 s)<br>R: 66f (1.10 s) | None | Dash or run out of the circle | 22 | **Player:** hit 30<br>**Boss:** 0 | Fixed circle radius **2.5 m**, height 0–3.0 m; jumping does not avoid it | End |

### Boomerang rings

1. Iris can throw I1 from the ground, from a low hover, or from a platform perch. To throw from low hover, she rises during the first part of startup. A perch is chosen before the move starts (§4.1).
2. **Outbound:** track the player for the first **30f**, then lock the direction for the final **18f**. The ring flies at **12 m/s** along a straight line. Flight distance = distance to the locked player position + **3 m**, clamped to **5–15 m**. Stop the outbound flight **0.5 m** before the arena boundary if that comes first. The ring lowers to a chest-height path during the first 0.15 s and can hit the player along the whole path.
3. **Return:** at the turning point, the ring hangs for **30f (0.50 s)**. Start I1b's white tell and flutter there, lock the return line toward Iris's current position, and then fly back at **12 m/s**. As soon as Iris releases I1a, choose a safe floor landing point. If she is elevated, she drops there during the first **15f (0.25 s)** of outbound flight. Lock the return line toward that landing point.
4. **Parried ring returns to Iris.** A perfect or normal parry on either pass deflects that ring straight back to Iris at **20 m/s**. The deflected ring cannot hit the player.
   - Perfect parry: the returned ring deals **10 HP + 10 posture** to Iris, in addition to the parry's normal posture.
   - Normal parry: **5 HP + 5 posture**, in addition to the parry's normal posture.
   - On impact, Iris drops to the safe floor point below her within **15f (0.25 s)**, cancels any second ring, and enters **1.20 s** grounded recovery. If this fills posture or reduces HP to 0, the corresponding break takes priority.
   - Guarding blocks the ring but does not deflect it; its normal remaining path continues. Dodging or jumping over it also lets it continue.
5. **Phase 2 second ring:** if the player did not parry either pass of the first ring, Iris throws I1c from the ground using the same two-pass rules. At most **one ring is in flight at a time**. Skip I1c if the first ring was parried.
6. Only one hit per player per pass. If a ring would return after Iris is broken, staggered or defeated, destroy it harmlessly. Reflected damage follows the normal forced-break rule at 0 HP.

### 4.1 Walls and platforms

Arena-local coordinates are those in `sector2-greybox-spec.md` §5.

- **Wall anchors:** four anchors, each **1 m inward** from the centre of a perimeter wall at **30°, 150°, 210° and 330°**, at Y **+2.5 m**. The walls are **8 m long × 6 m high**.
- **I4 wall-kick rebound:** during the first **24f** of startup, Iris makes a harmless leap to the nearest wall anchor that is within **12 m** of the player and at least **3 m** away from the player. Select I4 only if such an anchor exists. She plants her boot on the wall from frame 24 to 60. Track until **frame 36**, then lock the lane for the final **24f**. During **18f** active frames she kicks off the wall and spins into a heel strike, landing **1.2 m** before the locked player position, or at the maximum 12 m travel. If the player stands against the same wall, she still lands on the main floor and never outside the arena. This move is available in both phases and is built from the same spinning-kick pose as the hero's stolen kicks.
- **Platform perch:** P1 surface centre **(9.01, 1, 6.31)** and P2 surface centre **(−9.01, 1, −6.31)**, each **4 × 4 m**. When Iris selects a boomerang and a perch is due, she spends **30f (0.50 s)** leaping harmlessly to the nearer platform, then perches for **30f (0.50 s)** before beginning I1. The leap and perch have no damage. If the player is on a platform when Iris chooses her perch, use the other platform. If the player reaches Iris's platform before her throw, Iris stays perched and throws from there, remaining vulnerable to the hero's ground attacks.
- Use a platform perch for **every second boomerang move**, unless that platform's approach is blocked. Do not perch twice in a row.
- If the player climbs onto a platform to punish her while she is perched, Iris remains vulnerable. She cannot cancel a punish, stagger or break window to escape.
- **Dive kick landing:** track the player's floor position for **36f**, then lock the **3 m** radius circle for the final **24f**. She rises to **4.0 m** during startup and descends during the 12 active frames. If the tracked position is on a platform, ramp or steam vent, or outside radius **11 m**, clamp the landing to the nearest safe main-floor point before displaying the circle; after locking, do not move it. The visible circle is always the actual damage area.
- **Ring trap:** fix the centre at the player's position on frame 0. It closes after **72f (1.20 s)**. There is only one trap at a time.

### Tracking and movement during attacks

- Melee kicks track the player until the final **12f** of the first hit's startup; follow-up kicks turn at most **45°** and lock for their final **12f**.
- Kick impact spacing: I2a to I2b = **6 + 30 = 36f (0.60 s)** from the first impact start; I2b to I2c = **8 + 42 = 50f (0.83 s)**. Both exceed the 0.30 s parry-spam threshold.
- Use swept movement and clamp landings inside the arena. Disable NavMesh steering during scripted leaps and restore it on landing.
- A perfect parry on a non-final kick closes that hit and plays recoil on an upper-body layer; the next hit keeps its schedule. A perfect parry on a final hit uses **0.40 s** of that move's existing recovery, without extending it. The third consecutive perfect parry causes stagger.

### 4.2 Posture damage matrix — player and Iris

| Player action | Result |
|---|---|
| Light 1 / 2 / 3 | P1 8 / 8 / 12; P2 9.6 / 9.6 / 14.4 |
| Heavy | P1 30; P2 36 |
| Reversed Tide | P1 22; P2 26.4 |
| Perfect parry | 1.5 × attack posture × phase multiplier |
| Normal parry | 1.0 × attack posture × phase multiplier |
| Guarded Iris attack | 0 to Iris |
| Reflected ring | The additional values in §4; apply the phase multiplier once |

Iris does not block or parry the hero. During her 1.0 s armor, posture gain is 0. Deathblows add 0 posture.

## 5. AI behavior

### 5.1 Spacing

| Band | Distance | Behavior |
|---|---:|---|
| Close | 0–2.8 m | Cobalt Cartwheel, or ring trap in Phase 2 |
| Mid | 2.8–6 m | Boomerang, dive kick, wall-kick rebound, or ring trap in Phase 2 |
| Far | Over 6 m | Boomerang, wall-kick rebound, dive kick, or run toward the player |

- Neutral interval: **Phase 1 54f (0.90 s); Phase 2 36f (0.60 s)**. This begins only after recovery ends.
- **Phase 1 opener:** grounded I1 boomerang, teaching both parry passes. **Phase 2 opener:** I1 boomerang from the ground, now with the possible second ring.
- Every grounded kick string is followed by a choice of any valid move. After an elevated move, Iris must complete her grounded recovery and may not choose another elevated move until she has completed **one grounded move**. If the player is out of grounded attack range during selection, she runs toward the player for up to **1.5 s**; if still out of range, she may use a grounded boomerang.
- **Taunts:** once every **12 s** at most, she may play a harmless upper-body salute during the neutral interval. The taunt does not extend or shorten the interval. Subtitle cooldown is **20 s**.

### 5.2 Selection weights and cooldowns

| Move | Range | Phase 1 weight | Phase 2 weight | Cooldown |
|---|---|---:|---:|---:|
| I1 Boomerang ring | 2.8–15 m | 35 | 30 | 2.0 s |
| I2 Cobalt Cartwheel | 0–3.0 m | 40 | 30 | 1.2 s |
| I3 Thruster dive kick | 2.5–12 m | 25 | 20 | 4.0 s |
| I4 Wall-kick rebound | 3.0–12 m | 25 | 25 | 4.0 s |
| I5 Ring trap | 0–10 m | 0 | 20 | 6.0 s |

- No move more than twice in a row unless it is the only valid move. Never start two red moves in a row.
- Cooldowns start when a move ends. Use the shared dedicated combat RNG.
- Filter I4 and I3 if no valid landing point exists. No adds.

### 5.3 Linking moves in Phase 2

MVP has **no additional links**: every move plays its full recovery. I1c is part of the Phase 2 boomerang move only. This keeps all punish windows reliable and avoids a separate linking system. Target uses the same rule unless later tuning changes it.

### 5.4 Punish windows

| Opportunity | Safe punish time | Notes |
|---|---|---|
| Boomerang ends, including second ring | **66f / 1.10 s** | Iris is grounded |
| Parried and reflected ring hits Iris | **72f / 1.20 s** | Starts after her 0.25 s drop |
| Cobalt Cartwheel ends | **72f / 1.20 s** | Grounded |
| Dive kick lands | **78f / 1.30 s** | Grounded |
| Wall-kick rebound lands | **72f / 1.20 s** | Grounded |
| Ring trap ends | **66f / 1.10 s** | Grounded |
| Three perfect parries | **90f / 1.50 s** | Drop to floor |
| Posture break | **150f / 2.50 s** | Knockdown; deathblow available |
| Forced break | Until deathblow | Knockdown; deathblow available |

Normal player hits do not interrupt Iris unless they cause a posture break or reduce HP to 0. She cannot cancel recovery, stagger or a break into a leap.

### 5.5 Anti-turtle

- If the player guards continuously for **1.5 s**, queue I3 dive kick. In Phase 2, queue I5 ring trap instead if I3 is on cooldown.
- If the player stays beyond **10 m** for **3.0 s**, queue I4 wall-kick rebound; if unavailable, run toward the player.
- Anti-turtle never interrupts a current move or punish window. Cooldown **6.0 s**. It still obeys vent restrictions and shows the full telegraph.

### 5.6 Steam-vent behavior

- Keep the two Phase 2 steam vents exactly as in `sector2-greybox-spec.md` §5 and `boss-sector2-rhea.md` §8.1.
- Delay a new vent warning while Iris is telegraphing or performing any red move, including its recovery. If a vent is already warning or active, do not start a red move.
- Iris does not trigger vents. She never lands, perches or is knocked down inside a vent area. If a break occurs above a vent, move her knockdown point to the nearest safe floor outside it.
- Vents affect the player, not Iris. Do not add hazards.

## 6. Phases and stagger

### 6.1 Phase trigger

Phase 1 uses boomerang rings, Cobalt Cartwheel, dive kicks, wall-kick rebounds and platform perches. **Phase 2 starts only when a deathblow removes segment 1.** It adds the second boomerang, the ring trap, stronger sky-blue thruster traces and steam vents. **No Titan growth, giant punch or size change.**

### 6.2 Three perfect parries in a row

- Three consecutive perfect parries cause a **1.5 s** stagger. Each boomerang pass counts separately.
- Normal parry, guard or received damage resets the count. A dodge or miss leaves it unchanged. Reset on stagger, break, phase change and retry.
- Apply posture first; a break overrides stagger. During armor, perfect parries protect the player but do not add to the count.
- A stagger cancels remaining hits and rings and drops Iris to the floor within **0.25 s**. The 1.5 s timer starts when she reaches the floor. Stagger alone does not allow a deathblow.

### 6.3 Phase transition event

| Sequence | Fixed duration | Timing |
|---|---|---|
| First intro | **6.00 s** (360f) | Nameplate at **3.00 s** |
| Retry intro | **3.00 s** (180f) | Nameplate at start; instant retry follows §7.4 |
| Non-final deathblow + phase transition | **3.00 s** (180f) | From the start of the deathblow |

- From **0–0.90 s** of animation time, play the non-final deathblow. The 0.12 s hit-stop is absorbed by the remaining transition so Phase 2 starts at **3.00 s**.
- From **0.90 s to 3.00 s**, Iris springs backward **2 m** toward the centre, catches both rings and says **"New trick! Watch closely."** Both fighters are invulnerable.
- At **3.00 s**, fire `OnPhaseChanged`, reset posture to 0, fill segment 2 to **360 HP Target / 280 HP MVP (**decided by REX MODE, Jan 1**)**, clear cooldowns and start **1.0 s** armor. Vents remain disabled until this point; their first warning is **3.0 s** later.
- Timers use fixed seconds and pause with the pause menu. Music or ambience may stay at 160 BPM swing; fit audio to these timings.

## 7. Intro, deathblow and defeat

### 7.1 Intro

1. The player crosses the boss gate; save **CP2**, close the gate and place the player at **(0, 0, −6)** and Iris at **(0, 0, 2)**.
2. Fade Sector 2 ambience down over **0.50 s** before the Timeline, then start the shared intro.
3. **First intro, 6.00 s:**
   - **0–3.00 s:** Iris balances on the harmless floor intro mark, tosses one ring upward and catches it; no damage.
   - **3.00 s:** `OnBossNameplate`, **Iris — Sector 2**.
   - **3.00–6.00 s:** she gives a short theatrical bow and takes a bouncing kick stance.
   - Play `bossIntro` from the start: **"{chosen} sends her love. Just kidding. I do!"**
4. Blend to the lock-on camera during the final **0.40 s**. Both fighters are invulnerable during the intro.
5. The first intro is skippable only after a previous viewing. **Retry intro: 3.00 s**, nameplate at start, no repeated line, skippable after **0.50 s**. On an instant retry from the death screen, skip the seen intro and start combat **0.30 s** after re-entering, following GDD §4.8.

### 7.2 Break and deathblow

1. **Posture break:** at 120 posture with HP remaining, cancel all attacks and rings. Knock Iris down to the nearest safe floor within **0.25 s**. She remains broken for **2.5 s from reaching the floor**. If the player does not use a deathblow, she gets up, posture resets and she gains 1.0 s armor.
2. **Forced break:** at 0 HP, knock her down the same way, clamp HP at 0 and wait until deathblow. Damage during a normal break that reaches 0 HP converts it to a forced break.
3. Move a knockdown from a wall or platform to the nearest safe main-floor point, prioritizing a point toward the player. Deathblow ranges remain: normal break **2.2 m**; forced break dashes from within **6.0 m**, with a marker beyond that range.
4. Only a fresh **E / RB / R1** press starts the deathblow. Duration **0.90 s**: approach **0–0.12 s**, impact at **0.40 s (24f)** through `OnDeathblowImpact`, unlock at **0.90 s**. The cut strikes the thruster rig's outer locking plate and throws sparks. Reuse Boss #1's hero deathblow.
5. Segment 1 deathblow → Phase 2. Segment 2 deathblow → final defeat. If both fighters reach 0 HP on the same tick, resolve the player's death first; normal hazard and break ordering follows `boss-sector2-rhea.md` §7.2.

### 7.3 Defeat and gear

1. On the final deathblow, disable AI, rings, traps and steam vents. At **0.90 s**, start the shared **2.50 s** gear-tear beat. There is no shrink.
2. **What comes off:** the astral left hand grips the single connector assembly and tears free Iris's **back thruster rig and both armored forearm ring launchers**, together with the twin rings docked to them. Keep the existing gear ID **`thruster_fins`** in `Assets/_Game/Resources/Girls/Iris.asset` for compatibility.
3. **Refit:** fold the thruster fins into a compact pack on the hero's back and attach the two launcher halves to the hero's left forearm and katana sheath. This grants **wall run, wall jump, cliff dive and self-catch**, plus **Wheelstep Rhythm**, Iris's capoeira-inspired kick style. Label: **"Salvaged from Iris"**.
4. **Beat timeline:**
   - **0.00 s:** `OnBossGearTearStarted(G6, thruster_fins)`.
   - **0.90 s:** `OnBossGearTear`; remove the mechanical gear and remaining outer armor in sparks and cyan light, swap Iris to her opaque full-coverage plug suit, and fire the `BossGear` intake, which gives **no XP**.
   - **1.00 s:** Iris: **"Wow, you really took my thrusters."**
   - **1.30 s:** save the gear and grant **100 XP/scrap** once. Fire `OnBossGearAcquired`, then `OnAbilityAcquired` in this order: **`WallRun`**, **`WallJump`**, **`CliffDiveSelfCatch`**, then signature ability **`WheelstepRhythm`**. Set `AcrobaticsUnlocked` in **both MVP and Target**.
   - **1.80 s:** Iris: **"Okay, okay! {chosen} said you'd be fun."**
   - **2.00–2.50 s:** return to gameplay camera; at **2.50 s**, fire `OnBossGearTearEnded`.
5. Frame only the hand and mechanical gear. Remove armor and tech, never fabric. Iris remains fully clothed.
6. Skipping and save recovery follow GDD §2.2: grant all rewards exactly once.
7. Open the exit to the post-boss printer, which gives one **free refinement charge**. The following Sector 2 exit route teaches the new acrobatics before Sector 3.

**Hero ability:** Wheelstep Rhythm consists of two spinning kicks, 2.5 m radius, up to 4 enemies; **14 / 12** then **16 / 18** damage / posture, first startup **0.15 s**, second kick **0.30 s** later, cooldown **6 s** (GDD §10.2). Reuse adapted clips from Cobalt Cartwheel.

### 7.4 Player death and retry

Respawn at **CP2**, arena-local **(0, 0, −18)**: Target **(0, 0, 160)**, MVP **(0, 0, 130)**. Reset Iris completely to Phase 1, refill both segments, clear posture, projectiles, traps, perches and AI counters, disable vents, and restore her full outfit. Keep the hero's XP/scrap, levels and abilities. No rewards are granted for a death or reset.

## 8. Arena requirements

Use the shared Foundry arena in `sector2-greybox-spec.md` §5 without moving its elements.

| Item | Requirement |
|---|---|
| Floor | **28 m** circular floor; central **16 m** flat and open. Entry and exit **6 m** wide |
| Walls | Four perimeter panels, **8 m long × 6 m high**, at 30°, 150°, 210° and 330°. Only Iris uses them for wall kicks during the fight |
| Platforms | Two **4 × 4 m**, **1 m** high platforms with ramps. Used for perch throws; reachable by the hero |
| Hazards | Two flush steam vents at **(±10, 0, 0)**, Phase 2 only. No other hazard or adds |
| Ceiling | At least **12 m**, or open. Iris's feet never exceed **4.0 m** |
| Boundary | Existing curb and collision; no pit falls |

### 8.1 Lock-on and camera

- Lock onto Iris's **torso anchor**, never onto a thrown ring. A dedicated lock-on anchor smooths rapid vertical changes.
- Measure lock-on distance in 3D. Release only beyond **30 m** (`lockOnReleaseDistance`). Across this arena the maximum is well below 30 m: even **28 m** horizontal and **4 m** vertical gives about **28.3 m**. Do not release lock-on because Iris jumps, perches, passes briefly behind a wall panel or loses line of sight; occlusion lasts only until the camera or wall fade resolves it.
- Ground camera: **4.5 m** behind, FOV **70**. When Iris is airborne, pull back to **5.5 m** over **0.25 s** and widen to **75°**; return to ground framing over **0.35 s**.
- Aim between the hero and Iris so both remain visible. Clamp camera pitch to **25° upward** and avoid camera roll. If Iris is directly overhead, keep the previous horizontal camera direction until she is at least **1.5 m** away horizontally.
- Keep a **sky-blue floor shadow** directly below Iris at all airborne times. It is a readable position marker, not a damage warning; red landing circles and attack shapes use triangles.
- Fade any perimeter wall that blocks the camera. Keep wall markings cyan when not telegraphing.
- Put edge indicators on returning rings, especially when a return pass approaches from behind the hero. The hero must still turn toward a ring to parry it; moving sideways or jumping remains available.
- Use the shared deathblow camera. Restore gameplay camera and lock-on after retry.

### 8.2 Steam vents

Exactly two vents, centred at **(10, 0, 0)** and **(−10, 0, 0)**. Each area is **4 × 4 m**, **3 m** high. They deal **10 HP / 15 posture** once per cycle: **1.2 s warning → 1.0 s active → 3.0 s idle**. First warning **3.0 s** after Phase 2 starts. Cancel and disable them during breaks and transitions, disable on final deathblow, and reset on retry. Full rules: GDD §8.6 and `boss-sector2-rhea.md` §8.1.

## 9. Animation list

Reuse the shared adult humanoid rig and an Animator Override Controller. Counts are planning estimates.

| Group | Iris MVP implementation | New clips |
|---|---|---:|
| Locomotion | Reuse shared idle, walk, run, strafe and backstep; mirror strafes if needed | 0 |
| Intro | Reuse shared intro and add a ring toss through a small upper-body clip | 1 |
| Boomerang | One throw `iris_ring_throw`; mirror it for the second ring `iris_ring_throw_left`. Same clip in air and on platforms | 2 |
| Cobalt Cartwheel | Low sweep, palm-supported spin, rising heel | 3 |
| Dive kick | Reuse shared jump rise; new downward kick and landing recovery | 1 |
| Wall-kick rebound | Reuse shared jump; new wall-plant pose; reuse spinning kick for the launch | 1 |
| Hover and perch | One hover loop; reuse Conductor cast or idle for perch | 1 |
| Landings | Reuse shared land and break clips | 0 |
| Ring trap | Reuse Conductor overhead cast, retimed | 0 |
| Reactions, break, deathblow, transition, defeat | Reuse shared framework clips. Reuse shared break clip for knockdown | 0 |
| Hero | Reuse Iris's palm-supported spin and rising-heel clips, retimed for Wheelstep Rhythm | 0 |
| **MVP total** | | **9** |

- **Target extras:** a separate perch pose, a taunt pose and a unique intro or phase pose. Cut these first.
- **MVP cut order:** use the shared idle for hover, reuse the shared intro without a new ring-toss clip, and reuse the shared jump landing for the dive kick if additional cuts are needed.
- Facial poses: confident grin and surprised defeat, using shared blend shapes. Keep hair and thruster fins clear of telegraphs.

## 10. Unity implementation notes

### 10.1 ScriptableObjects and assets

| Asset | Fields / use |
|---|---|
| `Assets/_Game/Resources/Boss/Sector2.asset` (`SectorData`) | `id = sector2`, `healthSegments = 2`, `hpPerSegment = 360`, add MVP override **280 (decided by REX MODE, Jan 1)**, `posturePerPhase = [120,120]`, `scrap = 100`, `lockOnReleaseDistance = 30`. Add `arenaDiameter = 28` and a slot reward for acrobatics to `SectorData`, because the current `SectorData` does not contain those fields. Add this sector to `Assets/_Game/Resources/Boss/BossRoster.asset` `activeSectors` |
| `BossArchetypeData` | Create an Iris acrobat asset using a Conductor-derived controller; moves, two phases, `musicBpm = 160` as ambience only, fixed intro and transition timings. No Titan module |
| `BossMoveData` / `BossHitData` | I1–I5 timings, damage, posture, telegraph and hitboxes. Add anchor type, start state, end state, tracking lock frame and projectile settings |
| `Assets/_Game/Resources/Girls/Iris.asset` | Preserve `id = G6` and `gearId = thruster_fins`; set slot 2, signature ability Wheelstep Rhythm and the detachable thruster-and-launcher group |
| Arena prefab | Wall anchors W1–W4, platform anchors P1–P2, floor shadow, lock-on anchor, existing steam vents |
| Ring projectile | Pool two rings. Extend `ConductorProjectile` or add `IrisBoomerang` with outbound, turn, return and reflected states; each state resolves contact through the shared parry resolver |

- Derive telegraph color from `parryable`. Store base posture and apply Phase 2's multiplier once.
- Runtime state must not write back into ScriptableObjects.
- **Validation:** every red startup ≥ 60f; no more than one ring in flight; no elevated move starts twice without a grounded move between them; all knockdown and dive landings are safe; no Titan module; only the final deathblow ends the fight.

### 10.2 State machine

| State | Enter / exit |
|---|---|
| Dormant → Intro → Idle | Gate trigger → intro ends → combat |
| Idle / Approach | Neutral interval and selection → perch leap or Telegraph |
| Reposition | Harmless leap to platform or wall → Telegraph |
| Telegraph → Attack | Startup → active hit or projectile → next hit or Recovery |
| Airborne elevated flag | Set while above the floor during any combat state; cleared on landing |
| Recovery | Grounded punish window → Idle |
| Staggered | Drop to floor → 1.5 s → Idle |
| Broken / ForcedBroken | Knockdown → deathblow, or normal-break timeout → Approach with armor |
| Deathblow | Segment 1 → PhaseTransition; segment 2 → gear-tear → Shutdown |
| PhaseTransition | Fixed end at 3.00 s → Idle with 1.0 s armor |

Drive hitboxes from the fixed 60 Hz combat clock. Animation events are cosmetic except the hero's `OnDeathblowImpact`. Breaks take priority over attacks. On reset, clear all projectiles and restore time scale.

### 10.3 Events for audio, VFX, UI and camera

Reuse the events and payloads in `boss-sector2-rhea.md` §10.3 for intro, nameplate, combat start, telegraphs, parries, player hits, health, posture, stagger, break, deathblow, phase, vents, shutdown and reset. **ParryResolver remains the only source of contact audio.**

| Event | Payload | Iris hook |
|---|---|---|
| `OnEnemyAttackStarted` | `bossId, attackId, telegraphColor` | White diamond or red triangle and primary warning |
| `OnIrisRingChanged` (**new, PROPOSED**) | `bossId, ringIndex, state`: Outbound, Turning, Returning, Reflected, Ended | Ring whir, return flutter, reflected flight; edge indicator |
| `OnIrisStateChanged` (**new, PROPOSED**) | `bossId, state`: Grounded, Perched, Airborne, WallContact, Knockdown | Thruster burst, wall contact, landing sound, floor shadow and camera framing |
| `OnBossBroken` | normal or forced | Cancel rings and vents; knockdown sparks |
| `OnIrisBanter` (**new, PROPOSED**) | `girlId, hookId, subtitle` | Portrait subtitle; optional short vocal sting. Subtitles alone are sufficient for MVP |
| `OnBossGearTearStarted` / `OnBossGearTear` / `OnBossStrippedState` | `bossId, gearId`; stripped state as in GDD §2.2 | Tear thruster rig and ring launchers |
| `OnBossGearAcquired` / `OnAbilityAcquired` | Gear; `abilityId, girlId, slot` | Traversal grants, then Wheelstep Rhythm |
| `OnEncounterReset` | reason | Stop Iris audio, clear rings and restore camera |

### 10.4 Banter hooks

Keep the four existing main lines from `Iris.asset`. New lines below are **PROPOSED**. MVP can use only the existing four plus these optional subtitles if time permits.

| Hook | Trigger | Line | Limit |
|---|---|---|---|
| `kidnapping` | Intro kidnapping | "Come on, {chosen}, we're taking you downstairs!" | Once |
| `bossIntro` | First intro | "{chosen} sends her love. Just kidding. I do!" | Once per fight |
| `phaseChange` | Phase transition | "New trick! Watch closely." | Once |
| `gearTearReaction` | Gear-tear 1.00 s | "Wow, you really took my thrusters." | Once |
| `defeat` | Gear-tear 1.80 s | "Okay, okay! {chosen} said you'd be fun." | Once |
| `irisFirstReflect` | First reflected ring | "Oh! You caught that one. Rude!" | Once per attempt |
| `irisPerch` | First platform perch | "Great seats up here. Take the ramp and join me!" | Once per attempt |
| `irisKnockdown` | First non-final posture break | "That landing was... intentional." | Once per attempt |
| `finalOperator` | If Iris is a final-engine operator | "Surprise! Did you miss us?" | Shared operator rules |

General taunt cooldown is **20 s**. Phase, defeat and gear-tear lines take priority. Keep all banter playful and livestream-safe.

## 11. Tuning and playtest checklist

- [ ] Iris spawns for every pick except Iris; Iris picked → Rhea; debug Noa still uses the same arena.
- [ ] Beat both phases with a level 4 test loadout using only grounded starter attacks, parries and dodges; repeat with level 5 air attacks.
- [ ] Verify all frame timings, white and red colors, and both parry windows on each boomerang pass.
- [ ] Parry outbound and return rings separately; verify reflected damage and knockdown. Guard, dodge and jump over rings.
- [ ] Check dive kick, ring trap and vents never overlap unfairly; vents cancel on breaks.
- [ ] Use all four walls and both platforms; confirm Iris never sticks or lands outside the arena.
- [ ] Check camera at the perimeter, directly beneath Iris and behind each wall; lock-on remains within 30 m.
- [ ] Break Iris during hover, wall contact and perch; confirm knockdown and deathblow.
- [ ] Confirm MVP and Target HP, regeneration thresholds, two phases and deathblow-only kills.
- [ ] Confirm fixed intro, retry and transition timings with and without music.
- [ ] Die during each elevated move; retry at CP2 and confirm a clean reset.
- [ ] Complete and skip the gear-tear; quit and continue during it. In MVP and Target, confirm one grant of all three traversal IDs and Wheelstep Rhythm, then complete the Sector 2 exit.
- [ ] Confirm there is no Titan phase.

## 12. Locked fighting style and open questions

Iris retains her locked style: **airborne acrobat with boomerang rings, thruster dive kick, ring traps and playful taunts**. Cobalt Cartwheel is an original sequence built from a low sweep, a palm-supported spin and a rising heel, with no borrowed character motions or names.

### Questions for Elf (The Nose Knows)

1. Does the combined thruster rig and two forearm ring launchers read clearly as one detachable mechanical assembly, and can it share one tear animation on the adult rig?
2. Which part should be most visible on the hero after refitting: the folded back fins or the launcher half on the left forearm?
3. Do the crescent-gap rings give Iris a distinct silhouette beside Astra's astrolabe, while keeping white and red telegraphs clear against her silver and sky-blue palette?
4. Is the proposed set of eight new MVP clips sufficient for her personality, or should one of the Target perch or taunt clips move into MVP?
5. Should her intro use a grounded theatrical bow, as specified, or start with her standing on P1? A P1 start would need a harmless jump down before combat.
6. Can the same Foundry lighting keep her sky-blue floor shadow visible without confusing it with attack markers?

*Written with Grok Bot, Jan 1, 2027.*
