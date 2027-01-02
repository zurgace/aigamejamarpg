# End-to-End Integration Checklist — GDD v0.6.8

*Written with Grok Bot, Jan 1, 2027. Code notes below were updated against `claude-mode` after the Rhea kit, final approach and Heptarch fight changes. This is a test plan; the tests below have not been run in Unity for this document.*

Run this checklist from a fresh **MVP** game before marking M1 complete, and repeat it for each milestone and the Windows release candidate. Run the shortened repeat checks for **Target**. The design values in the GDD win if the build differs. Record the commit, build tier, pick, pass/fail and any blocker for each step.

Events named here exist at `45da707` unless marked otherwise. For transition checks without a dedicated event, record the loaded scene. Spec-only events from individual boss documents may not exist yet; verify the visible behavior and audio in that case.

## 1. Default run: pick Rhea (G2), or another girl who leaves all three defaults in place

| # | Step | Pass criteria | Events to verify | Save and retry checks |
|---|---|---|---|---|
| 1 | **Title → lounge** | A new game starts at level 1 with 0 XP and no traversal unlocks. Each of the six hair colours changes only the hair on the hero's hair-slot model. The lounge shows eight selectable adult girls, using portraits if a model is missing | `OnSelectionHover`, `OnGirlSelected` | Confirming a pick saves the chosen girl, lineup and four operators. Cancelling or hovering saves nothing. Start a second new game after finishing to confirm old abilities and XP do not carry over |
| 2 | **Kidnapping** | The other seven surround the chosen girl. The three assigned bosses claim their sectors in order. No unformatted `{chosen}` text appears. The 26 s, three-boss scene plays in full on first view; repeat views can be skipped. It leads to T0. The hero has no voice or dialogue. Placeholder characters or cards are acceptable for M1 | `OnGirlSelected` matches the kidnapped girl; verify the transition from `Opening` to `Tutorial` | Pause during the kidnapping and resume. After loading T0, confirm the saved pick and lineup are unchanged |
| 3 | **T0 tutorial** | Hero can move, jump, use three light attacks, heavy and Reversed Tide, dodge, guard and parry. White **#FFFFFF** attacks are parryable; red **#E0402F** attacks are not. Tutorial Striker gives no scrap. The exit loads `HomeBase_Printer` | `OnEnemyAttackStarted`, `OnEnemyAttackActive`, `OnParryResolved`, `OnPlayerAttackResolved` | Die during T0: control returns without a stuck camera or paused time. Traversal powers remain locked |
| 4 | **K1 home base** | The one-time cache gives **30 XP/scrap**. Printer opens and closes without changing the scrap counter. Exit loads `Sector1_Skybridge` | `OnScrapIntake`, `OnPrinterOpened`, `OnPrinterClosed` | Collect the cache again after reloading: no second reward. Pause and resume; hair colour and XP persist |
| 5 | **Sector 1 Skybridge** | Cross using starter movement. Three squads give **108 XP/scrap** total. Cleared squads open their barriers. The former extra MVP squad S4 does not spawn. No more than two robots attack at once. Against Lian, the red low spinning sweep warns for **0.80 s (48f)** | `OnEnemyAttackStarted`, `OnPlayerAttackResolved`, `OnScrapIntake` | Die in a squad: respawn at the latest checkpoint with previously collected XP. Already credited pickups and cleared squads do not pay again |
| 6 | **Boss 1 — Lian** | Lian has **2 × 300 HP**. Posture break or 0 HP enables a deathblow; only the second segment's deathblow defeats her. Tear removes mechanical gear and leaves her in a full-coverage plug suit. Grants **80 XP/scrap**, double jump and Lian's **Command Sweep**. Main-path total on entering Sector 2: **218** | `DeathblowStarted`, `OnDeathblowImpact`, then gear-tear events in §2; `OnAbilityAcquired(DoubleJump, G1, 1)` | Die in either phase: retry at Sector 1 CP2 against the same girl, reset to Phase 1. No reward for a failed attempt. After winning, the saved gear-tear leads to `Sector2_Foundry` |
| 7 | **Sector 2 Foundry** | Follow [`sector2-encounters-spec.md`](sector2-encounters-spec.md). MVP is **230 m** with two Striker/Gunner squads (**59** and **68 XP/scrap**); Target is **260 m** with three (**40, 41, 46**). Each squad runs its listed waves, and the barriers stay closed until the last wave is dead. Double-jump perches are reachable only with double jump. Cross the 12 m G1 gap with double jump. After the Sector 2 squads, main-path XP is **277 → 345** in MVP, or **258 → 299 → 345** in Target. The former extra MVP compensation is absent | `OnScrapIntake`, `OnEnemyAttackStarted` | Fall into G1: return to `S2_G1` or the latest earlier valid checkpoint, keeping double jump. Die during Sector 2 S2 or S3: respawn at **CP-G1 (0, 0, 42)** and do not respawn already killed robots. Pause, reload and continue: same lineup and collected XP |
| 8 | **Boss 2 — Iris, Rhea or Noa** | **2 × 280 HP MVP / 2 × 360 HP Target**. Two phases, no Titan growth. Iris and Noa use the Iris kit: both boomerang passes and the kick string are white; dive kick and Phase 2 ring trap are red. Rhea uses `RheaBossController`: jab, hook and uppercut are white; ground slam, grab, ram and vent burst are red. Phase 2 Foundry vents warn for 1.20 s. Lock-on holds while Iris is airborne. Beat the fight once with grounded starter attacks. Gear-tear grants **100 XP/scrap** and all three acrobatics abilities, plus **Wheelstep Rhythm** for Iris, **Foundry Piston** for Rhea, or **Catchline Draw** for Noa. Total **445** | `OnParryResolved`, `OnDeathblowImpact`, gear-tear events; `OnAbilityAcquired` for `WallRun`, `WallJump`, `CliffDiveSelfCatch` and the slot 2 signature | Die during an aerial attack, a perch or Phase 2: retry at `S2_CP2` in Phase 1, with rings and vents cleared. After victory, reloading Sector 2 does not respawn the boss or repeat the reward |
| 9 | **Sector 2 exit → Sector 3** | Use printer freely. Complete G2 wall run and wall jump, then G3 cliff dive and self-catch. The exit loads `Sector3_Approach` only with acrobatics. Entering Sector 3 adds **no** XP | `OnPrinterOpened`, `OnPrinterCompleted`, scene load | Miss the G3 self-catch: take **25 HP** and continue, or respawn at `S2_A2` if that damage kills. Reload before and after the exit: abilities persist |
| 10 | **Sector 3 Crown Spire** | Complete S3-A cliff dive, S3-B double jump and S3-C wall run/wall jump. Follow [`sector3-encounters-spec.md`](sector3-encounters-spec.md). Three squads give **45, 64 and 53 = 162 XP/scrap**, reaching **607**. MVP: **3 Strikers + 1 Gunner**, **3 Strikers + 3 Gunners**, **4 Strikers + 1 Gunner**; triggers at routes **70, 168, 266**. Test an optional cliff-dive entry and a wall-run route to a flanker. Former S4 deck is open passage in both builds. R1/R2 energy-ring bypasses, if present, do not skip a required gate | `OnEnergyRingWarning`, `OnEnergyRingActivated`, `OnScrapIntake` | Fall during each gate: return to the latest Sector 3 checkpoint with both traversal packs |
| 11 | **Boss 3 — Astra** | Astra or her substitute fights in the **48 m** Titan arena; lock-on releases at **52 m**. Design health **3 × 320 HP**. Titan growth and the slow-motion giant-punch parry work. Final deathblow plays Titan shrink and gear-tear; grants **120 XP/scrap** and stores or grants the slot 3 ability per GDD §10.2. Total **727** | `OnTitanGrowthStarted`, `OnGiantPunchWindupStarted`, `OnGiantPunchSlowMoStarted`, `OnTitanGrowthEnded`, gear-tear events | Die during Titan growth or slow motion: time scale returns to normal and the same girl restarts at the boss checkpoint. After victory, transition occurs once |
| 12 | **Final approach** | Two squads give **54** and **61 XP/scrap**, reaching **781** and **842**. No extra MVP squad. `CradleChamberBootstrap` builds the approach, a printer, the vestibule and the sealing door before the arena. The route reaches the Heptarch without a missing scene or invisible blocker | `OnScrapIntake`, `OnEnemyAttackStarted` | Die between squads: keep XP and all abilities; do not recredit cleared squads. Retry after the door uses `FINAL_GATE` in the vestibule at Z −22 |
| 13 | **Heptarch Engine** | The same final boss appears for every pick. Four operators are the unpicked girls who were not bosses. **P1–P4 are lit and P5 is dark** in a normal run, with no fifth hologram. Operators fill P1–P4 in roster order **Lian, Kaede, Mireille, Iris, Rhea, Noa, Astra, Vela**, and the same order controls speakers: P1 intro, P2 Phase 2 and MVP mid-fight line, P3 Phase 3. **Rhea-pick check:** when Rhea was picked, Iris fights in Sector 2, and the plinths show **P1 Kaede, P2 Mireille, P3 Noa, P4 Vela**; Rhea appears neither as a boss nor as a hologram. The player arrives at level 10 after the final approach. Each twin-blade parry adds engine posture: 27 perfect, 18 normal. Design health **3 × 360 HP**. Stolen abilities deal 60% HP and 50% posture, capped at 90 HP per segment. A non-final deathblow starts a 6.86 s transition. MVP uses the simplified fight and the giant punch; Target adds the missile volley. Only the final deathblow ends the fight, and the ending clock starts with that deathblow | `OnEnemyAttackStarted`, `OnGiantPunchWindupStarted`, `OnGiantPunchSlowMoStarted`, `OnDeathblowImpact` | Die in any phase: retry the Heptarch Engine with the same operators, level and abilities. Reset removes leftover missiles and restores time scale |
| 14 | **Ending → title** | Reunion with the chosen girl, then her stream-safe mask slip, title card and credits. Return to title. Record elapsed run time: design floor **30+ min**, target **45–60 min**; jam minimum **15 min** | Scene loads `Ending`, then `Title` | Skip or advance the ending without locking input. Start a new run from title: level 1, 0 XP, all traversal powers locked |

