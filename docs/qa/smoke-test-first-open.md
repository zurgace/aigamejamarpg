# Unity URP first-open smoke test

> Written Jan 1, 2027. Updated for the Unity skeleton on `claude-mode` at commit `1a23b885bdae24da9eebe5d4075642cccc211af7` (Jan 1, 2027, 8:36 AM EST). The local copy and the `claude-mode` copy were identical before this update.

- Tester:
- Test date (actual):
- Branch and commit: `claude-mode` @ `1a23b88` or later
- Unity version: **6000.7.1f1** (Unity 6.7 LTS, changeset `d6f3d73be958`), from `ProjectSettings/ProjectVersion.txt` and `docs/unity-setup.md`
- Result / bugs:

Run from a fresh checkout that has never generated a `Library/` folder. The Unity project root is the repository root: the folder containing `Assets/`, `Packages/`, and `ProjectSettings/`. Mark an item **N/A** only if the feature does not exist, and write down why.

The skeleton was hand-authored and was never opened in the Editor. Play Mode has not been run. Record what actually happens.

## Before opening

- [ ] Install Git LFS, then clone or pull `claude-mode`. Run `git lfs pull`. Confirm no working-tree file still starts with `version https://git-lfs.github.com/spec/v1`. `ProjectSettings/NavMeshAreas.asset` is stored in LFS.
- [ ] In Unity Hub, install **Unity 6000.7.1f1** and include the **Windows Build Support** module (Mono). Do not open the project with a different editor version.
- [ ] In Unity Hub, use **Add** and select the repository root. Do not create a nested Unity project.
- [ ] Read `ProjectSettings/ProjectVersion.txt`. `m_EditorVersion` is `6000.7.1f1`.

## Version and git contents

- [ ] `m_EditorVersion` is `6000.7.1f1`, and Help > About Unity shows the same version. Unity does not offer to upgrade the project. After opening and closing, `ProjectVersion.txt` is unchanged.
- [ ] The checkout follows `docs/unity-setup.md` without undocumented manual steps. Note any step that differs.
- [ ] Every tracked file and folder under `Assets/` has a corresponding `.meta` file, and every `.meta` file has a corresponding asset.
- [ ] `.gitignore` covers `Library/`, `Temp/`, `Logs/`, and `UserSettings/` at the repository root. `git check-ignore -v Library Temp Logs UserSettings` confirms they are ignored.
- [ ] `git ls-files` lists no tracked files inside `Library/`, `Temp/`, `Logs/`, or `UserSettings/`.
- [ ] After the first import, `git status` shows no unexplained changes. If `Packages/packages-lock.json` changes, check whether `com.unity.splines` was added. Cinemachine 6.7.0 depends on splines 2.8.4, and that package is missing from the committed lock file.

## Import and packages

- [ ] Open the project and wait until importing and compiling finish. The expected import time has not been measured. Record the actual time from project open until the Console and progress bar are idle: ______.
- [ ] The Console shows zero red errors and zero compiler errors. If the Console was cleared during startup, check the Editor log instead.
- [ ] Review warnings. Record missing-script, missing-shader, failed-import, or package warnings. The default volume profile `Assets/_Game/Settings/URP/DefaultVolumeProfile.asset` contains entries with `m_Script: {fileID: 0}`, including `CopyPasteTestComponent2`, `CopyPasteTestComponent3`, and `TestVolume`. Note whether Unity warns about them.
- [ ] If Unity asks to upgrade or reserialize assets, record which files change before accepting.
- [ ] Window > Package Manager: packages in `Packages/manifest.json` resolve with no errors. Record the resolved versions.
  - Universal RP `17.7.0`
  - Input System `6.7.0`
  - Cinemachine `6.7.0`
  - uGUI `2.7.0`
- [ ] Confirm **Edit > Project Settings > Editor > Asset Serialization** is **Force Text**, and **Version Control** is **Visible Meta Files**.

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

- [ ] File > Build Profiles, Scene List (or Build Settings): `Assets/_Game/Scenes/Greybox_Arena.unity` is included and enabled, and it is the only scene.
- [ ] Open `Assets/_Game/Scenes/Greybox_Arena.unity`. The Hierarchy contains Main Camera, Directional Light, Global Volume, ArenaFloor, WallRunWall, Platform_A, Platform_B, Platform_C, Player, TestDummy, CameraRig, CombatHud, and GreyboxArenaBootstrap.

## Missing scripts and materials

