# Sector 3 Crown Spire descent and Titan arena — legend and modeler notes

Date: 2027-01-01. Sector 3 is in the MVP. Sources: GDD v0.5.6 (`docs/GDD.md`), `docs/design/boss-sector3-astra.md`, and the Sector 1 greybox spec for the reused K1/K2 printer template and movement checks, all on `claude-mode` at `4f55c04`. No Sector 3 greybox spec exists in `docs/design/`. A local GDD.md copy outside this repository differs from v0.5.6 and was not used.

**PROPOSED** or **P** marks anything not fixed by these documents. Values that the documents themselves call proposed remain PROPOSED.

## Files and scales

- `sector3_blockout_plan.png`: full-size 6400 × 5680 plan.
- `sector3_blockout_plan_preview.png`: 1920 px wide preview; do not measure from it.
- `make_sector3_blockout.py`: regenerates both images. Run `python3 make_sector3_blockout.py` on the box with Pillow. It reads the pinned Git commit.
- Panel 1, unfolded plan and side profile: 13 px/m, with the same horizontal and vertical scale.
- Panel 2, spiral tiers: 13.5 px/m. Detail A: 27 px/m. Detail B: 25 px/m.
- Panel 3, arena: 18 px/m.
- Panel 1 inset: 3.8 px/m, schematic support and compressed horizontal spacing.
- Spiral and arena grids: 2 m minor lines, 10 m major lines. Unfolded plan: 10 m grid.

## Unity coordinates

- Unity URP: **+X right, +Y up, +Z forward**; 1 unit = 1 m; coordinates (X, Y, Z). Angles increase clockwise from +Z toward +X.
- **PROPOSED origin:** (0, 0, 0) is on the central spire axis at Crown Anchor floor height. Y is the walkable top surface. Decks are 0.5 m thick.
- Spiral and arena plans: +X right, +Z up on screen.
- Unfolded plan and details A/B: forward runs right, player-right runs down.
- Arena-local coordinates are relative to the arena centre, which is at approximately **(23.812, −48, 77)** in sector coordinates (**PROPOSED**).
- The Crown Spire hangs from the underside of the megastructure and narrows toward its tip. Gravity is normal. Keep every deck, printer and character upright; do not rotate whole rooms upside down.

## Legend

| Mark | Meaning |
|---|---|
| Light steel `#C8CBD0` | Flat lanes and decks |
| `#D5AA96` | Descending ramps |
| Blue `#2878D0` | Lifts |
| Darker steel `#7C8086` | Squad decks |
| Midnight blue `#1B2A4A` | Sector 3 printer rooms and corridor |
| Purple `#8E5BD8` | Checkpoints, printers and boss-gate seal |
| Green `#35A853` | Safe 4 m bypass beside each energy ring |
| Red `#E0402F` | Only the two energy-ring telegraph zones defined in GDD §8.6 |
| Cyan `#3CDFE7` / `#62F9FA` | Route directions, jump arcs, descent dimensions, drop-shaft edge and lock-on reference |
| Warm `#FBD6BD` | Titan Core and core-slam position |
| Empty space / dashed centre line | Gap; no floor |

Colours come from `sector1-skybridge/palette_card_v2.png`, with the Sector 3 material colours and blue lift cue from the earlier Sector 2–3 modeler notes.

## Values fixed by the documents and values proposed here

