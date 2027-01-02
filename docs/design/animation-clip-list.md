# Combined animation clip list — hero and bosses

> **v0.7.8 — REX MODE's decisions (Jan 2, 2027).** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**:
>
> 1. Sector 4 is **cut entirely**: Lantern Ward, Lantern Span, its three squads and the fight. The cut is final.
> 2. Miyako is a **stationary healer at the rest stops and the infirmary, with voiced lines**.
> 3. Her kit is **retired with no replacement**.
> 4. **Ending A:** Miyako stays out, and the bride's mask slip is unchanged.
> 5. **Add the two held final-approach squads now.** `FINAL_P1` and `FINAL_P2` are in every run and every build: 18 robots, about **+2.0 min skilled / +3.2 min first-timer**, **no XP and no scrap**. Total stays **842**.
> 6. The Pairing Lounge is the **engagement setting**; picking a girl means picking the House the hero marries into (`docs/lore.md:117`).
>
> **Run time (skilled / first-timer, min):** MVP **33.3 / 54.4**, Target **33.3 / 54.3**. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The 30+ minute floor and 45–60 minute target are our own, not jam rules.
>
> **This v0.7.8 block overrides any older line in this document, including the v0.7.7 block.** GDD v0.7.8 is the main reference.

> **v0.7.7 — Miyako companion (Jan 1, 2027).** **DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss. She is the hero's bodyguard and healer, the champion of his own House (`docs/lore.md:64-68`, `:112-116`; `docs/boss-art-answers.md:35-40`). GDD v0.7.7.
>
> | Clip | v0.7.7 action |
> |---|---|
> | `miyako_curse_bolt`, `miyako_staff_strike`, `miyako_lantern_burst`, `miyako_intro` | **Retired** with her boss fight |
> | `miyako_sweet`, `miyako_reunion` | **Retired**; she is not a bride |
> | `hero_ability_lantern_exchange` | **Retired** with Lantern Exchange |
> | `miyako_heal` | **Repurposed** as her rest-stop healing gesture; plays with her voiced lines (v0.7.8) |
> | `miyako_rest_idle` | **New, optional, PROPOSED:** idle with staff planted, for rest rooms and the infirmary; can reuse a shared girl idle |
>
> Miyako's clip count drops from 7 + 1 hero ability to 1 repurposed + 1 optional. The count table row for Miyako is history.
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

For the 3D character modeler. Based on GDD v0.6.7, the boss fight docs, the player-controller tuning, the cinematic spec and `parallel-work-breakdown.md`. Existing assets were checked read-only on `claude-mode` at **`ff1656e`**. The hero parkour clips and Miyako entries were added after checking **`ee93c44`**. Deliver tiers from P0 to P4, and work down each tier in the order listed.

## How to read the list

- **Rigs:** hero, shared girl rig (all adult robot girls; also the Astra and Vela Titan, scaled in code), and engine (the four-armed Heptarch Engine, Generic rig). The stretch mechanical horse is a separate rig.
- **SHARED:** one clip used by the characters listed. Unity may still retime its segments to each move's data; that does not create another clip.
- **REUSED-WITH-RETARGET:** a derived clip that needs a prop, layer, pose, speed or rig adjustment. The base clip is named in the cell.
- **UNIQUE:** authored for one character.
- **Length:** seconds of animation at 60 FPS. Attack lengths are startup + active + recovery from the source docs. Locomotion loops, intros and some reactions have approximate lengths because their docs do not specify a clip length. Gameplay timers remain authoritative.
- **Root motion:** **n** for every clip. The controller, NavMeshAgent, Timeline proxies or code move the characters and scale the Titans (`player-controller-tuning.md` §10.2).
- **Status:** **EXISTS — Unity** means the asset is present under `Assets/`; a note says if it is not yet wired to an Animator Controller. **EXISTS — mockup** means the clip exists in `hero-animation-mockup/fbx/HeroRobot.fbx`, outside the Unity project, and still needs importing, retargeting to the current hero and retiming. **placeholder OK** means the MVP can use a held pose, an existing clip, a portrait card or VFX. **needed** means no matching clip was found.
- **Sources:** GDD = `GDD.md`. All characters are clearly adult, and every animation must be livestream-safe. The stripped state only removes mechanical armor and gear; the girls remain in opaque, full-coverage plug suits.

## Priority order

| Tier | Contents | Schedule reference |
|---|---|---|
| P0 | Hero starter kit, shared girl base set, Lian. Hero levels 2–3 are at the end because they unlock before Lian | M2, Jan 8; default art by Jan 14 |
| P1 | Gear tear and stripped state first, because Lian is the first boss to grant them; then double jump, early level unlocks, Iris and acrobatics | M2; default art by Jan 14 |
| P2 | Astra and Conductor clips, shared Titan, Heptarch Engine and operator idle | M2; default art by Jan 14 |
| P3 | Kaede, Rhea, Vela, then Mireille and Noa, each with the hero ability stolen from her | Substitute checkpoints Jan 11 and Jan 15 |
| P4 | Lounge, kidnapping, reunion, mask slip, Target extras and stretch content | Cinematic art pass; freeze Jan 24 |

The priorities follow the MVP order in `parallel-work-breakdown.md`. Two cross-tier dependencies are resolved by delivering clips early: Lian's leap and landing clips (`lian_leap_*`, P0) serve as Iris's jump and landing clips, and the Conductor disc-raise clip used by Iris's ring trap (`conductor_overhead_cast`) is delivered in P1.

### Start with these 15 P0 clips

These cover the minimum fights for the first friends playtest while the rest of P0 follows. The integrated Unity idle can stand in for the hero immediately.

1. `hero_idle_combat` — EXISTS — mockup Stand
2. `hero_run` — EXISTS — mockup Sprint
3. `hero_jump` — needed
4. `hero_light_1` — EXISTS — mockup Attack_Light1
5. `hero_light_2` — EXISTS — mockup Attack_Light2
6. `hero_light_3` — EXISTS — mockup Attack_Light3
7. `hero_heavy_rising` — EXISTS — mockup Attack_Heavy
8. `hero_quickdraw` — needed
9. `hero_dash_f` — EXISTS — mockup Dash_F
10. `hero_parry` — EXISTS — mockup Parry
11. `hero_deathblow` — EXISTS — mockup Deathblow
12. `girl_shared_idle_combat` — needed
13. `lian_glaive_combo_1` — needed
14. `lian_glaive_low_sweep` — needed
15. `girl_shared_break_enter` — needed

## Clip list

Hero abilities stolen from a girl are hero clips. Interim fallbacks mentioned in the boss docs are not listed as users.

### P0 — Hero starter kit, shared girl base set and Lian

