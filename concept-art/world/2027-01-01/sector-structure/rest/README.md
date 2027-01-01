# Shared Rest Checkpoint Module — Sector Structure (2027-01-01)

Sector-neutral 12 × 12 m safe rest room, checkpoint rest pad, and home-base link console for the new **hallway → rest → hallway → jump quest → printer + boss** layout (S1-RC, S2-RC, S3-RC, and Final Approach rest upgrade).

## New Pieces (Zero Existing Pieces Modified)

| Piece | Repo Path | LOD0 Tris | LOD1 Tris | _COL Tris | UV Channels | FBX Round-Trip |
|---|---|---:|---:|---:|---:|---|
| `shared_rest_room_12x12` | `Assets/_Game/Environment/Shared/RestCheckpoint/Meshes/shared_rest_room_12x12.fbx` (+ `.glb`) | 708 | 316 | 84 | 2 (UVMap + Lightmap UV2) | PASS |
| `shared_rest_pad_2x2` | `Assets/_Game/Environment/Shared/RestCheckpoint/Meshes/shared_rest_pad_2x2.fbx` (+ `.glb`) | 116 | 84 | 12 | 2 (UVMap + Lightmap UV2) | PASS |
| `shared_rest_baselink_console_2x2` | `Assets/_Game/Environment/Shared/RestCheckpoint/Meshes/shared_rest_baselink_console_2x2.fbx` (+ `.glb`) | 236 | 140 | 12 | 2 (UVMap + Lightmap UV2) | PASS |
| **Total** | **3 new pieces** | **1,060** | **540** | **108** | **2** | **3/3 PASS** |

## Shared Synthwave Textures (512×512 2×2 Atlas)
- `Assets/_Game/Environment/Shared/RestCheckpoint/Textures/T_Shared_RestCheckpoint_albedo.png`
- `Assets/_Game/Environment/Shared/RestCheckpoint/Textures/T_Shared_RestCheckpoint_emission.png`
- `Assets/_Game/Environment/Shared/RestCheckpoint/Textures/T_Shared_RestCheckpoint_metallic.png`
- `Assets/_Game/Environment/Shared/RestCheckpoint/Textures/T_Shared_RestCheckpoint_metallic_smoothness.png` (Unity URP packed RGBA)
- `Assets/_Game/Environment/Shared/RestCheckpoint/Textures/T_Shared_RestCheckpoint_roughness.png`

## Unity Wiring & Placement Notes (Matches `unity-brief-sector-structure.md` Step 1)
1. **Material**: Create `M_Shared_RestCheckpoint.mat` (`Universal Render Pipeline/Lit`, Surface Opaque):
   - `_BaseMap` = `T_Shared_RestCheckpoint_albedo.png`
   - `_EmissionMap` = `T_Shared_RestCheckpoint_emission.png`, HDR Color `(1.2, 1.2, 1.2)`
   - `_MetallicGlossMap` = `T_Shared_RestCheckpoint_metallic_smoothness.png` (set sRGB OFF, Alpha Source = Input Texture Alpha)
2. **Prefab `RestCheckpoint`** (`Greybox/RestCheckpoint.cs`):
   - Root at floor center `(0, 0, 0)` (2 m grid aligned; 6 m wide portals at `Z = ±6.0 m` connect cleanly to 4 m or 6 m hallways).
   - Place `shared_rest_pad_2x2` at `(0, 0, 0)` (or `(0, 0, +0.5)`) — purple `#8E5BD8` interactable core + calm cyan `#1ED2E8` refill collar.
   - Place `shared_rest_baselink_console_2x2` at `(+2.6, 0, +2.2)` rotated `-25° Y` for **E / RB** Home Base travel & one-button return (`s1_rest`, `s2_rest`, `s3_rest`, `s4_rest`).
   - Safe trigger volume: `8 × 8 × 4 m` centered over the cyan perimeter floor inlay (sets checkpoint, refills HP/mana/stamina to full, posture to 0).
3. **Final Approach**: drop `shared_rest_pad_2x2` beside the existing `final_approach` printer (no extra room needed).
4. **Readability**: Zero magenta, white `#FFFFFF`, or red `#E0402F` on floor or walls. Telegraph decal tested outside portal: White WCAG `12.79`, Red WCAG `3.04`, Red ΔE `90.9`. Low (Bloom OFF) fallback reads identically crisp.
5. **PROPOSED items**: Open ribbed roof beams keep the Synthwave sunset skybox visible from inside the safe room; can be closed with a flat slab if a sector needs indoor occlusion.

## Previews
- `concept-art/world/2027-01-01/sector-structure/rest/previews/01_rest_room_telegraph_high_bloom.png`
- `concept-art/world/2027-01-01/sector-structure/rest/previews/02_rest_pieces_lineup.png`
- `concept-art/world/2027-01-01/sector-structure/rest/previews/03_rest_room_bloom_vs_low.png`
