# Boss #3 — Sector 3 Crown Spire: Vela, Slot 3 Substitute — Build Spec

> **Engine:** Unity URP. **Source:** GDD v0.6.5, especially §2.2, §2.3, §4, §5, §6.1, §6.3, §6.4, §6.6, §7.2, §8, §8.3, §9.1 and §10.2; shared Sector 3 framework from `boss-sector3-astra.md`; arena from `sector3-greybox-spec.md`; movement from `player-controller-tuning.md`. If this spec and the GDD disagree, the GDD wins.
> **Values:** new timings, damage values, staging and other implementation details in this document are **PROPOSED**. Slot stats and Vela's locked kit come from the GDD.
> **Scope:** **MVP and Target.** Vela replaces Astra in slot 3 when the player picks Astra. **Vela keeps the shared Titan phases**, because GDD §6.1, §6.4, §7.1 and §8.3 explicitly give the Titan Core to Astra or Vela. Only Iris lost her Titan phase when she moved to Sector 2. Vela's gadgets escalate within those same phases. Boss budget: **6.5 min**, including learning and retries.
> **XP/scrap:** 1 scrap = 1 XP. Her defeat grants **120 XP/scrap**. Printer refinements are free.

## Build readiness

**BUILD-DONE** means the gameplay exists in code at `9490059`; final art may still be pending. **BUILD-READY** means the rules are settled enough to code and test now; it does not mean the code already exists. **NEEDS ART** means the logic can be built, but its finished look needs new or adapted art or animation; use the listed fallback meanwhile. **OPEN** means a decision or unresolved question remains. Fairness floor for every attack: white warnings at least **0.33 s (20f)**, red warnings at least **0.80 s (48f)**.

Slot 3 is **Astra → Vela** (GDD §7.2). `BossSlotResolver.Slot3` is `{ "G3", "G7" }`, and `Sector3ArenaBootstrap.ResolveGirl()` correctly spawns Vela when Astra is picked. She runs Astra's entire `ConductorBossController` fight with her own name, palette, banter and gear. There is no separate Vela controller, move asset or gadget module at `9490059`.

| Part | Status | Current build at `9490059` and what to do |
|---|---|---|
| Stats | **BUILD-DONE** | Shared `Resources/Boss/Sector3.asset`: 3 × 320 HP, posture 100 / 140 / 160, 120 XP/scrap |
| V1 Prism beam | **BUILD-READY** | Vela currently fires Astra's energy bolts and lance. Add the white 0.90 s beam; temporary: Astra's lance cast, recoloured to Vela's lantern |
| V2 Paired prism | **BUILD-READY** | White, 0.90 s then 0.60 s, each with its own aim lock and parry. Reuse Astra's lance clips, mirrored |
| V3 Forked prism | **BUILD-READY** | Target tier. White, 1.10 s, three beams counted as one hit |
| V4 Gravity well and slam | **BUILD-READY** | Red, 0.80 s warning, 1.00 s pull, slam at 1.80 s. Needs the external horizontal pull input on the player controller (GDD §13.1 item 28) and a cleanup on every exit |
| V5 Wrench strike | **BUILD-READY** | White, 0.60 s, 120°, 3.0 m reach. Reuse Lian's leaping overhead cut, retimed, on the ground |
| T1 Turret bolt and turrets | **BUILD-READY** | Modular late-cuttable piece: separate `VelaGadgetModule` with `enableTurrets`, default off until tested. Up to 2 turrets, 20 HP each; white 0.80 s bolt. Does not exist yet. Use primitive greybox turrets first |
| T2 Drone bolt and drones | **BUILD-READY** | Target tier, same module, separate `enableDrones` flag. White, 0.70 s |
| Shared Titan attacks and giant punches | **BUILD-DONE** | Palm sweep, stomp, finger flick, giant punch and double giant punch run for Vela through the shared controller. Her fist tint should be indigo; she currently shares Astra's sounds |
| Armor, three-perfect stagger | **BUILD-DONE** | Shared 1.0 s armor and 1.5 s stagger. No super armor. Include gadget parries in the count once gadgets exist |
| Misfire opening | **BUILD-READY** | Every 12 s, 2.0 s repair. Lantern misfire works without gadgets; build that first |
| Beam reflections | **BUILD-READY** | `ConductorProjectile` reflects into `ConductorBossController` only. Add the optional gadget hop in §4.1; with no gadgets, reflect straight to Vela |
| Phase transitions and Titan growth | **BUILD-DONE** | Shared growth to 8 m and 15 m. Shares Astra's transition timing errors; fix once for both |
| Arena use | **BUILD-DONE** | Same 48 m Crown Spire arena, lock-on 52 m and Titan camera. Add floor decals; add no new geometry |
| Gear-tear | **NEEDS ART** | Shared gear-tear grants `prism_lantern` and 120 XP/scrap. Needs one detachable prism lantern and hip turret rig and a full-coverage stripped state. Field Prism is Target tier and not coded |
| Character model | **NEEDS ART** | Indigo capsule that still builds Astra's `AstrolabeDisc` cylinder. Use a primitive lantern until Vela's adult model exists |
| Banter | **BUILD-READY** | Main lines and gear-tear reaction match `Resources/Girls/Vela.asset`, and `CombatHud` shows them. Extra lines in §10.4 are optional; subtitles are sufficient |
| Audio events | **BUILD-READY** | Shared Titan and warning audio works, but Vela currently uses Astra's sounds. None of the six Vela event groups in §10.3 exist yet |
| Music | **OPEN** | REX MODE and Elf still need to decide who owns music production. Use the same Sector 3 music as Astra, or silence |

### Stub-replacement order for Unity

After every step, pick Astra, run Vela's fight from start through all three deathblows, the shrink, the gear-tear and the exit, and test one retry. Also run one Astra fight to confirm she is unchanged.

1. **Keep the current fallback.** `G7` stays on the shared `ConductorBossController` with Astra's moves until Vela's core kit works.
2. **Fix the shared Titan controller.** Apply the transition and giant-punch fixes from [boss-sector3-astra.md](boss-sector3-astra.md). This benefits both girls.
3. **Make `ConductorBossController` data-driven for Vela.** Create `Resources/Boss/VelaArchetype.asset`. Replace or extend the hardcoded switches in `WeightFor()`, `InRange()`, `Startup()`, `ActiveSeconds()`, `RecoverySeconds()`, `Cooldown()` and `IsWhite()`, keeping Astra's results identical. Do not attach a second controller: `Sector3Flow`, the camera, HUD, audio and retry all look for `ConductorBossController`.
4. **Switch `G7` to a minimal Vela kit.** In `Sector3ArenaBootstrap`, load Vela's asset only for `G7`, behind a debug flag. Start with **V1 Prism beam** and **V4 Gravity well and slam**, enabled in all three phases during this interim stage, and keep all shared Titan attacks. If the asset is missing, spawn the current fallback.
5. **Add the rest of the core kit and lantern misfire.** Add **V2 Paired prism** and **V5 Wrench strike**, then the misfire using the lantern. Enable §6.1 weights and deferral rules.
6. **Add turrets as a separate module.** Build `VelaGadgetModule`, test it, then set `enableTurrets = true`. Verify that the fight still completes with the flag off and with the module missing.
7. **Add Target content.** Add **V3 Forked prism**, drones and **Field Prism** behind its own flag. Until Field Prism exists, the gear-tear still stores the gear and gives 120 XP/scrap.
8. **Add extra banter and Vela audio.** Replace Astra's cosmetic sounds for `G7` and keep the shared warning sounds.
9. **Swap in final presentation.** Attach Vela's model, lantern, turret rig, animations, stripped state and VFX. Remove the debug fallback only after the full run passes.

If time runs short, the **only** late cut is to turn off turrets (and drones) after REX MODE approves it (§11). The full-scope plan still includes them. Vela keeps her beams, gravity well, lantern misfire, Titan phases and rewards, with no HP or damage increase. The hero's Field Prism flag is independent.

### Animation clip list — details in §9

