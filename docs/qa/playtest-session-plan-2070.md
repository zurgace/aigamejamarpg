# Playtest session plan for the RTX 2070 PC

Sourcing, Jan 1, 2027: FAQ quotes come from https://joinaigamejam.com/#/faq. Items marked [UNCONFIRMED, ask #submission-support] are not confirmed by the FAQ. Team targets and internal testing, build, and record-keeping procedures are team choices, not jam rules.

> **Drafted Jan 1, 2027.** Internal team plan for the Windows x86_64 Unity URP build.
>
> FAQ: "Target a Windows PC or web browser."
>
> Team choice: Windows x86_64 only.

Related documents: [Windows build checklist](docs/qa/windows-build-checklist.md), [jam compliance checklist](docs/qa/jam-compliance-checklist.md), [first-open smoke test](docs/qa/smoke-test-first-open.md), [trailer compliance checklist](trailer-compliance-checklist.md), [itch.io submission checklist](itch-submission-checklist.md), and [development records checklist](dev-records-checklist.md).

**Peter's test PC runs CachyOS (Arch Linux), not Windows.** It has an RTX 2070, a Ryzen 7 2700X, and 32 GB of RAM. Run the Windows x86_64 build extracted from the itch.io ZIP through **Steam Proton**, or through **Wine** or **umu-launcher**. Measurements under Proton or Wine are a proxy for native Windows performance. If any Windows machine is available, run a native Windows pass before the **Jan 26, 2027** internal freeze. Record which runtime and exact version each session used.

> Team target: complete a native Windows pass before the Jan 26, 2027 internal freeze if a Windows machine is available. Using Proton or Wine for this test is a team procedure.

During a sprint that excludes Peter's PCs, prepare builds in the cloud and schedule this session for later. Until then, mark the hardware result as unverified.

## 1. Pre-session setup

- [ ] Confirm the ZIP passed the build and packaging checks in the [Windows build checklist](docs/qa/windows-build-checklist.md). Use the release build for pass/fail performance numbers.
- [ ] Install any missing tools on CachyOS with `sudo pacman -S mangohud obs-studio unzip umu-launcher`. Add `wine` only if using Wine directly.
- [ ] Check the ZIP's SHA-256 against the value recorded when the build was packaged. Stop if they differ.
- [ ] Extract the ZIP into a new, empty folder. Do not extract over an earlier build.
  - FAQ: "For itch.io, make one free standalone ZIP the only upload hosted directly on your itch.io game page."
- [ ] Use one dedicated Proton or Wine prefix for this game. For a first-run or final release-candidate test, start with a fresh prefix so there are no old saves or PlayerPrefs. Back up any existing saves first.
- [ ] Close other GPU-heavy applications. Leave the PC on its normal power settings, and record any change between sessions.
- [ ] Test a short OBS recording and a short MangoHud capture before starting the full session.

```sh
sha256sum ~/Downloads/<game>.zip
mkdir -p ~/jam-dev-records/playtests/<session-id>/{performance,screenshots,logs,video}
unzip ~/Downloads/<game>.zip -d ~/jam-playtests/<session-id>

nvidia-smi --query-gpu=name,driver_version --format=csv
pacman -Q mangohud obs-studio
cat "<path-to-proton-folder>/version"    # Steam Proton or a custom Proton build
wine --version                          # if using Wine
pacman -Q umu-launcher                  # if using umu-launcher
date '+%Y-%m-%d %H:%M:%S %Z'
```

Proton is usually installed under `~/.local/share/Steam/steamapps/common/Proton*/`, `~/.steam/steam/steamapps/common/`, or a `compatibilitytools.d/` folder. If the `version` file is missing, record the Proton name shown in Steam's compatibility settings.

| Field | Record |
|---|---|
| Session ID | `YYYY-MM-DD-2070-01` |
| Tester | |
| Actual start and end time, with time zone | |
| Game version | |
| Full commit hash, and whether the build tree had uncommitted changes | |
| Build type | Release / development |
| ZIP filename and SHA-256 | |
| Extraction folder | |
| Runtime and exact version | For example, Steam Proton <version>, umu-launcher <version> with Proton <version>, Wine <version>, or native Windows <version> |
| Prefix path | |
| CachyOS kernel (`uname -r`) and desktop session (X11 or Wayland) | |
| NVIDIA driver version | |
| Graphics API shown in Player.log | Direct3D 11, Direct3D 12, Vulkan, etc. |
| Quality preset | Low / Medium |
| Resolution, render scale, V-Sync, and frame cap | Suggest 1920×1080 for both presets |
| OBS and MangoHud versions and capture settings | |
| Frame-time logs and session recording | |

### Launching the game

