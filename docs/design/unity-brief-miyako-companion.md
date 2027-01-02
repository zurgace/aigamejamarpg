# Unity brief — Miyako as the hero's bodyguard and healer (GDD v0.7.7)

> **For:** Unity (Claude Code / build bots), via the coordinator. **Written by:** Jam Game & Boss Designer (Grok Bot), Jan 1, 2027 (America/Detroit).
> **Role change — DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss and no longer pickable. She is the hero's bodyguard and healer, the champion of his own House. Sources on `main` at `3c48325`: `docs/lore.md:64-68`, `:112-116`; `docs/boss-art-answers.md:35-40`. The lore also says the pick goes from 9 to 8, the Engine always has 4 operators, and stretch Sector 4 is cut (`docs/lore.md:112-116`).
> **Design calls marked PROPOSED** are open to change if REX MODE objects: cut Sector 4; stationary checkpoint healer; retire Lantern Exchange and the curse; E4 becomes her infirmary.
> **Checked:** read-only on `main` and `claude-mode`, both at `3c48325`. Unity was not run. Paths are under `Assets/_Game/` unless shown otherwise.
> **Do not delete assets** until REX MODE confirms the Sector 4 cut. Retire means "stop using and leave in the project"; delete only after confirmation.

## 1. Summary

| Area | Action |
|---|---|
| Pick screen | **Repurpose:** show 8 brides; G9 is not selectable |
| Sector 4 route | **Retire:** Sector 3 always leads to the final scene |
| Sector 4 scene, bootstrap, flow, kit | **Retire** (keep in project) |
| S4 squads S4_S1–S4_S3 | **Retire** with the scene |
| Miyako boss classes | **Retire** as boss logic; **repurpose** `MiyakoVisual` for her healer model |
| Lantern Exchange | **Retire** |
| Curse | **Retire** |
| Heptarch operators and plinth 5 | **Keep** 4 operators; plinth 5 always dark; retire the picked-G9 branches |
| Home-base E4 lantern annex | **Repurpose** as Miyako's infirmary, open from the first visit |
| Rest checkpoints | **Repurpose:** add Miyako and her line |
| Miyako models and textures | **Keep**, recolour to pale jade and matte ivory (Elf) |
| Route totals test | **Update** to 842 |

## 2. Item list

### 2.1 Pick pool and intro

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 1 | Pick list built from every roster girl | `Scripts/Flow/FlowScene.cs:98-108` | **Repurpose** | Filter out `id == "G9"`, so the list has 8 entries and focus wraps over 8 + confirm |
| 2 | Other loops over `Girls()` | `Scripts/Flow/FlowScene.cs:237`, `:317` (`KidnappingLine`) | **Check** | Make sure G9 is never drawn as a portrait or rival; skip G9 explicitly if needed |
| 3 | Roster lists nine girls | `Resources/Boss/BossRoster.asset:17-25` (G9 guid `7e2c9a1b…`) | **Keep** the entry | Keep `Miyako.asset` in the roster so `FindGirl("G9")` still works for her healer model; exclude her only from picking |
| 4 | 3D lounge portraits capped at 8 | `Scripts/Greybox/PairingLoungeBootstrap.cs:244-246` | **Keep** | Already 8 |
| 5 | Kidnapping rivals | `Scripts/Greybox/PairingLoungeBootstrap.cs:284-290` | **Check** | Loop skips the chosen girl and caps at 8; confirm G9 is skipped so exactly seven rivals appear |
| 6 | Miyako standing in the lounge | new | **Add (PROPOSED, optional)** | Place her healer model at the lounge edge, off the portrait circle, with no interaction |

### 2.2 Sector 4 route and flags

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 7 | `Sector4Enabled` | `Scripts/Flow/RunState.cs:72`, `:176`, `:235` | **Retire** | Set it to `false` always (or remove it and its readers). Old rule: `Sector4Route.Ready && chosen.id != "G9"` |
| 8 | `MiyakoDefeated`, `MarkMiyakoDefeated()` | `Scripts/Flow/RunState.cs:73`, `:194`, `:236`, `:690-692` | **Retire** | Remove the readers first (E4 growth, Retry) |
| 9 | `Sector4Route.Ready`, `AfterSector3()` | `Scripts/Flow/Sector4Route.cs:8`, `:10-16` | **Repurpose** | `AfterSector3()` always returns `GameFlow.FinalScene` |
| 10 | Sector 3 exit | `Scripts/Greybox/Sector3ArenaBootstrap.cs:56-57` | **Keep logic, verify** | It already follows `AfterSector3()`; after #9 the checkpoint is `Final_Start` |
| 11 | `Sector4Scene` constant | `Scripts/Flow/GameFlow.cs:17` | **Keep** | Harmless while the scene stays in the project |
| 12 | Scene bootstrap | `Scripts/Flow/FlowBootstrap.cs:103-108` | **Retire** | Unreachable once #9 is done; leave in place |
| 13 | Sector 4 scene in build | `ProjectSettings/EditorBuildSettings.asset:36` | **Keep (disabled optional)** | Leave enabled for now so nothing breaks; disable only when REX MODE confirms the cut |
| 14 | Checkpoint default for Sector 4 | `Scripts/Flow/RunState.cs:388` | **Keep** | Unreachable |
| 15 | Camera corridor for Sector 4 | `Scripts/Player/CameraCorridor.cs:69` | **Keep** | Unreachable |
| 16 | Sector 4 retry handling | `Scripts/Player/ThirdPersonPlayerController.cs:683-689` | **Retire** | Remove the Miyako retry branch |

