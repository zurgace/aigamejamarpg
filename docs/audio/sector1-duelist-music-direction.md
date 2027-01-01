# Sector 1 and Duelist music direction

Updated Jan 1, 2027 for `claude-mode`: `docs/GDD.md` v0.5. All cues are instrumental and in 4/4. Trigger thresholds and fade times are proposed defaults for tuning.

## Leitmotif
Five notes: **B4–E5–G5–F♯5–E5** (eighth, eighth, quarter, eighth, quarter). The earlier sweet music-box version at character selection remains its first hearing in the game. In Sector 1, clean guitar plays it over G major in **bars 1–2** of the first loop.

## Sector 1: Skybridge Causeway
**150 BPM, E minor with G-major coloring.** One bar = 1.6 s. Use one **16-bar loop (25.6 s, 1,228,800 sample frames at 48 kHz)**, repeating G–D–Em–D four times, one chord per bar. The final D leads back to G.

| Stem | Content | When it plays |
| --- | --- | --- |
| Base | Airy synth pad, clean guitar, soft synth arpeggio | Always |
| Traversal | Light drum kit, metallic hats, brighter arpeggio | Sprint, rail grind, wall-run, repeated dashes |
| Combat rhythm | Driving drums, mid-register electric bass | Robot combat |
| Combat guitars | Double-tracked palm-muted guitars; distorted lead states the motif over E minor in bars 11–12 | Robot combat |

- **Combat start:** squad detects the player, or the player hits a robot. Add both combat stems on the next bar, over one beat. Lower Base to about 50%.
- **Combat end:** last engaged robot is destroyed, or the squad loses the player and disengages. Wait 3 s in case another squad engages, then fade combat stems out over one bar. Re-engagement cancels the exit.
- **Movement intensity:** add Traversal on the next bar once horizontal speed exceeds 8.2 m/s (optional sprint 10.5 m/s, wall-run 8.5 m/s, rail grind 11 m/s), or on a dash. Remove it on the first bar after 2 s below that speed. Keep tempo fixed. During combat, combat takes priority and Traversal plays at half level or less. Fall respawns keep the current loop running.
- **Printer checkpoints:** drop to Base, 2 dB lower, on the next bar. Restore normal layers when leaving.
- **Boss arena:** crossing the boss gate fades Sector 1 out until its next downbeat (at most 1.6 s); on that downbeat, start the first-encounter Duelist intro and the boss intro Timeline together. Preload boss audio at the pre-boss printer.
- **Death:** fade to the defeat sting; start the checkpoint's music or the Duelist **retry** intro from the beginning on respawn. Stop all previous music sources first so retries never stack tracks.

## Duelist boss
**180 BPM, E minor / E harmonic minor.** One bar = 4/3 s = 1.333 s (64,000 sample frames at 48 kHz); use exact fractions rather than rounded seconds. Use **one shared track** for whichever Duelist is drawn (Lian, Kaede or Mireille). Each phase has two synced stems: **leads** (harmonized twin guitars and strings) and **band** (tight rhythm guitars, electric bass, fast drums and mid-pitched orchestral percussion).

- **First-encounter intro sting:** 4 bars (5.33 s, exactly 16/3 s), started with the first-encounter intro Timeline.
  - **Bar 1 (0–1.333 s):** a single held clean-guitar note over low string tension.
  - **Bar 2 (1.333–2.667 s):** strings and drums build toward the nameplate, with a very short break before the downbeat.
  - **Bar 3 (2.667–4.000 s):** a full-band unison guitar chord, orchestral percussion hit and crash cymbal land on the **nameplate slam at 2.67 s**, followed by the first three motif notes.
  - **Bar 4 (4.000–5.333 s):** the band continues with harmonized guitars and strings and ends on a drum fill. Start Phase 1 and return control together at 5.33 s.
