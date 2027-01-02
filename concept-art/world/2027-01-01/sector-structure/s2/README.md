# Sector 2 Foundry — Sector Structure Additions (2027-01-01)

New modular Synthwave pieces supporting the restructured Sector 2 order:
**Hallway A (Entry, S2-S1) → S2-RC Rest Room → Hallway B (S2-S2, +Target S2-S3) → ~94 m Wall-Run Quest (Trial Pylon → G1 12 m → W1 18 m → W2 20 m → Trial Exit Gate) → Pre-Boss K1 + K2 + Foundry Arena → Post-Boss G2/G3.**

All pieces map to the existing Synthwave `M_S2_KitAtlas` (1024×512 4×2). **Zero existing pieces modified; all existing GUIDs preserved.**

## New Pieces

| Piece | Repo Path | LOD0 Tris | LOD1 Tris | _COL Tris | UV Channels | FBX Round-Trip |
|---|---|---:|---:|---:|---:|---|
| `s2_trial_pylon_2x4` | `Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_trial_pylon_2x4.fbx` (+ `.glb`) | 172 | 124 | 12 | 2 | PASS |
| `s2_w1_wall_14x10` | `Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_w1_wall_14x10.fbx` (+ `.glb`) | 196 | 148 | 12 | 2 | PASS |
| `s2_w1_landing_deck_6x8` | `Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_w1_landing_deck_6x8.fbx` (+ `.glb`) | 128 | 96 | 12 | 2 | PASS |
| `s2_trial_exit_gate_6x6` | `Assets/_Game/Environment/Sector2/Foundry/Meshes/s2_trial_exit_gate_6x6.fbx` (+ `.glb`) | 204 | 140 | 36 | 2 | PASS |
| **Total** | **4 new pieces** | **700** | **508** | **72** | **2** | **4/4 PASS** |

## ~94 m Wall-Run Quest Verification (`gap_check.json`)
Checked against corrected movement constants (`single_jump = 5.542 m`, `jump_double_jump_air_dash = 13.920 m`, `wall_run_max = 13.6 m` at `8.5 m/s × 1.6 s`, `wall_jump = 2.2 m / 6 m/s away`):
- **G1 (12.0 m Double-Jump Gap)**: reach `13.920 m`, margin `+1.920 m`, fails without double jump by `1.458 m` — **PASS**.
- **W1 (18.0 m Single Wall-Run Gap)**: `s2_w1_wall_14x10` centered across gap → `2.5 m` entry jump (`+3.042 m` margin) + `12.0 m` wall run (`≤ 13.6 m`, `+1.6 m` margin) + `3.5 m` exit jump (`+2.042 m` single-jump margin) — **PASS**.
- **W2 (20.0 m Wall-Run → Wall-Jump → Wall-Run)**: reuses existing G2 layout (`s2_g2_wall_left_12x10`, `s2_g2_divider_2m`, `s2_g2_wall_right_14x10`, `s2_g2_landing_6x8`) → `2.0 m` entry + `8.5 m` left run (`+5.1 m` margin) + `2.0 m` lateral / `2.5 m` forward wall-jump + `8.5 m` right run (`+5.1 m` margin) + `2.0 m` exit = `23.5 m` comfortable span vs `20.0 m` gap (`+3.5 m` margin) — **PASS**.
- **Total Course Length**: Entry/Pylon (`8 m`) + G1 takeoff/gap/landing (`32 m`) + W1 gap/landing (`26 m`) + W2 gap (`20 m`) + Exit Gate deck (`8 m`) = **`94.0 m`**.

## Unity Wiring & Placement Notes (Matches `unity-brief-sector-structure.md` Step 2)
1. Assign existing `M_S2_KitAtlas.mat` to all 4 new FBX meshes.
2. Place `shared_rest_room_12x12` (from `world-structure-rest/`) as **S2-RC** between Hallway A and Hallway B.
3. Place `s2_trial_pylon_2x4` at **S2-JQ** entrance (triggers `WallRunTrial = true` inside course volume; cyan energy core keeps it distinct from `#8E5BD8` checkpoints).
4. Place `s2_w1_wall_14x10` at `X = -3.6 m` spanning W1's 18 m gap, followed by `s2_w1_landing_deck_6x8` tagged as a **Stamina Landing Pad** (cyan perimeter edge readable with Bloom OFF on Low).
5. Place `s2_trial_exit_gate_6x6` before pre-boss K1 (clears `WallRunTrial` on crossing).
6. **Fallback A note**: If REX MODE declines temporary WallRunTrial, swap W1/W2 for double-jump gaps using `s2_w1_landing_deck_6x8` and leave `s2_w1_wall_14x10` as unreachable side scenery.

## Previews
- `concept-art/world/2027-01-01/sector-structure/s2/previews/01_s2_new_pieces_lineup.png`
- `concept-art/world/2027-01-01/sector-structure/s2/previews/02_s2_wallrun_quest_94m_layout.png`
- `concept-art/world/2027-01-01/sector-structure/s2/previews/03_s2_w1_landing_edge_low_nobloom.png`
