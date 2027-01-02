# World brief: sector structure layouts

> **For:** World artist. All pieces are placeholders; Elf owns final art.
> **Design:** [sector-structure-spec.md](sector-structure-spec.md), GDD v0.7.3. Structure **DECIDED (REX MODE, 4:19 PM)**; layouts **PROPOSED**.
> **Coordinator calls, 4:36 PM, each DECIDED (coordinator), open to change if REX MODE objects:** S2 trial from a salvaged gear shard at the jump-quest entrance that burns out at the exit; final approach hallway → rest → Cradle; S1 skybridge after the city; keep the current lengths.
> **Coordinator Unity build order (4:36 PM):** resources first, then the sector structure with Sector 4 deferred, then the signature moves. Build the Sector 4 pieces of this brief last.
> **Kits referenced:** `handoff/s1-kit3d-v2`, `handoff/s2-kit3d`, `handoff/world-s3-crown-spire/concept-art/world/2027-01-01/sector3-kit3d`, `handoff/world-s4-lantern-ward/concept-art/world/2027-01-01/sector4-kit3d`, Synthwave retrofits `handoff/world-synthwave-s1`, `-s2`, `-s3`, `-shared`.
> **Style:** Synthwave. Keep red `#E0402F` out of the environment, purple `#8E5BD8` for interactables and checkpoints, no magenta on floors.

## 1. Shared new piece: rest room

- One **12 × 12 m** safe room per sector style, with a rest pad (reuse `s1_c21_checkpoint_pad_2x2`, `s2_c21_checkpoint_pad_2x2`, `s3_checkpoint_pad_2x2`, `s4_checkpoint_pad_2x2`) and a return-link marker like the linked printers.
- Fallback: reuse `s1_k1_printer_room_14x16` / `s2_k1_printer_room_14x16` / `s3_k1_printer_room_14x16` with the printer removed.
- Rest pad glow: a calm non-telegraph colour; not white, red, chartreuse or magenta.

## 2. Sector 1 — Skybridge Causeway

New order: arrival → city hallway A → rest → hallway B → skybridge jump quest → tunnels → printer + boss (skybridge after the city: **DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM).

| Item | Action | Pieces |
|---|---|---|
| Arrival deck from home-base lift | **New** small deck, 12 m, with loudspeaker spot | `s1_c2_lane_open_4x8`, `s1_a1_lane_railed_4x8` |
| City block (Z 304–448: plazas, traffic, S1, G12, S2, C5) | **Move** to hallway A | existing city pieces |
| S1-RC rest room | **New** | §1 |
| S3 Interchange deck and drop D1 | **Move** to hallway B | existing |
| Skybridge beats 1–4 (Z 0–304) | **Move** after hallway B as the jump quest; keep G09–G11 stepping platforms and decorative walls | `s1_a4_lane_broken_end_4x8`, `s1_a5_lane_collapse_side_4x8`, `s1_b2_wallrun_panel_8x6`, floating buildings |
| Tunnels (Z 498–622) | **Keep** as the end of the jump quest | tunnel pieces |
| Join tunnel floor (Y −24) → skybridge start | **New** lift (24 m up) or rising ramp run; World chooses | lift piece or `s1_c3_ramp_gentle_4x8` |
| K1, K2, boss gate, arena | **Keep** | `s1_k1_printer_room_14x16`, `s1_c24_k2_corridor_6x10`, `s1_c23_boss_gate_6x6` |
| O1, O2 caches | **Move** with their blocks | `s1_optional_ledge_4x4` |

## 3. Sector 2 — Foundry Stacks

