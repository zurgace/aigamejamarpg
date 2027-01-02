# Trailer cue sheet

Written and revised Jan 1, 2027 (Eastern), against GDD v0.5 on `zurgace/aigamejamarpg`, branch `claude-mode`, and the Boss #1 spec. GDD v0.5 wins conflicts about the game itself; the official jam rules govern trailer limits, and REX MODE's later decisions govern the trailer's presentation. Companion files: `trailer-shot-plan.md` and `build-requirements.md` in this folder.

**Trailer rules:** verified Jan 1, 2027 against the official FAQ at [joinaigamejam.com](https://joinaigamejam.com/). The entire trailer, including titles and credits, must be **60 seconds or less** and include **at least 30 seconds of unedited gameplay** across one or more clips. Splitting is now allowed, but this plan keeps one continuous take.

**Placeholder title and names:** REX MODE deferred the final game title and character names. **[TITLE]**, **Astra** (the rescued woman) and **Lian** (the Sector 1 Duelist) are placeholders. The character artist may rename Astra and Lian; other character names mentioned here are also working names from GDD v0.5.

**Music production:** on hold while REX MODE and Elf decide who handles it. Generate nothing. Sector 1 exploration and combat and the Lian/Duelist fight all use 180 BPM, per REX MODE's decision. Sector 2 (Rhea, 160 BPM) and Sector 3 (Titan, 150 BPM half-time) are proposed but undecided.

**Version B — alternative pending REX MODE:** use two unedited clips, about 25.7 s of Sector 1 beginning with the Striker fight and about 6 s of the Titan punch, for about 31.7 s of unedited gameplay. The continuous take remains the current plan.

**Length:** 0:54.200 (54.200 s, 3252 frames at 60 fps), including the final title. **Unedited take:** 0:06.400–0:36.933 = 30.533 s (1,832 frames).

## Musical grid

All music is in 4/4. Bar notation is **section + bar.beat**, for example `A2.3` = section A, bar 2, beat 3. Each section restarts its bar count without necessarily changing tempo.

| Section | Trailer time | Tempo | Beat | Bar | Content |
| --- | --- | --- | --- | --- | --- |
| Pickup, A1–A5.3 +8f | 0:00.000–0:06.400 | 180 BPM | 0.333 s / 20 frames | 1.333 s / 80 frames | Edited hook, kidnapping and selection |
| A5.3 +8f–A13, ending at B1.1 | 0:06.400–0:17.600 | 180 BPM | 0.333 s / 20 frames | 1.333 s / 80 frames | Unedited take: Sector 1 traversal and robot |
| B1–B15.3 | 0:17.600–0:36.933 | 180 BPM | 0.333 s / 20 frames | 1.333 s / 80 frames | Unedited take: Duelist fight, ending just after the phase-1 deathblow |
| B15.3 to B16.2 +16f, then C1–C4 | 0:36.933–0:43.533 | 180 BPM | 0.333 s / 20 frames | 1.333 s / 80 frames | Edited montage: transition until 0:38.200, then Phase 2 from C1.1 |
| D1–D8 | 0:43.533–0:54.200 | 180 BPM grid | 0.333 s / 20 frames | 1.333 s / 80 frames | Reunion, mask reveal and final title; the gentle music feels like half-time, 90 BPM |

Off-beat events are written as bar.beat plus 60 fps frames, for example `B10.4 + 8f`. The montage begins at B15.3 and continues the B grid until **0:38.200 (B16.2 +16f)**. There the phase transition ends and **C1.1** starts Phase 2 at its own bar 1. Because the deathblow was pressed between beats, C and D do not share the B grid's downbeats; tempo remains 180 BPM.

The trailer plays at **180 BPM from the first frame**, through the Sector 1 traversal, the boss intro and the rest of the trailer. At **0:17.600**, B1 follows A13 on a shared downbeat: switch directly from Sector 1 to the Duelist intro, with no tempo change or tempo crossfade.

The grid is aligned to that intro. The first full downbeat is **0:00.267 (A1.1)** because 0:17.600 is not a whole number of 180 BPM bars after 0:00.000. The opening 16 frames (0.267 s) are the end of a preceding bar, written as **Pickup +0f** through **Pickup +15f**; music still starts immediately on the first frame. The fixed unedited-take boundaries and game-driven events remain off-beat where necessary; the edited cuts before and after the take fall on 180 BPM beats.

**Parry audio:** hook only to the player-side `ParryResolver` event `OnParryResolved`, playing the appropriate sound for Perfect or Normal. Bosses and enemies do not emit parry audio events.

Levels and ducking follow the music direction: music is high-passed at 85 Hz; confirmed hits duck music by 3–4 dB, or 5–6 dB for heavy and boss hits. Misses do not duck. Hit sounds start at the beginning of hit-stop (40 ms light, 70 ms heavy, 100 ms parry).

## Sources

- Files in set 1: `Assets/_Game/Audio/sfx/2027-01-01/`. Files in set 2: `Assets/_Game/Audio/sfx/2027-01-01-set2/`. Names below omit `.wav`; each name exists in only one of the two sets.
- All listed SFX are original procedural placeholder sounds awaiting a listening pass.
- **HIT** marks a combat impact. Other times are movement, UI or story sounds.
- During the continuous take, times are **targets for live play**. Keep the recording's original video and audio together, including its in-game music changes. Do not add, replace or retime anything inside it. Lian's parries follow the game's combat timing, so some fall between beats; each is marked with its nearest preceding beat and frame offset. Keep the natural timing.
- In edited sections, trim each clip so its impact lands on the listed hit time.

## Lian posture and timing

Source: corrected GDD v0.5 §4.6 (`docs/GDD.md`) and Boss #1 spec §4–§4.1 (`docs/design/boss1-duelist-spec.md`). Hit 3 of the blade combo is a delayed cut, with a 0.80 s startup in Phase 1 and 0.75 s in Phase 2. Lian starts fresh at 0 posture and breaks at 100. All katana hits against Lian before the deathblow have been removed from the unedited take. A clean light hit would add 8, 8 or 12 posture, a dash strike 10, and a heavy 30; any of these would change the count. Dodging or jumping over a red attack adds 0.

**Hit-stop decision:** the spec's individual parry offsets and its 4.30 s and 3.90 s totals are gameplay time and exclude hit-stop, so recorded time adds 0.10 s after each earlier perfect parry. Boss #1 spec line 65 says: "60 gameplay frames = 1 s. All attack timings below are **game time**. Hitstop (light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s) uses unscaled real time, excluding pause, and pauses gameplay time. Perfect and normal parry windows use scaled gameplay time." The trailer-timing paragraph in the Boss #1 spec (line 182), repeated in GDD v0.5 §4.6 (line 306), says: **"4 perfect parries, 4.30 s of gameplay time"** and **"Add 0.30 s real time for the three earlier perfect-parry hit-stops if none overlap."** The fourth parry's own hit-stop begins at the break and does not delay that break.

GDD timing is in gameplay seconds. The cue sheet uses **recorded time**, adding each preceding perfect parry's 0.10 s hit-stop. The posture-break and deathblow hit-stops are 0.12 s; overlapping hit-stops use the longest one. Each of the first three perfect parries adds 0.10 s (6 frames). The 1.5 s stagger after parry 3 therefore ends 1.60 recorded seconds after that parry.

| Action | Phase 1 gameplay time | Phase 1 trailer time and bar | Lian posture | Phase 2 gameplay time | Phase 2 recorded time from first parry |
| --- | --- | --- | --- | --- | --- |
| Perfect parry 1, blade combo hit 1 | 0.00 s | 0:30.333 (B10.3 +4f) | 30 | 0.00 s | 0.00 s |
| Perfect parry 2, blade combo hit 2 | 0.50 s | 0:30.933 (B11.1) | 60 | 0.45 s | 0.55 s |
| Perfect parry 3, blade combo hit 3 (delayed cut) | 1.40 s | 0:31.933 (B11.4) | 90; 1.5 s stagger, no deathblow | 1.30 s | 1.50 s |
| Perfect parry 4, first hit of next blade combo | **4.30 s** | **0:34.933 (B14.1)** | **100; posture break for 2.5 s** | **3.90 s** | **4.20 s** |
| Press E; begin 0.12 s approach dash | — | 0:35.533 (B14.2 +16f) | Remains 100 | — | — |
| Approach dash ends 1.0 m from Lian | — | 0:35.653 (about B14.3 +3f) | Remains 100 | — | — |
| Deathblow impact and music sting, 0.40 s after pressing E | — | 0:35.933 (B14.4) | `OnDeathblowImpact` removes segment 1 | — | — |
| Both fighters unlock, 0.90 s animation + 0.12 s hit-stop | — | 0:36.553 (about B15.1 +17f) | Phase-transition animation begins | — | — |
| Phase 2 and its music begin, 8/3 s after pressing E | — | **0:38.200 (C1.1)** | 0; fresh Phase 2 | — | — |

The fourth parry follows the third after 1.5 s stagger + 0.80 s neutral + 0.60 s startup in Phase 1 (2.90 s), or 1.5 s + 0.50 s + 0.60 s in Phase 2 (2.60 s). Both gaps are below the 3.0 s delay before posture regeneration. On a fresh Phase 2, three perfect parries against the first thrusts give only 18 → 36 → 54 and a stagger; the thrust flurry needs six perfect parries to break posture.

## Timeline

| Time | Bar | Shot | Music | SFX | Text cards |
| --- | --- | --- | --- | --- | --- |
| 0:00.000–0:01.600 | Pickup +0f | **Hook.** Lian, on foot, is already swinging at the hero. He parries perfectly; white-gold sparks fill the center of the frame. | 180 BPM pickup from the first frame. All four Sector 1 stems start immediately in an edited trailer arrangement; first full downbeat at 0:00.267 (A1.1). Combat guitars and drums lead. | **HIT 0:00.600 (A1.2)** — parry_clang_01 | — |
| 0:01.600–0:02.267 | A2.1 | Astra smiles warmly at the hero in the Pairing Lounge. | Drop to Base and a few notes of the music-box motif B–E–G–F♯–E. | — | **YOU CHOSE HER.** |
| 0:02.267–0:03.267 | A2.3 | The other women close around Astra. | Combat rhythm and combat guitars slam back in. | **HIT 0:02.267 (A2.3)** — posture_break_02, low in the mix as an impact accent | **YOU CHOSE HER.** (held) |
| 0:03.267–0:04.267 | A3.2 | The capture drone closes around Astra. | Drive through on full Sector 1 layers. | 0:03.267 (A3.2) — capture-drone clamp — **missing**, see gaps | **THEY TOOK HER.** |
| 0:04.267–0:04.933 | A4.1 | The hero catches his katana and dashes off across Skybridge Causeway. | Distorted lead hits the first notes of the motif. | 0:04.267 (A4.1) — dash_01 | **THEY TOOK HER.** (held) |
| 0:04.933–0:06.400 | A4.3 | Pairing Lounge: the circular display shows all eight adult women, with Astra highlighted and smiling in her portrait. | Bass and drums drop out. Base and the music box play the foreshadowing variant B–E–G–F♯–D♯. | 0:04.933 (A4.3) — ui_hover; 0:05.600 (A5.1) — ui_confirm | **CHOOSE ONE OF EIGHT.** |
| 0:06.400–0:08.000 | A5.3 +8f | **BEGIN CONTINUOUS TAKE — shot is one unbroken clip through B15.3.** The hero is already running along Skybridge Causeway and dashes forward. | **Original captured game audio from here to 0:36.933.** 180 BPM, ending Sector 1 loop bar 16 on Base. At 0:06.933 (A6.1), Sector 1 loop bar 1 begins with the clean-guitar motif over G major; Traversal enters after the opening dash. | 0:06.400 (A5.3 +8f) — dash_02; footsteps | — |
| 0:08.000–0:09.600 | A6.4 +4f | Jump across the first gap and air-dash to the next platform. | Sector 1 loop bar 1, then loop bar 2 at 0:08.267 (A7.1). Base + Traversal. | 0:08.400 (A7.1 +8f) — dash_air_02; 0:09.200 (A7.3 +16f) — land_light_02 | — |
| 0:09.600–0:11.200 | A8.1 | Jump and air-dash across the second gap. Optional substitute: a wall-run if that target feature is finished. | Sector 1 loop bar 3 starts here; loop bar 4 starts at 0:10.933 (A9.1). Base + Traversal. | 0:10.000 (A8.2 +4f) — dash_air_01; 0:10.800 (A8.4 +12f) — land_light_01 | — |
| 0:11.200–0:12.800 | A9.1 +16f | Dash-strike the lead Striker of a normal three-Striker squad and chain the full light combo. | Sector 1 loop bar 4; Base + Traversal. The first attack queues combat for the next bar. At 0:12.267 (A10.1), loop bar 5: combat rhythm + combat guitars enter; Base to 50%; Traversal at half level or less. | **HIT 0:11.200 (A9.1 +16f)** — dash strike: robot_enemy_hit_01; **HIT 0:11.600 (A9.3)** — light 1: katana_hit_02; **HIT 0:12.000 (A9.4 +4f)** — light 2: katana_hit_03; **HIT 0:12.400 (A10.1 +8f)** — light 3: katana_hit_04 + robot_enemy_destroy_02 | — |
| 0:12.800–0:14.400 | A10.2 +12f | The Striker's parts fall; collect the scrap and move on. | Sector 1 loop bar 5, then loop bar 6 at 0:13.600 (A11.1). All four stems. | 0:13.200 (A10.3 +16f) — scrap_pickup_01 | — |
| 0:14.400–0:16.000 | A11.3 +8f | Dash past the two remaining Strikers toward the printer checkpoint. | Sector 1 loop bar 6, then loop bar 7 at 0:14.933 (A12.1). All four stems; combat remains active until the squad disengages. | 0:14.400 (A11.3 +8f) — dash_01 | — |
| 0:16.000–0:17.600 | A12.4 +4f | Run past the pre-boss printer checkpoint without opening it and cross the boss gate. | Sector 1 loop bar 7, then loop bar 8 at 0:16.267 (A13.1). Crossing the gate at about 0:16.800 (A13.2 +12f) queues the Duelist intro for 0:17.600. Keep Sector 1 playing until that downbeat. | 0:16.000 (A12.4 +4f) — dash_02; footsteps | — |
| 0:17.600–0:18.933 | B1.1 | Inside the arena, still the same take. Lian's **first-encounter intro** begins: 5.33 s (4 bars). She walks forward on foot. | **180 BPM continues; direct bar-quantized switch from Sector 1 to the Duelist at 0:17.600.** First-encounter Duelist intro bar 1: held clean-guitar note. | Footsteps; boss intro begins in game. | — |
| 0:18.933–0:20.267 | B2.1 | Lian's first-encounter intro continues; she approaches with her crescent glaive. | First-encounter Duelist intro bar 2: strings and drums build, with a short break just before the nameplate slam. | — | — |
| 0:20.267–0:21.600 | B3.1 | **Nameplate slam at 0:20.267 (B3.1): Lian — Sector 1** (placeholder name). This is the game's own intro nameplate; add no trailer card over the take. Lian holds her crescent glaive upright in salute. | First-encounter Duelist intro bar 3: full-band unison chord and crash cymbal on the nameplate slam, then the first three motif notes. | — | — |
| 0:21.600–0:22.933 | B4.1 | Lian finishes her salute. During the last 0.4 s, from 0:22.533, the camera blends to the lock-on view. | First-encounter Duelist intro bar 4: full band continues and plays a drum fill into Phase 1. | — | — |
| 0:22.933–0:24.267 | B5.1 | Control returns at **0:22.933 (B5.1)**, together with Phase 1 music. The hero backs up to 4–10 m from Lian and locks on; her posture is 0. At 0:23.800 (B5.3 +12f), Lian drops into a low stance; her weapon tip glows red for 0.8 s. | Duelist phase 1, loop bar 1. Band + harmonized leads. | 0:23.800 (B5.3 +12f) — red-telegraph alarm — missing; the red glow itself carries the warning. | — |
| 0:24.267–0:25.600 | B6.1 | The red dash charge continues. At 0:24.600 (B6.2), the hero dodges sideways. Successful dodge: **Lian posture 0 → 0**. Lian recovers. | Phase 1, loop bar 2. | 0:24.600 (B6.2) — dash_02 | — |
| 0:25.600–0:26.933 | B7.1 | The hero moves within 3.0 m while Lian recovers. At 0:26.900 (B7.4 +18f), Lian lowers her weapon; it glows red for 0.7 s as the low spinning sweep warning. | Phase 1, loop bar 3. | 0:26.900 (B7.4 +18f) — red-telegraph alarm — missing; the red glow itself carries the warning. | — |
| 0:26.933–0:28.267 | B8.1 | At 0:27.600 (B8.3), the hero jumps over the low sweep and lands at about 0:28.267 (B9.1). Avoided attack: **Lian posture remains 0**. | Phase 1, loop bar 4. | 0:27.600 (B8.3) — jump; no separate jump SFX | — |
| 0:28.267–0:29.600 | B9.1 | The hero lands and faces Lian within 3.5 m. No katana attack. | Phase 1, loop bar 5. | 0:28.267 (B9.1) — land_light_01 (approximate landing); 0:28.600 (B9.2) — dash_01 | — |
| 0:29.600–0:30.933 | B10.1 | Lian raises her blade to the side at 0:29.733 (B10.1 +8f), white telegraph. **Perfect parry 1** on blade combo hit 1: **posture 30**. | Phase 1, loop bar 6. | **HIT 0:30.333 (B10.3 +4f)** — parry_clang_01 — perfect parry 1, posture 30 | — |
| 0:30.933–0:32.267 | B11.1 | **Perfect parry 2** on the reverse slash: **posture 60**. Lian holds her blade cocked back for the delayed third cut. **Perfect parry 3** on that delayed cut: **posture 90**. The third parry causes a 1.5 s stagger, not a posture break. | Phase 1, loop bar 7. | **HIT 0:30.933 (B11.1)** — parry_clang_02 — perfect parry 2, posture 60; **HIT 0:31.933 (B11.4)** — parry_clang_04 — perfect parry 3, posture 90, stagger | — |
| 0:32.267–0:33.600 | B12.1 | The hero stays within 2.2 m and waits through the stagger, which ends at 0:33.533 (B12.4 +16f). No attack. Posture remains 90. | Phase 1, loop bar 8. | — | — |
| 0:33.600–0:34.933 | B13.1 | Lian's 0.8 s neutral ends at 0:34.333 (B13.3 +4f); she raises her blade again with a white telegraph for the next blade combo. | Phase 1, loop bar 9. | — | — |
| 0:34.933–0:36.267 | B14.1 | **Perfect parry 4** on the first hit of the second blade combo: **posture 90 → 100, posture break**. The deathblow prompt appears. The hero presses E at **0:35.533 (B14.2 +16f)**. The 0.12 s approach dash ends at 0:35.653 (about B14.3 +3f), 1.0 m from Lian. On **`OnDeathblowImpact` at 0:35.933 (B14.4)**, the deathblow cuts through her armor and removes her first health segment. | Phase 1, loop bar 10. On the break: 0.5 s rising string-and-guitar sting; leads mute; band −4 dB. At 0:35.533, the two-bar transition begins; fade out any remaining leads over one beat and hold the reduced band. **Deathblow impact at 0:35.933 (`OnDeathblowImpact`):** 0.9 s B–E guitar strike, ending at 0:36.833. | **HIT 0:34.933 (B14.1)** — parry_clang_03 + posture_break_01 — perfect parry 4, posture break; **HIT 0:35.933 (B14.4)** — deathblow_finisher_01 — first deathblow | — |
| 0:36.267–0:36.933 | B15.1 | The hero completes the deathblow and sheathes the katana at **0:36.553 (about B15.1 +17f)**, when both fighters unlock after 0.90 s of animation and 0.12 s hit-stop. The phase-transition animation then begins; cut away from it at the end of this take. **END CONTINUOUS TAKE at 0:36.933** (30.533 s). | The deathblow guitar strike ends at 0:36.833. Hold the reduced transition band; no Phase 2 music yet. | — | — |
| 0:36.933–0:38.200 | B15.3 | **Optional edited shot.** Sector 3, Crown Spire: the giant Conductor (Iris or Vela) throws her fist; the game enters slow motion. | Edited montage continues the reduced transition band, muffled for the giant punch. Do not start Phase 2 before 0:38.200. | Giant-punch rumble — missing, see gaps. | — |
| 0:38.200–0:40.867 | C1.1 | **Optional edited shot, continued.** Low side angle. The hero parries the giant punch. The giant Conductor takes 40 posture damage from this parry; the shockwave knocks her fist aside. | **Phase 2 music enters at 0:38.200 (C1.1), its bar 1**, exactly 8/3 s after the deathblow started. The game's phase transition ends here. Music returns at full brightness on the parry. | **HIT 0:38.200 (C1.1)** — parry_clang_01 layered with land_heavy_02 | **FIGHT YOUR WAY DOWN.** |
| 0:40.867–0:42.200 | C3.1 | 3D printer: the Twin Thrusters preview turns as the print completes. Record the full 2 s print separately and use its final 1.33 s. | Phase 2, bar 3. Drop leads for this bar; keep band. | 0:40.867 (C3.1) — ui_confirm; printer whir — missing | **PRINT UPGRADES.** |
| 0:42.200–0:43.533 | C4.1 | Final deathblow on Lian's second health segment, captured after a valid Phase 2 posture break. The E press in the source clip is 0.40 s before this impact. On `OnDeathblowImpact`, the cut plays and she shuts down without gore. | Final deathblow B–E strike on `OnDeathblowImpact`; metal stops for the last beat of the bar. | **HIT 0:42.200 (C4.1)** — deathblow_finisher_02 | — |
| 0:43.533–0:44.867 | D1.1 | Cradle Chamber after the final boss. Astra is freed and runs to the hero. | Music-box motif B4–E5–G5–F♯5–E5, slowed, with soft pad. Still aligned to the 180 BPM grid (felt as 90 BPM). | Quiet ambience; no sub-bass. | — |
| 0:44.867–0:47.533 | D2.1 | Astra reaches the hero and smiles gently. | Music box continues. | — | Astra (in-game subtitle): **"You came all the way down for me."** |
| 0:47.533–0:48.867 | D4.1 | Close-up of Astra's gentle smile. | Music box ends on the sour D♯. All music stops for the last two beats of D4. | Near silence. | — |
| 0:48.867–0:51.533 | D5.1 | **Mask reveal.** Lights turn red. Close-up as Astra's gentle smile changes to a calm, possessive one. Show only the mask reveal. | Distorted, detuned motif returns on the downbeat: doubled dissonant guitars and bit-crushed music box, E harmonic minor, 180 BPM. | **HIT 0:48.867 (D5.1)** — ceramic crack — missing; temporary option: posture_break_02 at low level | Optional short subtitle: **"The masquerade ends."** |
| 0:51.533–0:54.200 | D7.1 | Same final image of Astra's possessive face; the title appears beside her. **End at 0:54.200.** | One final dissonant chord on D7.1, then one faint music-box D♯ on D8.1, then silence. | — | **[TITLE]** |

## Sector 3 fallback cues

If the Sector 3 giant punch is not ready, replace this slot with Lian's Phase 2 on the same shared Duelist arena. This is an **edited montage**, not a continuous shot. The cut at 0:36.933 jumps ahead to a separate recording made after Lian's transition and the 1.0 s Phase 2 armor have ended. Its slot is 3.933 s, shorter than the full 4.20 s recorded sequence, so it uses two excerpts from one complete Phase 2 recording that starts at fresh posture.

In that source recording, Phase 2 parries occur at gameplay times **0.00, 0.45, 1.30 and 3.90 s**, and at recorded times **0.00, 0.55, 1.50 and 4.20 s** with hit-stop. Hit 3 is the delayed cut. Posture goes 30 → 60 → 90 → 100. The third parry causes only a 1.5 s stagger; after that stagger, 0.50 s neutral and 0.60 s startup, **parry 4 breaks her posture**.

At **0:38.867 (C1.3)**, cut away from the first excerpt and jump forward in the same recording. Use a hard cut from a wide shot behind the hero to a distinctly closer, cropped view (about 1.5×) centered on the hero and Lian, together with the **FIGHT YOUR WAY DOWN.** card. Source time 0.000–1.933 s plays first; then the edit omits 1.933–3.533 s (1.600 s of footage) and resumes at 3.533 s, ending at 5.533 s. The break occurs only on the visible **fourth perfect parry** at source time 4.200 s, **0:39.533 (C2.1)** in the trailer. In the shortened edit that break is 2.600 trailer seconds after the first parry because of the omitted footage. Do not speed up either excerpt. Keep both fighters and the fourth parry visible in the closer framing.

The fallback shares the optional shot's outer boundaries but has its own internal cut. For the fallback, hold the same reduced transition band as the main montage from 0:36.933, but leave it unmuffled. Start Phase 2 music at **0:38.200 (C1.1)** and continue it across the internal cut.

| Time | Bar | Fallback shot | SFX | Text |
| --- | --- | --- | --- | --- |
| 0:36.933–0:38.867 | B15.3 | **Wide shot behind the hero.** Lian, on foot in Phase 2, starts a blade combo. The hero perfect-parries all three hits, waiting for the delayed third cut. The third parry only staggers her; posture goes 30 → 60 → 90. **No break here.** | **HIT 0:36.933 (B15.3)** — parry_clang_01 — posture 30; **HIT 0:37.483 (B15.4 +13f)** — parry_clang_02 — posture 60; **HIT 0:38.433 (C1.1 +14f)** — parry_clang_04 — posture 90, stagger | — |
| 0:38.867–0:40.867 | C1.3 | **Visible hard cut to a close crop, later in the same Phase 2.** Lian has recovered from the stagger and is finishing the white telegraph for her next blade combo. Her posture is still 90. **Perfect parry 4**, on the first hit of that new combo, **breaks her posture (90 → 100)** and shows the deathblow prompt. | **HIT 0:39.533 (C2.1)** — parry_clang_03 + posture_break_01 — **perfect parry 4**, posture 100, break | **FIGHT YOUR WAY DOWN.** |

## Missing sound effects

Neither existing set contains a capture-drone clamp, a ceramic mask crack, red-telegraph or projectile sounds, printer whir, giant-punch rumble, or ambience. Use existing sounds sparingly or choose licensed CC0 clips from the sources already checked in `audio-cue-sheet.md` (Kenney, CC0 OpenGameArt packs, Freesound CC0). Optional wall-run substitute: `wall_run_loop.wav`. Rails are mainly a Sector 2 feature in the GDD pacing, and the basic route does not need them.

## Suno prompts — on hold, pending REX MODE's confirmation of the plan and commercial rights

Do not run any of these until REX MODE confirms both. No music or audio has been generated for this plan. Use instrumental mode, style tags only, and no names of artists or other real people.

| Needed cue | Prompt |
| --- | --- |
| Sector 1 Base — pending REX MODE's confirmation | `atmospheric synthwave, ambient electronic, warm analog pads, clean chorused electric guitar, soft arpeggiator, G major and E minor, 180 BPM, spacious, instrumental, no vocals` |
| Sector 1 Traversal — pending REX MODE's confirmation | `cyber synth rock, electronic drums, metallic hi-hats, bright arpeggiated synth, driving, energetic, E minor, 180 BPM, instrumental, no vocals` |
| Sector 1 Combat rhythm — pending REX MODE's confirmation | `melodic heavy metal, tight drums, punchy midrange electric bass, driving rhythm, E minor, 180 BPM, no sub bass, instrumental, no vocals` |
| Sector 1 Combat guitars — pending REX MODE's confirmation | `melodic heavy metal, double-tracked distorted electric guitars, palm-muted riffs, soaring lead guitar, E minor, 180 BPM, instrumental, no vocals` |
| Duelist first-encounter intro, 4 bars — pending REX MODE's confirmation | `epic symphonic heavy metal boss entrance, held clean guitar, rising strings and drums, explosive unison guitar chord at midpoint, powerful, ominous, E minor, 180 BPM, instrumental, no vocals` |
| Duelist retry intro, 2 bars — pending REX MODE's confirmation | `symphonic heavy metal intro, clean electric guitar, unison distorted guitar chords, orchestral strings, drum fill, tense, E minor, 180 BPM, instrumental, no vocals` |
| Duelist phase 1 — pending REX MODE's confirmation | `precision melodic heavy metal, neoclassical metal, tight galloping riffs, harmonized twin lead guitars, staccato strings, E minor, 180 BPM, instrumental, no vocals` |
| Duelist phase 2 — pending REX MODE's confirmation | `symphonic thrash metal, tremolo picking, double kick drums, fast violin ostinato, dissonant half-time breakdown, intense, E harmonic minor, 180 BPM, instrumental, no vocals` |
| Posture-break and deathblow stings — pending REX MODE's confirmation | `short cinematic metal sting, rising staccato strings, sharp distorted guitar chord, suspended tension, E minor, 180 BPM, instrumental, no vocals`; `very short heavy metal hit, choked distorted guitars, tight snare, punchy, E minor, 180 BPM, instrumental, no vocals` |
| Sweet and foreshadowing music box — pending REX MODE's confirmation | `gentle music box, solo celesta, quiet, delicate, slightly uneasy, intimate, slow, instrumental, no vocals` |
| Mask-slip twist — pending REX MODE's confirmation | `dissonant industrial heavy metal, detuned guitars, bitcrushed music box, eerie high strings, sudden impact, E harmonic minor, 180 BPM, instrumental, no vocals` |

Where possible, derive several stems from one generated mix, as the music direction describes. Write the exact leitmotif B4–E5–G5–F♯5–E5 into the edit afterward.
