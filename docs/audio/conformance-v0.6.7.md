# Audio conformance check: GDD v0.6.7

Checked sets 1–20, their READMEs and the local `unity-audio-integration.md` against `docs/GDD.md` v0.6.7 and `docs/design/` on `claude-mode` at `9e8d0c9`. No existing audio was regenerated and no audio file was renamed. Set 20 is new. Set READMEs remain as the delivery records for each set and still contain some earlier wording; the integration document is the current mapping. Trailer documents were not changed.

## Fixed in the integration document

| # | Item | Previous mapping | Current mapping |
| --- | --- | --- | --- |
| F1 | Authority | GDD v0.5.5 wins conflicts | GDD v0.6.7 wins. Set 13 source path now points to repository `docs/design/` |
| F2 | Lian low spinning sweep | 0.70 s startup, shared by Kaede and other Duelists | 0.80 s / 48f for Lian. Kaede and Mireille have their own red moves. Rows flag the old 0.70 s clips (A1) |
| F3 | Operator plinths | Plinths 1–5 in MVP, 1–4 in Target | Plinths 1–4 in both; plinth 5 stays dark |
| F4 | Printer | Purchase deducted scrap; denial for insufficient scrap | Free refinement using a refinement charge; denial when no charge or refinement is unavailable |
| F5 | Selection | `OnSelectionHover` and `OnGirlSelected` proposed; lineup rolled | Existing `FlowEvents`; fixed lineup loads |
| F6 | Air dash | Included a second charge from Twin Thrusters | One air-dash charge; Twin Thrusters retired |
| F7 | Scrap pickup | General scrap collection, old v0.5.5 wording | Legacy use only when set 13 intake is enabled, consistent with the set 13 rule |
| F8 | Low HP and parries | 30% threshold marked as an assumption; older parry clips also described as spectacle stand-ins | GDD threshold is at or below 30%; spectacle parry uses set 7 `titan_spectacle_parry_01` |
| F9 | Kidnapping | Proposed events; capture impact suggested after the tractor sound | Timeline positions from the cinematic spec: hover 15.0 s, tractor 17.5 s, departure 20.6 s. `capture_impact_01` is disabled because the spec says the drone does not strike her |
| F10 | Ending | Generic GDD §6.2 reference | `OnEndingRedShift` at 12.00 s; `OnEndingMaskSlip` at 17.00 s |
| F11 | Sector 3 | Astra, Iris and Vela | Astra and Vela only. Iris is the default Sector 2 boss with no Titan phase |
| F12 | Rhea | 160 BPM recommendation; Rhea called a placeholder; armor described as only the 1.0 s armor | Attacks are event-driven and off-beat; Rhea is the first Sector 2 substitute; Noa has her own kit; move super armor documented. Set 8 `phase_core_vent_01` marked as fallback for set 18 v2 |
| F13 | Mireille | Set 13 echo cue replaced the specified shimmer; M4b and M4c could replay a quieter red alarm | Set 20 `mireille_echo_shimmer_01` is primary; set 13 cue is fallback. One red alarm at M4 start, then set 17 release on each shot |
| F14 | Audio IDs | Several file names differ from spec IDs without a clear alias | Added aliases while keeping file names and separate playback pools: `mireille_rapier_swish` → set 15 thrusts, pirouettes and lunge; `vela_gravity_hum` → `vela_gravity_well_hum_loop`; `deathblow_standard` / `deathblow_final` → `deathblow_finisher_01` / `02`. `noa_bullet_deflect` → set 16 ricochets was already mapped |
| F15 | Hit-stop and gaps | Missing Reversed Tide hit-stop; gaps list did not reflect newer sets | Added Reversed Tide 60 ms; updated gaps for sets 17–20 |

## Needs new or re-rendered audio

