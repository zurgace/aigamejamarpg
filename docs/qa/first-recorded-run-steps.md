# First recorded Title-to-credits run

> **QA Re-review 32 (main 686cd99, claude-mode f3eea4b), Jan 1, 2027:** NOT READY — stay on **45006d2**. The Sector 4 spawn double-height bug is fixed, but after the Sector 3 boss the exit requires x >= 36 while the arena floor ends at x = 24, and the post-boss printer at x = 32 is over the void.

> **QA Re-review 31 (`4816ddd`), Jan 1, 2027:** READY on static review — REX MODE can move from **`45006d2`** to **`4816ddd`**. Sector 4 squad decks now have side walls, and the simulated corner escapes are blocked. Confirm a clean Console on the first Editor open.

> **QA Re-review 30 (`3374d76`), Jan 1, 2027:** NOT READY — stay on **`45006d2`**. The Sector 3 fall planes, Sector 3 squad barriers and triggers are fixed, and the previous Sector 4 curb jump is blocked. Sector 4 squads can still be skipped by double jumping and dashing around the outer ends of their exit barriers.

> **QA Re-review 29 (`dfe121b`), Jan 1, 2027:** NOT READY — stay on **`45006d2`**. The Re-review 28 fixes work, but Sector 3's fall planes respawn the player on the main route after C1 and C2, and all six Sector 3 and Sector 4 squads can be skipped.

> **QA Re-review 28 (`34c4984`):** Stay on **`45006d2`** for the first recorded run. Do not move to `34c4984` until S3 `SquadSeal` (entry/exit walls), S4 cleared-squad lock barriers on Retry, and S3 lift `period` are fixed.


Editor Play Mode from Title.unity on CachyOS. Headings refer to docs/qa/smoke-test-first-open.md.

