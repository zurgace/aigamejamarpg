# Sector 3 Crown Spire kit — triangle counts

Source: `manifest.json` from `tools/jam-pipeline/export_kit.py`, matching `tri_counts.csv`. FBX round-trip: **50/50 PASS** (`source/fbx_verify.json`).

| Piece | Spec ID | Category | Dimensions | LOD0 | LOD1 | COL | Budget | OK |
|---|---|---|---|---:|---:|---:|---:|---|
| `s3_transfer_lift_6x6` | CR11 | tile | 6 x 6 x 0.5 m platform, corner posts 3 m (PROPOSED) | 234 | 130 | 12 | 700 | yes |
| `s3_crown_anchor_deck_12x12` | CR11 | tile | 12 x 12 x 0.5 m | 494 | 178 | 36 | 700 | yes |
| `s3_anchor_gate_6x6` | CR11 | prop | 8 x 1.2 x 7.4 m frame, 6 x 6 m clear opening | 192 | 60 | 36 | 1500 | yes |
| `s3_connector_4x12` | CONN | tile | 4 x 12 x 0.5 m (+1 m rails) | 374 | 154 | 36 | 700 | yes |
| `s3_lane_4x4` | LANE | tile | 4 x 4 x 0.5 m (+1 m rails) | 326 | 154 | 36 | 700 | yes |
| `s3_lane_4x6` | LANE | tile | 4 x 6 x 0.5 m (+1 m rails) | 350 | 154 | 36 | 700 | yes |
| `s3_lane_4x8` | LANE | tile | 4 x 8 x 0.5 m (+1 m rails) | 350 | 154 | 36 | 700 | yes |
| `s3_lane_4x16` | LANE | tile | 4 x 16 x 0.5 m (+1 m rails) | 398 | 154 | 36 | 700 | yes |
| `s3_ramp_descend_4x8` | RAMP | tile | 4 x 8 m, drop 2 m (14.0 deg) | 260 | 108 | 12 | 700 | yes |
| `s3_cr2_lift_4x4` | CR2 | tile | 4 x 4 x 0.5 m | 158 | 58 | 12 | 700 | yes |
| `s3_s3a_dive_takeoff_4x6` | S3-A | tile | 4 x 6 x 0.5 m (+1 m rails) | 378 | 166 | 36 | 700 | yes |
| `s3_s3a_hard_floor_6x8` | S3-A | tile | 6 x 8 x 0.5 m | 170 | 58 | 12 | 700 | yes |
| `s3_ring_deck_12x12` | R1/R2 | tile | 12 x 12 x 0.5 m | 418 | 178 | 12 | 700 | yes |
| `s3_ring_bypass_4x12` | BYP | tile | 4 x 12 x 0.5 m (+1 m rails) | 350 | 154 | 36 | 700 | yes |
| `s3_bypass_wedge_4x3` | BYP | tile | 4 x 3 x 0.5 m | 94 | 46 | 12 | 700 | yes |
| `s3_jump_takeoff_4x8` | JUMP | tile | 4 x 8 x 0.5 m | 344 | 166 | 12 | 700 | yes |
| `s3_jump_landing_4x8` | JUMP | tile | 4 x 8 x 0.5 m (+1 m rails) | 362 | 166 | 36 | 700 | yes |
| `s3_jump_landing_4x6` | JUMP | tile | 4 x 6 x 0.5 m (+1 m rails) | 362 | 166 | 36 | 700 | yes |
| `s3_squad_deck_18x18` | SDECK | tile | 18 x 18 x 0.5 m | 266 | 82 | 12 | 700 | yes |
| `s3_squad_deck_20x20` | SDECK | tile | 20 x 20 x 0.5 m | 278 | 82 | 12 | 700 | yes |
| `s3_squad_deck_22x22` | SDECK | tile | 22 x 22 x 0.5 m | 290 | 82 | 12 | 700 | yes |
| `s3_combat_pad_6x4x1` | PAD | prop | 6 x 4 x 1 m | 94 | 34 | 12 | 1500 | yes |
| `s3_b5_barricade_4x2` | B5 | prop | 4 x 1 x 2 m | 140 | 48 | 12 | 1500 | yes |
| `s3_checkpoint_pad_2x2` | C21 | prop | 2 x 2 x 0.12 m | 112 | 36 | 12 | 1500 | yes |
| `s3_s3b_takeoff_4x6` | S3-B | tile | 4 x 6 x 0.5 m | 174 | 70 | 12 | 700 | yes |
| `s3_s3b_landing_4x4` | S3-B | tile | 4 x 4 x 0.5 m (+1 m rails) | 338 | 166 | 36 | 700 | yes |
| `s3_s3c_wall_left_10m` | S3-C | prop | 10 m long x 10 m tall (Y -2 to +8, PROPOSED) x 0.5 m | 188 | 72 | 12 | 1500 | yes |
| `s3_s3c_wall_right_15m` | S3-C | prop | 15 m long x 10 m tall (Y -2 to +8, PROPOSED) x 0.5 m | 200 | 72 | 12 | 1500 | yes |
| `s3_s3c_divider_left_2m` | S3-C | prop | 2 x 0.5 m, Y -6 to +12 (PROPOSED) | 104 | 36 | 12 | 1500 | yes |
| `s3_s3c_takeoff_ramp_4x8` | S3-C | tile | 4 x 8 m, drop 2 m | 272 | 120 | 12 | 700 | yes |
| `s3_s3c_landing_4x4` | S3-C | tile | 4 x 4 x 0.5 m (+1 m rails) | 338 | 166 | 36 | 700 | yes |
| `s3_cache_platform_4x4` | CACHE | tile | 4 x 4 x 0.5 m | 146 | 58 | 12 | 700 | yes |
| `s3_s3d_dive_platform_4x4` | S3-D | tile | 4 x 4 x 0.5 m | 102 | 46 | 12 | 700 | yes |
| `s3_s3f_wall_16m` | S3-F | prop | 16 m long x 10 m tall (PROPOSED) x 0.5 m | 200 | 72 | 12 | 1500 | yes |
| `s3_k1_printer_room_14x16` | K1 | room | 14 x 16 m interior (15 x 17 m shell), 8 m ceiling | 558 | 156 | 118 | 2500 | yes |
| `s3_printer_4x4` | C20 | prop | 4 x 4 x 6 m (faces +X) | 420 | 192 | 12 | 1500 | yes |
| `s3_k2_corridor_6x10` | C24 | room | 6 x 10 m clear (7 x 10 x 6.5 m shell) | 314 | 84 | 48 | 2500 | yes |
| `s3_c23_boss_gate_6x6` | C23 | prop | 10.4 x 2.5 x 8.75 m frame; 6 x 6 m clear opening + purple seal | 396 | 96 | 36 | 1500 | yes |
| `s3_arena_floor_half_48m` | ARENA | arena | half disc, radius 24 m, 0.5 m thick | 530 | 144 | 100 | 2500 | yes |
| `s3_cr7_perimeter_30deg` | CR7 | arena | 30 deg arc, r 24.0-24.8 m, 4 m tall | 166 | 40 | 28 | 2500 | yes |
| `s3_cr8_titan_core_housing` | CR8 | arena | 8 x 4 x 12.6 m (width 8 m PROPOSED by blockout; height PROPOSED) | 224 | 56 | 24 | 2500 | yes |
| `s3_cr10_exit_arch_6x6` | CR10 | prop | 8.4 x 1.6 x 7.85 m frame, 6 x 6 m clear opening | 180 | 60 | 36 | 1500 | yes |
| `s3_boss_banner_frame` | BANNER | prop | 2.4 x 0.36 x 5.0 m | 152 | 60 | 12 | 1500 | yes |
| `s3_exit_bridge_4x8` | BRIDGE | tile | 4 x 8 x 0.5 m (+1 m rails) | 350 | 154 | 36 | 700 | yes |
| `s3_drop_shaft_8x8` | SHAFT | tile | 8 x 8 m rim, 6 x 6 m opening (PROPOSED), shaft walls 32 m down | 514 | 184 | 48 | 700 | yes |
| `s3_cr1_spire_segment_t1` | CR1 | prop | 16 m tall, radius 9.0 to 8.3 m | 246 | 84 | 44 | 1500 | yes |
| `s3_cr1_spire_segment_t2` | CR1 | prop | 16 m tall, radius 7.0 to 6.3 m | 246 | 84 | 44 | 1500 | yes |
| `s3_cr1_spire_segment_t3` | CR1 | prop | 16 m tall, radius 5.0 to 4.0 m | 238 | 84 | 44 | 1500 | yes |
| `s3_bg_underside_slab` | BG1 | backdrop | radius 40 m, 3 m thick | 106 | — | — | 400 | yes |
| `s3_bg_support_fins` | BG2 | backdrop | radius 30 m, 10 m tall | 72 | — | — | 400 | yes |
| **Total (50 pieces)** | | | | **13,568** | **5,124** | **1,350** | | |

Sector 2 Foundry kit: 13,241 LOD0 triangles. Sector 3 is 327 more (2.5%).

`s3_bg_underside_slab` and `s3_bg_support_fins` are single-LOD backdrops without colliders.