| Clip id | Rig | Owner character(s) | Type | Usage | Loop / one-shot | Length (s) | Root motion | Source doc | Status |
|---|---|---|---|---|---|---:|---|---|---|
| `hero_idle_combat` | hero | Hero | locomotion | UNIQUE. Unity currently plays the 17.58 s unarmed Idle (hero_idle_unarmed, P4); that idle can stand in now | loop | 3.00 | n | GDD §2.1, §4.7 | EXISTS — mockup `Stand` |
| `hero_walk` | hero | Hero | locomotion | UNIQUE. 3.5 m/s; mockup Jog (0.70 s, 3.8 m/s) can stand in | loop | 1.00 | n | `player-controller-tuning.md` §1 | placeholder OK |
| `hero_run` | hero | Hero | locomotion | UNIQUE. 8 m/s | loop | 0.50 | n | GDD §5 | EXISTS — mockup `Sprint` |
| `hero_jump` | hero | Hero | traversal | UNIQUE. Rise to apex at 0.38 s | one-shot | 0.38 | n | GDD §4.7, §5 | needed |
| `hero_fall` | hero | Hero | traversal | UNIQUE | loop | 1.00 | n | GDD §5 | needed |
| `hero_land` | hero | Hero | traversal | UNIQUE. No landing lock; cancel immediately | one-shot | 0.20 | n | `player-controller-tuning.md` §2 | needed |
| `hero_light_1` | hero | Hero | attack | UNIQUE. 0.10 / 0.08 / 0.22; draws from the left-hip scabbard | one-shot | 0.40 | n | GDD §4.1, §4.7 | EXISTS — mockup `Attack_Light1` |
| `hero_light_2` | hero | Hero | attack | UNIQUE. 0.08 / 0.08 / 0.22 | one-shot | 0.38 | n | GDD §4.1, §4.7 | EXISTS — mockup `Attack_Light2` |
| `hero_light_3` | hero | Hero | attack | UNIQUE. 0.10 / 0.10 / 0.35 | one-shot | 0.55 | n | GDD §4.1, §4.7 | EXISTS — mockup `Attack_Light3` |
| `hero_heavy_rising` | hero | Hero | attack | UNIQUE. Rising Cut; 0.35 / 0.12 / 0.45 | one-shot | 0.92 | n | GDD §4.1, §4.7 | EXISTS — mockup `Attack_Heavy` |
| `hero_quickdraw` | hero | Hero | attack | UNIQUE. Reversed Tide: sheathe 0–0.20 s, draw cut 0.20–0.30 s, recover to 0.65 s | one-shot | 0.65 | n | GDD §4.7 | needed |
| `hero_dash_f` | hero | Hero | locomotion | UNIQUE. 5 m in 0.18 s; mockup is 0.43 s and needs retiming | one-shot | 0.25 | n | GDD §4.7; `player-controller-tuning.md` §3 | EXISTS — mockup `Dash_F` |
| `hero_dash_b` | hero | Hero | locomotion | UNIQUE. Separate authored backward dash | one-shot | 0.25 | n | `player-controller-tuning.md` §3 | EXISTS — mockup `Dash_B` |
| `hero_dash_l` | hero | Hero | locomotion | UNIQUE. Do not mirror to make the right dash | one-shot | 0.25 | n | `player-controller-tuning.md` §3 | EXISTS — mockup `Dash_L` |
| `hero_dash_r` | hero | Hero | locomotion | UNIQUE. Separate authored right dash | one-shot | 0.25 | n | `player-controller-tuning.md` §3 | EXISTS — mockup `Dash_R` |
| `hero_parry` | hero | Hero | react | UNIQUE. Raise guard within the 0.20 s parry window | one-shot | 0.20 | n | GDD §4.2 | EXISTS — mockup `Parry` |
| `hero_guard` | hero | Hero | react | UNIQUE | loop | 1.50 | n | GDD §4.2 | EXISTS — mockup `Guard` |
| `hero_parry_perfect` | hero | Hero | react | UNIQUE | one-shot | 0.47 | n | GDD §4.2; mockup | EXISTS — mockup `Parry_Perfect` |
| `hero_parry_normal` | hero | Hero | react | UNIQUE | one-shot | 0.30 | n | GDD §4.2; mockup | EXISTS — mockup `Parry_Normal` |
| `hero_guard_hit` | hero | Hero | react | UNIQUE | one-shot | 0.37 | n | GDD §4.2; mockup | EXISTS — mockup `Guard_Hit` |
| `hero_deathblow` | hero | Hero | attack | UNIQUE. Approach 0–0.12 s; OnDeathblowImpact at 0.40 s; sheathe at the end | one-shot | 0.90 | n | GDD §4.3; `boss1-duelist-spec.md` §9 | EXISTS — mockup `Deathblow` |
| `hero_hit_light` | hero | Hero | react | UNIQUE | one-shot | 0.43 | n | GDD §4.3; mockup | EXISTS — mockup `Hit_Light` |
| `hero_hit_heavy` | hero | Hero | react | UNIQUE | one-shot | 0.87 | n | GDD §4.3; mockup | EXISTS — mockup `Hit_Heavy` |
| `hero_stagger` | hero | Hero | react | UNIQUE | one-shot | 1.20 | n | GDD §4.3 | EXISTS — mockup `Stagger` |
| `hero_death` | hero | Hero | react | UNIQUE. Death screen appears after 0.50 s; can finish behind it | one-shot | 0.50 | n | GDD §4.3, §4.8 | needed |
| `hero_mantle` | hero | Hero | traversal | UNIQUE. Includes ledge grab; available from T0 | one-shot | 0.35 | n | GDD §5; `player-controller-tuning.md` §6 | needed |
| `hero_ledge_hang` | hero | Hero | traversal | UNIQUE | loop | 1.00 | n | `player-controller-tuning.md` §6 | placeholder OK |
| `hero_strafe_b` | hero | Hero | locomotion | UNIQUE. Lock-on backpedal | loop | 1.00 | n | `player-controller-tuning.md` §1 | needed |
| `hero_strafe_l` | hero | Hero | locomotion | UNIQUE. Lock-on left strafe | loop | 1.00 | n | `player-controller-tuning.md` §1 | needed |
| `hero_strafe_r` | hero | Hero | locomotion | UNIQUE. Lock-on right strafe; author separately, never mirror | loop | 1.00 | n | `player-controller-tuning.md` §1 | needed |
| `hero_sheathe` | hero | Hero | locomotion | UNIQUE | one-shot | 0.77 | n | GDD §2.1; mockup | EXISTS — mockup `Sheathe` |
| `hero_scrap_intake` | hero | Hero | react | UNIQUE. Left-arm-only layer; parry and guard override it | one-shot | 0.40 | n | GDD §2.1 | needed |
| `hero_respawn` | hero | Hero | react | REUSED-WITH-RETARGET: hero_land; short arrival pose | one-shot | 0.30 | n | `player-controller-tuning.md` §6 | placeholder OK |
| `hero_dash_strike` | hero | Hero | attack | UNIQUE. Level 2; 4 m gap closer; 0.06 / 0.10 / 0.25 | one-shot | 0.41 | n | GDD §4.1, §10.5 | EXISTS — mockup `Attack_Dash` |
| `hero_light_4` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_light_3; wider finishing cut. Level 3; 0.10 / 0.10 / 0.35. A distinct fourth cut is preferable if time allows | one-shot | 0.55 | n | GDD §10.5 | needed |
| `girl_shared_idle_combat` | shared girl rig | All 8 main girls | locomotion | SHARED: All 8 main girls. Weapon grips corrected with arm layers or IK | loop | 2.00 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_walk` | shared girl rig | All 8 main girls | locomotion | SHARED: All 8 main girls. Also used for walk-in intros | loop | 1.00 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_walk_back` | shared girl rig | All 8 main girls | locomotion | SHARED: All 8 main girls | loop | 1.00 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_strafe_l` | shared girl rig | All 8 main girls | locomotion | SHARED: All 8 main girls | loop | 0.80 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_strafe_r` | shared girl rig | All 8 main girls | locomotion | REUSED-WITH-RETARGET: girl_shared_strafe_l; mirrored legs, restore weapon grip. Can mirror only under the girl mirroring rule | loop | 0.80 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_run` | shared girl rig | All 8 main girls | locomotion | SHARED: All 8 main girls | loop | 0.60 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_backstep` | shared girl rig | All 8 main girls | locomotion | SHARED: All 8 main girls. Also the retreating step after gear removal | one-shot | 0.50 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_intro_salute` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa | cinematic | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa. Reuse on retry intros; Mireille also uses it for M4 volley startup | one-shot | 2.67 | n | `boss1-duelist-spec.md` §7.1, §9 | needed |
| `girl_shared_parry_recoil` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | one-shot | 0.40 | n | GDD §4.2; `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_hitreact_light` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela. Additive flinch; Astra and Vela also use it for reflected projectiles | one-shot | 0.25 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_stagger` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | one-shot | 1.50 | n | `boss1-duelist-spec.md` §6; GDD §4.3 | needed |
| `girl_shared_break_enter` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela. Also Iris knockdown; Astra and Vela at human scale | one-shot | 0.25 | n | `boss1-duelist-spec.md` §7.2; `boss-sector2-iris.md` §7.2 | needed |
| `girl_shared_break_loop` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela. Hold through the 2.50 s break or an indefinite forced break | loop | 1.00 | n | `boss1-duelist-spec.md` §7.2 | needed |
| `girl_shared_break_recover` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | one-shot | 0.50 | n | `boss1-duelist-spec.md` §7.2 | needed |
| `girl_shared_deathblow_victim` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa, Astra, Vela | one-shot | 0.90 | n | `boss1-duelist-spec.md` §7.2, §9 | needed |
| `girl_shared_deathblow_victim_final` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa | one-shot | 0.90 | n | `boss1-duelist-spec.md` §9 | needed |
| `girl_shared_phase_transition` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa | cinematic | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa. Hop back and raise weapon; retime to 2.10 s for Sector 2 | one-shot | 1.77 | n | `boss1-duelist-spec.md` §6.3, §9 | needed |
| `girl_shared_defeat_kneel` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa | one-shot | 1.20 | n | `boss1-duelist-spec.md` §9; GDD §2.2 | needed |
| `girl_shared_defeat_loop` | shared girl rig | Lian, Iris, Kaede, Rhea, Mireille, Noa | react | SHARED: Lian, Iris, Kaede, Rhea, Mireille, Noa. Stripped-state hold in the full-coverage plug suit, including after reloading a cleared arena | loop | 2.00 | n | `boss1-duelist-spec.md` §9; GDD §2.3 | needed |
| `lian_glaive_combo_1` | shared girl rig | Lian, Noa | attack | SHARED: Lian, Noa. Noa N2a pistol-whip retimes this as a one-handed revolver swing | one-shot | 0.70 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_glaive_combo_2` | shared girl rig | Lian | attack | UNIQUE. Phase 2 startup 0.35 s; retime same clip | one-shot | 0.50 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_glaive_combo_3` | shared girl rig | Lian | attack | UNIQUE. Delayed cut; hold the cocked pose | one-shot | 1.73 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_charge_start` | shared girl rig | Lian, Rhea, Kaede | attack | SHARED: Lian, Rhea, Kaede. Red low stance; Kaede teleport departure | one-shot | 0.80 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_charge_loop` | shared girl rig | Lian, Rhea | attack | SHARED: Lian, Rhea. Rhea shoulder ram retimes the three charge clips with both fists held to her chest | loop | 0.30 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_charge_recover` | shared girl rig | Lian, Rhea | attack | SHARED: Lian, Rhea | one-shot | 0.90 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_glaive_low_sweep` | shared girl rig | Lian, Kaede | attack | SHARED: Lian, Kaede. Red; startup is now 0.80 s (48f), active 0.20 s, recovery 0.75 s. Kaede K4 uses 1.00 s startup | one-shot | 1.75 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_thrust_start` | shared girl rig | Lian, Mireille | attack | SHARED: Lian, Mireille | one-shot | 0.70 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_thrust_repeat` | shared girl rig | Lian, Mireille | attack | SHARED: Lian, Mireille. Repeat for thrust flurry; each hit 0.33 s startup + 0.07 s active. Mireille M1 and M5c, retimed | loop | 0.40 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_thrust_final` | shared girl rig | Lian | attack | UNIQUE | one-shot | 1.90 | n | `boss1-duelist-spec.md` §4, §9 | needed |
| `lian_leap_rise` | shared girl rig | Lian, Iris, Mireille, Noa | traversal | SHARED: Lian, Iris, Mireille, Noa. Leaping overhead crouch and jump; also Iris jump rise and Noa platform hop. Noa build readiness names the hero jump for this hop; use this shared girl jump instead to keep the hero clips on the hero rig | one-shot | 0.40 | n | `boss1-duelist-spec.md` §4, §9; `boss-sector2-iris.md` §9 | needed |
| `lian_leap_air` | shared girl rig | Lian, Iris, Mireille, Noa | traversal | SHARED: Lian, Iris, Mireille, Noa. End of the 0.90 s leap startup | loop | 0.50 | n | `boss1-duelist-spec.md` §4, §9; `boss-sector2-iris.md` §9 | needed |
| `lian_leap_land` | shared girl rig | Lian, Iris, Mireille, Noa, Vela | attack | SHARED: Lian, Iris, Mireille, Noa, Vela. Overhead landing 0.13 s active + 1.10 s recovery; other girls use a shortened blend for normal landings; Vela V5 wrench strike reuses it as a grounded overhead strike, retimed | one-shot | 1.23 | n | `boss1-duelist-spec.md` §4, §9; `boss-sector2-iris.md` §9 | needed |
| `lian_intro_salute` | shared girl rig | Lian | cinematic | UNIQUE. Formal upright glaive salute; shared salute is the fallback | one-shot | 2.67 | n | `boss1-duelist-spec.md` §7.1, §9 | needed |
| `lian_phase_flourish` | shared girl rig | Lian | cinematic | UNIQUE. Glaive flourish before raising guard | one-shot | 1.77 | n | `boss1-duelist-spec.md` §6.3, §9 | needed |

### P1 — Iris, hero traversal unlocks, gear tear and stripped state

| Clip id | Rig | Owner character(s) | Type | Usage | Loop / one-shot | Length (s) | Root motion | Source doc | Status |
|---|---|---|---|---|---|---:|---|---|---|
| `hero_gear_tear` | hero | Hero | gear-tear | UNIQUE. Astral left hand extends at 0, closes at 0.50, tears at 0.90, receives gear at 1.30; right hand stays off the gear | one-shot | 2.50 | n | GDD §2.2 | needed |
| `girl_shared_gear_tear_victim` | shared girl rig | All 8 main girls | gear-tear | SHARED: All 8 main girls. Mechanical recoil at 0.90 s, then kneel. Fallback: final deathblow or broken pose into the defeat clips. Astra and Vela can use titan_shared_defeat_loop. Same rig before and after the outfit swap | one-shot | 2.50 | n | GDD §2.2, §2.3; `boss-sector2-rhea.md` build readiness | placeholder OK |
| `hero_double_jump` | hero | Hero | traversal | UNIQUE. After boss slot 1. One clip for all three slot-1 girls; differ only by VFX and palette | one-shot | 0.32 | n | GDD §5.1; `player-controller-tuning.md` §2 | needed |
| `hero_ability_command_sweep` | hero | Hero | attack | UNIQUE. Lian; wide 150° sweep, startup 0.20 s | one-shot | 0.70 | n | GDD §10.2 | needed |
| `hero_charge_hold` | hero | Hero | attack | UNIQUE. Level 4; enter from the start of the heavy and loop while held | loop | 0.60 | n | GDD §10.5 | needed |
| `hero_heavy_charged` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_heavy_rising; remove startup, deepen the swing. Level 4 release; 0.12 s active + 0.45 s recovery from the normal heavy | one-shot | 0.57 | n | GDD §10.5 | needed |
| `hero_air_light_1` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_light_1; tucked airborne legs | one-shot | 0.36 | n | GDD §4.1, §10.5 | needed |
| `hero_air_light_2` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_light_2; tucked airborne legs. Author the second cut as given; do not mirror air light 1 | one-shot | 0.36 | n | GDD §4.1, §10.5 | needed |
| `hero_air_plunge` | hero | Hero | attack | UNIQUE. Level 5; 0.20 s startup, hold the last pose during descent | one-shot | 0.20 | n | GDD §4.1; `player-controller-tuning.md` §7 | needed |
| `hero_air_plunge_land` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_land; blade-down impact. Level 5 landing | one-shot | 0.30 | n | GDD §4.1 | needed |
| `iris_intro_ring_toss` | shared girl rig | Iris | cinematic | UNIQUE. Upper-body layer over shared intro | one-shot | 3.00 | n | `boss-sector2-iris.md` §7.1, §9 | needed |
| `iris_ring_throw` | shared girl rig | Iris | attack | UNIQUE. 0.80 s startup before release; also used in air and on platforms | one-shot | 1.00 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `iris_ring_throw_left` | shared girl rig | Iris | attack | REUSED-WITH-RETARGET: iris_ring_throw; mirrored for the second ring. Allowed: both of Iris's hands throw identical rings | one-shot | 1.00 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `iris_cartwheel_low_sweep` | shared girl rig | Iris | attack | UNIQUE. I2a; 0.60 + 0.10 | one-shot | 0.70 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `iris_cartwheel_palm_spin` | shared girl rig | Iris, Noa | attack | SHARED: Iris, Noa. I2b; also I4 launch from wall. Noa N6 optional reuse | one-shot | 0.63 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `iris_cartwheel_rising_heel` | shared girl rig | Iris, Noa | attack | SHARED: Iris, Noa. I2c; 0.70 + 0.10 + 1.20; Noa N2b roundhouse retimes this as a grounded kick | one-shot | 2.00 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `iris_dive_kick` | shared girl rig | Iris | attack | UNIQUE. 1.00 s startup begins with shared jump; downward kick 0.20 s; landing recovery 1.30 s | one-shot | 2.50 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `iris_wall_plant` | shared girl rig | Iris, Noa | traversal | SHARED: Iris, Noa. I4 wall plant and coil | one-shot | 0.60 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `iris_hover` | shared girl rig | Iris | locomotion | UNIQUE | loop | 1.50 | n | `boss-sector2-iris.md` §4, §9 | needed |
| `conductor_overhead_cast` | shared girl rig | Astra, Iris, Vela | cinematic | SHARED: Astra, Iris, Vela. Conductor disc raise. Iris I5 ring trap reuses it, retimed to 1.20 / 0.10 / 1.10 s. Deliver in P1 so Iris does not wait for P2 | one-shot | 3.20 | n | `boss-sector3-astra.md` §7.1, §9; `boss-sector2-iris.md` §9 | needed |
| `hero_wallrun_l` | hero | Hero | traversal | UNIQUE. Wall on the hero's left; up to 1.60 s in game. **Overlap:** `Hero_WallRun` (Unity, `71f01fe`) can stand in; current clip is for a wall on the right; author this left-side clip separately and do not mirror | loop | 0.60 | n | GDD §5.1; `player-controller-tuning.md` §5 | needed |
| `hero_wallrun_r` | hero | Hero | traversal | UNIQUE. Wall on the hero's right; author separately. **Overlap:** `Hero_WallRun` (Unity, `71f01fe`) can stand in; current clip is 0.67 s; planned length 0.60 s | loop | 0.60 | n | GDD §5.1; `player-controller-tuning.md` §5 | needed |
| `hero_walljump_l` | hero | Hero | traversal | UNIQUE. Push off a left-hand wall. **Overlap:** `Hero_WallJump` (Unity, `71f01fe`) can stand in; current clip is for a wall on the right; author this left-side clip separately and do not mirror | one-shot | 0.38 | n | GDD §5.1 | needed |
| `hero_walljump_r` | hero | Hero | traversal | UNIQUE. Push off a right-hand wall; author separately. **Overlap:** `Hero_WallJump` (Unity, `71f01fe`) can stand in; current clip is 0.80 s; planned length 0.38 s | one-shot | 0.38 | n | GDD §5.1 | needed |
| `hero_cliffdive_start` | hero | Hero | traversal | UNIQUE. Tuck into the dive. **Overlap:** `Hero_CliffDive` (Unity, `71f01fe`) can stand in; current clip is 0.40 s; planned length 0.10 s | one-shot | 0.10 | n | GDD §5.1 | needed |
| `hero_cliffdive` | hero | Hero | traversal | UNIQUE. **Overlap:** `Hero_CliffDive_Loop` (Unity, `71f01fe`) can stand in; current clip is 0.53 s; planned length 1.00 s | loop | 1.00 | n | GDD §5.1 | needed |
| `hero_self_catch` | hero | Hero | traversal | UNIQUE. Open the body, 3 m forward; then blend to hero_fall. **Overlap:** `Hero_SelfCatch` (Unity, `71f01fe`) can stand in; current clip is 1.00 s and includes a landing; planned length 0.30 s | one-shot | 0.30 | n | GDD §5.1 | needed |
| `Hero_WallRun` | hero | Hero | traversal | UNIQUE. **P1.** Wall run, wall on the hero's right. Temporary stand-in for `hero_wallrun_r`; unlocked by the Sector 2 boss | loop | 0.67 | n | `docs/anim-refs/hero_wall_run.md` | EXISTS — Unity `Assets/_Game/Characters/Protagonist/Animations/Hero_WallRun.fbx`; added in `71f01fe` |
| `Hero_WallJump` | hero | Hero | traversal | UNIQUE. **P1.** Push off a wall on the hero's right. Temporary stand-in for `hero_walljump_r` | one-shot | 0.80 | n | `docs/anim-refs/hero_wall_jump.md` | EXISTS — Unity `Assets/_Game/Characters/Protagonist/Animations/Hero_WallJump.fbx`; added in `71f01fe` |
| `Hero_CliffDive` | hero | Hero | traversal | UNIQUE. **P1.** Tuck into the cliff dive. Temporary stand-in for `hero_cliffdive_start` | one-shot | 0.40 | n | `docs/anim-refs/hero_cliff_dive.md` | EXISTS — Unity `Assets/_Game/Characters/Protagonist/Animations/Hero_CliffDive.fbx`; added in `71f01fe` |
| `Hero_CliffDive_Loop` | hero | Hero | traversal | UNIQUE. **P1.** Follows `Hero_CliffDive`. Temporary stand-in for `hero_cliffdive` | loop | 0.53 | n | `docs/anim-refs/hero_cliff_dive.md` | EXISTS — Unity `Assets/_Game/Characters/Protagonist/Animations/Hero_CliffDive_Loop.fbx`; added in `71f01fe` |
| `Hero_SelfCatch` | hero | Hero | traversal | UNIQUE. **P1.** Airborne catch, then landing; split or blend for a variable-length descent. Temporary stand-in for `hero_self_catch` | one-shot | 1.00 | n | `docs/anim-refs/hero_self_catch.md` | EXISTS — Unity `Assets/_Game/Characters/Protagonist/Animations/Hero_SelfCatch.fbx`; added in `71f01fe` |
| `hero_hard_land` | hero | Hero | react | UNIQUE. Missed self-catch on a marked hard floor | one-shot | 0.50 | n | GDD §5.1 | needed |
| `hero_ability_wheelstep_1` | hero | Hero | attack | REUSED-WITH-RETARGET: iris_cartwheel_palm_spin; retarget to hero, retain right-hand katana. Startup 0.15 s | one-shot | 0.30 | n | GDD §10.2; `boss-sector2-iris.md` §9 | needed |
| `hero_ability_wheelstep_2` | hero | Hero | attack | REUSED-WITH-RETARGET: iris_cartwheel_rising_heel; retarget to hero. Second kick 0.30 s after the first | one-shot | 0.45 | n | GDD §10.2; `boss-sector2-iris.md` §9 | needed |
| `hero_quickdraw_air` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_quickdraw; airborne lower body. Within 0.50 s after a wall jump | one-shot | 0.65 | n | GDD §4.8 | placeholder OK |
| `hero_riposte` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_light_1; shortened startup. Level 6; startup 0.08 s | one-shot | 0.40 | n | GDD §10.5 | needed |
| `hero_printer_refine` | hero | Hero | cinematic | REUSED-WITH-RETARGET: hero_gear_tear; hold extended left hand. Astral left hand over the printer | one-shot | 2.00 | n | GDD §10.3 | placeholder OK |

### P2 — Astra, Titan and Heptarch Engine

| Clip id | Rig | Owner character(s) | Type | Usage | Loop / one-shot | Length (s) | Root motion | Source doc | Status |
|---|---|---|---|---|---|---:|---|---|---|
| `conductor_idle` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela. Human-scale hover | loop | 2.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_glide_f` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela | loop | 1.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_glide_b` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela | loop | 1.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_glide_l` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela | loop | 1.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_glide_r` | shared girl rig | Astra, Vela | locomotion | REUSED-WITH-RETARGET: conductor_glide_l; mirrored with prop corrected | loop | 1.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_backstep` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela | one-shot | 0.50 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_intro_turn` | shared girl rig | Astra, Vela | cinematic | SHARED: Astra, Vela. Turn away from the core | one-shot | 3.20 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_bolt_charge` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela. Vela gravity slam reuses the bolt-charge pose | one-shot | 0.80 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_bolt_launch` | shared girl rig | Astra | attack | UNIQUE. Repeat for bolts 2 and 3 | one-shot | 0.45 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_bolt_recover` | shared girl rig | Astra | attack | UNIQUE | one-shot | 0.80 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_lance_aim` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela. Vela prism beams, retimed | one-shot | 0.90 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_lance_fire` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela. Fire and recover | one-shot | 1.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `conductor_pull_wave` | shared girl rig | Astra | attack | UNIQUE | one-shot | 2.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_growth_absorb` | shared girl rig | Astra, Vela | cinematic | SHARED: Astra, Vela. P1→P2, from 0.90 to 6.40 s; core locks in at 1.72 s; growth ends at 3.30 s. Scale in code | one-shot | 5.50 | n | `boss-sector3-astra.md` §6.3, §9 | needed |
| `titan_shared_growth_rise` | shared girl rig | Astra, Vela | cinematic | SHARED: Astra, Vela. P2→P3; scale from about 8 m to 15 m in code | one-shot | 5.50 | n | `boss-sector3-astra.md` §6.3, §9 | needed |
| `titan_shared_idle` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela | loop | 2.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_walk` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela | loop | 1.20 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_turn_l` | shared girl rig | Astra, Vela | locomotion | SHARED: Astra, Vela | one-shot | 0.80 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_turn_r` | shared girl rig | Astra, Vela | locomotion | REUSED-WITH-RETARGET: titan_shared_turn_l; mirrored, restore right-gauntlet pose. Right gauntlet must remain on the right arm | one-shot | 0.80 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_palm_sweep` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela | one-shot | 2.40 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_stomp` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela | one-shot | 2.42 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_punch_windup` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela. Right fist; also the second wind-up of the double punch | one-shot | 1.20 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_punch_approach` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela. 0.60 s real-time reference; Animator runs on scaled time during slow motion | one-shot | 0.60 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_punch_parried` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela | one-shot | 1.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_punch_impact` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela | one-shot | 0.30 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_punch_recover` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela. Double punch recovery retimes to 1.40 s | one-shot | 1.20 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_finger_flick` | shared girl rig | Astra, Vela | attack | SHARED: Astra, Vela. 1.00 s startup; shockwave travels separately in VFX | one-shot | 2.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_hitreact` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela. Additive giant flinch | one-shot | 0.40 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_stagger` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela | one-shot | 1.50 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_kneel_gauntlet_down` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela. Was Titan_KneelGauntletDown | one-shot | 0.50 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_kneel_loop` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela | loop | 1.00 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_stand` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela. Was Titan_StandFromKneel | one-shot | 0.60 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_deathblow_victim` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela | one-shot | 0.90 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_deathblow_victim_final` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela | one-shot | 0.90 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_shrink` | shared girl rig | Astra, Vela | cinematic | SHARED: Astra, Vela. Kneeling; scale in code; gear tear follows | one-shot | 1.20 | n | `boss-sector3-astra.md` §4, §6–§9 | needed |
| `titan_shared_defeat_loop` | shared girl rig | Astra, Vela | react | SHARED: Astra, Vela. Titan defeat loop after shrinking | loop | 2.00 | n | `boss-sector3-astra.md` build readiness, §9 | needed |
| `astra_intro` | shared girl rig | Astra | cinematic | UNIQUE. Disc spin and look up at the core | one-shot | 3.20 | n | `boss-sector3-astra.md` §7.1, §9 | placeholder OK |
| `hero_deathblow_titan` | hero | Hero | attack | UNIQUE. Diagonal cut into the gauntlet or engine core at 1.5 m; impact 0.40 s | one-shot | 0.90 | n | `boss-sector3-astra.md` §7.2, §9; `boss-final-heptarch.md` §9 | needed |
| `hero_spectacle_parry` | hero | Hero | react | UNIQUE. Shared by Titan and Heptarch giant punches | one-shot | 0.80 | n | `boss-sector3-astra.md` §4.2, §9; `boss-final-heptarch.md` §4.1 | needed |
| `hero_spectacle_knockback` | hero | Hero | react | UNIQUE. Shared by Titan and Heptarch giant punches | one-shot | 1.00 | n | `boss-sector3-astra.md` §9; `boss-final-heptarch.md` §4.1 | needed |
| `girl_shared_operator_idle` | shared girl rig | All 8 main girls | locomotion | REUSED-WITH-RETARGET: girl_shared_idle_combat; relaxed unarmed stance. Also the relaxed idle in the lounge and ending. Hologram flicker is a shader effect | loop | 2.00 | n | `boss-final-heptarch.md` §6.4, §9; `cinematic-spec.md` §2, §6 | placeholder OK |

