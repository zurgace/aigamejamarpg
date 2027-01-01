# Unity URP audio integration

For the Build lead. Written 2027-01-01 for Unity 6.7 LTS with URP. Sources are the six SFX sets (including set 6), the ambience set, the Sector 1 / Duelist music direction, and the Designer-corrected GDD v0.5.5 and specs in `docs/`, plus `claude-mode` at acdcc37: `docs/GDD.md` v0.5.5, `docs/design/boss1-duelist-spec.md`, `docs/design/player-controller-tuning.md`, `docs/design/sector1-greybox-spec.md` and the prototype scripts.

**Where the specs disagree, GDD v0.5.5 wins.** Any trigger, threshold or mix value that the specs do not define is marked **(assumption)** or described as a suggested default. Boss events such as `OnDeathblowImpact` are the proposed event names from boss spec §10.3; most are not in the current code yet.

## 1. AudioMixer layout

Create `Assets/_Game/Audio/Mixers/GameAudio.mixer`.

~~~text
Master                         user master volume
├── Music                      user music volume; Lowpass for pause and slow-mo; Highpass for combat
│   ├── Music_Sector           duck gain; Sector stems: Base, Traversal, Combat rhythm, Combat guitars
│   ├── Music_Boss             duck gain; boss stems: leads and band for each phase
│   └── Music_Stings           posture-break, deathblow, victory, defeat and music-box stings
├── Ambience                   user ambience volume
│   └── Ambience_Bed           duck gain; sector, printer and boss pre-fight loops
├── SFX                        user SFX volume
│   ├── SFX_Combat
│   │   ├── SFX_Hit            connected katana hits and robot hits
│   │   ├── SFX_Miss           whiffs and deflected or armored player attacks; never triggers ducking
│   │   ├── SFX_Parry          normal and perfect parries, player guard
│   │   └── SFX_Finisher       posture breaks and deathblows
│   ├── SFX_Movement           footsteps, dash, sprint, traversal loops, landings
│   ├── SFX_Enemy
│   │   ├── SFX_Enemy_Robot
│   │   └── SFX_Enemy_Boss
│   ├── SFX_Telegraph          white/red attack warnings; never ducked
│   └── SFX_World              scrap pickups, printer, environment one-shots
├── UI                         user UI volume; never ducked
└── Comms                      reserved for comms or loudspeaker cues
~~~

This keeps the group names requested by the music direction (`Music_Sector`, `Music_Boss`, `Music_Stings`, `SFX_Hit`, `SFX_Miss`, `SFX_World`, `UI`). Only the parent path of the combat groups changes. Stem volumes for adaptive music should use the individual AudioSources, so they don't overwrite mixer ducking.

Expose a user-volume parameter for Master, Music, Ambience, SFX and UI. Convert linear slider values with `20 * log10(value)`, mapping zero to −80 dB. Expose separate duck parameters on `Music_Sector`, `Music_Boss` and `Ambience_Bed`. Keeping user volume and ducking on different groups means neither overwrites the other.

### Ducking: use script-driven mixer gain

**Primary method:** one `AudioDucker` script changes the exposed duck parameters. It gives exact dB values for each event, whereas Unity's Duck Volume effect depends on the incoming signal level. It also avoids switching whole snapshots, which could overwrite the pause filter or the combat high-pass.

| Event | Music (`Music_Sector`, `Music_Boss`) | Ambience | Attack | Hold | Release |
| --- | --- | --- | --- | --- | --- |
| Light hit on a robot | −3 to −4 dB (default −3.5) | none | 5–10 ms (default 8) | 150 ms | 120–150 ms (default 140) |
| Heavy hit on any target; any hit on a boss | −5 to −6 dB (default −5.5) | −2 dB | 8 ms | 150 ms | 150 ms |
| Normal parry | −4 dB | none | 8 ms | 120 ms | 150 ms |
| Perfect parry | −5 dB | −2 dB | 5 ms | 180 ms | 200 ms |
| Posture break | −6 dB, plus the music direction's own stem changes | −3 dB | 5 ms | 300 ms | 300 ms |
| Deathblow | −8 dB | −4 dB | 5 ms | 700 ms | 400 ms |
| Whiff / miss, enemy block, armored player-attack contact, movement, pickup, UI | none | none | — | — | — |

Hit values come from the music direction; parry, posture-break, deathblow and ambience values are suggested defaults **(assumption)**.

- Each duck is one envelope: current gain → target over the attack, hold, then back to 0 dB over the release. Interpolate linearly in dB.
- A repeated event restarts the hold. Do not add the dB reductions together. While envelopes overlap, use the deepest active reduction. A weaker event must not shorten or reduce a stronger one: store independent requests and output the lowest gain.
- For simultaneous results on one frame, use the strongest duck. Example: a fourth perfect parry that breaks Boss #1 uses the posture-break duck.
- Run timers on the pause-aware `RealClock`, unaffected by hit-stop. Freeze them during the pause menu.
- Leave `Music_Stings` out of transient ducking so the posture and deathblow guitar stings stay clear. Stings still pass through the parent `Music` group, so user volume, pause and high-pass filtering affect them.
- Posture-break stem changes (mute leads, band −4 dB) remain separate stem levels and combine with transient ducking.

**Alternative: Duck Volume effect.** Unity can sidechain one group to another: add a **Send** effect to the triggering SFX group and a **Duck Volume** effect to the music group, and route the send to it. This reacts automatically, but the resulting reduction varies with each clip and with overlapping sounds. Use it only if the team prefers a mixer-only setup; do not enable both methods on the same group. If used, feed it from `SFX_Hit`, `SFX_Parry` and `SFX_Finisher`, exclude `SFX_Miss`, and tune by metering until the reductions in the table are reached.

**Snapshots:** use full-mixer snapshots only for longer-lived states: `Default`, `Paused` and `SlowMo`. Transition into and out of `Paused` over about 100 ms and into `SlowMo` over about 100–150 ms. `Paused` and `SlowMo` low-pass `Music`, suggested at 800–1,000 Hz; restore 22,000 Hz otherwise. Because a snapshot stores the whole mixer, keep the same user-volume setup across snapshots and reapply user volumes after every transition. Avoid one snapshot per combat event. On pause, pause every music source together and delay pending music transitions.

### Music high-pass during combat

- Add a **Highpass** effect to `Music` and expose its cutoff as `MusicHighpassCutoff`.
- During robot combat and boss combat, set it to **85 Hz**, approaching that value over about 200–300 ms. Outside combat, set it to **10 Hz** (effectively open) over about 500 ms.
- Follow the music direction's combat start and end: squad detection or first hit starts combat; exit after the 3 s disengage wait. Keep it enabled throughout a boss fight, including breaks.
- The music direction also asks for Sector 1 and Duelist stems and stings to be rendered with a steep 85 Hz high-pass. If those stems are already rendered that way, apply the runtime filter only to tracks that were not pre-filtered, or accept a small additional reduction. Listening in the final mix should decide this.
- Unity's mixer high-pass is gentler than a steep offline filter. The rendered filter is the stronger way to clear space for the 45–65 Hz hit sub-bass.
- Do not high-pass SFX or ambience at runtime. The ambience files already have little energy below 60 Hz.

### Music playback

Start all stems of a section at the same `AudioSettings.dspTime` with `PlayScheduled()` and `loop = true`, including silent stems at volume 0. Keep music at pitch 1 during hit-stop. **Sector 1 music is 180 BPM, so one bar is 1.333 s (4/3 s, 64,000 sample frames at 48 kHz) and one beat is 0.333 s.** A 16-bar Sector 1 loop is 21.333 s (1,024,000 sample frames). Quantized transitions: schedule layer and section changes for the next bar on the DSP clock, so a change waits at most one bar (1.333 s) in Sector 1; start any new section at its own bar 1. Stem crossfades: use short linear fades for synchronized stems of the same section, and equal-power crossfades of one beat (0.333 s) or one bar (1.333 s) between different sections. Crossing the Sector 1 boss gate fades Sector 1 out until its next downbeat, at most 1.333 s. The Duelist boss is also 180 BPM, so Sector 1 and the boss share this bar length.

**Music production is on hold** pending a decision on who handles it. No music stems or stings should be produced until that is decided.

On death or retry, stop previous music sources before starting new ones.

## 2. Import settings

Deliver masters as 48 kHz, 24-bit WAV. In Unity, preserve the original 48 kHz sample rate. Apply these settings with an `AssetPostprocessor` based on folder, and commit the `.meta` files.

| Category | Compression format | Load type | Force to Mono | Preload Audio Data | Loop handling |
| --- | --- | --- | --- | --- | --- |
| Katana hits, parries, whiffs, robot hits, posture breaks | **ADPCM**; use **PCM** for hits and parries if tighter transient quality is wanted and memory allows | Decompress On Load | On | On | No loop |
| Deathblows and robot destruction | **ADPCM**; Vorbis 80% if memory is tight | Decompress On Load | On | On | No loop |
| Footsteps, landings, dash, air dash, sprint, rail start/stop | **ADPCM** | Decompress On Load | On | On | No loop |
| Scrap pickup and UI | **ADPCM**; Vorbis 70% acceptable for scrap | Decompress On Load | On | On | No loop |
| Set 3 boss, player, traversal and UI one-shots (telegraphs, glaive swings, stagger, deathblow prompt, nameplate slam, perfect parries, guard, player damage and death, jump, wall jump, mantle, respawn, checkpoint, UI error) | **ADPCM**; use **PCM** for telegraphs and perfect parries if transient quality matters | Decompress On Load | On | On | No loop |
| Phase-transition stinger and boss shutdown (2.5–2.67 s) | **ADPCM**, or Vorbis 80% | Decompress On Load | On | On | No loop |
| Set 4 one-shots (low-sweep scrape, guarded hits, player posture break, Striker, Lancer cloak in/out, Gunner charge and shots) | **ADPCM**; use **PCM** for player posture break and Striker hits if transient quality matters | Decompress On Load | On | On | No loop |
| Set 5 enemy block and armored-hit one-shots | **ADPCM** | Decompress On Load | On | On | No loop |
| Set 6 one-shots (selection, kidnapping, printer, pause, ending, infiltrator foley) | **ADPCM**; Vorbis 70–80% for longer tonal UI and ending sounds if needed | Decompress On Load | On | On for the current screen or scene | No loop |
| Capture drone hover loop (2 s) | **ADPCM**, or Vorbis 70% | Decompress On Load | On | Preload with the kidnapping Timeline | `loop = true`; dedicated looping AudioSource |
| Lancer cloaked shimmer loop (3 s) | **ADPCM**, or Vorbis 80% | Decompress On Load | On | On | `loop = true`; one dedicated looping AudioSource |
| Player low-HP loop (3.2 s) | **ADPCM**, or Vorbis 80% | Decompress On Load | On | On | `loop = true`; dedicated looping AudioSource; fade in and out by volume |
| Wall-run and rail-grind loops (2 s) | **ADPCM**, or Vorbis 80% | Decompress On Load | On | On | `loop = true`; dedicated looping AudioSources |
| Sector and boss pre-fight ambience (40–48 s) | **Vorbis, quality 70%** | Compressed In Memory | **Off**, keep stereo | On for the current sector; preload boss drone at CP1 | `loop = true`; whole file; two sources for crossfades |
| Cradle Chamber ambience (28 s, stereo) | **Vorbis, quality 70–80%** | Compressed In Memory | **Off**, keep stereo | Preload at the Cradle Chamber vestibule checkpoint | `loop = true`; whole file |
| Plinth hologram loop (19 s, mono) | **Vorbis, quality 70%** | Compressed In Memory | On | Preload with the Cradle Chamber | `loop = true`; dedicated source per lit plinth |
| Future music stems, synchronized | **Vorbis, quality 70–80%** | Compressed In Memory, as in the music direction | Off, keep stereo | On for the active section; preload boss music at CP1 | All stems `loop = true`, started together with `PlayScheduled()` |
| Future long single-file music or alternate tracks | **Vorbis, quality 70%** | Streaming | Off, keep stereo | Off; set Load In Background | Loop only if authored as a loop |
| Future music stings | **ADPCM** for stings under 1 s; otherwise Vorbis 80% | Decompress On Load | Off if authored in stereo | On | No loop |