- [ ] No GameObject shows "The referenced script on this Behaviour is missing!" or "Missing Prefab".
- [ ] Player has CharacterController, GameInputReader, PlayerVitals, ThirdPersonPlayerController, and KatanaCombatController. Tuning references are assigned: MovementTuning on the player controller, CombatTuning on vitals, combat, and the dummy.
- [ ] `Assets/_Game/Prefabs/` has no prefabs yet, only `.gitkeep`.
- [ ] Greybox materials use Universal Render Pipeline/Lit. No object is magenta.

## Play mode: arena, movement, and camera

- [ ] Press Play. The arena appears, the player is on the floor, and there is no duplicate player or camera. The bootstrap should not spawn a second copy of objects that are already in the scene.
- [ ] Leave the player idle for 10 seconds. The player stays on the floor.
- [ ] Move with **WASD**. Diagonal movement is not faster than straight movement. Releasing the keys stops horizontal movement.
- [ ] **Space** jumps. Releasing Space early shortens the jump. **Left Shift** dashes. **Left Ctrl** sprints.
- [ ] Jump toward **WallRunWall** on the +X side and check whether a wall-run starts. Also jump near a platform or the dummy and note whether wall-run starts on a surface that is not the wall. The code uses an all-layers mask and does not check the `WallRun` tag.
- [ ] Walk into the wall and platforms. The player is blocked and does not pass through.
- [ ] Fall below Y -20. The player returns to the spawn position. Record whether HP changes.
- [ ] The camera follows the player. **Mouse** or the right stick orbits. The cursor locks and hides. There is no camera collision, so note clipping through walls or the floor.
- [ ] **Middle mouse** or **R3** toggles lock-on to the dummy.
- [ ] Exit Play Mode and enter it again. The arena starts from the same state.
- [ ] The Console shows no errors during Play Mode, including on exit.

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

## Combat and parry prototype

Values from `Assets/_Game/Settings/CombatTuning.asset`:

- Parry input: **Q**, mouse back button, or **LB / L1**
- Perfect parry: 0 to 0.10 s after the press
- Normal parry: after 0.10 s, through 0.20 s
- Guard: hold Parry after 0.20 s
- Parry arc: 140° in front of the player
- Spam: another press within 0.30 s shrinks the window by 30%, down to 0.08 s. The full window returns after 0.60 s without a press
- Dummy telegraph: 0.55 s, then a 0.12 s active swing. Swings alternate white (parryable) and red (unparryable). The dummy waits 2.4 s between swings
- Deathblow: **E** or **RB**, range 2.2 m, duration 0.90 s, after the dummy posture breaks. The dummy stays broken for 3.0 s

Expected feedback is text on the IMGUI HUD (`LastCombatEvent`: "Perfect parry", "Parry", "Guard", "Hit", "Hit by red attack") and the dummy tint: white or red during the telegraph, yellow when broken. There is no hit-stop, animation, or sound yet.

- [ ] Stand within about 2.3 m of the dummy and do not parry. A white swing deals 12 HP and posture damage. Confirm the hit connects.
- [ ] Press Parry just before a white swing lands, within 0.10 s. The HUD shows "Perfect parry". The dummy recoils and gains posture.
- [ ] Press Parry so the hit lands between 0.10 s and 0.20 s after the press. The HUD shows "Parry".
- [ ] Hold Parry past 0.20 s, then let a white swing land. The HUD shows "Guard".
- [ ] Tap and release Parry, then let a white swing land later but still within 0.20 s of the press. The specs say the tap should keep the window. The current code ends the window on release. Record which happens.
- [ ] Let a red swing land while parrying or guarding. It should still hit.
- [ ] Press Parry during light-attack startup and keep holding it. Record whether the attack freezes.
- [ ] Break the dummy's posture, then press Deathblow while the prompt is visible. Record whether the dummy shuts down, and whether the player can be hit during the 0.90 s deathblow.
- [ ] Also reduce the dummy to 0 HP with attacks before a deathblow. Record whether it shuts down. Boss #1 is not in this scene.
- [ ] Let the player reach 0 HP. Record whether anything respawns the player.
- [ ] Repeat a successful parry with the frame rate capped near 30 FPS and near 60 FPS. The window length in seconds should stay the same.
- [ ] There is no pause menu. Mark the pause check N/A.

## Sign-off

- [ ] All failures are recorded with the commit, steps to reproduce, expected result, and actual result.
- [ ] Add today's dated entry to the work record with the commit tested and the smoke-test result.
