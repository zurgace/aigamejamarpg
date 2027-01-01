# Sector 4 — Lantern Ward Modular Kit (PLACEHOLDER)

> **PLACEHOLDER ART ONLY.** Every mesh, texture, and lighting preset in this kit is a clean, readable **placeholder** built for greyboxing and playtesting. **Elf (The Nose Knows) owns final art and spectacle.** All pieces use simple silhouettes on the 2 m grid so final art can drop in without moving colliders or gameplay triggers.

## Authority & Scope
- **Spec:** `docs/design/sector4-miyako-stretch-spec.md` (**APPROVED**), `(local)` (14-item World asset list), and `GDD.md` v0.6.9.
- **Repo commit checked:** `claude-mode` at `095ff02` (spec content identical to `e7719e4`; handoff Unity check at `71f01fe`).
- **Engine & target:** Unity URP, baked lighting, 60 FPS Low/Medium on an RTX 2070, itch.io ZIP < 512 MiB.
- **Route:** 220 m linear FF13-style corridor (`Z = 0..220 m`), arrival at `Y = -48` joined level to Sector 3 post-boss K1 printer, `S4-G1` 8 m gap dropping `-2 m` to `Y = -50`, 3 locked squad decks (`S4-S1` 20×20 m, `S4-S2` & `S4-S3` 22×22 m), reused K1/K2 printer rooms, **36 m circular Lantern Ward boss arena** (`lockOnReleaseDistance = 40 m`), post-boss K1 printer, and exit drop shaft to Bottom (`Y = -80`).

## 14-Item Handoff Asset Mapping (`sector4-handoff.md`)

| # | Handoff Item | Priority | Exact Kit Asset(s) | Supporting Modular Pieces |
|---:|---|---|---|---|
| 1 | `s4_arrival_deck` | P1 | `s4_arrival_deck.fbx` (8×8 m, Y=-48) | `s4_checkpoint_pad_2x2` (S4-CP0 at Z=4) |
| 2 | `s4_lane_4m` | P1 | `s4_lane_4m.fbx` (4×4 m, 2 m grid) | `s4_lane_4x8`, `s4_lane_4x12`, `s4_corridor_arch_4x6`, `s4_corridor_wall_4x6`, `s4_lantern_sconce_1x2` |
| 3 | `s4_squad_deck_s1` | P1 | `s4_squad_deck_s1.fbx` (20×20 m, Z=20-40) | `s4_lock_gate_frame_4x6`, `s4_lock_barrier_4x5`, `s4_squad_corner_lantern_2x5`, `s4_combat_cover_low_4x1` |
| 4 | `s4_squad_deck_s2_s3` | P1 | `s4_squad_deck_s2_s3.fbx` (22×22 m, Z=68-90 & 102-124) | `s4_lock_gate_frame_4x6`, `s4_lock_barrier_4x5`, `s4_squad_corner_lantern_2x5` |
| 5 | `s4_gap_g1` | P1 | `s4_gap_g1.fbx` (4 m takeoff + 8.0 m gap + 8 m landing, ΔY=-2.0 m) | `s4_gap_takeoff_4x4`, `s4_gap_landing_4x8` |
| 6 | `s4_printer_k1` | P1 | `s4_printer_k1.fbx` (14×16×6 m, Z=136-152 & 202-218) | `s4_printer_console_4x4`, `s4_checkpoint_pad_2x2` (S4-CP1, S4-CP3) |
| 7 | `s4_vestibule_k2` | P1 | `s4_vestibule_k2.fbx` (6×10×6 m, last 4 m vestibule, Z=152-162) | `s4_boss_gate_6x6`, `s4_arena_connector_6x2`, `s4_checkpoint_pad_2x2` (S4-CP2) |
| 8 | `s4_arena_lantern_ward` | P1 | `s4_arena_lantern_ward.fbx` (36.0 m diameter flat floor, Z=164-200) | `s4_arena_floor_half_36m`, `s4_arena_perimeter_30deg`, `s4_arena_lockon_ring_40m`, `s4_arena_colonnade_arc_60deg`, `s4_exit_gate_6x6`, `s4_boss_banner_frame` |
| 9 | `s4_lantern_post` | P2 | `s4_lantern_post.fbx` (4 matte jade posts outside 36 m edge, R=20.6 m) | — |
| 10 | `s4_ward_lantern` | P2 | `s4_ward_lantern.fbx` (2 arena lanterns, `M_S4_WardLantern_Chartreuse` #B6FF3B) | — |
| 11 | `s4_cache_o1` | P3 | `s4_cache_o1.fbx` (4×4 m side platform off S4-C1, 30 XP/scrap) | `s4_cache_pedestal_2x2` |
| 12 | `s4_lighting_lantern_ward` | P2 | `s4_lighting_lantern_ward.json` (Unity URP baked jade & dark-wood preset) | Applied in all Cycles previews |
| 13 | `s4_drop_shaft` | P1 | `s4_drop_shaft.fbx` (8×2 m lip + 8×8×32 m shaft at Z=218-220+) | `s4_drop_shaft_lip_8x2`, `s4_drop_shaft_8x8` (12 m modular collar) |
| 14 | `s4_sector3_link` | P1 | `s4_sector3_link.fbx` (6×8 m level bridge at Y=-48, bypassed when S4 skipped) | — |

## Technical Conventions
- **Scale & axes:** 1 unit = 1 m, 2 m grid pivots. Blender `(x, y, z)` → Unity `(x, z, -y)` so entry-edge pivots extend along Unity `+Z`.
- **Per-piece structure:** `<name>_LOD0`, `<name>_LOD1`, `<name>_COL`. Visual LODs carry `UVMap` (atlas UV0), non-overlapping `UVLightmap` (UV2 inside `0..1`), and vertex colour AO (`Col`).
- **Shared 512×512 PBR atlas (`M_S4_KitAtlas`):** `s4_kit_atlas_{albedo,metallic,roughness,emission}.png`.
  - **Matte jade** (`#4B7A69`, `#2D4C42`) + **low-value warm-grey off-white** (`#9E9A90`, max RGB `172/168/158`, roughness 0.88, emission 0 — never reads as a `#FFFFFF` white telegraph).
  - **Zero red (`#E0402F`) pixels** anywhere in the atlas or meshes (verified: `red_px = 0`, `bright_white_px = 0`).
  - **Purple `#8E5BD8` strictly restricted** to interactables (`s4_checkpoint_pad_2x2`, `s4_printer_console_4x4`, `s4_boss_gate_6x6`) — verified 39/39 in `source/fbx_verify.json`.
  - **Curse chartreuse `#B6FF3B`** only on `s4_ward_lantern` (`M_S4_WardLantern_Chartreuse`, toggled on only while player is cursed).
  - **Character-neutral arena:** `s4_boss_banner_frame` uses `M_S4_GirlAccent_Swappable` (neutral matte jade default).
- **Exports:** `fbx/` (39 FBX for Unity URP) and `glb/` (39 GLB), generated via `tools/jam-pipeline/export_kit.py`.
