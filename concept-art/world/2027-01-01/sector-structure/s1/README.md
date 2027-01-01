# Sector 1 Skybridge — Sector Structure Additions (2027-01-01)

New modular Synthwave pieces supporting the restructured Sector 1 order:
**Arrival deck (12 m) → City Hallway A (S1, S2) → S1-RC Rest Room → Hallway B (S3, drop D1) → 24 m Lift → Skybridge Jump-and-Dash Quest (G01–G11 + Tunnels) → Printer K1 + K2 + Duelist Boss.**

All pieces map to the existing Synthwave `M_S1_KitAtlas` (1024×768 4×3). **Zero existing pieces modified; all existing GUIDs preserved.**

## New Pieces

| Piece | Repo Path | LOD0 Tris | LOD1 Tris | _COL Tris | UV Channels | FBX Round-Trip |
|---|---|---:|---:|---:|---:|---|
| `s1_arrival_deck_12x12` | `Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_arrival_deck_12x12.fbx` (+ `.glb`) | 280 | 128 | 36 | 2 | PASS |
| `s1_tunnel_lift_24m` | `Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_tunnel_lift_24m.fbx` (+ `.glb`) | 480 | 280 | 72 | 2 | PASS |
| `s1_landing_deck_stamina_6x8` | `Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_landing_deck_stamina_6x8.fbx` (+ `.glb`) | 128 | 96 | 12 | 2 | PASS |
| `s1_stepping_pad_4x4` | `Assets/_Game/Environment/Sector1/Skybridge/Meshes/s1_stepping_pad_4x4.fbx` (+ `.glb`) | 104 | 72 | 12 | 2 | PASS |
| **Total** | **4 new pieces** | **992** | **576** | **132** | **2** | **4/4 PASS** |

## Jump-and-Dash Quest Verification (`gap_check.json`)
Checked against corrected movement constants (`single_jump = 5.542 m`, `jump_air_dash = 10.542 m`; **starter moves only**, no double jump or wall run required):
- **Tunnel (Y −24) → Skybridge Start (Y 0)**: `s1_tunnel_lift_24m` vertical lift (24.0 m rise, 0 stamina) — **PASS**.
- **G01–G02 Broken Spans**: `8.0 m` gap → `+2.542 m` margin with Jump + Air Dash — **PASS**.
- **G03–G08 Floating Shuttles**: `8.5 m` max gap → `+2.042 m` margin with Jump + Air Dash — **PASS**.
- **G09–G11 Facade Stepping**: `4.5 m` step (`+1.042 m` single-jump margin) & `8.0 m` dash (`+2.542 m` margin) using `s1_stepping_pad_4x4` + `s1_landing_deck_stamina_6x8` — **PASS**.

## Unity Wiring & Placement Notes (Matches `unity-brief-sector-structure.md` Step 3)
1. Assign existing `M_S1_KitAtlas.mat` to all 4 new FBX meshes (zero new textures/materials needed).
2. Place `s1_arrival_deck_12x12` at CP0 home-base lift arrival (loudspeaker mast on left at `X = -5.1 m`).
3. Place `shared_rest_room_12x12` (from `world-structure-rest/`) as **S1-RC** between Hallway A and Hallway B.
4. Place `s1_tunnel_lift_24m` at Hallway B end (Y −24) rising cleanly to Y 0 Skybridge start (**S1-JQ**).
5. Tag every `s1_landing_deck_stamina_6x8` and `s1_stepping_pad_4x4` as a **Stamina Landing Pad** (resources spec §3); cyan edge strip reads cleanly with Bloom OFF on Low.
6. **PROPOSED**: Chose the 24 m vertical lift (`s1_tunnel_lift_24m`) over a rising ramp run to keep the sector footprint compact on the 2 m grid.

## Previews
- `concept-art/world/2027-01-01/sector-structure/s1/previews/01_s1_new_pieces_lineup.png`
- `concept-art/world/2027-01-01/sector-structure/s1/previews/02_s1_jump_dash_quest_layout.png`
- `concept-art/world/2027-01-01/sector-structure/s1/previews/03_s1_landing_edge_low_nobloom.png`
