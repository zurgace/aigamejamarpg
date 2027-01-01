# Pairing Lounge and printer checkpoint blockouts

Date: 2027-01-01. Sources: GDD v0.5.5 and `docs/design/sector1-greybox-spec.md` on `claude-mode` at `acdcc37`; the local copies match. Unity URP: 1 unit = 1 m, +X right, **+Y up**, +Z forward; coordinates are (X, Y, Z). On both plans +Z runs to the right and +X runs downward. **PROPOSED** marks every dimension or position not fixed by the GDD or spec, including earlier proposals from `../MODELER_NOTES.md` and values the spec itself calls proposed. Floors are 0.5 m thick (Spec §1); Y is the walkable top.

## 01 — Pairing Lounge

Plan: `pairing_lounge_plan.png`, 49 px/m; kidnapping detail 70 px/m. Local origin is the centre of the main floor (PROPOSED), Y = 0.

- **Room (PROPOSED):** retain the circular main floor from key-locations/04, 24 m in diameter, with a flush 12 m display inlay and a 10 m ceiling. Walls 0.5 m thick. The GDD places the lounge atop the megastructure but gives no room dimensions.
- **Portraits:** eight, from GDD §6.2. Frames P1–P8 retain the earlier proposed size, 1 × 0.2 × 2.4 m, standing on the floor; proposed centre height 1.2 m. Radius **5 m**, angles **0°, 45°, 90°, 135°, 180°, 225°, 270°, 315°** (PROPOSED), facing inward. Angle 0° is +Z and increases toward +X: X = r sin(angle), Z = r cos(angle). The plan lists exact coordinates.

| Portrait | Angle | X, Z |
|---|---:|---|
| P1 | 0° | 0, 5 |
| P2 | 45° | 3.54, 3.54 |
| P3 | 90° | 5, 0 |
| P4 | 135° | 3.54, −3.54 |
| P5 | 180° | 0, −5 |
| P6 | 225° | −3.54, −3.54 |
| P7 | 270° | −5, 0 |
| P8 | 315° | −3.54, 3.54 |

- **Kidnapping:** use one reusable Timeline and generic markers (GDD §7.4). Chosen girl G at (0, 0, 0), facing −Z. Seven rivals surround her at radius **3.6 m**, at angles **180° + (i + 0.5) × 360° / 7**, i = 0–6 (PROPOSED); all face inward. MVP: R1–R2 are bosses and R3–R7 are operators. Target: R1–R3 are bosses and R4–R7 are operators. Bosses step inward one at a time in sector order to radius **2.25 m** (PROPOSED).
- **Capture drone:** docking ring 6 m in diameter at Y = 6 m, retained from the earlier proposal. The drone descends and closes to radius **1.2 m**, covering Y = 0–2.2 m (PROPOSED), then the cutscene cuts as in the GDD. No collision on the drone ring.
- **Spawn and cameras (PROPOSED):** hero H at (0, 0, −8), facing +Z.
  - C1 arrival and selection: (0, 1.8, −11.2), aimed at (0, 1.3, 0), 70° horizontal FOV.
  - C2 kidnapping: (−7.5, 4, −6.5), aimed at (0, 1, 0), 60° horizontal FOV.
  - C3 katana: (6.5, 2, 5), aimed at (11.8, 1.2, 0), 50° horizontal FOV.
  - Drawn camera cones are shortened; the angles are the proposed horizontal fields of view.
- **Katana rack (PROPOSED):** 2 × 0.25 × 1.5 m, built into the +X wall and centred at (11.875, 1.5, 0). Katana drops inward to (10, 0, 0). This moves the rack from the earlier proposed lower landing into the main room so C3 can show the drop without changing levels.
- **Exit and player path (PROPOSED):** spawn → katana pickup → +X side of the room → 4 m exit at (0, 0, 12) → 4 × 8 m bridge descending from Y = 0 to −2 → lower landing 8 × 6 m, Z = 20–26, Y = −2 → downward lift 6 × 6 m, Z = 26–32, Y = −2. The bridge and lower landing reuse the earlier proposed elements; their bridge length and height difference were previously undefined. Fade in the lift to the next scene.
- **Materials and collision:** white main panels `#D9D8D3`, black hex display `#232429`, steel `#C8CBD0`, gold `#C9A45C`, cyan `#3CDFE7` route cues; outside view from `skyboxes/skybox_sector1_skybridge_v2.jpg`. The GDD ends the kidnapping with a smash cut, so the walk to the lift is optional staging (PROPOSED). If it is playable, add 4 m perimeter collision (Spec §13) and barriers along the bridge; otherwise use simple floor colliders.

