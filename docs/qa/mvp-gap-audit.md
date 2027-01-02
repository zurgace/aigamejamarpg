# MVP gap audit — GDD v0.5.5

- **Audit time:** Jan 1, 2027, 9:44 AM EST (Eastern)
- **Commit:** `claude-mode` at `acdcc37d4788955c7b848d10f7f2597eeabd043a` (fetched fresh; still the remote tip at audit time)
- **GDD:** `docs/GDD.md`, header confirmed as **v0.5.5**. The document has no literal "12.1"; this audit uses the first subsection of §12, **MVP (must ship)**, lines 1072–1084. The local `docs/GDD.md` changed to v0.5.6 during this audit; its MVP list is identical.
- **Method:** static review of code, scenes and assets, plus the design specs in `docs/design/` and the previous reviews in `docs/qa/unity-skeleton-review.md`. Unity and Play Mode were not run. **BUILT** means implemented and wired in the files.
- Script paths below are relative to `Assets/_Game/Scripts/`.

## Summary verdict

**Not a complete game yet.** The repository contains a greybox of one Lian boss fight. The player launches straight into the walled boss arena, fights a capsule Lian, and nothing happens when she dies. The Striker and Gunner squads are implemented but sit on disconnected platforms that the player cannot reach in normal play. Two of the three bosses, the whole story flow, progression and the ending are missing.

| Status | MVP rows |
|---|---|
| BUILT | 2 |
| PARTIAL | 3 |
| MISSING | 6 |

## MVP scope

The 10 bullets in §12 are listed below; the two-sector bullet is split into Sector 1 and Sector 3.

| # | MVP item | Status | Evidence | Gap |
|---|---|---|---|---|
| 1 | Unity URP project and hero controller: run, jump, dash/dodge, coyote time, jump buffer, air dash | **BUILT** | `ProjectSettings/ProjectVersion.txt` (6000.7.1f1); `ProjectSettings/GraphicsSettings.asset`; `Player/ThirdPersonPlayerController.cs:118–220`; `Assets/_Game/Settings/MovementTuning.asset`; player wired in `Assets/_Game/Scenes/Greybox_Arena.unity` | None for the listed mechanics. Hero is still a capsule. |
| 2 | Katana light combo, heavy, perfect/normal parry, guard, player and enemy posture, posture break, deathblow-only boss kills with forced break at 0 HP | **BUILT** | `Player/KatanaCombatController.cs:146–218, 236–497`; `Player/PlayerVitals.cs:109–176`; `Bosses/DuelistBossController.cs:258–384, 716–740`; `Enemies/SquadRobot.cs:190–280` | None found in code. Boss logic exists only in `DuelistBossController` and must be reused or generalized for the other two bosses. |
| 3 | Striker and Gunner squads; scrap drops | **PARTIAL** | `Enemies/EnemyContentFactory.cs:34–120`; `Enemies/SquadTrigger.cs:30–115`; `Enemies/SquadDirector.cs:110–175`; `Enemies/SquadRobot.cs:547–558`; `Greybox/GreyboxArenaBootstrap.cs:276–301` | Squad pads at z = −32 (spanning −43 to −21) have no bridge to the arena, whose radius is 12 m and which is ringed by 4 m walls. Adjacent pads also have 2 m gaps between them. Scrap is only a per-squad counter and HUD hint: no pickups, no run total. No refill drops. The third squad includes two Lancers, which are not part of MVP (§9.1). Only three squads exist, all in the first arena. |
| 4a | Sector 1 Duelist: Lian, Kaede, Mireille | **PARTIAL** | `Assets/_Game/Resources/Boss/` (`Lian.asset`, `DuelistArchetype.asset`, `Sector1.asset`); `GreyboxArenaBootstrap.cs:251–274` always loads Lian | Only Lian exists. No Kaede or Mireille, no random draw, no Skybridge level or boss gate before the arena. The arena is the starting point. Lian's opening banter contains the literal `{chosen}`, and `UI/CombatHud.cs:86` displays it without substitution. |
| 4b | Sector 3 Conductor with Titan growth and slow-mo giant punch: Astra, Iris, Vela | **MISSING** | Only `Conductor = 2` in `Data/BossArchetypeData.cs:9`. Astra and Rhea have concept turnarounds in `concept-art/placeholders/2027-01-01/turnarounds/` | Everything: level, three characters, moveset, growth, giant punch, slow-mo parry and camera work. The reusable giant-punch controller is also needed by the final boss. |
| 5 | All 8 girls selectable and present in kidnapping and ending; Rhea and Noa are kidnappers and operators | **MISSING** | `Data/GirlData.cs` has identity, palette and three banter fields only. One `GirlData` asset exists. No prefabs under `Assets/_Game/Prefabs/` | No selection screen, no Pairing Lounge, no kidnapping. `GirlData` lacks character and weapon prefabs, portraits, expressions and operator lines (§13). |
| 6 | Simplified Heptarch Engine final boss reusing the giant punch | **MISSING** | No implementation in `Assets/`. `Assets/_Game/Audio/ambience/2027-01-01/` has Cradle Chamber ambience only | Entire final approach, Cradle Chamber and boss. |
| 7 | Seeded random selection, seed display, debug override, automated validation; data-driven kidnapping, final-boss banter and operator portraits | **MISSING** | No `LineupRoller`, `RunLineup` or `BossRoster` in `Assets/`. `DuelistBossController.cs` and `Lian.asset` provide Lian banter only | All of §7.2 and §7.4. Validate all 54 MVP pick-and-lineup combinations. Only Lian-specific banter exists. |
| 8 | Printer with 3 basic upgrades + Sector 1 boss-gear blueprint; Sector 3 boss scrap | **MISSING** | Reward fields only: `Data/SectorData.cs:13–14`, `Assets/_Game/Resources/Boss/Sector1.asset` (`scrap: 80`, `blueprint: TwinThrusters`) | No printer, currency wallet or upgrades. Missing: Tempered Edge, Posture Breaker, Reinforced Plating and Twin Thrusters. Boss rewards are defined but never awarded. |
| 9 | Shared reunion and mask-slip ending for all 8 girls; credits | **MISSING** | Final deathblow sets `BossState.Shutdown` (`DuelistBossController.cs:362–368`); HUD hides the boss panel | No ending, results screen, credits or return to title. GDD §11 ends the run at mask slip → credits → results with seed → title, with Play again. |
| 10 | 30+ min playtime (**team target**) | **PARTIAL** | Only the Lian fight is normally reachable; GDD §11 estimates 5.5 min for that boss, including learning and retries | See run length below. Estimated remaining boss and main-cast work is a large share of the GDD's 18 person-days. |

