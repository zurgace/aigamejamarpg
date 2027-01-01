# Sector 1 blockout plan — legend and Unity notes

Date: 2027-01-01. Source: `sector1-greybox-spec.md`, identical locally and on `claude-mode` at `44a471b`, checked against GDD v0.5.1. The local GDD v0.5.2 adds only unrelated audio, UI and tuning changes.

## Unity coordinates

- **Units:** 1 Unity unit = 1 m.
- **Origin:** (0, 0, 0) is the centre of the Sector 1 entrance at floor level.
- **Axes:** +X is to the player's right, **+Y is up**, +Z is forward along the route. Coordinates are written (X, Y, Z). Platform sizes are width X × length Z.
- **Y** is the walkable top surface. Decks are 0.5 m thick, so a deck's centre is 0.25 m below its labelled Y.
- The route is 648 m long, from Z = 0 to the boss gate at Z = 648. The 24 m boss arena extends from Z = 648 to Z = 672 and is additional.

## How to read the plan

- Read the four panels from top to bottom. Each covers a consecutive Z range: 0–196, 196–368, 368–498 and 498–672 m.
- In each panel, **+Z runs to the right and +X runs downward**. This preserves the orientation of a true top-down view. No compass north is defined.
- The plan is to scale at **24 px/m** horizontally and vertically in the full-size PNG. Do not measure the smaller preview.
- The grid and ruler show 2 m (the build module), 10 m and 50 m intervals. Distance markers every 50 m are running distances from the start.
- Each panel has an aligned side-profile strip underneath. Its horizontal scale matches the plan; its vertical scale is compressed to 6.5 px/m.
- Labels such as `A2 · 8×12 m` give the spec's route element ID and its width × length.
- **Kit pieces are prefixed with `kit`**, for example `kit C2`. The spec's route elements and the art kit both use names such as A1 and C1, but these refer to different things.

## Legend

| Mark | Meaning |
|---|---|
| Light grey | Walkable decks and squad decks |
| Warm grey | Underground decks |
| Dashed grey centre line / empty space | Gap, measured edge to edge |
| Cyan `#3CDFE7` | Route edges, traffic directions, wall-run surfaces and guide strips |
| Amber `#F28C28` | Traffic portals (marked P), crossing cues, waiting cues and movement extremes |
| Green `#35A853` | Optional detours |
| Gold `#F2C94C` | Scrap caches: O1 = 30 scrap, O2 = 35 scrap |
| Purple `#8E5BD8` | Checkpoints, printer, boss-gate seal and squad closure barriers |
| Dark grey blocks | Squad cover, kit B5, 4 m along X × 1 m along Z |
| Light blocks marked +1 m | Raised combat pads |
| Black × | Enemy spawn point |
| Dashed white outline in wall-run gaps | MVP stepping platform |

No red is used because the spec defines no fixed telegraph zones.

## Length check

The script reads the layout tables directly from the spec and checks that all 59 route elements are contiguous, including gaps. It also checks each element's stated length against its Z range.

- Decks, rooms and drop shaft: **488 m**
- Gaps: **160 m**
- Total to boss gate: **648 m**
- Additional boss arena: **24 m**, ending at Z = 672 m

All 12 beats also match their stated Z ranges. The spec is consistent.

## Notes and approximations

- The plan shows the base route. In the **MVP**, an extra 20 × 20 m squad deck S4 is inserted at Z = 622–642; shift K1, K2, the boss gate and the arena by +20 m. MVP also replaces S3's enemies and adds stepping platforms at the three wall-runs.
- Marked **approx.** where the spec is incomplete:
  - Loudspeaker is at the specified Z = 6, but its X position is unspecified; drawn at X ≈ +5.5.
  - Traffic entry and exit barriers: the spec says which strips are open, but not the exact barrier pieces or shapes. The drawn white barriers are schematic.
  - Squad pad ramps: the spec requires ramps of about 20° or less. Dashed kit C4 ramps are drawn on the approach side of each pad; their actual positions are unspecified.
  - Printer position (−4, −26, 630) is exact. The dashed 4 × 4 m footprint is the previously proposed size.
- Checkpoint and cache symbols mark exact coordinates; the symbols themselves are not drawn to scale.
- C3–G12–C4 is drawn as one traffic segment, so its portals are at Z = 370 and Z = 424–426.
- Build from the numeric coordinates in the spec if any visual symbol differs slightly because of line thickness.

Regenerate on the box with `python3 make_blockout.py` (Pillow and NumPy required).
