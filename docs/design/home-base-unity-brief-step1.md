# Unity brief: home base, first implementation step

> **For:** Unity agent. Follow `docs/branch-guideline.md`.
> **Code reference:** `zurgace/aigamejamarpg` `claude-mode` at **`bb97792`**; the scripts cited are unchanged since `71fb5d9`. Paths below are relative to `Assets/_Game/Scripts/` unless they start with `Assets/` or `docs/`.
> **Design:** GDD v0.7.1 §10.6 and [home-base-spec.md](home-base-spec.md).
> **Order:** this brief combines wallet work (home-base spec §5.3 step 1), removal of the retired printer upgrades, and base travel (spec §5.3 step 2). Build **A → B → C**. Each part should compile and leave the game playable.
> **Not in this step:** paid tier purchases (spec §1.5, §4), base rooms, trophies and portraits. The caster will be a separate machine used only in the base. Tier purchases will have no refunds.

## Status legend
- **DECIDED (REX MODE, 3:55 PM):** scrap gives 1 XP and also fills a wallet; spending never removes XP; every post-boss printer links to the base, with a one-button return.
- **DECIDED (coordinator), open to change if REX MODE objects:** the final-approach printer also links to the base.
- Implementation details below are the recommended way to build it. All visuals are placeholders; Elf owns final art.

---

## A. Scrap wallet

### Files
- `Flow/RunState.cs`
- `Enemies/SquadDirector.cs`
- `Flow/GearTearSequence.cs`
- `Greybox/ScrapPickup.cs`
- `UI/CombatHud.cs`
- `Flow/PrinterStation.cs`
- New test, suggested: `Assets/_Game/Editor/Tests/HomeBaseWalletTests.cs`

### Current behaviour
- `RunState.CreditScrap` (`:344-351`) and `CollectCache` (`:353-360`) add to both legacy `Scrap` and `Xp`.
- Squad-clear bonuses call only `AddXp` (`SquadDirector.cs:187-189`), so legacy `Scrap` ends **65** below XP on the main route and **54** below when Miyako is picked.
- Boss rewards are scrap: 80 / 100 / 120 / 120 pass through `GearTearSequence.Acquire` → `CreditScrap` (`GearTearSequence.cs:161`). The `BossGear` intake (`:113`) gives no XP.
- The 1,139 XP bug is **fixed in `686cd99`**. Keep a clear bonus of 0 as 0.

### Build
1. Add `public int ScrapWallet { get; private set; }` to `RunState`, plus a read-only `ScrapEarned` total for QA if useful. Do not make a third XP counter; levels keep reading `RunState.Level`.
2. In `RunState.AddXp(int amount)` (`:364`), after the `amount <= 0` return, credit `ScrapWallet += amount` **before** the `Level >= 10` return. This one place covers robot drops, squad-clear bonuses, caches and boss rewards, including scrap collected at level 10. Do not also credit in `CreditScrap`, `CollectCache` or `SquadDirector`.
3. Add `bool TrySpendWallet(int cost)`. Reject `cost < 0` and `cost > ScrapWallet` without changing anything. Subtract from `ScrapWallet` only. Do not use or extend the unused legacy `TrySpend` (`:206-212`).
4. Raise a simple event when the wallet changes, for the HUD.
5. **HUD placeholder:** change `UI/CombatHud.cs:87` to show `Lv {Level}   XP {Xp}   Scrap wallet {ScrapWallet}`. Add an optional "+N" that fades after about 1 s. Show the same wallet in the printer header (`PrinterStation.cs:151`). Hide the legacy `Scrap` value from the player; you can leave the legacy field for now.
6. Keep `SuppressScrap` behaviour: the training Striker and any suppressed squad add neither XP nor wallet scrap.

### Save and persistence
- The game currently keeps a run in memory in the `DontDestroyOnLoad` `RunState` (`:8-10`, `:57-84`); `PlayerPrefs` is used only for things like seen gear-tears and hair colour. There is no full-run save.
- **Required:** wallet, printer tiers reserved for later (initially 0), owned stolen abilities, ability levels and the return anchor live in `RunState` and survive every scene load.
- `BeginRun` (`:128`) and `ClearRun` (`:171`) reset them to zero/empty. Quit to title calls `ClearRun` (`Flow/PauseMenu.cs:245-249`), which still ends the run.
- **Do not** store the wallet in `PlayerPrefs` separately: a lone wallet value could carry into a new run.
- If a full-run save is added later, serialize XP, wallet earned and spent, credited reward IDs and cleared squads together. Restoring a save must set the wallet directly and **must not** call `AddXp` again.
- To make that possible, add `[Serializable]` snapshot data or methods `CaptureHomeBaseState()` / `RestoreHomeBaseState()`, covered by the tests below. A disk save is not required for this step.