Reuse the shared adult humanoid rig through an Animator Override Controller. At `9490059` no standalone boss `.anim` files were found. Until a source clip exists, use the capsule and floor telegraphs.

| Vela clip | Source | New clips |
|---|---|---:|
| Combat idle, glide, backstep | Astra's shared Conductor locomotion. Clip ids: `conductor_idle`, `conductor_glide_f`, `conductor_glide_b`, `conductor_glide_l`, `conductor_glide_r`, `conductor_backstep` | 0 |
| Intro | Astra's shared intro; glasses gesture is an optional Target extra. Clip ids: `conductor_intro_turn`, `conductor_overhead_cast`; Target: `vela_glasses` | 0 |
| V1 Prism beam | Astra's energy lance aim and fire, with the lantern in the left hand. Clip ids: `conductor_lance_aim`, `conductor_lance_fire` with `vela_lantern_raise` | 1 |
| V2 Paired prism | Astra's energy lance fire, mirrored for the second beam. Clip ids: `conductor_lance_fire` | 0 |
| V3 Forked prism | Astra's energy lance aim and fire, slowed to 1.10 s. Clip ids: `conductor_lance_aim`, `conductor_lance_fire` | 0 |
| V4 Gravity well and slam | New puck toss; slam reuses Astra's bolt charge pose. Clip ids: `vela_puck_toss`; slam `conductor_bolt_charge` | 1 |
| V5 Wrench strike | Lian's leaping overhead cut landing, retimed as a grounded overhead strike. Clip ids: `lian_leap_land` | 0 |
| Gadget deployment | Vela's puck toss; not needed if turrets are cut. Clip ids: `vela_puck_toss` | 0 |
| Misfire repair | New 2.0 s wrench repair loop; in Titan phases, layer it over Astra's gauntlet-down hold. Clip ids: `vela_repair`, in Titan phases over `titan_shared_kneel_loop` | 1 |
| Turrets and drones | Procedural deploy, fold and hover on the props themselves | 0 |
| Titan growth, locomotion, all giant attacks, giant gauntlet breaks and shrink | Astra's 23 shared Titan clips. Clip ids: `titan_shared_growth_absorb`, `titan_shared_growth_rise`, `titan_shared_idle`, `titan_shared_walk`, `titan_shared_turn_l`, `titan_shared_turn_r`, `titan_shared_palm_sweep`, `titan_shared_stomp`, `titan_shared_punch_windup`, `titan_shared_punch_approach`, `titan_shared_punch_parried`, `titan_shared_punch_impact`, `titan_shared_punch_recover`, `titan_shared_finger_flick`, `titan_shared_hitreact`, `titan_shared_stagger`, `titan_shared_kneel_gauntlet_down`, `titan_shared_kneel_loop`, `titan_shared_stand`, `titan_shared_deathblow_victim`, `titan_shared_deathblow_victim_final`, `titan_shared_shrink`, `titan_shared_defeat_loop` | 0 |
| P1 reactions, breaks, deathblow victim, defeat, gear-tear reaction | Lian's shared clips, as for Astra. Clip ids: `girl_shared_parry_recoil`, `girl_shared_hitreact_light`, `girl_shared_stagger`, `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover`, `girl_shared_deathblow_victim`, `girl_shared_gear_tear_victim`, `titan_shared_defeat_loop` | 0 |
| Hero deathblows and spectacle parry success and miss | Hero clips shared with Astra. Clip ids: `hero_deathblow`, `hero_deathblow_titan`, `hero_spectacle_parry`, `hero_spectacle_knockback` | 0 |
| Facial poses: eager, startled, annoyed | Shared facial blend shapes | 0 |
| **Total** | | **3** |

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

### Mismatches between code and this doc at `9490059`

| Type | Mismatch |
|---|---|
| **Unity fix** | Vela uses Astra's bolt volley, lance and pull wave. `ConductorBossController` hardcodes Astra's move IDs, and `WeightFor()` returns 0 for any unknown ID, so a new Vela move would never be selected until that code changes |
| **Unity fix** | Vela has no prism beams, gravity well, wrench strike, misfire, turrets or drones. The player controller has no external gravity pull input |
| **Unity fix** | `BuildBody()` gives Vela the same `AstrolabeDisc`, and `PrototypeAudio` plays Astra's sounds for every Conductor. The Titan core has no indigo accent |
| **Unity fix** | The shared Titan bugs listed in [boss-sector3-astra.md](boss-sector3-astra.md) affect Vela too: 7.30 s transitions, early `OnTitanCoreAbsorbed`, overwritten giant-punch breaks, and incomplete retry reset |
| **Unity fix** | The Vela-specific events in §10.3 do not exist. Field Prism is not granted or implemented; the gear-tear stores `prism_lantern` and gives 120 XP/scrap, which is the allowed MVP behavior |
| **Doc fix** | None in this file. Vela inherits the corrected Titan event list in Astra §10.3 |

**Fairness:** every Vela attack in this doc meets the floor. Shortest white: 0.60 s (V2 second beam and V5). Shortest red warning: 0.80 s (gravity well); the slam lands at 1.80 s. Her current fallback uses Astra's attacks, which also meet it.

## 1. Modular framework

| Layer | Data | What it holds for Vela |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 3 | HP, segments, posture, XP/scrap, arena, lock-on, deathblow anchor, Titan camera |
| Fighting style | `BossArchetypeData` → `BossMoveData[]` | Vela's prism beams, gravity well and slam, close-range wrench strike, misfire AI |
| Titan growth module | `TitanModuleData` | Shared giant growth, giant moves, spectacle parry, gauntlet-down deathblow and shrink from `boss-sector3-astra.md` |
| Gadget module | `VelaGadgetModule` (**new, PROPOSED**) | Optional turret and drone spawning, firing and cleanup. Can be disabled without changing the rest of the fight (§11) |
| Girl presentation | `GirlData` → Vela (`G7`) | Model, prism lantern, gadget rig, palette, cosmetic VFX/audio, portraits and banter |

- Spawn the saved `RunLineup`'s Sector 3 boss: **Astra → Vela**. Vela fights when the player picks Astra. If Vela herself is picked, Astra remains in slot 3. Retries and reloads keep the same girl.
- Reuse the shared boss framework for HP, posture, parries, breaks, deathblows, retries and the gear-tear. Build her on `ConductorBossController` with the Titan module enabled.
- Presentation data cannot change timings, hitboxes, damage or telegraph colors.
- Vela is a clearly adult original woman, about **32 years old (PROPOSED)**, on the shared adult humanoid rig. She is a talkative inventor who narrates the fight as an experiment. Her inventions misfire, but she never gives a fake or false-colored telegraph.
- Original design only. Livestream-safe throughout; no gore. Damage and shutdown show sparks, broken mechanical parts and dimming lights.

### 1.1 Vela presentation

| Field | Vela (G7) |
|---|---|
| Weapon | **Prism lantern**, floating above her left palm or beside her left shoulder, leaving her right hand free for the Titan gauntlet |
| Mechanical gear | **Prism lantern housing and hip turret rig**: an armored belt rig with two folded turret pods and small drone bays, connected mechanically to the lantern. She carries a small wrench clipped to the rig |
| Sockets | Existing `SignatureGear` as one detachable gear root, with the lantern housing and hip rig under it. Preserve `gearId = prism_lantern` |
| Palette | **Indigo `#2F55D4`** and lime (`#A6D93B`, proposed in the Astra doc) |
| Look | Round glasses, work apron over armor. Her full-coverage opaque plug suit remains underneath |
| VFX | Indigo gravity-device housing, indigo and lime sparks, small lime flecks on drones. Only telegraphs use **white `#FFFFFF`** and **red `#E0402F`**. Indigo is 38° of hue from interaction purple `#8E5BD8`; do not use indigo floor rings that could read as interaction markers |
| Titan Core tint | Small indigo `#2F55D4` accent on the neutral Titan Core, in the shared right gauntlet |
| Audio (GDD §6.6) | Prism chime, gravity hum, turret deploy clack, drone buzz, misfire sputter and wrench clank |
| Label | **Vela — Sector 3**; gear label **"Salvaged from Vela"** |