- Keep **Normalize** off wherever Force to Mono exposes it. Relative levels are already baked into the files: footsteps are much quieter than hits, and ambiences are −28 LUFS (−31 for the printer hub).
- Use Load In Background off for latency-critical combat sounds. Enable it for ambience and music.
- If testing shows ADPCM artifacts on metallic parry tails or glass, switch those pools to PCM.
- Set AudioSource `Play On Awake` off and `Loop` off for one-shots.
- Unity loops a WAV clip from sample 0 to its end; there are no separate loop points to import. Verify each loop in a build after compression, because compression and decoding can create an audible gap. If a compressed loop clicks, use ADPCM or PCM for that clip.
- Ambience crossfades: equal-power over 1–2 s between zones. Keep a zone loop running across fall respawns.
- Movement loops: use one dedicated source each for wall-run and rail grind. Stop both when entering the boss arena, on player death, on respawn and on scene unload.
- Pause gameplay loops with the pause menu. UI sounds remain available.

Approximate size: the five ambience WAVs are about 64 MB as source files. Do not import them as Decompress On Load.

## 3. Naming and folders

The SFX sets and ambience now live under `Assets/_Game/Audio/`, which is the folder reserved by `docs/unity-setup.md`. The repository-root `audio/` folder was moved there with `git mv`, so Git LFS tracking and history stay with the WAV files. Set 3 is committed alongside the earlier sets at `Assets/_Game/Audio/sfx/2027-01-01-set3/`. Set 4 is committed at `Assets/_Game/Audio/sfx/2027-01-01-set4/`. Set 5 is committed at `Assets/_Game/Audio/sfx/2027-01-01-set5/`. Set 6 is committed at `Assets/_Game/Audio/sfx/2027-01-01-set6/`.

~~~text
Assets/_Game/Audio/
  Mixers/GameAudio.mixer
  Data/                 sound-pool ScriptableObjects, e.g. Pool_KatanaHit.asset
  Music/Sector1/
  Music/Boss/Duelist/
  Music/Stings/
  Ambience/Sector1/
  Ambience/Sector2/
  Ambience/Sector3/
  Ambience/Printer/
  Ambience/Boss/
  SFX/Combat/
  SFX/Movement/
  SFX/Enemy/Robot/
  SFX/Enemy/Boss/Duelist/
  SFX/Telegraph/
  SFX/World/
  UI/
  Comms/
~~~

- New SFX: `sfx_<category>_<action>[_<detail>]_<##>.wav`, for example `sfx_combat_guard_block_01.wav`, `sfx_boss_duelist_telegraph_red_01.wav`.
- Ambience: `ambience_<location>_loop.wav`, matching the existing files.
- Music: `music_<section>_<cue>_<stem>_loop.wav`, for example `music_sector1_main_base_loop.wav`; one-shot stings: `music_duelist_deathblow_sting.wav`.
- Use lowercase snake_case and two-digit variant numbers starting at `01`. Add the suffix `_loop` before the extension to every looping file.
- Keep the names of the existing delivered files (sets 1–4 and ambience), except for the GDD v0.5.3 guard renames listed below. New variants of an existing pool should follow that pool's existing name, such as `parry_clang_05.wav`.
- Rename or move imported assets inside Unity, or move their `.meta` files too, so GUIDs stay intact.
- Proposed cosmetic animation events: `Anim_FootstepLeft` and `Anim_FootstepRight`. Hit detection stays on the gameplay clock.

### Repository renames: GDD v0.5.3

The renamed files are present on `claude-mode` at acdcc37. The renames in `Assets/_Game/Audio/sfx/2027-01-01-set4/` were:

| Old file | New file |
| --- | --- |
| `player_blocked_hit_01.wav` | `player_guard_01.wav` |
| `player_blocked_hit_01.wav.meta` | `player_guard_01.wav.meta` |
| `player_blocked_hit_02.wav` | `player_guard_02.wav` |
| `player_blocked_hit_02.wav.meta` | `player_guard_02.wav.meta` |
| `player_blocked_hit_03.wav` | `player_guard_03.wav` |
| `player_blocked_hit_03.wav.meta` | `player_guard_03.wav.meta` |

The WAV contents are unchanged. Rename the assets inside Unity, or use `git mv` for each WAV and its corresponding `.meta` file together. Keep each `.meta` file's contents unchanged, including its GUID, to preserve references in `Assets/_Game/Resources/Audio/AudioClipBank.asset` and other assets. Commit the updated set 4 README and generator, keeping their existing `.meta` files. Optional code cleanup: rename `AudioClipBank.playerBlockedHit` to `playerGuard` in both `AudioClipBank.cs` and `PrototypeAudio.cs`, and preserve the serialized data with `FormerlySerializedAs`. Keep set 3 `guard_block` files unchanged.

## 4. Mapping of every existing file

One row per file: 47 SFX from sets 1–2, 33 SFX from set 3, 21 SFX from set 4, 5 SFX from set 5, 30 SFX from set 6 and 7 ambience/hologram loops. Paths are the committed paths on `claude-mode` under `Assets/_Game/Audio/`. Set 6 paths are the committed locations under `Assets/_Game/Audio/sfx/2027-01-01-set6/`.

Volume is the AudioSource volume multiplier on top of the file's baked level. Pick from a shuffle bag or random pool without immediately repeating the previous variant. Pool names are proposed. "Partial 3D" means `spatialBlend` between 0 and 1. Use Doppler 0 for all gameplay SFX. For 3D sounds, start with min distance 3 m, max distance 30 m and a custom rolloff; extend boss sounds to about 45 m.

