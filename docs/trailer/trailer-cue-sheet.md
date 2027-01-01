# Trailer cue sheet

Written and revised Jan 1, 2027 (Eastern), against `zurgace/aigamejamarpg`, branch `claude-mode`, `docs/GDD.md` v0.3. GDD v0.3 wins conflicts about the game itself; the official jam rules govern trailer limits, and Peter's later decisions govern the trailer's presentation. Companion files: `trailer-shot-plan.md` and `build-requirements.md` in this folder.

**Trailer rules:** verified Jan 1, 2027 against the official FAQ at [joinaigamejam.com](https://joinaigamejam.com/). The entire trailer, including titles and credits, must be **60 seconds or less** and include **at least 30 seconds of unedited gameplay** across one or more clips. Splitting is now allowed, but this plan keeps one continuous take.

**Placeholder title and names:** Peter deferred the final game title and character names. **[TITLE]**, **Astra** (the rescued woman) and **Kaede** (the Sector 1 Duelist) are placeholders. The character artist may rename Astra and Kaede; other character names mentioned here are also working names from GDD v0.3.

**Length:** 0:53.600 (53.600 s, 3216 frames at 60 fps), including the final title. **Unedited take:** 0:06.400–0:37.600 = 31.200 s (1,872 frames).

## Musical grid

All music is in 4/4. Bar notation is **section + bar.beat**, for example `A2.3` = section A, bar 2, beat 3. Each section restarts its bar count without necessarily changing tempo.

| Section | Trailer time | Tempo | Beat | Bar | Content |
| --- | --- | --- | --- | --- | --- |
| A1–A4 | 0:00.000–0:06.400 | 150 BPM | 0.400 s / 24 frames | 1.600 s / 96 frames | Edited hook, kidnapping and selection |
| A5–A11 | 0:06.400–0:17.600 | 150 BPM | 0.400 s / 24 frames | 1.600 s / 96 frames | Unedited take: Sector 1 traversal and robot |
| B1–B15 | 0:17.600–0:37.600 | **180 BPM — switch at 0:17.600** | 0.333 s / 20 frames | 1.333 s / 80 frames | Unedited take: Duelist fight |
| C1–C4 | 0:37.600–0:42.933 | 180 BPM | 0.333 s / 20 frames | 1.333 s / 80 frames | Edited montage |
| D1–D8 | 0:42.933–0:53.600 | 180 BPM grid | 0.333 s / 20 frames | 1.333 s / 80 frames | Reunion, mask reveal and final title; the gentle music feels like half-time, 90 BPM |

The tempo changes once, at **0:17.600**, on a shared downbeat: the first beat of B1 replaces what would have been A12. Stop the remaining Sector 1 fade there and start the Duelist intro cleanly; do not slow or stretch either track between tempos.

Levels and ducking follow the music direction: music is high-passed at 85 Hz; confirmed hits duck music by 3–4 dB, or 5–6 dB for heavy and boss hits. Misses do not duck. Hit sounds start at the beginning of hit-stop (40 ms light, 70 ms heavy, 100 ms parry).

## Sources

- Files in set 1: `/workspace/jam-audio/sfx/2027-01-01/`. Files in set 2: `/workspace/jam-audio/sfx/2027-01-01-set2/`. Names below omit `.wav`; each name exists in only one of the two sets.
- All listed SFX are original procedural placeholder sounds awaiting a listening pass.
- **HIT** marks a combat impact. Other times are movement, UI or story sounds.
- During the continuous take, times are **targets for live play**. Keep the recording's original video and audio together, including its in-game music changes. Do not add, replace or retime anything inside it. If a hit lands a little off the beat but the whole take works, keep the natural timing and, if needed, note the actual time in the edit log.
- In edited sections, trim each clip so its impact lands on the listed hit time.

## Timeline

| Time | Bar | Shot | Music | SFX | Text cards |
| --- | --- | --- | --- | --- | --- |
| 0:00.000–0:01.600 | A1.1 | **Hook.** Kaede, on foot, is already swinging at the hero. He parries perfectly; white-gold sparks fill the center of the frame. | 150 BPM. All four Sector 1 stems hit on the first frame in an edited trailer arrangement. Combat guitars and drums lead. | **HIT 0:00.400 (A1.2)** — parry_clang_01 | — |
| 0:01.600–0:02.400 | A2.1 | Astra smiles warmly at the hero in the Pairing Lounge. | Drop to Base and a few notes of the music-box motif B–E–G–F♯–E. | — | **YOU CHOSE HER.** |
| 0:02.400–0:03.200 | A2.3 | The other women close around Astra. | Combat rhythm and combat guitars slam back in. | **HIT 0:02.400 (A2.3)** — posture_break_02, low in the mix as an impact accent | **YOU CHOSE HER.** (held) |
| 0:03.200–0:04.000 | A3.1 | The capture drone closes around Astra. | Drive through on full Sector 1 layers. | 0:03.200 (A3.1) — capture-drone clamp — **missing**, see gaps | **THEY TOOK HER.** |
| 0:04.000–0:04.800 | A3.3 | The hero catches his katana and dashes off across Skybridge Causeway. | Distorted lead hits the first notes of the motif. | 0:04.000 (A3.3) — dash_01 | **THEY TOOK HER.** (held) |
| 0:04.800–0:06.400 | A4.1 | Pairing Lounge: the circular display shows all eight adult women, with Astra highlighted and smiling in her portrait. | Bass and drums drop out. Base and the music box play the foreshadowing variant B–E–G–F♯–D♯. | 0:04.800 (A4.1) — ui_hover; 0:05.600 (A4.3) — ui_confirm | **CHOOSE ONE OF EIGHT.** |
| 0:06.400–0:08.000 | A5.1 | **BEGIN CONTINUOUS TAKE — shot is one unbroken clip through the end of B15.** The hero is already running along Skybridge Causeway and dashes forward. | **Original captured game audio from here to 0:37.600.** 150 BPM, Sector 1 loop bar 1: Base plays the clean-guitar motif over G major. | 0:06.400 (A5.1) — dash_02; footsteps | — |
| 0:08.000–0:09.600 | A6.1 | Jump across the first gap and air-dash to the next platform. | Sector 1 loop bar 2. Traversal stem enters on this downbeat. | 0:08.400 (A6.2) — dash_air_02; 0:09.200 (A6.4) — land_light_02 | — |
| 0:09.600–0:11.200 | A7.1 | Jump and air-dash across the second gap. Optional substitute: a wall-run if that target feature is finished. | Sector 1 loop bar 3. Base + Traversal. | 0:10.000 (A7.2) — dash_air_01; 0:10.800 (A7.4) — land_light_01 | — |
| 0:11.200–0:12.800 | A8.1 | Dash-strike the lead Striker of a normal three-Striker squad and chain the full light combo. | Sector 1 loop bar 4. Base + Traversal; combat stems are queued for the next bar. | **HIT 0:11.200 (A8.1)** — dash strike: robot_enemy_hit_01; **HIT 0:11.600 (A8.2)** — light 1: katana_hit_02; **HIT 0:12.000 (A8.3)** — light 2: katana_hit_03; **HIT 0:12.400 (A8.4)** — light 3: katana_hit_04 + robot_enemy_destroy_02 | — |
| 0:12.800–0:14.400 | A9.1 | The Striker's parts fall; collect the scrap and move on. | Sector 1 loop bar 5. Combat rhythm + combat guitars enter; Base to 50%; Traversal at half level or less. | 0:13.200 (A9.2) — scrap_pickup_01 | — |
| 0:14.400–0:16.000 | A10.1 | Dash past the two remaining Strikers toward the printer checkpoint. | Sector 1 loop bar 6. All four stems; combat remains active until the squad disengages. | 0:14.400 (A10.1) — dash_01 | — |
| 0:16.000–0:17.600 | A11.1 | Run past the pre-boss printer checkpoint without opening it and cross the boss gate. | Sector 1 loop bar 7. Crossing the gate at about 0:16.800 fades Sector 1 out until the next downbeat. | 0:16.000 (A11.1) — dash_02; footsteps | — |
| 0:17.600–0:18.933 | B1.1 | Inside the arena, still the same take. Kaede stands on foot and raises her curved blade. | **TEMPO SWITCH: 150 → 180 BPM at 0:17.600.** Duelist intro bar 1: held clean-guitar note. | Footsteps; boss intro begins in game. | — |
| 0:18.933–0:20.267 | B2.1 | Kaede takes her stance. The hero locks on as control returns. | Duelist intro bar 2: full band plays the first three motif notes as unison chords, then a drum fill. | — | — |
| 0:20.267–0:21.600 | B3.1 | Dash-strike toward Kaede. | Duelist phase 1, loop bar 1. Band + harmonized leads. | **HIT 0:20.600 (B3.2)** — katana_hit_04 | — |
| 0:21.600–0:22.933 | B4.1 | Kaede raises her blade to the side with a white telegraph. The hero faces her. | Phase 1, loop bar 2. | — | — |
| 0:22.933–0:24.267 | B5.1 | Kaede's three-hit blade combo. The hero perfect-parries the first two hits. | Phase 1, loop bar 3. | **HIT 0:22.933 (B5.1)** — parry_clang_01; **HIT 0:23.600 (B5.3)** — parry_clang_02 | — |
| 0:24.267–0:25.600 | B6.1 | Perfect-parry the slower third hit. Kaede staggers after three consecutive perfect parries. | Phase 1, loop bar 4. | **HIT 0:24.267 (B6.1)** — parry_clang_04; **HIT 0:24.933 (B6.3)** — katana_hit_01 | — |
| 0:25.600–0:26.933 | B7.1 | Continue attacking during and just after the stagger. | Phase 1, loop bar 5. | **HIT 0:25.600 (B7.1)** — katana_hit_02 | — |
| 0:26.933–0:28.267 | B8.1 | Kaede drops into a low stance; her weapon tip glows red. | Phase 1, loop bar 6. | Red-telegraph cue: missing; the red glow itself carries the warning. | — |
| 0:28.267–0:29.600 | B9.1 | Dodge sideways through the red-glow dash charge. | Phase 1, loop bar 7. | 0:28.933 (B9.3) — dash_02 | — |
| 0:29.600–0:30.933 | B10.1 | Punish with a heavy Rising Cut. | Phase 1, loop bar 8. | **HIT 0:29.933 (B10.2)** — katana_hit_02 | — |
| 0:30.933–0:32.267 | B11.1 | The hero lands a light hit and backs into a ready stance as Kaede raises her blade again (white telegraph). | Phase 1, loop bar 9. | **HIT 0:30.933 (B11.1)** — katana_hit_03 | — |
| 0:32.267–0:33.600 | B12.1 | Two more perfect parries. The second fills Kaede's posture; the deathblow prompt appears. | Phase 1, loop bar 10. On the break: 0.5 s rising string-and-guitar sting; leads mute; band −4 dB. | **HIT 0:32.267 (B12.1)** — parry_clang_02; **HIT 0:32.933 (B12.3)** — parry_clang_03 + posture_break_01 | — |
| 0:33.600–0:34.933 | B13.1 | Use E for the deathblow (0.9 s), with its main cut on this downbeat. It removes Kaede's first health segment. | **Deathblow at 0:33.600:** 0.9 s B–E guitar strike. Phase-transition music follows. | **HIT 0:33.600 (B13.1)** — deathblow_finisher_01 | — |
| 0:34.933–0:36.267 | B14.1 | Kaede recoils and starts her phase 2 transition; her personal VFX intensify. | Phase-transition animation, timed to fit within 2 bars of the deathblow. | — | — |
| 0:36.267–0:37.600 | B15.1 | Both fighters face each other as phase 2 begins. **END CONTINUOUS TAKE at 0:37.600** (31.200 s). | Duelist phase 2 begins at 0:36.267 (B15.1): double kick and tremolo picking. | — | — |
| 0:37.600–0:38.933 | C1.1 | **Optional edited shot.** Sector 3, Crown Spire: the giant Conductor (Iris or Vela) throws her fist; the game enters slow motion at the end of the bar. | 180 BPM Duelist phase 2 continues in the trailer edit; muffle the music during the wind-up. | Giant-punch rumble — missing, see gaps. | — |
| 0:38.933–0:40.267 | C2.1 | **Optional edited shot, continued.** Low side angle. The hero parries the giant punch, and the shockwave knocks her fist aside. | Music returns at full brightness on the parry. | **HIT 0:38.933 (C2.1)** — parry_clang_01 layered with land_heavy_02 | **FIGHT YOUR WAY DOWN.** |
| 0:40.267–0:41.600 | C3.1 | 3D printer: the Twin Thrusters preview turns as the print completes. Record the full 2 s print separately and use its final 1.33 s. | Drop leads for this bar; keep band. | 0:40.267 (C3.1) — ui_confirm; printer whir — missing | **PRINT UPGRADES.** |
| 0:41.600–0:42.933 | C4.1 | Final deathblow on Kaede's second health segment. She shuts down without gore. | Deathblow strike; metal stops for the last beat of the bar. | **HIT 0:41.600 (C4.1)** — deathblow_finisher_02 | — |
| 0:42.933–0:44.267 | D1.1 | Cradle Chamber after the final boss. Astra is freed and runs to the hero. | Music-box motif B4–E5–G5–F♯5–E5, slowed, with soft pad. Still aligned to the 180 BPM grid (felt as 90 BPM). | Quiet ambience; no sub-bass. | — |
| 0:44.267–0:46.933 | D2.1 | Astra reaches the hero and smiles gently. | Music box continues. | — | Astra (in-game subtitle): **"You came all the way down for me."** |
| 0:46.933–0:48.267 | D4.1 | Close-up of Astra's gentle smile. | Music box ends on the sour D♯. All music stops for the last two beats of D4. | Near silence. | — |
| 0:48.267–0:50.933 | D5.1 | **Mask reveal.** Lights turn red. Close-up as Astra's gentle smile changes to a calm, possessive one. Show only the mask reveal. | Distorted, detuned motif returns on the downbeat: doubled dissonant guitars and bit-crushed music box, E harmonic minor, 180 BPM. | **HIT 0:48.267 (D5.1)** — ceramic crack — missing; temporary option: posture_break_02 at low level | Optional short subtitle: **"The masquerade ends."** |
| 0:50.933–0:53.600 | D7.1 | Same final image of Astra's possessive face; the title appears beside her. **End at 0:53.600.** | One final dissonant chord on D7.1, then one faint music-box D♯ on D8.1, then silence. | — | **[TITLE]** |

## Sector 3 fallback cues

If the Sector 3 giant punch is not ready, replace C1–C2 with Kaede's phase 2 on the same shared Duelist arena. Keep the same times, cards and music, but do not muffle the music as if it were the giant punch.

| Time | Bar | Fallback shot | SFX | Text |
| --- | --- | --- | --- | --- |
| 0:37.600–0:38.933 | C1.1 | Kaede, on foot in phase 2, uses the five-hit thrust flurry; the hero parries twice. | **HIT 0:37.933 (C1.2)** — parry_clang_01; **HIT 0:38.600 (C1.4)** — parry_clang_02 | — |
| 0:38.933–0:40.267 | C2.1 | Perfect-parry the final thrust; Kaede staggers. | **HIT 0:38.933 (C2.1)** — parry_clang_04 | **FIGHT YOUR WAY DOWN.** |

## Missing sound effects

Neither existing set contains a capture-drone clamp, a ceramic mask crack, red-telegraph or projectile sounds, printer whir, giant-punch rumble, or ambience. Use existing sounds sparingly or choose licensed CC0 clips from the sources already checked in `/workspace/jam-audio/plan/audio-cue-sheet.md` (Kenney, CC0 OpenGameArt packs, Freesound CC0). Optional wall-run substitute: `wall_run_loop.wav`. Rails are mainly a Sector 2 feature in the GDD pacing, and the basic route does not need them.

## Suno prompts — pending Peter's confirmation of the plan and commercial rights

Do not run any of these until Peter confirms both. No music or audio has been generated for this plan. Use instrumental mode, style tags only, and no names of artists or other real people.

| Needed cue | Prompt |
| --- | --- |
| Sector 1 Base | `atmospheric synthwave, ambient electronic, warm analog pads, clean chorused electric guitar, soft arpeggiator, G major and E minor, 150 BPM, spacious, instrumental, no vocals` |
| Sector 1 Traversal | `cyber synth rock, electronic drums, metallic hi-hats, bright arpeggiated synth, driving, energetic, E minor, 150 BPM, instrumental, no vocals` |
| Sector 1 Combat rhythm | `melodic heavy metal, tight drums, punchy midrange electric bass, driving rhythm, E minor, 150 BPM, no sub bass, instrumental, no vocals` |
| Sector 1 Combat guitars | `melodic heavy metal, double-tracked distorted electric guitars, palm-muted riffs, soaring lead guitar, E minor, 150 BPM, instrumental, no vocals` |
| Duelist intro | `symphonic heavy metal intro, clean electric guitar, unison distorted guitar chords, orchestral strings, drum fill, tense, E minor, 180 BPM, instrumental, no vocals` |
| Duelist phase 1 | `precision melodic heavy metal, neoclassical metal, tight galloping riffs, harmonized twin lead guitars, staccato strings, E minor, 180 BPM, instrumental, no vocals` |
| Duelist phase 2 | `symphonic thrash metal, tremolo picking, double kick drums, fast violin ostinato, dissonant half-time breakdown, intense, E harmonic minor, 180 BPM, instrumental, no vocals` |
| Posture-break and deathblow stings | `short cinematic metal sting, rising staccato strings, sharp distorted guitar chord, suspended tension, E minor, 180 BPM, instrumental, no vocals`; `very short heavy metal hit, choked distorted guitars, tight snare, punchy, E minor, 180 BPM, instrumental, no vocals` |
| Sweet and foreshadowing music box | `gentle music box, solo celesta, quiet, delicate, slightly uneasy, intimate, slow, instrumental, no vocals` |
| Mask-slip twist | `dissonant industrial heavy metal, detuned guitars, bitcrushed music box, eerie high strings, sudden impact, E harmonic minor, 180 BPM, instrumental, no vocals` |

Where possible, derive several stems from one generated mix, as the music direction describes. Write the exact leitmotif B4–E5–G5–F♯5–E5 into the edit afterward.
