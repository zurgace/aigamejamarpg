# Unity URP first-open smoke test

> For Peter on CachyOS (Arch Linux). Matches the game at `f9bb889` or later.

- Tester:
- Test date (actual):
- Branch and commit: `claude-mode` @ `f9bb889` or later. Write the commit you actually opened: `git rev-parse --short HEAD`
- Unity version: **6000.7.1f1** (Unity 6.7 LTS, changeset `d6f3d73be958`), from `ProjectSettings/ProjectVersion.txt`
- Machine: CachyOS (Arch Linux). No Windows PC is confirmed for this test.
- Result / bugs:

Run from a fresh checkout that has never generated a `Library/` folder. The Unity project root is the repository root: the folder containing `Assets/`, `Packages/`, and `ProjectSettings/`. Mark an item **N/A** only if the feature does not exist, and write down why.

The skeleton was hand-authored and has never been opened in the Editor. Play Mode has not been run. Record what actually happens.

## Install on CachyOS

Peter's PCs run CachyOS, which uses Arch's `pacman`. Do not use the Ubuntu `apt` commands or the RHEL `dnf` commands from Unity's Linux Hub page.

Unity's Hub install page lists Ubuntu, and says RHEL, CentOS, and Fedora are not officially supported. It does not list Arch or CachyOS. The Hub can still be installed from the AUR package `unityhub`, or run as the official AppImage. ArchWiki names the AUR package `unityhub`.

- [ ] Install Git and Git LFS:

```bash
sudo pacman -S --needed git git-lfs base-devel
git lfs install
```

- [ ] Install Unity Hub by one of these methods.

  **AUR (recommended if you already use an AUR helper).** If `yay` or `paru` is installed:

```bash
yay -S unityhub
```

  Or build it yourself:

```bash
git clone https://aur.archlinux.org/unityhub.git
cd unityhub
makepkg -si
```

  **Official AppImage**, which Unity documents for distributions it does not package. Download `UnityHub-x86_64.AppImage` from Unity's Hub Linux install page, then:

```bash
chmod +x UnityHub-x86_64.AppImage
./UnityHub-x86_64.AppImage
```

  If the AppImage mentions `fusermount` or FUSE, install the `fuse2` package, or run `./UnityHub-x86_64.AppImage --appimage-extract-and-run`.

- [ ] Sign in to Unity Hub with a Unity account and activate a license. The setup doc records that a headless editor on the review machine refused to start with `No valid Unity Editor license found`. Without a license the project will not open.

- [ ] In Unity Hub, open **Installs**, install **Unity 6000.7.1f1**, and tick **Windows Build Support (Mono)**. On a Linux editor this is the Windows module you need. Do not expect a Windows IL2CPP module to produce a Windows IL2CPP player from Linux.

  Windows IL2CPP needs Visual Studio C++ tools and the Windows SDK. Unity's Windows requirements page says: "The IL2CPP scripting backend requires Visual Studio 2019 with C++ Tools component or later and Windows SDK version `10.0.19041.0` or newer." Those tools are Windows tools. Build the Windows player with **Mono**.

- [ ] Do not open the project with a different editor version.

## Clone and check LFS

- [ ] Clone or pull `claude-mode`, then run `git lfs pull`. Confirm no working-tree file still starts with `version https://git-lfs.github.com/spec/v1`. `ProjectSettings/NavMeshAreas.asset` is stored in LFS. The audio files under `Assets/_Game/Audio/` are also stored in LFS. If a downloaded file is only a tiny text pointer, the LFS download did not complete.
- [ ] In Unity Hub, use **Add** (or **Add project from disk**) and select the repository root. Do not create a nested Unity project.
- [ ] Read `ProjectSettings/ProjectVersion.txt`. `m_EditorVersion` is `6000.7.1f1`.

## Version and git contents

