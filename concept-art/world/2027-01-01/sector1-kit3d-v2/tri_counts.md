# Sector 1 Skybridge Kit v2 — Triangle Counts, Deltas vs v1, FBX Verification

- Budgets (v2 pass): tiles < ~700, props < 1,500, printer < 3,000, gate < 4,000, K1 room < 2,500, backdrops < 800.
- Totals: LOD0 8,348 -> 12,620 (+4,272); LOD1 1,800 -> 2,292 (+492).
- FBX round-trip: all 26 re-imported into a clean Blender scene; LOD0 present, UV2 lightmap channel present, unit scale, no rotation. 26/26 PASS.

| Piece | Category | LOD0 v1 | LOD0 v2 | Delta | LOD1 v1 | LOD1 v2 | Delta | Budget | Status |
|---|---|---:|---:|---:|---:|---:|---:|---:|:---:|
| `s1_a1_lane_railed_4x8` | tile | 396 | 572 | +176 | 156 | 180 | +24 | 700 | PASS |
| `s1_a2_lane_turn90` | tile | 384 | 496 | +112 | 180 | 252 | +72 | 700 | PASS |
| `s1_a4_lane_broken_end_4x8` | tile | 408 | 528 | +120 | 96 | 120 | +24 | 700 | PASS |
| `s1_a5_lane_collapse_side_4x8` | tile | 436 | 584 | +148 | 84 | 108 | +24 | 700 | PASS |
| `s1_a6_lane_short_4x4` | tile | 300 | 392 | +92 | 156 | 180 | +24 | 700 | PASS |
| `s1_b2_wallrun_panel_8x6` | prop | 384 | 496 | +112 | 96 | 120 | +24 | 1500 | PASS |
| `s1_b4_barrier_low_4x1` | prop | 184 | 288 | +104 | 24 | 36 | +12 | 1500 | PASS |
| `s1_b5_barrier_tall_4x2` | prop | 244 | 316 | +72 | 36 | 48 | +12 | 1500 | PASS |
| `s1_bg_floating_fragments` | backdrop | 96 | 320 | +224 | 0 | 0 | +0 | 800 | PASS |
| `s1_bg_launch_tower` | backdrop | 92 | 256 | +164 | 0 | 0 | +0 | 800 | PASS |
| `s1_bg_orbital_ring_arc` | backdrop | 144 | 360 | +216 | 0 | 0 | +0 | 800 | PASS |
| `s1_boss_banner_frame` | prop | 168 | 224 | +56 | 60 | 72 | +12 | 1500 | PASS |
| `s1_c1_deck_tile_2x2` | tile | 124 | 152 | +28 | 0 | 0 | +0 | 700 | PASS |
| `s1_c20_printer_4x4` | hero_printer | 852 | 1932 | +1080 | 192 | 204 | +12 | 3000 | PASS |
| `s1_c21_checkpoint_pad_2x2` | prop | 160 | 176 | +16 | 36 | 44 | +8 | 1500 | PASS |
| `s1_c23_boss_gate_6x6` | hero_gate | 828 | 900 | +72 | 96 | 120 | +24 | 4000 | PASS |
| `s1_c24_k2_corridor_6x10` | tile | 280 | 400 | +120 | 84 | 108 | +24 | 700 | PASS |
| `s1_c2_lane_open_4x8` | tile | 180 | 492 | +312 | 60 | 84 | +24 | 700 | PASS |
| `s1_c3_ramp_gentle_4x8` | tile | 136 | 424 | +288 | 48 | 144 | +96 | 700 | PASS |
| `s1_c4_ramp_pad_2x3` | tile | 112 | 132 | +20 | 12 | 16 | +4 | 700 | PASS |
| `s1_k1_printer_room_14x16` | room | 1220 | 1752 | +532 | 156 | 180 | +24 | 2500 | PASS |
| `s1_optional_ledge_4x4` | prop | 272 | 332 | +60 | 48 | 60 | +12 | 1500 | PASS |
| `s1_pillar_support_2x10` | prop | 344 | 424 | +80 | 36 | 48 | +12 | 1500 | PASS |
| `s1_pocket_widen_4to12` | tile | 160 | 172 | +12 | 48 | 48 | +0 | 700 | PASS |
| `s1_railing_4m` | prop | 196 | 224 | +28 | 48 | 60 | +12 | 1500 | PASS |
| `s1_underside_strut_4x6` | prop | 248 | 276 | +28 | 48 | 60 | +12 | 1500 | PASS |
| **Total** | | **8348** | **12584** | **+4236** | **1800** | **2280** | **+480** | | |
