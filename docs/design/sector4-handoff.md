> **SUPERSEDED — v0.7.7, Jan 1, 2027.** **DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss. She is the hero's bodyguard and healer, the champion of his own House (`docs/lore.md:64-68`, `:112-116`). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Sector 4 is **cut entirely**, and the cut is final; the pick is 1 of 8. This document is kept as history only; do not build from it. Current design: GDD v0.7.7 §6.5 and §8.5, and `unity-brief-miyako-companion.md` for retiring the Sector 4 and Miyako boss code.

# Sector 4 and Miyako (G9) — Build Handoff

> **Status:** handoff for the **APPROVED** stretch Sector 4. REX MODE, relayed by coordinator, Jan 1, 2027, 1:37 PM ET: Miyako is **added** and **pickable** (pick 1 of 9); picking her **skips Sector 4** and **lights plinth 5** with **Kaede, Mireille, Rhea, Noa and Vela**; placement is **Sector 3 post-boss printer → Sector 4 Lantern Ward → drop shaft to the Bottom**; her heal's curse damage **can kill**, with no 1 HP floor. HP **3 × 340**, posture **120 / 150 / 160**.
> **Sources:** [sector4-miyako-stretch-spec.md](sector4-miyako-stretch-spec.md) (APPROVED) and GDD v0.6.9. Unity checked read-only on `claude-mode` at **`71f01fe`**; Unity was not run.
> **Placeholders:** every asset below is a **placeholder**. **Elf (The Nose Knows) owns the final art and spectacle.** Miyako is clearly adult, full-coverage and livestream-safe, an original healer archetype, with no real people or copyrighted characters. Nothing from `zurgace/placeholder-mmo`.
> **Engine:** Unity URP. Nothing here is committed.

*Written with Grok Bot, Jan 1, 2027. Log Grok Bot in AI_DISCLOSURE.md.*

## Current Unity state at `71f01fe`

- No Sector 4 scene, no Miyako controller, no G9 `GirlData`. `BossRoster.asset` lists the main girls.
- `FlowScene.cs` still shows **"Pick 1 of 8"**.
- `Sector3Flow` loads `GameFlow.FinalScene` (`Cradle_Chamber`) after Sector 3.
- `CradleChamberBootstrap.BuildPlinths()` already lights plinth 5 when `pickedId == "G9"`, but G9 cannot be picked yet.
- Placeholder art exists: `concept-art/placeholders/2027-01-01/turnarounds/miyako/miyako_turnaround.png` and `concept-art/placeholders/2027-01-01/plugsuits/miyako_plugsuit.png`.

## (a) Unity build order — skip path first

After each step, play from the pick through the ending once with a main girl picked and once with Miyako picked, plus one boss retry.