## 02 — 3D printer checkpoint

Plan: `printer_checkpoint_plan.png`, 82 px/m. Local origin is the centre of the K1 entrance at floor level.

- **From Spec §4.7:** K1 is **14 × 16 m**, X = −7 to 7, Z = 0–16. CP1 trigger spans the room at **Z = 2**; respawn **(0, 0, 4)**. Printer **(−4, 0, 8)**, facing +X. K2 is **6 × 10 m**, Z = 16–26, with **6 m clearance**. CP2 respawn **(0, 0, 24)**, facing +Z; boss retries start at CP2. Boss gate at **Z = 26**. K1 and K2 have no enemies or hazards, and activating CP1 does not heal.
- **Proposed by the spec:** K1 ceiling **8 m**; boss gate **6 × 6 m**.
- **Other PROPOSED dimensions:** walls 0.5 m thick, outside the clear interior; entry 4 m wide; K1 exit 6 × 6 m; C20 printer footprint 4 × 4 m (X = −6 to −2, Z = 6–10), height 6 m; purple CP1 and CP2 pads 2 × 2 m and flush.
- **Interaction (PROPOSED):** upgrade UI standing spot U at **(−1, 0, 8)**, facing −X. Interaction radius **2 m**, centred on U; ignore the part overlapping the printer collider. Open with E / RB. Set the Spec §12 `Printer.interactionPoint` to U. Printing takes 2 s (GDD §10.3).
- **Camera (PROPOSED):** UI camera at **(3, 2, 11)**, aimed at **(−2.2, 1.4, 8)**, 55° horizontal FOV, framing the hero and printer behind the UI. Blend 0.4 s (Spec §8), then return to the gameplay camera 4.5 m behind the player (GDD §5).
- **Flow:** entry → CP1 → U, or bypass the printer on the +X side → K2 → CP2 → boss gate. A separate return route follows the −X side of K2. Keep X = 1 to 7 free of fixed props (PROPOSED). Paths are marked PROPOSED because the docs define only the anchor points.
- **Scrap:** neither document places a cache or drop in K1 or K2, so none is added. Sector 1 caches are O1 (30 scrap, (−25, −2, 155)) and O2 (35 scrap, (22, −26, 588)); robots and bosses provide the other scrap (GDD §10.1, Spec §6).
- **Reuse:** one prefab for all sectors. Sector 1 base coordinates = local + (0, −26, 622); with the MVP S4 insertion, local + (0, −26, 642). Pre-boss stops keep K2 and the boss gate. For the home base and post-boss stops, keep K1 and replace K2 and its gate with the required transition (PROPOSED). The final Sector 3 printer exits to the 8 × 8 m drop shaft (GDD §6.2). Keep every instance upright, including on the inverted Crown Spire.

| Sector | Materials (all swaps PROPOSED, following earlier art notes) |
|---|---|
| 1 — Skybridge | Steel walls `#C8CBD0`, floor `#7C8086`, black hex `#232429`, gold trim `#C9A45C` |
| 2 — Foundry Stacks (Target only) | Charcoal walls `#30343B`, floor `#45403C`, industrial underside `#3A3532` |
| 3 — Crown Spire, key-locations/01 | Midnight-blue walls and printer variant `#1B2A4A`, floor `#1C273A`, steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C` |

Keep purple `#8E5BD8` for interactions, cyan for routes and the printer glow, and gold for scrap in every sector. In Sector 3, reuse H1–H5 from key-locations/01; place the H2 window on the +X wall and any optional cabinets or racks outside the interaction circle and clear routes. Use `skyboxes/skybox_sector3_crown_spire_v2.jpg` for the exterior view.

## Documentation gaps and conflicts

- The GDD defines no lounge geometry, portrait angles, spawn, cameras, drone size or lounge exit. The intro timings in §6.2 label the whole opening as 0:00–0:05, while §11 allocates 4 minutes to the intro.
- GDD §6.2 summarizes the route as Pairing Lounge → Sector 1, but §10.1 places a printer at the home base after the intro and §11 puts a tutorial lane before Sector 1. The lift is labelled as leading to the home base / tutorial.
- The GDD does not say whether the hero walks out of the lounge after the smash cut, or whether the drone carries the chosen girl through the floor or ceiling.
- Neither the GDD nor the spec defines the printer interaction radius, UI camera, K1 entry width, or any scrap cache inside the printer room. Tab also has a Printer control binding (GDD §3); this plan only addresses interaction at the physical printer.
