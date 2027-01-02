# Boss #3 — Sector 3 Conductor + Titan Build Spec (Astra)

> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

> **Engine:** Unity URP. **Source:** GDD v0.5.8 (updated from v0.5.5 in the v0.5.8 pass), especially §4, §5, §6, §7, §8.3, §8.6 and §13. If this spec and GDD v0.5.5 disagree, the GDD wins.
> **Values:** Unmarked numbers come from GDD v0.5.5. Values marked **proposed** are new implementation defaults. Whole tables or bullets marked **proposed** contain proposed values except where a value is identified as GDD. Energy-ring values are reused exactly from GDD §8.6, where that section marks them proposed.
> **Scope:** One shared Conductor moveset plus the shared Titan growth module. **Astra is the default Sector 3 boss** (GDD v0.6.1; §12). Vela replaces her if Astra is picked and is covered in §1.2. Iris has moved to Sector 2 and has no Titan phase. Sector 3 is in both the target build and MVP (GDD §7.2, §12). Pacing budget: 6.5 min for the Sector 3 boss, including learning and retries (GDD §11).

## Build readiness

**BUILD-DONE** means the gameplay exists in code at `9490059`; final art may still be pending. **BUILD-READY** means the rules are settled enough to code and test now; it does not mean the code already exists. **NEEDS ART** means the logic can be built, but its finished look needs new or adapted art or animation; use the listed fallback meanwhile. **OPEN** means a decision or unresolved question remains. Fairness floor for every attack: white warnings at least **0.33 s (20f)**, red warnings at least **0.80 s (48f)**.

Astra is the default slot 3 boss; Vela replaces her when the player picks Astra (GDD §7.2). She has no separate stub: `ConductorBossController` already runs all three phases in greybox. Unity checked read-only on `claude-mode` at `9490059`.

| Part | Status | Current build at `9490059` and what to do |
|---|---|---|
| Stats | **BUILD-DONE** | `Resources/Boss/Sector3.asset`: 3 × 320 HP, posture 100 / 140 / 160, 120 XP/scrap. Regen 6/s, or 3/s below 30% HP, is in code |
| Energy bolt volley | **BUILD-DONE** | White, 0.80 s then 0.45 s per bolt. Three homing bolts, 12 damage each; perfect parry reflects. Replace the white spheres with gold and midnight-blue VFX |
| Energy lance | **BUILD-DONE** | White, 0.90 s, 24 m/s, 18 damage; the aim locks 0.20 s before firing. Add the floor line |
| Pull wave | **BUILD-DONE** | Red, 0.90 s, radius 6 m, 15 damage, with the pull during the last 0.30 s. Limit the pull to players inside the ring (§4), and add the floor decal |
| Giant palm sweep | **BUILD-DONE** | Red, 1.10 s, 140°, 10 m / 16 m, jumpable below 1.6 m. Add the floor decal |
| Giant stomp | **BUILD-DONE** | Red, 1.20 s, local circle of 4 m / 5 m that locks 0.40 s before impact. Add the floor decal |
| Giant punch and slow-mo | **BUILD-DONE** | 1.20 s wind-up, 0.20× slow-mo, 0.60 s unscaled prompt and 0.90 s assist. Success gives 40 posture; a miss deals 35 damage and 50 posture. Fix breaks and staggers that the end of the punch overwrites |
| Finger flick shockwave | **BUILD-DONE** | Red, 1.00 s, 14 m/s ring for up to 1.50 s; the player can jump over it. Add a visible ring |
| Double giant punch | **BUILD-DONE** | Phase 3 only; each strike has its own 1.20 s wind-up and prompt, with a 0.60 s gap |
| Armor and three-perfect stagger | **BUILD-DONE** | 1.0 s armor after transitions and break timeouts; three perfect parries stagger for 1.5 s. A reflected projectile hitting Astra currently resets the player's perfect-parry count; remove that reset |
| Phase transitions and Titan growth | **BUILD-DONE** | Grows to 8 m and 15 m over 2.40 s and fires the Titan events. The transition clock starts after the deathblow ends instead of when it starts; `OnTitanCoreAbsorbed` fires at the start of growth instead of 1.72 s |
| Break, deathblow and retry | **BUILD-DONE** | `KatanaCombatController` finds the Conductor. Titan gauntlet lands at 0.50 s with the core 1.5 m high. Measure the core range horizontally, and restore the gauntlet and CR8 on retry |
| AI | **BUILD-READY** | Opening attacks, weights, ranges, cooldowns and repeat limits exist. Still to add: anti-turtle (§5.4) and giant-phase repositioning (§2) |
| Arena use | **BUILD-DONE** | `Sector3ArenaBootstrap` builds the 48 m floor, CR8 at Z = 26 and the growth marker at (0, 0, 12); lock-on 52 m. `TitanCameraFraming` uses 6 m and 8 m. None of the code found draws Astra's floor decals: add them |
| Gear-tear | **NEEDS ART** | `Sector3Flow` starts the shared `GearTearSequence` after the 1.2 s shrink and grants `astrolabe_disc` and 120 XP/scrap. Needs the detachable astrolabe and a full-coverage stripped state. Pocket Astrolabe is Target tier and not granted or coded |
| Character model and Titan gauntlet | **NEEDS ART** | Tinted capsule with a cylinder disc and cube gauntlet. Needs Astra's adult model, astrolabe and the shared right Titan gauntlet with its core |
| Banter | **BUILD-READY** | Main lines match `Resources/Girls/Astra.asset`, and `CombatHud` shows `LastBanter`. The intro line is replaced by the sector context line when combat starts; show both as subtitles in order |
| Audio events | **BUILD-DONE** | `PrototypeAudio` plays white and red warnings and Astra and Titan sounds from `Audio/sfx/2027-01-01-set7/`, including growth, core absorb and slow-mo. Add the missing events under Mismatches |
| Music | **OPEN** | REX MODE and Elf still need to decide who owns music production. Keep the same timers without music; 150 BPM is only a timing target |

### Stub-replacement order for Unity

After every step, run a fight from start through all three deathblows, the shrink, the gear-tear and the exit, and test one retry. Astra stays on `ConductorBossController`. Vela uses the same controller, so retest her after any shared change.

1. **Keep the existing greybox fight.** Continue spawning Astra's `ConductorBossController` from `Sector3ArenaBootstrap.ResolveGirl()`. Do not replace or disable it.
2. **Fix breaks during the giant punch.** Make `EndSpectacle()` return without changing state when the parry caused a break or a three-perfect stagger. Also stop reflected hits from resetting the perfect-parry count.
3. **Fix transition timing.** Start the 6.40 s transition at the beginning of the non-final deathblow. Fire growth at 0.90 s, core absorb at 1.72 s and growth end at 3.30 s.
4. **Add floor telegraphs.** Draw every red attack area and the lance line from the first warning frame, using simple primitives.
5. **Fix retry, deathblow range and projectiles.** Clear shots on break, stagger and transition; clear cooldowns on phase change; restore the detached gauntlet and CR8 on retry; use horizontal distance to the Titan core.
6. **Finish the AI.** Add anti-turtle and giant-phase movement.
7. **Finish the camera and exit.** Add the spectacle and deathblow camera shots and the Cinemachine blend. Restore the post-boss route before the final fight, as GDD §13.1 item 36 describes; until then keep the current route to the Cradle Chamber so the run can end.
8. **Swap in final presentation.** Attach Astra's model, astrolabe, Titan gauntlet, final animations and stripped state.
9. **Add Pocket Astrolabe.** Grant and implement the Target-tier hero ability. The existing 120 XP/scrap and stored gear already let the player continue.

### Animation clip list — details in §9

Reuse the shared adult humanoid rig through an Animator Override Controller. Clip ids below are from `animation-clip-list.md`; at `9490059` no standalone boss `.anim` files were found, and the Sector 3 boss is a capsule. Until a source clip exists, use the capsule and floor telegraphs.

