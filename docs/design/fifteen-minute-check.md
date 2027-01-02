# 15-Minute Gameplay Floor Check — Default Route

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
> - **Route:** the route without Sector 4 is now the only route. The intro is **pick 1 of 8**.
> - **Current estimates (skilled / first-timer, min), v0.7.8:** MVP **33.3 / 54.4**, Target **33.3 / 54.3**, including `FINAL_P1` and `FINAL_P2`, plus about +0.1 / +0.3 if players stop for Miyako's voiced rest lines. Static estimates, not timed runs.
> - Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** Both builds clear it by about 18 min (skilled) and 39 min (first-timer), with a clear start (title and pick) and finish (ending).
> - The **30+ minute** floor and **45–60 minute** target are our own, not jam rules. Skilled runs clear 30 by about 3.3 min. The two final-approach squads are part of every run.
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

*Written with Grok Bot, Jan 1, 2027. Log Grok Bot in AI_DISCLOSURE.md.*

**Squad and run-time update:** squad configurations and placements were rechecked read-only on `claude-mode` at **`ee93c44`**. The totals now include the squad locks and eight additional robots from **`e7719e4`** (§3). Other observations in this document remain from the original check unless stated otherwise.

**Original build checked:** `claude-mode` at `1f6d8de` (`1f6d8dea927bc58dc90ba225f9740ad899697b32`, which lets the player finish Iris and Kaede). This is one commit newer than `ff1656e`; differences between the two are noted where they matter. A later commit, `1eaa523`, was fetched before writing and changes only audio, audio documentation and the AI disclosure. The gameplay files are therefore the same at that tip.

This is a **static review**. Unity was not run and no run was timed. Scenes are mostly empty cameras; levels, squads and bosses are built at runtime by `Assets/_Game/Scripts/Flow/FlowBootstrap.cs`, enabled scenes listed in `ProjectSettings/EditorBuildSettings.asset`.

## 1. Verdict

