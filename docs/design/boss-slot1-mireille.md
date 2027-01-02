# Boss #1 — Sector 1 Skybridge: Mireille, Second Slot 1 Substitute — Build Spec

> **Engine:** Unity URP. **Source:** GDD v0.6.5 draft, especially §2.2, §2.3, §4, §6.1, §6.4, §6.6, §7.2, §8, §8.1, §9.1 and §10.2; shared slot rules from `boss1-duelist-spec.md`; player moves from `player-controller-tuning.md`. Checked against `claude-mode` at `132d539`. If this spec and the GDD disagree, the GDD wins until the GDD adopts the change.
> **Values:** new timings, damage values, staging and other implementation details in this document are **PROPOSED**. Slot stats, the 0.40 s echo delay and the stance durations come from the GDD.
> **Scope:** **Fallback, MVP and Target.** Mireille is the second substitute in **Lian → Kaede → Mireille**. **No Titan phase.** Boss budget: **5.5 min**, including learning and retries, the same as Lian.
> **XP/scrap:** 1 scrap = 1 XP. Her defeat grants **80 XP/scrap**. Printer refinements are free.

## Build readiness

Checked read-only against `claude-mode` at **`9490059`**; Unity was not run. **BUILD-READY** means the rules can be coded and tested now; **NEEDS ART** means the finished presentation needs art or animation; **OPEN** means a design question remains.

### What exists in Unity

Mireille has only her `GirlData` asset, `Assets/_Game/Resources/Girls/Mireille.asset` (`G8`, `gearId = fencing_bracer`), a place in `BossSlotResolver.Slot1`, and the reward mapping to `SecondStep` in `GearTearSequence`. There is **no Mireille controller, echo component or `MireilleArchetype.asset`**.

If a saved lineup names Mireille, `GreyboxArenaBootstrap.EnsureDuelist()` does not give her her own identity: every slot 1 girl other than Kaede (`G5`) becomes `Lian_Duelist`, using `DuelistBossController`, `Boss/DuelistArchetype` and `Boss/Lian`. The fight is therefore Lian's, and its gear-tear grants Lian's gear and Command Sweep. Normal selection never picks Mireille, because `BossSlotResolver` only skips the picked girl: picking Lian gives Kaede, and every other pick gives Lian. Mireille can appear only through a saved fallback lineup or a future debug override.

| Part | Status | Current build and next step |
|---|---|---|
| Stats | **BUILD-READY** | `Boss/Sector1` supplies Lian with 2 × 300 HP and posture 100. Use the same sector for Mireille |
| M1 Curtain Thrust and echoes | **BUILD-READY** | Missing. Reuse Lian's thrust-flurry clips; build the shared echo system here |
| M2 Petal Turn and echoes | **NEEDS ART** | New pirouette clip; temporary: Lian's spinning clip with root rotation |
| M3 Rising Curtain | **BUILD-READY** | Missing. Reuse Lian's leaping-overhead clips with a thrust layer |
| M4 Encore Volley | **NEEDS ART** | Missing. Needs red phantom-rapier VFX; temporary: red floor markers |
| M5 En Garde and M5c Answering Point | **NEEDS ART** | New stance clip; temporary: Lian's low idle guard without telegraph colour |
| Echo system | **NEEDS ART** | Missing. Echo rules are settled; needs the phantom rapier mesh |
| Armor | **BUILD-READY** | Lian's controller has the separate 1.0 s armor. No super armor |
| Phase transition | **BUILD-READY** | Can reuse `DuelistBossController`'s 2.67 s transition |
| Arena use | **BUILD-READY** | Shared Skybridge arena; add Mireille's advance and lunge on the same floor |
| Gear-tear | **NEEDS ART** | Reward mapping exists but is unreachable while she spawns as Lian. Needs the detachable bracer, blade rig and rapier, and the usable Second Step attack |
| Character model | **NEEDS ART** | No Mireille gameplay model is spawned |
| Banter | **BUILD-READY** | Lines are in `Girls/Mireille.asset`; display them after spawning her as herself |
| Audio events | **BUILD-READY** | Lian's controller emits the shared attack events. Add `OnMireilleEcho`, `OnMireilleStance` and the other events in §10.3 |
| Art direction | **OPEN** | Elf's questions in §12, including the outfit choice; they do not block building the fight |

### Stub-replacement order for Unity

After every step, start a debug run with Mireille, finish both phases, check her rewards and test a retry. Leave Lian's and Kaede's fights unchanged.

1. In `GreyboxArenaBootstrap.EnsureDuelist()`, spawn `G8` on `DuelistBossController` with `Girls/Mireille` and a copy of Lian's content. Keep this as an interim stub so her own name, double jump, `fencing_bracer` gear and `SecondStep` reward are granted. Add a development-only override to reach her. Also make the existing-controller branch respect the saved lineup.
2. Create `Resources/Boss/MireilleArchetype.asset` and the **`MireilleEchoController` (PROPOSED)** from §10.1. Switch Mireille to **M1** with its echoes and **M3**, and enable both in both phases for this interim step.
3. Add M2, then M4, replacing any remaining copied moves.
4. Add M5 and M5c, then the Phase 2 third hits, §5 AI weights and links.
5. Clear echoes and the stance on break, deathblow, player death and retry; connect events and banter.
6. Implement Second Step and confirm double jump still works.
7. Swap in Mireille's model, final animations, echo VFX, detachable gear and specific audio. Mark her ready for fallback selection only after this unique kit passes.

### Animation clip list — details in §9

| Mireille clip | Source | New clips |
|---|---|---:|
| Locomotion | Lian's idle, walk, run, strafe and backstep, with a right-arm guard layer. Clip ids: `girl_shared_idle_combat`, `girl_shared_walk`, `girl_shared_walk_back`, `girl_shared_strafe_l`, `girl_shared_strafe_r`, `girl_shared_run`, `girl_shared_backstep`; right-arm guard layer `mireille_arm_guard`, adapted | 1 |
| M1 thrusts and M5c | Lian's thrust-flurry startup and repeated thrust, retimed. Clip ids: `lian_thrust_start`, `lian_thrust_repeat` | 0 |
| M2 pirouettes | New pirouette, split for M2a and M2b; reuse for M2c with the rapier kept in the right hand. Clip ids: `mireille_pirouette` | 1 |
| M3 Rising Curtain | Lian's leaping-overhead crouch, air and landing, with a thrust upper-body layer. Clip ids: `lian_leap_rise`, `lian_leap_air`, `lian_leap_land` | 0 |
| M4 Encore Volley | Lian's shared intro salute, rapier upright. Clip ids: `girl_shared_intro_salute` | 0 |
| M5 En Garde | New low stance with entry and recovery. Clip ids: `mireille_en_garde` | 1 |
| Intro and phase transition | Shared clips plus the new pirouette. Clip ids: `girl_shared_intro_salute`, `girl_shared_phase_transition`, `mireille_pirouette` | 0 |
| Reactions, break, deathblow, defeat | Shared Duelist clips. Clip ids: `girl_shared_parry_recoil`, `girl_shared_hitreact_light`, `girl_shared_stagger`, `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover`, `girl_shared_deathblow_victim`, `girl_shared_deathblow_victim_final`, `girl_shared_defeat_kneel`, `girl_shared_defeat_loop` | 0 |
| Echoes and volley projections | Pooled phantom weapon mesh; no animation clip | 0 |
| Hero Second Step | Hero's existing katana animation. Clip ids: `hero_ability_second_step`, counted under Hero | 0 |
| **MVP total** | | **3** |
| Target additions | Ballet idle, M1c turning thrust, leaping lunge, intro/transition salute; optional gliding dance walk. Clip ids: `mireille_idle_ballet`, `mireille_turning_thrust`, `mireille_leap_lunge`, `mireille_salute`, plus optional `mireille_dance_walk` (5 including the optional clip) | 4 |

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

### Code mismatches