| Item | Documents | PROPOSED in this plan |
|---|---|---|
| Transfer lift and Crown Anchor | Downward lift through the lower hull, from Sector 1's post-boss printer in MVP (Sector 2 in Target). Horizontal exit through a 6 × 6 m gate. | 12 m transfer drop from Y = +12 to Y = 0, 6 × 6 m lift platform, 12 × 12 m anchor deck and 4 × 12 m connector. The transfer drop is not part of the 48 m descent. |
| Descent | Three tiers spiral around the spire, 16 m each, 48 m total. 4 m lanes; CR2 lifts drop 8 m in 2.0 s. Normal gravity. | Centreline joints on a 24 m radius circle. Straight rectangular modules with flush 4 m joints. 100 m per tier. Central spire radius 9, 7 and 5 m. |
| Per tier | Lifts, descending lanes and jumps. | One 8 m lift, two 2 m ramps of 8 m length (14.0°), one 4 m jump and one 8 m jump, each landing 2 m lower. |
| Energy rings | GDD §8.6: one on tier 1, one on tier 3; 12 × 12 m decks; radius 4 m; up to 3 m high; separate 4 m bypass. The whole section is marked proposed in the GDD. | R1 at Y = −8 m, route 18–30 m; R2 at Y = −40 m, route 214–226 m. Bypass on the outer side, with 3 m connecting wedges at each end. |
| Squads | GDD §9.2 lists three squads; GDD §11 adds one extra MVP squad of Strikers and Gunners. | One squad deck per tier: S1 18 × 18 m, S2 20 × 20 m, S3 22 × 22 m. S4 20 × 20 m at the tip before the printer. MVP compositions and all squad positions. |
| Checkpoints | Sector start, printer before the boss, boss-gate retry checkpoint, printer after the boss. | Additional C1, C2 and C3 at the end of each tier. C3 is on the level approach before S4. |
| Printer checkpoint | K1 14 × 16 m and K2 6 × 10 m from the Sector 1 greybox spec. | Reuse before the Titan at Y = −48 m, with the Sector 3 material swap. Post-boss stop reuses K1 without K2. |
| Arena | 48 m diameter flat circle at the tip, no hazards, cover or pits. At least 30 m open above. Entry 180°; CR8 behind the back rim at 0°. | Arena position beside the central spire, level connector, support arms and CR8 width of 8 m. |
| Exit | Exit arch or reopened entry; short bridge, post-boss printer, 8 × 8 m controlled drop shaft with cyan edge. | Exit at 90° (+X), CR10 6 × 6 m arch; 4 × 8 m bridge; 4 × 4 m link from printer to shaft. |
| Drop to the Bottom | Straight controlled drop, fade, braking field, no fall damage. | Depth is not defined. Only the top of the shaft is drawn; do not infer a depth. |

## Height and length checks

The script asserts that every element is contiguous in distance and elevation.

- Each tier: **8 + 2 + 2 + 2 + 2 = 16 m**. Three tiers: **16 × 3 = 48 m**, Y = 0 → −16 → −32 → −48 m.
- Tier 1 length: 8 + 4 + 6 + 12 + 4 + 8 + 4 + 8 + 8 + 6 + 18 + 8 + 6 = **100 m**.
- Tier 2: 6 + 4 + 6 + 16 + 8 + 4 + 8 + 8 + 6 + 20 + 8 + 6 = **100 m**.
- Tier 3: 4 + 4 + 6 + 12 + 4 + 8 + 4 + 8 + 8 + 6 + 22 + 8 + 6 = **100 m**.
- Descent: **300 m**. Tip: S4 20 + link 4 + K1 16 + K2 10 + arena 48 + bridge 8 + post-boss K1 16 + link 4 + shaft 8 = **134 m**.
- Total from the start of the spiral to the far end of the drop shaft: **434 m**, plus the 24 m approach from the spire axis through the Crown Anchor (the transfer lift occupies radii 3–9 m).
- Arena: entry (0, 0, −24) to opposite rim (0, 0, 24) = **48 m**; X extent −24 to +24 = **48 m**; radius **24 m**.

## Movement and gaps

GDD §5: run 8 m/s, jump height 2.2 m, time to apex 0.38 s, downward gravity 45 m/s², air dash 5 m. Sector 1 greybox spec formula for a downward landing: reach = 8 × (0.38 + √(2 × (2.2 − ΔY) / 45)).

| Gap | Count | ΔY | Jump reach | Reach with air dash | Margin |
|---|---:|---:|---:|---:|---:|
| 4 m, jump | 3 | −2 m | 6.50 m | 11.50 m | 2.50 m with a plain jump |
| 8 m, jump + air dash | 3 | −2 m | 6.50 m | 11.50 m | 3.50 m with air dash |

Gaps are straight and have the same length across their full 4 m width. Each is preceded and followed by at least 6 m of flat deck, plus the 8 m ramp before the first jump of each tier. The MVP route needs only jumps, air dashes and lifts. Falling into the void respawns the player at the last safe platform and removes 10% HP (GDD §5). Drawn jump arcs are schematic; their endpoints are exact.

## Energy rings

R1 is on tier 1 and R2 on tier 3. Neither shares a deck with a squad or a required landing run-up.