- [ ] `m_EditorVersion` is `6000.7.1f1`, and Help > About Unity shows the same version. Unity does not offer to upgrade the project. After opening and closing, `ProjectVersion.txt` is unchanged.
- [ ] The checkout follows `docs/unity-setup.md` without undocumented manual steps. Note any step that differs. That setup doc still says only "Windows Build Support" and does not say Mono, and it does not mention Arch.
- [ ] Every tracked file and folder under `Assets/` has a corresponding `.meta` file, and every `.meta` file under `Assets/` has a corresponding asset. At `f9bb889`, all 219 `.meta` files under `Assets/` have unique GUIDs, with no missing or orphaned `.meta` files there.
- [ ] `.gitignore` covers `Library/`, `Temp/`, `Logs/`, and `UserSettings/` at the repository root. `git check-ignore -v Library Temp Logs UserSettings` confirms they are ignored.
- [ ] `git ls-files` lists no tracked files inside `Library/`, `Temp/`, `Logs/`, or `UserSettings/`.
- [ ] After the first import, `git status` shows no unexplained changes. `Packages/packages-lock.json` now lists `com.unity.splines` 2.9.2, plus `com.unity.mathematics` 1.4.0 and `com.unity.settings-manager` 2.1.2. Cinemachine 6.7.0's lock entry specifies splines 2.8.4, and the resolved splines version is 2.9.2. If the lock file still changes, record the package and version Unity added or changed. Do not commit that change during this read-only check; just record it.

## Import and packages

- [ ] Open the project and wait until importing and compiling finish. The expected import time has not been measured. Record the actual time from project open until the Console and progress bar are idle: ______.
- [ ] The Console shows zero red errors and zero compiler errors. If the Console was cleared during startup, check the Editor log instead. On Linux that log is `$HOME/.config/unity3d/Editor.log`.
- [ ] Review warnings. Record missing-script, missing-shader, failed-import, or package warnings. The old missing-script entries in `Assets/_Game/Settings/URP/DefaultVolumeProfile.asset` were removed in `929206d`. That file no longer contains `m_Script: {fileID: 0}`. Note whether Unity still warns about the volume profile.
- [ ] If Unity asks to upgrade or reserialize assets, record which files change before accepting. Do not commit them from this check.
- [ ] Window > Package Manager: packages in `Packages/manifest.json` resolve with no errors. Record the resolved versions.
  - Universal RP `17.7.0`
  - Input System `6.7.0`
  - Cinemachine `6.7.0`
  - uGUI `2.7.0`
  - Splines `2.9.2` (pulled in by Cinemachine; not listed directly in `manifest.json`)
- [ ] Confirm **Edit > Project Settings > Editor > Asset Serialization** is **Force Text**, and **Version Control** is **Visible Meta Files**.

## Windows player backend

This smoke test is an editor check. If you also make a Windows player from this Linux editor:

- [ ] Edit > Project Settings > Player, with the Windows platform selected. Under **Other Settings > Configuration**, **Scripting Backend** is **Mono**.
- [ ] The committed `ProjectSettings/ProjectSettings.asset` does not set a Standalone backend. `scriptingBackend` only lists `Android: 0`, and `platformArchitecture` is empty (`{}`). Empty means Unity's default, which for a Windows standalone player is Mono. Confirm the editor shows Mono before building. If it shows IL2CPP, switch it to Mono. A Windows IL2CPP build is not expected to succeed on Linux.
- [ ] File > Build Profiles: the Windows platform is available. If Windows is missing, the Windows Build Support (Mono) module is not installed for 6000.7.1f1.

## URP settings

- [ ] Edit > Project Settings > Graphics: the default render pipeline is `Assets/_Game/Settings/URP/Medium_RPAsset.asset`, not None.
- [ ] Edit > Project Settings > Quality has three levels: **Low**, **Medium**, and **High**. Standalone defaults to **Medium**.
  - Low uses `Low_RPAsset` and `Low_Renderer`: render scale 0.85, no MSAA, 1024 shadow map, 2 cascades, SSAO off.
  - Medium uses `Medium_RPAsset` and `Medium_Renderer`: render scale 1, 2x MSAA, 2048 shadow map, 3 cascades, SSAO on and downsampled.
  - High uses `High_RPAsset` and `High_Renderer`: render scale 1, 4x MSAA, 4096 shadow map, 4 cascades, SSAO on at full resolution.
- [ ] Each pipeline asset's renderer list contains its renderer, not None or Missing.
- [ ] Toggle Low, Medium, and High in Play Mode. The scene stays lit and textured, and no material turns magenta. Record frame rate only if you measure it. The 60 FPS target on an RTX 2070 has not been measured.
- [ ] `PC_RPAsset` is present but is not assigned to a quality level. Confirm it is unused.