## Game-flow glue

| Feature | Status | Evidence and gap |
|---|---|---|
| Scene flow / loader | **MISSING** | No `SceneManager` or `LoadScene` calls in `Assets/`. One scene only. |
| Title / main menu | **MISSING** | The build opens `Greybox_Arena.unity`; Lian begins her intro immediately (`GreyboxArenaBootstrap.cs:29–42`; `DuelistBossController.cs:396–421`). |
| Tutorial | **MISSING** | Squad hints teach white and red attacks (`SquadDirector.cs:54–56`), but there is no tutorial lane or movement tutorial. |
| Pause and quit | **MISSING** | No pause or quit action in `Input/GameInputReader.cs`; the camera locks the cursor (`Player/ThirdPersonCameraRig.cs:94–95`). Only hit-stop changes `Time.timeScale` (`Combat/HitStop.cs`). Boss intro and transitions use unscaled time (`DuelistBossController.cs:139`), so a pause must also stop those clocks. |
| Death and retry | **PARTIAL** | `Player/ThirdPersonPlayerController.cs:79–83, 388–440` automatically returns the player to spawn, with 1 s of invulnerability, and resets Lian. There is only one spawn point. Squads do not reset on death, and triggers stay latched (`SquadTrigger.cs:51–72`). |
| Checkpoints and save | **PARTIAL** | GDD §2 and §4.3 specify checkpoints at sector starts, printers and boss gates, keeping scrap on death. §7.2 and §13 specify saved lineup and JSON run state, including quit/continue. Current code has a fixed initial spawn and no persistent save. |
| Settings menu, Low/Medium presets | **PARTIAL** | `ProjectSettings/QualitySettings.asset` maps Low, Medium and High to the matching URP assets in `Assets/_Game/Settings/URP/`; Standalone defaults to Medium. No in-game way to change quality. |
| Build settings scene list | **PARTIAL** | `ProjectSettings/EditorBuildSettings.asset` enables only `Assets/_Game/Scenes/Greybox_Arena.unity`. Add a title scene at index 0 and each new level or ending scene. |
| Windows Mono build | **PARTIAL** | `ProjectSettings/ProjectSettings.asset:883–885`: `platformArchitecture` is empty and `scriptingBackend` lists only `Android: 0`. No committed Windows build profile or build script was found. `docs/qa/windows-build-checklist.md` and `docs/qa/smoke-test-first-open.md:90–112` describe the manual steps. No Windows build has been verified. |

## Path to one complete run

Sizes are rough relative estimates: S = up to 1 day, M = 2–4 days, L = 5 or more days. Use greybox placeholders first and replace Lian-only assumptions as you go.