## 2. Gear-tear, ability gating and printer checks

For every sector boss, verify this order:
1. Final `OnDeathblowImpact`.
2. `OnBossGearTearStarted(bossId, gearId)` at gear-tear time 0.
3. **0.90 s:** `OnBossGearTear`, then `OnBossStrippedState`.
4. **1.30 s:** credit boss XP once; `OnBossGearAcquired`, `OnBossRewardsGranted`, and `OnAbilityAcquired(abilityId, girlId, slot)` for that slot's abilities.
5. **2.50 s:** `OnBossGearTearEnded`, followed by return of control or the next scene.

The gear itself gives no XP. Repeat each sector once with an allowed skip and once by interrupting and recovering the pending gear-tear. All three methods must leave the same abilities, XP and stripped state.

| # | Check | Pass criteria |
|---|---|---|
| G1 | Before slot 1 | In T0, K1, Sector 1 and Lian's arena, a second jump in the air does not trigger double jump. Wall run, wall jump, cliff dive and self-catch are unavailable |
| G2 | Slot 1 grant | After the slot 1 gear-tear, regardless of Lian, Kaede or Mireille, `DoubleJumpUnlocked` becomes true and `OnAbilityAcquired(DoubleJump, girlId, 1)` fires once. Confirm the slot 1 signature ability is also available to the hero; at `45da707`, `GearTearSequence.Acquire()` raises only `DoubleJump` for Sector 1 |
| G3 | Sector 2 G1 | With double jump, cross the 12 m gap. In a separate development test with double jump locked, jump + air dash cannot cross it. Do not use this debug state in the normal acceptance run |
| G4 | Before slot 2 | Throughout Sector 2 and the Iris fight, wall run, wall jump and self-catch remain locked. The post-boss exit cannot load Sector 3 |
| G5 | Slot 2 grant | After Iris, Rhea or Noa, fire `WallRun`, `WallJump`, `CliffDiveSelfCatch`, then the signature ability, all at slot 2 and exactly once. Iris → `WheelstepRhythm`; Rhea → `FoundryPiston`; Noa → `CatchlineDraw`, or the fallback ability in §3 |
| G6 | Sector 2 exit | Without acrobatics, the player cannot load Sector 3 in either build. With acrobatics, complete G2 and G3 and enter Sector 3 |
| G7 | Sector 3 gates | S3-A requires cliff dive; a successful self-catch prevents the missed-catch damage. S3-B requires double jump. S3-C requires wall run and wall jump. Walls and dividers cannot be skipped by ledge grabbing |
| G8 | No MVP bypass | No normal route goes directly from Sector 1 to Sector 3. Recover an old pending Sector 1 gear-tear whose destination was Sector 3: it must go to Sector 2. Former L1 and L3 lifts do not bypass S3-A or S3-C. No automatic acrobatics grant occurs on entering Sector 3 |
| G9 | Persistence | Death, scene changes and quit/continue preserve acquired traversal powers. A new game clears them |
| G10 | Printer | Switch stolen abilities and use free refinements. `OnPrinterOpened`, `OnPrinterStarted`, `OnPrinterCompleted` and `OnPrinterClosed` fire as appropriate. The scrap/XP counter does not decrease, and the same refinement charge cannot be spent twice after reloading |