- **Unity fix:** spawn Mireille as herself instead of Lian, including when an existing Duelist is reconfigured.
- **Unity fix:** route `G8` to her own archetype and implement M1–M5, echoes and the stance.
- **Unity fix:** the stance must emit `PlayerAttackResult.Blocked` for absorbed hits; `KatanaCombatController` currently reports only `Armored` or `Hit` for its katana hits.
- **Unity fix:** implement Second Step; `GearTearSequence` only stores and announces it.
- **Fairness:** Mireille's spec meets the floor: shortest white warning 0.40 s, shortest red warning 0.90 s. The current Lian-based stub still uses Lian's old low spinning sweep, **0.70 s**, in both the asset and factory at `9490059`; it must be **0.80 s**. This is a **Unity fix** for the interim stub.

## 1. Modular framework

| Layer | Data | What it holds for Mireille |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 1 | HP, segments, posture, XP/scrap, slot double-jump reward |
| Fighting style | Separate `BossArchetypeData` → `BossMoveData[]` for Mireille | Ballet-fencing attacks, echoes, counter stance, timing, hitboxes, damage, AI and telegraph colours |
| Girl presentation | `GirlData` → Mireille (`G8`) | Model, rapier, fencing bracer and blade rig, palette, cosmetic VFX/audio, portraits and banter |

- **Mireille is a ballet fencer who merges dance and fencing.** She rises onto her toes, turns through a pirouette and ends the turn in a rapier thrust. Phantom rapiers repeat her white attacks a moment later.
- She is a clearly adult original woman, about **32 years old (PROPOSED)**, a former leading dancer who became a professional duellist. She is charming and teasing, and treats the hero as an earnest dance partner whose steps she already knows. Her taunts stay in dialogue; she never gives a fake or false-coloured telegraph.
- Build on `DuelistBossController` and reuse the shared HP, posture, parry, break, deathblow, retry and gear-tear systems. Her moveset is her own; do not overwrite Lian's asset.
- Presentation data cannot change timings, hitboxes, damage or telegraph colours.
- Original design only. Livestream-safe throughout; no gore. Damage and shutdown show sparks, broken mechanical parts and dimming lights.

### 1.1 Mireille presentation

| Field | Mireille (G8) |
|---|---|
| Weapon | One slender **rapier**, about **1.15 m** overall, right hand, with a five-petal pierced metal guard. The broad guard and petal tips make the thin blade readable at gameplay camera distance |
| Mechanical gear | **Right-forearm mechanical fencing bracer** and **armored blade rig**: a rigid metal rail runs from the bracer over her right shoulder to a small fan-shaped echo projector on her upper back. Her left wrist carries only a cosmetic cuff |
| Dancing feet | Reinforced metal dance sabatons with muted brass heels, purely mechanical footwear on the fight outfit. Nothing about the feet is a separate removable reward |
| Sockets | Existing `SignatureGear` on the right-shoulder connector; bracer, rail and projector are one detachable assembly. Rapier uses the shared right-hand socket |
| Palette | Plum and rose (GDD §6.1). Use the matte values already in `Mireille.asset`: plum **`#6B2E5C`** and rose **`#C76B85`**. Keep rose desaturated so it does not read as red danger or as the magenta reserved for the chosen girl |
| Look | Wavy hair and a tailored armored jacket (GDD §6.1), with fitted trousers or a pleated armored dance kilt, opaque. Her full-coverage opaque plug suit remains underneath |
| VFX | Hollow plum-and-rose phantom rapiers for echoes (§4.1). Only telegraphs use **white `#FFFFFF`** and **red `#E0402F`** |
| Audio | Ballet shoe tap, rapier swish, echo shimmer, en garde stance chime, riposte ring (GDD §6.6) |
| Label | **Mireille — Sector 1**; gear label **"Salvaged from Mireille"** |

### 1.2 Fixed boss assignment

| Girl | Role | Reward |
|---|---|---|
| **Lian** | Default slot 1 boss | Double jump + Command Sweep |
| **Kaede** | Replaces Lian if Lian is picked | Double jump + Foldstep Draw |
| **Mireille** | Second substitute | Double jump + **Second Step** |

- In a normal **three-boss run (Option B)**, slot 1 is always Lian or Kaede once both are built. Mireille fights here when **Lian is picked and Kaede is unavailable**. The same fallback also selects her if **Kaede is picked and Lian is unavailable**.
- She also fights in the optional **all-girls route (Option A)** and through the development-build **debug override**. Never spawn her as a boss if she is the picked girl.
- Otherwise she remains a kidnapper and a Heptarch operator. If she does fight, recalculate operators from the actual lineup (§7.2). Picking Lian and fighting Mireille makes Kaede, Rhea, Noa and Vela the operators.
- Save the resolved lineup; retries and reloads keep the same girl.
- All three share the Skybridge arena, Sector 1 stats and retry rules.
- She is scheduled for the **Jan 15** substitute checkpoint. Build her after the default bosses and first substitutes, without cutting her kit.

### 1.3 How Mireille differs from Lian and Kaede

| Aspect | Lian | Kaede | Mireille |
|---|---|---|---|
| Character | Proud, formal general | Calm, stoic and polite | Charming, teasing performer |
| Weapon | Crescent glaive, two hands | Long curved blade drawn from a sheath | Slender rapier in the right hand |
| White attacks | Wide glaive sweeps and spins | Quick-draw slashes, some after teleports | Thrust flurries and pirouette cuts, each repeated by a phantom rapier |
| Red attacks | Charge and low sweep | Stationary delayed circle | Leaping lunge and a three-part rapier-echo volley |
| Player lesson | Parry wide combinations; jump over sweeps | Reorient after teleports | Parry the same attack twice, and stop attacking when she takes her en garde stance |
| Stolen ability | Command Sweep | Foldstep Draw | Second Step |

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
| Forced break | At 0 HP: clamp HP at 0, cancel the attack and all echoes, and wait for a deathblow. The prompt never expires |
| Movement speed | Strafe/walk **3.0 m/s**, approach run **6.5 m/s**, turn rate **540°/s** |
| Armor | **1.0 s** after a phase transition or normal-break timeout. No flinch, no three-perfect stagger and no posture gain during armor; HP damage still applies, and reaching 0 HP still forces a break. No super armor |

Mireille cannot be killed by HP damage, abilities or falls; **only a deathblow on segment 2 ends the fight**.

### Player posture by defense result

| Defense | Player HP | Player posture | Boss posture |
|---|---|---|---|
| Perfect parry | 0; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 |
| Red attack, any parry or guard | Full damage if connected; guard ends | 100% of attack posture | 0 |
| Successful dodge or jump | 0 | 0 | 0 |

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
- The hero normally has **no double jump, no air attacks, no wall run and no stolen abilities** during this fight. **Both phases must be beatable with the starter kit alone:** single jump, light and heavy strings, Reversed Tide, dodge dash, parry, guard and deathblow. Her AI never checks the player's level.
- In Option A or a debug setup the hero may already own abilities; §4.3 covers those against her stance.
- Mireille is grounded for every recovery. Light attacks reach 2.2 m, heavy 2.5 m and Reversed Tide 3.0 m.

## 3. Timing and parry rules

- **60 gameplay frames = 1 s.** Use scaled gameplay time for attacks. Hit-stop: light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s. Pause and hit-stop freeze attack and echo timers together.
- Each hit runs **Startup → Active → Recovery**. The next hit of a combo starts immediately after the previous active frames. Each hit damages the player at most once.
- **Perfect parry:** 0–0.10 s. **Normal parry:** >0.10–0.20 s. **Guard:** holding beyond 0.20 s. Parry and guard cover a **140° frontal arc**. Repeated presses use the shared spam penalty in GDD §4.2: a press within **0.30 s** of the previous press shortens the new window.
- **Aerial parry is disabled in MVP.** Every attack is designed for a grounded player.
- **Telegraphs (GDD §8 and §9.1):** white **`#FFFFFF`** = parryable, with a diamond icon; red **`#E0402F`** = unparryable, with a triangle icon and a low alarm. Purple `#8E5BD8` is interaction only.

### 3.1 Music and echo delay

**Keep the echo delay fixed at 0.40 s (24f, PROPOSED to retain).** Both phases, both build tiers and every route use this value. Music stays at **180 BPM, 4/4**: one beat = 1/3 s ≈ 0.333 s (20f). Intro **5.33 s**, retry **2.67 s** and phase transition **2.67 s** remain synced to that music, as for Lian.

