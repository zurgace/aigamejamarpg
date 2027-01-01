# Sector 1 Skybridge — 3D Modular Kit v2 (`kit3d_v2/`)

Trim, filigree and detail pass on v1 (`../kit3d/`, left intact). **Drop-in replacement:** all 26 piece names, pivots, part names (`_LOD0`/`_LOD1`/`_COL`) and the 2 m snapping grid are identical to v1, and every gameplay piece has the same bounds as v1 (checked against both `manifest.json` files). Only the three backdrop pieces changed bounds, because their silhouettes are fuller; their pivots are unchanged.

Stylized cel-shaded anime modular environment kit for **Sector 1: Skybridge Causeway** (Unity URP, 60 FPS Low/Medium on RTX 2070, baked lighting, 2 m snapping grid).

## Folder Structure
- `source/sector1_skybridge_kit.blend` — Master Blender 5.3.1 source scene (26 collections, `LOD0` / `LOD1` / `COL`, `UVLightmap` UV2, `Color` vertex-AO attribute).
- `source/build_sector1_kit.py` — Deterministic procedural Blender build script.
- `source/make_textures.py` & `source/textures/` — 4 shared 1024×768 PBR atlas PNGs (`albedo`, `metallic`, `roughness`, `emission`; **~31 KB total**). v1 cells are unchanged in content and remapped: old top row → V 2/3–1, old bottom row → V 1/3–2/3. New bottom row (V 0–1/3) holds four tileable **gold filigree** trim bands: diamond chain, stepped meander, rivet/boss line, fine seam.
- `fbx/` & `glb/` — 26 per-piece exports via the export script (Unity Y-up axes, unit scale, verified by clean Blender FBX re-import).
- `manifest.json` — Export manifest with pivots, bounds, and part counts.
- `tri_counts.csv` & `tri_counts.md` — Full triangle budget & FBX verification report (**26/26 PASS**, total LOD0: **12,620 tris**, v1 was 8,348; LOD1 **2,292**, v1 was 1,800). Deltas per piece are in `tri_counts.md`.
- `previews/` — Headless Eevee renders with a toon ramp:
  - `01_kit_lineup_sheet_v2.png` — Labelled 26-piece lineup sheet.
  - `02_closeup_printer_hub_v1.png` / `_v2.png` — Printer hub close-up, before and after.
  - `03_closeup_boss_gate_corridor_v1.png` / `_v2.png` — Boss gate corridor close-up, before and after.
  - `04_assembled_skybridge_vignette_v1.png` / `_v2.png` — Assembled Sector 1 run on the 2 m grid, with the corrected `[OPT-A]` / `[OPT-B]` preview labels.
  - `05_vignette_player_height_v1.png` / `_v2.png` — Same vignette from player eye height (1.65 m), with the corrected OPT labels.
  - `06_vignette_player_to_gate_v1.png` / `_v2.png` — Player-height view from the K2 corridor toward the boss gate.
  - `07_before_after_v1_vs_v2.png` — Scene-level before/after sheet.
  - `08_before_after_pieces_v1_vs_v2.png` — Piece-level before/after sheet (lanes, printer, gate, pillar, tower, fragments, ring).
  - `09_pad_trim_before_after.png` — Ramp pad and checkpoint pad before and after the trim polish pass (Cycles).
  - Rendering: headless Eevee with a toon ramp (Shader to RGB → constant colour ramp), same cameras and lighting for v1 and v2. Toon shading and outlines are preview-only; the kit materials stay the PBR atlas. No inverted-hull outline was added, and fog is specified for Unity (below) but not rendered in these previews.
- `REFERENCE_TRICKS.md` — Card-by-card mapping of the X realism thread referencing the coordinator reference mapping.
- `CONFLICTS.md` — Part C conflicts check against GDD v0.6.0 and Jan 1 steering decisions.
- Jam disclosure log entry appended to the root `AI_DISCLOSURE.md`.

## Piece Catalog (26 Pieces, 2 m Grid)

