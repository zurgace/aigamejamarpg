# Unity URP first-open smoke test

> Written Jan 1, 2027. Use this on a fresh checkout of `claude-mode` (or later the release commit) once the Unity URP skeleton lands.

- Tester:
- Test date (actual):
- Branch and commit:
- Unity version pinned in `docs/unity-setup.md`:
- Result / bugs:

Run from a fresh cloud or test checkout that has never generated a `Library/` folder. Unless noted, paths below are relative to the Unity project root: the folder containing `Assets/`, `Packages/`, and `ProjectSettings/`. Mark an item **N/A** only if the feature does not exist in the game, and write down why.

## Version and git contents

- [ ] Read `m_EditorVersion` (and `m_EditorVersionWithRevision`, if present) from `ProjectSettings/ProjectVersion.txt`. It exactly matches the Unity version pinned in `docs/unity-setup.md` and the editor version shown in Help > About Unity.
- [ ] Unity opens the project without offering to upgrade it. After opening and closing, `ProjectVersion.txt` is unchanged.
- [ ] The checkout follows `docs/unity-setup.md` from start to finish without undocumented manual steps. Note any step that differs.
- [ ] Git LFS files, if any, have downloaded as real files. No pointer text starting with `version https://git-lfs.github.com/spec/v1` remains in a working-tree asset.
- [ ] Every tracked file and folder under `Assets/` has a corresponding `.meta` file, and every `.meta` file has a corresponding asset.
- [ ] `.gitignore` covers `Library/`, `Temp/`, `Logs/`, and `UserSettings/` at the Unity project root. Run `git check-ignore -v` on a sample path inside each folder and confirm all four are ignored.
- [ ] `git ls-files` lists no tracked files inside `Library/`, `Temp/`, `Logs/`, or `UserSettings/`.
- [ ] `Assets/`, `Packages/`, and `ProjectSettings/` are tracked, including the main scene and the URP assets. `git status` after the first import shows no unexplained changes or untracked generated files.

## Import and packages

- [ ] Start the editor with the console clear. Wait until importing and compiling finish. The Console shows zero red errors and zero compiler errors. If the console was cleared during startup, check the Editor log instead.
- [ ] Review warnings. Record any warning about a missing reference, missing shader, failed import, or failed package, and fix or explain it.
- [ ] Open Window > Package Manager. Every package listed in `Packages/manifest.json` is installed and resolved, with no package errors.
- [ ] `com.unity.render-pipelines.universal` is listed and installed. Note its resolved version.
- [ ] `Packages/packages-lock.json` exists and agrees with `manifest.json`. Opening the project does not rewrite either file unexpectedly.
- [ ] No package in `manifest.json` points to an absolute local path that exists only on the machine that created the project.

## URP settings

- [ ] Edit > Project Settings > Graphics: **Default Render Pipeline** is the project's Universal Render Pipeline asset, not None.
- [ ] Edit > Project Settings > Quality: inspect every quality level, including Low and Medium. Each level either assigns a URP asset or intentionally inherits the default URP asset. No level falls back to the Built-in Render Pipeline.
- [ ] Select each URP asset used above. Its **Renderer List** contains at least one renderer, and the default renderer is a valid Universal Renderer asset, not None or Missing.
- [ ] In Play mode, run `Debug.Log(GraphicsSettings.currentRenderPipeline)` (namespace `UnityEngine.Rendering`) from a temporary editor command or existing debug tool, or check the active pipeline in the Graphics settings. The active pipeline is URP on each quality level.

## Scene setup

- [ ] Open File > Build Settings (Unity 6: File > Build Profiles > Scene List). The main scene is included and enabled.
- [ ] The first enabled scene in that list is the intended startup scene: the greybox arena, or a start scene that loads the greybox arena.
- [ ] Every enabled scene in the list exists. There are no missing or disabled-by-mistake entries, and every scene loaded by script is in the list.

## Missing scripts and materials

- [ ] Open every enabled scene and inspect all GameObjects, including inactive ones and the player camera. No component shows "The referenced script on this Behaviour is missing!" or "Missing Prefab".
- [ ] Inspect the player controller, parry component, camera, and enemy or test attacker. Every required Inspector reference (transforms, input actions, colliders, effects, audio) is assigned.
- [ ] Check prefabs under `Assets/` for missing scripts, especially any prefab spawned at runtime.
- [ ] Walk through the greybox arena in Scene view and Play mode. No object, effect, or material is bright pink or magenta.
- [ ] Every material in the project uses a URP-compatible shader (for example Universal Render Pipeline/Lit or Unlit) or another shader that renders correctly in URP. The Console has no shader errors.

