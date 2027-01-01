# Sector 2 Foundry — 3D Modular Kit (`kit3d/`)

Lean modular environment kit for **Sector 2: Foundry Stacks**, built to `docs/design/sector2-greybox-spec.md` (layout from GDD v0.6.2) and checked against `docs/design/boss-sector2-iris.md` (GDD v0.6.3, claude-mode `fb7053a`). Unity URP, 1 unit = 1 m, 2 m module, baked lighting, one shared atlas.

The spec names route elements (G1, G2, G3, K1, K2, S1–S3, P1/P2, B5, O1, CP ids) but defines no kit piece-ID list. Piece names use those element names: `s2_<id>_<name>_<WxL>`. Where a Sector 1 piece is reused in role, its Sector 1 ID is kept (C1, A1, A6, A2, C2, C20, C21, C23, C24, B5).

## Folder structure
- `source/sector2_foundry_kit.blend` — master scene, 50 collections, each with LOD0 / LOD1 / _COL where applicable, `UVMap` + `UVLightmap` (UV2), vertex colour `Color` (AO), custom property `export_pivot`.
- `source/build_sector2_kit.py` — procedural build script (Blender Python). `pieces_*.py` are the intermediate sources merged into it.
- `source/make_textures_s2.py`, `source/textures/` — shared 1024×512 Foundry atlas: albedo, metallic, roughness, emission (about 40 KB total). Cells: steel, dark steel, hex panels, underside, gold, cyan, purple, molten.
- `source/gap_check.py`, `gap_check.json` — jump-reach calculation for G1.
- `source/verify_fbx_s2.py`, `source/fbx_verify.json` — FBX round-trip check, 50/50 PASS.
- `source/verify_axes_s2.py`, `source/axes_verify.json` — GLB vs FBX parity.
- `source/render_previews_s2.py` — headless Cycles previews and the MVP test-scene assembly.
- `fbx/`, `glb/` — 50 pieces each, exported with `the kit export script --format both`. `manifest.json` lists pivots, bounds and triangle counts.
- `tri_counts.csv`, `tri_counts.md` — triangle counts against budget.
- `NOTES.md` — spec reconciliation and open items.
- `AI_DISCLOSURE_entry.md` — disclosure log entry.