| Astra clip | Source | New clips |
|---|---|---:|
| P1 combat idle/hover, glide forward, back, left, right, quick backstep | New Conductor locomotion; temporary: Lian's locomotion and Iris's hover loop. Clip ids: `conductor_idle`, `conductor_glide_f`, `conductor_glide_b`, `conductor_glide_l`, `conductor_glide_r`, `conductor_backstep` | 6 |
| Intro: turn from core, disc raise | New. Clip ids: `conductor_intro_turn`, `conductor_overhead_cast`; `conductor_overhead_cast` is delivered in P1 for Iris | 2 |
| Intro override: disc spin and look up at the core | New, Astra only. Clip ids: `astra_intro` | 1 |
| Energy bolt volley: charge, launch, recover | New. Clip ids: `conductor_bolt_charge`, `conductor_bolt_launch`, `conductor_bolt_recover` | 3 |
| Energy lance: aim, fire + recover | New. Clip ids: `conductor_lance_aim`, `conductor_lance_fire` | 2 |
| Pull wave | New. Clip ids: `conductor_pull_wave` | 1 |
| P1 hit flinch, projectile-reflect flinch, 3-perfect stagger | Lian's shared hit flinch (use the same clip for the reflect flinch), recoil and 3-perfect stagger. Clip ids: `girl_shared_parry_recoil`, `girl_shared_hitreact_light`, `girl_shared_stagger` | 0 |
| P1 break enter, broken loop, recover | Lian's shared breaks, also used by Iris. Clip ids: `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover` | 0 |
| P1 deathblow victim | Lian's non-final deathblow victim clip. Clip ids: `girl_shared_deathblow_victim` | 0 |
| Titan growth: absorb and grow, rise and grow | New. Clip ids: `titan_shared_growth_absorb`, `titan_shared_growth_rise` | 2 |
| Titan idle, walk, turn left/right | New; temporary: Lian's locomotion, slowed and scaled. Clip ids: `titan_shared_idle`, `titan_shared_walk`, `titan_shared_turn_l`, `titan_shared_turn_r` | 4 |
| Giant palm sweep | New. Clip ids: `titan_shared_palm_sweep` | 1 |
| Giant stomp | New. Clip ids: `titan_shared_stomp` | 1 |
| Giant punch: wind-up, approach, knocked aside, impact, recover; double punch reuses all | New. Clip ids: `titan_shared_punch_windup`, `titan_shared_punch_approach`, `titan_shared_punch_parried`, `titan_shared_punch_impact`, `titan_shared_punch_recover` | 5 |
| Finger flick shockwave | New. Clip ids: `titan_shared_finger_flick` | 1 |
| Titan hit flinch, Titan 3-perfect stagger | New. Clip ids: `titan_shared_hitreact`, `titan_shared_stagger` | 2 |
| `titan_shared_kneel_gauntlet_down`, hold loop `titan_shared_kneel_loop`, `titan_shared_stand` | New | 3 |
| Titan deathblow victim: non-final core hit, final core crack | New. Clip ids: `titan_shared_deathblow_victim`, `titan_shared_deathblow_victim_final` | 2 |
| Titan shrink, kneel shutdown loop | New. Clip ids: `titan_shared_shrink`, `titan_shared_defeat_loop` | 2 |
| Hero P1 deathblow | Shared hero deathblow from Lian. Clip ids: `hero_deathblow` | 0 |
| Hero Titan core deathblow, spectacle parry success, spectacle parry miss | New. Clip ids: `hero_deathblow_titan`, `hero_spectacle_parry`, `hero_spectacle_knockback` | 3 |
| Gear-tear reaction | Reuse Astra's kneel shutdown loop. Clip ids: `titan_shared_defeat_loop` or shared `girl_shared_gear_tear_victim`, counted separately | 0 |
| Facial poses: cool/composed, defeated | Shared facial blend shapes, as for Iris | 0 |
| **Total** | | **41** |

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

§9 budgets 51 clips if every P1 reaction, break, deathblow and facial pose is authored separately. This list reuses Lian's shared clips and shared blend shapes for ten of them. Vela reuses all shared Conductor and Titan clips.

### Mismatches between code and this doc at `9490059`

| Type | Mismatch |
|---|---|
| **Unity fix** | `EndDeathblowLock()` starts the transition after the 0.90 s deathblow, then `TickGrowth()` adds another 0.90 s. Each transition takes **7.30 s** instead of **6.40 s**. `OnTitanCoreAbsorbed` fires together with `OnTitanGrowthStarted`, at 1.80 s from the deathblow start, instead of at 1.72 s. `OnTitanGrowthEnded` fires in `FinishTransition()` instead of when growth ends at 3.30 s |
| **Unity fix** | If a successful spectacle parry fills posture or triggers the three-perfect stagger, `EndSpectacle()` immediately changes the state back to Recovery. Preserve the break or stagger |
| **Unity fix** | Assist slow-mo stays at 0.20× for the full 0.90 s. The spec ramps back during 0.60–0.75 s and leaves 0.75–0.90 s as grace at normal speed |
| **Unity fix** | The missed giant punch goes through `PlayerVitals.ReceiveAttack()`, so dodge i-frames can avoid it. §4 proposes that a dodge during slow-mo does not avoid it |
| **Unity fix** | Breaking, staggering and transitions do not clear Astra's remaining projectiles, although §3.1 says to clear telegraphs. Cooldowns are not cleared at the next phase |
| **Unity fix** | `NotifyReflectedHit()` resets the perfect-parry count when a reflected projectile hits Astra. Only the player's normal parry, guard or received hit should reset it |
| **Unity fix** | `PullPlayer()` pulls the player during the last 0.30 s without checking the 6 m radius |
| **Unity fix** | `ConsiderDeathblow()` measures 3D distance to the core instead of horizontal distance. During growth the boss root stays at Y = 1 until the transition ends, so the growing model sinks into the floor |
| **Unity fix** | Retry does not restore CR8's color or reattach a gauntlet that `ExposeCore()` detached. Nothing in `ConductorBossController` ends slow-mo when the player dies; it ends only when the fight resets |
| **Unity fix** | Anti-turtle and giant-phase walking are missing. `GearTearSequence` stores the Sector 3 gear and gives 120 XP/scrap but does not grant Pocket Astrolabe (Target tier) |
| **Unity fix** | `OnGiantPunchPromptShown`, `OnGiantPunchEnded`, `OnTitanShrinkStarted` and `OnTelegraphFlash` do not exist in `CombatEvents`. `Sector3Flow` loads the Cradle Chamber directly, skipping the bridge, post-boss printer and final approach |
| **Doc fix (applied)** | §10.3 now records the Titan and gear-tear events that already exist, with the payloads the code uses. The shared `GameObject` and numeric attack ID payloads are already wired to audio, so keeping them is better than changing every subscriber |
| **Doc fix (applied)** | §3.1 and §10.1 still gave the old red minimum of 30f (0.50 s). Both now use **48f (0.80 s)**, matching GDD §4.2. Astra's stricter 0.90 s and 1.00 s build minimums and all attack timings are unchanged |
| **Doc fix (applied)** | §1.2 still described Vela's older partial override and pointed Iris to the wrong document. It now points to the dedicated Vela and Iris docs |

**Fairness:** every Astra attack in the doc and in `ConductorBossController.Startup()` meets the floor. Shortest white: 0.45 s (bolts 2 and 3). Shortest red: 0.90 s (pull wave). The only doc violation was the outdated 0.50 s red minimum, now corrected. Outside these three fights, `Resources/Boss/DuelistArchetype.asset` still has **42f (0.70 s)** for Lian's red sweep.

## 1. Modular framework

| Layer | Data | Shared by all Conductors? |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 3 | Yes: HP, segments, posture per phase, scrap, slot traversal reward, arena, lock-on, deathblow anchor, Titan camera |
| Fighting style | `BossArchetypeData` (Conductor) → `BossMoveData[]` | Yes: attacks, timing, hitboxes, damage, AI, telegraph colors |
| Titan growth module | `TitanModuleData` (**proposed** asset) | Yes: growth scale, gauntlet, giant moves, spectacle parry, gauntlet-down deathblow, shrink. Enabled only in Sector 3 (GDD §13) |
| Girl presentation | `GirlData` | No: model, focus prop, palette, cosmetic VFX/audio, portraits, banter |

- **Assignment (GDD v0.6.1, current rule):** read the boss from the saved `RunLineup`. The fixed lineup is resolved once at character selection: **Astra**, or **Vela** if Astra is picked. Retries and reloads keep the same girl. Both use Astra's Titan module (§1.2).
- Per-girl data cannot change gameplay timings, hitboxes, damage or telegraph colors (GDD §7.1).
- Astra is a clearly adult cool star-navigator: midnight blue and gold, tall collar, long silver-blue hair, floating astrolabe disc. Original design only. No gore: damage and shutdown show sparks, broken armor parts and dimming lights. Livestream-safe throughout.
- **Giant-scale framing stays tasteful:** the giant attacks with her hands, feet and energy, never with her body. Every Titan deathblow targets the mechanical Titan Core on the back of her right gauntlet; no strike targets her body. Break, kneel and shrink poses are neutral and balanced, following GDD §14 while shrinking (GDD §8.3).

### 1.1 Astra presentation

| Field | Astra (G3) |
|---|---|
| Archetype | Cool star-navigator; sees everything from a distance |
| Weapon / focus | Floating astrolabe disc (GDD §6.1, §8.3) |
| Focus socket (**proposed**) | `Focus` socket in front of her chest at human scale; the disc hovers and projects all Phase 1 energy. At giant scale the disc scales with her and orbits her left side, leaving the right gauntlet clear |
| Palette (GDD §6.1) | Midnight blue and gold. GDD gives no hex; **proposed:** midnight blue `#1B2A4A` (World's CR7/CR9 midnight blue) and gold `#C9A45C` (World's gold trim) |
| Look | Tall collar, long silver-blue hair. **Proposed:** silver-blue hair `#A9BDD6`, full-length armored coat and boots |
| Projectile VFX tint (**proposed**) | Gold `#C9A45C` core with a midnight-blue `#1B2A4A` halo. The white telegraph ring around each bolt stays white |
| Titan Core tint | Small accent on the neutral core in Astra's gold `#C9A45C` (**proposed** hex). The core itself stays neutral pale gold-white `#F3E6D8` (World CR8) |
| Titan gauntlet (**proposed**) | Shared right gauntlet/bracer in steel with midnight-blue and gold trim; core on the outer back of the gauntlet |
| Cosmetic audio (**proposed**) | Clear bell-like chimes, soft orbital whir, crystalline disc hum |
| Intro staging (**proposed**) | Turns from the CR8 core, raises and spins the astrolabe disc |
| Defeat staging (**proposed**) | Shrinks kneeling; disc dims and settles beside her |
| Nameplate and gear label | **Astra — Sector 3**; **"Salvaged from Astra"** |
| `kidnapping` | "Take {chosen}. Nothing will get past me." |
| `bossIntro` | "{chosen} was never going to leave this tower with you." |
| Sector context line (shared, GDD §6.3) | "The Titan Core answers to whoever guards this spire." |
| `phaseChange` | "I recalculate. You are harder to predict." |
| `defeat` | "She told us exactly when you'd arrive..." |
| `finalOperator` (only if Astra is a final-boss operator, not this boss) | "Every route led you to us. {chosen} knew it would." |

### 1.2 Archetype reuse: Vela (shorter override list)