## Play mode: arena, movement, and camera

- [ ] With the startup scene open, enter Play mode. The greybox arena appears, the player spawns on the floor, and there is no duplicate player or camera.
- [ ] Leave the player idle for 10 seconds. The player stays on the floor without falling through it, drifting, or jittering.
- [ ] Move forward, back, left, and right with the documented keys (record them: ______). Each direction moves the player as expected, and releasing the keys stops horizontal movement.
- [ ] Move diagonally. The player does not move noticeably faster than when moving straight, assuming normalized diagonal movement is intended.
- [ ] If the prototype implements jump, dash, or other traversal, trigger each one once and confirm it matches `docs/unity-setup.md`. Otherwise mark N/A.
- [ ] Walk into a wall, a greybox obstacle, and the arena boundary. The player is blocked and does not pass through or get stuck.
- [ ] If the player can leave the arena or fall off an edge, confirm the documented recovery behavior (reset, death, or boundary). Record which one occurs.
- [ ] The camera renders the scene, keeps the player in view, and follows smoothly while the player moves and turns. Camera-relative movement, if used, matches the camera direction.
- [ ] Move the camera with the documented controls. It does not flip, clip persistently through the floor, or lose the player. The cursor locks, hides, and releases as documented.
- [ ] Exit Play mode and enter it again. The arena starts from the same initial state.
- [ ] The Console shows no errors or exceptions during the whole Play session, including on exit.

## Input System

- [ ] Edit > Project Settings > Player > Other Settings > **Active Input Handling** matches `docs/unity-setup.md`: Input System Package (New), Input Manager (Old), or Both. Record the value: ______.
- [ ] If the new Input System is enabled or used, `com.unity.inputsystem` is in `Packages/manifest.json`, and the Input Actions asset referenced by the player is assigned and enabled at runtime.
- [ ] Gameplay scripts read input through the enabled backend. Trigger every action and confirm there is no `InvalidOperationException` saying the old or new input system is disabled.
- [ ] The scene's EventSystem uses the input module that matches the active setting (Input System UI Input Module for the new system, Standalone Input Module for legacy). Any UI buttons respond to clicks.
- [ ] One key press produces exactly one action. Holding an action does not repeat it unless the action is meant to repeat.

## Parry prototype

Record the parry controls and timing from `docs/unity-setup.md` or the parry component before testing:

- Parry input:
- Parry window duration:
- Expected feedback on success and failure:

- [ ] Press the parry input once. The player starts a parry, and the start is visible through an animation, pose, effect, or debug indicator.
- [ ] Trigger an attack when the player does not parry. The player takes the expected hit or damage, which confirms the test attack actually connects.
- [ ] Start a parry just before a parryable attack lands, inside the timing window. The parry succeeds exactly once.
- [ ] Start a parry earlier than the window allows, then let it end before the attack lands. The attack is not parried.
- [ ] If the design distinguishes attack types, confirm that an unblockable attack (red telegraph in the current design) is not parried, while a parryable attack (white telegraph) can be.
- [ ] Start another parry immediately after one ends. If a cooldown or recovery exists, the input is blocked until it ends, and parrying works again afterward.
- [ ] Spam the parry input through several attacks. The player cannot parry continuously unless the design says so, and a single attack never registers multiple parries.
- [ ] A successful parry shows all documented feedback: visual effect, sound, animation, hit-stop or slow motion, and any effect on the attacker. A failed or late parry shows distinct feedback or the normal hit response.
- [ ] After a parry that changes `Time.timeScale`, time returns to normal. Repeat the parry test at two different frame rates (for example capped at 30 and 60 FPS); the window length in seconds stays the same.
- [ ] Pause the game during a parry window, if pause exists. Time spent paused does not count against the parry window.

## Sign-off

- [ ] All failures are recorded with the commit, steps to reproduce, expected result, and actual result.
- [ ] Add today's dated entry to the work record with the commit tested and the smoke-test result.