| File path | Game event or animation frame | Mixer group | Randomization pool | Pitch / volume | Spatial blend |
| --- | --- | --- | --- | --- | --- |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_01.wav` | `OnPlayerAttackResolved` with `result = Hit` on a boss or non-robot target, for a light attack; same frame as hit-stop | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_02.wav` | `OnPlayerAttackResolved` with `result = Hit` on a boss or non-robot target, for a light attack; same frame as hit-stop; also temporary heavy-hit sound against bosses | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_03.wav` | `OnPlayerAttackResolved` with `result = Hit` on a boss or non-robot target, for a light attack; same frame as hit-stop | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_04.wav` | `OnPlayerAttackResolved` with `result = Hit` on a boss or non-robot target, for a light attack; same frame as hit-stop | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_01.wav` | Player-side `OnParryResolved` with `result = Normal`. Set 1 `parry_clang` files are the normal parry set (relabeled in set 3) | `SFX/SFX_Combat/SFX_Parry` | `parry_normal` (01-04) | Pitch 0.97–1.01; vol 0.85–0.90 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_03.wav` | Player-side `OnParryResolved` with `result = Normal`. Set 1 `parry_clang` files are the normal parry set (relabeled in set 3) | `SFX/SFX_Combat/SFX_Parry` | `parry_normal` (01-04) | Pitch 0.97–1.01; vol 0.85–0.90 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_02.wav` | Player-side `OnParryResolved` with `result = Normal`. Relabeled from the temporary perfect-parry stand-in; set 3 `perfect_parry` files now cover perfect parries. Temporary stand-in for giant-punch spectacle parry | `SFX/SFX_Combat/SFX_Parry` | `parry_normal` (01-04) | Pitch 0.97-1.01; vol 0.85-0.90 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_04.wav` | Player-side `OnParryResolved` with `result = Normal`. Relabeled from the temporary perfect-parry stand-in; set 3 `perfect_parry` files now cover perfect parries. Temporary stand-in for giant-punch spectacle parry | `SFX/SFX_Combat/SFX_Parry` | `parry_normal` (01-04) | Pitch 0.97-1.01; vol 0.85-0.90 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_01.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing received no `OnPlayerAttackResolved` event (`Hit`, `Blocked` or `Armored`). No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_02.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing received no `OnPlayerAttackResolved` event (`Hit`, `Blocked` or `Armored`). No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_03.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing received no `OnPlayerAttackResolved` event (`Hit`, `Blocked` or `Armored`). No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_04.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing received no `OnPlayerAttackResolved` event (`Hit`, `Blocked` or `Armored`). No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_01.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind`. These are the hero's footsteps; R-2 Lancer uses set 6 infiltrator footsteps | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_02.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind`. These are the hero's footsteps; R-2 Lancer uses set 6 infiltrator footsteps | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_03.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind`. These are the hero's footsteps; R-2 Lancer uses set 6 infiltrator footsteps | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_04.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind`. These are the hero's footsteps; R-2 Lancer uses set 6 infiltrator footsteps | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_01.wav` | Enter `Sprint` from a non-sprint state; once per entry. Sprint is optional and disabled by default in the controller spec | `SFX/SFX_Movement` | `sprint_start` (01, 03) | Pitch 0.97–1.03; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_03.wav` | Enter `Sprint` from a non-sprint state; once per entry. Sprint is optional and disabled by default in the controller spec | `SFX/SFX_Movement` | `sprint_start` (01, 03) | Pitch 0.97–1.03; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_02.wav` | Remain in `Sprint` for 2 s, then at most once every 4–6 s while sprinting **(assumption)** | `SFX/SFX_Movement` | `sprint_rush` (02, 04) | Pitch 0.97–1.03; vol 0.65–0.80 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_04.wav` | Remain in `Sprint` for 2 s, then at most once every 4–6 s while sprinting **(assumption)** | `SFX/SFX_Movement` | `sprint_rush` (02, 04) | Pitch 0.97–1.03; vol 0.65–0.80 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/posture_break_01.wav` | `OnBossBroken` (normal or forced); squad robot posture reaches its maximum. Do not replay when an already broken boss changes from `Broken` to `ForcedBroken` **(assumption)**. Replaced for the player's own `PostureBroken` by set 4 `player_posture_break_01` | `SFX/SFX_Combat/SFX_Finisher` | `posture_break` (01–02) | Pitch 0.97–1.03; vol 0.95–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/posture_break_02.wav` | `OnBossBroken` (normal or forced); squad robot posture reaches its maximum. Do not replay when an already broken boss changes from `Broken` to `ForcedBroken` **(assumption)**. Replaced for the player's own `PostureBroken` by set 4 `player_posture_break_01` | `SFX/SFX_Combat/SFX_Finisher` | `posture_break` (01–02) | Pitch 0.97–1.03; vol 0.95–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/deathblow_finisher_01.wav` | `OnDeathblowImpact` with `isFinal = false`, at 0.40 s (frame 24), together with the 0.12 s hit-stop and the deathblow music sting; also squad-robot deathblow impact **(assumption: same frame for robots)** | `SFX/SFX_Combat/SFX_Finisher` | `deathblow_standard` (01) | Pitch 1.00; vol 1.00 | Partial 3D, 0.2 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/deathblow_finisher_02.wav` | `OnDeathblowImpact` with `isFinal = true`, at 0.40 s (frame 24), together with the 0.12 s hit-stop and the deathblow music sting **(assumption: assign double-cut variant to final kill)** | `SFX/SFX_Combat/SFX_Finisher` | `deathblow_final` (02) | Pitch 1.00; vol 1.00 | Partial 3D, 0.2 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/dash_01.wav` | Enter `Dash` with grounded flag; also `OnDeathblowStarted` when `forced`, for the 0.12 s approach dash that ends 1.0 m from the boss **(assumption)** | `SFX/SFX_Movement` | `dash` (01–02) | Pitch 0.96–1.04; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/dash_02.wav` | Enter `Dash` with grounded flag; also `OnDeathblowStarted` when `forced`, for the 0.12 s approach dash that ends 1.0 m from the boss **(assumption)** | `SFX/SFX_Movement` | `dash` (01–02) | Pitch 0.96–1.04; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/dash_air_01.wav` | Enter `Dash` with airborne flag, including the second charge from Twin Thrusters | `SFX/SFX_Movement` | `dash_air` (01–02) | Pitch 0.96–1.04; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/dash_air_02.wav` | Enter `Dash` with airborne flag, including the second charge from Twin Thrusters | `SFX/SFX_Movement` | `dash_air` (01–02) | Pitch 0.96–1.04; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/wall_run_loop.wav` | Start on `ThirdPersonPlayerController.WallRunStarted` / entering `WallRun`; fade out over 60 ms on `WallRunEnded` or exiting `WallRun` | `SFX/SFX_Movement` | Loop, fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/rail_grind_start.wav` | Enter `RailGrind` when the player attaches to a rail | `SFX/SFX_Movement` | Fixed | Pitch 0.98–1.02; vol 0.92–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/rail_grind_loop.wav` | During `RailGrind`; crossfade in 100–150 ms after `rail_grind_start`; fade out over 50–80 ms on any exit from `RailGrind` | `SFX/SFX_Movement` | Loop, fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/rail_grind_stop.wav` | Exit `RailGrind` by jumping off, dashing, reaching rail end, dropping off or taking damage. Skip this release sound on death **(assumption)** | `SFX/SFX_Movement` | Fixed | Pitch 0.98–1.02; vol 0.92–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/land_light_01.wav` | Become grounded from `JumpRise` / `JumpFall` or another airborne state with downward speed below 12 m/s. Ignore small step-downs shorter than 0.15 s **(assumption)** | `SFX/SFX_Movement` | `land_light` (01–02) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/land_light_02.wav` | Become grounded from `JumpRise` / `JumpFall` or another airborne state with downward speed below 12 m/s. Ignore small step-downs shorter than 0.15 s **(assumption)** | `SFX/SFX_Movement` | `land_light` (01–02) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/land_heavy_01.wav` | Become grounded with downward speed of 12 m/s or more **(assumption)**, including the D1 drop shaft landing and aerial plunge. Play instead of light landing | `SFX/SFX_Movement` | `land_heavy` (01–02) | Pitch 0.97–1.03; vol 0.92–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/land_heavy_02.wav` | Become grounded with downward speed of 12 m/s or more **(assumption)**, including the D1 drop shaft landing and aerial plunge. Play instead of light landing | `SFX/SFX_Movement` | `land_heavy` (01–02) | Pitch 0.97–1.03; vol 0.92–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_hit_01.wav` | `OnPlayerAttackResolved` with `result = Hit` on any squad robot, including R-1 Striker, R-2 Lancer and R-3 Gunner; start of hit-stop. Do not use for `Blocked` or `Armored` | `SFX/SFX_Combat/SFX_Hit` | `robot_enemy_hit` (01–03) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_hit_02.wav` | `OnPlayerAttackResolved` with `result = Hit` on any squad robot, including R-1 Striker, R-2 Lancer and R-3 Gunner; start of hit-stop. Do not use for `Blocked` or `Armored` | `SFX/SFX_Combat/SFX_Hit` | `robot_enemy_hit` (01–03) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_hit_03.wav` | `OnPlayerAttackResolved` with `result = Hit` on any squad robot, including R-1 Striker, R-2 Lancer and R-3 Gunner; start of hit-stop; also temporary heavy-hit sound against robots. Do not use for `Blocked` or `Armored` | `SFX/SFX_Combat/SFX_Hit` | `robot_enemy_hit` (01–03) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_destroy_01.wav` | Squad robot shuts down because HP reaches 0 or a deathblow kills it; once per robot | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `robot_enemy_destroy` (01–02) | Pitch 0.96–1.04; vol 0.92–1.00 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_destroy_02.wav` | Squad robot shuts down because HP reaches 0 or a deathblow kills it; once per robot | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `robot_enemy_destroy` (01–02) | Pitch 0.96–1.04; vol 0.92–1.00 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/scrap_pickup_01.wav` | Scrap drop or `ScrapCache` is collected; `OnBossRewardsGranted` once for the whole reward **(assumption)**. No sound merely when scrap drops. Reuse for all GDD v0.5.5 scrap collection; Sector 1 `OnEnemyReward` proposes automatic credit on robot shutdown. No magnet, vacuum or pickup-combo sound is required | `SFX/SFX_World` | `scrap_pickup` (01–03) | Pitch 0.98–1.02; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/scrap_pickup_02.wav` | Scrap drop or `ScrapCache` is collected; `OnBossRewardsGranted` once for the whole reward **(assumption)**. No sound merely when scrap drops. Reuse for all GDD v0.5.5 scrap collection; Sector 1 `OnEnemyReward` proposes automatic credit on robot shutdown. No magnet, vacuum or pickup-combo sound is required | `SFX/SFX_World` | `scrap_pickup` (01–03) | Pitch 0.98–1.02; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/scrap_pickup_03.wav` | Scrap drop or `ScrapCache` is collected; `OnBossRewardsGranted` once for the whole reward **(assumption)**. No sound merely when scrap drops. Reuse for all GDD v0.5.5 scrap collection; Sector 1 `OnEnemyReward` proposes automatic credit on robot shutdown. No magnet, vacuum or pickup-combo sound is required | `SFX/SFX_World` | `scrap_pickup` (01–03) | Pitch 0.98–1.02; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/ui_confirm.wav` | UI submit/confirm: printer category selection and menu confirmation **(assumption: UI event list)**. Opening selection confirmation, accepted printer purchases and print completion use set 6 sounds | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/ui_back.wav` | UI cancel/back: return within the printer UI or menu, or return to the previous screen **(assumption: UI event list)**. Closing the whole printer UI uses set 6 `printer_ui_close_01` | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/ui_hover.wav` | Pointer hover or keyboard/gamepad selection changes to a new UI item **(assumption: UI event list)**; includes printer browsing and navigation ticks in the pause menu. Opening selection screen uses set 6 `select_hover_01–08` by girl instead. Limit to one per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_skybridge_loop.wav` | Load or enter Sector 1, Skybridge Causeway. Crossfade out at printer checkpoint or boss gate. Temporary reuse in the underground tunnels **(assumption)** | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_foundry_loop.wav` | Load or enter Sector 2, Foundry Stacks; crossfade out at printer or boss gate | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_crown_spire_loop.wav` | Load or enter Sector 3, Crown Spire; crossfade out at printer or boss gate | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_printer_hub_idle_loop.wav` | Enter home-base printer hub or a printer checkpoint, such as Sector 1 K1 / `CP1`; crossfade back to sector ambience on leaving | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−31 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_boss_arena_prefight_drone_loop.wav` | Cross `BossGate` and `OnBossIntroStarted`; fade out over 1 s on `OnBossCombatStarted` **(assumption)**. Restart on boss retry. The 48.000 s loop is 36 bars at 180 BPM (1 bar = 1.333 s), so it stays bar-aligned with Sector 1 and the Duelist | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_cradle_chamber_loop.wav` | Enter the final-boss arena, The Bottom: Cradle Chamber (GDD §8.4), through its doorway. Crossfade in over 1–2 s from the previous ambience; keep playing during the Heptarch Engine fight, under the music; fade out on the final deathblow or scene exit **(assumption: trigger and end)**. Keep or restart on retry | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1.00; vol 1.00 (−30 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/sfx_plinth_hologram_loop.wav` | Optional: one dedicated looping AudioSource on each lit operator plinth (plinths 1–5 in MVP; plinths 1–4 in the target build, where plinth 5 stays dark). Start at a random offset when the Cradle Chamber loads; stop with the room ambience **(assumption)** | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1.00; vol 0.50–0.70 with the room loop, 1.00 alone (−36 LUFS) | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/telegraph_white_01.wav` | `OnEnemyAttackStarted` (startup frame 0) with `telegraphColor` = white (parryable), for bosses and squad robots; `enemyId` and `attackId` select the move-specific tell. Boss #1 Blade combo 1–2 and Thrust flurry 1–4; optional lighter repeat on `OnTelegraphFlash`, 0.20 s before impact (proposed spec cue) | `SFX/SFX_Telegraph` | `telegraph_white` (01-02) | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; play 2D if the boss is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/telegraph_white_02.wav` | `OnEnemyAttackStarted` (startup frame 0) with `telegraphColor` = white (parryable), for bosses and squad robots; `enemyId` and `attackId` select the move-specific tell. Alternate variant | `SFX/SFX_Telegraph` | `telegraph_white` (01-02) | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; play 2D if the boss is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/telegraph_white_long_01.wav` | `OnEnemyAttackStarted` (startup frame 0) with `telegraphColor` = white and `attackId` identifying a delayed attack: Boss #1 Blade combo 3 (delayed cut) and Thrust flurry 5 (final thrust), or R-1 Striker Delayed cut. Rising tell | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; play 2D if the boss is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/telegraph_red_01.wav` | `OnEnemyAttackStarted` (startup frame 0) with `telegraphColor` = red (unparryable), for bosses and squad robots. Boss #1 Dash charge, Low spinning sweep and Leaping overhead cut; R-1 Striker Low sweep; R-2 Lancer Lunging stab and Spear sweep. Never ducked | `SFX/SFX_Telegraph` | `telegraph_red` (01-02) | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; play 2D if the boss is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/telegraph_red_02.wav` | `OnEnemyAttackStarted` (startup frame 0) with `telegraphColor` = red (unparryable), for bosses and squad robots. Alternate variant. Never ducked | `SFX/SFX_Telegraph` | `telegraph_red` (01-02) | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; play 2D if the boss is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/glaive_swing_01.wav` | `OnEnemyAttackActive` (first active frame), Boss #1 or another Duelist boss using the glaive moveset; select the swing by `attackId`. Stop or cut if the attack is interrupted by a break | `SFX/SFX_Enemy/SFX_Enemy_Boss` | `glaive_swing` (01-03) | Pitch 0.95-1.05; vol 0.85-1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/glaive_swing_02.wav` | `OnEnemyAttackActive` (first active frame), Boss #1 or another Duelist boss using the glaive moveset; select the swing by `attackId`. Stop or cut if the attack is interrupted by a break | `SFX/SFX_Enemy/SFX_Enemy_Boss` | `glaive_swing` (01-03) | Pitch 0.95-1.05; vol 0.85-1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/glaive_swing_03.wav` | `OnEnemyAttackActive` (first active frame), Boss #1 or another Duelist boss using the glaive moveset; select the swing by `attackId`. Stop or cut if the attack is interrupted by a break; quicker follow-up hits | `SFX/SFX_Enemy/SFX_Enemy_Boss` | `glaive_swing` (01-03) | Pitch 0.95-1.05; vol 0.85-1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/boss_stagger_01.wav` | `OnBossStaggered` (3 perfect parries in a row, 1.5 s stagger) | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 0.98-1.02; vol 1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/deathblow_prompt_01.wav` | `OnBossBroken` (normal or forced), when the deathblow prompt appears. Play about 0.15-0.25 s after `posture_break` so they do not mask each other (assumption) | `SFX/SFX_Combat/SFX_Finisher` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/phase_transition_stinger_01.wav` | `OnDeathblowStarted` for a non-final deathblow (segment 1). The 2.667 s file spans the deathblow and the phase transition (2.67 s, 2 bars at 180 BPM, from the deathblow start) and ends when Phase 2 starts. Do not play it on the final deathblow **(assumption: start point)** | `Music/Music_Stings` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/nameplate_slam_01.wav` | `OnBossNameplate`, first intro at 2.67 s (downbeat of bar 3). On retry the nameplate shows at the start of the 2.67 s retry intro (proposed), so play it on `OnBossIntroStarted` with `isRetry = true` **(assumption)** | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/boss_shutdown_01.wav` | `OnBossShutdown`, start of the 2.5 s defeat Timeline. Replaces the temporary `robot_enemy_destroy` reuse | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/perfect_parry_01.wav` | Player-side `OnParryResolved` with `result = Perfect`. Replaces the temporary use of `parry_clang_02`/`04` | `SFX/SFX_Combat/SFX_Parry` | `perfect_parry` (01-04) | Pitch 1.00-1.03; vol 0.97-1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/perfect_parry_02.wav` | Player-side `OnParryResolved` with `result = Perfect`. Replaces the temporary use of `parry_clang_02`/`04` | `SFX/SFX_Combat/SFX_Parry` | `perfect_parry` (01-04) | Pitch 1.00-1.03; vol 0.97-1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/perfect_parry_03.wav` | Player-side `OnParryResolved` with `result = Perfect`. Replaces the temporary use of `parry_clang_02`/`04` | `SFX/SFX_Combat/SFX_Parry` | `perfect_parry` (01-04) | Pitch 1.00-1.03; vol 0.97-1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/perfect_parry_04.wav` | Player-side `OnParryResolved` with `result = Perfect`. Replaces the temporary use of `parry_clang_02`/`04` | `SFX/SFX_Combat/SFX_Parry` | `perfect_parry` (01-04) | Pitch 1.00-1.03; vol 0.97-1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/guard_block_01.wav` | Fallback only: player-side `OnParryResolved` with `result = Guard`, when the player blocks an enemy attack and set 4 `player_guard` is unavailable. Do not play both. Not for an enemy blocking the player's attack | `SFX/SFX_Combat/SFX_Parry` | `guard_block` (01-03) | Pitch 0.96-1.04; vol 0.85-0.95 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/guard_block_02.wav` | Fallback only: player-side `OnParryResolved` with `result = Guard`, when the player blocks an enemy attack and set 4 `player_guard` is unavailable. Do not play both. Not for an enemy blocking the player's attack | `SFX/SFX_Combat/SFX_Parry` | `guard_block` (01-03) | Pitch 0.96-1.04; vol 0.85-0.95 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/guard_block_03.wav` | Fallback only: player-side `OnParryResolved` with `result = Guard`, when the player blocks an enemy attack and set 4 `player_guard` is unavailable. Do not play both. Not for an enemy blocking the player's attack | `SFX/SFX_Combat/SFX_Parry` | `guard_block` (01-03) | Pitch 0.96-1.04; vol 0.85-0.95 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/player_damage_01.wav` | Player-side `OnParryResolved` with `result = Hit` (boss or squad robot attack lands, including red attacks), except R-1 Striker attacks, which use set 4 `striker_hit`. 0.05 s player-hurt hit-stop | `SFX/SFX_Combat` | `player_damage` (01-03) | Pitch 0.96-1.04; vol 0.92-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/player_damage_02.wav` | Player-side `OnParryResolved` with `result = Hit` (boss or squad robot attack lands, including red attacks), except R-1 Striker attacks, which use set 4 `striker_hit`. 0.05 s player-hurt hit-stop | `SFX/SFX_Combat` | `player_damage` (01-03) | Pitch 0.96-1.04; vol 0.92-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/player_damage_03.wav` | Player-side `OnParryResolved` with `result = Hit` (boss or squad robot attack lands, including red attacks), except R-1 Striker attacks, which use set 4 `striker_hit`. 0.05 s player-hurt hit-stop | `SFX/SFX_Combat` | `player_damage` (01-03) | Pitch 0.96-1.04; vol 0.92-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/player_low_hp_loop.wav` | Loop while player HP is below the low-HP threshold (assumption: 30% of max HP; no player threshold in the specs). Fade in about 0.5 s; fade out when healed, on `Dead`, or on respawn | `SFX/SFX_Combat` | Loop, fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/player_death_01.wav` | Player enters `Dead` (HP 0) | `SFX/SFX_Combat` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/jump_01.wav` | Enter `JumpRise` from the ground, a coyote jump or a double jump. Not for wall jumps | `SFX/SFX_Movement` | `jump` (01-02) | Pitch 0.95-1.05; vol 0.85-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/wall_jump_01.wav` | Wall jump: `WallRun` to `JumpRise` via wall jump | `SFX/SFX_Movement` | `wall_jump` (01-02) | Pitch 0.95-1.05; vol 0.85-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/jump_02.wav` | Enter `JumpRise` from the ground, a coyote jump or a double jump. Not for wall jumps | `SFX/SFX_Movement` | `jump` (01-02) | Pitch 0.95-1.05; vol 0.85-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/wall_jump_02.wav` | Wall jump: `WallRun` to `JumpRise` via wall jump | `SFX/SFX_Movement` | `wall_jump` (01-02) | Pitch 0.95-1.05; vol 0.85-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/mantle_01.wav` | Enter `Mantle` (automatic ledge grab, 0.35 s) | `SFX/SFX_Movement` | Fixed | Pitch 0.96-1.04; vol 0.90-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/respawn_01.wav` | Leave `Respawn` for `Idle` (fall respawn after its 0.30 s transition, or checkpoint respawn after death) (assumption) | `SFX/SFX_Movement` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/checkpoint_01.wav` | Checkpoint activated (CP0, CP1, CP2), once per activation (assumption: no named event) | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set3/ui_error_01.wav` | Invalid UI action, including `OnPrinterPurchaseDenied(upgradeId, reason)` **(proposed)** when the player does not have enough scrap. No purchase or printing sound on denial | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/low_sweep_scrape_01.wav` | `OnEnemyAttackStarted` (startup frame 0) with `telegraphColor` = red, for Boss #1 Low spinning sweep (Kaede and the other Duelists share this move; 0.70 s startup). Layer with `telegraph_red`; fade out over 30 ms if interrupted by stagger or break **(assumption: fade)**. Optional reuse on the same event for R-1 Striker Low sweep and R-2 Lancer Spear sweep | `SFX/SFX_Telegraph` | `low_sweep_scrape` (01–02) | Pitch 0.98–1.02; vol 0.90–1.00 | Partial 3D, 0.4; play 2D if the boss is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/low_sweep_scrape_02.wav` | `OnEnemyAttackStarted` (startup frame 0) with `telegraphColor` = red, for Boss #1 Low spinning sweep (Kaede and the other Duelists share this move; 0.70 s startup). Layer with `telegraph_red`; fade out over 30 ms if interrupted by stagger or break **(assumption: fade)**. Optional reuse on the same event for R-1 Striker Low sweep and R-2 Lancer Spear sweep | `SFX/SFX_Telegraph` | `low_sweep_scrape` (01–02) | Pitch 0.98–1.02; vol 0.90–1.00 | Partial 3D, 0.4; play 2D if the boss is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/player_guard_01.wav` | Player-side `OnParryResolved` with `result = Guard`: the player blocks an enemy's white attack. 0.03 s guard hit-stop. Default guard sound; set 3 `guard_block` is the fallback. Play only one guard sound per contact. No music ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Parry` | `player_guard` (01–03) | Pitch 0.97–1.03; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/player_guard_02.wav` | Player-side `OnParryResolved` with `result = Guard`: the player blocks an enemy's white attack. 0.03 s guard hit-stop. Default guard sound; set 3 `guard_block` is the fallback. Play only one guard sound per contact. No music ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Parry` | `player_guard` (01–03) | Pitch 0.97–1.03; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/player_guard_03.wav` | Player-side `OnParryResolved` with `result = Guard`: the player blocks an enemy's white attack. 0.03 s guard hit-stop. Default guard sound; set 3 `guard_block` is the fallback. Play only one guard sound per contact. No music ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Parry` | `player_guard` (01–03) | Pitch 0.97–1.03; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/player_posture_break_01.wav` | Player enters `PostureBroken` when player posture reaches maximum; 0.12 s hit-stop, 1.2 s stagger. Play in addition to the causing contact sound, reducing that contact sound by 3–4 dB **(assumption)**. Replaces the temporary set 2 `posture_break` reuse | `SFX/SFX_Combat` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/striker_swing_01.wav` | `OnEnemyAttackActive` (first active frame), R-1 Striker (`r1_striker`), Slash 1, Slash 2 or Low sweep **(assumption: reuse for Low sweep)** | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `striker_swing` (01–02) | Pitch 0.95–1.05; vol 0.85–1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/striker_swing_02.wav` | `OnEnemyAttackActive` (first active frame), R-1 Striker (`r1_striker`), Slash 1, Slash 2 or Low sweep **(assumption: reuse for Low sweep)** | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `striker_swing` (01–02) | Pitch 0.95–1.05; vol 0.85–1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/striker_swing_03.wav` | `OnEnemyAttackActive` (first active frame), R-1 Striker (`r1_striker`), Delayed cut | `SFX/SFX_Enemy/SFX_Enemy_Robot` | Fixed | Pitch 0.95–1.05; vol 0.85–1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/striker_hit_01.wav` | Player-side `OnParryResolved` with `result = Hit` and `attacker` = R-1 Striker, for Slash 1, Slash 2 or Low sweep. Play instead of `player_damage`. 0.05 s hit-stop **(assumption: identification of the move)** | `SFX/SFX_Combat` | `striker_hit` (01–02) | Pitch 0.96–1.04; vol 0.92–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/striker_hit_02.wav` | Player-side `OnParryResolved` with `result = Hit` and `attacker` = R-1 Striker, for Slash 1, Slash 2 or Low sweep. Play instead of `player_damage`. 0.05 s hit-stop **(assumption: identification of the move)** | `SFX/SFX_Combat` | `striker_hit` (01–02) | Pitch 0.96–1.04; vol 0.92–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/striker_hit_03.wav` | Player-side `OnParryResolved` with `result = Hit` and `attacker` = R-1 Striker, for Delayed cut. Play instead of `player_damage`. 0.05 s hit-stop **(assumption: identification of the move)** | `SFX/SFX_Combat` | Fixed | Pitch 0.96–1.04; vol 0.92–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/lancer_cloak_in_01.wav` | `OnEnemyCloakChanged` = cloaking, second Lancer in S3 (`r2_lancer`); enters `Cloaked` | `SFX/SFX_Enemy/SFX_Enemy_Robot` | Fixed | Pitch 1.00; vol 1.00 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/lancer_cloak_out_01.wav` | `OnEnemyCloakChanged(enemyId, Revealing)` on frame 0 of the Lancer's 24f (0.40 s) Reveal state. This is at least 0.40 s before `OnEnemyAttackStarted`, or longer if the Lancer waits for an attack token. Do not play cloak-out on `OnEnemyAttackStarted`. Play once per reveal | `SFX/SFX_Enemy/SFX_Enemy_Robot` | Fixed | Pitch 1.00; vol 1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/lancer_cloak_out_02.wav` | Lancer is revealed immediately by a player hit (`Cloaked` → `Flinch`); trigger on `OnEnemyCloakChanged` when the reveal was forced **(assumption)** | `SFX/SFX_Enemy/SFX_Enemy_Robot` | Fixed | Pitch 0.98–1.02; vol 1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/lancer_cloaked_shimmer_loop.wav` | Start on `OnEnemyCloakChanged` = cloaking; one dedicated looping source while `Cloaked` (up to 3.0 s). Stop on leaving `Cloaked`, enemy shutdown, `OnSquadReset`, player death or scene unload; 50 ms fade | `SFX/SFX_Enemy/SFX_Enemy_Robot` | Loop, fixed | Pitch 1.00; vol 1.00 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/gunner_laser_charge_01.wav` | `OnEnemyAttackStarted` (startup frame 0) from R-3 Gunner (`r3_gunner`), `attackId` = Aimed shot (60f / 1.00 s); layer with the telegraph selected by `telegraphColor` (white for these shots). Stop on `OnEnemyAttackActive`, Flinch, Broken, Shutdown or `OnSquadReset` | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00 (changing pitch changes the duration); vol 1.00 | Partial 3D, 0.5; play 2D if the Gunner is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/gunner_laser_charge_02.wav` | `OnEnemyAttackStarted` (startup frame 0) from R-3 Gunner (`r3_gunner`), `attackId` = Twin shot 1 (48f / 0.80 s); layer with the telegraph selected by `telegraphColor` (white for these shots). Stop on `OnEnemyAttackActive`, Flinch, Broken, Shutdown or `OnSquadReset` | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00 (changing pitch changes the duration); vol 1.00 | Partial 3D, 0.5; play 2D if the Gunner is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/gunner_laser_charge_03.wav` | `OnEnemyAttackStarted` (startup frame 0) from R-3 Gunner (`r3_gunner`), `attackId` = Twin shot 2 (35f / 0.583 s); layer with the telegraph selected by `telegraphColor` (white for these shots). Stop on `OnEnemyAttackActive`, Flinch, Broken, Shutdown or `OnSquadReset` | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00 (changing pitch changes the duration); vol 1.00 | Partial 3D, 0.5; play 2D if the Gunner is off-screen |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/gunner_laser_shot_01.wav` | `OnEnemyAttackActive` (first active frame), R-3 Gunner Aimed shot, Twin shot 1 or Twin shot 2. This is the firing frame, the same frame as `OnProjectileFired`; play the shot only from `OnEnemyAttackActive`. Do not play a laser shot for Carbine shove. Contact with the player still uses only `OnParryResolved` | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `gunner_laser_shot` (01–02) | Pitch 0.97–1.03; vol 0.90–1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set4/gunner_laser_shot_02.wav` | `OnEnemyAttackActive` (first active frame), R-3 Gunner Aimed shot, Twin shot 1 or Twin shot 2. This is the firing frame, the same frame as `OnProjectileFired`; play the shot only from `OnEnemyAttackActive`. Do not play a laser shot for Carbine shove. Contact with the player still uses only `OnParryResolved` | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `gunner_laser_shot` (01–02) | Pitch 0.97–1.03; vol 0.90–1.00 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set5/enemy_block_01.wav` | `OnPlayerAttackResolved` with `result = Blocked`: any boss or enemy blocks the player's attack, including a Bulwark shield. Play only this contact sound; no ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Miss` | `enemy_block` (01–03) | Pitch 0.97–1.03; vol 0.90–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set5/enemy_block_02.wav` | `OnPlayerAttackResolved` with `result = Blocked`: any boss or enemy blocks the player's attack, including a Bulwark shield. Play only this contact sound; no ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Miss` | `enemy_block` (01–03) | Pitch 0.97–1.03; vol 0.90–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set5/enemy_block_03.wav` | `OnPlayerAttackResolved` with `result = Blocked`: any boss or enemy blocks the player's attack, including a Bulwark shield. Play only this contact sound; no ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Miss` | `enemy_block` (01–03) | Pitch 0.97–1.03; vol 0.90–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set5/enemy_armored_hit_01.wav` | `OnPlayerAttackResolved` with `result = Armored`: the player's attack connects with an armored boss or enemy, such as Boss #1 during its 1.0 s post-break or post-transition armor. Play only this contact sound; no ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Miss` | `enemy_armored_hit` (01–02) | Pitch 0.97–1.03; vol 0.90–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set5/enemy_armored_hit_02.wav` | `OnPlayerAttackResolved` with `result = Armored`: the player's attack connects with an armored boss or enemy, such as Boss #1 during its 1.0 s post-break or post-transition armor. Play only this contact sound; no ducking **(assumption: ducking)** | `SFX/SFX_Combat/SFX_Miss` | `enemy_armored_hit` (01–02) | Pitch 0.97–1.03; vol 0.90–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_01.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G1 Lian on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_02.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G2 Rhea on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_03.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G3 Astra on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_04.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G4 Noa on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_05.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G5 Kaede on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_06.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G6 Iris on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_07.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G7 Vela on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_hover_08.wav` | `OnSelectionHover(girlId)` **(proposed)**, when pointer or controller focus moves to G8 Mireille on the opening selection screen. Plays instead of `ui_hover`; limit to one hover sound per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/select_confirm_01.wav` | `OnGirlSelected(girlId)` **(proposed)**, when the player confirms the chosen woman and the lineup is rolled (GDD §6.2, §7.2). Plays instead of `ui_confirm` | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/capture_drone_hover_loop.wav` | `OnCaptureDroneHover` **(proposed)**, kidnapping Timeline signal as the capture drone approaches. Fade in over 0.4–0.6 s on a dedicated AudioSource; crossfade to `capture_drone_flyoff_01` over 80 ms on `OnCaptureDroneDepart`. Stop when the kidnapping ends or is skipped **(assumption: fades)** | `SFX/SFX_World` | Loop, fixed | Pitch 1.00; vol 0.85 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/capture_drone_tractor_01.wav` | `OnCaptureDroneGrab` **(proposed)**, kidnapping Timeline signal when the capture drone closes around the chosen girl (GDD §6.2, §7.4). Layer over the hover loop | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 0.90 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/capture_impact_01.wav` | `OnCaptureLocked` **(proposed)**, kidnapping Timeline signal when the capture locks; suggested at the end of the 1.2 s tractor sound **(assumption: timing)**. SFX only; do not add music for this cue | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 0.90 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/capture_drone_flyoff_01.wav` | `OnCaptureDroneDepart` **(proposed)**, kidnapping Timeline signal when the drone takes the chosen girl away. Cut off with a 20 ms fade on the smash cut if it comes earlier **(assumption)** | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 0.90 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/printer_ui_open_01.wav` | `OnPrinterOpened(printerId)` **(proposed)**, when the printer UI opens | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/printer_ui_close_01.wav` | `OnPrinterClosed(printerId)` **(proposed)**, when the printer UI closes. Plays instead of `ui_back` | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/printer_purchase_01.wav` | `OnPrinterPurchaseAccepted(upgradeId)` **(proposed)**, when a print request succeeds and scrap is deducted. Plays instead of `ui_confirm`; may overlap the quieter `printer_print_01` | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/printer_print_01.wav` | `OnPrinterStarted(upgradeId)` **(proposed)**, at the start of the 2 s printing animation (GDD §10.3). Stop with a 30–50 ms fade if the player skips the animation, closes the printer or leaves the scene **(assumption: fades)** | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/printer_complete_01.wav` | `OnPrinterCompleted(upgradeId)` **(proposed)**, once when printing finishes or is skipped and the applied stat change is shown. Play instead of `ui_confirm` | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/pause_in_01.wav` | `OnPauseChanged(paused)` **(proposed)**, with `paused = true`, together with the pause mixer snapshot. UI audio remains audible while paused | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/pause_out_01.wav` | `OnPauseChanged(paused)` **(proposed)**, with `paused = false`, together with restoring the unpaused mixer snapshot | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/ending_ceramic_crack_01.wav` | `OnEndingMaskSlip` **(proposed)**, ending Timeline signal on the mask slip (GDD §6.2, beat 8). Fills the ceramic-crack gap at 0:48.867 (D5.1) in the trailer cue sheet. Fade out on the cut to black | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/ending_red_shift_01.wav` | `OnEndingRedShift` **(proposed)**, ending Timeline signal when the lights turn red (GDD §6.2, beat 8). Fade out on the cut to black | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_walk_01.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator walk clip. Suggested use while circling **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_walk` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_walk_02.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator walk clip. Suggested use while circling **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_walk` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_walk_03.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator walk clip. Suggested use while circling **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_walk` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_walk_04.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator walk clip. Suggested use while circling **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_walk` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_run_01.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator run clip. Suggested use while approaching **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_run` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_run_02.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator run clip. Suggested use while approaching **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_run` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_run_03.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator run clip. Suggested use while approaching **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_run` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set6/infiltrator_run_04.wav` | `Anim_InfiltratorFootLeft` / `Anim_InfiltratorFootRight` **(proposed)**, at each foot contact in the R-2 Lancer (`r2_lancer`) infiltrator run clip. Suggested use while approaching **(assumption: movement-state split)**. Suppress when cloaked or outside audible range **(assumption)** | `SFX/SFX_Movement` | `infiltrator_run` (01–04) | Pitch 0.96–1.04; vol 0.80–0.95 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/astra_bolt_launch_01.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Energy bolt volley, bolt 1. Fire only once; do not duplicate on `OnProjectileFired` | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 3D, 0.7; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/astra_bolt_launch_02.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Energy bolt volley, bolt 2. Fire only once; do not duplicate on `OnProjectileFired` | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 3D, 0.7; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/astra_bolt_launch_03.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Energy bolt volley, bolt 3. Fire only once; do not duplicate on `OnProjectileFired` | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 3D, 0.7; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/astra_lance_tell_01.wav` | `OnEnemyAttackStarted` (startup frame 0), Sector 3 Conductor Energy lance, `telegraphColor` = white; layer with set 3 `telegraph_white_long_01`. Fade out over 30–50 ms if interrupted by stagger, break, death or reset. | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00; vol 0.80 | 3D, 0.7; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/astra_lance_launch_01.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Energy lance launch. Do not duplicate on `OnProjectileFired` | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 3D, 0.7; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/astra_pull_suction_01.wav` | `OnEnemyAttackStarted` (startup frame 0), Sector 3 Conductor Pull wave, `telegraphColor` = red; layer with set 3 `telegraph_red`. Fade out over 30–50 ms if interrupted by stagger, break, death or reset. | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00; vol 0.90 | Partial 3D, 0.5; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/astra_pull_release_01.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Pull wave | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 3D, 0.7; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_core_absorb_01.wav` | `OnTitanCoreAbsorbed` **(proposed)**, P1→P2. Start at the beginning of the transfer if the event marks that point; otherwise place the clip on the growth Timeline so its 0.82 s lock matches the gauntlet appearing **(assumption: internal timing)** | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_growth_01.wav` | `OnTitanGrowthStarted` **(proposed)**, growth to phase 2; 2.40 s scale change. Stop on `OnTitanGrowthEnded` if still playing | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_growth_02.wav` | `OnTitanGrowthStarted` **(proposed)**, growth to phase 3; 2.40 s scale change. Stop on `OnTitanGrowthEnded` if still playing | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_growth_settle_01.wav` | `OnTitanGrowthEnded` **(proposed)**, both growth transitions | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.85 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_sweep_tell_01.wav` | `OnEnemyAttackStarted` (startup frame 0), Sector 3 Conductor Giant palm sweep, `telegraphColor` = red; layer with set 3 `telegraph_red`. Fade out over 30–50 ms if interrupted by stagger, break, death or reset. | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00; vol 0.85 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_stomp_tell_01.wav` | `OnEnemyAttackStarted` (startup frame 0), Sector 3 Conductor Giant stomp, `telegraphColor` = red; layer with set 3 `telegraph_red`. Fade out over 30–50 ms if interrupted by stagger, break, death or reset. | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00; vol 0.85 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_palm_sweep_01.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Giant palm sweep | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_stomp_01.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Giant stomp; play at the landing point | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_flick_launch_01.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Finger flick shockwave | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | Partial 3D, 0.4; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_shockwave_travel_loop.wav` | `OnEnemyAttackActive` (first active frame), Sector 3 Conductor Finger flick shockwave. One dedicated source following the nearest point of the expanding ring; fade out over 50 ms when it reaches the rim (up to 1.50 s), or on break or reset. Optional cosmetic reuse after Giant stomp at vol 0.35 for 0.40 s; the specified stomp has no traveling damage wave **(assumption: optional reuse)** | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Loop, fixed | Pitch 1.00; vol 0.75 | Partial 3D, 0.6; max distance 55 m |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_shockwave_impact_01.wav` | `OnParryResolved` with `Hit`, Sector 3 Conductor Finger flick shockwave; replaces `player_damage`. | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_punch_windup_01.wav` | `OnEnemyAttackStarted` (startup frame 0), Sector 3 Conductor Giant punch or either strike of Double giant punch. 1.20 s. Do not also trigger on the simultaneous `OnGiantPunchWindupStarted` **(proposed)**. Fade out over 30–50 ms if interrupted by stagger, break, death or reset. | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_punch_slowmo_01.wav` | `OnGiantPunchSlowMoStarted` **(proposed)**, each giant-punch strike; real time at pitch 1. Fade out over 20 ms on `OnParryResolved`, or at the end of the 0.60 s window (0.90 s with assist) | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.90 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_spectacle_parry_01.wav` | `OnParryResolved` with `Perfect`, Sector 3 Conductor Giant punch or Double giant punch; replaces `perfect_parry`. Real time, unmuffled, pitch 1.00. If the first strike's tail overlaps the second strike, fade the old tail over 100 ms when the second strike resolves **(assumption)** | `SFX/SFX_Combat/SFX_Parry` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/titan_punch_hit_01.wav` | `OnParryResolved` with `Hit`, Sector 3 Conductor Giant punch or Double giant punch; replaces `player_damage`. Real time and unmuffled | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/energy_ring_warning_01.wav` | `OnEnergyRingWarning(ringId)` **(proposed)**, Sector 3 traversal energy ring, start of its 1.2 s warning. Stop if the cycle is disabled | `SFX/SFX_Telegraph` | Fixed | Pitch 1.00; vol 0.85 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/energy_ring_spawn_01.wav` | `OnEnergyRingActivated(ringId)` **(proposed)**, Sector 3 traversal energy ring, start of its 0.8 s active phase | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 0.90 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/energy_ring_active_loop.wav` | `OnEnergyRingActivated(ringId)` **(proposed)**, Sector 3 traversal energy ring; dedicated source. Stop with a 50 ms fade on `OnEnergyRingDeactivated(ringId)` **(proposed)** after 0.8 s, or when the hazard is disabled | `SFX/SFX_World` | Loop, fixed | Pitch 1.00; vol 0.75 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/energy_ring_passby_01.wav` | `OnEnergyRingPassBy(ringId)` **(proposed)**, when the player passes near an active traversal ring or jumps over the Finger flick shockwave; once per ring or wave. No damage is implied | `SFX/SFX_World` | `energy_ring_passby` (01–02) | Pitch 0.97–1.03; vol 0.85 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set7/energy_ring_passby_02.wav` | `OnEnergyRingPassBy(ringId)` **(proposed)**, when the player passes near an active traversal ring or jumps over the Finger flick shockwave; once per ring or wave. No damage is implied | `SFX/SFX_World` | `energy_ring_passby` (01–02) | Pitch 0.97–1.03; vol 0.85 | 3D, 0.8 |