## 3. Substitute-fallback matrix

There are **eight selectable girls** in the normal game. The ninth row is **Miyako**, an optional stretch character who is not currently selectable. Test her only if she is added.

Chains: **Lian → Kaede → Mireille**, **Iris → Rhea → Noa**, **Astra → Vela**. Every result goes to the Heptarch Engine.

Use this order when resolving a **new run** (PROPOSED, consistent with GDD §7.2):
1. Use the first unpicked girl in the slot if her own kit is ready.
2. If her kit is missing and a later unpicked girl in the same slot has a ready unique kit, use that later girl.
3. If no later unique kit is ready, keep the normally assigned girl and give her the slot default's playable kit as a stub.

**Current build:** `LineupRoller` assigns the first unpicked girl. Rhea uses `RheaBossController` when `RheaArchetype` is present. Noa still uses `IrisBossController` as a stub. If a later substitute becomes ready, either implement the skipping rule above or keep the current character and replace her kit later; either way, save one valid result before combat.

| # | Picked girl | Normal bosses: slot 1 → slot 2 → slot 3 | If the assigned substitute is a stub | Normal Heptarch operators |
|---:|---|---|---|---|
| 1 | **Lian** | **Kaede** → Iris → Astra | If Kaede is a stub and Mireille's unique kit is ready, use Mireille. Otherwise keep Kaede and use Lian's Duelist kit with Kaede's identity. Grant double jump and Foldstep Draw, or the fallback Command Sweep | Mireille, Rhea, Noa, Vela |
| 2 | **Kaede** | Lian → Iris → Astra | No substitute needed. If a debug override requests Kaede or Mireille as boss, never spawn the picked Kaede; use an available unpicked Duelist or Lian's kit | Mireille, Rhea, Noa, Vela |
| 3 | **Mireille** | Lian → Iris → Astra | No substitute needed in normal play. If a debug override leaves slot 1 without a unique alternative, use Lian's kit | Kaede, Rhea, Noa, Vela |
| 4 | **Iris** | Lian → **Rhea** → Astra | Rhea uses her own controller when the archetype asset is present. If that asset is missing, the debug fallback spawns the Iris stub with Rhea's name. Noa still uses the Iris stub until her own kit is ready. Grant acrobatics and Foundry Piston. No Titan phase | Kaede, Mireille, Noa, Vela |
| 5 | **Rhea** | Lian → Iris → Astra | No substitute needed. The spawn bug is **fixed in code since `eb4072c`, pending a playtest**: `Sector2FoundryBootstrap.ResolveGirl()` reads the saved lineup, and picking Rhea must give Iris | Kaede, Mireille, Noa, Vela |
| 6 | **Noa** | Lian → Iris → Astra | No substitute needed. A debug override to Noa is invalid because Noa was picked; use Iris. If Rhea's or Noa's kit is tested separately, Noa must be eligible and uses Iris's stub until her own kit is ready | Kaede, Mireille, Rhea, Vela |
| 7 | **Astra** | Lian → Iris → **Vela** | Vela has no later reserve. Keep Vela and use Astra's Conductor kit with Vela's identity. Keep Titan growth and the giant-punch parry. Grant Field Prism if ready; otherwise store or use the slot 3 fallback ability according to GDD §10.2 | Kaede, Mireille, Rhea, Noa |
| 8 | **Vela** | Lian → Iris → Astra | No substitute needed in normal play. A debug override to Vela is invalid; retain Astra | Kaede, Mireille, Rhea, Noa |
| 9 | **Miyako (optional stretch)** | Lian → Iris → Astra | Not selectable in the current game. If REX MODE later makes her selectable, use the defaults and the same stub rules. Optional Sector 4 must be skippable if unfinished. With Miyako picked, the GDD's proposed final fight has five unpicked operators | Kaede, Mireille, Rhea, Noa, Vela (only if Miyako becomes pickable) |

