# Unity URP audio integration

For the Build lead. Written 2027-01-01 for Unity 6.7 LTS with URP. Sources are the two SFX sets, the ambience set, the Sector 1 / Duelist music direction, and `claude-mode` at `135b6a3`: `docs/GDD.md` v0.4, `docs/design/boss1-duelist-spec.md`, `docs/design/player-controller-tuning.md`, `docs/design/sector1-greybox-spec.md` and the current prototype scripts.

**Where the specs disagree, GDD v0.4 wins.** Any trigger, threshold or mix value that the specs do not define is marked **(assumption)** or described as a suggested default. Boss events such as `OnDeathblowImpact` are the proposed event names from boss spec §10.3; most are not in the current code yet.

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
│   │   ├── SFX_Miss           whiffs only; never triggers ducking
│   │   ├── SFX_Parry          parries; future guard sounds
│   │   └── SFX_Finisher       posture breaks and deathblows
│   ├── SFX_Movement           footsteps, dash, sprint, traversal loops, landings
│   ├── SFX_Enemy
│   │   ├── SFX_Enemy_Robot
│   │   └── SFX_Enemy_Boss
│   ├── SFX_Telegraph          future white/red attack warnings; never ducked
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
| Whiff / miss, movement, pickup, UI | none | none | — | — | — |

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

Start all stems of a section at the same `AudioSettings.dspTime` with `PlayScheduled()` and `loop = true`, including silent stems at volume 0. Keep music at pitch 1 during hit-stop. Follow the music direction for bar-aligned transitions. On death or retry, stop previous music sources before starting new ones.

## 2. Import settings

Deliver masters as 48 kHz, 24-bit WAV. In Unity, preserve the original 48 kHz sample rate. Apply these settings with an `AssetPostprocessor` based on folder, and commit the `.meta` files.

| Category | Compression format | Load type | Force to Mono | Preload Audio Data | Loop handling |
| --- | --- | --- | --- | --- | --- |
| Katana hits, parries, whiffs, robot hits, posture breaks | **ADPCM**; use **PCM** for hits and parries if tighter transient quality is wanted and memory allows | Decompress On Load | On | On | No loop |
| Deathblows and robot destruction | **ADPCM**; Vorbis 80% if memory is tight | Decompress On Load | On | On | No loop |
| Footsteps, landings, dash, air dash, sprint, rail start/stop | **ADPCM** | Decompress On Load | On | On | No loop |
| Scrap pickup and UI | **ADPCM**; Vorbis 70% acceptable for scrap | Decompress On Load | On | On | No loop |
| Wall-run and rail-grind loops (2 s) | **ADPCM**, or Vorbis 80% | Decompress On Load | On | On | `loop = true`; dedicated looping AudioSources |
| Sector and boss pre-fight ambience (40–48 s) | **Vorbis, quality 70%** | Compressed In Memory | **Off**, keep stereo | On for the current sector; preload boss drone at CP1 | `loop = true`; whole file; two sources for crossfades |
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

The runtime WAV sets now live under `Assets/_Game/Audio/`, which is the folder reserved by `docs/unity-setup.md`. They were moved from the repository-root `audio/` folder with `git mv`, so Git LFS tracking and history stay with the files. Generator scripts and READMEs remain in the root `audio/` archive. Unity does not import assets from that root folder.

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
- Keep the names of the existing 52 files. New variants of an existing pool should follow that pool's existing name, such as `parry_clang_05.wav`.
- Rename or move imported assets inside Unity, or move their `.meta` files too, so GUIDs stay intact.
- Proposed cosmetic animation events: `Anim_FootstepLeft` and `Anim_FootstepRight`. Hit detection stays on the gameplay clock.

## 4. Mapping of every existing file

One row per file: 47 SFX and 5 ambiences. Paths are the committed paths on `claude-mode`; the same filenames go under `Assets/_Game/Audio/`.