**v0.6.6:** Vela's dedicated fight spec is [`boss-slot3-vela.md`](boss-slot3-vela.md). Use it for her own attacks, gravity well and gadget escalation across all three Titan phases; this document remains the source for the shared Titan module and giant punch.

**v0.6.1, updated:** Vela keeps the Sector 3 slot, stats, Titan growth and giant punch when she replaces Astra, and uses the kit in `boss-slot3-vela.md` (GDD §6.4): white prism beams; red gravity well and slam; turrets and drones; misfire openings. The shared table in §4 is Astra's kit. The giant palm sweep, giant stomp, finger flick and both giant punches stay shared by Astra and Vela; Vela adds her own prism beams and gravity well in the giant phases. Iris's Sector 2 fight is in `boss-sector2-iris.md`.


When the player picks Astra, Vela gets the same Sector 3 presentation framework and Titan module, with her own kit and the following presentation overrides.

| Field | Vela (G7) |
|---|---|
| Focus | Prism lantern |
| Palette (GDD §6.1) | Indigo `#2F55D4` and lime (GDD; lime hex **proposed** `#A6D93B`) |
| Projectile VFX tint (**proposed**) | Indigo `#2F55D4` with lime flecks |
| Titan Core tint | Indigo `#2F55D4` (GDD §8.3) |
| Banter slots (`bossIntro` / `phaseChange` / `defeat`) | "Does {chosen} know you're testing my equipment without a permit?" / "Fascinating. Adding that to my notes." / "{chosen} designed half these locks herself. Odd, isn't it?" |

- Keep every girl's cosmetic colors away from red `#E0402F`, interaction purple `#8E5BD8` and the chosen girl's magenta. Vela's indigo is 38° of hue from interaction purple (GDD §14).

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **3** |
| HP per segment | **320** (Phase 1, Phase 2 and Phase 3). Nominal total 960; a deathblow removes whatever remains in the current segment |
| Posture max | **100** (P1), **140** (P2), **160** (P3); fills toward a break |
| Scale | P1 human scale; P2 **~8 m** after absorbing the Titan Core; P3 **~15 m** |
| Posture regen | **6/s**, starting after **3.0 s (180f)** without gaining posture |
| Low-HP regen | **3/s** (×0.5) while current segment HP is **below 30%**, i.e. below 96 HP. At exactly 96 HP, still 6/s |
| Regen paused | For 3.0 s after any posture gain; never regenerates while Broken or ForcedBroken. **Proposed:** also paused during Deathblow, PhaseTransition, Intro, giant-punch slow-mo and after player death |
| Posture break | P1: 2.5 s (150f) standard break. P2–P3: gauntlet-down; core exposed **2.5 s** from the slam at 0.50 s. Timeout resets posture to 0 and grants 1.0 s (60f) armor |
| Forced break | At HP 0: clamp HP, cancel attack and hitboxes, set posture to the phase maximum, show deathblow prompt. **No timeout** |
| Movement speed (**proposed**) | P1: strafe/glide 3.0 m/s, approach 6.0 m/s, turn 540°/s. P2: walk 4.0 m/s, turn 240°/s. P3: walk 5.0 m/s, turn 180°/s. Giant phases reposition rarely; most reach comes from attack range |
| Armor (**proposed definition**, same as Boss #1) | 1.0 s. No flinch and no 3-perfect stagger; posture gain is ignored. HP damage still applies, and reaching 0 HP still forces a break |

Player (base): 100 HP, 100 posture. Player posture recovers at 15/s after 1.5 s without gaining posture. At 100, the player is staggered for 1.2 s. The hit that causes the break deals its own HP damage normally. The next hit that deals HP damage gets +25%, consuming the vulnerability; a perfect or normal parry does not consume it. Unused vulnerability expires 2.0 s after the stagger ends. Ignore posture gain during stagger; posture resets to 0 when the 1.2 s stagger ends.

### Player posture by defense result

| Defense | Player HP | Player posture | Boss posture |
|---|---|---|---|
| Perfect parry | 0 damage; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0 damage; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard (hold Parry) | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 (**proposed**) |
| Red attack, any parry or guard | Full damage if the hitbox connects | 100% of attack posture | 0 |
| Successful dodge or jump | 0 | 0 | 0 |
| Giant-punch spectacle parry | 0 damage | 0 (**proposed**) | **40** (GDD) |
| Giant punch missed | 35 | 50 | 0 (**proposed**) |

**Proposed:** only dodge i-frames or leaving the hitbox avoids a red attack.

### Player damage reference (GDD)

| Player move | HP damage | Posture damage to boss |
|---|---|---|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy (Rising Cut) | 25 | 30 |
| Aerial light (each of 2) | 8 | 6 |
| Aerial plunge | 22 | 25 |
| Dash strike | 12 | 10 |
| Iaido Draw (stretch) | 35 | 40 |

Upgrades apply on top. The Sector 3 girl's stolen ability is acquired after this fight, so it never affects it. Aerial parry is target tier and disabled in MVP; do not require it, because every projectile in this fight is parryable from the ground (**proposed**).

**Giant hurtboxes (proposed):** in P2–P3 the player can hit her legs, feet and the lowered right gauntlet; hits on any of them count normally. When the gauntlet is on the floor after a sweep, stomp or punch, it is the easiest target. No attack needs the player to reach her upper body.

## 3. Timing and parry rules

- 60 gameplay frames = 1 s. All attack timings below are **game time**, except the giant-punch prompt. Hitstop (light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s) uses unscaled real time, excluding pause, and pauses gameplay time. Perfect and normal parry windows use scaled gameplay time.
- **Sequence (proposed):** each hit runs Startup → Active → Recovery. The next hit of a combo starts its Startup immediately after the previous hit's Active frames, so non-final hits have no separate recovery. Each hit damages the player at most once.
- **Perfect parry:** 0 ≤ elapsed ≤ 0.10 s after pressing Parry, frames 1–6.
- **Normal parry:** 0.10 < elapsed ≤ 0.20 s, frames 7–12.
- **Guard:** holding beyond 0.20 s. Releasing ends guard unless a parry window is still active (**proposed:** a tapped parry completes its window; guard requires holding).
- **Boundary:** `0 ≤ elapsed ≤ 0.10` = perfect; `0.10 < elapsed ≤ 0.20` = normal; `elapsed > 0.20` = guard if held. Exactly 0.10 s is perfect; exactly 0.20 s is normal.
- Parry covers a **140° frontal arc**. Attacks from behind cannot be parried. **Proposed:** for a projectile, the arc is measured toward the projectile at contact.
- **Spam penalty:** each press within 0.30 s of the previous press, including exactly 0.30 s, shortens the total window opened by that repeated press by 30%, minimum 0.08 s. The window recovers after 0.60 s without pressing. Total window: 0.20 → 0.14 → 0.098 → 0.08 s.
- **Telegraphs (existing design, GDD v0.5.5 §8 and §9.1):** white `#FFFFFF` = parryable, red `#E0402F` = unparryable, must dodge or jump (also §13). Only the per-attack colour assignments marked proposed are new. White telegraphs are visible at least **0.33 s** and red telegraphs at least **0.80 s** before impact (GDD §4.2). Purple `#8E5BD8` is for interaction only and is never a telegraph.
- **Giant-punch exception:** the spectacle parry uses unscaled real time: any fresh Parry press within **0.60 s** succeeds, or **0.90 s** with assist. It overrides the normal window and ignores the spam penalty (GDD §4.2).
- **Projectile parry (GDD §4.2):** projectiles can be parried; a perfect parry reflects them at the shooter. **Proposed (as the Sector 1 encounters spec):** a normal parry or guard destroys the projectile. A reflected projectile travels at **18 m/s** toward the shooter's hurtbox, deals **2× its HP damage** (bolt 24, lance 36) and no extra posture beyond the perfect-parry posture already given. A reflected projectile that reduces her HP to 0 forces a break; it never kills her (GDD §4.3).
- **Windows at giant scale:** parry, guard, dodge and i-frame windows stay the same in time in every phase. Only distances, hitbox sizes and telegraph presentation scale (§6.4).

### 3.1 Attack warnings (**proposed** presentation, except the GDD minimums and colors above)

- **Start:** on startup frame 0 of every hit, including each bolt, fire `OnEnemyAttackStarted(bossId, attackId, telegraphColor)`. Show the colored overlay on the focus (P1) or on the attacking hand, foot or finger (P2–P3), the matching floor decal, and an icon. Play the primary warning audio on the same frame.
- **White:** `#FFFFFF`, diamond icon, bright chime (`telegraph_white`). Each bolt or lance gets its own white flash 12f (0.20 s) before it reaches the player (`OnTelegraphFlash`).
- **Red:** `#E0402F`, triangular icon, low two-note alarm (`telegraph_red`). The hard minimum is **48f (0.80 s)** of visible and audible warning before impact. Build minimum for this boss is **54f (0.90 s)** in P1 and **60f (1.00 s)** for giant red attacks in P2–P3, because giant limbs travel farther and the camera is pulled back.
- **Giant and overhead attacks:** every giant red attack also draws a red floor decal of its exact hit area (circle for the stomp, band for the palm sweep, expanding ring outline for the finger flick), visible from frame 0. The decal is the main cue when the limb itself is above the frame.
- **Audio lead:** giant attacks add a deep rumble or whoosh under the alarm from frame 0. Warning audio for giant attacks plays in 2D. The primary audio lead equals the startup.
- **Off-screen:** if the attacking limb or the boss is off-screen, add an edge-of-screen indicator with the same color and icon, and a directional arrow toward the decal.
- **Giant punch:** the fist glows in Astra's gold during the 1.2 s wind-up, then shows the white parry flash at the end (GDD §8.3). The spectacle prompt itself is the unscaled UI parry prompt (§4.2).
- **Cosmetic layers:** Astra's gold trails and disc hum are quieter layers and never replace the primary cue. The Titan Core glow stays distinct from white and red (GDD §8.3).
- **Hold and clear:** keep the telegraph until the hit's active frames end. Clear it immediately on break, stagger, player death or reset. If HP reaches 0 during a giant-punch wind-up, cancel the punch and enter the forced break (GDD §8.3).
- **Clock and fairness:** warning timers use scaled gameplay time. Do not shorten startup to align an attack with music, and never change a hit's color after it starts.
- **Energy rings** on the traversal path use their own red outline with a 1.2 s warning (§8.1); they are not boss attacks.

## 4. Shared attack table

HP damage, player posture and base tells come from GDD §8.3. The giant punch wind-up is also GDD (1.2 s). Parry windows are GDD. **All other timing, audio cues, ranges, shapes, follow-ups and boss posture values in this table are proposed.** The GDD colors only Pull wave ("red ring") and the giant punch (white parry flash) explicitly; **proposed:** Energy bolt volley and Energy lance are white, and Giant palm sweep, Giant stomp and Finger flick shockwave are red, matching their listed responses. Growth burst is a transition with no damage.

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | Perfect and normal parry windows | Correct response | HP damage | Posture damage | Range | Combo follow-up |
|---|---|---|---|---|---|---|---|---|---|
| **Energy bolt volley 1–3** | 1 | **White `#FFFFFF`.** Focus glows, three bolts form in a row; white ring on each bolt; chime per launch. | Bolt 1 S: 48f (0.80 s)<br>Bolts 2–3 S: 27f (0.45 s) each<br>A: until contact<br>R: 48f (0.80 s) after bolt 3 | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s), timed to arrival | Parry each bolt; perfect parry reflects | 12 ×3 | **Player:** perfect 0; normal 4.5; guard 10.8; hit 18<br>**Boss:** perfect 27; normal 18; guard/hit 0 | Bolts travel 16 m/s, homing lightly until 6 m from the player; radius 0.4 m; lifetime 3.0 s | → next bolt; end after bolt 3 |
| **Energy lance** | 1 | **White `#FFFFFF`.** Focus aims a straight line; thin white line on the floor along the aim; rising chime. | S: 54f (0.90 s)<br>A: until contact<br>R: 54f (0.90 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s), timed to arrival | Parry (perfect reflects) or sidestep | 18 | **Player:** perfect 0; normal 6.25; guard 15; hit 25<br>**Boss:** perfect 37.5; normal 25; guard/hit 0 | Lance travels 24 m/s straight, 1.0 m wide, up to 40 m | None |
| **Pull wave** | 1 | **Red `#E0402F`.** Red ring around her feet, filling outward; low alarm and inward suction sound. | S: 54f (0.90 s)<br>A: 18f (0.30 s)<br>R: 48f (0.80 s) | None | Dodge out of the ring | 15 | **Player:** hit 20<br>**Boss:** 0 | 360°, radius 6.0 m around her, 0–3.0 m high. **Proposed:** pulls the player 2 m toward her during the last 18f of startup; the pull deals no damage | None |
| **Giant palm sweep** | 2, 3 | **Red `#E0402F`.** Arm draws across her body; red band on the floor in front of her; low alarm and heavy whoosh. | S: 66f (1.10 s)<br>A: 18f (0.30 s)<br>R: 60f (1.00 s) | None | Jump, or dash through with i-frames | 22 | **Player:** hit 30<br>**Boss:** 0 | P2: 140° arc, 10 m from her center, band 0–1.6 m high. P3: 140° arc, 16 m, band 0–1.6 m high. A 2.2 m jump clears it | None |
| **Giant stomp** (**proposed** move) | 2, 3 | **Red `#E0402F`.** Foot lifts high; red circle on the floor under the landing point. **Local circle only; no traveling shockwave** (v0.5.8); low alarm and rumble. | S: 72f (1.20 s)<br>A: 12f (0.20 s)<br>R: 66f (1.10 s) | None | Leave the circle, or dash out with i-frames. Jumping does not clear it | 24 | **Player:** hit 32<br>**Boss:** 0 | P2: radius 4.0 m. P3: radius 5.0 m. Circle tracks the player until 24f before impact, then locks. 0–3.0 m high | None |
| **Giant punch** | 2, 3 | **White parry flash** at the end of the wind-up. Right fist pulls back behind her, energy gathers 1.2 s, deep rumble, fist glows in Astra's gold. | Wind-up: 72f (1.20 s)<br>Approach: slow-mo, up to 0.60 s real time (0.90 s assist)<br>R: 72f (1.20 s) after the outcome | Spectacle: fresh press within 0.60 s real time (0.90 s assist) | **Slow-mo spectacle parry** (§4.2) | 35 if missed | **Player:** success 0; miss 50<br>**Boss:** success 40; miss 0 | Fist reaches the player wherever she stands in the arena; impact area radius P2 3 m, P3 4 m | None |
| **Finger flick shockwave** | 3 | **Red `#E0402F`.** Flicks a finger; red ring outline expands on the floor. **The only traveling shockwave in this fight** (v0.5.8); low alarm and sharp flick. | S: 60f (1.00 s)<br>A: ring travels outward for up to 90f (1.50 s)<br>R: 54f (0.90 s) | None | Jump over the ring | 18 | **Player:** hit 25<br>**Boss:** 0 | Ring expands from her feet at 14 m/s to the rim; ring 0–0.8 m high, so a jump clears it | None |
| **Double giant punch** | 3 | Two right-fist wind-ups in a row, each with the giant punch tell and white flash. | Each wind-up 72f (1.20 s); second wind-up starts after the first outcome and its 36f (0.60 s) gap<br>R: 84f (1.40 s) after the second outcome | Spectacle, twice | **Two slow-mo parries** | 35 each | As giant punch, per strike | As giant punch | Second strike always follows unless a break occurs |

