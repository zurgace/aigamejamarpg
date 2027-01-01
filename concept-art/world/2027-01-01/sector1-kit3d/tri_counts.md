# Sector 1 Skybridge Modular Kit — Triangle Counts & FBX Verification

- **Total pieces:** 26
- **Total LOD0 tris:** 8,348 | **LOD1 tris:** 1,800 | **COL tris:** 552
- **Total export footprint:** FBX 1641.8 KB | GLB 2101.0 KB (textures: 32 KB across 4 atlas PNGs)
- **FBX round-trip verification:** ALL PASS (26/26)

| Piece ID | Spec | Category | Dimensions (m) | LOD0 Tris | LOD1 Tris | COL Tris | Budget | UV2 | VCol AO | FBX (KB) | GLB (KB) | Status |
|---|---|---|---|---:|---:|---:|---:|:---:|:---:|---:|---:|:---:|
| `s1_a1_lane_railed_4x8` | A1 | tile | 4 x 8 x 0.5 m (+1.0 m rails) | 396 | 156 | 36 | 500 | yes | yes | 67.0 | 99.3 | **PASS** |
| `s1_a2_lane_turn90` | A2 | tile | 4 m wide, 8 m centre radius, 90 deg turn | 384 | 180 | 48 | 500 | yes | yes | 71.6 | 101.3 | **PASS** |
| `s1_a4_lane_broken_end_4x8` | A4 | tile | 4 x 8 x 0.5 m (fractured far end) | 408 | 96 | 12 | 500 | yes | yes | 66.4 | 93.0 | **PASS** |
| `s1_a5_lane_collapse_side_4x8` | A5 | tile | 4 x 8 x 0.5 m (collapsed +X side) | 436 | 84 | 36 | 500 | yes | yes | 66.5 | 95.1 | **PASS** |
| `s1_a6_lane_short_4x4` | A6 | tile | 4 x 4 x 0.5 m (+1.0 m rails) | 300 | 156 | 36 | 500 | yes | yes | 64.7 | 89.0 | **PASS** |
| `s1_b2_wallrun_panel_8x6` | B2 | prop | 0.5 x 8.0 x 6.0 m | 384 | 96 | 12 | 1500 | yes | yes | 66.3 | 91.6 | **PASS** |
| `s1_b4_barrier_low_4x1` | B4 | prop | 4.0 x 1.0 x 1.0 m | 184 | 24 | 12 | 1500 | yes | yes | 59.2 | 61.5 | **PASS** |
| `s1_b5_barrier_tall_4x2` | B5 | prop | 4.0 x 1.0 x 2.0 m | 244 | 36 | 12 | 1500 | yes | yes | 61.2 | 70.1 | **PASS** |
| `s1_bg_floating_fragments` | BG1 | backdrop | ~80 x 16 x 56 m distant silhouette cluster | 96 | 0 | 0 | 800 | yes | n/a | 49.8 | 44.1 | **PASS** |
| `s1_bg_launch_tower` | BG2 | backdrop | 61 x 13 x 94 m distant launch tower silhouette | 92 | 0 | 0 | 800 | yes | n/a | 49.7 | 43.6 | **PASS** |
| `s1_bg_orbital_ring_arc` | BG3 | backdrop | ~185 m broken orbital ring arc | 144 | 0 | 0 | 800 | yes | n/a | 52.4 | 48.2 | **PASS** |
| `s1_boss_banner_frame` | BANNER | prop | 2.4 x 0.36 x 5.0 m (swappable per-girl accent material) | 168 | 60 | 12 | 1500 | yes | yes | 60.6 | 64.6 | **PASS** |
| `s1_c1_deck_tile_2x2` | C1 | tile | 2 x 2 x 0.5 m | 124 | 0 | 12 | 500 | yes | yes | 52.8 | 50.0 | **PASS** |
| `s1_c20_printer_4x4` | C20 | hero_printer | 4.0 x 4.0 x 6.0 m (faces +X; purple console) | 852 | 192 | 12 | 3000 | yes | yes | 82.6 | 149.2 | **PASS** |
| `s1_c21_checkpoint_pad_2x2` | C21 | prop | 2.0 x 2.0 x 0.12 m (purple interactable pad) | 160 | 36 | 12 | 1500 | yes | yes | 59.0 | 59.3 | **PASS** |
| `s1_c23_boss_gate_6x6` | C23 | hero_gate | 10.4 x 2.5 x 8.75 m frame; 6 x 6 m clear opening + purple seal | 828 | 96 | 36 | 4000 | yes | yes | 78.2 | 142.6 | **PASS** |
| `s1_c24_k2_corridor_6x10` | C24 | tile | 6 x 10 m clear (7 x 10 x 6.5 m shell) | 280 | 84 | 48 | 500 | yes | yes | 62.7 | 78.9 | **PASS** |
| `s1_c2_lane_open_4x8` | C2 | tile | 4 x 8 x 0.5 m | 180 | 60 | 12 | 500 | yes | yes | 59.6 | 64.5 | **PASS** |
| `s1_c3_ramp_gentle_4x8` | C3 | tile | 4 x 8 m, 8.53 deg (1.2 m drop; 5x = R1 40 m x -6 m) | 136 | 48 | 12 | 500 | yes | yes | 59.1 | 57.8 | **PASS** |
| `s1_c4_ramp_pad_2x3` | C4 | tile | 2 x 3 m, 1.0 m rise (18.4 deg) | 112 | 12 | 12 | 500 | yes | yes | 57.4 | 50.6 | **PASS** |
| `s1_k1_printer_room_14x16` | K1 | room | 14 x 16 m interior (15 x 17 m shell), 8 m ceiling | 1220 | 156 | 120 | 1500 | yes | yes | 87.7 | 199.4 | **PASS** |
| `s1_optional_ledge_4x4` | OPT1 | prop | 4 x 4 x 0.8 m (cantilever ledge) | 272 | 48 | 12 | 1500 | yes | yes | 62.4 | 74.0 | **PASS** |
| `s1_pillar_support_2x10` | PILLAR | prop | 2 x 2 x 10 m | 344 | 36 | 12 | 1500 | yes | yes | 63.7 | 78.3 | **PASS** |
| `s1_pocket_widen_4to12` | POCKET | tile | 4 m -> 12 m widening x 8 m long (FF13 mob pocket transition) | 160 | 48 | 12 | 500 | yes | yes | 59.6 | 60.3 | **PASS** |
| `s1_railing_4m` | RAIL | prop | 0.24 x 4.0 x 1.0 m | 196 | 48 | 12 | 1500 | yes | yes | 59.2 | 62.1 | **PASS** |
| `s1_underside_strut_4x6` | STRUT | prop | 0.7 x 4.0 x 6.0 m drop | 248 | 48 | 12 | 1500 | yes | yes | 62.4 | 72.6 | **PASS** |