Why 0.40 s rather than 0.333 s:
- It matches GDD §6.4, which already defines the echo as a fixed 0.40 s, and the hero's **Second Step**, which uses the same delay.
- A parry press within 0.30 s of another is penalized as spam. With 0.40 s, the player has **just under 0.10 s** of variation between two presses before triggering that penalty; with 0.333 s the margin is only about **0.033 s**. For example, parrying the original 0.04 s before impact and the echo 0.12 s before impact puts the presses 0.32 s apart at 0.40 s, but only 0.253 s apart at 0.333 s.
- 0.40 s is exactly twice the 0.20 s parry window, so one press that parries the original can never also cover its echo.
- A fixed delay works when music is muted, missing or not yet produced.

"A beat later" therefore describes the rhythm of her dance, not a literal music beat. Her idle steps and flourishes may follow the music; attacks are not locked to it.

### 3.2 Attack warnings and fairness floor

- **Fairness floor:** every white hit has at least **20f (0.333 s, written 0.33 s)** of visible and audible warning; every red hit has at least **48f (0.80 s)**. This applies to combo follow-ups, echoes, counters, anti-turtle attacks and both phases.
- Mireille's actual minimums are **24f (0.40 s) white**, for echoes and the counter, and **54f (0.90 s) red**.
- On startup frame 0 of each hit, fire `OnEnemyAttackStarted` and the design-level `OnTelegraphStarted`. Turn her rapier and a floor marker to the warning colour immediately. Keep the warning until the active frames end or the attack is interrupted.
- Fire `OnTelegraphFlash` **12f (0.20 s)** before impact for every hit, including echoes.
- Show an edge-of-screen indicator whenever Mireille or a pending echo is off-screen. Keep warning audio un-ducked.
- Clear telegraphs on break, stagger, player death or reset. Never change an attack's colour and never use a fake telegraph.
- With reduced motion, replace strobing with a steady outline and a slowly filling floor marker. Do not use full-screen flashes. The dark outer edge on every marker keeps white and red readable for players who distinguish shapes more easily than colours.

## 4. Shared attack table

Times are seconds (frames at 60 FPS). **Original** means Mireille's physical rapier. Each **echo** copies the original's shape exactly. Posture lists the base value; the player and boss multipliers in §2 apply to it.

**Recovery** for white strings begins only after the **final echo's active frames end**. Echo rows list the recovery that follows that last echo. Earlier rows have no recovery.

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | HP damage | Posture damage | Counterplay | Range | Combo follow-up |
|---|---|---|---|---|---|---|---|---|
| **M1a Curtain Thrust 1** | 1, 2 | **White.** Rises onto her toes side-on, pulls the rapier back beside her cheek | 0.70 s (42f) / 0.10 s (6f) / — | 8 | **Player:** guard 8.4; normal 3.5; hit 14<br>**Boss:** perfect 21; normal 14 | Parry, or dash sideways | Thrust line 3.6 m × 1.1 m; step 0.4 m | → M1a echo and M1b |
| **M1a echo** | 1, 2 | **White, dashed.** Phantom rapier above the original path | 0.40 s (24f) / 0.10 s / — | 4 | **Player:** guard 4.8; normal 2; hit 8<br>**Boss:** perfect 12; normal 8 | Fresh parry, or leave the dashed area | Same fixed line as M1a | Independent echo |
| **M1b Curtain Thrust 2** | 1, 2 | **White.** Circle-flicks the blade and taps her front foot | 0.70 s (42f) / 0.10 s / — | 8 | Same as M1a | Parry, or dash sideways | Thrust line 3.6 m × 1.1 m; step 0.4 m | → M1b echo; P2 → M1c |
| **M1b echo** | 1, 2 | **White, dashed** | 0.40 s / 0.10 s / **P1: 0.90 s (54f)** | 4 | Same as M1a echo | Fresh parry, or leave | Same fixed line as M1b | P1 ends; P2 → M1c continues |
| **M1c Curtain Thrust 3** — turning finisher | 2 | **White.** One full pirouette, free arm overhead, then a held extension | 0.90 s (54f) / 0.10 s / — | 10 | **Player:** guard 9.6; normal 4; hit 16<br>**Boss:** perfect 24; normal 16 | Wait for the longer turn, then parry | Thrust line 4.0 m × 1.1 m; step 0.6 m | → M1c echo |
| **M1c echo** | 2 | **White, dashed** | 0.40 s / 0.10 s / **1.00 s (60f)** | 5 | Same as M1a echo | Fresh parry, or leave | Same fixed line as M1c | Ends |
| **M2a Petal Turn 1** — pirouette cut | 1, 2 | **White.** Glides forward, free arm sweeps out; the rapier points outward for a turn | 0.80 s (48f) / 0.10 s / — | 10 | **Player:** guard 9.6; normal 4; hit 16<br>**Boss:** perfect 24; normal 16 | Parry, back out, or dash away | 140° arc, 2.8 m; step 0.3 m | → M2a echo and M2b |
| **M2a echo** | 1, 2 | **White, dashed arc** | 0.40 s / 0.10 s / — | 5 | Same as M1a echo | Fresh parry, or leave the arc | Same fixed arc as M2a | Independent echo |
| **M2b Petal Turn 2** — turn into thrust | 1, 2 | **White.** Carries the spin through a second turn and snaps into a straight thrust | 0.70 s (42f) / 0.10 s / — | 9 | **Player:** guard 8.4; normal 3.5; hit 14<br>**Boss:** perfect 21; normal 14 | Parry, or dash sideways | Thrust line 3.6 m × 1.1 m; step 0.4 m | → M2b echo; P2 → M2c |
| **M2b echo** | 1, 2 | **White, dashed** | 0.40 s / 0.10 s / **P1: 1.00 s (60f)** | 5 | Same as M1a echo | Fresh parry, or leave | Same fixed line as M2b | P1 ends; P2 continues |
| **M2c Petal Turn 3** — reverse pirouette | 2 | **White.** Stops on one foot and reverses the spin, tapping twice | 0.70 s (42f) / 0.10 s / — | 10 | Same as M2a | Parry, or dash away | 140° arc, 2.8 m; step 0.3 m | → M2c echo |
| **M2c echo** | 2 | **White, dashed arc** | 0.40 s / 0.10 s / **1.00 s (60f)** | 5 | Same as M1a echo | Fresh parry, or leave | Same fixed arc as M2c | Ends |
| **M3 Rising Curtain** — leaping lunge | 1, 2 | **Red.** Deep knee bend, rapier drawn straight back; red lane and landing circle, low alarm | 0.90 s (54f) / 0.30 s (18f) / **1.10 s (66f)** | 22 | **Player:** hit 30<br>**Boss:** 0 | Dash sideways; a single jump also clears it | Leap up to 9 m; swept lane 1.8 m wide, 0–1.0 m high | None; no echo |
| **M4a Encore Volley 1** | 1, 2 | **Red.** Holds rapier vertical before her face; three phantom rapiers appear along one red lane | 1.00 s (60f) / 0.10 s / — | 12 | **Player:** hit 18<br>**Boss:** 0 | Dash sideways out of the lane, or through past her | Entire fixed lane, 12 m × 1.6 m, 0–2.0 m high | → M4b |
| **M4b Encore Volley 2** | 1, 2 | **Red.** Second phantom rapier; visible from the start of M4a | 1.40 s (84f) from move start / 0.10 s / — | 12 | **Player:** hit 18<br>**Boss:** 0 | Stay outside the lane | Same fixed lane | → M4c |
| **M4c Encore Volley 3** | 1, 2 | **Red.** Third phantom rapier; visible from the start of M4a | 1.80 s (108f) from move start / 0.10 s / **1.10 s (66f)** | 12 | **Player:** hit 18<br>**Boss:** 0 | Stay outside the lane | Same fixed lane | Ends |
| **M5 En Garde** — counter stance | 1, 2 | **No telegraph colour.** Low side-on stance, blade tip level, free arm curved behind her; soft chime | Holds **1.20 s (72f)**; if untouched, recovery **0.80 s (48f)** | 0 | 0 | Do not attack. Wait, then hit her in recovery | Covers attacks from all directions | If hit → M5c |
| **M5c Answering Point** — riposte | 1, 2 | **White.** Deflects the hero's blade with a metallic ring, then thrusts | 0.40 s (24f) / 0.10 s / **0.80 s (48f)** | 12 | **Player:** guard 9.6; normal 4; hit 16<br>**Boss:** perfect 24; normal 16 | Parry or dash sideways | Thrust line 3.6 m × 1.1 m | Ends; no echo |