### 4.2 Giant-punch slow-mo parry sequence (GDD §8.3, §13)

1. **Telegraph:** 1.2 s wind-up, audio rumble, fist glow in Astra's gold with a white parry flash at the end. Fire `OnEnemyAttackStarted` at wind-up frame 0 and the new `OnGiantPunchWindupStarted`.
2. **Slow-mo:** when the fist starts moving toward the player, time drops to **0.20×** for up to **0.60 s real time** (≈0.12 s game time). Music muffles (§6.5). Cinemachine blends to a low side angle that frames the hero, the katana and the incoming fist. Fire the new `OnGiantPunchSlowMoStarted`.
3. **Prompt:** a **parry prompt** appears on the unscaled UI. Use the normal parry input. Fire the new `OnGiantPunchPromptShown`.
4. **Success:** a fresh parry press anywhere during the **0.60 s unscaled real-time** prompt = **spectacle parry**, resolved by `ParryResolver`, which fires `OnParryResolved` with `Perfect`. It overrides the normal parry window and ignores the spam penalty. Huge white-gold spark burst, shockwave ring, camera kick; the fist is knocked aside; the boss staggers and takes **40 posture damage**. Slow-mo ends with a 0.15 s real-time ramp back to normal speed. If this fills her posture, she breaks normally.
5. **Miss:** no parry = full hit (35 damage, 50 posture) and knockback (**proposed** 6 m, clamped inside the arena); `ParryResolver` fires `OnParryResolved` with `Hit`; slow-mo ends.
6. **Cancel:** if the boss reaches 0 HP during the wind-up, cancel the giant punch and enter the forced break immediately. The giant punch never replaces or triggers the final kill by itself. Every Sector 3 fight still ends with the player's deathblow.
7. **Assist:** if the player misses the spectacle parry twice in a row, slow-mo and the prompt last **0.90 s unscaled real time**. **v0.5.8 rule (GDD §8.3):** counted from the slow-mo start in unscaled real time. Normal: prompt 0.00–0.60 s, then a 0.15 s ramp, tail 0.75 s. Assist: prompt 0.00–0.90 s = slow-mo 0.00–0.60 s + ramp 0.60–0.75 s + 0.15 s grace at normal speed, 0.75–0.90 s. The fist is held short of impact until the prompt closes, so an assist miss lands at 0.90 s. A fresh press anywhere in the open prompt is a spectacle parry. **Proposed:** the assist stays on until a spectacle parry succeeds, then resets the miss count.
8. **Interruptions:** on player death, scene change or interruption, restore normal time scale and gameplay camera.
9. **Double giant punch (proposed):** each strike runs the full sequence with its own slow-mo and prompt. A successful first parry does not cancel the second strike. If the first strike breaks her, cancel the second. Each strike counts separately for the assist miss count.
10. **Fist:** every giant punch, including both strikes of the double giant punch, uses the right gauntlet that holds the Titan Core (GDD §8.3).
11. **Implementation (GDD §13):** one reusable set-piece controller binds Astra (or Vela, if Astra is picked), her right fist target and the hero. The approach Timeline drives the Cinemachine track and the slow-mo signal; camera PlayableDirectors use Unscaled Game Time; character Animators stay on scaled time so the fist visibly slows.

### Tracking and movement during attacks (**proposed**)