| Item | Action | Pieces |
|---|---|---|
| Entry, S2-S1 deck | **Keep** as hallway A | `s2_deck_arrival_8x8`, `s2_squad_deck_18x18` |
| S2-RC rest room | **New** | §1 |
| S2-S2 deck (+ S2-S3 Target) | **Move** to hallway B | `s2_squad_deck_20x20`, `s2_squad_deck_22x22` |
| G1 double-jump gap | **Move** into the jump quest | `s2_g1_takeoff_4x12`, `s2_g1_landing_4x8` |
| Salvaged gear shard | **New** small pickup on a low plinth at the jump-quest entrance; glow in a non-telegraph colour (not white, red, chartreuse or magenta) | placeholder |
| W1: 18 m gap, one marked wall | **New** | wall from `s2_g2_wall_left_12x10` extended, or `s2_arena_wall_panel_8x6` |
| W2: 20 m wall run → wall jump → wall run | **Reuse** G2 layout | `s2_g2_wall_left_12x10`, `s2_g2_wall_right_14x10`, `s2_g2_divider_2m`, `s2_g2_landing_6x8` |
| Trial exit gate | **New** gate frame before pre-boss K1, with a small burn-out spark socket where the shard fails | `s2_tunnel_arch_12x4` as placeholder |
| Printers, arena, post-boss route G2/G3, exit | **Keep** | `s2_k1_printer_room_14x16`, `s2_c24_k2_corridor_6x10`, arena pieces, `s2_g3_dive_edge_6x2`, `s2_g3_hard_floor_6x8`, `s2_exit_portal_frame_4x4` |
| Wall-run preview P1/P2 | **Keep** as scenery (optional) | `s2_preview_ledge_4x4` |
| O1 cache | **Move** beside G1 | `s2_cache_platform_4x4` |

Fallback A (W1/W2 replaced by double-jump gaps, wall-run lanes as previews) applies only if REX MODE objects to the trial.

## 4. Sector 3 — Crown Spire

| Item | Action | Pieces |
|---|---|---|
| Transfer lift, Crown Anchor, two 12 m connectors | **Keep** | `s3_transfer_lift_6x6`, `s3_crown_anchor_deck_12x12`, `s3_connector_4x12` ×2, `s3_anchor_gate_6x6` |
| Hallway A with S3-S1 deck | **New** hall on the anchor level | `s3_lane_4x8`, `s3_lane_4x16`, `s3_squad_deck_18x18` |
| S3-RC rest room | **New** | §1 |
| Hallway B with S3-S2 and S3-S3 decks | **New** hall | `s3_squad_deck_20x20`, `s3_squad_deck_22x22` |
| Spiral tiers 1–3 | **Keep** as the jump quest; squad decks become open passage | `s3_s3a_*`, `s3_s3b_*`, `s3_s3c_*`, ring pieces |
| Tip, printers, Titan arena, drop shaft | **Keep** | `s3_k1_printer_room_14x16`, `s3_k2_corridor_6x10`, `s3_arena_floor_half_48m`, `s3_drop_shaft_8x8` |
| Caches O3, O4, S3-D, S3-E, S3-F | **Keep** | `s3_cache_platform_4x4`, `s3_s3d_dive_platform_4x4`, `s3_s3f_wall_16m` |

World decides whether the new halls circle the Crown Anchor or run out and back. Keep the spiral start reachable from hallway B.

## 5. Sector 4 — Lantern Ward (stretch)

| Item | Action | Pieces |
|---|---|---|
| Arrival, S4-S1 | **Keep** as hallway A | `s4_arrival_deck`, `s4_squad_deck_s1` |
| S4-RC rest room | **New** | §1 |
| S4-S2, S4-S3 | **Move** to hallway B | `s4_squad_deck_s2_s3` |
| Lantern Span L1 | **Move** S4-G1, make it level, 12 m | `s4_gap_g1`, `s4_gap_takeoff_4x4`, `s4_gap_landing_4x8` |
| L2 wall run + wall jump | **New**, reuse S2 G2 layout in S4 materials | S2 G2 pieces retextured |
| L3 cliff dive 8 m | **New** | `s2_g3_dive_edge_6x2`, `s2_g3_hard_floor_6x8` retextured |
| Printers, arena, ward lanterns, drop shaft | **Keep** | `s4_printer_k1`, `s4_vestibule_k2`, `s4_arena_lantern_ward`, `s4_ward_lantern`, `s4_drop_shaft*` |
| S4-O1 cache | **Move** beside L1 | `s4_cache_o1` |

## 6. Final approach

- Existing approach with FINAL_S1 and FINAL_S2 stays the hallway.
- Final approach: hallway → rest → Cradle (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM). The final-approach printer room becomes the rest stop: add a rest pad beside the printer. No new jump quest.

## 7. Landing pads

Every safe landing deck inside a jump quest is a stamina landing pad (resources spec §3). Mark them in the layout list so Unity can tag them; no new art needed beyond a subtle floor inlay, not white or red.