### 1.2 Fixed boss assignment

| Girl | Role | Reward |
|---|---|---|
| **Astra** | Default slot 3 boss | Pocket Astrolabe |
| **Vela** | Replaces Astra if Astra is picked | **Field Prism** |

Both share the Crown Spire arena, Sector 3 stats, Titan module and retry rules. Slot 3 grants no new traversal power. Do not build a second arena for Vela.

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **3**, in both MVP and Target |
| HP per segment | **320** in Phase 1, Phase 2 and Phase 3; 960 total. A deathblow removes whatever remains in the current segment |
| Posture max | **100** (P1), **140** (P2), **160** (P3); fills toward a break |
| Scale | P1 human scale; P2 **~8 m** after absorbing the Titan Core; P3 **~15 m** |
| Posture regen | **6/s**, after **3.0 s** without gaining posture |
| Low-HP regen | **3/s** while current segment HP is **below 30%**: below **96 HP**. At exactly 96 HP, still 6/s |
| Regen paused | For 3.0 s after any posture gain; never during break, stagger, transition, deathblow, intro, giant-punch slow-mo, player death or after the final deathblow. Regeneration continues normally during a misfire opening |
| Posture break | P1: **2.5 s** standard break. P2–P3: gauntlet-down; core exposed **2.5 s** from the slam at 0.50 s |
| Forced break | At 0 HP: clamp HP at 0, cancel her attack and wait for a deathblow. The prompt never expires |
| Movement speed | P1: strafe/glide **3.0 m/s**, approach **6.0 m/s**, turn **540°/s**. P2: walk **4.0 m/s**, turn **240°/s**. P3: walk **5.0 m/s**, turn **180°/s** |
| Armor | **1.0 s** after a phase transition or normal-break timeout. No flinch, no 3-perfect stagger and no posture gain during armor; HP damage still applies, and reaching 0 HP still forces a break. No other super armor |

Vela cannot be killed by HP damage, reflected beams, her own misfires or falls; **only a deathblow on segment 3 ends the fight**. There is no Phase 2 posture multiplier; that multiplier belongs to slot 2.

| Phase | Size | Vela's kit | Gadgets (module enabled) |
|---|---|---|---|
| **1 — Field test** | Human | Single prism beam, paired prism beams, gravity well and slam, wrench strike | Up to **2 turrets**. No drones |
| **2 — Overcharged prototype** | ~8 m Titan | Shared giant palm sweep, giant stomp and giant punch, plus paired prism beams, forked prism and gravity well | Up to **2 turrets and 1 drone** |
| **3 — Full laboratory** | ~15 m Titan | Shared giant moves, including finger flick and double giant punch, plus paired and forked prism beams and a stronger gravity well | Up to **2 turrets and 2 drones**. Gadget shots recur slightly faster |

### Player posture by defense result

| Defense | Player HP | Player posture | Boss posture |
|---|---|---|---|
| Perfect parry | 0; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 |
| Red attack, any parry or guard | Full damage if connected | 100% of attack posture | 0 |
| Successful dodge or jump | 0 | 0 | 0 |
| Giant-punch spectacle parry | 0 | 0 | **40** |
| Giant punch missed | 35 | 50 | 0 |

Vela powers her gadgets, so parrying a turret or drone bolt gives its listed posture to Vela. Player base stats remain 100 HP and 100 posture, plus level gains. A player posture break staggers for 1.2 s; the existing +25% vulnerability applies. MVP does not require Focus.

### Player damage reference (GDD)

| Player move | HP damage | Posture damage |
|---|---|---:|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy — Rising Cut | 25 | 30 |
| Charged heavy, level 4 | 35 | 40 |
| Reversed Tide quick draw | 20 (28 from level 8) | 22 (30 from level 8) |
| Dash strike, level 2 | 12 | 10 |
| Aerial light, level 5 | 8 each | 6 |
| Aerial plunge, level 5 | 22 | 25 |

### Progression and reach

The hero enters Sector 3 with **double jump** from slot 1 and the **acrobatics pack** from slot 2. On the main path he reaches Vela with **607 XP/scrap**, at level 7, so quick draw has a 3.0 s cooldown; otherwise it is 4.0 s. Vela's own ability is acquired only after this fight.

**The entire fight must be beatable using only grounded starter attacks, parries, dodges and movement.** Vela's AI never checks the player's level. In P1, light attacks reach 2.2 m, heavy 2.5 m and Reversed Tide 3.0 m. In P2–P3 the player can hit her legs, feet and lowered right gauntlet; no attack needs the player to reach her upper body. Drones hover low enough for grounded attacks.

## 3. Timing and parry rules

- **60 gameplay frames = 1 s.** Use scaled gameplay time for attacks, except the giant-punch prompt. Hit-stop: light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s.
- Each hit runs **Startup → Active → Recovery**. The next hit of a combo starts immediately after the previous active frames. Each beam hit, projectile or slam damages the player at most once.
- **Perfect parry:** 0–0.10 s. **Normal parry:** >0.10–0.20 s. **Guard:** holding beyond 0.20 s. Parry covers a **140° frontal arc**. Repeated presses use the shared spam penalty in GDD §4.2.
- **Aerial parry is disabled in MVP.** A grounded player can parry every white Vela attack. In the air, the MVP player uses double jump or air dash to evade instead.
- **Telegraphs (GDD §8 and §9.1):** white **`#FFFFFF`** = parryable; red **`#E0402F`** = unparryable. Purple `#8E5BD8` is interaction only.
- **Fairness floor for this fight:** every white attack has a startup of **at least 0.33 s (20f)**, and every red attack has a startup of **at least 0.80 s (48f)**. This is stricter than the older 0.50 s red minimum still listed in GDD §4.2 and the Astra doc. Vela's shortest white startup is **0.60 s**, and her shortest red startup is **0.80 s**; every red damaging hit has at least **1.00 s** of warning.
- Music is **150 BPM** (beat 0.40 s, bar 1.60 s); Titan phases play in half time, a 75 BPM feel, on the same grid. Never shorten a startup to align with music. Music production is still on hold; these are timing targets.

### 3.1 Attack warnings

- On startup frame 0 of each hit, fire `OnEnemyAttackStarted(bossId, attackId, telegraphColor)`. Show the color on the lantern, wrench, turret or drone, show the floor marker and icon, and play the warning sound. White uses a diamond and `telegraph_white`; red uses a triangle and `telegraph_red`.
- Fire `OnTelegraphFlash` **12f (0.20 s)** before a beam fires, a melee hit lands or a bolt reaches the player's locked position.
- Every red attack draws its exact hit area on the floor from frame 0. Giant attacks use 2D warning audio. Show an edge-of-screen indicator with the same color and icon for any off-screen attacker, including turrets and drones. Keep warning audio un-ducked.
- Clear telegraphs and hostile effects on break, stagger, player death or reset. Never change an attack's color. Deployment, misfire and banter never use white or red telegraph overlays.

## 4. Shared attack table

Timings are **startup / active / recovery in seconds**. Posture is base posture: player posture on an unblocked hit, and Vela's posture on a normal parry. Multiply by 1.5 for a perfect parry.