| # | Step | Done when | Placeholder fallback |
|---|---|---|---|
| 1 | **Skip path and Sector 4 flag** | A saved Sector 4 flag exists in run state. With the flag off, or Sector 4 unfinished, the Sector 3 post-boss printer still loads `Cradle_Chamber`, and every existing route plays as today | Flag hard-coded off until step 3 |
| 2 | **G9 pick: pick 1 of 9** | G9 `GirlData` exists and is pickable. The pick screen shows nine portraits and "Pick 1 of 9". Hover shows her name, style and intro. Confirming saves `pickedId == "G9"` and the lineup once per run | Ninth portrait is a grey card labelled "Miyako"; reuse a main-girl sweet scene |
| 3 | **Picked-skip with plinth 5** | Picking Miyako gives bosses Lian, Iris, Astra, skips Sector 4 with no replacement, gives operators Kaede, Mireille, Rhea, Noa, Vela, and lights plinth 5. The other eight picks keep 4 operators and P5 dark. Retries and reloads keep the saved result. The final intro uses "We built this together. Let's see you break it." | If the skip scene link is missing, route the Sector 3 exit straight to `Cradle_Chamber` as today |
| 4 | **Corridor greybox** | `Sector4_LanternWard.unity` holds the spec §3.2 route from the arrival deck (Y −48) through the entry lane, gap S4-G1 and lanes to the pre-boss printer. Checkpoints S4-CP0, C1, C2 and CP1 respawn correctly. With the flag on, the Sector 3 post-boss printer loads Sector 4 | Grey boxes from Sector 2 corridor pieces; gap as a plain 8 m gap |
| 5 | **Squads** | S4-S1, S4-S2 and S4-S3 spawn with locking barriers and stay cleared after a clear. Squad XP/scrap totals **167**. Level 9 arrives at S4-S2 (828) and level 10 at S4-S3 (894) | Striker/Gunner compositions from spec §3.4, same 167 total |
| 6 | **Boss stub** | A capsule Miyako with `MiyakoBossController`, `Resources/Boss/Sector4.asset` (3 × 340 HP, posture 120 / 150 / 160, 120 XP/scrap, lock-on release 40 m) stands in the 36 m arena. She takes damage, shows posture, breaks, and dies only by deathblow through all three segments. Retries start at S4-CP2 | Capsule with a staff cylinder; shared girl idle |
| 7 | **Full kit** | M1–M9 run with the spec §4.4 timings. White warnings are at least 0.33 s and red at least 0.80 s. Curse bolts add stacks (max 3, 10 s). A completed heal deals 6 HP per stack and **can kill**, with no 1 HP floor. Any hit interrupts the heal. A perfect parry on a white staff strike strips 1 stack. Phase transitions last 3.00 s | Retimed shared clips: `lian_glaive_combo_1`, `conductor_bolt_charge` + `conductor_bolt_launch` |
| 8 | **Curse UI and fairness cue** | Stack pips and count show in curse chartreuse `#B6FF3B`. When a heal would kill, the projected-damage overlay, "CURSE LETHAL" and `miyako_curse_lethal_warning_01` appear, and the heal never resolves less than **1.0 s** after the warning starts, including when lethality begins late in the channel. Two ward lanterns light while the player is cursed; dodging through a lit one cleanses 1 stack, then it stays dark 8 s. The curse death-screen tip shows only after a curse kill. No curse cue uses red or white | Pips as chartreuse squares with a count; overlay as a flat chartreuse bar; warning as a pitched UI beep; lanterns as chartreuse cylinders |
| 9 | **Gear-tear** | After the final deathblow, the shared 2.50 s gear-tear tears off the armored staff housing, swaps her to the plug suit and shows "Hey, that's mine! It's also medical equipment." Event order: ability, then scrap, then gear acquired | Housing is a box on the staff that detaches; plug suit from the placeholder image or a plain suit material |
| 10 | **Reward, exit and drop shaft** | Lantern Exchange is stored and usable (15 HP heal, mark, 45 HP cap per boss encounter, 12 s cooldown). 120 XP/scrap is granted once. The post-boss printer S4-CP3 gives a free refinement. The exit opens and the drop shaft falls 30 m (Y −50 → −80) to the final approach at Y −80 with no fall damage. Main path ends at **1,129 XP/scrap**; a Miyako pick ends at **842** | Ability icon is a text label; drop shaft is a plain vertical tube |
| 11 | **Presentation** | Model, animations, VFX, audio, banter and comm lines replace placeholders. Elf's final art replaces the placeholder set | Keep every placeholder; presentation never blocks steps 1–10 |

## (b) Asset lists — all placeholders; Elf owns final art and spectacle

Priority: **P1** needed for the first playable Sector 4, **P2** needed for the full kit and curse cue, **P3** polish.

### World

- `s4_arrival_deck` — 8 × 8 m arrival deck at Y −48 with S4-CP0, joined level to the Sector 3 post-boss printer exit. **P1**
- `s4_lane_4m` — 4 m wide corridor lane module, 2 m grid. **P1**
- `s4_squad_deck_s1` — 20 × 20 m locked squad deck for S4-S1. **P1**
- `s4_squad_deck_s2_s3` — 22 × 22 m locked squad deck reused for S4-S2 and S4-S3. **P1**
- `s4_gap_g1` — double-jump gap S4-G1, 8 m, dropping 2 m. **P1**
- `s4_printer_k1` — reused K1 printer room for the pre-boss and post-boss printers. **P1**
- `s4_vestibule_k2` — K2 approach and vestibule with the boss gate and S4-CP2 retry point. **P1**
- `s4_arena_lantern_ward` — 36 m circular arena, flat, entry at 180°, exit at 0°. **P1**
- `s4_lantern_post` — four matte jade cosmetic lantern posts outside the arena edge; one dims per segment. **P2**
- `s4_ward_lantern` — two arena ward lanterns that light curse chartreuse while the player is cursed and cleanse 1 stack on a dodge through. **P2**
- `s4_cache_o1` — optional cache platform S4-O1, 30 XP/scrap. **P3**
- `s4_lighting_lantern_ward` — jade and dark-wood lighting pass; no white, red or purple lantern light. **P2**
- `s4_drop_shaft` — drop shaft lip and 30 m shaft from Y −50 to the Bottom at Y −80. **P1**
- `s4_sector3_link` — link from the Sector 3 post-boss printer into Sector 4, bypassed when Sector 4 is skipped. **P1**

**World: 14 placeholders.**

### Audio

Music production is on hold, so music is **placeholder / TBD**.