Perfect parries and successful dodges give the player 0 posture on every white attack. Red attacks deal the listed values even if the player tries to parry or guard.

**Impact timeline, measured from the first original hit of M1 or M2:**

| String | Impacts |
|---|---|
| M1, Phase 1 | 0 original → 0.40 echo → 0.80 original → 1.20 echo |
| M1, Phase 2 | 0 original → 0.40 echo → 0.80 original → 1.20 echo → **1.80 original** → 2.20 echo |
| M2, Phase 1 | 0 original → 0.40 echo → 0.80 original → 1.20 echo |
| M2, Phase 2 | 0 original → 0.40 echo → 0.80 original → 1.20 echo → 1.60 original → 2.00 echo |

No two damaging impacts are less than **0.40 s** apart. The longer gap before M1c is the Phase 2 variation; its pirouette and longer wind-up show the delay.

### 4.1 Echo rules

1. **Which moves echo.** Every physical hit in **M1** and **M2** creates exactly one **white** echo, including hits that miss, are guarded, are dodged or are parried. Red attacks do not create extra white echoes: **M3** is a single red lunge, and **M4** consists of three red phantom rapier hits of its own. The stance creates no echo. **M5c** is also a single white thrust, so triggering the counter does not lead into a second, less expected hit. These exceptions replace the broad reading of "repeat each of her moves" in GDD §6.4 (**PROPOSED**).
2. **Timing.** Record the original hit's origin, direction and shape on its first active frame. The echo becomes active exactly **24f (0.40 s)** after that frame and stays active for **6f**. Measure from active start to active start. The echo never retargets, follows the player or moves with Mireille.
3. **No recursion.** An echo never creates another echo. Echoes have no collision, cannot be attacked, and drop nothing. They are not enemies and cannot be locked onto.
4. **Independence.** Each original and each echo has its own `attackId` and hits at most once. Parrying the original does **not** cancel its echo. A dodge's 0.20 s of i-frames cannot cover both; the player must leave the area or defend again.
5. **Cancellation.** Three-perfect stagger, posture break, forced break, deathblow, phase transition, player death, retry and encounter reset remove every pending and active echo immediately, without damage. After an interruption she never resumes the cancelled string.
6. **Next move.** Mireille cannot start a new move or her stance while an echo remains. Her safe recovery begins only after the last echo ends.

**Visual tell**

- At the original impact, a **hollow phantom rapier with a short translucent forearm** appears at the recorded origin. Its body is translucent plum, with a **dashed white outline** and a thin dark outer stroke. It sits **0.35 m above** the real blade's path so the two blades do not merge. The offset is visual only.
- It shows the **exact floor hitbox as a dashed white outline**. Mireille's own attacks use a **solid white outline**. The echo's inner fill grows from the origin to the far end over 0.40 s, reaching the end at impact. For arcs, the fill sweeps across the arc.
- Show the same white diamond icon on the phantom, drawn as a **double diamond** to distinguish an echo. `mireille_echo_shimmer` plays when the echo is created (canonical: audio section). At **0.20 s** before impact, the phantom flashes with the shared flash tick; the flash is an additional timing cue and does not replace the initial warning.
- During active frames the phantom performs the same thrust or cut, then dissolves within **0.10 s**. If parried, it dissolves immediately.
- The next physical hit may begin its warning while the previous echo is waiting. Keep floor fill opacity at or below **30%** and draw the upcoming echo's outline above the next hit's marker. Never hide Mireille's body or blade behind an echo.
- The echo is fully visible on its creation frame; no fade-in delay consumes warning time.
- First encounter only: on the first M1, show a non-dialogue hint once per run: **"Her echo repeats the attack. Parry again."** Do not pause combat.

**Parry timing**

- Each echo needs a **fresh parry press** of its own. Press Parry **0–0.10 s** before the echo's impact for a perfect parry, or **>0.10–0.20 s** before it for a normal parry.
- Holding Parry from the original hit guards the echo if the player still holds it. It does not count as a parry and does not give boss posture.
- A white echo counts as a melee hit for parrying, not as a reflectable projectile. Parrying it shatters it.
- **Facing:** an echo can be parried if either **Mireille** or the **echo's origin** is inside the player's frontal 140° arc. Mireille never moves past the player, and her steps are short, so echoes normally stay in front of a locked-on player.
- White attacks cover **0–2.0 m** height. Do not teach jumping as a white-attack counter.

**Perfect-parry reward**

- A perfect parry on an echo gives the shared reward: **0 damage, 0 player posture, +10 Focus, 0.10 s hit-stop**, and **1.5×** the echo's base posture to Mireille: **8 × 1.5 = 12**. A normal parry gives her **8** and gives the player **+2 Focus**.
- Each perfect echo parry counts toward the shared **three consecutive perfect parries**, which stagger her for **1.5 s**.
- **Additional echo reward (PROPOSED):** perfect-parrying the **final echo** of M1 or M2 extends her safe recovery by **12f (0.20 s)**, once: 0.90 → 1.10 s or 1.00 → 1.20 s. If that parry also causes a stagger or break, use the stagger or break instead and do not add the extension.
- Perfect or normal parry on a non-final hit: close that hit's hitbox and play the shared 0.4 s recoil on an upper-body layer. The rest of the string continues on schedule. A final-echo perfect parry plays recoil during the first 0.4 s of recovery.

### 4.2 Red attacks, tracking and movement

- **M3 Rising Curtain:** crouch for the first **18f**, then rise into a low bounding leap while her body remains harmless. The lane and a **1.5 m** landing marker follow the player for the first **30f (0.50 s)** and lock for the final **24f (0.40 s)**. During the **18 active frames**, she travels in a straight line to the locked endpoint and lands. Use one swept hit test; the player takes damage at most once. The damaging lane ends at that endpoint. If the endpoint is blocked by the player, stop **1.0 m** before the player but still resolve the hit; do not pass through.
- M3 landing points are clamped to **10.5 m** from the arena centre. Her body deals no separate contact damage. If she is broken while airborne, drop her to a safe floor point within **0.15 s**, without damage.
- **M4 Encore Volley:** three red phantom rapiers appear at the start, positioned **0 m, 4 m and 8 m** along a single line, all pointing forward. They fire in that order, **0.40 s** apart. Each fires down the **entire lane**, so the player cannot stand safely between them. All three are shown from the first frame.
- M4 tracks for the first **30f (0.50 s)** and locks for the final **30f (0.50 s)** before M4a. The lane outline becomes a thicker dashed red border at lock. Mireille stays still throughout.
- The dash cooldown is **0.45 s**, longer than the **0.40 s** between volley hits. Therefore the volley does not require three dodges: **one sideways dash leaves the lane for all three**. A dash through and behind Mireille is also safe because the lane starts at her front and does not extend behind her. Running sideways also works after lock.
- **Volley escape check:** before starting M4, and again when it locks, check points **2.0 m** to the left and right of the player, perpendicular to the lane. At least one must be walkable within **11.5 m** of the arena centre. If neither is walkable at the start, do not select M4. If the check fails at lock, dissolve the volley harmlessly and enter its 1.10 s recovery.
- **White tracking:** turn toward the player until the last **12f (0.20 s)** before each original white hit, then lock. Follow-up hits turn by at most **45°**. M5c aims at the triggering player when it starts, may turn up to **45°**, and locks for its final **12f**.
- Forward steps happen during startup and finish before the active frames. Stop at walls and **1.0 m** before the player. Keep her within **10.5 m** of the arena centre.

### 4.3 En garde stance rules