#### P2 — Heptarch Engine rig (separate Generic rig)

The Heptarch Engine stays the final boss. Animate all four arms, blades, core housing and hatches on its own rig. The engine has no gear-tear or stripped-state clips.

| Clip id | Rig | Owner character(s) | Type | Usage | Loop / one-shot | Length (s) | Root motion | Source doc | Status |
|---|---|---|---|---|---|---:|---|---|---|
| `heptarch_idle` | engine | Heptarch Engine | locomotion | UNIQUE | loop | 2.00 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_walk` | engine | Heptarch Engine | locomotion | UNIQUE | loop | 1.20 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_turn_l` | engine | Heptarch Engine | locomotion | UNIQUE | one-shot | 0.80 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_turn_r` | engine | Heptarch Engine | locomotion | REUSED-WITH-RETARGET: heptarch_turn_l; mirrored if the engine is symmetric | one-shot | 0.80 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_step_center` | engine | Heptarch Engine | locomotion | UNIQUE | one-shot | 1.70 | n | `boss-final-heptarch.md` §7.1, §9 | needed |
| `heptarch_intro_powerup` | engine | Heptarch Engine | cinematic | UNIQUE. Shares the first 3.43 s with step to center | one-shot | 1.70 | n | `boss-final-heptarch.md` §7.1, §9 | needed |
| `heptarch_intro_arms_spread` | engine | Heptarch Engine | cinematic | UNIQUE. Spread four arms | one-shot | 3.43 | n | `boss-final-heptarch.md` §7.1, §9 | needed |
| `heptarch_blades_ready` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 0.70 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_blade_1` | engine | Heptarch Engine | attack | UNIQUE. Follows blades_ready | one-shot | 0.10 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_blade_2` | engine | Heptarch Engine | attack | UNIQUE. 0.50 s startup + 0.10 s active | one-shot | 0.60 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_blade_3` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 0.60 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_blade_4` | engine | Heptarch Engine | attack | UNIQUE. Delayed 0.85 s startup + 0.10 s active | one-shot | 0.95 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_blades_recover` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 0.90 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_laser_aim` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 1.10 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_laser_sweep` | engine | Heptarch Engine | attack | UNIQUE. 120° beam sweep | one-shot | 0.60 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_laser_recover` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 0.90 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_charge_crouch` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 1.00 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_charge` | engine | Heptarch Engine | attack | UNIQUE. Up to 22 m at 24 m/s | loop | 0.92 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_charge_skid` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 1.10 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_punch_windup` | engine | Heptarch Engine | attack | UNIQUE. Match timing and silhouettes of titan_shared_punch_windup; hand-key for four arms | one-shot | 1.20 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_punch_approach` | engine | Heptarch Engine | attack | UNIQUE. Match timing and silhouettes of titan_shared_punch_approach; hand-key for four arms | one-shot | 0.60 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_punch_parried` | engine | Heptarch Engine | attack | UNIQUE. Match timing and silhouettes of titan_shared_punch_parried; hand-key for four arms | one-shot | 1.00 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_punch_impact` | engine | Heptarch Engine | attack | UNIQUE. Match timing and silhouettes of titan_shared_punch_impact; hand-key for four arms | one-shot | 0.30 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_punch_recover` | engine | Heptarch Engine | attack | UNIQUE. Double punch: reuse punch clips, recovery 1.40 s; Match timing and silhouettes of titan_shared_punch_recover; hand-key for four arms | one-shot | 1.20 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_hitreact` | engine | Heptarch Engine | react | UNIQUE | one-shot | 0.40 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_stagger` | engine | Heptarch Engine | react | UNIQUE | one-shot | 1.50 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_kneel_core_down` | engine | Heptarch Engine | react | UNIQUE. Was Heptarch_KneelCoreDown | one-shot | 0.50 | n | `boss-final-heptarch.md` §7.2, §9 | needed |
| `heptarch_kneel_loop` | engine | Heptarch Engine | react | UNIQUE | loop | 1.00 | n | `boss-final-heptarch.md` §7.2, §9 | needed |
| `heptarch_stand` | engine | Heptarch Engine | react | UNIQUE | one-shot | 0.60 | n | `boss-final-heptarch.md` §7.2, §9 | needed |
| `heptarch_deathblow_victim` | engine | Heptarch Engine | react | UNIQUE | one-shot | 0.90 | n | `boss-final-heptarch.md` §7.2, §9 | needed |
| `heptarch_deathblow_victim_final` | engine | Heptarch Engine | react | UNIQUE | one-shot | 0.90 | n | `boss-final-heptarch.md` §7.2, §9 | needed |
| `heptarch_phase_transition` | engine | Heptarch Engine | cinematic | UNIQUE. Rise and re-arm after a non-final deathblow; can use heptarch_stand first | one-shot | 5.96 | n | `boss-final-heptarch.md` §6.3 | needed |
| `heptarch_shutdown` | engine | Heptarch Engine | react | UNIQUE. Collapse; hold last frame. No gear tear | one-shot | 1.60 | n | `boss-final-heptarch.md` §9; `cinematic-spec.md` §6.2 | needed |

The hero clips `hero_deathblow_titan`, `hero_spectacle_parry` and `hero_spectacle_knockback` cover both the Titan and the Heptarch Engine (`heptarch-build-order.md` steps 3–4). The Target double punch reuses the existing punch clips.

### P3 — Substitutes: Kaede, Rhea, Vela, Mireille, Noa

| Clip id | Rig | Owner character(s) | Type | Usage | Loop / one-shot | Length (s) | Root motion | Source doc | Status |
|---|---|---|---|---|---|---:|---|---|---|
| `kaede_draw` | shared girl rig | Kaede | attack | UNIQUE. K1, K2a, K2c, K3, K5 and K6; hold the starting pose for delayed draws | one-shot | 1.50 | n | `boss-slot1-kaede.md` §4, §9 | needed |
| `kaede_resheath` | shared girl rig | Kaede | attack | UNIQUE. Fit inside follow-up startup and recovery; also intro and phase transition upper-body layer | one-shot | 0.20 | n | `boss-slot1-kaede.md` §9 | needed |
| `hero_ability_foldstep` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_quickdraw; cut portion only, blink VFX. Kaede; blink then one cut | one-shot | 0.35 | n | GDD §10.2; `boss-slot1-kaede.md` §9 | needed |
| `rhea_intro` | shared girl rig | Rhea | cinematic | UNIQUE. Ignite furnace and knock gauntlets together | one-shot | 3.00 | n | `boss-sector2-rhea.md` build readiness, §9 | needed |
| `rhea_piston_jab` | shared girl rig | Rhea | attack | UNIQUE. Overdrive flurry reuses this jab; mirror alternate punches in Unity and move the gauntlets to the matching hands | one-shot | 0.80 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_hook` | shared girl rig | Rhea | attack | UNIQUE | one-shot | 1.73 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_uppercut` | shared girl rig | Rhea | attack | UNIQUE. Cocked pose is the stop-time hold | one-shot | 2.00 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_ground_slam` | shared girl rig | Rhea | attack | UNIQUE | one-shot | 2.50 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_grab_start` | shared girl rig | Rhea | attack | UNIQUE. 0.80 s startup, 0.10 s active, 1.10 s miss recovery | one-shot | 2.00 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_grab_toss` | shared girl rig | Rhea | attack | UNIQUE | one-shot | 0.50 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_overdrive_final` | shared girl rig | Rhea | attack | UNIQUE. Earlier flurry punches reuse rhea_piston_jab | one-shot | 2.13 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_vent_burst` | shared girl rig | Rhea | attack | UNIQUE | one-shot | 1.80 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `rhea_phase_transition` | shared girl rig | Rhea | cinematic | UNIQUE. Hop back, open furnace, vent, raise fists | one-shot | 2.10 | n | `boss-sector2-rhea.md` build readiness, §9 | needed |
| `hero_rhea_grabbed` | hero | Hero | react | UNIQUE. Lift and toss 0.50 s, then short landing | one-shot | 0.70 | n | `boss-sector2-rhea.md` §4, §9 | needed |
| `hero_ability_foundry_piston` | hero | Hero | attack | REUSED-WITH-RETARGET: rhea_piston_jab; retarget to the hero's astral left hand. Rhea; startup 0.25 s | one-shot | 0.60 | n | GDD §10.2 | needed |
| `vela_puck_toss` | shared girl rig | Vela | attack | UNIQUE. Gravity well and gadget deployment | one-shot | 0.80 | n | `boss-slot3-vela.md` §4, §9 | needed |
| `vela_repair` | shared girl rig | Vela | react | UNIQUE. Full body at human scale; upper-body layer over titan_shared_kneel_loop in Titan phases | loop | 2.00 | n | `boss-slot3-vela.md` §9 | needed |
| `vela_lantern_raise` | shared girl rig | Vela | attack | REUSED-WITH-RETARGET: conductor_lance_aim; upper-body lantern-raise layer | one-shot | 0.90 | n | `boss-slot3-vela.md` §9 | placeholder OK |
| `hero_ability_field_prism` | hero | Hero | attack | REUSED-WITH-RETARGET: vela_puck_toss; astral left hand. Vela; Target tier. Held until P3 with Vela's kit | one-shot | 0.50 | n | GDD §10.2 | placeholder OK |
| `mireille_arm_guard` | shared girl rig | Mireille | locomotion | REUSED-WITH-RETARGET: girl_shared locomotion; right-arm rapier guard layer. Required so the two-handed glaive grip does not remain | loop | 2.00 | n | `boss-slot1-mireille.md` §9 | needed |
| `mireille_pirouette` | shared girl rig | Mireille | attack | UNIQUE. Split into M2a and M2b; M2c turns the other way below the weapon arm, rapier stays in right hand | one-shot | 1.60 | n | `boss-slot1-mireille.md` §4, §9 | needed |
| `mireille_en_garde` | shared girl rig | Mireille | react | UNIQUE. Entry, 1.20 s hold and 0.80 s recovery; no telegraph | one-shot | 2.00 | n | `boss-slot1-mireille.md` §4, §9 | needed |
| `hero_ability_second_step` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_dash_strike; straight thrust. Mireille; echo at 0.40 s is VFX | one-shot | 0.50 | n | GDD §10.2; `boss-slot1-mireille.md` §9 | needed |
| `noa_quickdraw_shot` | shared girl rig | Noa | attack | UNIQUE | one-shot | 1.70 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_intro` | shared girl rig | Noa | cinematic | UNIQUE. Hat tip and draw revolvers | one-shot | 3.00 | n | `boss-slot2-noa.md` build readiness | needed |
| `noa_pointblank_shot` | shared girl rig | Noa | attack | UNIQUE. N2c and N4b; N7 reuses it unmirrored and mirrored for the other revolver | one-shot | 1.50 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_spray` | shared girl rig | Noa | attack | UNIQUE | one-shot | 1.30 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_lasso` | shared girl rig | Noa | attack | UNIQUE. Left-hand spin and throw: 1.10 s startup + 0.12 s active | one-shot | 1.22 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_lasso_pull` | shared girl rig | Noa | attack | UNIQUE. Pull and release; also the miss recovery | one-shot | 1.20 | n | `boss-slot2-noa.md` §4, build readiness | needed |
| `noa_twin_shot_left` | shared girl rig | Noa | attack | REUSED-WITH-RETARGET: noa_quickdraw_shot; mirrored for the left revolver. N5b; both hands carry revolvers | one-shot | 1.60 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_reload` | shared girl rig | Noa | locomotion | UNIQUE | one-shot | 1.50 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_phase_transition` | shared girl rig | Noa | cinematic | UNIQUE. Spring back and spin revolvers | one-shot | 2.10 | n | `boss-slot2-noa.md` build readiness | needed |
| `hero_ability_catchline` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_scrap_intake; full-body throw and pull. Noa; astral left hand fires the tether | one-shot | 0.60 | n | GDD §10.2; `boss-slot2-noa.md` §12 | needed |