- Unparryable red `#E0402F` circular outline at **4 m** radius, with triangular marks, filling outward, and a rising hum. The active ring rises within the same circle, from the floor to **3 m**.
- Starts idle with a dark black-hex housing and no red. Cycle: **1.2 s warning → 0.8 s active → 2.0 s idle**, 4.0 s total. Safe time in the timed cycle: 3.2 s.
- Damage once per cycle: **10 HP and 15 posture**. No push. Cannot be parried or guarded. Leave the area or dash through with i-frames; jumping does not clear it.
- There is a 2 m margin from the circle to each side midpoint of the 12 × 12 m deck, and a separate 4 m bypass.

## Squads and checkpoints

| Squad | GDD §9.2 | PROPOSED MVP composition |
|---|---|---|
| S1, tier 1, Y = −14 | Bulwark + 2 Lancers | 3 Strikers |
| S2, tier 2, Y = −30 | Captain + 3 Strikers | 2 Strikers + 1 Gunner |
| S3, tier 3, Y = −46 | 2 Gunners + Bulwark + Striker | 2 Gunners + 2 Strikers |
| S4, tip, Y = −48 | Extra MVP squad of Strikers and Gunners | 2 Strikers + 2 Gunners |

Enemy spawn points inside each squad deck are not fixed; the cyan line marks a proposed squad activation line 2 m into the deck. For the Target build, remove or bypass S4 (**PROPOSED**) or retain it after team approval.

Printer template local coordinates start at the centre of the K1 entrance:

- K1: 14 × 16 m, X −7…7, Z 0…16. CP1 trigger at Z = 2; respawn (0, 0, 4). Printer (−4, 0, 8), facing +X.
- K2: 6 × 10 m, Z 16…26, clearance 6 m. CP2 respawn (0, 0, 24), 2 m before the boss gate. Boss retries start at CP2.
- C23 boss gate: 6 × 6 m at Z = 26, purple seal.
- **PROPOSED:** K1 ceiling 8 m (proposed by the spec), printer footprint 4 × 4 m and height 6 m, interaction point (−1, 0, 8) with 2 m radius, 2 × 2 m checkpoint pads.
- Pre-boss K1 sector coordinates = local + (23.812, −48, 27), with the same orientation.
- Sector 3 material swap (**PROPOSED**): midnight-blue walls and printer `#1B2A4A`, floor `#1C273A`, steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C`. Keep purple interactions and cyan routes.
- Post-boss printer: same K1, rotated 90° so its local +Z points along sector +X. Its left side, local −X, points along sector +Z.

## Titan arena

Arena-local coordinates; add −48 m to Y for sector elevation.

- Entry C23, 6 × 6 m, at (0, 0, −24). Player start **(0, 0, −18)**; boss start **(0, 0, 0)**. Both markers are proposed by the Astra spec. When the player crosses the gate, it closes and the encounter starts.
- CR8 Titan Core housing behind the back rim, Z = 24–28, at 0°.
- Phase 1: human scale. Phase 2: **about 8 m**, 4 m diameter collider. Phase 3: **about 15 m**, 8 m diameter collider. For the first growth she moves to **(0, 0, 12)** (**PROPOSED**); for the second she stays in place. Each growth transition takes 6.40 s.
- **Lock-on release and reacquisition: 52 m** horizontal distance from the boss root, in every phase. The drawn ring is centred on the boss start. It lies entirely outside the arena, 28 m beyond the rim when the boss is at the centre. Because the farthest two points in the arena are 48 m apart, lock-on cannot release through distance while both are inside.
- **Core slam:** on a Phase 2 or 3 break, she turns toward the player and slams her right gauntlet down at 0.50 s. The core rests **1.5 m above the floor**, sector Y = −46.5 m. Reach is up to 6 m from her centre in P2 and 10 m in P3, at least 2 m inside the rim. Example shown: **(0, 1.5, −10)**. Exposure lasts 2.5 s on a normal break and indefinitely on a forced break. The slam deals no damage. Phase 1 uses the standard deathblow.
- **No hazards in any phase.** Floor `#3A3E47`; no cover, pits or decorative concentric rings. CR7 perimeter is 4 m tall, with invisible collision to 8 m.
- Boss telegraphs are dynamic and are not drawn as fixed floor zones: P1 Pull wave, red radius 6 m, 0.90 s warning; P2/P3 giant stomp, red radius 4 m / 5 m, 1.20 s warning; P3 finger-flick shockwave, red expanding ring, 1.00 s warning. Giant punch uses a white parry flash.
- After defeat, the exit opens. The player crosses to the post-boss printer and drops through the 8 × 8 m shaft to the Bottom.