1. **M — Build the end-to-end flow skeleton.** Add a persistent run state and scene loader, a title screen with New Game and Quit, and placeholder stages for opening → Sector 1 → Sector 3 → final boss → ending/credits → title. Put the title scene first in the build list. Have Lian's shutdown advance the flow. This makes every later piece testable in order.
2. **M — Add the eight-girl roster, opening and seeded selection.** Create eight `GirlData` assets with placeholder capsules, a pick screen, the two-sector draw, and a simple data-driven kidnapping. Show the seed and allow debug overrides. Rhea and Noa remain selectable and act as operators.
3. **M — Connect Sector 1.** Build a short greybox traversal route from Sector 1 start through the tutorial and squad fights to a boss gate. Replace Lancers with Strikers and Gunners, add the extra MVP squad, and make Kaede and Mireille variants of the Duelist. Use the existing plan in `concept-art/world/2027-01-01/sector1-skybridge/blockout/`.
4. **M — Add checkpoints, squad retries and the printer.** Retry squads after death, award scrap and boss gear to one wallet, and add the printer with three basic upgrades and Twin Thrusters. Save the run to JSON and add Continue.
5. **L — Build Sector 3.** Add Crown Spire traversal and squads, the Conductor for Astra, Iris and Vela, Titan growth, and a reusable slow-mo giant-punch controller with its own pause-aware time handling.
6. **L — Build the final approach and simplified Heptarch Engine.** Add elite squads, the Cradle Chamber, five operators' banter and portraits, and reuse the giant punch. Extend death and retry to both new bosses.
7. **M — Add the ending.** Reusable reunion and mask-slip scene for all eight girls, then credits, results with the seed, Play again and return to title.
8. **S — Add pause, quit and settings.** Pause on Esc, release the cursor, resume, quit to title and quit the game; switch between Low, Medium and High. Do this earlier if possible, since testers need a way out of a standalone build.
9. **S — Produce and test Windows Mono builds repeatedly**, starting with the step 1 skeleton. Explicitly set Standalone to Mono x64, check that the title scene is first, and package one ZIP.
10. **M — Playtest and time full runs without editor access**, then adjust length and check performance on Low and Medium.

## Current run length

Official FAQ ([joinaigamejam.com/#/faq](https://joinaigamejam.com/#/faq)): **"Provide at least 15 minutes of gameplay with a clear start and finish."**

- **Now:** roughly **3–6 minutes** for the reachable Lian fight, based on the GDD's 5.5-minute estimate (which includes learning and retries). It has no start or finish screen. If the three squads were reachable, the GDD timing for Sector 1 squads would add roughly 2.5 minutes. None of this has been timed in Play Mode.
- **Planned MVP:** GDD §11 estimates **46 min** for a first run and **31–32 min** for a fast run. The current build is well short of the 15-minute minimum.
- **Team targets, not jam rules:** 30+ minute floor, and 60 FPS on Low/Medium on an RTX 2070 with a Ryzen 2700X.

FAQ recheck at 9:43 AM EST: the web fetch of the FAQ URL returned the competition rules page, so the public site modules used for the 8:37 AM EST snapshot (`docs/qa/faq-sources-2027-01-01/faq-2027-01-01.md`) were compared instead. The gameplay and deadline rules are unchanged. In `community.js`, only an FAQ search-keyword list changed from "30 minutes" to "15 minutes"; other changed modules adjusted prize-contact wording outside the FAQ.

## Recent changes checked

- `cc26df4`: the dummy now takes damage during recoil (`Enemies/TestDummyEnemy.cs:21, 119–131`). Hits on a cloaked Lancer start the normal reveal, and further hits during Reveal do not repeat the event (`Enemies/SquadRobot.cs:190–220, 620–635`). Both fixes check out statically.
- `07553cc` and `acdcc37`: all manifest dependencies, including audio, physics, AI and animation modules, are present in `Packages/packages-lock.json` with matching versions.

## Risks

- **No runtime verification.** Previous reviews and this one are static. The first open in Unity 6000.7.1f1 and the first Windows build may still expose problems.
- **Content volume before the deadline.** FAQ: **"Submit by January 28 at 11:59 PM Central."** GDD §7.3 estimates 18 person-days for MVP bosses and main cast alone, excluding levels, robots and the hero. If time runs short, simplify presentation before cutting story or the ending. Any cut to §12 content needs REX MODE and Elf's agreement.
- **Fixed versus random bosses is unresolved locally.** The local v0.5.6 draft says fixed roles were floated, while seeded random selection remains in force. The Rhea and Astra specs are written as fixed sector bosses.
- **Timeline is not a listed dependency.** GDD §13 uses Timeline for kidnapping, the giant punch, deathblows and the ending. `com.unity.timeline` is absent from both `Packages/manifest.json` and `packages-lock.json`; `com.unity.modules.director` is present. Add Timeline or write simple scripted scenes.
- **Arena-specific bootstrap.** `GreyboxArenaBootstrap` rebuilds the same arena, Lian and squad pads every time it starts. Reusing it for other levels without changes would duplicate that setup.
- **Presentation assets are mostly outside the game.** Character and world concepts are under `concept-art/`, outside `Assets/`. The infiltrator model in `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/` is not used by the squads.

## Unconfirmed rule items

- Whether time spent on the title screen, cutscenes, menus, pauses or repeated deaths counts toward the gameplay minimum: **[UNCONFIRMED, ask Discord #submission-support]**.
- What a "start and finish" must show in-game, such as a title screen, ending, credits or results screen: **[UNCONFIRMED, ask Discord #submission-support]**.
- Whether the game must have pause, quit, checkpoints, save/continue or a graphics settings menu: **[UNCONFIRMED, ask Discord #submission-support]**. These are listed above as team or GDD requirements.
- Any required frame rate, resolution or minimum hardware for Low/Medium: **[UNCONFIRMED, ask Discord #submission-support]**.
- Whether a greybox or placeholder presentation affects eligibility: **[UNCONFIRMED, ask Discord #submission-support]**.
