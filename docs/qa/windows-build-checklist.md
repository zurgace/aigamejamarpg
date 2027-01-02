# Windows x86_64 build checklist

Sourcing, Jan 1, 2027: FAQ quotes come from https://joinaigamejam.com/#/faq. Items marked [UNCONFIRMED, ask #submission-support] are not confirmed by the FAQ. Team targets and internal testing, build, and record-keeping procedures are team choices, not jam rules.

> Written Jan 1, 2027. Use this for each Windows release candidate, and repeat it on the exact ZIP that will be uploaded to itch.io.

- Tester:
- Test date (actual):
- Build commit:
- Unity version:
- ZIP name and SHA-256:
- Result / bugs:

Mark optional or unimplemented optional features **N/A** and write down why. **Team target:** fix anything that blocks launching or finishing the game before submission.

> FAQ: "Test your game yourself, including controls and setup."

## Build configuration

- [ ] The build uses the Unity version pinned in `ProjectSettings/ProjectVersion.txt`, with Windows Build Support (Mono or IL2CPP, whichever the project uses) installed.
- [ ] Build target is Windows, and the architecture is x86_64.
  - FAQ: "Target a Windows PC or web browser."
  - Team choice: Windows x86_64 only.
- [ ] File > Build Settings (Unity 6: File > Build Profiles > Scene List) includes every scene needed from the start of the game to the ending. The first enabled scene is the intended start scene. No test-only scenes are required to play.
- [ ] The player settings show the correct product name and company name.
- [ ] The shipping build is a non-development build: **Development Build**, **Autoconnect Profiler**, **Script Debugging**, and **Wait For Managed Debugger** are off. The friend workflow `.github/workflows/build-windows.yml` does not pass `-development`, and it fails if `boot.config` contains `player-connection-debug=1` or `player-connection-mode=Listen`. A development player would also ship the F7 Noa spawn and the debug pause items.
- [ ] Produce the development build, if one is needed for profiling, from the same commit in a separate output folder, and label it so it cannot be uploaded by mistake.
- [ ] The build finishes with zero errors. Record any warnings about missing assets or shaders, and review them.

## Package the itch.io ZIP

**Team choice:** the game ships on one platform only, Windows PC. Upload one free standalone ZIP; that ZIP is the only upload on the itch.io page.

> FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page." FAQ: "Target a Windows PC or web browser."

- [ ] The ZIP contains the game `.exe`, its matching `*_Data` folder, and every runtime file Unity produced beside it, such as `UnityPlayer.dll`, `MonoBleedingEdge/`, or `GameAssembly.dll` and `*_Data/il2cpp_data` where applicable.
  - FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."
  - The listed Unity files are a team packaging check.
- [ ] The `.exe` is at the root of the ZIP or in a single top-level folder. Record its relative path: ______.
- [ ] No folder named `*_BurstDebugInformation_DoNotShip` is present anywhere in the ZIP.
- [ ] No folder named `*_BackUpThisFolder_ButDontShipItWithYourGame` is present anywhere in the ZIP.
- [ ] The ZIP excludes Unity project folders (`Library/`, `Temp/`, `Logs/`, `UserSettings/`), source files, crash logs, and local secrets such as `.env` files.
  - FAQ: "Leave repository links, download links and files out of chat." FAQ: "Never post files, credentials or keys."
  - Excluding project folders and logs is a team procedure.
- [ ] The compressed ZIP is at most **512 MiB** (536,870,912 bytes). Measured size: ______.
  - FAQ: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined."
- [ ] The sum of the uncompressed sizes of all files in the ZIP is at most **2 GiB** (2,147,483,648 bytes). Measured size: ______.
  - FAQ: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined."
- [ ] The ZIP holds at most **10,000 files and explicitly listed folders combined**. Count: files ______ + folder entries stored in the ZIP ______ = ______ (limit 10,000). Count script below.
  - FAQ: "An itch.io ZIP can contain up to 10,000 files and explicitly listed folders combined. A folder that appears only in a file path adds nothing to the count. For example, 9,999 files plus one separately listed folder reach the limit."
  - FAQ: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined." FAQ: "The jam scanner enforces these limits even if your itch.io account allows a larger upload."
  - Competition rules, itch.io packaging: "Use stored or Deflate compression with up to 10,000 files and explicitly listed folders combined, 512 MiB per file and 200× expansion per file and overall."
  - Estimate only, not measured: no Unity Windows build of this project exists on the box yet. A Unity 6 Windows Mono build of a project this size (14 scenes in the repo, 27 non-meta files under `Assets/_Game/Resources/`, no `StreamingAssets/`) is typically a few hundred files plus a few dozen explicitly listed folders, mostly `MonoBleedingEdge/` and `<Game>_Data/Managed/`. That is far below 10,000. Resources and scene assets are packed into `.assets` files, not stored one file per asset. Measure the real ZIP with the count script before submitting.