Notes on shared pools:
- Set 6: GDD v0.5.5 does not define named events for the opening selection screen, kidnapping Timeline, printer, pause or ending. Their event names are marked **(proposed)**; the kidnapping and ending sounds can instead be placed directly on Timeline audio tracks. Stop all set 6 cinematic and printing sounds if the corresponding Timeline or scene is skipped, closed or unloaded, except for the completion sound when skipping printing.
- Play **one** primary impact per target contact. For a clean hit on a robot, the `robot_enemy_hit` pool already contains the katana impact and bass; do not also play `katana_hit`. Use `katana_hit` for bosses and any non-robot target.
- Contact sounds: on each `OnParryResolved`, play exactly one contact sound. `Guard` → set 4 `player_guard`, or set 3 `guard_block` only if `player_guard` is unavailable; `Hit` from R-1 Striker → `striker_hit`; `Hit` from any other attacker → `player_damage`; `Perfect` and `Normal` keep their parry pools. A Striker swing is a separate, quieter movement sound on `OnEnemyAttackActive`. Set 4 `striker_hit` is the sound of a Striker hitting the player; when the player hits a Striker, use `robot_enemy_hit`.
- Heavy attacks have no dedicated clip in the delivered sets. Temporarily use `katana_hit_02` for heavy boss hits, or `robot_enemy_hit_03` for heavy robot hits, at pitch 0.94–0.97 and volume 1.0 **(assumption)**.
- The Boss #1 posture sequence in GDD v0.5: four perfect parries in the specified blade-combo sequence break a fresh boss. The third causes a 1.5 s stagger; the fourth causes the break. Trigger sounds from `OnBossStaggered` and `OnBossBroken`, never from a hard-coded parry count. If one parry fills posture, play the parry and the break, not the stagger.