| Attack | Phase | Telegraph | Startup / Active / Recovery (s) | HP damage | Posture | Hit area | Counterplay |
|---|---|---|---|---|---|---|---|
| **V1 Prism beam** | 1, 2, 3 | **White `#FFFFFF`**. Lantern opens; thin white line on the floor; prism chime | **0.90 / 0.15 / 0.90** | 18 | 25 (perfect 37.5) | Straight beam, 40 m long, 1.2 m wide, 0–2.0 m high | Parry as it fires; perfect parry reflects. Sidestep, or jump over it |
| **V2a Paired prism — first** | 1, 2, 3 | **White `#FFFFFF`**. Lantern tilts left; white line | **0.90 / 0.15 / —** | 12 | 18 (perfect 27) | As V1 | Parry or sidestep. A parry on the first beam does not cover the second |
| **V2b Paired prism — second** | 1, 2, 3 | **White `#FFFFFF`**. Lantern tilts right; new white line | **0.60 / 0.15 / 1.00** | 12 | 18 (perfect 27) | As V1, re-aimed | Fresh parry, or sidestep again |
| **V3 Forked prism** | 2, 3 | **White `#FFFFFF`**. Lantern splits into three lenses; three white lines | **1.10 / 0.15 / 1.10** | 20 | 26 (perfect 39) | Three simultaneous straight beams at **−30°, 0°, +30°**; each 40 m long, 1.2 m wide, 0–2.0 m high. The center beam aims at the player. Overlapping beams count as one hit | Parry, which reflects one beam; stand in a gap between lines after they lock; dash across; or jump over |
| **V4a Gravity well** | 1, 2, 3 | **Red `#E0402F`**. Vela tosses a small gravity puck; red circle; inward chevrons; gravity hum | **0.80 / 1.00 / —** | 0 | 0 | Circle **radius 4 m**; pulls during the 1.00 s active period (§4.2) | Run or dash out. The well itself deals no damage |
| **V4b Gravity slam** | 1, 2, 3 | **Red `#E0402F`**, same circle from V4a's first frame; fills inward | **No additional startup; fires immediately after V4a, 1.80 s after the red warning began / 0.20 / 1.00** | 20 | 28 | The same 4 m circle, at **every height** | Leave the circle before impact, or dash through the impact with i-frames. Jumping does not clear it |
| **V5 Wrench strike** | 1 | **White `#FFFFFF`**. Raises the wrench overhead; white arc | **0.60 / 0.15 / 0.80** | 14 | 20 (perfect 30) | 120° arc, 3.0 m reach | Parry or back off |
| **T1 Turret bolt** | 1, 2, 3 | **White `#FFFFFF`**. Turret barrel and white ring on the bolt | **0.80 / flight, max 2.50 / 0.40** | 10 | 12 (perfect 18) | 14 m/s, straight, radius 0.3 m, range 24 m | Parry toward the turret; perfect parry reflects. Sidestep or destroy the turret |
| **T2 Drone bolt** | 2, 3 | **White `#FFFFFF`**. Drone dips; white ring; rising buzz | **0.70 / flight, max 2.50 / 0.40** | 6 | 10 (perfect 15) | 12 m/s, straight, radius 0.3 m, range 20 m | Parry, sidestep, or cut the drone down |
| **Titan: giant palm sweep** | 2, 3 | **Red `#E0402F`** | **1.10 / 0.30 / 1.00** | 22 | 30 | 140° arc; 10 m in P2, 16 m in P3; 0–1.6 m high | Jump or dash through |
| **Titan: giant stomp** | 2, 3 | **Red `#E0402F`** | **1.20 / 0.20 / 1.10** | 24 | 32 | Local circle only; radius 4 m in P2, 5 m in P3; 0–3.0 m high | Leave the circle or dash out; jumping does not clear it |
| **Titan: giant punch** | 2, 3 | Indigo fist glow, then **white `#FFFFFF`** parry flash | **1.20 / slow-mo prompt / 1.20** | 35 if missed | 50 | Right fist reaches the player anywhere | Spectacle parry within 0.60 s real time, or 0.90 s with assist |
| **Titan: finger flick shockwave** | 3 | **Red `#E0402F`** | **1.00 / up to 1.50 / 0.90** | 18 | 25 | Ring expands at 14 m/s to the rim; 0–0.8 m high | Jump over it |
| **Titan: double giant punch** | 3 | As giant punch, twice | **Each 1.20 / slow-mo prompt; 0.60 s gap; last recovery 1.40** | 35 each | 50 each | As giant punch | Two spectacle parries |

- Run timings in fixed 60 Hz steps, as in the Astra doc. All timings above are whole frames at 60 FPS; for example, 0.15 s = 9f and 0.20 s = 12f.
- Parrying a beam, bolt or wrench strike does not stop the next hit of V2. Only a break or the three-perfect-parry stagger interrupts the string. As in the Astra doc, parrying a ranged attack causes no separate recoil.
- The gravity slam is a local hit. It creates **no traveling shockwave**; the finger flick remains the only traveling shockwave in this arena.
- Shared Titan moves, including giant-punch timing, assist, knockback and camera, are unchanged from `boss-sector3-astra.md` §4 and §4.2. Use Vela's indigo instead of Astra's gold for the fist glow.

### Tracking and movement during attacks

- Beams track the player during startup and **lock 0.30 s before firing**. The locked line flashes with `OnTelegraphFlash` 0.20 s before firing and does not move again. Wrench strike locks its direction 0.20 s before impact.
- In P2–P3, beam lines are drawn from the floor point below the lantern toward the player. The visible beam comes down from the lantern and becomes a horizontal **0–2.0 m** hit area over the floor; the floor decal is the authoritative hit area. Use the same width in every phase.
- Bolts aim at the player during startup, lock **0.20 s** before firing and do not home. Their height follows a grounded target at 1.0 m, so jumping over a bolt also avoids it.
- Giant stomp tracks until 0.40 s before impact, then locks, as in the Astra doc.
- Vela stands still during startup, active frames and recovery. Movement and rotation never carry her outside the arena.

### 4.1 Beam reflections

- A **perfect parry** reflects a prism beam or bolt. A **normal parry or guard** destroys it.
- Reflected beams and bolts travel at **18 m/s**, deal **2× their HP damage**, and add no extra posture beyond the parry posture already given. Reflected effects use indigo and cyan with the reflected-projectile spark; they are no longer enemy attacks.
- **Reflected Vela beam (V1–V3):** if the player is manually locked onto a gadget, the beam hits that gadget. Otherwise it hits the **nearest active gadget** to the player, if any. After hitting one gadget, it continues to **Vela's nearest giant or human hurtbox**. If there are no gadgets, it goes straight to Vela. It deals its full reflected damage to the one gadget and to Vela. Reflected V1 damage is 36, V2 is 24 and V3 is 40, so each destroys any turret or drone.
- **Reflected turret or drone bolt:** returns to the gadget that fired it. A turret bolt returns for **20 HP**, destroying that turret; a drone bolt returns for **12 HP**, destroying that drone.
- If the chosen gadget was destroyed before the reflection arrives, a reflected Vela beam goes to Vela; a reflected gadget bolt ends harmlessly.
- Reflected damage can force a break but never kills Vela.

### 4.2 Gravity well and the acrobatics pack

1. **0.00–0.40 s:** the red circle appears and its center follows the player's floor position.
2. **0.40 s:** the center **locks** at the player's floor position and never moves again. The gravity hum rises in pitch. At this moment, one lime chevron appears just outside the circle on the side toward the arena center, marking an exit toward open floor. If the center is within 1 m of the arena center, put the chevron on the side away from Vela.
3. **0.40–0.80 s:** warning continues; no pull yet.
4. **0.80–1.80 s:** the well pulls the player horizontally toward its center at **2.5 m/s in P1 and P2**, and **3.0 m/s in P3**. The pull applies only while the player's horizontal center is **inside or on** the 4 m circle. At the exact center the pull is zero.
5. **1.80 s:** the pull stops completely. **1.80–2.00 s:** the slam hits once if the player is inside or on the circle.
6. The well and its decal disappear. Only one well can exist at a time.

| Player movement | Interaction with the well |
|---|---|
| Run, 8.0 m/s | Add the pull as a separate horizontal velocity; do not change base movement values. Running straight out gives **5.5 m/s** net in P1–P2 or **5.0 m/s** in P3. From the center, leaving takes about **0.73 s** or **0.80 s**, within the 1.00 s pull. The pull does not build up momentum; it ends on the frame the player leaves |
| Dodge dash and air dash | During the **0.18 s** dash, ignore the pull entirely. The dash keeps its full **5.0 m**, so one outward dash from the center exits the well. I-frames remain **0.00–0.20 s**. If the dash ends inside the well and the pull is still active, resume the pull. The well does not consume or restore dash charges |
| Jump and double jump | The same horizontal pull applies in the air. Vertical jump physics are unchanged, and the well adds no vertical force. Jumps clear beams but **not** the gravity slam, which covers every height. Moving outward while jumping still works |
| Wall run | Apply only the component of the pull along the wall tangent. The well itself does not detach the hero; existing wall-run end conditions still apply. The hero can wall-jump or dash out immediately |
| Wall jump | Keeps its launch velocity, **6 m/s away from the wall** plus any tangent, with the horizontal pull added. A wall jump can carry the hero out of the well, but it has no i-frames |
| Cliff dive | The dive keeps descending at **10 m/s**. Add the horizontal pull to its forward movement of up to **4 m/s**. Because forward speed alone may not escape a P3 pull, the hero can self-catch or air-dash out |
| Self-catch | Keeps its **3 m forward over 0.30 s**, with the horizontal pull added during that glide. Self-catch still prevents fall damage on a marked hard floor and still gives **no combat i-frames**. The well never cancels a self-catch or consumes its once-per-airtime use |