### P4 — Cinematics and Target/stretch extras

| Clip id | Rig | Owner character(s) | Type | Usage | Loop / one-shot | Length (s) | Root motion | Source doc | Status |
|---|---|---|---|---|---|---:|---|---|---|
| `girl_shared_speak` | shared girl rig | All 8 main girls | cinematic | SHARED: All 8 main girls. Upper-body speaking gesture for kidnapping claims and operator holograms; no lip-sync | one-shot | 1.50 | n | `cinematic-spec.md` §3–§4; `boss-final-heptarch.md` §9 | placeholder OK |
| `girl_shared_operator_assist` | shared girl rig | All 8 main girls | attack | REUSED-WITH-RETARGET: conductor_bolt_launch; neutral hand cast. One cast for all three operator archetypes | one-shot | 1.20 | n | `boss-final-heptarch.md` §6.4, §9 | needed |
| `hero_idle_unarmed` | hero | Hero | cinematic | UNIQUE. Only idle integrated in Unity; hair picker and lounge before T0. Same clip is also in protagonist_rigged_idle.fbx | loop | 17.58 | n | `cinematic-spec.md` §2; Unity | EXISTS — Unity Assets/_Game/Characters/Protagonist/protagonist_rigged_idle_hairslot.fbx |
| `hero_look_up` | hero | Hero | cinematic | UNIQUE. Can be a procedural head turn | one-shot | 1.50 | n | `cinematic-spec.md` §2.3 | placeholder OK |
| `lian_sweet` | shared girl rig | Lian | cinematic | UNIQUE. Formal nod, hand over chest | one-shot | 3.50 | n | `cinematic-spec.md` §2.4–§2.5 | needed |
| `lian_reunion` | shared girl rig | Lian | cinematic | UNIQUE. Relaxes a formal salute into an open hand | one-shot | 4.00 | n | `cinematic-spec.md` §6.3 | needed |
| `rhea_sweet` | shared girl rig | Rhea | cinematic | UNIQUE. Open-handed wave | one-shot | 3.50 | n | `cinematic-spec.md` §2.4–§2.5 | needed |
| `rhea_reunion` | shared girl rig | Rhea | cinematic | UNIQUE. Raises a fist for a cheerful bump, then lowers it | one-shot | 4.00 | n | `cinematic-spec.md` §6.3 | needed |
| `astra_sweet` | shared girl rig | Astra | cinematic | UNIQUE. Small smile while her astrolabe disc settles | one-shot | 3.50 | n | `cinematic-spec.md` §2.4–§2.5 | needed |
| `astra_reunion` | shared girl rig | Astra | cinematic | REUSED-WITH-RETARGET: astra_sweet; touch the astrolabe. Touches her astrolabe | one-shot | 4.00 | n | `cinematic-spec.md` §6.3 | placeholder OK |
| `noa_sweet` | shared girl rig | Noa | cinematic | UNIQUE. Two-finger salute; reuse, retimed, as her reunion gesture (Cinematic §6.3): same two-finger salute | one-shot | 3.50 | n | `cinematic-spec.md` §2.4–§2.5 | needed |
| `kaede_sweet` | shared girl rig | Kaede | cinematic | UNIQUE. Small polite bow; reuse, retimed, as her reunion gesture (Cinematic §6.3): soft bow | one-shot | 3.50 | n | `cinematic-spec.md` §2.4–§2.5 | needed |
| `iris_sweet` | shared girl rig | Iris | cinematic | UNIQUE. Quick bounce and wave; reuse, retimed, as her reunion gesture (Cinematic §6.3): small happy bounce | one-shot | 3.50 | n | `cinematic-spec.md` §2.4–§2.5 | needed |
| `vela_glasses` | shared girl rig | Vela | cinematic | UNIQUE. Pushes up glasses; also Vela's Target intro and reunion; reuse, retimed, as her reunion gesture (Cinematic §6.3): adjusts glasses | one-shot | 3.50 | n | `cinematic-spec.md` §2.4, §6.3; `boss-slot3-vela.md` §9 | needed |
| `mireille_sweet` | shared girl rig | Mireille | cinematic | UNIQUE. Small ballet step and curtsy; reuse, retimed, as her reunion gesture (Cinematic §6.3): repeats small curtsy | one-shot | 3.50 | n | `cinematic-spec.md` §2.4–§2.5 | needed |
| `girl_shared_look_around` | shared girl rig | All 8 main girls | cinematic | SHARED: All 8 main girls. Chosen girl looks between rivals | one-shot | 3.00 | n | `cinematic-spec.md` §3.2 | placeholder OK |
| `girl_shared_signal_capture` | shared girl rig | All 8 main girls | cinematic | SHARED: All 8 main girls. Operator raises a hand toward the ceiling | one-shot | 1.00 | n | `cinematic-spec.md` §3.2 | placeholder OK |
| `girl_shared_captured` | shared girl rig | All 8 main girls | cinematic | SHARED: All 8 main girls. Hands at chest height, looking toward the hero; drone and light field carry her down | loop | 1.80 | n | `cinematic-spec.md` §3.2 | needed |
| `hero_capture_reach` | hero | Hero | cinematic | UNIQUE. Half step forward, extend astral left hand; unarmed | one-shot | 2.40 | n | `cinematic-spec.md` §3.2 | needed |
| `hero_capture_resolve` | hero | Hero | cinematic | UNIQUE. Lower left hand, turn, close fist | one-shot | 1.80 | n | `cinematic-spec.md` §3.2 | needed |
| `hero_reunion_nod` | hero | Hero | cinematic | UNIQUE. Turn slightly toward her; nod at 10.0 s | one-shot | 1.00 | n | `cinematic-spec.md` §6.2 | placeholder OK |
| `girl_shared_mask_slip` | shared girl rig | All 8 main girls | cinematic | SHARED: All 8 main girls. Shared by all chosen girls. Smile changes over 0.60 s, neat head tilt at 16.60 s, then hold still; facial blend shapes plus body hold | one-shot | 5.00 | n | `cinematic-spec.md` §6.2 | needed |
| `hero_ability_pocket_astrolabe` | hero | Hero | attack | REUSED-WITH-RETARGET: conductor_lance_fire; astral left hand. Astra; Target | one-shot | 0.60 | n | GDD §10.2 | placeholder OK |
| `hero_air_parry` | hero | Hero | react | REUSED-WITH-RETARGET: hero_parry; airborne lower body | one-shot | 0.20 | n | GDD §4.2 | placeholder OK |
| `hero_lasso_pulled` | hero | Hero | react | UNIQUE. Noa lasso; temporary fallback: hero_hit_light | one-shot | 0.30 | n | `boss-slot2-noa.md` §12.1 | needed |
| `hero_grind_rail` | hero | Hero | traversal | UNIQUE | loop | 1.00 | n | GDD §5; `player-controller-tuning.md` §6 | needed |
| `hero_sprint` | hero | Hero | locomotion | REUSED-WITH-RETARGET: hero_run; faster cadence and deeper lean | loop | 0.45 | n | GDD §5; `player-controller-tuning.md` §1 | placeholder OK |
| `hero_slide` | hero | Hero | traversal | UNIQUE. Stretch | one-shot | 0.45 | n | GDD §5; `player-controller-tuning.md` §6 | placeholder OK |
| `iris_perch` | shared girl rig | Iris | locomotion | UNIQUE | loop | 2.00 | n | `boss-sector2-iris.md` §4, §9 | placeholder OK |
| `iris_taunt` | shared girl rig | Iris | cinematic | UNIQUE | one-shot | 1.50 | n | `boss-sector2-iris.md` §4, §9 | placeholder OK |
| `iris_pose_unique` | shared girl rig | Iris | cinematic | UNIQUE. Unique intro or phase pose | one-shot | 2.00 | n | `boss-sector2-iris.md` §4, §9 | placeholder OK |
| `kaede_reverse_draw` | shared girl rig | Kaede | attack | UNIQUE. Keep sheath on left hip and blade in right hand | one-shot | 1.30 | n | `boss-slot1-kaede.md` §9 | placeholder OK |
| `kaede_spin_slash` | shared girl rig | Kaede | attack | UNIQUE | one-shot | 2.20 | n | `boss-slot1-kaede.md` §4, §9 | placeholder OK |
| `kaede_rear_arrival` | shared girl rig | Kaede | locomotion | UNIQUE | one-shot | 0.30 | n | `boss-slot1-kaede.md` §9 | placeholder OK |
| `kaede_bow` | shared girl rig | Kaede | cinematic | UNIQUE | one-shot | 1.50 | n | `boss-slot1-kaede.md` §9 | placeholder OK |
| `vela_talk` | shared girl rig | Vela | cinematic | REUSED-WITH-RETARGET: girl_shared_speak; Vela gesture | one-shot | 1.50 | n | `boss-slot3-vela.md` §9 | placeholder OK |
| `mireille_idle_ballet` | shared girl rig | Mireille | locomotion | UNIQUE | loop | 2.00 | n | `boss-slot1-mireille.md` §9 | placeholder OK |
| `mireille_turning_thrust` | shared girl rig | Mireille | attack | UNIQUE | one-shot | 1.00 | n | `boss-slot1-mireille.md` §4, §9 | placeholder OK |
| `mireille_leap_lunge` | shared girl rig | Mireille | attack | UNIQUE | one-shot | 2.30 | n | `boss-slot1-mireille.md` §4, §9 | placeholder OK |
| `mireille_salute` | shared girl rig | Mireille | cinematic | UNIQUE | one-shot | 2.67 | n | `boss-slot1-mireille.md` §9 | placeholder OK |
| `mireille_dance_walk` | shared girl rig | Mireille | locomotion | UNIQUE. Optional gliding dance walk | loop | 1.00 | n | `boss-slot1-mireille.md` §9 | placeholder OK |
| `noa_wall_kick` | shared girl rig | Noa | attack | REUSED-WITH-RETARGET: iris_wall_plant + iris_cartwheel_palm_spin; prop tweak | one-shot | 2.45 | n | `boss-slot2-noa.md` §4, §12.1 | placeholder OK |
| `noa_pistol_whip_left` | shared girl rig | Noa | attack | REUSED-WITH-RETARGET: lian_glaive_combo_1; mirrored for the left revolver | one-shot | 0.50 | n | `boss-slot2-noa.md` §4, §12.1 | placeholder OK |
| `noa_front_kick` | shared girl rig | Noa | attack | UNIQUE | one-shot | 0.40 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_slide_heel` | shared girl rig | Noa | attack | UNIQUE | one-shot | 1.90 | n | `boss-slot2-noa.md` §4, §12.1 | needed |
| `noa_taunt_revolver` | shared girl rig | Noa | cinematic | UNIQUE | one-shot | 1.50 | n | `boss-slot2-noa.md` §12.1 | placeholder OK |
| `noa_taunt_hat` | shared girl rig | Noa | cinematic | UNIQUE | one-shot | 1.50 | n | `boss-slot2-noa.md` §12.1 | placeholder OK |
| `miyako_curse_bolt` | shared girl rig | Miyako | attack | REUSED-WITH-RETARGET: conductor_bolt_charge + conductor_bolt_launch; staff prop. Approved stretch Sector 4; M2, M4, M7 | one-shot | 1.20 | n | GDD §6.5 | placeholder OK |
| `miyako_staff_strike` | shared girl rig | Miyako | attack | REUSED-WITH-RETARGET: lian_glaive_combo_1; staff prop. Approved stretch Sector 4; M1; M5 and M8 with retiming | one-shot | 1.20 | n | GDD §6.5 | placeholder OK |
| `miyako_heal` | shared girl rig | Miyako | attack | UNIQUE. Approved stretch Sector 4; M3; M9 retimed to 2.00 s | one-shot | 2.50 | n | GDD §6.5 | placeholder OK |
| `miyako_sweet` | shared girl rig | Miyako | cinematic | UNIQUE. Approved stretch Sector 4; required for her chosen-girl scenes because she is pickable; looks away, then nods | one-shot | 3.50 | n | `cinematic-spec.md` §2.4 | placeholder OK |
| `miyako_reunion` | shared girl rig | Miyako | cinematic | UNIQUE. Approved stretch Sector 4; required for her chosen-girl scenes because she is pickable; taps staff and checks the hero from a distance | one-shot | 4.00 | n | `cinematic-spec.md` §6.3 | placeholder OK |
| `hero_ability_lantern_exchange` | hero | Hero | attack | REUSED-WITH-RETARGET: hero_scrap_intake. Miyako; stretch | one-shot | 0.60 | n | GDD §10.2 | placeholder OK |
| `miyako_lantern_burst` | shared girl rig | Miyako | attack | REUSED-WITH-RETARGET: `miyako_heal` start pose; plant the staff. **P4. FLAG — PROPOSED addition** from the approved Miyako spec §7.1; M6 lantern burst. Adapt, or use a placeholder | one-shot | 2.20 | n | `sector4-miyako-stretch-spec.md` §4.4, §7.1 | placeholder OK |
| `miyako_intro` | shared girl rig | Miyako | cinematic | UNIQUE. **P4. FLAG — PROPOSED addition** from the approved Miyako spec §7.1; taps staff at 1.00 s, holds ready pose. Retry uses the first part, retimed. Fallback: `girl_shared_idle_combat` | one-shot | 6.00 | n | `sector4-miyako-stretch-spec.md` §4.6, §7.1; `cinematic-spec.md` §11.3 | placeholder OK |
| `lian_horse_ride` | shared girl rig | Lian | cinematic | UNIQUE. Stretch horse entrance | loop | 2.00 | n | `boss1-duelist-spec.md` §9 | placeholder OK |
| `lian_horse_dismount` | shared girl rig | Lian | cinematic | UNIQUE. Stretch horse entrance | one-shot | 1.50 | n | `boss1-duelist-spec.md` §9 | placeholder OK |
| `horse_run` | mechanical horse | Mechanical horse | locomotion | UNIQUE. Stretch horse entrance; separate horse rig | loop | 0.60 | n | `boss1-duelist-spec.md` §9 | placeholder OK |
| `horse_stop` | mechanical horse | Mechanical horse | locomotion | UNIQUE. Stretch horse entrance; separate horse rig | one-shot | 1.00 | n | `boss1-duelist-spec.md` §9 | placeholder OK |
| `horse_leave` | mechanical horse | Mechanical horse | locomotion | UNIQUE. Stretch horse entrance; separate horse rig | one-shot | 1.00 | n | `boss1-duelist-spec.md` §9 | placeholder OK |

#### P4 — Heptarch Engine rig (separate Generic rig)

| Clip id | Rig | Owner character(s) | Type | Usage | Loop / one-shot | Length (s) | Root motion | Source doc | Status |
|---|---|---|---|---|---|---:|---|---|---|
| `heptarch_missile_open` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 1.00 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_missile_launch` | engine | Heptarch Engine | attack | UNIQUE. 4 missiles, 0.30 s apart | one-shot | 0.90 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_missile_close` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 0.80 | n | `boss-final-heptarch.md` §4, §9 | needed |
| `heptarch_summon_hatch` | engine | Heptarch Engine | attack | UNIQUE | one-shot | 1.50 | n | `boss-final-heptarch.md` §4, §9 | needed |

## Totals

Each clip id is counted once. The usage columns and the work columns are two different partitions of the same clips.

- **Author new:** a new clip, whether UNIQUE or SHARED.
- **Adapt:** a REUSED-WITH-RETARGET clip, or an existing mockup clip that must be imported, retargeted and retimed.
- **Reuse as-is:** the Unity idle and the five hero parkour clips from `71f01fe` need no new animation work. The parkour clips still need Animator wiring and validation in Unity. Playing a shared clip on another character adds no delivery and is not counted again.

### Per priority tier

| Tier | Total | UNIQUE | SHARED | REUSED-WITH-RETARGET | Author new | Adapt derived clip | Adapt existing mockup | EXISTS in Unity | Status: needed | Status: placeholder OK |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| P0 | 69 | 38 | 28 | 3 | 45 | 3 | 21 | 0 | 45 | 3 |
| P1 | 38 | 23 | 5 | 10 | 23 | 10 | 0 | 5 | 30 | 3 |
| P2 | 74 | 39 | 31 | 4 | 70 | 4 | 0 | 0 | 72 | 2 |
| P3 | 33 | 25 | 0 | 8 | 25 | 8 | 0 | 0 | 31 | 2 |
| P4 | 64 | 47 | 5 | 12 | 51 | 12 | 0 | 1 | 23 | 40 |
| **All** | 278 | 172 | 69 | 37 | 214 | 37 | 21 | 6 | 201 | 50 |

### Per character

The first columns count each clip under one owner, so they add up to the overall total. **Uses in total** counts every clip the character plays, including shared clips owned elsewhere; that column overlaps between characters. Hero abilities are counted under Hero.

| Character | Owned clips | UNIQUE | SHARED | REUSED-WITH-RETARGET | Author new | Adapt (derived + mockup) | EXISTS in Unity | Uses in total |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Hero | 83 | 63 | 0 | 20 | 36 | 41 | 6 | 83 |
| Shared girl base | 60 | 0 | 55 | 5 | 55 | 5 | 0 | — |
| Lian | 19 | 9 | 10 | 0 | 19 | 0 | 0 | 46 |
| Iris | 13 | 9 | 3 | 1 | 12 | 1 | 0 | 44 |
| Astra | 7 | 5 | 1 | 1 | 6 | 1 | 0 | 62 |
| Heptarch Engine | 37 | 36 | 0 | 1 | 36 | 1 | 0 | 37 |
| Kaede | 7 | 7 | 0 | 0 | 7 | 0 | 0 | 36 |
| Rhea | 12 | 12 | 0 | 0 | 12 | 0 | 0 | 42 |
| Vela | 5 | 3 | 0 | 2 | 3 | 2 | 0 | 62 |
| Mireille | 9 | 8 | 0 | 1 | 8 | 1 | 0 | 41 |
| Noa | 16 | 13 | 0 | 3 | 13 | 3 | 0 | 50 |
| Miyako | 7 | 4 | 0 | 3 | 4 | 3 | 0 | 7 |
| Mechanical horse | 3 | 3 | 0 | 0 | 3 | 0 | 0 | 3 |
| **All** | 278 | 172 | 69 | 37 | 214 | 58 | 6 | — |

### Estimated production workload

- **Whole list:** 278 clips. About **214** need new authoring and **58** can be adapted (37 derived from other clips, 21 from the existing mockup); **6** are already in Unity.
- **Default path, P0–P2:** 181 clips: **138** new, **38** adapted, **5** already in Unity. The integrated Unity idle is counted under P4 with the lounge clips, but it is available now as a temporary hero idle.
- If Mixamo or another animation library is used, about **35** of the new clips could start from library motion, mainly locomotion, basic jumps, unarmed hits and simple gestures. Cleanup and hand placement are still required.
- **33** of the new clips are marked placeholder OK and can be deferred. REX MODE chose full scope with no cuts, so they remain in the list.

## Existing assets checked

| Asset on `claude-mode` | What exists | Use here |
|---|---|---|
| `Assets/_Game/Characters/Protagonist/Protagonist.controller` and `Assets/_Game/Resources/Protagonist.controller` | Identical controllers with one Idle state, using the hair-slot idle | Hero |
| `Assets/_Game/Characters/Protagonist/protagonist_rigged_idle_hairslot.fbx` and `protagonist_rigged_idle.fbx` | One looping `Idle`, 17.58 s, duplicated across two exports | `hero_idle_unarmed`; temporary combat idle |
| `Assets/_Game/Characters/Protagonist/protagonist_rigged.fbx` and `protagonist_rigged_hairslot.fbx` | Humanoid models, no animation | Hero rig |
| `hero-animation-mockup/fbx/HeroRobot.fbx` | 23 hero clips at 60 FPS, in place | Listed above as EXISTS — mockup. The extra `Attack_Light1_Whiff` is not required by the current moveset |
| `hero-animation-mockup/fbx/MobRobot.fbx` | 12 mob robot clips | Squad robots; not boss clips |
| `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/` | Meshy `Walking` (1.03 s) and `Running` (0.63 s); the base FBX only has a one-frame rest pose | Robot infiltrator only; not counted as hero or boss clips |
| `Assets/_Game/Characters/Protagonist/Animations/` | Five P1 parkour clips added in **`71f01fe`**, unchanged at **`ee93c44`**: `Hero_WallRun.fbx`, `Hero_WallJump.fbx`, `Hero_CliffDive.fbx`, `Hero_CliffDive_Loop.fbx` and `Hero_SelfCatch.fbx`, with `.events.json` sidecars. At `ee93c44`, nothing references their GUIDs | Hero; five separate rows in P1 |

Later commit **`16113e7`** added ten more P0 hero clips under their existing list ids: `hero_dash_b`, `hero_dash_f`, `hero_dash_l`, `hero_dash_r`, `hero_fall`, `hero_idle_combat`, `hero_jump`, `hero_land`, `hero_run` and `hero_walk`. Their rows and the totals above have not been resynchronized to that batch.

No standalone `.anim` files and no boss Animator Controllers were found. The EXISTS entries in GDD §4.7 refer to gameplay mechanics in the player controller, not to animation clips.

## Production notes

### Library and Mixamo

- `docs/team-plan.md` proposes **Mixamo / shared humanoid rigs** for animation. No Mixamo files are currently in the repo: the existing hero model comes from Tripo, the infiltrator motion comes from Meshy, and the mockup was scripted and exported through Blender. Mixamo is therefore a planned option, not an established pipeline.
- Good library candidates: relaxed and combat idles (with hand fixes), walks, runs, strafes, basic jump, fall and landing, ledge hang, hit reactions, knockdowns, kneeling, waves, bows and Noa's front kick. Use the project's own mockup clips first for the hero's basic attacks and defenses.
- Download library clips **in place**, import as Humanoid, and check every retarget on the target avatar. Record any library or AI tool used in `AI_DISCLOSURE.md`.

### Hand-keyed clips

- **Hero:** Reversed Tide and every draw or sheathe; astral-left-hand scrap intake, gear tear, printer and stolen abilities; light cuts and the rising heavy; left and right wall runs and wall jumps; cliff dive and self-catch; paired deathblows and the giant-punch parry.
- **Girls:** telegraphed attacks, especially red attacks, where the silhouette must read for the full warning (at least **0.80 s** for red, **0.33 s** for white). Key startup, active and recovery as separate segments so Unity can warp each one. Also hand-key Iris's acrobatics, Titan growth and shrink, Titan gauntlet-down, Kaede's iaido, Mireille's fencing and Noa's twin-revolver and lasso moves.
- **Engine:** hand-key all Heptarch clips on its Generic rig. The Titan punch clips are timing and silhouette references only; a standard humanoid does not have four arms.
- Use shared facial blend shapes for expressions, including the mask slip and the expressions named in the boss docs. They are not counted as body clips. Hair, coats and sashes are secondary motion and must not hide weapon tips or telegraphs.
- Switch weapons between hand and sheath sockets through animation events. Keep `OnDeathblowImpact` at **0.40 s**. The gear-tear outfit swap happens at **0.90 s** into the gear-tear clip; both outfits must use the same skeleton so the motion continues through the swap.

### Mirroring rule

- **Never mirror any hero clip**, in Blender, on import, or with Unity Animator mirror settings. The katana is always on his **left hip**, and his **right hand** draws it. His **left hand** is the astral hand. Mirroring swaps both. Ignore the inconsistent mirrored views in the turnaround sheet. His left and right dashes, strafes, wall runs and wall jumps are separate clips.
- Girls may mirror only where the result keeps each weapon in its correct hand. Locomotion strafes, Iris's identical rings and Noa's twin revolvers are acceptable if the props move to the matching hand.
- Kaede keeps her sheath on the left hip and draws with her right hand; Mireille holds her rapier in her right hand only. Rhea's two gauntlets allow mirrored alternating punches after moving the props. For Kaede K2b, prefer the original draw, retimed. For Mireille M2c, reverse only the lower body and torso.
- Titan clips must keep the Titan Core on the **right** gauntlet. When mirroring a Titan turn, fix the arms before export.

## Reconciliation with boss Build readiness lists

The Build readiness lists count only the new clips each boss adds beyond earlier shared clips. The comparison below uses the same basis and excludes hero stolen-ability clips unless the source count includes them. Every boss without its own clip for a move uses the shared clip named in the tables above.

| Boss | Source | Source count | This list | Result |
|---|---|---:|---:|---|
| Astra | `boss-sector3-astra.md` | 41 | 41 | **Match.** 15 Conductor and Astra intro clips, 23 Titan clips and 3 hero clips. `conductor_overhead_cast` is one of Astra's 41 but is delivered in P1 for Iris. Human-scale reactions, breaks and P1 deathblow reuse the P0 shared clips, following the newer Build readiness list rather than the larger 51-clip budget in Astra §9. |
| Iris | `boss-sector2-iris.md` | 8, plus 3 Target | 9, plus 3 Target | **Mismatch +1.** `iris_ring_throw_left` is listed separately so the modeler checks the mirrored second-ring throw. It can be a Unity mirror state instead. Iris also needs `conductor_overhead_cast`, counted under Astra, and two hero Wheelstep clips, which Iris §9 counts as zero. |
| Kaede | `boss-slot1-kaede.md` | 2, plus 4 Target | 2, plus 4 Target | **Match** for her own body clips. The hero's Foldstep Draw adaptation is an additional derived clip here. |
| Rhea | `boss-sector2-rhea.md` | Labelled 12; rows sum to 11 | 11 | **Mismatch in Rhea's own doc.** The rows list 10 Rhea clips and 1 hero grabbed clip. Correct the doc's total to 11, or identify the missing twelfth clip. Her shoulder ram still needs fists held to the chest, and alternate Overdrive punches need mirroring; neither is counted as a new clip in her doc. |
| Vela | `boss-slot3-vela.md` | 2 | 3 | **Mismatch +1.** The two new clips are the puck toss and repair. The lantern-raise layer is counted here as an adapted clip, although Vela counts it as zero. Her Titan clips are counted under Astra. The newer Build readiness list maps the gravity slam to Astra's bolt-charge pose and the wrench strike to Lian's leap landing; this list follows that mapping. |
| Mireille | `boss-slot1-mireille.md` | 2, plus 4 Target and 1 optional | 3, plus 5 Target | **Mismatch +1.** Pirouette and En Garde match. The right-arm guard layer is counted here as an adapted clip. The five Target clips include the optional dance walk. |
| Noa | `boss-slot2-noa.md` | 11, including Target | 13, including the same Target clips | **Mismatch +2.** This list follows her newer Build readiness list: intro and phase-transition clips were added, the lasso was split in two, and the pistol-whip and roundhouse now reuse other clips. The extras are two mirrored clips, `noa_twin_shot_left` and `noa_pistol_whip_left`, which can be Unity mirror states. Of the 11 source clips, 8 are in P3 and 3 Target clips are in P4 (front kick, sliding heel and hero pulled reaction). P4 also keeps Noa's two taunts from §12.1, which the Build readiness list omits. |
| Lian | `boss1-duelist-spec.md` §9 | 32 shared + 2 Lian body + 2 facial poses + 1 hero deathblow | 32 shared + 2 Lian body + 1 hero deathblow | **Match** for body clips. No separate Build readiness clip list; compared with §9. Facial poses are blend shapes and are not counted. The horse entrance remains stretch. |
| Miyako | `sector4-miyako-stretch-spec.md` §7.1 | 7, plus 1 hero ability | 7, plus 1 hero ability | **Match.** Five clips were already listed. Added **`miyako_lantern_burst`** and **`miyako_intro`**, both **FLAG — PROPOSED**, P4. No other Miyako clip named in that spec was missing. Her locomotion, reactions, phase transitions and gear-tear reuse shared clips, which add no new deliveries |
| Heptarch Engine | `boss-final-heptarch.md` §9 | 32 MVP engine clips + 4 Target engine clips | 33 P2 engine clips + 4 Target engine clips | **Mismatch +1.** No separate Build readiness clip list; compared with §9. Added `heptarch_phase_transition` for the rise and re-arm described in §6.3. |

## Gaps and conflicts found in the source docs

The moves below have no named clip in a source animation section. This document assigns each one a proposed clip or a fallback.

| Move or state | Gap | Resolution in this list |
|---|---|---|
| Hero jump, fall, landing, ledge grab and death | No clip in the mockup or Unity, and the GDD has the moves but no animation list | `hero_jump`, `hero_fall`, `hero_land`, `hero_mantle`, `hero_ledge_hang`, `hero_death` |
| Hero Reversed Tide quick draw | Starter move; neither the mockup nor Unity has a clip | `hero_quickdraw`, hand-keyed |
| Hero lock-on strafes, walking and void respawn | Movement rules exist without animation names | `hero_walk`, `hero_strafe_b`, `hero_strafe_l`, `hero_strafe_r`, `hero_respawn` |
| Hero double jump, wall run, wall jump, cliff dive, self-catch and hard landing | Tuning exists in GDD §5.1 and `player-controller-tuning.md` §5–§6, but there is no hero traversal clip list | P1 hero traversal clips; double-jump variants differ by VFX only |
| Level 3–6 unlocks | Light 4, charged heavy, aerial attacks and riposte have timings but no named animations | P0 Light 4 and P1 aerial, charged and riposte clips. Some recoveries are estimates because the GDD gives only startup |
| Wall jump → quick draw | GDD §4.8 allows Reversed Tide in the air only after a wall jump | `hero_quickdraw_air`; the ground clip is a temporary fallback |
| Scrap intake, gear tear, stripped state and printer | Only Rhea explicitly describes reusing a gear-tear reaction | Shared hero and girl gear-tear clips; stripped state reuses defeat clips on the same rig |
| Stolen abilities | Only Iris, Kaede and Mireille name the hero animation. Lian, Rhea, Noa, Astra and Vela describe ability functions but no dedicated hero clips | One hero clip per ability, mostly retargeted |
| Iris jump, landing and ring trap | Iris refers to a shared jump, a shared landing and a Conductor overhead cast; none is named in the earlier shared lists | Mapped to Lian's leap and landing clips and the Conductor disc raise |
| Mireille and Vela weapon layers | Both docs count their arm layers as zero new clips, but the layers still need to be made | Counted as adapted clips |
| Heptarch phase transition | §6.3 describes the engine rising and re-arming, but §9 lists no transition clip | `heptarch_phase_transition`; can be replaced by stretching `heptarch_stand` |
| Conductor reuse | Astra §9 says Vela reuses everything; the later Vela fight doc gives Vela her own attacks | Titan module remains shared; Vela's Phase 1 follows her own doc |
| Noa | Her earlier §12.1 animation list and her newer Build readiness list specify different clips for several attacks | Noa uses the shared break clips for knockdown and getting up; N7 shots reuse her other shot clips |
| Cinematics | MVP uses text cards, portraits and position lerps; character animation is Target | All dedicated story clips are P4. Rival steps reuse shared walks and backsteps |
| Miyako and Lian's horse entrance | Lian's horse entrance has no detailed animation timing | P4 clips. REX MODE approved Miyako on Jan 1, 2027 as the pickable ninth girl and the Sector 4 boss; her clips follow §7.1 of her approved spec. The horse entrance remains stretch |
| Squad robots, turrets and drones | Outside the hero-and-boss scope of this list | Not counted; schedule with the modeler's robot queue |

**Parkour overlap:** the five clips from `71f01fe` are counted as separate rows because their Unity names differ from the seven earlier P1 traversal entries. The earlier entries remain for the separate left-side clips and the original planned lengths. This makes the inventory **278** entries. If the five Unity clips were instead folded into the five corresponding right-side, cliff-dive and self-catch entries, the inventory would contain **273** entries. Resolve this overlap before the modeler authors duplicate parkour clips.

Levels 7–10 change cooldowns, damage and posture only and need no new clips. Ability refinements, Mireille's echoes, projectiles, operator flicker and Titan scaling are VFX, UI or code changes.

Written with Grok Bot, Jan 1, 2027; revised the same day for the hero parkour and Miyako clips.