1. **Entry:** only from Idle, never as a cancel of another move, and never while echoes remain. Mireille lowers into a side-on fencing stance with bent knees, rapier tip level and her free arm curved behind her. Play a soft chime. **No white or red glow, no diamond or triangle icon, and no floor warning.** She turns in place at up to 180°/s but does not step.
2. **Duration:** exactly **1.20 s (72f)** in both phases, starting on the first frame of the pose. The pose and chime begin together.
3. **Trigger:** the first player attack that connects during the stance, from any direction, including the first frame and excluding the frame at exactly 1.20 s. This includes light attacks, heavy attacks, later unlocked attacks, stolen abilities in Option A or debug runs, and **Reversed Tide**.
4. **Blocked hit:** the triggering attack deals **0 HP and 0 posture** to Mireille and resolves as `OnPlayerAttackResolved(Blocked)`. Emit `OnPlayerAttackResolved` with that result and end the hero's attacking hitbox. She starts **M5c** on the same combat tick. Only one counter can result from one stance.
5. **Reversed Tide:** this is the starter quick draw that her stance counters; ordinary enemies do not counter it. Mireille's stance counters Reversed Tide on contact, not when the player presses **V / D-pad Right**. The countered move keeps its **4.0 s cooldown** and gets no refund. Reversed Tide's hero recovery can be cancelled into parry or dash from **0.30 s** after the press; Mireille also releases the hero's remaining active frames when she deflects it, so the hero can defend immediately.
6. **Counter warning:** GDD §6.4 lists **0.30 s** for the counter, which is below the **0.33 s** white minimum. Use **0.40 s (PROPOSED)**. M5c is white and can be parried, guarded or dodged with the shared rules.
7. **No trigger:** if the player waits out the 1.20 s, she lowers her blade and recovers for **0.80 s (48f)**. Every hit during that recovery is a normal hit. A hit arriving at exactly 1.20 s counts as a recovery hit. Reversed Tide and Heavy both land within this window if started promptly.
8. **Non-attacks:** movement, jumping, dodging, parrying, guarding and attacks that miss do not trigger the stance.
9. **After a counter:** M5c ends in 0.80 s recovery. Neither outcome automatically returns to another stance.
10. **Limits:** never use the stance as the first move of a phase. Complete at least **two other moves** between stances. Cooldown **8.0 s** from the end of the stance sequence.

### 4.4 Posture damage matrix — player and Mireille

Clean light, heavy and other player hits deal the values in §2. Only her en garde stance blocks player attacks; she does not block during her own attacks or recovery. A countered hit deals no damage, unlike Lian's generic blocked-hit definition.

| Mireille hit | Base posture | Normal parry → boss | Perfect parry → boss | Guard → player | Normal parry → player |
|---|---:|---:|---:|---:|---:|
| M1a, M1b, M2b | 14 | 14 | 21 | 8.4 | 3.5 |
| M1c, M2a, M2c, M5c | 16 | 16 | 24 | 9.6 | 4 |
| Any white echo | 8 | 8 | 12 | 4.8 | 2 |
| M3, M4a–M4c | 30 / 18 | Cannot parry | Cannot parry | Take full hit | Take full hit |

Example: perfect parries on M1a, M1a echo and M1b give **21 → 33 → 54**, then a 1.5 s stagger. The lower per-hit values account for the extra hits created by echoes.

## 5. AI behavior

### 5.1 Spacing

Distance is measured horizontally between character roots.

| Band | Distance | Behavior |
|---|---|---|
| Close | 0–1.5 m | Strafe or backstep; can attack normally |
| Preferred | 1.5–3.0 m | Gliding side steps around the player |
| Mid | 3.0–6.0 m | Walk in, or use a red attack |
| Far | 6.0 m+ | Run toward the player, or use a red attack |

- Neutral interval before each move: **Phase 1: 48f (0.80 s); Phase 2: 30f (0.50 s)**. If no move is valid, reposition and recheck every 10f.
- Reverse strafe direction every 1.0–2.0 s. Within 2 m of the edge, strafe toward the centre.
- **Phase 1 opener:** approach until within 3.5 m and use **M1**, teaching the original-and-echo rhythm.
- **Phase 2 opener:** use **M2** if within 3.0 m; otherwise approach until M2 is valid.
- No adds.

### 5.2 Selection weights and cooldowns

| Move | Range | Phase 1 weight | Phase 2 weight | Cooldown |
|---|---|---:|---:|---:|
| M1 Curtain Thrusts | 0–3.5 m | 40 | 30 | 1.5 s |
| M2 Petal Turn | 0–3.0 m | 30 | 30 | 2.0 s |
| M3 Rising Curtain | 3.0–9.0 m | 25 | 20 | 5.0 s |
| M4 Encore Volley | 3.5–11.0 m | 15 | 25 | 6.0 s |
| M5 En Garde | 0–3.0 m | 15 | 20 | 8.0 s |

- Cooldowns start when a move ends or is interrupted. Use the shared dedicated combat RNG.
- Do not use the same move more than twice in a row unless it is the only valid move. **Never start two red moves in a row**, including anti-turtle moves.
- Never use M5 twice in a row; follow the two-other-moves rule.

### 5.3 Linking moves in Phase 2

There are **no links** in MVP or Target. Every move plays its full recovery, including the wait for its last echo. Phase 2 adds third hits and shortens neutral time instead.

### 5.4 Punish windows

| Opportunity | Safe punish time |
|---|---|
| M1 ends | **0.90 s** in Phase 1; **1.00 s** in Phase 2 |
| M2 ends | **1.00 s** |
| Final echo of M1 or M2 perfectly parried | **+0.20 s** |
| M3 lands | **1.10 s** |
| M4 ends | **1.10 s** |
| M5 expires without a hit | **0.80 s** |
| M5c counter ends | **0.80 s** |
| Three-perfect stagger | **1.50 s** |
| Posture break | **2.50 s**; deathblow available |
| Forced break | Until deathblow |

Outside her stance, player attacks do not interrupt an active move or its recovery unless they cause a posture break or HP 0. Show a small additive flinch. She cannot cancel recovery into a stance or another attack.

### 5.5 Anti-turtle

- **Guarding:** if the player holds guard continuously for **1.5 s**, queue **M3** when the player is at least 3.0 m away. If closer, Mireille backsteps to 3.0–4.0 m during neutral and then uses M3. If M3 was the previous red move, use a white move first.
- **Passive distancing:** if the player stays beyond **8 m for 3.0 s**, queue M4 if valid, otherwise M3, otherwise run toward the player.
- **Repeated aggression:** if the player lands **four** hits within **3.0 s**, Mireille may use M5 at the next selection point, subject to its cooldown and limits. Do not read the player's input before choosing.
- Anti-turtle never interrupts a current move or a punish, stagger or break window. Cooldown **6.0 s**; it may bypass M3 or M4's own cooldown, but never the alternating-red rule or the escape check. Always show the full warning.

## 6. Phases and stagger

### 6.1 Phase trigger

The fight starts in Phase 1. **Phase 2 starts only when a deathblow removes segment 1**, from either a posture break or 0 HP. Reaching 0 HP alone does not change phase.

| Element | Phase 1 — First Dance | Phase 2 — Encore |
|---|---|---|
| M1 thrust flurry | 2 thrusts + 2 echoes | 3 thrusts + 3 echoes; delayed turning finisher |
| M2 pirouette cuts | 2 hits + 2 echoes | 3 hits + 3 echoes |
| Red attacks | M3 and M4 | M3 and M4; M4 chosen more often |
| Stance | 1.20 s; counter 0.40 s | Same |
| Neutral interval | 0.80 s | 0.50 s |
| Echo delay | 0.40 s | 0.40 s |
| VFX | Small rose trail during physical cuts | Brighter rose jacket lights and a slightly wider rose trail; echo outlines remain white |

Damage, posture values and parry windows stay the same. **No Titan growth, giant punch, size change or adds.**

### 6.2 Three perfect parries in a row

- Three consecutive perfect parries cause a **1.5 s** stagger.
- Count originals, echoes and counters across moves. A normal parry, guard or received hit resets the count. A dodge or miss leaves it unchanged. Reset on stagger, break, phase change and retry.
- Apply posture first; a break overrides stagger. During armor, perfect parries protect the player and give Focus but do not add to the count.
- A stagger cancels remaining hits, echoes and markers. Stagger alone does not allow a deathblow.

### 6.3 Phase transition event

Use Lian's exact **180 BPM** timing. Store exact fractions: **5.33 s = 16/3 s (320f, 4 bars)** and **2.67 s = 8/3 s (160f, 2 bars)**.