- **Retry intro sting:** reuse the existing sting. 2 bars (2.67 s, exactly 8/3 s). A single held clean-guitar note, then the full band plays the first three motif notes as unison chords, ending on a drum fill into phase 1. The retry intro can be skipped after 0.5 s; if skipped, stop the retry sting with a short fade and start Phase 1 once, immediately.
- **Phase 1:** 16-bar loop (21.33 s). Call-and-response: the left lead plays the motif, the right lead answers with an inverted fragment. Galloping rhythm guitars, straight drums.
- **Phase 2:** starts **2.67 s (8/3 s, 2 bars) after the start of the first deathblow**, at Phase 2 bar 1. The first deathblow removes the first health segment, whether the break came from posture or 0 HP. Never switch on an HP threshold alone. 16-bar loop at the same tempo: compressed motif in sixteenth notes, double-kick drums and tremolo picking, with a two-bar half-time breakdown at bars 15–16 using C–B to lead back to E minor.
- **Posture break:** immediately play a 0.5 s rising string-and-guitar fragment of the motif, mute the leads stem and drop the band by 4 dB. If she recovers after 2.5 s, restore on the next bar. A forced break at 0 HP holds this reduced texture for as long as the player waits.
- **Deathblow:** play a 0.9 s two-note guitar strike using B–E immediately on **`OnDeathblowImpact`, 0.40 s (frame 24)** after the deathblow starts, the same event as the cut, segment removal and 0.12 s hit-stop. Leave the hit SFX to supply the sub-bass. Do not play the impact sting when the deathblow starts or ends. The 0.12 s approach dash, stopping 1.0 m from the boss, is part of the opening 0.40 s. Both fighters remain locked until the 0.90 s animation ends.
- **Phase transition after the first deathblow:** at the **start of the deathblow**, schedule Phase 2 bar 1 for exactly 8/3 s later. Fade out any remaining Phase 1 leads over one beat and hold the reduced band as a transition bed until Phase 2 enters. The deathblow sting starts at 0.40 s and ends at 1.30 s. The phase-transition animation begins when the deathblow lock ends and fills the rest of the 2.67 s; absorb the 0.12 s deathblow hit-stop into that animation so Phase 2 is not delayed. Use the pause-aware music clock and cancel the scheduled start on death or encounter reset. This new Phase 2 bar starts on time even if the deathblow press did not fall on the previous Phase 1 bar grid.
- **Final deathblow:** fire the same deathblow sting on `OnDeathblowImpact` at 0.40 s, fade out the boss loop over 50 ms, and start victory when the 0.9 s deathblow ends.
- **Victory resolve:** 4 bars (5.33 s). State the full motif in **E major**, with G♯ replacing G, on harmonized guitars and strings; land on a final E-major chord and let it ring. Then return to the printer's reduced Sector 1 Base.
- **Twist foreshadowing:** after victory, during the chosen girl's first comm message, play the quiet music-box motif once with its last note changed from E to **D♯**, about 10 dB below the music. Save the full detuned, dissonant version for the mask slip. The Duelist fight itself stays straightforward.

## Unity implementation
- **Mixer:** extend the existing layout with `Music/Music_Sector`, `Music/Music_Boss` and `Music/Music_Stings`, all under `Music`. Keep `SFX/SFX_Hit`, `SFX/SFX_Miss`, `SFX/SFX_World` and `UI`. The existing pause snapshot low-passes `Music`; pause every music source together and delay pending transitions by the paused duration.
- **Loops:** start every stem of a section at the same `AudioSettings.dspTime` with `PlayScheduled()`, with `loop = true`, including inaudible stems at zero volume. Keep them running so layers stay synchronized. Cut all stems to identical sample counts and wrap reverb tails from the end into the start of each file; check decoded audio for encoder gaps. Use preloaded, Vorbis-compressed audio with Compressed In Memory.
- **Transitions:** schedule layer changes and section changes for the next bar on the DSP clock; 150 BPM waits at most 1.6 s. Start any new section at its own bar 1. Use short linear fades for synchronized stems and equal-power crossfades of one beat or one bar between different sections. Give boss entry, phase changes and final deathblow priority over pending changes. Phase 2 is the exception to quantizing against the previous loop: start it exactly 8/3 s after the first deathblow began, which defines the new bar grid. Posture and deathblow stings play immediately.
- **Parry audio:** use only the player-side `ParryResolver` event `OnParryResolved` for parries against bosses and other enemies. Keep music at pitch 1 during hit-stop.
- **Low end and ducking:** hit SFX use sub-bass around 45–65 Hz. High-pass every Sector 1 and Duelist stem, including stings, with a steep filter at **85 Hz** when rendering, so Base also leaves room during combat. Use a tight mid-focused kick, write bass lines mostly at A2 (110 Hz) and above, and use no synth sub. On each confirmed hit, duck Music by 3–4 dB (5–6 dB for heavy and boss hits), 5–10 ms attack, hold 150 ms, release over 120–150 ms. Restart the timer on repeated hits without stacking; misses do not duck. Apply ducking as a separate gain so pause and posture filtering still work.
- **Suno consistency:** style prompts cannot specify exact notes. Generate the main theme first, then one full mix per section, and split each into synchronized stems (or rebuild mismatched stems). Re-perform or edit the leitmotif where Suno changes it. Keep within a paid plan, reject unexpected vocals or recognizable melodies, and log every used generation in `AI_DISCLOSURE.md`.

