# Unity URP first-open smoke test

> **QA Re-review 32 (main 686cd99, claude-mode f3eea4b), Jan 1, 2027:** NOT READY — stay on **45006d2**. The Sector 4 spawn double-height bug is fixed, but after the Sector 3 boss the exit requires x >= 36 while the arena floor ends at x = 24, and the post-boss printer at x = 32 is over the void.

> **QA Re-review 31 (`4816ddd`), Jan 1, 2027:** READY on static review — REX MODE can move from **`45006d2`** to **`4816ddd`**. Sector 4 squad decks now have side walls, and the simulated corner escapes are blocked. Confirm a clean Console on the first Editor open.

> **QA Re-review 30 (`3374d76`), Jan 1, 2027:** NOT READY — stay on **`45006d2`**. The Sector 3 fall planes, Sector 3 squad barriers and triggers are fixed, and the previous Sector 4 curb jump is blocked. Sector 4 squads can still be skipped by double jumping and dashing around the outer ends of their exit barriers.

> **QA Re-review 29 (`dfe121b`), Jan 1, 2027:** NOT READY — stay on **`45006d2`**. The Re-review 28 fixes work, but Sector 3's fall planes respawn the player on the main route after C1 and C2, and all six Sector 3 and Sector 4 squads can be skipped.

> **QA Re-review 28 (`34c4984`):** NOT READY — stay on **`45006d2`** for the recorded run and friend build. All 15 changed `.cs` files compile with 0 errors and all 4 Re-review 27 blockers are fixed, but `34c4984` introduces 3 new blockers: S3 `SquadSeal` 4-sided invisible walls (`Sector3ApproachBootstrap.cs:290-298`), S4 cleared squad lock barriers staying solid on Retry (`Sector4LanternWardBootstrap.cs:303-315`), and S3 lift `period` teleport (`Sector3ApproachBootstrap.cs:378-396`).


> For REX MODE on CachyOS (Arch Linux). Local corrected copy matching the game at `62a3be4` or later. This copy is not committed.

- Tester:
- Test date (actual):
- Branch and commit: `claude-mode` @ `62a3be4` or later. Write the commit you actually opened: `git rev-parse --short HEAD`
- Unity version: **6000.7.1f1** (Unity 6.7 LTS, changeset `d6f3d73be958`), from `ProjectSettings/ProjectVersion.txt`
- Machine: CachyOS (Arch Linux). No Windows PC is confirmed for this test.
- Result / bugs:

Run from a fresh checkout that has never generated a `Library/` folder. The Unity project root is the repository root: the folder containing `Assets/`, `Packages/`, and `ProjectSettings/`. Mark an item **N/A** only if the feature does not exist, and write down why.

The skeleton was hand-authored and has never been opened in the Editor. Play Mode has not been run. Record what actually happens.

## Install on CachyOS

REX MODE's PCs run CachyOS, which uses Arch's `pacman`. Do not use the Ubuntu `apt` commands or the RHEL `dnf` commands from Unity's Linux Hub page.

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
- [ ] Every tracked file and folder under `Assets/` has a corresponding `.meta` file, and every `.meta` file under `Assets/` has a corresponding asset. At `62a3be4`, all 457 `.meta` files under `Assets/` have unique GUIDs, including the Sector 1 kit (26 FBX, 5 textures, 2 materials, and 5 folders). After import, check that the Console shows no import error for the kit and that Unity did not rewrite or add `.meta` files (`git status --short`). Outside Play Mode, inspect a Sector 1 kit FBX in `Assets/_Game/Environment/Sector1/Skybridge/Meshes/`: its material should be the URP Lit `M_S1_KitAtlas`, with the atlas texture applied and no pink shader. `s1_boss_banner_frame.fbx` should also use `M_S1_GirlAccent_Swappable`. In `s1_kit_atlas_metallic_smoothness.png`, **sRGB (Color Texture)** should be off.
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