- The current Crown Spire arena has a flat floor and a 4 m CR7 perimeter that is **not** marked `WallRunnable`. Do not add walls, platforms or dive floors for Vela. The wall-run and dive rules above define controller behavior if a marked surface is added later; normal floors in this arena cause no fall damage.
- The well does not reset double jump, air dash or self-catch, and does not reverse the hero's facing, lock inputs, rotate the camera or stop parrying and attacking. If the player is staggered, the pull still applies unless the player is outside.
- **Rim safety:** at lock, the player is at the center of the well. The straight path from any point in the arena toward the arena center stays on the floor, and the exit chevron marks that path. If the player runs against the perimeter, slide along it normally. While the player is within **1.0 m** of the perimeter, apply **no pull**, so the well cannot pin him there.
- Clamp all movement to the arena boundary. The well does not pull Vela, turrets or drones.
- On break, stagger, misfire, deathblow, player death or reset, remove the well and its pull immediately.

## 5. Turrets and drones

| Rule | Turret | Drone |
|---|---|---|
| Availability | P1, P2, P3; MVP and Target in the full-scope plan | P2 and P3; **Target** |
| Maximum | **2** at once, in every phase | **1** in P2, **2** in P3 |
| HP | **20** (GDD §6.4) | **10** |
| Size and position | 0.8 m wide, **0.8 m** tall tripod; stays this size in Titan phases | 0.6 m wide mechanical drone, hovering with its center **1.3 m** above the floor |
| Lifetime | **16 s**, then folds away harmlessly | **12 s**, then flies off harmlessly |
| Attack | T1 turret bolt; fire attempt every **3.0 s** in P1–P2, **2.5 s** in P3 | T2 drone bolt; fire attempt every **3.5 s** |
| Posture and deathblow | No posture meter and no deathblow prompt. Destroyed when HP reaches 0 | Same |

### 5.1 Deployment

- Vela deploys one gadget during a neutral interval with a harmless **0.60 s** toss. Deployment shows only indigo and lime effects. Reserve the slot when deployment starts, so the count never exceeds the limits.
- First deployment in each phase can start after Vela's first attack ends. Wait at least **3.0 s** between deployments. P1's second turret can deploy no earlier than **6.0 s** into combat.
- When a slot is free, alternate priorities: fill turret slots first, then drone slots. Skip deployment while all slots are full.
- **Placement:** put the gadget **4.0 m** from the player, in the direction toward Vela, offset **40°** to the left or right. Alternate sides. Keep it at least **3 m** from other gadgets, at least **1 m** outside Vela's body collider and within **21 m** of the arena center. If that point is invalid, try 4.0 m at ±70°; if those are also invalid, skip this deployment. This keeps gadgets on the same side as Vela so the player can face them.
- Drones drift sideways around their deployment point within **1.0 m** and remain at 1.3 m height. They never dive or make contact attacks.
- Gadgets have trigger hurtboxes only. They do not block the player, Vela, beams, bolts or the camera, and they are not cover. They deal no contact damage.

### 5.2 Destroying gadgets

| Method | Turret | Drone |
|---|---|---|
| **Reversed Tide quick draw** (V / D-pad Right) | **One use** destroys it: 20 damage, or 28 from level 8 | **One use** destroys it |
| **Perfectly parried and reflected prism beam** | **One reflection** destroys it (24–40 damage) | **One reflection** destroys it |
| **Reflected turret or drone bolt** | Its own reflected bolt destroys it (20) | Its own reflected bolt destroys it (12) |
| Light attacks | Two lights, or Light 3 alone is 14 and needs a second hit | **One light**, since every light does at least 10 |
| Heavy | **One heavy** (25) | **One heavy** |
| Earlier stolen abilities | Use normal ability damage | Use normal ability damage |

- Reversed Tide hits up to **3 targets** in its 3.0 m × 1.5 m area. Give gadgets priority within that area, then Vela, while keeping the existing cap. If Vela and gadgets together number three or fewer, all are hit.
- Pressing Lock-on defaults to Vela. Allow the player to switch manually to a nearby gadget; when that gadget is destroyed, lock-on returns to Vela. Never switch automatically to a gadget.
- Destroying a gadget immediately cancels its warning and any of its bolts still in flight. It bursts into small mechanical parts and indigo sparks.
- Gadgets drop **no XP/scrap and no refills**, so the fixed progression totals in GDD §10.5 stay unchanged. Destroying one gives Vela **no posture damage**; the reward is removing its fire.
- The player does not have to destroy any gadget to win.

### 5.3 Firing schedule and fairness

- **One gadget attack at a time.** A gadget takes the shared token when its warning starts and releases it when its bolt ends.
- A gadget may start an attack only during Vela's **Recovery** or **Idle**, never during her red attacks, giant punches, deployment, misfire, breaks, staggers, deathblows or transitions.
- While a gadget holds the token, Vela remains in Idle instead of starting another attack. This prevents a gadget bolt from landing during a red attack or the giant-punch prompt. If a gadget's cooldown is ready but it cannot fire, wait and try again; do not stack missed shots.
- Alternate between ready gadgets; the gadget that has waited longest fires first. A gadget beyond its attack range does not fire.
- **Break or stagger:** cancel all gadget warnings and bolts. Surviving gadgets hold fire until Vela recovers, then wait **1.0 s** before firing.
- **Misfire:** cancel gadget warnings and bolts; all gadgets hold fire for the full 2.0 s opening.
- **Deathblow or phase transition:** at the start of any deathblow, remove every gadget harmlessly. Clear gadgets and projectiles on final deathblow, player death, scene unload and retry.
- Gadget lifetimes pause during breaks, staggers, misfires and pause.

## 6. AI behavior and misfire

### 6.1 Spacing and selection

| Phase | Preferred behavior | Neutral interval |
|---|---|---|
| P1 | Keep **8–14 m** away; glide back if the player is within 5 m, or use wrench strike | **0.90 s** |
| P2 | Rarely reposition; walk toward the player if farther than 14 m from her body | **1.00 s** |
| P3 | Rarely reposition; walk toward the player if farther than 16 m from her body | **0.80 s** |

Weights are relative. Filter out moves that are on cooldown, out of range or unavailable in the current phase. Cooldown starts when the move ends or is interrupted.

| Move | Selection range | P1 | P2 | P3 | Cooldown |
|---|---|---:|---:|---:|---:|
| V1 Prism beam | 3–40 m | 30 | 10 | 10 | 2.0 s |
| V2 Paired prism | 4–40 m | 25 | 15 | 15 | 5.0 s |
| V3 Forked prism | any | 0 | 15 | 20 | 6.0 s |
| V4 Gravity well and slam | 0–24 m | 25 | 15 | 15 | 6.0 s |
| V5 Wrench strike | 0–3.5 m | 20 | 0 | 0 | 2.0 s |
| Giant palm sweep | 0–10 m (P2), 0–16 m (P3) | 0 | 12 | 10 | 4.0 s |
| Giant stomp | 0–14 m (P2), 0–20 m (P3) | 0 | 13 | 10 | 5.0 s |
| Giant punch | any | 0 | 20 | 10 | 8.0 s |
| Finger flick shockwave | any | 0 | 0 | 5 | 6.0 s |
| Double giant punch | any | 0 | 0 | 5 | 12.0 s |

