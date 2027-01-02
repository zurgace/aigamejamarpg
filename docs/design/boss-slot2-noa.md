# Boss #2 — Sector 2 Foundry: Noa, Second Slot 2 Substitute — Build Spec

> **Engine:** Unity URP. **Source:** local GDD v0.6.5 draft, especially §2.2, §4, §6.1, §6.3, §6.4, §6.6, §7.2, §8, §8.2, §8.6, §9.1, §10.1, §10.2 and §10.5; `boss-sector2-iris.md`; `sector2-greybox-spec.md`; `player-controller-tuning.md`. Build checked read-only against `claude-mode` at `132d539`. If this spec and the GDD disagree, the GDD wins.
> **Values:** new timings, damage values, staging, events and other implementation details are **PROPOSED**. Slot HP is **decided by REX MODE, Jan 1**.
> **Scope:** complete fight for the interim fallback and for **Target**, with a reduced core kit for early MVP/debug builds. This document supersedes Noa's cosmetic override and short gun-kata subsection in `boss-sector2-rhea.md` §1.3 and §12.2. **Noa has no super armor and no Titan phase.** Boss budget: **5.5 min Target / 4.0 min MVP (PROPOSED)**, including learning and retries.
> **XP/scrap:** 1 scrap = 1 XP, decided by REX MODE. Her defeat grants **100 XP/scrap**. Printer refinements are free.

## Build readiness

**BUILD-DONE** means the gameplay exists in code at `9490059`; final art may still be pending. **BUILD-READY** means the rules are settled enough to code and test now; it does not mean the code already exists. **NEEDS ART** means the logic can be built, but its finished look needs new or adapted art or animation; use the listed fallback meanwhile. **OPEN** means a decision or unresolved question remains. Fairness floor for every attack: white warnings at least **0.33 s (20f)**, red warnings at least **0.80 s (48f)**.

Slot 2 is **Iris → Rhea → Noa** (GDD §7.2). At `9490059`, `Sector2FoundryBootstrap.ResolveGirl()` reads the saved lineup, and otherwise calls `BossSlotResolver.Resolve()`, whose slot 2 chain is `{ "G6", "G2", "G4" }`. Picking Rhea now gives **Iris**; the old spawn bug is fixed in code. `SpawnBoss()` still adds `IrisBossController` to every Sector 2 boss, so Noa fights with Iris's moves.

| Part | Status | Current build at `9490059` and what to do |
|---|---|---|
| Stats | **BUILD-DONE** | `Resources/Boss/Sector2.asset`: 2 × 280 HP, posture 120, Phase 2 ×1.2 posture damage, 100 XP/scrap. **Still needed:** Target 2 × 360 HP and posture regeneration, which the stub does not have |
| N1 Quick-draw shot | **BUILD-READY** | Not implemented; the stub throws Iris's boomerang. White, 0.70 s. Adapt `ConductorProjectile` into a straight, non-homing green round |
| N2 Gun-kata | **BUILD-READY** | Pistol-whip and kick reuse Lian's and Iris's clips; the point-blank shot needs a new clip. White, 0.60 / 0.50 / 0.50 s, each hit separately telegraphed |
| N3 Fan-the-hammer spray | **NEEDS ART** | New red 1.00 s spray, then reload. Temporary: hold an idle firing pose and show the red floor cone |
| N4 Lasso yank and follow-up shot | **NEEDS ART** | Red, 1.10 s, then white 0.70 s follow-up. Logic is ready; use a LineRenderer and temporary poses until the lasso clips exist |
| N5 Twin quick-draw | **BUILD-READY** | Phase 2. White, 0.60 s and 0.50 s. Reuse N1, mirrored |
| N6 Wall-off boot kick | **BUILD-READY** | Target tier. White, 1.00 s. Reuse Iris's wall-kick clips |
| N7 Close-quarters string | **BUILD-READY** | Target tier, Phase 2. White, shortest hit 0.40 s. Reuses N2 and Iris's kick clips; only the front kick is new |
| N8 Sliding heel kick | **NEEDS ART** | Target tier. White, 0.70 s. Temporary: use Lian's low sweep pose, keeping the white telegraph |
| Returned shots | **BUILD-READY** | The stub returns rings after any parry and applies extra damage immediately. Implement Noa's own rule: only a perfect parry returns a shot, dealing 5 HP + 6 posture on arrival |
| Ammo and reload | **BUILD-READY** | Six white shots; 1.50 s reload after a spray or six shots. Does not exist in the stub |
| Armor, heavy interrupt and three-perfect stagger | **BUILD-READY** | The stub has only the shared 1.0 s post-break armor. Add heavy interrupts and the 1.5 s three-perfect stagger. Noa has **no super armor** |
| Phase transition | **NEEDS ART** | Two phases, no Titan growth. The stub waits 1.2 s after the deathblow; Noa's transition is 3.00 s total from the start of the deathblow. Temporary: Lian's backstep |
| Break, deathblow and retry | **BUILD-READY** | The stub enters Broken and ForcedBroken, but `KatanaCombatController.UpdateDeathblowPrompt()` does not scan `IrisBossController`. Fix this first; the Sector 2 fight cannot be finished through the normal deathblow until then |
| Arena use | **BUILD-READY** | Shared 28 m Foundry arena from `Sector2FoundryBootstrap.BuildArena()`, with walls, platforms and vent sockets. The stub does not move toward the player. Add approach movement, platform routing and active Phase 2 steam vents |
| Gear-tear | **NEEDS ART** | `GearTearSequence` already grants acrobatics, `CatchlineDraw`, `gun_rig` and 100 XP/scrap for `G4`. Needs the detachable gun rig, twin revolvers, lasso spool and full-coverage stripped state. The usable Catchline Draw attack is not coded |
| Character model | **OPEN** | The stub is a tinted capsule. Elf still needs to choose between tied-back hair and the current short bob and cowboy hat, and to change or mute the red bandana so it does not read as a red telegraph (§14) |
| Banter | **BUILD-READY** | Main lines and gear-tear reaction match `Resources/Girls/Noa.asset`. The gear-tear lines display; intro and phase-change lines need subtitles in `CombatHud` |
| Audio events | **BUILD-READY** | `PrototypeAudio` plays generic white and red warnings for the stub. Add Noa's events in §13.2; use existing gunner shots until revolver sounds exist |
| Music | **OPEN** | REX MODE and Elf still need to decide who owns music production. Noa's timings are fixed and independent of music |

### Stub-replacement order for Unity

After every step, use a debug override to spawn Noa and run a fight from start through both deathblows, the gear-tear and the exit, and test one retry. Only `G4` changes controller; leave Iris and Rhea as they are.

1. **Make the existing Sector 2 fight finishable and readable.** Add `IrisBossController` to the deathblow scan in `KatanaCombatController`, with 2.2 m normal and 6.0 m forced ranges, and include it in the deathblow feedback. Route parries through `ParryResolver.OnParryResolved`. Show the Sector 2 boss's HP, posture and white or red telegraphs in `CombatHud`. Use the same **`ISector2Boss` (PROPOSED)** interface as Rhea for `Sector2Flow`, `ThirdPersonPlayerController`, `ThirdPersonCameraRig`, `CombatHud` and `DeathScreen`; build it once for all Sector 2 bosses.
2. **Add a debug-only way to reach Noa.** Keep `ResolveGirl()` as it is for normal runs. Add a debug override, allowed only when Noa was not picked, and save the overridden lineup so retry keeps it. Later, add Rhea's availability to the resolver when a new run is created, recalculate operators and save the result.
3. **Create Noa's data and controller, unspawned.** Add `Resources/Boss/NoaArchetype.asset` and `NoaBossController`, implementing `ISector2Boss` and `IDeathblowTarget`, and add that controller to the deathblow scan. Copy the stub's intro, break, deathblow, transition, shutdown and retry behavior. Confirm MVP and Target HP.
4. **Switch `G4` to a minimal Noa kit.** In `Sector2FoundryBootstrap.SpawnBoss()`, spawn `NoaBossController` only when `ResolveGirl(run).id == "G4"`. Start with **N1 Quick-draw shot** and **N3 Fan-the-hammer spray** in **both phases**, and reload after every spray. Keep the existing gear-tear rewards. Put the switch behind a debug flag and spawn the old stub if the new asset is missing. Never attach both controllers to one object.
5. **Verify and finish the rewards.** Confirm acrobatics, 100 XP/scrap and `CatchlineDraw`, including skip and reload. Implement the usable **Catchline Draw**. Until then, the acrobatics pack still lets the player continue.
6. **Add the remaining core attacks.** Add **N2 Gun-kata**, **N4 Lasso yank** and Phase 2 **N5 Twin quick-draw**. Give every hit and every projectile its own contact.
7. **Add ammo, interrupts and stagger.** Enable the six-shot counter and reload rules, Noa's returned-shot rules, heavy interrupts and three-perfect stagger. Then enable §9 weights and anti-turtle.
8. **Add arena behavior.** Add platform routing and Phase 2 steam vents. The fight remains playable on the main floor before this step.
9. **Set Noa's intro and transition timing.** Change the stub's timings to 6.00 s / 3.00 s / 3.00 s and add her intro and phase subtitles.
10. **Add Target attacks.** Add **N6**, **N7** and **N8**.
11. **Swap in final presentation.** After Elf settles her look, attach Noa's model, gun rig, final animations, stripped state, VFX and audio. Remove the controller fallback only after the full run passes.