- P1: during startup, Astra turns toward the player until the last **12f (0.20 s)** before release. The lance line locks at that point. Bolts home lightly until 6 m from the player.
- Giant phases: she turns toward the player until 18f (0.30 s) before active frames; giant turns are slow, so attacks rely on wide arcs and floor decals.
- **Pull wave:** centered on her and fixed. The player at exactly 6.0 m is hit.
- **Giant palm sweep:** the band is fixed when the arm starts moving. Its height is 0–1.6 m, below the 2.2 m jump.
- **Giant stomp:** the circle follows the player until 24f (0.40 s) before impact, then locks. It is 3.0 m high, above the jump apex, so the player must leave it.
- **Finger flick shockwave:** expands outward from her feet; use a swept radial test. Each player is hit at most once.
- **Giant punch:** the fist aims at the hero during slow-mo (GDD §13). It cannot be dodged out of; the spectacle parry is the intended answer. **Proposed:** a dodge during slow-mo does not avoid it.
- Dodge (GDD): 5.0 m in 0.18 s, cooldown 0.45 s starting at dash start, i-frames 0.00–0.20 s.

### Perfect-parry recoil (**proposed resolution**)

- **Bolts and lance:** a perfect parry reflects the projectile; a normal parry or guard destroys it. Astra has no recoil from a destroyed projectile; a reflected projectile that hits her gives the normal hit reaction.
- **Non-final bolt:** the volley continues on its listed schedule.
- **Spectacle parry:** the fist is knocked aside and she staggers for **proposed** 1.0 s (60f) after the ramp, during which the player can hit the lowered gauntlet. In the double giant punch this stagger is replaced by the 0.60 s gap before the second wind-up.
- **Third consecutive perfect parry:** overrides and causes the stagger in §6.2.

<!-- posture-matrix:start -->

### 4.1 Posture damage matrix — player and Sector 3 Conductor / Titan

Posture starts at **0** and fills toward a break. Values are per hit, for base characters without upgrades. **(proposed)** marks new values or behavior. Keep fractional values; do not round. Apply upgrades afterward.

**(a) Player attacks on the boss**

| Player attack | Clean hit → boss posture | Blocked by boss → boss posture | Player posture from either | Boss HP damage if blocked |
|---|---|---|---|---|
| Light 1 / Light 2 | 8 | 4 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Light 3 | 12 | 6 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Heavy (Rising Cut) | 30 | 15 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Aerial light (each of 2) | 6 | 3 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Aerial plunge | 25 | 12.5 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Dash strike | 10 | 5 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Iaido Draw (stretch) | 40 | 20 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Reflected bolt / lance | 0 extra **(proposed)** | — | 0 | HP 24 / 36 **(proposed)** |

**Proposed:** Astra has no blocking state; blocked values define the case only. Deathblow removes the current segment and adds 0 posture damage.

**(b) Boss attacks on the player**

| Boss attack (each hit) | Normal parry → boss | Perfect parry → boss | Boss if guarded or hit lands | Guarded → player | Normal parry → player | Perfect parry → player | Hit lands → player | Avoided → both |
|---|---|---|---|---|---|---|---|---|
| Energy bolt (P1) | 18 **(proposed)** | 27 **(proposed)** | 0 | 10.8 | 4.5 | 0 | 18 | 0 |
| Energy lance (P1) | 25 **(proposed)** | 37.5 **(proposed)** | 0 | 15 | 6.25 | 0 | 25 | 0 |
| Pull wave (red, P1) | 0 | 0 | 0 | 20 | 20 | 20 | 20 | 0 |
| Giant palm sweep (red, P2–P3) | 0 | 0 | 0 | 30 | 30 | 30 | 30 | 0 |
| Giant stomp (red, P2–P3, **proposed** move) | 0 | 0 | 0 | 32 **(proposed)** | 32 | 32 | 32 | 0 |
| Finger flick shockwave (red, P3) | 0 | 0 | 0 | 25 | 25 | 25 | 25 | 0 |
| Giant punch / each double-punch strike (P2–P3) | — | Spectacle success: **40** (GDD) | 0 **(proposed)** | — | — | — | 50 | — |

The giant punch uses only the spectacle rules: a normal timed parry is not a separate outcome, because any fresh press in the prompt succeeds.

**(c) Regeneration and breaks**

| Rule | Player | Sector 3 boss |
|---|---|---|
| Maximum posture | 100 | 100 (P1), 140 (P2), 160 (P3) |
| Regeneration in combat | 15/s | 6/s at current-segment HP ≥ 96; 3/s below 96 |
| Delay before regeneration | 1.5 s after last posture gain | 3.0 s after last posture gain |
| Posture break | 100 → staggered 1.2 s | Max → broken; P1 2.5 s; P2–P3 gauntlet-down with 2.5 s core exposure after the 0.50 s slam |
| Other stagger | — | 3 consecutive perfect parries → 1.5 s (90f) stagger (§6.2) |
| Forced break at HP 0 | Player dies at 0 HP | Posture set to phase max; no timeout |
| Timer clock | Scaled gameplay time | Scaled gameplay time; spectacle prompt uses unscaled real time |

**Clean perfect parries to break a fresh phase** (posture 0, no other damage, no armor, no regeneration):

| Phase | Sequence | Progression | Count |
|---|---|---|---|
| P1 (100) | Perfect parries on bolts | 27 → 54 → 81 → 100 on the fourth | **4** |
| P1 (100) | Perfect parries on lances | 37.5 → 75 → 100 on the third | **3** |
| P2 (140) | Spectacle parries on giant punches | 40 → 80 → 120 → 140 on the fourth | **4** |
| P3 (160) | Spectacle parries on giant punches | 40 → 80 → 120 → 160 | **4** |

<!-- posture-matrix:end -->

## 5. AI behavior (**proposed**)

### 5.1 Spacing

Distance is measured horizontally between the player and the boss root.

| Phase | Band | Distance | Behavior |
|---|---|---|---|
| P1 | Close | 0–5 m | Glide back; Pull wave if the player stays close |
| P1 | Preferred | 8–16 m | Hover-strafe, cast bolts and lance |
| P1 | Far | 16 m+ | Energy lance |
| P2 | Near | 0–10 m | Palm sweep, stomp, giant punch |
| P2 | Far | 10 m+ | Giant punch, stomp (step in), palm sweep after stepping |
| P3 | Near | 0–16 m | Palm sweep, stomp, finger flick, punches |
| P3 | Far | 16 m+ | Finger flick, double giant punch |

- Neutral interval before each attack: **P1 54f (0.90 s); P2 60f (1.00 s); P3 48f (0.80 s)**.
- First attack of each phase: P1 Energy bolt volley; P2 Giant palm sweep; P3 Finger flick shockwave. The first giant punch of P2 comes no earlier than the third attack, so the player sees the giant red attacks first.
- Astra summons no adds.

### 5.2 Selection weights and cooldowns

Weights are relative. Filter out moves that are on cooldown, out of range, or unavailable in the current phase, then roll among the rest. Cooldown starts when the move ends or is interrupted.

| Move | Selection range | P1 | P2 | P3 | Cooldown |
|---|---|---|---|---|---|
| Energy bolt volley | 5–24 m | 50 | 0 | 0 | 2.0 s |
| Energy lance | 8–40 m | 30 | 0 | 0 | 4.0 s |
| Pull wave | 0–6 m | 20 | 0 | 0 | 5.0 s |
| Giant palm sweep | 0–10 m (P2), 0–16 m (P3) | 0 | 35 | 25 | 4.0 s |
| Giant stomp | 0–14 m (P2), 0–20 m (P3) | 0 | 30 | 20 | 5.0 s |
| Giant punch | any | 0 | 35 | 20 | 8.0 s |
| Finger flick shockwave | any | 0 | 0 | 20 | 6.0 s |
| Double giant punch | any | 0 | 0 | 15 | 12.0 s |

- Do not use the same move more than twice in a row, unless it is the only valid move. Do not use two giant punches (single or double) back to back.
- Use a combat RNG separate from the lineup RNG.

### 5.3 Punish windows

| Opportunity | Safe punish time |
|---|---|
| Energy bolt volley ends | 48f / 0.80 s |
| Energy lance ends | 54f / 0.90 s |
| Pull wave ends | 48f / 0.80 s |
| Giant palm sweep ends | 60f / 1.00 s |
| Giant stomp ends | 66f / 1.10 s |
| Giant punch ends | 72f / 1.20 s, plus 1.0 s fist stagger on success |
| Double giant punch ends | 84f / 1.40 s |
| Finger flick shockwave ends | 54f / 0.90 s |
| 3-perfect stagger | 90f / 1.50 s |
| Posture break | 2.5 s exposure |
| Forced break | Until deathblow |

- Player attacks do not interrupt an active boss move or its recovery, except when they cause a posture break or HP 0.

### 5.4 Anti-turtle

- **Guarding at range in P1:** if the player holds guard for **2.0 s** beyond 6 m, fire Energy lance. Guarding bolts costs posture, so the lance mainly adds pressure at range.
- **Close guard in P1:** if the player holds guard within 6 m for 1.5 s, use Pull wave.
- **Passive distancing in P2–P3:** if the player stays beyond 20 m for 3.0 s, use Giant punch (P2) or Finger flick shockwave / Double giant punch (P3).
- Anti-turtle cooldown **6.0 s**. Always show the full telegraph.

## 6. Phases, growth and stagger

### 6.1 Phase triggers

- The fight starts in Phase 1 at human scale. **Each next phase starts only after a deathblow removes the current segment**, whether from a posture break or from HP 0. Reaching 0 HP alone does not change phase.
- **P1 → P2:** Growth burst. She absorbs the Titan Core and grows to ~8 m.
- **P2 → P3:** she rises from the gauntlet-down kneel and grows to ~15 m.
- Phase 3 ends only with a deathblow on segment 3.

### 6.2 Three perfect parries in a row

