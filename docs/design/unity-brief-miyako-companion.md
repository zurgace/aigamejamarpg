# Unity brief — Miyako as the hero's bodyguard and healer (GDD v0.7.8)

> **For:** Unity (Claude Code / build bots), via the coordinator. **Written by:** Jam Game & Boss Designer (Grok Bot), Jan 1, 2027; revised Jan 2, 2027 (America/Detroit).
> **Role change — DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss and no longer pickable. She is the hero's bodyguard and healer, the champion of his own House. Sources: `docs/lore.md:64-68`, `:112-116`; `docs/boss-art-answers.md:35-40`.
> **v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** (1) cut Sector 4 entirely: Lantern Ward, Lantern Span, its three squads and the fight; the cut is final; (2) Miyako is a stationary healer at the rest stops and the infirmary, with voiced lines; (3) her kit is retired with no replacement; (4) ending A: Miyako stays out, and the bride's mask slip is unchanged; (5) add the two held final-approach squads now; (6) use the engagement framing for the lounge.
> **Checked:** read-only on `main` and `claude-mode`, both at `25d76a9`. Unity was not run. Paths are under `Assets/_Game/` unless shown otherwise.
> **Deletion:** the Sector 4 cut is final. **Delete** means remove the file and its `.meta` file from the project, after removing its callers. Git history at `25d76a9` preserves the archive. If REX MODE wants a separate archive, move the files to a root-level `Archive/Sector4/` **outside `Assets/`**, so Unity neither compiles nor builds them. Do not leave them disabled inside `Assets/`.

## 0. Later implementation on claude-mode