### Animation clip list — details in §12.1

Reuse the shared adult humanoid rig through an Animator Override Controller. At `9490059` no standalone boss `.anim` files were found, and the Sector 2 stub is a capsule. Until a source clip exists, use the capsule and floor telegraphs.

| Noa clip | Source | New clips |
|---|---|---:|
| Combat idle, run, strafe, backstep | Lian's shared locomotion, also used by Iris. Clip ids: `girl_shared_idle_combat`, `girl_shared_run`, `girl_shared_strafe_l`, `girl_shared_strafe_r`, `girl_shared_backstep` | 0 |
| Intro: hat tip and draw revolvers | New; temporary: Lian's walk-in and idle. Clip ids: `noa_intro` | 1 |
| N1 Quick-draw shot | New single-handed draw and fire; temporary: Astra's energy lance aim and fire. Clip ids: `noa_quickdraw_shot` | 1 |
| N2a Right pistol-whip | Lian's blade combo 1, retimed as a one-handed swing. Clip ids: `lian_glaive_combo_1` | 0 |
| N2b Roundhouse kick | Iris's Cobalt Cartwheel rising heel, retimed as a grounded kick. Clip ids: `iris_cartwheel_rising_heel` | 0 |
| N2c, N4b and N7 point-blank shots | New short thrust and fire; mirror for the other hand. Clip ids: `noa_pointblank_shot`, mirrored in Unity for the other revolver | 1 |
| N3 Fan-the-hammer spray | New. Clip ids: `noa_spray` | 1 |
| N4 Lasso: spin and throw; pull and release | New. Clip ids: `noa_lasso`, `noa_lasso_pull` | 2 |
| N5 Twin quick-draw | N1, then N1 mirrored. Clip ids: `noa_quickdraw_shot`, `noa_twin_shot_left` (`noa_twin_shot_left` is adapted and can be a Unity mirror state) | 1 |
| N0 Reload | New 1.50 s cylinder reload. Clip ids: `noa_reload` | 1 |
| N6 Wall-off boot kick (Target) | Iris's wall-kick rebound. Clip ids: `iris_wall_plant`, `iris_cartwheel_palm_spin`; additional P4 clip outside this total: `noa_wall_kick` | 0 |
| N7 Close-quarters string (Target) | N2a mirrored, N2c mirrored and unmirrored; new front kick. Clip ids: `noa_pistol_whip_left`, `noa_front_kick`; adapted `noa_pistol_whip_left` can be a Unity mirror state; shots reuse `noa_pointblank_shot` | 2 |
| N8 Sliding heel kick (Target) | New; temporary: Lian's low spinning sweep. Clip ids: `noa_slide_heel` | 1 |
| Platform hop | Shared girl jump and landing. Clip ids: `lian_leap_rise`, `lian_leap_air`, `lian_leap_land` | 0 |
| Hit flinch, heavy interrupt, 3-perfect stagger | Lian's flinch, perfect-parry recoil and 3-perfect stagger. Clip ids: `girl_shared_parry_recoil`, `girl_shared_hitreact_light`, `girl_shared_stagger` | 0 |
| Knockdown, down loop, get up, deathblow victim | Lian's breaks and deathblow victim clips, also used by Iris. Clip ids: `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover`, `girl_shared_deathblow_victim`, `girl_shared_deathblow_victim_final` | 0 |
| Phase transition: spring back and spin revolvers | New; temporary: Lian's backstep. Clip ids: `noa_phase_transition` | 1 |
| Defeat and gear-tear reaction | Lian's kneel and shutdown loop. Clip ids: `girl_shared_gear_tear_victim`, `girl_shared_defeat_kneel`, `girl_shared_defeat_loop` | 0 |
| Hero deathblow | Shared hero deathblow from Lian. Clip ids: `hero_deathblow` | 0 |
| Hero pulled by lasso | New for Target; temporary: hero hit reaction. Clip ids: `hero_lasso_pulled`; temporary: `hero_hit_light` | 1 |
| Facial poses: grin, defeated expression | Shared facial blend shapes, as for Iris | 0 |
| **Total** | | **13** |

The combined list also has two P4 Target taunts from §12.1, `noa_taunt_revolver` and `noa_taunt_hat`, outside this total.

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

### Mismatches between code and this doc at `9490059`

| Type | Mismatch |
|---|---|
| **Unity fix** | `KatanaCombatController.UpdateDeathblowPrompt()` does not include `IrisBossController`, and its deathblow feedback only recognizes Lian, the Conductor and the Heptarch. Include every Sector 2 controller |
| **Unity fix** | The stub's `NotifyParried()` is never called: `PlayerVitals.ReceiveAttack()` only emits through `ParryResolver`, and `IrisBossController` does not subscribe to it. Parrying the stub therefore gives it no boss posture |
| **Unity fix** | Noa still uses Iris's boomerang, cartwheel, dive, wall kick and ring trap. She has none of N1–N8, no ammo, no reload, no interrupts and no three-perfect stagger |
| **Unity fix** | `BossSlotResolver.Resolve()` always returns Rhea when Iris is picked. There is no availability check and no debug override, so Noa is not reachable in a normal run at this commit |
| **Unity fix** | `CombatHud` does not display `IrisBossController`, and that controller does not tint the boss during attacks. See Fairness below |
| **Unity fix** | The stub has 2.67 s intro, 1.2 s transition after the deathblow, no posture regeneration and no movement toward the player. `Sector2.asset` has only 280 HP; add the Target value of 360 HP |
| **Unity fix** | Vent sockets exist, but no Sector 2 code found fires steam vents. Noa-specific events in §13.2 do not exist. `GearTearSequence` records `CatchlineDraw`, but the hero cannot use it yet |
| **Doc fix (applied)** | §1.1 and §12 still told Unity to fix the old resolver. Both now record that `ResolveGirl()` reads the saved lineup. The current code is better because it keeps saved retries and reloads on the same girl and rejects a saved boss who is the picked girl |

**Fairness:** every Noa attack in this doc meets the floor. Shortest white: 0.40 s (N7b and N7c). Shortest red: 1.00 s (spray). The current stub's attack timers also meet it: shortest white 0.60 s, shortest red 1.00 s. **Code violation:** `IrisBossController` shows no visual white or red telegraph, because neither the controller nor `CombatHud` displays one, so the visible warning is **0 s**. Its cartwheel also raises only one warning event, at 0 s, for hits at 0.60, 1.10 and 1.60 s. Add visible telegraphs and a fresh warning for each combo hit in step 1.

## 1. Role and assignment

Noa closes distance and fights at arm's length with twin-revolver gun-kata: pistol-whips, kicks and point-blank shots. Her longer shots are visible projectiles the player can send back. The player learns to parry white hits, dodge the red spray and lasso, and punish her 1.5 s reload. She is faster and more direct than Rhea and stays mostly on the ground, unlike Iris.

| Layer | Data | What it holds for Noa |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 2 | HP, segments, posture, XP/scrap, lock-on, slot acrobatics reward |
| Fighting style | `BossArchetypeData` → `BossMoveData[]` | Noa gun-kata attacks, ammo and reload rules, hitboxes, AI |
| Girl presentation | `GirlData` → Noa (**G4**) | Model, twin revolvers, gun rig, lasso, palette, cosmetic VFX/audio, portraits and banter |

### 1.1 Fixed boss assignment

Slot 2 chain: **Iris (G6) → Rhea (G2) → Noa (G4)**. Read the saved `RunLineup`; never roll a new girl at the arena.

| Situation | Slot 2 boss |
|---|---|
| Any picked girl other than Iris | **Iris**, including when the player picks **Rhea** or Noa |
| Iris picked; Rhea available | **Rhea** |
| Iris picked; Rhea unavailable | **Noa** |
| Option A, fight all remaining girls | Unpicked slot 2 girls in chain order; Noa follows Rhea |
| Debug override to Noa | Allowed only if Noa was not picked |

