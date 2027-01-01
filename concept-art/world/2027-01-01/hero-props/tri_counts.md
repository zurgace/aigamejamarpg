# Hero Props (Tripo) — Triangle Counts and FBX Round-Trip

Date: 2027-01-01. Source: `source/hero_props.blend`. Export: `export_kit.py --format both --uv-method lightmap`.
Raw Tripo meshes were ~4.4k–4.9k tris (text-to-3D, HD v3.1, face_limit 5000, untextured) and were collapse-decimated in Blender.

| Prop | Budget (LOD0) | Raw Tripo tris | LOD0 | LOD1 | Collision tris (collider) | LOD0 bounds, Blender m (x, y, z) | Pivot | FBX round-trip |
|---|---:|---:|---:|---:|---|---|---|:---:|
| `hp_printer_core` | < 3,000 | 4,446 | 2,842 | 1,420 | 36 (3 boxes joined) | 3.84 × 3.23 × 4.00 | base centre | PASS |
| `hp_boss_gate_seal` | < 2,500 | 4,866 | 2,352 | 1,176 | 118 (convex hull) | 3.58 × 0.77 × 3.60 | centre of seal | PASS |
| `hp_s2_foundry_crucible_gantry` | < 3,000 | 4,782 | 2,842 | 1,420 | 48 (4 boxes joined) | 3.96 × 2.18 × 3.99 | base centre | PASS |
| `hp_s2_foundry_stack_chunk` | < 3,000 | 4,794 | 2,842 | 1,420 | 192 (convex hull) | 4.54 × 4.17 × 8.00 | base centre | PASS |
| **Total** | | 18,888 | **10,878** | **5,436** | 394 | | | **4/4** |

FBX round-trip (`source/verify_fbx.py`, report in `source/verify_report.json`): each FBX re-imported into a clean Blender scene. `_LOD0`, `_LOD1` and `_COL` are present, triangle counts match the export manifest, scale is 1, rotation is 0, UV0 + UV2 (UVLightmap) are present, and UV2 lies within 0..1.

GLB re-import: same counts, scale and UVs. The collider comes back named `<asset>-colonly`, which is the pipeline's Godot collision suffix, so it is expected.

Textures: `source/textures/` holds the kit atlases downscaled to 512 px wide (S1 512×384, S2 512×256), packed into the .blend and embedded in the FBX/GLB. In Unity they can be swapped for the full kit atlas material, since the UV layout is identical.