- [ ] The ZIP contains no nested archives (for example `.zip`, `.7z`, `.rar`, `.tar`, `.gz`, `.tgz`, `.bz2`, `.xz`) and no disk images (for example `.iso`, `.img`, `.vhd`, `.vhdx`, `.dmg`). Check by file contents as well as extensions, in case an archive was renamed.
  - FAQ: "No passwords, nested archives, disk images or file links." FAQ: "The scanner does not reject those extensions alone. It also checks file contents. A nested archive or disk image can put a build on hold, even inside an engine export."
- [ ] The ZIP passes an integrity test, such as `unzip -t game.zip`, and all listed paths extract without errors.
- [ ] Record the SHA-256 of the final ZIP so the uploaded file can be matched to the tested one.
  - FAQ: "With your permission, the scanner downloads the ZIP from itch.io, checks the pinned file, records its SHA-256 fingerprint, scans for threats and periodically checks for changes."

Check sizes and list entries with Python 3:

```sh
python3 - game.zip <<'PY'
import os, sys, zipfile
path = sys.argv[1]
with zipfile.ZipFile(path) as z:
    packed = os.path.getsize(path)
    unpacked = sum(i.file_size for i in z.infolist())
    print(f"compressed: {packed} bytes ({packed / 2**20:.2f} MiB), limit 512 MiB")
    print(f"unpacked:   {unpacked} bytes ({unpacked / 2**30:.3f} GiB), limit 2 GiB")
    names = [i.filename for i in z.infolist()]
    folders = sum(1 for n in names if n.endswith("/"))
    files = len(names) - folders
    biggest = max((i.file_size for i in z.infolist()), default=0)
    print(f"files: {files}, explicitly listed folders: {folders}, combined: {files + folders}, limit 10,000")
    print(f"largest file: {biggest} bytes ({biggest / 2**20:.2f} MiB), limit 512 MiB")
    for n in names:
        print(n)
    print("integrity:", z.testzip() or "OK")
    sys.exit(0 if packed <= 512 * 2**20 and unpacked <= 2 * 2**30 and files + folders <= 10000 and biggest <= 512 * 2**20 else 1)
PY
```

> FAQ: "Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined."

> The script above checks compressed size, unpacked size, the largest file, and the count of files plus explicitly listed folders.

## Extract, first launch, and offline play

- [ ] Extract the final ZIP into a new, empty folder. Launch the game by running its `.exe` from that folder, without Unity installed and without copying any extra files into it.
  - FAQ: "Use one free standalone ZIP as the only upload hosted directly on your itch.io page."