- **Resolver fixed in code:** at `9490059`, `Sector2FoundryBootstrap.ResolveGirl()` reads the saved lineup, and `SpawnBoss` and `Slot2Id` both use it. Picking Rhea gives **Iris**. This still needs a playtest.
- Decide availability once, when a new run resolves its lineup (§12). If Noa replaces Rhea, recalculate operators: all girls except the picked girl and the actual bosses. Save the result; retries and reloads keep the same girl.
- The picked girl never appears as a boss. No Titan growth, turrets or adds.

### 1.2 Noa presentation

| Field | Noa (G4) |
|---|---|
| Character | Clearly adult original woman, **29 years old (PROPOSED)**. American cowboy tomboy; blunt, athletic, friendly trash talk. She treats the fight as a fair contest she is annoyed not to have been invited to |
| Weapon | **Twin original revolvers**, forest green with ivory grips. Fires visible green energy rounds; stylized, no gore |
| Mechanical gear | **Gun rig**: a mechanical hip frame joining two hip holsters, with a tan lasso on a mechanical spool at the back. Both revolvers dock into it. Existing socket `SignatureGear` |
| Look | Forest green `#2E6B4E` and matte ivory `#E8DFC8`. Use the current art in `concept-art/placeholders/2027-01-01/turnarounds/noa/noa_outfit_v1.png`: cowboy hat, short dark bob and forest-green western outfit. GDD §6.1 still says "tied-back hair, armored athletic gear"; ask Elf which look is final (§14) |
| VFX | Green `#55C98A` shots and casings, tan rope, boot dust. Only telegraphs use **white `#FFFFFF`** and **red `#E0402F`** |
| Audio | Revolver cock and hammer click, sharp gunshot, bullet deflect ping, lasso rope whip, cylinder reload spin (GDD §6.6). Use boot kicks and metal-grip swings for melee |
| Label | **Noa — Sector 2**; gear label **"Salvaged from Noa"** |

Original design on the shared adult humanoid rig. No franchise names, logos or copied characters. Livestream-safe throughout; defeat shows sparks, broken mechanical parts and dimming lights. Presentation data cannot change timings, hitboxes, damage or telegraph colours.

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **2** |
| HP per segment | **MVP 280** (560 total) / **Target 360** (720 total), **decided by REX MODE, Jan 1**. A deathblow removes whatever remains in the current segment |
| Posture max | **120** in both phases; fills toward a break |
| Posture regen | **6/s**, after **3.0 s** without gaining posture |
| Low-HP regen | **3/s** while current segment HP is **below 30%**: below **84 HP** in MVP or **108 HP** in Target |
| Regen paused | For 3.0 s after any posture gain; never during break, stagger, transition, deathblow, player death or after a final deathblow |
| Phase 2 | **+20% posture damage taken**, applied once to every posture source. Attack damage stays the same |
| Posture break | **2.5 s**; knockdown |
| Forced break | At 0 HP: clamp HP at 0, knock her down and wait for a deathblow. The prompt never expires |
| Movement speed | Ground run **6.0 m/s**, strafe **3.5 m/s**, backstep **4.0 m/s**, turn rate **540°/s** |
| Super armor | **None.** No move uses Rhea's super armor, halved posture or `Armored` result |
| Shared post-break armor | **1.0 s** after a phase transition or normal-break timeout only. No posture gain during it; HP damage still applies. This is the shared slot rule, not a Noa move |

Noa cannot be killed by HP damage, deflected shots or falls. **Only a deathblow on segment 2 ends the fight.**

**Hit reactions (PROPOSED):** every player hit deals full HP and posture damage and plays a visible flinch.
- A **Heavy**, charged heavy or **Reversed Tide** that lands during the **startup** of a white attack interrupts Noa. Cancel the rest of that string; she reels for **0.60 s (36f)**. This interrupt has a **3.0 s** cooldown, starting when it triggers.
- Light hits and hits during active frames cause only an upper-body flinch and do not cancel the attack.
- Hits do not interrupt a red attack, the lasso pull, a reload, recovery, stagger or break, unless they cause a posture or forced break. During a reload the player gets free damage without cancelling the reload.
- Noa does not block or parry the hero.

### Player posture by defense result

| Defense | Player HP | Player posture | Boss posture |
|---|---|---|---|
| Perfect parry | 0; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 |
| Red attack, any parry or guard | Full damage if connected | 100% of attack posture | 0 |
| Successful dodge or jump | 0 | 0 | 0 |

Boss posture above is before the Phase 2 multiplier. Player base stats remain 100 HP and 100 posture, plus level gains. A player posture break staggers for 1.2 s; the existing +25% vulnerability applies. MVP does not require Focus. Player reference damage: Light 1 / 2 / 3 **10 / 10 / 14 HP**, **8 / 8 / 12 posture**; Heavy **25 / 30**; Reversed Tide **20 / 22**. All of these are effective against grounded Noa.

**Reach:** the hero enters Sector 2 with double jump from slot 1 and normally reaches level 5 before this fight. The whole fight must still be beatable with grounded starter attacks, parries, dodges and movement. Noa's AI never checks the player's level. Wall run, wall jump and cliff-dive self-catch remain locked until she is defeated.

## 3. Timing and telegraph rules

- **60 gameplay frames = 1 s.** All timings are **fixed seconds**, independent of music. Sector 2 ambience may be a 160 BPM swing groove, but attacks are not beat-locked. Do not use Rhea's swung timing, random offsets or stop-time holds.
- Use scaled gameplay time for attacks. Hit-stop is shared: light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s.
- Each hit runs **Startup → Active → Recovery**. The next melee or shooting hit starts immediately after the previous hit's active frames, except where §4 specifies another rule.
- **Telegraphs (GDD §8 and §9.1):** white **`#FFFFFF`** = parryable; red **`#E0402F`** = unparryable. White uses a diamond icon and `telegraph_white`; red uses a triangle and `telegraph_red`. Purple `#8E5BD8` remains interaction only.
- On startup frame 0 of **every** hit, including combo follow-ups, fire `OnEnemyAttackStarted`, override the acting revolver, boot or rope to the telegraph colour without blending, show the floor marker and play the warning sound. Keep warning audio un-ducked. Show an off-screen indicator if Noa is off screen.
- **Fairness floor:** every white hit has at least **20f (0.333 s, written 0.33 s)** of visible and audible warning; every red hit has at least **48f (0.80 s)**. This includes combo follow-ups, anti-turtle moves, platform and wall variants, and both phases in both builds. Noa's own shortest startups are **24f (0.40 s) white** and **60f (1.00 s) red**.
- For projectiles, measure the warning from the telegraph's first frame **to the moment the shot fires**. Even a point-blank shot therefore gives the full warning before contact. Flight time is additional.
- **`OnTelegraphFlash`:** fire **12f (0.20 s)** before expected contact. For a projectile, expected contact = firing time + distance to the locked player position ÷ 15 m/s. If the projectile's flight to the player is shorter than 0.20 s, the flash occurs before firing, still after the initial warning. Fire only one flash per shot.
- **Perfect parry:** 0–0.10 s. **Normal parry:** >0.10–0.20 s. **Guard:** holding beyond 0.20 s. Parry covers a **140° frontal arc**. Use the shared spam penalty in GDD §4.2. Successive hits in a string are at least **0.40 s** apart.
- **Aerial parry is disabled in MVP.** Airborne players evade with double jump or air dash.
- Never change an attack's colour. Noa never fires without a telegraph, and no taunt resembles one. Clear telegraphs and hostile effects on break, stagger, player death or reset.

## 4. Attack table