Debug overrides are not part of the normal acceptance run. For any debug fallback, the spawned boss must still be an eligible girl who was not picked.

**Additional checks:**
- If Kaede, Rhea or Vela is unavailable and every later substitute is also a stub, the assigned girl still fights with the slot default's kit. A stub must have at least one readable white attack, player-accessible break and deathblow behavior, sector-correct health and posture, and the slot's reward. It must not leave the arena gate closed after defeat.
- Test a second-reserve debug case where Iris is picked, Rhea is unavailable and Noa is chosen: Noa fights with the Iris stub and grants acrobatics.
- If a fallback changes the boss, recalculate operators: all girls except the picked girl and the three actual bosses. For example, picking Lian and fighting Mireille makes Kaede, Rhea, Noa and Vela the operators.
- Run all eight normal picks with no unique substitute kits ready, then with one ready, then with all ready. Every run must reach the ending.
- Verify that the kidnapping, boss arena, gear-tear and final operators agree on the same saved lineup.
- Die and reload after enabling a new substitute kit: an existing run keeps its saved boss. Apply the new kit only if it belongs to that same girl and is applied before a new attempt; never change the girl's identity mid-run.
- If a model, portrait or audio clip is missing, use a capsule on the shared rig, a name card or silence with subtitles. Missing art must never block a transition.