Official sources:
- [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."**
- [Rules](https://joinaigamejam.com/#/rules): **"The game must offer at least 15 minutes of gameplay."**

**Our own targets, not jam rules:** an internal floor of **30+ minutes** and a target of **45–60 minutes**.

**Yes, on estimates, for both player types and both routes, provided the player can finish the run.** With Sector 4 and Miyako fought, the run is estimated at **33.7 min for a skilled player with no deaths** and **53.9 min for a first-timer including deaths and retries**. When Miyako is picked, Sector 4 is skipped: **28.3 min skilled** and **45.6 min first-timer**. The segment tables below describe the route without Sector 4, which is the Miyako-picked route; Sector 4 adds **5.4 / 8.3 min** (`sector4-miyako-stretch-spec.md` §6).

| Route and player | This check | Above 15 min | Against our own 30+ min floor | Against our own 45–60 min target |
|---|---:|---:|---|---|
| Miyako fought: skilled, no deaths | **33.7 min** | **+18.7 min** | Clears by 3.7 min | 11.3 min below 45 |
| Miyako fought: first-timer | **53.9 min** | **+38.9 min** | Clears by 23.9 min | Inside the target |
| Miyako picked: skilled, no deaths | **28.3 min** | **+13.3 min** | 1.7 min short | 16.7 min below 45 |
| Miyako picked: first-timer | **45.6 min** | **+30.6 min** | Clears by 15.6 min | Inside the target |

**Adopted in v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** two squads at the start of the final approach, `FINAL_P1` and `FINAL_P2` (18 robots, no XP or scrap), for **every pick** in MVP and Target. They add **2.0 min skilled / 3.2 min first-timer**, for MVP **33.3 / 54.4** and Target **33.3 / 54.3**, still ending at 842 XP/scrap and level 10 (GDD §9.3). Earlier baseline tables in this check do not include them; add the time once when comparing.

- On the shorter Miyako-picked route, the skilled estimate can be **47%** shorter before it reaches 15 minutes. The first-timer estimate can be **67%** shorter.
- Even QA's earlier published figures alone, **25.5 min skilled and 41.5 min first clear**, clear 15 minutes by 10.5 and 26.5 minutes. QA's older pre-Sector 2 figures, **20.5 and 33**, also clear it, by 5.5 and 18 minutes.
- **This verdict is conditional.** At `ff1656e`, Iris could not receive the deathblow prompt, which stopped the default run in Sector 2. `1f6d8de` fixes that in code. A separate likely blocker remains at the entrance to the Cradle Chamber (§5). Neither a blocked run nor a run that cannot reach the ending gives a clear finish.
- The FAQ does not say whether the intro pick, menus, cutscenes, death screens or retries count toward the 15 minutes, or whether a skilled speedrun is the measure. This is **unconfirmed; check Discord #submission-support**. As a conservative check, removing the entire intro and ending budgets and all boss intros, phase transitions, gear-tears and Astra's shrink still leaves about **26.3 min skilled** and **43.1 min first-timer** on the route without Sector 4.

## 2. What is actually on the route

Default lineup: pick Rhea (G2), or any girl other than Lian, Iris or Astra. Fixed slots come from `Assets/_Game/Scripts/Flow/BossSlotResolver.cs` and `LineupRoller.cs`.

With Sector 4 (approved Jan 1, 2027), a main-girl pick goes from the Sector 3 exit through **`Sector4_LanternWard`** and the drop shaft to the final approach. Picking Miyako skips Sector 4. At `ee93c44`, `RunState` enables Sector 4 for every pick except Miyako.

Original route checked:
`Title` → `Opening` → `Tutorial` → `HomeBase_Printer` → `Sector1_Skybridge` → `Greybox_Arena` (Lian) → `Sector2_Foundry` (Iris and the exit traversal) → `Sector3_Approach` → `Sector3_Arena` (Astra) → `Cradle_Chamber` (final approach, then Heptarch) → `Ending` → `Title`.

The two placeholder scenes, `Sector3_Placeholder` and `Final_Placeholder`, are not in the build settings and are not on this route. Astra's gear-tear loads `Cradle_Chamber` directly (`Assets/_Game/Scripts/Flow/Sector3Flow.cs`). That chamber now contains the final approach, added in `154d610`, so the approach is **no longer skipped as a route segment**.

Run speed is 8 m/s and sprint speed 10.5 m/s (`Assets/_Game/Scripts/Data/MovementTuning.cs`). Robots use `Assets/_Game/Scripts/Enemies/EnemyContentFactory.cs`: Striker 40 HP / 8 scrap, Gunner 30 HP / 10 scrap, Lancer 50 HP / 10 scrap. No authored enemy data assets override them.

### Squads

Source at **`ee93c44`**: `Assets/_Game/Scripts/Enemies/SquadTrigger.cs` and the bootstrap files named below. Each triggered squad waits 0.8 s before spawning; each robot then spends 48 frames (0.8 s) spawning. At most two robots attack at once (`Enemies/SquadDirector.cs`).

| Area and placement | Squads | Robots | Robot HP | Locked until cleared? |
|---|---|---:|---:|---|
| Tutorial, `Greybox/TutorialBootstrap.cs` | 1 training Striker, no scrap | 1 | 40 | Exit at Z 78 requires a parry, a dodge and defeating the trainer |
| Sector 1, `Greybox/Sector1SkybridgeBootstrap.cs` | S1: 3 Strikers. S2: 2 Strikers + 1 Gunner. S3: 2 Strikers + 2 Lancers | 10 | 410 | Yes, entry and exit barriers |
| Sector 2, `Greybox/Sector2FoundryBootstrap.cs:311-325` | S2_S1: 4 Strikers + 2 Gunners. S2_S2: 5 Strikers + 2 Gunners | 13 | 480 | Yes, since `e7719e4`; full-width triggers, 12 m tall |
| Sector 3, `Greybox/Sector3ApproachBootstrap.cs` | S3_S1: 4 Strikers + 1 Gunner. S3_S2: 4 Strikers + 3 Gunners. S3_S3: 5 Strikers + 1 Gunner | 18 | 670 | Yes, entry and exit barriers |
| Sector 4, `Greybox/Sector4LanternWardBootstrap.cs`; skipped when Miyako is picked | S4_S1: 4 Strikers + 2 Gunners. S4_S2: 3 Strikers + 2 Gunners. S4_S3: 5 Strikers + 2 Gunners | 15 | 580 | Yes, entry and exit barriers |
| Final approach, `Greybox/CradleChamberBootstrap.cs:144-159` | FINAL_S1: 4 Strikers + 2 Gunners. FINAL_S2: 3 Strikers + 3 Gunners | 12 | 430 | Yes, since `e7719e4`; full-width triggers, 12 m tall |

Main-route robots after the tutorial, excluding Sector 4: **53**, totaling **1,990 HP**. The original check had **45**, totaling **1,670 HP**. Sector 4 adds **15 robots / 580 HP**, for **68 robots / 2,570 HP**. The removed extra S3_S4 squad is still defined but is not placed.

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

Between `9490059` and the original check, two changes affected length:
1. **Sector 3 squads grew** in `d5d180c`, from 10 robots / 370 HP to 15 robots / 550 HP.
2. **The final approach was added** in `154d610`: two squads, 10 robots / 350 HP, and a printer.

QA has no figures for either change. The additions below are **design estimates made for this check**, not QA numbers.

- **Sector 3 addition: +0.5 skilled / +0.8 first-timer.** Five added robots were one third of the 15 at that time. `sector3-encounters-spec.md` targets 180 s for the three Sector 3 fights; one third is 60 s. I used a slightly lower allowance of 48 s for a first-timer, because the existing squads already include their setup, and 30 s for a skilled player.
- **Final approach: +1.3 skilled / +2.0 first-timer.** GDD §11 plans 2.5 min for a first run and 1.5 min for a fast run. The built corridor is only 57.5 m from spawn to the fight trigger: about 7 s running or 5.5 s sprinting. The two five-robot fights are estimated at about 1.8 min for a first-timer and 1.1 min for a skilled player, plus walking and the printer.

### Squad locks and additional robots at `ee93c44`

Commit **`e7719e4`** added one **40 HP Striker** to each of eight squads and locked the four Sector 2 and final-approach squads. The same eight additions are present at **`ee93c44`** in `Assets/_Game/Scripts/Enemies/SquadTrigger.cs`. Strikers still have 40 HP and drop 8 scrap (`Enemies/EnemyContentFactory.cs`); reduced clear bonuses keep XP unchanged.

| Area | Squads receiving one Striker | Added robots / HP | Wave behavior | Skilled seconds | First-timer seconds |
|---|---|---|---|---:|---:|
| Sector 1 | Third squad, `BuildS3` | 1 / 40 | Joins the later wave after the first death | 6 | 9.6 |
| Sector 2 | S2_S1, S2_S2 | 2 / 80 | S2_S1: after the first death. S2_S2: after wave 1 is cleared | 12 | 19.2 |
| Sector 3 | S3_S1, S3_S2, S3_S3 | 3 / 120 | S3_S1 and S3_S3: after the first death. S3_S2: after wave 1 is cleared | 18 | 28.8 |
| Final approach | FINAL_S1, FINAL_S2 | 2 / 80 | Each is a new, separate second wave that starts after wave 1 is cleared | 12 | 19.2 |
| **Total** | | **8 / 320** | | **48 = 0.8 min** | **76.8 = 1.3 min** |

The rate comes from the earlier Sector 3 estimate above: five added robots took 30 s for a skilled player and 48 s for a first-timer, or **6.0 s and 9.6 s per robot**. That allowance includes moving between targets and defending; it also covers the 0.8 s spawn period of the two new final waves, so no separate spawn time is added. Six of the robots join an existing later wave; only the two final-approach robots create a new wave. No new initial squad trigger is added.

**Result: +0.8 min skilled and +1.3 min first-timer**, replacing the earlier rough guess of +1.0 / +1.5. This is a design estimate, not a timed run. QA re-review 25 gave a lower untimed estimate of about **+0.5 / +1.0** (`docs/qa/unity-skeleton-review.md`, line 1699).

**Barriers:** both the original estimates and QA's first estimate assume that the player fights every squad. The barriers therefore add **0 min** to the main totals. They enforce that assumption for players who previously bypassed those squads. A skilled player who bypassed all four squads would now also fight their original 21 robots / 750 HP, about **2.4 min**, in addition to the added robots.

The same commit added two Sector 1 checkpoints, at Z 340 and Z 510. They can shorten a first-timer's walk back after a death or fall. No timed data supports a specific reduction, so nothing is subtracted.

## 4. Per-segment time, content, unlocks and story

### Timing

The main totals **already include** the cinematics and, for the first-timer, deaths and retries. The separate columns show those amounts where they are known; they are **not added again**. QA says its first clear includes learning and a few deaths in each boss and the descent, and gives Lian "one or two deaths on a first clear". QA does not give death counts or retry minutes for the other segments, so this table does not invent per-segment death minutes.

QA gives Sector 2 only as one combined +5.5 / +9.0. The split here allocates that time using the GDD MVP Sector 2 budgets: 4.5 min for traversal, two squads and printer, and 4.0 min for the boss. That split is mine.

| Segment | QA skilled | QA first clear | **Current skilled** | **Current first-timer** | Scripted scenes included in both (s) | Deaths and retries |
|---|---:|---:|---:|---:|---:|---|
| Title, hair colour, **pick 1 of 9**, sweet scene, kidnapping | 0.5 | 1.0 | **0.5** | **1.0** | 27.0 | None |
| T0 tutorial | 1.0 | 2.5 | **1.0** | **2.5** | 0 | Retry at tutorial checkpoint; included in QA totals |
| Home-base printer | 0.5 | 1.0 | **0.5** | **1.0** | 0 | None expected |
| Sector 1 Skybridge, 3 squads, printer | 3.5 | 5.5 | **3.6** | **5.7** | 0 | Falls cost 10% max HP; deaths return to the last checkpoint |
| Lian, including gear-tear | 3.0 | 4.5 | **3.0** | **4.5** | 11.0 | QA: one or two first-clear deaths; boss restarts at phase 1 |
| Sector 2 traversal, 2 squads, printers, post-boss exit | 2.9 * | 4.8 * | **3.1** | **5.1** | 0 | Learning double jump, wall jumps and self-catch; included in QA totals |
| Iris, including gear-tear | 2.6 * | 4.2 * | **2.6** | **4.2** | 6.9 | Restarts at phase 1; count not given by QA |
| Sector 3 Crown Spire, 3 squads, printer | 3.2 | 5.5 | **4.0** | **6.8** | 0 | QA includes deaths in the descent; count not given |
| Astra, including gear-tear | 4.0 | 6.0 | **4.0** | **6.0** | 23.4 | QA mentions retries; restarts at phase 1 |
| Final approach, 2 squads, printer | Not estimated | Not estimated | **1.5** | **2.3** | 0 | Checkpoints between squads; no separate death time added |
| Heptarch Engine | 4.0 | 6.0 | **4.0** | **6.0** | 20.5 | Retry walks in from the vestibule; boss restarts at phase 1 |
| Ending beat and credits card | 0.5 | 0.5 | **0.5** | **0.5** | 18.0 | None |
| **Sum** | **25.7** (QA reported **25.5**) | **41.5** | **28.3** | **45.6** | **106.8 s (1.78 min)** | |

* My allocation of QA's combined Sector 2 estimate. Sector 3 QA values are the original 3.5 / 6.0 plus QA's −0.3 / −0.5.

The segment changes above round the added first-timer time to 0.2, 0.3, 0.5 and 0.3 min, totaling 1.3 min. This table is the route without Sector 4. Add **Sector 4: +5.4 skilled / +8.3 first-timer** when a main girl is picked, for **33.7 / 53.9 min**.

A **first-timer who happens to die zero times** would be somewhat shorter than 45.6 min without Sector 4; the amount cannot be calculated from QA's data. A skilled player with extra deaths would take longer than 28.3 min.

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

**Skipping case:** the opening can be skipped immediately, even on a first view. If a skilled player skips the whole 27 s opening and takes an assumed 10 s for hair colour, the pick and the card, the intro is about 10 s, saving about **0.33 min**. Removing the entire 0.5 min intro budget and the entire 0.5 min ending budget would leave **27.3 min**, still well above 15.

### Death and retry behavior

- The death card appears and accepts Retry after **0.5 s**; the rest depends on the player (`Flow/DeathScreen.cs`). Retry returns the player to the checkpoint with full vitals and 1.0 s of protection (`Player/ThirdPersonPlayerController.cs:538-591`).
- A boss death resets that boss to phase 1. Retry intros: Lian 2.67 s, Iris 2.67 s, Astra 3.2 s, Heptarch 3.43 s. Time spent in the failed attempt is the main cost of a death.
- Cleared squads stay cleared. An uncleared squad restarts, but robots already killed in that director stay dead and do not pay scrap again (`Enemies/SquadTrigger.cs`, `SquadDirector.cs`, `Flow/RunState.cs:298-305`).
- At the original check, **Sector 1 had checkpoints only at Z 2 and Z 626**. Since `e7719e4`, it also has checkpoints at **Z 340 and Z 510**. A fall or death still returns the player to the last checkpoint. Cleared squads remain cleared, but the player must cross that ground again. This can add time for a first-timer without adding new content.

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
| Final approach | Clears the two locked squads and walks to the chamber | Follows the corridor, fights both squads and uses the final printer | Both squads give 115 XP → **842 XP, level 10** |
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
| Sector 1 + Lian | 11.5 | 10.2 | **−1.3** | 6.6 |
| Sector 2 + Iris | 8.5 | 9.3 | +0.8 | 5.7 |
| Sector 3 + Astra | 13.0 | 12.8 | **−0.2** | 8.0 |
| Final approach | 2.5 | 2.3 | **−0.2** | 1.5 |
| Heptarch Engine | 6.0 | 6.0 | 0.0 | 4.0 |
| Ending | 2.5 | 0.5 | **−2.0** | 0.5 |
| **Total without Sector 4** | **51.0** | **45.6** | **−5.4** | **28.3** |

QA's Sector 2 estimate is slightly above its design budget, so Sector 2 is not short by this measure, although it still has only two squads. Individual bosses are shorter than their GDD budgets: Lian 4.5 vs 5.5 and Astra 6.0 vs 6.5. Iris at about 4.2 meets her MVP budget of 4.0 but is below her Target budget of 5.5.

GDD §11 plans a fast MVP run of 32 min; the current skilled estimate without Sector 4, 28.3 min, is 3.7 min shorter.

### Problems in priority order

1. **Likely blocker: the Cradle Chamber entrance still has a collider.** `Greybox/GreyboxPlay.cs:129-141` builds a complete ring of 8 m walls. `Greybox/CradleChamberBootstrap.cs:102-113` only disables the renderer of wall 12, at Z −20. I found no code that disables that wall's collider. The approach stops before it, and the Heptarch fight starts only when the player reaches Z ≥ −18.5. Boss retries respawn at Z −22, outside the same wall. Verify in Play Mode first; if confirmed, disable the collider on wall 12.
2. **Iris and Kaede have no HUD health bar or visual telegraph.** `UI/CombatHud.cs` draws only the dummy, Lian, Astra and Heptarch. Iris sets telegraph states and raises the attack-start event used by audio, but I found no visual display of her white/red warnings. Kaede has some ground and rear cues. This is painful for first-timers and affects the default route at Iris.
3. **Level-ups give fewer moves than designed.** The build applies level-based HP and posture, plus the level 7 and 8 quick-draw upgrades (`Player/KatanaCombatController.cs:345-357`). I found no implementation of dash strike, Light 4, charged heavy, aerial attacks, riposte, or the level 9 and 10 basic damage and posture bonuses. Stolen signature abilities, including Iris's capoeira kicks, are only stored in `RunState.SignatureAbility`; the traversal unlocks themselves do work. The combat therefore stays similar across the later sectors.
4. **Sector 2 and final-approach squads — bypass fixed in code.** Since `e7719e4`, both bootstraps call `SetBarriers`, and the triggers span the corridor. At `ee93c44`, all four squads require every wave to be cleared before the exit opens.
5. **Short, repetitive corridors.** Sector 1 starts with **350 m before the first squad**, about 44 s of running before jumps and waits. Sector 2 is the shortened MVP route without its third squad. Sector 3's former S4 deck is an empty walk, as designed. The final approach is a flat grey corridor with ordinary Strikers and Gunners rather than elite squads. Sector 1 robots have low HP; `sector1-encounters-spec.md` §4 warns that squad fights may end well under their 45–55 s targets.
6. **Story between the opening and ending is thin.** The kidnapped girl's foreshadowing comm messages and between-sector operator messages were not found. The kidnapping presents only two bosses. Astra and Heptarch are capsule greyboxes; Heptarch operators are cylinders. The ending uses shared lines and a capsule for the chosen girl, followed by a credits card reading "Greybox flow skeleton".
7. **Incorrect text at the start.** The pick screen says the other rivals are "drawn from the seed" (`Flow/FlowScene.cs:233`). The kidnapping card always says "Sector 1 fight: Lian" and omits Sector 2. If the player picked Lian, it incorrectly says the Sector 1 fight is still Lian (`Flow/FlowScene.cs:282-292`). The Heptarch HUD also appears during the final approach because `CombatHud.cs` only checks whether the engine is alive.
8. **Substitute content.** Rhea and Noa reuse Iris; Vela uses Astra's controller. These affect only alternate picks or debug lineups.
9. **Animation coverage.** `docs/design/animation-clip-list.md` counts 278 clips: 214 new, 58 adapted and 6 marked as already in Unity. The later P0 animation batch in `16113e7` is noted there but not yet reflected in those status counts. This affects presentation more directly than run length.

### Earlier issues now fixed in code

- **Iris and Kaede deathblows and parries:** still broken at `ff1656e`; fixed at `1f6d8de`. `Player/KatanaCombatController.cs` now scans all `IDeathblowTarget` objects, and both bosses subscribe to parry events.
- **Final approach:** added in `154d610`, before `ff1656e`. With both squads cleared, the player reaches Heptarch at level 10.
- **Heptarch blade parries:** fixed in `154d610`.
- **Lian's red sweep:** now 0.80 s in `Resources/Boss/DuelistArchetype.asset`.

## 6. Cheap fixes

**Do first, because the run depends on them:** disable the Cradle Chamber entrance collider and test the full route from title to ending; add Iris and Kaede to the existing HUD; correct the intro card. These are roughly 0.25–0.5 h each and mainly protect completion and readability.

Then rank optional time additions by estimated skilled minutes per hour. **All gains and effort figures below are my proposals for this check, not QA measurements.** They assume normal players who fight the squads. Ask REX MODE before changing HP values he already approved. Keep XP awards unchanged so the main path still ends at 842.

| Rank | Fix | Skilled gain (min) | First-timer gain (min) | Effort (h) | Skilled min/h |
|---:|---|---:|---:|---:|---:|
| 1 | **Done in `e7719e4`; included above.** Add one existing Striker or Gunner to a later wave in each of several squads: one to S1 third squad, both Sector 2 squads, all three Sector 3 squads and both final squads (8 robots). Rebalanced drops kept total XP the same. Revised gain | +0.8 | +1.3 | — | — |
| 2 | Raise squad robot HP and posture by **25%**, keeping the first Sector 1 squad unchanged for learning. The Sector 1 spec proposes a larger 1.5× HP / 1.25× posture test if fights are under 30 s | +0.8 | +1.3 | 0.5 | 1.6 |
| 3 | Raise boss HP **and posture** by 15% through sector data, with Heptarch values in `CradleChamberBootstrap.cs`. Raising both matters because skilled players can finish through posture breaks | +1.2 | +1.8 | 0.75 | 1.6 |
| 4 | **Done in `e7719e4`.** Add barriers and full-width triggers to the four Sector 2 and final-approach squads, copying `Sector1SkybridgeBootstrap.PlaceSquads`. Make triggers tall enough for airborne players | Up to about +2.4 protected only if the player would have bypassed them; +0 for players who already fight | Same, smaller share likely | 0.5 | Depends on bypass |
| 5 | Add the planned Target Sector 2 third squad on an existing or extended deck, using Strikers and Gunners in MVP, and redistribute Sector 2 XP | +0.6 | +0.9 | 1.5 | 0.4 |
| 6 | Turn the flat final approach into a short acrobatics section by reusing Sector 3 wall-run walls and a dive gap | +0.3 | +0.6 | 1.5 | 0.2 |

Lower time priorities that improve the run:
- Move one Sector 1 squad earlier, or add an early tutorial-style encounter, to shorten the 350 m opening stretch. Moving a squad adds no total time.
- Add Sector 1 checkpoints before the first squad and after the third squad. This **reduces** frustrating backtracking rather than adding content.
- Show the existing comm-message lines from GDD §6.2 as subtitles during Sector 2 and Sector 3 traversal. This adds story without requiring the player to stop.
- Add the third boss to the kidnapping and correct the lineup card by reading the saved lineup.
- Implement the missing level-up moves in sequence, starting with Light 4 and dash strike. This improves variety more than length.

Fixes 2 and 3 remain. Together they would add roughly **2.0 min skilled and 3.1 min first-timer**, for about **30.3 and 48.7 min** on the Miyako-picked route, if their effects are treated as additive. Fix 1 is already included and must not be added again. Combining extra robots with higher health increases the effect further, so apply one change at a time and measure. **v0.7.8:** Sector 4 is cut permanently. The two final-approach squads above are now part of every run, so this older paragraph of fixes must not be added on top of them again.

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

Squad update: `Assets/_Game/Scripts/Enemies/SquadTrigger.cs`, `SquadDirector.cs`, `SquadRobot.cs`, `EnemyContentFactory.cs` and the Sector 1–4 and Cradle Chamber bootstraps at **`ee93c44`**.

Design documents in `docs/design/`:
- `GDD.md` v0.6.7, §6.2, §10.5, §11
- `schedule-check.md`: development effort and scope; it contains no playtime estimates
- `sector1-encounters-spec.md`, `sector2-encounters-spec.md`, `sector3-encounters-spec.md`, `sector1-greybox-spec.md`
- `integration-checklist.md`, `cinematic-spec.md`, `animation-clip-list.md`
