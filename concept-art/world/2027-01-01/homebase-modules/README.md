# Home Base Growth Modules Kit (Synthwave + Endless Alice Inspiration Pass)

**Spec Reference**: `docs/design/home-base-spec.md` on `zurgace/aigamejamarpg` branch `claude-mode` (checked at HEAD `86fc257`, spec commit `166ce85`).
**Inspiration Pass**: Applied the "Apply now: home base modules" principles from `/workspace/jam-refs/endless-alice/INSPIRATION.md` (principles only — zero third-party images opened, traced, or copied; all additions marked **PROPOSED**; Elf owns final home base art).
**Target Engine**: Unity 6000.7.1f1 URP (1 unit = 1 m, 2 m module grid, Y-up via Blender FBX exporter, lightmap UV2 baked on every mesh).
**Readability & Palette**:
- Floor `#0F1426` with subtle `#125C76` / `#22D6EC` cyan grid (zero `#FFFFFF`, `#E0402F`, or magenta on floors).
- Main walls & bodies `#2A304E` / `#2C3454`; deep backing panels `#161A2E`.
- Matte-highlight chrome `#9E9A90` stepped with `#2C3454` (no white glare).
- Muted amber/gold `#D09E48` for E1 backdrop edge trim and C2 amber vat.
- Subdued matte jade `#4B7A69` for E4 placeholder lanterns (no bright white or strong emissive).
- Locked purple `#8E5BD8` **exclusively** on interactables (3D Printer, Resin Caster, Return Pad, and shared floating diamond marker). Character-neutral trophy plinths and portrait frames (zero likenesses, text, logos, or purple).

## Repo Target Paths
- Meshes (FBX + GLB): `Assets/_Game/Environment/HomeBase/Meshes/`
- Textures (5 PBR maps): `Assets/_Game/Environment/HomeBase/Textures/`
- Documentation & Previews: `concept-art/world/2027-01-01/homebase-modules/`

## Piece Inventory & Triangle Counts (17 Pieces, 17/17 FBX Round-Trip PASS)

| Group | Piece Name | Footprint / Pivot | LOD0 Tris | LOD1 Tris | `_COL` Tris | Notes |
|---|---|---|---:|---:|---:|---|
| Shared | `hb_return_pad_2x2` | 2×2 m, center bottom | 152 | 120 | 12 | `#8E5BD8` interactable pad |
| Shared | `hb_trophy_plinth_1x1` | 1×1 m, center bottom | 144 | 48 | 12 | Simple 1.2 m pedestal (Slot 1–3 + E4, zero purple) |
| Shared | `hb_sliding_wall_panel_4x4` | 4×4 m, center bottom | 68 | 36 | 12 | **PROPOSED**: plain `#161A2E` closed door panel |
| Shared | `hb_interact_marker_diamond` | 0.5×0.75 m, center bottom | 144 | 80 | 12 | **PROPOSED**: shared `#8E5BD8` floating diamond + bracket |
| E1 | `hb_e1_trophy_gallery_6x8` | 6×8 m, center bottom | 1,028 | 452 | 48 | Angular cyan portal, 3.1 m stepped `#161A2E`/`#D09E48` backdrop, cyan pool, 2 low scrap shelves |
| E2 | `hb_e2_caster_bay_6x8` | 6×8 m, center bottom | 1,112 | 696 | 48 | Angular cyan portal, horizontal comp: spare vat + railing, 3 overhead pipes, wall mould-tray rack |
| E3 | `hb_e3_portrait_lounge_14x8` | 14×8 m, center bottom | 1,392 | 528 | 36 | Angular portals (`-Z`, `-X`), sunset window (`+Z`), low wide `#2A304E` seating blocks, clear lift lane |
| E3 | `hb_portrait_wall_9slots` | 7.2×3.0 m, center bottom | 560 | 240 | 12 | Recessed `#161A2E` backing, 9 simple `#2C3454` frames, soft `#20C6DC` top strip |
| E4 | `hb_e4_lantern_annex_6x8` | 6×8 m, center bottom | 1,044 | 596 | 48 | **PLACEHOLDER** (Elf owns Miyako art): angular portal + 4 staggered faceted matte-jade `#4B7A69` lanterns |
| Printer | `hb_printer_tier0_base` | 4×4×6 m, center bottom | 452 | 196 | 12 | Shared `#161A2E` back panel, cyan ring, `#8E5BD8` console |
| Printer | `hb_printer_tier1_addon` | Same `(0,0,0)` pivot | 364 | 140 | 12 | P1 (100 scrap): `#2C3454` outer frame, 2nd cyan ring, side scrap hopper |
| Printer | `hb_printer_tier2_addon` | Same `(0,0,0)` pivot | 292 | 132 | 12 | P2 (160 scrap): 2 raised outward filament arms, glass bezel, scrap fill |
| Printer | `hb_printer_tier3_addon` | Same `(0,0,0)` pivot | 372 | 180 | 12 | P3 (310 scrap): angular crown gantry, 4 vertical cyan conduits, top ring (slow rotate, no extra light) |
| Caster | `hb_caster_tier0_base` | 2.0×2.4 m, center bottom | 124 | 92 | 12 | Low & wide `#2A304E` bench, empty vat 1, hand crank, `#8E5BD8` panel |
| Caster | `hb_caster_tier1_addon` | Same `(0,0,0)` pivot | 144 | 80 | 12 | C1 (90 scrap): 1st vat active in cyan `#22D6EC` + low curing lamp |
| Caster | `hb_caster_tier2_addon` | Same `(0,0,0)` pivot | 232 | 136 | 12 | C2 (150 scrap): slanted `#2C3454` hood + matte-chrome `#9E9A90` edge + 2nd vat in muted `#D09E48` |
| Caster | `hb_caster_tier3_addon` | Same `(0,0,0)` pivot | 244 | 148 | 12 | C3 (330 scrap): jointed pour arm + 3rd vat + compact lit curing chamber (lower & wider than printer) |
| **Total** | **17 pieces** | — | **7,868** | **3,900** | **336** | All meshes have UV0 (atlas) + UV1 (lightmap) |