### Retry and checkpoints
- Death, Retry (`Flow/DeathScreen.cs:62-71`, `Player/ThirdPersonPlayerController.cs:593-617`) and pause-menu Restart checkpoint (`PauseMenu.cs:236-243`) keep the current wallet, as they keep XP. Do not reset or refund it.
- Entering a checkpoint (`Greybox/RunCheckpoint.cs`) does not change the wallet.
- Replaying a cleared encounter must not credit again: keep the `_creditedSlots`, collected-cache and cleared-squad guards.

### Acceptance tests
1. Start a fresh run: wallet 0. Collect the home starter cache: XP 30, wallet 30.
2. Kill a robot worth 8: both +8. Clear a squad with bonus 7: both +7. Clear a squad with bonus 0: no change.
3. Defeat each boss: Sector 1 +80, Sector 2 +100, Sector 3 +120, Miyako +120, to both counters.
4. Main route, no optional caches: wallet and XP end at **1,129**. Miyako picked: **842**. Level thresholds and unlock order are unchanged.
5. Optional caches add the same amount to both counters.
6. At level 10, a new reward still increases the wallet.
7. `TrySpendWallet(100)` with 218 leaves wallet 118 and XP unchanged. Spending more than the balance, or a negative amount, changes nothing.
8. Spend, then die and Retry: wallet and XP remain as they were after spending. New run: wallet 0.
9. Capture and restore a snapshot: values match and are not doubled.

### QA checks
- Run one main-route and one Miyako-picked playthrough. Record XP and wallet at each post-boss printer: both 218, 445, 727; main route also 1,014 after Miyako; final 1,129 or 842.
- Check that the HUD counter does not overlap the level-up toast or cover telegraphs.
- Reload a scene after collecting caches: no double credit.

### Placeholder fallback
- A single IMGUI label in `CombatHud.OnGUI` reading `Scrap wallet N`. No pickup animation or new icon is needed.

---

## B. Remove retired upgrades from the printer

### Files
- `Flow/PrinterStation.cs`
- `Flow/RunState.cs`
- `Flow/UpgradeApplier.cs`
- `Greybox/HomeBasePrinterBootstrap.cs`
- `Greybox/Sector1SkybridgeBootstrap.cs`
- `Greybox/GreyboxArenaBootstrap.cs`
- `Greybox/GreyboxPlay.cs`
- `Player/KatanaCombatController.cs`
- Data references only if cleaning up: `Data/SectorData.cs:17`, `Bosses/DuelistContentFactory.cs:23`

### Current behaviour
- `PrinterStation.cs:22-31` lists Tempered Edge, Posture Breaker, Reinforced Plating and Twin Thrusters, retired in GDD §10.4. The UI draws them (`:152-163`), and refining applies them through `RunState.CompletePendingUpgrade` (`RunState.cs:300-311`).
- GDD §10.2: each refinement spends one free charge and raises one owned stolen ability by one level, up to level 3. Level 2 is +20% damage and posture; level 3 is +40% over level 1. No cooldown reduction. Scale only numeric damage for healing or turrets; do not increase Miyako's healing cap.
- `RunState.SignatureAbility` stores only the currently equipped ability.Record every owned ability separately.