- [ ] File > Build Profiles, Scene List: these ten scenes are included and enabled, in this order: `Title`, `Opening`, `Tutorial`, `HomeBase_Printer`, `Sector1_Skybridge`, `Greybox_Arena`, `Sector3_Approach`, `Sector3_Arena`, `Cradle_Chamber`, and `Ending`, all under `Assets/_Game/Scenes/`. **Title** is scene 0. There is no separate credits scene; credits are on the Ending card.
- [ ] Open `Assets/_Game/Scenes/Sector1_Skybridge.unity`. Before Play, it contains only **Main Camera**; `Sector1SkybridgeBootstrap` builds the level, player, camera, and HUD when the scene loads.
- [ ] Open `Assets/_Game/Scenes/Greybox_Arena.unity`. **Hierarchy** is the list of objects in the scene. It contains Main Camera, Directional Light, Global Volume, ArenaFloor, WallRunWall, Platform_A, Platform_B, Platform_C, Player, TestDummy, CameraRig, CombatHud, and GreyboxArenaBootstrap.
- [ ] Before Play, **WallRunWall**, **Platform_A**, **Platform_B**, **Platform_C**, and **TestDummy** are disabled. Their names are greyed out in the Hierarchy. To check, select one and look at the **Inspector** (the panel showing the selected object's settings): the checkbox to the left of its name, at the top, is unticked.
- [ ] Select **Player**. Its Transform Position in the Inspector is X 0, Y 0.9, Z −6.
- [ ] Select **GreyboxArenaBootstrap**. In its **Greybox Arena Bootstrap** component, leave **Movement Test Mode** (`movementTestMode`) **unticked** for the default boss test. Its default is off. The bootstrap reads it only when Play starts.
- [ ] Lian, the new circular floor, and the perimeter walls are **not** saved in the scene. **GreyboxArenaBootstrap** creates them when Play starts and disables the old **ArenaFloor**. With **Movement Test Mode** off, Play start keeps **TestDummy**, **WallRunWall**, **Platform_A**, **Platform_B**, and **Platform_C** disabled. It creates **PrototypeAudio** and three squad pads south of the boss platform, around Z −32.

## Missing scripts and materials

- [ ] No GameObject shows "The referenced script on this Behaviour is missing!" or "Missing Prefab".
- [ ] Player has CharacterController, GameInputReader, PlayerVitals, ThirdPersonPlayerController, and KatanaCombatController. Tuning references are assigned: MovementTuning on the player controller, CombatTuning on vitals, combat, and the dummy.
- [ ] `Assets/_Game/Prefabs/` contains `PrinterStation.prefab`, an unused prefab with a Printer Station component. The Skybridge printer is created in code. Boss #1 is spawned in code, not from a prefab.
- [ ] `Assets/_Game/Resources/Boss/` contains `DuelistArchetype.asset`, `Lian.asset`, and `Sector1.asset`. None shows a missing script.
- [ ] Greybox materials use Universal Render Pipeline/Lit. No object is magenta.

## Start at Title: full game flow

Do this pass before the separate arena tests. Open **`Assets/_Game/Scenes/Title.unity`** by double-clicking it in the Project window, then press **Play**. Keep **Movement Test Mode** off on the arena's GreyboxArenaBootstrap for this pass.

Expected route: **Title → Hair colour → pick → Opening (Pairing Lounge cutscene and kidnapping) → Tutorial (T0) → HomeBase_Printer → Sector1_Skybridge (CP0, S1, S2, S3, CP1, printer, purple gate, CP2) → Greybox_Arena (Lian, gear-tear beat) → Sector3_Approach (Crown Spire: three tiers, S3_S1 to S3_S4, C1 to C3, printer, S3_GATE) → Sector3_Arena (Astra Titan, gear-tear beat) → Cradle_Chamber (Heptarch Engine) → 18 s ending beat → Ending and credits → Title**. The Sector 3 and Final placeholder cards are no longer in the route.

> This checklist was written from a static review of `62a3be4`. Unity was not run. That review found no blocker from Title to credits. The printer refinement charges, shared scrap material, death-card input changes, and kit materials still need the in-Editor checks below. If a blocker happens anyway, record it with the commit, and use the Editor shortcut below only to continue a diagnostic pass. A run that needed a shortcut is not a passing run.

> **Moving the player for a shortcut:** in Play Mode, press Unity's **Pause** button (the Editor toolbar pause, not Esc), select **Player**, and set Transform Position in the Inspector. Place the player 2–3 m before a trigger and walk forward into it. Only use shortcuts for the separate diagnostic tests; the timed run must be played without them.

### Title, pick, and Pairing Lounge

- [ ] The title card **Pairing Lounge** appears with **Start** and **Quit**. The cursor is visible and unlocked. No checkpoint sound plays on Title.
- [ ] Click **Start**. The **Hair colour** picker appears on Title with six swatches: Black, Brown, Blonde, Silver-white, Red, and Blue. On first use it shows **Black**. If a colour was confirmed before, it shows that saved colour.
- [ ] Use Left/Right arrows, A/D, the gamepad d-pad or left stick, or click a swatch. Each change previews the colour name. This screen has no Back button; record whether that is a problem.
- [ ] Choose a colour other than Black, for example **Blue**, and confirm once with Enter, Space, gamepad **A**, or **Continue**. Opening loads and remains on the pick screen.
- [ ] Opening shows **Pick 1 of 8**: Lian, Rhea, Astra, Noa, Kaede, Iris, Vela, and Mireille. Hovering over a girl plays a hover sound. **Confirm** is disabled until a girl is selected.
- [ ] Select a girl other than Lian, for example **Rhea**, and click **Confirm**. The 3D Pairing Lounge cutscene starts: a 5 s sweet scene, then the 22 s MVP kidnapping. The chosen girl's name appears in the cutscene lines.
- [ ] Let the cutscene finish without input. The **Kidnapping** card appears, naming the chosen girl and showing **Run seed** as eight hexadecimal characters. Write down the seed: __________. Click **Continue** or press confirm. **Tutorial** loads and the player stands at T0, (0, 0.9, 2).
- [ ] In a separate run, press any key except Esc during the cutscene. It skips to the Kidnapping card. Repeat with gamepad **A**. Then press gamepad **Start** during the cutscene: the pause menu should open and the cutscene should not skip. Press **Esc** during the cutscene: the pause menu should open and the cutscene should not skip. Resume and confirm the cutscene continues.

### Keyboard and gamepad menus

Do this before starting the main run, or afterward as a separate run.

- [ ] From Title, use **Down/Up arrows** and **S/W**. Each single press should move the highlight by exactly one item. Confirm the same with the gamepad d-pad and left stick.
- [ ] Select **Start** and press **Enter**. Repeat in another session with **Space** and with gamepad **A / Cross**. The Hair colour picker should appear and stay open; one press must not continue past it. Press confirm again: the opening screen should remain on the pick screen; one press must not also select a girl.
- [ ] On the pick screen, move to Rhea and press Enter or gamepad A to select her. Move down to **Confirm** and press once. The lounge cutscene should start and play from its beginning. If the confirm press also skips the cutscene, record a failure.
- [ ] Rest the mouse over one girl and use the keyboard to highlight another. The detail text and hover sound should not flicker between them.
- [ ] In any pause menu, move between **Resume**, **Restart checkpoint**, **Quit to title**, **Quit game**, and **Settings** with keyboard and gamepad. Resuming with Space or gamepad A should not make the player jump.

### T0 tutorial

- [ ] Tutorial builds the lane. There is one **Player**, one camera rig, and one enabled Audio Listener. The cursor locks. No object is magenta; record it if the greybox decks are magenta.
- [ ] **Protagonist model or capsule appears, and movement, lock-on, hair, and the palm VFX are fine either way.** Record which visual appears. The imported model appears if its FBX and idle have been pulled with Git LFS and its avatar is a valid Humanoid; otherwise only the capsule appears. There is only one hero visual. Walk in each direction: the hero faces the direction of movement, and the feet stay at the bottom of the CharacterController without floating or sinking. The model adds no colliders and is not moved by animation root motion. The camera follows, the player can lock on to the training Striker, and after a death or fall the same visual is still present and the player can take damage again after respawn protection ends.
- [ ] If the imported model appears, its idle loops, and the left hand is cyan and glowing. It still shows the idle pose while walking; there are no walk or run animations yet. Record any overly metallic or pink rendering, and check that no idle animation is missing.
- [ ] **Avatar valid or capsule appears.** Select the imported protagonist in the Hierarchy during Play Mode. Its Animator should show a valid Humanoid avatar and play the idle. If the avatar is missing or invalid, only the capsule should appear, and the run should continue normally.
- [ ] **Swatches change only the hair, in Title and in Pause.** On Title, choose each of the six swatches and confirm. In the tutorial, only the hair should change colour; the face, clothes, katana, and cyan left hand should keep their colours. Pause, open **Settings**, choose another swatch, and confirm: again only the hair changes. Cancel with Esc: the hair keeps its previous colour.
- [ ] **No dark seam at the nape.** Look at the back of the head where the hair meets the neck and collar, from behind and from both sides. There should be no dark line or shading break along that edge. Try a light swatch such as Blonde or Silver-white and a dark one such as Black.
- [ ] The capsule fallback has hair in the colour chosen at Title and a glowing cyan astral left hand with a cuff. Neither part is magenta. The same colour remains through every later scene, death, and restart. At 62a3be4 the imported model tints only its Hair_Tint material, so this earlier known issue should be fixed; record it if the hair does not change.
- [ ] Jump the 4 m gap at Z 12–16 and cross the 8 m gap at Z 24–32 with a jump and air dash.
- [ ] Fight the training Striker at Z 42 through the white-parry and red-dodge lessons. **Dodge a red sweep:** dash as the red sweep lands. Dodge i-frames now cover 0.00–0.20 s from the start of the dash, so an early dash should still avoid the hit. The Striker drops no scrap and plays no scrap intake effect.
- [ ] Die or fall in the tutorial. The player respawns at the last tutorial checkpoint (T0 or T0_Combat at Z 34). Record whether the training Striker resets.
- [ ] **Cross T0 and G09–G11 with single jumps.** At the 12 m gap at Z 60–72, a 4 m stepping platform is at Z 64–68, and the wall on the right is no longer runnable. Cross with two single jumps, without a wall run or double jump. Do the same at G09, G10, and G11 on the Skybridge (Z 196–208, 218–230, and 240–252): each has a 4 m stepping platform and two 4 m gaps.
- [ ] Reach Z 78. HomeBase_Printer loads. In a separate run, walk to Z 78 without doing the lessons or defeating the Striker; the exit should stay closed and show "Finish the white parry, red dodge, and training Striker."

### Home-base printer

- [ ] The player stands at (0, 0.9, 4). The HUD shows **Scrap 0**. The gold starter cache is at (−4, 0.5, 3).
- [ ] Walk onto the lift at Z 19 before collecting the starter cache. It stays closed and Sector 1 does not load.
- [ ] **The printer shows 0 charges at home.** Open the printer with **E** or gamepad **RB** before collecting scrap. The top line shows **Refinement charges 0**. Try to print Tempered Edge 0/3: it is refused with "No refinement charges. Defeat a sector boss to earn one." and stays at 0/3. The tutorial and home room should not tell you to print an upgrade. Close it with Esc; the pause menu should not open on the same press.
- [ ] Collect the starter cache: Scrap 30, added once. Cyan scrap fragments fly along constellation threads (the floor colour must NOT change) toward the hero's left hand (model or capsule) and disappear after about 0.40 s. Record whether a suction sound or metallic clink plays.
- [ ] After collecting the starter cache, open the printer again. Scrap stays 30, the printer still shows **Refinement charges 0**, and printing is still refused.
- [ ] From `51aaf25`, the home cache hint is room-wide. Before collecting the gold cache, "Collect the gold cache to open the lift." appears near the bottom of the screen from the spawn point and anywhere else in the room. It disappears once the cache is collected.
- [ ] Before any charge is earned, the printer's upgrade label reads **Needs a charge** (not "Free").
- [ ] While the printer is open, press movement, attack, dash, and jump. The player does not move or attack. Press Esc or gamepad Start: the printer closes and the game does not pause. Walk out of range while it is open: it closes.
- [ ] Stand next to the closed printer and try a deathblow on a target. The deathblow should not be blocked while the printer is closed.
- [ ] Later, after earning a charge from Lian, start a print and reload the scene before it finishes, in a separate diagnostic pass. The upgrade is granted once and only one charge is spent.
- [ ] **Confirm the lift opens without a print.** With 0 refinement charges, after collecting the starter cache and without printing, the lift turns cyan. Walk onto it at Z 19. Sector1_Skybridge loads at CP0, (0, 0.9, 2), with the same scrap and upgrades.

### Skybridge: spawn, camera, and traversal

- [ ] Sector1_Skybridge builds the level. There is one **Player**, one **CameraRig**, and one enabled Audio Listener. The player stands at CP0, **(0, 0.9, 2)**, facing +Z along the bridge.
- [ ] The cursor locks and hides. The camera is behind the player and follows when moving. **Mouse** or the right stick orbits. No floor, platform, or character is magenta, and the Console shows no errors.
- [ ] Try to walk backward at the start: the wall at Z 0 stops the player. Walk forward: the decks have solid colliders and do not let the player sink through.
- [ ] Jump the 4 m gap at Z 48–52. Cross the 8 m gap at Z 64–72 with a jump and air dash. At 8 m/s a full jump covers about 5.5 m, and adding one 5 m air dash covers about 10.5 m.
- [ ] Cross the moving platforms **FB1** (Z 92–100), **FB2** (around Z 128–140), and **FB3** (around Z 166–182). Each carries the player while standing on it. FB2 and FB3 must be at the near end to board and at the far end, or close to it, to leave.
- [ ] Cross the stepping stones between Z 196 and Z 252 with 4 m jumps. Walk down the ramp from Z 264 (Y −4) to Z 304 (Y −10) without falling through at either end.
- [ ] At Z 386, wait at X −6 on C3 and jump onto the roof of an orange car. Ride it across the 24 m gap and step off on C4 at Z 410–424.
- [ ] Cross C5. Check that traffic cars do not push the player off the deck.
- [ ] Walk off the end of S3 at Z 498. The player drops from Y −10 onto **D1** at Y −24 and keeps their HP. The camera follows down.
- [ ] Cross tunnels T1–T9 to K1. Every T gap is 4 m or 8 m; use an air dash for Z 554–562 and Z 602–610. The printer at K1 leaves the right side of the room open toward K2.

### Skybridge: squads and scrap

- [ ] Trigger S1, S2, and S3. Robots stand on the floor (about Y −9 to −10 on the upper deck, Y −24 below), not about 10 m above it. Melee attacks hit them.
- [ ] Lock on to a robot with the lock-on button. The camera targets it.
- [ ] Clear each squad and collect its scrap. Barriers close the squad deck while the squad is active and open when it is cleared. Record whether a squad can be passed without fighting, for example by jumping or dashing around a barrier.
- [ ] Each robot kill plays the same 0.40 s scrap intake, and the wallet increases only once by that robot's scrap. The HUD shows **Lv**, **XP**, and **Scrap**. XP rises by the scrap collected, plus 10 when a squad is cleared. Record the level after each squad.
- [ ] Watch later scrap intakes, after several earlier ones. The fragments and threads should still fly to the left hand for about 0.40 s. Defeat enough robots to reuse the 16 pooled fragments. Each active ScrapBit should have only one LineRenderer, and no fragment should stay frozen mid-flight. The fragments should remain cyan, not pink or untextured grey, including after changing scenes. Select a fragment: its Mesh Renderer should use a shared material whose name does not end in **(Instance)**. The floor should keep its own colour. Pause during the effect: the fragments freeze and continue after resume. No fragments remain in the Hierarchy afterward. Movement and attacks are not blocked by the effect.
- [ ] After a death during a squad, robots that were already defeated and credited do not award scrap again when killed again.
- [ ] Die during a squad. After respawn the squad is back at its first wave, and scrap already credited is not given twice.
- [ ] Fall off the bridge during a squad. The player respawns at the last checkpoint, loses 10% HP, and the squad resets.

### Skybridge: checkpoints, falls, and squad retries

- [ ] Touch CP1 and CP2. Each plays the checkpoint sound once.
- [ ] Walk back through CP1 after touching CP2, then fall. The player respawns at CP2, not CP1.
- [ ] Walk along the side of the CP1 trigger and record whether CP1 can be missed.
- [ ] At the gate, CP2 respawns the player at (0, −25.1, 642), clear of the gate trigger. Respawn there and confirm the gate does not reload the arena immediately.
- [ ] Fall off the bridge. The player respawns at the last checkpoint and loses 10% HP.

### Skybridge: printer at K1

- [ ] Open the printer. Before defeating Lian it still shows **Refinement charges 0**, and printing is refused.
- [ ] While open, gameplay input is blocked. Pause while it is open closes it instead of pausing.
- [ ] A denied purchase shows the reason: locked, maxed, or not enough scrap.

### Boss gate and Lian

- [ ] Enter the purple gate. Greybox_Arena loads with Lian. The player stands at (0, 0.9, −6).

- [ ] Defeat Lian with two deathblows. The first deathblow goes to Phase 2 without a gear-tear beat. After the final deathblow ends (about 0.90 s), a **2.5 s gear-tear beat** plays. At 2.5 s the camera moves back over 0.5 s, and then **Sector3_Approach** loads once. No Sector 3 placeholder card appears.

- [ ] During Lian's phase transition, pause for at least 3 s and resume. Record whether the transition continues or jumps ahead.
- [ ] **Die to Lian and Retry.** A **Defeated** card appears after about 0.5 s, showing Lian's phase and remaining HP. Press **Retry**, or Enter, Space, or gamepad A. The player returns in the arena at (0, 0.9, −6) with full HP and 0 posture, and Lian restarts at Phase 1. The player is no longer sent back to Sector1_Skybridge.
- [ ] Use Reversed Tide, then die before its 4 s cooldown ends, preferably during the move itself. Retry: the interrupted move does not resume by itself, and pressing V starts a fresh quick draw.
- [ ] Die again. When the Defeated card appears, press Esc and then gamepad Start. The pause menu should not open. Press Enter, Space, or gamepad A: only Retry happens, time returns to normal, and the player and boss move. Pause again after Retry: the pause menu opens normally.
- [ ] If you manually pause and the player dies in the same moment, Retry should still close the pause state and restore normal time. Also check that Esc still closes the printer when the death card is not showing.

### Gear-tear beat after Lian and Astra

- [ ] During the beat, the camera cuts to the hero's cyan astral left hand (model or capsule) and the boss's signature gear. At about 0.90 s the gear disappears and the boss changes colour; at about 1.30 s the scrap is awarded. Subtitles show the boss's reaction and defeat line.
- [ ] Try to move, jump, dash, and attack during the beat. The player does not act and takes no damage from attacks. On the next scene, the player can move, can take damage again, and the camera follows normally.
- [ ] Write down Scrap before the final deathblow. After Lian, Scrap has increased by **80**; after Astra, by **120**. Each reward is added only once.
- [ ] On the first viewing (before this girl's beat has ever finished on this machine), repeatedly press Enter, Space, other keys, and gamepad A. The beat does not skip and plays the full 2.5 s plus the 0.5 s return.
- [ ] In a separate diagnostic run, pause during the beat for at least 3 s. The camera, subtitles, and timing freeze. Open **Settings**, change or cancel a hair colour, and return to the pause menu: the beat stays frozen. Resume: the beat continues from where it stopped, and gameplay input should remain locked until it ends. Try to move and attack after resuming: the player should still not act.
- [ ] In a separate diagnostic run, note Scrap before the final deathblow. During the beat, before the scrap is awarded (within the first 1.3 s), pause and choose **Restart checkpoint**. The arena should grant the missing boss scrap and gear once and load the next scene. The next scene should load only once.
- [ ] Repeat the reload check after the scrap has been awarded (after about 1.3 s). The next scene should load once, and the reward must not be added a second time.
- [ ] In a separate diagnostic run, pause during the beat and choose **Quit to title**. Title appears. Start a new run: Scrap is 0, no pending gear-tear beat occurs, and the player can take damage.
- [ ] After Lian's gear-tear, open the printer at the Sector 3 approach: it shows **Refinement charges 1**. Print Tempered Edge once. Click Print repeatedly during printing: Tempered Edge becomes 1/3 only, charges become 0, and Scrap is not deducted. A further print is refused for lack of charges.
- [ ] Die and Retry, or restart the checkpoint, in the next sector: the printed upgrade remains and no extra charge appears. Start a new run from Title: the home printer again shows **Refinement charges 0**.
- [ ] When the Titan shuts down, its remaining projectiles disappear. No projectile hits the player during the beat. If the player falls to their death during the beat, re-enter the arena: the missing reward should be granted once and the next scene should load.
- [ ] Repeat viewing: once a boss girl's beat has finished, later runs remember it. In a separate run against the same girl, pressing a key before 0.50 s must not skip it; after 0.50 s, one press should grant any missing reward once and load the next scene once. Controls and damage should be normal in the next scene.
- [ ] The Heptarch Engine has no gear-tear beat and goes directly to the 18 s ending beat.


### Sector 2 Foundry (Sector2_Foundry), from 45da707

- [ ] After Lian's gear-tear, Sector2_Foundry loads. The player stands at (0, 0.9, 4). Double jump is already unlocked.
- [ ] G1 is a 12 m gap, edges Z 46 and Z 58. Try single jump plus air dash: it should fall short (about 10.54 m). Cross with double jump plus air dash (about 13.92 m).
- [ ] Fall into G1. The player respawns at S2_G1, (0, 0.9, 42), before the gap, and loses 10% max HP. Repeat falls until HP reaches 0. The Defeated card appears. Retry returns to the checkpoint with full HP.
- [ ] Fight S2_S1 and S2_S2. Optional cache S2_O1 is at (−12, 5.5, 90). From `eb4072c`, a step block at (−12, 2, 90) sits between the staging platform and the cache platform. Jump onto the step, then double jump onto the cache platform and collect 30 scrap. Check that the step does not trap the player.
- [ ] Slot 2 boss: Iris, unless Iris was picked, in which case Rhea. A Rhea pick or a Noa pick fights Iris. The boss has 2 × 280 HP. Die and Retry: the boss resets to segment 1. Record the name on the death card and compare it with the lineup.
- [ ] If Lian was picked, the Sector 1 arena boss is Kaede. Defeat Kaede and confirm the gear-tear starts and Sector 2 loads.
- [ ] After the Sector 2 gear-tear, acrobatics is unlocked. The beat does not load Sector 3.
- [ ] G2 is a 20 m wall-run gap. Wall-run the left wall, wall-jump, and air-dash diagonally toward the right wall. Wall-run the right wall, wall-jump, and air-dash toward the landing. The static sim crosses this way and lands about 0.46 m from the left edge of the landing.
- [ ] Repeat G2 while holding forward and without dashing. The wall jump is expected to reattach to the same wall, and the player falls before the landing. A fall returns to S2_A1 at Z 182. Log it if the dash sequence also fails.
- [ ] At the dive edge, Z 216, drop to the hard floor at Y −8. Press Jump during the dive to self-catch. An uncaught dive of 6 m or more costs 25% max HP.
- [ ] Walk to the exit portal at Z 230, Y −8. Sector3_Approach loads at S3_Start, (23.96, 0.9, 1.41). If acrobatics is not unlocked, the portal does not load Sector 3.
- [ ] Die or reload after the grant, before the exit. Acrobatics stays unlocked, Iris does not respawn, and the exit still opens.

### Crown Spire changes from 45da707

- [ ] Lift L1 is gone. Drop from T1_Start to the hard floor at Y −8. Lift L2 is still there.
- [ ] Lift L3 is gone. Jump to the left wall of the wall-run gate and ride it to the end. The static sim lands on R2_Deck at Y −40, about 1.07 m from the nearest edge, not on T3_Land. If the player falls past R2, stop and log it.
- [ ] Squad S3_S4 is gone. S4_Deck is open passage.

### Windows workflow and installer, friend build only

- [ ] Run **Build Windows playtest** manually on claude-mode. It is workflow_dispatch only.
- [ ] Confirm the run used Unity 6000.7.1f1, StandaloneWindows64, and an LFS checkout, and that no secret value appears in the log.
- [ ] Download the draft release. Prefer it over Actions artifacts, because the repo is public.
- [ ] The friend build may be the installer or the portable ZIP. Do not upload the installer, or a ZIP that contains the installer, to the jam itch.io page. The jam upload is one ZIP of the plain build folder.
- [ ] Send the friend build only to friends who are not jam members. Do not ask jam members to playtest.

### Crown Spire descent (Sector3_Approach)

- [ ] On first entry, the player stands on **T1_Start** at about (23.96, 0.9, 1.41). Record the position.
- [ ] Walk off a deck on tier 1. The player should respawn at the last checkpoint and lose 10% HP. The fall plane is Y −24 before C1, Y −38 from C1 to C2, Y −54 from C2 to C3, and Y −60 from C3 to the tip.
- [ ] Continue past C1 to **T2_DashLand** and **S2_Deck** (floor Y −30), before C2. The player should stand there without respawning. Falling off these decks should respawn the player at C1.
- [ ] Continue past C2 to **T3_DashLand** and **S3_Deck** (floor Y −46), before C3. The player should stand there without respawning. Falling off these decks should respawn the player at C2.
- [ ] Ride lift **L1** from Y 0 to Y −8, **L2** from −16 to −24, and **L3** from −32 to −40. Each holds at the top, travels down, holds at the bottom, and returns. Each lift should hold about 1.5 s at the bottom before returning.
- [ ] On tiers 1 and 3, cross the energy ring deck or take the side bypass. A ring deals 10 damage once per cycle. Its set 7 sounds play: warning, spawn, active loop.
- [ ] Take the ramps and the 4 m and 8 m jumps on each tier. Each landing is 2 m lower.
- [ ] Fight squads S3_S1, S3_S2, S3_S3, and S3_S4. Robots stand on the deck. Barriers close the deck during the fight. Record whether a squad can be bypassed.
- [ ] Touch C1, C2, C3, and S3_CP1. Walk back to an earlier checkpoint and fall; respawn should stay at the later one.
- [ ] At the tip, use the printer on K1. It shares the run's refinement charges.
- [ ] Enter the gate at Z 52–53. Sector3_Arena loads.

### Astra Titan (Sector3_Arena)

- [ ] The player stands at (0, 0.9, −18). The Conductor is the Sector 3 girl drawn for this run (Astra, Iris, or Vela). Lock-on targets her.
- [ ] Fight three segments of 320 HP. After each non-final deathblow the Titan grows over about 2.4 s. Set 7 Titan sounds play.
- [ ] In Phase 3, the giant punch slows time to 0.2 for the parry window. Pause during the slow motion and resume: the slow motion returns, and afterward time returns to normal speed.
- [ ] Hit the exposed core and gauntlet. Hits on the exposed core and gauntlet should damage the boss.
- [ ] Die to the Titan. The player returns to Sector3_Approach at S3_GATE, (23.81, −47.1, 50), on the K2 deck. Re-enter the gate: the Titan is back at Phase 1, full HP, normal size, and normal time.
- [ ] After the final deathblow, the Titan shrinks back to human size. When the shrink ends (about 2.10 s after the deathblow began), the same **2.5 s gear-tear beat** plays and awards **120** scrap once. At 2.5 s the camera moves back over 0.5 s, and then **Cradle_Chamber** loads once. Run the checks under **Gear-tear beat after Lian and Astra**.

### Heptarch Engine (Cradle_Chamber)

- [ ] The player stands at (0, 0.9, −17.5) on the 40 m floor. Five plinths with holograms stand around the room. The engine is at (0, 6, 12).
- [ ] Lock on to the engine. Fight three segments of 360 HP. The core is exposed after each break; deathblows remove segments. Hits on the exposed core should damage the boss.
- [ ] Die to the engine. The player should respawn at (0, 0.9, −17.5), on the floor. The engine should reset to Phase 1 with full HP and normal time.
- [ ] Walk off the floor edge. Record where the player respawns.
- [ ] Win with the final deathblow. No gear-tear beat plays and no refinement charge is added. The 18 s ending beat starts: the cradle opens at 2.5 s, the chosen girl appears at 4.5 s, the light shifts red at 12 s, and the screen fades to black in the last 0.4 s. Then **Ending** loads.
- [ ] Pause during the ending beat. It stops, and continues after resume.

### Ending, credits, and new game

- [ ] The Ending card uses the chosen girl's name and includes **Credits**. Click **Back to title** or press confirm. The title appears with a visible cursor.
- [ ] Open the **DontDestroyOnLoad** section of the Hierarchy: there is exactly one **FlowBootstrap**, one **RunState**, one **PauseMenu**, one **PrototypeAudio**, and one **FlowAudio**. Each scene has only one active Audio Listener.
- [ ] Click **Start** again. The pick screen has no previous selection. Choose a different girl and confirm. Scrap is 0, upgrades are gone, the starter cache is present again, cleared squads return, and movement and combat run at normal speed.
- [ ] Optional: start another run choosing **Lian**. Confirm the run still reaches the Lian fight.

**Hair note:** the confirmed hair colour is also saved in PlayerPrefs (`hero.hair`). A new game shows the Hair colour picker with the last saved colour, not reset to Black. To test the Black default, use a fresh environment or record that the saved colour appeared.

**Seed note:** each confirmed run generates a new random seed automatically. There is no field for entering or reusing a seed. The seed was shown on the old kidnapping card, in the pause menu during a run, and on the Ending card. Death, retry, and **Restart checkpoint** keep the same seed. Write it down when reporting a bug.

### Timed run (stopwatch, in the Editor)

Use a separate, fresh run and play normally without Editor shortcuts.

- [ ] Start a stopwatch when clicking **Start** on Title, before the Hair colour picker. The time spent choosing hair counts as part of the run. Record splits below. Keep pauses recorded separately.
- [ ] Stop the stopwatch when the Ending and credits appear.

| Split | Actual time |
|---|---|
| Start on Title → hair colour confirmed | |
| Hair colour confirmed → lounge cutscene ends | |
| Enter Tutorial → enter HomeBase_Printer | |
| Leave home lift → enter Sector1_Skybridge | |
| S1, S2, S3 cleared | |
| Lian defeated | |
| Enter Sector3_Approach → S3_GATE | |
| Astra Titan defeated | |
| Heptarch Engine defeated | |
| Ending and credits | |

- [ ] Record falls and deaths: ______. Record whether any squad was skipped: ______.
- [ ] Compare the actual total with the official FAQ: "Provide at least 15 minutes of gameplay with a clear start and finish." QA's run-length figures are untimed estimates. Result: **Pass / Fail** ______.

### Timed-run proof for the FAQ minimum (OBS capture by REX MODE)

This is the real timed run. It must be a Windows or Linux player build if one exists, otherwise the Editor, and it must be played from Title to credits without shortcuts.

- [ ] Build or commit tested: `git rev-parse --short HEAD` = ________. Build name or version: ________.
- [ ] Start OBS and record the whole screen. Show the system clock in the recording, or note the clock time when recording starts.
- [ ] Start on **Title**, click **Start**, start timing immediately before confirming the Hair colour picker, and play the full route to the **Ending** card with credits. Do not cut the recording.
- [ ] Start stamp (Title, Start clicked): ________. End stamp (credits visible): ________. Total: ________.
- [ ] Death count: ________. Falls: ________. Pauses and total paused time: ________. Squads skipped: ________.
- [ ] Save the video file name: ________. Keep it with the dated work records.
- [ ] Pass only if the total from Title to credits is at least 15 minutes and the run has a clear start and finish. Official FAQ: "Provide at least 15 minutes of gameplay with a clear start and finish." Whether menu and cutscene time counts is unconfirmed.

### Run #28 starter moves, buffering, and levels

- [ ] Light attacks step the hero forward about 0.3 m, and the third light and heavy attacks about 0.5 m. The step stops before a wall.
- [ ] **Confirm Reversed Tide's 4 s cooldown.** Press **V** or gamepad **D-pad Right** while grounded. After a short wind-up the hero steps forward about 1.5 m and strikes. Press it again immediately: nothing happens. After about 4 s it works again. It does not start in the air. From level 7 the cooldown should be 3 s.
- [ ] Press V during the 0.12 s deathblow hit-stop, or press dash during it. The action should happen when the freeze ends, not be lost.
- [ ] After defeating Lian, the gear-tear grants the double jump. In Sector 3, press jump again in the air: the hero jumps a second time, once per airtime. Wall run stays locked in the current MVP flow.
- [ ] Level-ups raise max HP by 10 and max posture by 5 per level, and restore the gained HP. Level 2 is at 60 XP.

### Pause, Esc, and quit

Click inside the Game view before pressing keys.

- [ ] Start from Title and begin a run as above. In Skybridge or the arena, press **Esc**. The **Paused** menu shows **Run seed**, **Resume**, **Restart checkpoint**, **Quit to title**, **Quit game**, and **Settings**. The cursor becomes visible, and a pause sound plays. Moving platforms, traffic, and enemies stop.
- [ ] **Confirm the shake toggle.** The pause menu has a **Shake: On** button below Settings. Click it to turn shake off, resume, and land a heavy hit or the third light hit: the camera should not shake. Pause again and turn it back on; the shake returns. The setting is saved between sessions.
- [ ] With the keyboard, pause and press Up or W once: focus wraps from Resume to the Shake item and highlights it. Press Enter or Space once: Shake toggles once and the menu stays paused. Repeat with a gamepad: D-pad up or left stick up, then gamepad A. Use Down or S to move through all six items and confirm each one is reachable.
- [ ] While paused, move the mouse, press movement, jump, dash, attack, parry, deathblow, and lock-on keys, and try the gamepad. The player does not move or act, and the camera does not rotate.
- [ ] In the pause menu, choose **Settings** with mouse, keyboard, or gamepad. The same Hair colour picker opens and the game stays paused. Move, jump, and attack: nothing happens in the game.
- [ ] Change the preview, then press **Esc** or gamepad **Start**. The pause menu returns with **Settings** highlighted, still paused, and the hair keeps its previous colour.
- [ ] Open **Settings** again, choose another colour, and confirm with Enter, gamepad **A**, or **Apply**. The pause menu returns and the capsule hero's hair changes to that colour (known issue: the imported model's hair does not change); the game stays paused. Choose **Resume**: time, cursor, and controls return to normal.
- [ ] Change the hair back to the original colour through **Settings**, or note the colour now in use. Stop Play Mode once while the Settings picker is open, then start Play Mode from Title again: the game is not frozen and accepts input.
- [ ] Click **Resume**. The cursor locks and hides again, and the game continues at normal speed. The player does not attack. Click once more after resuming: a light attack should now happen normally.
- [ ] Pause and resume again with **Esc**. Do the same once with the gamepad **Start** button if a gamepad is available. Resume once more with keyboard and gamepad confirm from the highlighted **Resume** item; the player should not jump. On both the pick screen and a later card, Esc pauses and the cursor stays visible after resuming.
- [ ] Press Esc during Lian's first intro, wait a few seconds, and resume. The intro should continue from where it stopped.
- [ ] During Lian's phase transition after the first deathblow, pause for at least 3 s and resume. The transition should continue for its remaining time instead of starting Phase 2 immediately.
- [ ] Die in the directly opened **Greybox_Arena** so the retry intro plays in that scene. After 0.5 s, press **Esc**; the game pauses and the retry intro is not skipped. Press Esc again to resume; the intro continues. Repeat with gamepad **Start**. Another allowed key still skips the retry intro.
- [ ] Pause in Skybridge at CP0 and click **Restart checkpoint**. Sector1_Skybridge reloads at CP0 with the same chosen girl and seed. Repeat at CP1.
- [ ] Pause in Sector3_Approach, Sector3_Arena, and Cradle_Chamber and click **Restart checkpoint**. The same scene reloads at its checkpoint for that scene. In Sector3_Approach before any Sector 3 checkpoint, record where the player appears.
- [ ] Buy or collect scrap, then pause and click **Quit to title**. The title appears, the cursor is visible, and the old run is cleared. Start another run: scrap is 0, upgrades are gone, and movement and combat run at normal speed.
- [ ] Stop Unity Play Mode once while paused, and once while the printer is open. Open Title and press Play again. Esc should still open the pause menu, and a new run should accept gameplay input. The project disables domain reload, so record any leftover state.
- [ ] On the title screen, click **Quit**. The keyboard and gamepad can also highlight **Quit**. In the Unity Editor, Play Mode should stop. Start Play Mode again, press **Esc**, and click **Quit game**; Play Mode should also stop. In a Windows player, if one has been built, these buttons should close the application.

### Audio checks for the printer

- [ ] In a run, listen at the printer: opening, closing, accepted purchase, printing, and completed printing each play their set 6 sound. A denied purchase plays the UI error sound. If the print animation is skipped, the printing sound stops and the completion sound plays.

## Arena test setup

Stop Play Mode and open **`Assets/_Game/Scenes/Greybox_Arena.unity`** directly to run all remaining tests in this file. When Play starts in this scene without a run, defeating Lian does not load the next scene.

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
- [ ] The title, pick screen, cards, and pause menu use IMGUI. No EventSystem is expected, and none should be duplicated. The new menus use the mouse and do not need an Input System UI module.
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
| Pause / resume | Esc | Start |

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

- [ ] Outside Play Mode, select `Assets/_Game/Resources/Audio/AudioClipBank.asset`. The Inspector should show clips in every field, with no missing references, including the printer clips and **uiError**, **Enemy Block**, **Enemy Armored Hit**, **Player Guard**, and **Glaive Swing**. Preview one clip from each of `Assets/_Game/Audio/sfx/2027-01-01-set3/`, `2027-01-01-set4/`, `2027-01-01-set5/`, and `2027-01-01-set6/` under `Assets/_Game/Audio/sfx/`.
- [ ] Press Play. The Hierarchy contains one **PrototypeAudio** object, and a checkpoint sound plays.
- [ ] Listen for a bright chime on a white attack and a low alarm on a red attack. During a three-hit white Blade combo, each of the three hits should have its own chime; the delayed third hit should use the longer telegraph sound. Each of Lian's swings should play a glaive swing sound when the attack becomes active. Lian's red low spinning sweep should also play a scrape sound with the red alarm.
- [ ] Listen for sounds on a normal parry, perfect parry, guard, and a hit taken by the player, and on both deathblows. The first deathblow should also start a longer transition sound. The final deathblow should play the boss shutdown sound, which is different from the first deathblow impact. A hit on Lian during her 1.0 s armor should play the armored-hit sound, not a clean katana hit.
- [ ] Die once and confirm a respawn sound plays.
- [ ] Check that the Console shows no audio import errors.

## Death and retry

Restart Play Mode for a fresh attempt. Leave **Movement Test Mode** (`movementTestMode`) off.

- [ ] During Phase 1, parry or hit Lian a few times so she gains posture or loses some HP, then lock on to her with **Middle mouse**.
- [ ] Let Lian hit you without parrying until your HP reaches 0. A **Defeated** card appears after about 0.5 s. Choose **Retry**. The player respawns in place at the checkpoint `(0, 0.9, −6)`.
- [ ] The player returns with full HP, 0 posture, and 0 Focus. Lian returns to `(0, 0.9, 0)`. Her HUD shows Phase 1, segment 1, 300/300 HP, 0 posture, and perfect streak 0/3. No old attack telegraph remains.
- [ ] **Retry intro, without skipping:** do not press any key. The intro lasts about **2.67 s**, and the nameplate appears immediately. After retrying, press an attack key only after 2.67 s if you want to time the full intro.
- [ ] After the retry intro, let a normal attack hit you. The player should take damage, which shows that respawn and intro invulnerability ended.
- [ ] On another retry, skip the intro as soon as possible after 0.5 s and try to get hit during the first second after respawning, for example by enabling **TestDummy** during Play Mode and placing it nearby beforehand. The player should remain invulnerable for 1 s after respawn. If no hit can land in that time, mark this check as not tested.
- [ ] Check lock-on after respawn. Lock-on should be cleared, and the camera should face the direction the player faces. Pressing middle mouse once should lock on again.
- [ ] Kill-and-retry again during a boss telegraph or active attack. The old attack should be cancelled, and the respawned player should not be hit by it.
- [ ] Advance Lian to Phase 2 with a deathblow, then die again. Lian should return to Phase 1, segment 1, at full HP.
- [ ] Retry once more and press a keyboard key other than **Esc** shortly after 0.5 s into the retry intro. The intro should end early. A key pressed during the first 0.5 s should not skip it.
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

These are ArchWiki notes, not confirmed on REX MODE's machines:

- Crash log: `$HOME/.config/unity3d/Editor.log`.
- If Unity crashes while loading a project, ArchWiki says users have reported that unsetting `GTK_IM_MODULE` prevents the crash.
- If no window opens and the desktop is reported as 0 x 0 on Wayland, ArchWiki says to try `SDL_VIDEODRIVER=x11`.
- If Unity fails to save preferences, ArchWiki says to create `~/.local/share/unity3d`.
- If the project says another Unity instance has it open, ArchWiki says to delete the project's `Temp` folder after Unity has closed.

## Sign-off

- [ ] All failures are recorded with the commit, steps to reproduce, expected result, and actual result.
- [ ] Add today's dated entry to the work record with the commit tested and the smoke-test result. Use the actual date. Do not backdate it.

### Hero props, from 9490059

- [ ] In Sector 1, the printer core replaces the cyan column of the K1 printer, and the gate seal is on the boss gate. Walk the route past both. The printer core is solid but beside the lane. The gate seal does not block the gate.
- [ ] In Sector 2, the printer core is on both printers, the gate seal is on the boss gate, and the crucible gantry and stack chunk are off the lane to the right. None of them blocks G1, G2, the Iris arena, or the exit.
- [ ] The Console shows no missing script or missing mesh for the hero props.


## Re-review 23 checks (ff1656e), Jan 1, 2027

Standing check, do this first: for every boss the lineup can reach, break the boss and confirm the deathblow prompt appears and the deathblow finishes the segment. Cover Lian or Mireille, Kaede if Lian was picked, Iris or the Rhea/Noa stand-in, Astra or Vela, and Heptarch. At ff1656e, Iris and Kaede are expected to fail this check (KatanaCombatController.cs:520-542). Also parry a white attack from Iris and from Kaede and confirm their posture rises.

1. Sector 2: break Iris (or Rhea/Noa). If no DEATHBLOW prompt appears, stop and log a soft-lock.
2. Sector 1, Lian pick: break Kaede. If no DEATHBLOW prompt appears, stop and log a soft-lock.
3. HUD: confirm Iris and Kaede show HP, posture, and the white/red label. At ff1656e they do not (CombatHud.cs:64-130).
4. G2: wall-jump, then air dash toward the opposite wall, twice. The landing is 7.5 m wide. Do not expect a no-dash crossing.
5. Final approach: walk from the spawn at Z -76 through the two squads and the vestibule. Confirm the player can pass Z -20 into the chamber. At ff1656e, CradleWall_12 is invisible but still solid.
6. If the chamber is entered, confirm the seal door closes, Heptarch starts, and after the final deathblow the ending beat leads to the Ending card, credits, and Back to title.
7. Audio: listen for Iris, Kaede, katana layers, telegraphs, and intake. Note missing or silent clips.
8. Do not include docs/playtest/playtest-feedback-form.md in the jam ZIP.


## Re-review 24 checks (fe80b3a), Jan 1, 2027

1. Open the project and confirm the Console has no compile errors from Assets/_Game/Tests/Game.Tests.asmdef. At fe80b3a this assembly has no reference to the game scripts.
2. Standing check: for every reachable boss, break it and confirm the deathblow prompt appears and the deathblow works. Cover Lian or Mireille, Kaede on a Lian pick, Iris, Rhea on an Iris pick, Noa, Astra or Vela, and Heptarch. Parry one white attack from each and confirm posture rises. Confirm each boss has a HUD bar.
3. Cradle: from FINAL_GATE, walk through the entrance and confirm Heptarch starts. Retry at FINAL_GATE and walk in again. Finish Heptarch and confirm Ending, credits, and Back to title.
4. Level 4: hold Heavy for 0.60 s and release for the charged heavy. Release early for a normal heavy. Hold Heavy through pause, hit stop, a deathblow, and death, then confirm the next attack still works after Retry.
5. Levels 3, 5 and 6: confirm Light 4, air attacks, and the riposte unlock, and that a new run starts at level 1.


## Re-review 25 checks (629bd34), Jan 1, 2027

1. Open the project and confirm the Console has no compile errors. Confirm no .asmdef remains. In Window > General > Test Runner, Edit Mode, confirm CradleEntranceTests and DeathblowPromptTests appear and pass.
2. Standing check: break and deathblow every reachable boss, including Mireille in slot 1 and Vela in slot 3. Confirm the prompt, the deathblow, the HUD bar, and the gear-tear or ending.
3. Titan: deathblow Astra or Vela into phase 2 and phase 3, including during hit stop and after a pause, and confirm the transition finishes.
4. Locked squads: clear S2_S1, S2_S2, FINAL_S1 and FINAL_S2 and confirm the entry and exit barriers open. Die inside one and confirm Retry lets the squad restart.
5. Sector 3 signatures: after the Sector 3 gear-tear, fire Pocket Astrolabe or Field Prism. Confirm a new run does not keep it.
6. Noa debug spawn: in the Editor, F7 may spawn Noa. A release player build must not show "Spawn Noa (debug)".


## Re-review 26 checks (45006d2), Jan 1, 2027

1. Open the project and confirm the Console has no compile errors.
2. Rhea: fight through phase 1, the phase transition and phase 2, including an uppercut or flurry finisher that holds before the hit. Pause, die and Retry during that hold, and confirm movement and attacks still work and the phase returns to 1. Break her, deathblow her, and confirm Sector 2 gear-tear.
3. Heptarch: break the core, deathblow each phase, and confirm the ending, credits and Back to title. In the MVP build, confirm no missiles.
4. F9: press F9 while paused, on the death card, during a deathblow and during the ending. Confirm pause, resume, Retry and the cursor still work. With keyboard and gamepad, move through every pause item, including Shake and Hide ending subtitles.
5. Sector 1: pause during the phase-transition deathblow and confirm the transition is not cut short.
6. Friend build: confirm the pause menu has no "Spawn Noa (debug)" item and F7 does nothing.
7. Parkour clips: select each Hero_* FBX and confirm the Rig is Humanoid. They are not used by the controller yet.
8. Run Tools > P0 Import Check (read-only) and send p0_import_check_report.txt (path: the Unity project root, next to Assets). It lists only the batch 1 clips named in lowercase, hero_* (for example hero_idle_combat, hero_walk). The parkour Hero_* clips are skipped on purpose. If the report says "FAIL no hero_*.fbx", report it. Run Tools > P0 Apply Import Settings only if asked; it shows a confirm dialog, reimports the hero_* FBXs and writes p0_import_report.txt.


## Re-review 27 checks (ee93c44, NOT READY — verify after fixes), Jan 1, 2027

1. Pick any girl other than Miyako, beat Sector 3 and confirm the gear-tear loads Sector4_LanternWard (currently blocked by RunState.cs:151).
2. Lantern Ward corridor: clear S4_S1, S4_S2 and S4_S3, cross the S4_C1Lane -> S4_Landing 8 m gap with double jump, and confirm entrance into S4_Arena is not blocked by an invisible wall (currently blocked by S4_Wall_12).
3. Miyako: parry Staff and Sweep and confirm posture builds and curse stacks clear (currently broken — missing ParryResolver subscription). Confirm lethal-heal HP bar flashes lime-green for 1 s before killing. Defeat Miyako, confirm gear-tear grants Lantern Exchange and 1 RefinementCharge, and confirm post-boss printer works.
4. Drop shaft: walk past Z 218.5 into the shaft, confirm teleport and landing load Cradle_Chamber (currently blocked by S4_Wall_0, CharacterController teleport and y <= -81.1f threshold). Test Pause > Restart checkpoint from S4_CP3 and confirm no soft-lock.
5. Miyako picked: confirm Pick 1 of 9 works, Sector 4 is skipped, plinth 5 lights in Cradle_Chamber, and Heptarch uses the shared intro line.

## Re-review 29 checks (dfe121b, NOT READY — verify after fixes), Jan 1, 2027

1. Sector 3: pass checkpoint C1, continue down to the −30 deck at S3_S2, then pass C2 and continue to the −46 deck at S3_S3 and the −48 checkpoint C3. The player must not be respawned while standing on the route. Step off the edge once in each section and confirm a real fall still returns to the last checkpoint.
2. Ride the Transfer lift, L2 and L3 from top to bottom and watch a full cycle. Movement should be continuous. At the S3-B 12 m gap, confirm "Double jump, then dash." appears.
3. For each of S3_S1, S3_S2 and S3_S3: entering the trigger must close the entrance; the exit must already be closed. Dash into a closed barrier and confirm it blocks. Try double jumping from the 1 m combat pad and the 2 m barricades; confirm neither clears a barrier. Clear the squad and confirm both barriers open.
4. For each of S4_S1, S4_S2 and S4_S3: try to leave over the 1 m curb beside the exit gate and confirm the full deck width is locked. Try jumping past the entry trigger from the incoming lane curb.
5. Clear one squad in each of Sector 3 and Sector 4, then die and retry before the next checkpoint; repeat with Pause → Restart Checkpoint. The cleared squad must stay cleared and both barriers open. Die during another squad fight and confirm the squad resets with the entrance open and exit closed.
6. Sector 4 lanterns: confirm the cleanse lanterns are dim at the start, glow when the player is cursed, and that the lantern posts dim as Miyako progresses.
7. Run Tools > P0 Import Check. It should list all 10 new clips from batches 2 and 3 (`hero_mantle`, `hero_respawn`, `hero_strafe_l/r`, and the six combat clips). Their `clipAnimations` are currently empty, so the check is expected to ask for P0 Apply Import Settings. Run Apply only if asked. Do not wire the combat clips until the protagonist rig has `Katana_Hand` and `Katana_Hip`.

## Re-review 30 checks (3374d76, NOT READY — verify after fix), Jan 1, 2027

1. On the first Editor open, confirm the Console has no errors. In Window > General > Test Runner, run EditMode tests and confirm CradleEntranceTests and DeathblowPromptTests appear and run.
2. Sector 3: repeat the descent through C1 and C2. At each of S3_S1, S3_S2 and S3_S3, check that walking across either side of the deck starts the squad. Try the 1 m combat pad and 2 m barricades against the 6 m barriers. Walk through each deck after clearing it and complete the S3-C wall run.
3. For each of S4_S1, S4_S2 and S4_S3, confirm S4_LockSpan covers the full deck. Try jumping over the curb beside the gate, and try jumping outward off either side corner near the exit, then double jumping and dashing back to the exit lane. The last maneuver succeeds in the 3374d76 simulation.
4. After clearing each Sector 4 squad, confirm the parent barrier and its S4_LockSpan child both disable. Before the next checkpoint, die and Retry, then use Pause → Restart Checkpoint; the cleared exit must stay open. Start another squad and die, and separately fall, mid-fight; Retry must reset that squad with the entry open and the exit closed. Repeat with Restart Checkpoint during a fight.

## Re-review 31 checks (4816ddd, READY on static review), Jan 1, 2027

1. For each of S4_S1, S4_S2 and S4_S3, walk in along the central lane and back out before triggering the squad. The side walls are already active, but the entrance must be open.
2. Trigger each squad and try to leave around both corners of the exit and around the entry. The side walls must meet both locks without gaps.
3. Clear the squad and confirm both side walls disable with the exit. Before the next checkpoint, die and Retry, then use Pause → Restart Checkpoint; the cleared squad's locks and side walls must remain disabled.
4. Die or fall during another Sector 4 fight and confirm the squad resets with the entry open and the exit and side walls active.
5. From the S4-C1 lane, optionally double jump to the S4-O1 cache, return, and cross the 8 m gap. Later, confirm the drop shaft is unobstructed.

## Re-review 32 checks (686cd99 / f3eea4b, NOT READY), Jan 1, 2027

1. After the Sector 3 boss gear-tear, walk east through the exit arch. The floor ends at x = 24. Confirm whether the player can reach x >= 36 without falling, and whether the printer at x = 32 can be used. Static review: walking and jumping without a dash miss; a jump plus air dash can reach x = 36 in the air.
2. In Sector 4, confirm all 18 squad robots stand on the decks, not under them. Feet are about 0.8 m above the deck.
3. Retry Miyako and confirm she is not floating. Dash through a ward lantern while cursed and confirm the 8 s cooldown.
4. On claude-mode, from Sector 2 onward, watch a Gunner rifle beam: red sight, lock, and a sideways dash out of the lane. Sector 1 Gunners should still fire white shots.


## Re-review 33 checks (ab4bf66 / 3e4b81c, READY), Jan 1, 2027

1. After the Sector 3 boss gear-tear, walk east across the two exit bridges. Confirm the deck is continuous from x 24 past x 36, the rails keep the player on the bridge, and the next scene loads only after the boss is dead.
2. Stand on the bridge near x 32 and use the post-boss printer. Confirm the printer does not block the lane to x 36.
3. Fall off the bridge if possible and confirm the fall plane respawns the player. Then check Death Retry and Restart Checkpoint: both bring the Conductor back, and the exit can be crossed again after the refight.
4. On claude-mode, open pause Settings and toggle Camera: Legacy. Restart and confirm the choice persists. Lock on to each boss, including Miyako, and walk into a wall to see the camera pull in and ease back out.

## Re-review 33b checks (claude-mode 7d90599, READY), Jan 1, 2027

1. At each linked printer, open Home base and return. Confirm position, HP, wallet and checkpoints, and that a defeated Conductor stays defeated.
2. Equip and refine a stolen ability. Confirm the wallet matches XP before spending and does not double after Retry.

## Hit feedback checks, Jan 2, 2027

1. Hit a robot with a light attack. The hero should hold still for an instant mid-swing, a low bass rumble should play under the hit sound, and the robot should flash white and return to its normal colours.
2. Repeat with a heavy attack. The hold should feel a little longer. A press made during the hold should still register.
3. Swing at empty air. There should be no hold, rumble, flash or sparks.
4. Take a hit from a robot. The robot should hold still for an instant, the hero should flash white, and one quick burst of light should cross the view, brighter at the edges. The hero's hair colour should come back.
5. Dodge through an attack, then parry one and guard another. None of those effects should play, and the tutorial's parry lesson should complete.
6. Hit a Lancer or Gunner while it keeps a red telegraph. The red body colour should stay visible.
7. Hit a Knight's raised shield with a light attack. The block sound should play without the hit effects.
8. Turn **Hit flash** off in the pause menu and take another hit. The burst of light should be gone.
9. Kill a robot with normal hits. It should still die at 0 HP. Empty a boss's HP and confirm it still needs a deathblow.