Create the session folder and set absolute paths first. Replace the placeholders below before running a command.

```sh
export SESSION="$HOME/jam-dev-records/playtests/<session-id>"
export MANGOHUD_CONFIG="fps,frametime,frame_timing,gpu_stats,cpu_stats,vram,wine,output_folder=$SESSION/performance,toggle_logging=Shift_L+F2,log_duration=65,log_interval=0"

# umu-launcher, with a dedicated prefix
mkdir -p "$SESSION/performance"
WINEPREFIX="$HOME/Games/jam-2070-prefix" GAMEID=umu-default PROTONPATH="<path-to-proton-folder>" \
  mangohud umu-run "$HOME/jam-playtests/<session-id>/<Game>.exe"

# Or Wine directly
WINEPREFIX="$HOME/Games/jam-2070-wine-prefix" \
  mangohud wine "$HOME/jam-playtests/<session-id>/<Game>.exe"
```

For Steam, add the extracted `.exe` as a non-Steam game, set **Start In** to its extracted folder, and force a specific Proton version under Properties > Compatibility. Steam may not inherit variables exported in a terminal, so put the full values in the launch options:

```text
MANGOHUD_CONFIG=fps,frametime,frame_timing,gpu_stats,cpu_stats,vram,wine,output_folder=/home/<user>/jam-dev-records/playtests/<session-id>/performance,toggle_logging=Shift_L+F2,log_duration=65,log_interval=0 mangohud %command%
```

Change the logging key if it conflicts with a game control. Quote the Steam value if any path contains spaces; using paths without spaces is simpler.

## 2. What to capture

- [ ] **OBS recording of the full session.** Start OBS before launching the game and stop it after the final quit. Record game video and game audio, with notifications off and the microphone muted unless needed. Use MKV and the NVIDIA hardware encoder if available, and remux a copy only if needed. The uninterrupted full-run recording is the timed-run proof for the [jam compliance checklist](docs/qa/jam-compliance-checklist.md). Keep the original file. If any clip is later used in the trailer, check it against the [trailer compliance checklist](trailer-compliance-checklist.md), including hiding the MangoHud overlay.
  - FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."
  - Recording every session in full for the timed run is a team procedure.
- [ ] **Session notes log.** Write each event as it happens, with the actual clock time, time zone, and OBS video offset. Take the clock time from `date`. Don't fill in estimated times afterward without marking them as estimates.
- [ ] **Screenshots.** Take a screenshot of each bug and name it with the session ID and bug ID, for example `2027-01-01-2070-01_BUG-001_01.png`.
- [ ] **Unity logs.** After quitting, and **before relaunching**, copy `Player.log`. Unity replaces it on the next launch and keeps only the previous one as `Player-prev.log`. Save each launch's log as `launch-01-Player.log`, `launch-02-Player.log`, and so on. After a crash, also copy any crash folders and the Proton log if one was enabled.

Player.log path inside the prefix:

```text
<Wine prefix>/drive_c/users/<user>/AppData/LocalLow/<Company>/<Product>/Player.log

Steam Proton:
  <Steam library>/steamapps/compatdata/<AppID>/pfx/drive_c/users/steamuser/AppData/LocalLow/<Company>/<Product>/Player.log

umu-launcher:
  $WINEPREFIX/drive_c/users/steamuser/AppData/LocalLow/<Company>/<Product>/Player.log
  (check $WINEPREFIX/pfx/drive_c/... if the prefix has a pfx folder)

Wine:
  $WINEPREFIX/drive_c/users/<Linux username>/AppData/LocalLow/<Company>/<Product>/Player.log

Native Windows:
  %USERPROFILE%\AppData\LocalLow\<Company>\<Product>\Player.log
```

`<Company>` and `<Product>` are the names in Unity Player Settings. The default Steam prefix root is usually `~/.local/share/Steam/steamapps/compatdata/`. The AppID for a non-Steam shortcut is assigned by Steam; if the folder is unknown, find the log with:

```sh
ls -l ~/.local/share/Steam/steamapps/compatdata/*/pfx/drive_c/users/steamuser/AppData/LocalLow/*/*/Player.log
```

Save files are often in the same folder or elsewhere in the prefix. Back them up along with the logs when a save bug occurs. Never add these session captures to the shipped itch.io ZIP.

> Team procedure.

### Session notes log

| Actual time (time zone) | OBS offset | Launch # | Preset | Area or scene | Event or observation | Related file or bug ID |
|---|---|---|---|---|---|---|
| | 00:00:00 | | | | OBS started | |
| | | | | | | |

## 3. FPS and frame-time logging

### MangoHud on CachyOS