Both phases use the same damage. Boss posture includes the Phase 2 ×1.2 multiplier; keep fractional values. Returned-shot bonuses are separate (§5). Height ranges are relative to Noa's feet unless stated otherwise.

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | Correct response | HP damage | Posture damage | Range | Combo follow-up |
|---|---|---|---|---|---|---|---|---|
| **N1 Quick-draw shot** (Both) | 1, 2 | **White**. Right hand snaps to its holster; white line from muzzle. | S: 42f (0.70 s)<br>A: flight<br>R: 60f (1.00 s) | Parry or sidestep | 12 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | 2.5–10 m; flight up to 12 m | End |
| **N2a Gun-kata 1 — right pistol-whip** (Both) | 1, 2 | **White**. Right revolver raised beside her shoulder. | S: 36f (0.60 s)<br>A: 6f (0.10 s)<br>R: — | Parry or dodge | 10 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | 110°, 2.4 m, 0.6–2.2 m | N2b |
| **N2b Gun-kata 2 — roundhouse kick** (Both) | 1, 2 | **White**. Pivots on left boot; right knee lifts. | S: 30f (0.50 s)<br>A: 6f (0.10 s)<br>R: — | Parry or dodge | 12 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | 150°, 2.7 m, 0–1.8 m | N2c |
| **N2c Gun-kata 3 — point-blank shot** (Both) | 1, 2 | **White**. Thrusts left revolver forward. | S: 30f (0.50 s)<br>A: flight<br>R: 60f (1.00 s) | Parry or sidestep | 14 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** P1 perfect 30, normal 20; P2 perfect 36, normal 24 | Straight; flight up to 4.5 m | End |
| **N3 Fan-the-hammer spray** (Both) | 1, 2 | **Red**. Holds right revolver sideways; left hand poised over hammer; red cone. | S: 60f (1.00 s)<br>A: 18f (0.30 s)<br>R: Reload, 90f (1.50 s) | Dodge sideways out of the cone | 22 | **Player:** hit 30<br>**Boss:** 0 | Cone 6 m, 60°, 0–2.6 m | End, then reload |
| **N4a Lasso yank** (Both) | 1, 2 | **Red**. Spins tan lasso overhead with left hand; red lane. | S: 66f (1.10 s)<br>A: 12f (0.20 s)<br>R: Miss: 72f (1.20 s); caught: pull | Dodge sideways or use dash i-frames | 8 | **Player:** hit 15<br>**Boss:** 0 | Lane 7 m × 1.2 m, 0–2.8 m | Caught: N4b |
| **N4b Caught-lasso point-blank shot** (Both) | 1, 2 | **White**. Retracts rope, then thrusts right revolver forward with a fresh white flash. | S: 42f (0.70 s)<br>A: flight<br>R: 66f (1.10 s) | Parry or dodge | 14 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** P1 perfect 30, normal 20; P2 perfect 36, normal 24 | Straight; flight up to 5 m | End |
| **N5a Twin quick-draw 1** (Both) | 2 | **White**. Both hands hover at holsters; right revolver draws first. | S: 36f (0.60 s)<br>A: flight<br>R: — | Parry or sidestep | 10 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Boss:** P1 perfect 18, normal 12; P2 perfect 21.6, normal 14.4 | 2.5–10 m; flight up to 12 m | N5b |
| **N5b Twin quick-draw 2** (Both) | 2 | **White**. Left revolver comes up with a new white flash. | S: 30f (0.50 s)<br>A: flight<br>R: 66f (1.10 s) | Parry with a fresh press or sidestep | 12 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | Straight; flight up to 12 m | End |
| **N6 Wall-off boot kick** (Target) | 1, 2 | **White**. Leaps to a perimeter wall, plants a boot and kicks off. | S: 60f (1.00 s)<br>A: 15f (0.25 s)<br>R: 72f (1.20 s) | Parry or dodge sideways | 16 | **Player:** perfect 0; normal 6; guard 14.4; hit 24<br>**Boss:** P1 perfect 36, normal 24; P2 perfect 43.2, normal 28.8 | Travel up to 8 m; kick 90°, 2.4 m | End |
| **N7a Close-quarters 1 — left pistol-whip** (Target) | 2 | **White**. Ducks and swings left elbow back. | S: 30f (0.50 s)<br>A: 6f (0.10 s)<br>R: — | Parry or dodge | 10 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | 110°, 2.4 m, 0.6–2.2 m | N7b |
| **N7b Close-quarters 2 — front kick** (Target) | 2 | **White**. Pulls left knee to chest. | S: 24f (0.40 s)<br>A: 6f (0.10 s)<br>R: — | Parry or dodge | 12 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | 80°, 2.8 m, 0–1.8 m | N7c |
| **N7c Close-quarters 3 — right point-blank shot** (Target) | 2 | **White**. Right revolver thrust forward. | S: 24f (0.40 s)<br>A: flight<br>R: — | Parry or sidestep | 10 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Boss:** P1 perfect 18, normal 12; P2 perfect 21.6, normal 14.4 | Straight; flight up to 4.5 m | N7d |
| **N7d Close-quarters 4 — left point-blank shot** (Target) | 2 | **White**. Crosses left revolver forward; the slow finisher. | S: 36f (0.60 s)<br>A: flight<br>R: 72f (1.20 s) | Parry with a fresh press or sidestep | 14 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** P1 perfect 30, normal 20; P2 perfect 36, normal 24 | Straight; flight up to 4.5 m | End |
| **N8 Sliding heel kick** (Target) | 1, 2 | **White**. Drops low and leans back; white glint on leading boot. | S: 42f (0.70 s)<br>A: 18f (0.30 s)<br>R: 60f (1.00 s) | Parry, or jump over it | 12 | **Player:** perfect 0; normal 4; guard 9.6; hit 16<br>**Boss:** P1 perfect 24, normal 16; P2 perfect 28.8, normal 19.2 | Slide up to 3.5 m; 1.0 m wide, 0–0.6 m | End |

| Non-attack | Phase | State | Duration | Notes |
|---|---|---|---|---|
| **N0 Reload** | 1, 2 | No telegraph | **90f (1.50 s)** | After every spray and after 6 white shots (§7) |

### 4.1 Tracking and movement during attacks

- Melee and shots track the player until the final **12f (0.20 s)** of startup, then lock direction. Follow-up hits turn at most **60°**.
- N2 and N7 may step forward up to **0.8 m** during the first hit's tracking and **0.4 m** during each later melee hit, stopping **1.2 m** from the player. Noa never passes through the player.
- **N6:** during frames **0–24**, Noa makes a harmless leap to the nearest wall anchor. She plants her boot from frame 24 to 60. Track until frame 36 and lock for the final 24f. During active frames she kicks off and lands **1.2 m** before the locked position, travelling at most **8 m**. The kick hits at most once during the landing.
- **N8:** slide up to **3.5 m** in the locked direction, stopping **1.0 m** from the player. One hit only.
- **Projectiles from a combo:** N2c still fires its single point-blank shot if the player has moved away; it simply misses beyond its range. For **N5**, start N5b's telegraph **24f (0.40 s)** after firing N5a; N5a may still be in flight. For **N7**, start N7d **6f (0.10 s)** after firing N7c. These gaps keep the two shots' arrivals apart.
  - N5: shots fire at 0 and **54f (0.90 s)** relative to N5a.
  - N7: N7d fires **42f (0.70 s)** after N7c.
- Maximum **one** white-shot projectile in flight from N1, N2 or N4; maximum **two** for N5 and N7. Noa starts recovery after firing the last shot of a string, but a red move cannot start while any projectile is in flight.
- Each hit or projectile damages the player at most once. Movement, slides and landings have no contact damage outside the listed hitboxes.
- **Perfect parry in a combo:** a perfect parry on a melee hit plays upper-body recoil; the next hit keeps its schedule. A perfect parry on a final melee hit uses 0.40 s of the existing recovery. The third consecutive perfect parry causes stagger. Projectiles follow §5.

## 5. Projectile and deflection rules

All white shots are **swept projectiles**, never hitscan.

- Spawn at the revolver muzzle on the first active frame. Aim directly at the locked player's chest, including a player on a platform. Check the segment from Noa's chest to the muzzle as well, so a player standing closer than the muzzle is still hit by the same projectile resolution.
- Speed **15 m/s**, collision radius **0.20 m**. The visible round is a matte-bright green `#55C98A` streak with a white outline while hostile. Maximum flight: N1 and N5 **12 m**, point-blank N2c and N7 **4.5 m**, N4b **5 m**. It does not home after firing.
- Walls, the arena boundary and the solid sides of platforms destroy it. It ends harmlessly at maximum range.

| Player defense | Result |
|---|---|
| **Perfect parry** | The shot reverses at the katana and flies straight toward **Noa's torso** at **24 m/s**. No damage to the player. Apply the perfect-parry posture immediately |
| **Normal parry** | The shot is destroyed at the katana in a small green burst. Apply the normal-parry posture. No returned shot |
| **Guard** | The shot is destroyed. Noa gains no posture; the player gains guard posture |
| **Dodge or miss** | The shot continues along its line until it ends |
| **Red spray** | Cannot be parried or reflected. Parry or guard contact resolves as a hit |

Follows GDD §6.4: only a perfect parry deflects; a normal parry or guard destroys the shot. This differs from Iris's rings, which also return after a normal parry.