1. **Clone and check LFS / Install on CachyOS:** If needed, run `sudo pacman -S --needed git git-lfs base-devel` and `git lfs install`. In the repository root, run `git fetch origin`, `git checkout claude-mode`, `git pull --ff-only`, `git lfs pull`, and `git rev-parse --short HEAD`. Use the corrected local smoke test, which adds the hair picker, scrap checks, and post-boss gear-tear beat. Expect `9490059`. If the commit differs, record the actual commit. Confirm no working-tree file is still an LFS pointer.
2. **Install on CachyOS:** Install Unity Hub with `yay -S unityhub` or the official AppImage. Sign in to Unity Hub and activate a license. In **Installs**, install **Unity 6000.7.1f1** with **Windows Build Support (Mono)**.
3. **Clone and check LFS / Import and packages:** In Unity Hub, choose **Add** and select the repository root. Open the project with 6000.7.1f1 and wait until importing and compiling finish.
4. **Import and packages:** Confirm the Console shows zero red errors and zero compiler errors; if it was cleared, check `$HOME/.config/unity3d/Editor.log`. If there are red or compiler errors, stop here and record them.
5. **Scene setup:** Confirm Build Profiles lists the eleven enabled scenes with **Title** as scene 0, and that **Sector2_Foundry** is between **Sector1_Skybridge** and **Greybox_Arena**. Open `Assets/_Game/Scenes/Greybox_Arena.unity` and confirm **Movement Test Mode** (`movementTestMode`) on **GreyboxArenaBootstrap** is unticked.
6. **Start at Title: full game flow:** Open `Assets/_Game/Scenes/Title.unity`, but do not press Play yet.
7. **Timed-run proof for the FAQ minimum (OBS capture by REX MODE):** Record the commit from step 1 and write "Unity Editor Play Mode, 6000.7.1f1" as the build. Start OBS recording the whole screen, and show the system clock or note the clock time when recording starts.
8. **Start at Title: full game flow:** Press **Play** in Unity and wait for the Title card.
9. **Timed run (stopwatch, in the Editor) / Timed-run proof:** Click **Start** on Title. At that moment, start a stopwatch and note the real clock time with its time zone and the OBS recording time. This is the start stamp. Then choose a hair colour (the first-ever default is **Black**) and confirm once with **Continue** or Enter. Time spent in the hair picker counts as part of the run.
10. **Start at Title: full game flow:** Play normally, without Editor shortcuts and without cutting the recording: Hair colour (already confirmed) → pick a girl → Pairing Lounge → Kidnapping card → T0 tutorial (finish the lessons and defeat the Striker) → home-base printer → Skybridge → Lian → 2.5 s gear-tear beat → Sector 2 Foundry (G1 with double jump and air dash, two squads, Iris, acrobatics gear-tear, G2 wall run, cliff dive, exit portal) → Crown Spire → Astra Titan → Titan shrink → 2.5 s gear-tear beat → Heptarch Engine → 18 s ending beat → Ending and credits. At the start of the tutorial, check that the protagonist model or capsule appears, and that movement, lock-on, hair, and the palm VFX are fine either way. Log which visual appears. The imported model should now take the chosen hair colour on the hair only; if the hair ignores the swatch, or the model faces sideways or floats, log the recording time. In the tutorial, check that the avatar is valid or the capsule appears, that the swatches change only the hair, in Title and in Pause, and that there is no dark seam at the nape. Cross T0 and G09–G11 with single jumps, dodge a red sweep, and confirm Reversed Tide's 4 s cooldown on V or D-pad Right.
11. **Pause, Esc, and quit:** To change hair during the run, pause and open **Settings**, the fifth item. Confirm applies the colour; Esc discards the preview. Both return to the pause menu; then choose **Resume**. Record any time spent here as paused time. Confirm the shake toggle: turn **Shake** off in the pause menu, and heavy hits should not shake the camera. The Shake item is the sixth pause item and can be reached with Up/W or the gamepad D-pad and toggled with Enter, Space, or gamepad A.
12. **Home-base printer / Skybridge: squads and scrap:** Before collecting the home starter cache, confirm the hint "Collect the gold cache to open the lift." is visible anywhere in the room, and that it disappears after the cache is collected. When collecting the home starter cache (30 scrap) and defeating the first robots, check that scrap fragments fly to the hero's left hand and disappear in about 0.40 s, and that each reward is added only once. Open the home printer: it shows **Refinement charges 0**, and trying to print shows "No refinement charges. Defeat a sector boss to earn one." Confirm the lift opens without a print after collecting the starter cache. Watch later scrap intakes: reused fragments should still be cyan and fly for about 0.40 s, with one thread each.
13. **Gear-tear beat after Lian and Astra:** Let both first-time gear-tear beats play in full; they cannot be skipped the first time. Check that Lian awards 80 scrap and Astra awards 120, once each, and that the next scene loads once. Each of these gear-tears adds one refinement charge. At the Sector 3 approach printer, spend one charge if you want an upgrade: it rises by one level and Scrap is unchanged. Retrying must not add another charge. Record which upgrade was printed. Each beat is followed by a 0.5 s camera blend before the next scene. If you restart or die during a beat, check that the reward and the next scene still come through. If a projectile hits the player or controls remain locked afterward, log the recording time. If you die to Lian or Astra, die to Lian and Retry: the Defeated card appears, and Retry returns you inside the arena with full HP and the boss reset. While the death card is showing, Esc or gamepad Start should not open the pause menu. After Retry, time should resume and an interrupted Reversed Tide should not continue.
14. **Sign-off:** During the run, count deaths and falls separately. Log every death, fall, pause, skipped squad, and bug with the OBS recording timestamp. For bugs, include what happened and what you expected.
15. **Timed-run proof for the FAQ minimum (OBS capture by REX MODE):** When the **Ending** card with credits first appears, stop the stopwatch and note the real clock time with its time zone and the OBS recording time. This is the end stamp. Then stop OBS recording.
16. **Timed-run proof for the FAQ minimum (OBS capture by REX MODE):** In OBS, use **File > Show Recordings** to find the video. Keep the uncut file with the dated work records and note its file name.
17. **Timed run (stopwatch, in the Editor) / Timed-run proof / Sign-off:** Fill in `docs/qa/smoke-test-first-open.md`: commit and build, start and end stamps, total time, splits, deaths, falls, pauses, skipped squads, video file name, and pass or fail against 15 minutes.
18. **Sign-off:** Add today's entry to the daily work log used by the team (for example `docs/dev-log.md`, or the private records folder; see `docs/qa/dev-records-checklist.md`). Use the actual date and time in Eastern Time. Include the commit, the run result, and the video file name. Do not backdate it.

19. **Sector 2 Foundry:** Follow "Sector 2 Foundry" in the smoke test. Cross G1 with double jump plus air dash. After Iris, cross G2 by wall-jumping and then air-dashing toward the opposite wall, twice. Drop from the dive edge and use the exit portal. On Sector 3, ride the left wall of the old L3 gate to its end and land on R2_Deck. If G2 cannot be crossed even with the dash, stop the recorded run and log it.
20. **Windows workflow and installer:** These checks are for the friend build, not the recorded Editor run. Do not put the installer in the jam itch.io ZIP.