Use the `MANGOHUD_CONFIG` shown in section 1. It displays FPS and frame time and writes CSV files to `output_folder`. Press **Shift_L+F2** to start logging; press it again to stop early. The example stops automatically after 65 seconds (`log_duration=65`), which leaves a margin above the team target of 60 seconds. `log_interval=0` records every frame.

The official MangoHud documentation uses `output_folder` for the log location and does not document a `MANGOHUD_LOG` variable. Some third-party guides mention `MANGOHUD_LOG=1`, but don't rely on it. Use the toggle key, or add `autostart_log=<seconds>` to start logging automatically after launch. Check MangoHud with a short test capture and confirm that a CSV appears in the session folder. If MangoHud itself won't log, `MANGOHUD_USE_LOGFILE=1` writes a MangoHud diagnostic log under its configuration folder; that diagnostic file is separate from the performance CSV.

After each capture, copy the newest CSV to a clear name or record its original filename in the results table. Analyze the files locally.

### Optional in-game logger

The team could add a logger to a separate development build, enabled only by a launch argument or a setting. It could use Unity's `FrameTimingManager` to read CPU and GPU frame times. That requires **Enable Frame Timing Stats** in Player Settings. A simpler alternative is to record `Time.unscaledDeltaTime` for every frame.

Buffer the samples in memory and write a CSV to `Application.persistentDataPath` when the capture ends. Useful columns are elapsed time, frame time in milliseconds, scene, and quality preset. Avoid writing to disk every frame. Compare the in-game data with MangoHud, and use the external capture from the release build for the final result. If the release build includes a logger, it must be off by default.

### Native Windows

Use **PresentMon** or **CapFrameX** on the same ZIP. Record the tool and version, the Windows version, the hardware, and the GPU driver. Use the same resolution, presets, routes, and capture length. If the Windows machine has different hardware from Peter's PC, keep those results in separate rows and don't use them to confirm the RTX 2070 target.

### Capture procedure and pass criteria

- [ ] Capture these scenes on **Low**, then repeat the same routes on **Medium**:
  - every boss fight, including its later phases;
  - the moment with the heaviest VFX, such as a full squad fight with several attacks and effects;
  - the largest area, traveling across it so the camera sees as much of the area as possible.
- [ ] Each capture lasts **at least 60 seconds** of active gameplay. If a fight ends sooner, repeat it or choose a comparable extended section, and record what was done.
  - Team target: at least 60 seconds of active gameplay per performance capture.
- [ ] Use the same resolution for both presets. Record the headroom pass with V-Sync off and no frame cap, then confirm normal behavior with the default settings, as described in the [Windows build checklist](docs/qa/windows-build-checklist.md). A 60 FPS cap or V-Sync can push the measured average slightly below 60; don't combine capped and uncapped results.
- [ ] Note first-run shader and loading hitches separately. Then warm up and take the measured capture.
- [ ] Recording and the overlay add some load. Keep the pass/fail captures consistent, and record whether OBS was running. If a capture is close to failing, repeat it with OBS stopped and save both results separately.

A scene passes on a preset only when all of the following are true:

> The following pass criteria are team targets for 60 FPS on Low and Medium on the RTX 2070 PC, not jam rules.

- **Average FPS is 60 or higher.** Calculate it as the number of frames divided by the total captured time in seconds.
- **1% low FPS meets the team threshold.** **The exact threshold is a team decision.** Suggested threshold: **50+ FPS**. Agreed threshold: ______. Calculate the 1% low by averaging the slowest 1% of frame times and converting that average to FPS. Use the same definition for every capture.
- The capture lasts at least 60 seconds and has no crash, freeze, or missing gameplay.

The build meets the performance target only if every required scene passes on **both Low and Medium**. Mark Proton and Wine results as proxy results.

### FPS results

| Session | Build / commit | Runtime and version | Preset | Scene | Duration (s) | V-Sync / cap | OBS on | Avg FPS | 1% low FPS | P99 frame time (ms) | Worst hitch (ms) | CSV file | Pass / fail |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| | | | Low | Boss: ______ | | | | | | | | | |
| | | | Low | Heaviest VFX | | | | | | | | | |
| | | | Low | Largest area | | | | | | | | | |
| | | | Medium | Boss: ______ | | | | | | | | | |
| | | | Medium | Heaviest VFX | | | | | | | | | |
| | | | Medium | Largest area | | | | | | | | | |

Add rows for more bosses or for the native Windows pass.

## 4. Session script

Do the functional checks and performance captures first. Then make a separate continuous full run, so deliberate deaths and menu changes don't change the timed-run result. Mark a step **N/A** if the feature isn't in the current build, and say why. The detailed expected results are in the [first-open smoke test](docs/qa/smoke-test-first-open.md) and the [Windows build checklist](docs/qa/windows-build-checklist.md).