## Exact Unity Placement Coordinates (Spec §3.2, K1 Room = `X -7..7, Z 0..16`)

| Module / Prop | Unity World Position `(X, Y, Z)` | Rotation Y | Activation / Notes |
|---|---|---:|---|
| `hb_printer_tier0_base` (+ `tier1/2/3_addon`) | `(-4.0, 0.0, 8.0)` | `0°` | Toggle P1/P2/P3 child GameObjects on at same pivot |
| `hb_caster_tier0_base` (+ `tier1/2/3_addon`) | `(4.0, 0.0, 8.0)` | `0°` | Faces `-X` toward interaction point `(2, 0, 8)` |
| `hb_return_pad_2x2` | `(4.0, 0.0, 13.0)` | `0°` | Return to previous sector/floor |
| `hb_interact_marker_diamond` (×3, **PROPOSED**) | `(-1.8, 2.3, 8.0)`, `(2.8, 2.4, 8.0)`, `(4.0, 1.5, 13.0)` | `0°` | Hover above Printer, Caster, Return Pad ONLY (zero on trophies/portraits) |
| `hb_e1_trophy_gallery_6x8` | `(10.0, 0.0, 12.0)` | `0°` | Flush to K1 `+X` wall (`X = 7, Z 10..14` doorway) |
| E1 Slot 1 `hb_trophy_plinth_1x1` | `(11.55, 0.16, 12.0)` | `-90°` | Sits on E1 dais in front of stepped backdrop |
| `hb_e2_caster_bay_6x8` | `(-10.0, 0.0, 12.0)` | `0°` | Flush to K1 `-X` wall (`X = -7, Z 10..14` doorway) |
| E2 Slot 2 `hb_trophy_plinth_1x1` | `(-11.55, 0.0, 10.5)` | `90°` | Faces `+X` beside spare resin vat |
| `hb_e3_portrait_lounge_14x8` | `(0.0, 0.0, 26.0)` | `0°` | Past lift (`Z 22..30`), sunset window faces `+Z` |
| E3 `hb_portrait_wall_9slots` | `(6.52, 0.0, 26.0)` | `0°` | Mounted flush on E3 `+X` interior wall |
| E3 Slot 3 `hb_trophy_plinth_1x1` | `(0.0, 0.0, 26.5)` | `0°` | Center lounge hero plinth facing `-Z` |
| `hb_e4_lantern_annex_6x8` (**PLACEHOLDER**) | `(-10.0, 0.0, 26.0)` | `0°` | Flush to E3 `-X` wall (`X = -7, Z 24..28` doorway) |
| E4 Miyako `hb_trophy_plinth_1x1` | `(-11.55, 0.16, 26.0)` | `90°` | Placeholder plinth on E4 dais |
| `hb_sliding_wall_panel_4x4` (×3, **PROPOSED**) | `(7.0, 0, 12.0)`, `(-7.0, 0, 12.0)`, `(-7.0, 0, 26.0)` | `0°` | Seals E1, E2, E4 doorways before unlock; slide `+4.0 m` on Y to open |

## Previews
- `previews/01_homebase_pieces_lineup.png` — Growth rooms, angular portals & shared props lineup
- `previews/02_homebase_layout_top_and_persp.png` — Full Growth State 4 assembled plan (top-down) + 3/4 perspective
- `previews/03_printer_tier_progression_0_to_3.png` — 3D Printer T0 → P1 → P2 → P3 additive strip
- `previews/04_caster_tier_progression_0_to_3.png` — Resin Caster T0 → C1 → C2 → C3 additive strip (lower & wider, 1→3 vats)