- Opening sequence in P1: **V1 Prism beam → deploy first turret → V4 Gravity well → free selection**. If the gadget module is disabled, go from the opening V1 directly to V4.
- P2 opens with **giant palm sweep**; P3 opens with **finger flick shockwave**. If the player is out of range for the P2 palm sweep, open with V1. The first giant punch of P2 comes no earlier than the third attack.
- Do not use the same move more than twice in a row unless it is the only valid move. Do not use two red attacks back to back, and do not use two giant punches (single or double) back to back. Use a combat RNG separate from the lineup RNG.
- **Anti-turtle:** if the player holds guard beyond 6 m for 2.0 s, prefer V2 or V4. If the player stays within 3.5 m in P1 for 1.5 s, prefer V5. If the player stays beyond 20 m in P2–P3 for 3.0 s, prefer giant punch. Anti-turtle cooldown **6.0 s**; always show the full telegraph.
- Player attacks do not interrupt Vela's moves or recovery unless they cause a posture break or reduce HP to 0.

### 6.2 Misfire opening

- **Every 12 s**, one invention misfires and Vela spends **2.0 s** fixing it, fully open to hits (GDD §6.4).
- Start the timer when each phase's combat starts. Measure **12 s from the start of one misfire to the start of the next**, so the 2.0 s repair is included. First misfire of a phase: **12.0 s**.
- At **11.0 s**, play a quiet sputter; the device that will misfire shows lime and indigo sparks. This is not an attack warning.
- At **12.0 s**, cancel any current Vela attack, gravity well, gadget warning and gadget bolt, and enter **Misfire**. If a damaging attack is in its active frames, or a giant punch is in wind-up or spectacle, defer the misfire until that active period or the whole giant-punch move ends. Also defer until post-break armor ends. When a deferred misfire starts, measure the next 12 s from that actual start.
- Choose the misfiring device at 11.0 s in rotation among active gadgets: first turret, second turret, then drones. If that device is destroyed before the misfire starts, choose another active gadget. If no gadget exists, or the gadget module is disabled, **her prism lantern misfires**. The chosen device sputters and shuts off for the repair; misfire does not destroy it.
- In P1 she stands in place and knocks the device's control unit on her hip rig with her wrench. In P2–P3 she kneels and lowers her right gauntlet, reusing the gauntlet-down pose as a harmless animation; her feet and legs remain hittable throughout. This pose does **not** allow a deathblow.
- Player hits during the repair deal normal HP and posture damage and do not end the repair early, unless they break her. A break replaces the remaining repair.
- Pause the misfire timer during stagger, break, deathblow, transition, intro, player death and pause. Reset it to 0 at the start of each phase and on retry.
- The repair is a safe opening: no gadget fires during it.

### 6.3 Three perfect parries in a row

- **3 perfect parries in a row → stagger for 1.5 s**, with free hits. Count Vela's attacks, gadget bolts and spectacle parries across moves.
- A normal parry, guard or received hit resets the count; dodges, jumps and misses leave it unchanged. Reset on stagger, break, phase change and retry. Apply posture first; if that parry fills posture, enter Broken instead.
- In P2–P3 she stumbles onto one knee with the right gauntlet on the floor. This is not a deathblow opening. During armor, perfect parries protect the player and give Focus but do not add to the count.

## 7. Intro, phases, deathblow and gear-tear

### 7.1 Intro

Place the player at arena-local **(0, 0, −18)** and Vela at **(0, 0, 0)**.

- **First intro: 6.40 s**, 4 bars at 150 BPM. From 0 to **3.20 s**, Vela turns from the CR8 core, polishes her round glasses and raises the prism lantern, which pops with one harmless lime spark. At **3.20 s**, show the nameplate **Vela — Sector 3**. From **3.20 to 6.40 s**, she pats the hip turret rig and looks toward the core. The core is not absorbed during the intro.
- Play `bossIntro`, then the shared sector line **"The Titan Core answers to whoever guards this spire."**
- **Retry intro: 3.20 s**, nameplate at start, no repeated lines, skippable after 0.5 s. The first intro is skippable only after the first viewing.
- Both fighters are invulnerable during the intro.

### 7.2 Phases, breaks and deathblows

- Each next phase starts only after a deathblow removes the current segment. Reaching 0 HP alone forces a break and does not change phase.
- **P1 break:** standard boss deathblow, within 2.2 m, or 6.0 m for a forced break.
- **P2–P3 breaks:** shared Titan gauntlet-down. At 0.00 s cancel attacks; at **0.50 s** the right gauntlet lands and exposes the core **1.5 m** above the floor. Use the placement, ranges and camera in GDD §8.3. The deathblow strikes only the mechanical core.
- **Transitions:** both last **6.40 s** from the start of the non-final deathblow. P1→P2: Vela moves to the growth marker **(0, 0, 12)**; growth starts at **0.90 s**; the core locks into her right gauntlet at **1.72 s** (`OnTitanCoreAbsorbed`); growth to ~8 m ends at **3.30 s**. P2→P3: she grows in place to ~15 m with no second absorb. Both fighters are invulnerable throughout. Start **1.0 s armor** at 6.40 s, with posture 0 and a full next segment.
- Reset gadget and misfire timers at each phase. No gear-tear after a non-final deathblow.
- Giant framing stays tasteful: she attacks with her hands, feet and gadgets. Break, kneel and shrink poses are neutral and balanced.

### 7.3 Defeat and gear-tear

1. Final deathblow on segment 3: at **0.40 s** the Titan Core cracks. At **0.90 s** she begins shrinking back to human scale; fire `OnBossShutdown`. The shrink lasts **1.2 s** and ends at **2.10 s**. Deathblow and shrink cannot be skipped.
2. At **2.10 s**, start the **2.50 s** gear-tear beat from GDD §2.2.
3. The hero's cyan astral left hand tears free her **gadget rig: the prism lantern housing and the hip turret rig**, with the folded drone bays, as one mechanical assembly. Keep `gearId = prism_lantern`. Remaining Titan armor shrinks with her; do not recreate any Titan component already removed. Only armor and tech come off.
4. At **0.90 s** into the beat, swap her in the burst of parts and light to her **opaque full-coverage plug suit**, neck to gloves and boots, with no cut-outs. Frame only the hand and the gear.
5. At **1.00 s**, she says, annoyed: **"Hey, that's mine! Do you know how many hours that took?"**
6. At **1.30 s**, the rig is refitted onto the hero. Grant **Field Prism** and **120 XP/scrap** once. Slot 3 grants no traversal power.
7. At **1.80 s**, play her defeat line. At **2.50 s**, restore control, open the exit and create the post-boss checkpoint. Then play the existing operator comm and the chosen girl's message.

**Field Prism (GDD §10.2), unchanged:** the hero deploys **one small turret** at his position for **6 s**. It fires at the nearest visible enemy within **10 m** once per second, for **6 shots** of **4 HP / 3 posture** each (**24 / 18** total). Maximum one turret; **20 HP**. Cooldown **10 s** from deployment. Input is the equipped ability slot: **F / RT** in MVP, or F, R, C / RT, LT, D-pad Down in Target. MVP auto-equips the new ability; Target fills an empty slot.

- The hero does not gain Vela's gravity pull or Titan growth. Field Prism is **Target tier**, next priority after MVP. If it is not built, the MVP gear-tear still stores the gear cosmetically and gives 120 XP/scrap.
- Friendly turret shots use indigo, lime and cyan astral traces, with no white or red enemy telegraphs. Enemies cannot parry them; a Bulwark's frontal shield blocks them. The deployed turret does not block other abilities. It is destroyed during each Heptarch phase transition, and the Heptarch ability damage modifiers and cap still apply. Free printer refinements scale its damage by +20% and +40%.
- Skipping, pausing and quitting follow GDD §2.2: every reward and event happens exactly once.

### 7.4 Player death and retry