**Returned shot**
- It bends toward Noa's torso anchor while returning, so a step or leap does not let her avoid it. It cannot hit the player and cannot be parried again.
- On reaching Noa, each returned shot deals **5 HP + 6 posture** in Phase 1, or **5 HP + 7.2 posture** in Phase 2, in addition to the parry posture.
- Example, N1 perfect parry: Phase 1 **24 + 6 = 30 posture** and 5 HP; Phase 2 **28.8 + 7.2 = 36 posture** and 5 HP.
- If a returned shot fills her posture or reduces HP to 0, the corresponding break takes priority.
- Otherwise, the first returned shot to hit during a shooting string **cancels any remaining hits** in that string and gives Noa **1.00 s (60f)** of recovery, replacing the current recovery. Further returned shots from the same string still deal their HP and posture but do not restart that recovery.
- If Noa is already **reloading**, the returned shot applies its damage and posture, but the reload timer continues unless the shot causes a break.
- If Noa is broken, staggered, in a transition, defeated or reset, destroy returned shots without applying damage. Destroy remaining hostile shots at the same time.
- During the shared 1.0 s post-break armor, a perfect parry still protects the player and returns the shot. The returned shot still deals HP damage but no posture.
- Deflection does not restore ammo and does not drop XP/scrap.

## 6. Red attacks: spray and lasso

### 6.1 Fan-the-hammer spray

- Show the full **6 m, 60°** red cone from startup frame 0. Track until frame **36**, then lock the cone for the final **24f (0.40 s)**. The displayed cone is the actual damage area.
- Active **18f (0.30 s)**, with six cosmetic bursts spaced evenly across it. Damage the player **at most once per spray**. A player who leaves the cone during the active window takes no further risk; one who was hit cannot be hit again by the same spray.
- Dodge sideways, move behind Noa, or leave the 6 m radius. Jumping does not avoid the spray. Dash i-frames last 0.20 s; if the player remains inside after they end, the spray can still hit, so the taught response is to leave sideways.
- Before starting, require at least one path out of the cone that does not cross Noa, the boundary, a platform edge or a steam vent. If none exists, choose another move.
- Every spray ends in a **1.50 s** reload (§7).

### 6.2 Lasso yank

1. **Selection:** choose only when the player is **3.5–7 m** away, both characters are on the main floor, and the straight path between them is clear of platforms, ramps and steam vents. Also require at least one remaining white shot for the follow-up.
2. **Warning:** red. Noa holsters her left revolver and spins the lasso overhead. The red lane is **7 m long × 1.2 m wide**, height **0–2.8 m**. Track for **42f (0.70 s)**, then lock for **24f (0.40 s)**. At the lock frame, clip the displayed lane at the first platform side or other obstacle. The rope stops at that obstacle.
3. **Throw:** the loop travels the locked lane over **12f (0.20 s)** using a swept check. It catches the player only inside the lane and only once.
4. **Avoiding it:** dodge sideways out of the lane, walk out, or pass through the loop with dash i-frames. Parrying and guarding fail. A normal jump does not reliably clear the 2.8 m height, so dodge is the taught response.
5. **Miss:** retract over **12f (0.20 s)** as part of **72f (1.20 s)** recovery. No follow-up shot.
6. **Caught:** the loop closes around the hero's outer armor or scabbard strap. Apply **8 HP / 15 posture once** through `ParryResolver`. Cancel the hero's current attack and pull him **4 m** straight toward Noa over **18f (0.30 s)**, stopping **1.5 m** from her if that comes first. An airborne hero is also pulled down to the floor during the pull.
7. **Release:** always release the rope at the end of the pull and return control. No additional damage from the pull. Clear buffered inputs from the pull.
8. **Follow-up:** start **N4b**, a fresh **white** point-blank shot with **42f (0.70 s)** warning. The player can perfect-parry it back at Noa, normal-parry, guard or dodge. Then Noa recovers for **1.10 s**, unless a reload is due.
9. **Cancellation:** if Noa breaks, staggers or the player dies at any point, release the player immediately where he is, remove the rope and cancel the follow-up. If the hero has 0 HP after the yank, process the player's death and skip the follow-up.

The pull never carries the player through Noa, a wall, a platform or a steam vent, and never leaves the arena. If the swept pull meets an obstacle, stop before it and release. The whole capture lasts at most **0.30 s** of forced movement.

## 7. Ammo and reload windows

- Noa has **one shared counter for both revolvers: 6 white shots**. Count each fired N1, N2c, N4b, N5a, N5b, N7c and N7d shot once, whether it hits, misses or is parried. Melee hits and a cancelled, unfired shot do not count.
- Show six small forest-green indicator bars on the back of her gun rig; each goes dark when fired. Add an optional small ammo display under her posture bar. Neither uses white or red.
- **Reload triggers:** she reloads after **every fan-the-hammer spray**, and whenever the counter reaches **6**. A spray does not need to add to the counter; both triggers occurring together produce **one** reload.
- **Ammo-aware selection:** filter out every move whose full number of shots exceeds the remaining count before rolling weights. With one shot left she can still use N1, N2 or N4; with two, the two-shot moves N5 and N7 also fit.
- **Start:** when a move ends after firing the sixth shot, or when the spray's active frames end, begin reloading. The reload **replaces** that move's normal recovery; do not add both.
- **Duration: exactly 90f (1.50 s).** She opens both cylinders, ejects cosmetic green spent cells, slots in fresh ones and closes them. No telegraph colour. Use `noa_reload`.
- The player can hit her freely for the full 1.50 s. She takes full HP and posture damage, with no added damage multiplier. Her normal heavy-interrupt rule does not apply during reload.
- She stays rooted throughout the reload. If the reload follows a platform shot, she first drops to safe main floor (§8).
- **Completion:** reset the counter to 6 full shots, fire `OnNoaReloadEnded`, then enter the normal neutral interval. She cannot cancel a reload into an attack.
- **Interrupted reload:** a posture break, forced break or three-perfect stagger interrupts it. Keep `reloadPending = true`. When she recovers from a non-fatal normal break or stagger, perform a **fresh 1.50 s** reload before another attack. The break's 1.0 s armor may overlap the start of this reload; the reload is still 1.50 s.
- If the sixth shot or another shot caused a reload to become due and she is interrupted before starting it, keep the pending flag and reload on recovery.
- **Phase transition, intro and retry:** refill all six shots and clear the pending flag. The transition does not add a separate reload.

| Opportunity | Safe punish time |
|---|---|
| N1 or N2 ends | 1.00 s |
| N5 ends | 1.10 s |
| N4 lasso misses | 1.20 s |
| N4 lasso caught; follow-up ends | 1.10 s |
| N3 spray, or 6 shots | **1.50 s reload** |
| Returned deflected shot | 1.00 s, or the remaining reload |
| Heavy or Reversed Tide interrupt | 0.60 s |
| Three perfect parries | 1.50 s |
| Posture break | 2.50 s; deathblow available |
| Forced break | Until deathblow |

## 8. Arena: walls, platforms and steam vents

Use the shared Foundry arena from `sector2-greybox-spec.md` §5. Add no geometry or hazards.

| Item | Noa's use |
|---|---|
| **28 m circular floor** | Fights mainly inside the flat central **16 m**. Entry and exit stay clear |
| **Four walls, 8 m long × 6 m high**, at 30°, 150°, 210°, 330° | Stop shots and the lasso. In Target, N6 uses wall anchors **1 m inward**, at Y **+2.5 m**, only if the anchor is within **8 m** of Noa and **3–9 m** from the player. In MVP, Noa does not use them for attacks |
| **Two 4 × 4 m platforms, 1 m high**, P1 **(9.01, 1, 6.31)** and P2 **(−9.01, 1, −6.31)** | Target: occasional platform quick-draw. Both builds: she approaches a player who climbs onto a platform |
| **Two steam vents** at **(±10, 0, 0)** | Phase 2 only; unchanged |

**Platform behavior**
- Grounded attacks between floor and platform are limited by height. If the player is on a platform and Noa is on the floor, N1 and N5 can aim up at the player. Otherwise Noa runs up the ramp or makes a harmless **0.50 s** hop onto that platform if within **5 m**, then fights normally. If Noa is on a platform and the player is on the floor, she drops off harmlessly within **0.25 s** after her current move.
- **Target platform shot:** at most once every **15 s**, and only after a completed grounded move, Noa may hop to the platform farther from the player if it is within **6 m** and the player's distance from that platform centre is **3–10 m**. Hop **0.50 s**, wait **0.25 s**, then fire **N1** from there. Drop to the nearest safe main floor immediately after firing, during the first **0.25 s** of her 1.00 s recovery. If that shot starts a reload, drop during the first 0.25 s; the reload itself still gives the player the full 1.50 s after landing.
- Never use a platform or wall move twice without one grounded move between them. MVP Noa stays on the main floor unless the player climbs onto a platform.
- Lunges and slides stop at platform edges. She pathfinds around platforms and uses ramps.
- Before the fight ends, the player cannot wall-run or wall-jump. Keep the cyan wall markings visible. After the gear-tear, open the walls for practice.