21. **Hero props:** Check the printer cores, gate seals, crucible gantry, and stack chunk as listed in the smoke test. They should not block the route.


22. **Re-review 23, ff1656e is NOT READY.** Before a recorded full run, break each reachable boss and confirm the deathblow prompt appears and works. Iris and Kaede fail this at ff1656e. Also confirm the Cradle Chamber entrance is passable; CradleWall_12 is hidden but its collider still blocks it.
23. **G2:** wall-jump, then dash to the far wall, twice. A no-dash crossing still fails.


24. **Re-review 24, fe80b3a is NOT READY.** First confirm the Editor compiles. The new Game.Tests assembly is expected to fail until it references the game scripts.
25. **Bosses:** break and deathblow every boss the lineup reaches, including Rhea and Kaede, and confirm the HUD bar.
26. **Cradle:** walk from FINAL_GATE into the chamber. **Level 4 Heavy:** hold, then release.


27. **Re-review 25, 629bd34 is READY on static review.** On the first Editor open, confirm the Console is clean and the Edit Mode tests appear.
28. **Bosses:** break and deathblow Mireille, Vela, and every other boss the lineup reaches.
29. **Squads:** clear each locked Sector 2 and final-approach squad and confirm the barriers open.


30. **Re-review 26, 45006d2 is READY on static review.** Confirm the Console is clean on the first Editor open.
31. **Rhea:** finish both phases, including a held uppercut or flurry finisher, then deathblow and confirm the gear-tear. Pause and Retry during the hold.
32. **Heptarch and F9:** finish the Heptarch and confirm the ending. Press F9 in pause, on the death card and during the ending, and confirm input still works.


33. **Re-review 27, ee93c44 is NOT READY.** Stay on 45006d2 until the Sector 4 route flag, arena ring walls, drop shaft and Miyako melee parry routing are fixed.
34. **Once fixed:** play one non-Miyako run through Sector 4 -> Miyako gear-tear -> drop shaft -> Cradle, and one Miyako-picked run confirming S4 skip and plinth 5.

35. **Re-review 29, dfe121b is NOT READY (Jan 1, 2027).** Stay on 45006d2 for the recorded run and friend build until the Sector 3 fall planes are restored and Sector 3 and Sector 4 squad locks cover the full decks.
36. **Once fixed:** in Sector 3, descend past C1 and C2 without being respawned on solid ground. Fight every Sector 3 and Sector 4 squad when recording; if any squad is bypassed, note it in the run log. Confirm the S3-B prompt "Double jump, then dash." and ride each lift without a teleport.
37. **Re-review 30, 3374d76 is NOT READY (Jan 1, 2027).** Stay on 45006d2 for the recorded run and friend build. Sector 3 fall planes and squad locks now pass in simulation, but all three Sector 4 squads can be skipped by jumping around the outer ends of the exit barriers.
38. **Once fixed:** confirm both Editor test classes run, cross every Sector 4 squad gate only after clearing the squad, and confirm the full-width Sector 4 barriers open on clear and stay open after Retry and Restart Checkpoint.
39. **Re-review 31, 4816ddd is READY on static review (Jan 1, 2027).** Use claude-mode at 4816ddd for the recorded run and friend build. On the first Editor open, confirm a clean Console and run the EditMode tests. In Sector 4, confirm each squad's side walls disappear when the squad is cleared and stay disabled after Retry.

## Re-review 32 recorded-run note

Do not use 686cd99 or claude-mode f3eea4b for the recorded run. After Sector 3, the next scene loads only at x >= 36, past the arena floor edge at x = 24.


## Re-review 33 recorded-run note

Main ab4bf66 and claude-mode 3e4b81c are READY on static review (Jan 1, 2027). After the Sector 3 gear-tear, walk the exit bridges past x 36 and confirm the route into Sector 4, and the route to the finale when Miyako is picked. Time a full picked-Miyako run. The static estimate is not proof of 30 minutes.

## Re-review 33b recorded-run note

claude-mode 7d90599 is READY on static review (Jan 1, 2027). Printers now refine and equip stolen abilities and link to the home base; the four old printer upgrades are removed. FoldstepDraw, SecondStep, CommandSweep, CatchlineDraw and WheelstepRhythm still use Quick Draw, as they did before.
