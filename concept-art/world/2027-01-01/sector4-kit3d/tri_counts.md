# Sector 4 Lantern Ward Modular Kit — Triangle Counts

**Status:** PLACEHOLDER modular kit (Elf owns final art).
**Spec authority:** `docs/design/sector4-miyako-stretch-spec.md` (APPROVED) and `sector4-handoff.md` (14-item World asset list), checked on `claude-mode` at `095ff02` (spec unchanged from `e7719e4`; Unity handoff at `71f01fe`).
**Target budget:** ~13,000 LOD0 tris across the kit (matches S1 v2 / S2 Foundry / S3 Crown Spire kits).

- **Total pieces:** 39
- **Total LOD0 tris:** **12,732**
- **Total LOD1 tris:** **5,840** (45.9% of LOD0)
- **Total `_COL` tris:** **1,488**
- **FBX round-trip verification:** **39/39 passed** (`source/fbx_verify.json`)

| Piece | Category | LOD0 | LOD1 | _COL | Dimensions | Pivot |
|---|---|---:|---:|---:|---|---|
| `s4_arrival_deck` | lane | 700 | 276 | 36 | 8 x 8 x 0.5 m | Entry-edge centre (Z=0, Y=-48) |
| `s4_lane_4x12` | lane | 288 | 156 | 36 | 4 x 12 x 0.5 m | Entry-edge centre |
| `s4_lane_4x8` | lane | 252 | 156 | 36 | 4 x 8 x 0.5 m | Entry-edge centre |
| `s4_lane_4m` | lane | 216 | 156 | 36 | 4 x 4 x 0.5 m | Entry-edge centre |
| `s4_gap_takeoff_4x4` | lane | 252 | 176 | 36 | 4 x 4 x 0.5 m | Entry-edge centre |
| `s4_gap_landing_4x8` | lane | 276 | 168 | 36 | 4 x 8 x 0.5 m | Entry-edge centre |
| `s4_cache_o1` | optional | 144 | 96 | 12 | 4 x 4 x 0.5 m | Top-centre |
| `s4_cache_pedestal_2x2` | prop | 56 | 36 | 12 | 1.8 x 1.8 x 1.38 m | Base-centre |
| `s4_corridor_arch_4x6` | arch | 412 | 72 | 36 | 6.2 x 1.2 x 6.05 m (4 m clear) | Base-centre |
| `s4_corridor_wall_4x6` | wall | 96 | 60 | 12 | 4 x 0.56 x 6 m | Base-centre |
| `s4_lantern_sconce_1x2` | prop | 164 | 60 | 12 | 0.8 x 0.8 x 2.05 m | Base-centre |
| `s4_squad_deck_s1` | squad | 700 | 396 | 84 | 20 x 20 x 0.5 m | Entry-edge centre |
| `s4_squad_deck_s2_s3` | squad | 724 | 396 | 84 | 22 x 22 x 0.5 m | Entry-edge centre |
| `s4_lock_gate_frame_4x6` | squad | 132 | 72 | 36 | 6.2 x 1.24 x 6.18 m (4 m clear) | Base-centre |
| `s4_lock_barrier_4x5` | squad | 60 | 12 | 12 | 4.0 x 0.18 x 5.2 m | Base-centre |
| `s4_combat_cover_low_4x1` | squad | 36 | 24 | 12 | 4.16 x 1.04 x 1.12 m | Base-centre |
| `s4_squad_corner_lantern_2x5` | prop | 188 | 84 | 12 | 1.5 x 1.5 x 5.02 m | Base-centre |
| `s4_printer_k1` | hub | 956 | 228 | 84 | 14 x 16 x 6 m (6 m portals) | Entry-edge centre |
| `s4_printer_console_4x4` | interactable | 140 | 104 | 12 | 4 x 4 x 3.25 m | Base-centre |
| `s4_vestibule_k2` | hub | 508 | 168 | 36 | 6 x 10 x 6 m | Entry-edge centre |
| `s4_checkpoint_pad_2x2` | interactable | 68 | 24 | 12 | 2 x 2 x 0.17 m | Base-centre |
| `s4_arena_connector_6x2` | lane | 204 | 156 | 36 | 6 x 2 x 0.5 m | Entry-edge centre |
| `s4_boss_gate_6x6` | interactable | 164 | 104 | 36 | 9.6 x 1.7 x 7.0 m (6 m clear) | Base-centre |
| `s4_exit_gate_6x6` | arena | 84 | 72 | 36 | 9.0 x 1.5 x 6.75 m (6 m clear) | Base-centre |
| `s4_arena_floor_half_36m` | arena | 948 | 356 | 68 | 36 m diameter half-disk (R=18 m, 0.5 m thick) | Arena centre |
| `s4_arena_perimeter_30deg` | arena | 208 | 84 | 36 | 30 deg arc, R=18.0-19.35 m, H=2.25 m | Arena centre |
| `s4_lantern_post` | arena_hero | 300 | 208 | 28 | 3.3 x 3.3 x 10.2 m | Base-centre |
| `s4_arena_lockon_ring_40m` | arena | 528 | 136 | 68 | 40.1 m outer diameter (R=20.0 m) | Arena centre |
| `s4_arena_colonnade_arc_60deg` | arena | 152 | 52 | 36 | 60 deg arc, R=20.2-21.9 m, H=13.5 m | Arena centre |
| `s4_boss_banner_frame` | arena | 60 | 60 | 12 | 2.3 x 0.32 x 6.0 m | Base-centre |
| `s4_drop_shaft_lip_8x2` | exit | 184 | 152 | 36 | 8 x 2 x 0.5 m | Entry-edge centre |
| `s4_drop_shaft_8x8` | exit | 216 | 48 | 48 | 8.7 x 8.7 x 12 m (8x8 clear shaft) | Top-centre |
| `s4_bg_ward_pagoda_tower` | backdrop | 180 | 60 | 20 | 12 x 12 x 42 m | Base-centre |
| `s4_bg_support_pylon` | backdrop | 60 | 24 | 12 | 4.4 x 4.4 x 24 m | Top-centre |
| `s4_gap_g1` | lane | 492 | 344 | 72 | 4 x 20 m span (4 m takeoff + 8.0 m gap + 8 m landing, deltaY=-2.0 m) | Takeoff entry-edge centre (Z=48, Y=-48) |
| `s4_arena_lantern_ward` | arena | 1344 | 544 | 136 | 36.0 m diameter circular floor (R=18 m, 0.5 m thick) | Arena centre (0,-50,182) |
| `s4_ward_lantern` | arena_hero | 176 | 116 | 28 | 1.44 x 1.44 x 2.58 m (set collider as Trigger in Unity) | Base-centre |
| `s4_drop_shaft` | exit | 472 | 200 | 60 | 8.7 x 10.35 x 32.0 m (8x2 lip + 8x8x32 m shaft) | Lip entry-edge centre (Z=218, Y=-50) |
| `s4_sector3_link` | lane | 592 | 204 | 36 | 6 x 8 x 6.1 m (6 m clear, level at Y=-48) | Entry-edge centre (Z=-8, Y=-48) |
| **TOTAL (39 pieces)** | — | **12732** | **5840** | **1488** | — | — |
