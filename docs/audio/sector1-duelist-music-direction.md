# Sector 1 and Duelist music direction

Based on `claude-mode` @ `656110e`: `docs/GDD.md` v0.3 and `docs/overview.md`. All cues are instrumental and in 4/4. Trigger thresholds and fade times are proposed defaults for tuning.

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
- **Boss arena:** crossing the boss gate fades Sector 1 out until its next downbeat (at most 1.6 s); on that downbeat, start the Duelist intro and the boss intro Timeline together. Preload boss audio at the pre-boss printer.
- **Death:** fade to the defeat sting; start the checkpoint's music or the Duelist intro from the beginning on respawn. Stop all previous music sources first so retries never stack tracks.

## Duelist boss
**180 BPM, E minor / E harmonic minor.** One bar = 1.333 s. Use **one shared track** for whichever Duelist is drawn (Lian, Kaede or Mireille). Each phase has two synced stems: **leads** (harmonized twin guitars and strings) and **band** (tight rhythm guitars, electric bass, fast drums and mid-pitched orchestral percussion).

- **Intro sting:** 2 bars (2.67 s). A single held clean-guitar note, then the full band plays the first three motif notes as unison chords, ending on a drum fill into phase 1.
- **Phase 1:** 16-bar loop (21.33 s). Call-and-response: the left lead plays the motif, the right lead answers with an inverted fragment. Galloping rhythm guitars, straight drums.
- **Phase 2:** starts after the **first deathblow**, which removes the first health segment, whether the break came from posture or 0 HP. Never switch on an HP threshold alone. 16-bar loop at the same tempo: compressed motif in sixteenth notes, double-kick drums and tremolo picking, with a two-bar half-time breakdown at bars 15–16 using C–B to lead back to E minor.
- **Posture break:** immediately play a 0.5 s rising string-and-guitar fragment of the motif, mute the leads stem and drop the band by 4 dB. If she recovers after 2.5 s, restore on the next bar. A forced break at 0 HP holds this reduced texture for as long as the player waits.
- **Deathblow:** on the cut, immediately play a 0.9 s two-note guitar strike using B–E. Leave the hit SFX to supply the sub-bass. For the first deathblow, time the phase-transition animation to fit within 2 bars and start phase 2 at its bar 1, two bars (2.67 s) after the deathblow. For the final deathblow, fade out the boss loop over 50 ms and start victory when the 0.9 s deathblow ends.
- **Victory resolve:** 4 bars (5.33 s). State the full motif in **E major**, with G♯ replacing G, on harmonized guitars and strings; land on a final E-major chord and let it ring. Then return to the printer's reduced Sector 1 Base.
- **Twist foreshadowing:** after victory, during the chosen girl's first comm message, play the quiet music-box motif once with its last note changed from E to **D♯**, about 10 dB below the music. Save the full detuned, dissonant version for the mask slip. The Duelist fight itself stays straightforward.

## Unity implementation
- **Mixer:** extend the existing layout with `Music/Music_Sector`, `Music/Music_Boss` and `Music/Music_Stings`, all under `Music`. Keep `SFX/SFX_Hit`, `SFX/SFX_Miss`, `SFX/SFX_World` and `UI`. The existing pause snapshot low-passes `Music`; pause every music source together and delay pending transitions by the paused duration.
- **Loops:** start every stem of a section at the same `AudioSettings.dspTime` with `PlayScheduled()`, with `loop = true`, including inaudible stems at zero volume. Keep them running so layers stay synchronized. Cut all stems to identical sample counts and wrap reverb tails from the end into the start of each file; check decoded audio for encoder gaps. Use preloaded, Vorbis-compressed audio with Compressed In Memory.
- **Transitions:** schedule layer changes and section changes for the next bar on the DSP clock; 150 BPM waits at most 1.6 s. Start any new section at its own bar 1. Use short linear fades for synchronized stems and equal-power crossfades of one beat or one bar between different sections. Give boss entry, phase changes and final deathblow priority over pending changes. Posture and deathblow stings play immediately. Keep music at pitch 1 during hit-stop.
- **Low end and ducking:** hit SFX use sub-bass around 45–65 Hz. High-pass every Sector 1 and Duelist stem, including stings, with a steep filter at **85 Hz** when rendering, so Base also leaves room during combat. Use a tight mid-focused kick, write bass lines mostly at A2 (110 Hz) and above, and use no synth sub. On each confirmed hit, duck Music by 3–4 dB (5–6 dB for heavy and boss hits), 5–10 ms attack, hold 150 ms, release over 120–150 ms. Restart the timer on repeated hits without stacking; misses do not duck. Apply ducking as a separate gain so pause and posture filtering still work.
- **Suno consistency:** style prompts cannot specify exact notes. Generate the main theme first, then one full mix per section, and split each into synchronized stems (or rebuild mismatched stems). Re-perform or edit the leitmotif where Suno changes it. Keep within a paid plan, reject unexpected vocals or recognizable melodies, and log every used generation in `AI_DISCLOSURE.md`.

## Draft Suno style prompts
Each prompt below is a style field. Use instrumental mode and exclude vocals.

- **Sector 1 Base:** `atmospheric synthwave, ambient electronic, warm analog pads, clean chorused electric guitar, soft arpeggiator, G major and E minor, 150 BPM, spacious, instrumental, no vocals`
- **Sector 1 Traversal:** `cyber synth rock, electronic drums, metallic hi-hats, bright arpeggiated synth, driving, energetic, E minor, 150 BPM, instrumental, no vocals`
- **Sector 1 Combat rhythm:** `melodic heavy metal, tight drums, punchy midrange electric bass, driving rhythm, E minor, 150 BPM, no sub bass, instrumental, no vocals`
- **Sector 1 Combat guitars:** `melodic heavy metal, double-tracked distorted electric guitars, palm-muted riffs, soaring lead guitar, E minor, 150 BPM, instrumental, no vocals`
- **Duelist intro:** `symphonic heavy metal intro, clean electric guitar, unison distorted guitar chords, orchestral strings, drum fill, tense, E minor, 180 BPM, instrumental, no vocals`
- **Duelist phase 1:** `precision melodic heavy metal, neoclassical metal, tight galloping riffs, harmonized twin lead guitars, staccato strings, E minor, 180 BPM, instrumental, no vocals`
- **Duelist phase 2:** `symphonic thrash metal, tremolo picking, double kick drums, fast violin ostinato, dissonant half-time breakdown, intense, E harmonic minor, 180 BPM, instrumental, no vocals`
- **Posture-break sting:** `short cinematic metal sting, rising staccato strings, sharp distorted guitar chord, suspended tension, E minor, 180 BPM, instrumental, no vocals`
- **Deathblow sting:** `very short heavy metal hit, choked distorted guitars, tight snare, punchy, E minor, 180 BPM, instrumental, no vocals`
- **Victory resolve:** `triumphant symphonic heavy metal ending, harmonized lead guitars, uplifting orchestral strings, final resolved chord, E major, 180 BPM, instrumental, no vocals`
- **Foreshadowing music box:** `gentle music box, solo celesta, quiet, delicate, slightly uneasy, intimate, slow, instrumental, no vocals`