Volume is the AudioSource volume multiplier on top of the file's baked level. Pick from a shuffle bag or random pool without immediately repeating the previous variant. Pool names are proposed. "Partial 3D" means `spatialBlend` between 0 and 1. Use Doppler 0 for all gameplay SFX. For 3D sounds, start with min distance 3 m, max distance 30 m and a custom rolloff; extend boss sounds to about 45 m.

| File path | Game event or animation frame | Mixer group | Randomization pool | Pitch / volume | Spatial blend |
| --- | --- | --- | --- | --- | --- |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_01.wav` | First confirmed clean light hit on a boss or non-robot target during player `Attack` / `Active`; same frame as hit-stop. Current hook: `KatanaCombatController.TryHit()` | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_02.wav` | First confirmed clean light hit on a boss or non-robot target during player `Attack` / `Active`; same frame as hit-stop. Current hook: `KatanaCombatController.TryHit()`; also temporary heavy-hit sound against bosses | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_03.wav` | First confirmed clean light hit on a boss or non-robot target during player `Attack` / `Active`; same frame as hit-stop. Current hook: `KatanaCombatController.TryHit()` | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_hit_04.wav` | First confirmed clean light hit on a boss or non-robot target during player `Attack` / `Active`; same frame as hit-stop. Current hook: `KatanaCombatController.TryHit()` | `SFX/SFX_Combat/SFX_Hit` | `katana_hit` (01–04) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_01.wav` | Normal parry resolved: `OnBossAttackResolved` result `normal`, or `PlayerVitals.AttackResolved` with `ParryResult.Normal`. Pool split is **(assumption)** | `SFX/SFX_Combat/SFX_Parry` | `parry_normal` (01, 03) | Pitch 0.97–1.01; vol 0.85–0.90 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_03.wav` | Normal parry resolved: `OnBossAttackResolved` result `normal`, or `PlayerVitals.AttackResolved` with `ParryResult.Normal`. Pool split is **(assumption)** | `SFX/SFX_Combat/SFX_Parry` | `parry_normal` (01, 03) | Pitch 0.97–1.01; vol 0.85–0.90 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_02.wav` | Perfect parry resolved: `OnBossAttackResolved` result `perfect`, or `PlayerVitals.AttackResolved` with `ParryResult.Perfect`. Temporary stand-in for giant-punch spectacle parry. Pool split is **(assumption)** | `SFX/SFX_Combat/SFX_Parry` | `parry_perfect` (02, 04) | Pitch 1.00–1.04; vol 0.97–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/parry_clang_04.wav` | Perfect parry resolved: `OnBossAttackResolved` result `perfect`, or `PlayerVitals.AttackResolved` with `ParryResult.Perfect`. Temporary stand-in for giant-punch spectacle parry. Pool split is **(assumption)** | `SFX/SFX_Combat/SFX_Parry` | `parry_perfect` (02, 04) | Pitch 1.00–1.04; vol 0.97–1.00 | Partial 3D, 0.3 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_01.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing registered no hit or block. No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_02.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing registered no hit or block. No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_03.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing registered no hit or block. No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/katana_whiff_04.wav` | Player `Attack` leaves `Active` for `Recovery` and the swing registered no hit or block. No ducking | `SFX/SFX_Combat/SFX_Miss` | `katana_whiff` (01–04) | Pitch 0.94–1.06; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_01.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind` | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_02.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind` | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_03.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind` | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/footstep_run_04.wav` | Foot contact during `Run` or `Sprint`: proposed `Anim_FootstepLeft` / `Anim_FootstepRight`. Reuse for `Walk` at −6 dB **(assumption)**. Suppress during `WallRun` and `RailGrind` | `SFX/SFX_Movement` | `footstep_run` (01–04) | Pitch 0.96–1.04; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_01.wav` | Enter `Sprint` from a non-sprint state; once per entry. Sprint is optional and disabled by default in the controller spec | `SFX/SFX_Movement` | `sprint_start` (01, 03) | Pitch 0.97–1.03; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_03.wav` | Enter `Sprint` from a non-sprint state; once per entry. Sprint is optional and disabled by default in the controller spec | `SFX/SFX_Movement` | `sprint_start` (01, 03) | Pitch 0.97–1.03; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_02.wav` | Remain in `Sprint` for 2 s, then at most once every 4–6 s while sprinting **(assumption)** | `SFX/SFX_Movement` | `sprint_rush` (02, 04) | Pitch 0.97–1.03; vol 0.65–0.80 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01/sprint_whoosh_04.wav` | Remain in `Sprint` for 2 s, then at most once every 4–6 s while sprinting **(assumption)** | `SFX/SFX_Movement` | `sprint_rush` (02, 04) | Pitch 0.97–1.03; vol 0.65–0.80 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/posture_break_01.wav` | `OnBossBroken` (normal or forced); squad robot posture reaches its maximum. Do not replay when an already broken boss changes from `Broken` to `ForcedBroken` **(assumption)**. Temporary reuse when player enters `PostureBroken`, at −4 dB | `SFX/SFX_Combat/SFX_Finisher` | `posture_break` (01–02) | Pitch 0.97–1.03; vol 0.95–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/posture_break_02.wav` | `OnBossBroken` (normal or forced); squad robot posture reaches its maximum. Do not replay when an already broken boss changes from `Broken` to `ForcedBroken` **(assumption)**. Temporary reuse when player enters `PostureBroken`, at −4 dB | `SFX/SFX_Combat/SFX_Finisher` | `posture_break` (01–02) | Pitch 0.97–1.03; vol 0.95–1.00 | Partial 3D, 0.4 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/deathblow_finisher_01.wav` | `OnDeathblowImpact` with `isFinal = false`, frame 24; also squad-robot deathblow impact **(assumption: same frame for robots)** | `SFX/SFX_Combat/SFX_Finisher` | `deathblow_standard` (01) | Pitch 1.00; vol 1.00 | Partial 3D, 0.2 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/deathblow_finisher_02.wav` | `OnDeathblowImpact` with `isFinal = true`, frame 24 **(assumption: assign double-cut variant to final kill)** | `SFX/SFX_Combat/SFX_Finisher` | `deathblow_final` (02) | Pitch 1.00; vol 1.00 | Partial 3D, 0.2 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/dash_01.wav` | Enter `Dash` with grounded flag; also `OnDeathblowStarted` when `forced` and the hero dashes toward the boss **(assumption)** | `SFX/SFX_Movement` | `dash` (01–02) | Pitch 0.96–1.04; vol 0.90–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/dash_02.wav` | Enter `Dash` with grounded flag; also `OnDeathblowStarted` when `forced` and the hero dashes toward the boss **(assumption)** | `SFX/SFX_Movement` | `dash` (01–02) | Pitch 0.96–1.04; vol 0.90–1.00 | 2D, 0 |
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
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_hit_01.wav` | Confirmed clean player hit on a robot-girl squad enemy during `Attack` / `Active`, at hit-stop start; `KatanaCombatController.TryHit()`. Do not use when a Bulwark shield blocks | `SFX/SFX_Combat/SFX_Hit` | `robot_enemy_hit` (01–03) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_hit_02.wav` | Confirmed clean player hit on a robot-girl squad enemy during `Attack` / `Active`, at hit-stop start; `KatanaCombatController.TryHit()`. Do not use when a Bulwark shield blocks | `SFX/SFX_Combat/SFX_Hit` | `robot_enemy_hit` (01–03) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_hit_03.wav` | Confirmed clean player hit on a robot-girl squad enemy during `Attack` / `Active`, at hit-stop start; `KatanaCombatController.TryHit()`; also temporary heavy-hit sound against robots. Do not use when a Bulwark shield blocks | `SFX/SFX_Combat/SFX_Hit` | `robot_enemy_hit` (01–03) | Pitch 0.95–1.05; vol 0.92–1.00 | Partial 3D, 0.5 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_destroy_01.wav` | Squad robot shuts down because HP reaches 0 or a deathblow kills it; once per robot. Temporary reuse on `OnBossShutdown` at −6 dB **(assumption)** | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `robot_enemy_destroy` (01–02) | Pitch 0.96–1.04; vol 0.92–1.00 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/robot_enemy_destroy_02.wav` | Squad robot shuts down because HP reaches 0 or a deathblow kills it; once per robot. Temporary reuse on `OnBossShutdown` at −6 dB **(assumption)** | `SFX/SFX_Enemy/SFX_Enemy_Robot` | `robot_enemy_destroy` (01–02) | Pitch 0.96–1.04; vol 0.92–1.00 | 3D, 0.8 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/scrap_pickup_01.wav` | Scrap drop or `ScrapCache` is collected; `OnBossRewardsGranted` once for the whole reward **(assumption)**. No sound merely when scrap drops | `SFX/SFX_World` | `scrap_pickup` (01–03) | Pitch 0.98–1.02; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/scrap_pickup_02.wav` | Scrap drop or `ScrapCache` is collected; `OnBossRewardsGranted` once for the whole reward **(assumption)**. No sound merely when scrap drops | `SFX/SFX_World` | `scrap_pickup` (01–03) | Pitch 0.98–1.02; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/scrap_pickup_03.wav` | Scrap drop or `ScrapCache` is collected; `OnBossRewardsGranted` once for the whole reward **(assumption)**. No sound merely when scrap drops | `SFX/SFX_World` | `scrap_pickup` (01–03) | Pitch 0.98–1.02; vol 0.85–1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/ui_confirm.wav` | UI submit/confirm: printer category selection, accepted upgrade or print request, menu confirmation **(assumption: UI event list)** | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/ui_back.wav` | UI cancel/back: close printer or menu, return to previous screen **(assumption: UI event list)** | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/sfx/2027-01-01-set2/ui_hover.wav` | Pointer hover or keyboard/gamepad selection changes to a new UI item **(assumption: UI event list)**; limit to one per 50 ms | `UI` | Fixed | Pitch 1.00; vol 1.00 | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_skybridge_loop.wav` | Load or enter Sector 1, Skybridge Causeway. Crossfade out at printer checkpoint or boss gate. Temporary reuse in the underground tunnels **(assumption)** | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_foundry_loop.wav` | Load or enter Sector 2, Foundry Stacks; crossfade out at printer or boss gate | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_crown_spire_loop.wav` | Load or enter Sector 3, Crown Spire; crossfade out at printer or boss gate | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_printer_hub_idle_loop.wav` | Enter home-base printer hub or a printer checkpoint, such as Sector 1 K1 / `CP1`; crossfade back to sector ambience on leaving | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−31 LUFS) | 2D, 0 |
| `Assets/_Game/Audio/ambience/2027-01-01/ambience_boss_arena_prefight_drone_loop.wav` | Cross `BossGate` and `OnBossIntroStarted`; fade out over 1 s on `OnBossCombatStarted` **(assumption)**. Restart on boss retry | `Ambience/Ambience_Bed` | Loop, fixed | Pitch 1; vol 1.00 (−28 LUFS) | 2D, 0 |

