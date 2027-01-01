# Trailer shot plan — GDD v0.3

Written and revised Jan 1, 2027 (Eastern) for Unity URP. Source: `zurgace/aigamejamarpg`, branch `claude-mode`, `docs/GDD.md` v0.3. **GDD v0.3 wins every conflict** with earlier plans or notes. This replaces `/workspace/jam-audio/plan/trailer-shot-plan.md`.

- Exact timings, bars, music, sound effects and cards: `trailer-cue-sheet.md`
- Development schedule: `build-requirements.md`

**Corrections from the old plan:** the three Sector 1 Duelists — Lian (crescent glaive), Kaede (curved blade) and Mireille (court blade) — all fight **on foot**. Lian's mechanical horse is only a stretch-goal entrance and is not used. The giant punch belongs to **Sector 3, Crown Spire**, where the Conductor absorbs the Titan Core. It is now only an optional edited montage shot.

**Trailer rules:** verified Jan 1, 2027 against the official FAQ at [joinaigamejam.com](https://joinaigamejam.com/). The entire trailer, including titles and credits, must be **60 seconds or less** and include **at least 30 seconds of unedited gameplay** across one or more clips. Splitting is now allowed, but this plan keeps one continuous take.

**Placeholder title and names:** Peter deferred the final game title and character names. **[TITLE]**, **Astra** (the rescued woman) and **Kaede** (the Sector 1 Duelist) are placeholders. The character artist may rename Astra and Kaede; other character names mentioned here are also working names from GDD v0.3.

## Overview

Total length **0:53.600 (53.60 s)**, including the final title. Both public votes judge trailers only, so the first second already shows a parry, and the premise is clear before five seconds have passed.

**Featured cast:** Astra [placeholder] is the rescued woman; Kaede [placeholder] is the Sector 1 Duelist; Iris or Vela [placeholder] is the Sector 3 Conductor. This is a legal lineup under GDD v0.3 because Astra is not a Duelist. Astra's midnight blue contrasts with the later red lighting, and Kaede's white and indigo read clearly against the cyan city. Keep the same lineup in all connected story shots.

| Time | Section | What the viewer sees | Music |
| --- | --- | --- | --- |
| 0:00.000–0:04.800 | Hook | Frame 1 is already mid-fight: Kaede's blade is descending. The hero perfect-parries at 0:00.400 with a burst of white-gold sparks. Cut to Astra smiling, the other women closing in, the capture drone taking her, and the hero catching his katana. Cards: **YOU CHOSE HER.** / **THEY TOOK HER.** | 150 BPM, full Sector 1 layers from frame 1 |
| 0:04.800–0:06.400 | Selection | Selection screen with eight women and Astra highlighted, with a quiet sour music-box note. | 150 BPM |
| 0:06.400–0:37.600 | **Unedited gameplay: one continuous clip, 31.2 s** | Sector 1 traversal → one robot → printer passed without stopping → boss gate → Kaede parries, red-charge dodge, posture break and first deathblow → start of phase 2. | 150 BPM, then **180 BPM at 0:17.600** |
| 0:37.600–0:42.933 | Montage | Optional Sector 3 giant punch; printer upgrade; final deathblow. | 180 BPM |
| 0:42.933–0:48.267 | Reunion | Astra runs to the hero: "You came all the way down for me." | Music box → silence |
| 0:48.267–0:50.933 | Mask reveal | The lights turn red and Astra's mask slips. Show only this reveal, with no line or at most **"The masquerade ends."** Do not use the full GDD twist line. | Distorted motif |
| 0:50.933–0:53.600 | Final title | Hold on Astra's possessive face as **[TITLE]** appears. No credits are included. | Final chord → music box → silence |

The hook uses only Sector 1 combat plus the intro scenes. If the kidnapping scene is late, make a rough cut from Sector 1 footage, but the final hook needs the real kidnapping shots because they establish the story.

**Cuts from the 70.667 s version:** the montage lost 8 seconds (Gunner reflection, robot destruction, other Duelists, Heptarch Engine shots, and 1.333 s of the giant-punch sequence). The introduction lost 6.4 seconds (separate sweet scene, extra traversal and robot shots, and the early title card). The ending lost 2.667 seconds because the twist now uses only a short line. The 31.2-second unedited take is unchanged.
## Unedited gameplay take

Use the final stretch of the real Skybridge Causeway leading into the Sector 1 boss arena. These must be scenes a normal player passes through, connected without a loading screen. Start near the end because each full traversal lane lasts 2–3 minutes and the take can show only about 11 seconds of it.

The route needs only MVP movement: run, jump, ground dash and one air dash. Wall-runs, double jumps and rails are target features. If a wall-run is already polished, it can replace the second jump in A7, but do not delay the capture for it.

**Deathblow staging:** Sector 1 bosses have two health segments of 300 HP. The take starts the boss at full health and posture. The hero breaks her posture and performs the **first deathblow**, which removes segment 1 and triggers phase 2. The separate montage shows a **final deathblow** on her second segment. Peter approved this staging. This avoids changing the boss's health or posture before recording. No card should claim that the first deathblow killed her.

If a full two-phase fight proves too hard to fit, still do not alter the boss's real stats for the trailer. A later separate recording can show the final deathblow.

### What must be in-game and polished

1. **Route and art.** About 80–100 m of Skybridge Causeway: start platform, two gaps of roughly 6–7 m, a platform with the robot squad, the pre-boss printer checkpoint, the boss gate and the arena. Verify gap distances in game and adjust them to comfortable jump + air-dash distances with forgiving edges. Final toon materials, baked lighting, clear landing-edge markings, and a background that shows the megastructure. No greybox, placeholder textures or flickering.
2. **Hero.** Finished adult hero model and animations: run, dash, jump, air dash, light and heavy landing, light combo, heavy Rising Cut, dash strike, parry, dodge and deathblow. Normal movement tuning from `CombatTuning` and the movement settings: 8 m/s run, 5 m dash in 0.18 s, 0.45 s dash cooldown, one air dash refreshed on landing, coyote time and jump buffer.
3. **Camera.** Third-person orbit camera 4.5 m behind the hero, with collision pull-in and the normal speed-based FOV change (70° → 78°). Lock-on must keep both fighters visible. No clipping through platforms, sudden spins or obstruction by the arena gate.
4. **Robots.** One normal Sector 1 squad of three R-1 Strikers (40 HP, 40 posture). The first falls to dash strike + three light hits (12 + 10 + 10 + 14 = 46 damage). Scrap drops and can be collected. The other two must not block the path to the gate. Leaving them behind should not pause the game or close the route.
5. **Boss transition.** The printer checkpoint is visible but the hero passes it. Crossing the gate starts Kaede's intro. The music direction calls for a 2-bar intro (2.67 s); the intro animation should end when phase 1 music begins so the player gets control immediately. Preload boss audio at the printer to avoid a hitch.
6. **Duelist.** Kaede fully modeled on the shared adult rig, fighting on foot with her curved blade. Working moves: three-hit blade combo, red-glow dash charge, posture break, deathblow and phase transition. White telegraphs for parryable attacks and red for unparryable ones. Three consecutive perfect parries must stagger her for 1.5 s.
7. **Combat feedback.** Perfect parry within 0.10 s, normal parry to 0.20 s, white-gold perfect-parry sparks, hit-stop, posture meter, deathblow prompt and the 0.9 s stylized deathblow. The boss phase transition must finish within two bars at 180 BPM (2.67 s).
8. **Audio.** Integrate both existing SFX sets and all four Sector 1 stems (Base, Traversal, Combat rhythm, Combat guitars), plus Duelist intro, phases 1 and 2, and the posture and deathblow stings. Layer changes and the boss-gate transition must happen automatically in game. Ducking must work. For a rough cut before music is approved, record a silent-music or SFX-only test, but the final continuous take needs the final in-game audio.
9. **HUD.** Readable health, player and enemy posture, boss nameplate with two health segments, scrap count and deathblow prompt. Subtitles, if the boss intro shows one, must fit on screen.
10. **Performance.** The same route should run at 60 fps on the Ryzen 7 2700X / RTX 2070 target at Low or Medium settings when not recording. Warm up shaders before the selected segment so there are no first-use hitches.

### Rules for preserving the take

- Trim only the beginning and end of one recording. Keep at least 30 seconds; this edit uses 31.2 seconds.
- Play at normal speed. No internal cuts, speed changes, zooms, freezes, reframing, added effects or color correction that hides a cut.
- No text cards, titles, logos, credits or added overlays. Show the normal HUD. The only title appears at the end, after the unedited take.
- Keep the captured game audio, including the in-game switch from Sector 1 to Duelist music.
- Use debug setup **only before** the selected segment to force the lineup, reset the hero and start the music. During the segment, play manually with normal controls. No god mode, changed damage, skipped boss phases or forced boss states.
- Keep the untouched source recording, build commit and in/out frame numbers as proof.

## Capture checklist

Use Unity Recorder (`com.unity.recorder`, installed through Package Manager) in the Unity Editor: **Window > General > Recorder > Recorder Window**.

**Before recording**
- [ ] Record from a clean, committed build. Note the branch and commit, Unity version and Recorder version. Check that the build contains none of the removed Dec 31 style-test art and nothing from the MMO project.
- [ ] Use one Game view only. Set its aspect ratio to 16:9. Close or hide the Editor console notifications; turn off Game view gizmos, Stats, and debug overlays.
- [ ] Hide all debug panels, FPS counters and developer watermarks before the selected segment. Disable desktop notifications.
- [ ] Force the lineup before recording: Astra chosen, Kaede in Sector 1. Record the seed.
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
- [ ] Format on Windows: Unity Media Encoder, **H.264 MP4**, Custom bitrate **40–50 Mbps**, or High quality. On Peter's CachyOS machines, Unity's built-in H.264 MP4 and ProRes encoders are not supported on Linux; use **VP8 WebM** at High quality, or a configured FFmpeg encoder, or the OBS fallback.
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

**Final export:** verify that the exported file, including the final title and any credits, is **60 seconds or less** (planned: 0:53.600) and contains at least 30 seconds of unedited gameplay. 1920×1080, 60 fps, H.264, about 20–30 Mbps, AAC stereo 48 kHz. Target about −14 LUFS integrated and true peak at or below −1 dBTP. Match the edited sections to the captured take's level.

## Practice route

Times below are **seconds from the start of the continuous take**; trailer time = take time + 6.4 s. Place temporary timing markers only in the practice tool, outside the recorded image, or use them before recording and remove them afterward.

**Setup:** before the selected segment, place the hero on the start platform with full health, reset all robots and Kaede, and hide the setup UI. Start moving a moment before the selected segment so the first frame is already in motion. Align the selected first frame to a downbeat of the Sector 1 loop.

| Take time | Trailer bar | Action | Input |
| --- | --- | --- | --- |
| 0.0 | A5.1 | Already running along the start platform; dash forward. | W, Shift |
| 1.6–2.8 | A6.1–A6.4 | Jump the first gap, air-dash at 2.0 s, land by about 2.8 s. | Space, Shift in air |
| 3.2–4.4 | A7.1–A7.4 | Jump the second gap, air-dash at 3.6 s, land. | Space, Shift in air |
| 4.8–6.0 | A8.1–A8.4 | Dash-strike the lead Striker, then three light attacks. It is destroyed. | Shift + Left mouse, then 3× Left mouse |
| 6.8 | A9.2 | Collect scrap. | W |
| 8.0 | A10.1 | Dash past the other Strikers. | W, Shift |
| 9.6–10.8 | A11 | Run past the printer checkpoint. **Cross the boss gate between 10.0 and 10.8 s**, ideally 10.4 s. | W, Shift |
| 11.2 | B1.1 | **Music switches to 180 BPM.** Kaede's 2-bar intro plays. | None |
| 13.87 | B3.1 | Control returns; lock on. | Middle mouse |
| 14.2 | B3.2 | Dash-strike Kaede. | Shift + Left mouse |
| 15.2 | B4.1 | Face Kaede as she raises her blade. Stop attacking. | — |
| 16.53, 17.2, 17.87 | B5.1, B5.3, B6.1 | Perfect-parry all three hits of her blade combo. The third causes a 1.5 s stagger. | Q × 3, one press per attack |
| 18.53, 19.2 | B6.3, B7.1 | Two light attacks. | Left mouse |
| 20.53 | B8.1 | Kaede resets her stance and prepares the red-glow dash charge; the red warning lasts 0.8 s before the charge. | — |
| 22.53 | B9.3 | Dodge sideways. Do not parry the red attack. | A or D + Shift |
| 23.53 | B10.2 | Heavy Rising Cut connects. Start the heavy attack about 0.35 s earlier. | Right mouse |
| 24.53 | B11.1 | One light attack, then prepare for her next combo. | Left mouse |
| 25.87, 26.53 | B12.1, B12.3 | Two perfect parries; the second breaks her posture. | Q × 2 |
| 26.53–27.2 | B12.3–B13.1 | Move within 2.2 m and perform the deathblow, with the main cut at 27.2 s. The boss stays broken for only 2.5 s. | E |
| 28.1–31.2 | B14–B15 | Hold position while she enters phase 2. Stop the selected segment at 31.2 s. | — |

The boss is controlled by normal AI, so her combo spacing may not match these beat positions exactly. Treat the timings as targets. The most important alignment points are the **start downbeat, the boss-gate music switch, and the end of the take**. In the edited sections, choose clips to place individual hits on beats.

**Measure posture first.** GDD v0.3 says a perfect parry gives the attacker 1.5× the attack's posture damage, but the Duelist table only lists posture damage dealt to the player. On the greybox, log how much posture each parry and attack adds to Kaede (maximum 100). If the listed actions do not break her posture before the deathblow, adjust the number of light attacks during practice or shift the route timings. Do not secretly reduce her values for filming. Avoid pressing Parry twice within 0.30 s, which shortens the next parry window.

**Practice order**
1. Run the traversal and gate crossing alone until three consecutive runs reach the gate in the target window.
2. Practice the Duelist alone until three consecutive runs produce the first deathblow within about 20 seconds.
3. Join the two halves. If the gate crossing is early, run rather than dash on the last stretch; if late, add a dash.
4. Do five full recorded rehearsals, then capture the final takes.

**Simpler route fallback:** if the robot encounter makes the take unreliable, route around the squad using the same real lane and spend that time on one additional jump. Keep the same gate time and boss section. Show robot combat only in the edited montage.

## Optional Sector 3 shot

Use a 2.667-second edited shot at **0:37.600–0:40.267**: the giant Conductor throws her punch in the game's 0.20× slow motion, the hero parries, and the shockwave knocks her fist aside. Use the end of the 1.2 s wind-up and cut to the parry at 0:38.933. Decide by **Jan 18** whether this shot is available, because it is not required to make the trailer.

**Fallback:** the same time shows Kaede on foot in phase 2, using the shared Sector 1 arena: parries against her thrust flurry and a stagger after the final perfect parry. Exact cues are in the cue sheet. No other timing changes.

## Public content

- Trailer, thumbnail and description: no links or URLs, QR codes, download links, store pages, offsite directions or playtest requests.
- No real person's name, likeness or voice, including clones and lookalikes. Keep all dialogue as the original fictional subtitles. Use no real or cloned voices.
- All characters are clearly adults and fully clothed. Keep violence stylized and non-gory.
- Use only footage from the actual game. Log every AI tool and licensed asset in `AI_DISCLOSURE.md`.

**Draft description**

> [TITLE]
> You choose one of eight. The other seven take her.
> Cross a shattered megastructure, defeat the rivals guarding each sector, and bring her back. Every run draws a new set of rivals.

## Peter's decisions

1. **Title and names:** deferred. Keep **[TITLE]**, Astra and Kaede as placeholders pending the character artist's final names.
2. **Deathblow:** approved. The unedited take ends with the first, phase-changing deathblow; the final deathblow is shown in the montage.
3. **Twist:** approved as the mask reveal only, with at most a short line such as "The masquerade ends." The full GDD twist line is excluded from the trailer.
4. **Suno:** deferred. All Suno prompts remain pending Peter's confirmation of the plan and commercial rights.
