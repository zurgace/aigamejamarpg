# Hero Props for the Sector 1 and Sector 2 Kits (Tripo + Blender cleanup)

Date: 2027-01-01. Made for Unity URP, targeting 60 FPS on an RTX 2070. Nothing was committed.

Four hero props were generated with Tripo text-to-3D (one attempt each, no retries) and cleaned up in Blender 5.3.1 headless on the box:
decimated to budget, LOD1 at 50%, simple collision, lightmap UV2 added at export, pivots set, and faces mapped onto the kit atlas palette.

| Asset | What it is | Kit piece it goes with | Placement (relative to the kit piece pivot, Blender axes: +Z up, kit front = -Y) |
|---|---|---|---|
| `hp_printer_core` | 3D printer core: gantry, print head, round print bed with cyan top, purple interaction console on the front (-Y) of the base, gold trim, black hex base | `s1_c20_printer_4x4` (also `s2_c20_printer_4x4`) | Offset (0, 0, 0), same base-centre pivot. Size 3.84 × 3.23 × 4.00 m, inside the 4 × 4 × 6 m footprint. **Note:** the current C20 already has a cyan core column and its purple console on the +X side. The hero core overlaps that column, so use it as a replacement for the inner column, or accept the overlap. See preview 05. |
| `hp_boss_gate_seal` | Purple energy-seal centrepiece: steel outer ring, black hex band, gold filigree ring, purple emissive core. Double-sided. | `s1_c23_boss_gate_6x6` (also `s2_c23_boss_gate_6x6`) | Offset (0, -0.50, 3.00): centred on the door, on the -Y face. The door face is at about y = -0.10 and the seal is 0.77 m thick, so its back sits just in front of the door. Diameter 3.58 m, inside the 6 m clear opening. Pivot is the seal centre. For the +Y face, rotate 180° about Z and use y = +0.50. |
| `hp_s2_foundry_crucible_gantry` | Foundry set piece: pouring ladle with an amber molten pool and spout, hung from a gantry on two legs, gold trim, hex feet | `s2_fd7_furnace_wall_8x12` / Foundry decks | Placed on the floor in front of the furnace wall, e.g. (0, -1.0, 0) from the wall centre, spout facing -Y. Size 3.96 × 2.18 × 3.99 m. Keep it out of the play lane; it is set dressing. |
| `hp_s2_foundry_stack_chunk` | Foundry stack hero chunk: tapered charcoal smelter tower, arched amber furnace mouth on -Y, side pipes, gold bands | `s2_bg_foundry_stack_24m` / backdrop edge of Foundry decks | Stand it on the floor at the edge of a deck or in the near backdrop, mouth facing the lane. Size 4.54 × 4.17 × 8.00 m. |

All placements except the kit footprints are **PROPOSED**.

## Files
- `fbx/`, `glb/`: `<asset>_LOD0`, `<asset>_LOD1`, `<asset>_COL` (GLB collider is `<asset>-colonly`). Metres, Y-up in FBX (Unity), pivot as in the table.
- `source/hero_props.blend`: one collection per asset, with `export_pivot` set. Textures are packed.
- `source/tripo_raw/`: raw Tripo GLB downloads and Tripo preview images.
- `source/build_hero_props.py`: cleanup script. `source/verify_fbx.py`: round-trip check. `source/build_report.json`, `source/verify_report.json`.
- `source/textures/`: 512 px kit atlas copies (albedo, emission, metallic, roughness) for S1 and S2.
- `previews/`: a 3-view and a turntable GIF per prop (01–04), plus one placement shot per prop (05–08). `previews/_turn/` holds the turntable frames.
- `manifest.json`: written by the export pipeline.

## Colour rules
- Faces are mapped to kit atlas cells: steel, dark steel, black hex, gold, cyan (printer bed), purple #8E5BD8 (printer console and gate core only) and furnace amber #D98A2B (Foundry molten and furnace mouth).
- Purple is used on 134 faces of the printer core LOD0 and 312 faces of the gate seal LOD0, and on none of the Foundry props.
- No red #E0402F: the delivered atlases have 0 pixels near it.
- No text, logos, brands or people.

## Known limits
- Tripo output was untextured geometry. Colour comes from atlas cell assignment by region, so it is flat cel colour, not painted detail.
- The printer core sits inside the existing C20 shell and overlaps its cyan column (see the table).
- The gate seal is a separate prop placed on the door. The door's own purple panels stay visible around it.