| Item | Behavior |
|---|---|
| Duration | **2.67 s total**, from the **start of the non-final deathblow** to the start of Phase 2 |
| Clock | Deathblow animation and lock: **0–0.90 s**, impact at **0.40 s**. The 0.12 s hit-stop is absorbed into the remaining transition, which lasts about **1.65 s** (1.77 s without hit-stop). Use the pause-aware music clock, or the pause-aware game clock if music is unavailable |
| Action | Mireille glides back **2.5 m** toward the arena centre, performs one harmless pirouette and raises her rapier in salute. The blade rig lights brighten |
| Invulnerability | Both fighters are invulnerable for the whole 2.67 s. No boss hitboxes or echoes. The player can move but cannot attack |
| Banter | `phaseChange`: **"Mm. You're better than you look."** |
| Arena | No new hazards or geometry. Perimeter lights switch to the same brighter pulse as Lian's fight |
| Reset | Posture 0; segment 2 filled to **300 HP**; perfect-parry counter 0; cooldowns and AI counters cleared |
| End | At **2.67 s**, fire `OnPhaseChanged`, start Phase 2 music and **1.0 s armor**, ending at **3.67 s**. Reuse Lian's transition music scheduling |

## 7. Intro, deathblow and defeat

### 7.1 Intro

1. The player crosses the boss gate; activate **CP2**, close the gate, disable squad combat and initialize from the saved lineup.
2. Use Lian's existing markers, **8 m apart**. Arena centre is **(0, −26, 660)**.
3. On the first encounter, fade Sector 1 music out until its next downbeat (at most 1.33 s, outside the intro), then start the shared **180 BPM** intro.
4. **First intro: 5.33 s (320f, 4 bars).**
   - **0–2.67 s:** Mireille glides forward with small dance steps and one turn.
   - **2.67 s:** `OnBossNameplate`, **Mireille — Sector 1**.
   - **2.67–5.33 s:** she raises the rapier in a fencer's salute and settles into position.
   - Play `bossIntro`: **"For {chosen}, you climb down the whole tower? How devoted."** Let the subtitle continue over gameplay if needed.
5. Blend to the lock-on Cinemachine camera over the last **0.40 s**. At the end, start Phase 1 music and combat, with both fighters facing each other.
6. The first intro is skippable only after the first viewing. **Retry intro: 2.67 s (160f, 2 bars)**, nameplate at start, no repeated line, skippable after **0.50 s**. A skip starts combat once.
7. On an **instant retry** from the death screen, skip the already viewed retry intro and start combat **0.30 s** after re-entering, following GDD §4.8.
8. Both fighters are invulnerable during the intro. Pausing pauses music and Timeline together. Cancel scripted intro flourishes on skip.

### 7.2 Break and deathblow

1. **Posture break:** at 100 posture with HP remaining, cancel all attacks and echoes. Mireille drops to one knee for **2.5 s**. If the player does not use a deathblow, she recovers, posture resets and she gains 1.0 s armor.
2. **Forced break:** at 0 HP, clamp HP, cancel everything and wait until deathblow. Damage during a normal break that reaches 0 HP converts it to a forced break.
3. Deathblow ranges: normal break **2.2 m**; forced break dashes from within **6.0 m**, with a marker pointing to her beyond that range.
4. Only a fresh **E / RB / R1** press starts the deathblow. Duration **0.90 s**: approach **0–0.12 s**, impact at **0.40 s (24f)** through `OnDeathblowImpact`, unlock at **0.90 s**. Reuse the shared hero deathblow. The cut strikes the metal lock on her right-shoulder blade rig and throws sparks.
5. Segment 1 deathblow → Phase 2, without removing gear. Segment 2 deathblow → final defeat.
6. If one player hit fills posture and reduces HP to 0, use ForcedBroken. If the player and Mireille reach 0 HP on the same tick, resolve the boss's hit on the player first; if the player dies, the encounter ends in player death.

### 7.3 Defeat and gear

1. On the final deathblow, disable AI and all attacks. Clear echoes, telegraphs and the stance. At **0.90 s**, start the shared **2.50 s** gear-tear beat. There is no shrink.
2. **What comes off:** the hero's glowing cyan astral left hand grips her **mechanical fencing bracer** on her right forearm and tears it free together with the **armored blade rig**: the metal rail over her right shoulder and the echo projector on her upper back. Her **rapier** comes away with the bracer, attached to its mechanical lock. Remaining outer armor plates break away in the same burst. Keep existing `gearId = fencing_bracer`.
3. **Refit:** attach a modified compact echo projector from her blade rig to the hero's existing **left-hip scabbard**, with a small section of the petal guard around the scabbard mouth. The hero keeps his own katana on his **left hip**. The attachment must not cover or enlarge his astral left hand or clip during the guard pose.
4. **Rewards:** **double jump** from slot 1, then **Second Step**. Label: **"Salvaged from Mireille"**. The double jump uses Mireille's **ballet-like second leap**, with a plum-and-rose turn and cyan astral traces. Physics are the same for every slot 1 girl: **Space / A in air**, **1.6 m** extra jump, once per airtime, no combat i-frames. If the hero already has double jump in Option A or a debug run, keep it and update only its cosmetic source; do not add another jump.
5. **Beat timeline:**
   - **0.00 s:** `OnBossGearTearStarted(G8, fencing_bracer)`.
   - **0.50 s:** the astral hand closes on the bracer.
   - **0.90 s:** `OnBossGearTear`; the bracer, blade rig and rapier come free in sparks and cyan light. Swap Mireille in one step to her **opaque full-coverage plug suit**, neck to gloves and boots, with no cut-outs. Fire `OnBossStrippedState(G8, true)` and `OnScrapIntake` for `BossGear`, which gives **no XP**.
   - **1.00 s:** Mireille: **"Careful with that. It cost more than your jacket."**
   - **1.30 s:** save the gear and grant **80 XP/scrap** once. Fire `OnBossGearAcquired`, then `OnBossRewardsGranted`, then `OnAbilityAcquired` in order: **`DoubleJump` (G8, 1)**, then **`SecondStep` (G8, 1)**, and the scrap intake. Set `DoubleJumpUnlocked`. Follow the shared acquisition order in GDD §2.2.
   - **1.80 s:** Mireille: **"Run along. She's been counting the minutes."**
   - **2.00–2.50 s:** return to gameplay camera; at **2.50 s**, fire `OnBossGearTearEnded`.
6. Frame only the hand and mechanical gear. Remove armor and tech, never fabric. Mireille kneels, fully clothed, and gives an amused shrug with her shoulders.
7. Skipping and save recovery follow GDD §2.2: grant all rewards exactly once. Do not spawn a second collectable.
8. Open the exit to the post-boss printer, create the post-boss checkpoint and continue with the shared operator comm and the chosen girl's foreshadowing message. The exit leads to the same Sector 2 route and **12 m double-jump gap** as after Lian or Kaede.

**Hero ability — Second Step (GDD §10.2, MVP):**

| Field | Value |
|---|---|
| Input | MVP: **F / RT / R2**, auto-equipped in Ability 1. Target: any of the three ability slots. Reversed Tide stays on **V / D-pad Right** |
| Action | A **3 m thrust**, then an echo of the same thrust **0.40 s later** at the same target if it is within **4 m** |
| Damage / posture | **15 / 15**, plus echo **15 / 15**; total **30 / 30** |
| Cooldown | **6 s** |
| Rules | The echo never copies another ability. Enemies cannot parry either hit. A Bulwark's shield blocks the first hit's posture by half; the echo follows the first hit |
| VFX | Plum-and-rose afterimage of the hero's katana with cyan astral traces. No white or red enemy telegraph |
| Refinement | Free printer refinements: level 2 **+20%**, level 3 **+40%** damage and posture; no cooldown reduction |

The GDD does not specify Second Step's startup or targeting fallback. **PROPOSED:** startup **0.15 s**, active **0.10 s**, recovery **0.25 s**; one target, up to 3 m away; no i-frames. This difference keeps Reversed Tide as a fast area cut against up to three enemies. If the target dies, leaves range or the hero changes loadout before the echo, the unused echo fades. Clear the echo on death. Second Step does not copy Mireille's counter stance.

### 7.4 Player death and retry

Respawn at **CP2**, the boss gate checkpoint **(0, −26, 646)**. Instant retry returns control within **1.5 s**, maximum **2.0 s**. Reset Mireille completely to Phase 1, both segments **300 HP**, posture 0, and clear echoes, stance, markers, cooldowns and AI counters. Restore her full outfit and gear. Keep the hero's XP/scrap, levels and abilities. No rewards are granted for a death or reset.

