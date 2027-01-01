# Trailer Beat Sheet — [TITLE]

For the audio and trailer producer. Based on GDD v0.6.7, `cinematic-spec.md`, the boss specs and the audio docs. This replaces the older trailer plans in the audio folder.

**Length: 58.00 s (3,480 frames at 60 fps), including title and credits. Unedited gameplay: 36.00 s across 10 clips.** This is 6 s more than the required gameplay and 2 s less than the maximum length.

**Lineup:** the hero has black hair and chooses **Mireille**. The other seven take her, and he fights **Lian → Iris → Astra → Heptarch Engine**. Use this lineup for every primary capture.

**Ending decision:** reveal **nothing** about the ending, not even a one-frame tease. Do not use `TL_Ending`, the reunion, the mask slip, possessive portraits, ending dialogue, `ending_ceramic_crack_01`, `ending_red_shift_01` or the dissonant ending version of the motif. Stop the final fight before the Heptarch Engine's final deathblow. This overrides the earlier trailer plan's approval of a mask reveal.

## 1. What counts as unedited gameplay

The official FAQ (https://joinaigamejam.com/#/faq, checked Jan 1, 2027) says: "Yes. Several unedited gameplay clips can add up to at least 30 seconds. For example, two unedited 15-second clips in a 59-second trailer can qualify."

The FAQ does not define "unedited" further. The following production definition is **unconfirmed; check Discord #submission-support**:

- Each counted clip is one continuous piece of raw gameplay. Trim only its beginning and end. There are no cuts inside a counted clip; hard cuts between clips are allowed.
- Play counted clips at 1×. No speed ramps, reverse playback, freeze frames, repeated footage or slow motion added in the editor.
- Add no VFX, text, logos, credits, zooms, crops, reframing, color grading or stabilization.
- The game's own effects, hit-stop, camera changes and slow motion stay as captured. Astra's giant punch uses the game's own 0.20× slow motion. Whether built-in slow motion counts is **unconfirmed; check Discord #submission-support**. If B16 were excluded, **32.00 s** would remain.
- This plan adds music and may reinforce sound effects over the original picture. Whether changing audio affects the count is **unconfirmed; check Discord #submission-support**. Keep the original audio so any counted clip can revert to it.
- Cinematics, the selection screen, gear tears, boss introductions and all title or credit cards are not counted.
- Play counted clips with normal controls and normal game values. Reaching a checkpoint before recording is fine. Do not use god mode or force animations during counted footage.

If a counted clip is altered, reclassify it as edited and recount. Do not count any footage twice.

The FAQ also says: "Use names or artwork you have permission to show. Keep logos and credits separate from the unedited gameplay clips. Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game. The public votes on footage alone."

Therefore, counted clips carry **no added text**. All added text is on separate cards or on non-counted edited shots. Whether short captions over unedited gameplay are allowed is **unconfirmed; check Discord #submission-support**.

## 2. Timeline

| Beat | Time | Shot / content | Type | Unedited gameplay added → running total | Added on-screen text | Audio / music / SFX cue | Source scene and capture setup |
|---|---|---|---|---|---|---|---|
| B01 | 0:00.00–0:03.00 (3.00 s) | Cold open in the Skybridge arena. Lian's glaive flashes white; the hero parries the first two hits of her blade combo, with white-gold sparks. | UNEDITED gameplay | +3.00 → **3.00 s** | — | Placeholder MUS_S1, 180 BPM combat. `telegraph_white_01`, `glaive_swing_01`, `parry_clang_01`, `perfect_parry_01`. | `Sector1_Skybridge`, `CP2`, K2 boss arena. Normal spawn: Lian, Phase 1. Default lock-on camera. |
| B02 | 0:03.00–0:06.00 (3.00 s) | Eight portrait options in the Pairing Lounge. Focus moves across several portraits, then the player selects and confirms Mireille. No time compression: use a continuous 3 s piece of the selection menu. | Edited / cinematic | +0.00 → **3.00 s** | CHOOSE ONE OF EIGHT. | MUS_LOUNGE placeholder, soft music-box motif at 180 BPM. `select_hover_01`, `select_hover_05`, `select_hover_08`, `select_confirm_01`. | Start from `Title` → black hair → `Opening`, C1 camera, after `TL_Arrival`. No spawn. |
| B03 | 0:06.00–0:09.00 (3.00 s) | 1 s: the other seven close around Mireille. 2 s cut: a drone carries her down through the open hatch in a light field while the hero reaches out. No injury. | Edited / cinematic | +0.00 → **3.00 s** | THEY TOOK HER. | MUS_LOUNGE stops; MUS_KIDNAPPING placeholder, low strings at 180 BPM. `capture_drone_tractor_01`, `lounge_hatch_open_01` (still to be made; use `capture_drone_flyoff_01`). | `Opening`, `TL_Kidnapping`, C2. Use 1.0–2.0 s and 20.4–22.4 s. |
| B04 | 0:09.00–0:10.50 (1.50 s) | Dark card between the kidnapping and the fight. | Title / card | +0.00 → **3.00 s** | FIGHT YOUR WAY DOWN. | Low drum hit and `katana_whiff_01`. The 180 BPM MUS_S1 placeholder resumes on the next beat. | Generated card in the editor. No capture. |
| B05 | 0:10.50–0:14.50 (4.00 s) | Starter kit against a robot squad. The hero lands a three-hit light string on a Striker, then uses Reversed Tide, the quick draw, through the remaining robots. The cyan astral hand pulls scrap from any destroyed robot. | UNEDITED gameplay | +4.00 → **7.00 s** | — | MUS_S1 placeholder, 180 BPM. `katana_hit_01`–`03`, `katana_whiff_02`, `robot_enemy_destroy_01`, `scrap_pickup_01`. | `Sector1_Skybridge`, from `CP0`; record the S1 squad at Z 350–368 after entering at trigger Z 352. Level 1, starter kit. Default gameplay camera. |
| B06 | 0:14.50–0:16.50 (2.00 s) | Dark card teaching the two attack colors. Keep the in-game colors: white `#FFFFFF`, red `#E0402F`. | Title / card | +0.00 → **7.00 s** | WHITE: PARRY. / RED: DODGE. | MUS_S1 placeholder drops to drums only, 180 BPM. `telegraph_white_01`, then `telegraph_red_01`, quiet. | Generated card in the editor. No capture. |
| B07 | 0:16.50–0:21.00 (4.50 s) | Lian is already close to a posture break from earlier play. She shows a white horizontal slash; the hero parries and breaks her posture. He steps in and lands the first, phase-changing deathblow in a burst of sparks. No gore. | UNEDITED gameplay | +4.50 → **11.50 s** | — | MUS_S1 placeholder, 180 BPM Duelist. `telegraph_white_02`, `perfect_parry_02`, `posture_break_01`, `deathblow_prompt_01`, `deathblow_finisher_01`. | `Sector1_Skybridge`, `CP2`. Lian Phase 1. Lock-on camera, then the game's own deathblow camera. End before the phase transition. |
| B08 | 0:21.00–0:23.50 (2.50 s) | Full gear-tear: the cyan astral hand pulls Lian's glaive guard and armored weapon rig free. Armor and tech burst into metal parts and sparks. Camera stays on the hand and gear. Lian remains in her opaque, full-coverage plug suit. | Edited / cinematic | +0.00 → **11.50 s** | STEAL THEIR GEAR. | Reduce MUS_S1 placeholder to one sustained note. `sfx_boss_gear_tear_tension_01` at 0.00 s, `sfx_boss_gear_tear_01` and `sfx_boss_gear_intake_01` at 0.90 s, `sfx_boss_gear_refit_01` at 1.30 s. | `Sector1_Skybridge`, `CP2`; defeat Lian normally and play her final deathblow. Fixed gear-tear camera, 0.00–2.50 s of the gear-tear beat. Do not skip. |
| B09 | 0:23.50–0:27.00 (3.50 s) | The hero jumps, double-jumps and air-dashes across the 12 m Foundry gap, landing on the far side. | UNEDITED gameplay | +3.50 → **15.00 s** | — | MUS_S2 placeholder, 160 BPM swing ambience. `ambience_foundry_loop`, `jump_01`, `jump_02`, `dash_air_01`, `land_light_01`. | `Sector2_Foundry`, from `S2_CP0`; clear S1 squad, then G1 gap Z 46–58 (same in MVP and Target). Double jump only. Default follow camera. |
| B10 | 0:27.00–0:31.00 (4.00 s) | Iris throws a white boomerang ring from a Foundry platform. The hero parries it back into her and knocks her down. | UNEDITED gameplay | +4.00 → **19.00 s** | — | MUS_S2 placeholder, 160 BPM swing ambience. `sfx_telegraph_white_ring_01`, `perfect_parry_03`, `boss_stagger_01`, `sfx_world_brawler_steam_vent_loop` low. | `Sector2_Foundry`, `S2_CP2`, 28 m Foundry arena (MVP Z 134–162). Iris Phase 1, I1a. Lock-on camera. |
| B11 | 0:31.00–0:33.00 (2.00 s) | Close-up of the astral hand removing Iris's back thruster fins and armored ring launcher and refitting them. Only armor and tech come off; her full-coverage plug suit remains. | Edited / cinematic | +0.00 → **19.00 s** | KEEP WHAT YOU TAKE. | MUS_S2 placeholder, 160 BPM. `sfx_boss_gear_tear_01`, `sfx_boss_gear_refit_01`. | `Sector2_Foundry`, `S2_CP2`, Iris final deathblow. Fixed gear-tear camera, 0.50–2.50 s of the gear-tear beat: grip and burst, then refit. |
| B12 | 0:33.00–0:37.00 (4.00 s) | The hero runs along one marked Foundry wall, wall-jumps to the opposite wall and crosses the 20 m gap. | UNEDITED gameplay | +4.00 → **23.00 s** | — | MUS_S2 placeholder, 160 BPM swing. `wall_run_loop`, `wall_jump_01`, `wall_jump_02`, `ambience_foundry_loop`. | `Sector2_Foundry`, post-boss `S2_CP3`; start from teaching deck MVP Z 180–188, cross G2 MVP Z 188–208 (Target Z 218–238). Default follow camera. |
| B13 | 0:37.00–0:39.50 (2.50 s) | The hero dives off the Crown Spire cliff and catches himself just before hitting the floor, then lands safely. | UNEDITED gameplay | +2.50 → **25.50 s** | — | MUS_S3 placeholder begins, 150 BPM. `ambience_crown_spire_loop`, `sprint_whoosh_01`, `dash_air_02`, `land_light_02`. | `Sector3_Approach`, `S3_Start`, S3-A cliff (`S3_A_DiveEdge`), Y 0 to −8. Both traversal packs unlocked. Default follow camera. |
| B14 | 0:39.50–0:42.00 (2.50 s) | The hero uses Iris's Wheelstep Rhythm: two flowing capoeira-style spinning kicks hit a group of robots. Scrap flies to the astral hand. | UNEDITED gameplay | +2.50 → **28.00 s** | — | MUS_S3 placeholder, 150 BPM. `katana_whiff_03`, `robot_enemy_hit_01`–`02`, `robot_enemy_destroy_02`, `scrap_pickup_02`. | `Sector3_Approach`, `S3_Start` → S3-A dive → S1 squad deck. Wheelstep Rhythm equipped. Default gameplay camera. |
| B15 | 0:42.00–0:44.50 (2.50 s) | Astra absorbs the Titan Core into her right gauntlet and grows; finish on her looming over the hero at Titan size. | Edited / cinematic | +0.00 → **28.00 s** | THEN THEY GROW. | MUS_S3 placeholder, 150 BPM half-time (75 BPM feel). `titan_core_absorb_01`, `titan_growth_01`, `titan_growth_settle_01`. | `Sector3_Arena`, `S3_ARENA`, 48 m arena. Astra, first non-final deathblow starts the 6.40 s growth. Game's Titan transition camera. Use two sub-shots: growth 0.90–2.00 s (1.1 s) and 5.00–6.40 s (1.4 s). |
| B16 | 0:44.50–0:48.50 (4.00 s) | Giant Astra draws back her right fist. The game itself slows to 0.20×, the parry prompt appears, and the hero parries. White-gold sparks burst and the fist is knocked aside. | UNEDITED gameplay | +4.00 → **32.00 s** | — | MUS_S3 placeholder, 150 BPM half-time. Muffle during the wind-up and restore on the parry. `titan_punch_windup_01`, `titan_punch_slowmo_01`, `titan_spectacle_parry_01`, `titan_shockwave_impact_01` low. | `Sector3_Arena`, `S3_ARENA`; play Astra into Phase 2 or 3. Default gameplay camera plus the game's built-in low side camera during the punch. |
| B17 | 0:48.50–0:50.00 (1.50 s) | Wide establishing shot of the four-armed Heptarch Engine and operator holograms in the Cradle Chamber. | Title / card | +0.00 → **32.00 s** | BREAK THE HEPTARCH ENGINE. | MUS_FINAL placeholder, 150 BPM in half-time. `ambience_cradle_chamber_loop`, `sfx_plinth_hologram_loop`, `phase_transition_stinger_01`. | `Cradle_Chamber`, `FINAL_GATE`. Final boss intro camera, first half of the 6.86 s intro. |
| B18 | 0:50.00–0:54.00 (4.00 s) | The Heptarch Engine shows a red laser line; the hero jumps over the laser. The engine then crosses its arms for a white twin-blade attack, and the hero parries. If the natural sequence differs, use any continuous 4 s showing one red dodge and one successful parry or missile reflection. | UNEDITED gameplay | +4.00 → **36.00 s** | — | MUS_FINAL placeholder, 150 BPM half-time, full layers. `sfx_telegraph_red_laser_01`, `jump_01`, `telegraph_white_01`, `perfect_parry_04`, `ambience_cradle_chamber_loop`. | `Cradle_Chamber`, `FINAL_GATE`, 40 m arena. Heptarch Engine Phase 2 reached through normal combat. Lock-on camera. |
| B19 | 0:54.00–0:56.00 (2.00 s) | Game title on a dark background over a still of the megastructure. No tagline about the ending. | Title / card | +0.00 → **36.00 s** | [TITLE] | Final chord of MUS_FINAL placeholder, 150 BPM; let it ring. No ending audio. | Editor card using the `Title` scene background or a still from `Sector1_Skybridge`. Replace [TITLE] before publishing. |
| B20 | 0:56.00–0:58.00 (2.00 s) | Separate credits card. Replace bracketed placeholders with approved names or a team credit; do not expose private personal details. | Title / card | +0.00 → **36.00 s** | [CREATOR CREDIT] | Let the final chord decay to silence by the last frame. No added calls to action. | Editor card. Full asset and AI credits remain in the game and submission disclosure. |

| Total | Seconds |
|---|---:|
| Unedited gameplay: 3 + 4 + 4.5 + 3.5 + 4 + 4 + 2.5 + 2.5 + 4 + 4 | **36.00** |
| Edited cinematics and selection | **13.00** |
| Title, text and credit cards | **9.00** |
| **Entire trailer** | **58.00** |

## 3. Music and sound

Music production is **on hold** until Peter and Elf decide who handles it. Do not generate music yet. Build review cuts with existing SFX and ambience, and label music lanes as placeholders.

| Section | Beats | Target tempo | Placeholder |
|---|---|---:|---|
| Sector 1 | B01, B04–B08 | 180 BPM, 4/4; bar = 1.333 s | `ambience_skybridge_loop` and combat SFX |
| Lounge | B02–B03 | 180 BPM | Selection and drone SFX; marker for the sweet five-note motif B4–E5–G5–F♯5–E5 |
| Sector 2 | B09–B12 | 160 BPM swing ambience; bar = 1.500 s | `ambience_foundry_loop` and `sfx_world_brawler_steam_vent_loop`; marker for future swung percussion |
| Sector 3 | B13–B16 | 150 BPM; bar = 1.600 s; half-time (75 BPM feel) for Titan shots | `ambience_crown_spire_loop` and Titan SFX |
| Final fight, title and credits | B17–B20 | 150 BPM half-time in the trailer, continuing from Sector 3. The game's proposed final-boss tempo is 140 BPM | `ambience_cradle_chamber_loop` and `sfx_plinth_hologram_loop`; final hit and silence on the cards |

- Some picture cuts fall between musical downbeats. Fit the music to the picture or carry it across cuts; do not retime counted gameplay.
- Duck music by 3–6 dB under parries, gear tears and the giant punch. Keep white and red telegraph sounds audible.
- The protagonist is completely silent. Give him no voice or inner-thought text.
- Suggested mix: 48 kHz stereo, about −14 LUFS integrated, true peak no higher than −1 dBTP. These are production settings, not FAQ rules: **unconfirmed; check Discord #submission-support**.

## 4. Capture list

### Build and settings

- **Reference build:** `zurgace/aigamejamarpg`, branch `claude-mode`, remote head **9490059** (Jan 1, 2027, 1:01 PM EST). Scene and checkpoint names were checked in the local copy at **9674c12**. Neither is a requirement to capture from that commit.
- **Final capture:** preferably record everything from one clean release-candidate build after the Jan 24 content freeze. Log the branch and full commit hash, scene, checkpoint, chosen girl, level, take and used in/out frames for every clip. Name files `C##_B##_take##_COMMIT.mkv`. If clips come from different commits, confirm each shown feature matches the submitted game.
- **Known gaps:** `cinematic-spec.md` §8 reported the old 22 s, two-boss kidnapping at `132d539`. Use the cinematic timestamps below only with the 26 s version; otherwise select by the action. Check `heptarch-build-order.md` for the final fight. Do not use greybox or capsule placeholder footage in the submitted trailer.
- **Capture:** 1920×1080, 16:9, constant 60 fps, SDR Rec. 709, high quality. Capture only the game output. Hide desktop notifications, recording overlays, FPS counters and debug UI. Hide the cursor except when needed on the selection screen.
- **Export:** 1920×1080, 60 fps, H.264 MP4, exactly 58.00 s. Capture and export settings are production choices: **unconfirmed; check Discord #submission-support**.
- **HUD:** **on** for all counted gameplay, including health, posture and parry prompts. Separate cinematic captures use HUD **off** where possible. If the build cannot hide cinematic subtitles, leave the normal cinematic UI. B02 keeps its selection UI.
- **Audio:** record game audio at 48 kHz, preferably with music separate from SFX and ambience. Disable the microphone.
- **Setup and spawns:** the checked build showed no dedicated debug-spawn console commands. Use normal encounters after playing to the listed checkpoint. Unity may add a development-only editor preset that loads the listed scene and checkpoint and restores the appropriate unlocks and level; this is a proposed setup, not an existing command. Close any setup UI before recording.
- Start recording at least 1 s before the intended action when practical. The lengths below are suggested maximums per take; repeat boss takes until the desired natural attack occurs.

### Clips and backup options

Each backup replaces its beat at the same duration. Backups for counted beats must also be unedited. Prefer retakes with Mireille; backups that change the chosen girl are last resorts.

| Clip / beat | Capture length | Scene, checkpoint, spawn and camera | HUD | Resolution and fps | Backup 1 | Backup 2 |
|---|---|---|---|---|---|---|
| C01 / B01 | Record up to **45 s** per take; use 3.00 s | `Sector1_Skybridge`, `CP2`, K2 boss arena. Normal spawn: Lian, Phase 1. Default lock-on camera. | ON | 1920×1080, 60 fps | Retake the same locked-on arena shot with Lian and use another clean white parry. | Pick Lian in a separate run so Kaede holds slot 1; record Kaede's white K1 Low Reed and a parry in the same arena. Keep this only as a cold-open substitute, since Kaede then appears as a boss. |
| C02 / B02 | Record up to **20 s** per take; use 3.00 s | Start from `Title` → black hair → `Opening`, C1 camera, after `TL_Arrival`. No spawn. | ON (selection UI) | 1920×1080, 60 fps | Use the same selection menu with portraits only (MVP layout). | Use 3 s of `TL_Sweet` (0.5–3.5 s), where Mireille smiles, with the same added text. |
| C03 / B03 | Record up to **30 s** per take; use 3.00 s | `Opening`, `TL_Kidnapping`, C2. Use 1.0–2.0 s and 20.4–22.4 s. | OFF | 1920×1080, 60 fps | Same timeline, continuous 17.0–20.0 s, as the light field closes around her. | Portrait-card MVP version: the other seven surround Mireille, then the drone scene's portraits. Use only in-game portraits. |
| C04 / B04 | No separate capture (editor card or existing footage) | Generated card in the editor. No capture. | OFF | 1920×1080, 60 fps | Use the katana-drop shot from `Opening`, C3, 23.0–24.2 s, followed by 0.3 s of the same dark card. | A still of the hero with his katana from an unused part of the B05 recording, darkened, with the same text. |
| C05 / B05 | Record up to **60 s** per take; use 4.00 s | `Sector1_Skybridge`, from `CP0`; record the S1 squad at Z 350–368 after entering at trigger Z 352. Level 1, starter kit. Default gameplay camera. | ON | 1920×1080, 60 fps | Same Sector 1 S1 squad: dodge a red attack, then use the heavy Rising Cut and Reversed Tide. | `Tutorial`, `T0_Combat` deck (Z 32–48): light string, heavy and Reversed Tide on the training Striker. |
| C06 / B06 | No separate capture (editor card or existing footage) | Generated card in the editor. No capture. | — | 1920×1080, 60 fps | Same text split into two 1 s cards. | Same text over a darkened still of Lian's Skybridge arena from an unused B01 frame. |
| C07 / B07 | Record up to **120 s** per take; use 4.50 s | `Sector1_Skybridge`, `CP2`. Lian Phase 1. Lock-on camera, then the game's own deathblow camera. End before the phase transition. | ON | 1920×1080, 60 fps | Same setup: the hero breaks Lian's posture with the heavy Rising Cut, then lands the first deathblow. | Same arena and checkpoint, Phase 1 retake: dodge Lian's red dash charge (0.80 s warning), then counter with the heavy Rising Cut. |
| C08 / B08 | Record up to **20 s** per take; use 2.50 s | `Sector1_Skybridge`, `CP2`; defeat Lian normally and play her final deathblow. Fixed gear-tear camera, 0.00–2.50 s of the gear-tear beat. Do not skip. | OFF | 1920×1080, 60 fps | Retake Lian's final deathblow and record the same gear-tear again. | Pick Lian in a separate run and record Kaede's gear-tear in the same arena: mechanical sheath rig and segmented teleport sash. |
| C09 / B09 | Record up to **20 s** per take; use 3.50 s | `Sector2_Foundry`, from `S2_CP0`; clear S1 squad, then G1 gap Z 46–58 (same in MVP and Target). Double jump only. Default follow camera. | ON | 1920×1080, 60 fps | Retake the same G1 crossing with the double jump first and air dash second. | `Sector3_Approach`, `C1` checkpoint, S3-B double-jump route (route 116–128). |
| C10 / B10 | Record up to **90 s** per take; use 4.00 s | `Sector2_Foundry`, `S2_CP2`, 28 m Foundry arena (MVP Z 134–162). Iris Phase 1, I1a. Lock-on camera. | ON | 1920×1080, 60 fps | Same arena: Iris red thruster dive kick (I3, 1.00 s warning), hero dashes out of the landing circle. | Same arena: Iris white wall-kick rebound (I4), parried by the hero. |
| C11 / B11 | Record up to **15 s** per take; use 2.00 s | `Sector2_Foundry`, `S2_CP2`, Iris final deathblow. Fixed gear-tear camera, 0.50–2.50 s of the gear-tear beat: grip and burst, then refit. | OFF | 1920×1080, 60 fps | Retake the same Iris gear-tear and use 0.40–2.40 s. | Rhea gear-tear in the same Foundry arena (pick Iris): pile-driver gauntlets come free. |
| C12 / B12 | Record up to **30 s** per take; use 4.00 s | `Sector2_Foundry`, post-boss `S2_CP3`; start from teaching deck MVP Z 180–188, cross G2 MVP Z 188–208 (Target Z 218–238). Default follow camera. | ON | 1920×1080, 60 fps | Retake the same G2 route from the opposite starting wall. | `Sector3_Approach`, route 238–260, S3-C wall run and wall jump; approach from `C1` and clear earlier squads or place the hero there before recording. |
| C13 / B13 | Record up to **20 s** per take; use 2.50 s | `Sector3_Approach`, `S3_Start`, S3-A cliff (`S3_A_DiveEdge`), Y 0 to −8. Both traversal packs unlocked. Default follow camera. | ON | 1920×1080, 60 fps | `Sector2_Foundry`, G3 dive cliff, MVP Z 216–224, after clearing the exit route. | Retake S3-A and press self-catch slightly lower, still within the safe window. |
| C14 / B14 | Record up to **45 s** per take; use 2.50 s | `Sector3_Approach`, `S3_Start` → S3-A dive → S1 squad deck. Wheelstep Rhythm equipped. Default gameplay camera. | ON | 1920×1080, 60 fps | `Sector3_Approach`, `C1`, S2 squad deck: same kicks against Gunners. | `Sector3_Approach`, tier 3 S3 squad deck, before `S3_CP1`: same Wheelstep Rhythm kicks. |
| C15 / B15 | Record up to **20 s** per take; use 2.50 s | `Sector3_Arena`, `S3_ARENA`, 48 m arena. Astra, first non-final deathblow starts the 6.40 s growth. Game's Titan transition camera. Use two sub-shots: growth 0.90–2.00 s (1.1 s) and 5.00–6.40 s (1.4 s). | OFF | 1920×1080, 60 fps | Astra's second growth, from about 8 m to about 15 m, same two sub-shot lengths. | Vela growth in the same arena (pick Astra), indigo and lime Titan Core. |
| C16 / B16 | Record up to **120 s** per take; use 4.00 s | `Sector3_Arena`, `S3_ARENA`; play Astra into Phase 2 or 3. Default gameplay camera plus the game's built-in low side camera during the punch. | ON | 1920×1080, 60 fps | Same fight, another giant punch in Phase 3. | Vela in the same arena, Phase 2 or 3 giant-punch parry (pick Astra). |
| C17 / B17 | Record up to **12 s** per take; use 1.50 s | `Cradle_Chamber`, `FINAL_GATE`. Final boss intro camera, first half of the 6.86 s intro. | OFF | 1920×1080, 60 fps | Dark card with the same text. | Still frame of the Heptarch Engine from an unused part of B18, with the same text. |
| C18 / B18 | Record up to **120 s** per take; use 4.00 s | `Cradle_Chamber`, `FINAL_GATE`, 40 m arena. Heptarch Engine Phase 2 reached through normal combat. Lock-on camera. | ON | 1920×1080, 60 fps | Same arena, Phase 1: parry twin blades and jump over the red laser sweep. | Same arena, Phase 3: reflect missiles into the engine, then parry the core overdrive punch if both fit; otherwise capture the overdrive punch alone. |
| C19 / B19 | No separate capture (editor card or existing footage) | Editor card using the `Title` scene background or a still from `Sector1_Skybridge`. Replace [TITLE] before publishing. | OFF | 1920×1080, 60 fps | Plain dark card with only [TITLE]. | [TITLE] over a still from the `Opening` C1 arrival shot. |
| C20 / B20 | No separate capture (editor card or existing footage) | Editor card. Full asset and AI credits remain in the game and submission disclosure. | OFF | 1920×1080, 60 fps | Plain black card with the same approved credit. | Plain dark card carrying the approved team name instead of an individual credit. |

**Reserve capture C-R:** record 35 s continuously in `Sector1_Skybridge` at `CP2`, fighting Lian with the normal lock-on camera, HUD on, 1920×1080, 60 fps. Use part of it only if several counted clips fail review, then rebuild and recount the whole timeline.

## 5. Compliance checklist

Source checked Jan 1, 2027: https://joinaigamejam.com/ (FAQ, plus the site's competition rules and submission text). The URL is an internal citation and must not appear in the trailer.

- [ ] **Host and gameplay minimum — FAQ:** "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips." Plan: YouTube or Vimeo, 36.00 s unedited gameplay.
- [ ] **Separate clips — FAQ:** "Yes. Several unedited gameplay clips can add up to at least 30 seconds. For example, two unedited 15-second clips in a 59-second trailer can qualify."
- [ ] **Maximum length — FAQ:** "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less." Plan: 58.00 s. Measure both the export and the uploaded video.
- [ ] **Competition rules:** "The trailer must run no longer than 60 seconds and include at least 30 seconds of unedited gameplay. Several unedited clips can count."
- [ ] **URLs, QR codes, calls to action and branding — FAQ:** "Use names or artwork you have permission to show. Keep logos and credits separate from the unedited gameplay clips. Leave out URLs, QR codes, invitations to DM, store pages and instructions for finding or downloading the game. The public votes on footage alone."
- [ ] **Covers and descriptions — FAQ:** "Keep covers, thumbnails, footage, descriptions and end cards free of QR codes, download links, offsite directions and playtest requests."
- [ ] **Overlays — competition rules:** "Keep QR codes, offsite directions and requests to DM for a build out of trailers, descriptions, thumbnails, cover art, overlays and end cards."
- [ ] **Description — submission text:** "Keep both the trailer and its description free of download links, QR codes, external instructions and directions to download elsewhere."
- [ ] Review every frame, including in-game signs and UI, and the video title, description, thumbnail and end card. Leave out URLs, QR codes, store pages, download directions, DM invitations and playtest requests.
- [ ] **Cover — FAQ:** "A YouTube trailer thumbnail can serve as the cover." Use a still from the actual game that does not reveal the ending.
- [ ] **Submission form:** "Enter the unedited gameplay time in whole seconds." Enter **36**.
- [ ] **Rights — FAQ:** "You need the rights to everything you include." "Credit third-party work and disclose substantial reuse."
- [ ] **Competition rules, referring to the jam's named host:** "Do not use his name, likeness, voice, AI imitation or marks without prior written permission."
- [ ] **Promotion — FAQ:** "Never imply organizer endorsement." No jam logos or endorsement claims.
- [ ] **AI disclosure — FAQ:** "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers." Log AI tools used on the trailer in `AI_DISCLOSURE.md`.
- [ ] **Privacy — FAQ:** "Keep passwords, private codes and other people’s private information off screen."
- [ ] **Deadline — official site:** "Submit the finished game, trailer and cover image by 11:59 PM CT." Jan 28, 2027 at 11:59 PM CT is Jan 29, 2027 at 12:59 AM EST.
- [ ] Replace [TITLE] and [CREATOR CREDIT] before publishing.
- [ ] Recount the final export and compare each counted segment with its raw recording.

The URL and QR prohibition is confirmed by the official FAQ. The FAQ does not precisely define unedited gameplay or rule on built-in slow motion, changed audio, short captions, HUD visibility, export settings or specific in-game logos. For those items: **unconfirmed; check Discord #submission-support**.

Suggested video description:

> [TITLE]
> Choose one of eight. The other seven take her.
> Fight down through a shattered megastructure, steal the rivals' gear, and bring her back.

## 6. Content safety

- Every character, including the hero, is clearly an adult. Use only the approved adult designs.
- Keep all footage stream-safe: no nudity, sexualized framing, low camera angles under clothing, blood or gore. Combat produces sparks, metal parts and light.
- Keep gear-tear cameras on the astral hand and the gear. Only armor and tech burst off, and the girl remains in her opaque, full-coverage plug suit from neck to gloves and boots. Do not pan over her body.
- The kidnapping uses a light field and causes no injury.
- Use no recognizable real people or real voices, and no copyrighted characters, franchise names, logos or recognizable melodies. Use only original or properly licensed material made for this game.
- Add no strobing or extra full-screen flashes.

Written with Grok Bot, Jan 1, 2027.
