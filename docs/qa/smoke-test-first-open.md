# Unity URP first-open smoke test

> Draft for Peter, written on CachyOS/Arch in mind. Started from `docs/qa/smoke-test-first-open.md` on `claude-mode` at tip `9165aaf4bfeda15541075376b08b2111be776548` (Jan 1, 2027, 8:53 AM EST). That branch copy still describes commit `1a23b88` and the bugs fixed in `929206d`. This draft is not committed.

- Tester:
- Test date (actual):
- Branch and commit: `claude-mode` @ `9165aaf` or later. Write the commit you actually opened: `git rev-parse --short HEAD`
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

- [ ] Clone or pull `claude-mode`, then run `git lfs pull`. Confirm no working-tree file still starts with `version https://git-lfs.github.com/spec/v1`. `ProjectSettings/NavMeshAreas.asset` is stored in LFS. The Boss #1 prototype added scripts only, no new binaries under `Assets/`.
- [ ] In Unity Hub, use **Add** (or **Add project from disk**) and select the repository root. Do not create a nested Unity project.
- [ ] Read `ProjectSettings/ProjectVersion.txt`. `m_EditorVersion` is `6000.7.1f1`.

## Version and git contents

- [ ] `m_EditorVersion` is `6000.7.1f1`, and Help > About Unity shows the same version. Unity does not offer to upgrade the project. After opening and closing, `ProjectVersion.txt` is unchanged.
- [ ] The checkout follows `docs/unity-setup.md` without undocumented manual steps. Note any step that differs. That setup doc still says only "Windows Build Support" and does not say Mono, and it does not mention Arch.
- [ ] Every tracked file and folder under `Assets/` has a corresponding `.meta` file, and every `.meta` file has a corresponding asset. At `9165aaf` the static check found no missing or duplicate `.meta` files.
- [ ] `.gitignore` covers `Library/`, `Temp/`, `Logs/`, and `UserSettings/` at the repository root. `git check-ignore -v Library Temp Logs UserSettings` confirms they are ignored.
- [ ] `git ls-files` lists no tracked files inside `Library/`, `Temp/`, `Logs/`, or `UserSettings/`.
- [ ] After the first import, `git status` shows no unexplained changes. `Packages/packages-lock.json` now lists `com.unity.splines` 2.9.2, plus `com.unity.mathematics` 1.4.0 and `com.unity.settings-manager` 2.1.2. Cinemachine 6.7.0's lock entry depends on splines 2.9.2. If the lock file still changes, record the package and version Unity added or changed. Do not commit that change during this read-only check; just record it.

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
- [ ] Open `Assets/_Game/Scenes/Greybox_Arena.unity`. The Hierarchy contains Main Camera, Directional Light, Global Volume, ArenaFloor, WallRunWall, Platform_A, Platform_B, Platform_C, Player, TestDummy, CameraRig, CombatHud, and GreyboxArenaBootstrap.
- [ ] Lian is **not** saved in the scene. `GreyboxArenaBootstrap` creates `Lian_Duelist` when Play starts, at about `(0, 0.9, 6)`. The test dummy is already in the scene at about `(0, 1, 2)`, between the player spawn `(0, 0.9, -4)` and Lian.

## Missing scripts and materials

- [ ] No GameObject shows "The referenced script on this Behaviour is missing!" or "Missing Prefab".
- [ ] Player has CharacterController, GameInputReader, PlayerVitals, ThirdPersonPlayerController, and KatanaCombatController. Tuning references are assigned: MovementTuning on the player controller, CombatTuning on vitals, combat, and the dummy.
- [ ] `Assets/_Game/Prefabs/` has no prefabs yet, only `.gitkeep`. Boss #1 is spawned in code, not from a prefab.
- [ ] Greybox materials use Universal Render Pipeline/Lit. No object is magenta.

## Play mode: arena, movement, and camera