Notes on shared pools:
- Play **one** primary impact per target contact. For a clean hit on a robot, the `robot_enemy_hit` pool already contains the katana impact and bass; do not also play `katana_hit`. Use `katana_hit` for bosses and any non-robot target.
- Heavy attacks have no dedicated clip in these three sets. Temporarily use `katana_hit_02` for heavy boss hits, or `robot_enemy_hit_03` for heavy robot hits, at pitch 0.94–0.97 and volume 1.0 **(assumption)**.
- The Boss #1 posture sequence in GDD v0.4: four perfect parries in the specified blade-combo sequence break a fresh boss. The third causes a 1.5 s stagger; the fourth causes the break. Trigger sounds from `OnBossStaggered` and `OnBossBroken`, never from a hard-coded parry count. If one parry fills posture, play the parry and the break, not the stagger.

## 5. Hit-stop, trigger rules and voices

### Hit-stop from GDD v0.4 §4.1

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
2. **Confirmed hit:** during Active, on the same gameplay frame that the hitbox confirms a valid target and applies damage or posture, play the hit sound, start hit-stop and start ducking. Do this in `KatanaCombatController.TryHit()` after confirming the target actually received the attack. Add public events there; `LastCombatEvent` is only a debug string.
3. **Multiple targets:** play one primary impact for the first confirmed target in a swing **(assumption)**. For an area plunge, allow at most one additional lighter impact within 30 ms, reduced by 6 dB, and do not add a second duck.
4. **Blocked hit:** if the target blocks, mark the swing as having connected and play the future block sound only. Do not play the whiff.
5. **Whiff:** when Active ends, after processing any hit on that final active frame, play one whiff only if no hit or block was registered. Then enter Recovery.
6. Play at most one whiff per swing. Evaluate each combo hit and each aerial light separately.
7. **Plunge:** active until landing. Resolve the landing shockwave and landing sound together; if the plunge hit an enemy, play the heavy hit and a reduced landing sound (−6 dB). If it hit nothing, play the landing sound and one whiff **(assumption)**.
8. **Interrupted swing:** if an attack is interrupted by player death or hit reaction before Active ends, clear the swing without playing a whiff **(assumption)**. Attacks cannot normally be cancelled into dash or parry until active frames end.
9. **Parry:** play on the resolved parry, not on pressing Parry. Boss attacks emit `OnBossAttackResolved`, and the current player code emits `PlayerVitals.AttackResolved`. Subscribe to only one of these for a given boss attack, or deduplicate, so each parry sounds once. An avoided attack plays no impact sound.
10. **Same-frame break or destruction:** play the initial hit and the break or destruction together, with the initial hit reduced by 3–4 dB if they mask each other **(assumption)**. Limit simultaneous sub-heavy impacts as described below.
11. **Deathblow:** use `OnDeathblowImpact`, frame 24 (0.40 s) of the boss deathblow. Do not trigger the impact on `OnDeathblowStarted`; that event can start a dash sound if the hero dashes.