- **3 perfect parries in a row → stagger for 1.5 s (90f), free hits** (GDD §8.1; **proposed:** reuse for the Conductor).
- **Proposed counting rules:** as Boss #1. Count across moves; a normal parry, guard or received hit resets the count; dodges, jumps and misses leave it unchanged; reset on stagger, break, phase change and retry. Apply posture first; if that parry fills posture, enter Broken instead.
- **Giant scale (proposed):** a spectacle parry resolves as `Perfect`, so it counts. Three spectacle parries in a row therefore stagger her for 1.5 s, unless the third fills posture and breaks her. In P2–P3 the stagger is a stumble onto one knee with the right gauntlet resting on the floor; the player hits the gauntlet or legs. It is not a deathblow opening.
- During armor, perfect parries protect the player and give Focus but do not add to the count.

### 6.3 Growth transitions and music sync

**v0.5.9:** Music production is on hold while REX MODE and Elf decide who owns it, so tempos are timing targets, not final tracks. Sector 1 remains at 180 BPM.

**v0.5.8 (Audio):** Sector 3 boss music is confirmed at **150 BPM**; the Titan phases play in half time (75 BPM feel) on the same grid, so the bar values below stand. Earlier text: The pre-kickoff cue sheet uses 150 BPM for the soundtrack, and Boss #1 uses 180 BPM. **Proposed:** Sector 3 boss music (cue M09, giant-form) is **150 BPM, 4/4**, heavy downtuned metal with large drums. One beat = **2/5 s = 0.40 s (24f)**, and **one bar = 4 × 60 / 150 = 8/5 s = 1.60 s (96f)**. **3.20 s is two bars** (exactly 16/5 s) and **6.40 s is four bars** (exactly 32/5 s). Store the exact fractions. At 48 kHz, one bar is 76,800 sample frames.

| Sequence (**proposed**) | Bars | Duration | Timing |
|---|---|---|---|
| First intro | 4 | **6.40 s** (32/5 s, 384f) | Nameplate at **3.20 s**, downbeat of bar 3 |
| Retry intro | 2 | **3.20 s** (16/5 s, 192f) | Nameplate at start |
| Non-final deathblow + growth transition (P1→P2 and P2→P3) | 4 | **6.40 s** (32/5 s, 384f) | From the start of the non-final deathblow |
| Giant punch wind-up | 3 beats | **1.20 s** (6/5 s, 72f, GDD) | Not delayed to a beat; 1.2 s is exactly 3 beats at 150 BPM if it starts on one |

Growth transitions use **4 bars instead of Boss #1's 2**, because the deathblow (0.90 s), the gauntlet lift, the scale change and the camera blend need more time. GDD §8 allows checking the Titan growth before locking other bosses' Timelines.

| Item | P1 → P2 | P2 → P3 |
|---|---|---|
| Duration | 6.40 s from the start of the segment 1 deathblow | 6.40 s from the start of the segment 2 deathblow |
| Deathblow | Standard human-scale deathblow, 0–0.90 s | Gauntlet-core deathblow, 0–0.90 s; core flashes and holds |
| Growth | **Growth burst:** she kneels; Titan Core light erupts from CR8 and flows into her right gauntlet; CR8 dims; the gauntlet appears; she rises and grows to ~8 m. Scale interpolates over **2.40 s** (**proposed**), finishing before the end | She lifts the gauntlet, stands and grows from ~8 m to ~15 m over **2.40 s** (**proposed**) |
| Movement (**proposed**) | She moves to the growth marker (0, 0, 12) near CR8 during the first part of the transition. If the player is within 8 m of her, move the player outward without damage (World notes) | Stays in place |
| Invulnerability | Both fighters invulnerable for the whole 6.40 s; no boss hitboxes; no damage during transition (GDD) | Same |
| Camera | Blend over 0.8 s to P2 framing: 6 m back, target 5 m above her feet, aim 3 m | Blend over 0.8 s to P3 framing: 8 m back, target upper body 10 m above her feet, aim 4.5 m |
| Banter | `phaseChange`: **"I recalculate. You are harder to predict."** | `phaseChange` again (**proposed**) |
| Reset | Posture 0; next segment 320 HP; posture max becomes 140; perfect-parry counter 0; cooldowns cleared | Same, posture max becomes 160 |
| Music | At the **start** of the non-final deathblow, begin a 4-bar transition section; deathblow sting still at 0.40 s. Next phase music starts at 6.40 s | Same |
| End | At 6.40 s, fire `OnPhaseChanged`, start **1.0 s armor** | Same |

- **Absorb timing (v0.5.8):** P1→P2: growth starts at **0.90 s** (`OnTitanGrowthStarted`); the core leaves CR8 then and locks into the right gauntlet at **1.72 s**, firing `OnTitanCoreAbsorbed`; the 2.40 s growth ends at **3.30 s** (`OnTitanGrowthEnded`); Phase 2 starts at **6.40 s**. P2→P3: no second absorb; the core pulses in the gauntlet at 1.72 s and `OnTitanCoreAbsorbed` does not fire.
- **Clock:** as Boss #1, drive these sequences from the music clock, paused only by the pause menu. Absorb the 0.12 s deathblow hit-stop into the transition animation so the next phase starts on the scheduled downbeat.

### 6.4 Giant-scale rules (**proposed**)

| Item | P1 | P2 (~8 m) | P3 (~15 m) |
|---|---|---|---|
| Body collider | Human capsule | 4 m diameter capsule (World notes) | 8 m diameter capsule (World notes) |
| Reach | Projectiles up to 40 m | Palm sweep 10 m, stomp 4 m radius | Palm sweep 16 m, stomp 5 m radius |
| Telegraph readability | Overlay on focus, floor line for lance | Limb overlay plus floor decal for every red attack | Same; decals are the primary cue because limbs are often above the frame |
| Parry windows | Normal | Same in time | Same in time |
| Lock-on | 52 m release and reacquisition, measured horizontally to the boss root | 52 m | 52 m |
| Camera | Normal | 6 m | 8 m, upper body |

- Scale changes never change timings, damage, posture or windows.

### 6.5 Music during giant-punch slow-mo (**proposed**)

- The slow-mo prompt runs on unscaled real time, while gameplay runs at 0.20×. **Music keeps its normal tempo and pitch**; it is not slowed or pitch-shifted, so the bar grid stays intact.
- Muffle music through the Audio Mixer low-pass snapshot (GDD §8.3, §13) at the slow-mo start, and return to normal over the 0.15 s ramp.
- Spectacle and success/failure sounds play unmuffled.
- Pause pauses music, slow-mo countdown and cinematics together.

## 7. Intro, deathblow and defeat

### 7.1 Intro (**proposed** staging)

1. Player crosses the boss gate after the printer checkpoint. The gate closes and the encounter initializes. With the current GDD rule, the girl comes from the saved lineup; this doc presents Astra.
2. Place the player at the entrance marker **(0, 0, −18)** and Astra at the boss marker **(0, 0, 0)** (World notes). CR8 with the Titan Core stands behind the back rim at 0°.
3. On the first encounter, fade the Sector 3 ambience and start the Conductor intro music and intro Timeline together. **First-encounter Timeline: 6.40 s (32/5 s, 384f, 4 bars at 150 BPM).** Fire `OnBossIntroStarted`.
   - **0–3.20 s (bars 1–2):** Astra turns from the CR8 core, the astrolabe disc rises and spins, and she walks to the center.
   - **3.20 s (192f, downbeat of bar 3):** fire `OnBossNameplate`: **Astra — Sector 3**.
   - **3.20–6.40 s (bars 3–4):** she raises the disc and looks up at the core, which pulses once. The core is **not** absorbed in the intro; absorption happens in the P1→P2 Growth burst (GDD §8.3).
4. Play `bossIntro`: **"{chosen} was never going to leave this tower with you."** Then the sector context line: **"The Titan Core answers to whoever guards this spire."**
5. Blend to the lock-on camera over the last 0.4 s. At the end, enable combat and start Phase 1 music.
6. On **retry**, play **3.20 s (192f, 2 bars)** with the nameplate at the start, without repeating the lines, skippable after 0.5 s. The first intro is skippable only after the first viewing.
7. Both fighters take no damage during the intro.
8. **Audio follow-up:** a 150 BPM Sector 3 track, a 4-bar first-intro sting with the nameplate accent at 3.20 s, a 2-bar retry sting, and 4-bar growth-transition sections. If Audio picks another tempo, recalculate to whole bars.

### 7.2 Break and deathblow

**Phase 1 (human scale):** standard boss deathblow as Boss #1.
1. Posture break at 100 with HP > 0: Broken for 2.5 s. Forced break at HP 0: no timeout.
2. Prompt within 2.2 m; forced break within 6.0 m with the 0.12 s approach dash. Fresh press only.
3. Deathblow 0.90 s; `OnDeathblowImpact` at 0.40 s removes segment 1 once. Then the P1→P2 growth transition (§6.3).

**Phases 2–3 (Titan gauntlet-down deathblow, GDD §8.3):**
1. **0.00 s from break:** cancel her current attack and all hitboxes. Start `Titan_KneelGauntletDown`: she turns toward the player, collapses onto one knee and brings her right gauntlet down.
2. **0.50 s (frame 30):** the gauntlet slams into the floor; the core rests **1.5 m** above the floor. The core is exposed and the prompt appears at the core. No deathblow can start before this.
3. **Exposure:** 2.5 s from the slam on a normal break; indefinitely on a forced break. A normal break that becomes forced stays down.
4. **Placement:** landing point on the player's side; up to 10 m from her center in P3, up to 6 m in P2; about 1.5 m short of the player if within reach. Keep the gauntlet inside the arena and at least 2 m from the rim. The slam deals no damage; gently move the player out of the footprint first.
5. **Range:** horizontal distance from the player to the floor projection of the core's `deathblowAnchor`. Normal 2.2 m; forced 6.0 m with the 0.12 s approach dash ending 1.0 m from the core; beyond that, a marker points to the core.
6. **Deathblow:** the hero strikes only the gauntlet core with a diagonal cut; impact at 0.40 s, total 0.90 s. She holds the gauntlet down throughout.
7. **Normal break expires:** prompt hides; she lifts the gauntlet and stands over 0.60 s (`Titan_StandFromKneel`), within her 1.0 s armor.
8. **Camera:** on landing, blend in 0.3 s to a framing with the camera at 6 m and aim about 2 m. If the break expires, blend back in 0.4 s. During the deathblow, three-quarter side shot 4 m from the core and 1.8 m high. After a non-final deathblow, blend over 0.8 s to the next phase framing.
9. Segment 2 deathblow → P2→P3 growth transition. Segment 3 deathblow → defeat.