### 2.3 Sector 4 content

| # | Item | Where | Action |
|---|---|---|---|
| 17 | Lantern Ward bootstrap | `Scripts/Greybox/Sector4LanternWardBootstrap.cs` (skip link `:53-56`, printers `:105-111`, `SpawnMiyako` `:113`, ward lanterns `:115-116`, squads `:349-351`) | **Retire** |
| 18 | Sector 4 flow and gear-tear | `Scripts/Flow/Sector4Flow.cs:20-43` | **Retire** |
| 19 | S4 squads S4_S1, S4_S2, S4_S3 | `Scripts/Greybox/Sector4LanternWardBootstrap.cs:349-351`; builders `Scripts/Enemies/SquadTrigger.cs` `BuildS4MvpS1..S3` | **Retire** with the scene; keep the builders |
| 20 | Fodder scene checks for Sector 4 | `Scripts/Enemies/FodderRoster.cs:99`, `Scripts/Enemies/EnemyContentFactory.cs:44` | **Keep** (unreachable); S4 swaps in `FodderRoster.cs` become dead data |
| 21 | Scene and kit assets | `Scenes/Sector4_LanternWard.unity`, `Resources/Boss/Sector4.asset`, `Resources/Boss/Sector4Kit.asset`, `Scripts/Data/Sector4KitCatalog.cs`, `Environment/Sector4/LanternWard/` | **Keep in project**, off the route |

### 2.4 Miyako boss code

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 22 | Boss controller | `Scripts/Bosses/MiyakoBossController.cs` | **Retire** | Only spawned by the Sector 4 bootstrap |
| 23 | Curse bolts | `Scripts/Bosses/MiyakoBolt.cs` | **Retire** | |
| 24 | Visual | `Scripts/Bosses/MiyakoVisual.cs` | **Repurpose** | Reuse its model loading for the stationary healer in rest rooms and the infirmary |
| 25 | Gear-tear housing lookup | `Scripts/Flow/GearTearSequence.cs:247` | **Retire** | Only used by her gear-tear |
| 26 | Lock-on branches | `Scripts/Player/ThirdPersonCameraRig.cs:495-497`, `:521-523`, `:556-560` | **Retire** | Remove the Miyako cases |
| 27 | Models and textures | `Characters/Miyako/Models/` (`Miyako_Outfit.fbx`, `Miyako_Plugsuit.fbx`, `Miyako_Staff.fbx`), `Characters/Miyako/Textures/` | **Keep, recolour** | Elf recolours pink areas to pale jade `#BFE3CF` and whites to matte ivory `#D8D6CC`; remove the staff's chartreuse wisps |
| 28 | Girl data | `Resources/Girls/Miyako.asset:15-28` | **Keep, repurpose** | `palettePrimary` is already about `#B8DBC7`; boss lines can stay unused or be replaced by the checkpoint lines (GDD §6.5) |

### 2.5 Lantern Exchange and curse

| # | Item | Where | Action |
|---|---|---|---|
| 29 | Grant or store Lantern Exchange | `Scripts/Flow/GearTearSequence.cs:155-162` | **Retire** |
| 30 | Dispatch, start, tick, resolve | `Scripts/Player/KatanaCombatController.cs:189`, `:579`, `:657`, `:662-740` | **Retire** |
| 31 | Mana cost entry | `Scripts/Data/ResourceTuning.cs:58` | **Retire** |
| 32 | HUD ability label | `Scripts/UI/CombatHud.cs:138-139` | **Retire** |
| 33 | Curse stacks and damage | `Scripts/Player/PlayerVitals.cs:40-41`, `:127-131`, `:148-160`, `:177` | **Retire** |
| 34 | `ReturnCurse` travel state | `Scripts/Flow/RunState.cs:50`, `:578`; `Scripts/Flow/HomeBaseTravel.cs:130`, `:240`, `:301`; `PlayerVitals.RestoreTravelState` `:68-73` | **Retire** (drop the parameter) |
| 35 | Curse cue settings | `Scripts/Flow/CurseCueSettings.cs` | **Retire** |
| 36 | Curse flash and pips | `Scripts/UI/CombatHud.cs:89-93`, `:212-218`, `:223` | **Retire** |