**Steam vents**
- Two flush vents, each **4 × 4 m**, X **8 to 12** or **−12 to −8**, Z **−2 to 2**, height **0–3 m**. They fire together: **10 HP / 15 posture**, once per cycle. Cycle **1.2 s red warning → 1.0 s active → 3.0 s idle**. First warning **3.0 s** after Phase 2 combat begins. Disabled in Phase 1.
- Noa never stands, lands, reloads or gets knocked down inside a vent. Path around vents in both phases. She cannot trigger or redirect them.
- Delay a new vent warning while Noa is telegraphing or performing a red move, including the lasso pull, its follow-up shot and recovery, and a spray's following reload. If a vent is already warning or active, Noa **does not start** a spray or lasso; choose a white move or wait.
- Never pull the player into a vent. Vents affect the player, not Noa. Shots and the lasso pass through steam.
- On a break or transition, cancel any warning or active burst. After a normal break, restart with **3.0 s idle**. Disable on final deathblow, player death and reset.

**Lock-on and camera**
- Lock onto Noa's torso, never a projectile or rope. Release only beyond **30 m** in 3D (`lockOnReleaseDistance`). Do not release for a platform hop, wall kick or brief occlusion.
- Ground camera **4.5 m** behind, FOV **70**, as in `player-controller-tuning.md`. Keep this framing during the lasso; no cinematic camera takeover on capture. Fade any wall that blocks the camera. No camera roll.

## 9. AI behavior

### 9.1 Spacing

| Band | Distance | Behavior |
|---|---:|---|
| Close | 0–3 m | Mostly gun-kata strings; sometimes spray or, from 2.5 m, a quick-draw |
| Mid | 3–6 m | Lasso, spray, sliding kick, quick-draw, or run in for gun-kata |
| Far | 6–10 m | Quick-draw, lasso up to 7 m, wall kick, or run toward the player |
| Very far | Over 10 m | Run toward the player until within 6 m or a move becomes valid |

- Preferred distance: **1.8–3.0 m**. She approaches aggressively.
- Neutral interval after recovery or reload: **Phase 1: 48f (0.80 s); Phase 2: 30f (0.50 s)**.
- **Phase 1 opener:** one N1 quick-draw if the player is 2.5–10 m away; both start 8 m apart (hero **(0, 0, −6)**, Noa **(0, 0, 2)**). This teaches deflection.
- **Phase 2 opener:** N5 twin quick-draw if in range; otherwise N2. MVP uses N5 as well.
- Filter every move by the selection ranges below. If no move is valid, run toward the player and recheck every **10f**.

### 9.2 Selection weights and cooldowns

| Move | Selection range | Shots needed | Phase 1 weight | Phase 2 weight | Cooldown |
|---|---|---:|---:|---:|---|
| N1 Quick-draw shot | 2.5–10 m | 1 | 20 | 12 | 2.0 s |
| N2 Gun-kata string | 0–3.2 m | 1 | 45 | 30 | 1.2 s |
| N3 Fan-the-hammer spray | 0–5.5 m | Any; always reloads afterward | 20 | 22 | 6.0 s |
| N4 Lasso yank | 3.5–7 m | 1 | 25 | 25 | 5.0 s |
| N5 Twin quick-draw | 2.5–10 m | 2 | 0 | 20 | 3.0 s |
| N6 Wall-off boot kick (Target) | 3–9 m | 0 | 10 | 12 | 6.0 s |
| N7 Close-quarters string (Target) | 0–3.0 m | 2 | 0 | 30 | 2.5 s |
| N8 Sliding heel kick (Target) | 2.5–5.5 m | 0 | 20 | 15 | 3.0 s |

- Never use the same move more than twice in a row unless it is the only valid move. Never start two red moves in a row; if the only otherwise valid move is red, run toward the player.
- Cooldowns start when a move, including its reload, ends. Use the shared dedicated combat RNG.
- Filter moves by ammo, vents, line of sight and valid landing points.
- **Close player and N1:** if the player is under 2.5 m, use N2 or N7 rather than N1.
- No links between separate moves in either build. Every move completes its recovery or reload.
- Taunts: at most once every **12 s**, a harmless upper-body revolver spin or hat tip during neutral time. It does not change the interval.

### 9.3 Anti-turtle

- If the player guards continuously for **1.5 s**, queue N3 spray if within 5.5 m; otherwise queue N4 lasso if in range.
- If the player stays beyond **8 m** for **3.0 s**, queue N4 if in range; otherwise run toward the player and use N1, N5 or N8 when available.
- Anti-turtle never interrupts a current move, reload, recovery, stagger or break. Cooldown **6.0 s**. It obeys all vent and ammo rules and shows the full telegraph.

## 10. Phases, stagger, intro and defeat

### 10.1 Phases

| | Phase 1 | Phase 2 |
|---|---|---|
| Moves | N1 quick-draw, N2 gun-kata, N3 spray, N4 lasso; Target adds N6 and N8 | Same, plus N5 twin quick-draw; Target adds N7 |
| Neutral interval | 0.80 s | 0.50 s |
| Posture damage taken | ×1.0 | ×1.2 |
| Environment | No vents | Steam vents |
| Presentation | Standard green muzzle streaks | Brighter, thicker green streaks and quicker bootwork; telegraphs unchanged |

Phase 2 starts only when a deathblow removes segment 1. No size change and no Titan phase.

### 10.2 Three perfect parries

- Three consecutive perfect parries cause a **1.50 s** stagger. Each melee hit and each shot counts separately.
- Normal parry, guard or received damage resets the count. A dodge or miss leaves it unchanged. Reset on stagger, break, phase change and retry.
- Apply posture first; a break overrides stagger. During shared armor, perfect parries protect the player but do not add to the count.
- Stagger cancels remaining hits and shots, releases the lasso, and drops Noa to the nearest safe floor within **0.25 s**. The 1.50 s timer starts on the floor. Stagger alone does not allow a deathblow.

### 10.3 Fixed sequences

| Sequence | Duration | Timing |
|---|---|---|
| First intro | **6.00 s** | Nameplate at **3.00 s** |
| Retry intro | **3.00 s** | Nameplate at start; skippable after **0.50 s**; no repeated line |
| Non-final deathblow + phase transition | **3.00 s** | From the start of the deathblow |

- **Intro:** crossing the gate saves **CP2** and closes the gate. Fade ambience down over **0.50 s**. From **0–3.00 s**, Noa tips her hat with one finger and taps a boot. At **3.00 s**, show **Noa — Sector 2**. From **3.00–6.00 s**, she draws both revolvers and drops into an athletic stance. Play `bossIntro` from the start. Blend to lock-on during the final **0.40 s**. Both fighters are invulnerable.
- The first intro is skippable only after a previous viewing. On an instant retry from the death screen, skip the seen intro and start combat **0.30 s** after re-entering, per GDD §4.8.
- **Transition:** deathblow **0–0.90 s**. The 0.12 s hit-stop is absorbed into the remaining transition. From **0.90–3.00 s**, Noa springs back **2 m** toward the centre, spins both revolvers into their holsters and says her phase line. Both fighters are invulnerable.
- At **3.00 s**, fire `OnPhaseChanged`, reset posture, fill segment 2, refill ammo, clear cooldowns and start **1.0 s** shared armor.

### 10.4 Break, deathblow and retry

1. At 120 posture, cancel all attacks, shots and the lasso. Knock Noa down to the nearest safe main floor within **0.25 s**. Broken for **2.5 s** from reaching the floor. If unused, she gets up, posture resets and she gains 1.0 s shared armor.
2. At 0 HP, enter a forced break with no timeout. Damage during a normal break that reaches 0 converts it to a forced break.
3. Deathblow: fresh **E / RB / R1**. Normal break range **2.2 m**; forced break dashes from within **6.0 m** in **0.12 s**. Impact at **0.40 s** through `OnDeathblowImpact`; unlock at **0.90 s**. The cut strikes the gun rig's outer connector and throws sparks.
4. If several break conditions occur together, follow `boss-sector2-rhea.md` §7.2: process boss hits on the player, then hazards, then breaks; if the player and boss reach 0 HP in the same tick, the player's death resolves first.
5. **Retry:** respawn at **CP2**, arena-local **(0, 0, −18)**. Reset Noa to Phase 1 with full HP, posture 0, six shots, no pending reload, cleared projectiles, lasso, cooldowns and AI counters, disabled vents and her full outfit. Keep the hero's XP/scrap, levels and abilities.

## 11. Gear-tear and rewards