## Scene setup

- [ ] File > Build Profiles, Scene List: `Assets/_Game/Scenes/Greybox_Arena.unity` is included and enabled, and it is the only scene.
- [ ] Open `Assets/_Game/Scenes/Greybox_Arena.unity`. **Hierarchy** is the list of objects in the scene. It contains Main Camera, Directional Light, Global Volume, ArenaFloor, WallRunWall, Platform_A, Platform_B, Platform_C, Player, TestDummy, CameraRig, CombatHud, and GreyboxArenaBootstrap.
- [ ] Before Play, **WallRunWall**, **Platform_A**, **Platform_B**, **Platform_C**, and **TestDummy** are disabled. Their names are greyed out in the Hierarchy. To check, select one and look at the **Inspector** (the panel showing the selected object's settings): the checkbox to the left of its name, at the top, is unticked.
- [ ] Select **Player**. Its Transform Position in the Inspector is X 0, Y 0.9, Z −6.
- [ ] Select **GreyboxArenaBootstrap**. In its **Greybox Arena Bootstrap** component, leave **Movement Test Mode** (`movementTestMode`) **unticked** for the default boss test. Its default is off. The bootstrap reads it only when Play starts.
- [ ] Lian, the new circular floor, and the perimeter walls are **not** saved in the scene. **GreyboxArenaBootstrap** creates them when Play starts and disables the old **ArenaFloor**. With **Movement Test Mode** off, Play start keeps **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** disabled. It creates **PrototypeAudio** and three squad pads south of the boss platform, around Z −32.

## Missing scripts and materials

- [ ] No GameObject shows "The referenced script on this Behaviour is missing!" or "Missing Prefab".
- [ ] Player has CharacterController, GameInputReader, PlayerVitals, ThirdPersonPlayerController, and KatanaCombatController. Tuning references are assigned: MovementTuning on the player controller, CombatTuning on vitals, combat, and the dummy.
- [ ] `Assets/_Game/Prefabs/` has no prefabs yet, only `.gitkeep`. Boss #1 is spawned in code, not from a prefab.
- [ ] `Assets/_Game/Resources/Boss/` contains `DuelistArchetype.asset`, `Lian.asset`, and `Sector1.asset`. None shows a missing script.
- [ ] Greybox materials use Universal Render Pipeline/Lit. No object is magenta.

## Play mode: 24 m arena, movement, and camera

Leave **Movement Test Mode** (`movementTestMode`) **off** (the default) for the default Play Mode checks, so Play stays boss-only. Use the optional test-object section for wall-run and dummy tests.

- [ ] Press the **Play** button at the top of Unity, then click inside the **Game** view so the game receives keyboard and mouse input. The first intro lasts 5.33 s. Lian, shown as one **Lian_Duelist** capsule, starts at `(0, 0.9, 0)`, 6 m in front of the player. There is no duplicate player or camera.
- [ ] In the Hierarchy, **ArenaFloor** is now disabled and a new **BossPlatform** is enabled. BossPlatform is a circular cylinder centered at `(0, −0.5, 0)`, with scale `(24, 0.5, 24)`: 24 m across, 1 m thick, top surface at Y 0. There are 16 objects named **BossArenaWall_N** and **BossArenaWall_1** through **BossArenaWall_15**. Each is 4 m tall (Y 0 to 4), has a Box Collider, and its Mesh Renderer is unchecked, so it is invisible.
- [ ] **Stop here if this check fails.** The player should stand on the visible flat floor, at Y about 0.9. Select **Player** and read Transform Position. Select **BossPlatform**: it should have a **Mesh Collider**, its Mesh should be the cylinder mesh, and **Convex** should be unticked. There should be no Capsule Collider on BossPlatform. If the player drops, gets pushed upward, sticks, or cannot walk across the floor, record it and stop Play Mode.
- [ ] Leave the player idle briefly. The player stays on the floor. For a longer idle check without combat, disable **Lian_Duelist** during Play Mode, then restart Play Mode afterward to restore her.
- [ ] Walk from near the center toward several points on the edge. The player stays on the visible surface without climbing or sinking.
- [ ] Move with **WASD**. Diagonal movement is not faster than straight movement. Releasing the keys stops horizontal movement.
- [ ] **Space** jumps. Releasing Space early shortens the jump. **Left Shift** dashes. **Left Ctrl** sprints.
- [ ] Walk, sprint, dash, and jump toward the edge in several directions, including between two wall segments. The player cannot leave the 24 m platform and does not fall off. Jumping into the perimeter does not start a wall-run.
- [ ] With the default setup, **WallRunWall** is disabled. Do not mark the default wall-run test as a failure because no wall-run occurs. Check that wall-running does **not** start beside Lian or the invisible walls. Use the optional test-object section to test an actual wall-run.
- [ ] A normal fall off the arena should be impossible while the perimeter walls are active. To test falling, pause Play Mode with the **Pause** button, select **Player**, set its Transform Position Y to −21 while keeping X 0 and Z 0, and unpause. The player should return to `(0, 0.9, −6)` and lose 10% of maximum HP if the fall does not kill them. If the fall kills them, the full death-and-retry flow below should run.
- [ ] The camera follows the player. **Mouse** or the right stick orbits. The cursor locks and hides. There is no camera collision. Stand at the edge and turn the camera outward: it is expected to pass through the invisible wall. Record any clipping through the floor.
- [ ] **Middle mouse** or **R3** toggles lock-on. With **Movement Test Mode** off, it should lock on to Lian and should not select the disabled TestDummy. Press middle mouse again to release it. Lock-on to Lian also releases beyond 25 m, the value in `Assets/_Game/Resources/Boss/Sector1.asset`; the 24 m arena is too small to reach that distance normally.
- [ ] At Play start, **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** all remain disabled.
- [ ] If any of those five objects appears, record it as a failure. There is no need to disable them manually when **Movement Test Mode** is off.

## Input System

- [ ] Edit > Project Settings > Player > Other Settings > **Active Input Handling** is **Input System Package (New)**.
- [ ] `com.unity.inputsystem` is installed. There is no `.inputactions` asset. `GameInputReader` creates the actions in code.
- [ ] Trigger every action below. There is no exception saying the Input System is disabled.
- [ ] There is no EventSystem or menu UI. Mark UI input N/A unless one was added.
- [ ] One key press produces one action.

| Action | Keyboard/Mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Camera | Mouse | Right stick |
| Jump | Space | A / Cross |
| Dash | Left Shift | B / Circle |
| Sprint | Left Ctrl | Left stick click |
| Light attack | Left mouse | X / Square |
| Heavy attack | Right mouse | Y / Triangle |
| Parry / Guard | Q or mouse back button | LB / L1 |
| Deathblow | E | RB / R1 |
| Lock-on | Middle mouse | R3 |

## Boss #1, Lian

Parry timing, from `Assets/_Game/Settings/CombatTuning.asset`: perfect parry is 0 to 0.10 s after pressing **Q** (or the mouse back button, or LB / L1); normal parry is after 0.10 s through 0.20 s; holding longer guards. The parry covers 140° in front of the player. Pressing again within 0.30 s shrinks the window by 30%, down to 0.08 s. The full window returns after 0.60 s without a press.

The HUD is the information drawn over the game view. It shows results such as "Perfect parry", "Parry", "Guard", "Hit", and "Hit by red attack". Lian turns white for a parryable attack and red for an unparryable one, and yellow or orange when broken. A red attack cannot be parried or guarded.

Restart Play Mode to begin this section from a fresh first encounter. Leave **movementTestMode** off (default) so **TestDummy** and **Platform_B** stay disabled.

- [ ] First intro: Lian waits about **5.33 s**. Her nameplate, "Lian — Sector 1", appears at about 2.67 s. Try attacking her during the intro; she should take no damage.
- [ ] Phase 1 attacks: white Blade combo, red Dash charge, red Low spinning sweep. Phase 2 also has white Thrust flurry and red Leaping overhead cut. Record which attacks you see in each phase.
- [ ] Stand in front of a white swing and do not parry. Confirm the hit connects and reduces HP.
- [ ] Press Parry just before a white swing lands, within 0.10 s. The HUD shows "Perfect parry".
- [ ] Press Parry so the hit lands between 0.10 s and 0.20 s after the press. The HUD shows "Parry".
- [ ] Hold Parry past 0.20 s, then let a white swing land. The HUD shows "Guard".
- [ ] Tap and quickly release Parry before a white swing lands, with the hit still within 0.20 s of the press. The HUD should show a parry.
- [ ] Let a red swing land while parrying or guarding. It should still hit.
- [ ] Start a light attack, then press and hold Parry immediately. The attack should keep playing, and the parry should start afterward. Record whether the attack freezes.
- [ ] Dash through an attack so it lands between 0.05 s and 0.22 s after the dash starts. The hit should be avoided, including near the end of that interval.
- [ ] Repeat several short taps of light attack, Parry, and Deathblow, waiting between taps for each action to finish. Each tap should register, including when the game runs above 60 FPS. One light-attack click should produce one attack, not a two-hit combo. Try this again if the Game view runs at a low frame rate.
- [ ] Jump over the low spinning sweep. Record whether a full jump avoids it.

### Dash-charge checks

To encourage a dash charge, stand about 4 to 10 m away from Lian. The charge is red and lasts 0.8 s before she moves. There is no floor marker for the lane in this prototype.

- [ ] **Small hop:** when the charge starts, release **Space** immediately so your feet rise only a little, well below 1.0 m, and stay in the lane. The charge should still hit you.
- [ ] **Full jump:** before the charge becomes active, jump and hold **Space**. If your feet are at or above 1.0 m when the charge reaches you, you should take no damage.
- [ ] **Sidestep:** move sideways out of the lane by more than 0.9 m from its center line (the lane is 1.8 m wide). You should take no damage. Record what happens if you stand just inside the lane.
- [ ] **Timing of contact:** stand about 8 to 10 m away and stay grounded in the lane. HP should drop only when Lian reaches you, not when her charge starts.
- [ ] Stand near the invisible perimeter and let Lian charge toward you, then sidestep. Lian should stop at the edge, not pass through the wall. Move back toward the center and confirm she walks away from the edge and continues fighting.

### Parries, deathblows, and phase transition

- [ ] Three perfect parries in a row should stagger Lian for 1.5 s. A normal parry, guard, or hit should reset that count.
- [ ] Fill her posture to 100 while HP is above 0. She should break for 2.5 s, and the HUD should show "DEATHBLOW  [E / RB]" within 2.2 m. If you wait too long, she recovers and her posture returns to 0.
- [ ] On another attempt, reduce her HP to 0 with normal attacks. She should enter a forced break (orange) and stay there. She should not change phase and should not shut down.
- [ ] Press **E** or **RB** for the deathblow. The HUD should show "Deathblow impact" at about 0.40 s, with a brief hit-stop (the game freezes for a moment) and camera shake. The deathblow lasts 0.90 s, and the player should not take damage during it.
- [ ] After the first deathblow, the transition starts immediately when the 0.90 s deathblow ends. Lian refills to 300 HP, and Phase 2 starts 2.67 s after that deathblow began. The player should remain invulnerable through the transition. Lian has no attacks during the transition, so the default scene gives her no way to hit you then. For an incoming hit, use the additional check below.
- [ ] Phase 2 then starts. Her posture is 0, the perfect-parry streak is 0, and for the first 1.0 s attacks can still reduce her HP but do not add posture.
- [ ] Break her second segment and deathblow again. Lian shuts down and turns dark. The HUD boss panel disappears.
- [ ] **Transition invulnerability with an incoming hit:** restart Play Mode. **TestDummy** remains disabled when Play starts. Pause Play Mode, select **TestDummy**, and tick the checkbox to the left of its name in the Inspector to enable it for this check. Set its Transform Position to `(-1.5, 1, 0)`. Unpause and click the Game view. Bring Lian to 0 HP to force a break; the dummy is still attacking, so this may take more than one attempt. Wait until the dummy starts a white or red telegraph, then start the deathblow on Lian. If the dummy's swing lands during the following transition while you are within its 2.3 m range, your HP should not drop. Record whether you managed to line up such a hit; if not, mark the check as not tested. Check afterward that a normal hit in Phase 2 does reduce HP.

## Audio

- [ ] Outside Play Mode, select `Assets/_Game/Resources/Audio/AudioClipBank.asset`. The Inspector should show clips in every field, with no missing references, including **Enemy Block**, **Enemy Armored Hit**, **Player Guard**, and **Glaive Swing**. Preview one clip from `Assets/_Game/Audio/sfx/2027-01-01-set3/`, one from `Assets/_Game/Audio/sfx/2027-01-01-set4/`, and one from `Assets/_Game/Audio/sfx/2027-01-01-set5/`.
- [ ] Press Play. The Hierarchy contains one **PrototypeAudio** object, and a checkpoint sound plays.
- [ ] Listen for a bright chime on a white attack and a low alarm on a red attack. During a three-hit white Blade combo, each of the three hits should have its own chime; the delayed third hit should use the longer telegraph sound. Each of Lian's swings should play a glaive swing sound when the attack becomes active. Lian's red low spinning sweep should also play a scrape sound with the red alarm.
- [ ] Listen for sounds on a normal parry, perfect parry, guard, and a hit taken by the player, and on both deathblows. The first deathblow should also start a longer transition sound. The final deathblow should play the boss shutdown sound, which is different from the first deathblow impact. A hit on Lian during her 1.0 s armor should play the armored-hit sound, not a clean katana hit.
- [ ] Die once and confirm a respawn sound plays.
- [ ] Check that the Console shows no audio import errors.

## Death and retry

Restart Play Mode for a fresh attempt. Leave **Movement Test Mode** (`movementTestMode`) off.

- [ ] During Phase 1, parry or hit Lian a few times so she gains posture or loses some HP, then lock on to her with **Middle mouse**.
- [ ] Let Lian hit you without parrying until your HP reaches 0. There is no death menu. The player should automatically respawn at the checkpoint `(0, 0.9, −6)`.
- [ ] The player returns with full HP, 0 posture, and 0 Focus. Lian returns to `(0, 0.9, 0)`. Her HUD shows Phase 1, segment 1, 300/300 HP, 0 posture, and perfect streak 0/3. No old attack telegraph remains.
- [ ] **Retry intro, without skipping:** do not press any key. The intro lasts about **2.67 s**, and the nameplate appears immediately. After retrying, press an attack key only after 2.67 s if you want to time the full intro.
- [ ] After the retry intro, let a normal attack hit you. The player should take damage, which shows that respawn and intro invulnerability ended.
- [ ] On another retry, skip the intro as soon as possible after 0.5 s and try to get hit during the first second after respawning, for example by enabling **TestDummy** during Play Mode and placing it nearby beforehand. The player should remain invulnerable for 1 s after respawn. If no hit can land in that time, mark this check as not tested.
- [ ] Check lock-on after respawn. Lock-on should be cleared, and the camera should face the direction the player faces. Pressing middle mouse once should lock on again.
- [ ] Kill-and-retry again during a boss telegraph or active attack. The old attack should be cancelled, and the respawned player should not be hit by it.
- [ ] Advance Lian to Phase 2 with a deathblow, then die again. Lian should return to Phase 1, segment 1, at full HP.
- [ ] Retry once more and press a keyboard key shortly after 0.5 s into the retry intro. The intro should end early. A key pressed during the first 0.5 s should not skip it.
- [ ] After a retry, start a light attack and press Parry once, then make a single parry after waiting at least 0.60 s. No old buffered attack or parry should fire by itself.
- [ ] Exit Play Mode and enter it again. The arena starts from the same default state, with the 5.33 s first intro.
- [ ] The Console shows no errors during Play Mode, including on exit.

## Optional: toggle test objects for movement and dummy tests

Do the default boss checks first. The default Play session does not enable any test object. For these optional tests, either enable individual objects **during Play Mode**, which discards the changes when you stop, or stop Play Mode, select **GreyboxArenaBootstrap**, tick **Movement Test Mode**, and start Play Mode again. If **Movement Test Mode** is on when Play starts, GreyboxArenaBootstrap enables all five test objects and moves **TestDummy** and **Platform_B** to the positions below. Changing this checkbox during Play Mode has no effect until the next Play session. Individually enabled objects start at their saved scene positions.

How to toggle an object:

1. Press **Play**.
2. Click the **Pause** button if you want to stop the game while changing objects. Click the **Scene** tab or click outside the Game view if you need to use the mouse cursor.
3. In the Hierarchy, select the GameObject.
4. In the Inspector, at the very top, tick the checkbox immediately to the left of the GameObject's name to enable it. Untick it to disable it.
5. Unpause and click the Game view.

- [ ] For a wall-run test, enable **WallRunWall**. It is on the +X side, at `(8, 3, 0)`, on layer 8 with tag `WallRunnable`. Optionally untick **Lian_Duelist**'s top checkbox in the same Play session so she does not interfere. Run toward +X, jump beside the wall, and move roughly parallel to it while holding a movement key. The HUD should show "Wall-run". Press **Space** during the wall-run to wall-jump.
- [ ] For a platform test, make sure **Platform_A**, **Platform_B**, and **Platform_C** are enabled. Walk into Platform_A and Platform_C and confirm they block the player.
  - **Platform_A** is at `(−6, 1.25, 6)`.
  - **Platform_B** is saved at `(−6, 2.75, 11)`, partly beyond the arena edge. With **Movement Test Mode** on, Play starts it at `(−4, 2.75, 5)`. If you enabled it manually, move it to `(−4, 2.75, 5)` during Play Mode. At that position its outer corner is about 8.9 m from the center, fully inside the arena. Its underside is 2.5 m above the floor.
  - **Platform_C** is at `(0, 1.5, −8)`, just behind the player checkpoint.
- [ ] Jump beside a platform, Lian, or one of the invisible walls. No wall-run should start.
- [ ] For dummy combat tests, disable **WallRunWall** and all three platforms, and disable **Lian_Duelist**. Enable **TestDummy**. With **Movement Test Mode** on, it starts at `(−7, 1, −8)`. If you enabled it manually during Play Mode, it starts at its saved position `(0, 1, 2)`; move it to `(−7, 1, −8)`. It should be separate from Lian at `(0, 0.9, 0)`. You can move it in Play Mode by editing its Transform Position.
- [ ] Press middle mouse. Lock-on should target the enabled dummy. Disable **TestDummy** again, release any existing lock-on, and press middle mouse: it should not select the disabled dummy. Re-enable **TestDummy** to continue.
- [ ] Stand within about 2.3 m of the dummy. The dummy telegraphs for 0.55 s, then swings for 0.12 s. Swings alternate white (parryable) and red (unparryable), with 2.4 s between swings. A white swing deals 12 HP and posture damage. The dummy should play one telegraph sound at the start of each telegraph, not repeatedly while waiting between swings.
- [ ] Break the dummy's posture, then press Deathblow while the prompt is visible. The dummy should shut down.
- [ ] Stop and restart Play Mode. Disable **Lian_Duelist**, and enable **TestDummy** and move it to `(−7, 1, −8)` if it is not already there. Disable the other test objects. Reduce the dummy to 0 HP with normal attacks before a deathblow. It should break and stay alive until a deathblow.
- [ ] When finished, press **Play** to stop. Play Mode changes are discarded automatically. If you enabled **Movement Test Mode** outside Play Mode, select **GreyboxArenaBootstrap** and untick it now. If you accidentally changed any test objects outside Play Mode, restore **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** to disabled, and do not save the scene.

## If the editor misbehaves on CachyOS

These are ArchWiki notes, not confirmed on Peter's machines:

- Crash log: `$HOME/.config/unity3d/Editor.log`.
- If Unity crashes while loading a project, ArchWiki says users have reported that unsetting `GTK_IM_MODULE` prevents the crash.
- If no window opens and the desktop is reported as 0 x 0 on Wayland, ArchWiki says to try `SDL_VIDEODRIVER=x11`.
- If Unity fails to save preferences, ArchWiki says to create `~/.local/share/unity3d`.
- If the project says another Unity instance has it open, ArchWiki says to delete the project's `Temp` folder after Unity has closed.

## Sign-off

- [ ] All failures are recorded with the commit, steps to reproduce, expected result, and actual result.
- [ ] Add today's dated entry to the work record with the commit tested and the smoke-test result. Use the actual date. Do not backdate it.