## 4. Scrap-as-XP and level-up checks

Main path, without optional caches. MVP Sector 2 differs only in its intermediate values.

| Point | MVP cumulative XP/scrap | Target cumulative XP/scrap | Expected level at either listed total |
|---|---:|---:|---|
| Start | 0 | 0 | 1 |
| K1 cache | 30 | 30 | 1 |
| Sector 1 squads 1 / 2 / 3 | 64 / 100 / 138 | 64 / 100 / 138 | 2 / 2 / 3 |
| Boss slot 1 | 218 | 218 | 4 |
| Sector 2 squad 1 | 277 | 258 | MVP 4; Target 4 |
| Sector 2 squad 2 | 345 | 299 | 5 |
| Sector 2 squad 3 | — | 345 | 5 |
| Boss slot 2 | 445 | 445 | 6 |
| Sector 3 squads 1 / 2 / 3 | 490 / 554 / 607 | 490 / 554 / 607 | 6 / 7 / 7 |
| Boss slot 3 | 727 | 727 | 8 |
| Final approach squads 1 / 2 | 781 / 842 | 781 / 842 | 9 / 10 |
| Heptarch Engine and ending | 842 | 842 | 10 |

- [ ] Verify each `OnScrapIntake` credit: **1 scrap = 1 XP** in the single saved counter. Striker **8**, Gunner **10**, squad-clear bonus normally **10**, with the adjusted MVP bonuses in GDD §10.5.
- [ ] Boss rewards are **80 / 100 / 120**. The gear-tear intake itself, T0 training robot, Heptarch Engine and Sector 3 transition add no separate bonus. Confirm the former **191 XP** MVP transition award is absent.
- [ ] Optional caches add their listed amount once. The extra MVP squads remain removed, as decided by REX MODE.
- [ ] Death, repeated pickup, cleared-squad reload, skipped gear-tear and recovered gear-tear do not duplicate XP.
- [ ] Printer switching and refinements are free.

| Level | Threshold XP/scrap | Verify unlock below and at the threshold | Max HP / max posture |
|---:|---:|---|---:|
| 1 | 0 | Starter moves only | 100 / 100 |
| 2 | 60 | Dash strike | 110 / 105 |
| 3 | 135 | Light 4 | 120 / 110 |
| 4 | 210 | Charged heavy | 130 / 115 |
| 5 | 290 | Aerial lights and plunge, only if double jump is also unlocked | 140 / 120 |
| 6 | 440 | Riposte after a perfect parry | 150 / 125 |
| 7 | 550 | Reversed Tide cooldown 3.0 s | 160 / 130 |
| 8 | 720 | Reversed Tide 28 damage / 30 posture | 170 / 135 |
| 9 | 780 | +10% basic katana damage | 180 / 140 |
| 10 | 840 | +10% basic katana posture damage | 190 / 145 |

For each threshold, set XP in a development test to one below it, confirm the move is locked, then collect enough scrap to reach or pass it. Check the HUD XP bar and automatic unlock. Also collect a reward that crosses two thresholds and confirm both levels apply. At level 10, further scrap adds no new level. No level grants double jump or acrobatics.

## 5. Sign-off

- [ ] Default MVP run completes from title to ending and back to title.
- [ ] All eight picks complete, including runs with stub substitutes.
- [ ] Target run completes with full Sector 2 and **2 × 360 HP** for slot 2.
- [ ] Gating, scrap-as-XP and level-up checks pass.
- [ ] No console error, frozen input, incorrect time scale or missing scene blocks progress in the Windows build.