## Colour rules
- Charcoal metal, hex panels, gold filigree, furnace-orange molten as environment material only.
- Cyan emissive strips mark traversal: lane edges, G1 lips, wall-run walls, arena wall markings.
- Purple only on interactables: printer console, checkpoint pad, boss-gate seal. Checked: purple atlas faces occur only on `s2_c20_printer_4x4`, `s2_c21_checkpoint_pad_2x2`, `s2_c23_boss_gate_6x6`.
- No red in the kit (red #E0402F is reserved for telegraphs). The arena boundary is a neutral curb: charcoal body, pale steel top, thin gold inlay.
- The Sector 3 portal surface is a runtime blue #2878D0 effect; only the neutral frame is modelled.

## Pieces (50)
See `tri_counts.md` for dimensions and counts. Total LOD0: 13,241 tris.

**Route (spec order, MVP):** arrival deck `s2_deck_arrival_8x8`; lanes `s2_a1_corridor_railed_4x8`, `s2_a6_corridor_short_4x4`, `s2_c2_lane_open_4x8`, filler `s2_c1_deck_tile_2x2`; squad decks `s2_squad_deck_18x18` (S1), `s2_squad_deck_20x20` (S2), `s2_squad_deck_22x22` (S3, Target only); barricade `s2_b5_barrier_tall_4x2`.

**G1 double-jump gap:** `s2_g1_takeoff_4x12` (breather + take-off, CP-G1, cyan lip), `s2_g1_landing_4x8`, decorative `s2_fd3_molten_surface_8x8` placed at Y −10.

**Preview and O1:** `s2_preview_ledge_4x4` (P1/P2), `s2_cache_platform_4x4` (O1 staging and cache).

**Checkpoint rooms:** `s2_k1_printer_room_14x16`, `s2_c20_printer_4x4`, `s2_c21_checkpoint_pad_2x2`, `s2_c24_k2_corridor_6x10`, `s2_c23_boss_gate_6x6`.

**Foundry arena (28 m, shared by Iris, Rhea, Noa):** `s2_arena_floor_half_28m` (two halves), `s2_arena_curb_30deg`, `s2_arena_wall_panel_8x6` (four), `s2_arena_wall_apron`, `s2_arena_platform_4x4x1` (two, +1 m), `s2_ramp_platform_2x4`, `s2_fd2_vent_socket_4x4` (two, Phase 2), `s2_arena_connector_6x2`, `s2_fd7_furnace_wall_8x12` (background), `s2_boss_banner_frame` (swappable per-girl accent material).

**Post-boss teaching route:** `s2_g2_wall_left_12x10`, `s2_g2_wall_right_14x10`, `s2_g2_divider_2m`, `s2_g2_landing_6x8`, `s2_g3_dive_edge_6x2`, `s2_g3_hard_floor_6x8` (Y −8), `s2_exit_deck_6x6`, `s2_exit_portal_frame_4x4`.

**Optional, not on the spec route:** `s2_a2_corridor_turn90`, `s2_pocket_widen_4to18`, `s2_pocket_narrow_18to4`, `s2_step_block_4x4x1`, `s2_tunnel_hop_platform_4x4`, `s2_tunnel_arch_12x4`, `s2_b3_grind_rail_8m`, `s2_fd4_grind_rail_descend_8m`, `s2_fd5_rail_landing_8x8`. The spec route is straight, replaces the tunnel hop with G1, and does not place grind rails (Target tier).

**Backdrops (minimal):** `s2_bg_foundry_stack_24m`, `s2_bg_stack_cluster`, `s2_bg_smoke_cards`, `s2_bg_lower_fragments`.

## G1 gap check
Measured from the assembled meshes: take-off edge at Z 46.00, landing edge at Z 58.00, **12.00 m** edge to edge, ΔY 0, landing 4 × 8 m.

| Move set | Reach | vs 12 m gap |
|---|---:|---|
| Single jump | 5.54 m | short |
| Jump + double jump | 8.92 m | short by 3.08 m |
| Jump + air dash | 10.54 m | short by 1.46 m |
| Jump + double jump + air dash | 13.92 m | clears, 1.92 m margin |

Matches the spec (§4.1). The double jump is required, and the air dash is required with it.

## Verification
- FBX round-trip: **50/50 PASS** (names, triangle counts, bounds, scale, UV2 present and within 0..1, vertex colour).
- FBX header: version 7400, UpAxis 1 (Y), FrontAxis 2, CoordAxis 0, UnitScaleFactor 100 (cm), same as the pipeline convention. Blender re-import of the landing piece returns Z-up bounds 4 × 8 m footprint, height −0.5..1.0.
- GLB vs FBX bounds match; at least 2 UV layers and colour attributes on render meshes.

## Unity URP assembly (MVP Z, from the spec)
Route root at origin, +Z forward.
1. Arrival `s2_deck_arrival_8x8` centre Z 4 (CP0). Entry lane Z 8–16.
2. S1 `s2_squad_deck_18x18` centre Z 25, B5 at (±6, 0, 21).
3. `s2_g1_takeoff_4x12` centre Z 40 (Z 34–46, CP-G1). Gap Z 46–58. `s2_g1_landing_4x8` centre Z 62.
4. S2 `s2_squad_deck_20x20` centre Z 76, B5 at (±6, 0, 72). Breather Z 86–94 (O1 on −X), final breather Z 94–106.
5. K1 Z 106–122 (CP1, printer at X −4, Z 114). K2 Z 122–132 (CP2 at Z 130). Boss gate at Z 132. Connector Z 132–134.
6. Arena centre Z 148 (Z 134–162). Exit connector Z 162–164.
7. Post-boss K1 Z 164–180 (CP3). Teaching deck `s2_deck_arrival_8x8` Z 180–188 (CP-A1).
8. G2 Z 188–208: left wall inner face X −2, Z 186–198; right wall inner face X +2, Z 194–208; divider 1 at Z 190, X 0..2; divider 2 at Z 198, X −2..0. Mirror the left wall and divider 2 in X.
9. `s2_g2_landing_6x8` Z 208–216 (CP-A2). `s2_g3_dive_edge_6x2` Z 214–216. `s2_g3_hard_floor_6x8` Z 216–224 at Y −8. `s2_exit_deck_6x6` Z 224–230 at Y −8 (CP4). Portal frame at Z 230.
10. Preview: P1 (26, 8, 38), P2 (26, 8, 54), marked wall at X 28, Z 40–52, Y 6–14. O1: staging (−8, 0, 90), cache (−12, 5, 90).

Import FBX with scale 1 (UnitScaleFactor 100 already gives metres). Put LOD0/LOD1 in a LOD Group, and use _COL as the collider (or a MeshCollider). Use UV2 for baked lightmaps. Mark _COL objects as colliders only.

Target build: add the 30 m Target-only section (extended breather + `s2_squad_deck_22x22`) at Target Z 94–124 and shift everything after it by +30 m.

## Previews
- `previews/01_kit_lineup_sheet.png` — all 50 pieces, labelled.
- `previews/02_g1_double_jump_gap_12m.png` — G1 close-up with the 12.00 m dimension line.
- `previews/03_foundry_arena_overview.png` — arena with gate, walls, platforms, vents, banners, furnace walls.
- `previews/04_test_scene_mvp_route.png` — full 230 m MVP route in spec order, numbered.
- `previews/05_test_scene_corridor_pocket_gap.png` — S1 deck, G1 gap, S2 deck, preview ledges.
- `previews/_tiles/` — per-piece renders used for the lineup.

## Rebuild
```
cd source
blender -b --factory-startup -P make_textures_s2.py
blender -b --factory-startup -P build_sector2_kit.py
blender -b --factory-startup sector2_foundry_kit.blend -P the kit export script -- --output .. --format both --overwrite
blender -b --factory-startup sector2_foundry_kit.blend -P verify_fbx_s2.py
blender -b --factory-startup sector2_foundry_kit.blend -P render_previews_s2.py
```
Nothing was committed or pushed.
