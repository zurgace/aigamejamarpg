# 15-Minute Gameplay Floor Check — Default Route

*Written with Grok Bot, Jan 1, 2027. Log Grok Bot in AI_DISCLOSURE.md.*

**Build checked:** `claude-mode` at `1f6d8de` (`1f6d8dea927bc58dc90ba225f9740ad899697b32`, which lets the player finish Iris and Kaede). This is one commit newer than `ff1656e`; differences between the two are noted where they matter. A later commit, `1eaa523`, was fetched before writing and changes only audio, audio documentation and the AI disclosure. The gameplay files are therefore the same at that tip.

This is a **static review**. Unity was not run and no run was timed. Scenes are mostly empty cameras; levels, squads and bosses are built at runtime by `Assets/_Game/Scripts/Flow/FlowBootstrap.cs`, enabled scenes listed in `ProjectSettings/EditorBuildSettings.asset`.

## 1. Verdict

Official sources:
- [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."**
- [Rules](https://joinaigamejam.com/#/rules): **"The game must offer at least 15 minutes of gameplay."**

**Our own targets, not jam rules:** an internal floor of **30+ minutes** and a target of **45–60 minutes**.

**Yes, on estimates, for both player types, provided the player can finish the run.** The default route is estimated at **27.5 min for a skilled player with no deaths** and **44.3 min for a first-timer including deaths and retries**.

| Player | This check | Above 15 min | Against our own 30+ min floor | Against our own 45–60 min target |
|---|---:|---:|---|---|
| Skilled, no deaths | **27.5 min** | **+12.5 min** | 2.5 min short | 17.5 min below 45 |
| First-timer | **44.3 min** | **+29.3 min** | Clears by 14.3 min | 0.7 min below 45 |

- The skilled estimate can be **45%** shorter before it reaches 15 minutes. The first-timer estimate can be **66%** shorter.
- Even QA's latest published figures alone, **25.5 min skilled and 41.5 min first clear**, clear 15 minutes by 10.5 and 26.5 minutes. QA's older pre-Sector 2 figures, **20.5 and 33**, also clear it, by 5.5 and 18 minutes.
- **This verdict is conditional.** At `ff1656e`, Iris could not receive the deathblow prompt, which stopped the default run in Sector 2. `1f6d8de` fixes that in code. A separate likely blocker remains at the entrance to the Cradle Chamber (§5). Neither a blocked run nor a run that cannot reach the ending gives a clear finish.
- The FAQ does not say whether the intro pick, menus, cutscenes, death screens or retries count toward the 15 minutes, or whether a skilled speedrun is the measure. This is **unconfirmed; check Discord #submission-support**. As a conservative check, removing the entire intro and ending budgets and all boss intros, phase transitions, gear-tears and Astra's shrink still leaves about **25.5 min skilled** and **41.8 min first-timer**.

## 2. What is actually on the route

Default lineup: pick Rhea (G2), or any girl other than Lian, Iris or Astra. Fixed slots come from `Assets/_Game/Scripts/Flow/BossSlotResolver.cs` and `LineupRoller.cs`.

`Title` → `Opening` → `Tutorial` → `HomeBase_Printer` → `Sector1_Skybridge` → `Greybox_Arena` (Lian) → `Sector2_Foundry` (Iris and the exit traversal) → `Sector3_Approach` → `Sector3_Arena` (Astra) → `Cradle_Chamber` (final approach, then Heptarch) → `Ending` → `Title`.

The two placeholder scenes, `Sector3_Placeholder` and `Final_Placeholder`, are not in the build settings and are not on this route. Astra's gear-tear loads `Cradle_Chamber` directly (`Assets/_Game/Scripts/Flow/Sector3Flow.cs`). That chamber now contains the final approach, added in `154d610`, so the approach is **no longer skipped as a route segment**.

Run speed is 8 m/s and sprint speed 10.5 m/s (`Assets/_Game/Scripts/Data/MovementTuning.cs`). Robots use `Assets/_Game/Scripts/Enemies/EnemyContentFactory.cs`: Striker 40 HP / 8 scrap, Gunner 30 HP / 10 scrap, Lancer 50 HP / 10 scrap. No authored enemy data assets override them.

### Squads

Source: `Assets/_Game/Scripts/Enemies/SquadTrigger.cs` and the bootstrap files named below. Each triggered squad waits 0.8 s before spawning. At most two robots attack at once (`Enemies/SquadDirector.cs`).

| Area and placement | Squads | Robots | Robot HP | Locked until cleared? |
|---|---|---:|---:|---|
| Tutorial, `Greybox/TutorialBootstrap.cs` | 1 training Striker, no scrap | 1 | 40 | Exit at Z 78 requires a parry, a dodge and defeating the trainer |
| Sector 1, `Greybox/Sector1SkybridgeBootstrap.cs:115-129` | S1: 3 Strikers. S2: 2 Strikers + 1 Gunner. S3: 1 Striker + 2 Lancers | 9 | 370 | Yes, entry and exit barriers |
| Sector 2, `Greybox/Sector2FoundryBootstrap.cs:284-295` | S2_S1: 3 Strikers + 2 Gunners. S2_S2: 4 Strikers + 2 Gunners | 11 | 400 | **No barriers** |
| Sector 3, `Greybox/Sector3ApproachBootstrap.cs:144-164` | S3_S1: 3 Strikers + 1 Gunner. S3_S2: 3 Strikers + 3 Gunners. S3_S3: 4 Strikers + 1 Gunner | 15 | 550 | Yes, entry and exit barriers |
| Final approach, `Greybox/CradleChamberBootstrap.cs:136-152` | FINAL_S1: 3 Strikers + 2 Gunners. FINAL_S2: 2 Strikers + 3 Gunners | 10 | 350 | **No barriers**; triggers are 14 m wide on a 16 m floor |

Main-route robots after the tutorial: **45**, totaling **1,670 HP**. The removed extra S3_S4 squad is still defined but is not placed.

### Bosses

Bosses end each segment only by deathblow. Reaching 0 HP forces a posture break. A death resets the boss to its first phase. Each deathblow lasts 0.9 s (`Data/CombatTuning.cs`).

| Boss | HP | Posture | Intro and transitions | Notes |
|---|---|---|---|---|
| Lian | **2 × 300 = 600** | 100 / 100 | Intro 5.33 s; retry intro 2.67 s, skippable; transition 2.67 s | Combo, dash charge, red low sweep, phase 2 thrust flurry and leaping cut. Red low sweep is **48 frames = 0.80 s**. Neutral gaps 0.8 s / 0.5 s |
| Iris | **2 × 280 = 560** | 120 / 120 | Intro 2.67 s, repeated on retry; transition 1.2 s | Boomerang 0.80 s, cartwheel 0.60/1.10/1.60 s, dive and wall kick 1.00 s, phase 2 ring trap 1.20 s. Recovery 1.10–1.30 s |
| Astra | **3 × 320 = 960** | 100 / 140 / 160 | Intro 6.4 s; retry intro 3.2 s, skippable; two transitions of 6.4 s; shrink 1.2 s | Grows to 4× and then 7.5×; slow-motion giant-punch parry. Attack startups 0.80–1.20 s. The transition timer ends at the configured 6.4 s |
| Heptarch Engine | **3 × 360 = 1,080** | 150 / 150 / 150 | Intro 6.86 s; retry intro 3.43 s; two transitions of 6.86 s | Blades, laser, charge and punch. Blade parries now add 18 posture, or 27 for a perfect parry (`154d610`) |

Total boss HP: **3,200**, across **10 deathblows**. Sources: `Assets/_Game/Resources/Boss/Sector1.asset`, `Sector2.asset`, `Sector3.asset`, `DuelistArchetype.asset`, `TitanModule.asset`; `Assets/_Game/Scripts/Bosses/DuelistBossController.cs`, `IrisBossController.cs`, `ConductorBossController.cs`, `HeptarchBossController.cs`; `Greybox/CradleChamberBootstrap.cs:207-219`.

## 3. Comparison with QA

All QA figures are untimed estimates from `docs/qa/unity-skeleton-review.md` in the repo.

- **Re-review 10, line 750:** before Sector 2, about **20.5 min skilled** and **33 min first clear**, with a per-segment table.
- **Re-review 21, line 1315:** Sector 2 added **+5.5 skilled / +9.0 first clear**. Sector 3 changed by **−0.3 / −0.5** after removing S3_S4 and replacing lifts. QA reported **about 25.5 skilled / about 41.5 first clear**. The skilled arithmetic is 20.5 + 5.5 − 0.3 = **25.7**; QA does not explain this 0.2 min difference. I keep QA's reported total when quoting QA and use the segment sums below, with that difference shown.
- **Re-review 22, line 1409:** unchanged at `9490059`.

Since `9490059`, two changes affect length:
1. **Sector 3 squads grew** in `d5d180c`, from 10 robots / 370 HP to 15 robots / 550 HP.
2. **The final approach was added** in `154d610`: two squads, 10 robots / 350 HP, and a printer.

QA has no figures for either change. The additions below are **design estimates made for this check**, not QA numbers.

- **Sector 3 addition: +0.5 skilled / +0.8 first-timer.** Five added robots are one third of the current 15. `sector3-encounters-spec.md` targets 180 s for the three Sector 3 fights; one third is 60 s. I used a slightly lower allowance of 48 s for a first-timer, because the existing squads already include their setup, and 30 s for a skilled player.
- **Final approach: +1.3 skilled / +2.0 first-timer.** GDD §11 plans 2.5 min for a first run and 1.5 min for a fast run. The built corridor is only 57.5 m from spawn to the fight trigger: about 7 s running or 5.5 s sprinting. The two five-robot fights are estimated at about 1.8 min for a first-timer and 1.1 min for a skilled player, plus walking and the printer.

## 4. Per-segment time, content, unlocks and story

### Timing

The main totals **already include** the cinematics and, for the first-timer, deaths and retries. The separate columns show those amounts where they are known; they are **not added again**. QA says its first clear includes learning and a few deaths in each boss and the descent, and gives Lian "one or two deaths on a first clear". QA does not give death counts or retry minutes for the other segments, so this table does not invent per-segment death minutes.

QA gives Sector 2 only as one combined +5.5 / +9.0. The split here allocates that time using the GDD MVP Sector 2 budgets: 4.5 min for traversal, two squads and printer, and 4.0 min for the boss. That split is mine.

| Segment | QA skilled | QA first clear | **Current skilled** | **Current first-timer** | Scripted scenes included in both (s) | Deaths and retries |
|---|---:|---:|---:|---:|---:|---|
| Title, hair colour, **pick 1 of 8**, sweet scene, kidnapping | 0.5 | 1.0 | **0.5** | **1.0** | 27.0 | None |
| T0 tutorial | 1.0 | 2.5 | **1.0** | **2.5** | 0 | Retry at tutorial checkpoint; included in QA totals |
| Home-base printer | 0.5 | 1.0 | **0.5** | **1.0** | 0 | None expected |
| Sector 1 Skybridge, 3 squads, printer | 3.5 | 5.5 | **3.5** | **5.5** | 0 | Falls cost 10% max HP; deaths return to the last checkpoint |
| Lian, including gear-tear | 3.0 | 4.5 | **3.0** | **4.5** | 11.0 | QA: one or two first-clear deaths; boss restarts at phase 1 |
| Sector 2 traversal, 2 squads, printers, post-boss exit | 2.9 * | 4.8 * | **2.9** | **4.8** | 0 | Learning double jump, wall jumps and self-catch; included in QA totals |
| Iris, including gear-tear | 2.6 * | 4.2 * | **2.6** | **4.2** | 6.9 | Restarts at phase 1; count not given by QA |
| Sector 3 Crown Spire, 3 squads, printer | 3.2 | 5.5 | **3.7** | **6.3** | 0 | QA includes deaths in the descent; count not given |
| Astra, including gear-tear | 4.0 | 6.0 | **4.0** | **6.0** | 23.4 | QA mentions retries; restarts at phase 1 |
| Final approach, 2 squads, printer | Not estimated | Not estimated | **1.3** | **2.0** | 0 | Checkpoints between squads; no separate death time added |
| Heptarch Engine | 4.0 | 6.0 | **4.0** | **6.0** | 20.5 | Retry walks in from the vestibule; boss restarts at phase 1 |
| Ending beat and credits card | 0.5 | 0.5 | **0.5** | **0.5** | 18.0 | None |
| **Sum** | **25.7** (QA reported **25.5**) | **41.5** | **27.5** | **44.3** | **106.8 s (1.78 min)** | |

* My allocation of QA's combined Sector 2 estimate. Sector 3 QA values are the original 3.5 / 6.0 plus QA's −0.3 / −0.5.

A **first-timer who happens to die zero times** would be somewhat shorter than 44.3 min; the amount cannot be calculated from QA's data. A skilled player with extra deaths would take longer than 27.5 min.

### Cinematics and the intro pick

| Beat | Implemented timing | Included in main table? |
|---|---|---|
| Title and hair colour | Player-paced; hair colour is the only customization | Yes, inside the intro row |
| Pick 1 of 8 | Player-paced. Eight name-and-style choices, then Confirm (`Flow/FlowScene.cs:229-273`) | Yes |
| Sweet scene and kidnapping | **5 s + 22 s = 27 s**. The kidnapping shows only the first two bosses, Lian and Iris on the default route (`Greybox/PairingLoungeBootstrap.cs`). GDD designs 4 s arrival + 5 s + 26 s; the arrival is not implemented | Yes |
| Kidnapping card | Player-paced Continue button | Yes |
| Gear-tears after Lian, Iris and Astra | **3 × 2.5 s = 7.5 s**, plus **3 × 0.5 s** camera blend = **9.0 s**. The first view cannot be skipped (`Flow/GearTearSequence.cs`). Heptarch has no gear-tear | Yes |
| Boss intros, phase transitions and Astra shrink | Lian 5.33 + 2.67; Iris 2.67 + 1.2; Astra 6.4 + 6.4 + 6.4 + 1.2; Heptarch 3 × 6.86; together **52.8 s** | Yes |
| Ten boss deathblows | **10 × 0.9 s = 9.0 s**, separate from the scripted-scene column | Yes, inside combat |
| Ending | **18 s** reunion and mask slip (`Flow/EndingBeat.cs`), then the credits card until the player returns to title | Yes |

The main estimates follow QA's assumption that the cutscene is watched. QA's 30 s skilled intro leaves only about 3 s outside the 27 s cutscene for the pick and cards, so that row is probably too short; any extra time would only increase the margin.

**Skipping case:** the opening can be skipped immediately, even on a first view. If a skilled player skips the whole 27 s opening and takes an assumed 10 s for hair colour, the pick and the card, the intro is about 10 s, saving about **0.33 min**. Removing the entire 0.5 min intro budget and the entire 0.5 min ending budget would leave **26.5 min**, still well above 15.

### Death and retry behavior

- The death card appears and accepts Retry after **0.5 s**; the rest depends on the player (`Flow/DeathScreen.cs`). Retry returns the player to the checkpoint with full vitals and 1.0 s of protection (`Player/ThirdPersonPlayerController.cs:538-591`).
- A boss death resets that boss to phase 1. Retry intros: Lian 2.67 s, Iris 2.67 s, Astra 3.2 s, Heptarch 3.43 s. Time spent in the failed attempt is the main cost of a death.
- Cleared squads stay cleared. An uncleared squad restarts, but robots already killed in that director stay dead and do not pay scrap again (`Enemies/SquadTrigger.cs`, `SquadDirector.cs`, `Flow/RunState.cs:298-305`).
- **Sector 1 has checkpoints only at Z 2 and Z 626** (`Greybox/Sector1SkybridgeBootstrap.cs:99-100`). A fall or death between them sends the player back to the start. Cleared squads remain cleared, but the player must cross that ground again. This can add time for a first-timer without adding new content.

### What each player sees

Both players follow the same linear route and see the same required story beats. The differences are pace, reading, optional caches and retries.

| Segment | Skilled player | First-timer | Unlocks and story in the build |
|---|---|---|---|
| Intro | Confirms a known pick quickly; may skip the opening on a replay | Reads the eight choices and watches the kidnapping | Lock-in of one of eight girls and the fixed boss lineup. The chosen girl says "Come back to me." The other seven surround her; Lian and Iris give their kidnapping lines; a drone takes her below; the katana drops |
| T0 and home base | Passes the parry, dodge and deathblow lessons, collects the cache and leaves | Repeats the lessons, tries the controls and inspects the printer | Level 1 starter kit: run, single jump, air dash, three light attacks, heavy, quick draw, dodge, parry and deathblow. Home cache: **30 XP**, level 1. The printer cannot print yet because refinements need a defeated boss |
| Sector 1 | Sprints the 648 m causeway over moving platforms, traffic and tunnels; may skip both caches | Learns timing on moving platforms and traffic; more likely to take the O1 (30) and O2 (35) caches | Level 2 at 60 XP and level 3 at 135 XP. Ends at **138 XP, level 3**. No story message is added here |
| Lian | Parries consistently and may break posture before removing all HP | Learns the white/red attacks; may die once or twice | Lian challenges the hero and, on defeat, says to ask the chosen girl how she knew he would win. Gear-tear leaves her clothed in the plug suit. **Double jump**, 80 XP → **218 XP, level 4**. Signature `CommandSweep` is recorded |
| Sector 2 | Crosses G1, clears two squads, then chains G2 wall jumps and the dive | Practises each new traversal move from the on-screen hints; more likely to visit the optional cache (30) | Two printers. **277 XP** after the first squad and **345 XP, level 5** after the second. Exit to Sector 3 requires the post-boss dive |
| Iris | Uses the longer recovery windows; can finish either phase by posture break | May miss warnings because the HUD does not show Iris's telegraphs or health | Iris gear-tear. **Wall run, wall jump and cliff dive with self-catch**; `WheelstepRhythm` is recorded. 100 XP → **445 XP, level 6** |
| Sector 3 | Takes the direct descent and uses acrobatics immediately | Learns the dive entry, energy rings and wall-run gate; may fall | Second squad reaches **554 XP, level 7**: quick-draw cooldown drops from 4 s to 3 s. Ends at **607 XP, level 7** |
| Astra | Reads Titan attacks and parries the giant punch | Sees the two growth transformations; may miss the giant-punch parry | Astra says the Titan Core answers to whoever guards the spire. Shrink and gear-tear, 120 XP → **727 XP, level 8**: quick draw rises to 28 damage / 30 posture |
| Final approach | Clears or bypasses the two squads and walks to the chamber | Follows the corridor, fights both squads and uses the final printer | Both squads give 115 XP → **842 XP, level 10** |
| Heptarch | Uses parries on the blades; three deathblows | Faces a fourth boss after three sectors; retries are likely to add time | Four operators appear as cylinder holograms around the engine. No gear-tear after this fight. |
| Ending | May leave the credits card immediately | Watches the reunion and reads the card | Reunion with the chosen girl, red light, mask slip: "Now nobody else gets to choose. Not them. Not you." Credits card returns to title |

XP above is the main path with every squad cleared and no optional caches. Thresholds are in `Flow/RunState.cs:316`. Each level also adds 10 max HP and 5 max posture (`Player/PlayerVitals.cs`). Printers are placed in the home base, Sector 1 before Lian, Sector 2 before and after Iris, Sector 3 before Astra, and the final approach. Each sector boss grants a refinement; printing takes 2 s and does not spend scrap (`Flow/PrinterStation.cs`, `Flow/UpgradeApplier.cs`).

### Other picks

- Picking **Lian** gives **Kaede** in Sector 1, 2 × 300 HP. Picking **Iris** gives **Rhea**, who reuses Iris's fight. Picking **Astra** gives **Vela**, who uses `ConductorBossController`, the same controller and content as Astra.
- **Noa** and **Mireille** are third in their slot chains, so a normal single pick does not reach them. If Mireille is assigned another way, `Greybox/GreyboxArenaBootstrap.cs:289-310` spawns Lian, because only Kaede has a separate branch.
- The shared health values mean these variants should take roughly the same time. QA has no separate timing for them.

## 5. Thin spots

### Time against our own design budgets

The comparison is first-timer against the GDD §11 **MVP first-run** plan. GDD groups each sector's printer with that sector, so this table combines routes and bosses.

| Group | GDD MVP first-run plan | Current first-timer | Difference | Current skilled |
|---|---:|---:|---:|---:|
| Intro, tutorial and home base | 7.0 | 4.5 | **−2.5** | 2.0 |
| Sector 1 + Lian | 11.5 | 10.0 | **−1.5** | 6.5 |
| Sector 2 + Iris | 8.5 | 9.0 | +0.5 | 5.5 |
| Sector 3 + Astra | 13.0 | 12.3 | **−0.7** | 7.7 |
| Final approach | 2.5 | 2.0 | **−0.5** | 1.3 |
| Heptarch Engine | 6.0 | 6.0 | 0.0 | 4.0 |
| Ending | 2.5 | 0.5 | **−2.0** | 0.5 |
| **Total** | **51.0** | **44.3** | **−6.7** | **27.5** |

QA's Sector 2 estimate is slightly above its design budget, so Sector 2 is not short by this measure, although it still has only two squads. Individual bosses are shorter than their GDD budgets: Lian 4.5 vs 5.5 and Astra 6.0 vs 6.5. Iris at about 4.2 meets her MVP budget of 4.0 but is below her Target budget of 5.5.

GDD §11 plans a fast MVP run of 32 min; the current skilled estimate of 27.5 min is 4.5 min shorter.

### Problems in priority order

1. **Likely blocker: the Cradle Chamber entrance still has a collider.** `Greybox/GreyboxPlay.cs:129-141` builds a complete ring of 8 m walls. `Greybox/CradleChamberBootstrap.cs:102-113` only disables the renderer of wall 12, at Z −20. I found no code that disables that wall's collider. The approach stops before it, and the Heptarch fight starts only when the player reaches Z ≥ −18.5. Boss retries respawn at Z −22, outside the same wall. Verify in Play Mode first; if confirmed, disable the collider on wall 12.
2. **Iris and Kaede have no HUD health bar or visual telegraph.** `UI/CombatHud.cs` draws only the dummy, Lian, Astra and Heptarch. Iris sets telegraph states and raises the attack-start event used by audio, but I found no visual display of her white/red warnings. Kaede has some ground and rear cues. This is painful for first-timers and affects the default route at Iris.
3. **Level-ups give fewer moves than designed.** The build applies level-based HP and posture, plus the level 7 and 8 quick-draw upgrades (`Player/KatanaCombatController.cs:345-357`). I found no implementation of dash strike, Light 4, charged heavy, aerial attacks, riposte, or the level 9 and 10 basic damage and posture bonuses. Stolen signature abilities, including Iris's capoeira kicks, are only stored in `RunState.SignatureAbility`; the traversal unlocks themselves do work. The combat therefore stays similar across the later sectors.
4. **Sector 2 and final-approach squads can be bypassed.** Neither bootstrap calls `SetBarriers`. The final approach triggers are narrower than the corridor. Bypassing both areas removes 21 robots' worth of combat and can put the player into Heptarch below level 10.
5. **Short, repetitive corridors.** Sector 1 starts with **350 m before the first squad**, about 44 s of running before jumps and waits. Sector 2 is the shortened MVP route without its third squad. Sector 3's former S4 deck is an empty walk, as designed. The final approach is a flat grey corridor with ordinary Strikers and Gunners rather than elite squads. Sector 1 robots have low HP; `sector1-encounters-spec.md` §4 warns that squad fights may end well under their 45–55 s targets.
6. **Story between the opening and ending is thin.** The kidnapped girl's foreshadowing comm messages and between-sector operator messages were not found. The kidnapping presents only two bosses. Astra and Heptarch are capsule greyboxes; Heptarch operators are cylinders. The ending uses shared lines and a capsule for the chosen girl, followed by a credits card reading "Greybox flow skeleton".
7. **Incorrect text at the start.** The pick screen says the other rivals are "drawn from the seed" (`Flow/FlowScene.cs:233`). The kidnapping card always says "Sector 1 fight: Lian" and omits Sector 2. If the player picked Lian, it incorrectly says the Sector 1 fight is still Lian (`Flow/FlowScene.cs:282-292`). The Heptarch HUD also appears during the final approach because `CombatHud.cs` only checks whether the engine is alive.
8. **Substitute content.** Rhea and Noa reuse Iris; Vela uses Astra's controller. These affect only alternate picks or debug lineups.
9. **Animation coverage.** `docs/design/animation-clip-list.md` counts 271 clips, with only the hero idle already in Unity at its check. This affects presentation more directly than run length.

### Earlier issues now fixed in code

- **Iris and Kaede deathblows and parries:** still broken at `ff1656e`; fixed at `1f6d8de`. `Player/KatanaCombatController.cs` now scans all `IDeathblowTarget` objects, and both bosses subscribe to parry events.
- **Final approach:** added in `154d610`, before `ff1656e`. With both squads cleared, the player reaches Heptarch at level 10.
- **Heptarch blade parries:** fixed in `154d610`.
- **Lian's red sweep:** now 0.80 s in `Resources/Boss/DuelistArchetype.asset`.

## 6. Cheap fixes

**Do first, because the run depends on them:** disable the Cradle Chamber entrance collider and test the full route from title to ending; add Iris and Kaede to the existing HUD; correct the intro card. These are roughly 0.25–0.5 h each and mainly protect completion and readability.

Then rank optional time additions by estimated skilled minutes per hour. **All gains and effort figures below are my proposals for this check, not QA measurements.** They assume normal players who fight the squads. Ask Peter before changing HP values he already approved. Keep XP awards unchanged so the main path still ends at 842.

| Rank | Fix | Skilled gain (min) | First-timer gain (min) | Effort (h) | Skilled min/h |
|---:|---|---:|---:|---:|---:|
| 1 | Add one existing Striker or Gunner to a later wave in each of several squads: one to S1 third squad, both Sector 2 squads, all three Sector 3 squads and both final squads (8 robots). Rebalance drops so total XP stays the same | +1.0 | +1.5 | 0.5 | 2.0 |
| 2 | Raise squad robot HP and posture by **25%**, keeping the first Sector 1 squad unchanged for learning. The Sector 1 spec proposes a larger 1.5× HP / 1.25× posture test if fights are under 30 s | +0.8 | +1.3 | 0.5 | 1.6 |
| 3 | Raise boss HP **and posture** by 15% through sector data, with Heptarch values in `CradleChamberBootstrap.cs`. Raising both matters because skilled players can finish through posture breaks | +1.2 | +1.8 | 0.75 | 1.6 |
| 4 | Add barriers and full-width triggers to the four Sector 2 and final-approach squads, copying `Sector1SkybridgeBootstrap.PlaceSquads`. Make triggers tall enough for airborne players | Up to about +2.4 protected only if the player would have bypassed them; +0 for players who already fight | Same, smaller share likely | 0.5 | Depends on bypass |
| 5 | Add the planned Target Sector 2 third squad on an existing or extended deck, using Strikers and Gunners in MVP, and redistribute Sector 2 XP | +0.6 | +0.9 | 1.5 | 0.4 |
| 6 | Turn the flat final approach into a short acrobatics section by reusing Sector 3 wall-run walls and a dive gap | +0.3 | +0.6 | 1.5 | 0.2 |

Lower time priorities that improve the run:
- Move one Sector 1 squad earlier, or add an early tutorial-style encounter, to shorten the 350 m opening stretch. Moving a squad adds no total time.
- Add Sector 1 checkpoints before the first squad and after the third squad. This **reduces** frustrating backtracking rather than adding content.
- Show the existing comm-message lines from GDD §6.2 as subtitles during Sector 2 and Sector 3 traversal. This adds story without requiring the player to stop.
- Add the third boss to the kidnapping and correct the lineup card by reading the saved lineup.
- Implement the missing level-up moves in sequence, starting with Light 4 and dash strike. This improves variety more than length.

Fixes 1–3 together would add roughly **3.0 min skilled and 4.6 min first-timer**, for about **30.5 and 48.9 min**, if their effects are treated as additive. Combining extra robots with higher health increases the effect further, so apply one change at a time and measure. GDD §11 says that if playtests fall under our internal 30 minutes, the preferred larger addition is the stretch Sector 4 (about 8 min) rather than padding.

## 7. How to confirm

Time one skilled run and one first-time run on the same commit, from starting a new game to the ending card. Record each segment in §4 separately, plus deaths, time on the death card, skipped scenes and bypassed squads. Repeat with the opening skipped for the fastest normal case. If the skilled timed run is under 15 minutes, or close to it, apply the fixes above and retest.

## 8. Sources

Unity and repo QA files at `1f6d8de`, compared with `ff1656e` and `9490059`:
- `ProjectSettings/EditorBuildSettings.asset`; `Assets/_Game/Scenes/`
- `Assets/_Game/Scripts/Flow/`: `FlowBootstrap.cs`, `GameFlow.cs`, `FlowScene.cs`, `Sector1Flow.cs`, `Sector2Flow.cs`, `Sector3Flow.cs`, `GearTearSequence.cs`, `EndingBeat.cs`, `DeathScreen.cs`, `RunState.cs`, `BossSlotResolver.cs`, `LineupRoller.cs`, `PrinterStation.cs`, `UpgradeApplier.cs`
- `Assets/_Game/Scripts/Greybox/`: all route bootstraps, `GreyboxPlay.cs`, `BossGate.cs`, `RunCheckpoint.cs`
- `Assets/_Game/Scripts/Enemies/`: `SquadTrigger.cs`, `SquadDirector.cs`, `EnemyContentFactory.cs`, `SquadRobot.cs`
- `Assets/_Game/Scripts/Bosses/`; `Assets/_Game/Resources/Boss/`; `Assets/_Game/Scripts/Player/KatanaCombatController.cs`, `ThirdPersonPlayerController.cs`, `PlayerVitals.cs`; `Assets/_Game/Scripts/UI/CombatHud.cs`
- `docs/qa/unity-skeleton-review.md`; `docs/qa/faq-sources-2027-01-01/faq-2027-01-01.md` and `rules-2027-01-01.md`

Design documents in `docs/design/`:
- `GDD.md` v0.6.7, §6.2, §10.5, §11
- `schedule-check.md`: development effort and scope; it contains no playtime estimates
- `sector1-encounters-spec.md`, `sector2-encounters-spec.md`, `sector3-encounters-spec.md`, `sector1-greybox-spec.md`
- `integration-checklist.md`, `cinematic-spec.md`, `animation-clip-list.md`
