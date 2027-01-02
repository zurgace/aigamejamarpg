# Proton and Wine test recipe

> **Drafted Jan 1, 2027.** Commands were checked against upstream documentation on this date. Use this recipe to launch the Unity Windows x86_64 build on REX MODE's CachyOS PCs. The RTX 2070 home PC is the performance target.

This document covers launching the game and collecting files. Follow [the 2070 playtest session plan](playtest-session-plan-2070.md) for the session script, the scenes to measure, the pass criteria, the bug report template, and the full timed run. Packaging checks are in the [Windows build checklist](windows-build-checklist.md).

Run the commands below in **Bash**. If your terminal uses another shell, such as Fish, enter `bash` first. Replace values in angle brackets, including the brackets themselves. Keep the game, prefixes, and session folders under your home directory.

## 1. Install the tools

Install umu-launcher, CachyOS's Proton built for the Steam Linux Runtime, MangoHud, Vulkan tools, and unzip:

```bash
sudo pacman -S cachyos/umu-launcher proton-cachyos-slr mangohud lib32-mangohud vulkan-tools unzip
```

Sources: [CachyOS gaming guide](https://wiki.cachyos.org/configuration/gaming), which recommends `proton-cachyos-slr` over `proton-cachyos-native`; [MangoHud README, Arch-based distributions](https://github.com/flightlessmango/MangoHud#arch-based-distributions); [ArchWiki Vulkan](https://wiki.archlinux.org/title/Vulkan).

`lib32-mangohud` is for 32-bit applications. The jam build is 64-bit, so `mangohud` is the package it needs. Install the 32-bit package as well if Steam or other 32-bit launchers should show the overlay. `lib32-mangohud` comes from the `multilib` repository.

If the stable MangoHud overlay doesn't appear, the MangoHud README lists AUR development builds. They conflict with the stable packages. With `paru` installed, they can be installed with:

```bash
paru -S mangohud-git lib32-mangohud-git
```

Sources: [MangoHud README](https://github.com/flightlessmango/MangoHud#arch-based-distributions), [paru](https://github.com/Morganamilo/paru). Review the AUR build files before installing.

### GE-Proton

umu can download GE-Proton itself when `PROTONPATH=GE-Proton`. This creates a dedicated prefix and downloads GE-Proton if needed:

```bash
WINEPREFIX="$HOME/Games/jam-proton-prefix" GAMEID=umu-default PROTONPATH=GE-Proton umu-run ""
```

Sources: [umu-run manual](https://github.com/Open-Wine-Components/umu-launcher/blob/main/docs/umu.1.scd), examples 4 and 10. The first run needs an internet connection because umu also downloads the Steam Linux Runtime.

For Steam, install GE-Proton with `protonup-qt`, or download a release from [GE-Proton](https://github.com/GloriousEggroll/proton-ge-custom) and extract it into `~/.steam/steam/compatibilitytools.d/`. Restart Steam afterward.

```bash
sudo pacman -S protonup-qt
```

Source: [CachyOS gaming guide](https://wiki.cachyos.org/configuration/gaming).

Find the installed Proton builds and read their versions:

```bash
pacman -Q proton-cachyos-slr umu-launcher mangohud
pacman -Ql proton-cachyos-slr | grep '/proton$'
ls -d "$HOME"/.local/share/Steam/compatibilitytools.d/GE-Proton* "$HOME"/.steam/steam/compatibilitytools.d/GE-Proton* "$HOME"/.local/share/umu/compatibilitytools/GE-Proton* 2>/dev/null
cat /usr/share/steam/compatibilitytools.d/proton-cachyos-slr/version
```

The `proton-cachyos-slr` install path is set in the [CachyOS package build file](https://github.com/CachyOS/CachyOS-PKGBUILDS/blob/master/proton-cachyos-slr/PKGBUILD). GE-Proton download locations are described in [umu's Proton downloader](https://github.com/Open-Wine-Components/umu-launcher/blob/main/umu/umu_proton.py). If a Proton build has no `version` file, record its folder name and package version. If the CachyOS path is missing, use the path printed by `pacman -Ql`.

### NVIDIA driver and Vulkan

```bash
nvidia-smi
pacman -Q nvidia-utils lib32-nvidia-utils
vulkaninfo --summary
```

Both `nvidia-smi` and `vulkaninfo --summary` should show the NVIDIA GeForce RTX 2070 on the performance test PC. Record the driver version from `nvidia-smi`. If Vulkan lists only a software renderer such as `llvmpipe`, fix the driver before testing.

Sources: [CachyOS GPU switching guide](https://wiki.cachyos.org/features/chwd/gpu_migration/), [Vulkan Tools vulkaninfo documentation](https://github.com/KhronosGroup/Vulkan-Tools/blob/main/vulkaninfo/vulkaninfo.md).

## 2. Extract the ZIP and check its hash

Set these values for each session. Use a new session ID for every session.

```bash
export ZIP="$HOME/Downloads/<game>.zip"
export SESSION_ID="2027-01-01-2070-01"
export SESSION="$HOME/jam-dev-records/playtests/$SESSION_ID"
export GAME_DIR="$HOME/jam-playtests/$SESSION_ID"
export GAME_EXE="AI Game Jam ARPG.exe"   # replace with the .exe name and relative path inside the ZIP
export LAUNCH=01

mkdir -p "$SESSION" "$HOME/jam-dev-records/playtests/mangohud"
sha256sum "$ZIP" | tee "$SESSION/zip-sha256.txt"
unzip -t "$ZIP"

if [ -e "$GAME_DIR" ]; then
  echo "$GAME_DIR already exists. Choose a new session folder."
else
  mkdir -p "$GAME_DIR" && unzip "$ZIP" -d "$GAME_DIR"
fi

export EXE="$GAME_DIR/$GAME_EXE"
ls -l "$EXE"
```

Compare the hash with the one recorded when the build was packaged, and stop if they differ. Set `SESSION_ID` to the actual date of the session. Change `LAUNCH` and create a new log filename for each relaunch, or save the previous log first.

For a completely fresh first run, use a prefix path that doesn't exist yet. Back up existing saves before switching prefixes.

## 3. Configure MangoHud

Using a per-application file avoids changing MangoHud for other games. For Wine and Proton, the file is `~/.config/MangoHud/wine-<application_name>.conf`, where `<application_name>` is the case-sensitive executable name without `.exe`. If no per-application file exists, MangoHud uses `~/.config/MangoHud/MangoHud.conf`. Source: [MangoHud README, HUD configuration](https://github.com/flightlessmango/MangoHud#hud-configuration).

```bash
mkdir -p "$HOME/.config/MangoHud" "$HOME/jam-dev-records/playtests/mangohud"
MH_NAME="$(basename "$EXE" .exe)"
# Per-application file. For the global file, use "$HOME/.config/MangoHud/MangoHud.conf".
export MH_CONF="$HOME/.config/MangoHud/wine-$MH_NAME.conf"

if [ -e "$MH_CONF" ]; then
  cp "$MH_CONF" "$MH_CONF.backup-$(date +%Y%m%d-%H%M%S)"
fi

cat > "$MH_CONF" <<EOF
fps
frametime
frame_timing
gpu_stats
cpu_stats
gpu_temp
vram
wine

output_folder=$HOME/jam-dev-records/playtests/mangohud
log_duration=65
log_interval=0
toggle_logging=Shift_L+F2
toggle_hud=Shift_R+F12
permit_upload=0
EOF
cat "$MH_CONF"
cp "$MH_CONF" "$SESSION/MangoHud.conf"

# Environment variables override the config file, so clear any earlier inline setting.
unset MANGOHUD_CONFIG MANGOHUD_CONFIGFILE
```

An existing per-application file takes priority over the global file. Alternatively, `MANGOHUD_CONFIGFILE=/path/to/config` selects a specific file regardless of the executable name.

`log_duration=65` stops each capture after 65 seconds. `log_interval=0` logs every frame. Left Shift + F2 starts or stops logging, and right Shift + F12 shows or hides the overlay. Change either key if it conflicts with a game control. Source: [MangoHud README](https://github.com/flightlessmango/MangoHud#hud-configuration) and its [example config](https://raw.githubusercontent.com/flightlessmango/MangoHud/master/data/MangoHud.conf). Restore the backup after testing if this replaced an existing configuration.

## 4. Run with umu-launcher

The Windows build expects a Windows path for `-logFile`. Wine maps `Z:` to the Linux root ([ArchWiki Wine](https://wiki.archlinux.org/title/Wine)). This converts the Linux session path to a Windows path:

```bash
set_log() {
  export PLAYER_LOG="$SESSION/launch-$LAUNCH-Player.log"
  export WIN_PLAYER_LOG="Z:$(printf '%s' "$PLAYER_LOG" | tr / '\\')"
  printf '%s\n%s\n' "$PLAYER_LOG" "$WIN_PLAYER_LOG"
}
set_log
```

The result looks like `Z:\home\<user>\jam-dev-records\playtests\2027-01-01-2070-01\launch-01-Player.log`. Unity then writes to `~/jam-dev-records/playtests/2027-01-01-2070-01/launch-01-Player.log`.

Choose one Proton build:

```bash
# CachyOS Proton
export PROTONPATH=/usr/share/steam/compatibilitytools.d/proton-cachyos-slr

# Or a pinned GE-Proton build
# export PROTONPATH="$HOME/.local/share/Steam/compatibilitytools.d/GE-Proton<version>"

export WINEPREFIX="$HOME/Games/jam-proton-prefix"
export GAMEID=umu-default
```

`PROTONPATH=GE-Proton` downloads or uses the latest GE-Proton, which can change between sessions. Point it at a specific folder when comparing builds.

Windowed launch at 1920×1080 on Low, with MangoHud:

```bash
(
  cd "$(dirname "$EXE")" || exit 1
  WINEPREFIX="$WINEPREFIX" GAMEID=umu-default PROTONPATH="$PROTONPATH" \
    mangohud umu-run "$EXE" \
    -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 \
    -screen-quality Low \
    -logFile "$WIN_PLAYER_LOG"
) 2>&1 | tee "$SESSION/launch-$LAUNCH-umu.log"
```

Fullscreen launch on Medium, using the environment variable instead of the wrapper. Set a new `LAUNCH` value and run `set_log` first:

```bash
LAUNCH=02
set_log
(
  cd "$(dirname "$EXE")" || exit 1
  MANGOHUD=1 WINEPREFIX="$WINEPREFIX" GAMEID=umu-default PROTONPATH="$PROTONPATH" \
    umu-run "$EXE" \
    -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 \
    -screen-quality Medium \
    -logFile "$WIN_PLAYER_LOG"
) 2>&1 | tee "$SESSION/launch-$LAUNCH-umu.log"
```

`GAMEID=umu-default` is the default and applies no game-specific fixes. The umu manual also shows `GAMEID=0`, which can be used instead. `MANGOHUD=1` enables MangoHud for Vulkan only, which covers DXVK, VKD3D, and native Vulkan. The `mangohud` wrapper covers Vulkan and OpenGL.

Sources for the launch commands: [umu-launcher README](https://github.com/Open-Wine-Components/umu-launcher), [umu-run manual](https://github.com/Open-Wine-Components/umu-launcher/blob/main/docs/umu.1.scd), [MangoHud README, normal usage](https://github.com/flightlessmango/MangoHud#normal-usage), and [Unity player command-line arguments](https://docs.unity3d.com/6000.0/Documentation/Manual/PlayerCommandLineArguments.html). The `MANGOHUD=1` and wrapper forms are documented generally by MangoHud; neither README gives a specific umu example. Confirm the overlay appears on the first launch.

After launching, check that `$PLAYER_LOG` exists:

```bash
ls -l "$PLAYER_LOG"
tail -n 40 "$PLAYER_LOG"
```

## 5. Plain Wine fallback

Use a separate prefix from Proton. CachyOS offers `wine-cachyos`, which replaces the system Wine, and `wine-cachyos-opt`, which installs alongside it. The example below uses the separate package.

```bash
sudo pacman -S wine-cachyos-opt

export WINE_PREFIX="$HOME/Games/jam-wine-prefix"
WINEPREFIX="$WINE_PREFIX" /opt/wine-cachyos/bin/wine --version
( export PATH="/opt/wine-cachyos/bin/:$PATH"; env WINEPREFIX="$WINE_PREFIX" wineboot -u )

LAUNCH=03
set_log
(
  cd "$(dirname "$EXE")" || exit 1
  WINEPREFIX="$WINE_PREFIX" mangohud /opt/wine-cachyos/bin/wine "$EXE" \
    -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 \
    -screen-quality Low \
    -logFile "$WIN_PLAYER_LOG"
) 2>&1 | tee "$SESSION/launch-$LAUNCH-wine.log"
```

If standard Wine is already installed, use `wine` instead of `/opt/wine-cachyos/bin/wine`, and initialize with `env WINEPREFIX="$WINE_PREFIX" wineboot -u`. The Wine package can be installed with `sudo pacman -S wine` if no Wine package conflicts.

Sources: [CachyOS gaming guide, Wine-CachyOS](https://wiki.cachyos.org/configuration/gaming), [ArchWiki Wine](https://wiki.archlinux.org/title/Wine), and [Wine manual](https://man.archlinux.org/man/wine.1.en).

Install [DXVK](https://github.com/doitsujin/dxvk#how-to-use) into the Wine prefix if you want to compare with Proton's Direct3D 11 rendering. Record Wine results separately and don't use them as the main performance numbers.

## 6. Steam non-Steam game fallback

1. Install Steam if needed with `sudo pacman -S steam`.
2. In Steam, open **Games** and choose **Add a Non-Steam Game to My Library**. Browse to the extracted game `.exe` and add it. Source: [Steam Support](https://help.steampowered.com/en/faqs/view/4B8B-9697-2338-40EC).
3. Right-click the game in the Library and open **Properties**. Set **Start In** to the folder containing the `.exe`.
4. Under **Properties > Compatibility**, enable **Force the use of a specific Steam Play compatibility tool** and select the Proton version.
5. Under **General > Launch Options**, enter one of these lines. Replace `/home/<user>` with the actual home directory, because Steam launch options are not the Bash session above.

Windowed, Low:

```text
mangohud %command% -screen-fullscreen 0 -screen-width 1920 -screen-height 1080 -screen-quality Low -logFile "Z:\home\<user>\jam-dev-records\playtests\<session-id>\steam-Player.log"
```

Fullscreen, Medium, using the environment variable:

```text
MANGOHUD=1 %command% -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -screen-quality Medium -logFile "Z:\home\<user>\jam-dev-records\playtests\<session-id>\steam-Player.log"
```

Create the session folder before launching. Steam launch options take the form `[env variables] [wrappers] %command% [application arguments]`. Sources: [CachyOS gaming guide](https://wiki.cachyos.org/configuration/gaming) and [MangoHud README](https://github.com/flightlessmango/MangoHud#normal-usage).

Check that the file appears where expected. If it doesn't, remove `-logFile` and its value, launch again, and read the default Player.log inside the prefix. Steam keeps its own prefix, separate from the umu prefix:

```bash
ls -l "$HOME"/.local/share/Steam/steamapps/compatdata/*/pfx/drive_c/users/steamuser/AppData/LocalLow/*/*/Player.log
ls -l "$HOME"/.steam/steam/steamapps/compatdata/*/pfx/drive_c/users/steamuser/AppData/LocalLow/*/*/Player.log
```

## 7. Where the logs go

| Log | Location |
|---|---|
| Default Unity Player.log under umu | `$HOME/Games/jam-proton-prefix/drive_c/users/steamuser/AppData/LocalLow/<CompanyName>/<ProductName>/Player.log` |
| Default Unity Player.log under Steam Proton | `<Steam library>/steamapps/compatdata/<AppID>/pfx/drive_c/users/steamuser/AppData/LocalLow/<CompanyName>/<ProductName>/Player.log` |
| Default Unity Player.log under plain Wine | `$HOME/Games/jam-wine-prefix/drive_c/users/<Linux username>/AppData/LocalLow/<CompanyName>/<ProductName>/Player.log` |
| Unity log with `-logFile` | The path given on the command line. With the commands above, `$SESSION/launch-<NN>-Player.log` |
| Proton log, only with `PROTON_LOG=1` | `~/steam-<appid>.log`, or `steam-<appid>.log` in `PROTON_LOG_DIR` if that variable is set |
| umu output | The terminal. In the commands above, saved as `$SESSION/launch-<NN>-umu.log` |
| Plain Wine output | The terminal. In the commands above, saved as `$SESSION/launch-<NN>-wine.log` |
| MangoHud CSV and summary | `~/jam-dev-records/playtests/mangohud/` |

Unity writes to the default location when `-logFile` is omitted ([Unity log files reference](https://docs.unity3d.com/6000.0/Documentation/Manual/LogFiles.html)). When `-logFile` is given, Unity writes to the specified path ([Unity player command-line arguments](https://docs.unity3d.com/6000.0/Documentation/Manual/PlayerCommandLineArguments.html)). The Unity project reviewed on Jan 1, 2027 uses company name `Green Hills` and product name `AI Game Jam ARPG`; check `ProjectSettings/ProjectSettings.asset` if those names change. umu puts `drive_c` directly in `WINEPREFIX`, with a `pfx` link to the same directory ([umu source](https://github.com/Open-Wine-Components/umu-launcher/blob/main/umu/umu_run.py)). If the custom log doesn't appear, check the default location too.

### Proton and umu debug logs

Enable these only when investigating a crash or launch failure, because verbose logging can affect performance. Set a fresh `LAUNCH` and run `set_log` before this launch so it doesn't overwrite an earlier Unity log.

```bash
mkdir -p "$SESSION/proton"
UMU_LOG=1 PROTON_LOG=1 PROTON_LOG_DIR="$SESSION/proton" \
  WINEPREFIX="$HOME/Games/jam-proton-prefix" GAMEID=umu-default PROTONPATH="$PROTONPATH" \
  umu-run "$EXE" -logFile "$WIN_PLAYER_LOG" \
  2>&1 | tee "$SESSION/launch-$LAUNCH-umu-debug.log"

ls -lt "$SESSION"/proton/ ~/steam-*.log 2>/dev/null
```

The [umu-launcher README](https://github.com/Open-Wine-Components/umu-launcher#reporting-issues) says `PROTON_LOG=1` writes `steam-<appid>.log` in the home directory, where `<appid>` is `default` if no `GAMEID` is set, or depends on the `GAMEID`. The current [umu source](https://github.com/Open-Wine-Components/umu-launcher/blob/main/umu/umu_run.py) sets the ID to `default` for `GAMEID=umu-default` and to `0` for `GAMEID=0`. [Proton](https://github.com/ValveSoftware/Proton/blob/master/proton) names the file from `SteamGameId` and removes an existing log with the same name when it starts. This gives `steam-default.log` or `steam-0.log`, but older umu versions or other Proton builds may differ, so list all `steam-*.log` files. Copy any default home-directory log into the session folder before relaunching.

`UMU_LOG=1` enables verbose umu logging ([umu-run manual](https://github.com/Open-Wine-Components/umu-launcher/blob/main/docs/umu.1.scd)). umu writes its own messages to standard error ([umu logging source](https://github.com/Open-Wine-Components/umu-launcher/blob/main/umu/umu_log.py)), so the `2>&1 | tee ...` shell redirection saves them.

For Steam, put `PROTON_LOG=1` before the wrapper in Launch Options. Steam writes `~/steam-[AppID].log`, or to `PROTON_LOG_DIR` ([CachyOS gaming guide](https://wiki.cachyos.org/configuration/gaming)).

## 8. Read the MangoHud results

During the scene, press left Shift + F2. Logging stops after 65 seconds, or when you press the same keys again. MangoHud writes a file named after the game executable and the local date and time, for example `<game>_2027-01-01_08-30-00.csv`, into `output_folder` ([MangoHud README, FPS logging](https://github.com/flightlessmango/MangoHud#fps-logging)).

When a capture finishes normally, current MangoHud also writes a matching `_summary.csv` file. Its columns include `1% Min FPS` and `Average FPS` ([MangoHud logging source](https://github.com/flightlessmango/MangoHud/blob/master/src/logging.cpp)).

```bash
ls -lt "$HOME/jam-dev-records/playtests/mangohud/"
cat "$HOME/jam-dev-records/playtests/mangohud/<capture>_summary.csv"
```

The main CSV starts with two lines of system information, followed by a header that begins with `fps,frametime,`. Each later row contains an FPS value and a frame time in milliseconds.

MangoHud's summary reports its own 1% minimum. The [playtest session plan](playtest-session-plan-2070.md) defines the team's 1% low as the average of the slowest 1% of frame times, converted to FPS, so the two numbers can differ. Use the following local calculation for the team's pass/fail result:

```bash
python3 - "$HOME/jam-dev-records/playtests/mangohud/<capture>.csv" <<'PY'
import csv, math, sys

with open(sys.argv[1], newline="") as f:
    rows = list(csv.reader(f))

start = next(i for i, r in enumerate(rows) if r and r[0] == "fps" and "frametime" in r)
header = rows[start]
col = header.index("frametime")
times = []
for r in rows[start + 1:]:
    try:
        t = float(r[col])
    except (ValueError, IndexError):
        continue
    if math.isfinite(t) and t > 0:
        times.append(t)

if not times:
    sys.exit("No frame-time data found.")

slow = sorted(times, reverse=True)[:max(1, math.ceil(len(times) * 0.01))]
print(f"frames: {len(times)}")
print(f"duration: {sum(times) / 1000:.2f} s")
print(f"average FPS: {1000 * len(times) / sum(times):.1f}")
print(f"1% low FPS: {1000 / (sum(slow) / len(slow)):.1f}")
print(f"worst frame: {max(times):.2f} ms")
PY
```

Move the capture and its summary into the session folder and give them names that include the scene and preset.

Uploading a CSV to [FlightlessMango.com](https://flightlessmango.com/games/user_benchmarks) is optional. It shows a graph and a summary, but **uploaded benchmarks are public**, according to the [MangoHud README](https://github.com/flightlessmango/MangoHud#online-visualization-flightlessmangocom). Upload only if the tester chooses to, and leave `upload_logs`, which uploads automatically, out of the config. The configuration above disables MangoHud's upload key. `mangoplot`, included with MangoHud, can plot the logs locally.

## 9. Caveats

- **Proton is a proxy.** Numbers from Proton or Wine on CachyOS don't prove how the game runs on native Windows. Label them as proxy results, and do a native Windows pass before the Jan 26, 2027 freeze if a Windows machine is available.
- **First-run shader stutter.** The first run can stutter while shaders compile. Note those hitches separately, then play through the test route as a warm-up before recording measurements. Warm up again after changing the Proton version, GPU driver, graphics API, or build. CachyOS notes that changing the Proton version can require full shader recompilation ([CachyOS gaming guide](https://wiki.cachyos.org/configuration/gaming); [DXVK README](https://github.com/doitsujin/dxvk)).
- **DXVK and VKD3D.** When Unity uses Direct3D 11, Proton translates it to Vulkan with [DXVK](https://github.com/doitsujin/dxvk). Direct3D 12 uses [VKD3D-Proton](https://github.com/HansKristian-Work/vkd3d-proton). Check the beginning of the Unity log for the graphics API that actually started, and record it.
- **Vulkan comparison.** Only if the Windows build includes Vulkan in **Project Settings > Player > Other Settings > Graphics APIs**, run a separate comparison by adding `-force-vulkan` after the `.exe`. Warm up first and record a separate result. `-force-d3d11` and `-force-d3d12` are the equivalent Windows-only arguments ([Unity player command-line arguments](https://docs.unity3d.com/6000.0/Documentation/Manual/PlayerCommandLineArguments.html)). The main result should use the game's default graphics API.
- **Storage.** Don't run the game or keep the prefix on an NTFS drive. CachyOS warns that Valve doesn't support Proton on NTFS ([CachyOS gaming guide](https://wiki.cachyos.org/configuration/gaming)).

## 10. Per-session record

Add one row per capture. Apply the pass criteria in the [playtest session plan](playtest-session-plan-2070.md).

| Session ID | Actual date and time (time zone) | Commit | Build | ZIP SHA-256 | Runtime and Proton or Wine version | NVIDIA driver | Graphics API | Preset | Resolution and display mode | Scene | Avg FPS | 1% low FPS | Capture files | Pass / fail |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| | | | Release / dev | | | | | Low | | | | | | |
| | | | Release / dev | | | | | Medium | | | | | | |

Add the session to that day's work log as described in the [development records checklist](dev-records-checklist.md).