Respawn at **CP2** in the boss-gate vestibule and keep scrap. Reset all three segments to 320 HP, posture 0, Phase 1 at human scale, core back in CR8, gauntlet removed, same girl, no rewards, assist miss count 0 and time scale 1. Remove all gadgets, wells and projectiles. Restore her normal fight outfit and gadget rig.

## 8. Arena requirements

Use the shared Crown Spire arena in `sector3-greybox-spec.md` §9 without moving its elements. Arena centre in sector coordinates: **(23.81, −48, 77)**.

| Item | Requirement |
|---|---|
| Floor | **48 m diameter** flat circle (radius 24 m), used for all three phases. No cover, pits or decorative rings |
| Hazards | **None in any phase.** Gravity wells and gadgets are temporary boss attacks, removed when they end. The Sector 3 energy rings stay on the traversal route only |
| Entry and exit | Entry C23 at 180°, local (0, 0, −24); exit CR10 at 90°, +X. Keep a clear path to both |
| Core and marker | CR8 Titan Core housing behind the back rim at 0°; P1→P2 growth marker (0, 0, 12) |
| Perimeter | CR7, 4 m tall, invisible collision to 8 m. Open above for at least 30 m |
| Look | Neutral floor. Vela changes only small Sector 3 boss accents and the Titan Core accent to indigo `#2F55D4`. No persistent red decoration |

### 8.1 Lock-on and camera

- Lock-on release and reacquisition: **52 m** in every phase, measured horizontally to Vela's root. The hero can lock onto her anywhere in the arena.
- P1 uses the normal camera, 4.5 m behind. P2: **6 m** back, target 5 m above her feet, aim 3 m. P3: **8 m** back, target 10 m above her feet, aim 4.5 m. Blend over 0.8 s.
- Gadgets never block the camera. Fade gadgets between the camera and the hero if they obscure floor decals; fading does not change their hurtboxes.
- Keep the floor decals visible when the hero is airborne after a double jump. The giant-punch and deathblow cameras keep priority.

## 9. Animation list

Reuse the shared adult humanoid rig, the Conductor clips and all 23 Titan clips listed in `boss-sector3-astra.md` §9.

| Group | Vela implementation | New clips |
|---|---|---:|
| Locomotion | Reuse shared Conductor idle, glide and backstep | 0 |
| Prism beams | Reuse Conductor lance aim and fire; upper-body lantern raise `vela_lantern_raise` | 1 |
| Gravity well and slam | New puck toss; reuse existing cast for the slam | 1 |
| Wrench strike | Reuse a shared overhead strike, retimed | 0 |
| Gadget deployment | Reuse the puck toss or a shared throw | 0 |
| Misfire repair | New 2.0 s wrench repair loop; in Titan phases reuse gauntlet-down pose with an upper-body repair layer | 1 |
| Intro | Reuse shared intro and add a glasses gesture as an optional Target clip | 0 in MVP |
| Reactions, break, deathblow, growth, shrink, defeat, gear-tear | Reuse shared framework clips | 0 |
| **MVP total** | | **3** |

Target extras: an intro with the glasses gesture and a short talking gesture during neutral intervals. Gestures never hide a telegraph. Facial poses: eager explanation, startled misfire and annoyed defeat, using shared blend shapes.

## 10. Unity implementation notes

### 10.1 ScriptableObjects and assets

| Asset | Fields / use |
|---|---|
| `Assets/_Game/Resources/Boss/Sector3.asset` | Keep shared values: `arenaDiameter = 48`, `healthSegments = 3`, `hpPerSegment = 320`, `posturePerPhase = [100,140,160]`, `scrap = 120`, `lockOnReleaseDistance = 52`, Titan module enabled, no hazards |
| `BossArchetypeData` | Create a separate Vela asset; do not edit Astra's move data. `musicBpm = 150`, intro 6.40 s, retry 3.20 s, misfire interval 12 s and repair 2.0 s |
| `BossMoveData` / `BossHitData` | V1–V5 and T1–T2 timings, damage, posture, telegraph, hitboxes and tracking lock time; reference shared Titan moves unchanged |
| `Assets/_Game/Resources/Girls/Vela.asset` | Preserve `id = G7` and `gearId = prism_lantern`; set slot 3, indigo `#2F55D4`, detachable gear group and stolen ability Field Prism |
| `VelaGadgetModule` | Separate optional component or prefab: `enableTurrets`, `enableDrones`, limits per phase, HP, lifetime and placement values. Pool **2 turrets and 2 drones** |
| Gravity controller | Add one external horizontal velocity input to the player controller, applied after normal movement integration. Collision and arena clamping happen afterward. Clear it explicitly when the well ends |

- Derive telegraph color from `parryable`. Runtime state must not write back into ScriptableObjects.
- If the gadget module reference is missing, treat it as disabled and do not throw errors.
- **Validation:** white startup ≥ 0.33 s; red startup ≥ 0.80 s; every phase has at least one white and one red attack; no more than 2 turrets; no more than one gadget attack at a time; no more than one gravity well; no arena hazards; only the segment 3 deathblow ends the fight.

### 10.2 State machine

| State | Enter / exit |
|---|---|
| Dormant → Intro → Idle | Gate trigger → intro ends → combat |
| Idle / Approach | Neutral interval → Deploy, Telegraph or Misfire; wait here while a gadget holds the attack token |
| Deploy | 0.60 s harmless deployment → Idle |
| Telegraph → Attack → Recovery | Startup → active hit → next hit or Recovery → Idle |
| Gravity well | V4a warning → pull → V4b slam → Recovery |
| **Misfire (new)** | 12 s timer → 2.0 s repair → Idle; break → Broken / ForcedBroken |
| Spectacle states | Reuse Astra's giant-punch states |
| Staggered | 1.5 s → Idle |
| Broken / ForcedBroken | Deathblow, or normal-break timeout → Idle with armor |
| Deathblow | Segment 1 or 2 → PhaseTransition; segment 3 → Shrink |
| PhaseTransition | Ends 6.40 s after non-final deathblow start → Idle with armor |
| Shrink → GearTear → Shutdown | 1.2 s shrink → 2.50 s gear-tear → terminal |

Drive hitboxes from the fixed 60 Hz combat clock. Animation events are cosmetic except the hero's `OnDeathblowImpact`. Breaks take priority over misfires, and misfires take priority over normal attacks except for the deferred cases in §6.2.

### 10.3 Events for audio, VFX, UI and camera

Reuse every shared event in `boss-sector3-astra.md` §10.3, including intro, telegraphs, parries, Titan growth, giant punch, gauntlet-down, shrink and reset. **ParryResolver remains the only source of contact audio.** New events below are **PROPOSED**; proposed audio clip names are mapping keys.

| Event | Payload | Vela hook |
|---|---|---|
| `OnEnemyAttackStarted` | `bossId, attackId, telegraphColor` | Primary `telegraph_white` or `telegraph_red`. Add quieter `vela_prism_chime` for beams or `vela_gravity_hum` for the well |
| `OnEnemyAttackActive` | `bossId, attackId` | Beam release, wrench swing or gravity slam |
| `OnParryResolved` | result, attacker, defender, attackId | Contact audio and VFX; start reflected beam or bolt on a perfect parry |
| `OnVelaGadgetDeployed` (**new**) | `bossId, gadgetId, type, position` | `vela_turret_deploy_clack`; start `vela_drone_buzz` loop for a drone |
| `OnVelaGadgetRemoved` (**new**) | `bossId, gadgetId, reason`: Destroyed, Expired, Cleared | Destroyed: mechanical burst. Stop the drone loop in every case |
| `OnVelaGravityChanged` (**new**) | `bossId, state`: Warning, Locked, Pulling, Slam, Ended; center, radius | Start, raise pitch at lock, and stop `vela_gravity_hum`. Ended always clears the player's pull |
| `OnVelaMisfireWarning` (**new**) | `bossId, deviceId` | At 11.0 s: `vela_misfire_sputter`, lime and indigo sparks |
| `OnVelaMisfireStarted` / `OnVelaMisfireEnded` (**new**) | `bossId, deviceId, interrupted` | 2.0 s repair; `vela_wrench_clank` at the end if completed |
| `OnBossBroken` | normal or forced | Cancel gadgets' attacks and gravity well; break sparks |
| `OnGiantPunchWindupStarted` | `bossId, strike index` | Rumble; fist glow **indigo `#2F55D4`** |
| `OnTitanCoreAbsorbed` | girl id | Shared core sound; indigo core accent |
| `OnVelaBanter` (**new**) | `girlId, hookId, subtitle` | Portrait subtitle. Subtitles alone are sufficient for MVP |
| `OnBossGearTearStarted` / `OnBossGearTear` / `OnBossStrippedState` | `bossId, gearId`; stripped state as in GDD §2.2 | Tear prism lantern housing and hip turret rig |
| `OnBossGearAcquired` / `OnAbilityAcquired` | Gear; `abilityId, girlId, slot` | `OnAbilityAcquired(FieldPrism, G7, 3)` when the ability is built |
| `OnEncounterReset` | reason | Stop all Vela audio, clear gadgets, wells and projectiles, restore camera and time scale |