### Build
1. Remove the four retired entries, their names, details, max levels and the Twin Thrusters lock message from `PrinterStation`. Remove the unused `NextCost` (`:304-311`).
2. **Free refinement:** list every stolen ability the hero owns. Show name, level and **Refine (free)**. Refining consumes one `RefinementCharge` only through `RunState.TrySpendRefinementCharge` (`:456`). It never changes `ScrapWallet` or `Xp`.
3. **Owned abilities:** add an ordered list in `RunState`. Record each signature inside `RunState.GrantSignature` (`RunState.cs:395`), without duplicates. Keep auto-equipping the newest ability.
4. **Free switching:** add **Equip**, which changes `SignatureAbility` to an owned ability with no charge and no scrap cost. Switching does not reset cooldowns.
5. Store an ability level per owned ability, starting at 1. At level 3, disable Refine and do not consume a charge. With no charges, deny the action and keep the existing denied message.
6. Apply the refinement multiplier at the point where the ability deals HP and posture damage in `KatanaCombatController`. Keep the Heptarch ability cap and modifiers in GDD §10.2.
7. **Gap to handle:** `KatanaCombatController.TryStartSignature` (`:521-545`) has dedicated handlers for Foundry Piston, Pocket Astrolabe, Field Prism and Lantern Exchange; other signature IDs fall through to `TryStartQuickDraw()`. Do not remove any existing control behaviour. Keep those abilities in the list and free to refine so the data is ready, and report which abilities still use the fallback. Do not add new ability moves in this step unless they already exist elsewhere.
8. Keep the 2 s print animation and its events. Commit the refinement when it starts, or complete a pending refinement on scene change as `PrinterStation.FinishOrClearPending` does now. A refinement must never lose a charge or apply twice.
9. Clear or disable the retired stat effects: in `UpgradeApplier.Apply` and the air-dash lines (`Sector1SkybridgeBootstrap.cs:195`, `GreyboxArenaBootstrap.cs:410`, `GreyboxPlay.cs:69`), keep normal base values (air dash charges = 1). If legacy fields are kept as stubs so other code compiles, keep them at 0.
10. **Home-base lift:** `HomeBasePrinterBootstrap.cs:37` unlocks the lift when the starter cache was collected or any retired upgrade is above 0. Replace that condition with `run.CacheCollected("home_starter")`. The lift must still open after collecting the cache.
11. With no owned abilities, show "No stolen abilities yet." and disable Refine. `MenuNav.Move` must not break on an empty list.
12. Leave traversal unlocks unchanged: double jump and acrobatics are passive.

### Acceptance tests
1. Open every printer: none of Tempered Edge, Posture Breaker, Reinforced Plating or Twin Thrusters appears.
2. Before any boss, the printer opens with an empty-state message and closes normally.
3. Defeat the Sector 1 boss: one free refinement charge. Refine her ability: charge −1, ability level 2, wallet and XP unchanged.
4. Refine to level 3 with another charge, then confirm a further refine is denied and consumes nothing.
5. With two owned abilities, switch between them for free at any printer. The equipped ability survives scene loads and Retry.
6. An implemented ability at level 2 deals +20% and at level 3 +40% relative to level 1; cooldowns are unchanged.
7. Skip the print animation, or change scene during it: the refinement applies exactly once.
8. Start a run, collect the home cache, and walk onto the lift: Sector 1 loads.

### QA checks
- Navigate the printer with both keyboard and gamepad.
- Confirm base air-dash count is 1.
- Search the printer UI for the four retired names.

### Placeholder fallback
- Extend the existing IMGUI printer window with a text list of owned abilities and two buttons, **Equip** and **Refine (free)**. If a specific ability's damage hook is not ready, still store its level and log a warning; do not fall back to the retired upgrades.

---

## C. Base link and one-button return

### Files
- New `Flow/HomeBaseTravel.cs`: persistent travel controller and fade overlay.
- `Flow/GameFlow.cs`
- `Flow/RunState.cs`
- `Flow/PrinterStation.cs`
- `Flow/PauseMenu.cs`
- `Flow/FlowBootstrap.cs`
- `Greybox/HomeBasePrinterBootstrap.cs`
- `Greybox/Sector2FoundryBootstrap.cs`
- `Greybox/Sector3ArenaBootstrap.cs`
- `Greybox/Sector4LanternWardBootstrap.cs`
- `Greybox/CradleChamberBootstrap.cs`
- `Greybox/GreyboxPlay.cs`
- `Player/PlayerVitals.cs`
- `Player/ThirdPersonPlayerController.cs`

### Linked printers
| Printer ID | Scene | Source |
|---|---|---|
| `sector2_preboss` — first printer after the Sector 1 boss, because Sector 1 goes directly to Sector 2 | `Sector2_Foundry` | `Greybox/Sector2FoundryBootstrap.cs:158` |
| `sector2_postboss` | `Sector2_Foundry` | `Greybox/Sector2FoundryBootstrap.cs:159` |
| `sector3_postboss` | `Sector3_Arena` | `Greybox/Sector3ArenaBootstrap.cs:73` |
| `sector4_postboss` — not reached when Miyako is picked | `Sector4_LanternWard` | `Greybox/Sector4LanternWardBootstrap.cs:105` |
| `final_approach` — coordinator decision | `Cradle_Chamber` | `Greybox/CradleChamberBootstrap.cs:128` |

Pre-boss printers (`sector1_k1`, `sector3_preboss`, `sector4_preboss`) do not link. The two Sector 2 printers need the Sector 1 boss to be defeated; `sector2_postboss` needs the Sector 2 boss defeated. Use an explicit allow-list on `PrinterStation.printerId`, not a name guess. Visits are optional; after returning, the player continues down the normal route. There is no walking route to or from the base.