## 8. Arena requirements

Use Lian's **Skybridge Causeway** arena without changing its geometry.

| Item | Mireille's use |
|---|---|
| Floor | **24 m** circular platform, **12 m** radius, flat. Inner **20 m** free of obstacles |
| Entries | Existing entrance and opposite exit, which opens after defeat |
| Edges | Low rail and 4 m invisible wall. No pit falls |
| Rim | Decorative nonblocking pylons on the outer **2 m** only |
| Hazards and adds | **None** |
| Decoration | Optionally switch existing swappable accent materials and banners to plum. Do not add floor decals that resemble dashed or solid telegraphs |
| Traversal | No double jump, wall run or wall jump required |
| Lighting | Neutral cool floor; white and red warnings and dashed echo outlines must read clearly. Avoid red emissive floor decoration |
| Reset | Existing encounter reset for gate, boss and camera |

### 8.1 Lock-on and camera

- Reuse Lian's third-person orbit camera, **4.5 m** behind, base FOV **70**. Lock-on releases beyond **25 m**.
- Lock-on always targets **Mireille**, never an echo.
- No camera takeover during echoes or the stance. Keep camera impulses to the shared parry and deathblow events and respect camera-shake settings.
- Reuse the shared Cinemachine Target Group during deathblows.

## 9. Animation list

Reuse **Lian's shared adult humanoid rig**, with an **Animator Override Controller**. Mireille holds the rapier in her **right hand** only. Counts are planning estimates.

| Group | Mireille MVP implementation | New clips |
|---|---|---:|
| Locomotion | Reuse Lian's idle, walk, run, strafe and backstep; mirror strafes if needed. Add a right-arm guard layer `mireille_arm_guard` so the glaive's two-handed grip does not remain | 1 |
| Thrusts | Reuse Lian's thrust-flurry startup and repeated thrust, retimed, for M1a–M1c and M5c | 0 |
| Pirouette cuts | One new pirouette: single turn with the rapier extended, ending in a thrust. Split into two parts for M2a and M2b; mirror only the lower body and torso for M2c, keeping the rapier in the right hand | 1 |
| M3 leaping lunge | Reuse Lian's leaping-overhead crouch, air and landing clips, with the thrust upper-body layer | 0 |
| M4 volley | Reuse the shared intro salute, holding the rapier upright for startup | 0 |
| M5 en garde | One new low en garde pose with entry and recovery. The blade tip must be level; it must differ clearly from every attack wind-up | 1 |
| Reactions, break, deathblow, defeat | Reuse shared Duelist recoil, flinch, stagger, break, deathblow, kneel and shutdown clips | 0 |
| Intro and phase transition | Reuse shared clips plus the new pirouette | 0 |
| Hero | Reuse the hero's existing katana animation with a straight thrust for Second Step | 0 |
| **MVP total** | | **3** |

- **Interim MVP fallback animation:** before those clips exist, turn Mireille's root through 360° while playing Lian's spinning-combo clip for M2, and use Lian's idle low guard for M5 together with the stance chime. Keep the stance free of telegraph colours. Do not change hit timings.
- **Target additions:** **4 additional clips**: a ballet locomotion idle, a dedicated turning thrust for M1c, a leaping lunge, and an intro/transition salute. Optionally add a gliding dance walk.
- Facial poses: playful smile and amused defeated expression, using shared blend shapes. Keep wavy hair and jacket tails clear of the rapier and warnings.
- Echoes use a pooled phantom weapon mesh, not a second animated character.

### 9.1 MVP vs Target scope

REX MODE's schedule decision is **full scope, no cuts**. MVP here means the first complete playable version of this fallback fight; Target adds polish in parallel work.

| Area | MVP | Target |
|---|---|---|
| Fight | Both phases; all of M1–M5, including Phase 2 third hits and the full volley | Same fight |
| Echoes and stance | All gameplay rules, dashed markers, phantom rapiers and timing cues | Add the translucent forearm and refined dissolve effects |
| Art and animation | Lian's rig and locomotion; 3 new clips; placeholder model allowed | Final Mireille model and the additional clips in §9 |
| Telegraphs, stats, rewards | Full fairness rules, 2 × 300 HP, double jump and Second Step | Identical |
| Banter | Existing lines as subtitles | Optional extra subtitles |
| Audio | Shared telegraph sounds plus the core tap, swish, shimmer, stance and riposte cues | Additional audio variation |

A placeholder version that still uses Lian's moves must not be marked as **Mireille ready** for the fallback resolver.

## 10. Unity implementation notes

### 10.1 ScriptableObjects and assets

| Asset | Fields / use |
|---|---|
| `Assets/_Game/Resources/Boss/Sector1.asset` (`SectorData`) | Keep `id = sector1`, `healthSegments = 2`, `hpPerSegment = 300`, `posturePerPhase = [100,100]`, `scrap = 80`, `lockOnReleaseDistance = 25` |
| `Assets/_Game/Resources/Boss/MireilleArchetype.asset` (**new**) | Copy `DuelistArchetype.asset`, keep Duelist style, replace moves and AI weights. Neutral **0.80 / 0.50 s**. Do not mutate Lian's asset |
| `Assets/_Game/Resources/Girls/Mireille.asset` (`GirlData`) | Preserve `id = G8`, `gearId = fencing_bracer`, `gearSocket = SignatureGear` and existing dialogue. Keep `overridesGameplayTimings = 0`; put Mireille's timings in her own archetype. Map G8 to that archetype in the roster |
| `DuelistBossController` / `DuelistContentFactory` | Add a `MireilleEchoController` component alongside the shared controller. Make any procedural fallback produce the same Mireille data |
| `GreyboxArenaBootstrap.cs` | Route G8 to Mireille's archetype in `LoadBossArchetype()` and in the main gameplay spawner |
| Echo data | `echoEnabled`, `echoDelayFrames = 24`, `echoDamage`, `echoPosture`, `echoActiveFrames = 6`. Do not derive the delay from music BPM |
| Stance data | `stanceFrames = 72`, `stanceTimeoutRecoveryFrames = 48`, `counterMove = M5c`, `counterStartupFrames = 24` |
| Telegraph and VFX | Pool **4** phantom rapiers and **4** floor markers; three simultaneous red volley markers are the maximum. Keep telegraph materials separate from girl tints |
| Hero ability | Add **Second Step** to the ability inventory |

- Derive telegraph colour from `parryable`: true → white, false → red. The stance is a separate non-attack state and emits no telegraph.
- Runtime state must not write back into ScriptableObjects.
- If the pool cannot display an echo, cancel the remaining string harmlessly and log an error. Never create an invisible damaging hit.
- **Validation:** every white startup ≥ **20f** and every red startup ≥ **48f**; every echo exactly **24f** after its original; impacts at least **24f** apart; no Titan module; only the final deathblow ends the fight.

### 10.2 State machine

| State | Enter / exit |
|---|---|
| Dormant → Intro → Idle | Gate trigger → intro ends → combat |
| Idle / Approach | Neutral interval → Telegraph, or CounterStance |
| Telegraph → Attack | Startup → active hit → next hit, EchoWait or Recovery |
| EchoWait | Final original hit ended; wait for its echo → Recovery |
| CounterStance | Player hit → Counter M5c; 1.20 s expires → Recovery |
| Recovery / Recoil | Punish window → Idle |
| Staggered | 1.5 s → Idle |
| Broken / ForcedBroken | Deathblow, or normal-break timeout → Approach with armor |
| Deathblow | Segment 1 → PhaseTransition; segment 2 → gear-tear → Shutdown |
| PhaseTransition | Fixed end at 2.67 s → Idle with 1.0 s armor |

Drive hitboxes, echoes and the stance from the fixed 60 Hz combat clock. Animation events are cosmetic except the hero's `OnDeathblowImpact`. Within a tick, resolve a stance expiry before player hits; resolve breaks before starting any later boss hit. Breaks take priority over attacks. On reset, clear all echoes and restore time scale.

### 10.3 Events for audio, VFX, UI and camera

