# Trailer shot plan — GDD v0.5

Written and revised Jan 1, 2027 (Eastern) for Unity URP. Source: GDD v0.5 on `zurgace/aigamejamarpg`, branch `claude-mode`, and the Boss #1 spec in `docs/design/boss1-duelist-spec.md`. **GDD v0.5 wins every conflict** with earlier plans or notes. This replaces `trailer-shot-plan.md`.

- Exact timings, bars, music, sound effects and cards: `trailer-cue-sheet.md`
- Development schedule: `build-requirements.md`

**Corrections from the old plan:** the three Sector 1 Duelists — Lian (crescent glaive), Kaede (curved blade) and Mireille (court blade) — all fight **on foot**. Lian's mechanical horse is only a stretch-goal entrance and is not used. The giant punch belongs to **Sector 3, Crown Spire**, where the Conductor absorbs the Titan Core. It is now only an optional edited montage shot.

**Trailer rules:** verified Jan 1, 2027 against the official FAQ at [joinaigamejam.com](https://joinaigamejam.com/). The entire trailer, including titles and credits, must be **60 seconds or less** and include **at least 30 seconds of unedited gameplay** across one or more clips. Splitting is now allowed, but this plan keeps one continuous take.

**Placeholder title and names:** REX MODE deferred the final game title and character names. **[TITLE]**, **Astra** (the rescued woman) and **Lian** (the Sector 1 Duelist) are placeholders. The character artist may rename Astra and Lian; other character names mentioned here are also working names from GDD v0.5.

**Music production:** on hold while REX MODE and Elf decide who handles it. Generate nothing. Sector 1 exploration and combat and the Lian/Duelist fight all use 180 BPM, per REX MODE's decision. Sector 2 (Rhea, 160 BPM) and Sector 3 (Titan, 150 BPM half-time) are proposed but undecided.

**Version B — alternative pending REX MODE:** use two unedited clips, about 25.7 s of Sector 1 beginning with the Striker fight and about 6 s of the Titan punch, for about 31.7 s of unedited gameplay. The continuous take remains the current plan.

## Overview

Total length **0:54.200 (54.200 s)**, including the final title. Both public votes judge trailers only, so the first second already shows a parry, and the premise is clear before five seconds have passed.

**Featured cast:** Astra [placeholder] is the rescued woman; Lian [placeholder] is the Sector 1 Duelist; Iris or Vela [placeholder] is the Sector 3 Conductor. This is a legal lineup under GDD v0.5 because Astra is not a Duelist. Astra's midnight blue contrasts with the later red lighting, and Lian's crimson and bronze read clearly against the cyan city. Keep the same lineup in all connected story shots.

| Time | Section | What the viewer sees | Music |
| --- | --- | --- | --- |
| 0:00.000–0:04.933 | Hook | Frame 1 is already mid-fight: Lian's glaive is descending. The hero perfect-parries at 0:00.600 (A1.2) with a burst of white-gold sparks. Cut to Astra smiling, the other women closing in, the capture drone taking her, and the hero catching his katana. Cards: **YOU CHOSE HER.** / **THEY TOOK HER.** | 180 BPM, full Sector 1 layers from frame 1 |
| 0:04.933–0:06.400 | Selection | Selection screen with eight women and Astra highlighted, with a quiet sour music-box note. | 180 BPM |
| 0:06.400–0:36.933 | **Unedited gameplay: one continuous clip, 30.533 s** | Sector 1 traversal → one robot → printer passed without stopping → boss gate → Lian's red dash charge and red sweep avoided → four perfect parries, with the posture break on the fourth → first deathblow. | 180 BPM throughout; Duelist intro enters on the downbeat at **0:17.600** |
| 0:36.933–0:43.533 | Montage | Optional Sector 3 giant punch; printer upgrade; final deathblow. | 180 BPM: transition band until 0:38.200, then Phase 2 |
| 0:43.533–0:48.867 | Reunion | Astra runs to the hero: "You came all the way down for me." | Music box → silence |
| 0:48.867–0:51.533 | Mask reveal | The lights turn red and Astra's mask slips. Show only this reveal, with no line or at most **"The masquerade ends."** Do not use the full GDD twist line. | Distorted motif |
| 0:51.533–0:54.200 | Final title | Hold on Astra's possessive face as **[TITLE]** appears. No credits are included. | Final chord → music box → silence |

The hook uses only Sector 1 combat plus the intro scenes. If the kidnapping scene is late, make a rough cut from Sector 1 footage, but the final hook needs the real kidnapping shots because they establish the story.

**Trailer revisions:** the trailer was shortened from 70.667 s by removing montage shots, part of the introduction and part of the ending. For GDD v0.5, the unedited take keeps its original boundaries and shows the full first-encounter intro. The edited montage now starts Phase 2 at 0:38.200 and cuts on that section's downbeats; the trailer ends at 0:54.200.
## Unedited gameplay take

Use the final stretch of the real Skybridge Causeway leading into the Sector 1 boss arena. These must be scenes a normal player passes through, connected without a loading screen. Start near the end because each full traversal lane lasts 2–3 minutes and the take can show only about 11 seconds of it.

The route needs only MVP movement: run, jump, ground dash and one air dash. Wall-runs, double jumps and rails are target features. If a wall-run is already polished, it can replace the second jump in A7, but do not delay the capture for it.

**Deathblow staging:** Sector 1 bosses have two health segments of 300 HP. The take starts with Lian at 300 HP and 0 posture. The hero makes no katana attacks against her before the deathblow. Four perfect parries against her blade combos take her posture through 30 → 60 → 90 → 100; the third causes a 1.5 s stagger and the fourth causes the posture break. The hero then performs the **first deathblow**, which removes segment 1 and triggers phase 2. The separate montage shows a **final deathblow** on her second segment. REX MODE approved this staging. This avoids changing the boss's health or posture before recording. No card should claim that the first deathblow killed her.

If a full two-phase fight proves too hard to fit, still do not alter the boss's real stats for the trailer. A later separate recording can show the final deathblow.

### What must be in-game and polished

1. **Route and art.** About 80–100 m of Skybridge Causeway: start platform, two gaps of roughly 6–7 m, a platform with the robot squad, the pre-boss printer checkpoint, the boss gate and the arena. Verify gap distances in game and adjust them to comfortable jump + air-dash distances with forgiving edges. Final toon materials, baked lighting, clear landing-edge markings, and a background that shows the megastructure. No greybox, placeholder textures or flickering.
2. **Hero.** Finished adult hero model and animations: run, dash, jump, air dash, light and heavy landing, light combo, heavy Rising Cut, dash strike, parry, dodge and deathblow. Normal movement tuning from `CombatTuning` and the movement settings: 8 m/s run, 5 m dash in 0.18 s, 0.45 s dash cooldown, one air dash refreshed on landing, coyote time and jump buffer.
3. **Camera.** Third-person orbit camera 4.5 m behind the hero, with collision pull-in and the normal speed-based FOV change (70° → 78°). Lock-on must keep both fighters visible. No clipping through platforms, sudden spins or obstruction by the arena gate.
4. **Robots.** One normal Sector 1 squad of three R-1 Strikers (40 HP, 40 posture). The first falls to dash strike + three light hits (12 + 10 + 10 + 14 = 46 damage). Scrap drops and can be collected. The other two must not block the path to the gate. Leaving them behind should not pause the game or close the route.
5. **Boss transition.** The printer checkpoint is visible but the hero passes it. Crossing the gate queues the Duelist music; on the next downbeat, 0:17.600, switch directly from Sector 1 to the Duelist intro while Lian's **first-encounter intro** starts. Both tracks are 180 BPM; there is no tempo change or tempo crossfade. Capture the first encounter, not a retry. The intro lasts 4 bars (5.33 s); the in-game nameplate slams in at **0:20.267 (B3.1)**, 2.67 s into the intro, with a matching music hit. Control returns and Phase 1 music starts at **0:22.933 (B5.1)**. The shorter 2-bar retry intro is not used in the trailer. Preload boss audio at the printer to avoid a hitch.
6. **Duelist.** Lian fully modeled on the shared adult rig, fighting on foot with her crescent glaive. Working moves: three-hit blade combo, red-glow dash charge, posture break, deathblow and phase transition. White telegraphs for parryable attacks and red for unparryable ones. Three consecutive perfect parries stagger her for 1.5 s and retain posture; four clean perfect parries against blade combos break a fresh Phase 1 or Phase 2 posture meter.
7. **Combat feedback.** Perfect parry within 0.10 s, normal parry to 0.20 s, white-gold perfect-parry sparks, hit-stop, posture meter, deathblow prompt and the 0.9 s stylized deathblow. The approach dash takes 0.12 s and stops 1.0 m from Lian. The cut and music sting fire together on `OnDeathblowImpact` at 0.40 s; both fighters remain locked until the 0.90 s animation ends. Phase 2 begins 2.67 s after the deathblow starts, at 0:38.200 in the trailer. The take ends before that, and the edited montage brings in Phase 2 music at 0:38.200.
8. **Audio.** Integrate both existing SFX sets and all four Sector 1 stems (Base, Traversal, Combat rhythm, Combat guitars), plus Duelist intro, phases 1 and 2, and the posture and deathblow stings. Use the new 4-bar sting for the first encounter and the existing 2-bar sting for retries. Parry audio hooks only to the player-side `OnParryResolved` event. Sector 1 exploration and combat and both Duelist phases run at 180 BPM, with Sector 1 changing directly to the Duelist intro on a bar downbeat. Layer changes and the boss-gate transition must happen automatically in game. Ducking must work. For a rough cut before music is approved, record a silent-music or SFX-only test, but the final continuous take needs the final in-game audio.
9. **HUD.** Readable health, player and enemy posture, boss nameplate with two health segments, scrap count and deathblow prompt. Subtitles, if the boss intro shows one, must fit on screen.
10. **Performance.** The same route should run at 60 fps on the Ryzen 7 2700X / RTX 2070 target at Low or Medium settings when not recording. Warm up shaders before the selected segment so there are no first-use hitches.

### Rules for preserving the take

- Trim only the beginning and end of one recording. Keep at least 30 seconds; this edit uses 30.533 seconds.
- Play at normal speed. No internal cuts, speed changes, zooms, freezes, reframing, added effects or color correction that hides a cut.
- No text cards, titles, logos, credits or added overlays. Show the normal HUD. The only title appears at the end, after the unedited take.
- Keep the captured game audio, including the in-game switch from Sector 1 to Duelist music.
- Use debug setup **only before** the selected segment to force the lineup, reset the hero and start the music. During the segment, play manually with normal controls. No god mode, changed damage, changed posture, skipped boss phases or forced boss states. A capture preset selected before recording may choose the order of Lian's normal attacks, as GDD v0.5 allows for the fourth attack; every attack must keep its normal timing, telegraph and posture damage, and the player performs every response manually.
- Keep the untouched source recording, build commit and in/out frame numbers as proof.

## Capture checklist

Use Unity Recorder (`com.unity.recorder`, installed through Package Manager) in the Unity Editor: **Window > General > Recorder > Recorder Window**.

**Before recording**
- [ ] Record from a clean, committed build. Note the branch and commit, Unity version and Recorder version. Check that the build contains none of the removed Dec 31 style-test art and nothing from the MMO project.
- [ ] Use one Game view only. Set its aspect ratio to 16:9. Close or hide the Editor console notifications; turn off Game view gizmos, Stats, and debug overlays.
- [ ] Hide all debug panels, FPS counters and developer watermarks before the selected segment. Disable desktop notifications.
- [ ] Force the lineup before recording: Astra chosen, Lian in Sector 1. Record the seed.
- [ ] Fix the hero's hair color and keep it the same across all shots.
- [ ] Project Settings > Audio > Default Speaker Mode: **Stereo**. Use one Audio Listener.
- [ ] Set the URP quality level to the same Medium or High preset used for the rest of the trailer, provided it records smoothly. Keep time scale at 1.
- [ ] Free at least 10 GB of disk space. Save outside the Unity project or in an ignored folder.
- [ ] Run through the route once to warm up shaders and effects.

**Unity Recorder settings**
- [ ] Recorder: **Movie**. Recording Mode: **Manual**. Exit Play Mode: off.
- [ ] Source: **Game View**, so the HUD is captured. Do not use Simulator view.
- [ ] Output resolution: **1920×1080**, FHD preset or Custom, **16:9**.
- [ ] Frame rate: **Constant, 60 fps**, with **Cap FPS** enabled. This gives the editor exact frames for the bar grid.
- [ ] If Constant capture makes parry timing unreliable, record with **Variable, Max FPS 60** instead. Unity's documentation describes Variable as the usual choice for gameplay. For the edit, convert the whole recording to constant 60 fps without changing its duration, and verify audio sync.
- [ ] Include Audio: **on**. Unity sends captured audio to the Recorder rather than the system output during recording, so practice visually as well as by ear.
- [ ] Format on Windows: Unity Media Encoder, **H.264 MP4**, Custom bitrate **40–50 Mbps**, or High quality. On REX MODE's CachyOS machines, Unity's built-in H.264 MP4 and ProRes encoders are not supported on Linux; use **VP8 WebM** at High quality, or a configured FFmpeg encoder, or the OBS fallback.
- [ ] File name: `sector1_continuous_<build>_<date>_take<NN>`. Never overwrite a successful take.
- [ ] Starting the Recorder starts Play mode. Start recording, load or jump to the preconfigured start point, reset, and only then begin the selected segment. Keep those setup seconds in the source file and trim them away later.

**HUD**
- [ ] **Continuous take: HUD on.** Show health, posture, boss health segments, scrap and prompts, exactly as a player sees them. Mouse cursor locked or hidden.
- [ ] **Edited combat and traversal shots:** HUD on by default, for consistency.
- [ ] **Story cutscenes and ending:** gameplay HUD off; keep the game's own dialogue subtitles. These are separate recordings, so hide the HUD before starting each one.
- [ ] Never add cards, titles, logos or credits over the unedited take.

**During and after**
- [ ] Record about 3 seconds of lead-in before the selected segment and stop only after the end point, ideally 2 seconds later.
- [ ] Capture at least three complete successful takes and choose the best.
- [ ] Check the chosen file with a media player or ffprobe: 1920×1080, 60 fps, stereo audio in sync, no dropped sections.
- [ ] Watch and listen to the entire selected segment once. Reject any fall, respawn, camera glitch, missed parry that damages the hero, debug UI, or audio dropout.

**Fallback capture:** OBS Studio can record a standalone build. On CachyOS, install OBS with `sudo pacman -S obs-studio`. Use 1920×1080 base and output resolution, 60 fps, game or window capture, and MKV recording with game audio only. This lets the player hear the game while performing. Do not capture microphone or desktop notifications.

**Final export:** verify that the exported file, including the final title and any credits, is **60 seconds or less** (planned: 0:54.200) and contains at least 30 seconds of unedited gameplay. 1920×1080, 60 fps, H.264, about 20–30 Mbps, AAC stereo 48 kHz. Target about −14 LUFS integrated and true peak at or below −1 dBTP. Match the edited sections to the captured take's level.

## Practice route

Times below are **seconds from the start of the continuous take**; trailer time = take time + 6.4 s. Place temporary timing markers only in the practice tool, outside the recorded image, or use them before recording and remove them afterward.

**Setup:** before the selected segment, place the hero on the start platform with full health, reset all robots and Lian, and hide the setup UI. Start moving a moment before the selected segment so the first frame is already in motion. Start the 180 BPM Sector 1 music so that the selected first frame, 0:06.400, falls 32 frames (0.533 s) before the downbeat of Sector 1 loop bar 1 at 0:06.933 (A6.1). The first frame itself is A5.3 +8f; this places the Duelist intro on a downbeat at 0:17.600.

| Take time | Trailer bar | Action | Input |
| --- | --- | --- | --- |
| 0.0 | A5.3 +8f | Already running along the start platform; dash forward. | W, Shift |
| 1.6–2.8 | A6.4 +4f–A7.3 +16f | Jump the first gap, air-dash at 2.0 s, land by about 2.8 s. | Space, Shift in air |
| 3.2–4.4 | A8.1–A8.4 +12f | Jump the second gap, air-dash at 3.6 s, land. | Space, Shift in air |
| 4.8–6.0 | A9.1 +16f–A10.1 +8f | Dash-strike the lead Striker, then three light attacks. It is destroyed. | Shift + Left mouse, then 3× Left mouse |
| 6.8 | A10.3 +16f | Collect scrap. | W |
| 8.0 | A11.3 +8f | Dash past the other Strikers. | W, Shift |
| 9.6–10.8 | A12.4 +4f–A13.3 +16f | Run past the printer checkpoint. **Cross the boss gate after 9.867 s and by 10.8 s**, ideally 10.4 s (trailer 0:16.800). At 180 BPM, crossing at 9.867 s or earlier would start the intro one bar too soon. | W, Shift |
| 11.200 | B1.1 | **Music switches from Sector 1 to the Duelist on this downbeat, still at 180 BPM.** Lian's first-encounter intro plays for 4 bars (5.33 s). | None |
| 13.867 | B3.1 | In-game nameplate slam at 0:20.267, with the intro music hit. | None |
| 16.533 | B5.1 | Control returns and Phase 1 music starts at 0:22.933; lock on and stay 4–10 m from Lian without attacking. | Middle mouse, WASD |
| 17.400 | B5.3 +12f | Lian shows the red dash-charge warning. | — |
| 18.200 | B6.2 | Dodge sideways. Lian's posture stays 0. | A or D + Shift |
| 18.533–20.200 | B6.3–B7.4 | Move within 3.0 m while Lian recovers. | WASD |
| 20.500 | B7.4 +18f | Lian shows the red low-sweep warning. | — |
| 21.200 | B8.3 | Jump over the sweep. Lian's posture stays 0. | Space |
| 21.867 | B9.1 | Land and face Lian within 3.5 m. Do not attack. | WASD |
| 23.333 | B10.1 +8f | Lian raises her blade, white telegraph. | — |
| 23.933 | B10.3 +4f | Perfect parry 1 → posture 30. | Q |
| 24.533 | B11.1 | Perfect parry 2 → posture 60. Wait for the delayed cut. | Q |
| 25.533 | B11.4 | Perfect parry 3 on the delayed cut → posture 90; Lian staggers for 1.5 s. | Q |
| 25.533–28.533 | — | Stay within 2.2 m. Do not attack. The stagger ends at 27.133 (B12.4 +16f), including 0.10 s hit-stop. Lian waits 0.8 s and starts the next blade combo at 27.933 (B13.3 +4f). | WASD if needed |
| 28.533 | B14.1 | **Perfect parry 4 → posture 100, break.** | Q |
| 29.133 | B14.2 +16f | Press Deathblow with a fresh press, within 2.2 m and within the 2.5 s break. | E |
| 29.253 | about B14.3 +3f | The 0.12 s approach dash ends 1.0 m from Lian. | None |
| 29.533 | B14.4 | `OnDeathblowImpact` removes the first health segment and plays the deathblow sting. | None |
| 30.153 | about B15.1 +17f | Deathblow animation ends after 0.90 s plus 0.12 s hit-stop; both fighters unlock. | None |
| 30.533 | B15.3 | Stop the selected segment just after the deathblow animation ends. | None |

These are recorded-time targets. The corrected GDD v0.5 and Boss #1 spec give the four-parry sequence as 4.30 s of gameplay time in Phase 1: parries at 0.00, 0.50 and 1.40 s (hit 3 is a delayed cut), then a 1.5 s stagger, 0.80 s neutral and 0.60 s startup before the fourth parry. The spec's times exclude hit-stop: Boss #1 spec line 65 says hit-stop "uses unscaled real time, excluding pause, and pauses gameplay time," and line 182 says to add 0.30 s for the three earlier perfect parries. Recorded offsets are therefore 0.00, 0.60, 1.60 and **4.60 s**. Shoot for the first parry on its target; the following parries follow the game's own rhythm, so some fall between beats.

**Verify posture first.** GDD v0.5 §4.6 and Boss #1 spec §4.1 now define the values. On the greybox, log Lian's posture and confirm 0 after both avoided red attacks, then 30, 60, 90 and a break at 100. Retake if any katana hit lands on Lian before the deathblow, if a parry is only normal, or if the fourth attack is not another blade combo. Each light hit would add 8–12 posture, a dash strike 10 and a heavy 30. Avoid pressing Parry twice within 0.30 s, which shortens the next parry window.

**Practice order**
1. Run the traversal and gate crossing alone until three consecutive runs reach the gate in the target window.
2. Practice the Duelist alone until three consecutive runs produce four perfect parries and the first deathblow at the planned times, about 19.3 seconds after entering the arena.
3. Join the two halves. If the gate crossing is early, run rather than dash on the last stretch; if late, add a dash.
4. Do five full recorded rehearsals, then capture the final takes.

**Simpler route fallback:** if the robot encounter makes the take unreliable, route around the squad using the same real lane and spend that time on one additional jump. Keep the same gate time and boss section. Show robot combat only in the edited montage.

## Optional Sector 3 shot

Use a 3.933-second edited shot at **0:36.933–0:40.867**: the giant Conductor throws her punch in the game's 0.20× slow motion, the hero parries at **0:38.200 (C1.1)**, and the shockwave knocks her fist aside. Decide by **Jan 18** whether this shot is available, because it is not required to make the trailer. In both versions, hold the transition band until **0:38.200**, 2.67 s after the deathblow began at 0:35.533, then start Phase 2 music.

**Fallback:** the same 3.933-second slot is an **edited montage** that jumps ahead to two excerpts of a separate Phase 2 recording, made after the transition and Phase 2 armor ended. From **0:36.933–0:38.867 (B15.3–C1.3)**, a wide shot behind the hero shows the first blade combo: perfect parries at **0:36.933 (B15.3)**, **0:37.483 (B15.4 +13f)** and **0:38.433 (C1.1 +14f)**. Hit 3 is the delayed cut; parrying it causes only a 1.5 s stagger, and posture stops at 90.

At **0:38.867 (C1.3)**, make a visible hard cut to a closer, cropped view (about 1.5×) and bring in **FIGHT YOUR WAY DOWN.** The cut skips 1.600 s of the source recording. Phase 2 music enters earlier, at **0:38.200 (C1.1)**, and stays unmuffled in this version. Lian recovers and starts another blade combo; **perfect parry 4 breaks her posture at 0:39.533 (C2.1)**. The printer shot follows at **0:40.867 (C3.1)**. In the uncut Phase 2 source, the parries occur at 0.00, 0.45, 1.30 and 3.90 s of gameplay time, or 0.00, 0.55, 1.50 and 4.20 s with hit-stop. Exact cues are in the cue sheet.

## Public content

- Trailer, thumbnail and description: no links or URLs, QR codes, download links, store pages, offsite directions or playtest requests.
- No real person's name, likeness or voice, including clones and lookalikes. Keep all dialogue as the original fictional subtitles. Use no real or cloned voices.
- All characters are clearly adults and fully clothed. Keep violence stylized and non-gory.
- Use only footage from the actual game. Log every AI tool and licensed asset in `AI_DISCLOSURE.md`.

**Draft description**

> [TITLE]
> You choose one of eight. The other seven take her.
> Cross a shattered megastructure, defeat the rivals guarding each sector, and bring her back. Every run draws a new set of rivals.

## REX MODE's decisions

1. **Title and names:** deferred. Keep **[TITLE]**, Astra and Lian as placeholders pending the character artist's final names.
2. **Deathblow:** approved. The unedited take ends with the first, phase-changing deathblow; the final deathblow is shown in the montage.
3. **Twist:** approved as the mask reveal only, with at most a short line such as "The masquerade ends." The full GDD twist line is excluded from the trailer.
4. **Suno:** deferred. All Suno prompts remain pending REX MODE's confirmation of the plan and commercial rights.