## Draft Suno style prompts — pending Peter's confirmation of the plan and commercial rights
Every prompt below is **pending Peter's confirmation** of the plan and commercial rights. Do not generate any music until he confirms both. Each prompt is a style field; durations and exact accents are set in the edit. Use instrumental mode and exclude vocals.

No music has been generated from this list.

- **Sector 1 Base** — pending Peter's confirmation: `atmospheric synthwave, ambient electronic, warm analog pads, clean chorused electric guitar, soft arpeggiator, G major and E minor, 150 BPM, spacious, instrumental, no vocals`
- **Sector 1 Traversal** — pending Peter's confirmation: `cyber synth rock, electronic drums, metallic hi-hats, bright arpeggiated synth, driving, energetic, E minor, 150 BPM, instrumental, no vocals`
- **Sector 1 Combat rhythm** — pending Peter's confirmation: `melodic heavy metal, tight drums, punchy midrange electric bass, driving rhythm, E minor, 150 BPM, no sub bass, instrumental, no vocals`
- **Sector 1 Combat guitars** — pending Peter's confirmation: `melodic heavy metal, double-tracked distorted electric guitars, palm-muted riffs, soaring lead guitar, E minor, 150 BPM, instrumental, no vocals`
- **Duelist first-encounter intro (4 bars)** — pending Peter's confirmation: `epic symphonic heavy metal boss entrance, held clean guitar, rising strings and drums, explosive unison guitar chord at midpoint, powerful, ominous, E minor, 180 BPM, instrumental, no vocals`
- **Duelist retry intro (existing 2-bar sting)** — pending Peter's confirmation: `symphonic heavy metal intro, clean electric guitar, unison distorted guitar chords, orchestral strings, drum fill, tense, E minor, 180 BPM, instrumental, no vocals`
- **Duelist phase 1** — pending Peter's confirmation: `precision melodic heavy metal, neoclassical metal, tight galloping riffs, harmonized twin lead guitars, staccato strings, E minor, 180 BPM, instrumental, no vocals`
- **Duelist phase 2** — pending Peter's confirmation: `symphonic thrash metal, tremolo picking, double kick drums, fast violin ostinato, dissonant half-time breakdown, intense, E harmonic minor, 180 BPM, instrumental, no vocals`
- **Posture-break sting** — pending Peter's confirmation: `short cinematic metal sting, rising staccato strings, sharp distorted guitar chord, suspended tension, E minor, 180 BPM, instrumental, no vocals`
- **Deathblow sting** — pending Peter's confirmation: `very short heavy metal hit, choked distorted guitars, tight snare, punchy, E minor, 180 BPM, instrumental, no vocals`
- **Victory resolve** — pending Peter's confirmation: `triumphant symphonic heavy metal ending, harmonized lead guitars, uplifting orchestral strings, final resolved chord, E major, 180 BPM, instrumental, no vocals`
- **Foreshadowing music box** — pending Peter's confirmation: `gentle music box, solo celesta, quiet, delicate, slightly uneasy, intimate, slow, instrumental, no vocals`