### Sector 3 Astra and Titan: reused sounds

All entries below apply to Astra and to Iris and Vela when they are the Sector 3 Conductor. Boss audio uses `OnEnemyAttackStarted(bossId, attackId, telegraphColor)` and `OnEnemyAttackActive(bossId, attackId)`. These specific rules override the general contact sounds for this boss only. Stop set 7 sounds on `OnEncounterReset`, player death or scene unload.

| Existing sound | Sector 3 use |
| --- | --- |
| Set 3 `telegraph_white_01–02` | `OnEnemyAttackStarted` with white `telegraphColor`, once for each Energy bolt. Optional quieter repeat on `OnTelegraphFlash`, 0.20 s before arrival. Giant punch: play at `OnGiantPunchSlowMoStarted` **(proposed)**, with the white flash at the end of the wind-up, instead of at wind-up start **(assumption)** |
| Set 3 `telegraph_white_long_01` | `OnEnemyAttackStarted`, white Energy lance |
| Set 3 `telegraph_red_01–02` | `OnEnemyAttackStarted` with red `telegraphColor`: Pull wave, Giant palm sweep, Giant stomp and Finger flick shockwave. Play giant warnings in 2D |
| Set 3 `perfect_parry_01–04`; set 1 `parry_clang_01–04`; set 4 `player_guard_01–03` | `OnParryResolved` Perfect, Normal and Guard for bolts and lances; set 3 `guard_block` remains the guard fallback. Giant-punch Perfect uses `titan_spectacle_parry_01` |
| Set 3 `player_damage_01–03` | `OnParryResolved` with Hit for bolt, lance and Pull wave. For Giant palm sweep or Giant stomp, use the same pool layered 6 dB below the giant movement or stomp, which already plays on `OnEnemyAttackActive` **(assumption)** |
| Set 1 `katana_hit`; set 5 `enemy_block` and `enemy_armored_hit` | `OnPlayerAttackResolved` Hit, Blocked and Armored against the boss |
| Set 2 `posture_break_01–02`; set 3 `boss_stagger_01` | `OnBossBroken` and `OnBossStaggered` |
| Set 2 `land_heavy_01–02`; set 3 `deathblow_prompt_01` | `OnTitanGauntletLanded` **(proposed)**, 0.50 s after a Titan break; play `deathblow_prompt_01` immediately afterward. Phase 1 keeps its normal prompt timing |
| Set 2 `deathblow_finisher_01–02` | `OnDeathblowImpact` at 0.40 s: 01 for non-final, 02 for final core crack |
| Set 3 `nameplate_slam_01` | `OnBossNameplate`, first intro at 3.20 s under the proposed 150 BPM timing; retry at the start |
| Set 3 `boss_shutdown_01` | `OnBossShutdown`, start of the final 1.2 s shrink |
| Set 2 `scrap_pickup_01–03` | `OnBossRewardsGranted`, once for the reward |
| Set 3 `phase_transition_stinger_01` | Not reused: its 2.667 s duration and 180 BPM timing do not match the Sector 3 growth transition |