## Conflicts and gaps in the documents

1. There is no Sector 3 greybox spec, so the route layout is proposed. The earlier Sector 2–3 art notes proposed two lifts and a Target-tier wall-run on each tier; this blockout uses one lift per tier and adds ramps and downward jumps, with no wall-runs. Both versions total 48 m.
2. Astra spec §8 places an **F9 vestibule**, 4 m deep, outside the arena at Z = −24 to −28. The K1/K2 template uses a **10 m K2 corridor**. This plan treats the last 4 m of K2 as F9, which contains CP2 at Z = −26.
3. GDD §9.2 Sector 3 squads include Bulwarks, Lancers and a Captain, while the MVP in §12 has only Strikers and Gunners. No Sector 3 MVP substitution is specified; the compositions above are proposed.
4. GDD v0.5.6 §6.2 and Astra §8 describe the arena as the lowest tip of the spire. Neither gives the spire radius or says whether the arena is directly beneath the shaft. Here the arena is offset to the side (**PROPOSED**) so the hanging shaft does not occupy its 30 m headroom.
5. `Assets/_Game/Resources/Boss/Sector3.asset` has scrap **90** and posture **100 / 100 / 100**; the GDD and Astra spec give scrap **120** and posture **100 / 140 / 160**. This does not change the geometry.
6. The Astra spec header refers to GDD v0.5.5 and says the GDD wins. Its arena dimensions agree with v0.5.6.
7. The transfer lift height, depth from the drop shaft to the Bottom, spire radius, squad positions and Sector 3 intermediate checkpoints are undefined.
8. A newer **GDD v0.5.7** appeared on `claude-mode` at `266231b` during this work. This plan follows the requested v0.5.6. Version 0.5.7 enables basic wall-run in the MVP, but this route does not require it. It also adopts the 4 m K1 entry and 2 m printer interaction radius. There is still no Sector 3 greybox spec in that commit, and the boss asset values above are unchanged.

## Route elements

All lengths, positions and intermediate elevations in this table are **PROPOSED**, except the documented widths and sizes listed above and the tier boundary elevations. Coordinates are rounded to 0.01 m.