### 2.6 Heptarch operators

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 37 | Operator list excludes G9 | `Scripts/Flow/LineupRoller.cs:62`, `Scripts/Flow/RunState.cs:156` | **Keep** | Harmless guard; operators stay 4 |
| 38 | Plinth 5 lit for a G9 pick | `Scripts/Greybox/CradleChamberBootstrap.cs:183`, `:192` | **Repurpose** | Always skip `i >= 4`, so plinth 5 is always dark |
| 39 | Picked-G9 intro line | `Scripts/Bosses/HeptarchBossController.cs:880` | **Retire** | Always "All seven of us built this. Let's see you break it." |

### 2.7 Home base and rest stops

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 40 | E4 opens on `MiyakoDefeated` | `Scripts/Greybox/HomeBaseGrowth.cs:18`, `:29` (`e4 && e3`) | **Repurpose (PROPOSED)** | Place E4 as Miyako's infirmary from the first base visit. Today E4 also needs E3; add a short hall or door from the starting room so it is reachable before E3 opens |
| 41 | E4 module mesh | `Scripts/Greybox/StructureKit.cs:21` (`hb_e4_lantern_annex_6x8`) | **Keep** | Dress as an infirmary |
| 42 | `sector4_postboss` base link | `Scripts/Flow/HomeBaseTravel.cs:36`, `:80-81` | **Retire** | |
| 43 | Rest checkpoints | `Scripts/Greybox/RestCheckpoint.cs:21-41` (create), `:46-61` (`Rest()`); placed at `Sector1SkybridgeBootstrap.cs:51`, `Sector2FoundryBootstrap.cs:118`, `Sector3ApproachBootstrap.cs:296`, `CradleChamberBootstrap.cs:131` | **Repurpose (PROPOSED)** | Spawn Miyako's healer model beside the pad in each rest room. On `Rest()`, play `miyako_heal` and show her line as a subtitle. No change to refill amounts |
| 44 | Infirmary lines | new | **Add** | First visit and later-visit lines (GDD §6.5) |

### 2.8 Tests

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 45 | Route totals | `Editor/Tests/FodderRosterTests.cs:76-81` | **Update** | Expect **842** without caches and **937** with caches, in both builds. Remove the 1,129 and 1,254 expectations |
| 46 | `RouteTotal` S4 block | `Editor/Tests/FodderRosterTests.cs:118`, `:135` | **Update** | Drop the `miyakoFought` parameter and the S4 block |
| 47 | Signature dispatch list | `Editor/Tests/SignatureDispatchTests.cs:17` | **Update** | Remove `LanternExchange` |
| 48 | New tests | new | **Add** | See §4 |

## 3. Build order

The coordinator's order stays: resources, then sector structure, then signature moves. This cleanup can run alongside it, after resources.

1. **Route:** #7–#10. Sector 3 always leads to the final scene.
2. **Pick:** #1–#5. Eight brides only.
3. **Heptarch:** #38–#39. Four operators, plinth 5 dark.
4. **Retire kit:** #29–#36 (Lantern Exchange and curse), #16, #26.
5. **Home base and rest stops:** #40–#44.
6. **Tests:** #45–#48.
7. **Art:** #27 recolour when Elf delivers it.

## 4. Acceptance tests

1. The pick screen shows exactly **8** portraits, and Miyako cannot be selected with keyboard, mouse or gamepad.
2. For each of the 8 picks, the kidnapping shows exactly **7** rivals, none of them Miyako.
3. For each of the 8 picks, the Sector 3 post-boss exit loads the final scene, and `Sector4_LanternWard` is never loaded.
4. For each of the 8 picks, the Heptarch has **4** operators and plinth 5 is dark, and the intro line is "All seven of us built this. Let's see you break it."
5. The slot chains are unchanged: slot 1 Lian → Kaede → Mireille, slot 2 Iris → Rhea → Noa, slot 3 Astra → Vela.
6. No ability slot ever holds `LanternExchange`, and no curse pips or curse flash appear.
7. XP/scrap and wallet end at **842** in MVP and Target; **937** with optional caches.
8. The E4 infirmary is open and reachable on the first home-base visit, and Miyako stands there.
9. Resting at S1-RC, S2-RC, S3-RC and FINAL-RC refills HP, posture, mana and stamina as before, and Miyako plays her gesture and line without locking input.
10. All EditMode tests pass.

## 5. Save compatibility

- There is **no run save on disk**. PlayerPrefs holds only hair colour (`Scripts/Flow/HairPalette.cs:30-37`), `gearTear.seen.<bossId>` (`Scripts/Flow/RunState.cs:715-723`) and settings (`GraphicsLook.cs:37`, `GameFeel.cs:13-16`, `ThirdPersonCameraRig.cs:30-43`).
- `gearTear.seen.sector4` may exist on machines that played Sector 4. It becomes unused; leave it, no migration needed.
- `HomeBaseSnapshot` (`Scripts/Flow/RunState.cs:609-650`, `:776`) is in memory only and stores `signature` and `abilities`. If a snapshot holds `LanternExchange`, ignore that entry on restore and fall back to the last owned non-retired ability, or none.
- No save version bump is needed.