### Input
- Put a **Home base** button in the linked printer's UI, reachable with mouse, keyboard and gamepad.
- **Correction to the home-base spec §2.2:** do **not** bind the link to Q / LB. Those are Parry / Guard (GDD §3; `Input/GameInputReader.cs:140`).
- In the base, show a **Return to route** button in the base printer UI and a return pad at (4, 0, 13). Press **E / RB** on the pad. Also allow E / RB to return from the base arrival spot (0, 0.9, 4), within 2 m. One press is enough, with no confirmation dialog.

### Going to the base
1. Validate: run active, hero alive, no transition already running, no gear-tear, death screen, pause or boss fight. Before fading, check that `HomeBase_Printer` is enabled in Build Settings with `Application.CanStreamedLevelBeLoaded`. All needed scenes are currently enabled.
2. Finish any pending refinement once (`PrinterStation.FinishOrClearPending`) and close the printer UI.
3. Save one return anchor in `RunState`:
   - origin scene name and `printerId`;
   - the hero's current position if it is grounded, otherwise the printer's `standingSpot` position; save the hero's rotation and camera yaw;
   - the route checkpoint: `CheckpointId`, `CheckpointScene`, `CheckpointPosition`, plus the player's own `_spawnPosition` (`Player/ThirdPersonPlayerController.cs:78-81`);
   - HP, posture, Focus and curse stacks. Add a capture/restore method to `PlayerVitals.cs`; the properties at `:29-40` are currently read-only;
   - remaining ability and quick-draw cooldowns where they are stored on the scene player.
4. Lock gameplay input, movement and pause. Fade to black over **0.35 s** using unscaled time.
5. Load the scene through `GameFlow.Load` or an async variant that does the same cleanup (`Flow/GameFlow.cs:21-29`). Keep the fader alive across scenes (`DontDestroyOnLoad`), like `FlowBootstrap`.
6. Wait until the destination bootstrap has created the player, for one or two frames after the scene loads. Restore vitals, reset the camera behind the hero, fade in over **0.35 s**, then release input.

### In the base
- `HomeBasePrinterBootstrap.Awake` (`:12-32`) calls `UseCheckpointForScene(GameFlow.HomeBaseScene)`, and the base checkpoint trigger at Z = 2 (`:84-92`) sets K1. During a visit, **do not overwrite the saved route checkpoint**. Skip those checkpoint writes while a return anchor exists, or restore the saved checkpoint afterward. Save the route checkpoint independently either way.
- Arrive at the base entrance (0, 0.9, 4).
- **Lift soft-lock:** `HomeBasePrinterBootstrap.Update` (`:45-49`) sends the hero to Sector 1 and resets the checkpoint to CP0 whenever Z ≥ 17. During a return visit, disable that behaviour. Either block the lift or make stepping onto it offer the same return; the simplest safe choice is to make it do nothing during a visit. The first visit after T0, with no return anchor, keeps the normal lift to Sector 1.
- The base has no enemies. If the hero falls below the fall height or dies in the base, respawn at the base entrance and keep the return anchor.

### Returning to the route
1. One button press starts the same fade and loads exactly `returnScene`.
2. **Restore the checkpoint before spawning.** Several bootstraps currently choose their spawn from checkpoints:
   - `Sector2FoundryBootstrap.cs:24-33` and `Sector4LanternWardBootstrap.cs:31-40` use the scene's checkpoint.
   - `Sector3ArenaBootstrap.cs:25-30` resets the checkpoint to `S3_ARENA` and spawns at (0, 0.9, −18).
   - `CradleChamberBootstrap.cs:48-52` uses `ResolveSpawn`; if the checkpoint scene differs, it sets `FINAL_APPROACH`.
   - First restore the saved checkpoint in `RunState`, then make each bootstrap skip its initial checkpoint override during a return. Spawn the hero at the saved position; `GreyboxPlay.EnsurePlayer` (`:13-43`) also sets the player's respawn point to the spawn position, so afterward call `SetCheckpoint` with the **saved checkpoint position**.
3. Disable and re-enable the `CharacterController` when teleporting, and zero the hero's velocity.
4. Clear the return anchor only after the hero is placed successfully. A second return press must not start another load.