- `music_miyako_boss` — boss music, **145 BPM** timing target. **Placeholder / TBD**, P3
- `music_sector4_lantern_ward` — Sector 4 corridor music. **Placeholder / TBD**, P3
- `ambience_lantern_ward_loop` — Sector 4 ambience, adapted from `ambience_foundry_loop` or `ambience_crown_spire_loop`. P3
- `miyako_staff_knock_01` — staff tap in the intro. P2
- `miyako_staff_swing_01`, `miyako_staff_swing_02` — staff strikes M1 and M5, adapted from `glaive_swing_*`. P2
- `miyako_curse_bolt_launch_01` — curse bolt launch. P1
- `miyako_curse_bolt_hit_01` — curse bolt hits the player. P1
- `miyako_curse_stack_01`, `miyako_curse_stack_02`, `miyako_curse_stack_03` — rising tone per curse stack. P1
- `miyako_curse_strip_01` — perfect parry strips a stack. P2
- `miyako_heal_channel_loop` — heal channel glow. P1
- `miyako_heal_complete_01` — completed heal with no curse. P2
- `miyako_heal_sour_01` — completed heal damages a cursed player. P1
- `miyako_heal_interrupt_01` — heal interrupted, adapted from `boss_stagger_01`. P2
- `miyako_lantern_burst_01` — M6 lantern burst. P2
- `miyako_staff_wave_01` — M8 staff wave. P2
- `miyako_curse_lethal_warning_01` — lethal-curse warning: dry double knock and thin rising tone, distinct from the red alarm. P1
- `miyako_curse_lethal_tick_01` — repeats every 0.5 s while the heal stays lethal. P2
- `miyako_curse_kill_01` — curse damage reduces the player to 0 HP. P2
- `miyako_ward_lit_01` — ward lantern lights while the player is cursed. P2
- `miyako_ward_cleanse_01` — dodge through a lit ward lantern. P2
- `vo_miyako_intro` — banter VO placeholder, subtitle "You look terrible. Let me fix that. Permanently." P3
- `vo_miyako_phase` — banter VO placeholder, subtitle "Stop squirming. This is for your own good." P3
- `vo_miyako_defeat` — banter VO placeholder, subtitle "Fine. Go get {chosen}. Don't come crying to me when it hurts." P3
- `vo_miyako_gear_tear` — banter VO placeholder, subtitle "Hey, that's mine! It's also medical equipment." P3

**Audio: 24 entries** (2 music, placeholder / TBD; 18 SFX entries covering 21 IDs; 4 banter VO placeholders). Dialogue is subtitles only unless REX MODE decides on voices.

### Character Art

- `miyako_model_placeholder` — placeholder model from `miyako_turnaround.png`: clearly adult, pale jade and white, long dark hair, layered healer robes over armor, matte. P1
- `miyako_plugsuit_placeholder` — full-coverage gear-stripped plug suit from `miyako_plugsuit.png`. P2
- `miyako_portrait_pick` — ninth pick portrait for the pick 1 of 9 screen. P1
- `miyako_mark_pick` — ninth portrait mark. P2
- `miyako_portrait_sweet` — sweet portrait for the pick and chosen-girl scenes. P2
- `miyako_portrait_possessive` — possessive portrait for the mask slip. P2
- `miyako_staff` — staff with lantern housing. P1
- `miyako_staff_housing_detachable` — armored staff housing that tears off in the gear-tear. P2
- `miyako_kidnap_marks_8` — kidnapping marks for eight rival girls when Miyako is picked. P3
- `vfx_miyako_curse_bolt` — curse bolt body in curse chartreuse `#B6FF3B`, with the red `#E0402F` telegraph ring kept for the attack warning. P1
- `vfx_miyako_heal_glow` — heal glow in soft jade `#7FE0B0`, never white or red. P1
- `hud_curse_stack_pips` — three curse pips with the hooked-barb icon, count and 10 s timer ring, in `#B6FF3B`. P1
- `hud_curse_lethal_overlay` — hatched projected-damage overlay on the HP bar, with "CURSE LETHAL" icon. P1
- `vfx_ward_lantern_lit` — ward lantern lit state in `#B6FF3B`. P2
- `vfx_lantern_exchange` — hero Lantern Exchange heal and mark, curse recoloured away from red. P2

**Character Art: 15 placeholders.**

## Conflicts and notes

- The spec's own stub order (§7.4) puts pick 1 of 9 after the gear-tear. This handoff follows the requested order and builds the G9 pick and picked-skip right after the skip path.
- `cinematic-spec.md` §11 still describes both Miyako options and marks her optional. It was not changed in this pass.
- The curse-death fairness cue, including the ward-lantern cleanse and curse chartreuse `#B6FF3B`, is PROPOSED and still needs REX MODE's confirmation and Elf's colour check.