| Piece ID | Spec | Dimensions (m) | Pivot (Unity Y-up) | LOD0 | LOD1 | COL | Role |
|---|---|---|---|---:|---:|---:|---|
| `s1_c1_deck_tile_2x2` | C1 | 2 × 2 × 0.5 | Top-centre (Y=0) | 152 | 0 | 12 | Base filler hex deck tile |
| `s1_c2_lane_open_4x8` | C2 | 4 × 8 × 0.5 | Top-centre (Y=0) | 492 | 84 | 12 | Open combat-pocket / wide deck lane |
| `s1_a1_lane_railed_4x8` | A1 | 4 × 8 × 0.5 (+1 m rails) | Top-centre (Y=0) | 572 | 180 | 36 | Standard FF13 hallway straight |
| `s1_a6_lane_short_4x4` | A6 | 4 × 4 × 0.5 (+1 m rails) | Top-centre (Y=0) | 392 | 180 | 36 | Short hallway straight |
| `s1_a2_lane_turn90` | A2 | 4 m wide, 8 m centre R, 90° | Entry centre (0,0,0) | 496 | 252 | 48 | Sweeping 90° hallway turn |
| `s1_a4_lane_broken_end_4x8` | A4 | 4 × 8 × 0.5 | Top-centre (Y=0) | 528 | 120 | 12 | Fractured far-end gap launcher |
| `s1_a5_lane_collapse_side_4x8` | A5 | 4 × 8 × 0.5 | Top-centre (Y=0) | 584 | 108 | 36 | Collapsed side-edge lane |
| `s1_c3_ramp_gentle_4x8` | C3 | 4 × 8 (1.2 m drop, 8.53°) | High-end centre | 424 | 144 | 12 | Gentle ramp (5× = R1 40 m × −6 m) |
| `s1_c4_ramp_pad_2x3` | C4 | 2 × 3 (1.0 m rise, 18.4°) | Low-end centre | 132 | 16 | 12 | Short step/pad ramp |
| `s1_pocket_widen_4to12` | POCKET | 4→12 × 8 × 0.5 | Narrow entry centre | 172 | 48 | 12 | FF13 hallway-to-mob-pocket flare |
| `s1_railing_4m` | RAIL | 0.24 × 4 × 1.0 | Base-centre | 224 | 60 | 12 | Standalone modular guard rail |
| `s1_pillar_support_2x10` | PILLAR | 2 × 2 × 10 | Base-centre | 424 | 48 | 12 | Under-deck megastructure column |
| `s1_underside_strut_4x6` | STRUT | 0.7 × 4 × 6 | Top-centre | 276 | 60 | 12 | Diagonal under-deck truss |
| `s1_b2_wallrun_panel_8x6` | B2 | 0.5 × 8 × 6 | Base-centre | 496 | 120 | 12 | Cyan-striped wall-run surface |
| `s1_b4_barrier_low_4x1` | B4 | 4 × 1 × 1.0 | Base-centre | 288 | 36 | 12 | Vaultable low cover block |
| `s1_b5_barrier_tall_4x2` | B5 | 4 × 1 × 2.0 | Base-centre | 316 | 48 | 12 | Full-height Gunner LOS cover |
| `s1_boss_banner_frame` | BANNER | 2.4 × 0.36 × 5.0 | Base-centre | 224 | 72 | 12 | Swappable per-girl accent banner |
| `s1_optional_ledge_4x4` | OPT1 | 4 × 4 × 0.8 | Top-centre (Y=0) | 332 | 60 | 12 | Sector 1 preview ledge (+5.0 m): double jump after boss slot 1, acrobatics after boss slot 2 |
| `s1_k1_printer_room_14x16` | K1 | 14 × 16 interior (8 m tall) | Floor-centre | 1,220 | 156 | 120 | Calm pre-boss Printer Hub room |
| `s1_c20_printer_4x4` | C20 | 4 × 4 × 6.0 | Base-centre | 1932 | 204 | 12 | Hero 3D Printer (cyan core, purple console) |
| `s1_c21_checkpoint_pad_2x2` | C21 | 2 × 2 × 0.12 | Base-centre | 176 | 44 | 12 | Purple interactable checkpoint pad |
| `s1_c24_k2_corridor_6x10` | C24 | 6 × 10 clear (6.5 m tall) | Floor-centre | 400 | 108 | 48 | K2 approach corridor into boss gate |
| `s1_c23_boss_gate_6x6` | C23 | 10.4 × 2.5 × 8.75 (6×6 clear) | Floor-centre | 900 | 120 | 36 | Character-neutral Boss Gate (purple seal) |
| `s1_bg_floating_fragments` | BG1 | ~125 × 44 × 77 | Cluster centre | 320 | 0 | 0 | Far skyline cards + fragments at 3 depth layers (no COL) |
| `s1_bg_launch_tower` | BG2 | ~61 × 13 × 98 | Base-centre | 256 | 0 | 0 | Far launch tower with catcher arms (no COL) |
| `s1_bg_orbital_ring_arc` | BG3 | ~185 m arc, 13 m tall | Apex centre | 360 | 0 | 0 | Far shattered orbital ring with station nodes (no COL) |

## Unity URP Assembly, Lighting & Swappable Dressing Guide