1. On the final deathblow, disable AI, shots, lasso and steam vents. At **0.90 s**, start the shared **2.50 s** gear-tear. No shrink.
2. **What comes off:** the astral left hand grips the mechanical connector at the back of Noa's gun rig and tears free **both revolvers, both hip holsters, the mechanical holster frame and its lasso spool**, as one assembly. The torn pieces are metal and tech. Keep existing **`gearId = gun_rig`** in `Assets/_Game/Resources/Girls/Noa.asset`.
3. **Refit:** fold the gun rig into a compact stabilizer pack on the hero's back and attach the lasso spool to his **left forearm cuff area**, without covering the astral hand or obstructing the katana on his **left hip**. The revolvers dissolve into the refit; the hero keeps fighting with his katana. Label **"Salvaged from Noa"**.

| Beat time | Action |
|---|---|
| **0.00 s** | `OnBossGearTearStarted("G4", "gun_rig")`; constellation threads connect the astral hand to the gun rig |
| **0.50 s** | The hand closes around the connector |
| **0.90 s** | `OnBossGearTear`; tear the gun rig free in metal parts, sparks and cyan light. Remaining outer armor breaks away. Swap to Noa's plug suit in the same burst and fire `OnBossStrippedState("G4", true)`. Fire `OnScrapIntake("gun_rig", 1, "BossGear")`, which gives **no XP** |
| **1.00 s** | Noa: **"Hey, that's mine!"** |
| **1.30 s** | Save the gear and grant **100 XP/scrap** once through `OnScrapIntake`. Fire `OnBossGearAcquired`, `OnBossRewardsGranted`, and `OnAbilityAcquired` for **`WallRun`**, **`WallJump`**, **`CliffDiveSelfCatch`**, then **`CatchlineDraw`**, all for slot 2. Set `AcrobaticsUnlocked` in both MVP and Target |
| **1.80 s** | Noa: **"Ha! Fair win. Weird that {chosen} wasn't even scared, though."** |
| **2.00–2.50 s** | Return to gameplay camera |
| **2.50 s** | `OnBossGearTearEnded`; open the exit and create CP3 |

- Frame the hand and mechanical gear only. Noa remains in her opaque full-coverage plug suit, from neck to gloves and boots, with no cut-outs. Save `gearStripped`.
- Skipping and quit/continue follow GDD §2.2 and grant every reward exactly once.
- The **acrobatics pack belongs to slot 2**. It is identical whether Iris, Rhea or Noa is defeated; only its cosmetic trail takes Noa's green colour. **Noa does not grant Iris's Wheelstep Rhythm.** The exit route teaches the acrobatics before Sector 3.

### Hero signature ability: Catchline Draw

Use **Catchline Draw** from GDD §10.2. Do not add a second signature ability.

| Field | Value |
|---|---|
| Input | Equipped ability slot: **F / RT / R2**, or Target slots **R / LT / L2** and **C / D-pad Down**. MVP has one slot and auto-equips the new ability |
| Effect | The hero fires a tether from his astral left hand up to **10 m**. A light robot is pulled to **1.5 m** in front of him. A boss, heavy robot or Bulwark stays put and receives a stronger pulse |
| Cooldown | **7 s** |
| Damage / posture | Light robot **16 / 16**; boss or heavy **24 / 24** |
| Timing (PROPOSED) | Startup **0.15 s**, tether contact at **0.15 s**, pull **0.20 s**, total **0.45 s**. No i-frames |
| Rules | No hero telegraph; use green and cyan astral traces. Enemies cannot parry it. The pulse bypasses a Bulwark's shield. Target the locked enemy first, otherwise the nearest visible enemy in front. With no valid target, do not fire and use no cooldown. Never pull through walls or over a void |
| Refinement | Free: level 2 **+20%**, level 3 **+40%**. One free charge at the post-boss printer |

The hero's starter **Reversed Tide** on **V / D-pad Right** remains unchanged and separate.

## 12. MVP and Target

GDD §12 lists Noa as a Target reserve, available in MVP through debug overrides. The full-scope decision keeps all of this content; the split below only sets build order. The current stub at `132d539` adds `IrisBossController` to Noa in `Sector2FoundryBootstrap.SpawnBoss`.

**Replace first, in this order:**
1. **Selection — done in code at `9490059`:** `ResolveGirl()` uses the saved lineup, so picking Rhea gives Iris. Add availability checks so Noa appears when Rhea is unavailable.
2. **Controller split:** spawn a separate **`NoaBossController` (PROPOSED)** for G4, keeping shared health, posture, deathblow, transition and gear-tear behavior. Remove Iris's rings, cartwheel, dive kick, wall kicks and ring trap from Noa only.
3. **Core attacks:** N1, N2, N3 and N4, each with its own telegraph for every hit. Then N5 for Phase 2.
4. **Projectile resolution:** give every projectile its own contact. The stub's `NotifyParried()` treats any parry while a ring exists as a ring parry, and grants inward damage immediately; replace this so Noa's normal parries and guards destroy shots and only perfect parries return them.
5. **Ammo and reload:** six-shot counter and 1.50 s reload.
6. **Rewards:** verify `GearTearSequence` grants slot 2 acrobatics and `CatchlineDraw`, and implement the Catchline Draw ability itself.
7. **Presentation:** Noa's gun rig, animations, audio and banter.

| Feature | Early MVP / debug core kit | Target |
|---|---|---|
| Stats | 2 × 280 HP, posture 120 | 2 × 360 HP, posture 120 |
| Phases and telegraphs | Two phases, full fairness rules, steam vents | Same |
| Moves | N1, N2, N3, N4, N5; fully playable | Core kit plus N6 wall kick, N7 close-quarters string and N8 sliding kick |
| Arena use | Main floor; follows the player onto platforms via ramps or hops | Also uses platform quick-draws and wall kicks |
| Reload | Full 1.50 s rules | Same, with optional ammo display |
| Animations | Placeholder poses or reused shared-rig clips with Noa-specific hit data | Dedicated clips in §12.1 |
| Rewards | Slot 2 acrobatics plus Catchline Draw | Same |
| Banter | Existing GDD lines and gear-tear reaction, as subtitles | Same plus optional combat subtitles |

**Catchline Draw tier:** GDD §10.2 marks Catchline Draw as Target. **PROPOSED:** whenever Noa's own kit is marked ready in an MVP build, enable Catchline Draw too, so defeating her gives her actual ability. Until it is built, a temporary fallback may use the existing fallback behavior in `integration-checklist.md` §3, but Noa is not marked ready without Catchline Draw.

### 12.1 Animation list

| Clip group | Tier |
|---|---|
| Idle stance, run, strafe, backstep | Both; may use shared humanoid locomotion early |
| N1 quick-draw; N2a pistol-whip, N2b roundhouse, N2c point-blank shot | Both |
| N3 spray; N4 lasso spin, throw and pull; N4b follow-up | Both |
| N5 twin quick-draw, mirroring N1 | Both |
| Reload | Both |
| Flinch, stagger, knockdown, get up, deathblow reaction | Both; retarget shared clips |
| Intro and Phase 2 transition | Both; simple existing poses early |
| N6 wall kick; N7 four-hit string; N8 slide; platform hop | Target |
| Revolver-spin taunt, hat-tip taunt | Target |

Hero needs a short pull reaction; reuse an existing hit or stagger pose for the core kit and add a dedicated clip for Target.

## 13. Unity and audio events

### 13.1 Assets and state machine

- Reuse `Assets/_Game/Resources/Boss/Sector2.asset`: HP **280 MVP / 360 Target**, posture **120**, `scrap = 100`, lock-on release **30 m**.
- Create a Noa `BossArchetypeData` with N1–N8 `BossMoveData`. Store base posture and derive telegraph colour from `parryable`. Add per-move `shotCount`, projectile speed and maximum flight. Runtime state must not write into ScriptableObjects.
- Keep `Noa.asset` `id = G4`, `gearId = gun_rig`, `gearSocket = SignatureGear`, slot 2.
- Pool four white projectiles and use one LineRenderer for the lasso.
- States: **Dormant → Intro → Idle / Approach → Telegraph → Attack → Recovery or Reload → Idle**. From Telegraph or Attack: **LassoPull** after a successful N4a, then N4b. Any combat state → **Staggered**, **Broken / ForcedBroken**, **Deathblow**. Deathblow → **PhaseTransition** or **GearTear → Shutdown**.
- Drive hitboxes and projectiles from the fixed 60 Hz combat clock. Animation events are cosmetic except the hero's `OnDeathblowImpact`.
- Editor validation: white startup ≥ 20f, red startup ≥ 48f, reload = 90f, no super-armor flags, no Titan module, and every shooting move has a positive shot count.
- On reset, clear all projectiles and release any lasso.

### 13.2 Events