- [ ] Do a first launch on a clean Windows 10 or Windows 11 x64 machine or VM: no previous saves, registry PlayerPrefs, or game data for this game, and no Unity editor. Record the Windows version.
- [ ] First launch reaches the start screen. Record any Windows SmartScreen prompt, missing DLL error, or request to install a runtime, and the exact steps needed to get past it.
- [ ] **Team target:** the extracted game runs **without installing extra software or runtimes**. If the first launch needs an extra runtime, record that dependency and fix the build before submission. The game also provides a way to play without a bundled installer or separate login.
  - FAQ: "Provide a way to play without a VR headset, webcam, bundled runtime installer or separate login. Include minimum specs, controls and setup instructions." FAQ: "Provide a way to play the game without a bundled installer, webcam, VR headset or separate login."
  - [UNCONFIRMED, ask #submission-support] Must the extracted game run without the player installing any extra software or runtime? Separate official page, Competition rules (https://joinaigamejam.com/#/rules): "The game must work without installing extra software, including runtimes." **Coordinator decision needed:** this is not an FAQ quote.
- [ ] With networking fully disabled, launch the game, start a new game, play through a scene transition, save or reach a checkpoint, quit, and relaunch. No screen hangs waiting for a network connection.
  - Team test: offline play is not separately specified by the FAQ.
- [ ] Relaunch the game a second time on the same machine. It starts normally and keeps its settings.
- [ ] Launch from a folder path containing spaces. The game starts and loads its data.
- [ ] Check the player log at `%USERPROFILE%\AppData\LocalLow\<Company>\<Product>\Player.log` after each test session. Record any exceptions, missing-file errors, or crashes.

## Performance target

**Team target:** **60 FPS** (about 16.67 ms per frame) on both **Low** and **Medium**, on an **RTX 2070**, **Ryzen 7 2700X**, and **32 GB RAM**.

Before testing, record the hardware, driver, resolution, V-Sync and frame-cap settings, and commit. Run these measurements on cloud compute during a sprint that excludes REX MODE's PCs; if equivalent hardware is unavailable, mark the hardware result as unverified rather than passed.

- Hardware used:
- Resolution:
- Busiest scene and test route:

- [ ] Identify the busiest scene and repeatable route: the moment with the most enemies, effects, lights, and physics, such as a full squad fight or the final boss.
- [ ] Warm up by running the route once in each build, so shader compilation and initial loading do not dominate the capture. Separately record any long hitch on the first run.
- [ ] On **Low**, capture frame times along the route for at least 60 seconds. Repeat on **Medium** with the same route and resolution.
- [ ] Check the Unity Game view **Stats** overlay or the Profiler in a development build to find CPU, GPU, memory, and rendering bottlenecks. Save a Profiler capture if either preset misses the target.
- [ ] Repeat the same Low and Medium captures on the **release build** with an external frame-time tool (for example PresentMon or CapFrameX) or a lightweight in-game capture. Use the release results to decide whether the target is met.
- [ ] For each capture, record average FPS, average frame time, 99th-percentile frame time, and the worst hitch. Treat a run as passing when frame times stay at or below 16.67 ms with only rare, brief exceptions, and note any sustained drop below 60 FPS.
- [ ] Run a non-profiled pass with V-Sync off and no frame cap to see headroom, then confirm normal behavior with the default settings.
- [ ] Play continuously for at least 15 minutes, including several scene transitions. Memory use does not grow steadily, and performance does not degrade.
  - Team stability test, separate from the jam’s gameplay-length minimum.

| Build | Preset | Resolution | Avg FPS | Avg frame time (ms) | P99 frame time (ms) | Worst hitch (ms) |
|---|---|---|---|---|---|---|
| Development | Low | | | | | |
| Development | Medium | | | | | |
| Release | Low | | | | | |
| Release | Medium | | | | | |

## Display and quality settings

- [ ] Switch between windowed and fullscreen modes from the settings menu. Each mode applies immediately and the image is not stretched or cut off.
- [ ] Change resolution at least once in windowed mode and once in fullscreen, including 1920×1080 and 1280×720. UI text and menus remain fully visible and usable.
- [ ] Turn V-Sync on and off. Confirm the setting takes effect from the frame-time capture or frame counter.
- [ ] Select every option in the quality preset menu, including Low and Medium. The active Unity quality level changes, and the scene shows no pink materials or missing essential gameplay effects.
- [ ] Parry and dodge telegraphs remain readable on Low and Medium.
- [ ] Quit and relaunch. Window mode, resolution, V-Sync, and quality preset return to the values last saved.
- [ ] Alt-Tab away and back in both windowed and fullscreen modes. The game resumes without a black screen, stuck input, or audio loss.

## Controls

- [ ] Keyboard and mouse can start the game, navigate every menu, move the player, move the camera, attack, parry, and use every other gameplay action.
  - Team choice: keyboard and mouse support.
- [ ] Gamepad support: record **supported** or **not supported**: ______. If supported, repeat the full control and menu test with a gamepad, including pause, switching back to keyboard and mouse, and disconnecting and reconnecting the gamepad.
- [ ] A control list is visible from the main menu or pause menu. Every listed control matches the action it performs.
  - FAQ: "Include minimum specs, controls and setup instructions." FAQ: "Test your game yourself, including controls and setup."
  - Showing the control list inside the game is a team choice.
- [ ] If rebinding is supported, rebind one action, confirm the new binding works and the old one does not, restart the game to check persistence, and restore defaults. Otherwise mark N/A.
- [ ] Pause during gameplay and during combat. The game freezes, and resume returns to the same state without applying a missed action.
- [ ] Settings or pause menus release the cursor when needed and capture it again when gameplay resumes.
- [ ] **Quit to desktop** from the main menu closes the process completely.
- [ ] Quit to desktop from the pause menu, if offered. The process closes, and the expected saved progress remains.
- [ ] Close the game with the window close button or Alt+F4. The process exits, and the next launch can load the last save.

## Audio

- [ ] Music and sound effects play on first launch, and there is no crackling, clipping, or missing sound for attacks, parries, hits, pickups, or UI actions.
- [ ] Adjust each volume control, including mute at zero. Changes apply immediately and persist after a restart.
- [ ] Switch audio output devices or mute system audio, then return. The game continues without errors.
- [ ] Move between scenes and retry after death. Music and looping effects do not double up or continue after they should stop.
- [ ] Pause and resume. Audio pauses, ducks, or continues in the way the game intends, and returns to normal afterward.

## Save, checkpoint, death, and retry

- [ ] Start a new game with no existing save. The opening begins from the correct state.
- [ ] Reach a checkpoint or save manually. Quit to desktop, relaunch, and continue. The player returns to the saved location with the expected inventory, upgrades, and progress.
- [ ] Die during combat. The death screen or retry flow appears, and controls stop affecting the dead player.
- [ ] Retry after death five times in a row, including once during a boss fight if applicable. The player respawns with the expected health, enemies and bosses reset as designed, and there are no duplicate players, cameras, enemies, or audio sources.
- [ ] Die while hit-stop or slow motion is active. After retry, `Time.timeScale` and input return to normal.
- [ ] Reload or quit immediately after reaching a checkpoint. The checkpoint is still present on the next launch.
- [ ] Start a new game after finishing or saving another run. If the action would overwrite progress, the player sees a confirmation. The new run does not inherit unintended old progress.
- [ ] If saved data is unreadable, test with a copied, deliberately damaged local save. The game shows an understandable message or starts safely instead of crashing.

## Sign-off

- [ ] Record the tested commit, ZIP SHA-256, test date, and any remaining bugs in that day's work record.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files privately as you work."
