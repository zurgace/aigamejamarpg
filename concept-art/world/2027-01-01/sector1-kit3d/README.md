# Sector 1 Skybridge — 3D Modular Kit (`kit3d/`)

Stylized cel-shaded anime modular environment kit for **Sector 1: Skybridge Causeway** (Unity URP, 60 FPS Low/Medium on RTX 2070, baked lighting, 2 m snapping grid).

## Folder Structure
- `source/sector1_skybridge_kit.blend` — Master Blender 5.3.1 source scene (26 collections, `LOD0` / `LOD1` / `COL`, `UVLightmap` UV2, `Color` vertex-AO attribute).
- `source/build_sector1_kit.py` — Deterministic procedural Blender build script.
- `source/make_textures.py` & `source/textures/` — 4 shared 1024×512 PBR atlas PNGs (`albedo`, `metallic`, `roughness`, `emission`; **32 KB total**).
- `fbx/` & `glb/` — 26 per-piece exports via `the export script` (Unity Y-up axes, unit scale, verified by clean Blender FBX re-import).
- `manifest.json` — Export manifest with pivots, bounds, and part counts.
- `tri_counts.csv` & `tri_counts.md` — Full triangle budget & FBX verification report (**26/26 PASS**, total LOD0: **8,348 tris**).
- `previews/` — Headless Cycles renders:
  - `01_kit_lineup_sheet.png` — Labelled 26-piece lineup sheet.
  - `02_closeup_printer_hub.png` — Close-up of `C20` Printer, `C21` Checkpoint Pad, `B4`/`B5` barriers, and swappable banners.
  - `03_closeup_boss_gate_corridor.png` — Close-up of `C23` Boss Gate, `B2` wall-run panel, swappable banners, and `OPT1` cantilever ledge.
  - `04_assembled_skybridge_vignette.png` — Full assembled Sector 1 hallway run proving 2 m grid snap alignment, with labelled `[OPT-A]` and `[OPT-B]` unreachable payoff spots.
- `REFERENCE_TRICKS.md` — Card-by-card mapping of the X realism thread referencing the coordinator reference mapping.
- `CONFLICTS.md` — Part C conflicts check against GDD v0.6.0 and Jan 1 steering decisions.
- `AI_DISCLOSURE_entry.md` — Jam disclosure log entry.

## Piece Catalog (26 Pieces, 2 m Grid)

| Piece ID | Spec | Dimensions (m) | Pivot (Unity Y-up) | LOD0 | LOD1 | COL | Role |
|---|---|---|---|---:|---:|---:|---|
| `s1_c1_deck_tile_2x2` | C1 | 2 × 2 × 0.5 | Top-centre (Y=0) | 124 | 0 | 12 | Base filler hex deck tile |
| `s1_c2_lane_open_4x8` | C2 | 4 × 8 × 0.5 | Top-centre (Y=0) | 180 | 60 | 12 | Open combat-pocket / wide deck lane |
| `s1_a1_lane_railed_4x8` | A1 | 4 × 8 × 0.5 (+1 m rails) | Top-centre (Y=0) | 396 | 156 | 36 | Standard FF13 hallway straight |
| `s1_a6_lane_short_4x4` | A6 | 4 × 4 × 0.5 (+1 m rails) | Top-centre (Y=0) | 300 | 156 | 36 | Short hallway straight |
| `s1_a2_lane_turn90` | A2 | 4 m wide, 8 m centre R, 90° | Entry centre (0,0,0) | 384 | 180 | 48 | Sweeping 90° hallway turn |
| `s1_a4_lane_broken_end_4x8` | A4 | 4 × 8 × 0.5 | Top-centre (Y=0) | 408 | 96 | 12 | Fractured far-end gap launcher |
| `s1_a5_lane_collapse_side_4x8` | A5 | 4 × 8 × 0.5 | Top-centre (Y=0) | 436 | 84 | 36 | Collapsed side-edge lane |
| `s1_c3_ramp_gentle_4x8` | C3 | 4 × 8 (1.2 m drop, 8.53°) | High-end centre | 136 | 48 | 12 | Gentle ramp (5× = R1 40 m × −6 m) |
| `s1_c4_ramp_pad_2x3` | C4 | 2 × 3 (1.0 m rise, 18.4°) | Low-end centre | 112 | 12 | 12 | Short step/pad ramp |
| `s1_pocket_widen_4to12` | POCKET | 4→12 × 8 × 0.5 | Narrow entry centre | 160 | 48 | 12 | FF13 hallway-to-mob-pocket flare |
| `s1_railing_4m` | RAIL | 0.24 × 4 × 1.0 | Base-centre | 196 | 48 | 12 | Standalone modular guard rail |
| `s1_pillar_support_2x10` | PILLAR | 2 × 2 × 10 | Base-centre | 344 | 36 | 12 | Under-deck megastructure column |
| `s1_underside_strut_4x6` | STRUT | 0.7 × 4 × 6 | Top-centre | 248 | 48 | 48 | Diagonal under-deck truss |
| `s1_b2_wallrun_panel_8x6` | B2 | 0.5 × 8 × 6 | Base-centre | 384 | 96 | 12 | Cyan-striped wall-run surface |
| `s1_b4_barrier_low_4x1` | B4 | 4 × 1 × 1.0 | Base-centre | 184 | 24 | 12 | Vaultable low cover block |
| `s1_b5_barrier_tall_4x2` | B5 | 4 × 1 × 2.0 | Base-centre | 244 | 36 | 12 | Full-height Gunner LOS cover |
| `s1_boss_banner_frame` | BANNER | 2.4 × 0.36 × 5.0 | Base-centre | 168 | 60 | 12 | Swappable per-girl accent banner |
| `s1_optional_ledge_4x4` | OPT1 | 4 × 4 × 0.8 | Top-centre (Y=0) | 272 | 48 | 12 | Early unreachable double-jump / Iris payoff ledge |
| `s1_k1_printer_room_14x16` | K1 | 14 × 16 interior (8 m tall) | Floor-centre | 1,220 | 156 | 120 | Calm pre-boss Printer Hub room |
| `s1_c20_printer_4x4` | C20 | 4 × 4 × 6.0 | Base-centre | 852 | 192 | 12 | Hero 3D Printer (cyan core, purple console) |
| `s1_c21_checkpoint_pad_2x2` | C21 | 2 × 2 × 0.12 | Base-centre | 160 | 36 | 12 | Purple interactable checkpoint pad |
| `s1_c24_k2_corridor_6x10` | C24 | 6 × 10 clear (6.5 m tall) | Floor-centre | 280 | 84 | 48 | K2 approach corridor into boss gate |
| `s1_c23_boss_gate_6x6` | C23 | 10.4 × 2.5 × 8.75 (6×6 clear) | Floor-centre | 828 | 96 | 36 | Character-neutral Boss Gate (purple seal) |
| `s1_bg_floating_fragments` | BG1 | ~80 × 16 × 56 | Cluster centre | 96 | 0 | 0 | Far skyline debris silhouettes (no COL) |
| `s1_bg_launch_tower` | BG2 | ~61 × 13 × 94 | Base-centre | 92 | 0 | 0 | Far skyline launch tower (no COL) |
| `s1_bg_orbital_ring_arc` | BG3 | ~185 m arc | Apex centre | 144 | 0 | 0 | Far shattered orbital ring (no COL) |

