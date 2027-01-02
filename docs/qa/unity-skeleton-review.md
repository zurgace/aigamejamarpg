# Unity skeleton static review

reviewed at 2027-01-01 08:42 AM EST (America/Detroit), commit 1a23b88

Reviewed commit: `1a23b885bdae24da9eebe5d4075642cccc211af7`, "Add Unity 6.7 LTS URP project skeleton and greybox prototype", Jan 1, 2027, 8:36:13 AM EST, on `claude-mode`.

The branch tip later moved to `e09f56fbaf53a8ad738f6ca2902ffe1ed60396b9` (8:40 AM EST). `git diff 1a23b88 origin/claude-mode -- Assets Packages ProjectSettings docs/unity-setup.md .gitignore .gitattributes` is empty, so the Unity project is the same at the tip.

This is a static review. The project was not opened in the Unity Editor, and Play Mode was not run. The setup doc says the scripts compiled with the 6000.7.1f1 Roslyn compiler (`docs/unity-setup.md:34`, `:170-176`). That compile was not repeated here, because the Unity reference assemblies are not on this machine. Nothing was committed, pushed, or opened on GitHub.

Specs read: `docs/design/player-controller-tuning.md`, `boss1-duelist-spec.md`, `sector1-greybox-spec.md`, `GDD.md`, and `overview-2027-01-01.md`.

## Verdict

**No Blocker found for opening the project.** The scene, meta files, package files, and pipeline assignments are internally consistent. First open is likely to succeed and produce a project that compiles, with some package-lock and asset reserialization possible.

**The greybox is not yet a faithful prototype of the controller and Boss #1 specs.** Several Major gameplay bugs are visible in the code, and Boss #1 itself is not implemented. Play Mode is still required before calling the skeleton working.

## Findings

### Blocker

None found in the static files.

### Major

1. **Deathblow invulnerability is cleared every frame by movement.** `PlayerVitals.IsInvulnerable` is set true for the deathblow (`Assets/_Game/Scripts/Player/KatanaCombatController.cs:339-340`) and cleared when it ends (`:351-352`). `ThirdPersonPlayerController.MoveController` overwrites the same flag with the dash-only value on every movement update (`Assets/_Game/Scripts/Player/ThirdPersonPlayerController.cs:293-294`). The deathblow therefore does not keep the player invulnerable for its 0.90 s, contrary to the deathblow rule in `player-controller-tuning.md:260`.

2. **Releasing Parry ends the parry window.** `KatanaCombatController.UpdateParry` sets `_parryHeldTime = -1` as soon as Parry is released (`Assets/_Game/Scripts/Player/KatanaCombatController.cs:157-160`). The specs say a tap keeps the window active for its full duration, and Guard starts only if Parry is still held after the window (`player-controller-tuning.md:209`, `boss1-duelist-spec.md:69`). A quick tap will miss a hit that lands later inside the 0.20 s window.

3. **Dash i-frames stop when the dash movement ends.** Invulnerability requires `IsDashing` (`ThirdPersonPlayerController.cs:18-19`). The dash ends at `dashDuration` 0.18 s (`:212-214`, `MovementTuning.asset:28`), so the flag cannot stay true through `dashIFrameEnd` 0.22 s (`MovementTuning.asset:31`). The spec keeps i-frames from 0.05 s to 0.22 s, including 0.04 s after movement ends (`player-controller-tuning.md:57`, `boss1-duelist-spec.md:106`).

4. **Holding Parry during attack startup or active frames freezes the attack.** After updating the parry, the combat update returns early when Parry is pressed or Guard is active and the attack is not idle or in recovery (`KatanaCombatController.cs:85-90`). That skips `TickAttack`, so the attack timer does not advance while Parry is held. The spec disallows cancelling startup or active frames, and says to buffer the input instead (`player-controller-tuning.md:72`).

5. **The dummy can be killed by normal hits, and Boss #1 is not in the project.** `TestDummyEnemy.ReceiveAttack` reduces HP and calls `Shutdown` at 0 HP even when the dummy is not broken (`Assets/_Game/Scripts/Enemies/TestDummyEnemy.cs:101-105`). The boss spec says only a deathblow kills a boss, and a boss at 0 HP enters a forced break instead (`boss1-duelist-spec.md:31`, `player-controller-tuning.md:260`). There is no boss script, boss data, phase logic, or three-perfect-parry stagger. `docs/unity-setup.md:165` lists bosses as not built. This is a coverage gap for the Boss #1 review, not a claim that the dummy was meant to be the boss.

6. **Wall-run can start from any collider, including the player.** Detection uses `wallRunMask = ~0` (`MovementTuning.cs:39`, `MovementTuning.asset:39-41`) and does not check a tag (`ThirdPersonPlayerController.cs:235-238`). The scene tags the wall `WallRun` (`Assets/_Game/Scenes/Greybox_Arena.unity:563`) and puts it on layer 8 (`:561`), but the code uses neither. The spec limits wall-runs to surfaces tagged `WallRunnable` (`player-controller-tuning.md:110`). The side ray starts at the player center plus 1 m (`:227`) and is 0.7 m long, while the CharacterController radius is 0.4 m (`Greybox_Arena.unity:1098`). A ray that starts inside the player's own controller is normally ignored by Unity, but a ray that starts on the capsule boundary can hit it. This needs a Play Mode check.

### Minor

7. **Player death has no recovery.** At 0 HP the player cannot act (`ThirdPersonPlayerController.cs:68-72`), and respawn only happens after falling below Y -20 (`:97-98`, `:320-327`). There is no death or retry flow.

8. **Several tuning values differ from the controller spec.**

| Item | Project | Spec |
|---|---|---|
| Turn rate | 720°/s (`MovementTuning.asset:19`) | 900°/s (`player-controller-tuning.md:15`) |
| Ground stick | -4 m/s (`MovementTuning.cs:42`) | -2 m/s (`player-controller-tuning.md:23`) |
| Capsule | height 2, radius 0.4 (`Greybox_Arena.unity:1097-1098`) | 1.80 m, 0.35 m (`player-controller-tuning.md:22`) |
| Step offset | 0.3 (`Greybox_Arena.unity:1100`) | 0.35 m (`player-controller-tuning.md:21`) |
| Wall-jump height | 2.0 (`MovementTuning.asset:38`) | 2.2 m (`player-controller-tuning.md:121`) |
| Light / heavy range | 2.1 / 2.4 (`CombatTuning.asset:57-58`) | 2.2 / 2.5 m (`player-controller-tuning.md:180`) |
| Jump launch | `sqrt(2 * 30 * 2.2)` ≈ 11.49 m/s (`ThirdPersonPlayerController.cs:159`) | 11.579 m/s, rising gravity 30.471 (`player-controller-tuning.md:35`) |
| Fall respawn | no HP loss (`ThirdPersonPlayerController.cs:320-327`) | lose 10% HP (`player-controller-tuning.md:149`) |
| Air dash | vertical velocity set to 0 and not restored (`ThirdPersonPlayerController.cs:202-203`) | restore the vertical velocity from before the dash (`player-controller-tuning.md:91`) |
| Dash exit | planar speed × 0.35 (`ThirdPersonPlayerController.cs:215-216`) | resume pre-dash speed, or 0 with no input (`player-controller-tuning.md:63`) |

9. **Wall-run behavior is simplified.** Downward drift is a constant 1.2 m/s (`MovementTuning.asset:35`) instead of the spec curve (`player-controller-tuning.md:118`). Entry does not check approach angle, minimum speed, or height above the ground (`ThirdPersonPlayerController.cs:220-232`). There is no same-wall or opposite-wall chain limit.

10. **Combat gaps versus the specs.** There is no hit-stop (`docs/unity-setup.md:164`). Attacks do not slow movement. The attack overlap is a sphere, not a 100° front arc (`KatanaCombatController.cs:291`, `player-controller-tuning.md:180`). `heavyHoldThreshold` is stored (`CombatTuning.cs:56`) but unused. Lock-on only snaps camera yaw (`ThirdPersonCameraRig.cs:92-97`) and acquires within 25 m (`ThirdPersonCameraRig.cs:21`) rather than 15 m (`player-controller-tuning.md:293`). The player does not face the lock-on target.

11. **Input is polled in `Update`, and script order is not set.** `GameInputReader` samples presses in `Update` (`GameInputReader.cs:58-73`). All script metas use `executionOrder: 0`. If combat or movement runs before the input reader in a frame, a press is seen one frame late. The windows use `Time.deltaTime`, so they are frame-rate independent in seconds, but a one-frame delay is about 16.7 ms at 60 FPS inside a 100 ms perfect window. The spec prefers event timestamps (`player-controller-tuning.md:684`).

12. **No Input Actions asset.** Bindings are created in code (`GameInputReader.cs:6-9`, `:76-106`). `docs/unity-setup.md:83` says this. Active Input Handling is Input System Package only (`ProjectSettings/ProjectSettings.asset:980`, value 1). There is no rebinding asset. This is acceptable for the prototype, but it is not an actions-asset wiring.

13. **Camera differs from the spec and has no collision.** Pivot height is 1.4 m (`ThirdPersonCameraRig.cs:47`) versus 1.5 m, shoulder offset 0.4 (`:68`) versus 0.35, default pitch 12° (`:29`) versus 15°, and pitch clamp -25° to 55° (`:19-20`) versus -30° to 65° (`player-controller-tuning.md:287-290`). There is no camera collision pull-in. The scene camera has no `CinemachineBrain`; the rig adds one at runtime (`ThirdPersonCameraRig.cs:59-60`).

14. **`packages-lock.json` omits `com.unity.splines`.** Cinemachine 6.7.0 lists `com.unity.splines` 2.8.4 as a dependency (`Packages/packages-lock.json`, cinemachine entry), but splines is not a lock entry. Package Manager will likely add it on first open and rewrite the lock file. `docs/unity-setup.md:50` already warns that the lock file may be rewritten.

15. **Default volume profile contains missing-script entries.** `Assets/_Game/Settings/URP/DefaultVolumeProfile.asset` is the URP default profile (`UniversalRenderPipelineGlobalSettings.asset:452`). It contains `m_Script: {fileID: 0}` entries named `CopyPasteTestComponent2` (`:56-57`), `VolumeComponentSupportedEverywhere` (`:257-258`), `CopyPasteTestComponent3` (`:432-433`), and `VolumeComponentSupportedOnAnySRP` (`:1048-1049`). These look like template leftovers and may log missing-script warnings. The scene uses `SampleSceneProfile` instead (`Greybox_Arena.unity:421`), which has Bloom, Vignette, Tonemapping, and disabled MotionBlur.

16. **Unused template pipeline asset.** `PC_RPAsset` and `PC_Renderer` are committed but not assigned in Graphics or Quality. Graphics uses Medium (`ProjectSettings/GraphicsSettings.asset:40`).

17. **Windows architecture is not written explicitly.** `platformArchitecture` and `scriptingBackend` are empty (`ProjectSettings/ProjectSettings.asset:883-884`), so Unity uses its defaults. There is no Windows build script or export preset. `docs/unity-setup.md:41` and `:168` say a Windows build was not verified.

18. **`.gitkeep` files are imported as assets.** `Assets/_Game/Art/.gitkeep`, `Audio/.gitkeep`, and `Prefabs/.gitkeep` each have a `.meta`. Unity will import them as default assets. Harmless, but they are extra files in the Project window.

19. **Player layer and dummy layer are set, but attack and wall masks ignore layers.** Player is layer 6 (`Greybox_Arena.unity:1005`), dummy is layer 7 (`:1178`), wall is layer 8 (`:561`). `hitMask` is everything (`Greybox_Arena.unity:1161-1163`).

## What checks out

### Folder structure

The Unity project is at the repository root. `Assets/_Game/` contains `Art/Materials`, `Audio`, `Prefabs`, `Scenes`, `Scripts` (Combat, Data, Enemies, Greybox, Input, Player, UI), and `Settings` including `Settings/URP`. `Packages/` and `ProjectSettings/` are present. This matches `docs/unity-setup.md:85-95`.

### Version and packages

- `ProjectSettings/ProjectVersion.txt:1-2`: `6000.7.1f1` (changeset `d6f3d73be958`).
- `Packages/manifest.json`: URP `17.7.0`, Input System `6.7.0`, Cinemachine `6.7.0`, uGUI `2.7.0`, plus Rider `3.0.40`, Visual Studio `2.0.28`, Collab Proxy `2.13.6`, and the vectorgraphics module. The versions match the 6.7 naming used by the setup doc. They were not resolved by Package Manager here.
- Lock file sources are `builtin` or `https://packages.unity.com`. No absolute local package paths.

### Render pipeline and quality

| Level | Quality pipeline | Renderer | Notable settings |
|---|---|---|---|
| Low | `Low_RPAsset` (`QualitySettings.asset:51`) | `Low_Renderer` (`Low_RPAsset.asset:20`) | render scale 0.85, MSAA off (`m_MSAA: 1`), shadows 1024, 2 cascades, distance 28, soft shadows off, SSAO not in the feature list and inactive |
| Medium | `Medium_RPAsset` (`QualitySettings.asset:104`) | `Medium_Renderer` | render scale 1, MSAA 2x, shadows 2048, 3 cascades, distance 40, soft shadows on, SSAO active and downsampled |
| High | `High_RPAsset` (`QualitySettings.asset:157`) | `High_Renderer` | render scale 1, MSAA 4x, shadows 4096, 4 cascades, distance 60, additional-light shadows on, SSAO active at full resolution |

Default Standalone quality is Medium (`QualitySettings.asset:179`, `m_CurrentQuality: 1` at `:7`). Graphics default pipeline is the Medium asset (`GraphicsSettings.asset:40`). These are reasonable starting points for 60 FPS on an RTX 2070, but they have not been measured (`docs/unity-setup.md:141`).

All three quality levels use Forward+ (`m_RenderingMode: 2` on the renderers). vSync is 0 on each level.

### Player settings

- Company `Green Hills`, product `AI Game Jam ARPG` (`ProjectSettings.asset:16-17`).
- Linear color space (`m_ActiveColorSpace: 1`, `:51`).
- Active Input Handling: Input System Package (`:980`).
- Bundle version `0.1.0` (`:162`).
- Standalone application identifier is still the template value `com.Unity-Technologies.URP-Blank` (`:184`). Minor leftover.
- Build Settings contains one enabled scene, `Assets/_Game/Scenes/Greybox_Arena.unity`, GUID `afc0e5e10cdf18196693b492bfa36f88` (`EditorBuildSettings.asset:7-10`), matching the scene meta.
- Asset serialization is Force Text (`EditorSettings.asset:7`, value 2). Version control mode is Visible Meta Files (`VersionControlSettings.asset:6`).

### Meta files and YAML

- Every file and folder under `Assets/` has a `.meta`, and there are no orphan metas.
- All GUIDs are 32 lowercase hex characters and unique.
- Scene component lists match the components' `m_GameObject` references. Local `fileID` references resolve. SceneRoots lists all 13 root transforms.
- Script references in the scene point at the matching script metas, and tuning references point at `CombatTuning.asset` and `MovementTuning.asset`.
- Material shader GUID `933532a4fcc9baf4fa0491de14d08ed7` is the URP Lit shader used by the template. Package script GUIDs on the camera, light, volume, and URP assets are external to the project, which is expected.
- `m_ObjectHideFlags` is present on scene and asset objects. `TagManager.asset` has no hide-flags field, which is normal for that type.
- Tuning assets serialize the same field names as their scripts, and the script GUIDs match.

### Git ignore and LFS

- `.gitignore` ignores `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build/`, and `Builds/` at the root and one folder down.
- No Unity binaries were added under `Assets/`. The only non-text files there are empty `.gitkeep` files.
- `ProjectSettings/NavMeshAreas.asset` is an LFS pointer because of `*[Nn]av[Mm]esh*.asset` (`.gitattributes:31`). The LFS object is valid YAML. A clone without LFS would see the pointer text.
- Existing art and audio elsewhere in the repo are LFS pointers, as intended.

### docs/unity-setup.md

The version, package table, first-open steps, input handling, controls, folder layout, and quality table match the project. The doc correctly says the editor never opened the project and Play Mode was not run (`:26-41`). It says Low has no SSAO, Medium has downsampled SSAO, and High has full SSAO (`:137-139`), which matches the renderer assets.

Small mismatches:

- It says the bootstrap rebuilds missing pieces and the scene is the source of truth (`:129`). The scene already contains the floor, wall, platforms, player, dummy, camera rig, HUD, and bootstrap, so the bootstrap mainly rewires tuning.
- Sprint is documented on Left Ctrl (`:107`, `:114`). The controller spec describes optional sprint while holding Dash, disabled by default (`player-controller-tuning.md:19`). The doc explains the Ctrl choice.
- Wall-run is listed as working prototype code (`:149`), but detection ignores the wall tag and layer, as noted above.

## Mechanics coverage

| Spec area | In the skeleton |
|---|---|
| Run, sprint, acceleration, camera-relative move | Yes, with the value differences above |
| Jump, coyote, buffer, variable jump | Yes |
| Dash and one air dash | Yes, but i-frames end at 0.18 s |
| Wall-run and wall jump | Partial, and detection is too broad |
| Double jump, grind rails, ledge mantle, slide | Not built (`docs/unity-setup.md:161`) |
| Light 3-hit combo, heavy, combo buffer | Yes |
| Parry perfect 0-0.10 s, normal to 0.20 s, guard after, 140° arc, spam shrink | Timings and arc are present (`CombatTuning.asset:21-27`). Tap release cancels the window |
| White / red telegraphs | Dummy alternates them (`TestDummyEnemy.cs:150-173`) |
| Posture, stagger, deathblow prompt | Yes for player and dummy |
| Boss #1 phases, forced break, deathblow-only kill | Not built |
| Hit-stop, animation, audio | Not built |

Parry values in `Assets/_Game/Settings/CombatTuning.asset`: perfect window 0.10 s (`:21`), normal window end 0.20 s (`:22`), spam window 0.30 s (`:23`), spam shrink 0.30 (`:24`), minimum window 0.08 s (`:25`), recovery 0.60 s (`:26`), arc 140° (`:27`).

## First open

Likely to open. Watch for:

- Package Manager adding `com.unity.splines` and rewriting `packages-lock.json`.
- Missing-script warnings from the default volume profile.
- URP asset upgrade prompts if the hand-authored serialized versions differ from what 6000.7.1f1 writes.
- Import of the `.gitkeep` files.

Then check the Console, open `Assets/_Game/Scenes/Greybox_Arena.unity`, and test Play Mode, including the Major items above.


## Re-review 8:54 AM EST, commits 929206d / 14c2a6c / bb73834

Fresh fetch of `origin/claude-mode`. Tip is `bb7383441ac223f9636aa2036af5e1f8c67cafed`, "Add modeler notes for key locations 01, 03, 04", Jan 1, 2027, 8:53 AM EST. Fix commit `929206d` is "Fix QA majors 1-6; update smoke test" (8:47 AM EST). Boss commit `14c2a6c` is "Boss #1 Duelist prototype" (8:48 AM EST). `git diff --stat 14c2a6c origin/claude-mode -- Assets Packages ProjectSettings docs/unity-setup.md docs/qa/smoke-test-first-open.md` is empty, so the Unity project, setup doc, and branch smoke test at the tip match `14c2a6c`.

This is still a static review. Play Mode has never run. The earlier compile check was not repeated. Nothing was committed, pushed, or opened as a pull request.

Boss spec used: `docs/design/boss1-duelist-spec.md`, which matches `docs/design/boss1-duelist-spec.md` at the tip. That spec was updated after `14c2a6c` (GDD v0.5 timing). The local design copy matches the tip.

### Verdict

**No first-open blocker found.** The Splines lock gap and the volume profile's missing-script entries are fixed. The six earlier majors are fixed in code, with no regression found in those paths.

**Boss #1 is a playable-looking prototype, not a spec-complete fight.** It is spawned by the bootstrap, not saved in the scene. Several spec behaviors are missing or wrong, and the test dummy is still in the arena. Play Mode is still required.

### The six earlier majors

1. **Deathblow invulnerability overwritten by movement — fixed.** `PlayerVitals` now stores separate flags (`Assets/_Game/Scripts/Player/PlayerVitals.cs:14-23`, `:41-47`). `IsInvulnerable` is true if any flag is set (`:14`). The deathblow sets and clears only the Deathblow flag (`KatanaCombatController.cs:379`, `:390`, and `CancelCombat` at `:410-411`). Movement calls `SyncInvulnerability` (`ThirdPersonPlayerController.cs:355-358`), which writes only the Dash flag (`:254-257`). `ResetVitals` clears all flags (`PlayerVitals.cs:95`).

2. **Releasing Parry ended the window — fixed.** The window is tracked by `_parryWindowActive` and `_parryElapsed` (`KatanaCombatController.cs:34-36`). `UpdateParry` advances the window until it passes the normal-window end, whether or not Parry is held (`:155-166`). Release only clears guard after the window, and only when the window is no longer active (`:168-173`). A tap can still cover a hit later inside 0.20 s.

3. **Dash i-frames ended at 0.18 s — fixed.** A separate `_dashIFrameTimer` starts at dash start (`ThirdPersonPlayerController.cs:35`, `:203`) and is advanced every update by `TickDashIFrames`, including after dash movement ends (`:71`, `:240-250`). `IsInvulnerable` uses that timer against `dashIFrameStart` and `dashIFrameEnd` (`:18-20`).

4. **Holding Parry during attack startup or active froze the attack — fixed.** The early return is gone. A parry press during startup or active is buffered (`KatanaCombatController.cs:87-91`). `BufferInputs` and `TickAttack` still run (`:99-100`). The buffered parry starts when the attack is idle or in recovery (`:102-106`). Recovery can still be cancelled by a parry press (`:92-97`).

5. **Dummy killed by normal hits, and Boss #1 absent — fixed for the dummy, and the boss now exists.** `TestDummyEnemy.ReceiveAttack` clamps HP at 0 and enters a break instead of shutting down (`TestDummyEnemy.cs:90-101`). `IsAlive` is `!_shutdown` (`:19`). Only `ReceiveDeathblow` shuts the dummy down (`:133-137`). Boss #1 is added in `14c2a6c` and is reviewed below. The boss also dies only by deathblow.

6. **Wall-run used all layers and ignored the wall tag — fixed.** `wallRunMask` is `1 << 8` (`MovementTuning.cs:40`, asset bits 256 at `MovementTuning.asset:40-42`). Tags are `WallRunnable` with fallback `WallRun` (`MovementTuning.cs:41-42`, asset `:43-44`). `TryFindWall` starts the ray outside the capsule, rejects the player, and requires `IsWallRunSurface` plus a mostly vertical normal (`ThirdPersonPlayerController.cs:284-304`). The scene wall is layer 8 and tag `WallRunnable` (`Greybox_Arena.unity:561-563`). Both tags exist in `TagManager.asset`.

No regression found in these six paths. One leftover: the wall-run ray origin is `transform.position + up * 1.0` (`ThirdPersonPlayerController.cs:276`), while the capsule height is 1.8, so the ray starts about 0.1 m above the capsule top. The wall is 6 m tall, so this should still hit `WallRunWall`. Play Mode should confirm it.

Related tuning from `929206d` now matches the earlier mismatch list: turn speed 900, rising gravity 30.471, ground stick 2, capsule 1.8 / 0.35, step offset 0.35, wall-jump height 2.2, light range 2.2, heavy range 2.5, fall respawn 10% HP (`MovementTuning.asset`, `CombatTuning.asset`).

### Boss #1 Duelist

Spawn: `GreyboxArenaBootstrap.Awake` calls `EnsureDuelist` (`GreyboxArenaBootstrap.cs:31`, `:125-153`). It creates a capsule named `Lian_Duelist` at `(0, 0.9, 6)` on layer 7 and adds `DuelistBossController`. There is no boss prefab and no boss object in `Greybox_Arena.unity`. `Assets/_Game/Prefabs/` still has only `.gitkeep`. Data is created at runtime by `DuelistContentFactory`, not from saved assets.

What matches the spec:

- Two segments, 300 HP each, posture max 100 (`DuelistContentFactory.cs:19-21`, `BossData.cs` defaults).
- Phase 2 starts only from a deathblow on segment 1 (`DuelistBossController.cs:221-239`). HP 0 enters ForcedBroken and does not change phase (`:155-160`, `:545-552`).
- Forced break has no timeout (`:139-141`). A normal break lasts `postureBreakSeconds` 2.5 s, then resets posture and grants 1.0 s armor (`:133-137`, `:554-559`).
- Posture regen 6/s after 3 s, halved below 30% HP (`BossData.cs` defaults, `DuelistBossController.cs:561-573`).
- Three perfect parries stagger for 1.5 s. Armor blocks posture gain and the perfect-parry count (`:177-207`). Guard or hit resets the streak (`PlayerVitals.cs:131-141`, boss `:209-211`).
- Attack frame data matches the shared attack table: blade combo startups 36/24/48 and phase-2 36/21/45, dash charge 48/18/54, sweep 42/12/45, thrust 42 then 20s and final 48, leap 54/8/66 (`DuelistContentFactory.cs:84-160`). Damage and boss posture values match, including final thrust 24 normal / 36 perfect.
- AI ranges, weights, and cooldowns match the proposed table (`:58-65`). The same move is not chosen a third time if another move is valid (`DuelistBossController.cs:300-345`).
- White and red telegraphs tint the capsule and drive the HUD text (`:507-515`, `CombatHud.cs`).
- Deathblow ranges: normal break uses `deathblowRange` 2.2 m; forced break uses 6.0 m (`KatanaCombatController.cs:345-356`).
- Timers use `Time.deltaTime` and frame counts divided by 60, so they are frame-rate independent in the same way as the player code.
- New scripts have `.meta` files with valid unique GUIDs. Across `Assets/`, no missing `.meta` and no duplicate GUID. No new binary under `Assets/`. LFS is still only `ProjectSettings/NavMeshAreas.asset`.

Remaining boss problems:

**Major**

1. **The test dummy is still spawned in the boss arena.** The dummy is in the scene at `(0, 1, 2)`, between the player at `(0, 0.9, -4)` and Lian at `(0, 0.9, 6)`. It still attacks. Lock-on and deathblow targeting consider both the dummy and the boss (`ThirdPersonCameraRig.cs`, `KatanaCombatController.cs:350-356`). The first Play Mode boss test can hit, lock, or deathblow the dummy instead of Lian.

2. **Dash charge is cleared by a very small hop.** The spec says a player whose feet are above 1.0 m clears the charge. The player transform is the capsule center (`m_Center` is 0, height 1.8, spawn y 0.9), so feet are `position.y - 0.9`. The charge check skips the hit when `player.position.y > 1.0f` (`DuelistBossController.cs:464-468`), which is feet above about 0.1 m. The charge also ignores its 1.8 m width and uses a 1.6 m distance from the boss center (`:468`).

3. **Player death still has no retry, and the boss is not reset.** At 0 HP the player cannot act (`ThirdPersonPlayerController.cs:74-78`). Only falling below the respawn height moves the player (`:103-104`, `:384-396`). The spec resets the boss to Phase 1, both segments, and posture 0 on retry (`boss1-duelist-spec.md` §7.4). This was a minor in the skeleton review. It now blocks a boss retry.

**Minor / prototype gaps**

- Intro is 1.0 s (`DuelistBossController.cs:247-248`), not the 5.33 s first intro.
- Phase transition uses the default `phaseTransitionSeconds` 2.0. The factory does not set it. The spec measures 2.67 s from the start of the non-final deathblow, so the transition after the 0.90 s deathblow is about 1.65–1.77 s. The player is not made invulnerable during the transition.
- `ReceiveDeathblow` runs at the end of the 0.90 s (`KatanaCombatController.cs:383-388`). The spec says the segment is removed at 0.40 s by `OnDeathblowImpact`.
- No perfect-parry recoil, no tracking lock before the active frames (`FacePlayer` runs through the move, `DuelistBossController.cs:389`), no Phase 2 link after blade combo 3, no anti-turtle, no strafe, and the first attack is not forced to Blade combo.
- Thrusts are narrow arcs (20°), not lines. Sweep and leap add 1.0 m to the height check and compare the capsule center (`:457-462`). A full jump still clears the sweep and does not clearly clear the leap, but the thresholds are approximate.
- Cooldown starts when the move is chosen, not when it ends.
- Boss movement writes `transform.position` and does not stop at arena bounds. The boss capsule collider stays, so the player can collide with it.
- No defeat rewards, exit, or shutdown sequence beyond a tint and banter string.
- Arena is the 40 m greybox floor, not the 24 m circular boss platform.

### First-open risks

- **Splines lock entry: fixed.** `Packages/packages-lock.json` now contains `com.unity.splines` 2.9.2, `com.unity.mathematics` 1.4.0, and `com.unity.settings-manager` 2.1.2. Cinemachine 6.7.0 depends on splines 2.9.2.
- **Volume profile missing scripts: fixed.** `929206d` removed the `m_Script: {fileID: 0}` test components from `DefaultVolumeProfile.asset`. The profile's component list has no missing references. `ProjectSettings/ProjectAuditorSettings.asset:12` still has `m_Script: {fileID: 0}`, which is an editor settings object, not a scene script.
- **Reserialization: still possible.** The project has never been opened, so Unity may still rewrite hand-authored assets or the lock file. That is a record-and-review item, not a known blocker.
- Scene script GUIDs for the gameplay scripts resolve to local `.meta` files. The other scene script GUIDs are package scripts, as in the first review.

### Smoke test on the branch

`docs/qa/smoke-test-first-open.md` on `claude-mode` is **not clear enough for REX MODE to follow alone on CachyOS**. It still names commit `1a23b88`. It still says the lock file is missing Splines, the volume profile has missing scripts, releasing Parry ends the window, holding Parry freezes the attack, the dummy can be killed by normal hits, Boss #1 is not in the scene, and wall-run uses all layers. It says to install Unity Hub only as "In Unity Hub", with no Arch install. It says "Windows Build Support" and does not say Mono, and it does not tell REX MODE to check the scripting backend.

Corrected draft: `docs/qa/smoke-test-first-open.md`.

### Remaining blockers

None for opening the project, from the static files. Play Mode is still unrun, so this is not a pass.

### Remaining majors

1. Dummy still in the arena, interfering with the Boss #1 test.
2. Dash charge avoided when the player's center is above 1.0 m, not when the feet are above 1.0 m.
3. Player death has no retry, and the boss encounter is not reset.


## Re-review 3 9:00 AM EST, d5aee08

Static, read-only review of `d5aee08`, including the fixes in `c0f866d`. Play Mode was not run. Nothing was committed, pushed, or opened as a pull request. The branch tip at the final fetch was `b69935a` (9:00 AM EST). Since `d5aee08`, the only gameplay script change is in `70378c0`, which adds squad pads south of the boss platform. That change does not fix any issue below. Line numbers refer to `d5aee08`; script paths are under `Assets/_Game/Scripts/`.

### Verification

1. **Disabled test objects: verified.** `Assets/_Game/Scenes/Greybox_Arena.unity` saves `m_IsActive: 0` for WallRunWall (`:567`), Platform_A (`:677`), Platform_B (`:787`), Platform_C (`:897`), and TestDummy (`:1184`). `Greybox/GreyboxArenaBootstrap.cs` disables all dummies, including inactive ones, on every Play start (`:31`, `:107-111`). It also disables an active WallRunWall or platform (`:72-75`, `:100-105`); `GameObject.Find` does not return inactive objects, so already disabled ones stay disabled.
   - Lock-on skips a dummy that is not active and enabled (`Player/ThirdPersonCameraRig.cs:131-134`). Deathblow does the same (`Player/KatanaCombatController.cs:381-384`). `FindObjectsByType` also excludes inactive objects by default. This is not an unconditional exclusion: a dummy re-enabled during Play Mode becomes targetable again.
   - **Wall-run smoke check:** yes, the old check cannot pass in the default setup, because the only wall-run surface is disabled. The perimeter walls are on the default layer and are untagged, so they do not start a wall-run. The revised smoke test enables the objects during Play Mode. Enabling TestDummy before Play would not work.
   - TestDummy is at `(0, 1, 2)` (`Greybox_Arena.unity:1195`), and Lian now starts at `(0, 0.9, 2)` (`GreyboxArenaBootstrap.cs:185`), so they overlap if the dummy is re-enabled. Platform_B is at `(−6, 2.75, 11)`, 12.53 m from the center, outside the 12 m radius.

2. **Dash charge: height and width verified; new forward-range regression.** Feet height is the transform Y plus the controller center minus half its height (`Bosses/DuelistBossController.cs:769-776`). The charge does not hit when feet are ≥ 1.0 m (`:617-619`). Lateral distance must be within half of the 1.8 m width (`:620-628`; `Assets/_Game/Resources/Boss/DuelistArchetype.asset:89-91`). However, the new check only rejects a player more than 0.4 m behind the boss or more than `hit.range` ahead (`:628`). The range is 10 m. The charge selects players 4–10 m away, so a grounded player in the lane takes the hit on the first active step, when the boss has moved only about 0.56 m. The previous code required the player to be within 1.6 m of the boss.

3. **Death and retry: main flow verified; player reset incomplete.** The scene player starts at `(0, 0.9, −6)` (`Greybox_Arena.unity:1022`), and the controller stores that position in Awake (`Player/ThirdPersonPlayerController.cs:57`). When HP is 0, the next controller Update retries (`:74-78`). A fatal fall also retries (`:390-397`). `RetryAfterDeath` moves the player, resets vitals, and calls the boss retry (`:403-413`).
   - **During a boss attack:** yes. If the boss's attack kills the player, the player respawns on the next movement update. The boss retry discards the current move and telegraph (`DuelistBossController.cs:377-412`). An already dead player ignores further attacks (`Player/PlayerVitals.cs:112-113`).
   - **During a deathblow:** not from a normal attack, because the player has Deathblow invulnerability (`KatanaCombatController.cs:411-417`). Fall damage ignores invulnerability (`PlayerVitals.cs:147-150`), and fall respawn is only checked on the normal movement path (`ThirdPersonPlayerController.cs:109-110`). A fatal fall during a deathblow could therefore reset the boss while the player's deathblow continues. This is unlikely with the perimeter walls present.
   - **Boss state:** `RetryEncounter` and `ResetEncounter` restore position, Phase 1, segment 1, full HP, zero posture and perfect-parry count, zero armor, intro state, no active move, deathblow flags, cooldowns, repeated-move tracking, and no telegraph (`DuelistBossController.cs:379-412`). Left uncleared are `_timeSincePostureGain`, `_hitPhase`, `_hitPlayerThisSwing`, `_neutralTimer`, `_chargeDir`, `_rng`, and rotation. These are minor: `FinishIntro` enters idle and resets the neutral timer (`:171-175`, `:673-680`), and `StartMove` resets the hit phase and hit flag (`:514-524`). A continuous RNG is not a functional error.
   - **Player state:** HP, posture, Focus, stagger, and all invulnerability flags reset (`PlayerVitals.cs:94-101`). Position, velocity, dash i-frame timer, and dashing reset (`ThirdPersonPlayerController.cs:415-422`). Retry never calls the combat controller. Combat is cancelled only if `KatanaCombatController.TickCombat` sees the player dead (`KatanaCombatController.cs:92-96`). If the movement controller restores HP first, or no combat step runs before then, the old attack and parry buffer survive. `CancelCombat` also leaves queued light and heavy attacks and doesn't immediately clear `_vitals.IsGuarding` (`:483-493`). Lock-on is never cleared on retry (`ThirdPersonCameraRig.cs:116-155`). The arena spec says retry resets the camera (`docs/design/boss1-duelist-spec.md:364`). Cooldown, air-dash charges, and wall-run state are also not explicitly reset.
   - **Respawn point:** yes, `(0, 0.9, −6)` is 6 m from the center of the platform, 6 m inside the 12 m edge. It is 8 m from Lian's start at `(0, 0.9, 2)`. The collider problem below still applies there.
   - **Intro:** normal first intro is 16/3 s (5.33 s); retry is 8/3 s (2.67 s) (`DuelistBossController.cs:136-149`). Retry can be skipped by any keyboard key after 0.5 s (`:146-147`, `:165-169`). There is **no mismatch**: `docs/design/boss1-duelist-spec.md:295` specifies 5.33 s for the first encounter, and `:301-302` specifies 2.67 s for retry. `docs/GDD.md:670-672` says the same. The previous prototype's 1 s intro has been replaced for both cases.

4. **Arena: geometry verified; collider is a blocker.** The bootstrap disables ArenaFloor and creates a cylinder, BossPlatform, at `(0, −0.5, 0)` with scale `(24, 0.5, 24)` (`GreyboxArenaBootstrap.cs:57-70`). Visually this is 24 m across with its top at Y 0. It creates 16 cubes centered on a 12 m radius, each `(5.2, 4, 0.4)` at Y 2, and disables their renderers while keeping their colliders (`:79-98`).
   - **Unity cylinder primitives use a CapsuleCollider.** Nothing replaces it. With the cylinder's default radius 0.5 and the 24× horizontal scale, the capsule radius becomes 12 m, producing approximately a sphere centered at Y −0.5. Its top is about Y 11.5 at the center. The player starts inside it. Sources: [Unity primitive objects](https://docs.unity.com/en-us/engine/6000.6/manual/working-with-gameobjects/gameobject-fundamentals/primitive-objects) and [capsule scaling discussion](https://discussions.unity.com/t/how-is-the-world-space-radius-of-a-sphere-collider-capsule-collider-calculated/858708). This still exists at `b69935a`. Fix: remove the CapsuleCollider and add a MeshCollider using the cylinder mesh.
   - **Camera and lock-on:** the invisible walls do not block either in the current code. The camera rig has no collision casts, and Cinemachine Third Person Follow is created without configuring obstacle avoidance (`ThirdPersonCameraRig.cs:73-78`), so the camera can pass through the walls. Lock-on depends only on distance and target state (`:88-93`, `:132-154`).
   - The walls block the player's CharacterController, but Lian moves by writing `transform.position` (`DuelistBossController.cs:436`, `:565`, `:567`). A 10 m charge toward a player near the edge can carry her through the perimeter.

5. **Phase-transition i-frames: verified.** The deathblow sets its own invulnerability at start (`KatanaCombatController.cs:416`). At the end of the deathblow, `EndDeathblowLock` switches to PhaseTransition and immediately sets the player's transition invulnerability (`DuelistBossController.cs:364-374`, `:179-188`), before the player clears the Deathblow flag (`KatanaCombatController.cs:452-453`). No gap remains. The transition flag clears when Phase 2 starts, 8/3 s after the deathblow began (`DuelistBossController.cs:152-160`).

### Remaining flags, ranked

1. **Blocker — Play Mode:** the circular platform's CapsuleCollider is not a flat 24 m floor.
2. **Major:** dash charge can hit up to 10 m ahead on its first active step.
3. **Major:** Lian can move through the invisible perimeter during a charge.
4. **Major:** combat input is discarded on frames with no combat step. `KatanaCombatController.Update` clears its input latches after the loop even when `CombatClock.StepsThisFrame` is 0 (`:64-83`; `Combat/CombatClock.cs:29-44`). Above 60 FPS, some attack, parry, and deathblow presses will be lost. This came in with `0a9036d`, before `c0f866d`, and remains at `d5aee08`.
5. **Minor:** retry does not reliably clear player combat state or lock-on.
6. **Minor:** retry invulnerability has a short gap. `RetryAfterDeath` sets and clears the Respawn flag synchronously (`ThirdPersonPlayerController.cs:405-412`), and the Intro flag is set only when the boss next updates (`DuelistBossController.cs:138-144`). The boss itself is reset to intro, so this mainly matters if TestDummy is enabled.
7. **Minor:** the default wall-run and dummy tests need the test objects enabled manually; the re-enabled dummy overlaps Lian, and Platform_B lies mostly outside the arena.
8. **Minor:** the Combat Clock discards accumulated time when it reaches four steps in a frame (`CombatClock.cs:40-42`), so combat can slow relative to movement below about 15 FPS.

### Smoke test

Revised `docs/qa/smoke-test-first-open.md` from the committed `d5aee08` version. Kept the CachyOS installation section unchanged. Replaced the default movement and dummy checks with the 24 m arena, invisible walls, boss combat, dash-charge jump tests, phase-transition invulnerability, and death-and-retry checks. Added optional instructions for enabling **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** during Play Mode. Added no jam-rule claims.


## Re-review 4 9:07 AM EST, 3dc1dc8

Static, read-only review of `3dc1dc86a14ff7ea993350052f5b969b7fb046e2`. Play Mode was not run, and nothing was committed or pushed. A later fetch showed tip `9feea64`. Since `3dc1dc8`, the branch added and wired SFX set 4 (`cb5cb94`, `81a0016`), recolored some concept art (`7b10b03`), and cleaned up documentation (`9feea64`). Those later changes were not fully reviewed. The arena, combat, retry, and committed smoke test are unchanged there. Script paths below are under `Assets/_Game/Scripts/`.

### Verdict

**READY for REX MODE's first open and Play Mode smoke test on CachyOS.** No static blocker remains for opening the project or running the first Play Mode session. This is not a release verdict. The boss-only test requires disabling TestDummy and Platform_B manually during Play Mode, and REX MODE should use the corrected local smoke test. He also needs a signed-in, licensed Unity editor.

### Fix verification

- **Mesh collider, `534c295`: verified.** `Greybox/GreyboxArenaBootstrap.cs:71-81` destroys the cylinder's CapsuleCollider, adds a MeshCollider, assigns `MeshFilter.sharedMesh`, and sets `convex = false`. A non-convex MeshCollider without a Rigidbody is appropriate for a static floor. The cylinder is centered at Y −0.5 with Y scale 0.5; the unit cylinder is 2 units tall, so its top is Y 0 (`:69-70`). The player starts and respawns at `(0, 0.9, −6)` (`Assets/_Game/Scenes/Greybox_Arena.unity:1022`), with controller height 1.8 and center 0 (`Assets/_Game/Scenes/Greybox_Arena.unity:1097-1103`), so the feet are at Y 0. `Destroy` takes effect at the end of the frame, so the old capsule can remain briefly during the first frame; this is unlikely to matter.
- **Charge, `b223e69`: verified.** The hit test only accepts a player from 0.4 m behind Lian to 1.6 m ahead, within the 1.8 m lane width (`Bosses/DuelistBossController.cs:628-634`). Lian moves 10 m / 18 steps ≈ 0.56 m per combat step before testing the hit (`:567-572`), which is less than the 2.0 m total depth of the hitbox, so she should not skip over a stationary player.
- **Wall clamp, `e5e5781`: verified.** Approach, charge, and forward steps all use `MoveBoss` (`DuelistBossController.cs:439`, `:568`, `:570`). It projects any position beyond radius 11.4 m back onto that circle (`:775-787`). The clamp does not affect the player. It does not lock Lian into a state: any inward movement works immediately, and the attack timer continues while she is against the edge. The inner face of each wall is 11.8 m from the center, and Lian's capsule radius is 0.5 m, so at the middle of a wall segment she can overlap it by about 0.1 m. That is a small visual overlap, not a trap.
- **Input latch, `3a1c16b`: partially verified.** If no combat step runs, Update returns and keeps the latched input (`Player/KatanaCombatController.cs:77-87`). Parry is cleared after the first normal combat step (`:141`), and Deathblow is cleared when it starts (`:115`). Light and heavy latches, however, stay set for every combat step in the frame and are cleared only after the loop (`:84-87`). Each step queues the attack again (`:236-260`). A simple simulation of that logic showed that one light click from idle produces one attack with 1–3 steps, but with 4 steps (about 15 FPS or lower) it queues a second light attack. The fix therefore stops double-firing for parry but does not fully prevent it for attacks.
- **Retry, `f7d6715`: verified.** Retry resets combat, queued attacks, input latches, parry state, and the deathblow prompt (`Player/KatanaCombatController.cs:488-513`), and clears lock-on and shake, and resets the camera (`Player/ThirdPersonCameraRig.cs:34-44`; calls at `Player/ThirdPersonPlayerController.cs:407-420`). It now sets a 1 s Respawn invulnerability timer (`ThirdPersonPlayerController.cs:411-413`), which clears only the Respawn flag (`:422-429`). `ResetVitals` clears all previous flags first (`Player/PlayerVitals.cs:94-102`). Intro invulnerability lasts 2.67 s, or ends sooner if the retry intro is skipped, and is independent. Repeating a retry resets the timer rather than adding time. If the player falls during the 1 s window, the existing timer simply continues; fall damage itself ignores invulnerability. No bad stacking found. This also removes the earlier gap before the boss sets the Intro flag.
- **Dummy and Platform_B, `022255e`: moved, but regression.** Both objects were moved, but Play start now **enables both**. TestDummy is enabled at `(−7, 1, −8)` (`GreyboxArenaBootstrap.cs:119-142`), and Platform_B is enabled at `(−6, 2.75, 8)` (`:144-160`). Both are saved disabled in the scene. This reverses the earlier fix that kept the dummy out of the boss fight. From the player start, the dummy is about 7.3 m away and Lian is 8 m away, so the first lock-on selects the dummy. Platform_B is 3.5 × 3.5 m; its outer corner is about 12.45 m from the center, still slightly outside the 12 m edge, although the player can walk beneath it because its underside is at Y 2.5.

### Set 3 audio and metadata

Set 3 is **SFX set 3**, 33 procedural placeholder sound effects added in `f7bb051` under `Assets/_Game/Audio/sfx/2027-01-01-set3/`. Its README says they are 48 kHz, 24-bit PCM, mono WAV files, with no third-party samples or voices. It is different from the S3 squad pad.

- `GreyboxArenaBootstrap.cs:27` creates PrototypeAudio, which loads `Assets/_Game/Resources/Audio/AudioClipBank.asset` through `Resources.Load` (`Audio/PrototypeAudio.cs:21-36`).
- All 24 clip references in the bank resolve to existing WAV files with the Unity audio fileID 8300000, and its script resolves to `Audio/AudioClipBank.cs` (`AudioClipBank.asset:12-44`). Six clips come from earlier sound sets and 18 from set 3. The other 15 set 3 clips are stored but not referenced by the bank, so they are not explicitly played by this hookup. They also should not enter the build unless another included asset references them.
- Hooks: contact sounds use ParryResolver; deathblow impact, deathblow start, and respawn use static events; telegraphs are polled in Update (`PrototypeAudio.cs:38-70`, `:72-131`). Subscriptions are removed in OnDisable (`:51-57`). Main Camera has an AudioListener (`Greybox_Arena.unity:196`).
- LFS: all 33 set 3 WAVs are LFS pointers with `filter=lfs`, totaling 3.71 MiB. All other new binaries since `d5aee08`, including concept art outside `Assets/`, are also LFS pointers. A scan of the whole `3dc1dc8` tree found no raw binary files and no mismatch between LFS attributes and pointer files. I could not download the LFS objects in this environment, so remote availability of the object contents was not verified.
- Import settings for all 33 clips are identical: Decompress On Load (loadType 0), preserve sample rate, Vorbis (compressionFormat 1), quality 1, preload enabled, no platform overrides. This is acceptable for short effects and should not break the build. Quality 1 is the maximum Vorbis quality and increases build size somewhat. The same settings are used for the five ambience loops, whose source files are about 11.5–13.8 MB each; if ambience is wired in later, those would be better as Compressed In Memory or Streaming.
- **Metadata verified:** `Assets/` has exactly 174 `.meta` files, all with unique, valid 32-character GUIDs. Every asset and folder under `Assets/` has a `.meta`, and no `.meta` is orphaned.

### Remaining issues

**Blockers:** none found statically.

**Major:**
1. `022255e` re-enables TestDummy and Platform_B on Play, putting the dummy back into the boss arena.
2. The committed smoke test at `3dc1dc8` describes the old setup. Corrected copy: `docs/qa/smoke-test-first-open.md`.

**Minor:**
1. One light attack can queue a second attack on a frame with four combat steps.
2. Telegraph sounds play only when the telegraph kind changes (`PrototypeAudio.cs:114-121`). The received `hitId` is not stored. Consecutive white hits in Blade combo and Thrust flurry go directly from one active hit to the next white startup (`DuelistBossController.cs:575-582`), so later hits, including the delayed cuts, may have no telegraph sound.
3. The final deathblow sound is not used. `KatanaCombatController.cs:476-477` checks `!boss.IsAlive` at impact, but the boss only sets pending shutdown then (`DuelistBossController.cs:351`) and shuts down when the deathblow ends. The standard deathblow clip plays for both.
4. All sounds share one AudioSource, and each play changes its pitch (`PrototypeAudio.cs:150-155`), which changes the pitch of sounds already playing.
5. Retry does not clear `PlayerVitals.IsGuarding` directly; the combat controller's next parry update does.
6. Lian slightly overlaps the perimeter wall at the clamp limit, and Platform_B extends slightly past the arena edge.
7. `docs/unity-setup.md:129` still says the test dummy and greybox platforms start disabled.
8. First-open reserialization remains possible because the Unity Editor has not opened this project. The Splines entry in the package lock file is expected: Cinemachine depends on it.

### Smoke test

The committed smoke test at `3dc1dc8` is labeled for `771be23`. It still says TestDummy and Platform_B stay disabled, describes the old capsule collider, and lists old charge and retry behavior. Wrote a corrected copy to `docs/qa/smoke-test-first-open.md`, keeping the CachyOS install steps and adding audio checks.


## Re-review 5 9:13 AM EST, 60d518a

Quick static, read-only review of `60d518a488d9c40a297c82bac64d2af0a87a308f`. A later fetch showed `26d091c`, which adds the nine missing infiltrator `.meta` files and one comment. Nothing was committed or pushed, and Play Mode was not run. Script paths are under `Assets/_Game/Scripts/`.

**Verdict: still READY** for REX MODE's first open and the default Play Mode smoke test on CachyOS. The committed smoke test is **not final**.

- **Blockers:** none.
- **Major:**
  1. TestDummy fires an attack-start event on every idle combat step because the new statements lack braces (`Enemies/TestDummyEnemy.cs:208-214`). This only occurs when the dummy is enabled, but it would flood the audio pool with telegraph sounds.
  2. The smoke test committed in `51879d1` and `c292c3d`, and relabeled in `60d518a`, still describes the previous scene in several places.
- **Minor:** final deathblow sound still unchanged; Lian still overlaps the perimeter wall slightly; player-hit events always report `Hit`; boss and Lancer/dummy swings have no whoosh; new infiltrator assets lacked `.meta` files at `60d518a` (fixed in `26d091c`); the two new long ambience loops use Decompress On Load.

### Movement test mode and previous minors

`Greybox/GreyboxArenaBootstrap.cs:23` declares `movementTestMode = false`. The scene does not override it, so Unity uses that default. At Play start, the default disables every TestDummy and the wall and three platforms (`:33-36`, `:88-100`, `:131-147`). Turning it on enables all five (`:33-34`, `:88-93`). The previous major regression is fixed. The same commit also moves Lian's initial position to `(0, 0.9, 0)` (`:262`), and `b69fd58` moves her retry position to match (`Bosses/DuelistBossController.cs:389`).

Not all of the following fixes are in `f1e1a75`; several landed in `b69fd58`. Numbers follow Re-review 4:

1. **Input latch: fixed** (`b69fd58`). All four latches clear after the first combat step (`Player/KatanaCombatController.cs:81-89`). If no step runs, Update still returns early and preserves them (`:78-79`).
2. **Repeated white telegraphs: fixed** (`b69fd58`). Each start event plays a telegraph sound (`Audio/PrototypeAudio.cs:148-171`), including follow-up boss hits (`DuelistBossController.cs:587-595`). The old polling method remains at `PrototypeAudio.cs:216` but is no longer called.
3. **Final deathblow sound: not fixed.** A boss shutdown clip was added and the audio handler selects it when `isFinal` is true (`PrototypeAudio.cs:193-201`). The caller still sets `isFinal` from `!boss.IsAlive` at impact (`Player/KatanaCombatController.cs:479`), while the boss only records pending shutdown then and shuts down later (`DuelistBossController.cs:351-362`). Both deathblows still play the standard impact sound.
4. **Shared pitch: fixed**, with the combat audio now using eight pooled sources and preferring an idle source (`PrototypeAudio.cs:317-344`). If all eight are busy, it replaces one. This fix is also in `b69fd58`.
5. **Guard state on retry: fixed** (`b69fd58`). Both combat and vitals guard flags clear immediately (`KatanaCombatController.cs:493-496`).
6. **Arena edge: partially fixed.** Platform_B moved to `(−4, 2.75, 5)` (`GreyboxArenaBootstrap.cs:189`); its outer corner is now about 8.9 m from the center. Lian's clamp is still 11.4 m (`DuelistBossController.cs:792`), so her 0.5 m capsule can still overlap the inner wall face at 11.8 m by about 0.1 m.
7. **Unity setup doc: fixed** (`f1e1a75`, `docs/unity-setup.md:129-131`).
8. **First-open reserialization:** unchanged, as expected. Unity still has not opened the project; this is an observation for the first open, not a code defect.

### GDD v0.5.3 events, `b69fd58`

Checked against `docs/GDD.md:10`, `:341`, and `:1110-1111`, and `docs/design/sector1-encounters-spec.md:346-348`. `docs/GDD.md` is identical to the repo GDD; the corresponding event table in `docs/design/sector1-encounters-spec.md:346-348` is the same.

- `Combat/CombatEvents.cs:18-40` defines the three specified events and allocates unique attack IDs. Events pass a GameObject as the enemy or target identifier.
- The boss emits start and active events at startup and on entering the active phase (`DuelistBossController.cs:535-544`, `:564-568`, `:590-595`). Squad robots do the same (`Enemies/SquadRobot.cs:331`, `:383-389`). The GDD calls startup frame 0 the same frame the enemy enters its Attack state; in this code, startup is the separate Telegraph state, and the events correctly fire at the start of that telegraph.
- TestDummy's active event is in the right place (`TestDummyEnemy.cs:184-188`). Its start event is not: only `_telegraphTimer = ...` on line 209 belongs to the `if`, so lines 210-214 run on every waiting combat step, up to 60 times per second.
- Audio turns start events into telegraph sounds (`PrototypeAudio.cs:148-171`). Active events play sounds only for Striker and Gunner (`:173-191`); Lian, Lancer, and the dummy emit the event but have no swing sound.
- Player attacks raise `OnPlayerAttackResolved` with always `Hit` and a new ID for each hit (`KatanaCombatController.cs:373-374`). They also raise it if the target ignores the attack, for example an invulnerable Lian (`DuelistBossController.cs:258-262`), and they do not report `Armored`. The audio handler only handles `Blocked` (`PrototypeAudio.cs:141-146`), so there is no clean-hit or armor sound there.
- Guard now uses `playerGuard`, matching the GDD naming (`PrototypeAudio.cs:118-121`). `enemyBlock` is intentionally empty; the GDD says no Sector 1 enemy blocks yet. Audio subscribes and unsubscribes symmetrically (`PrototypeAudio.cs:59-84`).

### Lock-on from SectorData, `bf55940`

`Assets/_Game/Resources/Boss/Sector1.asset:24` sets `lockOnReleaseDistance: 25`, and its script GUID (`:12`) matches `Data/SectorData.cs.meta`. It is not serialized into the scene boss, because the boss is spawned at runtime. The bootstrap assigns it on both paths through `Configure` (`GreyboxArenaBootstrap.cs:246-272`), loading it from Resources and falling back to `DuelistContentFactory` if absent (`:313-317`). An unconfigured boss also gets the fallback in Awake (`DuelistBossController.cs:103-104`). If `sector` is still null, the release distance returns 25 m (`:31`). Even if `Configure` receives null, releasing lock-on by distance still uses that fallback.

Camera selection still finds active Lian enemies and considers only active, enabled, living dummies (`Player/ThirdPersonCameraRig.cs:145-178`). With the mode off, the dummy is disabled, and Lian is 6 m from the player, so lock-on selects Lian. Boss release distance now comes from SectorData; other targets use the camera's existing 25 m (`:113-143`). The value matches `docs/GDD.md:251`. Lock-on still does not select squad robots; that predates this change.

### SFX set 4, `cb5cb94`, and metadata

- Set 4 contains 21 procedural mono WAV files described as 48 kHz, 24-bit PCM, totaling 1.86 MiB. All **21 of 21** are referenced by `Assets/_Game/Resources/Audio/AudioClipBank.asset:47-72` with fileID 8300000. None is unused. Every one of the bank's 46 clip references resolves to an existing WAV, and its script reference resolves. The playback code uses all of the set 4 fields.
- All 21 are LFS pointers with `filter=lfs`. Across the whole `60d518a` tree, no binary file lacks LFS coverage and no LFS attribute mismatches its stored file. Remote LFS object contents were not downloaded.
- All 21 use Decompress On Load, Preserve Sample Rate, Vorbis at quality 1, preload on, and no background loading. This is suitable for these short clips, the longest being the 3 s cloak loop. Maximum Vorbis quality adds some size.
- At `60d518a`, `Assets/` has **202** `.meta` files, and all GUIDs, including the pre-existing root `Assets.meta`, are unique and valid. No `.meta` under `Assets/` is orphaned. The root `Assets.meta` is an unnecessary leftover from `1a23b88`; Unity does not need a `.meta` for the Assets folder itself.
- Nine missing `.meta` files at `60d518a`: the folders `Assets/_Game/Art/Characters/`, `Characters/Placeholders/`, and `Placeholders/RobotInfiltrator/`, plus the README, three FBX files, GLB, and texture in that last folder. The folder README said to let Unity generate them. The set 4 files and `CombatEvents.cs` all have `.meta` files. `26d091c` added all nine, and at that commit there are 211 `.meta` files under `Assets/`, all unique, with none missing or orphaned there. The infiltrator is not yet used by the scene (`SquadDirector.cs:165` at `26d091c`).
- The new 28 s Cradle Chamber and 19 s plinth ambience loops from `a10cf1e` are stored in LFS and use Decompress On Load at quality 1. They are not in the audio bank. Use streaming or compressed-in-memory loading if they are added to the game.

### Smoke test

**Not final.** The committed file keeps all CachyOS install steps and says to leave `movementTestMode` off, including lines 128 and 172. It contains no jam-rule claims. However, it still expects TestDummy and Platform_B to appear at Play start (lines 116, 141-143, 237), places Lian at the old position (130, 223), expects every audio-bank field to contain clips (210), and describes the old audio behavior (212). The negative metadata claim at line 72 was also wrong for `60d518a`.

Corrected copy: `docs/qa/smoke-test-first-open.md`, also reflecting the metadata fix in `26d091c`. Exact diff from the committed file:

```diff
--- a/docs/qa/smoke-test-first-open.md
+++ b/docs/qa/smoke-test-first-open.md
@@ -3 +3 @@
-> Draft for REX MODE on CachyOS (Arch Linux). Started from the committed `docs/qa/smoke-test-first-open.md` on `claude-mode` at `c292c3d`. Updated to match the game at `c292c3d`. This draft is not committed.
+> For REX MODE on CachyOS (Arch Linux). Corrected locally from the committed `docs/qa/smoke-test-first-open.md` on `claude-mode` to match the game at `26d091c`. This corrected copy is not committed.
@@ -7 +7 @@
-- Branch and commit: `claude-mode` @ `c292c3d` or later. Write the commit you actually opened: `git rev-parse --short HEAD`
+- Branch and commit: `claude-mode` @ `26d091c` or later. Write the commit you actually opened: `git rev-parse --short HEAD`
@@ -72 +72 @@
-- [ ] Every tracked file and folder under `Assets/` has a corresponding `.meta` file, and every `.meta` file has a corresponding asset. At `c292c3d` the static check found no missing or duplicate `.meta` files.
+- [ ] Every tracked file and folder under `Assets/` has a corresponding `.meta` file, and every `.meta` file under `Assets/` has a corresponding asset. At `26d091c`, all 211 `.meta` files under `Assets/` have unique GUIDs, with no missing or orphaned `.meta` files there.
@@ -116 +116,2 @@
-- [ ] Lian, the new circular floor, and the perimeter walls are **not** saved in the scene. **GreyboxArenaBootstrap** creates them when Play starts and disables the old **ArenaFloor**. When Play starts, it also **enables and moves TestDummy** to `(−7, 1, −8)` and **enables and moves Platform_B** to `(−6, 2.75, 8)`. It creates **PrototypeAudio** and three squad pads south of the boss platform, around Z −32.
+- [ ] Select **GreyboxArenaBootstrap**. In its **Greybox Arena Bootstrap** component, leave **Movement Test Mode** (`movementTestMode`) **unticked** for the default boss test. Its default is off. The bootstrap reads it only when Play starts.
+- [ ] Lian, the new circular floor, and the perimeter walls are **not** saved in the scene. **GreyboxArenaBootstrap** creates them when Play starts and disables the old **ArenaFloor**. With **Movement Test Mode** off, Play start keeps **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** disabled. It creates **PrototypeAudio** and three squad pads south of the boss platform, around Z −32.
@@ -128 +129 @@
-First observe the default setup when Play starts. Then leave movementTestMode off (default) so Play stays boss-only. Use the optional test-object section for wall-run and dummy tests.
+Leave **Movement Test Mode** (`movementTestMode`) **off** (the default) for the default Play Mode checks, so Play stays boss-only. Use the optional test-object section for wall-run and dummy tests.
@@ -130 +131 @@
-- [ ] Press the **Play** button at the top of Unity, then click inside the **Game** view so the game receives keyboard and mouse input. The first intro lasts 5.33 s. Lian, shown as one **Lian_Duelist** capsule, starts at `(0, 0.9, 2)`, 8 m in front of the player. There is no duplicate player or camera.
+- [ ] Press the **Play** button at the top of Unity, then click inside the **Game** view so the game receives keyboard and mouse input. The first intro lasts 5.33 s. Lian, shown as one **Lian_Duelist** capsule, starts at `(0, 0.9, 0)`, 6 m in front of the player. There is no duplicate player or camera.
@@ -141,3 +142,3 @@
-- [ ] **Middle mouse** or **R3** toggles lock-on to the closer of Lian and TestDummy. At the starting position, TestDummy is slightly closer (about 7.3 m) than Lian (8 m), so the default lock-on is expected to select TestDummy. Press middle mouse again to release it, leave movementTestMode off (default) and lock on to Lian.
-- [ ] At Play start, **TestDummy** appears at `(−7, 1, −8)` and **Platform_B** appears at `(−6, 2.75, 8)`. **WallRunWall**, **Platform_A**, and **Platform_C** remain disabled. Walk under Platform_B; its outer corner extends slightly past the 12 m edge.
-- [ ] To test the boss without interference, pause Play Mode, select **TestDummy** and **Platform_B** one at a time, and untick the checkbox to the left of each name at the top of the Inspector. Unpause and click the Game view. Restarting Play Mode enables both again, so repeat this after each restart.
+- [ ] **Middle mouse** or **R3** toggles lock-on. With **Movement Test Mode** off, it should lock on to Lian and should not select the disabled TestDummy. Press middle mouse again to release it. Lock-on to Lian also releases beyond 25 m, the value in `Assets/_Game/Resources/Boss/Sector1.asset`; the 24 m arena is too small to reach that distance normally.
+- [ ] At Play start, **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** all remain disabled.
+- [ ] If any of those five objects appears, record it as a failure. There is no need to disable them manually when **Movement Test Mode** is off.
@@ -206 +207 @@
-- [ ] **Transition invulnerability with an incoming hit:** restart Play Mode. **TestDummy** is enabled automatically when Play starts. Set its Transform Position to `(-1.5, 1, 0)`. Bring Lian to 0 HP to force a break; the dummy is still attacking, so this may take more than one attempt. Wait until the dummy starts a white or red telegraph, then start the deathblow on Lian. If the dummy's swing lands during the following transition while you are within its 2.3 m range, your HP should not drop. Record whether you managed to line up such a hit; if not, mark the check as not tested. Check afterward that a normal hit in Phase 2 does reduce HP.
+- [ ] **Transition invulnerability with an incoming hit:** restart Play Mode. **TestDummy** remains disabled when Play starts. Pause Play Mode, select **TestDummy**, and tick the checkbox to the left of its name in the Inspector to enable it for this check. Set its Transform Position to `(-1.5, 1, 0)`. Unpause and click the Game view. Bring Lian to 0 HP to force a break; the dummy is still attacking, so this may take more than one attempt. Wait until the dummy starts a white or red telegraph, then start the deathblow on Lian. If the dummy's swing lands during the following transition while you are within its 2.3 m range, your HP should not drop. Record whether you managed to line up such a hit; if not, mark the check as not tested. Check afterward that a normal hit in Phase 2 does reduce HP.
@@ -210 +211 @@
-- [ ] Outside Play Mode, select `Assets/_Game/Resources/Audio/AudioClipBank.asset`. The Inspector should show clips in every field, with no missing references. Select one clip in `Assets/_Game/Audio/sfx/2027-01-01-set3/` and preview it.
+- [ ] Outside Play Mode, select `Assets/_Game/Resources/Audio/AudioClipBank.asset`. The Inspector should show clips in every field, with no missing references, except **Enemy Block**, which is intentionally empty because no Sector 1 enemy blocks yet. Preview one clip from `Assets/_Game/Audio/sfx/2027-01-01-set3/` and one from `Assets/_Game/Audio/sfx/2027-01-01-set4/`.
@@ -212,2 +213,2 @@
-- [ ] Listen for a bright chime on a white attack and a low alarm on a red attack. During a three-hit white Blade combo, record whether each of the three hits has its own chime. Known issue: the audio code only plays a telegraph sound when the telegraph color changes, so later white hits in the same combo may be silent.
-- [ ] Listen for sounds on a normal parry, perfect parry, guard, and a hit taken by the player, and on both deathblows. The first deathblow should also start a longer transition sound. Record whether the final deathblow sounds different from the first.
+- [ ] Listen for a bright chime on a white attack and a low alarm on a red attack. During a three-hit white Blade combo, each of the three hits should have its own chime; the delayed third hit should use the longer telegraph sound. Lian's red low spinning sweep should also play a scrape sound with the red alarm.
+- [ ] Listen for sounds on a normal parry, perfect parry, guard, and a hit taken by the player, and on both deathblows. The first deathblow should also start a longer transition sound. Record whether the final deathblow sounds different from the first. Known issue: both deathblows currently play the same impact sound, although a separate boss shutdown clip is assigned.
@@ -219 +220 @@
-Restart Play Mode for a fresh attempt. Disable **TestDummy** and **Platform_B** during Play Mode.
+Restart Play Mode for a fresh attempt. Leave **Movement Test Mode** (`movementTestMode`) off.
@@ -223 +224 @@
-- [ ] The player returns with full HP, 0 posture, and 0 Focus. Lian returns to `(0, 0.9, 2)`. Her HUD shows Phase 1, segment 1, 300/300 HP, 0 posture, and perfect streak 0/3. No old attack telegraph remains.
+- [ ] The player returns with full HP, 0 posture, and 0 Focus. Lian returns to `(0, 0.9, 0)`. Her HUD shows Phase 1, segment 1, 300/300 HP, 0 posture, and perfect streak 0/3. No old attack telegraph remains.
@@ -226 +227 @@
-- [ ] On another retry, skip the intro as soon as possible after 0.5 s and try to get hit during the first second after respawning, for example with TestDummy nearby. The player should remain invulnerable for 1 s after respawn. If no hit can land in that time, mark this check as not tested.
+- [ ] On another retry, skip the intro as soon as possible after 0.5 s and try to get hit during the first second after respawning, for example by enabling **TestDummy** during Play Mode and placing it nearby beforehand. The player should remain invulnerable for 1 s after respawn. If no hit can land in that time, mark this check as not tested.
@@ -237 +238 @@
-Change these objects only **during Play Mode**, so the changes are discarded when you stop. Every time Play starts, GreyboxArenaBootstrap enables **TestDummy** and **Platform_B** and moves them to the positions below. It disables **WallRunWall**, **Platform_A**, and **Platform_C**.
+Do the default boss checks first. The default Play session does not enable any test object. For these optional tests, either enable individual objects **during Play Mode**, which discards the changes when you stop, or stop Play Mode, select **GreyboxArenaBootstrap**, tick **Movement Test Mode**, and start Play Mode again. If **Movement Test Mode** is on when Play starts, GreyboxArenaBootstrap enables all five test objects and moves **TestDummy** and **Platform_B** to the positions below. Changing this checkbox during Play Mode has no effect until the next Play session. Individually enabled objects start at their saved scene positions.
@@ -248 +249 @@
-- [ ] For a platform test, enable **Platform_A** and **Platform_C**, and leave **Platform_B** enabled. Walk into Platform_A and Platform_C and confirm they block the player.
+- [ ] For a platform test, make sure **Platform_A**, **Platform_B**, and **Platform_C** are enabled. Walk into Platform_A and Platform_C and confirm they block the player.
@@ -250 +251 @@
-  - **Platform_B** is already enabled at `(−6, 2.75, 8)` when Play starts. Its saved position before Play is `(−6, 2.75, 11)`. The outer corner reaches about 12.5 m from the center, slightly beyond the 12 m edge. Its underside is 2.5 m above the floor, so walk underneath it and note its position.
+  - **Platform_B** is saved at `(−6, 2.75, 11)`, partly beyond the arena edge. With **Movement Test Mode** on, Play starts it at `(−4, 2.75, 5)`. If you enabled it manually, move it to `(−4, 2.75, 5)` during Play Mode. At that position its outer corner is about 8.9 m from the center, fully inside the arena. Its underside is 2.5 m above the floor.
@@ -253 +254 @@
-- [ ] For dummy combat tests, disable **WallRunWall** and all three platforms, and disable **Lian_Duelist**. Leave **TestDummy** enabled, or enable it again. It starts at `(−7, 1, −8)`, separate from Lian at `(0, 0.9, 2)`. You can move it in Play Mode by editing its Transform Position.
+- [ ] For dummy combat tests, disable **WallRunWall** and all three platforms, and disable **Lian_Duelist**. Enable **TestDummy**. With **Movement Test Mode** on, it starts at `(−7, 1, −8)`. If you enabled it manually during Play Mode, it starts at its saved position `(0, 1, 2)`; move it to `(−7, 1, −8)`. It should be separate from Lian at `(0, 0.9, 0)`. You can move it in Play Mode by editing its Transform Position.
@@ -255 +256 @@
-- [ ] Stand within about 2.3 m of the dummy. The dummy telegraphs for 0.55 s, then swings for 0.12 s. Swings alternate white (parryable) and red (unparryable), with 2.4 s between swings. A white swing deals 12 HP and posture damage.
+- [ ] Stand within about 2.3 m of the dummy. The dummy telegraphs for 0.55 s, then swings for 0.12 s. Swings alternate white (parryable) and red (unparryable), with 2.4 s between swings. A white swing deals 12 HP and posture damage. Known issue: the dummy currently plays its telegraph sound repeatedly while waiting between swings.
@@ -257,2 +258,2 @@
-- [ ] Stop and restart Play Mode to restore the default setup, which enables **TestDummy** again. Disable **Lian_Duelist**, then reduce the dummy to 0 HP with normal attacks before a deathblow. It should break and stay alive until a deathblow.
-- [ ] When finished, press **Play** to stop. Play Mode changes are discarded automatically. If you accidentally changed any of these objects outside Play Mode, restore **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** to disabled, and do not save the scene.
+- [ ] Stop and restart Play Mode. Disable **Lian_Duelist**, and enable **TestDummy** and move it to `(−7, 1, −8)` if it is not already there. Disable the other test objects. Reduce the dummy to 0 HP with normal attacks before a deathblow. It should break and stay alive until a deathblow.
+- [ ] When finished, press **Play** to stop. Play Mode changes are discarded automatically. If you enabled **Movement Test Mode** outside Play Mode, select **GreyboxArenaBootstrap** and untick it now. If you accidentally changed any test objects outside Play Mode, restore **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** to disabled, and do not save the scene.
```


## Re-review 6 9:19 AM EST, 75b409f

Static, read-only review of `75b409fcbf325f6de02c96e596caf1c7fd250c92` (merged PR #6). Nothing was committed or pushed. Script paths are under `Assets/_Game/Scripts/`.

**Verdict: READY** for REX MODE's first open and Play Mode smoke test on CachyOS. **Smoke test: FINAL.** Blockers: none. Majors: none.

### Re-review 5 fixes

- **TestDummy braces: fixed.** The timer and start event are now inside the same conditional block (`Enemies/TestDummyEnemy.cs:210-218`).
- **Final deathblow SFX: fixed.** The boss records whether the deathblow removed its last segment at impact (`Bosses/DuelistBossController.cs:349`), clearing that flag when a deathblow starts and on reset (`:334`, `:410`). The player passes it to the audio handler, which plays the boss shutdown clip (`Player/KatanaCombatController.cs:492-495`; `Audio/PrototypeAudio.cs:229-237`).
- **Player-hit result: fixed.** Ignored hits on invulnerable or forced-broken targets no longer emit a hit event or grant Focus; armored boss hits emit `Armored`, and other connected hits emit `Hit` (`KatanaCombatController.cs:373-393`; `DuelistBossController.cs:258-267`). Armored, clean, and robot hits now play distinct sounds (`PrototypeAudio.cs:143-163`). Minor side effect: the dummy now also ignores damage during its 0.4 s recoil after the player parries it (`TestDummyEnemy.cs:21`, `:122-123`, `:158`); previously it still took damage then.
- **Lian's swing SFX: fixed.** Every active boss attack plays one of the set 3 glaive swings (`PrototypeAudio.cs:200-210`; `DuelistBossController.cs:573`).
- **Wall clamp: fixed.** The limit is now 12 − 0.2 − Lian's capsule radius, normally 11.3 m (`DuelistBossController.cs:793-810`). Her capsule reaches 11.8 m, the inner face of the walls, and inward movement is still unrestricted.

### Set 5 and metadata

- Set 5 has five short WAV files. All five are referenced in `Assets/_Game/Resources/Audio/AudioClipBank.asset:50-56`: two armored hits and three enemy blocks. All 61 clip references in the bank and its script reference resolve. The renamed set 4 guard clips kept their GUIDs.
- No set 5 clip is missing from the bank. The three enemy-block clips will not actually play in Sector 1 because nothing reports `Blocked`; the set README documents this.
- All five are Git LFS pointers with `filter=lfs`, and all have matching import settings: Decompress On Load, Vorbis, quality 1, preload enabled.
- At the tip, `Assets/` contains **219** `.meta` files. All GUIDs are unique and valid, no asset or folder lacks a `.meta`, and no `.meta` under `Assets/` is orphaned. The harmless pre-existing root `Assets.meta` remains.

### Cloak event

- `Enemies/SquadRobot.cs:301-308` starts the reveal only when the cloak timer expires. `BeginReveal` changes state to Reveal and immediately fires `Revealing` once (`:614-621`). Reveal lasts 24 frames by default (`Data/EnemyData.cs:80`), then moves to WaitingForToken (`:156-165`). This matches `docs/GDD.md:10` and `:931`. `OnEnemyAttackStarted` does not play the cloak-out sound.
- PrototypeAudio subscribes in OnEnable and unsubscribes in OnDisable (`PrototypeAudio.cs:66`, `:83`). The old polling playback was removed (`:280-282`). The handler returns if the bank is missing and does not dereference the enemy (`:165-176`); Play ignores missing clips (`:338-341`), and raising the event with no subscribers is safe (`Combat/CombatEvents.cs:51-54`).
- Minor, mostly pre-existing edge case: `RevealFromHit` does not change the state itself (`SquadRobot.cs:623-629`). If a cloaked Lancer is hit while still immune to flinching, and the hit neither kills nor breaks it, it can remain cloaked, play another ForcedReveal sound on another hit, and later play Revealing too (`:195-209`, `:631-647`).

### Smoke test

The committed `docs/qa/smoke-test-first-open.md` actually says to open **`f9bb889` or later** (lines 3 and 7); `3bbad7c` is the commit that wrote those references. Both are ancestors of `75b409f`, and both have all 219 unique `.meta` files with full coverage under `Assets/`. The earliest commit with every current gameplay and audio feature and full metadata coverage is **`6282ed4`**; `46f13ec` is the first to also contain essentially this updated checklist. No change to the stated commit is required.

The checklist matches the current scene and code, keeps Movement Test Mode off by default, retains the CachyOS steps, and makes no jam-rule claims. It is final for the first open, so no corrected copy or diff was written.


## Re-review 7 9:43 AM EST, acdcc37

Static, read-only review. The latest fetch still showed `acdcc37`. Nothing was committed or pushed. Script paths are under `Assets/_Game/Scripts/`.

**Verdict: still READY** for REX MODE's first open and Play Mode smoke test on CachyOS.

- **Blockers:** none.
- **Majors:** none.
- **Minors:**
  1. The Lancer's distinct cloak-break sound is no longer triggered. A hit now plays the normal cloak-out sound (`Audio/PrototypeAudio.cs:171-174`). Using the same `Revealing` event agrees with `docs/GDD.md:935`, which says a player hit reveals the Lancer through the same event.
  2. A hit that makes the Lancer flinch immediately replaces Reveal with Flinch (`Enemies/SquadRobot.cs:208-209`, `:636-650`). After the default 12-frame flinch, it returns to WaitingForToken, so it can start an attack before a full 24-frame reveal. The GDD says a player-hit reveal is followed by no attack.
  3. Many optional engine modules are now enabled, including Vehicles, Terrain, XR, Video, and legacy WWW. This can increase the Windows player size. It is safe to remove unused modules before the release build.
  4. Smoke test line 75 still says Cinemachine depends on splines 2.9.2; the lock file now records 2.8.4 there. The resolved splines package remains 2.9.2.

### Fixes, `cc26df4`

- **Dummy recoil: fixed.** Recoil no longer makes the dummy invulnerable (`Enemies/TestDummyEnemy.cs:21`), and `ReceiveAttack` now applies damage during recoil (`:118-136`). The player's corresponding hit event also records a Hit and grants Focus (`Player/KatanaCombatController.cs:373-391`). Recoil still delays the dummy's next swing (`TestDummyEnemy.cs:157`).
- **Lancer reveal: fixed.** A melee or reflected hit on a cloaked Lancer enters Reveal and fires `Revealing` once, independently of flinch immunity (`Enemies/SquadRobot.cs:195-196`, `:216-217`, `:616-634`). Further hits during Reveal do not fire another cloak event.

### Unity modules, `07553cc` and `acdcc37`

- `07553cc` only changes and sorts `Packages/manifest.json`. It adds **30** built-in engine modules at version `1.0.0`, alongside the one that was already listed (`Packages/manifest.json:8-38`). Previously the lock file omitted Audio and AI/NavMesh entirely; Physics was present only as an indirect dependency.
- No asmdefs, asmrefs, scripts, or new game systems were added by these two commits. The project still has no assembly definitions, so its scripts compile into the default assemblies. No existing package version changed.
- `acdcc37` updates `Packages/packages-lock.json`. The lock grows from 32 to 56 entries; none were removed. Two of the 24 new entries are transitive modules (`physicscore2d`, `subsystems`). Both JSON files parse, every manifest dependency matches the lock, and every transitive dependency is present. All modules are marked `builtin`, meaning they ship with the editor.
- Built-in modules use the placeholder version `1.0.0` and are supplied by the installed editor. The updated lock also contains newer Unity modules such as `hierarchycore` and `physicscore2d`, and its changed dependency details are consistent with a fresh resolution. I did not independently run Unity 6000.7.1f1, so compilation remains unverified. No new compile risk was found; the change removes the previous risk from missing modules.
- Only Package files changed in these commits. Packages don't need `.meta` files. At the tip, **219** `.meta` files under `Assets/` all have unique GUIDs; none are missing and none under `Assets/` are orphaned. The old root `Assets.meta` remains. All 14 changed binary files since `75b409f` are outside `Assets/` in concept art and are LFS pointers. The whole tree has no LFS mismatches.
- **First open:** the normal package resolution still runs, and the committed lock should reduce lock-file changes on first import. Expect a recompile because more engine modules are referenced.
- **Windows Mono:** no change to the scripting backend (`ProjectSettings/ProjectSettings.asset:884-885`) and no platform-specific plugins were added. Building from Linux still requires Windows Build Support (Mono). The Analytics engine module is now enabled, but `ProjectSettings/UnityConnectSettings.asset:21-22` keeps Unity Analytics disabled. XR is enabled as an engine module only; no XR provider package was added.

### Smoke test

The committed smoke test is still usable for the first open and matches the scene and gameplay. Its minimum commit `f9bb889` remains an ancestor of the tip. Because of the one outdated sentence on line 75, a corrected copy is at `docs/qa/smoke-test-first-open.md`, with the one-line diff in `unity-rereview7-smoke.diff`.


## Re-review 8 9:50 AM EST, 4f55c04

Static, read-only review of the game-flow skeleton and SFX set 6. The latest fetch still showed `4f55c04`. Nothing was committed or pushed. Script paths are under `Assets/_Game/Scripts/`.

**Verdict: NOT READY** for the first open starting at Title. Opening **Greybox_Arena** directly and testing combat should still work.

### Blockers

1. **Flow screens are created only in the first scene.** `Flow/FlowBootstrap.cs:8-9` uses `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]`, which Unity calls only once, after the initial scene loads. There is no `SceneManager.sceneLoaded` subscription. None of the five new scenes contains a script; each contains only a Main Camera. Starting at Title therefore shows the title, but clicking **Start** loads an empty Opening scene with no pick screen or way forward. The same applies to Sector 3, Final, Ending, and returning to Title, and starting at Title never creates `Sector1Flow` when entering the arena. Fix: initialize the current scene on every `sceneLoaded` event, or place and configure the flow components in each scene, without creating duplicates in the first scene.

### Majors

1. **Gameplay input remains active while paused.** GameInputReader uses individual Input Actions, not action maps, and nothing disables them on pause (`Input/GameInputReader.cs:27-36`, `:132-141`; `Flow/PauseMenu.cs:68-89`). While paused, the combat controller latches attack, parry, and deathblow presses (`Player/KatanaCombatController.cs:68-79`). The left click on **Resume** is also Light attack, so resuming can trigger an attack. Mouse movement also rotates the camera while paused (`Player/ThirdPersonCameraRig.cs:103-110`).

### Minors

1. The phase transition compares absolute `Time.unscaledTime` (`Bosses/DuelistBossController.cs:163`). The intro now stops while paused, but time spent paused during the phase transition still counts, so Phase 2 can begin immediately after resuming. The 1.5 s delay after Lian's shutdown also counts paused time and may advance immediately after resuming (`Flow/Sector1Flow.cs:18`, `:26-29`).
2. Esc counts as any key for skipping the retry intro (`DuelistBossController.cs:154`, `:173-177`). If the boss updates before PauseMenu on the frame Esc is pressed, or PauseMenu resumes before the boss updates on the next Esc, the intro is skipped.
3. The arena always spawns Lian and uses `Resources/Boss/Lian.asset` (`Greybox/GreyboxArenaBootstrap.cs:266-272`), while the kidnapping card can name Kaede or Mireille as the Sector 1 boss, or another duelist when Lian is the chosen girl. This may be intentional for the greybox skeleton, but the cards and the fight can disagree.
4. **Restart checkpoint** always reloads Greybox_Arena during a run because `CheckpointScene` is never advanced (`Flow/RunState.cs:79`, `:89`; `Flow/PauseMenu.cs:91-96`).
5. Menus are IMGUI and mouse-only. Gamepad Start can open and close PauseMenu, but there is no gamepad navigation for the menu buttons.
6. Of 30 set 6 clips, only 11 are played. The other 19 are still referenced by the Resources audio bank, so they will be included in the build. This is documented as intentional for now.
7. PrototypeAudio is created on the initial scene and plays its checkpoint sound immediately, including on the Title screen (`Flow/FlowBootstrap.cs:13`; `Audio/PrototypeAudio.cs:71-73`).

### Checks

- **Build settings:** correct. `ProjectSettings/EditorBuildSettings.asset:8-25` lists all six scenes, enabled, with Title first. Every GUID matches its scene's `.meta`. Credits share the Ending scene (`Flow/FlowScene.cs:140-153`).
- **Persistence and reset:** RunState is persistent and destroys a duplicate instance in Awake (`Flow/RunState.cs:21-48`). PauseMenu and FlowAudio are reused if an existing instance is found (`Flow/PauseMenu.cs:17-24`; `Audio/FlowAudio.cs:15-22`). None of these objects is saved in a scene, so returning to title should not duplicate them. Start and Back to title clear the run, and Confirm starts a fresh lineup and seed (`Flow/FlowScene.cs:74-78`, `:117-120`, `:150-152`; `Flow/RunState.cs:67-90`).
- **Seed:** each confirmed run gets a random 32-bit seed from a GUID, stored as eight hexadecimal characters (`Flow/LineupRoller.cs:33-39`, `:65-69`). It appears on the kidnapping card, in the pause menu, and on the ending card (`Flow/FlowScene.cs:136`, `:148`; `Flow/PauseMenu.cs:54-57`). There is no seed entry or replay control. All eight roster references resolve, and each of the eight choices has candidates for both sectors.
- **Flow:** the intended links are correct: Title → Opening (`FlowScene.cs:74-78`) → pick and kidnapping in the same scene (`:117-137`) → Greybox_Arena → Sector 3 after shutdown plus 1.5 s (`Sector1Flow.cs:21-29`) → Final → Ending and credits → Title (`FlowScene.cs:52-66`, `:150-152`). They are unreachable beyond the first screen because of the blocker above.
- **Pause:** pausing sets timeScale to 0 and unlocks and shows the cursor (`PauseMenu.cs:68-77`). Resuming restores timeScale and re-locks the cursor if it was previously locked; card screens keep it unlocked (`:79-89`). Every GameFlow load force-resumes and sets timeScale to 1 (`Flow/GameFlow.cs:15-20`), including quit to title, which also clears the run (`PauseMenu.cs:98-102`). Hit-stop no longer overrides a pause (`Combat/HitStop.cs:43-48`). No gameplay/UI action-map switching exists, as noted above.
- **Quit:** correct. In the editor, quit stops Play Mode; in a player, it calls Application.Quit (`Flow/GameFlow.cs:22-29`). Both the title and pause menu use it.
- **Banter:** `Flow/Banter.cs:5-13` replaces every `{chosen}` with RunState.ChosenName and falls back to "her" without a run. All eight roster names are non-empty and distinct, and the HUD formats the displayed line (`UI/CombatHud.cs:86`). The shared kidnapping line also uses this formatter (`FlowScene.cs:135`).
- **Death and retry:** unchanged in effect. Death resets the player and Lian within the arena (`Player/ThirdPersonPlayerController.cs:407-420`; `Bosses/DuelistBossController.cs:384-391`), without clearing RunState. A retry does not shut Lian down, so it does not advance the flow.
- **EventSystem:** none exists in any scene or in the scripts. The menus use IMGUI, so they need neither an EventSystem nor an Input System UI module. Each saved scene has one Audio Listener.
- **SFX set 6:** all 30 clips are referenced by `Assets/_Game/Resources/Audio/AudioClipBank.asset:93-124`, and all references in that bank resolve. All 30 are LFS pointers with `filter=lfs`, totaling about 2.32 MiB, and use Decompress On Load, Vorbis, quality 1. Eleven clips play: eight hover sounds, selection confirmation, pause in, and pause out (`Audio/FlowAudio.cs:47-84`).
- **Metadata and LFS:** 280 `.meta` files under `Assets/`, all with unique valid GUIDs. No asset or folder is missing a `.meta`, and none under `Assets/` is orphaned. Only the old root `Assets.meta` remains outside it. No LFS coverage mismatches were found.
- **Direct arena open:** still works. Starting Play in Greybox_Arena creates the runtime flow objects for that scene. With no run started, Sector1Flow stays inactive, so defeating Lian leaves the tester in the arena (`Flow/FlowBootstrap.cs:16-22`; `Flow/Sector1Flow.cs:17-18`). Esc now also pauses in this mode.

## Re-review 9 9:58 AM EST, 1bb4091 and 59f531b

Static, read-only review extending Re-review 8 to the Skybridge (`61ff9c4`) and the flow, pause, and printer changes (`1bb4091`). The fresh fetch showed `59f531b` as the tip of `claude-mode`; after `1bb4091` it changes only turnaround art and `AI_DISCLOSURE.md`. A final fetch showed `266231b`, which changes only design documentation and does not change the game or the committed smoke test. Line numbers below refer to `59f531b`. Nothing was committed or pushed. Script paths are under `Assets/_Game/Scripts/`.

**Verdict: NOT READY.** The flow from Title through the ending is now connected in code, but the Skybridge squad fights are not playable as built.

### Previously reported issues and claimed fixes

- **FlowBootstrap, previous blocker: fixed.** `Flow/FlowBootstrap.cs:14-43` builds the first scene and subscribes a persistent object to `SceneManager.sceneLoaded`, unsubscribing on disable. `Build` creates each scene's objects only if absent (`:45-94`). Starting Play directly in Skybridge or the arena still builds that scene.
- **Paused input, previous major: fixed.** Pausing disables all gameplay input actions and clears the current input (`Flow/PauseMenu.cs:99-110`, `:141-145`; `Input/GameInputReader.cs:58-91`, camera reads the same input at `Player/ThirdPersonCameraRig.cs:103-106`). Resuming sets `ConsumeResumeClick` (`PauseMenu.cs:112-124`). The GUI Resume button fires on mouse release, during OnGUI after that frame's Update, and the following frame has no new click. Keyboard and gamepad resume happen in Update; the reader clears input either because it is still paused or because the consumption flag is set, and the flag clears on the next frame (`PauseMenu.cs:36-45`).
- **Phase transition and Esc: fixed.** The transition accumulates elapsed time only while unpaused and resets when a transition starts (`Bosses/DuelistBossController.cs:137-138`, `:161-165`, `:390`). Skipping the retry intro explicitly ignores Esc and gamepad Start, and ignores all skips while paused (`:155`, `:175-186`).
- **Kidnapping card names Lian: fixed.** `Flow/FlowScene.cs:176-190` always shows `Sector 1 fight: Lian`, and `:218-224` uses Lian's line. `Flow/LineupRoller.cs:50-53` forces Sector 1 to Lian. Choosing Lian shows an explanatory note; Sector 3 uses a different style, so this does not create a duplicate boss.
- **Restart checkpoint: fixed as described.** It reloads the current scene and restores that scene's saved checkpoint (`Flow/PauseMenu.cs:127-133`; `Flow/RunState.cs:160-180`). Entering the boss arena records an Arena checkpoint at `(0, 0.9, −6)` (`Greybox/GreyboxArenaBootstrap.cs:33-41`). On a later card scene, restart reloads that same card.
- **Keyboard and gamepad navigation: partially fixed.** Controls exist for arrows, W/S, Enter, Space, d-pad, left stick, and gamepad A (`Flow/MenuNav.cs:11-51`). Pause menu and printer handle them in Update. FlowScene handles them in OnGUI, which causes the major issue below.
- **Checkpoint sound on Title and Opening: fixed.** `Audio/PrototypeAudio.cs:72-77` skips the startup checkpoint sound in those scenes. The persistent audio object plays this startup sound only once.

### Blockers

None of the remaining issues prevents a mouse-driven run from reaching the ending, because squads can be bypassed. The first major below nevertheless prevents the three Skybridge fights.

### Majors

1. **Skybridge robots rise 10 m into the air.** All three squads are on decks at Y −10 (`Greybox/Sector1SkybridgeBootstrap.cs:54-59`, `:110-112`), but `Enemies/SquadRobot.cs:592-595` sets `p.y = Mathf.Max(0.9f, p.y)` on the first neutral movement. Player attacks use a sphere of radius 0.7 (`Player/KatanaCombatController.cs:352-355`) and jump height is 2.2 m, so normal melee cannot reach them. Deathblow range is measured in 3D (`:421-431`). Most robot hits ignore height, so the floating robots can still attack the player (`SquadRobot.cs:497-526`). Keep each robot at its spawn height or the height of the floor beneath it.
2. **Death and falls do not reset active squads.** Both only teleport the player to the checkpoint (`Player/ThirdPersonPlayerController.cs:405-459`). Squad triggers latch once (`Enemies/SquadTrigger.cs:57-65`), and neither `SquadTrigger` nor `SquadDirector` listens for respawns. Surviving robots keep their state and direction toward the player, and move without checking ledges. The level spec says an uncleared squad should reset if the player dies (`docs/design/sector1-greybox-spec.md:295`). Pause → **Restart checkpoint** reloads the scene and does restart uncleared squads.
3. **Lock-on cannot target squad robots.** `Player/ThirdPersonCameraRig.cs:145-178` considers only `TestDummyEnemy` and `DuelistBossController`, never `SquadRobot`.
4. **Printer UI does not block gameplay input.** Opening the printer changes the camera and cursor but does not stop time or disable gameplay input (`Flow/PrinterStation.cs:138-146`). Only deathblow is suppressed (`Player/KatanaCombatController.cs:70`). Clicking an upgrade, **Print**, or **Close** also triggers a light attack; W/S both navigates and moves the player; Space and gamepad A buy an upgrade and jump; mouse movement rotates the game camera. The player can walk away while the printer remains open. PrinterStation also ignores `PauseMenu.IsPaused` (`PrinterStation.cs:59-88`), so pausing near the printer and pressing E opens it behind the pause menu, after which menu keys control both.
5. **Flow menu navigation runs once per OnGUI event.** `Flow/FlowScene.cs:38-75`, `:80`, `:107`, and `:117` read frame-level input during OnGUI. Unity calls OnGUI several times per frame, normally at least for Layout and Repaint, so one navigation press can move the highlight more than once. Confirming a girl at **Confirm** starts the run (`:117-126`); a later OnGUI call in the same frame draws the Kidnapping card, sees the same confirm press, and loads Skybridge (`:192-193`), skipping the card. The declared `_confirmLatch` field (`:27`) is never used. Other screens are new scenes, but repeated confirm calls can still request the same scene load more than once before the load occurs. Move this input handling to Update.

### Minors

1. **CP2 overlaps the boss gate.** Boss death during a run returns to CP2 at `(0, −25.1, 646)` (`Player/ThirdPersonPlayerController.cs:430-436`). The gate trigger spans Z 646–648 (`Greybox/Sector1SkybridgeBootstrap.cs:292-301`). The player's 0.35 m radius reaches into it, so the player will likely re-enter Lian immediately instead of waiting outside the gate. The spec places CP2 at Z 646 (`docs/design/sector1-greybox-spec.md:278`); move either the respawn point backward or the trigger forward.
2. **CP1 can be skipped, and checkpoints are unordered.** CP1's trigger is 8 m wide on the 14 m K1 deck (`Greybox/Sector1SkybridgeBootstrap.cs:100`, `:268-277`). `Greybox/RunCheckpoint.cs:11-20` and `Flow/RunState.cs:160-167` overwrite the checkpoint unconditionally, so walking back through CP0 replaces CP1.
3. **All squads can be bypassed.** There are no arena barriers, and `Greybox/BossGate.cs:9-17` does not require cleared squads or CP1. A player who skips the squads reaches Lian sooner and reaches the printer without scrap.
4. **Twin Thrusters cannot be bought in a normal run.** It unlocks only when Lian dies (`Flow/Sector1Flow.cs:23-30`), after which the game advances through Sector 3, Final, and Ending. Those scenes create no printer, and Restart checkpoint stays in the current scene.
5. **Closing the printer is the only way to leave it, and gamepad Start cannot pause there.** `Flow/PauseMenu.cs:48-49` suppresses pausing while the printer is open. The printer has no gamepad-specific close button; Esc or the mouse **Close** button closes it (`Flow/PrinterStation.cs:134`, `:237-241`).
6. **An interrupted print loses the purchase.** Scrap is deducted at purchase, and the upgrade is granted when the 2 s print ends (`Flow/PrinterStation.cs:164-202`). Closing during a print still completes it, but changing scenes during those 2 s destroys the printer after payment. The print timer uses unscaled time and ignores pause (`:69-73`).
7. **Insufficient funds gives only an audio cue.** Denial raises the error-sound event, but the panel shows no text explaining it (`Flow/PrinterStation.cs:173-177`; `Audio/FlowAudio.cs:90`).
8. **Static printer and pause state survives editor sessions.** The project disables domain reload (`ProjectSettings/EditorSettings.asset:29-30`). PrinterStation never resets its static flags on destruction, and stopping Play while paused leaves `PauseMenu.IsPaused` set. If a session ends with the printer open, the next session cannot pause until the flag is cleared (`Flow/PauseMenu.cs:48`).
9. **Pick-screen hover conflicts.** Each OnGUI call sets the detail text from keyboard focus and then from the mouse, which can repeatedly fire hover sounds when they differ (`Flow/FlowScene.cs:107-116`, `:135-154`).
10. **Skybridge ignores the project's tuning assets and materials.** It creates default tuning objects (`Greybox/Sector1SkybridgeBootstrap.cs:139-144`, `:173-183`). Their current numeric values match `Assets/_Game/Settings/`, but later asset edits will not affect Skybridge. The printer also rebuilds default tuning after each purchase (`Flow/PrinterStation.cs:194-197`). Skybridge geometry uses Unity's default primitive material (`Sector1SkybridgeBootstrap.cs:314-323`); check for magenta objects in the Editor. Purchasing any upgrade fully restores HP because it reconfigures player vitals (`Flow/UpgradeApplier.cs:36`; `Player/PlayerVitals.cs:51-54`).
11. **Delay after Lian still counts paused time.** `Flow/Sector1Flow.cs:18`, `:29-33` uses an absolute unscaled timestamp, so pausing during the 1.5 s delay can advance immediately on resume.
12. Robots move directly through cover because they translate their transforms (`Enemies/SquadRobot.cs:592`). The S2 Gunner starts at Y −9.0, while its pad top is −9.0 and a standing capsule center would be −8.1 (`Enemies/SquadTrigger.cs:95`, `:123-131`); this becomes irrelevant while the height bug remains.
13. Traffic cars have solid bodies, but the code does not implement the hazard damage described in the comment at `Greybox/TrafficLane.cs:5-6`. `Assets/_Game/Prefabs/PrinterStation.prefab` is unused; the scene creates its printer in code.

### Skybridge checks

- **Build settings:** all seven scenes are enabled and in order, with Sector1_Skybridge as index 2. Every scene GUID matches its `.meta`.
- **Geometry and colliders:** decks, ramps, walls, and cover are Unity cubes with BoxColliders (`Greybox/Sector1SkybridgeBootstrap.cs:189-219`, `:314-323`). The route runs from the back wall at Z 0 to the gate at Z 648. Fixed gaps are 4 m or 8 m, with 4 m stepping stones where the original design had wall runs. MovementTuning gives run 8 m/s, sprint 10.5 m/s, jump height 2.2 m, apex at 0.38 s, falling gravity 45, and a 5 m dash. A level full jump lasts about 0.69 s and travels 5.54 m at run speed; one air dash suspends gravity for 0.18 s and brings that to 10.54 m.
- **Moving platforms:** FB1 moves sideways but still overlaps the route. FB2 spans Z 128–136 and moves to 132–140, leaving 8 m at boarding and 8 m at exit. FB3 spans Z 166–174 and moves to 174–182, leaving 4 m at each timed end. They carry the player (`Greybox/MovingDeck.cs:72-88`).
- **24 m traffic gap, Z 386–410:** cars start at Z 372, X −6, and travel to Z 424 at 6 m/s (`Sector1SkybridgeBootstrap.cs:62`; `Greybox/TrafficLane.cs:20-85`). The player can board one car before the gap and ride it to the other side. Car roofs are 1 m above the deck, within jump height. The optional O1 and O2 caches use separate 4 m and 8 m jumps and are also reachable.
- **Kill planes:** −16 below Z 304, −18 from Z 304 to 498, and −30 from Z 498 onward (`Sector1SkybridgeBootstrap.cs:150-164`). Each is below the floors in its section. The 14 m drop at Z 498 onto D1 does not trigger a respawn.
- **Squad triggers:** full deck width, centered at S1 Z 352, S2 Z 430, and S3 Z 478, with 2 m depth (`Sector1SkybridgeBootstrap.cs:110-112`). Enemies spawn on the corresponding decks after 0.8 s.
- **Checkpoints:** CP0 is at Z 2, respawn `(0, 0.9, 2)`; CP1 triggers at Z 624, respawn `(0, −25.1, 626)`; CP2 is set by the gate. CP0 and CP1 respawns stand on their decks. A fall costs 10% of max HP and death restores full HP.
- **Squad reset:** only a scene reload recreates uncleared squads. Cleared squads remain cleared (`Sector1SkybridgeBootstrap.cs:115-118`).
- **Scrap:** one DontDestroyOnLoad wallet holds all scrap (`Flow/RunState.cs:27-54`). Each robot slot is credited once (`:182-188`), and caches are credited once. S1 gives 24, S2 26, and S3 28, totaling 78; optional caches add 65, and Lian adds 80. Deaths, gate transition, and restarts keep the wallet. Title **Start**, **Quit to title**, and **Back to title** call ClearRun, and confirming a girl calls BeginRun; both reset scrap, credits, squads, caches, upgrades, and the checkpoint (`:78-118`). The HUD shows the wallet in both gameplay scenes.
- **Gate:** the gate and trigger are non-solid triggers. Entering as the player sets CP2 and loads Greybox_Arena, which spawns Lian and skips the arena's squad pads during a run (`Greybox/BossGate.cs:9-17`; `Greybox/GreyboxArenaBootstrap.cs:33-44`, `:333`).
- **Player, camera, and lock-on:** a run spawns at the saved checkpoint facing +Z; a direct Skybridge open spawns at CP0 (`Sector1SkybridgeBootstrap.cs:124-147`). One camera rig attaches to the existing Main Camera and follows the player (`:173-183`). Lock-on works for Lian in the arena, but not for robots, as noted above.

### Printer checks

- The printer is at K1, centered X −4, Z 630, and occupies X −6 to −2. The standing spot is X −1, Z 630, with a 2 m interaction radius (`Greybox/Sector1SkybridgeBootstrap.cs:102`; `Flow/PrinterStation.cs:64-66`). The right side remains open toward the gate.
- Purchases deduct the cost immediately through `RunState.TrySpend`, which rejects insufficient funds without changing the wallet (`Flow/PrinterStation.cs:164-177`; `Flow/RunState.cs:121-126`). Costs are 30/50/80 for the three three-level upgrades and 60 for Twin Thrusters (`PrinterStation.cs:221-228`).
- The printer is not limited to one purchase overall; each upgrade can be bought again until its maximum level. During an active print, further Print calls return without charging (`:164-167`), and maxed upgrades have cost 0 and are rejected (`:170-174`).
- Upgrades persist in RunState and are reapplied when loading Skybridge or the arena, including checkpoint restarts (`Flow/UpgradeApplier.cs:12-39`; `Greybox/Sector1SkybridgeBootstrap.cs:139-144`; `Greybox/GreyboxArenaBootstrap.cs:233-238`, `:357-365`). Direct arena opens retain the serialized tuning on the saved player. BeginRun and ClearRun reset all upgrades.
- Set 6 audio is wired for open, close, accepted purchase, print, and completion; denial uses the set 3 UI error clip (`Audio/FlowAudio.cs:38-103`). All six clip references resolve.

### Run length

All figures here are **estimated and untimed**.

- From the level start at Z 2 to the gate at Z 646 is 644 m: **81 s** running at 8 m/s or **61 s** sprinting at 10.5 m/s. From the S1 trigger at Z 352 it is 294 m: **37 s** running or **28 s** sprinting.
- Nine robots total **370 HP**: S1 has 3 Strikers × 40 = 120; S2 has 2 Strikers × 40 + 1 Gunner × 30 = 110; S3 has 1 Striker × 40 + 2 Lancers × 50 = 140. Lian has **2 × 300 = 600 HP**.
- A light combo deals 34 damage in 1.33 s, about 25.6 damage/s. If every hit landed without interruption, squads would take about 15 s and Lian about 24 s. Lian's posture is 100 per phase, so parries and heavy attacks can allow deathblows before all HP is removed.
- Assuming the robot-height bug is fixed and the player clears every squad without repeated deaths: traversal from the start about **2.5–3 min** including moving platforms and the car; squad combat about **3 min**; printer about **0.5 min**; Lian about **2.5 min** including intros. **Estimated total: about 8.5 minutes**, with a plausible range of 6–11 minutes. From the S1 trigger to Lian's death, estimate about **6.5 minutes**. Skipping all squads would leave roughly **5 minutes**.
- The developer's untimed 10.5 minutes is possible for a cautious first run with some falls or deaths, but it is higher than this estimate.
- The official FAQ says: **"Provide at least 15 minutes of gameplay with a clear start and finish."** Both estimates are below 15 minutes. After Lian, only two placeholder cards and the ending remain, with no further gameplay.

### Metadata, GUIDs, and LFS

At `59f531b`, `Assets/` contains 291 `.meta` files with unique, valid GUIDs. No asset or folder is missing a `.meta`, and no `.meta` under `Assets/` is orphaned; only the old root `Assets.meta` remains outside it. The 104 GUID references in serialized files changed since `4f55c04` resolve to project assets or Unity built-ins, including the PrinterStation prefab script. No LFS coverage mismatches were found; the changed concept images are LFS pointers with `filter=lfs`.

### Smoke test

`docs/qa/smoke-test-first-open.md` now starts at Title and covers the full route through credits, keyboard and gamepad menus, Skybridge checkpoints and squad retries, scrap, the printer, a timed run, pause, and quit. It retains the CachyOS install steps. The diff against the committed `claude-mode` copy is `unity-rereview9-smoke.diff`.

## Re-review 10 10:14 AM EST, 85ec5d6

Fetched \`claude-mode\` fresh. The tip is \`85ec5d6\` "Add G9 and Mireille placeholder turnaround sheets", which is later than \`22b72ec\`. The commits since re-review 9 are \`8a73757\` (Sector 3 Astra Titan and Crown Spire approach), \`81fe3d2\` (re-review 9 fixes), \`fbfac74\` (Pairing Lounge, T0, home printer), \`eff2a79\`, \`edb48ee\` (SFX set 7), \`5386901\` (SFX set 8), \`c4b5c00\`, \`28e82fb\` (Heptarch Engine and 18 s ending beat), \`22b72ec\` (Crown Spire rebuilt as three 16 m tiers), and \`85ec5d6\` (art only). This is a static review. Unity was not run, so nothing here was observed in Play Mode.

**Verdict: NOT READY** for REX MODE's first open. Three blockers stop a normal run from Title to credits.

### Blockers

1. **First entry to Crown Spire spawns off the deck.** \`Sector3ApproachBootstrap.cs:22-27\` starts from (23.96, 0.9, 1.41) on \`T1_Start\`, but when the run is active it calls \`UseCheckpointForScene(Sector3Scene)\` and then uses \`run.CheckpointPosition\`. \`RunState.UseCheckpointForScene\` (\`RunState.cs:212-221\`) sets \`CheckpointScene\` to the requested scene, and when that scene has no saved checkpoint it only supplies a default for the Boss and Sector 1 scenes. On the first entry there is no Sector 3 checkpoint, so \`CheckpointPosition\` is still the Lian arena spawn (0, 0.9, −6), and the check on line 26 passes. The player appears about 24 m from the start deck and falls. **Restart checkpoint** in this scene before any Sector 3 checkpoint uses the same path (\`PauseMenu.cs:142-148\`).
2. **Falls in Crown Spire never respawn.** \`Sector3ApproachBootstrap.cs:38-42\` runs every frame and sets the fall respawn height to the player's current Y minus 12. The threshold moves down with the player, so \`ThirdPersonPlayerController.cs:123-124\` never sees the player below it. A player who falls off a deck, including from blocker 1, keeps falling. The legend says a fall respawns the player at the last safe platform.
3. **Final boss retry drops the player outside the floor.** \`CradleChamberBootstrap.cs:37\` saves checkpoint \`FINAL_GATE\` at (0, 0.9, −22). The floor is a cylinder of diameter 40 (\`CradleChamberBootstrap.cs:28\`, \`GreyboxPlay.cs:94-99\`), so its radius is 20 and Z −22 is outside it. On death, \`ThirdPersonPlayerController.cs:422\` moves the player to the checkpoint before the final-scene branch at lines 445-447 calls \`HeptarchBossController.RetryEncounter\`. The boss itself resets correctly (\`HeptarchBossController.cs:104-129\`: phase, segment, HP, core, spectacle, ending flags, time, and position), but the player lands off the floor and falls to the −8 fall plane, which respawns them at the same point. A fall off the edge does the same. The first spawn at (0, 0.9, −17.5) is on the floor, so the fight can be won without dying; any death or fall in the final fight is a dead end.

### Re-review 9 fixes in 81fe3d2

| Item | State at \`85ec5d6\` |
|---|---|
| Robot height | Fixed. \`SquadRobot.cs:130\` stores \`_floorY\`, and line 616 restores it. |
| Squad reset on death or fall | Fixed. \`ThirdPersonPlayerController.cs:416\` and \`423\` call \`SquadTrigger.ResetActiveSquads\` (\`SquadTrigger.cs:27\`). |
| Lock-on for SquadRobot | Fixed. \`ThirdPersonCameraRig.cs:189\`. Lock-on also includes the Conductor (211) and Heptarch (200). |
| Printer input blocking and pause | Fixed. \`GameInputReader.cs:88\` clears input while \`PrinterStation.IsOpen\`. \`PauseMenu.cs:63\` closes an open printer instead of pausing. |
| FlowScene input and confirm latch | Fixed. \`FlowScene.cs:38-47\` reads input in \`Update\` with \`_confirmLatch\`. |
| CP2 overlapping the gate | Fixed. \`BossGate.cs:12\` respawns at (0, −25.1, 642). |
| CP ordering | Partly fixed. \`RunState.cs:169\` refuses a lower rank in the same scene, but \`RunCheckpoint.cs:20\` still sets the local respawn unconditionally, so walking back can move the local respawn backward. |
| Squad bypass | Not fixed. No barriers were added. The Sector 3 squad triggers are 16 m wide on 18–22 m decks (\`Sector3ApproachBootstrap.cs\` PlaceSquad). |
| Twin Thrusters | Fixed. \`RunState.cs:96\` and \`161\` unlock the Sector 1 blueprint at the start of a run. |
| Interrupted print | Fixed. The pending upgrade is stored in \`RunState.PendingUpgradeId\` (\`RunState.cs:26\`) and completed later. |
| Insufficient-funds text | Fixed. \`PrinterStation.cs:247\`. |
| Static flags, domain reload off | Fixed. \`PauseMenu.cs:42\` resets on SubsystemRegistration, and \`GameFlow.Load\` resets pause and printer state. |
| Default tuning and materials | Tuning fixed through \`GameAssets\`. Materials partly fixed: \`GreyboxPlay.Box\` (\`GreyboxPlay.cs:82-91\`) still tints the default primitive material, which is used by the lounge, tutorial, home base, Sector 3, and Cradle. Check for magenta. |
| Paused Lian delay | Not fixed. \`Sector1Flow.cs:29-32\` uses an absolute unscaled timestamp. \`Sector3Flow.cs:27-30\` repeats the pattern with 2.5 s. |

### 8a73757 and 22b72ec: Sector 3

- Build settings now list ten enabled scenes: Title, Opening, Tutorial, HomeBase_Printer, Sector1_Skybridge, Greybox_Arena, Sector3_Approach, Sector3_Arena, Cradle_Chamber, Ending. \`Final_Placeholder\` and \`Sector3_Placeholder\` are out of the list; \`Sector3_Placeholder.unity\` is still on disk.
- \`FlowBootstrap.cs:81-98\` builds the approach, arena, and Cradle on load. After Lian, \`Sector1Flow.cs:33\` loads Sector3_Approach. The approach gate (\`Sector3ApproachBootstrap.cs:184-188\`) loads Sector3_Arena and saves \`S3_GATE\` at (23.81, −47.1, 50). After the Titan, \`Sector3Flow.cs:31\` loads Cradle_Chamber.
- \`22b72ec\` matches the World legend: three tiers of 16 m from Y 0 to −48, 100 m each, lifts L1–L3, rings on tiers 1 and 3 with side bypasses, squad decks, C1–C3, the tip printer, and the gate.
- **Major: lift timing.** \`Sector3ApproachBootstrap.cs:141\` sets \`period = 4\`, but the shuttle cycle is hold 1.5 + travel 2 + hold 1.5 + travel 2 = 7 s (\`MovingDeck.cs\` Shuttle). \`Mathf.Repeat\` wraps at 4 s, so the lift reaches the bottom at 3.5 s and snaps back to the top at 4 s, and the player on it is carried up.
- Astra death returns to \`S3_GATE\` on the K2 deck (\`ThirdPersonPlayerController.cs:440-443\`). The arena is rebuilt on load, so the Titan starts at Phase 1. The Titan slow motion saves and restores timeScale around pause.
- The exposed Titan gauntlet and core are unparented (\`ConductorBossController.cs:883\`), so hits on them may not reach the boss. The body can still be hit. Minor, needs a Play Mode check.
- Sector 3 squads S3_S2, S3_S3, and S3_S4 all use \`BuildS2\`. Minor composition difference from the spec.

### fbfac74: Pairing Lounge, T0, home printer

- Confirming a pick starts the lounge cutscene (5 s sweet scene, 22 s kidnapping), then Tutorial at T0, then HomeBase_Printer, then Sector1_Skybridge. The old kidnapping card is no longer drawn (\`FlowScene.cs:214\`, \`DrawKidnapping\` is unused), so the chosen girl's Sector 1 naming and the seed display on that card are gone.
- The lounge skip accepts any key except Esc, or gamepad A or Start (\`PairingLoungeBootstrap.cs:239-245\`). Start is also the pause button, so a gamepad skip may also pause. The skip does not check \`PauseMenu.IsPaused\`. \`girls[i]\` at line 144 has no length check.
- T0 exit at Z 78 loads the home base without requiring the lessons or the Striker (\`TutorialBootstrap.cs:82-85\`). Minor.
- Home base: the starter cache gives 30 scrap (\`HomeBasePrinterBootstrap.cs:65-69\`), and the cheapest upgrade costs 30 (\`PrinterStation.cs:302-308\`). The lift opens after any upgrade. No dead end found if the cache can be collected.
- \`PrinterStation.BlocksCombatInput\` is true while merely in range (\`PrinterStation.cs:96\`), so deathblows are blocked near a closed printer. Minor.

### 28e82fb: Heptarch Engine and ending

- The engine has 3 segments of 360 HP and posture 150 (\`CradleChamberBootstrap.cs:80-93\`). Lock-on includes it. The core is unparented while exposed (\`HeptarchBossController.cs:485\`), the same concern as the Titan.
- The final deathblow sets \`EndingReady\` (\`HeptarchBossController.cs:556-560\`). \`EndingBeat.cs:16-40\` runs 18 s of unscaled time, paused while the pause menu is open, then loads Ending. The black fade covers only the last 0.4 s.
- The Ending card clears the run and returns to Title (\`FlowScene.cs:88-92\`). \`RunState.ClearRun\` (\`RunState.cs:107-126\`) clears scrap, upgrades, blueprint, pending print, credited slots, squads, caches, and scene checkpoints. **Quit to title** also clears the run (\`PauseMenu.cs:151-154\`). The ending → credits → title transition and cleanup look correct in code.
- The Heptarch plays no audio. Set 8 is not wired.

### Audio sets 7 and 8

- Set 7 (\`edb48ee\`, Astra and Titan): 27 WAV files, all Git LFS pointers, and all 27 are referenced by \`Resources/Audio/AudioClipBank.asset\`.
- Set 8 (\`5386901\`, Sector 2 brawler Rhea): 42 WAV files, all Git LFS pointers, and none is referenced by the bank or by code. They are unused, which fits Sector 2 not being built.

### Metadata

At \`85ec5d6\`, \`Assets/\` has 390 \`.meta\` files with unique, valid GUIDs, none missing, and no orphan except the old root \`Assets.meta\`. All ten build-settings scenes resolve. No LFS coverage mismatches. Serialized GUID references that do not resolve are Unity package scripts in the URP settings and in \`Greybox_Arena.unity\` (light, camera data, volume), as in earlier reviews.

### Run length: ESTIMATE, untimed

Static estimate only. Nothing was timed.

| Segment | Skilled (min) | First clear (min) | Basis |
|---|---:|---:|---|
| Title, pick, lounge and kidnapping | 0.5 | 1.0 | 27 s cutscene, skippable |
| T0 tutorial | 1.0 | 2.5 | about 80 m lane, one training Striker |
| Home-base printer | 0.5 | 1.0 | cache, one 30-scrap print, lift |
| Skybridge, 648 m, 3 squads | 3.5 | 5.5 | travel plus S1–S3 |
| Lian, 2 × 300 HP | 3.0 | 4.5 | about 25/s combo damage with gaps, one or two deaths on a first clear |
| Crown Spire, 300 m descent plus tip, 4 squads, lifts | 3.5 | 6.0 | lifts, jumps, rings, S3_S1–S4 |
| Astra Titan, 3 × 320 HP | 4.0 | 6.0 | growth, giant-punch spectacle, retries |
| Heptarch Engine, 3 × 360 HP | 4.0 | 6.0 | three deathblows |
| Ending beat and credits | 0.5 | 0.5 | 18 s beat plus card |
| **Total** | **about 20.5** | **about 33** | |

Assumptions: run speed 8 m/s with slower effective travel through jumps and lifts; combo damage about 25/s with partial uptime; first clear includes learning and a few deaths in each boss and the descent; no squad is skipped; the cutscene is watched. Placeholder cards add nothing now.

Compared with the official FAQ, "Provide at least 15 minutes of gameplay with a clear start and finish.", the estimate is above 15 minutes for both a skilled run and a first clear, but only if the three blockers are fixed so the run can reach credits. It is an estimate, not proof.

Compared with the developer's claim of about 28 min skilled and about 40 min on a first clear: my skilled estimate is about 7.5 min lower and my first-clear estimate about 7 min lower. The likely differences are assumptions: the developer may use the GDD pacing values (GDD §11 gives the MVP first run about 47 min and a fast MVP run about 31–32 min, including Sector 2 design values that are not built), may count more retry time, or may assume slower boss damage than the combo rate used here. The claim was not found in the repo, so its basis could not be checked. Only REX MODE's timed run can settle it.

### Smoke test

\`docs/qa/smoke-test-first-open.md\` now starts at Title and covers the lounge, T0, home printer, Skybridge, Lian, Crown Spire, Astra, the Heptarch, the ending beat, credits, pause and quit, a stopwatch timed run, and a new section for REX MODE's OBS timed-run proof (build or commit, start and end stamps, death count, video file). The CachyOS steps are kept. The diff against the committed copy is \`unity-rereview10-smoke.diff\`, and it applies cleanly.

## Re-review 11 10:20 AM EST, 9e89e8d

Fetched \`claude-mode\` fresh. The tip is \`9e89e8d\` "Rename G9 turnaround to Miyako and add style-audit v2 sheets", later than \`0084702\`. Since re-review 10: \`b031c1e\` (blockouts), \`d977838\` (GDD v0.5.8 and Sector 3 greybox spec), \`0084702\` (the claimed re-review 10 fixes and the committed smoke test), and \`9e89e8d\` (art only). Static review only; Unity was not run.

**Verdict: NOT READY** for REX MODE's first recorded Title-to-credits run. One new blocker stops the Crown Spire descent.

### Blockers from re-review 10

| Blocker | State at \`9e89e8d\` |
|---|---|
| Crown Spire first-entry spawn | Fixed. \`Sector3ApproachBootstrap.cs:26-27\` saves \`S3_Start\` at (23.96, 0.9, 1.41) when Sector 3 has no checkpoint, and line 29 uses it. \`RunState.cs\` also adds a Sector 3 default of (23.96, 0.9, 1.41) in \`UseCheckpointForScene\`. |
| Crown Spire kill plane | Changed, but the replacement is a new blocker (below). The plane no longer follows the player (\`Sector3ApproachBootstrap.cs:40-56\`). |
| Heptarch retry point | Fixed. \`CradleChamberBootstrap.cs:37\` saves \`FINAL_GATE\` at (0, 0.9, −17.5), on the floor. |

### New blocker

**Crown Spire fall plane respawns the player on solid decks.** \`Sector3ApproachBootstrap.cs:44-47\` anchors the plane to the checkpoint height, and \`FallPlane\` (lines 50-56) returns −28 when the checkpoint Y is above −16, −44 when it is above −32, and −60 otherwise.

- After C1 (Y −15.1), the plane is −28. Tier 2 continues down to \`T2_DashLand\` and \`S2_Deck\` at floor Y −30 (\`Sector3ApproachBootstrap.cs:90-91\`), where the player stands at about Y −29.1, below −28. C2 comes only after those decks (line 94).
- After C2 (Y −31.1), the plane is −44. Tier 3 continues to \`T3_DashLand\` and \`S3_Deck\` at floor Y −46 (lines 105-106), player about Y −45.1. C3 comes after (line 109).

The player is respawned at the checkpoint as soon as they stand on those decks, and again on every retry, so the descent cannot be completed without a shortcut. The player transform is about 0.9 m above the floor, as the spawn heights show (0.9 on a floor at 0).

### Majors from re-review 10

| Major | State |
|---|---|
| Lift cycle | Fixed. \`Sector3ApproachBootstrap.cs:164-166\` uses \`axis = down\` and \`period = 7\`, matching hold 1.5 + travel 2 + hold 1.5 + travel 2. The new transfer lift uses period 12 for a 10 s cycle, which only adds a longer hold at the top. |
| Squad bypass | Fixed in code. Entry and exit barriers span the deck width on Skybridge S1–S3 (\`Sector1SkybridgeBootstrap.cs:122-124\`) and Sector 3 S3_S1–S3_S4 (\`Sector3ApproachBootstrap.cs:140-144\`). The exit stays closed until the squad is cleared, and a reset reopens the entry (\`SquadTrigger.cs\`). Needs a Play Mode check that barriers cannot be jumped or dashed around. |
| Checkpoint ordering | Fixed. \`RunCheckpoint.cs:19-21\` sets the local respawn to the run checkpoint position, which does not move backward when a lower-ranked checkpoint is refused. |
| Paused post-boss delays | Fixed. \`Sector1Flow.cs\` and \`Sector3Flow.cs\` count down \`_advanceLeft\` only while \`Update\` runs, and \`Update\` returns while paused. |

### Minors from re-review 10

| Minor | State |
|---|---|
| Lounge skip on gamepad Start | Fixed. \`PairingLoungeBootstrap.cs:305\` accepts only button South. The cutscene also pauses while paused (line 42). |
| T0 exit without lessons | Fixed. \`TutorialBootstrap.cs:82-83\` requires the parry, the dodge, and the Striker defeated, and shows a prompt otherwise. |
| Deathblow blocked near a closed printer | Fixed. \`PrinterStation.cs:97\` blocks only while open. |
| Hits on exposed cores | Fixed in code. \`CombatHitRelay\` is added to the Titan gauntlet and core (\`ConductorBossController.cs:160\`, \`169\`) and the Heptarch core (\`HeptarchBossController.cs:100\`). Player hits use \`GetComponentInParent<ICombatTarget>\` (\`KatanaCombatController.cs:360\`), which finds the relay. |
| Greybox materials | Fixed in code. \`GreyboxPlay.Tint\` assigns \`GameAssets.Floor()\`, which is \`Greybox_Floor.mat\`, a URP Lit material. |
| Kidnapping card and seed | Fixed. The lounge now shows the Kidnapping card with the seed (\`PairingLoungeBootstrap.cs\` Finish, \`FlowScene.cs:117-129\`), and Continue loads Tutorial (\`FlowScene.cs:254\`). |
| \`girls[i]\` length | Fixed. \`PairingLoungeBootstrap.cs:194-195\`. |
| Sector 3 squad makeup | Fixed. \`Sector3ApproachBootstrap.cs:124-127\` uses the four \`BuildS3Mvp\` squads. |

### Loop, regressions, metadata

- The Title → credits route is unchanged: Title, pick, lounge, Kidnapping card, Tutorial, HomeBase_Printer, Skybridge, Lian, Crown Spire, Astra, Cradle_Chamber, ending beat, Ending, Title. The new blocker is the only dead end found in code.
- No other regression was found in the changed scripts. The tutorial lesson gate could trap a player only if the Striker cannot be defeated; after the dodge lesson it is no longer invulnerable.
- \`Assets/\` has 391 \`.meta\` files, unique valid GUIDs, none missing, and only the old root \`Assets.meta\` orphaned. \`CombatHitRelay.cs.meta\` is present. Build settings still list the same ten enabled scenes in order. No LFS coverage mismatches.

### Smoke test

The committed \`docs/qa/smoke-test-first-open.md\` at \`9e89e8d\` is byte-identical to the re-review 10 local copy. It still says \`85ec5d6\`, still lists the three old blockers as expected failures, and does not mention the squad barriers, the lesson gate, or the Kidnapping card. It does not match the code at the tip. The corrected local copy is \`docs/qa/smoke-test-first-open.md\`, and the diff against the committed copy is \`unity-rereview11-smoke.diff\`, which applies cleanly. The smoke test describes itself as an editor check, so the recorded run should be the editor in Play Mode from \`Title.unity\`, with Movement Test Mode off.

### Run length

Unchanged from re-review 10: an untimed estimate of about 20.5 min skilled and about 33 min on a first clear. The squad barriers and the tutorial lesson gate do not change the estimate materially. It stays above the FAQ minimum, "Provide at least 15 minutes of gameplay with a clear start and finish.", but the run cannot reach credits while the Crown Spire blocker stands.

## Re-review 12 10:23 AM EST, aca936f

Fetched `claude-mode` fresh. The tip is `aca936f` "Keep Crown Spire fall planes below every deck before the next checkpoint". Since `9e89e8d`: `327988b` (two protagonist placeholder images and AI_DISCLOSURE.md) and `aca936f`. Static review only; Unity was not run.

**Verdict: READY** for REX MODE's first recorded Title-to-credits run in the editor, Play Mode from `Title.unity`, with `movementTestMode` off. This is READY on a static check only. He should still stop if the Console shows red errors after import.

### Crown Spire fall planes

`Sector3ApproachBootstrap.cs:32-33` sets the plane on scene start, lines 41-48 update it, and lines 56-68 map the checkpoint ID to a plane. The player's transform stands 0.9 m above the floor.

| Segment | Surfaces (`Sector3ApproachBootstrap.cs`) | Lowest floor | Lowest player center | Plane | Clearance below floor / below player |
|---|---|---:|---:|---:|---:|
| Start to C1 | Transfer lift 12 → 0 (184-189), Crown Anchor 0, Anchor connector 0, T1_Start 0, L1 0 → −8, T1_Land −8, R1_Deck and R1_Bypass −8, T1_Merge −8, T1_Ramp −8 → −10, T1_JumpLand −12, T1_DashLand −14, S1_Deck −14, T1_EndRamp −14 → −16, C1 −16 (77-92) | −16 | −15.1 | −24 | 8 m / 8.9 m |
| C1 to C2 | T2_LaneA −16, L2 −16 → −24, T2_Land −24, T2_LaneB −24, T2_Ramp −24 → −26, T2_JumpLand −28, T2_DashLand −30, S2_Deck −30, T2_EndRamp −30 → −32, C2 −32 (95-104) | −32 | −31.1 | −38 | 6 m / 6.9 m |
| C2 to C3 | T3_Lane −32, L3 −32 → −40, T3_Land −40, R2_Deck and R2_Bypass −40, T3_Merge −40, T3_Ramp −40 → −42, T3_JumpLand −44, T3_DashLand −46, S3_Deck −46, T3_EndRamp −46 → −48, C3 −48 (107-119) | −48 | −47.1 | −54 | 6 m / 6.9 m |
| C3 to the tip | S4_Deck, Tip_Link, K1, K2, all −48 (122-125) | −48 | −47.1 | −60 | 12 m / 12.9 m |

Lifts move downward by twice their amplitude (`Sector3ApproachBootstrap.cs:172-189`, `MovingDeck.cs`), so L1 reaches −8, L2 −24, L3 −40, and the transfer lift 0. The transfer lift lowest point is on the level of Crown Anchor. All planes are finite and `ThirdPersonPlayerController.cs:123-124` respawns the player below the plane, so no fall continues indefinitely. A player falling from a higher tier may land on a lower tier where they overlap; that does not block progress.

### Boundaries and transitions

- First entry saves `S3_Start` (`Sector3ApproachBootstrap.cs:26-27`), which uses the default −24. The plane changes at C1 (−38), C2 (−54), and C3 (−60). Each of those decks is reached on the previous segment's lower plane, which already covers that deck.
- Walking back to an earlier checkpoint is refused by `RunState.SetCheckpoint` (`RunState.cs:169`), so the later plane stays, and earlier surfaces are higher.
- A death or fall before the next checkpoint returns to the last checkpoint (`ThirdPersonPlayerController.cs:405-423`, `466-472`) without changing `CheckpointId`, so the same plane remains.
- **Restart checkpoint** calls `UseCheckpointForScene` and reloads the scene (`PauseMenu.cs:142-148`). `RunState.cs:214-237` restores both the position and the checkpoint ID, and the new scene sets the matching plane.
- The tip gate saves `S3_GATE` at (23.81, −47.1, 50) and loads Sector3_Arena (`Sector3ApproachBootstrap.cs:222-235`, `BossGate.cs`). The arena saves `S3_ARENA` and sets its own plane to −8 (`Sector3ArenaBootstrap.cs:27-30`). Death in the arena returns to `S3_GATE` (`ThirdPersonPlayerController.cs:440-443`), which uses −60.

### Regressions

No regression found. `Sector3ApproachBootstrap.cs` is the only code file changed since `9e89e8d`. Opening `Sector3_Approach` directly without an active run now always uses −24 (`Sector3ApproachBootstrap.cs:32`, `47`), so a direct-open test would respawn on the lower tiers. This is minor and does not affect a run started from Title. Metadata: 391 `.meta` files, unique GUIDs, none missing; no LFS mismatches; the two new protagonist images are outside `Assets/` and are LFS pointers.

### Smoke test and recorded run

The committed smoke test at `aca936f` is identical to the corrected re-review 11 copy. It still expects the re-review 11 blocker on tiers 2 and 3, so it does not match the tip. The corrected copy is `docs/qa/smoke-test-first-open.md`; the diff `unity-rereview12-smoke.diff` applies cleanly.

The 15 ordered steps are in `first-recorded-run-steps.md`.

Run length is unchanged: an untimed estimate of about 20.5 min skilled and about 33 min on a first clear.

## Re-review 13 10:30 AM EST, 951c515

Fetched `claude-mode` fresh. The tip is `951c515` "Add the MVP hair-colour picker and salvage gauntlet scrap intake"; there is nothing later. Reviewed `aca936f..951c515`. Static review only; Unity was not run.

**Verdict: READY** for the first recorded Title-to-credits run. No blockers and no majors found. Apart from the added hair step, the route is unchanged.

### Hair picker and flow

- Start on Title opens the hair picker on the same scene, and confirming it clears the run and loads Opening (`FlowScene.cs:54-82`). There are six swatches, and Black is the default (`HairPalette.cs:12-33`).
- Keyboard and gamepad confirm are read in `Update` with `_confirmLatch` (`FlowScene.cs:41-50`). `OnGUI` only handles mouse buttons, including **Continue** (`FlowScene.cs:213-226`). Navigation uses Left/Right arrows, A/D, d-pad, and left stick (`MenuNav.cs:34-51`).
- The choice is saved to PlayerPrefs and `RunState.HairIndex` (`HairPalette.cs:35-41`). `BeginRun` reloads it (`RunState.cs:99`). `HeroLook` is attached to every gameplay player (`GreyboxPlay.cs:20`, `42`; `GreyboxArenaBootstrap.cs:209`, `231`; `Sector1SkybridgeBootstrap.cs:150`).
- **Minor:** a new game does not reset hair to Black. The last confirmed colour is remembered across runs and across editor sessions (`HairPalette.cs:30-33`). Clearing the run clears scrap and upgrades but leaves the hair choice. The picker still appears, so the player can choose Black. This is persistent settings behavior, not necessarily a bug.
- **Minor:** the Title hair picker has no Back or cancel button. The swatches are square buttons, and the selected marker is drawn after the swatch (`HairPicker.cs:19-30`), so the marker box may cover the selected colour. The hint in GDD §2.1 to preview the colour on the hero is not implemented; only the name changes.

### Pause Settings

- Settings is the fifth item (`PauseMenu.cs:72`, `126-130`, `151-154`). Opening it keeps the game paused, so timeScale stays 0 and gameplay input stays disabled (`PauseMenu.cs:158-169`).
- Confirm or **Apply** saves the colour and returns to the pause menu (`PauseMenu.cs:62-67`, `108-113`). Esc or gamepad Start returns to the pause menu without saving (`PauseMenu.cs:83-88`). The if/else structure prevents one confirm from acting on both screens.
- Resuming restores timeScale and input (`PauseMenu.cs:172-184`). `Pause()` clears `_settings` (line 161), so a leftover settings flag cannot reopen it on the next pause. No new static mutable state was added.
- **Minor:** the Settings picker has no mouse Close or Cancel button, and gamepad B does not close it.

### Scrap intake VFX

- The VFX fires only after a successful credit for kills (`SquadDirector.cs:122-123`), caches (`ScrapPickup.cs:41-45`), and the Lian and Titan rewards (`Sector1Flow.cs:28-33`, `Sector3Flow.cs:28-31`). `ScrapIntake` itself never changes the wallet, so scrap is not double-counted. The boss gear event carries amount 1 but does not add scrap.
- Boss rewards spawn during the 1.5 s and 2.5 s pre-transition delays. The fragments last 0.40 s of scaled time (`ScrapIntake.cs:62-70`) and are normal scene objects, so a scene load removes any remainder.
- If the player is absent, `ScrapIntake.Play` uses the source position (`ScrapIntake.cs:27-30`). If a boss has already been removed, the source falls back to `Vector3.zero`, which is minor.
- **Minor:** the VFX is not pooled. Each intake creates 2–6 cubes and calls `FindAnyObjectByType<HeroLook>` (`ScrapIntake.cs:27-45`). Each cube also instances a material, which is not explicitly destroyed. `Radius = 8f` is declared but unused; every fragment flies to the recorded palm position.
- **Minor:** the fragments fly to the palm position captured when the effect starts, so they do not follow a moving hero (`ScrapIntake.cs:65`).
- **Minor:** hair, gauntlet, and scrap fragments color the default primitive material (`HeroLook.cs:50`, `63`; `ScrapIntake.cs:39-41`) instead of using `GreyboxPlay.Tint`. Check for magenta.
- **Event:** nothing subscribes to `OnScrapIntake` (`CombatEvents.cs:41`, `91`). There is therefore no unmatched subscription to leak, but no listener either. The boss scrap event is raised with kind `Enemy`; only the gear event uses `BossGear` (`Sector1Flow.cs:32-33`).

### Audio

- **Minor:** no new audio was wired. The hair picker and scrap intake are silent in the new code. GDD §2.1 asks for a suction sound followed by a metallic clink. The existing `Assets/_Game/Audio/sfx/2027-01-01-set2/scrap_pickup_01.wav` through `_03.wav` are not referenced by any scene or asset.

### Metadata

395 `.meta` files with unique, valid GUIDs and none missing; only the old root `Assets.meta` is orphaned. All four new scripts have `.meta` files. No LFS mismatches. The build scene list is unchanged: the same ten enabled scenes in order.

### Documents

Both documents are now committed, and both committed copies matched the previous local copies. Updated `docs/qa/smoke-test-first-open.md` and `first-recorded-run-steps.md` for the hair step, the timer starting at Title Start before the picker, Pause Settings, and the scrap VFX. Diffs: `unity-rereview13-smoke.diff` and `unity-rereview13-steps.diff`; both apply cleanly.

Run length is essentially unchanged: an untimed estimate of about 20.5 min skilled and about 33 min on a first clear, plus a few seconds for the hair picker.

## Re-review 14 10:42 AM EST, ade8255

Fetched `claude-mode` fresh. The tip is `ade8255` "Add the astral left hand and the sector-boss gear-tear beat"; there is nothing later. Reviewed `75ab189..ade8255`. Static review only; Unity was not run.

**Verdict: READY** for a first recorded run that plays both gear-tear beats straight through, with the majors below to watch for. There is no unconditional blocker on the normal route.

### 58ee4df: GDD v0.6.0

The MVP route and scene order are unchanged. The salvage gauntlet becomes a cyan astral left hand, and scrap intake becomes constellation threads with the same 0.40 s pull. After each sector boss's final deathblow there is a 2.5 s gear-tear beat; the Heptarch has none. The GDD says the beat replaces an existing 2.5 s defeat timeline and adds no time.

### Gear-tear flow

- Only `Sector1Flow` and `Sector3Flow` create `GearTearSequence`. The beat starts when the boss is no longer alive: Lian shuts down when the final deathblow lock ends (`DuelistBossController.cs:373-379`), and the Titan shuts down after its 1.2 s shrink (`ConductorBossController.cs:268-276`). The Heptarch and the 18 s ending beat are unchanged.
- Normal beats lock input at the start (`GearTearSequence.cs:62`) and unlock it at the end (`GearTearSequence.cs:140`). Pause freezes the timer (`GearTearSequence.cs:69`), including while Settings is open.
- The first viewing cannot be skipped. A skip needs `SeenGearTear` for that boss and at least 0.50 s (`GearTearSequence.cs:84-90`). Esc pauses instead of skipping.
- Rewards are written once in a normal beat: `CreditScrap` uses unique slots (`RunState.cs:260-265`), and the stripped, claimed, and seen flags are sets.
- The old `Sector1Flow` and `Sector3Flow` delays were removed. Only `Finish` loads the next scene, and `_ended` prevents a second finish, so there is no double load (`GearTearSequence.cs:125-143`).
- Quit to title during the beat clears the run, including the pending tear (`RunState.cs:131-134`).
- `GearTearSequence` does not change timeScale. `GameFlow.Load` restores time and resumes pause. `IsPlaying` is reset in `Finish` and `OnDestroy` (`GearTearSequence.cs:246-249`); however, no other code reads `IsPlaying`.

### Majors

1. **Reloading with a pending tear loses ungranted rewards and does not advance.** `Sector1Flow.cs:21-24` and `Sector3Flow.cs:20-23` call `RecoverAndAdvance` on a new `GearTearSequence`. `RecoverAndAdvance` never calls `Begin` (`GearTearSequence.cs:145-154`), so the new object has no sector, boss, gear, scrap amount, or next scene. `Acquire` credits nothing (`GearTearSequence.cs:116`), no stripped or claimed flag is written, and `Finish` clears the pending flag without loading a scene (`GearTearSequence.cs:133-142`). The reloaded arena starts a fresh boss fight. Losing the reward before 1.30 s is permanent unless the boss is fought again; after 1.30 s the earlier reward remains and is not doubled. This also happens if the player dies during the beat, because death loads the approach and the pending flag stays set until the arena is entered again. **Fix:** store the pending sector's data and reconstruct the sequence before finishing.
2. **Titan projectiles can still hit the player after the Titan dies.** `ConductorBossController` ticks its shots before checking whether the boss is alive (`ConductorBossController.cs:373-376`). Shots are cleared only in `ResetEncounter` (`ConductorBossController.cs:216`). The beat locks input but does not make the player invulnerable; both bosses remove their invulnerability when they shut down. A remaining shot can therefore kill the locked player, leading to the recovery failure above.
3. **Resuming from pause unlocks input during the beat.** `PauseMenu.Resume` always enables gameplay input (`PauseMenu.cs:188`), and `GearTearSequence` does not lock it again. The player can move and attack for the rest of the beat. Input is released anyway at the end, so this does not leave input stuck.

### Minors

- **Repeat viewing differs from the GDD.** Seen flags live only in `RunState` and are cleared by `BeginRun` and `ClearRun` (`RunState.cs:105-109`, `131-134`). Nothing is stored in PlayerPrefs. GDD §2.2 says later runs should allow skipping. In a normal single run each sector boss is defeated once, so in practice every beat is unskippable. The first-viewing protection itself works.
- Any keyboard key skips a repeat viewing, and the skip key does not need a latch. If the next scene is gameplay, a held key is unlikely to cause a new press, but confirm in Play Mode. There is no second load because `Finish` is guarded.
- The beat does not restore the camera before the end, and the GDD's blend back from 2.00 s is missing.
- `IsPlaying` has no `SubsystemRegistration` reset. `OnDestroy` resets it, and nothing reads it, so there is no observed effect.
- No listener subscribes to the six new gear-tear events or to `OnScrapIntake`, so the beat has no dedicated audio.
- **VFX allocation:** scrap intake still creates 2–6 cubes per intake. Each fragment now also creates a LineRenderer and a new material (`ScrapIntake.cs:60-64`), and neither the thread material nor the tinted materials are explicitly destroyed. The shader is found at runtime with `Shader.Find("Universal Render Pipeline/Unlit")`; if that shader is stripped from a player build, the fallback `Sprites/Default` is used, and if both are missing the constructor throws. Check a built player for magenta or missing threads.
- The astral hand uses `GreyboxPlay.Tint` and creates material instances per player.

### Metadata

396 `.meta` files with unique, valid GUIDs and none missing; only the old root `Assets.meta` is orphaned. `GearTearSequence.cs.meta` is present. No LFS mismatches. The same ten build scenes remain enabled in order.

### Documents and run length

Both committed documents matched the previous local copies. Updated `docs/qa/smoke-test-first-open.md` and `first-recorded-run-steps.md`. Diffs: `unity-rereview14-smoke.diff` and `unity-rereview14-steps.diff`; both apply cleanly.

Run length changes by only about 1 second: Lian's post-shutdown wait grows from 1.5 s to 2.5 s, and Astra's stays 2.5 s. The untimed estimate remains about 20.5 min skilled and about 33 min on a first clear.

## Re-review 15 10:45 AM EST, 5f3e9b1

Fetched `claude-mode` fresh. The tip is `5f3e9b1` "Fix gear-tear recovery, Titan shot cleanup, and pause resume during the beat", the only commit in `ade8255..5f3e9b1`; there is nothing later. Static review only; Unity was not run. Nothing was committed or pushed.

**Verdict: READY** for the first recorded run. All three re-review 14 majors are fixed. Remaining items are minor.

### Re-review 14 items

- **Recovery: fixed.** `Begin` saves the sector, boss, gear, scrap, scrap slot, and next scene (`GearTearSequence.cs:62`, `RunState.cs:291-299`). After **Restart checkpoint**, `PauseMenu.cs:192-199` reloads the same arena. After death, `ThirdPersonPlayerController.cs:432-444` returns to the preceding sector, keeping the pending data until the player re-enters the arena through `BossGate.cs:14-23`. Both flows then recover (`Sector1Flow.cs:21-25`, `Sector3Flow.cs:20-24`). `RecoverAndAdvance` restores every field and calls `Tear`, `Acquire`, and `Finish` (`GearTearSequence.cs:173-193`). Scrap is credited through a unique slot, and claimed gear is a set (`RunState.cs:265-271, 325-329`). This applies within the same running session; pending run data is in memory only.
- **Titan shots: fixed.** Entering Shutdown clears the shots (`ConductorBossController.cs:276-277`), and `TickCombat` clears them and returns while Shutdown (`ConductorBossController.cs:375-379`). `ClearShots` expires and destroys each projectile (`ConductorBossController.cs:1193-1201`, `ConductorProjectile.cs:51-57`); expired projectiles do not tick (`ConductorProjectile.cs:59-61`).
- **Invulnerability: fixed.** A separate `GearTear` flag is set by `Begin` (`PlayerVitals.cs:25`, `GearTearSequence.cs:65`), and `ReceiveAttack` ignores attacks while invulnerable (`PlayerVitals.cs:117-120`). Normal completion, skip, and recovery all end in `TickBlend`, which clears the flag and unlocks input (`GearTearSequence.cs:95-101, 134-171, 192`). Reload and quit to title load a new scene (`PauseMenu.cs:192-204`, `GameFlow.cs:19-26`). Only `RunState`, `PauseMenu`, `FlowBootstrap`, and `FlowAudio` use `DontDestroyOnLoad`, so the old player is destroyed; the new player starts with zero flags (`PlayerVitals.cs:65-72, 102-107`). New input readers enable themselves in `OnEnable` (`GameInputReader.cs:43-46`), and `OnDestroy` resets `IsPlaying` (`GearTearSequence.cs:291-294`).
- **Pause resume: fixed.** Resume enables gameplay input only when the beat is not playing (`PauseMenu.cs:188`). `IsPlaying` remains true during the camera blend and clears at its end. Pausing freezes both the beat and the blend (`GearTearSequence.cs:70-79`).
- **Seen flags: fixed.** `MarkGearTearSeen` saves `gearTear.seen.<bossId>` per boss in PlayerPrefs, and `SeenGearTear` reads it (`RunState.cs:308-323`). `BeginRun` and `ClearRun` clear only the in-memory set. The flag is set at the end of the beat, before the blend (`GearTearSequence.cs:143`). A first viewing is still unskippable; a repeat can be skipped only after 0.50 s (`GearTearSequence.cs:93-99`), consistent with GDD v0.6.0 (`docs/GDD.md:243`).
- **Camera blend: partially fixed.** A 0.5 s blend now exists (`GearTearSequence.cs:153-171`). See the timing and camera notes below.
- **Thread material: fixed as a serialized reference.** Threads share `GameAssets.Floor()` (`ScrapIntake.cs:53-69, 81`). `Assets/_Game/Resources/GameAssets.asset:17` assigns `floorMaterial` to GUID `ddbf5d0109299efbfc52067687426add`, which resolves through `Assets/_Game/Art/Materials/Greybox_Floor.mat.meta:2` to `Greybox_Floor.mat`. Its shader GUID `933532a4fcc9baf4fa0491de14d08ed7` is URP Lit (`Greybox_Floor.mat:11`). Runtime `Shader.Find` is now only a fallback. Sharing the material also stops the per-thread material allocation.

### Post-boss regressions

No double advance and no new soft-lock found. Each sector flow sets its own `_started` before either recovering or beginning (`Sector1Flow.cs:23-43`, `Sector3Flow.cs:22-42`). `Begin` and `RecoverAndAdvance` both return if the sequence has started or ended (`GearTearSequence.cs:49-50, 176-177`). `Finish` returns if the blend is already running, and the only scene load happens once at the end of the blend (`GearTearSequence.cs:136-137, 164-170`). No stuck invulnerability or input lock found. The Heptarch and ending are unchanged.

### Remaining minors

- **Camera blend may not be visible.** `Finish` re-enables the camera rig as the blend starts (`GearTearSequence.cs:148-150`), and the `CinemachineBrain` on the main camera is never disabled (`ThirdPersonCameraRig.cs:80-81`). Cinemachine normally updates the camera after `Update`, so it can overwrite the interpolation. The blend also eases too quickly: each frame it lerps from the current position by `u` instead of from a fixed starting pose (`GearTearSequence.cs:158-160`). Check the visible result in Play Mode.
- **Timing differs from the GDD.** The blend starts at 2.50 s, making each normal beat about 3.0 s. The GDD places it at 2.00–2.50 s (`docs/GDD.md:222`). Recovery and skips also wait 0.5 s.
- **Restart during the blend replays the boss fight.** `Finish` clears the pending flag before the blend (`GearTearSequence.cs:144`). A restart or death in that final 0.5 s keeps the granted rewards but starts a fresh boss fight. Clear the flag when loading the next scene instead.
- **Recovery does not lock or protect the player.** `RecoverAndAdvance` grants rewards immediately but does not call `LockPlayer(true)` or `SetBeatInvulnerable(true)` (`GearTearSequence.cs:173-193`). For the 0.5 s recovery wait, the reloaded arena has a fresh boss, and the player can move. If the player dies then, the fight would have to be replayed because the pending flag is already cleared, but rewards are retained. Recovery also marks the beat as seen (`GearTearSequence.cs:143`), even if the first viewing was interrupted.
- **Falls still damage the player.** `ApplyFallDamage` ignores invulnerability (`PlayerVitals.cs:155-159`). A fall in progress when the beat starts can still kill the player; death recovery handles that if it happens before the blend.
- **Threads lose their cyan colour.** The shared floor material is opaque dark grey (`_BaseColor` 0.28, 0.3, 0.33). URP Lit does not use LineRenderer vertex colours, so the colours set at `ScrapIntake.cs:82-83` are ignored. Use a dedicated serialized URP unlit or particle material to keep the intended cyan, fading threads. Fragment and tint material allocation remains.
- Carried over: no audio listeners for the gear-tear events, and `IsPlaying` still has no `SubsystemRegistration` reset.

### Metadata

The commit adds no new assets. All eight changed scripts still have their `.meta` files. There are 396 `.meta` files under `Assets/`, with unique, valid GUIDs and none missing; only the old root `Assets.meta` is orphaned. No LFS mismatches. The same ten build scenes remain enabled in order, and their GUIDs resolve.

### Documents and run length

Both committed documents still described the re-review 14 bugs. Corrected `docs/qa/smoke-test-first-open.md` and `first-recorded-run-steps.md`. Diffs: `unity-rereview15-smoke.diff` and `unity-rereview15-steps.diff`; both apply cleanly. The two extra 0.5 s blends add one second to a run, so the untimed estimate remains about 20.5 min skilled and about 33 min on a first clear.

## Re-review 16 11:17 AM EST, 75e108e

Fetched `claude-mode` fresh. The tip is `75e108e` "Import the rigged protagonist model, idle, and URP materials"; there is nothing later. Reviewed `5f3e9b1..75e108e`, which also contains `97393b3` "Copy QA smoke-test docs and add protagonist turnaround v3". Static review only; Unity was not run. The committed FBX files were inspected with Blender using local copies whose SHA-256 hashes match the LFS pointers. Nothing was committed or pushed.

**Verdict: READY** for the first recorded run. The swap does not break gameplay in either visual mode. The hair picker no longer changes the hero's appearance when the model is active, and the Tripo disclosure entry lacks license terms; fix the disclosure before submission.

### Swap and fallback

- `ProtagonistVisual.TryAttach` handles a null player and a null `Resources.Load` (`ProtagonistVisual.cs:15-23`). If there is no Animator, it adds one (`ProtagonistVisual.cs:31-33`). A missing controller is tolerated, leaving the Animator without that controller (`ProtagonistVisual.cs:34-38`). If the avatar is null, invalid, or not human, the instance is destroyed and the capsule stays visible (`ProtagonistVisual.cs:39-43`).
- Minor edge case: if the avatar is valid but neither `Left_Hand` nor `LeftHand` exists, the capsule renderer is still hidden, and `HeroLook` then adds the capsule's hair, cuff, and hand (`ProtagonistVisual.cs:45-49`, `HeroLook.cs:36-83`). The actual FBX has `Left_Hand`, so this does not happen with the committed model.
- The swap only disables the root MeshRenderer. It leaves the CharacterController, camera target, lock-on, and vitals unchanged. All gameplay players are created through `GreyboxPlay.cs:13-44`, `GreyboxArenaBootstrap.cs:203-233`, or `Sector1SkybridgeBootstrap.cs:127-151`, and all call `HeroLook.Attach`. The primitive CapsuleCollider is removed and replaced by a CharacterController. The serialized Greybox Arena player also has a CharacterController and scale 1 (`Greybox_Arena.unity:1006, 1023, 1082`).
- The camera follows the player root (`GreyboxPlay.cs:66`, `ThirdPersonCameraRig.cs:130`), and lock-on uses the same root (`ThirdPersonCameraRig.cs:112-120`). Fall detection and respawning use the player root and its CharacterController (`ThirdPersonPlayerController.cs:123-125, 420-475`). Invulnerability remains on the root `PlayerVitals`. Repeated attaches on the same player do not duplicate the model (`HeroLook.cs:33-34`).
- **Hair regression:** with the model active, `HeroLook` returns without creating tintable hair (`HeroLook.cs:42-44`). `ApplyHair` does nothing when `_hair` is null (`HeroLook.cs:85-90`). The Title picker and Pause Settings still save the colour, but neither initial selection nor later changes are visible. The capsule fallback still supports hair colours.
- The model has its own cyan emissive left hand. `LeftPalm` is parented to `Left_Hand` with a local offset of 0.08 m along the bone's Z axis (`HeroLook.cs:39-42`); the capsule keeps its original palm position (`HeroLook.cs:79-82`). Scrap intake and the gear-tear camera both read `HeroLook.LeftPalm` (`ScrapIntake.cs:26-41`, `GearTearSequence.cs:230-231`).

### Physics, animation, scale

- Both FBX importers set `addColliders: 0` (`protagonist_rigged.fbx.meta:49`, idle `.meta:78`). Both prefabs are plain variants without added components, and the FBX contains only an armature and two meshes. No colliders or rigidbodies are added.
- Root motion is explicitly disabled (`ProtagonistVisual.cs:37`). The controller has one looping Idle state (`Assets/_Game/Resources/Protagonist.controller:53-67`; idle `.meta:47-50, 57`). There are no locomotion animations, so the hero slides in the idle pose while moving.
- The model is 1.75 m tall, with its feet at 0 in the bind pose. It is placed at player-local y = −0.9 (`ProtagonistVisual.cs:28`), exactly the bottom of the 1.8 m CharacterController centered at zero (`GreyboxPlay.cs:29-32`, `MovementTuning.asset:48`). The sampled idle frames put the lowest point between about −0.003 and −0.007 m. Scale is consistent: the FBX uses centimetre units and its child nodes have scale 100. The runtime changes only the position and rotation of the Unity root, preserving those child transforms.
- **Likely sideways facing:** in the FBX, the toes point toward Blender +X, and the left hand is on +Y. Unity flips the X axis on import, so the model is expected to face Unity −X. The runtime sets `localRotation` to identity (`ProtagonistVisual.cs:29`). Verify in Play Mode; if confirmed, a Y rotation of 90° would face the model forward. Unity's Humanoid retargeting may affect the final orientation.
- The idle clip does not bake root orientation or position into the pose (`protagonist_rigged_idle.fbx.meta:58-61`). Root motion is disabled, so this should not move the player, but check the visual height and loop during idle.

### Assets, metadata, and size

- **Duplicates:** the FBX itself exists only once, under `Assets/_Game/Characters/Protagonist/`. Both `Assets/_Game/Characters/Protagonist/Protagonist.prefab` and `Assets/_Game/Resources/Protagonist.prefab` reference the same FBX GUID `41c05ca165484980ae9b899b15e655b5`. The two prefabs and two controllers are identical small copies with distinct GUIDs. There is no GUID clash and the model is not doubled in the build by the Resources copies. The duplicates can still drift apart if only one is edited.
- **Other redundancy:** both the character FBX and the idle FBX contain the full meshes and embed the same base-colour and normal images, about 7 MiB of images per file (14 MiB together). The idle FBX could be animation-only and exported without embedded media. `protagonist_metallic_roughness.png` and `Protagonist_Katana.mat` are unused; the katana uses the remapped body material, which is correct for the FBX.
- 413 `.meta` files under `Assets/`, unique and valid GUIDs, none missing; only the old root `Assets.meta` is orphaned. No LFS mismatches. Both FBX files and all four textures are LFS pointers. All project GUID references in the new assets resolve; the material shader GUID is the external URP Lit shader.
- **Humanoid import:** `protagonist_rigged.fbx.meta:95-116` sets `animationType: 3` (Humanoid) and `avatarSetup: 1` (create avatar). `human` and `skeleton` are empty, but `autoGenerateAvatarMappingIfUnspecified: 1`. The FBX has 67 bones with recognizable names, including all standard limbs. The idle copies this avatar (`protagonist_rigged_idle.fbx.meta:144-145`), and its take `Armature|Scene`, frames 1–423, matches the FBX. Whether Unity generates a valid avatar is still unverified; the runtime falls back to the capsule if it does not.
- Both controllers reference animation sub-asset `fileID: 7400000` (`Assets/_Game/Resources/Protagonist.controller:67`). Confirm in Unity that the Idle state actually plays this clip.
- All four textures are 2048×2048, imported at max 2048 with normal compression, mipmaps, and no read/write. Base colour is sRGB; the normal map is set to Normal Map; both metallic maps are linear. Crunch compression is off, and there is no Standalone override.
- **Material shaders:** all three materials use URP Lit. The body and katana materials have no enabled shader keywords, and the astral material enables only `_EMISSION` (`Protagonist_Body.mat:14`, `AstralHand_Emissive.mat:14-15`), although all assign normal and metallic maps. Without `_NORMALMAP` and `_METALLICSPECGLOSSMAP`, those maps are ignored, and `_Metallic: 1` can make the whole character look metallic. Unity's material inspector may add the keywords when the material is validated; check in Play Mode and in a build.
- **Build-size estimate:** the new Unity-side files total 27.9 MiB in LFS. In a Windows build, the three used textures take about 16 MiB as compressed textures with mipmaps (5.33 MiB each). Meshes and the idle animation should add roughly 2–4 MiB, for about **18–25 MiB** before build and ZIP compression, and likely less in the ZIP. This is well within the 512 MiB compressed and 2 GiB unpacked limits.

### Compliance

- `AI_DISCLOSURE.md:3209-3250` has a Tripo entry dated 2027-01-01. It lists the Tripo operations, Blender cleanup, tasks, and output. **The license or terms and the account tier are missing.** The entry also still says "Not committed to the repo" (line 3211). Add the terms, the tier used, and the committed asset paths.
- Tripo Terms of User Agreement, last updated November 13, 2026, https://www.tripo3d.ai/terms, section 5.2: "Whether you use free or paid Services, rights you lawfully hold in User Assets belong to you, and Holymolly does not acquire those rights merely by providing the Service; third-party rights are unaffected."
- Free, section 5.2.1: "Free Outputs are public by default. For Free Outputs that you have the right to dispose of, you agree, to the extent permitted by law, to waive the relevant copyright and related rights and allow anyone, worldwide and permanently, to use, copy, modify, distribute or commercially exploit them free of charge, without further permission, payment or attribution." The same section says a later purchase does not revoke that waiver.
- Paid, section 5.2.2: "Rights in Paid Content belong to you or the person who lawfully holds the relevant intellectual property rights", and users may distribute Paid Content "including for commercial purposes". Paid content keeps that status after cancellation.
- Tripo's help page https://www.tripo3d.ai/help/privacy-policy/how-to-use-tripo-models-commercially conflicts with those terms: it answers "Yes, if you are on a paid plan." and lists free users' commercial use as "Not granted". It names the Terms of Service as authoritative. This model was generated through the Tripo connector, so confirm which terms covered that access.
- Which tier applies to REX MODE's account is REX MODE's call.

### Documents

Started from the committed copies, which matched the previous local copies, and added the protagonist-or-capsule check to `docs/qa/smoke-test-first-open.md` and `first-recorded-run-steps.md`, recording the known hair issue. Diffs: `unity-rereview16-smoke.diff` and `unity-rereview16-steps.diff`; both apply cleanly.

## Re-review 17 11:55 AM EST, 3d67d52..99563c4

Static review only. Unity was not run. The clone was fetched; nothing was committed or pushed. Tip of claude-mode is 99563c4 (11:49 AM EST). Commits: b386d39 GDD v0.6.1, 918e94a Sector 1 kit, 18f59f5 run #28 starter kit, 25f036e GDD v0.6.2, 99563c4 hair-slot protagonist.

### Verdict

- REX MODE's recorded run at 99563c4: **READY**, with two major bugs to log if they appear. The route from Title to credits is not blocked if the home starter cache is collected.
- Friend playtest build at 99563c4: **NOT READY**. The first friends playtest is the starter kit and Sector 1, which includes the home printer. Every print is refused (PrinterStation.cs:233, 241-243), and later scrap intakes can vanish (ScrapIntake.cs:88, 99-109).

### Move or stay

- Recorded run: move to 99563c4. It adds the starter moves, in-place Retry, scrap-as-XP, and hair tinting, and no required path needs the missing acrobatics pack.
- Friend build: stay on 3d67d52 until the printer refusal and the scrap-pool reuse bug are fixed. 3d67d52 still charges for prints and opens the lift after a print or the cache.

### Blockers for the friend build

- **Printer cannot print.** TryPrint sets cost = 0 (PrinterStation.cs:233), then if (cost <= 0) denies with "That upgrade is already maxed." (241-243). The UI shows "Free" while an upgrade can still be bought (166-167). GDD v0.6.2 makes printer refinements free, but the free print never succeeds. The lift opens after the home_starter cache or any upgrade (HomeBasePrinterBootstrap.cs:37, 68), so collecting the cache still opens it.
- **Pooled scrap bits break on reuse.** ScrapBitFlyer.Begin adds a new LineRenderer on every reuse (ScrapIntake.cs:88) and does not reset _age (61-62). After the first 0.40 s flight, a reused bit already has _age >= _life, so it deactivates at once (99-109). Extra line renderers accumulate on the pooled object. Visual only; the wallet still updates.

### Majors and minors

- Missing .meta files for the Sector 1 kit added in 918e94a: 26 FBX and 4 textures under Assets/_Game/Environment/Sector1/Skybridge/, plus their folders. No scene references the kit, so it should stay out of the player build. Unity will generate the metas on import. No duplicate GUIDs and no LFS pointer mismatches. Minor for the recorded run; fix before a clean friend build.
- Death card does not pause the world (DeathScreen.cs never sets timeScale). Esc can still pause while the card is up, and Retry while paused leaves timeScale at 0 until Resume (PauseMenu.cs:171-184). Minor; confirm in Play Mode.
- ResetForRetry does not clear quick-draw phase, cooldown, or buffer (KatanaCombatController.cs:644-660). A quick draw interrupted by death can resume after Retry. Minor.
- Pause shake button is mouse-only (PauseMenu.cs:137-138). Minor.
- Old protagonist_rigged.fbx (8,194,700 bytes) and protagonist_rigged_idle.fbx (8,872,828 bytes) remain. Only their own metas reference GUIDs 41c05ca165484980ae9b899b15e655b5 and 5c008add5230425991f0ab6d71f74bc9. Orphaned duplicates in the repo; unreferenced assets normally stay out of the player build. Minor.
- Earlier Tripo license/terms gap in AI_DISCLOSURE.md is unchanged. The kit (918e94a) and hair-slot split (99563c4) are disclosed; the hair slot adds no new generative tool.

### Checks that passed

- Compile: no FindObjectOfType / FindObjectsOfType; new scripts use FindAnyObjectByType. GameFeel.cs.meta and DeathScreen.cs.meta exist. Build list is still ten scenes, Title first.
- Quick draw is V and D-pad Right (GameInputReader.cs:145). No other gameplay binding uses V. D-pad Right is also menu navigation in Pause Settings, where gameplay input is disabled.
- Dodge i-frames are 0.00-0.20 s (MovementTuning.cs:29-30). Quick-draw cooldown is 4 s, or 3 s from level 7. Buffering does not decay while timeScale is 0, so a press during hit-stop is kept.
- T0 stepping platform at Z 64-68 and G09-G11 stepping decks leave 4 m gaps, crossable with single jumps. Those walls are no longer runnable.
- Double jump unlocks at the Sector 1 gear-tear. Acrobatics unlocks only for Sector 2, which is not on the current route. No current required path needs wall run.
- Level thresholds match GDD levels 1-10. Level bonus is +10 HP and +5 posture per level. Current route without optional caches ends near 691 XP, level 7, because Sector 2 and the final-approach squads are not in the build. The 191 XP MVP Sector 3 transition award is still in code; GDD v0.6.2 removes that compensation once Sector 2 exists. Expected to change.
- Retry is in place for Lian, Astra, and the Heptarch, and restores HP and posture.

### GDD v0.6.2 (25f036e), QA flow only

MVP now includes a shortened Sector 2 with Iris and the acrobatics pack, and the Sector 3 acrobatics bypass is removed (docs/GDD.md:11). Both MVP and Target include Sector 2 (docs/GDD.md:687, 1176). No Sector 2 scene exists at 99563c4, and Lian still loads Sector 3 (Sector1Flow.cs:43). The missing acrobatics grant is **EXPECTED-TO-CHANGE**, not a current bug. Scrap is XP and printer refinements are free (docs/GDD.md:10).

### Hair slot (99563c4)

- Model meta GUID c61146c7924a42719e8438c7f0d66e3c: Humanoid (animationType: 3), avatarSetup: 1. Idle meta GUID c44c80a3d1a54422b4c5f796547c9e85: Humanoid, copies that avatar, looping Idle. Both prefabs point at the hair-slot model; both controllers point at the hair-slot idle. Avatar validity cannot be proven without Unity. If the avatar is missing, invalid, or not human, the instance is destroyed and the capsule stays (ProtagonistVisual.cs:39-48).
- TintHairSlot uses sharedMaterials and a MaterialPropertyBlock on the slot whose name contains Hair_Tint (HeroLook.cs:96-110). It does not call renderer.material, so it does not leak a material instance. Title and Pause both save through HairPalette.Save, which calls HeroLook.ApplyAll (HairPalette.cs:33-39; FlowScene.cs:63, 223; PauseMenu.cs:64, 116). Hair_Tint is remapped to Hair_Tint.mat.
- New FBX and texture files are LFS pointers. Idle clip reference is the hair-slot idle.
- Nape seam: on the matching FBX, UVs are continuous across the hair/body boundary (0 of 102 samples split). Split normals differ by more than 30 degrees on 24 of 102 boundary samples, max 132.7 degrees, including nape-area points. A dark shading seam at the nape is possible and must be checked in the Editor. The Blender preview does not clearly show one.

### Run estimate

Unchanged: about 20.5 minutes skilled and about 33 minutes on a first clear. In-place Retry removes the walk back from the Skybridge after a boss death, which can shorten a run with deaths, but does not change the no-death estimate.

### Documents

Started from the committed copies at 99563c4. Updated docs/qa/smoke-test-first-open.md and first-recorded-run-steps.md with the run #28 checks and the three hair-slot checks. Diffs: unity-rereview17-smoke.diff and unity-rereview17-steps.diff; both apply cleanly.

## Re-review 18 11:57 AM EST, 99563c4..fb7053a

Static review only. Unity was not run. Nothing was committed or pushed. Tip of claude-mode: fb7053a626f0d6b758a1acdff3264db11e6b88e0. Commits: 5d14fc8 (run #30 fixes and QA docs) and fb7053a (GDD v0.6.3, docs only). Paths below are under Assets/_Game/Scripts unless stated otherwise.

### Verdict

- Friend playtest build at fb7053a: **READY** on static review. Both re-review 17 friend-build blockers are fixed.
- REX MODE's recorded run at fb7053a: **READY**.
- The friend build can move off 3d67d52 to fb7053a, and the recorded run should use fb7053a. An actual Windows build and its minimal launch checklist are still needed before sending a build to friends.
- Blockers found: none. No functional regression found.

### Requested fixes

1. **Printer: fixed.** A new run starts all upgrades at 0 (Flow/RunState.cs:111-114). TryPrint no longer clears or rejects a zero cost. It refuses only when level >= MaxLevels (Flow/PrinterStation.cs:240-245); the limits are 3, 3, 3 and 1 (line 31). A level-0 print therefore sets the pending upgrade and starts the 2 s print (247-252). At maximum, the UI shows Maxed (166-167) and the print shows "That upgrade is already maxed." Further presses during a print return immediately (228-229). CompletePendingUpgrade grants one level and clears the pending id (Flow/RunState.cs:237-248). Scene load finishes a pending print first (Flow/GameFlow.cs:23), and destroying the printer calls the same idempotent completion (Flow/PrinterStation.cs:212-215, 255-270). Upgrades are applied to fresh tuning copies (Data/GameAssets.cs:26-40), so the bonuses do not stack twice. Only one printer exists per scene. No double grant or soft-lock found. The lift opens after the home_starter cache or after any upgrade (Greybox/HomeBasePrinterBootstrap.cs:37-47, 68).
2. **Scrap pool: fixed.** Begin resets _age to 0, reuses an existing LineRenderer, and enables it (Greybox/ScrapIntake.cs:82-100). It also rewrites start position, palm target, fallback, life, line positions count, widths, shared material and colours. Play reactivates the bit and resets position, scale and tint (35-51). After a scene unload, destroyed bits are recreated (36-41). Line endpoints are updated on the first Update (102-116), as before; a reused line could show its previous endpoints only if rendered before that first update.
3. **Retry: fixed.** DeathScreen.Retry calls PauseMenu.ForceResume, then sets timeScale to 1, then retries (Flow/DeathScreen.cs:62-71). ForceResume clears IsPaused and restores gameplay input (Flow/PauseMenu.cs:30-36, 182-194). ResetForRetry clears all five quick-draw fields: buffer, cooldown, timer, phase and hit (Player/KatanaCombatController.cs:657-661; declared at 50-54). This agrees with GDD rule that retries reset cooldowns (docs/GDD.md:1505).
4. **Shake toggle: fixed.** This pause menu is IMGUI and does not use an EventSystem. The project has no EventSystem in Assets. Shake is now focus index 5, drawn with the shared button, and toggled by Activate (Flow/PauseMenu.cs:77-79, 132-137, 140-165). Navigation is Up/Down, W/S, D-pad or left stick; confirm is Enter, Space or gamepad A (Flow/MenuNav.cs:11-32, 52-68). Pressing Up from Resume wraps directly to Shake. The highlight follows _focus.
5. **Sector 1 kit metas: valid.** 35 new metas: 26 ModelImporter, 4 TextureImporter, 5 folder DefaultImporter (Environment, Sector1, Skybridge, Meshes, Textures). All 455 GUIDs in the repo are unique and 32 lowercase hex characters; no missing meta remains. The old orphan root Assets.meta remains. All 26 FBX metas are identical apart from GUID and match the existing infiltrator_rigged.fbx.meta (ModelImporter serializedVersion 22200), except static settings: importAnimation 0, animationType 0, avatarSetup 0. The albedo texture meta matches protagonist_basecolor.png.meta (TextureImporter serializedVersion 13). Metallic and roughness are linear (sRGBTexture 0); albedo and emission are sRGB. All 30 kit assets are well-formed LFS pointers, 1,706,546 bytes total, covered by .gitattributes; metas are plain text with LF. The local clone lacks these 30 LFS objects, so their binary contents were not rechecked. No compile of the asset import was possible.

### Issues remaining

- **Major, balance, not a progression blocker:** the home printer now lets a player print every upgrade for free before Sector 1, including Twin Thrusters, because BeginRun sets Sector1Blueprint to true (Flow/RunState.cs:115; Flow/PrinterStation.cs:31, 226-252). That is +30% attack damage, +30% posture damage, +60 max HP and an extra air dash (Flow/UpgradeApplier.cs:20-34). The GDD limits refinements to one free charge per defeated sector boss (docs/GDD.md:1511, 1559), and its newer refinement system is still proposed or not implemented. Record upgrades used during the timed run. Consider limiting free prints before sending the friend build if a comparable difficulty is wanted.
- **Minor, pre-existing:** each scrap-bit reuse calls GreyboxPlay.Tint, which sets sharedMaterial and then renderer.material, creating a new material instance (Greybox/ScrapIntake.cs:47; Greybox/GreyboxPlay.cs:94-109). The previous instance is not destroyed. Growth is gradual; replace with a shared material and MaterialPropertyBlock.
- **Minor, pre-existing:** the death card still accepts Confirm while paused (Flow/DeathScreen.cs:41-46; Flow/PauseMenu.cs:75-80). One Enter, Space or gamepad A press can both Retry and activate the focused pause item. The mouse Retry button does not have this problem.
- **Minor:** the kit FBX metas have no material remaps (externalObjects: {}, for example Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_a1_lane_railed_4x8.fbx.meta:5). The kit README expects a shared M_S1_KitAtlas material (concept-art/world/2027-01-01/sector1-kit3d/README.md:56). The kit is still unreferenced by scenes, so this matters only when it is placed in a scene.
- Carried over: unused old protagonist FBX files remain in the repo; the earlier Tripo license/terms disclosure gap; possible dark shading seam at the nape from split normals. All still need the existing checks.

### GDD v0.6.3 (fb7053a)

Docs-only: docs/GDD.md, docs/design/boss-sector2-iris.md, docs/design/boss-sector2-rhea.md and docs/schedule-check.md. No changes to Assets or ProjectSettings.

- Iris is specified as a two-phase boss with no Titan phase, with substitute Rhea or Noa (docs/design/boss-sector2-iris.md:35-42). She must be beatable with grounded starter attacks (line 94).
- Sector 2 must be connected between Sector 1 and Sector 3. The Sector 2 gear-tear grants wall run, wall jump and cliff dive/self-catch, and those gate the Sector 2 exit and Sector 3 routes. The 191 XP compensation is to be removed (docs/GDD.md:1845-1867).
- Current code is unchanged: Lian still leads to Sector 3 (Flow/Sector1Flow.cs:43), and the build list still has ten scenes with Title first. Missing Sector 2 and acrobatics remain EXPECTED-TO-CHANGE. Add the new acceptance checks when Sector 2 lands.
- Schedule cuts from 21 to 18 person-days are proposed only. The GDD lists a disclosure row at docs/GDD.md:1956 that is not yet in AI_DISCLOSURE.md; it is a documentation entry, not a shipped asset.

### QA documents

Committed docs/qa/smoke-test-first-open.md and docs/qa/first-recorded-run-steps.md were byte-identical to the local copies before this update. The committed docs/qa/unity-skeleton-review.md includes Re-review 17; its 21 differing lines are only path rewrites. dev-records-checklist.md (2 lines) and trailer-compliance-checklist.md (1 line) differ only in paths. The other QA files present in both places match. friend-playtest-build-plan.md is local only and is not committed.

### Run estimate

About 20.5 minutes skilled and about 33 minutes on a first clear, if upgrades are used sparingly. Printing every free upgrade at home would make combat faster and could shorten the run; the amount is not measurable statically.

### Documents

Updated docs/qa/smoke-test-first-open.md and first-recorded-run-steps.md. Diffs against fb7053a: unity-rereview18-smoke.diff and unity-rereview18-steps.diff; both apply cleanly.

## Re-review 19 12:01 PM EST, fb7053a..62a3be4

Static review only. Unity was not run. Nothing was committed or pushed. Tip: 62a3be4f23ced8faa0ec18335d86b739e575364b; nothing is on top of it. Paths are under Assets/_Game/Scripts unless stated otherwise.

### Verdict

- REX MODE's recorded run at 62a3be4: **READY**.
- Friend playtest build at 62a3be4: **READY** on static review. Build and launch the Windows build before sending it.
- Blockers: none. No functional regression found.

### 1. Printer charges

- Starts at 0. BeginRun and ClearRun reset the count and the set of bosses that granted charges (Flow/RunState.cs:118-119, 151-152). The default property value is also 0 (line 31).
- **Home lift:** unchanged. With 0 charges and no print, collecting home_starter opens the lift, and walking to Z 17 or beyond loads Sector 1 (Greybox/HomeBasePrinterBootstrap.cs:37-47). The cache is collected by walking within 1 m or touching it (Greybox/ScrapPickup.cs:19-46). The cache is now the only way to open the home lift in a normal run.
- T0 prompts cover only movement, white parry, red dodge and posture break (Greybox/TutorialBootstrap.cs:17, 65, 71, 77, 89). The home room has no objective text at all. The printer itself only says "E / RB — Printer". No in-game instruction requires a print. The comment at HomeBasePrinterBootstrap.cs:8 still says the lift opens after the first print; players do not see it.
- Lian grants through Sector1Flow.cs:36-43 and Astra through Sector3Flow.cs:35-42. The lineup rejects duplicate bosses (Flow/LineupRoller.cs:45-46). Heptarch has no gear-tear and grants no charge; its defeat goes to the ending (Flow/EndingBeat.cs:20-40).
- Acquire grants the charge at 1.30 s (Flow/GearTearSequence.cs:88-89, 118-123). Skip and recovery also call Acquire (146-147, 197). GrantRefinementCharge records the boss id, so the same boss cannot grant twice (Flow/RunState.cs:378-383). Retry reloads or resets the encounter without clearing these fields; RunState is DontDestroyOnLoad across scenes (Flow/RunState.cs:61, 74). Charges are not saved to disk, but neither is the rest of RunState apart from settings such as seen gear-tears.
- Spending is checked after the lock and max-level checks, so those refusals do not spend a charge (Flow/PrinterStation.cs:228-251). A charge is spent once when the print starts, and the pending upgrade completes on scene load (Flow/GameFlow.cs:23).
- UI shows "Lv ... XP ... Refinement charges N" (Flow/PrinterStation.cs:151). With zero charges: "No refinement charges. Defeat a sector boss to earn one." (lines 246-250). Both are correct.

### 2. Scrap material

- All scrap bits share one URP Lit material through sharedMaterial (Greybox/ScrapIntake.cs:25-34, 59-61). No renderer.material call remains in this path, so there is no per-bit material leak.
- The cyan tint was kept: the shared material's colour is set to (0, 0.941, 1) at line 32. No MaterialPropertyBlock is needed because every bit has the same colour.
- The new material uses default URP Lit smoothness, whereas the old one copied Greybox_Floor (smoothness 0.35), so fragments may look slightly shinier. URP Lit is included in builds through Resources/GameAssets.asset floorMaterial.

### 3. Death card and pause

- While the death card is open, PauseMenu.Update returns before handling navigation or Esc/Start, and OnGUI hides the pause menu (Flow/PauseMenu.cs:53-54, 106). This starts as soon as death is detected, including the 0.5 s before the card is visible (Flow/DeathScreen.cs:17).
- If the game was already paused, time is stopped, so the player should not die then. If the two states overlap, the pause menu disappears and Esc cannot resume it, but Retry still calls PauseMenu.ForceResume and sets timeScale to 1 (Flow/DeathScreen.cs:62-71). Pause works again after Retry because DeathScreen clears _motor first.
- The early return also pauses ConsumeResumeClick handling while dead. The next pause-menu update after Retry clears it once the mouse is released (Flow/PauseMenu.cs:56-57).

### 4. Kit materials

- All 26 FBX metas remap M_S1_KitAtlas and M_S1_GirlAccent_Swappable to the two new materials. Those names match the Blender source (concept-art/world/2027-01-01/sector1-kit3d/source/build_sector1_kit.py:39, 61) and a local banner FBX. Existing FBX GUIDs are unchanged.
- 458 meta files in the repo, 457 under Assets/; all GUIDs unique. No missing metas. The pre-existing orphan root Assets.meta remains.
- Both .mat metas are valid NativeFormatImporter files with mainObjectFileID 2100000. The PNG meta is a valid TextureImporter. Both materials use URP Lit shader guid 933532a4fcc9baf4fa0491de14d08ed7, the same as existing materials.
- M_S1_KitAtlas.mat:14-16 enables _EMISSION and _METALLICSPECGLOSSMAP. _MetallicGlossMap points to the packed PNG (line 43). _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A is absent, so URP uses metallic-map alpha for smoothness and red for metallic.
- Packed PNG meta: sRGBTexture 0 (line 10), alphaUsage 1 (line 54, input texture alpha), alphaIsTransparency 0 (line 55). Correct import settings. The PNG is otherwise identical in settings to the existing linear metallic texture.
- materialImportMode changed from 2 (material description) to 1 (standard); the remaps still apply by name.
- LFS: the packed PNG is a valid pointer, 8,530 bytes, and .gitattributes sends PNGs and FBX to LFS. Materials and metas are plain text. The packed PNG binary is not in the local clone, so its actual alpha contents were not inspected.

### Minors

- No hint in the home room tells the player that the gold cache opens the lift. Previously, printing could also open it. A player who goes straight to the printer or lift may not know what to do. Not a soft-lock; the gold cache is beside the spawn point.
- The selected upgrade still displays **Free** when the player has 0 charges (Flow/PrinterStation.cs:167), which conflicts with the charge count above it.
- Only if neither URP Lit nor Sprites/Default can be found, scrap falls back to the shared floor material and recolours that asset cyan (Greybox/ScrapIntake.cs:29-33). Very unlikely.
- The kit is still not referenced by any scene. The packed PNG is an unused 8.5 KB addition for now. It is derived from the disclosed procedural kit, and no new AI tool is indicated; a small note in AI_DISCLOSURE.md would keep the kit record complete.
- Carried over: unused old protagonist FBX files, Tripo license/terms disclosure gap, and the possible nape seam.

### Difficulty for friends

The intended limit is now enforced. The first friend playtest, through Sector 1, gives no printer upgrades: the player fights Lian with the starter kit only. One charge arrives after Lian and one after Astra. This matches the GDD rule of one refinement charge per defeated sector boss (docs/GDD.md:1511). The printer still applies these charges to the older generic upgrades rather than the GDD's stolen-ability refinements, and Twin Thrusters can still be chosen first because BeginRun unlocks its blueprint (Flow/RunState.cs:117). The current route skips Sector 2, so it has two available charges; a full MVP would add the Sector 2 boss. Printers exist at home, in Sector 1, and in the Sector 3 approach, so the charge from Lian is usable in the Sector 3 approach. The charge from Astra arrives after the last printer and is unlikely to be usable.

### QA documents

Four docs were committed. At 62a3be4:
- docs/qa/smoke-test-first-open.md: identical to local, before this update.
- docs/qa/first-recorded-run-steps.md: identical to local, before this update.
- docs/qa/friend-playtest-build-plan.md: identical to local; newly committed.
- docs/qa/unity-skeleton-review.md: includes Re-review 18; 22 lines differ only because local file paths were rewritten as repository paths.

dev-records-checklist.md and trailer-compliance-checklist.md still have the same path-only differences noted in Re-review 18.

### Run estimate

About 20.5 minutes skilled and about 33 minutes on a first clear, consistent with the earlier estimate of limited upgrades.

### Documents

Updated docs/qa/smoke-test-first-open.md and first-recorded-run-steps.md. Diffs against 62a3be4: unity-rereview19-smoke.diff and unity-rereview19-steps.diff; both apply cleanly.

## Re-review 20 (62a3be4..197418c, Unity run #32), Jan 1, 2027 12:05 PM ET, static only
Verdict: READY for the recorded run and the friend build at 197418c.
- The printer label is "Maxed" / "Free" (charges > 0) / "Needs a charge" (PrinterStation.cs:167-168). Correct.
- The home cache hint draws via OnGUI, but only while the cache is uncollected AND the player is within 3.5 m of the cache at (-4, 0.5, 3) (HomeBasePrinterBootstrap.cs:43-44, 77). MINOR: it's not a room-wide hint, so a player who never approaches the cache never sees it. Consider showing it room-wide or when near the lift (z >= ~14). The lift gate is unchanged (line 37).
- Scrap: if both shaders are missing, ScrapMaterial() returns null and sharedMaterial = null (ScrapIntake.cs:62) renders the URP error magenta, not "untinted". This is effectively unreachable because URP/Lit always ships. The floor material is no longer touched. Correct.
- The QA docs in docs/qa match rr19.


## Re-review 21 (197418c..45da707), Jan 1, 2027 12:55 PM ET, static only

Fetched `origin/claude-mode`. The reviewed tip is `45da7071a29a5fc593f17d8704821360e1796b5f`. One commit is past it: `132d539` (12:48 PM ET) "GDD v0.6.4: full scope, parallel work breakdown, accepted S2 decisions". It changes only docs (GDD, design specs, parallel-work-breakdown, schedule-check). It records REX MODE's Jan 1 decisions: remove the extra MVP squads now that Sector 2 ships, and slot 2 boss health 2 × 280 HP in MVP. No code or assets changed after `45da707`.

Commits in range:
- `51aaf25` (12:04 PM ET) Show the home cache lift hint throughout the room
- `57153dc` (12:30 PM ET) Sector 1 Skybridge kit v2 detail pass
- `f3ef876` (12:42 PM ET) Add a one-click Windows playtest installer pipeline
- `45da707` (12:47 PM ET) Wire the Sector 2 Foundry route, Iris fight, and acrobatics gates

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs. `docs/team-plan.md` was not edited.

**Verdict: NOT READY** for the recorded Title-to-credits run at `45da707`, and **NOT READY** for the friend build at `45da707`. Two new required crossings, the Sector 2 G2 wall-run gap and the Sector 3 wall-run gate that replaced lift L3, are not shown to be crossable by the code as written, and neither has been played. Stay on `51aaf25` for the recorded run and the friend build until those two crossings are fixed or proven in Play Mode. `51aaf25` has the room-wide home hint and does not have Sector 2 or the installer pipeline.

### Soft-lock risks (first)

1. **G2 wall-run gap, 20 m, after Iris.** `ThirdPersonPlayerController.cs:445` sets the wall-jump velocity to `_wallNormal * 6 + up * JumpLaunchVelocity`. The along-wall speed of 8.5 m/s is discarded, so the wall jump goes straight across and does not carry the player forward. The spec sequence (`docs/design/sector2-greybox-spec.md:141`) is left wall run about 7 m, wall jump across, right wall run for the rest. Dividers are at d +2 and d +10 (`Sector2FoundryBootstrap.cs:122-123`). If the player reaches the end of the right wall, a sideways jump has no forward speed toward the landing, whose near edge is at Z 208. A miss falls below Y −6 (`Sector2FoundryBootstrap.cs:54-55`) and returns to S2_A1 at Z 182, so it is a retry, not a permanent trap, unless the crossing cannot be completed at all. **Not proven crossable. Play it before calling the run ready.**
2. **Sector 3 wall-run gate replacing L3.** `Sector3ApproachBootstrap.cs:179-188` places two axis-aligned walls, left at (−19.2, −28, 16.9) size 0.5 × 8 × 10 and right at (−15.0, −32, 14.2) size 0.5 × 8 × 12, plus a landing deck at T3_Land (−19.59, −40, 13.87). The old lift went from Y −32 to Y −40. The spec's S3-C gate (`docs/design/sector3-greybox-spec.md:287`) is a 22 m gap with a divider that forces the wall jump. The built gate has no divider, and the wall-jump code drops forward speed (`ThirdPersonPlayerController.cs:445`). The fall plane after C2 is Y −54, so a miss returns to C2. **Required path. Not proven crossable.**
3. **G1 12 m gap, before acrobatics.** Edges are Z 46 and Z 58 (`concept-art/world/2027-01-01/sector2-kit3d/NOTES.md:11`). Analytic reach: single jump 5.54 m, jump + air dash 10.54 m, jump + double jump 8.92 m, jump + double jump + air dash 13.92 m (`gap_check.json`; the 6000 Hz numeric dash cases are marked wrong in `NOTES.md:45`). The pre-Lian starter kit (single jump + dash) cannot cross 12 m. Double jump is granted by Lian's gear-tear (`GearTearSequence.cs:127`), and Sector 1 then loads Sector 2 (`Sector1Flow.cs:43`). So G1 is crossable with the kit the player has on entering Sector 2, and it is not crossable with the starter kit alone. That matches the spec (`sector2-greybox-spec.md:12`). Not a soft lock if double jump was granted. The hint at Z 30–46 says "Wall-run route — unlock this power later." (`Sector2FoundryBootstrap.cs:74-75`), which is the wrong move for G1.
4. **G1 fall respawn.** A fall below Y −6 outside the arena respawns the player (`Sector2FoundryBootstrap.cs:54-55`, `ThirdPersonPlayerController.cs:132-134`). S2_G1 is at Z 42, before the gap, rank 1 (`RunState.cs:229`). Respawn uses the motor checkpoint (`ThirdPersonPlayerController.cs:502`, `:561-564`), which `RunCheckpoint` updates (`RunCheckpoint.cs:20-22`). The respawn point is on the takeoff side, so a fall does not loop.
5. **10% HP per fall can kill.** `Respawn` applies `fallRespawnHpFraction` 0.10 (`ThirdPersonPlayerController.cs:494-495`, `MovementTuning.asset:49`). At 10% HP or less, the fall kills. The player is not moved (`ThirdPersonPlayerController.cs:496-499`), and the death card is shown. While dead, Update shows the card and returns (`ThirdPersonPlayerController.cs:91-94`). Retry calls `RetryNow`, which moves to the checkpoint and resets vitals (`ThirdPersonPlayerController.cs:505-512`). No loop.
6. **Acrobatics grant.** `UnlockAcrobatics` sets the flag (`RunState.cs:333-335`). It is cleared only by a new run (`RunState.cs:112`, `:145`). `RunState` is DontDestroyOnLoad (`RunState.cs:61`, `:74`), so Retry and a scene reload in the same session keep it. The sector 2 gear-tear grants it (`GearTearSequence.cs:129-131`), including recovery (`GearTearSequence.cs:208-211` calls `Acquire`). Granting twice only sets true again. If the scene reloads after the grant, Iris is not spawned (`Sector2FoundryBootstrap.cs:285`), and the exit still checks the flag (`Sector2FoundryBootstrap.cs:59`). Retry after Iris does not clear the flag. No case found where Retry loses the grant while the exit stays gated. There is no disk save, so quitting the game ends the run; that is unchanged.
7. **Exit gate.** The exit loads Sector 3 when the run is active, acrobatics is unlocked, Z ≥ 228 and Y < −6 (`Sector2FoundryBootstrap.cs:59-62`). The exit deck is at Y −8, so the player stands near Y −7.1, which is below −6. The dive edge is at Z 216, the hard floor is at Y −8, Z 220, and the exit deck is at Z 227 (`Sector2FoundryBootstrap.cs:124-127`). The floors meet, so walking to Z 228 is possible after the drop. The dive is not required to be caught: an uncaught dive that drops 6 m or more costs 25% max HP (`ThirdPersonPlayerController.cs:198-199`), and the drop is 8 m. Past Z 216 the fall plane is Y −16 (`Sector2FoundryBootstrap.cs:52-53`), so standing on the lower floor does not respawn the player. The gate can be satisfied.
8. **Sector 3 after removing L1 and L3.** L1 is replaced by a hard floor at (20.33, −8, 12.76) with T1_Land still there, and a dive trigger at (22.16, 0.2, 9.21). The drop is 8 m, above the start fall plane of Y −24. L3 is replaced by the wall-run gate in item 2. L2 remains. S3_S4 is removed and S4_Deck stays as passage. Every later deck is still connected if the wall-run gate can be crossed. Item 2 is the open risk.
9. **Scenes and transitions.** `GameFlow.Sector2Scene` is `Sector2_Foundry`. Build settings order: Title, Opening, Tutorial, HomeBase_Printer, Sector1_Skybridge, Sector2_Foundry, Greybox_Arena, Sector3_Approach, Sector3_Arena, Cradle_Chamber, and the rest, 11 enabled scenes. The scene meta GUID `3495be88ad334660bdcbd1e8ef2bd737` matches. `FlowBootstrap` adds `Sector2FoundryBootstrap` for that scene. Lian's gear-tear loads Sector 2 (`Sector1Flow.cs:43`). A pending Sector 1 tear whose saved next scene is Sector 3 is rewritten to Sector 2 (`GearTearSequence.cs:205-206`). The Sector 2 tear passes a null next scene (`Sector2Flow.cs:39`), so it stays in Sector 2, and the portal is the exit. Sector 2 checkpoints S2_CP0, S2_G1, S2_CP1, S2_CP2, S2_CP3, S2_A1, S2_A2, S2_CP4 have ranks 0–7 (`RunState.cs:228-235`). The exit sets S3_Start at (23.96, 0.9, 1.41).
10. **Iris.** `Sector2.asset` has healthSegments 2 and hpPerSegment 280. `MaxHp` is hpPerSegment (`IrisBossController.cs:28`), and a non-final deathblow advances the segment and refills HP. So the fight is 2 × 280. Retry resets segment 1, HP, phase and posture (`IrisBossController.cs:74-90`). Posture is 120/120. `GearStripped` and `GearTearSeen` are written but not read by gameplay, so the Rhea/Noa reuse does not break a defeated-flag check.

### Blockers

- **G2 and the Sector 3 wall-run gate are not shown to be crossable** (soft-lock items 1 and 2). Both are on the required route to credits. Until a Play Mode crossing succeeds, the recorded run and the friend build at `45da707` are NOT READY.

### Majors

- **Slot 2 lineup does not match the spawned boss when Rhea is picked.** `LineupRoller.FixedSlot` (`LineupRoller.cs:66-79`) picks the first of G6 Iris, G2 Rhea, G4 Noa that is not the picked girl. `Sector2FoundryBootstrap.ResolveGirl` (`Sector2FoundryBootstrap.cs:296-301`) spawns Rhea if Iris was picked, Noa if Rhea was picked, otherwise Iris. If the player picked Rhea (G2), the lineup says Iris, but Noa spawns. Not a soft lock. The signature follows the spawned girl (`GearTearSequence.cs:136`).
- **Optional S2 cache is probably unreachable.** The cache platform is at Y +5 (`Sector2FoundryBootstrap.cs:147`), and the cache is at Y 5.5. Jump apex is 2.2 m, and a double jump from the apex adds about 1.6 m, about 3.8 m total. The spec expects a ledge grab (`sector2-greybox-spec.md:90`), and no ledge-grab code exists in `Assets/_Game/Scripts`. Optional, 30 scrap. Not a route block.

### Minors

- Home hint: `51aaf25` sets `_showCacheHint = !run.CacheCollected("home_starter")` (`HomeBasePrinterBootstrap.cs:43`) and shows "Collect the gold cache to open the lift." while that is true (`HomeBasePrinterBootstrap.cs:54-58`). It is room-wide and hides after the cache is collected. Verified. The lift still opens after the cache.
- G1 hint names wall-run instead of double jump (`Sector2FoundryBootstrap.cs:74-75`).
- `SignatureAbility` is not cleared in `BeginRun`. Leftover from the previous run until the next Sector 2 tear. Not a gate.
- Self-catch sets vertical speed to 0 and ends the dive (`ThirdPersonPlayerController.cs:241-246`). Gravity then resumes. It is a slow-down, not a ledge grab. The exit does not require a successful catch.
- Workflow trigger is `workflow_dispatch` only (`.github/workflows/build-windows.yml:14-15`). The friend plan asked for workflow_dispatch plus pushes to claude-mode. The comment says push runs are expensive. Acceptable for a manual friend build.
- `permissions: contents: write` (`build-windows.yml:17-18`) is used to create a draft release.
- The secrets check tests UNITY_EMAIL and UNITY_PASSWORD and does not echo them (`build-windows.yml:39-47`). UNITY_LICENSE is passed to the builder (`build-windows.yml:65`) and is optional per `docs/playtest/REX-MODE-SETUP.md`.
- Checkout uses LFS (`build-windows.yml:49-52`). Library cache key includes the StandaloneWindows64 target (`build-windows.yml:54-60`).
- `game-ci/unity-builder@v4`, `unityVersion: 6000.7.1f1`, `targetPlatform: StandaloneWindows64`, `containerRegistryImageVersion: "4"` (`build-windows.yml:62-73`). The comment says image version 3 has no 6000.7.1f1 windows-mono tag. Not verified against Docker Hub in this review.
- The build step checks the exe and UnityCrashHandler64.exe and removes Burst debug and backup folders (`build-windows.yml:75-92`). It uploads `windows-build` from `build/StandaloneWindows64` (`build-windows.yml:94-100`).
- The package job builds the Inno installer and a portable ZIP, and uploads both. It creates draft release `playtest-<run_number>` (`build-windows.yml:197-218`). The repo is public, so Actions artifacts can be downloaded by anyone. `REX-MODE-SETUP.md:73` says to prefer the draft release.
- The workflow file is identical on `main` at `c9373dc` and on `45da707`.
- The workflow has not been run in this review. No Windows build was produced.

### Installer compliance

FAQ snapshot `sources/faq-2027-01-01.md`:

> Provide a way to play the game without a bundled installer, webcam, VR headset or separate login. Describe that option and its controls in the entry instructions. Never post files, credentials or keys. Do not ask anyone to disable security tools or grant unnecessary permissions. Open #submission-support.

> Spawn entries need no ZIP. Use one free standalone ZIP as the only upload hosted directly on your itch.io page. Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined. The jam scanner enforces these limits even if your itch.io account allows a larger upload. Use stored or Deflate. Up to 200× expansion per file and overall. No passwords, nested archives, disk images or file links. Include any browser export. Keep the ZIP unchanged. The jam retrieves the ZIP from itch.io. You don’t have to select or upload a local file.

> Do not solicit downloads or playtesting from jam members.

> Do not ask jam members to playtest.

Call: the itch.io upload must be one standalone ZIP. An Inno Setup installer `.exe` as that upload is not a ZIP, so it does not meet "one free standalone ZIP as the only upload". An installer `.exe` inside the ZIP is a bundled installer, and the FAQ requires a way to play without a bundled installer. Whether an installer `.exe` inside the ZIP also counts as a nested archive or a disk image is not stated. [UNCONFIRMED, ask #submission-support]. The jam ZIP should be the plain Windows build folder (exe, UnityCrashHandler64.exe, and the data folder), zipped once. The installer and the portable ZIP are friend-only conveniences, and they should not be uploaded to the jam itch.io page.

The portable ZIP contains the build folder, `PLAY - double click me.bat`, and `HOW TO PLAY.txt`. It does not contain the installer. It is still a friend build, not automatically the jam ZIP, because the jam ZIP should be the plain build folder. Whether the extra .bat and text file are allowed inside the jam ZIP is not stated. [UNCONFIRMED, ask #submission-support]. Safer to leave them out of the jam ZIP.

Playtest docs: `docs/playtest/HOW-TO-PLAY-WINDOWS.md` and `docs/playtest/REX-MODE-SETUP.md` address friends. They do not ask jam members to playtest or download. Keep testers to friends who are not jam members, as the friend plan says.

### Metadata, LFS, disclosure, performance

- `Assets/` has 525 `.meta` files, unique valid GUIDs, none missing. The only orphan is the old root `Assets.meta`.
- 185 new files in the range. 70 new binary assets are LFS pointers. No new FBX or PNG is stored as a raw binary.
- Sector 2 kit materials remap to `M_S2_KitAtlas`, and the atlas texture GUIDs resolve. The catalog `Resources/Boss/Sector2Kit.asset` has 51 references and its script GUID matches `Sector2KitCatalog.cs.meta`.
- `AI_DISCLOSURE.md` adds entries for the Sector 1 kit v2, the Windows playtest pipeline, and the Sector 2 kit. No new generative 3D tool is claimed for the kits. The pipeline entry names AI assistance.
- No compile error was found by reading. Unity was not run.
- Performance: Sector 2 places kit pieces with LOD and COL children. No new real-time light count was counted as a red flag. 60 FPS on the RTX 2070 is unmeasured.

### Run length: ESTIMATE, untimed

Previous estimate, before Sector 2: about 20.5 min skilled and about 33 min first clear.

| Segment | Skilled (min) | First clear (min) |
|---|---:|---:|
| Previous total, before Sector 2 | 20.5 | 33.0 |
| Sector 2, 230 m, G1, two squads, Iris 2 × 280, gear-tear, G2, dive | +5.5 | +9.0 |
| Sector 3, S3_S4 removed and lifts replaced by a drop and a wall-run gate | −0.3 | −0.5 |
| **New total** | **about 25.5** | **about 41.5** |

Both stay above the FAQ minimum of 15 minutes, if the route can be completed. Nothing was timed.

### Recommendation

Stay on `51aaf25` for the recorded run and the friend build. Move to `45da707` only after G2 and the Sector 3 wall-run gate are crossed in Play Mode, or after the wall jump keeps forward speed. Do not put the installer in the jam ZIP.


## Re-review 22 (45da707..9490059), Jan 1, 2027 1:10 PM ET, static only

Fetched `origin/claude-mode`. The tip is `9490059717760608ab585cbd343eb3884936ee9a`. Nothing is past it. No audio import commit for sets 9–12 is on top, and no audio files changed in 45da707..9490059.

Commits after 45da707:
- `132d539` (12:48 PM ET) GDD v0.6.4, docs only
- `708c0b7` (12:52 PM ET) GDD v0.6.5, docs only
- `eb4072c` (12:56 PM ET) Fix wall-jump crossings and slot bosses, and add Kaede plus design docs
- `9674c12` (12:57 PM ET) Add the Mireille and Noa boss design docs, docs only
- `9490059` (1:01 PM ET) Import the Tripo hero props and place them on the Sector 1 and Sector 2 kits

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs. `docs/team-plan.md` was not edited.

**Verdict: READY** for the recorded run at `9490059`, and **READY** for the friend build at `9490059` on static review. Move off `51aaf25` to `9490059`. The two crossings that blocked re-review 21 are crossable in the simulation, with the caveats below. The friend build still has to be produced and launched. G2 needs an air dash after each wall jump, because holding the stick reattaches to the same wall.

### Crossing math

Simulation: `docs/qa/sim/crossing_sim.py` and `docs/qa/sim/run_crossings.py`. Results: `docs/qa/sim/results-rereview22.txt`. Step 1/240 s. Tuning from `MovementTuning.asset`: wall-run speed 8.5, max 1.6 s, down drift 1.2, wall-jump away 6 plus the new tangent carry of 8.5 (`ThirdPersonPlayerController.cs:445-446`), jump launch 11.579, rise gravity 30.471, fall gravity 45, air dash 5 m in 0.18 s, run speed 8, acceleration 40, deceleration 50, capsule radius 0.35. Double jump is available but was not required.

Geometry from the FBX collision meshes and the placement code:
- G2 left wall, lane face X −1.5, Z 186–198. Right wall, lane face X +2.0, Z 194–208. Landing X −3..3, Z 208–216.
- Divider 2 at (−1, 0, 198) spans X −1..1, Z 197.75–198.25. It stops a left-wall run at about Z 197.4, before the wall end.
- S3 left wall X −15.45..−14.95, Z 13.4–21.4. Right wall X −18.95..−18.45, Z 11.2–19.2. T3_Land and R2_Deck are at Y −40.

**G2, intended input, with an air dash after each wall jump: crossed.** Landed at (−2.54, 0.90, 214.41). The landing starts at Z 208, so the player is 6.41 m past the near edge. The lateral margin to the left edge X −3 is 0.46 m, about 8% of the 6 m width. A later second jump, at Z 207.2, lands at Z 215.37, 0.63 m before the far edge, with 0.57 m to the left edge.

**G2, sloppy input, holding forward and no dash: failed.** The wall jump is cancelled on the next frame by reattaching to the same wall, because there is no reattach cooldown and the player is still inside the 0.97 m detect range (`ThirdPersonPlayerController.cs:371-385`, `:127`). The player stays on the left wall until divider 2, then falls. The fall is at about Z 200.7, 7.3 m short of the landing at Z 208. Releasing the stick does not help: deceleration stops the away speed before the player leaves detect range, and the player drops at about Z 193.

So G2 is achievable, but only if the player air-dashes toward the other wall right after each wall jump. The carry fix alone does not make the plain wall-jump sequence work.

**S3: crossed by riding the left wall to its end.** The left wall ends at Z 13.4, and the player falls onto R2_Deck at (−17.39, −39.10, 9.14), not onto T3_Land. The margin to the nearest R2 edge is 1.07 m, about 18% of the 6 m half-width. A wall jump after 0.30 s reattaches to the same wall and still ends on R2, with a 1.60 m edge margin. The late jump, after 1.0 s, is past the wall end, so it behaves like riding to the end. The second wall is not required. This is a route completion, even though it skips the intended wall-jump transfer.

Attach rules: wall run needs acrobatics, air, and move input. Detection is a side ray of 0.6 m past the capsule. There is no minimum speed, no angle limit beyond a vertical normal, and no same-wall cooldown. Reattach is what cancels a wall jump while the stick is held.

### Soft-lock risks

1. **G2 reattach.** Holding move after a wall jump reattaches to the same wall on the next frame. Without an air dash, G2 is not crossed. A fall returns to S2_A1, so it is a retry, not a permanent trap. Major, not a blocker, because the dash sequence crosses.
2. **Divider 2** overlaps the left wall-run lane near Z 197.4. It stops the run but does not trap the player.
3. **S3** is crossable by riding the left wall onto R2. No soft lock found.
4. **Boss slots.** `BossSlotResolver` chains: slot 1 G1, G5, G8; slot 2 G6, G2, G4; slot 3 G3, G7 (`BossSlotResolver.cs:10-12`). The boss is the first girl who is not the pick.
   - Pick Lian G1: slot 1 Kaede, slot 2 Iris, slot 3 Astra.
   - Pick Kaede G5: slot 1 Lian, slot 2 Iris, slot 3 Astra.
   - Pick Mireille G8: slot 1 Lian, slot 2 Iris, slot 3 Astra.
   - Pick Iris G6: slot 1 Lian, slot 2 Rhea, slot 3 Astra.
   - Pick Rhea G2: slot 1 Lian, slot 2 Iris, slot 3 Astra. The re-review 21 mismatch is fixed.
   - Pick Noa G4: slot 1 Lian, slot 2 Iris, slot 3 Astra.
   - Pick Astra G3: slot 3 Vela. Pick Vela G7: slot 3 Astra.
   Sector 2 spawn uses the saved lineup, and ignores it if it equals the pick (`Sector2FoundryBootstrap.cs:321-333`).
5. **Kaede** is spawned in the Sector 1 arena when slot 1 is G5 (`GreyboxArenaBootstrap.cs:285-297`), which is when Lian was picked. `Sector1Flow` treats Kaede as the boss and starts the sector 1 gear-tear (`Sector1Flow.cs:29-46`). Retry resets Kaede (`ThirdPersonPlayerController.cs:530`). Death card shows Kaede (`DeathScreen.cs:75-77`). No defeated-flag read was found that depends on Lian specifically. Kaede has 2 segments of 300 HP and posture 100. `KaedeArchetype.asset` is not loaded by the controller. Minor.
6. **S2 cache.** A step block was added at (−12, 2, 90) (`Sector2FoundryBootstrap.cs:133`). Its top is Y 2. From the staging platform at Y 0, a 2.2 m jump reaches it. From Y 2, a double jump reaches about 3.8 m higher, above the cache platform top at Y 5. The step touches the staging platform at X −10, so there is no gap to fall through between them. Reachable, and no trap found.
7. **New-run reset.** `SignatureAbility = null` in `BeginRun` and `ClearRun` (`RunState.cs:113`, `:147`). Fixed.
8. **Retry and reload.** Acrobatics and double jump stay in the DontDestroyOnLoad run state. No new clear was added. Same as re-review 21.

### Hero props (9490059)

Collider bounds from the FBX `_COL` meshes, converted to Unity axes.

| Prop | Placement | Collider | Route check |
|---|---|---|---|
| Printer core | S1 (−4, −26, 630) yaw −90; S2 (−4, 0, 114) and (−4, 0, 172) yaw −90 | solid, about 3.84 × 3.23 m, height 3.45 m | Sits on the left printer, about X −5.6..−2.4. The lane centre is clear. Solid, so it can be walked into from the side, but it does not close the route. |
| Gate seal | S1 (0, −20, 647.5); S2 (0, 3, 131.5) | trigger, about 3.58 m wide, 0.77 m thick | Trigger, does not block the boss gate. |
| Crucible gantry | S2 (10.5, 0, 100) yaw −90, trigger | about 3.96 × 2.18 m | Off the lane, trigger. Not near G1 or G2. |
| Stack chunk | S2 (11, 0, 22) yaw 180, trigger | about 4.54 × 4.17 m, height 8 m | Off the lane, trigger. Not near G1. |

None of the props is near the G2 or S3 crossings, so the sim was not changed for them. The gate seal, crucible and stack are triggers (`HeroPropVisual.Place(..., false)`). The printer core is solid. Camera collision does not raycast in `ThirdPersonCameraRig`, so a trigger in the camera path does not pull the camera in.

LFS: the four FBX files are LFS pointers in git. Metas exist, GUIDs are unique, and the catalog references resolve. LOD0 triangles: printer 2,842, gate 2,352, crucible 2,842, stack 2,842. Embedded atlas textures are 512 px copies. No perf or build-size red flag.

`AI_DISCLOSURE.md` has a Tripo entry for all four props, with task ids and prompts. It says "paid plan". The Tripo license or tier is still not recorded beyond that phrase.

### Other checks

- G1 hint now says "Double jump, then air dash across the gap." (`Sector2FoundryBootstrap.cs:75`). Fixed.
- Wall jump now keeps the along-wall speed (`ThirdPersonPlayerController.cs:445-446`).
- Assets metas: 536, no duplicate or invalid GUIDs.
- No compile error found by reading. Unity was not run.
- Run estimate unchanged from re-review 21: about 25.5 min skilled and about 41.5 min first clear, untimed. The props and Kaede do not change the route length materially.

### Recommendation

Move off `51aaf25` to `9490059`. In the recorded run, cross G2 by air-dashing toward the opposite wall after each wall jump. Log it if holding the stick reattaches and the dash is not used.


### Correction to Re-review 22 (added Jan 1, 2027, 1:18 PM ET)

The Re-review 22 verdict above is withdrawn. **9490059 is NOT READY** for the recorded run and **NOT READY** for the friend build. KatanaCombatController.UpdateDeathblowPrompt() (Player/KatanaCombatController.cs:515-545) scans only TestDummyEnemy, DuelistBossController, ConductorBossController, HeptarchBossController and SquadRobot. IrisBossController and KaedeBossController implement IDeathblowTarget and CanReceiveDeathblow, but they are never considered, so they can be broken and never deathblown. Sector 2 uses IrisBossController for Iris, Rhea and Noa, so no lineup can pass Sector 2. A Lian pick also meets Kaede in Sector 1. This was missed in Re-review 22. The Re-review 22 text is kept above unchanged.

## Re-review 23 (9490059..ff1656e), Jan 1, 2027 1:18 PM ET, static only

Fetched origin/claude-mode. The tip is ff1656eacc75d10165c62bb9ff35a018be480371. Nothing is past it.

Commits after 9490059:
- 5904576 Import audio sets 9-12 and wire Iris, Kaede and traversal hooks
- d5d180c S2 and S3 MVP squads, Lian's red sweep raised to 48 frames
- bd3ecef Import audio set 13 and wire katana layers, telegraphs and intake
- 5cd2927 Import audio sets 14-16
- d39cdf2 Fix the G2 wall jump reattach and widen the landing
- 154d610 Fix Heptarch holograms and blade parries, and add the final approach
- ff1656e Remove the QA sim bytecode cache

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs. docs/team-plan.md was not edited.

**Verdict: NOT READY** for the recorded run at ff1656e, and **NOT READY** for the friend build at ff1656e. Do not move the recorded run to ff1656e. Two independent soft-locks stop a full run: Iris and Kaede cannot be deathblown, and the Cradle Chamber entrance is blocked by a ring-wall collider whose renderer is hidden. 9490059 is also NOT READY for the deathblow gap. Iris has been the Sector 2 boss since 45da707, and Kaede arrived in eb4072c, so 51aaf25 is not a safe full-run base either if Sector 2 is in that build. The deathblow fix has to land before any recorded full run.

### Standing check (first in every future review)

Every boss the lineup can reach must be able to receive a deathblow, and parries and posture must route to it. At ff1656e this check fails for IrisBossController (Iris, and the Rhea and Noa stand-ins) and for KaedeBossController.

### Boss defeat paths

Lineup chains from BossSlotResolver: Sector 1 is the first of Lian (G1), Kaede (G5), Mireille (G8) who was not picked. Sector 2 is the first of Iris (G6), Rhea (G2), Noa (G4). Sector 3 is the first of Astra (G3), Vela (G7). The saved lineup overrides the fallback when present.

| Boss | Controller | Damage and posture from hits | Parry routes posture | Break | Deathblow prompt | Defeated and next scene |
| --- | --- | --- | --- | --- | --- | --- |
| Lian, Mireille | DuelistBossController | yes | yes, subscribes to ParryResolver.OnParryResolved | yes | yes, scanned at :526 | Sector1Flow sees the duelist die and starts the gear-tear |
| Kaede (Lian pick) | KaedeBossController | yes, KaedeBossController.cs:219-229 | no. NotifyParried exists (:239) but the controller never subscribes | yes, by hits or HP 0 | no, not in the scan at :520-542 | Sector1Flow.cs:29 watches Kaede, but she never dies |
| Iris, Rhea, Noa | IrisBossController | yes, IrisBossController.cs:392-402 | no. NotifyParried exists (:407) but the controller never subscribes | yes, by hits or HP 0 | no | Sector2Flow.cs:24 watches Iris, but she never dies |
| Astra, Vela | ConductorBossController | yes | yes, subscribes | yes | yes, scanned at :531 | Sector3Flow.cs:27 starts the gear-tear, then the Cradle Chamber |
| Heptarch | HeptarchBossController | yes | yes, now subscribes (:149-163); blade parries add 27 / 18 posture (:558-565) | yes | yes, scanned at :536 | EndingBeat waits for EndingReady |

Execution after a prompt is generic: OnDeathblowImpact calls CurrentDeathblowTarget.ReceiveDeathblow (KatanaCombatController.cs:636). Iris and Kaede both implement ReceiveDeathblow. The failure is the prompt scan, plus the missing parry subscription.

Other per-type lists:
- Lock-on, ThirdPersonCameraRig.cs:182 and :226: includes Kaede and Iris.
- Retry, ThirdPersonPlayerController.cs:558 and :563: includes both.
- Death screen, DeathScreen.cs:75 and :81: includes both.
- Audio, PrototypeAudio.cs: uses Iris and Kaede events and components.
- HUD boss bar, CombatHud.cs:64-130: draws TestDummy, Duelist, Conductor and Heptarch only. Iris and Kaede have no HP or posture bar and no white/red telegraph label. Major, not a soft-lock by itself.
- Hit routing uses GetComponentInParent<ICombatTarget> (KatanaCombatController.cs:470), so hits reach them.

### Soft-lock risks

1. **Iris and Kaede cannot be deathblown.** KatanaCombatController.cs:520-542. Every lineup meets an IrisBossController in Sector 2. A Lian pick also meets Kaede in Sector 1. Hits can break them, but the deathblow prompt never appears, so the segment never advances and the gear-tear never starts. Blocks the recorded run and the friend build.
2. **Parries do not add posture to Iris or Kaede.** Neither controller subscribes to ParryResolver.OnParryResolved. Duelist, Conductor, Heptarch, squad robots and the dummy do. Breaks are still possible from hit posture, so this is a major fairness and pacing bug, and it belongs in the same fix.
3. **The final approach cannot enter the Cradle Chamber.** CradleChamberBootstrap.ShowWalls() (:101-111) hides the renderer of CradleWall_12 only. RingWalls (GreyboxPlay.cs:129-140) builds each segment as a cube, so the collider stays. Segment 12 is at angle pi, position (0, 4, -20), size 6.6 x 8 x 0.4, which fills the entrance between the vestibule and the chamber. The vestibule floor ends at Z -20 and the seal check needs Z >= -18.5 (:84-89). Jump height is 2.2 m and the wall is 8 m, so the player cannot jump over it. BeginFight() never runs, the Heptarch stays held (FightHeld starts true, HeptarchBossController.cs:41), and the ending cannot start. Retry respawns at FINAL_GATE (0, 0.9, -22), still outside the wall. This is independent of the deathblow bug.

Final approach otherwise: spawn is (0, 0.9, -76). The approach floor covers Z -80 to -24, and the vestibule covers Z -24 to -20. No jump or wall-run is required. Checkpoints FINAL_APPROACH, FINAL_FA1, FINAL_FA2 and FINAL_GATE have ranks 0-3 (RunState.cs:245-248). Squads FINAL_S1 and FINAL_S2 do not gate a door. Fall respawn Y is -8. The sealing door starts inactive and opens again on Respawned. Holograms are decorative cylinders with colliders disabled (:190-192); a plinth with no girl is skipped. They are not a combat phase and cannot stall a count. Blade-parry posture is added only for move blades, and armor lasts 1 s after a transition or a recovered break, so Heptarch does not become permanently unbreakable. Ending: EndingBeat loads Ending at 18 s, and FlowScene.DrawEnding shows credits and Back to title. That flow is intact, but it is unreachable while the entrance is blocked.

Squads: wave 2 starts on first death or on wave clear (SquadDirector.cs:123-135). Clear requires every slot killed (:200-215). Squads are not required to open gates. Spawn offsets are a few meters from the deck origins, inside the decks. No squad soft-lock found.

Lian's sweep: startup 48 frames = 0.80 s at 60 fps, active 12 frames = 0.20 s (DuelistArchetype.asset). Dodge i-frames are 0.00-0.20 s. The telegraph is long enough to react, and a dodge started at the active window covers the 0.20 s active time. Fair.

### G2 fix (d39cdf2)

The sim now applies the 0.25 s same-wall reattach block (ThirdPersonPlayerController.cs:405, :477) and the 7.5 m landing. The kit collision mesh s2_g2_landing_6x8_COL is X -3..3, and the code scales X by 7.5/6, so the landing is X -3.75..3.75. The margin helper previously measured to X -3; it now measures to X -3.75.

- Intended, air dash after each wall jump: crossed at (-2.54, 0.90, 214.41). Margin to the left edge **1.21 m** (16% of 7.5 m). Margin to the far edge 1.59 m. This matches the claimed 1.21 m.
- Later second jump at Z 207.2: crossed, 1.32 m to the left edge, 0.63 m before the far edge.
- Across first-jump Z 191.5-194.0 and second-jump Z 204.0-207.5, every dash run crossed. Smallest left-edge margin 1.07 m. Smallest far-edge margin 0.37 m, at second jump Z 207.5.
- No dash, holding forward: **still fails**. The first wall jump leaves the left wall, but 0.25 s later the player reattaches to that same left wall at (-0.78, 2.28, 194.51) and never reaches the right wall. The cooldown only delays the reattach. The new hint, "Wall jump, then dash to the far wall.", matches the required input.

S3 is unchanged in outcome: riding the left wall to its end still lands on R2_Deck with a 1.07 m edge margin. A wall jump after 0.30 s now lands with a 2.42 m edge margin, because the cooldown stops the immediate reattach.

Results: docs/qa/sim/results-rereview23.txt.

### Audio

114 WAV files in sets 9-16, all Git LFS pointers, all present on disk after the LFS checkout. No missing .meta, no duplicate GUIDs. All 197 GUIDs referenced by AudioClipBank.asset resolve to WAV metas.

Import: every new clip uses loadType 0 (Decompress On Load) and preloadAudioData 1. 68 use Vorbis (compressionFormat 1) and 46 use PCM (compressionFormat 0). The PCM clips are short SFX; vela_drone_buzz_loop.wav is 144 KB. No music track is in these sets. Decompress On Load is acceptable for short SFX. Minor: prefer Vorbis for vela_drone_buzz_loop.

Playback guards null clips and null sources (PrototypeAudio.cs:723-725, :792-794).

Disclosure: AI_DISCLOSURE.md has sections for sets 9 through 16, each naming Grok Bot as the tool that wrote the procedural synthesis scripts, plus Python, NumPy, SciPy, soundfile and FFmpeg. Each says no real or synthesized voices. Minor: the paths say Assets/_Game/Audio/2027-01-01-set9/ while the files are under Assets/_Game/Audio/sfx/.

### Feedback form

docs/playtest/playtest-feedback-form.md is a Markdown questionnaire for friends outside the jam. It says to send it privately to friends outside the jam. It is not a URL or a QR code, and it is not referenced by the trailer, cover or description. docs/playtest/HOW-TO-PLAY-WINDOWS.md:68 links to it.

FAQ, quoted exactly:
- "Do not solicit downloads or playtesting from jam members."
- "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
- "Do not ask jam members to playtest."

The form itself is friend-only and does not solicit jam members. It is a repo document, not part of the player build, unless docs/ is copied into the ZIP. Leave docs/ out of the jam ZIP, including this form and the how-to-play file. Whether a feedback form shipped only to friends, outside the jam page, is allowed is not stated beyond the quotes above. [UNCONFIRMED, ask #submission-support] only if someone wants it inside the uploaded ZIP or on the itch page. Do not put it on the itch page, trailer, cover or description.

### Other checks

No new C# files. No missing metas. Compile risk is low on static review; Unity was not run. Audio source growth for sets 9-16 is 8,698,296 bytes of WAV before import compression, far under the 512 MiB ZIP limit.

### Run estimate

Re-review 22 kept about 25.5 min skilled and about 41.5 min first clear. The final approach adds about 56 m of corridor and two squads. Add about 1.5 min skilled and about 3 min first clear. Squad composition changes in S2 and S3 are similar counts, about +0.5 min skilled and +1 min first clear. Holograms add no fight time. New estimate, if the soft-locks are fixed: **about 27.5 min skilled and about 45.5 min first clear**, untimed. At ff1656e a full run cannot finish, so this is not a measured time.

### Recommendation

Do not move to ff1656e. Fix the deathblow scan with a generic IDeathblowTarget scan, subscribe Iris and Kaede to parry results, draw their HUD bars, and disable the collider of CradleWall_12, not only its renderer. Then re-review.

### Later commits, noted after the review

After this review, origin/claude-mode moved past ff1656e:
- 1f6d8de (1:18 PM ET) Scan every deathblow target so Iris and Kaede can be finished. It changes the deathblow scan to FindObjectsByType<MonoBehaviour> and adds parry subscriptions on Iris and Kaede. Not reviewed here.
- 1eaa523 (1:18 PM ET) Import audio sets 17-19 and point Rhea's phase vent at the new clip. Not reviewed here.

The verdict above is for ff1656e. CradleChamberBootstrap.cs is unchanged between ff1656e and 1eaa523, so the CradleWall_12 collider block is still present at 1eaa523 unless a later commit changes it.


## Re-review 24 (ff1656e..fe80b3a), Jan 1, 2027 1:26 PM ET, static only

Fetched origin/claude-mode. The tip is fe80b3aa7a0c2d490c1ed4038142d49f8af69a57. Nothing is past it.

Commits after ff1656e:
- 1f6d8de Scan every deathblow target so Iris and Kaede can be finished
- 1eaa523 Import audio sets 17-19 and point Rhea's phase vent at the new clip
- bf13ad8 Fill Heptarch plinths in roster order and name the speakers
- 9a3813f Spawn Rhea's jab, hook, and grab, and add the Foundry Piston
- 21fa2eb Open the Cradle entrance and show every boss on the HUD
- 37f1dcb Import audio set 20 and disable the unused capture impact
- 3edf250 Update boss specs and add the level 3-6 unlock notes
- 4fd6905 Add level 3-6 katana unlocks and a level-up toast
- fe80b3a Advance Drop Anchor recovery on the combat clock

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs. docs/team-plan.md was not edited.

**Verdict: NOT READY** for the recorded run at fe80b3a, and **NOT READY** for the friend build at fe80b3a. The two rr23 soft-locks are fixed in code: the deathblow scan now covers every IDeathblowTarget, and CradleWall_12 is deactivated. A new blocker stops the Editor from compiling: Assets/_Game/Tests/Game.Tests.asmdef has an empty references list, but the tests use Game.Greybox, Game.Bosses, Game.Combat, Game.Data and Game.Player. Those scripts have no assembly definition, so they compile into Assembly-CSharp, and an assembly definition cannot reference Assembly-CSharp. The test assembly is Editor-only, but a compile error there still stops Play Mode. Do not move the recorded run or the friend build off 51aaf25 until the Editor compiles and a full run is played. The friend build itself may still compile, because player builds exclude Editor-only assemblies, but that is unverified.

### Standing check (first)

Every boss the lineup can reach must be able to receive a deathblow, and parries and posture must route to it. At fe80b3a this passes on static review for every boss. It is not confirmed in Play Mode.

| Boss | Controller | Hits and posture | Parry routes posture | Break | Deathblow prompt | Defeated and next scene |
| --- | --- | --- | --- | --- | --- | --- |
| Lian, Mireille | DuelistBossController | yes | yes, subscribed | yes | yes, generic scan | Sector1Flow watches Duelist and Kaede, then gear-tear |
| Kaede (Lian pick) | KaedeBossController | yes | yes, now subscribed (KaedeBossController.cs:86) | yes | yes, generic scan | Sector1Flow, then gear-tear to Sector 2 |
| Iris, Noa | IrisBossController | yes | yes, now subscribed (IrisBossController.cs:116) | yes | yes | Sector2Flow.cs uses Sector2BossLookup, then gear-tear |
| Rhea (own controller) | RheaBossController | yes | yes, subscribed (RheaBossController.cs:96) | yes | yes, CanReceiveDeathblow at :19 | same Sector2Flow lookup, then gear-tear |
| Astra, Vela | ConductorBossController | yes | yes, subscribed | yes | yes; after phase 1 the core must be exposed | Sector3Flow, then gear-tear to the Cradle |
| Heptarch | HeptarchBossController | yes | yes, subscribed | yes | yes; core exposed 0.5 s after break (HeptarchBossController.cs:495-496) | EndingBeat, Ending, credits, Title |

The scan is KatanaCombatController.cs:796-814. It considers every active MonoBehaviour that implements IDeathblowTarget, and uses CanReceiveDeathblow, which is false unless the target is broken and alive. Dead bosses, shutdown robots and unbroken targets are skipped. A broken squad robot or dummy can be chosen if it is closer, which is the same as before.

**Performance, major:** the scan calls FindObjectsByType<MonoBehaviour>() on every combat step (called from TickCombat at :166, and also at :130). CombatHud.cs:119 does the same scan in OnGUI, which can run more than once per frame. Sector2BossLookup.Find() (CombatTypes.cs:98) scans all MonoBehaviours and is called from Sector2Flow every Update, and on Retry and the death screen. None of these lists is cached. This is a 60 FPS risk on the RTX 2070, not a soft-lock. Cache the IDeathblowTarget, IBossHud and ISector2Boss lists and refresh them on spawn or despawn.

HUD: CombatHud.cs:119-127 draws the first alive IBossHud. Duelist, Kaede, Iris, Rhea, Conductor and Heptarch all implement IBossHud, so every boss, including Rhea, has a bar.

Rhea: grab is a red hit for 30 damage (RheaBossController.cs:177-180, :234), not a hold, so it cannot lock input or chain-kill by holding. A kill goes to the death card and Retry. Retry calls Sector2BossLookup.Find()?.RetryEncounter() (ThirdPersonPlayerController.cs:609), which resets Rhea (RheaBossController.cs:70-91). Foundry Piston is the player's signature after beating Rhea (GearTearSequence.cs:136). It lasts 0.60 s, resets on Retry (KatanaCombatController.cs:1032-1035), and hits through ICombatTarget. The Iris-pick path is unchanged: Rhea's controller is used only when the Sector 2 girl id is G2 and the kit loads (Sector2FoundryBootstrap.cs:312-317). Noa still uses Iris.

### Cradle path from FINAL_GATE

CradleChamberBootstrap.ShowWalls() (:104-112) now calls SetActive(false) on CradleWall_12, which removes its collider. The path from FINAL_GATE (0, 0.9, -22) to the fight line at Z -18.5 is clear. Crossing Z -18.5 still starts BeginFight (:84-89), which clears FightHeld. CradleEntranceTests checks this capsule cast, but that test assembly does not compile (see the verdict).

Plinths are cylinders of radius 2 m and height 1 m, at (0, -14), (13.31, -4.33), (8.23, 11.33), (-8.23, 11.33) and (-13.31, -4.33). The first sits on the line from the entrance to the engine. It is 1 m tall against a 0.35 m step, so the player walks around it or jumps (jump height 2.2 m). It does not block the arena. Operators are sorted into roster order (LineupRoller.cs:68-80). Plinths are decoration with hologram colliders disabled, and a missing girl skips the hologram. Duplicates would only repeat a hologram. Nothing counts holograms, so an empty or duplicated slot cannot stall the fight. The fifth plinth gets a hologram only for a Miyako pick.

Retry at FINAL_GATE respawns at (0, 0.9, -22), outside the entrance, reopens the seal door, and holds Heptarch until the player crosses Z -18.5 again. The ending beat, Ending, credits and Back to title are unchanged.

Renderer-only sweep: the remaining renderer.enabled = false sites are collision-mesh hides (Sector2FoundryBootstrap.cs:253, HeroPropVisual.cs:32 and :46), where the collider is meant to stay; invisible arena boundary walls (GreyboxArenaBootstrap.cs:133, GreyboxPlay.cs:139), which are meant to be solid; the lounge ceiling (PairingLoungeBootstrap.cs:190); and the player capsule visual (ProtagonistVisual.cs:48). None hides a required route. SetActive(false) sites remove the whole object, collider included.

### Heavy release-to-fire from Lv4

From level 4, a grounded Heavy press enters Charging (KatanaCombatController.cs:308-318). Release starts a charged heavy if the hold was at least 0.60 s, otherwise a normal heavy (:372-377). The release also counts when HeavyHeld is false, so a lost release event or a disconnected device still ends the charge.

- Death or stagger cancels the charge (:366-370). CancelCombat, used by Retry, sets the phase to Idle (:906-908, :1045).
- Pause sets time scale to 0, so the combat clock takes no steps and the charge does not advance. If Heavy is released while paused, HeavyHeld is false on resume and the attack fires then. Not a lock.
- Hit stop: the release latch is kept when no combat step runs, because latches clear only inside the step loop (:117-119).
- Deathblow while charging: BeginDeathblow does not clear Charging, and TickCombat returns early during the deathblow (:156-159). After the deathblow, the charge resumes or fires on release. Not stuck.
- Charging does not block movement. It does stop a new Heavy from being queued during an attack from level 4, which is a feel change, not a lock.
- Bindings are right mouse and gamepad button North (GameInputReader.cs:135). There is no canceled-phase callback, but the !HeavyHeld fallback covers it.
- ResetForRetry clears the charge timer (:1036). A new run resets Level to 1 (RunState.cs:114, :148).
- The level 4 toast says "Level 4 — Anvil Rise. Hold Heavy." (CombatHud.cs:31). The attack fires on release, so the toast should say "Hold Heavy, then release." Minor. No tutorial prompt says "press" for the charged heavy.

### Lv3-6 unlocks

Thresholds are LevelXp {0, 0, 60, 135, 210, 290, ...} (RunState.cs:321), so level 3 is 135, level 4 is 210, level 5 is 290 and level 6 is 440. The unlocks are derived from Level and InRun (RunState.cs:30-33), so they follow the level and reset when Level resets on a new run or ClearRun. Air attacks also need Double Jump. No required route checks these unlocks. Drop Anchor recovery now advances by CombatClock.StepSeconds (fe80b3a), which is correct inside the step loop.

### Audio 17-20 and specs

27 WAVs, all LFS pointers, 2,800,548 bytes. All use loadType 0 (Decompress On Load) and Vorbis. They are short effects, including loops of a few hundred KB. No missing metas, no duplicate GUIDs, and all 196 clip-bank GUID references resolve. AI_DISCLOSURE.md adds sets 17-20, each naming Grok Bot, and the set 9-16 paths now include sfx/. Specs and the trailer beat sheet are docs only and do not change the build.

### Compile risk

The Editor test assembly is the blocker described in the verdict. Fix: move the game scripts into an assembly definition and reference it from Game.Tests, or remove the tests until that is done. com.unity.test-framework 1.9.0 was added to the manifest.

### Run estimate

Unchanged from re-review 23: about 27.5 min skilled and about 45.5 min first clear, untimed. The unlocks and Rhea's kit do not change route length materially.

### Recommendation

Do not move to fe80b3a yet. Fix the Game.Tests assembly reference, cache the per-frame MonoBehaviour scans, and then play a full run that breaks and deathblows every boss on each lineup, walks from FINAL_GATE into the Cradle, and reaches Title.


## Re-review 25 (fe80b3a..629bd34), Jan 1, 2027 1:41 PM ET, static only

Fetched origin/claude-mode. The tip is 629bd34f77a43ac71384e558aaa4909208f9705a. Nothing is past it.

Commits after fe80b3a:
- e7719e4 Route gameplay stingers through SFX and tighten the main-path squads
- 028e9db Move gameplay tests out of the isolated test assembly
- 1f25fec Cache live deathblow targets and boss HUD entries
- 80c434d Name the Anvil Rise release in the level 4 toast
- 4774a77 Add the rr24 QA review, smoke notes and rereview diffs
- d87c4a7 Import audio set 21 and route cinematic cues
- c28c047 Start the Titan transition at the deathblow and read moves from the archetype
- dfe4295 Add the proposed Sector 4 Miyako stretch spec
- 6bd48ee Update the GDD to v0.6.8 and refresh player controller tuning
- a7c3375 Spawn Mireille when she is the assigned Sector 1 boss
- 30a075d Give Vela her own Conductor moveset
- e5cbc73 Warn before Iris and Heptarch follow-up hits
- ab10d47 Store Sector 2 Target health beside the MVP value
- 43227fb Add Noa's debug spawn and Sector 2 availability checks
- b5ecd6c Grant and fire the Sector 3 signature abilities
- 629bd34 Measure the Sector 1 transition and stinger from the deathblow press

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs. docs/team-plan.md was not edited.

**Verdict: READY** for the recorded run at 629bd34, and **READY** for the friend build at 629bd34, on static review only. The rr24 compile blocker is fixed: no .asmdef remains, and the tests are under Assets/_Game/Editor/Tests. No new soft-lock was found. Neither build has been compiled or played here, so the first Editor open must confirm a clean Console before the recorded run. The builds can move off 51aaf25 to 629bd34 for that check.

### Standing check (first)

Every boss the lineup can reach must be able to receive a deathblow, and parries and posture must route to it. At 629bd34 this passes on static review.

| Boss | Controller | Hits and posture | Parry routes posture | Break | Deathblow prompt (cache) | Defeated and next scene | HUD bar |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Lian | DuelistBossController | yes | yes | yes | yes, CombatRegistry | Sector1Flow, gear-tear | yes, IBossHud |
| Mireille (slot 1) | DuelistBossController, Mireille GirlData (GreyboxArenaBootstrap.cs, LoadSlot1Girl) | yes, same controller | yes | yes | yes | Sector1Flow, gear-tear | yes |
| Kaede (Lian pick) | KaedeBossController | yes | yes | yes | yes | Sector1Flow, gear-tear | yes |
| Iris | IrisBossController | yes | yes | yes | yes | Sector2Flow via Sector2BossLookup | yes |
| Rhea | RheaBossController | yes | yes | yes | yes | Sector2Flow | yes |
| Noa | IrisBossController stand-in; NoaAvailable is false (BossSlotResolver.cs:13), so Noa appears only through the debug spawn | yes | yes | yes | yes | Sector2Flow | yes |
| Astra | ConductorBossController | yes | yes | yes | yes | Sector3Flow, gear-tear | yes |
| Vela | still ConductorBossController, with CreateVelaArchetype moves (Sector3ArenaBootstrap LoadArchetype) | yes | yes | yes | yes | Sector3Flow, gear-tear | yes |
| Heptarch | HeptarchBossController | yes | yes | yes | yes | EndingBeat, Ending, credits, Title | yes |

Mireille is not a new controller. The existing-duelist path now skips reuse only when slot 1 is Kaede, and otherwise configures the duelist with Mireille or Lian. Vela's move ids v1, v4, sweep, stomp, punch, flick and double are handled in ConductorBossController (opener at :469, ranges at :554-558, active hits at :691-712). Punch and double share the spectacle path. No missing move id leaves Vela idle forever on static review.

Cache (1f25fec): CombatRegistry registers in OnEnable and unregisters in OnDisable for Duelist, Kaede, Iris, Rhea, Conductor, Heptarch, SquadRobot and TestDummyEnemy. Scene unload disables objects, so entries leave the lists. Destroyed objects are also skipped by CombatRegistry.IsLive (CombatTypes.cs:126-132). Retry resets the boss in place and does not disable it, so it stays registered. Enter Play Mode Options disable domain reload (ProjectSettings/EditorSettings.asset:29-30). Static lists survive between Play sessions only if OnDisable did not run; exiting Play Mode destroys scene objects and calls OnDisable, so this is acceptable. The per-frame FindObjectsByType<MonoBehaviour> scans from rr24 are gone from the deathblow prompt (KatanaCombatController.cs:886) and the HUD (CombatHud.cs:120).

### Test assembly (028e9db)

- No .asmdef or .asmref remains in the tree at 629bd34.
- The tests live in Assets/_Game/Editor/Tests, so they compile into Assembly-CSharp-Editor and are excluded from player builds. Yes, no test code goes into the player.
- Game namespaces resolve: Assembly-CSharp-Editor references Assembly-CSharp, where the game scripts compile.
- NUnit: yes, Assembly-CSharp-Editor can see NUnit.Framework. Predefined assemblies automatically reference precompiled plugin assemblies, and the Test Framework package ships nunit.framework as one. A Stack Overflow answer describes this exact layout, tests in an Editor folder with no asmdef, compiling and appearing in the Test Runner. The official page "Edit mode and Play mode tests" says edit mode tests must have an assembly definition that references nunit.framework.dll, which describes the supported setup rather than forbidding the predefined one. This was not compiled here, so the first Editor open is the confirmation.

### Titan and Sector 1 transitions

c28c047 starts the Titan transition clock at the deathblow press (ConductorBossController.cs:1115 resets _transitionElapsed, and :247-248 advances it during State.Deathblow). EndDeathblowLock then enters Transition without resetting the clock (:1162). The sequence uses unscaled time and pauses while PauseMenu.IsPaused (:237). Hit stop does not stop unscaled time. The deathblow lasts 0.9 s and the transition is 6.4 s (TransitionDuration, :1484), so the transition still has time left when the lock ends. If the player dies during the lock, Retry calls ResetEncounter, which returns the boss to Intro. The player is invulnerable during the deathblow, so death during the lock is unlikely. No stall found.

629bd34 does the same for Sector 1: the 2.667 s timer includes the 0.9 s lock (DuelistBossController.cs:394), and the stinger starts at offset 0. Pause does not advance TickSequence, but Time.unscaledTime keeps running, so a pause during the lock shortens the visible transition. It still ends. Not a stall.

### Squad barriers (e7719e4)

Sector 2 and the final approach now lock squads with entry and exit barriers (SquadTrigger.cs:76-125). The exit barrier stays closed until the director is cleared, then both open. Retry destroys an uncleared squad and unlatches it. If the respawn is outside the trigger, the entry barrier opens and the exit stays closed. If the respawn is inside the trigger box, the squad latches again and both barriers close (SquadTrigger.cs:36-63, called from ThirdPersonPlayerController.cs:578 and :590). Sector 2 checkpoints before the squads are at Z 2, before S2_S1's entry at Z 16. Final-approach respawns inside a lock can sit past the trigger; the player can walk back into the trigger to restart the squad. A squad that cannot be cleared would trap the player, but wave advance and clear logic is unchanged apart from added robots. Smoke check: clear each locked squad and confirm both barriers open.

### S3 signatures (b5ecd6c)

After the Sector 3 gear-tear, Astra's boss grants Pocket Astrolabe and Vela's grants Field Prism (GearTearSequence.cs). Both fire from the ability input only while idle. They are attacks, not traversal, and no route requires them. SignatureAbility is cleared on BeginRun and ClearRun (RunState.cs). Retry does not remove a granted signature, which is correct. Field Prism uses the deathblow cache to find the nearest live target. No soft-lock.

### Noa debug spawn (43227fb)

F7 and the pause button "Spawn Noa (debug)" are inside #if UNITY_EDITOR || DEVELOPMENT_BUILD (Sector2FoundryBootstrap.cs:58-66, PauseMenu.cs:141-143 and :183-193). A release player build cannot trigger them, and F7 is not a gameplay binding. A Development Build still includes them. DebugForceNoa is static and is never set back to false, so in the Editor or a development build, later Sector 2 loads in the same session keep Noa. Minor. Noa uses the Iris controller.

### Sector 2 HP (ab10d47)

Sector2.asset stores hpPerSegment 360 and mvpHpPerSegment 280. Iris and Rhea read HpPerSegment, which returns 280 unless BuildProfile.Target is true (SectorData.cs:14). Nothing sets BuildProfile.Target, so MVP HP stays 280.

### Audio

Set 21 adds 30 WAVs, all LFS, 5,952,840 bytes, all Decompress On Load and Vorbis. No missing metas, no duplicate GUIDs, no asmdef. All 210 clip-bank GUID references resolve. GameAudio.mixer has Master, Music, SFX and Stingers. Stinger playback checks for a null clip and a null source (PrototypeAudio.cs:791). AI_DISCLOSURE.md adds set 21 and names Grok Bot.

### Level 4 toast

CombatHud.cs:33 now says "Level 4 — Anvil Rise. Hold Heavy, then release."

### Run estimate

The locked squads add robots and stop the player from skipping a fight. Add about 0.5 min skilled and about 1 min first clear. About 28 min skilled and about 46.5 min first clear, untimed.

### P0 import check (Part B)

Reviewed (local notes) It is not safe to commit as a check, because it modifies animation import settings.

- Location: the header says to copy it to Assets/_Game/Editor/P0AnimationImportCheck.cs, which is under an Editor folder. The whole file is inside #if UNITY_EDITOR.
- No asmdef beside it.
- APIs used are UnityEditor and UnityEngine types that exist in 6000.7: ModelImporter, ModelImporterAnimationType.Human, ModelImporterAvatarSetup.CopyFromOther, ModelImporterMaterialImportMode.None, Avatar, AnimationClip, HumanTrait.BoneName, AssetDatabase.FindAssets. No obsolete API that is an error was found.
- No reference to a missing project type. It does not depend on ApplyAnimationEvents.
- MenuItem "Tools/P0 Import Check" exists.
- It writes p0_import_report.txt with a relative path, so the file lands in the Editor's current directory, normally the project root, next to Assets. Batch mode uses the same path. Prefer an explicit path under the project root, and do not put the report in Assets.
- Side effects: despite the comment "Does not modify the hero model importer", it changes every FBX in Assets/_Game/Art/Animations/Hero: animation type, avatar setup, source avatar, clip names, loop flags, root locks, and events, then calls SaveAndReimport. That rewrites .meta files. It is an apply tool, not a read-only check.
- Assets/_Game/Art/Animations/Hero does not exist at 629bd34, so the check currently writes a FAIL report for the missing folder.
- No class-name or MenuItem clash with ApplyAnimationEvents ("Tools/Animation/Apply Sidecar Animation Events") or repo scripts.
- Event timing differs from ApplyAnimationEvents: this script uses (frame - 1) / (lastFrame - firstFrame), while ApplyAnimationEvents uses normalizedTime. Check that both sidecars agree.

Fixes before commit: make the check read-only, or rename it and say it reimports. Write the report to Path.Combine(projectRoot, "p0_import_report.txt") using the parent of Application.dataPath. Add the Hero animation folder, or expect the missing-folder FAIL.

### Recommendation

Move to 629bd34 for the first Editor open. Confirm the Console is clean, run the Edit Mode tests if they appear, then play a full run.


## Re-review 26 (629bd34..45006d2), Jan 1, 2027 1:49 PM ET, static only

Fetched origin/claude-mode. The tip is 45006d217248444d772da275bc961b5bc619c56d. Nothing is past it.

Commits after 629bd34, in order: 2bd43cf trailer v2, db595cb F9 ending-subtitle toggle, e4515ea Q23 and Q24, 095ff02 audio set 22, 7592163 Rhea uppercut/slam/super armor, e13d2af Rhea phase 2 ram/flurry/vent, 71f01fe hero parkour clips, 86f60fb Rhea phase 2 vents and ram stops, b92adcc Rhea intro/retry/transition timing, 2f0a333 Rhea swing variants and stop-time hold, aafef40 Rhea furnace palette, ef1d1fa Heptarch tightening, d18d2eb Target Heptarch missile volley, 5f0fd76 integration checklist, ac82335 Target BuildProfile, 4e9f7db DebugForceNoa reset, 1b5d6f8 S1 pause during the deathblow lock, be2f3ce non-Development friend build, 45006d2 rr25 QA notes.

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs. docs/team-plan.md was not edited.

**Verdict: READY** for the recorded run at 45006d2, and **READY** for the friend build at 45006d2, on static review only. No input lock, soft-lock or compile break was found in this range. REX MODE can move from 629bd34 to 45006d2 for the first Editor open and the friend build. Neither build has been compiled or played here.

### Standing check (first), Rhea at the top

| Boss | Controller | Hits, posture, parry, break | Deathblow prompt (cache) | Defeated and next scene | HUD bar |
| --- | --- | --- | --- | --- | --- |
| **Rhea (slot 2)** | RheaBossController (Sector2FoundryBootstrap.cs:361-364, needs Boss/RheaArchetype, which exists) | yes. Parry routes through ParryResolver (RheaBossController.cs:128-131) into NotifyParried (:547). Posture break (:530-533) and forced break at 0 HP (:533, :725) | yes. CanReceiveDeathblow is IsBroken and IsAlive (:19), and IsBroken includes ForcedBroken (:17). Registered in OnEnable, unregistered in OnDisable (:125-134) | Shutdown on the final deathblow (:578-581). Sector2Flow sees the boss not alive through Sector2BossLookup and starts the gear-tear (Sector2Flow.cs:24-38) | yes, IBossHud |
| Iris, Noa (debug) | IrisBossController | unchanged since rr25 | yes | Sector2Flow, gear-tear | yes |
| Lian, Mireille, Kaede (slot 1) | Duelist / Kaede | unchanged apart from the S1 pause timer fix | yes | Sector1Flow, gear-tear | yes |
| Astra, Vela (slot 3) | ConductorBossController | unchanged | yes | Sector3Flow, gear-tear | yes |
| Heptarch | HeptarchBossController | yes. Break exposes the core; CanReceiveDeathblow needs IsBroken, IsAlive and CoreExposed (:24) | yes | Final deathblow sets FinalDeathblowStarted (:730-731); EndingBeat starts on it (EndingBeat.cs:23) and loads Ending at 18 s | yes |

**Rhea stop-time hold (2f0a333).** Despite the name, it does not change Time.timeScale and does not disable player control. It holds only Rhea's own attack timer: while _stopHoldLeft > 0 it subtracts Time.deltaTime from _timer and returns (RheaBossController.cs:389-397). The hold starts 0.20 s before the hit on an uppercut or the flurry finisher when the startup offset is at least 0.20 s (:335), and lasts 0.35 s (:391).
- Every exit path: there is no timeScale or control change to restore. Pause, hit stop, player death, Retry, F9, a deathblow and a scene load cannot leave time stopped, because the hold never stops it.
- Pause: Time.deltaTime is 0 while paused, so the hold freezes and resumes with the game.
- Coroutines: Rhea starts none, so nothing can hang on scaled time.
- Retry: ResetEncounter returns to phase 1, segment 1, full HP and posture 0 (:96-122). It does not clear _stopHoldLeft, but the state becomes Intro, and the next StartHit resets both hold fields (:335-336).
- Phase 1 to 2: the non-final deathblow raises the segment and sets phase 2, then a 2.10 s Transition (:583-592, :196-201). Phase 2 vents run only while Rhea is alive, in phase 2 and not broken (FoundryVent.cs:39-46), so Retry and the break stop them.
- Minor: the hold uses scaled Time.deltaTime while the attack timer advances by the same scaled dt, so hit stop stretches the hold in real time. It still ends.

### Heptarch (ef1d1fa, d18d2eb)

- Missiles are Target only: the missiles weight is 0 unless BuildProfile.Target and phase 2 or later (HeptarchBossController.cs:313). The MVP fight does not spawn them.
- They are telegraphed: "missiles" is white and parryable, with a 1.0 s startup (:350, :389). Four missiles fire 0.30 s apart (:414-419).
- Dodgeable: homing stops within 6 m (HeptarchMissile.cs:51-52), and an invulnerable or dodging player returns Dodged without being hit (:96-97). A perfect parry reflects; a normal parry or guard destroys (:98-102).
- Not pooled: each missile is a new sphere that is destroyed on expire (HeptarchMissile.cs:121, HeptarchBossController FireMissile). At most a few are alive, so this is minor.
- Missiles are cleared on reset, break and forced break (:151, and the EnterBreak/EnterForcedBreak additions).
- Transition clock now starts at the deathblow press (:233-234, :728) and EndDeathblowLock no longer resets it. The sequence is skipped while paused (:203). No stall.
- Ending: EndingBeat now begins when the final deathblow lock starts (EndingBeat.cs:23), about 0.9 s earlier than when the lock ended. The ending still runs 18 s and loads Ending. No lock.
- Stolen abilities deal 60% damage and 50% posture to the Heptarch, capped at 90 HP per segment (:689-697). This slows the fight; it does not block the break.

### Target BuildProfile (ac82335)

Resources/BuildProfile.asset has target: 0, and ProjectSettings has no TARGET_BUILD define. BuildProfile.Target is therefore false, and Sector 2 MVP HP stays mvpHpPerSegment 280 (SectorData.cs:14, Sector2.asset hpPerSegment 360). The Target HP of 360 applies only if the asset or the define is turned on.

### DebugForceNoa reset (4e9f7db)

Cleared on BeginRun (RunState.cs:163), ClearRun (RunState.cs:197) and Title (FlowScene.cs:35-36). The field itself is not inside a development guard (Sector2FoundryBootstrap.cs:372), so the release build compiles. The F7 key and the pause item that set it remain inside UNITY_EDITOR || DEVELOPMENT_BUILD.

### S1 pause during the deathblow lock (1b5d6f8)

DuelistBossController now adds unscaled dt to _transitionElapsed only inside TickSequence while in Deathblow (:150-151), and TickSequence is skipped while paused (:140-141). BeginDeathblowLock resets the elapsed time (:351). A pause during the lock no longer shortens the 2.667 s transition. Fixed.

### Friend build (be2f3ce)

.github/workflows/build-windows.yml sets customParameters: "" and says not to pass -development (:74-76). After the build, boot.config is checked for player-connection-debug=1 or player-connection-mode=Listen, and the job fails if either is present (:95-100). A release player does not define DEVELOPMENT_BUILD, so F7 and "Spawn Noa (debug)" are compiled out. The check depends on those boot.config keys; confirm the uploaded artifact has no "Spawn Noa (debug)" pause item.

### F9 ending-subtitle toggle (db595cb)

F9 only flips CaptureSettings.HideEndingSubtitles (CaptureSettings.cs:16-22). PauseMenu polls it at the start of Update (PauseMenu.cs:53), before the death-card return (:54), so it works while paused, on the death card, during the ending and during a deathblow lock. It does not touch timeScale, the cursor, gameplay input or IMGUI focus. Pause and resume still save and restore timeScale and the cursor lock (:213-231).
- Persistence: a static bool, not saved to disk. It starts off each launch and survives scene loads and Retry within a session. With domain reload disabled it can stay on between Editor play sessions. Minor, capture only.
- Navigation: PauseButtonCount is 8 in the Editor or a development build and 7 in release (:150-160), and MenuNav.Move wraps over that count, so keyboard and gamepad reach the shake toggle, the dev-only Noa item and the new subtitle item. The indices match Activate (:187-203).
- Clash: F9 is read only here. F7 is the only other function key.
- Cosmetic: the last button ends 10 px below the box. In the Editor the last button is at y+338 with height 32, and the box height is 40 + 8*40 = 360. It is still clickable.

### Audio set 22 and Iris keys (095ff02)

Iris CurrentHitId now returns I1b while the ring is returning, otherwise I1c or I1a (IrisBossController.cs:38). The only readers are audio: the reflection lookup (PrototypeAudio.cs:954) and the white-ring telegraph (:1119), and both already listed I1a, I1b and I1c. No boss controller branches on these keys. 60 WAVs, all in LFS, 8,368,220 bytes, Decompress On Load, Vorbis. No missing metas, no duplicate GUIDs, no asmdef. All 247 clip-bank references resolve, and every bank field matches the script. 37 set 22 clips are referenced; the other 23 are imported and left unwired, as the commit says. AI_DISCLOSURE has the set 22 section and names Grok Bot.
Minor: the Heptarch engine loop is not stopped by Retry. HandleRespawned stops the other loops but not the Heptarch loops, and TickHeptarchAudio stops the core loop only on death. After a Retry the loop can keep playing through the held intro. Audio only.

### Hero parkour clips (71f01fe)

Five FBXs, all in LFS, plus five .events.json sidecars. About 6.59 MB of source files. All have metas. No missing metas and no duplicate GUIDs.
Each FBX meta has animationType 3 (Humanoid) and avatarSetup 1 (Create From This Model), with clipAnimations empty. So without any Editor script the clips import as Humanoid using their own avatar, not Generic, and not copied from the hero avatar. The sidecar events are not applied by the meta.
Nothing references the clip GUIDs. Resources/Protagonist.controller uses one other clip (guid c44c80a3...). No T-pose or capsule-fallback risk from these files.
The committed AI_DISCLOSURE parkour entry still says "Staged only; not committed." Update that wording.

### Trailer v2 (2bd43cf)

Docs only: docs/trailer/trailer-beat-sheet.md. No assets or build files.
- Length: the beats run 0:00.00 to 0:59.50 with no gaps. Under 60 s.
- Unedited gameplay: B01 3.00, B05 4.00, B07 4.50, B09 3.50, B10 4.00, B12 4.00, B13 2.50, B14 2.50, B16 4.00, B18 4.00 = 36.00 s. Without B16, the in-game slow motion, 32.00 s. Both are at least 30 s.
- Counted clips list no added text. Title and credits are separate cards B20 and B21, after the B19 cinematic.
- No QR code, download direction or playtest request in the beat sheet. The only URL is the internal FAQ citation, marked as not for the trailer.

FAQ, quoted exactly from sources/faq-2027-01-01.md:
- "Yes. Several unedited gameplay clips can add up to at least 30 seconds. For example, two unedited 15-second clips in a 59-second trailer can qualify. Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less."
- "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."
- "Use names or artwork you have permission to show. Keep logos and credits separate from the unedited gameplay clips. Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game. The public votes on footage alone."
- "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."

The beat sheet quotes the splice answer as "For example, two unedited 15-second clips in a 59-second trailer can qualify." Update Jan 1, 2027, 1:58 PM ET: that wording now matches the live FAQ answer verbatim (sources/faq-2027-01-01-pm.md). The rendered FAQ page adds the link text "Clean a trailer link before sharing it." after the answer.

Not covered by the FAQ, so [UNCONFIRMED, ask #submission-support]: what "unedited" allows inside a counted clip (cuts between clips, overlays, speed changes, colour grading), whether in-engine slow motion counts, whether replaced music or reinforced SFX affects the count, and whether short captions over gameplay are allowed. Q23 and Q24 (e4515ea) already ask the first two.

### Part B: Editor scripts

Both files were readable.

**ValidateHeroHumanoid.cs: not safe to commit as a validation check.**
- Assets/Editor is an Editor folder, so it stays out of the player. It has no #if UNITY_EDITOR, which is acceptable inside an Editor folder. No asmdef.
- Usings are present. The APIs used exist in 6000.7: ModelImporter, defaultClipAnimations, sourceAvatar, clip.isHumanMotion, EditorApplication.Exit. No missing project types. Class and menu "Tools/Animation/Validate Hero Humanoid Clips" do not clash.
- It modifies assets. It rewrites and reimports the hero model importer (lines 62-64) and each clip importer (settings, loop, root locks, sidecar events, SaveAndReimport at :123). The menu name says Validate, and the header comment "Does" describe the changes, but the menu name does not say it reimports. The comment at :11 says it checks that the sampled left hand stays on the left; the code never samples it.
- No report file. Results go to the Console, or to the batch -logFile.
- Batch mode: the early returns for a missing hero model (:59) or invalid avatar (:70) do not call EditorApplication.Exit, so a batch run can exit 0 after those errors.
- Fixes: make it read-only, or rename the menu to say it applies import settings. Write a report file in the project root. Exit non-zero on the early failures. Remove or implement the left-hand check.

**ApplyAnimationEvents.cs (handoff): compiles, and it is honest about modifying assets, but do not commit it alongside the P0 copy.**
- Intended for Assets/Editor. No #if UNITY_EDITOR. No asmdef.
- It applies sidecar events to the selected FBX importers and calls SaveAndReimport. The menu "Tools/Animation/Apply Sidecar Animation Events" says Apply. Output is a Console log only.
- It differs from (local notes) only by the missing #if UNITY_EDITOR / #endif and the header path comment (Assets/Editor versus Assets/_Game/Editor). Same global class name ApplyAnimationEvents. If both copies are in the project, CS0101.
- Recommendation: commit only the P0 copy, which has the UNITY_EDITOR guard, placed in an Editor folder. Do not commit the handoff copy as well.
- Neither copy clashes with ValidateHeroHumanoid or P0AnimationImportCheck. The repo at 45006d2 has no Editor scripts other than the tests, and no MenuItem.

P0AnimationImportCheck.cs changed on disk at 1:45 PM ET, after rr25. It now has a read-only "Tools/P0 Import Check" that writes p0_import_check_report.txt, and a separate "Tools/P0 Apply Import Settings" that writes p0_import_report.txt. Both reports go to the project root. One problem: IsHeroClip matches names starting with "hero_" case-sensitively, but the committed files are named Hero_WallRun and so on, so it can skip every clip. The rr25 smoke step says P0 Import Check writes p0_import_report.txt and reimports; that note is now out of date.

### Recommendation

Move to 45006d2. On the first Editor open, confirm a clean Console, then play Rhea through both phases, the Heptarch ending, and F9.


## Re-review 27 (45006d2..ee93c44), Jan 1, 2027 2:00 PM ET, static only

Fetched origin/claude-mode. The tip is ee93c4417df66cc2db1b7d6248f23f65684a1dbe. Nothing is past it.

Commits after 45006d2, in order: 5d497d0 GDD v0.6.9 and Miyako docs, 16113e7 P0 batch 1 clips, 6a19897 P0 Editor scripts, a830ab3 rr26 follow-ups, 2832175 saved S4 flag, 6ed59e6 pick 1 of 9, b47671f Miyako skip and plinth 5, f76f65d Lantern Ward corridor, f001725 S4 squads, 9f71a8d Miyako capsule stub, cb4d40b Miyako kit, d6c4b0e temporary lethal-heal flash, f5df3a4 Miyako gear-tear, d90379c smoke and Q25 docs, 4a76935 Lantern Exchange, post-boss printer and drop shaft, 6b8961f Miyako concept PNGs, ee93c44 Lantern Ward posts and comm lines.

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs. docs/team-plan.md was not edited.

**Verdict: NOT READY** for the recorded run at ee93c44, and **NOT READY** for the friend build at ee93c44. **Stay on 45006d2** until the Sector 4 main-path blockers and Miyako's parry routing are fixed.

### Main-path findings (top risk)

**Non-Miyako path (S3 gear-tear -> S4 -> drop shaft -> Cradle):** broken at four points.
1. **Sector 4 is never entered from Sector 3 (blocker).** RunState.BeginRun sets `Sector4Enabled = Sector4Route.Ready && chosen.id != "G9"` (RunState.cs:136), then overwrites it with `Sector4Enabled = false;` fifteen lines later (RunState.cs:151). Sector4Route.AfterSector3() (Sector4Route.cs:13) checks `run.Sector4Enabled`, so every run skips Sector 4 and loads Cradle_Chamber directly.
2. **S4_Arena is sealed by invisible ring walls at both entrance and exit (blocker).** Sector4LanternWardBootstrap.BuildRoute calls `GreyboxPlay.RingWalls("S4_Wall_", 18f, 6f)` and shifts all 24 segments to (0, -50, 182) (Sector4LanternWardBootstrap.cs:60-65). Like CradleWall_12 in rr23, `S4_Wall_12` (Z 164, entrance from S4_Vestibule) and `S4_Wall_0` (Z 200, exit to S4_ExitLane) are solid invisible 6 m BoxColliders that are never disabled. Even when `_exitBarrier` opens after Miyako's gear-tear, `S4_Wall_0` still blocks Z 200.
3. **Drop shaft teleport, landing threshold and Retry soft-lock (blockers).**
   - At Z >= 218.5, Sector4LanternWardBootstrap.Update teleports the player with `player.transform.position = new Vector3(0f, -49.1f, 222f)` (Sector4LanternWardBootstrap.cs:114) without disabling CharacterController (unlike ThirdPersonPlayerController.cs:653-655). With Unity 6's default `Physics.autoSyncTransforms = false`, CharacterController.Move snaps the player back to the lip.
   - `S4_ShaftLanding` sits at Y -82.25 with height 0.5 (top at -82.0, Sector4LanternWardBootstrap.cs:175). A CharacterController of height 1.8 and default skinWidth 0.08 rests at `y = -81.02`, which is above the Cradle load threshold `y <= -81.1f` (:117). The player lands at the bottom and never loads Cradle_Chamber. (Fall damage is skipped during `_dropShaft` at ThirdPersonPlayerController.cs:578 and `_fallRespawnY` is -90, so walking off the landing respawns at S4_CP3 with `_dropping` still true.)
   - **Pause -> Restart checkpoint at S4_CP3 (or mid-shaft)** reloads Sector4_LanternWard at S4_CP3 (Z 210), respawns Miyako alive, and sets `open = false` (:105), locking the drop shaft while `_exitBarrier` and `S4_Wall_0` block going back.
4. **S4 scene, checkpoints and corridor geometry:**
   - `Sector4_LanternWard.unity` is in ProjectSettings/EditorBuildSettings.asset right after Sector3_Arena and before Cradle_Chamber, enabled, with matching GUID `4c8e1a7b9d2f4063a5c0e8b1d7f39426`.
   - S4_C1Lane (Z 40..52, Y -48) to S4_Landing (Z 60..68, Y -50) is an 8 m gap with a 2 m drop. Simulated with sim: single jump fails (falls at Z 59.92); **double jump passes** (lands at Z 61.22, t 2.00 s); **double jump + air dash passes** (lands at Z 66.34, t 2.18 s). By S4 the player has double jump and air dash.
   - Squads S4_S1 (Z 20..40), S4_S2 (Z 68..90) and S4_S3 (Z 102..124) use the same locked-barrier pattern as S2/Final, with checkpoints S4_CP0 (Z 4), S4_C1 (Z 46), S4_C2 (Z 96), S4_CP1 (Z 144), S4_CP2 (Z 158) and S4_CP3 (Z 210). Fall respawn Y is -62 (:33).
   - Post-boss printer (`sector4_postboss`, tier 4, Z 210): GearTearSequence grants a RefinementCharge for G9 (GearTearSequence.cs:123), so the player has a free charge.
   - Lantern posts (ee93c44): four posts at (±16, -48.5, 170) and (±16, -48.5, 194) all have `collider.enabled = false` (:135-136), so no corridor or squad collision. Comm lines draw via OnGUI (:160-165).

**Miyako picked (G9):**
- Sector 4 is skipped; S1 Lian (G1), S2 Iris (G6), S3 Astra (G3); 5 operators in RosterOrder (G5, G8, G2, G4, G7).
- CradleChamberBootstrap.BuildPlinths has 5 plinths (:16-23) and lights plinth 5 when `pickedId == "G9"` (:180-191). Heptarch uses the shared intro line ("We built this together…", HeptarchBossController.cs:880-881).
- Pick 1 of 9 UI (FlowScene.cs:234-246): all 9 girls fit at 720p and keyboard/gamepad navigation wraps over `girls.Length + 1` (:98).
- All 9 picks resolve cleanly through BossSlotResolver and LineupRoller with no duplicate bosses and 4 operators for G1–G8, 5 for G9.

### Standing boss check (including Miyako)

| Boss | Controller | Hits, posture, parry, break | Deathblow prompt (cache) | Defeated and next scene | HUD bar |
| --- | --- | --- | --- | --- | --- |
| **Miyako (slot 4)** | MiyakoBossController (Sector4LanternWardBootstrap.cs:192) | **PARRY ROUTING BROKEN for melee.** OnEnable registers with CombatRegistry (:111-119) but **never subscribes to ParryResolver.OnParryResolved**. Only Wave projectiles call NotifyParried directly (MiyakoBolt.cs:66); parrying Staff and Sweep gives 0 posture and does not strip curse stacks. HP and weapon posture still break her. | yes, CombatRegistry (:113/:118) | Final deathblow sets Shutdown (:517-521). Sector4Flow starts GearTearSequence (Sector4Flow.cs:31-42), grants LanternExchange and a RefinementCharge, stays in S4; drop shaft to Cradle is blocked (above). | yes, IBossHud |
| Lian, Mireille, Kaede | Duelist / Kaede | unchanged | yes | Sector1Flow, gear-tear | yes |
| Iris, Rhea, Noa (debug) | Iris / Rhea | unchanged | yes | Sector2Flow, gear-tear | yes |
| Astra, Vela | ConductorBossController | unchanged | yes | Sector3Flow -> Sector4Route.AfterSector3() (always Cradle right now) | yes |
| Heptarch | HeptarchBossController | unchanged (shared G9 intro line added) | yes | EndingBeat -> Ending -> credits -> Title | yes |

**Miyako curse, heal and lethal flash (cb4d40b, d6c4b0e):**
- **Curse stacking bypasses dodge i-frames:** MiyakoBolt (!wave) and Burst call `ReceiveAttack` and then unconditionally `AddCurseStack()` (MiyakoBossController.cs:270-271, :412-413), even when dodged.
- **No curse stack display or audio cue:** CombatHud does not show `CurseStacks`, and PrototypeAudio has no Miyako cues. Heal/DesperateHeal set `CurrentTelegraph = TelegraphKind.None` (:213) and emit no attack event.
- **Temporary lethal-heal flash (d6c4b0e):** `CurseCueSettings.TemporaryLethalFlash = true` by default in release and friend builds (CurseCueSettings.cs:8). When a heal would kill the player, it delays `CompleteHeal` by 1.0 s (:326-344) and flashes the HP bar lime-green (CombatHud.cs:80-82). It does not mask a real death. However, `CombatHud.OnGUI` calls `FindAnyObjectByType<MiyakoBossController>()` on every IMGUI pass (:80), reintroducing a per-frame scene scan.
- **Persistence / pause / deathblow:** `PlayerVitals.Update` decays `_curseLeft` with scaled `Time.deltaTime` (PlayerVitals.cs:119-124), so it pauses while paused. `ResetVitals` clears `CurseStacks = 0` on Retry (:136-137). `ApplyCurseDamage` does not check `IsInvulnerable` (:155-160), though Miyako cannot finish a heal during a deathblow lock. Live bolts are NOT cleared in `ResetEncounter`, `EnterBreak`, `BeginDeathblowLock` or `Shutdown`, and `Update` still ticks `TickBolts` during `State.Deathblow` and `State.Shutdown` (:165).
- **Death card:** DeathScreen.BuildBody does not check MiyakoBossController, so dying to Miyako shows the checkpoint name instead of her phase/HP (minor).
- **Lantern Exchange (4a76935):** heals up to 15 HP per use (capped at 45 HP per segment/run-field) and marks nearest live target in CombatRegistry. Not required by any route; no soft-lock.

### Save compatibility

RunState is **in-memory only** (`DontDestroyOnLoad`; no JSON or file save). The only `PlayerPrefs` keys are `HairPalette` and `gearTear.seen.<bossId>`. There is no serialized save that can fail to load without the S4 flag. `Sector4Enabled` defaults to `false` and is cleared in `ClearRun()`. New-run reset in `BeginRun()` is broken by the duplicate `Sector4Enabled = false;` at RunState.cs:151.

### Editor scripts (6a19897) and P0 clips (16113e7)

- **Editor scripts:** `Assets/Editor/P0AnimationImportCheck.cs` is byte-identical to the reviewed restaged copy. `Assets/Editor/ApplyAnimationEvents.cs` matches the reviewed P0 copy (with `#if UNITY_EDITOR`), differing only by the header comment path (`Assets/Editor/`). Exactly one `ApplyAnimationEvents.cs` exists, no `ValidateHeroHumanoid.cs`, no `.asmdef`, both under `Assets/Editor/`. Safe.
- **P0 clips (10 lowercase `hero_*.fbx`):** all 10 are in Git LFS (~13.05 MB total), valid binary FBXs, with `.meta` and matching `.events.json` sidecars. All 10 have `animationType: 3` (Humanoid), `avatarSetup: 1` (CreateFromThisModel) and `clipAnimations: []`. Nothing references them yet. Because `avatarSetup` is CreateFromThisModel and `clipAnimations` is empty, **Tools > P0 Import Check will report FAIL on all 10 clips** until `Tools > P0 Apply Import Settings` is run once in Unity.

### Follow-ups (a830ab3), assets, performance, AI_DISCLOSURE

- **a830ab3:** AI_DISCLOSURE parkour line updated to "Committed in 71f01fe." PrototypeAudio.TickHeptarchAudio now stops both Heptarch loops when `heptarch.FightHeld` is true (PrototypeAudio.cs:1025-1032), fixing the Retry loop leak.
- **Miyako concept PNGs (6b8961f):** in `concept-art/placeholders/2027-01-01/turnarounds/miyako/` (1.18 MB total), outside `Assets/`, so not in Resources and 0 bytes in the player build. AI_DISCLOSURE has a full entry (two internal lines still say "Nothing was committed or sent" before the final "Committed placeholder files:" line; minor cleanup).
- **Audio / metas / GUIDs:** 861 metas, 0 missing, 0 duplicate GUIDs, 0 asmdefs. Total `Assets/` size is ~220 MB (Animations folder ~19 MB). No new audio files in S4.
- **AI_DISCLOSURE:** has entries for P0 batch 1 and Miyako concept PNGs; no separate entry for S4 code/greybox (code is Cursor Agent/Claude as elsewhere).
- **Upcoming:** the S3 Crown Spire kit is coming next and will require re-running the S3 gap simulation in sim.

### Run estimate (untimed)

- **Miyako picked (S4 skipped):** ~28 min skilled, ~46.5 min first clear (unchanged).
- **Miyako not picked (S4 played, once reachable):** +~7 min skilled / +~12 min first clear (3 locked squads + corridor + 3-segment Miyako) -> **~35 min skilled, ~58.5 min first clear**.

### Recommendation

Stay on **45006d2** for the recorded run and friend build. Fix: (1) remove the duplicate `Sector4Enabled = false;` at RunState.cs:151; (2) disable `S4_Wall_12` and `S4_Wall_0` in Sector4LanternWardBootstrap; (3) fix the drop shaft teleport (toggle CharacterController), landing threshold (e.g. `y <= -80.5f`), and S4_CP3 reload state; (4) subscribe `MiyakoBossController` to `ParryResolver.OnParryResolved`, clear bolts on reset/break/shutdown, and guard `AddCurseStack` against dodged hits; (5) remove the per-OnGUI `FindAnyObjectByType<MiyakoBossController>()` scan in CombatHud.

## Re-review 28 — 2:10 PM EST, 34c4984

**Range:** `ee93c44..34c4984` (12 commits on `origin/claude-mode`; `389cec7` and `34c4984` are past `c17d05b`, nothing past `34c4984`).  
**Verdict at `34c4984`:**
- **Recorded run:** **NOT READY**
- **Friend build:** **NOT READY**
- **Stay on `45006d2`?** **YES — stay on `45006d2`** until the 3 blockers below are fixed.

### 1. Compile Verification (First)

- **Verification level achieved:** Full **Roslyn C# 9.0 syntax + semantic build** (`.NET 8.0.428 SDK`, `netstandard2.1`) against real NuGet `UnityEngine.Modules` 2021.3.33 + NUnit 3.14.0 + minimal Unity 6 / Cinemachine / InputSystem / UnityEditor shims, compiling **100% of `Assets/_Game/Scripts/**/*.cs` (including all 15 changed `.cs` files), `Assets/Editor/**/*.cs`, and `Assets/_Game/Editor/**/*.cs`**.
- **Result:** **0 real compile errors** across all 15 changed `.cs` files (`LianVisual.cs`, `Sector3KitCatalog.cs`, `Sector4KitCatalog.cs`, `MiyakoBossController.cs`, `CombatTypes.cs`, `RunState.cs`, `GreyboxArenaBootstrap.cs`, `MovingDeck.cs`, `Sector2FoundryBootstrap.cs`, `Sector3ApproachBootstrap.cs`, `Sector3ArenaBootstrap.cs`, `Sector4LanternWardBootstrap.cs`, `PlayerVitals.cs`, `ThirdPersonPlayerController.cs`, `CombatHud.cs`) and all other project scripts. Every `IDeathblowTarget`, `IBossHud`, and `ISector2Boss` member, namespace, using, and signature type-checked cleanly. (The only 4 diagnostics in the 2021.3.33 reference build are Unity 6's `FindObjectsByType<T>(FindObjectsInactive, FindObjectsSortMode)` calls in `GreyboxArenaBootstrap.cs:144,156,165,188`, which are valid Unity 6 APIs.)
- **Non-blocking warnings:** `CombatTypes.cs:87` CS0108 (`ISector2Boss.ForcedBreak` hides inherited `IDeathblowTarget.ForcedBreak`); `PrototypeAudio.cs:37, :66` unused fields.

### 2. Blockers at `34c4984`

1. **`Sector3ApproachBootstrap.cs:290-298` — `SquadSeal` permanently seals all 3 S3 squad decks (`S3_S1`, `S3_S2`, `S3_S3`) on all 4 sides:** `Barricades()` loops `i = 0..3` (`heading + i * 90f`), placing permanent, invisible, solid 4.0 m tall `GreyboxPlay.Box("SquadSeal", ...)` walls across both the **entry (`i = 2`)** and **exit (`i = 0`)** faces of every S3 squad deck. They are never passed to `SquadTrigger.SetBarriers` and never disabled. Because max double-jump apex is **3.80 m < 4.00 m**, **both main paths (with and without Miyako) are hard-blocked at `S3_S1` (route 68)**. *Fix:* place side rails only (`i = 1` and `i = 3`).
2. **`Sector4LanternWardBootstrap.cs:102-106, :303-315` — Cleared S4 squad lock barriers stay closed and solid on Retry / Pause → Restart Checkpoint:** `BuildRoute()` instantiates all six `s4_lock_barrier_4x5` prefabs active (each carries `s4_lock_barrier_4x5_COL` → solid `MeshCollider`). `PlaceSquad()` returns early on `if (cleared) return;` (`:305`) without disabling `_lockBarriers[entryIndex]` and `_lockBarriers[entryIndex + 1]`. Clearing `S4_S1` and dying before `S4_C1` respawns the player at `S4_CP0` (`z = 4`) soft-locked behind solid `z = 20` and `z = 40` barriers; clearing `S4_S2` and restarting at `S4_C1` soft-locks at `z = 68`; all cleared barriers behind `S4_CP1..CP3` remain closed. *Fix:* deactivate both lock barriers before returning when `cleared` is true.
3. **`Sector3ApproachBootstrap.cs:378-396` + `MovingDeck.cs:29, :51-64` — S3 lifts teleport upward in 1 frame (`period < 2 * (hold + travel)`):** Transfer lift (`s3_transfer_lift_6x6`) has `hold = 2f, travel = 3f` (full cycle = `10f`) but `period = 6f` → holds 1.0 s at bottom then teleports `+12 m` in 1 frame. `L2` and `L3` (`s3_cr2_lift_4x4`) have `hold = 1.5f, travel = 2f` (full cycle = `7f`) but `period = 4f` → holds only **0.5 s** at bottom then teleports `+8 m` in 1 frame, carrying any player still on the pad back up. *Fix:* set `mover.period = (mover.hold + mover.travel) * 2f`.

### 3. Main Paths & S4 Checkpoints / Retry

- **All 4 Re-review 27 blockers are fixed:** `RunState.cs:152` no longer overwrites `Sector4Enabled`; `Sector4LanternWardBootstrap.cs:76-81` opens `angle == 0f || angle == 180f` on the arena perimeter; `BuildDropShaft()` (`:242-263`) trims the shaft to 30 m (`y = -50` to `-80.25`), `Update()` (`:185-194`) disables/enables `CharacterController`, `BeginDropShaft()` (`ThirdPersonPlayerController.cs:88-92, :578`) suppresses fall damage and sets `_fallRespawnY = -92f`, and `Sector4ShaftBottom` trigger (`y = -78.6f`, size `(7, 3, 7)`) loads `FinalScene`.
- **Main path without Miyako:** S3 blocked by `SquadSeal` (#1) and S3 lifts (#3). Once fixed: `Sector4Enabled == true` (`RunState.cs:137`), S3 gear-tear → S4 arrival → C1 gap (8 m, -2 m drop, PASS) → `S4_S1..S3` → Miyako → exit gate & barrier open (`:177-182`) → post-boss printer → 30 m drop shaft → Cradle/FinalScene → Heptarch → ending.
- **Main path with Miyako (G9):** `Sector4Enabled == false` (`RunState.cs:137`), S3 → Cradle skips S4 with plinth 5 lit; currently blocked only by S3 #1 and #3.
- **S4 Checkpoints & Retry (`S4_CP0` z=4, `S4_C1` z=46, `S4_C2` z=96, `S4_CP1` z=144, `S4_CP2` z=158, `S4_CP3` z=210):**
  - `MiyakoDefeated` persists across both death Retry (`ThirdPersonPlayerController.cs:629`) and Pause → Restart Checkpoint (`PauseMenu.cs:236` reloads scene → `Sector4LanternWardBootstrap.cs:285` calls `controller.RestoreDefeat()`), keeping the exit and drop shaft armed at `S4_CP3`.
  - Mid-shaft Pause → Restart Checkpoint reloads `Sector4Scene` cleanly at `S4_CP3`.
  - **Broken:** cleared squad barriers stay solid on Retry / Restart Checkpoint (#2 above). Minor: `Sector4LanternWardBootstrap.cs:196` `if (!_dropping && player.transform.position.z < 218f) _dropping = false;` is a no-op (`!_dropping` should be `_dropping`).

### 4. S3 Crown Spire & S4 C1 Gap Simulation (`(local)`)

Updated `(local)` against `MovementTuning.asset` (single-jump apex 2.20 m, double-jump apex 3.80 m):
- **S3-A cliff dive (route 0 → 12):** 0 m horizontal gap, -8 m drop onto `s3_s3a_hard_floor_6x8` (PASS).
- **Tier 1 & Tier 2 4 m gap (-2 m drop):** intended single jump **PASS** (+2.48 m); sloppy 1.0 m early full jump **PASS** (+1.52 m).
- **Tier 1 & Tier 2 8 m gap (-2 m drop) & S4 C1 8 m gap (-2 m drop):** intended double jump **PASS** (+1.68 m); sloppy 0.8 m early single jump + air dash **PASS** (+2.84 m).
- **S3-B 12 m gap (0 m drop, route 110 → 116+12):** intended edge + peak DJ + peak air dash **PASS** (+2.08 m, +3.23 m vertical at edge); coyote +0.5 m **PASS** (+2.58 m); sloppy 0.5 m early + late DJ + air dash **PASS** (+2.04 m). *(Requires air dash; DJ-only fails.)*
- **S3-C 22 m wall-run gate (-4 m drop, route 238):** intended L→R dash + wall-jump to pad/join **PASS** (+7.91 m z, +2.00 m x); sloppy no-dash wall-jump + DJ **PASS** (+3.28 m z, +1.39 m x); early/late L wall-jump (6.5 m / 10.2 m) **PASS**.

### 5. Standing Boss Check

| Boss | Status | Key Verification (`file:line`) |
|---|---|---|
| **Miyako (S4)** | **PASS** | `ParryResolver.OnParryResolved` subscribed/unsubscribed (`MiyakoBossController.cs:81-94`), routes posture for Staff, Sweep, Wave (`:524-540`); curse only on hit via `PlayerVitals.TryReceiveHit` (`:313, :596`); `TelegraphKind.HealGlow` ("JADE — INTERRUPT", `CombatHud.cs:139`); `ClearBolts()` on disable/reset/break/forced-break/deathblow/restore-defeat (`:87, :100, :553, :578, :589, :604`); HUD uses `CombatRegistry.BossHuds` with 0 `FindAnyObjectByType` in `OnGUI` (`CombatHud.cs:19-30`); curse pips (`:177-198`); lethal flash default `true` (`CurseCueSettings.cs:8`); defeat persisted (`RunState.cs:426`). |
| **Lian (S1)** | **PASS** | `LianVisual.UseModel` defaults to `false` (`LianVisual.cs:11`), keeping capsule fallback + `DuelistBossController` hitboxes & parry (`DuelistBossController.cs:117-123, :214-221`) unchanged. All 4 FBXs are real binaries (0 LFS pointers), Humanoid (`animationType: 3, avatarSetup: 1`), all 5 material remaps & texture GUIDs resolve. *(Note: `Resources/Lian/Lian_Outfit` does not exist yet when `UseModel` is later enabled.)* |
| **Kaede, Rhea, Mireille, Iris, Noa, Astra, Vela, Heptarch** | **PASS** | Unchanged behavior; all compile cleanly with 0 errors and intact parry/HUD/deathblow wiring. |

### 6. Assets, Performance, AI_DISCLOSURE & Run Estimate

- **Kits & Lian:** Crown Spire = 50 FBXs, 3 mats, 3.13 MiB (`Sector3Kit.asset` 50/50 resolved, 44/44 used). Lantern Ward = 39 FBXs, 2 mats, 2.34 MiB (`Sector4Kit.asset` 39/39 resolved, 21/21 used). Lian = 4 FBXs + 10 PNGs + 5 mats = **133.39 MiB** (unreferenced in scenes/Resources so stripped from current player build, but prune `Lian_Both.fbx` / `*_original_reference.png` before wiring).
- **Totals:** `Assets/` = **353.34 MiB** (< 512 MiB ZIP limit), **1,929 files** (< 10,000), **0 missing metas**, **0 duplicate GUIDs**, **0 asmdefs**.
- **Perf note (minor):** `WardLanternCleanse.Update()` (`Sector4LanternWardBootstrap.cs:340-355`) calls `FindAnyObjectByType<PlayerVitals>()` and writes `renderer.material` every frame; `DimLanterns()` (`:218-226`) also writes `renderer.material` every frame. Cache and dirty-flag.
- **AI_DISCLOSURE:** Lantern Ward 3D kit and Miyako concept art are logged; add explicit entries for the Crown Spire 3D kit (`76a0ba9`) and Lian FBX/material assets (`f3568bc`, `9f1641c`) before submission.
- **Run estimate (untimed):** Miyako picked (S4 skipped) ~28 min skilled / ~46.5 min first clear; Miyako not picked (S4 played) ~35 min skilled / ~58.5 min first clear (unchanged).

## Re-review 29 (607e8f9..dfe121b), Jan 1, 2027, 2:30 PM ET, static only

**Range:** `607e8f9..6a6057d` (`c9058ab`, `635e317`, `6a6057d`), extended to `dfe121b` (`cc34398`, `dfe121b`). Line numbers are for `dfe121b`. The game was not run in Unity; collision dimensions come from the FBX colliders and the movement simulation.

**Verdict at `dfe121b`: NOT READY.** Stay on **`45006d2`** for the recorded run and the friend build. All three Re-review 28 blockers are fixed, the scripts compile, and every boss passes. Sector 3 still has a fall-plane soft-lock that Re-review 28 missed, and all six Sector 3 and Sector 4 squads can be skipped. These remaining problems already existed at `607e8f9`; the commits in this range did not introduce them.

### 1. Standing boss check — PASS

`KatanaCombatController.UpdateDeathblowPrompt()` scans the generic `CombatRegistry.DeathblowTargets` (`Player/KatanaCombatController.cs:969-984`). Every boss below registers in `OnEnable`, unregisters in `OnDisable`, accepts a deathblow when broken and alive, and subscribes to `ParryResolver.OnParryResolved` for posture.

| Boss | Controller | Registration / parry | Deathblow |
|---|---|---|---|
| Lian, Mireille (Sector 1) | DuelistBossController | 116-123, 214 | 30, 355 |
| Kaede (Sector 1) | KaedeBossController | 86-93, 96 | 19, 280 |
| Iris, Noa in debug (Sector 2) | IrisBossController | 122-129, 132 | 20, 495 |
| Rhea (Sector 2) | RheaBossController | 128-135, 138 | 19, 571 |
| Astra, Vela (Sector 3) | ConductorBossController | 124-131, 1083 | 29, 1122 |
| Miyako (Sector 4) | MiyakoBossController | 133-140, 144, 525-540 | 19, 553-568 |
| Heptarch | HeptarchBossController | 171-178, 181 | 24, 737 |

- The only combat change is `CombatTypes.cs:87`: adding `new` to `ISector2Boss.ForcedBreak` silences a hiding warning without changing behavior. Nothing in `Bosses/`, `Flow/`, `Player/` or `Enemies/` changed.
- Miyako's final deathblow still records her defeat (`MiyakoBossController.cs:565`); `Sector4Flow.cs:31-43` starts the gear-tear; `Sector4LanternWardBootstrap.cs:177-186` opens the exit; the shaft bottom loads the final scene (`Sector4ShaftBottom`, `:400`).
- `Sector4Route.AfterSector3()` is unchanged: without Miyako picked, S3 → Sector 4 → shaft → Cradle; with Miyako picked, S3 → Cradle. Neither can currently get through Sector 3 because of blocker 1.
- `IrisVisual.cs:11`, `MiyakoVisual.cs:11`, `LianVisual.cs:11`: `UseModel` is a static bool defaulting to false, and nothing assigns true.

### 2. Re-review 28 blockers — all fixed

1. **Sector 3 squad seals — fixed.** `Sector3ApproachBootstrap.cs:293-300` now creates `SquadSeal` only for i = 1 and 3, the two side rails, on all three decks.
2. **Cleared Sector 4 locks on Retry — fixed.** `Sector4LanternWardBootstrap.cs:317-328` computes the barrier index first and deactivates both barriers before returning for a cleared squad. `BuildRoute()` creates all six barriers before `PlaceSquads()` (`:38-42`), so Pause → Restart Checkpoint, which reloads the scene (`PauseMenu.cs:236-243`), rebuilds them open. Death and fall Retry use `SquadTrigger.ResetIfUncleared()`, which leaves cleared squads open (`Enemies/SquadTrigger.cs:36-39`). All six S4 checkpoints are covered: S4_CP0, S4_C1, S4_C2, S4_CP1, S4_CP2, S4_CP3.
3. **Sector 3 lifts — fixed.** `Sector3ApproachBootstrap.cs:416-429` sets Transfer to 10 s (hold 2, travel 3) and L2/L3 to 7 s (hold 1.5, travel 2). `MovingDeck.cs:28-64` now returns to the top at the end of each cycle. Simulated at 60 Hz over three cycles: Transfer moves 12 m and L2/L3 move 8 m, with a maximum step of 0.100 m and no discontinuity at the cycle boundary.

### 3. Remaining blockers

1. **Sector 3 fall planes cut through the main route — hard soft-lock.** `Sector3ApproachBootstrap.cs:97-105` returns −28 for C1 and by default, and −44 for C2. `Update()` applies this every frame (`:74-82`), and `ThirdPersonPlayerController.cs:170-171` respawns the player when its center is below the plane.
   - After C1 (floor −16), the route reaches −28 at route 144 and −30 at route 160. S3_S2 is at −30, where the player's center is −29.1, below −28. The player respawns at C1.
   - After C2 (floor −32), S3-C lands at −46, S3_S3 is at −46, and the exit ramp reaches −48. The player respawns at C2.
   - Every fall respawn also deals 10% damage (`ThirdPersonPlayerController.cs:576-589`). C3 sets −60, but it comes after both sections. Avoiding the checkpoints doesn't help because the default is −28.
   - Both routes, with and without Miyako, are blocked. `45006d2` used C1 = −38 and C2 = −54; `acb34ec` replaced those values. **Fix:** restore −38 and −54.
2. **Sector 3 squads S3_S1, S3_S2 and S3_S3 can be skipped.** Each deck has a 1 m tall `s3_combat_pad_6x4x1` placed 2 m past the center (`Sector3ApproachBootstrap.cs:292`), so it ends only 3, 4 or 5 m before the exit. A double jump from this pad reaches 4.76 m of foot height, above the 4 m exit barrier (`:315-316`). The simulation landed on the exit ramp of all three decks without the squad being cleared, and on S3_S1 with no dash. On S3_S1 and S3_S3 some successful jumps never even triggered the squad. The two 2 m barricades at ±6 m lateral (`:290-291`) would also give 5.8 m, enough to clear the side rails.
3. **Sector 4 squads S4_S1, S4_S2 and S4_S3 can be skipped.** The kit is present, so `Sector4LanternWardBootstrap.cs:332-333` uses `s4_lock_barrier_4x5` rather than the full-width fallback. That collider is only 4 m wide (x −2 to 2), though it is 5.2 m tall; its frame extends to x ±2.75. The decks are 20, 22 and 22 m wide, and the rest of each end has only a 1 m curb. From x = 3.5 near the exit, a double jump over the curb followed by steering back to the exit lane lands on that lane on all three decks. No dash is needed.

The design lists all six squads as locked by entry and exit barriers until cleared (`docs/design/sector3-greybox-spec.md:134`; `docs/design/fifteen-minute-check.md:53-56`). Neither `RunCheckpoint` nor `BossGate` checks whether squads were cleared.

**Fixes:** raise the S3 barriers and side rails well above 5.8 m (8 m matches the S4 fallback), and add full-width side colliders to the S4 locks as children of each lock, or use the full-width boxes. Rotate each S3 trigger to its deck heading.

### 4. Squad barrier trace

**Sector 3 placement** (`Sector3ApproachBootstrap.cs:277-320`, `Enemies/SquadTrigger.cs:66-126`):

| Squad | Route / heading | Deck | Trigger | Trigger behavior |
|---|---|---|---|---|
| S3_S1 | 68–86 / 171.5° | 18 × 18 | center of deck, (18, 4, 2) | Nearly full width; starts 6.68 m inside the entry |
| S3_S2 | 166–186 / 292.6° | 20 × 20 | center, (20, 4, 2) | Runs mostly lengthwise; starts 0.38 m inside the entry; lateral offsets beyond about ±5 m never touch it |
| S3_S3 | 264–286 / 53.6° | 22 × 22 | center, (22, 4, 2) | Starts 1.55 m inside the entry; ±8 m and beyond never touch it |

- **Close and open:** for an uncleared squad, `SetBarriers()` opens the entry and closes the exit as soon as the scene is built (`SquadTrigger.cs:80-93`). The first player trigger closes both barriers immediately in `OnTriggerEnter` (`:116-126`); only the robot spawn waits 0.8 s. When every robot is dead, `SquadDirector.cs:145-153` records the clear, and `SquadTrigger.Update()` opens both barriers (`:95-106`). This common code serves all three squads.
- **Trigger orientation:** barriers are rotated to the deck heading (`Sector3ApproachBootstrap.cs:317-318`), but the trigger object is never rotated (`SquadTrigger.cs:66-78`). It stays aligned to world axes. The design also puts the trigger 2 m inside the entrance, whereas code puts it at the deck center. Triggering seals the player inside, and the only way out without skipping is to clear the squad, or to die or fall and retry.
- **Trigger height:** the volume spans −1 m to +3 m relative to the floor. A double jump whose feet rise above 3 m can pass over the trigger, but the exit is already closed, so avoiding the trigger alone does not skip the squad.
- **Jumping from the floor:** a floor double jump reaches 3.80 m with dash, below 4 m. Simulated floor jumps at the exit did not escape on any S3 deck. The barriers and side rails are on layer 0 with the default tag, so they are not wall-run surfaces (`ThirdPersonPlayerController.cs:478-484`; wall-run mask is layer 8).
- **Around the deck:** the side rails meet the entry and exit barriers at the corners, and there is no connecting bridge around a deck. S3_S3 has side platforms (`Sector3ApproachBootstrap.cs:218-228`) 15 m to the right of a line through the deck; they sit outside the 11 m side rail. My simulated jumps from the 2 m barricades did not reach an exit, but a player who gets over a side rail can fall. Fall respawn sends the player back to the checkpoint. The lower tiers beneath these decks are far enough down that the fall plane intervenes first.
- **Dash:** all dashes use `CharacterController.Move` (`ThirdPersonPlayerController.cs:547-549`), and each barrier is a default primitive cube with a solid `BoxCollider` (`GreyboxPlay.cs:88-95`). Collision layers all interact. A simulated dash into the closed S3 exit stopped with the player's center at 17.45 m, 0.35 m before the face at 17.80 m. Dash speed is 5 m / 0.18 s = 27.8 m/s, or 0.56 m per 0.02 s physics step, so the 2 m trigger is hard to tunnel through.
- **Timing:** the exit is closed before the player arrives, so no dash can beat the exit barrier. The only delay is the 0.8 s enemy spawn, which does not affect barriers.
- **Retry after clear:** death/fall Retry calls `ResetIfUncleared()`, which returns immediately for a cleared squad and leaves both barriers open (`SquadTrigger.cs:36-39`). Restart Checkpoint reloads the scene, and `Sector3ApproachBootstrap.cs:306-307` creates neither the trigger nor the barriers for a cleared squad. Clears persist in `RunState` until a new run (`RunState.cs:400-406`).
- **Retry mid-fight:** the player moves to the checkpoint, then each uncleared squad destroys its robots and director, unlatches, opens the entry and keeps the exit closed (`ThirdPersonPlayerController.cs:587, 596-599, 655-664`; `SquadTrigger.cs:36-64`). This also covers Retry during the 0.8 s pre-spawn delay. IDs have no overlapping prefixes (S3_S1/S2/S3). None of the S3 checkpoint positions lies inside an S3 trigger, so no squad re-latches on respawn. No Retry soft-lock found in S3.

**Sector 4 locks:** triggers are at entry + 2 m, size (width, 6, 3), world-axis aligned, which is correct because S4 runs along +Z (`Sector4LanternWardBootstrap.cs:302-308, 330`): S4_S1 z 20.5–23.5, S4_S2 z 68.5–71.5, S4_S3 z 102.5–105.5. They extend from 2 m below to 4 m above the floor. The same `SquadTrigger` logic closes the exit from the start, closes the entry on trigger and opens both on clear, and a dash cannot pass through the 5.2 m barrier itself. Jumps from the floor cannot clear 5.2 m. From the 1 m side curb of an incoming lane, the simulation also found paths over the entry trigger that land on the deck without starting the squad. Cleared locks now stay open after Retry and Restart Checkpoint (`:318-328`). Mid-fight Retry resets uncleared squads through the same shared code. No S4 checkpoint is inside a squad trigger.

### 5. Re-review 28 minors

- **`_dropping` — fixed.** `Sector4LanternWardBootstrap.cs:199-200` now resets the flag only when dropping and the player returns to z < 218. Normal drop puts the player at z = 222.
- **S3-B hint — added.** `Sector3ApproachBootstrap.cs:92-94` shows "Double jump, then dash." within 8 m of the middle of the route-110 takeoff. The player is about 3.13 m from that point at both the start and the edge of the takeoff, and 5.05 m at the bottom center of L2.
- **Lantern performance — fixed in the two reported loops.** Both now use cached renderers, change checks and `MaterialPropertyBlock` (`Sector4LanternWardBootstrap.cs:218-236, 371-390`). `WardLanternCleanse` looks up the player only if its cached reference is missing. Separate existing searches remain every frame in `Sector4LanternWardBootstrap.Update()` (`:166, 178`).
  - Minor visual issue: `DimLanterns()` caches `GetComponentInChildren<Renderer>()` (`:214`). The lantern post FBX contains `_COL`, `_LOD0` and `_LOD1`, and its importer sorts hierarchy by name, so this likely selects the hidden `_COL` renderer. It also updates only one renderer. Cache all visible renderers and skip COL.
  - Minor visual issue: `WardLanternCleanse._lit` starts false (`:363, 376`), and the material starts with nonzero emission (`M_S4_WardLantern_Chartreuse.mat`). The lantern therefore starts glowing until the first cursed state ends. The property block applies to every material slot on the renderer, including the kit atlas, which has its own emission. Both materials already enable `_EMISSION`, so removing `EnableKeyword` does not by itself remove the glow.
- **AI_DISCLOSURE — pass.** Crown Spire `76a0ba9` and wiring `acb34ec` (`AI_DISCLOSURE.md:3616`); Lian `f3568bc` and `9f1641c` (`:3620`); Iris `041cb41` (`:3680`); Miyako `607e8f9` (`:3735`). Each hash matches the corresponding commit.

### 6. Compile check — PASS

Roslyn C# 9 build against NuGet UnityEngine.Modules 2021.3.33 with the existing shims. The unmodified source reports only API mismatches with the old Unity reference assemblies: 20 in the game build and 21 in the Editor build (`FindObjectsByType` overloads, plus `EditorApplication.isPlaying`). A separate copy with only those calls adapted to the older API compiled with **0 errors and 0 warnings**, for both runtime and Editor including tests. Unity Editor itself was not run. The two removed unused audio fields have no remaining references.

### 7. Sector 3 simulation

`(local)`, results in `(local)`. Apex 2.20 m single and 3.80 m double. All intended crossings match Re-review 28: 4 m single jumps, 8 m double jumps, the 12 m S3-B double jump with dash (double jump alone still fails, as intended), the 22 m S3-C wall run, and the S4 8 m gap.

### 8. P0 animation batches 2 and 3 — PASS, with one correction

- Both commits add only assets and docs; no C# changed. `cc34398` adds `hero_mantle`, `hero_respawn`, `hero_strafe_l`, `hero_strafe_r`; `dfe121b` adds `hero_light_1`, `hero_light_2`, `hero_light_3`, `hero_heavy_rising`, `hero_quickdraw`, `hero_deathblow`. Each has an `.events.json` sidecar and valid JSON.
- **LFS:** `.gitattributes` requires LFS for FBX. All 10 FBXs are stored as valid LFS pointers, and each pointer's SHA-256 and size match the actual binary FBX. Across all of `Assets/`, 703 LFS-attributed files were checked; none is a raw binary or a mismatched pointer.
- **References:** no asset, scene, project setting or script references any of the 20 new asset GUIDs. The files are outside `Resources/`. The only name matches are `hero_strafe_l` and `hero_strafe_r` in the editor-only `LoopClips` list (`Assets/Editor/P0AnimationImportCheck.cs:35-37`), which does not wire them into the game.
- **P0 tool:** all 10 are directly in `Assets/_Game/Characters/Protagonist/Animations/` and match the case-sensitive lowercase `hero_` filter (`:63-67, 102-119`). All 10 have `clipAnimations: []`, Humanoid `animationType: 3`, their own avatar `avatarSetup: 1`, and `importAnimation: 1`. The read-only check will select them and report "clip settings not applied yet" (`:220-222`). Apply falls back to `defaultClipAnimations` (`:165-166`) and would then copy the hero avatar and sidecar events. Each FBX has one 30 fps animation.
- **Correction on katana bones:** the four batch 2 files have the same 67 bones as `protagonist_rigged.fbx`. All six batch 3 combat files have 69 bones, adding `Katana_Hand` and `Katana_Hip`, plus `Katana_Drawn`, `Katana_Hilt` and `Katana_Saya` meshes. The base protagonist rig still has no katana bones. This doesn't affect the current game because the clips are unreferenced, but the protagonist rig needs those bones before wiring.
- **Disclosure:** batch 3 is logged in `AI_DISCLOSURE.md:3777`. Batch 2 is credited in `docs/animation/SOURCES_AND_LICENSES.md:8-16` (Ajian Motion MIT and Quaternius CC0), but `cc34398` did not change `AI_DISCLOSURE.md`. Earlier entries mention Ajian Motion generally. Add a specific batch 2 entry before submission.

### 9. Assets and run estimate

- At `6a6057d`: **1,991 files, 408.02 MiB**. At `dfe121b`: **2,031 files, 421.52 MiB**, including .meta files and actual LFS content.
- The increase from Re-review 28 (1,929 files, 353.34 MiB) to `6a6057d` happened between `34c4984` and `607e8f9`; `607e8f9..6a6057d` added or removed no asset files. The two animation commits add 40 files.
- **0 missing metas, 0 orphan metas, 0 duplicate GUIDs, 0 asmdefs.**
- Run estimate unchanged and still untimed: Miyako picked ~28 min skilled / ~46.5 min first clear; Miyako not picked ~35 min skilled / ~58.5 min first clear. Skipping squads would shorten these.

## Re-review 30 (dfe121b..3374d76), Jan 1, 2027, 2:37 PM ET, static only

**Range:** `dfe121b..3374d76`, one commit, `3374d76c72c2900a77bcd9540a46fff655ac26c3`, committed Jan 1, 2027 at 2:32 PM ET. A fetch confirmed it is still the tip of `origin/claude-mode`. It changes two scripts, `AI_DISCLOSURE.md` and copies of the Re-review 29 docs. Line numbers are for `3374d76`; script paths are relative to `Assets/_Game/Scripts/` unless stated. Unity was not run.

**Verdict: NOT READY** for moving REX MODE from `45006d2` to `3374d76`. Stay on `45006d2` for the recorded run and the friend build. All of the previously reported jumps are fixed, the Sector 3 fall-plane soft-lock is gone, every boss passes, and the code compiles including the tests. One narrower way to skip the required Sector 4 squads remains at the outer corners of the new barriers.

### 1. Standing boss check — PASS

`Player/KatanaCombatController.cs:976` uses the generic `CombatRegistry.DeathblowTargets`, as do the combat checks at `572` and `664`. Every reachable boss registers with `CombatRegistry` and subscribes to `ParryResolver.OnParryResolved`, unregisters on disable, and accepts a deathblow when broken and alive (with the exposed-core conditions for Conductor and Heptarch).

| Boss | Controller | Registration and parry subscription | Deathblow available / received |
|---|---|---|---|
| Lian, Mireille (Sector 1) | DuelistBossController | 116-117 | 30, 355 |
| Kaede (Sector 1) | KaedeBossController | 86-87 | 19, 280 |
| Iris, Noa in debug (Sector 2) | IrisBossController | 122-123 | 20, 495 |
| Rhea (Sector 2) | RheaBossController | 128-129 | 19, 571 |
| Astra, Vela (Sector 3) | ConductorBossController | 124-125 | 29, 1122 |
| Miyako (Sector 4) | MiyakoBossController | 133-134 | 19, 553 |
| Heptarch | HeptarchBossController | 171-172 | 24, 737 |

Nothing in `Bosses/`, `Player/`, `Combat/`, `Enemies/` or `Flow/` changed in this range. With the Sector 3 fall planes restored, both routes through Sector 3 are traversable again.

**UseModel — PASS.** `Bosses/IrisVisual.cs:11`, `Bosses/MiyakoVisual.cs:11` and `Bosses/LianVisual.cs:11` declare static `UseModel` flags defaulting to false. Nothing assigns true.

### 2. Remaining blocker

**Sector 4 squads S4_S1, S4_S2 and S4_S3 can still be skipped around the outer ends of the exit barriers.** `Greybox/Sector4LanternWardBootstrap.cs:113-115` makes `S4_LockSpan` exactly as wide as the deck: 20 m or 22 m. The sides of these decks have only 1 m curbs. The player can jump outward past the side of the deck, cross the exit plane beyond the end of the barrier, then turn inward and dash to the 4 m exit lane.

- S4_S1: from the side curb at local x = 9.88, feet = 1, 1 m before the exit at z = 40, the simulated player crosses x = 10.8, beyond the barrier end at x = 10. After 1.50 s it lands on the exit lane at x = 0.49, z = 45.81. Another valid path starts on the deck floor itself, at 1.5 m before the exit.
- S4_S2 and S4_S3: a similar path from the side curb crosses at x = 11.85, beyond the barrier end at x = 11, and lands at x = 0.29 on the exit lane after 1.64 s.
- The follow-up search found 15 escapes on S4_S1 and 3 each on S4_S2 and S4_S3 from starting positions that do not overlap the barrier. The first S4_S1 example in the main results started inside the barrier and was discarded; the paths above do not depend on it.
- This is a deliberate, risky maneuver over open space. It does not block normal progression, and a player following the lane will not do it by accident. It remains a blocker under the same rule used in Re-review 29: no required squad may be skipped. Neither checkpoints nor the boss gate check squad clears. If REX MODE accepts this as an unlikely stunt, there is no other blocking issue.

**Fix:** add 6 m side walls along the Sector 4 squad decks, as in Sector 3, or extend the exit spans well beyond both deck edges. Parent any temporary walls to the exit barrier so they open on clearing and Retry. Keep access to the optional cache `s4_cache_o1` at (13, −47, 46), after S4_S1. In the same follow-up search, extending each exit span by 12 m on both sides reduced these escapes to zero on all three decks. That candidate was tested only in the simulation.

### 3. Re-review 29 blockers

1. **Fall planes — PASS.** `Greybox/Sector3ApproachBootstrap.cs:97-109`, applied at start and every frame (`:66`, `:81`). The check compares the player's center, 0.9 m above the feet, with the plane (`Player/ThirdPersonPlayerController.cs:170-171`).

| Sector 3 checkpoint | Fall plane | Lowest route floor before the next checkpoint |
|---|---|---|
| S3_Start / default | −28 | −16 |
| C1 | −38 | −32 (C2 deck); S3_S2 and route 160 are −30 |
| C2 | −54 | −48 (C3); S3_S3 is −46 |
| C3, S3_CP1, S3_GATE | −60 | −48 |

   Other sectors are unchanged. Sector 1 uses the player's z position: −16 before z 304, −18 before z 498 (floor −10), and −30 afterward (lowest floor −26) (`Greybox/Sector1SkybridgeBootstrap.cs:169-176`). Sector 2 also uses z: floors at 0 and −8, with fall planes at −6, −20 and −16 (`Greybox/Sector2FoundryBootstrap.cs:51-57`). Sector 4 is −62, below its −48 and −50 decks. The remaining scenes use −6 or −8 above floors near 0. No checkpoint's fall plane sits above its route.

2. **Sector 3 barriers and triggers — fixed for the tested paths.** Side seals (`Greybox/Sector3ApproachBootstrap.cs:296`) and entry and exit barriers (`:316-318`) span the full deck width, from the floor to 6 m. The trigger is now rotated to the deck heading (`:312`). The robot squad director is parented to that trigger (`Enemies/SquadTrigger.cs:131-133`), but robots spawn at their world positions (`Enemies/SquadDirector.cs:177`), so their spawn locations do not change.
   - Trigger coverage: S3_S1 at 171.5°, 18 m: 70/70 ground lines; S3_S2 at 292.6°, 20 m: 78/78; S3_S3 at 53.6°, 22 m: 86/86.
   - From the 1 m combat pad, a double jump reaches 4.76 m. From the 2 m barricades it reaches 5.80 m, still below 6 m. The dash is horizontal. On each of the three decks there were no bypasses from the floor (0/128), the pad (0/128), the barricades toward the exit (0/128) or over the side (0/96), or around the exit corners (0/192 and a further 0/216). A dash into a closed exit stopped in front of it.
   - The 6 m side seals do not intersect the sampled entry, deck or exit walking paths, the recorded 4 m and 8 m gap approaches, or any of the four S3-C wall-run trajectories. The closest wall-run sample was 9.99 m from a side seal.

3. **Sector 4 straight and curb routes — fixed; Retry — PASS.** All six locks get a 20 m or 22 m wide, 6 m tall `S4_LockSpan` solid box, parented with `SetParent(barrier.transform, true)`, which preserves its world position, rotation and scale (`Greybox/Sector4LanternWardBootstrap.cs:109-120`). Disabling only the renderer leaves the collider active.
   - The Re-review 29 jump over the curb beside the gate, and other attempts across the deck ends, no longer work: 0/192 on each of S4_S1, S4_S2 and S4_S3. The remaining escape is the outer-corner path in section 2.
   - **Clearing:** `Enemies/SquadTrigger.cs:95-106` deactivates both parent barriers, and their child spans go with them.
   - **After a clear:** death Retry (`Player/ThirdPersonPlayerController.cs:596-600`) and fall Retry (`:586-588`) call `ResetIfUncleared()`, which returns without changing cleared squads (`Enemies/SquadTrigger.cs:36-39`). Pause → Restart Checkpoint reloads the scene (`Flow/PauseMenu.cs:236-243`). `BuildRoute()` recreates the barriers and spans before `PlaceSquads()` (`Greybox/Sector4LanternWardBootstrap.cs:30-42`), and cleared squads deactivate both parent barriers (`:325-334`).
   - **Mid-fight:** death or fall Retry destroys the squad and resets it, opening the entry and closing the exit (`Enemies/SquadTrigger.cs:40-54`). Restart Checkpoint rebuilds an uncleared squad in the same state (`:80-83`).

### 4. Non-blocking notes

- The S3 triggers still span only −1 m to +3 m, so a double jump at its apex can pass over them. An S4 player can also jump from the incoming lane's 1 m curb over the S4 entry trigger (12/288 trials per deck). In both cases the exit remains closed, so these jumps do not by themselves skip the squad. Raising the triggers would still make the fights start more reliably.
- The optional S3-D side dive (`Greybox/Sector3ApproachBootstrap.cs:218-230`) is beside S3_S3 at lateral 15 m. The permanent right side seal still stands between the deck and that side platform. This already existed with the 4 m seal and does not affect the main route. If that side route is meant to be reachable, open the seal after the squad is cleared.
- The new S4 spans are invisible (`Greybox/Sector4LanternWardBootstrap.cs:116-118`), so the player gets no visual indication of the barrier beyond the central gate.
- The margin above the highest S3 obstacle is only 0.2 m: 5.80 m from a barricade against 6 m. Raising the barriers to 8 m would leave more room for collision tolerances.

### 5. Crown Spire simulation — PASS

`(local)`; results in `(local)`, with follow-up checks from `(local)` appended. Every intended crossing matches Re-review 29: 4 m single jumps, 8 m double jumps, the 12 m S3-B double jump plus dash, all four 22 m S3-C wall-run cases, and the S4 8 m gap. The S3-B double jump without a dash still fails, as intended. All three lifts remain continuous.

### 6. Disclosure and committed documentation — PASS

- `AI_DISCLOSURE.md:3791` adds "P0 hero animation batch 2 (2027-01-01)" for `hero_mantle`, `hero_strafe_l`, `hero_strafe_r` and `hero_respawn` from `cc34398`. It marks them as placeholders and records Blender 4.3.2, the source clips and frames, Ajian Motion MIT (Copyright (c) 2026 Ajian Motion contributors), Quaternius Universal Animation Library CC0 1.0, and zero Tripo and Meshy credits. This resolves the missing disclosure entry from Re-review 29.
- The same commit contains `docs/qa/unity-skeleton-review.md`, `docs/qa/smoke-test-first-open.md`, `docs/qa/first-recorded-run-steps.md`, `docs/qa/sim/run_s3_crown_spire_rr29.py` and `docs/qa/sim/results-rereview29.txt`. The smoke test, steps and both sim files match the local Re-review 29 copies exactly. The review differs from that local copy only by two paths rewritten to the repository locations.

### 7. Compile and Editor tests — PASS; NUnit issue is in the external harness

- The project has no `.asmdef` or `.asmref`, so there is no faulty test assembly definition. `Assets/_Game/Editor/Tests/CradleEntranceTests.cs` and `DeathblowPromptTests.cs` are in an `Editor` folder and compile into the predefined `Assembly-CSharp-Editor`, which is excluded from player builds.
- `Packages/manifest.json:40` requests `com.unity.test-framework` 1.9.0. `Packages/packages-lock.json:158-162` locks 1.9.0 and its dependency on `com.unity.ext.nunit`; `:36` resolves `com.unity.ext.nunit` 2.1.1. Packages did not change in this range.
- As recorded in Re-review 25, Unity's predefined Editor assembly automatically references the precompiled NUnit plugin. An external C# build has to add that reference itself, which explains why the coordinator's harness excluded the tests. Their harness logs were not provided, so this cannot be confirmed from their actual error.
- Unity's current manual documents a dedicated test assembly as the supported setup. Adding an Editor-only test `.asmdef` that references NUnit, Unity Test Runner and the game assembly would make this explicit, but the game would then also need an assembly definition. This is optional.
- My Roslyn C# 9 build against NuGet UnityEngine.Modules 2021.3.33 with NUnit 3.14.0 and the existing shims: unmodified runtime and Editor builds report only the same old-API mismatches as Re-review 29 (20 and 21: `FindObjectsByType` and `EditorApplication.isPlaying`). No NUnit error occurred. The compatibility copies of both runtime and Editor build with **0 errors and 0 warnings**. The compiled Editor assembly contains both test classes. The tests themselves were not executed, and Unity Editor was not run. Logs: `(local)`.

### 8. Asset integrity — PASS

This range adds or changes no files under `Assets/`. The full audit of `3374d76` matches `dfe121b`: **2,031 files, 421.52 MiB**, including .meta files and actual LFS content. **703** LFS-attributed assets, all valid. **0 missing metas, 0 orphan metas, 0 duplicate GUIDs, 0 invalid GUIDs.** The five new or updated QA documents are outside `Assets/` and do not need Unity .meta files. The run-time estimate is unchanged and still needs a timed recording.

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs.

## Re-review 31 (3374d76..4816ddd), Jan 1, 2027, 2:45 PM ET, static only

**Range:** `3374d76..4816ddd`, one commit, `4816dddbb4ae158925cdf156714b2ce9e249a379`, committed Jan 1, 2027 at 2:40 PM ET and confirmed as the tip of `origin/claude-mode`. The only game change is 20 added lines in `Assets/_Game/Scripts/Greybox/Sector4LanternWardBootstrap.cs`; the rest are copies of the Re-review 30 QA docs. Line numbers below are for `4816ddd`, relative to `Assets/_Game/Scripts/`.

**Verdict: READY** for moving REX MODE from `45006d2` to `4816ddd`, on static review only. The Re-review 30 blocker is fixed, and no new blocker was found. Confirm a clean Console on the first Editor open.

### 1. Standing boss check — PASS

No changes to bosses, player combat, enemies or flow. `Player/KatanaCombatController.cs:572, 664, 976` still uses the generic `CombatRegistry.DeathblowTargets`. Lian and Mireille (Duelist), Kaede, Iris and Noa (Iris), Rhea, Astra and Vela (Conductor), Miyako, and Heptarch all still register as deathblow targets and subscribe to `ParryResolver.OnParryResolved`. `UseModel` remains false for `Bosses/IrisVisual.cs:11`, `Bosses/MiyakoVisual.cs:11` and `Bosses/LianVisual.cs:11`.

### 2. Sector 4 side walls — fixed

`Greybox/Sector4LanternWardBootstrap.cs:62, 70, 75, 125-140` adds two invisible solid boxes to each squad deck, parented to that deck's exit lock with world position, rotation and scale preserved.

| Deck | Wall centers and extent along x | z extent | Floor to top |
|---|---|---|---|
| S4_S1 | ±10.00 to ±10.40 | 19.60–40.40 | −48 to −42 |
| S4_S2 | ±11.00 to ±11.40 | 67.60–90.40 | −50 to −44 |
| S4_S3 | ±11.00 to ±11.40 | 101.60–124.40 | −50 to −44 |

- **No gaps:** each wall's inner face meets the end of the 20 m or 22 m lock span at the deck edge. The locks are 0.4 m thick, ±0.2 m around each end, and the side walls extend from 0.4 m before the entry to 0.4 m after the exit. All 12 joints touch along the full 0.4 m lock thickness and the full 6 m height.
- **Height:** 6 m, which is 1.24 m above the 4.76 m double jump from the 1 m curb. The walls are created by `GreyboxPlay.Box` and are not put on layer 8 or tagged `WallRunnable`, so they cannot be wall-run.
- **Corner simulation:** `(local)` reuses the edge search called by `rr30_followup.py`. On the old geometry it reproduces 15 escapes from valid starts on S4_S1 and 3 each on S4_S2 and S4_S3. With the new walls, all three decks have **0 escapes**. An additional 1,996 trials jumped from both sides at the entry corners, middle sides and exit corners, and from the incoming lane, before and after triggering. None reached the exit lane or the S4-O1 cache. The remaining skipped starts were positions outside the incoming lane next to a closed entry lock.

### 3. Intended paths and initial state — PASS

- The walls are active before the trigger because they are children of the exit lock, which an uncleared squad keeps closed from scene construction (`Enemies/SquadTrigger.cs:80-87`).
- The incoming lanes are 4 m wide (x −2 to 2); the walls begin at x ±10 or ±11. The player can walk in from the lane and, before triggering, walk back out through the open entry. Sampled entry, deck and backtracking paths had no intersections with the side walls.
- After triggering, the entry and exit lock and both side walls enclose the player until the squad is cleared, as intended. Death or another valid reset returns the player to the checkpoint.
- **S4-O1:** the cache spans x 11–15, z 44–48, at y −47, 3.6 m beyond the end of the S4_S1 side walls. The intended access is a double jump from the S4-C1 lane (`docs/design/sector4-miyako-stretch-spec.md:158`). The sampled path to the cache is clear; 8 of 12 simulated jumps reached it.
- **S4 C1 crossing and shaft:** the central crossing from z 52 to 60 and the shaft at z 222 are clear of the walls. The S4 C1 double-jump crossing still lands.
- Non-blocking: the walls are invisible, and the inner face of each wall now limits how close to the outer edge the player can stand on the 0.25 m side curb.
- Non-blocking fallback case: if the kit had no exit lock, the walls would have no parent (`:130-135`). The normal kit provides all six exit locks, and `BuildRoute()` creates them before the walls.

### 4. Clear, Retry and Restart Checkpoint — PASS

- **Clear:** `Enemies/SquadTrigger.cs:95-106` deactivates the entry and exit parents, which also deactivates both side walls and the exit span.
- **After a clear:** death Retry and fall Retry (`Player/ThirdPersonPlayerController.cs:586-600`) leave cleared squads unchanged (`Enemies/SquadTrigger.cs:36-39>). Pause → Restart Checkpoint reloads the scene (`Flow/PauseMenu.cs:236-243>). `PlaceSquad()` then deactivates both locks, including their child walls, for every cleared squad before returning (`Greybox/Sector4LanternWardBootstrap.cs:345-354`). This runs during `Awake()`, before the first rendered frame.
- **Mid-fight:** death or fall Retry destroys the robots and director, unlatches the trigger, opens the entry and keeps the exit and its side walls closed (`Enemies/SquadTrigger.cs:40-63`). Restart Checkpoint rebuilds the same initial state for an uncleared squad.

### 5. Compile and assets — PASS

- Roslyn C# 9 offline build: the unmodified runtime and Editor builds report only the same 20 and 21 mismatches with the older Unity 2021 reference assemblies. Compatibility builds of runtime and Editor, including `CradleEntranceTests` and `DeathblowPromptTests`, have **0 errors and 0 warnings**. Logs: `(local)`.
- No asset, package or disclosure changes. The asset audit from Re-review 30 still applies: 2,031 files, 421.52 MiB, valid LFS, no missing metas and no duplicate GUIDs.
- Previous non-blocking notes remain, including the invisible Sector 4 barriers and the optional S3-D side access.

Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs.

---

## Correction to Re-review 31 (written Jan 1, 2027, 3:40 PM EST)

Re-review 31 cleared `4816ddd` as READY. **That verdict was wrong and is withdrawn. `4816ddd` is NOT READY.**

- The Designer found the blocker and I confirmed it statically. `Assets/_Game/Scripts/Enemies/SquadTrigger.cs`: `BuildS4MvpS1/S2/S3` (about :250-293) pass `origin.y` as the `y` argument to `Slot()`. `Slot()` (about :356) computes `origin + new Vector3(x, y, z)`, so the height is added twice. All 18 S4 robots spawn about 47–49 m below their decks, the squads can never be cleared, and the locked exits block every route to Miyako.
- `4816ddd` has 18 affected slots. `45006d2` has 0, and S4 is masked there, so it isn't affected.
- Why it was missed: rr27–rr31 traced the barrier, trigger and Retry logic, but never checked the final world-space spawn positions against the deck heights.
- **New standing check, starting now:** for every squad in every sector, compute each slot's final world position and confirm it sits on its deck surface, within 0–1.5 m above it, and inside the deck bounds.
- The cleared build goes back to `45006d2` until rr32.


---

## Re-review 32 (written Jan 1, 2027, 4:05 PM EST)

Static review only. Unity was not run. Nothing was committed or pushed. Nothing was run on REX MODE's PCs.

Scope: main `686cd99` (`91db99d..686cd99`) gates the friend alpha. claude-mode moved during the review from `e0fef87` to `f3eea4b`. Part B covers `686cd99..f3eea4b`, including the later animation, audio, idle and Glaive_Salute commits.

### Verdicts

- **main `686cd99`: NOT READY** as the friend alpha and recorded-run build. Stay on `45006d2`.
- **claude-mode `f3eea4b` (and `e0fef87`): NOT READY.** It carries the same Sector 3 arena exit.

### Blocker

After the Sector 3 gear-tear, the route no longer loads the next scene. `Flow/Sector3Flow.cs:42` passes `""`. `Greybox/Sector3ArenaBootstrap.cs:41-55` loads the next scene only when the boss is dead and `player.x >= 36`.

The arena floor halves end at x = 24 (`s3_arena_floor_half_48m` collision x 0..24, and the 180° copy covers the other half). `s3_exit_bridge_4x8` exists but no bootstrap places it. The post-boss printer is at (32, 0, 4) (`Sector3ArenaBootstrap.cs:72-73`), over the void, so it cannot be walked to.

`sim/rr32_s3_exit.py` / `sim/results-rr32-s3-exit.txt`: running off the edge reaches x 29.35 before the fall plane (center y < -8). A double jump without a dash tops out at x 35.85 and misses. A jump plus air dash can reach x 36.01 before falling, so the exit is not strictly impossible, but it requires leaping off the arena into the void, and the printer the change was meant to expose is unreachable on foot. Both the Miyako route and the picked-Miyako route leave through this exit.

### Claimed main fixes

- **S4 spawn fix: PASS.** `Enemies/SquadTrigger.cs:250-293` no longer passes `origin.y` into `Slot()`. Default `y = 0.9`.
- **Miyako Retry grounding: PASS.** `Bosses/MiyakoBossController.cs:97` sets `transform.position = _arenaCenter`, which is (0, -49.1, 182), 0.9 m above the -50 floor. The old `+0.9` is gone.
- **S4-S1 bonus 0: PASS.** `Greybox/Sector4LanternWardBootstrap.cs:347` passes 0. `Enemies/SquadDirector.cs:151` now awards `ClearBonusXp` directly instead of treating 0 as 10. Other directors still set their own bonuses; the field default remains 10 (`SquadDirector.cs:19`, `SquadTrigger.cs:28`).
- **Lanterns: PASS.** Posts at (±14, -50, 182) (`Sector4LanternWardBootstrap.cs:113-114`). Trigger radius 2 (`:201-202`). Cleanse requires a dash and horizontal distance ≤ 2, then an 8 s cooldown (`:446-456`). `_readyAt` is per lantern (`:401`).
- **8-rival kidnapping: PASS.** `Flow/FlowScene.cs:287` says "The other eight surround". `PairingLoungeBootstrap.cs:21,286-288` uses 8 rivals. There are 9 girl assets.
- **Heal-cap reset: PASS on death Retry.** `Player/KatanaCombatController.cs:1214-1218` clears the lantern heal state. `ThirdPersonPlayerController.cs:605` calls `ResetForRetry` before the boss-specific returns, so Heptarch Retry is included. Fall `Respawn` (`:576-588`) does not call it. Non-blocking.
- **Heal threshold: PASS.** The cursed && HP < 85% branch is removed from Miyako `ChooseMove`. Heal lines stay 0.60, or 0.40 in phase 3.
- **S4 cache XP: PASS with a note.** `s4_cache_o1` at (13, -47, 46) gets `ScrapPickup` `s4_o1`, amount 30 (`Sector4LanternWardBootstrap.cs:66-75`). The root has no collider in the FBX (COL is a separate mesh), so the added root collider is a trigger and the child COL mesh stays solid. Not confirmed in the Editor.
- **S3 gear-tear through the printer: FAIL.** See the blocker. Staying in the arena is intentional, but the exit and printer are past the floor edge.

### AddXp

`Flow/RunState.cs:364-373`: XP is added even at level 10, then the function returns if `Level >= 10`. The loop is `while (Level < 10 && Xp >= LevelXp[Level + 1])`. `LevelXp` has indices 0..10, so `Level + 1` stays in range. Level cannot exceed 10. Stats use `Level` (`PlayerVitals.cs:37`), not the XP counter, so stats do not grow past the cap. The counter itself now keeps rising past 840 instead of freezing. That matches the GDD note that further scrap still triggers intake but grants no additional level.

`sim/rr32_xp.py`, `sim/results-rr32-xp.txt`:

| Route | XP | Level |
|---|---:|---:|
| Miyako picked, no optional caches | 842 | 10 |
| Miyako picked, optional caches | 937 | 10 |
| With S4, no optional caches | 1,129 | 10 |
| With S4, all optional caches including S4-O1 | 1,254 | 10 |
| Old S4-S1 fallback (+10) | 1,139 | 10 |

With S4, level 9 arrives at S4 squad 2 (828) and level 10 at S4 squad 3 (894). Without S4, level 9 arrives at final squad 1 (781) and level 10 at final squad 2 (842). These match the GDD.

### Standing check 2 — spawn heights

`sim/spawn_height_check_rr32.py`. Results: `sim/results-spawn-height-rr32-main.txt` and `sim/results-spawn-height-rr32-claude.txt` (same slots).

81 placed slots: S1 10, S2 13, S3 18, S4 18, Final 12, greybox 10. None spawn tens of meters off. All are inside the deck bounds used by the check.

- Default slots: center 0.90 m above the floor, feet 0.10 m into the floor. Counted as pass under a -0.15 m tolerance. Minor embed.
- S1 S2 gunner with y = 1: feet on the floor.
- S4: origin is already 0.9 m above the deck, and `Slot()` adds 0.9, so the center is 1.80 m above the deck and the feet are 0.80 m above the deck. Feet are within 0–1.5 m. The robots stay on the deck and can be fought. Minor float, not the old 47 m drop.
- `BuildS3MvpS4` is defined and not placed.

Pre-existing obstacle overlaps, not introduced by `686cd99` (`sim/rr32_s3_obstacles.py`): `S3_S3_Striker_D` is inside a barricade; `S3_S1_Striker_A` and `S3_S3_Striker_A` stand on 1 m combat pads. Robots hold spawn height. Noted, not treated as a new blocker.

### Standing check 1 — bosses

Conductor, Duelist, Heptarch, Iris, Kaede, Miyako and Rhea still register with `CombatRegistry` and subscribe to `ParryResolver.OnParryResolved`. Each `CanReceiveDeathblow` still requires broken and alive. Deathblow selection still reads `CombatRegistry.DeathblowTargets`. PASS.

### Other main checks

- Retry and Restart Checkpoint: scene reload and squad reset logic are unchanged except Miyako's Retry position and the lantern heal reset. S3 checkpoints remain S3_Start, C1, C2, C3, S3_CP1, S3_GATE and S3_ARENA. S4 checkpoints remain S4_CP0, S4_C1, S4_C2, S4_CP1, S4_CP2 and S4_CP3. Restart Checkpoint still reloads the scene (`PauseMenu.cs:236-243`).
- S3 seals, lifts and fall planes are unchanged in this range. Fall planes remain -28 default, C1 -38, C2 -54, C3/S3_CP1/S3_GATE -60 (`Sector3ApproachBootstrap.cs:97-108`).
- S4 walls and locks are unchanged except the cache collider note.
- Compile: compatibility runtime and Editor builds, including `CradleEntranceTests` and `DeathblowPromptTests`, succeeded with 0 errors and 0 warnings for main and for claude-mode `e0fef87`. The unmodified builds still fail only on older Unity 2021 reference APIs, plus the hero validator's `AnimationMode` / `LoadAssetAtPath` shims. Logs: `(local)` and `rr32-compile-claude/`. No scripts changed after `e0fef87`.
- Assets `91db99d..686cd99`: 10 script blobs match, no duplicate GUIDs. `sim/results-rr32-assets-main.txt`.

### Part B — claude-mode through `f3eea4b`

- **6466d10 merge:** parents `6c0b4da` and `686cd99`. No conflict markers. Main gameplay fixes are present. Katana Retry sheathe survived: `KatanaVisibility`, `SheatheKatanaVisibility`, and the `ResetForRetry` call. Combat take names remain `takeName: Scene`.
- **8b71530:** docs only.
- **f9740bd:** three arsenal PNGs, LFS hashes match, real PNGs. Disclosure dated 2027-01-01, placeholders.
- **78bf852:** Striker teal blade cube, collider disabled. Red telegraph uses #E0402F.
- **71d5aaa arsenal step 2:** rifle beam is added only when `RifleEnabled()` sees Sector 2, Sector 3, Sector 3 arena, Sector 4 or Final (`EnemyContentFactory.cs`). Beam startup is 72 frames, lock 30 frames, red and unparryable. Lateral hit width 0.6 m, so a sideways dash can leave the lane. Sight is a `LineRenderer`. One raycast per sight/hit update. `FindObjectsByType<SquadDirector>` runs when ranged/red activity is queried, which allocates. Ranged and red tokens are scene-wide; the normal cap stays `min(2, maxAttackers)` per director. Red ownership follows the current move, so it lasts through beam recovery. Sector 1 does not get the beam, but the Gunner attack gate changed from 3–20 m to 2–20 m (`SquadRobot.cs:331`), and the new ranged-token limit also applies to Sector 1 shots. Not a soft-lock. Step 2 does not implement the later arsenal steps.
- **e0fef87:** adds `docs/design/robot-arsenal-spec.md`.
- Later commits e6eb0c0, 8438472, 6788313, 556f613 and d78093a add Miyako art, audio set 23, material passes and style boards. No `*.cs` changes after `e0fef87`. Sampled S3 collision bounds are unchanged. S1 pad collision bounds are unchanged; only LOD vertex counts changed.

### 71fb5d9 — 44 animation FBXs

Compared with `d78093a`. All 44 LFS pointers resolve and match the stored objects. No `.meta` or `.events.json` changed. Where the meta has `takeName`, it is `Scene`. Clip frame ranges, fps (30) and bone names/parents are unchanged. No event time is past the clip end. The action name is `Armature|Scene`.

None of the 44 clip GUIDs is referenced by an Animator controller, prefab, scene or asset. The live protagonist controller uses the idle FBX `c44c80a3d1a54422b4c5f796547c9e85`. Results: `sim/results-rr32-anim-lfs.txt`, `sim/results-rr32-anim-audit.txt`, `sim/results-rr32-anim-refs.txt`.

### 5ef3702 — arsenal SFX

34 WAVs. LFS hashes match. Metas exist and GUIDs are unique. Import: `loadType: 0` (decompress on load), `compressionFormat: 1` (Vorbis), mono, 48 kHz, 0.07–2.00 s. Sane for short SFX. No asset or script references the GUIDs or clip names. Source size 2.93 MiB. Disclosure dated 2027-01-01 says 34 procedural sounds, no third-party samples or voices. `sim/results-rr32-arsenal-sfx.txt`.

### 6ffb49a — live idle

`protagonist_rigged_idle_hairslot.fbx` GUID `c44c80a3d1a54422b4c5f796547c9e85` and the meta are unchanged. `takeName: Scene`, first frame 1, last frame 423, `loopTime: 1`, meta `events: []`. Parsed action `Armature|Scene` runs from frame 1 to 423 at 24 fps, same as the previous file. The new file has 69 bones, identical in name and parent to `protagonist_rigged_hairslot.fbx`. The previous idle had 67; the two added bones are `Katana_Hand` under `Right_Hand` and `Katana_Hip` under `Hips`.

`Katana_Hand` and `Katana_Hip` scale stays 1 on all 423 frames. Drawn-blade visibility is still `KatanaVisibility`, which enables or disables the `Katana_Drawn` and `Katana_Hilt` renderers.

Foot drift, FK from the imported bones: new idle Left_Foot drift 0.00001 m, Right_Foot 0.00021 m, toe ends under 0.01 m. Previous idle drifted 0.047–0.076 m from frame 1. `sim/results-rr32-idle-audit.txt`, `sim/results-rr32-idle-feet.txt`.

Editor or Play Mode still needs to confirm the Humanoid avatar import, idle looping, sheath visibility, and visible foot slide. A headless Actions build can only show import warnings.

### f3eea4b — Glaive_Salute

Eight Lian and Iris model FBXs. GUIDs unchanged. The only meta change is `extraExposedTransformPaths`, set to `Armature/Hips/Spine/Chest/UpperChest/Right_Shoulder/Right_UpperArm/Right_LowerArm/Right_Hand/Glaive_Salute`. That string matches the parsed bone path in all eight files. Each file adds only `Glaive_Salute` under `Right_Hand` (67 → 68 bones).

`girl_shared_intro_salute` and `lian_intro_salute` contain `Glaive_Salute` location, rotation and scale curves. Both metas are Humanoid (`animationType: 3`) with `clipAnimations: []` and no transform mask. Humanoid import drops non-human bone curves unless a mask includes them, so the salute will not animate `Glaive_Salute` as currently imported. The TODO doc says the same.

Lian's embedded `Glaive` mesh is weighted only to `Hips`, so it will not follow the hand.

Not live: `LianVisual.UseModel` and `IrisVisual.UseModel` default false and are never assigned true. `Resources.Load` asks for `Lian/Lian_Outfit` and `Iris/Iris_Outfit`, and those prefabs are not in Resources.

Editor check still needed if the models are enabled: avatar import, exposed path, and whether a mask later keeps the salute curves. `sim/results-rr32-glaive.txt`.

Asset audit `686cd99..f3eea4b`: `sim/results-rr32-assets-claude-head.txt`, failures 0.

## Re-review 33

*Jan 1, 2027, 4:17 PM EST. Static review only. Unity was not run. Nothing was committed or pushed, and nothing was run on REX MODE's PCs.*

Fetched the remotes. origin/main is ab4bf66. The requested claude-mode tip is 3e4b81c. After the fetch, origin/claude-mode had moved on to 795187d (5e8f530 GDD and docs, then 795187d Sector 2 and Sector 3 Synthwave atlas retrofits). Those two later commits are outside the requested 3e4b81c review and were not given a verdict.

### Standing checks

1. Bosses. Conductor, Duelist, Heptarch, Iris, Kaede, Miyako and Rhea still register, subscribe to parry, and gate CanReceiveDeathblow on broken and alive. sim/results-rr33-boss-main.txt.
2. Spawn height. 81 squad slots, 0 failures, on both main ab4bf66 and claude-mode 3e4b81c. sim/results-spawn-height-rr33-main.txt, sim/results-spawn-height-rr33-claude.txt.

### Part A — main ab4bf66 (686cd99..ab4bf66): READY

Only Assets/_Game/Scripts/Greybox/Sector3ArenaBootstrap.cs changed, +21 lines. Asset audit failures 0, duplicate GUIDs 0. Compatibility runtime and Editor compiles: 0 errors.

Exit geometry, world space:

- Two s3_exit_bridge_4x8 pieces at (24,0,0) and (32,0,0), yaw 90. The collision mesh span is 8 m from the entry pivot along Unity +Z, and yaw 90 turns that onto +X, so the spans are x 24..32 and x 32..40.
- Invisible S3_ExitBridgeDeck, center (32,-0.25,0), size (16,0.5,4): x 24..40, top y 0, z -2..2.
- Printer pad center (32,-0.25,3), size (6,0.5,6): x 29..35, top y 0, z 0..6.
- Arena floor collision reaches x 24, top y 0. The seam at x 24 and the seam at x 32 are flush. No vertical step, so step offset 0.35 is not needed. No horizontal gap.
- Rails are in the bridge collision mesh: outer +/-2, inner +/-1.75, height 1.0 m, full span. Walkable width between the inner faces is 3.5 m. Step offset 0.35 cannot climb a 1.0 m rail. The south rail outer face is z -2, the deck edge.
- Printer station box at (32,0,4), footprint 4x4, occupies x 30..34, z 2..6. It does not block the bridge lane.
- Standing spot (32,0.9,2). Interaction is horizontal distance <= 2 m (PrinterStation.cs:96). From the bridge centerline at x 32 the distance is 2.0 m, so the printer is interactable from the bridge. The north rail stops a walk onto the pad; a jump clears the 1.0 m rail.
- Fall respawn is y -8 (Sector3ArenaBootstrap.cs:31), below the deck bottom y -0.5.
- Exit trigger player.x >= 36 returns early while the boss is alive or the gear-tear is playing (Sector3ArenaBootstrap.cs:48-55).

Walking and jumping sim, rerun of the rr32 exit check: walk east on the centerline and at z +/-1.4 reaches x 36.02 grounded at y 0.90. Jump near the old edge also reaches x 36.02 grounded. Printer approach ends at (32.83, 0.90, 1.65), 0.90 m from the standing spot. The side-fall case in that sim omitted the rail colliders, so it is not a fall through a missing floor. sim/results-rr33-s3-exit.txt, sim/results-rr33-s3-exit-geom.txt.

Routes: if Sector 4 is enabled, Sector4Route.AfterSector3 loads Sector 4; otherwise it loads the finale. Picking Miyako (G9) sets Sector4Enabled false (RunState.cs:137), so that route goes from the Sector 3 exit to the finale. Sector 4 opens its exit only after Miyako is dead and her gear-tear has been seen, then the shaft bottom loads the finale. The new deck continues to x 40, past the trigger.

Retry and Restart Checkpoint after the gear-tear: a fall that leaves the player alive returns to the arena spawn and does not reset the Conductor. Death Retry calls ConductorBossController.RetryEncounter (ThirdPersonPlayerController.cs:623), which restores the boss to full HP and phase 1 (ConductorBossController.cs:181-195). Restart Checkpoint reloads the arena scene (PauseMenu.cs:236-242), and the Conductor spawns alive again. Neither is a softlock: the player can defeat the boss again and cross the bridge. It is a refight, not a preserved post-boss state.

Verdict: main ab4bf66 is READY on static review for the friend-alpha candidate. A played check of the bridge, the printer prompt, and both exits is still needed.

### Part B — claude-mode 3e4b81c: READY

- Merge 1c709b4 brings in ab4bf66. Sector3ArenaBootstrap.cs is identical to main. No conflict markers.
- 2a9292a adds docs/design/camera-spec.md only.
- 41b24e1 exploration camera and lock-on:
  - Collision: Physics.SphereCast from the pivot toward the desired camera, radius 0.25, mask ~0, triggers ignored (ThirdPersonCameraRig.cs:439). Ignored hits: the player, squad robots, and ICombatTarget (:461-470). Pull-in is immediate; ease-out waits 0.1 s and returns over 0.35 s (:448-457). Legacy returns before ApplyCollision (:259-265), so the legacy rig still has no wall pull-in.
  - The spec asks for a second cast along the shoulder offset. The implemented cast follows the combined pivot-to-camera vector, which includes the shoulder. One cast, not two.
  - If the closest hit is an ignored enemy, a wall behind that enemy is not seen on that frame. Not treated as a blocker.
  - Lock-on candidates include Duelist, Kaede, Iris and Rhea through the Sector 2 registry, Conductor, Miyako, and Heptarch. Miyako is included (:549-554).
  - Release distance is measured from the boss root (:239-247). Sector values: Lian 25, Sector 2 30, Conductor 52, Miyako 40, Heptarch 44. Iris and Rhea return 30.
  - Iris intro ends at 6 s (IrisBossController.cs:167).
  - Legacy toggle is the pause Settings button Camera: Legacy / Camera: New (PauseMenu.cs:142, :190). It writes PlayerPrefs settings.cameraLegacy. Corridor toggle is beside it.
  - Per-frame allocations: FindObjectsByType runs when lock-on is pressed, not every frame. Shoulder offset assignments are structs.
  - Parry readability: the new base distance is 3.3 m versus legacy 4.5 m, and collision can pull closer. The spec requires white and red telegraphs to stay visible. This cannot be confirmed without play. Not a static blocker.
- 98399e4 salute mask: GlaiveSaluteMask lists .../Right_Hand/Glaive_Salute. Both girl_shared_intro_salute.fbx.meta and lian_intro_salute.fbx.meta use maskType 1 and that mask GUID d4f7b1e5320a4c9d1e6f8a0b2c435261, and each clip transformMask lists the same Glaive_Salute path. Both FBXs contain Glaive_Salute. Humanoid import (animationType 3). The models are still not live unless the visual model flag is enabled.
- 3e4b81c Synthwave: the five overwritten S1 atlas .meta files are unchanged, so GUIDs are kept. Material still references albedo 369b3bb4, emission 00690082, and metallic-smoothness f9fc7b29. Emission color 1.8 to 1.2. S1 atlases stay 1024x768. LFS sizes before to after: albedo 19674 to 15167, emission 3131 to 4587, metallic 2423 to 1865, metallic-smoothness 10252 to 7258, roughness 6032 to 3729. Net -8906 bytes. Shared textures total 135769 bytes. New textures: default type, sRGB, compression 1, max 2048. T_Synthwave_Skybox_1024.png is 2048x1024 and T_Synthwave_Skybox_512.png is 1024x512. Disclosure entries are dated 2027-01-01 and say procedural, no generative image models. The skybox TODO says the scene does not reference these textures yet, and no material or scene references T_Synthwave or M_Synthwave, so the TODO does not leave a missing reference.

Compatibility runtime and Editor compiles for claude-mode 3e4b81c: 0 errors. Asset audit failures 0.

Verdict: claude-mode 3e4b81c is READY on static review. Later tip 795187d is not included.

### Part C — picked-Miyako run time

Static estimate only. sim/rr33_timing.py, sim/results-rr33-timing.txt.

Assumptions: run 8.0 m/s, sprint 10.5 m/s; skilled average 7.2 m/s, first-clear average 4.8 m/s. Travel about 1456 m. Squad HP 2030 including the tutorial Striker. MVP boss HP 3200: Lian 600, Iris 560, Astra 960, Heptarch 1080. Scripted intros and transitions from the boss timers, gear-tears 2.5 s each, opening 27 s, ending and credits 30 s. Home-base visits use the designer's +1.5 min skilled / +2.6 min first-timer, including the final-approach visit. Death allowance: 20 s skilled, eight retries of 28 s on a first clear.

| Estimate | Skilled | First clear |
|---|---:|---:|
| Continuous DPS lower bound, with home visits | 15.08 min | 27.69 min |
| Uptime-adjusted, with home visits | 24.08 min | 55.92 min |
| Designer, with final-approach visit | 30.13 min | 48.9 min |

Uptime-adjusted means damage is not continuous: skilled robot uptime 0.70 and boss uptime 0.32; first-clear robot 0.45 and boss 0.22. Those fractions are assumptions, not measurements.

The uptime-adjusted skilled estimate is 6.05 min under the designer's 30.13 min. The continuous-DPS figure is a lower bound, not a prediction. The uptime-adjusted first clear is 7.02 min over the designer's 48.9 min.

A real timed playthrough by REX MODE is still needed as proof. This static estimate is not that proof.

## Re-review 33b

*Jan 1, 2027, 4:22 PM EST. Static review only. claude-mode 3e4b81c..7d90599 (5e8f530, 795187d, 7d90599). Nothing committed or pushed; nothing run on REX MODE's PCs.*

**Standing checks:** all 7 bosses still register and subscribe to parries, and deathblows still require broken and alive. The boss, combat and enemy code did not change. Spawn height: 81 slots, 0 failures, identical to rr33. `sim/results-rr33b-boss-claude.txt`, `sim/results-spawn-height-rr33b-claude.txt`.

**Verdict: claude-mode 7d90599 is READY on static review.** No blockers.

### 795187d — S2 and S3 Synthwave atlases

- Existing texture and material GUIDs are unchanged. New S3 metallic-smoothness GUID `2272a0edadc6434ab66a61618b8f8ca6` is unique; no duplicate GUIDs in Assets.
- Both materials have `_EMISSION` and `_METALLICSPECGLOSSMAP`. S3 previously used S2's metallic-smoothness map (`0fe3c6c9…`) and now uses its own. Emission on both is 1.8 → 1.2.
- The report that there are no embedded-material remaps is incorrect: all 50 Sector 2 Foundry and all 50 Sector 3 Crown Spire FBXs remap `M_S2_KitAtlas` / `M_S3_KitAtlas` to those materials (for example `Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_exit_bridge_4x8.fbx.meta:6-11`).
- Packed metallic-smoothness maps actually used by both materials are linear (`sRGBTexture: 0`). The unused standalone S3 `s3_kit_atlas_metallic.png` and `s3_kit_atlas_roughness.png` are still sRGB (`:10`); this predates the commit and no material references them. Non-blocking.
- All atlases are 1024×512, Default type, max 2048, compressed. S2 went from 36,108 to 29,553 bytes; S3 from 20,021 to 24,780 bytes. Total 56,129 → 54,333 bytes (−1,796). Disclosure entries for S2, S3 and home-base step 1 are dated 2027-01-01.

### 7d90599 — home-base step 1

- Wallet: `RunState.AddXp` credits `ScrapWallet` and `ScrapEarned` only for positive amounts, before the level-cap return (`Flow/RunState.cs:390-405`). XP and level thresholds are unchanged. rr32 totals remain 842 picked Miyako / 937 with optional caches, and 1,129 with S4 / 1,254 with all caches.
- Retry and Restart Checkpoint keep wallet, spent wallet, owned abilities and ability levels. BeginRun and ClearRun reset them (`:169`, `:206`, `:540`). Debug squad-clear hint still shows legacy Scrap (`Enemies/SquadDirector.cs:189`); minor.
- No double credit: robot and boss scrap use `_creditedSlots`, caches use `_collectedCaches`, and cleared squads are not respawned. Those sets clear only on BeginRun or ClearRun (`Flow/RunState.cs:183`, `:220`).
- Saves: wallet persists in memory across scenes in the DontDestroyOnLoad RunState. There is still no disk save of a run, as the brief allows. Serializable capture/restore exists and sets values directly without AddXp (`:553-595`). The snapshot omits the return anchor and rewarded-ID sets, so it is not yet a complete save.
- Printer: the four retired upgrades are gone from the UI and their stat effects are removed. Stub fields remain at 0. No dangling references; both compatibility builds compile. The printer now equips stolen abilities for free, refines them, and links to the base. It does not heal and does not replenish charges.
- rr17–rr20 economy: the free refinement charge per defeated boss remains, now applied to stolen abilities (+20% at level 2, +40% at level 3). Nothing spends `ScrapWallet` yet. The old universal +30% attack, +30% posture, +60 HP and extra air dash are gone; everyone has 1 air dash. The home lift opens from `home_starter`. Refining one of the five fallback abilities consumes a charge but does not increase Quick Draw damage (`Player/KatanaCombatController.cs:766-767`).
- Travel: five linked printers, matching the brief. Loads through `GameFlow.Load`; all scenes are enabled in Build Settings. Saves and restores position, rotation, camera yaw, checkpoint, respawn point, vitals and cooldowns. RunState persists. Defeated Conductor is not recreated on claude-mode, including after Restart Checkpoint (`Greybox/Sector3ArenaBootstrap.cs:34-35`); Sector 2 and Sector 4 already skip or restore defeated bosses.
- Mid-fight: blocked during gear-tear, death or pause, or if a live boss is within 28 m (`Flow/HomeBaseTravel.cs:300-315`). There is no check for active squads. The linked printers are generally after the squad gates, but a player who reaches one with a squad still active could leave the fight.
- Soft-lock: low risk in normal play. Missing scenes are rejected before loading; pause is disabled during transitions; the base lift is disabled during a visit; returning restores control. Non-blocking deviations: the timeout fallback can retry every 10 s indefinitely if every load fails (`HomeBaseTravel.cs:236-252`); if a base visit lost its anchor, the printer would not show Return, though normal returns clear the anchor only after placement; the full-screen fade does not consume clicks explicitly.
- Tests: 6 wallet EditMode tests. Runtime and Editor compatibility builds, including `Assets/_Game/Editor/Tests/HomeBaseWalletTests.cs`, succeeded with 0 errors. Tests were not executed in Unity. Their assertions match the code, but they do not cover CreditScrap duplicate guards, cache and squad awards, Retry, BeginRun, or restoring over different values. The snapshot test restores the same snapshot over unchanged state.

### Signature abilities and Quick Draw

Not a regression. FoldstepDraw, SecondStep, CommandSweep, CatchlineDraw and WheelstepRhythm were never dedicated moves. At 45006d2 (`Player/KatanaCombatController.cs:500`), 4816ddd, 686cd99 and ab4bf66 (`:515`), and 7d90599 (`:544`), `TryStartSignature` handles only the implemented abilities and ends in `TryStartQuickDraw()`. There is no commit that replaced real implementations with a fallback. CatchlineDraw and WheelstepRhythm were added in 45da707, when the ability input called `TryStartQuickDraw()` directly (`KatanaCombatController.cs:128`); FoldstepDraw, SecondStep and CommandSweep were added in eb4072c. The dispatcher itself was added in 9a3813f with a Quick Draw default. Across 292 commits, these five names appear only where they are granted and in the new wallet test.

`unity-rereview33b-claude.diff`, `unity-rereview33b-synthwave.diff`, `unity-rereview33b-homebase.diff`, `sim/results-rr33b-assets-claude.txt`, `sim/results-rr33b-signatures.txt`, `sim/results-rr33b-signature-history.txt`, `rr33b-compile/summary.txt`.

## Re-review 33c

*Jan 1, 2027, 4:25 PM EST. Static review only. claude-mode 7d90599..4cb3f2e. Nothing committed or pushed; nothing run on REX MODE's PCs.*

**Standing checks:** all 7 bosses still register and subscribe to parries; deathblows still require broken and alive. Spawn height: 81 slots, 0 failures, unchanged.

**b3cc1b3:** docs only. All 19 changed files are under `docs/qa/`.

**Verdict: claude-mode 4cb3f2e is READY on static review.** No blockers found on the normal route.

### 4cb3f2e — persistent boss defeats

- a) Before defeat, Retry takes the previous reset path. Conductor, Duelist (Lian), Kaede, Iris and Rhea reset HP, posture, segment and phase. Fall respawn that leaves the player alive still only returns the player to the checkpoint and resets active squads, as before (`Player/ThirdPersonPlayerController.cs:588-603`). No dynamic boss arena lock was found to re-arm; squad gates reopen when cleared and reset if the squad is uncleared.
- Flags are set only when the final segment reaches Shutdown: `Bosses/ConductorBossController.cs:305` (after the Titan shrink), `DuelistBossController.cs:383`, `KaedeBossController.cs:310`, `IrisBossController.cs:527`, `RheaBossController.cs:604`. Posture break and an intermediate deathblow do not set them.
- b) Retry and scene reload restore the selected boss as Shutdown with 0 HP. Reloaded flows never see a live boss, so they do not replay the gear-tear (`Flow/Sector1Flow.cs:28-33`, `Sector2Flow.cs:25-28`, `Sector3Flow.cs:28-35`). An interrupted gear-tear is still recovered from the pending state. Printers are created once per scene load and do not grant boss rewards; boss scrap and refinement charges remain guarded by reward IDs. Sector 2 exit still depends on AcrobaticsUnlocked, and the Sector 3 exit allows a dead or absent Conductor.
- c) Restart Checkpoint keeps the defeated state, which is the new intended behavior. BeginRun and ClearRun reset all three flags (`Flow/RunState.cs:182-184`, `:223-225`); Quit to title calls ClearRun. The flags are not written to PlayerPrefs.
- d) Flags are per sector. The Sector 1 lineup creates either Kaede (G5) or the Duelist controller for Lian/Mireille; both write Sector1BossDefeated. The Sector 2 lineup creates either Rhea or Iris; both write Sector2BossDefeated. Each restored flag therefore matches the variant chosen again on reload.
- e) Each final deathblow sets the pending shutdown, and ending the deathblow lock completes it.
- Narrow edge case: Sector 1 advances automatically only through its gear-tear. `GearTearSequence.Finish` clears the pending state at 2.5 s, before the 0.5 s blend ends (`Flow/GearTearSequence.cs:181-207`). Restarting the Sector 1 boss scene in that blend, or after boss shutdown but before the flow starts the gear-tear, reloads a defeated Lian/Kaede and neither replays nor advances (`Flow/Sector1Flow.cs:22-33`), leaving the player in that arena. Sector 1 has no other exit from that arena.
- Minor: Iris and Kaede reset do not clear `_pendingShutdown` (`Bosses/IrisBossController.cs:120-133`, `KaedeBossController.cs:83-93`). A later deathblow overwrites it, so this would matter only if a retry interrupted a final deathblow and a stray EndDeathblowLock followed. 4cb3f2e also has no AI_DISCLOSURE.md update.

### Rail opening

`Greybox/Sector3ArenaBootstrap.cs:128-144` disables both bridge collision meshes and creates box rails. South rail covers x 24..40 at z -2..-1.75. North rails cover x 24..29 and x 35..40. The opening exactly matches the printer pad, x 29..35, z 0..6, top y 0, which overlaps the bridge deck to z 2. All 4,941 support samples across x 29..35, z -2..6 are on solid floor. The outer west, east and north edges of the pad (x 29, x 35 for z > 2, and z 6) have no rails; walking off those falls, as before. The side passages beside the printer are 1 m wide, wider than the player's 0.70 m diameter. The original visible bridge rail is not cut, so the player walks through a visible rail; non-blocking visual mismatch.

Rerun sim: walking and jumping east still reach x 36.02 grounded. The same printer approach ends at (32.83, 0.90, 1.65), 0.90 m from the standing spot, because the printer itself stops the player; from x 32 the player is 0.35 m from that spot. Walking north at x 29.4–29.5 and 34.5–34.6 enters the pad without jumping, and walking back returns to the bridge. Remaining rails stop the player outside the gap.

Compatibility runtime and Editor builds: 0 errors.

`unity-rereview33c-claude.diff`, `unity-rereview33c-docs.diff`, `sim/rr33c_s3_exit.py`, `sim/results-rr33c-s3-exit.txt`, `sim/results-rr33c-boss-claude.txt`, `sim/results-spawn-height-rr33c-claude.txt`.

## Re-review 33d

*Jan 1, 2027, 4:27 PM EST. Static review only. claude-mode 4cb3f2e..96dd68d. Nothing committed or pushed; nothing run on REX MODE's PCs.*

**Standing checks:** all 7 bosses still register, handle parries and allow deathblows. Spawn height: 81 slots, 0 failures, unchanged.

**2ec9a60:** docs only. All 16 changed files are under `docs/qa/`.

**Verdict: claude-mode 96dd68d is READY on static review.** No blockers on the normal route; several claimed fixes are incomplete.

- **Active squads:** `Enemies/SquadTrigger.cs:30-43` counts a squad only if it has latched, is not cleared in RunState, and its director is not cleared. This includes the 0.8 s spawn delay and excludes cleared squads. `Flow/HomeBaseTravel.cs:93` refuses travel in that case. **No UI feedback:** the refusal returns silently, and the Home base button remains enabled without a message (`Flow/PrinterStation.cs:174`).
- **Load retries:** the counter resets for each new trip (`Flow/HomeBaseTravel.cs:150`). After the initial load and 3 fallback loads, each waiting up to 10 s, the loop stops and restores control (`:241-262`). **The final restore is incomplete** (`:264-277`). It places the player at `run.ReturnPosition`, the saved position near the printer or the standing spot, without checking that the current scene is `run.ReturnScene`. In the home base or another scene, those coordinates can put the player in the wrong place or over a gap. It sets the respawn checkpoint but does not restore vitals or cooldowns, restore the RunState checkpoint, or clear `HasReturnAnchor`. While that anchor remains set, `Greybox/RunCheckpoint.cs:18-20` ignores later checkpoints. RunState values such as XP and wallet are otherwise preserved. This path only occurs after repeated load timeouts.
- **S3 maps:** `s3_kit_atlas_metallic.png.meta:10` and `s3_kit_atlas_roughness.png.meta:10` now have `sRGBTexture: 0`; GUIDs are unchanged.
- **Quick Draw:** `Player/KatanaCombatController.cs:765-771` applies `FallbackSignatureScale` (`:1229-1246`), which matches only the five fallback signatures and returns the equipped ability's multiplier: 1.0, 1.2 or 1.4 (`Flow/RunState.cs:459-466`). Only the equipped ability counts, so refining several does not stack. At player level 8 and ability level 3, a hit is 39.2 HP and 42 posture, previously 28 and 30. Cooldown remains 3 s at level 7+ (4 s before). It breaks a 100-posture phase in 3 hits instead of 4, and empties 280 HP in 8 hits instead of 10. Every boss segment still requires a deathblow, so this does not trivialize a boss. Normal katana combos remain faster. Charge economy is unchanged: one charge per boss (`Flow/GearTearSequence.cs:123`), one charge per refinement, cap at level 3.
- **Tests:** 3 new tests; runtime and Editor compatibility builds, including tests, compiled with 0 errors. Tests were not run in Unity.
  - `HomeBaseWalletTests.cs:115-127` correctly checks duplicate `CreditScrap` and `CollectCache`. Its squad part only marks a squad cleared twice and never awards a squad-clear bonus.
  - `:129-138`, `RetryKeepsWalletAndSpentBalance`, never calls Retry. It repeats the same assertions after spending, so it does not test Retry.
  - `:140-152` calls `BeginRun` and correctly expects wallet, XP and owned abilities to reset. It depends on the project's BossRoster resource.
- 96dd68d has no `AI_DISCLOSURE.md` update.

**rr33c edge cases, still open:** the Sector 1 restart during the final gear-tear blend (`Flow/GearTearSequence.cs:181-207`, `Flow/Sector1Flow.cs:22-33`); the visible Sector 3 rail remains uncut (`Greybox/Sector3ArenaBootstrap.cs:128-144`); Iris and Kaede still do not clear `_pendingShutdown` on reset.

`unity-rereview33d-claude.diff`, `unity-rereview33d-docs.diff`, `sim/rr33d_balance.py`, `sim/results-rr33d-balance.txt`, `rr33d-compile/summary.txt`.