**Final kill.** Only a deathblow on segment 3 can lead to Shutdown. Direct damage, reflected projectiles, Focus moves and falls only reduce HP to 0 and force a break.

**Same-frame resolution (proposed):** as Boss #1.

### 7.3 Defeat and gear

1. Final deathblow: at **0.40 s** the core cracks with sparks and light. After the hero's animation ends at **0.90 s**, she **shrinks back to human scale over 1.2 s**, still kneeling. Fire `OnBossShutdown` at the start of the shrink (**proposed** point).
2. Keep the side shot through the shrink.
3. **v0.6.0:** at **2.10 s** from the final deathblow start, after the shrink ends at **0.90 + 1.2 s**, play the **2.5 s** gear-tear beat in GDD §2.2. The same applies to Vela. It replaces the previous defeat beat and returns to the gameplay camera during its final 0.5 s. She ends in her full-coverage plug suit with her signature gear removed (GDD §2.3). During it, play `defeat`: **"She told us exactly when you'd arrive..."** (at 1.80 s into the gear-tear beat).
4. **v0.6.0:** award the following rewards once through the GDD §2.2 gear-tear timeline (0.90 s tear, 1.30 s acquisition), without spawning a second collectable. The previous fallback spawn point was 1.5 m in front of her, clamped inside the arena:
   - **v0.6.1:** refit the defeated girl's gear onto the hero immediately → Astra **Pocket Astrolabe** or Vela **Field Prism**. No printing cost. Label: **"Salvaged from {girl}"**.
   - **120 XP/scrap**.