Current `CombatEvents` uses `OnEnemyAttackStarted(GameObject, int attackId, TelegraphKind)` and `OnEnemyAttackActive(GameObject, int attackId)`. Map each Noa hit to a unique numeric ID or add an adapter. Other shared events are listed in `boss-sector2-rhea.md` §10.3.

| Event | Payload | Audio and visual hook |
|---|---|---|
| `OnEnemyAttackStarted` | Existing combat event | White or red warning, floor marker, icon. Add cosmetic `noa_hammer_click` for shots or rope whirl for lasso, below the warning volume |
| `OnTelegraphFlash` | hit index | One pre-impact flash, 0.20 s before expected contact |
| `OnEnemyAttackActive` | Existing combat event | Melee: `noa_pistol_whip` or `noa_kick`. Do not also play a separate duplicate sound |
| `OnNoaShotFired` (**new, PROPOSED**) | `bossId, projectileId, attackId, hand, shotsRemaining` | `noa_revolver_shot`, green muzzle flash, update ammo bars |
| `OnParryResolved` | `result, attacker, defender, attackId` | **Only source of contact audio and contact VFX.** Perfect projectile parry: `noa_bullet_deflect` and white-gold spark. Normal parry or guard: shared parry or guard sound and green burst |
| `OnNoaProjectileEnded` (**new, PROPOSED**) | `bossId, projectileId, reason: Hit, Destroyed, Expired, ReturnedImpact` | End trail. `ReturnedImpact`: `noa_return_hit` on Noa's gun rig. Other reasons must not replay contact audio already emitted by `OnParryResolved` |
| `OnNoaSpray` (**new, PROPOSED**) | `bossId, burstIndex` | Six rapid cosmetic shots, `noa_fan_burst`; no extra damage |
| `OnNoaLassoChanged` (**new, PROPOSED**) | `bossId, state: Thrown, Caught, Missed, Released` | `noa_lasso_throw`, rope tension, `noa_lasso_retract`. Capture damage still comes only from `OnParryResolved` |
| `OnBossGrabChanged` | `bossId, playerId, state: Captured, Released` | Optional shared player-capture hook; emit alongside lasso capture and release |
| `OnNoaReloadStarted` / `OnNoaReloadEnded` (**new, PROPOSED**) | `bossId, reason: Spray, SixShots, Resume`; ended: `bossId, completed` | `noa_reload`, 1.50 s cylinder spin and two closing clicks. Cancel audio on interruption |
| `OnPlayerAttackResolved` | Existing | Player hit on Noa: `Hit` → `katana_hit` or `katana_hit_02`. Never `Armored` |
| `OnBossInterrupted` (**new, PROPOSED**) | `bossId, attackId` | Heavy interrupt recoil and short spark; no duplicate contact sound |
| `OnNoaMovement` (**new, PROPOSED**) | `bossId, state: Hop, WallContact, Slide, Land` | Boot sounds, spur rattle and dust |
| `OnBossStaggered`, `OnBossBroken`, `OnBossRecovered` | Existing | Shared stagger, break and recovery sounds; clear telegraphs |
| `OnHazardStateChanged` | `hazardId, state, cycleIndex` | Existing steam-vent warning and burst |
| `OnDeathblowImpact`, `OnPhaseChanged` | Existing | Shared deathblow sparks; Phase 2 transition |
| Gear-tear events | Existing `CombatEvents` | Use `G4` and `gun_rig`; play `noa_gun_rig_tear` on `OnBossGearTear` |
| `OnScrapIntake` | `sourceId, amount, kind` | `BossGear` gives no XP; boss scrap gives 100 XP/scrap |
| `OnAbilityAcquired` | `abilityId, girlId, slot` | Three acrobatics grants, then Catchline Draw |
| `OnNoaBanter` (**new, PROPOSED**) | `girlId, hookId, subtitle` | Portrait subtitle; voice optional |
| `OnEncounterReset` | reason | Stop Noa audio loops, clear projectiles and rope |

All named `noa_*` audio clips are proposed. Until recorded, use existing generic gunner shots for temporary white shots and keep the shared warning sounds distinct. Music remains ambience only; music ownership is still open.

### 13.3 Banter

Existing lines are from GDD §2.2 and §6.3. New lines are **PROPOSED**. `{chosen}` is the chosen girl's name. Lines never name or depend on another specific rival.

| Hook | Trigger | Line | Limit |
|---|---|---|---|
| `kidnapping` | Kidnapping | "Oh, come on. You picked {chosen}? Really?" | Once |
| `bossIntro` | First intro | "You picked {chosen}? You didn't even spar with me first!" | Once per fight |
| `phaseChange` | Phase transition | "Okay, that one stung. Do it again." | Once |
| `gearTearReaction` | Gear-tear 1.00 s | "Hey, that's mine!" | Once |
| `defeat` | Gear-tear 1.80 s | "Ha! Fair win. Weird that {chosen} wasn't even scared, though." | Once |
| `noaFirstDeflect` | First returned shot hits | "You sent that back? Fine. I'll send another." | Once per attempt |
| `noaFirstReload` | First reload | "Go on, then. Let's see if you're faster than my reload." | Once per attempt |
| `noaLassoCaught` | First successful lasso | "Gotcha. Hold still—ah, who am I kidding." | Once per attempt |
| `noaLassoMissed` | First missed lasso | "Quit dodging. Actually, no, keep doing that. It's good footwork." | Once per attempt |
| `noaKnockdown` | First non-final posture break | "Give me a second. I dropped my rhythm." | Once per attempt |
| `finalOperator` | If Noa is a final-engine operator | "If I can't stop you myself, this thing will!" | Shared operator rules |

Optional combat subtitles share a **20 s** cooldown. Intro, phase, gear-tear and defeat lines take priority and replace optional lines. Banter never delays an attack or replaces a warning sound. All lines are friendly trash talk between adults.

## 14. Playtest checklist and questions for Elf

### Playtest checklist

- [ ] Pick each of the eight girls. Iris is the slot 2 boss unless Iris is picked. Picking Rhea spawns Iris. Picking Iris with Rhea unavailable spawns Noa.
- [ ] Confirm MVP **2 × 280** and Target **2 × 360** HP, posture 120, Phase 2 ×1.2, and deathblow-only kills.
- [ ] Check every attack's timing, damage, posture and colour. No white warning is under 0.33 s and no red warning under 0.80 s, including point-blank shots.
- [ ] Perfect-parry a shot: it returns to Noa and applies the bonus once. Normal-parry and guard shots: both destroy it.
- [ ] Fire six white shots and use a spray: each triggers one 1.50 s reload. Break Noa during a reload and confirm she reloads after recovering.
- [ ] Dodge the lasso sideways and with i-frames; get caught near the centre, a wall and a platform; confirm the pull is at most 4 m and the follow-up can be parried.
- [ ] Confirm no spray or lasso overlaps a steam-vent warning or active vent.
- [ ] Confirm Noa never uses super armor and that her controller fires none of Iris's moves.
- [ ] Check lock-on across the arena; it releases only beyond 30 m.
- [ ] Beat her using only grounded starter attacks, parries and dodges.
- [ ] Die during a lasso pull, a reload and a platform or wall move; retry at CP2 and confirm a clean reset.
- [ ] Complete and skip the gear-tear; quit during it and continue. Confirm one grant of the three acrobatics abilities, Catchline Draw and 100 XP/scrap, then complete the Sector 2 exit.
- [ ] Confirm intro, retry and transition timings are 6.00 s, 3.00 s and 3.00 s with music muted.

### Questions for Elf (The Nose Knows)

1. GDD §6.1 describes Noa with tied-back hair and armored athletic gear, while `noa_outfit_v1.png` has a short bob and cowboy hat. Can the fight model use the current outfit sheet?
2. The current outfit art includes a red bandana. Could it be changed to a matte brown, green or another colour so it does not read as a red telegraph, or kept as a non-emissive dark cloth?
3. Can both revolvers, both holsters and the lasso spool share one mechanical gun-rig connector for a single tear animation? The concept art shows leather hip holsters; how visible should the mechanical frame be?
4. Where should the refitted gun rig sit on the hero: a back stabilizer pack plus a left-forearm lasso spool, as proposed, or one compact attachment on the right hip?
5. Are green energy rounds readable from the gameplay camera against the warm Foundry floor, and should the six ammo bars appear on her gun rig, under her posture bar, or both?
6. Should Noa's intro tip her hat, as written, or start with a two-revolver spin? Both are harmless.
7. Is the proposed set of core animations enough to make her pistol-whips, kicks and shots distinct at a glance, and should N7 or N8 move into the early core kit?

*Written with Grok Bot, Jan 1, 2027.*
