# Sector 2 Foundry kit — triangle counts

Counted from `source/sector2_foundry_kit.blend` (LOD0 / LOD1 / _COL). FBX round-trip verification: **50/50 PASS** (`source/fbx_verify.json`). Budgets: tiles 700, props 1,500, arena/room pieces 2,500, backdrops 400.

| Piece | Spec ID | Category | Dimensions | LOD0 | LOD1 | COL | Budget | OK |
|---|---|---|---|---:|---:|---:|---:|---|
| `s2_c1_deck_tile_2x2` | C1 | tile | 2 x 2 x 0.5 m | 122 | 34 | 12 | 700 | yes |
| `s2_a1_corridor_railed_4x8` | A1 | tile | 4 x 8 x 0.5 m (+1 m rails) | 510 | 154 | 36 | 700 | yes |
| `s2_a6_corridor_short_4x4` | A6 | tile | 4 x 4 x 0.5 m (+1 m rails) | 438 | 154 | 36 | 700 | yes |
| `s2_c2_lane_open_4x8` | C2 | tile | 4 x 8 x 0.5 m | 258 | 58 | 12 | 700 | yes |
| `s2_a2_corridor_turn90` | A2 | tile | 4 m wide, 8 m centre radius, 90 deg | 636 | 218 | 126 | 700 | yes |
| `s2_deck_arrival_8x8` | ARR | tile | 8 x 8 x 0.5 m (+1 m side rails) | 462 | 154 | 36 | 700 | yes |
| `s2_pocket_widen_4to18` | POCKET | tile | 4 -> 18 m wide x 8 m long x 0.5 m | 168 | 48 | 12 | 700 | yes |
| `s2_pocket_narrow_18to4` | POCKET_OUT | tile | 18 -> 4 m wide x 8 m long x 0.5 m | 112 | 48 | 12 | 700 | yes |
| `s2_squad_deck_18x18` | S1DECK | tile | 18 x 18 x 0.5 m | 378 | 82 | 12 | 700 | yes |
| `s2_squad_deck_20x20` | S2DECK | tile | 20 x 20 x 0.5 m | 390 | 82 | 12 | 700 | yes |
| `s2_step_block_4x4x1` | STEP | tile | 4 x 4 x 1 m | 150 | 58 | 12 | 700 | yes |
| `s2_ramp_platform_2x4` | RAMP | tile | 2 x 4 m, rise 1 m (14 deg) | 84 | 12 | 12 | 700 | yes |
| `s2_g1_takeoff_4x12` | G1T | tile | 4 x 12 x 0.5 m (+1 m rails) | 530 | 190 | 36 | 700 | yes |
| `s2_g1_landing_4x8` | G1L | tile | 4 x 8 x 0.5 m (+1 m rails) | 482 | 190 | 36 | 700 | yes |
| `s2_tunnel_hop_platform_4x4` | HOP | tile | 4 x 4 x 0.5 m (+0.1 m lips) | 250 | 106 | 12 | 700 | yes |
| `s2_fd3_molten_surface_8x8` | FD3 | tile | 8 x 8 x 0.3 m | 108 | 12 | — | 700 | yes |
| `s2_tunnel_arch_12x4` | TUN | prop | 14 m wide x 4 m long, inner radius 6 m | 326 | 72 | — | 1500 | yes |
| `s2_b3_grind_rail_8m` | B3 | prop | 0.36 x 8 x 1.0 m (rail top) | 212 | 48 | 12 | 1500 | yes |
| `s2_fd4_grind_rail_descend_8m` | FD4 | prop | 8 m long, drops 2 m, rail top 1 m at start | 212 | 48 | — | 1500 | yes |
| `s2_fd5_rail_landing_8x8` | FD5 | tile | 8 x 8 x 0.5 m | 150 | 46 | 12 | 700 | yes |
| `s2_arena_floor_half_28m` | FD6 | arena | half disc, radius 14 m, 0.5 m thick | 535 | 122 | 68 | 2500 | yes |
| `s2_arena_curb_30deg` | CURB | arena | 30 deg arc, r 14.0-14.8 m, 0.36 m high | 142 | 36 | 28 | 2500 | yes |
| `s2_arena_wall_panel_8x6` | B2 | arena | 0.5 x 8 x 6 m | 344 | 96 | 12 | 2500 | yes |
| `s2_arena_wall_apron` | APRON | arena | 8 m chord x 0.57 m max depth, flush | 68 | 32 | 12 | 2500 | yes |
| `s2_arena_platform_4x4x1` | PLAT | arena | 4 x 4 x 1 m | 206 | 82 | 12 | 2500 | yes |
| `s2_fd2_vent_socket_4x4` | FD2 | arena | 4 x 4 m flush grate | 284 | 24 | — | 2500 | yes |
| `s2_arena_connector_6x2` | CONN | arena | 6 x 2 x 0.5 m | 150 | 46 | 12 | 2500 | yes |
| `s2_fd7_furnace_wall_8x12` | FD7 | arena | 8 x 1.2 x 12 m | 256 | 72 | 12 | 2500 | yes |
| `s2_boss_banner_frame` | BANNER | prop | 2.4 x 0.36 x 5.0 m | 168 | 60 | 12 | 1500 | yes |
| `s2_k1_printer_room_14x16` | K1 | room | 14 x 16 m interior (15 x 17 m shell), 8 m ceiling | 698 | 156 | 120 | 2500 | yes |
| `s2_c20_printer_4x4` | C20 | prop | 4 x 4 x 6 m (faces +X) | 468 | 192 | 12 | 1500 | yes |
| `s2_c21_checkpoint_pad_2x2` | C21 | prop | 2 x 2 x 0.12 m | 144 | 36 | 12 | 1500 | yes |
| `s2_c24_k2_corridor_6x10` | C24 | room | 6 x 10 m clear (7 x 10 x 6.5 m shell) | 370 | 84 | 48 | 2500 | yes |
| `s2_c23_boss_gate_6x6` | C23 | prop | 10.4 x 2.5 x 8.75 m frame; 6 x 6 m clear opening + purple seal | 392 | 96 | 36 | 1500 | yes |
| `s2_g2_divider_2m` | DIV | prop | 2 x 0.5 m, Y -6 to +12 | 168 | 36 | 12 | 1500 | yes |
| `s2_g2_landing_6x8` | G2L | tile | 6 x 8 x 0.5 m | 234 | 82 | 12 | 700 | yes |
| `s2_g3_dive_edge_6x2` | G3E | tile | 6 x 2 x 0.5 m | 118 | 46 | 12 | 700 | yes |
| `s2_g3_hard_floor_6x8` | G3F | tile | 6 x 8 x 0.5 m | 234 | 34 | 12 | 700 | yes |
| `s2_exit_deck_6x6` | EXIT | tile | 6 x 6 x 0.5 m | 312 | 106 | 12 | 700 | yes |
| `s2_exit_portal_frame_4x4` | PORTAL | prop | 5.2 x 0.8 x 4.8 m frame, 4 x 4 m opening | 164 | 36 | 36 | 1500 | yes |
| `s2_cache_platform_4x4` | O1 | tile | 4 x 4 x 0.5 m | 134 | 58 | 12 | 700 | yes |
| `s2_preview_ledge_4x4` | P1 | tile | 4 x 4 x 0.6 m | 122 | 34 | 12 | 700 | yes |
| `s2_bg_foundry_stack_24m` | BG1 | backdrop | 10 m base, 25 m tall | 140 | — | — | 400 | yes |
| `s2_bg_stack_cluster` | BG2 | backdrop | ~36 x 22 x 30 m | 252 | — | — | 400 | yes |
| `s2_bg_smoke_cards` | BG3 | backdrop | ~12 x 10 x 22 m cards | 6 | — | — | 400 | yes |
| `s2_bg_lower_fragments` | BG4 | backdrop | ~45 x 30 x 12 m | 96 | — | — | 400 | yes |
| `s2_g2_wall_left_12x10` | G2L_WALL | prop | 12 m long x 10 m tall (Y -2 to +8) x 0.5 m | 252 | 72 | 12 | 1500 | yes |
| `s2_g2_wall_right_14x10` | G2R_WALL | prop | 14 m long x 10 m tall (Y -2 to +8) x 0.5 m | 264 | 72 | 12 | 1500 | yes |
| `s2_squad_deck_22x22` | S3DECK | tile | 22 x 22 x 0.5 m | 402 | 82 | 12 | 700 | yes |
| `s2_b5_barrier_tall_4x2` | B5 | prop | 4 x 1 x 2 m | 140 | 48 | 12 | 1500 | yes |

**Total LOD0: 13,241 tris. Total LOD1: 3,654 tris.** All 50 pieces are within budget.

Pieces with no `_COL`: decorative molten `s2_fd3_molten_surface_8x8` (spec: no damage, not a surface), `s2_tunnel_arch_12x4` and `s2_fd4_grind_rail_descend_8m` (optional legacy dressing), `s2_fd2_vent_socket_4x4` (flush with the arena floor, which carries the collision), and the four backdrop silhouettes.