1. **Import FBX:** Drop `kit3d_v2/fbx/*.fbx` into `Assets/_Game/Environment/Sector1/Skybridge/`, replacing the v1 files of the same names (same pivots and bounds, so placed instances keep their transforms). The atlas grows from 1024×512 to 1024×768 and UVs were remapped, so **replace the four atlas textures together with the FBX**; v1 meshes on the v2 atlas, or the reverse, will sample the wrong cells. Keep Scale Factor `1.0`, enable **Read/Write Off**, **Generate Lightmap UVs Off** (meshes already carry clean non-overlapping `UVLightmap` in UV2), and assign `_LOD0`/`_LOD1` to a `LODGroup` (switch at 18–25% screen height; cull tiny props at 4%) and `_COL` as a `MeshCollider` (disable its `MeshRenderer`).
2. **Materials (2 shared materials total for the entire kit):**
   - `M_S1_KitAtlas` (URP Toon / Lit): bind `s1_kit_atlas_albedo.png`, `metallic`, `roughness` (invert to Smoothness in URP), `emission` (HDR intensity `1.6–2.0` so only cyan lanes & purple interactables cross URP Bloom threshold `1.1`). Multiply vertex `Color` lightly (`0.85–1.0`) for free crevice/base AO.
   - `M_S1_GirlAccent_Swappable`: assigned to the inner cloth/panel quad of `s1_boss_banner_frame`. At runtime, set the active boss girl's accent colour & emblem texture via `Renderer.SetPropertyBlock()` without duplicating meshes or breaking SRP Batcher.
3. **Lighting, Skybox & Fog (RTX 2070 60 FPS Baked Target):**
   - **Skybox:** `skybox_sector1_skybridge_v2.jpg` (terracotta haze `#7E4033` / `#9E5242` / `#B4624C`).
   - **Directional Sun:** Low side angle **14° elevation**, warm `#FBD6BD`, Mixed/Baked Indirect, crisp hard/stepped toon shadows tinted cool `#4A5568`.
   - **Distance Fog:** URP Linear or Exponential Squared Fog tinted `#B4624C` (start ~45 m, fade horizon ~220 m) — neutral/low saturation so white/red combat telegraphs stay 100% dominant.
   - **Probes & AO:** Place 1 baked **Reflection Probe** per Skybridge stretch + 1 inside `K1` Printer Room, a **Light Probe Group** along the 2 m player path, and light baked Lightmap AO (skip heavy real-time SSAO if frame time tightens).
4. **Sector 1 Preview Ledges (labels updated for GDD v0.6.1, `b386d39`):** GDD v0.6.1 §4.8 says to show a **5 m** high side ledge and marked wall-run facades in Sector 1 as previews, and not to put an unreachable, permanently missable cache there. Slot 1 grants double jump; slot 2 grants the acrobatics pack (wall run, wall jump, cliff dive, self-catch), which belongs to the slot, not to one girl (Iris by default; Rhea or Noa if they replace her). No double jump or wall run is available in Sector 1 in any build.
   - `[OPT-A]`: place `s1_optional_ledge_4x4` **+5.0 m** above the main A1 lane. Label: "5 m side ledge preview — reachable with double jump, granted by boss slot 1 (Lian / Kaede / Mireille)."
   - `[OPT-B]`: place an elevated `s1_b2_wallrun_panel_8x6` leading to `s1_optional_ledge_4x4` at **+5.0 m**. Label: "Marked wall-run facade + ledge preview — reachable with the acrobatics pack, granted by boss slot 2 (Iris by default; slot-owned)." The old "Iris Wall Run" label is retired.
   - No cache on either preview ledge. The gold plinth on `s1_optional_ledge_4x4` was recoloured to dark steel so it no longer reads as a gold scrap cache. Sector 1 caches O1/O2 stay on starter-reachable routes.

## v2 Detail Pass
- **Gold filigree:** trim-sheet bands from the new atlas row on lane edges, rail caps, pillar bands, gate and printer frames, plus thin bevelled inset strips where they read at gameplay distance.
- **Silhouettes:** chamfers and flush panel insets on lanes, rails and pillars; hex heat-tile relief on undersides (dark steel so it reads against the underside); greeble plates on the printer and vents on the gate crown.
- **Backdrop:** fuller skyline silhouette cards, floating fragments at 3 depth layers, launch tower with paired catcher arms, gantries and a tapered crown, orbital ring with inner rail and station nodes. All unlit silhouette colour, no collision.
- **Pad trim polish:** `s1_c4_ramp_pad_2x3` and `s1_c21_checkpoint_pad_2x2`, which had no detail in the initial v2 pass, now use the existing gold filigree bands and dark panel insets. Names, pivots, bounds and colliders are unchanged. The checkpoint keeps its purple interactable surfaces. FBX and GLB re-import checks passed for both pieces.
- **Colour rules kept:** no red `#E0402F`; purple `#8E5BD8` only on the printer console, checkpoint pad and gate seal; cyan lanes; swappable girl-accent banner material.