5. Auto-collect rewards when the defeat sequence ends (**proposed**, as Boss #1).
6. Open the exit arch and create the post-boss checkpoint. The exit leads across a short bridge to the post-boss printer, then the 8 m × 8 m drop shaft to the Bottom (GDD §6.2). Show the operator comm "That's the last sector. You'll find us at the bottom." and the chosen girl's foreshadowing message.

**v0.6.0 events:** all five exist in `CombatEvents` at `9490059` with the following signatures: `OnBossGearTearStarted(bossId, gearId)`, `OnBossGearTear(bossId, gearId)` at the tear frame, `OnBossStrippedState(bossId, stripped)`, `OnBossGearAcquired(bossId, gearId)` and `OnBossGearTearEnded(bossId, skipped)`. Timings, skipping and framing follow GDD §2.2. The gear-tear beat never runs after a non-final deathblow.

### 7.4 Player death and retry

- Respawn at the **boss gate checkpoint** in the vestibule. Keep scrap.
- Reset completely: all three segments 320 HP, posture 0, Phase 1 at human scale, core back in CR8, gauntlet removed, same girl, no rewards, assist miss count 0, time scale 1. Restore her normal fight outfit and signature gear.

## 8. Arena requirements

**v0.5.8:** arena centre in sector coordinates is **(23.81, −48, 77)**, offset beside the spire. Layout: `sector3-greybox-spec.md`. Energy rings are traversal hazards only.


| Item | Requirement |
|---|---|
| Layout | **48 m diameter** (radius 24 m) flat circular floor at the tip of the inverted Crown Spire, used for all three phases. 2 m module. No cover, pits or environmental hazards (GDD §8.3) |
| Hazards | **None in any phase**; in Phase 3 the giant herself is the hazard (GDD §8.6) |
| Axes | 0° = +Z, CR8 Titan Core housing behind the back rim (front face Z = 24, housing Z 24–28). 180° = −Z, entry |
| Entry | C23, 6 × 6 m at (0, 0, −24). **v0.5.8:** the separate 4 m F9 vestibule is dropped; the vestibule is the **last 4 m of the 10 m K2 corridor** (local Z 22–26), holding CP2 at local Z = 24, 2 m before the gate (`sector3-greybox-spec.md` §8) |
| Exit | CR10 exit arch, 6 × 6 m, or the entry reopened; opens after defeat to the bridge, post-boss printer and drop shaft |
| Markers | Player start (0, 0, −18); boss start (0, 0, 0); growth marker (0, 0, 12) (World notes, **proposed**) |
| Edges | CR7 perimeter, 4 m tall, invisible collision to 8 m |
| Headroom | Open above for at least 30 m |
| Lock-on | `lockOnReleaseDistance` = **52 m** in every phase; reacquisition 52 m |
| Floor look | Neutral floor `#3A3E47`; avoid concentric decorative rings that could look like hazards; no strong red decoration |
| Retry | Encounter controller resets gate, boss, core, pickups and camera on retry |

### 8.1 Sector 3 energy rings (traversal, before the arena) — cross-reference only

Reused exactly from GDD §8.6 (proposed there); this spec does not change them.

| Item | Value |
|---|---|
| Where | Sector 3 traversal only: one teaching ring on **tier 1** and one on **tier 3**, each on a 12 × 12 m deck |
| Area | Damage radius **4 m**, floor to 3 m high |
| Damage | **10 HP / 15 posture**, once per cycle |
| Telegraph | Unparryable red `#E0402F`: circular outline at 4 m radius, triangular marks, filling outward, plus a rising hum |
| Cycle | **4.0 s**: 1.2 s warning → 0.8 s active → **2.0 s idle**; starts idle |
| Safe | 2.0 s idle plus the 1.2 s warning; 2 m margin to each side midpoint; separate 4 m bypass lane beside both rings |
| Arena | Energy rings never appear in the Titan arena, in any phase |

## 9. Animation list (**proposed**)

| Shared Conductor group (P1, human scale) | Clips | Count |
|---|---|---|
| Locomotion | Combat idle/hover, glide forward, back, left, right, quick backstep | 6 |
| Intro | Turn from core, disc raise | 2 |
| Energy bolt volley | Charge, launch (reused per bolt), recover | 3 |
| Energy lance | Aim, fire + recover | 2 |
| Pull wave | Full move | 1 |
| Reactions | Hit flinch, projectile-reflect flinch, 3-perfect stagger | 3 |
| Breaks | Break enter, broken loop, recover | 3 |
| Deathblow | P1 deathblow victim (0.90 s) | 1 |
| **Shared Conductor total** | | **21** |

| Shared Titan module group (P2–P3, authored on the shared humanoid rig) | Clips | Count |
|---|---|---|
| Growth | Growth burst absorb (P1→P2), rise and grow (P2→P3) | 2 |
| Locomotion | Giant idle, giant walk, giant turn left/right | 4 |
| Giant palm sweep | Full move | 1 |
| Giant stomp | Full move | 1 |
| Giant punch | Wind-up, approach (slow-mo), knocked aside (success), impact (miss), recover | 5 |
| Double giant punch | Reuses giant punch clips; second wind-up link | 0 |
| Finger flick shockwave | Full move | 1 |
| Reactions | Giant hit flinch, giant 3-perfect stagger (stumble to one knee) | 2 |
| Gauntlet-down break | `Titan_KneelGauntletDown` (0.50 s), hold loop, `Titan_StandFromKneel` (0.60 s) | 3 |
| Deathblow victim | Non-final gauntlet-core hit, final core crack (both 0.90 s) | 2 |
| Defeat | Shrink over 1.2 s, kneel shutdown loop | 2 |
| **Titan module total** | | **23** |
| Hero paired clips | P1 deathblow (reuse Boss #1), Titan gauntlet-core deathblow, spectacle parry success, spectacle parry miss/knockback | 4 |

| Astra-specific | Clips / assets | Count |
|---|---|---|
| Intro override | Disc spin and look up at the core | 1 |
| Facial poses | Cool/composed, defeated | 2 |
| **Astra total** | | **3** |

- **Budget:** 21 + 23 + 4 + 3 = **51**. Vela reuses everything except their own optional intro override and facial poses.
- **MVP cut:** drop Astra's intro override; mirror giant turns.

## 10. Unity implementation notes

### 10.1 ScriptableObjects (**proposed** fields; asset types follow GDD §13)

| Asset | Fields |
|---|---|
| `CombatTuning` | Existing parry, posture, deathblow and spectacle values (`spectacle_slowmo_scale = 0.20`, `spectacle_prompt_window = 0.60`, `spectacle_assist_window = 0.90`, `spectacle_success_posture = 40`, `spectacle_fail_damage = 35`) |
| `SectorData` | `archetype = Conductor`, `arenaDiameter = 48`, `healthSegments = 3`, `hpPerSegment = 320`, `posturePerPhase = [100,140,160]`, `scrap = 120`, `slotReward = none`, signature from `GirlData.stolenAbility`, `lockOnReleaseDistance = 52`, `deathblowAnchor = TitanCoreAnchor` (P2–P3), `titanCameraDistance = [default, 6, 8]`, `titanCameraTargetHeight = [default, 5, 10]`, `titanCameraAimHeight = [default, 3, 4.5]`, `hazards = []` |
| `BossArchetypeData` | Conductor controller, moves, phases, spacing, `perfectParryStaggerCount = 3`, `perfectParryStaggerSeconds = 1.5`, `musicBpm = 150`, intro Timelines (first 32/5 s, retry 16/5 s) |
| `TitanModuleData` | `scaleP2`, `scaleP3`, `growthSeconds = 2.4`, `transitionBars = 4`, gauntlet prefab, spectacle Timelines, `titanGauntletDownTime = 0.50`, `titanCoreExposedHeight = 1.5`, `titanCoreExposedTime = 2.5`, `titanShrinkTime = 1.2` |
| `BossHitData` | As Boss #1, plus `isProjectile`, `projectileSpeed`, `reflectable`, `isSpectacle`, per-phase hitbox dimensions |
| `GirlData` | As Boss #1, plus `titanCoreTint`, `projectileTint` |

- Derive telegraph color from `parryable`; spectacle moves are parryable (white flash).
- Keep telegraph materials separate from girl tints and the core tint.
- **Validation (Editor):** every red startup ≥ 48f (0.80 s), ≥ 54f in P1 and ≥ 60f for giant red attacks; every phase has at least one white and one red attack (P2–P3 white = giant punch); only the segment 3 deathblow can shut down the boss; no hazards in the arena.

### 10.2 State machine

| State | Enter / exit |
|---|---|
| Dormant | Gate trigger → Intro |
| Intro | Timeline ends or skipped → Idle |
| Idle / Approach | → Telegraph |
| Telegraph | Startup → Attack; break → Broken / ForcedBroken |
| Attack | Active → next hit, Recovery, or Recoil |
| **SpectacleWindup (proposed)** | 1.2 s → SpectacleSlowMo; HP 0 → ForcedBroken |
| **SpectacleSlowMo (proposed)** | Press or timeout (unscaled) → SpectacleSuccess / SpectacleFail |
| **SpectacleSuccess / SpectacleFail (proposed)** | Outcome Timeline → Recovery (or second strike of double punch) |
| Staggered | 1.5 s → Idle |
| Broken | P1 standard; P2–P3 KneelGauntletDown (0.50 s) → core exposed |
| ForcedBroken | Only exit Deathblow or reset |
| Deathblow | `OnDeathblowImpact` at 0.40 s; unlock 0.90 s → PhaseTransition or Shrink |
| PhaseTransition | Growth; ends 6.40 s after non-final deathblow start → Idle with 1.0 s armor |
| **Shrink (proposed)** | 1.2 s → Shutdown |
| Shutdown | Terminal |

- Combat clock in fixed 60 Hz steps is the timing authority; Animation Events are cosmetic except the hero's `OnDeathblowImpact`.
- All time changes go through `TimeController`. Restore time scale 1 on death, reset and encounter end.

### 10.3 Events for audio, VFX, UI and camera

**Doc fix for `9490059`:** the Titan events below now use the payloads already implemented in `CombatEvents`, which `PrototypeAudio` already subscribes to.

| Event | Status | Payload | Hook up |
|---|---|---|---|
| `OnBossIntroStarted` | Existing | girl id, isRetry | Intro music, intro lines; retry nameplate at start |
| `OnBossNameplate` | Existing | girl id | First intro at 3.20 s, bar 3 |
| `OnBossCombatStarted` | Existing | phase | Lock-on, HUD |
| `OnEnemyAttackStarted` | Existing, v0.5.3 | `bossId`, `attackId`, `telegraphColor` | Startup frame 0: telegraph overlay, decal, chime/alarm, giant rumble |
| `OnEnemyAttackActive` | Existing, v0.5.3 | `bossId`, `attackId` | First active frame: launch, sweep, stomp, flick sounds |
| `OnTelegraphFlash` | Existing | hit index | White flash 12f before impact/arrival |
| `OnProjectileFired` / `OnProjectileEnded` | Existing (encounters spec) | projectile id, shooter id, result | Bolt/lance launch and trail; stop on end |
| `OnParryResolved` | Existing | result, attacker, defender, attackId | Sole source for contact audio/VFX, including reflections and spectacle results |
| `OnPlayerAttackResolved` | Existing, v0.5.3 | result, target, attackId | Player hits on Astra |
| `OnBossHealthChanged` | Existing | segment, HP | HUD |
| `OnBossPostureChanged` | Existing | posture, max | HUD; max 100 / 140 / 160 by phase |
| `OnPerfectParryCountChanged` | Existing | count | HUD pips |
| `OnBossStaggered` | Existing | duration | Stagger audio |
| `OnBossBroken` | Existing | normal or forced | Break; start kneel in P2–P3 |
| `OnBossRecovered` | Existing | armor duration | Stand from kneel |
| `OnDeathblowStarted` | Existing | segment, forced | Timeline; starts transition music for non-final deathblows |
| `OnDeathblowImpact` | Existing | segment, isFinal | 0.40 s; remove segment; core crack on final |
| `OnPhaseTransitionStarted` | Existing | upcoming phase | After deathblow lock; growth begins |
| `OnPhaseChanged` | Existing | new phase | 6.40 s after non-final deathblow start; armor; camera framing |
| `OnBossShutdown` | Existing | girl id | Shrink and shutdown audio |
| `OnBossRewardsGranted` | Existing | Titan Core fragment, scrap | Pickup VFX/UI |
| `OnEncounterReset` | Existing | reason | Stop audio/VFX, restore time |
| `OnTitanGrowthStarted` | Existing | GameObject boss, int fromPhase, int toPhase | Growth VFX, rumble, scale lerp start |
| `OnTitanCoreAbsorbed` | Existing | GameObject boss; read the girl from its ConductorBossController | Core leaves CR8, CR8 dims, gauntlet appears |
| `OnTitanGrowthEnded` | Existing | GameObject boss, int phase | Growth settle; camera blend done |
| `OnGiantPunchWindupStarted` | Existing | GameObject boss, int attackId | Rumble, fist glow in Astra's gold |
| `OnGiantPunchSlowMoStarted` | Existing | GameObject boss, int attackId | Slow-mo, music muffle, spectacle camera |
| `OnGiantPunchPromptShown` | **New (proposed)** | window seconds, assist | Unscaled UI prompt |
| `OnGiantPunchEnded` | **New (proposed)** | strike index, success | Outcome shot, ramp back, unmuffle |
| `OnTitanGauntletLanded` | Existing | GameObject boss, bool forced | 0.50 s slam; show core prompt; deathblow camera |
| `OnTitanShrinkStarted` | **New (proposed)** | girl id | Shrink VFX over 1.2 s |

- Single contact authority: `ParryResolver` and `OnParryResolved`, as Boss #1. Spectacle success fires `Perfect`; a miss fires `Hit`.
- Player low-HP heartbeat at ≤ 30% HP.

## 11. Tuning and playtest checklist

- [ ] Greybox with Astra; swap in Vela if Astra is picked: same timings, hitboxes and damage.
- [ ] Verify every hit at 60 FPS against the table.
- [ ] Verify bolt and lance parries: perfect reflects at 18 m/s for 2× HP; normal and guard destroy.
- [ ] Verify reflected damage can force a break but never kills.
- [ ] Check Pull wave pull and 6 m radius; dodge out works.
- [ ] Check giant red attacks show floor decals from frame 0 with at least 1.0 s startup, including when the limb is off-screen.
- [ ] Jump clears palm sweep and finger flick; jump does not clear stomp.
- [ ] Giant punch: 0.20× slow-mo, 0.60 s real-time prompt, 0.90 s after two misses; success gives 40 posture; miss gives 35 HP / 50 posture and knockback.
- [ ] Double giant punch runs two prompts; a break after the first cancels the second.
- [ ] HP 0 during wind-up cancels the punch and forces a break.
- [ ] Music keeps tempo and pitch during slow-mo and is muffled, then restored over 0.15 s.
- [ ] Growth: P1→P2 absorbs the core into the right gauntlet, CR8 dims, scale ~8 m; P2→P3 ~15 m; both invulnerable; transitions end 6.40 s after the non-final deathblow start.
- [ ] 3 spectacle parries in a row stagger her 1.5 s at giant scale unless posture breaks.
- [ ] Gauntlet-down: slam at 0.50 s, core at 1.5 m, exposed 2.5 s or indefinitely; ranges measured to the core; deathblow hits only the core.
- [ ] Final deathblow cracks the core at 0.40 s; shrink over 1.2 s after 0.90 s; rewards once.
- [ ] Lock-on holds anywhere in the 48 m arena (52 m release).
- [ ] Camera framings P2 6 m and P3 8 m keep hero and floor decals visible.
- [ ] Music sync at proposed 150 BPM: first intro 6.40 s, nameplate 3.20 s; retry 3.20 s; transitions 6.40 s.
- [ ] Retry at boss gate restores Phase 1, core in CR8, same girl.
- [ ] Energy rings on tiers 1 and 3 match §8.6 and never appear in the arena.
- [ ] Target (**proposed**): active fight about 3–5 min for a first-time player.

## 12. Fixed boss assignment (decided, GDD v0.6.1)

REX MODE decided on fixed boss slots with replacement. The default run is **Lian → Iris → Astra → Heptarch Engine**.

- **Astra** is the default Sector 3 boss and keeps the Titan phase. If the player picks Astra, **Vela** replaces her and receives the same Titan module.
- **Titan Core tint:** Astra uses gold; Vela uses indigo (§1.2). Iris no longer needs a Titan tint or giant animations.
- **Rewards:** Astra grants **Pocket Astrolabe**; Vela grants **Field Prism**. The hero immediately refits the stolen gear (GDD §10.2).
- **QA:** test the 8 fixed lineups, one per pick, using `BossSlotResolver`.
- **Cost:** removing one Titan presentation reduces some checks; stolen abilities and acrobatics add work elsewhere. Re-estimate after the playtest build.

*Written with Grok Bot, Jan 1, 2027.*