Reuse the events and payloads in `boss1-duelist-spec.md` §10.3 for intro, nameplate, combat start, telegraphs, parries, health, posture, stagger, break, deathblow, phase, shutdown and reset. **ParryResolver remains the only source of contact audio.**

| Event | Payload | Mireille hook |
|---|---|---|
| `OnEnemyAttackStarted` | Existing Unity signature: `GameObject, int, TelegraphKind` | Primary white diamond or red triangle warning; existing `telegraph_white` or `telegraph_red`. Each echo gets a unique attack ID |
| `OnTelegraphStarted` / `OnTelegraphFlash` | As in the Lian spec | Solid marker for physical hits; dashed marker for echoes. Flash 0.20 s before impact. Bridge Unity events to design events so each hit plays only one primary warning |
| `OnEnemyAttackActive` | Existing: `GameObject, int` | Physical hit: `mireille_rapier_swish` and a ballet shoe tap. Echo: no second primary warning |
| `OnMireilleEcho` (**new, PROPOSED**) | `bossId, sourceAttackId, echoAttackId, state`; state: Created, Active, Ended, Cancelled | **Created:** spawn phantom and dashed marker. **Active:** quieter echo swish. **Ended / Cancelled:** dissolve and return to pool |
| `OnMireilleStance` (**new, PROPOSED**) | `bossId, state`; state: Started, Triggered, Expired, Cancelled | **Started:** `mireille_en_garde_chime`. **Triggered:** `mireille_riposte_ring`. **Expired:** soft descending hum. No stance event plays a telegraph colour |
| `OnParryResolved` | Shared result payload | Shared white-gold parry sparks and ring. For an echo, add a short crystalline shatter through this same handler |
| `OnPlayerAttackResolved` | Existing: `PlayerAttackResult, GameObject, int` | `Blocked` for a player attack absorbed by the stance |
| `OnBossBroken` / `OnBossStaggered` | As in the Lian spec | Clear echoes, stance and markers |
| `OnMireilleBanter` (**new, PROPOSED**) | `girlId, hookId, subtitle` | Portrait subtitle. Subtitles alone are sufficient for MVP |
| `OnBossGearTearStarted` / `OnBossGearTear` / `OnBossStrippedState` | Existing gear events, GDD §2.2 | Tear fencing bracer and armored blade rig |
| `OnScrapIntake` | Existing: `string, int, string` | Gear intake, then boss scrap |
| `OnBossGearAcquired` / `OnAbilityAcquired` | Existing gear event; `abilityId, girlId, slot` | `DoubleJump`, then `SecondStep` |
| `OnAbilityUsed` | `abilityId, slot` | Hero's Second Step thrust and katana afterimage |
| `OnEncounterReset` | reason | Stop Mireille audio, clear echoes and indicators, restore camera |

Suggested new audio IDs for `AudioClipBank`: `mireille_shoe_tap`, `mireille_rapier_swish`, `mireille_echo_shimmer`, `mireille_echo_shatter`, `mireille_en_garde_chime`, `mireille_riposte_ring`, `mireille_volley_release`. Play `mireille_echo_shimmer` when a white echo is created, instead of stacking the full primary white chime; the flash tick 0.20 s before each impact remains the shared timing cue. For M4, play one primary red alarm at the start, then `mireille_volley_release` on each shot.

Mix shoe taps below the warning sounds. Make the white echo shimmer brighter and shorter than the red volley sound. Every warning must remain distinguishable with music muted or in mono.

### 10.4 Banter hooks

Keep the existing lines from `Mireille.asset` and GDD §2.2 and §6.3. New lines below are **PROPOSED**.

| Hook | Trigger | Line | Limit |
|---|---|---|---|
| `kidnapping` | Intro kidnapping | "Darling {chosen}, you're coming with us." | Once |
| `bossIntro` | First intro | "For {chosen}, you climb down the whole tower? How devoted." | Once per fight |
| `phaseChange` | Phase transition | "Mm. You're better than you look." | Once |
| `gearTearReaction` | Gear-tear 1.00 s | "Careful with that. It cost more than your jacket." | Once |
| `defeat` | Gear-tear 1.80 s | "Run along. She's been counting the minutes." | Once |
| `mireilleFirstEchoHit` (**PROPOSED**) | First white echo hits the player | "Missed your second step. Shall we try that again?" | Once per attempt |
| `mireilleCounter` (**PROPOSED**) | First triggered riposte | "I was just about to ask you to do that." | Once per attempt |
| `mireilleStanceExpired` (**PROPOSED**) | First stance expires untouched | "Patient, too? You're spoiling all my fun." | Once per attempt |
| `mireillePerfectEcho` (**PROPOSED**) | First perfect parry on an echo | "Oh, you can follow along. How delightful." | Once per attempt |
| `finalOperator` | If Mireille is a final-engine operator | "So close to {chosen}. And yet so far." | Shared operator rules |

General optional-banter cooldown is **20 s**. Phase, gear-tear and defeat lines take priority. Use `{chosen}` for any reference to the chosen girl and never name another rival. All lines are livestream-safe and written for an adult character. If the player picked Lian, the existing intro line automatically uses Lian as `{chosen}`.

## 11. Tuning and playtest checklist

- [ ] Normal picks never produce Mireille while Lian and Kaede are available. Pick Lian, mark Kaede unavailable → Mireille spawns in the same Skybridge arena. Debug override and Option A also start this fight. Picking Mireille never makes her a boss.
- [ ] Beat both phases with a level 1 starter kit; repeat at level 3.
- [ ] Verify all frame timings at 60 FPS and at lower render rates. No white warning is shorter than 0.33 s and no red warning shorter than 0.80 s.
- [ ] Verify every M1 and M2 hit creates one white echo 0.40 s later, at the recorded position, including after a parry or miss. Verify echoes never create further echoes.
- [ ] Mute music and change the test music tempo; echo timing stays 0.40 s. Intro remains 5.33 s, retry 2.67 s and transition 2.67 s.
- [ ] Check that the original and echo are distinguishable when both markers overlap, including muted audio, mono audio and reduced motion.
- [ ] Hold guard through an echo: it guards rather than parries. Perfect-parry a final echo: recovery extends by 0.20 s once.
- [ ] Escape M3 and M4 at the centre and near the edge. One sideways dash avoids the whole volley.
- [ ] Hit M5 with a light attack, a heavy attack and Reversed Tide: each is countered once, deals no damage, and Reversed Tide keeps its cooldown. Confirm the stance shows no telegraph colour.
- [ ] Wait through M5: she is open for exactly 0.80 s. Test hits on the frames immediately before, at and after 1.20 s.
- [ ] Break or stagger her during M1 echoes, M3 leap, M4 and M5; confirm all effects clear.
- [ ] Confirm three perfect parries stagger her; confirm armor, regeneration and the 90 HP low-health threshold.
- [ ] Remove each segment by posture break and by forced break. Confirm damage alone never kills her.
- [ ] Die during a volley; retry at CP2 and confirm a clean reset to Mireille.
- [ ] Complete and skip the gear-tear; quit and continue during it. Confirm one grant of 80 XP/scrap, double jump and Second Step, and that she remains in her full plug suit.
- [ ] Cross the Sector 2 double-jump gap after defeating her. Test Second Step against a Bulwark and confirm Reversed Tide still works independently on V.

## 12. Locked fighting style and open questions

Mireille retains her locked style: **ballet fencer; pirouettes into rapier thrusts, white thrust flurries and pirouette cuts repeated by rapier echoes, red leaping lunge and rapier-echo volley, and the en garde riposte**. All move names in this document are original working names.

### Questions for Elf (The Nose Knows)

1. Does the five-petal rapier guard make her thin blade readable at the gameplay camera, and should the same petal shape appear on her echo projector?
2. Can her fencing bracer, shoulder rail and upper-back echo projector read as one detachable mechanical assembly when the hero tears them free?
3. Are hollow phantom rapiers preferable to faint full-body echoes of Mireille? This spec uses rapiers so the player can always tell which figure is the real boss.
4. Do plum `#6B2E5C` and muted rose `#C76B85` stay distinct from red danger warnings, interaction purple and the chosen girl's magenta under the Skybridge lighting?
5. Should her fight outfit use the proposed armored dance kilt or fitted trousers with the tailored armored jacket?

Written with Grok Bot, Jan 1, 2027.
