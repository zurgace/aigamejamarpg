# Unity setup

This is the Unity project skeleton for the jam entry on `claude-mode`. It is new work started on Jan 1, 2027. Nothing here was copied from another game project.

## Build profile

MVP is the default. Sector 2 bosses use `mvpHpPerSegment` (280) unless Target is on, in which case they use `hpPerSegment` (360). The Heptarch missile volley also stays off until Target is on.

Switch to Target in either of these ways:

- In the Editor, select `Assets/_Game/Resources/BuildProfile.asset` and enable **Target**. Leave it off for MVP.
- For a player build, add the scripting define `TARGET_BUILD` under Player Settings > Other Settings > Scripting Define Symbols, or enable **Target** on that same asset before building.

The friend Windows workflow does not set `TARGET_BUILD` and leaves the asset on MVP. Do not enable both unless a Target playtest is intended. After changing the asset or the define, restart Play Mode so the cached tier is read again.

## Unity version

**Unity 6.7 LTS, editor `6000.7.1f1`** (changeset `d6f3d73be958`).

Verified on Jan 1, 2027 against:

- Unity's LTS release feed: `6000.7.1f1` is the latest 6.7 LTS patch (released Dec 17, 2026).
- [Unity 6 releases](https://unity.com/releases/unity-6): 6.7 LTS is the current LTS line. 6.3 LTS is still supported, but it is the previous LTS.
- The editor binary itself reports `6000.7.1f1`.

`ProjectSettings/ProjectVersion.txt` records that version. Install the same editor on every machine before opening the project.

Matching packages for this editor:

| Package | Version | Why |
|---|---|---|
| Universal RP | 17.7.0 | URP for Unity 6.7 |
| Input System | 6.7.0 | Core package in 6.7; version matches the editor |
| Cinemachine | 6.7.0 | Core package in 6.7; third-person camera |
| uGUI | 2.7.0 | Includes TextMeshPro. The old `com.unity.textmeshpro` package is deprecated on this editor |

## What was and was not verified

Verified here:

- Unity 6.7.1f1 Linux editor downloaded and extracted.
- Headless editor launch was attempted with `-batchmode -nographics -createProject`.
- The editor refused to start: **no Unity license** (`No valid Unity Editor license found`). There is also no GPU on this machine.
- Because the editor could not open a project, Unity did **not** generate this skeleton, import packages, or play the greybox.
- Game C# scripts were compiled with Unity 6.7.1f1's Roslyn compiler against that editor's `UnityEngine` reference assemblies, plus locally compiled Input System 6.7.0 and Cinemachine 6.7.0 assemblies. That compile succeeded after the API fixes noted below.

Not verified:

- Opening the project in the Unity Editor.
- Package Manager resolving `Packages/packages-lock.json` on a licensed machine.
- Play Mode, input devices, Cinemachine framing, URP materials, or 60 FPS on an RTX 2070.
- A Windows player build.

The project files were hand-authored from the official Unity 6.7 **3D URP** template that ships inside the `6000.7.1f1` editor (`com.unity.template.urp-blank`), then extended with the jam folders, Low/Medium/High URP assets, prototype scripts, and the greybox scene.

## First person to open this in the editor

1. Install **Git LFS**, then clone or pull (see below).
2. Install **Unity 6000.7.1f1** with Windows Build Support if you will make the jam build.
3. In Unity Hub, **Add** the repository root (the folder that contains `Assets/`, `Packages/`, and `ProjectSettings/`). Do not create a nested Unity project.
4. Open the project. Let Package Manager resolve packages. If the lock file is stale, Unity will rewrite `Packages/packages-lock.json`; commit that rewrite.
5. If the Console asks to upgrade or reserialize assets, accept the upgrade and save.
6. Confirm **Edit > Project Settings > Editor > Asset Serialization** is **Force Text**, and **Version Control** is **Visible Meta Files**. The template already sets these; check them anyway.
7. Open `Assets/_Game/Scenes/Greybox_Arena.unity` and press Play.
8. If materials are magenta, select them and assign the URP Lit shader, or reimport the URP assets.
9. If the camera does not follow, check that `CameraRig` exists and the Console has no Cinemachine compile errors.
10. Quality defaults to **Medium** for Standalone. Low is the cheaper RTX 2070 fallback.

Until someone completes that first open, treat Play Mode as untested.

## Git LFS

The repo already has Unity ignore rules and LFS rules for images, models, audio, video, fonts, and plugins. Scenes, prefabs, materials, and `.meta` files stay as text.

Every clone needs LFS **before** art is added:

```bash
git lfs install
git lfs pull
```

Without LFS, binary assets show up as tiny pointer text files.

Do not commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, or local builds. Those paths are already in `.gitignore`.

## How to open the project

1. Unity Hub → Installs → add `6000.7.1f1`.
2. Projects → Add → select the repo root.
3. Open `Assets/_Game/Scenes/Greybox_Arena`.

The Hub project path is the git root, not a subfolder.

**Active Input Handling** is **Input System Package (New)**. Gameplay input is built in code by `GameInputReader`; there is no `.inputactions` asset to assign.

## Folder layout

```
Assets/_Game/
  Scripts/     prototype C# (player, combat, dummy, HUD, bootstrap)
  Scenes/      Greybox_Arena
  Prefabs/     empty, reserved
  Art/         greybox URP materials
  Audio/       empty, reserved
  Settings/    MovementTuning, CombatTuning, URP Low/Medium/High
```

Tuning lives in ScriptableObjects under `Assets/_Game/Settings/`. Change those assets in the Inspector; do not bake the numbers into the controllers.

## Controls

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

Sprint is on Ctrl / left-stick click so Left Shift can stay the dash button from the GDD. Hold Parry after the parry window to Guard.

The dummy alternates a **white** swing (parry) and a **red** swing (dodge or jump). Break its posture, then press Deathblow when the prompt appears. Hits can empty the dummy's HP, but only a deathblow shuts it down.

A tap on Parry keeps the parry window open for its full duration. Guard starts only if Parry is still held after that window. Dash i-frames run from 0.05 s to 0.22 s after dash start, including 0.04 s after the 0.18 s dash movement ends. Deathblow invulnerability is a separate flag, so movement does not clear it.

## Greybox arena

`Assets/_Game/Scenes/Greybox_Arena` is the Boss #1 test scene:

- A 24 m diameter platform, built at Play start
- Invisible 4 m perimeter walls
- A capsule player at the boss-gate checkpoint `(0, 0.9, -6)`
- Camera, directional light, and a global URP volume

The test dummy, wall-run wall, and greybox platforms stay in the scene file. `GreyboxArenaBootstrap.movementTestMode` defaults to false, so a normal Play stays boss-only and lock-on targets Lian. Turn that flag on only for movement and dummy tests.

`GreyboxArenaBootstrap` wires the tuning assets. On Play it spawns **Lian** at `(0, 0.9, 0)` if she is not already in the scene. Lian loads `Assets/_Game/Resources/Boss/DuelistArchetype.asset`, `Sector1.asset` and `Lian.asset`, and falls back to `DuelistContentFactory` only if those assets are missing. At 0 HP the player respawns at the checkpoint and Lian resets to Phase 1 with the 2.67 s retry intro.

South of the boss platform, Play start places three squad pads: S1 at x -22, S2 at x 0, and S3 at x 22, each around z -32. Walk into a trigger to start that squad. S1 teaches parry. S2 opens with the Striker red low sweep and adds the delayed white cut. S3 is the mixed test, and Lancer B can cloak. Capsules stand in for R-1 Striker, R-2 Lancer and R-3 Gunner. Hitboxes, parry windows and attacks advance on a fixed 60 Hz combat clock.

Runtime WAV files, generator scripts, and READMEs live in `Assets/_Game/Audio/`.

## Quality targets

The jam target is 60 FPS on Low/Medium on an RTX 2070. Default Standalone quality is **Medium**.

| Level | Intent |
|---|---|
| Low | 0.85 render scale, 1024 shadows, 2 cascades, no SSAO, no additional-light shadows |
| Medium | Native scale, 2048 shadows, 3 cascades, downsampled SSAO |
| High | 4x MSAA, 4096 shadows, 4 cascades, additional-light shadows, full SSAO |

These are starting points. They have not been profiled on the target PC.

## Working versus stubbed

Working as prototype code, pending the first Editor Play Mode check:

- Third-person run, sprint, jump, coyote time, jump buffer, variable jump height
- Ground dash and one air dash. Dash i-frames last from 0.05 s to 0.22 s and are independent of deathblow invulnerability
- Wall-run only on the WallRun layer and a `WallRunnable` or `WallRun` tag
- Light 3-hit combo, heavy attack, combo buffer
- Parry window that survives a tap, perfect/normal/guard outcomes, parry-spam shrink, 140° arc
- Parry during attack startup or active frames is buffered; the attack timer keeps running
- White vs red telegraphs on the dummy and on Lian
- Player and dummy posture, player stagger, dummy break
- Deathblow prompt; dummy and boss shutdown only by deathblow
- Boss #1 Duelist prototype: authored `DuelistArchetype`, `Sector1` and `Lian` assets, Lian's palette and banter overrides, 2×300 HP segments, phase 2 only after a deathblow, posture matrix values, 3-perfect-parry stagger, forced break at 0 HP
- Sector 1 squad prototype: S1 parry lesson, S2 red-attack lesson with a Gunner, S3 mixed test with a cloaking Lancer
- Fixed 60 Hz combat clock for player, dummy, boss and squad hit timing
- GDD v0.5 timing: deathblow impact at 0.40 s, lock until 0.90 s, approach dash 0.12 s to 1.0 m, player `ParryResolver`, Boss #1 intro 5.33 s / retry 2.67 s, phase transition ending 2.67 s after a non-final deathblow starts
- Proposed Duelist AI weights, ranges, and cooldowns from the Boss #1 spec
- Keyboard/mouse and gamepad bindings through the Input System
- ScriptableObject tuning
- Cinemachine third-person follow rig created at runtime

Stubbed or not built yet:

- Double jump, grind rails, ledge mantle, slide
- Aerial attacks, dash strike, projectile parry, Focus spend / Iaido
- Lock-on camera framing beyond a yaw snap
- Hitstop, hit VFX, authored animation, audio
- Duelist intro/deathblow Timelines, rewards, printer, story, save data, Kaede/Mireille presentation swap
- Full Sector 1 greybox coordinates, NavMesh, barriers, scrap persistence and off-screen attack indicators
- uGUI/TMP HUD (the prototype HUD is IMGUI)
- Rebinding UI
- Windows build and performance pass
- Play Mode verification of the QA fixes, the Duelist fight, squad waves and imported audio

## Compile check used here

```text
Unity 6000.7.1f1 Roslyn
references: editor UnityEngine modules + Input System 6.7.0 + Cinemachine 6.7.0
result: Assets/_Game/Scripts compiled with no errors after the squad prototype and the GDD v0.5 timing pass
```

That check does not replace opening the project in the Editor.