### State preservation on reload
- **Defeated bosses must stay defeated.** `Sector3ArenaBootstrap.EnsureConductor` (`:132-147`) always creates a new Conductor. Add a run-state set of defeated sectors, recorded in `GearTearSequence.Acquire`, and do not respawn the Sector 3 boss after defeat, or restore it as defeated. Restore the arena exits and barriers to their open, post-boss state.
- Sector 2 already skips its boss when `AcrobaticsUnlocked` (`Sector2FoundryBootstrap.cs:328-332`). Before that boss, the `sector2_preboss` visit must leave the Sector 2 boss available and unchanged.
- Sector 4 restores Miyako's defeat (`Sector4LanternWardBootstrap.cs:338-341`). Its exit depends on that state (`:220-229`).
- Cleared squads stay cleared and collected caches stay collected. Do not grant boss rewards, refinement charges or gear-tear sequences again.
- If Sector 3 is reloaded with no boss, the exit at X ≥ 36 (`Sector3ArenaBootstrap.cs:41-55`) must still lead to `Sector4Route.AfterSector3()`.
- Restore HP, posture, Focus and curse stacks on both legs. Travel itself does not heal. Do not let a new player object created by `EnsurePlayer` act as a free heal.
- Do not restart boss intros or story comms because of a base visit.

### Checkpoints and Retry
- After returning, Retry goes to the restored route checkpoint, as normal.
- **Pause → Restart checkpoint** while in the base during a visit: perform a return to the saved route checkpoint instead of reloading the base. On the route it works as before.
- Quitting to title during a visit ends the run and clears the anchor. A new run starts with no anchor.

### Soft-lock guards
- Use one travel state: `Idle` → `FadingOut` → `Loading` → `FadingIn` → `Idle`. Ignore additional presses in every state except `Idle`.
- If the destination scene is missing, do not start; keep the player where they are and show a short message.
- If loading throws or the destination player is not ready within **10 s** of unscaled time: 
  - on the way to the base, load the saved origin scene and restore the origin anchor;
  - on the way back, load the saved origin scene and place the hero at the saved checkpoint;
  - if the exact printer no longer exists, use the printer's standing spot, then the saved checkpoint.
- If a base save/state has no valid return anchor during a visit, show Return anyway and send the hero to the last route checkpoint if one exists. Never leave the hero in the base without a way out.
- Always restore on success **and** failure: remove the black overlay, set `Time.timeScale = 1`, enable gameplay input, reset `PrinterStation` statics (`BlocksCombatInput`, `IsOpen`), enable the gameplay camera, and lock the cursor.
- Treat the triggering key as consumed until it is released, so the same press cannot open another printer, attack or trigger a second transfer.
- Block the fade overlay's clicks. Do not allow pausing to change travel state mid-transition.
- Only the travel controller may clear the anchor. Normal scene exits beyond a printer must not be reachable from the base.

### Acceptance tests
1. From each of the five linked printers, go to the base and return: one press each way, with fades. The hero returns to the same scene and printer, within 0.1 m of the saved position, with the saved facing.
2. After each return, `CheckpointId`, `CheckpointScene`, `CheckpointPosition` and the player's respawn position equal the values before leaving. Die after returning: Retry places the hero at that checkpoint.
3. Pre-boss printers show no Home base button.
4. Repeat three round trips from the Sector 3 post-boss printer: the Conductor does not respawn, rewards are not repeated, and the exit still leads to Sector 4 or the final approach according to the pick.
5. Walk onto the base lift during a visit: the hero is not sent to Sector 1. On the first visit after T0, the lift still goes to Sector 1.
6. HP, posture, Focus, wallet, XP, refinement charges and equipped ability are unchanged by a round trip.
7. Press travel and return repeatedly during a fade: only one scene load happens.
8. Simulate a missing scene or a load timeout: the hero ends up at a safe location with input, camera and cursor restored.
9. A Miyako-picked run can use `sector3_postboss` and `final_approach`; it never needs `sector4_postboss`.

### QA checks
- Test with keyboard/mouse and gamepad, including opening the printer with E and confirming that the link button works.
- Confirm pressing Q or LB near a linked printer still only parries.
- Check for duplicate cameras, HUDs, players or fade overlays after several trips.
- Check that the black overlay never remains after a transition and that low frame rates or paused time cannot stall the fade.
- Confirm no duplicate rewards in the wallet totals at the end of both routes.

### Placeholder fallback
- Use only the printer UI buttons, with no return pad.
- Use an IMGUI full-screen black rectangle on the persistent travel object for the fade. If the fade fails, use an instant cut, while keeping all checkpoint and state restoration.
- A flat cyan square on the base floor is enough for the return pad.

---

## Done for the whole brief
- Parts A, B and C compile and their acceptance tests pass.
- One full run on each route ends at **1,129** or **842** XP and wallet scrap before spending, or at that amount minus spending.
- Report any ability that still falls back to the quick draw, and any scene whose reload needed an extra fix.
- Log AI tools used in `AI_DISCLOSURE.md`.