**Set 7 import settings:** Decompress On Load; force mono files to mono and keep `titan_growth_01–02`, `titan_punch_windup_01`, `titan_punch_slowmo_01` and `titan_spectacle_parry_01` stereo. Use PCM or Vorbis 70–80% for those cinematic sounds and ADPCM or Vorbis 70% for the rest. Preload with the Sector 3 encounter; preload energy-ring clips with Sector 3 traversal. Only `titan_shockwave_travel_loop` and `energy_ring_active_loop` loop.

<!-- set8:start -->
### Set 8: Sector 2 brawler (Rhea)

Intended location: `Assets/_Game/Audio/sfx/2027-01-01-set8/`. These 42 files are per-boss overrides for Rhea only. Import as 48 kHz mono, ADPCM (PCM optional for loops and main impacts), Decompress On Load, Normalize off. Recommended tempo: 160 BPM; see the set 8 README.

| File path | Game event or animation frame | Mixer group | Randomization pool | Pitch / volume | Spatial blend |
| --- | --- | --- | --- | --- | --- |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_hydraulic_hiss_01.wav` | OnEnemyAttackStarted(enemyId, attackId, telegraphColor), Piston jab, hook, Piston uppercut and Overdrive flurry 1 and 4; along with the primary telegraph | `SFX/SFX_Enemy/SFX_Enemy_Boss` | `sfx_boss_brawler_hydraulic_hiss` (01–02) | Pitch 0.96-1.04; vol 0.70-0.85 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_hydraulic_hiss_02.wav` | OnEnemyAttackStarted(enemyId, attackId, telegraphColor), Piston jab, hook, Piston uppercut and Overdrive flurry 1 and 4; along with the primary telegraph | `SFX/SFX_Enemy/SFX_Enemy_Boss` | `sfx_boss_brawler_hydraulic_hiss` (01–02) | Pitch 0.96-1.04; vol 0.70-0.85 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_flurry_hiss_01.wav` | OnEnemyAttackStarted(enemyId, attackId, telegraphColor), Overdrive flurry 2 and 3; along with telegraph_white | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 0.96-1.04; vol 0.70-0.85 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_vent_pressure_01.wav` | OnEnemyAttackStarted(enemyId, attackId, telegraphColor), Vent burst; along with telegraph_red | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.70-0.85 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_jab_swing_01.wav` | OnEnemyAttackActive(enemyId, attackId), Piston jab | `SFX/SFX_Combat/SFX_Miss` | `sfx_boss_brawler_jab_swing` (01–02) | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_jab_swing_02.wav` | OnEnemyAttackActive(enemyId, attackId), Piston jab | `SFX/SFX_Combat/SFX_Miss` | `sfx_boss_brawler_jab_swing` (01–02) | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_hook_swing_01.wav` | OnEnemyAttackActive(enemyId, attackId), Hook | `SFX/SFX_Combat/SFX_Miss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_uppercut_swing_01.wav` | OnEnemyAttackActive(enemyId, attackId), Piston uppercut | `SFX/SFX_Combat/SFX_Miss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_flurry_swing_01.wav` | OnEnemyAttackActive(enemyId, attackId), Overdrive flurry 1-3 | `SFX/SFX_Combat/SFX_Miss` | `sfx_boss_brawler_flurry_swing` (01–02) | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_flurry_swing_02.wav` | OnEnemyAttackActive(enemyId, attackId), Overdrive flurry 1-3 | `SFX/SFX_Combat/SFX_Miss` | `sfx_boss_brawler_flurry_swing` (01–02) | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_flurry_finish_swing_01.wav` | OnEnemyAttackActive(enemyId, attackId), Overdrive flurry 4 | `SFX/SFX_Combat/SFX_Miss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_punch_hit_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Piston jab; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | `sfx_boss_brawler_punch_hit` (01–02) | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_punch_hit_02.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Piston jab; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | `sfx_boss_brawler_punch_hit` (01–02) | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_hook_hit_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Hook; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | `sfx_boss_brawler_hook_hit` (01–02) | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_hook_hit_02.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Hook; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | `sfx_boss_brawler_hook_hit` (01–02) | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_heavy_punch_hit_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Piston uppercut or Overdrive flurry 4; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | Fixed | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_flurry_hit_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Overdrive flurry 1-3; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | `sfx_boss_brawler_flurry_hit` (01–02) | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_flurry_hit_02.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Overdrive flurry 1-3; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | `sfx_boss_brawler_flurry_hit` (01–02) | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_ground_slam_01.wav` | OnEnemyAttackActive(enemyId, attackId), Ground slam; plays once whether or not the player is hit | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_ground_slam_hit_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Ground slam, inner circle or shockwave; replaces player_damage; only once per slam | `SFX/SFX_Combat/SFX_Hit` | Fixed | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_grab_reach_01.wav` | OnEnemyAttackActive(enemyId, attackId), Grab and toss | `SFX/SFX_Combat/SFX_Miss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_grab_capture_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Grab and toss; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | Fixed | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_grab_toss_01.wav` | OnBossGrabChanged(bossId, playerId, state) (proposed), state Captured | `SFX/SFX_Combat/SFX_Miss` | Fixed | Pitch 1.00; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_grab_release_01.wav` | OnBossGrabChanged(bossId, playerId, state) (proposed), state Released; normal release and early release | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_ram_windup_01.wav` | OnEnemyAttackStarted(enemyId, attackId, telegraphColor), Charging shoulder ram; along with telegraph_red | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.70-0.85 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_ram_charge_01.wav` | OnEnemyAttackActive(enemyId, attackId), Charging shoulder ram | `SFX/SFX_Combat/SFX_Miss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_ram_hit_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Charging shoulder ram; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | Fixed | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_ram_brake_01.wav` | OnBossRamStopped(bossId) (proposed), when Charging shoulder ram enters Recovery | `SFX/SFX_Combat/SFX_Miss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_vent_burst_01.wav` | OnEnemyAttackActive(enemyId, attackId), Vent burst; plays whether or not the player is hit | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 0.96-1.04; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_vent_burst_hit_01.wav` | OnParryResolved(result, attacker, defender, attackId) with result Hit, Vent burst; replaces player_damage | `SFX/SFX_Combat/SFX_Hit` | Fixed | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.35 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_armor_engage_01.wav` | OnBossRecovered(armor duration); also OnPhaseChanged(new phase) for the 1.0 s Phase 2 armor | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.80 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_overdrive_start_01.wav` | OnPhaseChanged(new phase), at 3.00 s after the non-final deathblow started | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 0.96-1.04; vol 0.80 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_overdrive_loop.wav` | OnPhaseChanged(new phase); loop until OnBossShutdown, OnEncounterReset or player death. Loop on a dedicated source | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.70 | Partial 3D, 0.6 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_phase_core_vent_01.wav` | OnPhaseTransitionStarted(upcoming phase), non-final deathblow only; in addition to the reused phase_transition_stinger | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.80 | Partial 3D, 0.25 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_intro_furnace_01.wav` | OnBossIntroStarted(girl id, isRetry), isRetry false | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.85-1.00 | Partial 3D, 0.25 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_intro_retry_ignite_01.wav` | OnBossIntroStarted(girl id, isRetry), isRetry true | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.85-1.00 | Partial 3D, 0.25 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_intro_gauntlet_clash_01.wav` | Anim_RheaGauntletClash (proposed), contact frame in the intro fist-clash animation; 3.00-6.00 s on first intro | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 0.98-1.02; vol 0.90-1.00 | Partial 3D, 0.25 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_defeat_furnace_01.wav` | OnBossShutdown(girl id), at the start of the 2.5 s defeat Timeline; quiet layer under boss_shutdown_01 | `SFX/SFX_Enemy/SFX_Enemy_Boss` | Fixed | Pitch 1.00; vol 0.85-1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_world_brawler_steam_vent_warning_01.wav` | OnHazardStateChanged(hazardId, state, cycle index) (proposed), hazardId FD2, state Warning; once for both vents | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 0.85-1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_world_brawler_steam_vent_loop.wav` | OnHazardStateChanged(hazardId, state, cycle index) (proposed), hazardId FD2, state Active; stop on Idle or Disabled. Loop on a dedicated source | `SFX/SFX_World` | Fixed | Pitch 1.00; vol 0.70 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_footstep_01.wav` | Anim_FootstepLeft / Anim_FootstepRight (proposed), foot contact in Rhea's walk and run animations | `SFX/SFX_Movement` | `sfx_boss_brawler_footstep` (01–02) | Pitch 0.96-1.04; vol 0.75-0.90 | 3D, 1 |
| `Assets/_Game/Audio/sfx/2027-01-01-set8/sfx_boss_brawler_footstep_02.wav` | Anim_FootstepLeft / Anim_FootstepRight (proposed), foot contact in Rhea's walk and run animations | `SFX/SFX_Movement` | `sfx_boss_brawler_footstep` (01–02) | Pitch 0.96-1.04; vol 0.75-0.90 | 3D, 1 |

Set 8 reused clips for Rhea:

| Existing clips | Use for Rhea |
| --- | --- |
| Set 3 telegraph_white_01–02 | OnEnemyAttackStarted, white: Piston jab, Hook, Overdrive flurry 1–3 |
| Set 3 telegraph_white_long_01 | OnEnemyAttackStarted, white delayed attacks: Piston uppercut and Overdrive flurry 4 |
| Set 3 telegraph_red_01–02 | OnEnemyAttackStarted, red: Ground slam, Grab and toss, Charging shoulder ram, Vent burst. Never ducked |
| Set 3 perfect_parry_01–04 | OnParryResolved, Perfect |
| Set 1 parry_clang_01–04 | OnParryResolved, Normal |
| Set 4 player_guard_01–03; fallback set 3 guard_block_01–03 | OnParryResolved, Guard |
| Set 4 player_posture_break_01 | Player posture breaks after a Rhea attack |
| Set 3 player_damage_01–03 | OnParryResolved, Hit, from an FD2 arena steam vent; fallback for Rhea contact |
| Set 1 katana_hit_01–04; katana_hit_02 for heavy | OnPlayerAttackResolved, Hit, when the player hits Rhea |
| Set 5 enemy_block_01–03 | OnPlayerAttackResolved, Blocked |
| Set 5 enemy_armored_hit_01–02 | OnPlayerAttackResolved, Armored |
| Set 3 boss_stagger_01 | OnBossStaggered |
| Set 2 posture_break_01–02; set 3 deathblow_prompt_01 | OnBossBroken; prompt 0.15–0.25 s after the break |
| Set 2 dash_01–02 | OnDeathblowStarted, forced-break approach dash |
| Set 2 deathblow_finisher_01 / deathblow_finisher_02 | OnDeathblowImpact at 0.40 s, non-final / final |
| Set 3 phase_transition_stinger_01 | Temporary use on OnDeathblowStarted, non-final, at pitch 1.00 and volume 0.55. It is 2.667 s long; the new furnace transition covers the rest of Rhea's 3.00 s |
| Set 3 nameplate_slam_01 | OnBossNameplate: 3.00 s on first intro, start of retry intro |
| Set 3 boss_shutdown_01 | OnBossShutdown; new defeat layer underneath |
| Set 2 scrap_pickup_01–03 | OnBossRewardsGranted, once |
| Foundry ambience and boss pre-fight drone | Foundry arena and boss gate |
| Set 6 select_hover_02 | Rhea's existing selection-screen hover; no change |

Set 8 playback notes:

- Rhea is a placeholder name. Every row applies only when the attacker or boss is Rhea (G2). Noa can share the mechanical attacks, but the furnace sounds are Rhea's cosmetic presentation; keep these overrides in GirlData or equivalent per-boss data.
- The spec defines no literal attackId strings. Select moves by their BossMoveData identifiers. No attack may play twice from OnTelegraphStarted or OnHitboxChanged.
- Contact audio comes only from the player-side OnParryResolved: exactly one contact sound per contact. A miss plays only the movement sound from OnEnemyAttackActive. Ground slam and Vent burst are environmental events and play on OnEnemyAttackActive regardless of contact; if either also hits the player, reduce its contact sound by 3–4 dB.
- Neither the Rhea spec nor GDD §8.2 gives Rhea a kick attack, so no kick sound was made.
- Rhea's Phase 2 overdrive is her intensified state. Armor exists only for 1.0 s after a phase transition or a normal break timeout. OnPhaseChanged starts overdrive ignition, the overdrive loop and armor; reduce the armor sound by 6 dB in that simultaneous case.
- Fade interrupted tells, grabs, charge sounds and the phase-transition SFX over 20–40 ms. OnBossStaggered, OnBossBroken, player death and OnEncounterReset cancel active attack sounds. On OnBossGrabChanged Released, stop the toss sound; an interrupted grab releases early.
- Loops: whole file is periodic and is not faded at its edges. Fade in the overdrive loop over 0.15 s. Use one steam-vent loop source per arena vent, or one centered source; the spec emits one event for both vents. Stop vents on Idle or Disabled over 30–50 ms.
- Pause all gameplay audio with the pause menu. Hit-stop does not change SFX pitch. Reference hit-stops: 40 ms light, 70 ms heavy, 100 ms perfect parry, 60 ms normal parry, 120 ms posture break and deathblow.
- Intro skipping: fade out any remaining intro furnace or gauntlet sounds.
- All files are mono because they are positional gameplay sounds or short accents.
- Intended repository folder: Assets/_Game/Audio/sfx/2027-01-01-set8/. Import: ADPCM, Decompress On Load, Force to Mono, Normalize off; PCM is an option for the loops and main impacts.
<!-- set8:end -->

## 5. Hit-stop, trigger rules and voices

### Hit-stop from GDD v0.5 §4.1

| Event | Hit-stop (real time, excluding pause) |
| --- | --- |
| Light hit, including aerial light and dash strike | 40 ms |
| Heavy hit, including plunge | 70 ms |
| Perfect parry | 100 ms |
| Normal parry | 60 ms |
| Guard | 30 ms |
| Player takes a hit | 50 ms |
| Player or enemy posture break | 120 ms |
| Deathblow impact | 120 ms |
| Whiff | 0 ms |

Overlapping hit-stops use the longest remaining duration; they do not add together. These values replace the longer suggestions in the earlier prototype README and the provisional suggestion in the set-2 README. Play the sound at normal pitch when hit-stop begins and let its tail continue after hit-stop ends. Do not pause SFX or change their pitch because `Time.timeScale` is 0 during hit-stop or 0.20 during slow-mo.

### Trigger rules

1. **Start of swing:** when `AttackPhase` enters Startup or Active, play no hit or whiff sound. Create a separate record for each swing with `hitRegistered = false`.
2. **Confirmed player attack:** on `OnPlayerAttackResolved(result: Hit|Blocked|Armored, target, attackId)`, which fires once per player hit that connects with a boss or enemy, mark that swing as connected and play the contact sound from the result table below. Emit this event from `KatanaCombatController.TryHit()` after resolving the contact; audio no longer plays contact sounds directly from `TryHit()` or `OnEnemyDamaged`. `LastCombatEvent` is only a debug string. A normal contact plays its sound, hit-stop and ducking on the same gameplay frame.
3. **Multiple targets:** mark every target contact on the swing. Play one primary impact for the first confirmed target in a swing **(assumption)**. For an area plunge, allow at most one additional lighter impact within 30 ms, reduced by 6 dB, and do not add a second duck.
4. **Blocked or armored attack:** for `OnPlayerAttackResolved` result `Blocked`, play set 5 `enemy_block` only; for `Armored`, play set 5 `enemy_armored_hit` only. Do not layer a clean hit, play a whiff, or trigger hit ducking **(assumption: ducking)**. Reset combo pitch escalation **(assumption)**.
5. **Whiff:** when Active ends, after processing any hit on that final active frame, play one whiff only if no `OnPlayerAttackResolved` result (`Hit`, `Blocked` or `Armored`) was registered. Then enter Recovery.
6. Play at most one whiff per swing. Evaluate each combo hit and each aerial light separately.
7. **Plunge:** active until landing. Resolve the landing shockwave and landing sound together; if the plunge hit an enemy, play the heavy hit and a reduced landing sound (−6 dB). If it hit nothing, play the landing sound and one whiff **(assumption)**.
8. **Interrupted swing:** if an attack is interrupted by player death or hit reaction before Active ends, clear the swing without playing a whiff **(assumption)**. Attacks cannot normally be cancelled into dash or parry until active frames end.
9. **Parry, guard and hits on the player:** hook these sounds only to the player-side `OnParryResolved(result, attacker, defender, attackId)` from `ParryResolver`, which fires once per contact. Pick the sound by `result`: `Perfect` plays `perfect_parry`, `Normal` plays `parry_clang`, `Guard` (the player blocks an enemy attack) plays set 4 `player_guard`, falling back to set 3 `guard_block`, and `Hit` plays `striker_hit` for an R-1 Striker and `player_damage` otherwise. Do not subscribe audio to boss or enemy parry events; `OnBossAttackResolved` and `OnEnemyHitResolved` are removed in GDD v0.5, and `OnBossParried` is an optional non-audio reaction hook. Migrate the prototype `PlayerVitals.AttackResolved` to the resolver. A dodge, jump or miss with no contact fires no contact event and plays no impact sound. The giant-punch spectacle parry resolves as `Perfect`.
10. **Same-frame break or destruction:** play the initial hit and the break or destruction together, with the initial hit reduced by 3–4 dB if they mask each other **(assumption)**. Limit simultaneous sub-heavy impacts as described below.
11. **Deathblow:** the cut, segment removal, 0.12 s hit-stop, camera shake and audio sting all fire on `OnDeathblowImpact` at 0.40 s (frame 24). Both fighters stay locked until the 0.90 s animation ends; ending the animation only releases the lock and must not apply the cut. Do not trigger the impact on `OnDeathblowStarted`; that event can start the dash sound for the forced-break approach dash (0.12 s, ending 1.0 m from the boss) and, for a non-final deathblow, the phase-transition stinger.
12. **Intro and phase timing (Boss #1, 180 BPM, one bar = 1.333 s):** first intro 5.33 s (4 bars), nameplate slam at 2.67 s on `OnBossNameplate`; retry intro 2.67 s (2 bars), skippable after 0.5 s. Non-final deathblow plus phase transition: 2.67 s (2 bars) from the start of the deathblow. `OnPhaseTransitionStarted` fires when the transition begins after the 0.90 s lock; `OnPhaseChanged` fires at the end, 2.67 s after the deathblow started, when Phase 2 and its 1.0 s armor begin.

Animation Events may trigger footsteps and other cosmetic sounds. Keep hit, whiff, parry and deathblow audio on the combat clock and gameplay events.

### Combat event mapping from GDD v0.5.3 §13

| `OnPlayerAttackResolved` result | Target | Audio |
| --- | --- | --- |
| `Hit` | Any squad robot, including Striker, Lancer and Gunner | `robot_enemy_hit`; temporary heavy hit: `robot_enemy_hit_03` |
| `Hit` | Boss or non-robot target | `katana_hit`; temporary heavy hit against a boss: `katana_hit_02` |
| `Blocked` | Any boss or enemy, including a shield | `enemy_block` |
| `Armored` | Any armored boss or enemy | `enemy_armored_hit` |
| No event and the swing ends without contact | — | `katana_whiff` |

Deathblows keep their dedicated sound on `OnDeathblowImpact` at 0.40 s. If a deathblow also emits `OnPlayerAttackResolved`, suppress the normal contact sound for that deathblow **(assumption)**. This event concerns the player's attacks only; attacks against the player remain on `OnParryResolved`.

| Enemy or boss event | When | Audio |
| --- | --- | --- |
| `OnEnemyAttackStarted(enemyId, attackId, telegraphColor)` | Startup frame 0 | Choose `telegraph_white` or `telegraph_red` from `telegraphColor`; white delayed attacks identified by `attackId` use `telegraph_white_long`. Same event starts `low_sweep_scrape` and the three `gunner_laser_charge` clips chosen by `attackId`. Lancer cloak-out does not play here |
| `OnEnemyAttackActive(enemyId, attackId)` | First active frame | `glaive_swing`, `striker_swing`, `gunner_laser_shot` for Gunner projectiles, and future Lancer, Gunner Carbine shove and other enemy swings |

Bosses emit the same two events, using the boss ID as the attacker ID. Emit each event once per hit in a combo or per shot in a twin shot, so every follow-up gets its own tell and swing; this follows the per-hit startup and active frames in the Sector 1 encounter spec. Do not also play these sounds from `OnTelegraphStarted`, `OnEnemyTelegraphStarted`, `OnHitboxChanged` or state polling. The optional 0.20 s pre-impact flash and the cloak-in, cloak loop and forced reveal still use their existing events. If an attack is interrupted before it becomes active, do not play its swing; fade its tell or charge.

### Current prototype hooks on claude-mode

`PrototypeAudio` (`Assets/_Game/Scripts/Audio/PrototypeAudio.cs`) already plays clips from `Resources/Audio/AudioClipBank`. At `claude-mode` 6c6ba110, Guard plays `playerBlockedHit` if assigned, otherwise set 3 `guardBlock`; `playerBlockedHit` must hold the renamed `player_guard` clips. Add `enemyBlock` and `enemyArmoredHit` pools for set 5 and subscribe to `OnPlayerAttackResolved`.

The prototype currently polls the Duelist, test dummies and squad robots for telegraphs, plays Gunner charges from those telegraphs, plays Striker swings when the robot state becomes `Attack`, and plays Lancer reveals and Gunner shots from robot state changes. Migrate these to `OnEnemyAttackStarted` and `OnEnemyAttackActive` and disable the old polling playback at the same time, to avoid duplicate sounds. Deathblow impact plays `deathblowStandard` or `deathblowFinal`; a non-final deathblow start plays `phaseTransitionStinger`; respawn plays `respawn`; checkpoint plays on start.

### AudioSource pooling and voice limits

- Create one persistent pool at scene load with **24 one-shot AudioSources**. Add **2 dedicated movement-loop sources**, **2 ambience sources** for crossfades, and dedicated music sources (two sides for transitions, enough for four sector stems each, plus **3 sting sources**). Suggested Unity settings: 32 real voices and 128 virtual voices.
- On reuse, reset clip, mixer output, volume, pitch, loop, spatial blend and parent. Place world sounds at the impact position rather than parenting them to an enemy that may be destroyed.
- Use a separate source per one-shot and vary that source's `pitch`. `PlayOneShot()` shares the source's pitch across overlapping clips, so avoid it for randomized pools.
- Proposed limits:

| Pool or group | Max simultaneous | Priority (lower = more important) |
| --- | --- | --- |
| Deathblow and posture break | 2 | 0–16 |
| Parry | 3 | 16 |
| Telegraphs | 3 | 16 |
| Katana and robot hits combined | 4 | 32 |
| Robot destruction | 2 | 48 |
| Whiffs, dash, sprint, landings | 4 combined; whiffs max 2 | 96 |
| Footsteps | 3 | 160 |
| Scrap pickups | 2 | 128 |
| UI | 2 reserved from the pool | 64 |

- Limit simultaneous bass-heavy impacts (hits, breaks, deathblows, destruction, heavy landings) to **3**. When exceeded, fade out the oldest low-end voice over 20–30 ms.
- When a pool is full, steal the oldest voice with the same or lower importance. Never steal a deathblow, parry or telegraph for a footstep. If nothing can be stolen, drop the new low-importance sound.
- Suppress an identical pool retriggered within 25 ms unless it is a parry or telegraph, and limit scrap-pickup sounds to one per 80 ms.
- Combo escalation from the prototype README is optional: raise hit pitch by up to 6% over consecutive hits and reset on a miss or after about 1.2 s. Keep the final pitch within 0.94–1.08 so the bass stays deep.
- On `OnEncounterReset`, player death and scene unload, stop boss and movement-loop audio and reset ducking. Return all one-shot sources to the pool.

## 6. Gaps: spec events with no dedicated sound

| Area | Missing sound |
| --- | --- |
| Boss #1 attacks | Dash-charge rush, leaping jump and heavy landing impact (glaive swings now exist in set 3). Player movement sounds could stand in temporarily. |
| Boss #1 states and cinematics | Intro gate close and glaive plant; recovery on `OnBossRecovered`; sheathing at frames 42–54. Nameplate slam now exists in set 3. Stagger, deathblow prompt, phase transition and defeat shutdown now exist in set 3. |
| Per-girl boss audio | Cosmetic audio in `GirlData` for Lian, Kaede, Mireille and other girls; loudspeaker taunt. Dialogue can remain subtitles only. |
| Player defense | Projectile reflection. Set 4 adds the player posture break and `player_guard` sounds. Separate perfect parries, guard, player damage, low-health loop and player death now exist in set 3; set 1 `parry_clang` files are the normal parry. |
| Player attacks | Dedicated heavy / Rising Cut and plunge impact in the six delivered sets; plunge shockwave; Iaido Draw. Set 5 covers enemy blocks and armored contacts. The earlier `hit_heavy_boss_01` prototype exists only locally in `Assets/_Game/Audio/` (prototype clips were not committed) and was not part of the delivered sets. |
| Robots | Detection and engagement; spawn warnings; Lancer attack swings and hits; Gunner Carbine shove swing (future swings fire on `OnEnemyAttackActive`); Gunner projectile impact on cover; Bulwark shield bash and shield break (Bulwark blocks use set 5 `enemy_block`); Captain buff; R-5 Drone combat sounds; R-2 Lancer infiltrator footsteps now exist in set 6; off-screen attack cue required by GDD §9.2. Set 4 covers R-1 Striker swings and hits, R-2 Lancer cloaking and R-3 Gunner laser charge and shots. Existing white and red telegraphs can serve squad robots. |
| Traversal | Wall-run attach and detach; fall into void; slide; moving platforms and the soft cue when a floating-building window opens; nearby car pass and car collision. |
| Pickups and printer | HP and Focus refills; distinct boss gear / blueprint reward; Set 2 covers scrap pickup and set 6 covers the printer UI, purchase, 2 s printing whir and print completion. UI error and checkpoint now exist in set 3. |
| Ambience | Sector 1 underground tunnels. |
| Later content | Final-boss attacks and effects; Sector 3 power-down or shrink layer beyond the reused shutdown sound; final-boss summons; the hero's katana drop at the end of the kidnapping; rescue. Set 6 covers the capture drone, capture sting, ending ceramic crack and ending red-light shift. Set 8 covers the Sector 2 brawler Rhea. |
| Sector 3 Astra / Titan | Dedicated projectile reflection, Titan shrink and Iris / Vela cosmetic layers; Astra's optional cosmetic disc hum. Set 7 covers the Conductor and Titan attacks, growth, core absorption, giant punch, spectacle parry, shockwave and energy rings. |
| Music | All music stems and stings in the music direction: Sector 1 layers, Duelist intro, phases, posture-break and deathblow stings, victory, defeat and foreshadowing music box. None are part of the delivered SFX sets. GDD v0.5 asks audio for a 4-bar first-intro sting with an accent at the nameplate slam; `nameplate_slam_01` is an SFX accent, not the music sting. Sector 3 boss music (proposed 150 BPM), intro and growth-transition sections are still missing. |
| Sector 2 brawler | Set 8 covers Rhea's attacks, armor, overdrive, intro effects, phase-transition effects, defeat layer and arena steam vents. Still missing: Rhea's 160 BPM music and intro stings, and Noa's optional cosmetic audio overrides. Rhea has no kick attack in the current spec. |

## 7. Conflicts and implementation issues

GDD v0.5 resolves the earlier timing conflicts. The values below are the resolved ones.

1. **Earlier audio notes vs. GDD hit-stop.** The prototype README suggested 60–220 ms, and the set-2 README provisionally applied 70 ms to posture breaks and deathblows. GDD v0.5 keeps the v0.4 values: 120 ms for posture breaks and deathblows, and 60 ms for a normal parry. Use section 5.
2. **Deathblow timing (resolved in GDD v0.5).** The cut, segment removal, 0.12 s hit-stop, camera shake and audio sting fire on `OnDeathblowImpact` at 0.40 s (frame 24). Both fighters stay locked until the 0.90 s animation ends; the end of the animation only releases the lock. The prototype `KatanaCombatController.TickDeathblow()` still calls `ReceiveDeathblow()` when the full 0.9 s ends and must move that call to `OnDeathblowImpact`.
3. **Approach dash (resolved in GDD v0.5).** The forced-break approach dash is 0.12 s and ends 1.0 m from the boss (`deathblowApproachTime` and `deathblowStandDistance` in `player-controller-tuning.md`, which owns these values). The earlier boss spec value of 0–0.15 s is replaced.
4. **Parry events (resolved in GDD v0.5).** The player-side `ParryResolver` and its single `OnParryResolved(result, attacker, defender, attackId)` event are the only source for contact audio and VFX when an enemy attacks the player. Player attacks on bosses and enemies use `OnPlayerAttackResolved` (GDD v0.5.3). `OnBossAttackResolved` and `OnEnemyHitResolved` are removed, and the prototype `PlayerVitals.AttackResolved` must be migrated. Audio picks the sound by `result` (Perfect, Normal, Guard, Hit).
5. **Intro and transition timing (resolved in GDD v0.5).** Boss #1 music is 180 BPM, so one bar is 1.333 s. First intro: 5.33 s (4 bars), nameplate slam at 2.67 s. Retry intro: 2.67 s (2 bars), skippable after 0.5 s. Non-final deathblow plus phase transition: 2.67 s (2 bars) from the start of the deathblow, trimmed from 2.9 s; the 1.0 s armor starts at 2.67 s. `OnPhaseTransitionStarted` fires when the transition begins after the 0.90 s lock, and `OnPhaseChanged` fires at the end of the transition. The earlier 3.5 s / 1.0 s intro and 2.0 s transition values are replaced. GDD v0.5 asks for a 4-bar first-intro music sting; the music direction doc is maintained separately.
6. **Distinct defense sounds.** GDD §4.6 asks for distinct sounds for normal parry, perfect parry, guard, blocked player hit, player damage, clean hit and posture break. Set 3 adds separate perfect parries, guard blocks and player damage, and set 1 `parry_clang` files are the normal parry. Set 4 `player_guard` (formerly player_blocked_hit) is the default when the player blocks an enemy attack; set 3 `guard_block` remains the fallback. Set 4 also adds a dedicated player posture-break sound. Resolved in GDD v0.5.3: when a boss or enemy blocks the player's attack, `OnPlayerAttackResolved` result `Blocked` plays set 5 `enemy_block`; `Armored` plays set 5 `enemy_armored_hit`.
7. **Mixer layout.** The music direction lists `SFX/SFX_Hit`, `SFX/SFX_Miss` and `SFX/SFX_World` directly under SFX. This document nests the first two under `SFX_Combat`. Keeping them flat is also fine if the Build lead prefers the earlier paths.
8. **Music high-pass.** The music direction renders every Sector 1 and Duelist stem with an 85 Hz high-pass permanently, while this integration uses a runtime high-pass during combat. Both are documented in section 1.
9. **Asset location.** The audio sets, including set 3 and set 4, now live under `Assets/_Game/Audio/`.
### Current prototype hooks

`PrototypeAudio` plays clips from `Resources/Audio/AudioClipBank`. Guard plays the renamed set 4 `player_guard` clips through the `playerGuard` slot, with set 3 `guardBlock` as fallback. `OnPlayerAttackResolved` plays `katanaHit` on a boss or non-robot target, `robotEnemyHit` on a squad robot or the test dummy, `enemyBlock` on `Blocked`, and `enemyArmoredHit` on `Armored`. A boss hit during armor raises `Armored`. Telegraph, low-sweep scrape, and Gunner charge play from `OnEnemyAttackStarted`. Glaive swing, Striker swing and Gunner shot play from `OnEnemyAttackActive`. Lancer cloak-out plays from `OnEnemyCloakChanged`: `Revealing` uses `lancer_cloak_out_01`, and a player-hit reveal uses `lancer_cloak_out_02`. `OnEnemyAttackStarted` does not play cloak-out.

10. **Lancer cloak-out timing (resolved in GDD v0.5.4).** Cloak-out audio and VFX hook `OnEnemyCloakChanged(enemyId, Revealing)` on frame 0 of the 24f Reveal state, at least 0.40 s before `OnEnemyAttackStarted`. A player hit reveals through the same event and plays `lancer_cloak_out_02`, with no attack following. `OnEnemyAttackStarted` plays only the telegraph.