- [ ] Press Play. The arena appears, the player is on the floor, and there is no duplicate player or camera. The bootstrap should not spawn a second copy of objects that are already in the scene. It should spawn one `Lian_Duelist`.
- [ ] Leave the player idle for 10 seconds. The player stays on the floor.
- [ ] Move with **WASD**. Diagonal movement is not faster than straight movement. Releasing the keys stops horizontal movement.
- [ ] **Space** jumps. Releasing Space early shortens the jump. **Left Shift** dashes. **Left Ctrl** sprints.
- [ ] Jump toward **WallRunWall** on the +X side and check whether a wall-run starts. Also jump near a platform, the dummy, or Lian and note whether wall-run starts on a surface that is not the wall. The wall is layer 8, tag `WallRunnable`. Wall-run detection uses layer mask bit 256 (layer 8) and accepts tags `WallRunnable` or `WallRun`.
- [ ] Walk into the wall and platforms. The player is blocked and does not pass through.
- [ ] Fall below Y -20. The player returns to the spawn position. Record whether HP drops by 10%. If that fall would kill the player, record whether HP is restored.
- [ ] The camera follows the player. **Mouse** or the right stick orbits. The cursor locks and hides. There is no camera collision, so note clipping through walls or the floor.
- [ ] **Middle mouse** or **R3** toggles lock-on. Record whether it locks the dummy or Lian. Lock-on considers both and picks the closer living target.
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
- Deathblow: **E** or **RB**, range 2.2 m, duration 0.90 s, after posture breaks. The dummy stays broken for 3.0 s. A forced break on Lian can be deathblown from up to 6.0 m

Expected feedback is text on the IMGUI HUD (`LastCombatEvent`: "Perfect parry", "Parry", "Guard", "Hit", "Hit by red attack") and tints: white or red during a telegraph, yellow when broken. There is no hit-stop, animation, or sound yet.

- [ ] Stand within about 2.3 m of the dummy and do not parry. A white swing deals 12 HP and posture damage. Confirm the hit connects.
- [ ] Press Parry just before a white swing lands, within 0.10 s. The HUD shows "Perfect parry". The dummy recoils and gains posture.
- [ ] Press Parry so the hit lands between 0.10 s and 0.20 s after the press. The HUD shows "Parry".
- [ ] Hold Parry past 0.20 s, then let a white swing land. The HUD shows "Guard".
- [ ] Tap and release Parry, then let a white swing land later but still within 0.20 s of the press. The window should stay open after the release. Record whether the HUD shows a parry or a hit.
- [ ] Let a red swing land while parrying or guarding. It should still hit.
- [ ] Press Parry during light-attack startup and keep holding it. The attack should keep playing. The parry should start after the attack reaches recovery or idle. Record whether the attack freezes.
- [ ] Dash, and let a hit land between 0.18 s and 0.22 s after the dash starts. That hit should be dodged. Record the result.
- [ ] Break the dummy's posture, then press Deathblow while the prompt is visible. The dummy should shut down. Record whether the player can be hit during the 0.90 s deathblow.
- [ ] Reduce the dummy to 0 HP with attacks before a deathblow. The dummy should stay alive in a break, not shut down. Only a deathblow should finish it.
- [ ] Let the player reach 0 HP. Record whether anything respawns the player. At 0 HP the player currently cannot act, and only a fall below Y -20 respawns.

## Boss #1, Lian

Lian uses the shared Duelist moveset. She is a capsule spawned on Play.

- [ ] After Play starts, `Lian_Duelist` appears. The HUD on the right shows her name, phase, segment, HP, posture, and perfect-parry streak.
- [ ] She waits about 1 second, then fights. The spec's first intro is 5.33 s. Record the actual intro length.
- [ ] Phase 1 attacks: white Blade combo, red Dash charge, red Low spinning sweep. Phase 2 also has white Thrust flurry and red Leaping overhead cut. Record which attacks you see in each phase.
- [ ] White attacks can be parried. Red attacks should hit through a parry or guard.
- [ ] Jump over the low sweep. Record whether a jump avoids it.
- [ ] Try to jump or dodge the dash charge. The spec says a player whose feet are above 1.0 m clears the charge. Record whether a small hop avoids it.
- [ ] Three perfect parries in a row should stagger her for 1.5 s. A normal parry, guard, or hit should reset that count.
- [ ] Fill her posture to 100 while HP is above 0. She should break for 2.5 s, and the deathblow prompt should appear within 2.2 m.
- [ ] Reduce her HP to 0 without a deathblow. She should enter a forced break and stay there. She should not change phase and should not shut down.
- [ ] Deathblow segment 1. She should refill to 300 HP and enter Phase 2. Deathblow segment 2. She should shut down. Record whether the segment is removed at the end of the 0.90 s, rather than at 0.40 s.
- [ ] During the 0.90 s deathblow, record whether the player can be hit.
- [ ] Note that the dummy is still in the arena and can attack, take lock-on, and take hits meant for Lian.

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