## Unity URP Assembly, Lighting & Swappable Dressing Guide

1. **Import FBX:** Drop `kit3d/fbx/*.fbx` into `Assets/Art/Sector1/Kit/`. Keep Scale Factor `1.0`, enable **Read/Write Off**, **Generate Lightmap UVs Off** (meshes already carry clean non-overlapping `UVLightmap` in UV2), and assign `_LOD0`/`_LOD1` to a `LODGroup` (switch at 18–25% screen height; cull tiny props at 4%) and `_COL` as a `MeshCollider` (disable its `MeshRenderer`).
2. **Materials (2 shared materials total for the entire kit):**
   - `M_S1_KitAtlas` (URP Toon / Lit): bind `s1_kit_atlas_albedo.png`, `metallic`, `roughness` (invert to Smoothness in URP), `emission` (HDR intensity `1.6–2.0` so only cyan lanes & purple interactables cross URP Bloom threshold `1.1`). Multiply vertex `Color` lightly (`0.85–1.0`) for free crevice/base AO.
   - `M_S1_GirlAccent_Swappable`: assigned to the inner cloth/panel quad of `s1_boss_banner_frame`. At runtime, set the active boss girl's accent colour & emblem texture via `Renderer.SetPropertyBlock()` without duplicating meshes or breaking SRP Batcher.
3. **Lighting, Skybox & Fog (RTX 2070 60 FPS Baked Target):**
   - **Skybox:** `skybox_sector1_skybridge_v2.jpg` (terracotta haze `#7E4033` / `#9E5242` / `#B4624C`).
   - **Directional Sun:** Low side angle **14° elevation**, warm `#FBD6BD`, Mixed/Baked Indirect, crisp hard/stepped toon shadows tinted cool `#4A5568`.
   - **Distance Fog:** URP Linear or Exponential Squared Fog tinted `#B4624C` (start ~45 m, fade horizon ~220 m) — neutral/low saturation so white/red combat telegraphs stay 100% dominant.
   - **Probes & AO:** Place 1 baked **Reflection Probe** per Skybridge stretch + 1 inside `K1` Printer Room, a **Light Probe Group** along the 2 m player path, and light baked Lightmap AO (skip heavy real-time SSAO if frame time tightens).
4. **Early Unreachable Payoff Spots:** Place `s1_optional_ledge_4x4` **+4.5 m** above the main A1 lane (`[OPT-A]`, Double Jump payoff) and pair an elevated `s1_b2_wallrun_panel_8x6` leading to `s1_optional_ledge_4x4` (`[OPT-B]`, Iris Wall Run payoff), placing a gold scrap cache on the ledge's gold plinth.