Animation Events may trigger footsteps and other cosmetic sounds. Keep hit, whiff, parry and deathblow audio on the combat clock and gameplay events.

### AudioSource pooling and voice limits

- Create one persistent pool at scene load with **24 one-shot AudioSources**. Add **2 dedicated movement-loop sources**, **2 ambience sources** for crossfades, and dedicated music sources (two sides for transitions, enough for four sector stems each, plus **3 sting sources**). Suggested Unity settings: 32 real voices and 128 virtual voices.
- On reuse, reset clip, mixer output, volume, pitch, loop, spatial blend and parent. Place world sounds at the impact position rather than parenting them to an enemy that may be destroyed.
- Use a separate source per one-shot and vary that source's `pitch`. `PlayOneShot()` shares the source's pitch across overlapping clips, so avoid it for randomized pools.
- Proposed limits:

| Pool or group | Max simultaneous | Priority (lower = more important) |
| --- | --- | --- |
| Deathblow and posture break | 2 | 0–16 |
| Parry | 3 | 16 |
| Telegraphs (future) | 3 | 16 |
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
| Boss #1 telegraphs | White bright chime and rising chime; long rising tone for Blade combo 3 and final thrust; red two-note alarm; scrape for Low spinning sweep. Needed on `OnTelegraphStarted` / `OnTelegraphFlash`. |
| Boss #1 attacks | Glaive swings on `OnHitboxChanged`, dash-charge rush, leaping jump and heavy landing impact. Player movement sounds could stand in temporarily. |
| Boss #1 states and cinematics | Intro gate close and glaive plant; stagger on `OnBossStaggered`; recovery on `OnBossRecovered`; deathblow prompt; sheathing at frames 42–54; phase transition on `OnPhaseChanged`; defeat shutdown on `OnBossShutdown` (robot destruction can stand in temporarily). |
| Per-girl boss audio | Cosmetic audio in `GirlData` for Lian, Kaede, Mireille and other girls; loudspeaker taunt. Dialogue can remain subtitles only. |
| Player defense | Separate normal and perfect parry sets: existing parries are split as a temporary measure. Also missing: player guard, player takes a hit, player low-health warning, player death, dedicated player posture-break sound, and projectile reflection. |
| Player attacks | Dedicated heavy / Rising Cut and plunge impact in the three delivered sets; plunge shockwave; boss block and robot shield block; Iaido Draw. The earlier `hit_heavy_boss_01` prototype exists only locally in `/workspace/jam-Assets/_Game/Audio/sfx/proto/` and was not part of the delivered sets. |
| Robots | Detection and engagement; each robot type's attack sounds; Gunner laser and shots; Bulwark shield bash and shield break; Captain buff; Drone; off-screen attack cue required by GDD §9.2. |
| Traversal | Jump, double jump and wall jump; wall-run attach and detach; mantle / ledge grab; fall into void and respawn; slide; moving platforms and the soft cue when a floating-building window opens; nearby car pass and car collision. |
| Pickups and printer | HP and Focus refills; distinct boss gear / blueprint reward; printer start, 2 s printing whir and print completion; insufficient scrap / UI error; checkpoint activation. |
| Ambience | Sector 1 underground tunnels; final-boss arena (The Bottom: Cradle Chamber). |
| Later content | Sector 2, Sector 3 and final-boss attacks and effects, including the giant-punch rumble, slow-motion spectacle parry and Titan growth; final-boss summons; kidnapping, rescue and the mask-slip ceramic crack. |
| Music | All music stems and stings in the music direction: Sector 1 layers, Duelist intro, phases, posture-break and deathblow stings, victory, defeat and foreshadowing music box. None are part of these three sets. |