### 10.4 Banter hooks

Keep the existing main lines from `Vela.asset`. New lines below are **PROPOSED**. Use `{chosen}` for the chosen girl.

| Hook | Trigger | Line | Limit |
|---|---|---|---|
| `kidnapping` | Intro kidnapping | "Capture prototype, mark seven. Activate!" | Once |
| `bossIntro` | First intro | "Does {chosen} know you're testing my equipment without a permit?" | Once per fight |
| `phaseChange` | P1→P2 | "Fascinating. Adding that to my notes." | Once |
| `velaPhase3` | P2→P3 | "The core tripled my output! Technically. The dial is a little loose." | Once; fall back to `phaseChange` in MVP |
| `velaFirstTurret` | First turret deployment | "Meet the assistants. They're unpaid, but very punctual." | Once per attempt |
| `velaFirstReflect` | First reflected prism beam | "You reflected my prism? Do you know how long calibration takes?" | Once per attempt |
| `velaGadgetDestroyed` | First gadget destroyed by the player | "That's coming out of the research budget!" | Once per attempt |
| `velaMisfire1` | First misfire | "Hold on, that's not in the manual. I wrote the manual!" | Once per attempt |
| `velaMisfire2` | Later misfire | "Minor variance! Completely intentional variance!" | Once per attempt |
| `velaGravityEscape` | First escape from a gravity slam using double jump, air dash or another acrobatic move | "Airborne escape recorded. Could you do it again, for the data?" | Once per attempt |
| `gearTearReaction` | Gear-tear 1.00 s | "Hey, that's mine! Do you know how many hours that took?" | Once |
| `defeat` | Gear-tear 1.80 s | "{chosen} designed half these locks herself. Odd, isn't it?" | Once |
| `finalOperator` | If Vela is a final-engine operator, not this boss | "Careful, that arm is still under warranty." | Shared operator rules |

General banter cooldown is **12 s**, with one subtitle at a time. Phase, defeat and gear-tear lines take priority; drop a lower-priority line rather than queueing it. Banter never pauses combat or changes timing. Keep all lines original, adult and livestream-safe.

## 11. MVP vs Target and modular turrets

The schedule is **full scope, no cuts**. Build toward the complete fight. The turret module is still a separate piece so development can start without it and it can be deferred late if REX MODE approves that fallback.

| Piece | MVP (planned) | Target |
|---|---|---|
| Three phases, Titan growth and giant punch | Yes | Yes |
| V1 prism beam, V2 paired prism, V4 gravity well and slam, V5 wrench strike | Yes | Yes |
| V3 forked prism | No; redistribute its weights to V1 and V2 | Yes |
| Turrets | **Up to 2**, through the separate gadget module | Up to 2, same rules |
| Drones | No | 1 in P2, 2 in P3 |
| Misfire every 12 s | Yes; lantern misfires if no gadget exists | Yes; rotates through gadgets |
| Gear-tear and 120 XP/scrap | Yes | Yes |
| Field Prism | Store gear cosmetically if not built, per GDD §10.2 | Yes |
| Banter | Existing main lines; extra lines optional | All lines |

**Build order:**
1. Core Vela fight on the shared Titan framework: beams, gravity well, wrench strike, lantern misfire, phases and gear-tear. Keep Astra's placeholder kit as the interim fallback until this core works.
2. Add the turret module with greybox turrets and enable it in both MVP and Target.
3. Add drones, forked prism, Field Prism and presentation extras.

**Late fallback, only with REX MODE's approval:** set `enableTurrets = false` and, if needed, `enableDrones = false`. Vela keeps her own beams, gravity well, misfires, Titan phases and rewards. Do not increase her HP or damage to compensate. If turret deployment is disabled, skip that step in the opening sequence. This is a smaller fallback than the old schedule-check item, which replaced her whole MVP kit with Astra's Conductor moves; keep that full replacement only for the case where Vela's core fight is missing.

**Independent flags:** the enemy turret module and the hero's **Field Prism** ability have separate flags. They may share a turret mesh and bolt VFX. Disabling enemy turrets after the hero's ability is built does not remove Field Prism.

## 12. Tuning and playtest checklist

- [ ] Pick Astra: Vela spawns in slot 3. Pick every other girl: Astra spawns. Retry keeps the same girl.
- [ ] Verify 3 × 320 HP, posture 100 / 140 / 160, three phases, Titan growth to ~8 m and ~15 m, and deathblow-only kills.
- [ ] Verify every hit at 60 FPS; white startups ≥ 0.33 s, red startups ≥ 0.80 s, white `#FFFFFF`, red `#E0402F`.
- [ ] Beat the fight with grounded starter attacks, parries and dodges; repeat with the full acrobatics pack.
- [ ] Destroy turrets and drones with Reversed Tide, reflected prism beams and reflected gadget bolts. Check that normal parry and guard destroy incoming shots.
- [ ] Never exceed 2 turrets or the drone limit; gadget fire never overlaps a red attack, giant punch or misfire.
- [ ] Escape the gravity well from its center and near the rim by running, dashing, air dashing and jumping. Test wall run, wall jump, cliff dive and self-catch against the well in a controller test scene. Confirm the pull ends exactly when the player leaves or the well is cancelled.
- [ ] Confirm a misfire every 12 s with a safe 2.0 s opening, including when a giant punch defers it and when no gadgets exist.
- [ ] Disable the gadget module and complete the fight; remove the module reference entirely and confirm no errors.
- [ ] Lock-on holds anywhere in the 48 m arena at 52 m; no environmental hazards appear.
- [ ] Confirm intro 6.40 s, retry 3.20 s and transitions 6.40 s at 150 BPM, with and without music.
- [ ] Die during a gravity well and during gadget fire; retry at CP2 and confirm a clean reset.
- [ ] Complete and skip the gear-tear; quit and continue during it. Confirm one grant of Field Prism and 120 XP/scrap, and that Vela ends in her full-coverage plug suit.

## 13. Locked fighting style and open questions

Vela retains her locked style: **gadget and gravity fighter built around turrets; white prism beams; red gravity well and slam; up to two turrets and drones; misfiring inventions; talkative nerd**. Indigo **`#2F55D4`** remains her colour.

### Questions for Elf (The Nose Knows)

1. Can the prism lantern, its housing and the hip turret rig read as one detachable mechanical assembly for a single gear-tear, with the right gauntlet left clear for the Titan Core?
2. Which part should be most visible on the hero after refitting: a small prism lantern beside his shoulder or a folded turret pod on his belt?
3. Do small tripod turrets and low hovering drones have distinct silhouettes from Astra's effects and from the Sector 3 squad robots, especially when seen from the pulled-back Titan camera?
4. Does lime `#A6D93B` work for Vela's secondary accents and the gravity-well exit chevron, or should the chevron use another non-telegraph cue?
5. Should her Titan phases keep the turrets at normal size, as specified, or should the turret design gain a purely visual upgrade that still stays small enough to hit?
6. Is the misfire repair, where she taps her hip rig with a wrench, a strong enough recurring visual joke, and should the 15 m version reuse the same upper-body gesture?

*Written with Grok Bot, Jan 1, 2027.*
