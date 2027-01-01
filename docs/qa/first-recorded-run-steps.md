# First recorded Title-to-credits run

Editor Play Mode from Title.unity on CachyOS. Headings refer to docs/qa/smoke-test-first-open.md.

1. **Clone and check LFS / Install on CachyOS:** If needed, run `sudo pacman -S --needed git git-lfs base-devel` and `git lfs install`. In the repository root, run `git fetch origin`, `git checkout claude-mode`, `git pull --ff-only`, `git lfs pull`, and `git rev-parse --short HEAD`. Expect `aca936f`; if it differs, record the actual commit. Confirm no working-tree file is still an LFS pointer.
2. **Install on CachyOS:** Install Unity Hub with `yay -S unityhub` or the official AppImage. Sign in to Unity Hub and activate a license. In **Installs**, install **Unity 6000.7.1f1** with **Windows Build Support (Mono)**.
3. **Clone and check LFS / Import and packages:** In Unity Hub, choose **Add** and select the repository root. Open the project with 6000.7.1f1 and wait until importing and compiling finish.
4. **Import and packages:** Confirm the Console shows zero red errors and zero compiler errors; if it was cleared, check `$HOME/.config/unity3d/Editor.log`. If there are red or compiler errors, stop here and record them.
5. **Scene setup:** Confirm Build Profiles lists the ten enabled scenes with **Title** as scene 0. Open `Assets/_Game/Scenes/Greybox_Arena.unity` and confirm **Movement Test Mode** (`movementTestMode`) on **GreyboxArenaBootstrap** is unticked.
6. **Start at Title: full game flow:** Open `Assets/_Game/Scenes/Title.unity`, but do not press Play yet.
7. **Timed-run proof for the FAQ minimum (OBS capture by Peter):** Record the commit from step 1 and write "Unity Editor Play Mode, 6000.7.1f1" as the build. Start OBS recording the whole screen, and show the system clock or note the clock time when recording starts.
8. **Start at Title: full game flow:** Press **Play** in Unity and wait for the Title card.
9. **Timed run (stopwatch, in the Editor) / Timed-run proof:** Click **Start** on Title. At that moment, start a stopwatch and note the real clock time with its time zone and the OBS recording time. This is the start stamp.
10. **Start at Title: full game flow:** Play normally, without Editor shortcuts and without cutting the recording: pick a girl → Pairing Lounge → Kidnapping card → T0 tutorial (finish the lessons and defeat the Striker) → home-base printer → Skybridge → Lian → Crown Spire → Astra Titan → Heptarch Engine → 18 s ending beat → Ending and credits.
11. **Sign-off:** During the run, count deaths and falls separately. Log every death, fall, pause, skipped squad, and bug with the OBS recording timestamp. For bugs, include what happened and what you expected.
12. **Timed-run proof for the FAQ minimum (OBS capture by Peter):** When the **Ending** card with credits first appears, stop the stopwatch and note the real clock time with its time zone and the OBS recording time. This is the end stamp. Then stop OBS recording.
13. **Timed-run proof for the FAQ minimum (OBS capture by Peter):** In OBS, use **File > Show Recordings** to find the video. Keep the uncut file with the dated work records and note its file name.
14. **Timed run (stopwatch, in the Editor) / Timed-run proof / Sign-off:** Fill in `docs/qa/smoke-test-first-open.md`: commit and build, start and end stamps, total time, splits, deaths, falls, pauses, skipped squads, video file name, and pass or fail against 15 minutes.
15. **Sign-off:** Add today's entry to the daily work log used by the team (for example `docs/dev-log.md`, or the private records folder; see `docs/qa/dev-records-checklist.md`). Use the actual date and time in Eastern Time. Include the commit, the run result, and the video file name. Do not backdate it.
