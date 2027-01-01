# Sector 3 Crown Spire — Sector Structure Additions (2027-01-01)

New modular Synthwave pieces supporting the restructured Sector 3 order:
**Transfer Lift + Crown Anchor + Connectors → Hallway A (~80 m, S3-S1) → S3-RC Rest Room → Hallway B (~90 m, S3-S2 + S3-S3) → S3-JQ Entry → 300 m Spiral Jump Quest (tiers 1–3, former squad decks open passage) → Tip K1 + K2 + 48 m Titan Arena.**

All pieces map to the existing Synthwave `M_S3_KitAtlas` (1024×512 4×2). **Zero existing pieces modified; all existing GUIDs preserved.**

## New Pieces

| Piece | Repo Path | LOD0 Tris | LOD1 Tris | _COL Tris | UV Channels | FBX Round-Trip |
|---|---|---:|---:|---:|---:|---|
| `s3_hall_turn90_6x6` | `Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_hall_turn90_6x6.fbx` (+ `.glb`) | 180 | 124 | 36 | 2 | PASS |
| `s3_hall_widen_4to18` | `Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_hall_widen_4to18.fbx` (+ `.glb`) | 60 | 60 | 12 | 2 | PASS |
| `s3_landing_deck_stamina_6x8` | `Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_landing_deck_stamina_6x8.fbx` (+ `.glb`) | 128 | 96 | 12 | 2 | PASS |
| `s3_jq_entry_arch_6x6` | `Assets/_Game/Environment/Sector3/CrownSpire/Meshes/s3_jq_entry_arch_6x6.fbx` (+ `.glb`) | 204 | 140 | 36 | 2 | PASS |
| **Total** | **4 new pieces** | **572** | **420** | **96** | **2** | **4/4 PASS** |

## Hallway & Spiral Quest Verification (`gap_check.json`)
- **Crown Anchor U-Loop (Y 0, PROPOSED layout choice)**: Hallway A (~80 m out from Crown Anchor with existing `s3_squad_deck_18x18` for S3-S1) → `s3_hall_turn90_6x6` → `shared_rest_room_12x12` (**S3-RC**, 12 m) → `s3_hall_turn90_6x6` → Hallway B (~90 m back with existing `s3_squad_deck_20x20` S3-S2 & `s3_squad_deck_22x22` S3-S3) → `s3_jq_entry_arch_6x6` (**S3-JQ**) directly into Spiral start. Zero gaps on the halls.
- **Spiral Jump Quest (300 m, all post-slot-2 moves guaranteed)**:
  - `S3-A` Cliff Dive: `8.0 m` drop — **PASS**.
  - `S3-B` Double-Jump Gap: `12.0 m` (`13.920 m` reach, `+1.920 m` margin) — **PASS**.
  - `S3-C` Wall-Run + Wall-Jump Gate: `22.0 m` span (`10 m` left + `15 m` right, each run `≤ 13.6 m`) — **PASS**.
  - Former spiral squad decks become open stamina-refill passage (barriers & squad triggers disabled).

## Unity Wiring & Placement Notes (Matches `unity-brief-sector-structure.md` Step 4)
1. Assign existing `M_S3_KitAtlas.mat` to all 4 new FBX meshes (remember to wire `s3_kit_atlas_metallic_smoothness.png` from `world-synthwave-s3/` to `_MetallicGlossMap`).
2. Use `s3_hall_widen_4to18` to connect `s3_lane_4x8` / `s3_lane_4x16` into existing `s3_squad_deck_{18,20,22}`.
3. Place `shared_rest_room_12x12` (from `world-structure-rest/`) as **S3-RC** at the U-loop turn between Hallway A and Hallway B.
4. Place `s3_jq_entry_arch_6x6` at **S3-JQ** (spiral route start) and tag `s3_landing_deck_stamina_6x8` pads on the spiral as **Stamina Landing Pads** (cyan edge readable with Bloom OFF on Low).

## Previews
- `concept-art/world/2027-01-01/sector-structure/s3/previews/01_s3_new_pieces_lineup.png`
- `concept-art/world/2027-01-01/sector-structure/s3/previews/02_s3_crown_halls_and_jq_layout.png`
- `concept-art/world/2027-01-01/sector-structure/s3/previews/03_s3_landing_edge_low_nobloom.png`
