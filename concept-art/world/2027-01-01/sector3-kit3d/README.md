# Sector 3 Crown Spire — 3D Modular Kit (`kit3d/`)

Lean modular environment kit for **Sector 3: Crown Spire approach**, built to `docs/design/sector3-greybox-spec.md` on `zurgace/aigamejamarpg`, branch `claude-mode`. Spec commit: **`132d539bc1f83eedb5a12a66ced1a05a4191097e`** (GDD v0.6.4). File blob: **`d8654467ff5fba5204bc868e732ed19a124c6bbc`**, fetched through the GitHub connector and unchanged at branch tip `4774a771`. Checked against `docs/GDD.md` (v0.6.5) Sector 3 and `docs/design/boss-sector3-astra.md`. Spec §15 overrides §§2–4 for the traversal gates in both MVP and Target.

Unity URP, 1 unit = 1 m, 2 m module, baked lighting, one shared atlas. Blender (x, y, z) maps to Unity (x, z, −y); Blender −Y is Unity +Z.

## Folder structure
- `source/sector3_crown_spire_kit.blend` — master scene, 50 collections. 48 playable pieces have LOD0, LOD1 and `_COL`; the two backdrops have LOD0 only. Render meshes have `UVMap` and `UVLightmap` (UV2), vertex colour `Color` (AO), and each collection has custom property `export_pivot`.
- `source/build_sector3_kit.py` — procedural build script. `pieces_a.py` to `pieces_d.py` are intermediate sources merged into it.
- `source/make_textures_s3.py`, `source/textures/` — shared 1024×512 PBR atlas: albedo, metallic, roughness, emission. Cells: pale steel, dark steel, hex panels, midnight-blue underside, gold, cyan, purple, lift blue.
- `source/gap_check_s3.py`, `gap_check.json` — traversal calculations. `source/measure_gaps_s3.py`, `source/measured_gaps_s3.json` — distances measured from the assembled preview route.
- `source/verify_fbx_s3.py`, `source/fbx_verify.json` — FBX round-trip check, **50/50 PASS**.
- `source/kit_meta.json` — spec ID, dimensions, pivot and role of every piece.
- `source/render_previews_s3.py` — lineup, arena and full-route previews; `build_route()` holds the assembly. `source/render_checks_s3.py` — straight isolated traversal checks.
- `fbx/`, `glb/` — 50 pieces each, exported with `tools/jam-pipeline/export_kit.py --format both`. `manifest.json` lists pivots, bounds and triangle counts.
- `tri_counts.csv`, `tri_counts.md` — triangle counts against budget.
- `NOTES.md` — spec gaps, PROPOSED items and Unity wiring.
- `AI_DISCLOSURE_entry.md` — disclosure log entry.

Repository targets: FBX in `Assets/_Game/Environment/Sector3/CrownSpire/Meshes/`, atlas in `Assets/_Game/Environment/Sector3/CrownSpire/Textures/`, docs and previews in `concept-art/world/2027-01-01/sector3-kit3d/`.