| # | Done | Step | What to do | Notes / bug ID |
|---|---|---|---|---|
| 1 | [ ] | Smoke start | Start OBS, launch from the clean extract, and check the start screen, audio, and default preset. Start a new game. | |
| 2 | [ ] | Movement and parry | Move in every direction, turn the camera, and try jump, dash, air dash, wall-run, and grind rails where available. Test a successful parry, an early parry, a missed parry, and dodging an unblockable attack. | |
| 3 | [ ] | Each area | Visit every area in order, starting with Sector 1: Skybridge Causeway, the floating buildings, the city traffic lane, and the underground tunnel. Check transitions, boundaries, recovery after falling, and pickups. Take the largest-area and VFX captures. | |
| 4 | [ ] | Boss | Fight each available boss through every phase and check the reward afterward. Take the boss captures. | |
| 5 | [ ] | Death and retry | Die once in a normal fight and once during a boss fight. Retry and confirm the player, enemies, and controls reset as designed. | |
| 6 | [ ] | Save and checkpoint | Reach a checkpoint, such as the printer before the boss gate, or save manually. Check that progress is recorded. | |
| 7 | [ ] | Settings changes | Switch between Low and Medium, change resolution, toggle V-Sync, and adjust audio volume. Repeat performance captures on the second preset. | |
| 8 | [ ] | Alt-Tab | Alt-Tab away and back in windowed and fullscreen modes, once while holding a movement key. Check for stuck input, a black screen, or lost audio. | |
| 9 | [ ] | Windowed and fullscreen | Switch between windowed and fullscreen from the settings menu. | |
| 10 | [ ] | Quit and relaunch | Copy Player.log after quitting. Relaunch and confirm that the save and settings persist. Copy the new log after each later launch. | |
| 11 | [ ] | Full-run timing | Start a fresh recording and a new game on the default preset. Play the whole game from the beginning to the ending without debug commands or skips. | |

Time the full run from the start of the new game to the ending screen. Subtract idle, paused, and away-from-game time, and list those intervals. Play normally. Stop OBS only after the ending has clearly finished.

> Team procedure for timing the run.

| Full-run record | Value |
|---|---|
| Session ID, build, commit, and ZIP SHA-256 | |
| Runtime and version, and preset | |
| Original recording file and SHA-256 | |
| Beginning: what happened, and video timestamp | |
| Ending: what happened, and video timestamp | |
| Start and end clock times, with time zone | |
| Excluded idle or paused intervals | |
| Total gameplay time | |
| Jam minimum, 15 minutes | Pass / fail |
| Team target, 30+ minutes | Pass / fail |
| Clear beginning and ending | Yes / no |

> FAQ: "Provide at least 15 minutes of gameplay with a clear start and finish." FAQ: "The same 15 minutes of gameplay and clear beginning and ending apply to single-player and multiplayer games, including MMOs."

> The 30+ minute run in the table above is a team target.

If later changes affect levels, combat, or pacing, repeat the full run. Finish a native Windows pass before the Jan 26, 2027 freeze if a Windows machine is available. If none is available, record that and keep the result labeled as measured under Proton or Wine.

> Team target: finish a native Windows pass before the Jan 26, 2027 internal freeze if possible.

After each session, file the bugs below, add the session to that day's work log, and store the files as described in the [development records checklist](dev-records-checklist.md).

> FAQ: "Keep dated design notes, screenshots, version history, AI usage records and project files. Organizers may ask privately for evidence."

## 5. Bug report template

Copy this block for each bug.

**Severity:**

- **Blocker:** crash, save loss, or a problem that prevents starting or finishing the game.
- **Major:** an important feature is broken, or performance fails the target, but a workaround may exist.
- **Minor:** a smaller problem that doesn't stop normal play.
- **Cosmetic:** a visual or audio glitch with no effect on gameplay.

```markdown
### BUG-001: <short title>

- ID: BUG-001
- Title:
- Severity: blocker / major / minor / cosmetic
- Build version and full commit:
- ZIP SHA-256:
- Runtime: <Proton / umu-launcher / Wine and exact version, or native Windows version>
- Quality preset:
- Session ID:
- Steps to reproduce:
  1.
  2.
  3.
- Expected behavior:
- Actual behavior:
- Frequency: always / often / sometimes / once (attempts that reproduced it: _ / _)
- Recording file and timestamp: <filename> at 00:00:00
- Attachments: screenshots, Player.log, MangoHud or PresentMon CSV, save copy
- Status: open / in progress / fixed, awaiting retest / verified / won't fix
- Fixed in commit and retested on build, runtime, and date:
```