| # | Files or spec ID | Mismatch | Recommendation |
| --- | --- | --- | --- |
| A1 | Set 4 `low_sweep_scrape_01–02` | Both build over 0.70 s. Lian's red Low spinning sweep is now 0.80 s (48f) | Render 0.80 s versions. Set 13 `sfx_telegraph_red_sweep_01` (0.50 s) is a short starting cue and still fits |
| A2 | Set 8 `sfx_boss_brawler_ram_windup_01`, `sfx_boss_brawler_vent_pressure_01` | Built for base startups of 0.90 s (lock clack at 0.60 s) and 0.80 s. In Phase 2, Delayed swing makes the ram 1.10–1.40 s and Vent burst 1.00–1.30 s | Base clips remain valid for straight startups. Designer to decide whether delayed variants need separate clips, or whether the windup starts later so it still ends at the active frame. Other Rhea hydraulic hisses are short layers |
| A3 | `noa_kick` | Noa's melee event names `noa_pistol_whip` or `noa_kick`. N2b, N6, N7b and N8 have no dedicated kick sound | Create a kick sound; temporary fallback is set 4 Striker swing |
| A4 | `noa_gun_rig_tear` | Noa's `OnBossGearTear` names a specific clip that does not exist | Create it or approve the shared set 13 `sfx_boss_gear_tear_01` as the permanent reuse |
| A5 | Cinematic spec cues marked **new** | `amb_lounge_air_loop`, `lounge_display_on_01`, `lounge_chosen_appear_01`, `lounge_rival_appear_01`, `lounge_sector_card_01`, `lounge_hatch_open_01`, `lounge_hatch_close_01`, `lounge_rack_release_01`, `lounge_katana_drop_01`, `ending_cradle_open_01` | These are new cinematic cues, mostly without an existing equivalent. Locations are listed in `docs/design/cinematic-spec.md` |
| A6 | Other previously recorded gaps | Titan shrink, projectile reflection, most dedicated Heptarch attack sounds, and the 4-bar 140 BPM Heptarch transition requested by `boss-final-heptarch.md` | Still open; see section 6 of the integration document. The shared 2.667 s stinger fits only Lian, Kaede and Mireille |

## Needs a designer call

| # | Item | Question |
| --- | --- | --- |
| D1 | Set 3 `boss_shutdown_01` (2.5 s) | For Astra and Vela it starts at the beginning of the 1.2 s shrink and continues 1.3 s into the gear-tear. Its description also includes a glaive being set down. Keep the quieter overlap, or make a Titan-specific shrink sound |
| D2 | Rhea `sfx_boss_brawler_phase_core_vent_02` and `overdrive_loop` | V2 fixed the straight 160 BPM accents in the phase vent. The set 8 overdrive loop still contains rhythmic pressure pulses. Decide whether that loop should also lose its regular rhythm |
| D3 | Mireille shimmer timing | Mireille spec §10.3 plays `mireille_echo_shimmer` when a white echo is created, and keeps a shared flash tick 0.20 s before impact. §4.1 says the phantom flashes and plays "a short shimmer" 0.20 s before impact. GDD §6.6 says "echo shimmer 0.40 s later". Set 20 follows §10.3 |
| D4 | Set 17 `noa_fan_burst_01` | The spec event `OnNoaSpray(bossId, burstIndex)` describes six bursts. Our single clip contains all six and plays once. Confirm which playback model to use |
| D5 | Legacy proposed events | `OnBossRamStopped`, `OnVelaGadgetReady` and the proposed animation events are still not defined by the specs. Capture Timeline events can use the cinematic spec's direct Timeline placements instead |

## Checked and still consistent

- Hit-stop values for light and heavy hits, parries, guard, player damage, posture break and deathblow. Deathblow impact at 0.40 s, lock until 0.90 s, approach dash 0.12 s.
- Intros, nameplates and transitions: Sector 1 5.33 / 2.67 / 2.67 s; Rhea 6.00 s intro, 3.00 s nameplate and 3.00 s transition; Astra 6.40 s intro and 3.20 s nameplate. Rhea's 1.98 s phase vent fits from 1.02 s after the deathblow start to 3.00 s.
- Gear-tear 2.50 s timeline and scrap pull of 0.40 s; printer animation 2 s; Noa reload 1.50 s.
- Gunner charges 1.00 / 0.80 / 0.583 s; Lancer reveal 0.40 s; Astra lance and pull 0.90 s; Titan sweeps, stomps, punches and 2.40 s growth; Iris ring trap 1.20 s, dive 1.00 s and ring turn 0.50 s; steam vents and Sector 3 energy-ring cycles; Vela gravity lock at 0.40 s.
- Character names and IDs G1–G8 are unchanged. The main combat events are unchanged; `OnBossAttackResolved` and `OnEnemyHitResolved` were already documented as removed.
- Set 13 attack keys still correspond to the current boss moves. Lian's sweep move is named `low_sweep`, but the hit ID emitted to audio is `sweep`, which is the key in the integration document.