## Colour rules
- `M_S3_KitAtlas` is the shared atlas material. Bypass lanes and wedges add `M_S3_BypassGreen` (#35A853). The banner uses the extra swappable material `M_S3_GirlAccent_Swappable`, outside the arena.
- Lifts use blue #2878D0. Cyan marks traversal edges and wall-run surfaces.
- No red #E0402F is baked into the kit. Red is reserved for runtime energy-ring and boss telegraphs.
- Purple #8E5BD8 atlas cells occur only on the checkpoint pad, the printer console and the boss-gate seal.

## Pieces (50)
Total: **13,568 LOD0**, 5,124 LOD1, 1,350 collider triangles. All pieces are within their per-piece budgets. See `tri_counts.md`.

- **Transfer lift and Crown Anchor:** `s3_transfer_lift_6x6` (Y +12 → 0), `s3_crown_anchor_deck_12x12`, `s3_anchor_gate_6x6`, `s3_connector_4x12`, three `s3_cr1_spire_segment_t1..t3` (radius 9, 7, 5 m).
- **Spiral route:** lanes `s3_lane_4x4`, `s3_lane_4x6`, `s3_lane_4x8`, `s3_lane_4x16` (legacy, see NOTES), ramps, `s3_cr2_lift_4x4`, jump take-off and landings, squad decks 18/20/22 m, combat pad, B5 barricade, checkpoint pad.
- **Energy rings:** `s3_ring_deck_12x12`, `s3_ring_bypass_4x12`, `s3_bypass_wedge_4x3`. Only R1 (tier 1, route 18–30) and R2 (tier 3, route 214–226).
- **S3-A cliff dive:** `s3_s3a_dive_takeoff_4x6`, `s3_s3a_hard_floor_6x8`.
- **S3-B double jump:** `s3_s3b_takeoff_4x6`, `s3_s3b_landing_4x4`.
- **S3-C wall run and wall jump:** `s3_s3c_takeoff_ramp_4x8`, `s3_s3c_wall_left_10m` (mirror X), `s3_s3c_divider_left_2m`, `s3_s3c_wall_right_15m`, `s3_s3c_landing_4x4`.
- **Optional branches:** `s3_s3d_dive_platform_4x4`, `s3_cache_platform_4x4`, `s3_s3f_wall_16m`.
- **Tip and arena:** K1 printer room (pre- and post-boss), printer, K2 corridor, C23 boss gate; arena floor `s3_arena_floor_half_48m` × 2, CR7 perimeter, CR8 Titan Core housing, CR10 exit arch, banners outside the rim; exit bridge and drop shaft.
- **Backdrops:** underside slab and support fins.

## Traversal checks
Movement values are the same as Sector 2: run 8.0 m/s; jump 2.2 m with apex at 0.38 s; double jump +1.6 m in 0.324 s; air dash +5.0 m; falling gravity 45 m/s²; wall run 8.5 m/s for up to 1.6 s (13.6 m); wall jump 6 m/s away from the wall. Downward reach uses `J = 8 × (0.38 + √(2 × (2.2 − ΔY) / 45))`.

| Check | Spec distance | Measured in assembled route | Result |
|---|---:|---:|---|
| Tier 1 and tier 2 downward jumps, route 42–46 and 140–144 (ΔY −2) | 4 m | 3.99 m | Pass: single jump 6.50 m, margin 2.50 m |
| Tier 1 and tier 2 downward jumps, route 54–62 and 152–160 (ΔY −2) | 8 m | 7.98 m | Pass: jump + air dash 11.50 m, margin 3.50 m; single jump does not clear |
| S3-B, route 116–128 (level) | 12 m | 12.02 m | Pass: double jump + air dash 13.92 m, margin 1.92 m; 10.54 m without double jump, 8.92 m without dash |
| S3-C, route 238–260 (ΔY −4) | 22 m along route | 21.22 m straight chord | Pass as a wall-run gate: double jump + air dash reaches 15.34 m along the spec formula |
| S3-A dive, route 6–14 | 8 m drop | 8 m nominal | Pass: maximum forward travel during the dive 3.2 m, onto a 6 × 8 m floor |
| S3-D optional dive | 8 m drop | — | Pass, onto 4 × 4 m; 3.2 m forward travel fits |
| S3-E optional cache | 5 m above C2 | — | Needs double jump + ledge grab (controller tuning: jump + double jump 3.8 m, with ledge grab 5.8 m; jump + ledge grab 4.2 m) |
| S3-F optional wall run | 16 m level | 16 m in preview | One wall run covers 13.6 m, 2.4 m short; needs a wall jump to the opposite wall. Not a single-run pass |

S3-C: left wall 10 m (route 239–249), 1.18 s of wall running. The divider at route 249 blocks the left half. Crossing 4 m to the right wall takes 0.67 s. With along-wall input, contact is near route 254.33, leaving 5.67 m; without it, 11 m remain. Both are under 13.6 m. The right wall is 15 m long (route 245–260).

These are analytic checks, not Unity play tests. The measured vertical values in `source/measured_gaps_s3.json` include small raised trim on deck edges; the deck surfaces themselves are at the spec heights.

## Arena
Character-neutral 48 m diameter flat circle at (23.81, −48, 77). Two floor halves, straight panel grid, no concentric rings, no hazards and no cover. Entry C23 at local (0, 0, −24); exit CR10 at 90° (+X); CR8 Titan Core housing behind the back rim at local Z 24–28; CR7 perimeter 4 m tall. Open headroom above.

## Unity URP assembly
`build_route()` in `source/render_previews_s3.py` defines the preview placements in Unity coordinates. Use the start centres and headings in spec §§4.2–4.3, applying the §15 replacements. Most route pieces have their pivot at the entry centre of the walkable surface and extend toward Unity +Z; see `source/kit_meta.json` for exceptions.

S3-C: left wall inner face at local X −2, mirrored in X; right wall inner face at local X +2. Divider at route 249 covers local X −2 to 0.

Import FBX at scale 1 (the exporter writes Y-up FBX with UnitScaleFactor 100). Put LOD0 and LOD1 in a LOD Group, use `_COL` as collider only, and use UV2 for baked lightmaps. Connect both builds to the same main route; S3-F is Target-only (PROPOSED by the spec).

## Previews
- `previews/01_kit_lineup_sheet.png` — all 50 pieces.
- `previews/02_s3a_cliff_dive_8m.png` — S3-A, 8 m dive.
- `previews/03_tier1_downward_jumps_4m_8m.png` — tier 1 downward jumps.
- `previews/04_s3b_double_jump_gap_12m.png` — S3-B, 12 m gap.
- `previews/05_tier2_downward_jumps_4m_8m.png` — tier 2 downward jumps.
- `previews/06_s3c_wall_run_gate_22m.png` — S3-C in the assembled route.
- `previews/06b_s3c_wall_run_gate_top.png` — S3-C top view, straight reconstruction.
- `previews/07_s3d_optional_dive_8m.png` — S3-D.
- `previews/08_s3e_optional_cache_5m_above_c2.png` — S3-E.
- `previews/09_s3f_optional_wall_run_16m.png` — S3-F.
- `previews/10_astra_arena_overview_48m.png`, `previews/11_astra_arena_top_48m.png` — arena.
- `previews/12_test_scene_spec_route.png`, `previews/13_test_scene_top.png`, `previews/14_test_scene_spiral_side.png` — assembled spec route.
- `previews/_tiles/` — per-piece lineup renders (not staged).

Previews 02–06 show the assembled spiral, where other tiers partially obscure some checks. Several of these checks do not show numeric dimension labels in the image. Use the table in this README and `gap_check.json` for the numeric values.

## Rebuild
```
cd source
python3 make_textures_s3.py
blender -b --factory-startup -P build_sector3_kit.py
blender -b --factory-startup sector3_crown_spire_kit.blend -P tools/jam-pipeline/export_kit.py -- --output .. --format both --overwrite
blender -b --factory-startup sector3_crown_spire_kit.blend -P verify_fbx_s3.py
blender -b --factory-startup sector3_crown_spire_kit.blend -P render_previews_s3.py
```
Nothing was committed or pushed.