> These docs are based on **main at 25d76a9**, and line numbers below refer to that commit. A later fetch found two commits on **claude-mode**, up to **064da1a** (Jan 2, 5:34 AM America/Detroit), that implement part of v0.7.7. No docs changed there. If building from that branch, keep what it already does and expect shifted line numbers:
>
> - **Done there:** the pick screen shows 8 brides; Sector 3 always leads to the final scene; Lantern Exchange and the curse are disabled; plinth 5 is dark; the route tests expect 842 / 937.
> - **Sector 4 is only disabled there.** Its entry remains in `ProjectSettings/EditorBuildSettings.asset:35-37` with `enabled: 0`. Remove the whole entry and delete or archive the scene, scripts, kit and tests as specified below.
> - **Keep and extend** `Scripts/Greybox/MiyakoHealer.cs`, `Scripts/Data/MiyakoModelCatalog.cs` and `Resources/MiyakoModels.asset`. The healer shows the GDD §6.5 lines as text and plays a heal sound. Add the voiced lines (#43–#44, #60) to `MiyakoHealer.SpeakRest()` and `SpeakInfirmary()` rather than creating a second healer.
> - **Update** `Editor/Tests/MiyakoCompanionTests.cs`: `Sector3AlwaysLeadsToTheFinalScene` calls `Sector4Route.AfterSector3()` and `_run.Sector4Enabled`; point it to the Sector 3 exit and assert that Sector 4 is absent from build settings. `LanternExchangeAndCurseStayRetired` calls `AddCurseStack()` and `ApplyCurseDamage()`; when deleting those APIs, replace those calls with a reflection check that the curse APIs no longer exist. Keep `PickPoolHasEightBridesAndExcludesMiyako`, `BeginningARunRejectsMiyako` and `CheckpointLinesMatchTheRestStops`.
> - **Still to build there:** `FINAL_P1`, `FINAL_P2`, the S4 test cleanup in `AssertSwapKeepsDrops`, and the lounge engagement lines.

## 1. Summary

| Area | Action |
|---|---|
| Pick screen and lounge | **Repurpose:** show 8 brides; G9 is not selectable; add engagement framing |
| Sector 4 route and flags | **Delete:** Sector 3 always leads to the final scene |
| Sector 4 scene, bootstrap, flow, kit | **Delete**; remove the scene from `ProjectSettings/EditorBuildSettings.asset` |
| S4 squads S4_S1–S4_S3 and their test data | **Delete** |
| Miyako boss classes, Lantern Exchange, curse | **Delete**; **repurpose** `MiyakoVisual` for her healer model |
| Heptarch operators and plinth 5 | **Keep** 4 operators; plinth 5 always dark; delete the picked-G9 branches |
| New final-approach squads `FINAL_P1`, `FINAL_P2` | **Add** to every run, with no XP or scrap |
| Home-base E4 lantern annex | **Repurpose** as Miyako's infirmary, open from the first visit |
| Rest checkpoints | **Repurpose:** add Miyako and her voiced lines |
| Ending | **Keep** the bride's mask slip unchanged; Miyako is absent |
| Miyako models and textures | **Keep**, recolour to pale jade and matte ivory (Elf; still open) |
| Route totals test | **Update** to 842 |

## 2. Item list

### 2.1 Pick pool and intro

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 1 | Pick list built from every roster girl | `Scripts/Flow/FlowScene.cs:98-108` | **Repurpose** | Filter out `id == "G9"` in **both** the input handler and `DrawPick()` (`:237`), so the list has 8 entries and focus wraps over 8 + confirm. The drawing, hover and input code must use the same filtered array |
| 2 | Other loops over `Girls()` | `Scripts/Flow/FlowScene.cs:237`, `:317` (`KidnappingLine`) | **Repurpose** | Use the same filtered list as #1. Add the engagement text in §2.10 |
| 3 | Roster lists nine girls | `Resources/Boss/BossRoster.asset:17-25` (G9 guid `7e2c9a1b…`) | **Keep** the entry | Keep `Miyako.asset` in the roster so `FindGirl("G9")` still works for her healer model; exclude her only from picking |
| 4 | 3D lounge portraits capped at 8 | `Scripts/Greybox/PairingLoungeBootstrap.cs:244-246` | **Keep** | Already 8 |
| 5 | Kidnapping rivals | `Scripts/Greybox/PairingLoungeBootstrap.cs:284-290` | **Check** | Loop skips the chosen girl and caps at 8; confirm G9 is skipped so exactly seven rivals appear |
| 6 | Miyako standing in the lounge | new | **Add (PROPOSED, optional)** | Place her healer model at the lounge edge, off the portrait circle, with no interaction. Exact placement is still open for Elf |

### 2.2 Sector 4 route and flags

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 7 | `Sector4Enabled` | `Scripts/Flow/RunState.cs:72`, `:176`, `:235` | **Delete** | Remove the flag, its resets and all readers. Old rule: `Sector4Route.Ready && chosen.id != "G9"` |
| 8 | `MiyakoDefeated`, `MarkMiyakoDefeated()` | `Scripts/Flow/RunState.cs:73`, `:194`, `:236`, `:690-692` | **Delete** | Remove the readers first (E4 growth, Retry) |
| 9 | `Sector4Route.Ready`, `AfterSector3()` | `Scripts/Flow/Sector4Route.cs:8`, `:10-16` | **Delete** | Replace the caller in #10, then delete `Sector4Route.cs` |
| 10 | Sector 3 exit | `Scripts/Greybox/Sector3ArenaBootstrap.cs:56-57` | **Repurpose** | Always load `GameFlow.FinalScene` and set checkpoint `FINAL_START` at (0, 0.9, −120.5) (§2.9) |
| 11 | `Sector4Scene` constant | `Scripts/Flow/GameFlow.cs:17` | **Delete** | Delete after removing all readers |
| 12 | Scene bootstrap | `Scripts/Flow/FlowBootstrap.cs:103-108` | **Delete** | Remove the Sector 4 bootstrap branch |
| 13 | Sector 4 scene in build | `ProjectSettings/EditorBuildSettings.asset:36` | **Remove from build** | Remove the entire three-line entry, `ProjectSettings/EditorBuildSettings.asset:35-37` (`enabled`, path at `:36`, `guid`). Later scene build indices will change, so load scenes by name |
| 14 | Checkpoint default for Sector 4 | `Scripts/Flow/RunState.cs:388` | **Delete** | Remove the Sector 4 branch and the `S4_` checkpoint ranks at `RunState.cs:341-346` |
| 15 | Camera corridor for Sector 4 | `Scripts/Player/CameraCorridor.cs:69` | **Delete** | Remove the Sector 4 camera-corridor branch |
| 16 | Sector 4 retry handling | `Scripts/Player/ThirdPersonPlayerController.cs:683-689` | **Delete** | Remove the Miyako retry branch |

### 2.3 Sector 4 content

| # | Item | Where | Action |
|---|---|---|---|
| 17 | Lantern Ward bootstrap | `Scripts/Greybox/Sector4LanternWardBootstrap.cs` (skip link `:53-56`, printers `:105-111`, `SpawnMiyako` `:113`, ward lanterns `:115-116`, squads `:349-351`) | **Delete** the file |
| 18 | Sector 4 flow and gear-tear | `Scripts/Flow/Sector4Flow.cs:20-43` | **Delete** the file |
| 19 | S4 squads S4_S1, S4_S2, S4_S3 | `Scripts/Greybox/Sector4LanternWardBootstrap.cs:349-351`; builders `Scripts/Enemies/SquadTrigger.cs` `BuildS4MvpS1..S3` | **Delete** with the bootstrap. Delete builders `Scripts/Enemies/SquadTrigger.cs:266-309` |
| 20 | Fodder scene checks for Sector 4 | `Scripts/Enemies/FodderRoster.cs:99`, `Scripts/Enemies/EnemyContentFactory.cs:44` | **Delete** the Sector 4 scene checks and every `S4_` mapping in `FodderRoster.cs:138-142`, `:161-164`, `:179-180`, `:195-196` |
| 21 | Scene and kit assets | `Scenes/Sector4_LanternWard.unity`, `Resources/Boss/Sector4.asset`, `Resources/Boss/Sector4Kit.asset`, `Scripts/Data/Sector4KitCatalog.cs`, `Environment/Sector4/LanternWard/` | **Delete** all of these, including the `Sector4KitCatalog` script. Keep the separate home-base `hb_e4_lantern_annex_6x8` mesh |

### 2.4 Miyako boss code

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 22 | Boss controller | `Scripts/Bosses/MiyakoBossController.cs` | **Delete** | Only spawned by the Sector 4 bootstrap |
| 23 | Curse bolts | `Scripts/Bosses/MiyakoBolt.cs` | **Delete**  |  |
| 24 | Visual | `Scripts/Bosses/MiyakoVisual.cs` | **Repurpose** | Keep this file for the stationary healer. `UseModel` is `false` by default (`:11`), and it loads `Resources/Miyako/Miyako_Outfit` and `Resources/Miyako/Miyako_Staff` (`:17-18`); wire it to the kept models and make the healer visible. Remove the detachable housing lookup `FindHousing` |
| 25 | Gear-tear housing lookup | `Scripts/Flow/GearTearSequence.cs:247` | **Delete** | Only used by her gear-tear; keep all other girls' gear-tears |
| 26 | Lock-on branches | `Scripts/Player/ThirdPersonCameraRig.cs:495-497`, `:521-523`, `:556-560` | **Delete** | Remove the Miyako cases |
| 27 | Models and textures | `Characters/Miyako/Models/` (`Miyako_Outfit.fbx`, `Miyako_Plugsuit.fbx`, `Miyako_Staff.fbx`), `Characters/Miyako/Textures/` | **Keep, recolour** | Elf recolours pink areas to pale jade `#BFE3CF` and whites to matte ivory `#D8D6CC`; remove the staff's chartreuse wisps |
| 28 | Girl data | `Resources/Girls/Miyako.asset:15-28` | **Keep, repurpose** | `palettePrimary` is already about `#B8DBC7`; boss lines can stay unused or be replaced by the checkpoint lines (GDD §6.5) |

### 2.5 Lantern Exchange and curse

| # | Item | Where | Action |
|---|---|---|---|
| 29 | Grant or store Lantern Exchange | `Scripts/Flow/GearTearSequence.cs:155-162` | **Delete** |
| 30 | Dispatch, start, tick, resolve | `Scripts/Player/KatanaCombatController.cs:189`, `:579`, `:657`, `:662-740` | **Delete** |
| 31 | Mana cost entry | `Scripts/Data/ResourceTuning.cs:58` | **Delete** |
| 32 | HUD ability label | `Scripts/UI/CombatHud.cs:138-139` | **Delete** |
| 33 | Curse stacks and damage | `Scripts/Player/PlayerVitals.cs:40-41`, `:127-131`, `:148-160`, `:177` | **Delete** |
| 34 | `ReturnCurse` travel state | `Scripts/Flow/RunState.cs:50`, `:578`; `Scripts/Flow/HomeBaseTravel.cs:130`, `:240`, `:301`; `PlayerVitals.RestoreTravelState` `:68-73` | **Delete** (drop the parameter) |
| 35 | Curse cue settings | `Scripts/Flow/CurseCueSettings.cs` | **Delete** |
| 36 | Curse flash and pips | `Scripts/UI/CombatHud.cs:89-93`, `:212-218`, `:223` | **Delete** |

### 2.6 Heptarch operators

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 37 | Operator list excludes G9 | `Scripts/Flow/LineupRoller.cs:62`, `Scripts/Flow/RunState.cs:156` | **Keep** | Harmless guard; operators stay 4 |
| 38 | Plinth 5 lit for a G9 pick | `Scripts/Greybox/CradleChamberBootstrap.cs:183`, `:192` | **Repurpose** | Always skip `i >= 4`, so plinth 5 is always dark |
| 39 | Picked-G9 intro line | `Scripts/Bosses/HeptarchBossController.cs:880` | **Delete** | Always "All seven of us built this. Let's see you break it." |

### 2.7 Home base and rest stops

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 40 | E4 opens on `MiyakoDefeated` | `Scripts/Greybox/HomeBaseGrowth.cs:18`, `:29` (`e4 && e3`) | **Repurpose (decided)** | Place E4 as Miyako's infirmary from the first base visit. Today E4 also needs E3; add a short hall or door from the starting room so it is reachable before E3 opens |
| 41 | E4 module mesh | `Scripts/Greybox/StructureKit.cs:21` (`hb_e4_lantern_annex_6x8`) | **Keep** | Dress as an infirmary |
| 42 | `sector4_postboss` base link | `Scripts/Flow/HomeBaseTravel.cs:36`, `:80-81` | **Delete**  |  |
| 43 | Rest checkpoints | `Scripts/Greybox/RestCheckpoint.cs:21-41` (create), `:46-61` (`Rest()`); placed at `Sector1SkybridgeBootstrap.cs:51`, `Sector2FoundryBootstrap.cs:118`, `Sector3ApproachBootstrap.cs:296`, `CradleChamberBootstrap.cs:131` | **Repurpose (decided)** | Spawn Miyako's healer model beside the pad in each rest room. On `Rest()`, play `miyako_heal`, play her voice clip and show the same line as a subtitle. Clip names: GDD §6.5. Stop the previous line on a new rest or when leaving. Show the subtitle if a clip is missing. No change to refill amounts |
| 44 | Infirmary lines | new | **Add** | Voiced first-visit and later-visit lines, plus the optional after-death line (GDD §6.5) |

### 2.8 Tests

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 45 | Route totals | `Editor/Tests/FodderRosterTests.cs:76-84` | **Update** | New signature: `RouteTotal(bool target, bool designSector1Bonuses, bool caches)`. Keep one row per build: `RouteTotal(false, true, false)` = **842**, `RouteTotal(false, true, true)` = **937**, `RouteTotal(true, true, false)` = **842**, `RouteTotal(true, true, true)` = **937**. Delete the four assertions for 1,129 and 1,254. Keep :84 as an MVP/Target equality check with the new signature |
| 46 | `RouteTotal` S4 block | `Editor/Tests/FodderRosterTests.cs:118`, `:135-143` | **Delete / update** | Drop the `miyakoFought` parameter and delete the S4 block, including its cache addition. Before `FINAL_S1` (:144), add both new squads through `SquadScrap`. Make `SquadScrap` (:150-163) still build and apply the waves, then return **0** when `SquadDirector.IsNoRewardSquad(squadId)` is true, because it currently sums robot data directly |
| 47 | Signature dispatch list | `Editor/Tests/SignatureDispatchTests.cs:17` | **Update** | Remove `LanternExchange`; keep the other eight signature tests |
| 48 | New tests | new | **Add** | See §4 |

### 2.9 New final-approach squads (v0.7.8)

Build both squads for **every pick**, in **MVP and Target**. They are required, not a fallback. Full design: GDD §9.3; slot table: [fodder-roster-spec.md](fodder-roster-spec.md) §13.

| Squad ID | Wave 1 — starts 0.8 s after the player enters the arena trigger | Wave 2 — starts when every wave-1 robot is defeated | Total |
|---|---|---|---:|
| **`FINAL_P1`** | 1 Dog + 3 Strikers + 1 Gunner (5) | 1 Spider + 1 Knight + 1 Dog + 1 Gunner (4) | 9 robots, 325 HP |
| **`FINAL_P2`** | 1 Bear + 1 Dog + 2 Strikers + 1 Gunner (5) | 1 Boar + 1 Hawk + 1 Dog + 1 Striker (4) | 9 robots, 345 HP |

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 49 | Squad builders | `Scripts/Enemies/SquadTrigger.cs`, beside `BuildFinalMvpS1` and `BuildFinalMvpS2` (`:311-339`) | **Add** | Add `BuildFinalPatrol1("FINAL_P1", origin)` and `BuildFinalPatrol2("FINAL_P2", origin)`. Wave 1: `WaveTrigger.OnArenaTrigger`; wave 2: `WaveTrigger.OnWaveCleared`; both `maxAttackers = 2`, gap 30. Use the base robots and offsets in fodder-roster-spec.md §13. `Slot()` adds offsets to the floor origin (`:367-374`); pass a floor-level origin |
| 50 | Fodder substitutions | `Scripts/Enemies/FodderRoster.cs:103-126` (`ApplySlot`) | **Add** | Add one `FinalPatrol` mapping shared by MVP and Target, right after the original kind is recorded, then return immediately, so both builds get the same robots. Map: `FINAL_P1_Striker_A` Dog, `FINAL_P1_Gunner_B` Spider, `FINAL_P1_Striker_E` Knight, `FINAL_P1_Striker_F` Dog; `FINAL_P2_Striker_A` Bear, `FINAL_P2_Striker_B` Dog, `FINAL_P2_Striker_E` Boar, `FINAL_P2_Striker_F` Hawk, `FINAL_P2_Striker_G` Dog. Honour `Enabled()` and disabled slots; a disabled robot reverts to its base robot. `ClearBonus()` (`:64-69`) returns **0** for both IDs |
| 51 | Suppress rewards in the director | `Scripts/Enemies/SquadDirector.cs:18-19`, `:78-92` (`Begin`), `:156-165`, `:188-199` | **Add** | Add `SquadDirector.IsNoRewardSquad(string squadId)`, true only for `FINAL_P1` and `FINAL_P2`. In `Begin()`, set `SuppressScrap = true` and `ClearBonusXp = 0` for these squads **before** `StartWave(0)`. `SquadTrigger.StartSquad()` (:144-151) then assigns `ClearBonusXp` again; that assignment gets 0 from #50. A new director on Retry applies the same suppression. Other squads keep their current rewards. Scrap and XP are credited together (`Scripts/Flow/RunState.cs:402-408`), so suppressing scrap also suppresses XP |
| 52 | Clear and post-clear heal | `Scripts/Enemies/SquadTrigger.cs:111-122`; `Scripts/Enemies/SquadDirector.cs:188-198` | **Add** | The suppressed clear path already calls `run.MarkSquadCleared(SquadId)`. After `FINAL_P2` first clears, heal the player by **30 HP** once, capped at max HP (`PlayerVitals.Heal` as used in `Greybox/RestCheckpoint.cs`). Record this separately or heal only on the first clear transition, so reloading the scene does not heal again. Keep normal mana and refill drops |
| 53 | Deck, spawns and triggers | `Scripts/Greybox/CradleChamberBootstrap.cs:122-132` (`BuildApproach`), `:144-162` (`PlaceApproachSquads`, `PlaceSquad`) | **Add** | Add the 22 × 44 m deck at Z −124 to −80, with 8 m side walls, back wall and shoulder walls. Place `FINAL_P1`: trigger (0, 4, −113.5), origin (0, 0, −111), barriers Z −117 and −101. Place `FINAL_P2`: trigger (0, 4, −93.5), origin (0, 0, −91), barriers Z −97 and −81. Width 22, bonus 0. Add two Spider wall anchors. Keep `FINAL_S1` and `FINAL_S2` where they are |
| 54 | Sequential trigger | `Scripts/Enemies/SquadTrigger.cs:51-79`, `:133-142` | **Add** | Add an optional prerequisite squad ID. `FINAL_P2` latches only if `FINAL_P1` is cleared, including when `ResetIfUncleared()` re-latches because the player is inside the trigger. Existing behaviour already closes the exit barrier before the fight, opens both on clear (`:111-122`), and skips cleared squads (`CradleChamberBootstrap.cs:151-154`) |
| 55 | Start spawn | `Scripts/Greybox/CradleChamberBootstrap.cs:48-54`, `:97-102`; `Scripts/Flow/RunState.cs:390-391`; `Scripts/Greybox/Sector3ArenaBootstrap.cs:56-57` | **Repurpose** | Change every initial final-approach spawn from (0, 0.9, −76) to **(0, 0.9, −120.5)**. Home-base returns still use `run.ReturnPosition`. Do not move a player who reloads at a later checkpoint |
| 56 | Checkpoint ranks | `Scripts/Flow/RunState.cs:320-353`; `Scripts/Greybox/CradleChamberBootstrap.cs:127`, `:164-174` | **Add** | Set ranks: `FINAL_START` 0, `FINAL_P_MID` 1, `FINAL_APPROACH` 2, `FINAL_FA1` 3, `FINAL_FA2` 4, `FINAL_GATE` 5. Check any other comparison that depends on these numbers. Add `FINAL_P_MID` at Z −99.5. Widen the new checkpoint triggers to 22 m; existing ones are 8 m wide |
| 57 | Tokens and introductions | `Scripts/Enemies/SquadDirector.cs:116-142` | **Keep** | Use the shared director tokens: 2 attackers, 1 ranged, 1 red, and the existing one-travelling-attack rule. The final scene already allows Dog low rush (`FodderRoster.cs:94-101`) |

### 2.10 Lounge engagement framing, voiced lines and ending (v0.7.8)

The framing is decided. Exact wording is **PROPOSED**. Derive **"House {name}"** from `displayName`, the same naming pattern as the lore's "House {boss}"; no new House names are needed.

| Moment | v0.7.8 text |
|---|---|
| Arrival location card, 1.0–2.5 s | **"Pairing Lounge"**, with **"The top of the tower. Tomorrow is the wedding."** beneath |
| Pick screen heading | **"Pick 1 of 8"** |
| Pick prompt | **"Choose the House you will marry into."** |
| Detail panel, in addition to name, style and one-line intro | **"House {name}"** |
| Confirm button | **"Become engaged to {name}"** |
| Sweet scene, small card 0.5–4.5 s, upper left, clear of the subtitle | **"Engaged to {name} of House {name}"** |
| Kidnapping text card, 0.3–2.8 s (MVP text-card version and greybox flow) | **"The seven rival Houses surround your bride, {chosen}."** |
| Kidnapping operator line, 15.0–19.8 s | **"We'll take {chosen} to the cradle. Fight alone; the treaty says so."** |
| Kidnapping final caption, 24.2–26.0 s, MVP and Target | **"Treaty: cross their lands and defeat their champions to win her back."** |
| T0 objective | **"Find your bride, {chosen}."** |

| Chosen girl | Engagement scene line (v0.7.8) |
|---|---|
| Lian | "I accept. Tomorrow, you marry into my House. Stand with me." |
| Rhea | "Ha! Engaged to me, then. My House will fix whatever you break." |
| Astra | "Of all the alliances here, I'm glad you chose my House." |
| Noa | "All right, fiancé. Let's see how our Houses get along." |
| Kaede | "Thank you. My House welcomes you, and I will stand beside you." |
| Iris | "My House! Our wedding view will be the best in the tower." |
| Vela | "Oh, wonderful! My House has so much to show its newest member." |
| Mireille | "A lovely union. Save me the first dance tomorrow." |

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 58 | Pick screen text | `Scripts/Flow/FlowScene.cs:234-235`, `:249`, `:264-273` | **Repurpose** | Heading **"Pick 1 of 8"** replaces "Pick 1 of 9". Prompt **"Choose the House you will marry into."** Detail panel shows name, House and style. Confirm button reads **"Become engaged to {name}"**; widen it beyond 200 px to fit |
| 59 | Kidnapping text | `Scripts/Flow/FlowScene.cs:279-297`; `Scripts/Greybox/PairingLoungeBootstrap.cs` | **Repurpose** | Replace "The other eight surround {chosen}." and the old operator line with the §2.10 text. Apply the arrival, engagement and T0 text to the 3D lounge and cinematic data as well, following [cinematic-spec.md](cinematic-spec.md) §2–3 |
| 60 | Voice playback | `Scripts/Greybox/RestCheckpoint.cs:46-61`; `Scripts/Audio/PrototypeAudio.cs` | **Add** | Give Miyako one AudioSource for dialogue. Play the clip with its subtitle. Do not lock input or change refill amounts |
| 61 | Ending | `Scripts/Flow/FlowScene.cs:299-313`; `Scripts/Flow/EndingBeat.cs` | **Keep** | Ending A. No Miyako model, portrait or voice in the ending; the bride's mask slip is unchanged |
| 62 | Other S4 tests | `Editor/Tests/FodderRosterTests.cs:100-102`, `:170-171` | **Delete** | Delete only the `targetS4` check at :100-102 and the `S4_S1` swap-drop assertion at :170-171. Keep `S3_S3` and `FINAL_S2` in `AssertSwapKeepsDrops`. The new squads suppress drops, so test them in the new tests below |

### 2.11 Final cleanup and related test expectations (v0.7.8)

| # | Item | Where | Action | Detail |
|---|---|---|---|---|
| 63 | Whole-file cleanup list | `Assets/_Game/` | **Delete** | Delete or archive these scripts with their `.meta` files: `Scripts/Greybox/Sector4LanternWardBootstrap.cs`, `Scripts/Flow/Sector4Flow.cs`, `Scripts/Flow/Sector4Route.cs`, `Scripts/Data/Sector4KitCatalog.cs`, `Scripts/Bosses/MiyakoBossController.cs`, `Scripts/Bosses/MiyakoBolt.cs`, `Scripts/Flow/CurseCueSettings.cs`. Assets in #21 also go, including the whole `Environment/Sector4/` folder and its folder `.meta`. **Keep** `MiyakoVisual.cs`, her models, `Miyako.asset` and the home-base E4 mesh |
| 64 | Miyako visual dependencies | `Scripts/Bosses/MiyakoVisual.cs:11-50` | **Repurpose** | Enable the healer model (`UseModel`) or add a separate healer attach path. Remove any dependency on the deleted boss controller or bolts before deleting those files. She stands still, has no combat hitbox and never follows the player |
| 65 | Retired combat sounds | `Audio/sfx/2027-01-01-set23/miyako_*`; `Scripts/Audio/AudioClipBank.cs` | **Retain or archive** | These curse and boss sounds are no longer played. Remove unused sound lookups when removing the boss code. Keep any sound reused for the healer (GDD §6.6); archive unused files outside `Assets/` if REX MODE wants to keep them |
| 66 | Other tests | `Editor/Tests/CradleEntranceTests.cs`, `HomeBaseWalletTests.cs`, `StructureKitLoadTests.cs` | **Keep, rerun** | Existing final-approach squads `FINAL_S1` and `FINAL_S2` keep their positions, wallets stay unchanged, and the home-base E4 mesh stays. If any of these tests assumes the final scene starts at Z −76 or that E4 waits for `MiyakoDefeated`, update it to Z −120.5 and an open infirmary |
| 67 | New squad tests | new `Editor/Tests/FinalPatrolTests.cs` | **Add** | Cover the EditMode assertions listed in §4.7 below for both MVP and Target |

## 3. Build order

The coordinator's order stays: resources, then sector structure, then signature moves. This work can run alongside it, after resources. Keep the project compiling at the end of each step.

1. **Reroute:** #10. Sector 3 always leads to the final scene.
2. **Remove the retired kit:** #16, #25, #26, #29–#36 (Lantern Exchange and curse), with no replacement ability.
3. **Cut Sector 4:** #13 first, removing the scene from build settings; then #7–#9, #11–#12, #14–#15, #17–#23, #42 and #63–#65. Keep and repurpose the healer visual (#24, #64) before deleting the boss classes. Remove the old test references in the same change (#45–#47, #62).
4. **Pick and lounge:** #1–#6, #58–#59. Eight brides and engagement framing.
5. **Heptarch:** #37–#39. Four operators, plinth 5 dark.
6. **New final-approach squads:** deck, spawns and checkpoints (#53, #55–#56), then squad builders and fodder mappings (#49–#50), then suppression, heal and triggers (#51–#52, #54, #57).
7. **Home base and rest stops:** #40–#41, #43–#44, #60. Use temporary placement and greybox dressing until Elf delivers the four open art items.
8. **Ending:** #61, check that it is unchanged.
9. **Tests:** #48, #66–#67, then every check in §4.
10. **Art:** #27–#28 when Elf delivers the palette, staff, infirmary dressing and placement.

## 4. Acceptance tests

### 4.1 Sector 4 cut

1. `ProjectSettings/EditorBuildSettings.asset` has no `Sector4_LanternWard` entry. `Scenes/Cradle_Chamber.unity` and `Scenes/Ending.unity` are still enabled.
2. The files in #21 and #63 are deleted or archived outside `Assets/`, with their `.meta` files handled. The Unity console shows no compile errors or missing scripts.
3. A search of `Assets/` and `ProjectSettings/` finds no remaining runtime reference to `Sector4_LanternWard`, `Sector4Scene`, `BuildS4Mvp`, `S4_S1`–`S4_S3`, `MiyakoBossController` or `LanternExchange`.
4. For each of the 8 picks, in MVP and Target, the Sector 3 post-boss exit loads the final scene at (0, 0.9, −120.5).
5. No ability slot ever holds `LanternExchange`, no replacement ability is granted, and no curse pips or curse flash appear.

### 4.2 Pick, lounge and Heptarch

1. The pick screen shows exactly **8** portraits, and Miyako cannot be selected with keyboard, mouse or gamepad.
2. For each of the 8 girls, the screen and intro show the §2.10 engagement text, including her own engagement line. No text says "Pick 1 of 9" or "The other eight".
3. For each of the 8 picks, the kidnapping shows exactly **7** rivals, none of them Miyako.
4. For each of the 8 picks, the Heptarch has **4** operators and plinth 5 is dark, and the intro line is "All seven of us built this. Let's see you break it."
5. The slot chains are unchanged: slot 1 Lian → Kaede → Mireille, slot 2 Iris → Rhea → Noa, slot 3 Astra → Vela.

### 4.3 New squads

1. Every pick in both builds meets `FINAL_P1`, then `FINAL_P2`, then the existing `FINAL_S1` and `FINAL_S2`. The squads cannot be skipped by jumping or going around a barrier.
2. Entering a trigger starts wave 1 after 0.8 s and closes the entry barrier. Wave 2 starts only after every wave-1 robot is defeated. Clearing wave 2 opens both barriers.
3. `FINAL_P2` never starts before `FINAL_P1` is cleared.
4. During both squads, at most 2 attackers, 1 ranged attack, 1 red attack and 1 travelling attack are active.
5. Death during `FINAL_P1` returns the player to `FINAL_START`. Death during `FINAL_P2` returns the player to `FINAL_P_MID` and does not respawn `FINAL_P1`. All tokens are released on death and clear.
6. Clearing `FINAL_P2` restores 30 HP once, capped at max HP. Returning from the home base or reloading after the clear neither respawns cleared squads nor repeats the heal.

### 4.4 XP and scrap

1. XP/scrap and wallet end at **842** in MVP and Target; **937** with optional caches; **1,032** with the Sector 3 pickups too.
2. Neither new squad gives XP or scrap from a normal kill, a bonus deathblow or clearing the squad, including after Retry. `FINAL_S1` and `FINAL_S2` still pay their existing rewards.

### 4.5 Healing and ending

1. The E4 infirmary is open and reachable on the first home-base visit, and Miyako stands there.
2. Resting at S1-RC, S2-RC, S3-RC and FINAL-RC refills HP, posture, mana and stamina as before, and Miyako plays her gesture, voice clip and matching subtitle without locking input. If a voice clip is missing, the subtitle still appears.
3. Miyako stays at her post and never follows the player into combat.
4. Ending A for every pick: Miyako does not appear or speak, and the bride's mask slip is unchanged.

### 4.6 Test suite

1. All EditMode tests pass. Update any remaining test that expects the old route values; do not leave the old Sector 4 tests calling deleted builders.

### 4.7 EditMode assertions for `FinalPatrolTests`

Run each assertion with `BuildProfile.Target` false and true, restoring the profile afterwards.

1. `BuildFinalPatrol1` and `BuildFinalPatrol2` each return two waves of 5 and 4 slots. After `FodderRoster.Apply`, the kinds are:
   - `FINAL_P1`: Dog, Striker, Striker, Striker, Gunner; then Spider, Knight, Dog, Gunner.
   - `FINAL_P2`: Bear, Dog, Striker, Striker, Gunner; then Boar, Hawk, Dog, Striker.
   - Total HP is **325 + 345 = 670**. Slot IDs are unique across all squads, and no squad ID is a prefix of another squad ID.
2. Both waves use `maxAttackers = 2` and a gap of 30. Wave 1 uses `OnArenaTrigger`; wave 2 uses `OnWaveCleared`.
3. Disabling each fodder type restores the base robot in its slots. Existing squads are unchanged by `FodderRoster.Apply` for other squads; existing `FINAL_S1` and `FINAL_S2` mappings stay as before.
4. Starting each director sets `SuppressScrap` and `ClearBonusXp = 0`. Defeating all 18 robots marks both squads cleared and leaves the run's scrap and XP unchanged. Resetting an uncleared squad and starting it again keeps suppression. Starting `FINAL_S1` still pays its normal rewards.
5. `RouteTotal` gives the values in #45.
6. Checkpoint ranks increase strictly: `FINAL_START` < `FINAL_P_MID` < `FINAL_APPROACH` < `FINAL_FA1` < `FINAL_FA2` < `FINAL_GATE`.

## 5. Save compatibility

- There is **no run save on disk**. PlayerPrefs holds only hair colour (`Scripts/Flow/HairPalette.cs:30-37`), `gearTear.seen.<bossId>` (`Scripts/Flow/RunState.cs:715-723`) and settings (`GraphicsLook.cs:37`, `GameFeel.cs:13-16`, `ThirdPersonCameraRig.cs:30-43`).
- `gearTear.seen.sector4` may exist on machines that played Sector 4. It becomes unused; leave it, no migration needed.
- `HomeBaseSnapshot` (`Scripts/Flow/RunState.cs:609-650`, `:776`) is in memory only and stores `signature` and `abilities`. If a snapshot holds `LanternExchange`, ignore that entry on restore and fall back to the last owned non-retired ability, or none.
- No save version bump is needed.

## 6. Open items for Elf

These four items remain **open**: the jade and ivory palette, the staff, the infirmary dressing, and Miyako's placement. All six REX MODE questions from v0.7.7 are closed.