## 7. Conflicts and implementation issues

1. **Earlier audio notes vs. GDD hit-stop.** The prototype README suggested 60–220 ms, and the set-2 README provisionally applied 70 ms to posture breaks and deathblows. GDD v0.4 sets 120 ms for both, and 60 ms for a normal parry. Use section 5.
2. **Deathblow timing.** The boss spec puts the cut at frame 24 (0.40 s). The prototype `KatanaCombatController.TickDeathblow()` calls `ReceiveDeathblow()` only when the full 0.9 s ends. The controller spec gives the forced-break approach as 0.12 s, while boss spec §7.2 gives 0–9f (0–0.15 s). Use the boss Timeline's `OnDeathblowImpact` for Boss #1 and move the prototype call to the actual cut.
3. **Intro and transition timing.** Boss spec: intro Timeline 3.5 s, or 1.0 s on retry; music direction: intro sting 2 bars (2.67 s). Boss spec phase transition lasts 2.0 s after the 0.9 s deathblow ends, totaling 2.9 s. The music direction says the transition should fit within 2 bars and phase 2 starts 2.67 s after the deathblow. Decide whether music waits for the gameplay transition or the transition is shortened. Boss event `OnPhaseChanged` does not say whether it fires at the beginning or end of the transition.
4. **Distinct defense sounds.** GDD §4.6 asks for distinct sounds for normal parry, perfect parry, guard, blocked player hit, player damage, clean hit and posture break. The delivered sets do not fully provide these; see gaps.
5. **Mixer layout.** The music direction lists `SFX/SFX_Hit`, `SFX/SFX_Miss` and `SFX/SFX_World` directly under SFX. This document nests the first two under `SFX_Combat`. Keeping them flat is also fine if the Build lead prefers the earlier paths.
6. **Music high-pass.** The music direction renders every Sector 1 and Duelist stem with an 85 Hz high-pass permanently, while this integration uses a runtime high-pass during combat. Both are documented in section 1.
7. **Duplicate parry events.** Current `PlayerVitals.AttackResolved` and proposed `OnBossAttackResolved` can both describe one boss attack. Pick one source per attack.
8. **Asset location and versions.** Runtime WAVs now live under `Assets/_Game/Audio/`. The root `audio/` folder keeps the generator scripts and READMEs. The boss spec cites GDD v0.4; the controller spec header still cites GDD v0.3. Their listed hit-stop values agree with GDD v0.4.