| # | Element | Route distance (m) | Width × length (m) | Y start → Y end | Start centre (X, Y, Z) | Heading in Unity (°) |
|---|---|---|---|---|---|---:|
| T1 | Start | 0–8 | 4 × 8 | 0 → 0 | (23.96, 0, 1.41) | 347.0 |
| T1 | L1 CR2 lift | 8–12 | 4 × 4 | 0 → −8 | (22.16, 0, 9.21) | 332.7 |
| T1 | Landing | 12–18 | 4 × 6 | −8 → −8 | (20.33, −8, 12.76) | 320.7 |
| T1 | R1 energy ring | 18–30 | 12 × 12 | −8 → −8 | (16.53, −8, 17.4) | 299.0 |
| T1 | Merge | 30–34 | 4 × 4 | −8 → −8 | (6.04, −8, 23.23) | 279.8 |
| T1 | Ramp | 34–42 | 4 × 8 | −8 → −10 | (2.09, −8, 23.91) | 265.4 |
| T1 | Jump gap | 42–46 | 4 × 4 | −10 → −12 | (−5.88, −10, 23.27) | 251.0 |
| T1 | Landing | 46–54 | 4 × 8 | −12 → −12 | (−9.66, −12, 21.97) | 236.7 |
| T1 | Jump gap | 54–62 | 4 × 8 | −12 → −14 | (−16.35, −12, 17.57) | 217.5 |
| T1 | Landing | 62–68 | 4 × 6 | −14 → −14 | (−21.21, −14, 11.22) | 200.7 |
| T1 | S1 squad | 68–86 | 18 × 18 | −14 → −14 | (−23.33, −14, 5.61) | 171.5 |
| T1 | Ramp | 86–94 | 4 × 8 | −14 → −16 | (−20.67, −14, −12.19) | 139.9 |
| T1 | C1 checkpoint | 94–100 | 4 × 6 | −16 → −16 | (−15.52, −16, −18.31) | 123.1 |
| T2 | Lane | 100–106 | 4 × 6 | −16 → −16 | (−10.49, −16, −21.59) | 108.7 |
| T2 | L2 CR2 lift | 106–110 | 4 × 4 | −16 → −24 | (−4.81, −16, −23.51) | 96.8 |
| T2 | Landing | 110–116 | 4 × 6 | −24 → −24 | (−0.84, −24, −23.99) | 84.8 |
| T2 | Lane | 116–132 | 4 × 16 | −24 → −24 | (5.14, −24, −23.44) | 58.2 |
| T2 | Ramp | 132–140 | 4 × 8 | −24 → −26 | (18.73, −24, −15) | 29.1 |
| T2 | Jump gap | 140–144 | 4 × 4 | −26 → −28 | (22.62, −26, −8.01) | 14.7 |
| T2 | Landing | 144–152 | 4 × 8 | −28 → −28 | (23.64, −28, −4.15) | 0.4 |
| T2 | Jump gap | 152–160 | 4 × 8 | −28 → −30 | (23.69, −28, 3.85) | 341.2 |
| T2 | Landing | 160–166 | 4 × 6 | −30 → −30 | (21.11, −30, 11.43) | 324.4 |
| T2 | S2 squad | 166–186 | 20 × 20 | −30 → −30 | (17.61, −30, 16.3) | 292.6 |
| T2 | Ramp | 186–194 | 4 × 8 | −30 → −32 | (−0.85, −30, 23.98) | 258.4 |
| T2 | C2 checkpoint | 194–200 | 4 × 6 | −32 → −32 | (−8.69, −32, 22.37) | 241.6 |
| T3 | Lane | 200–204 | 4 × 4 | −32 → −32 | (−13.97, −32, 19.52) | 229.6 |
| T3 | L3 CR2 lift | 204–208 | 4 × 4 | −32 → −40 | (−17.01, −32, 16.93) | 220.1 |
| T3 | Landing | 208–214 | 4 × 6 | −40 → −40 | (−19.59, −40, 13.87) | 208.1 |
| T3 | R2 energy ring | 214–226 | 12 × 12 | −40 → −40 | (−22.42, −40, 8.57) | 186.5 |
| T3 | Merge | 226–230 | 4 × 4 | −40 → −40 | (−23.76, −40, −3.35) | 167.2 |
| T3 | Ramp | 230–238 | 4 × 8 | −40 → −42 | (−22.88, −40, −7.25) | 152.8 |
| T3 | Jump gap | 238–242 | 4 × 4 | −42 → −44 | (−19.22, −42, −14.37) | 138.4 |
| T3 | Landing | 242–250 | 4 × 8 | −44 → −44 | (−16.57, −44, −17.36) | 124.1 |
| T3 | Jump gap | 250–258 | 4 × 8 | −44 → −46 | (−9.94, −44, −21.84) | 104.9 |
| T3 | Landing | 258–264 | 4 × 6 | −46 → −46 | (−2.21, −46, −23.9) | 88.1 |
| T3 | S3 squad | 264–286 | 22 × 22 | −46 → −46 | (3.78, −46, −23.7) | 53.6 |
| T3 | Ramp | 286–294 | 4 × 8 | −46 → −48 | (21.5, −46, −10.66) | 16.8 |
| T3 | C3 checkpoint | 294–300 | 4 × 6 | −48 → −48 | (23.81, −48, −3) | 0.0 |
| Tip | S4 squad | 300–320 | 20 × 20 | −48 → −48 | (23.81, −48, 3) | 0.0 |
| Tip | Link | 320–324 | 4 × 4 | −48 → −48 | (23.81, −48, 23) | 0.0 |
| Tip | K1 | 324–340 | 14 × 16 | −48 → −48 | (23.81, −48, 27) | 0.0 |
| Tip | K2 | 340–350 | 6 × 10 | −48 → −48 | (23.81, −48, 43) | 0.0 |
| Tip | Titan arena | 350–398 | 48 × 48 | −48 → −48 | (23.81, −48, 53) | 0.0 |
| Tip | Exit bridge | 398–406 | 4 × 8 | −48 → −48 | (47.81, −48, 77) | 90.0 |
| Tip | Post-boss K1 | 406–422 | 14 × 16 | −48 → −48 | (55.81, −48, 77) | 90.0 |
| Tip | Link | 422–426 | 4 × 4 | −48 → −48 | (71.81, −48, 77) | 90.0 |
| Tip | Drop shaft | 426–434 | 8 × 8 | −48 → −48 | (75.81, −48, 77) | 90.0 |
