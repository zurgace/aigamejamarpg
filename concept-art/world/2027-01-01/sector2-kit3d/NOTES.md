# Sector 2 kit — spec reconciliation and open items

Sources checked: `docs/design/sector2-greybox-spec.md`, `docs/design/boss-sector2-iris.md` and `docs/GDD.md` on claude-mode at `fb7053a` (GDD v0.6.3). The local copies in `docs/design/` are identical to `fb7053a`, and these three files are unchanged on the current `origin/claude-mode` tip. The Iris spec (§8) uses the shared Foundry arena from greybox spec §5 without moving anything: 28 m floor, four 8 × 6 m walls at 30/150/210/330°, two 4 × 4 m +1 m platforms with ramps, two Phase 2 vents at (±10, 0, 0), existing curb and collision. The kit matches that.

The spec says all of its layout values are **PROPOSED**. The kit follows them anyway, as instructed.

## Spec values used (MVP Z)
| Item | Spec | Built / placed |
|---|---|---|
| Route length | 230 m MVP (260 m Target) | Test scene runs Z 0–230 |
| G1 gap | 12 × 4 m, ΔY 0, Z 46–58 | Edges measured at Z 46.00 and 58.00 = 12.00 m |
| G1 landing | 4 × 8 m, Z 58–66 | `s2_g1_landing_4x8` |
| G1 clearance | No walls, rails or platforms within 8 m of either side | Kept clear; preview ledges are at X 24–28 |
| Molten | Decorative at Y −10, no damage | `s2_fd3_molten_surface_8x8` at Y −10 under the gap, no collider |
| Arena | 28 m diameter, entry/exit 6 m | Two floor halves, connectors 6 × 2 |
| Arena walls | Four 8 × 6 m, tangent at 30/150/210/330°, 0.5 m thick outside the circle | Placed at radius 14.25 so the inner face sits on the circle; aprons included |
| Platforms | P1 (9.01, 0, 6.31), P2 (−9.01, 0, −6.31), +1 m, 2 × 4 m ramps toward nearer entrance/exit | Centres measured correct; ramps on the exit side of P1 and entrance side of P2 |
| Vents | (±10, 0, 0), 4 × 4 m, Phase 2 | Two flush sockets |
| G2 | 20 m gap, 4 m wide; left wall X −2, d −2..10; right wall X +2, d 6..20; dividers at d +2 and d +10; Y −6..12 dividers | Walls and dividers placed to those spans, Y −2..8 walls, Y −6..12 dividers |
| G3 | Edge at Z 216, 6 × 8 m opening, hard floor Y −8 | Dive edge, hard floor at Y −8, exit deck at Y −8 |
| Exit | 6 × 6 deck, 4 × 4 portal at Z 230 | Exit deck and portal frame |

## Earlier proposals overridden by the spec
- The tunnel-hop section over molten pits is not on the spec route. G1 is an open 12 m gap with decorative molten 10 m below. Tunnel pieces stay in the kit as optional.
- Grind rails are not placed by the spec (Target tier, controller tuning). Rail pieces stay optional.
- The route is straight, so the 90° turn and the pocket flares are optional. Squad decks are placed directly.
- Steam-vent sockets are included: the greybox spec and the Iris spec both keep the two Phase 2 vents in the shared arena, even though Iris is the default boss.

## Piece IDs
The spec has no kit piece-ID list. Names use the spec's element names (G1, G2, G3, K1, K2, S1–S3, P1, O1, B5, FD2/FD3/FD7 from the Foundry dressing). Sector 1 IDs are kept for pieces with the same role.

## What the spec leaves open
1. **Kit piece breakdown.** No piece list, pivot convention or modular split is given for Sector 2. The split here follows the Sector 1 kit conventions.
2. **Wall thickness of G2 walls and dividers.** Only inner faces and spans are given. Walls are 0.5 m thick, extending outward from the inner face. Divider thickness is 0.58 m, centred on the given d.
3. **G2 wall markings.** Cyan strip relief sticks out up to 5 cm toward the lane from the structural inner face. If the wall-run contact plane must be exactly X ±2 including markings, inset the strips.
4. **Preview wall piece.** The cyan preview wall (X 28, Z 40–52, Y +6..+14) is 12 × 8 m. No dedicated piece exists; the preview scales `s2_arena_wall_panel_8x6` by 1.5 in length and 4/3 in height. A dedicated piece or a scaled prefab is needed in Unity.
5. **Platform orientation.** The spec says rotate each platform so one side faces the centre. The preview adds 45° to the radial angle, so the sides sit about 10° off the world axes and no side faces the centre. Placement centres are correct. In Unity, rotate each platform by its radial angle (55° / 235°) instead.
6. **O1 entrance markers.** The spec asks for green strips at the O1 entrance (Z 88–92). Green is not in the kit palette or atlas, so no green marker piece was made.
7. **Arena ceiling.** "At least 12 m or open." The kit leaves the arena open; furnace walls stand outside the floor.
8. **Perimeter collision.** Invisible perimeter collision, side boundaries and fall volumes are gameplay volumes, not kit meshes.
9. **Portal.** The blue #2878D0 portal surface is left as a runtime effect; only the frame is modelled.
10. **Steam.** Vent warning/active visuals and steam cards are runtime VFX. Backdrop smoke cards are placeholders.
11. **Banners.** Per-girl accent material is a separate material slot on `s2_boss_banner_frame`; the accent colours per girl are not specified.
12. **Target-only S3.** `s2_squad_deck_22x22` exists for Target. The Target extended breather uses the lane pieces.
13. **Jump numbers.** Fixed the 6000 Hz numeric dash cases in `source/gap_check.py` and `gap_check.json`. The previous simulation wrongly added the dash duration to airtime (11.98 / 15.36 m). Vertical motion now continues during the horizontal dash, giving **10.54 m** for jump + air dash and **13.92 m** for jump + double jump + air dash. These agree with the analytic values that match the spec: **10.54 m** and **13.92 m**. The measured 12.00 m G1 gap and all verified gap results are unchanged.
