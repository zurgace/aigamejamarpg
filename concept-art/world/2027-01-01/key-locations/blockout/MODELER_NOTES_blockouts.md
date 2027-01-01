# Pairing Lounge and printer checkpoint blockouts

Updated 2027-01-01 for **GDD v0.5.7**. Sources: `docs/GDD.md` and `docs/design/sector1-greybox-spec.md` on `claude-mode` at `edb48ee`. The GDD is unchanged from `266231b`, and the repository copies match. Unity URP: 1 unit = 1 m, +X right, **+Y up**, +Z forward; coordinates are (X, Y, Z). On both plans +Z runs to the right and +X runs downward. **PROPOSED** marks anything not fixed by the documents. GDD v0.5.7 adopted most of the previous blockout, so those values are no longer marked proposed. Values that the GDD itself calls proposed are identified as such.

Previous v0.5.5 plans, previews, script and notes remain in git history.

## Opening flow

**Pairing Lounge → T0 tutorial lane → home-base printer room K1 → Sector 1 CP0 (0, 0, 2), facing +Z.**

The title screen and the kidnapping cutscene are part of this opening (GDD §6.2). K1 remains the printer-room ID; the tutorial lane is T0. Proposed scene hand-off (§6.2.3): `Opening` → `Tutorial` → `HomeBase_Printer` → `Greybox_Arena`, spawning at CP0 with the katana equipped. Skipping the cutscene still loads T0 and keeps the lineup.

## 01 — Pairing Lounge

Plan: `pairing_lounge_plan.png`, 46 px/m; kidnapping detail 70 px/m; drone-exit section 60 px/m. Local origin is the centre of the main floor, Y = 0.

- **Room:** circular floor **24 m** in diameter and 0.5 m thick, with a flush **12 m** black-hex display inlay and a **10 m** ceiling. Walls are 0.5 m thick. The wall is now continuous: the former 4 m exit at (0, 0, 12), the descending bridge, the lower landing and the lift are removed. This is a cutscene set; the player does not walk through it.
- **Hero and portraits:** hero H at **(0, 0, −8)**, facing +Z. Eight portraits, each 1 × 0.2 × 2.4 m, at radius **5 m**, facing inward. Shrink or fade out the portrait display when the kidnapping begins. During the sweet scene, fade P5 and the hero for C1 only (proposed in GDD).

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

- **Kidnapping:** chosen girl G at **(0, 0, 0)**, facing −Z. Seven rivals at radius **3.6 m**, angles **180° + (i + 0.5) × 360° / 7**, facing inward. MVP: R1–R2 bosses and R3–R7 operators. Target: R1–R3 bosses and R4–R7 operators. Bosses step inward to radius **2.25 m** to speak, then return to 3.6 m.
- **Floor hatch (proposed in GDD §6.2.1):** circular, **4 m diameter**, centred on the display at **(0, 0, 0)**. Cut both the floor and the display inlay, and disable the floor collider at that opening.
- **Drone exit (proposed in GDD):** the drone starts on the 6 m diameter docking ring (radius 3 m) at Y = 6 m and descends to the centre, closing to radius **1.2 m**, covering Y = 0–2.2 m. The hatch opens and the drone carries her straight down from **(0, 0, 0)** to **(0, −4, 0)**; then the hatch closes. The drone encloses her in a light field without striking her and has no gameplay collision.
- **Hatch construction (PROPOSED):** two sliding leaves retract beneath the display inlay along ±Z. Use black-hex tops to match the display inlay and a thin gold `#C9A45C` rim; the cyan edge on the plan is a drawing cue. Build a 4 m diameter shaft from the floor to at least Y = −5 m, with a dark interior. Clearance between the closed drone and the hatch edge is 0.8 m on every side.
- **Katana and hero exit:** rack 2 × 0.25 × 1.5 m built into the +X wall, centred at **(11.875, 1.5, 0)**. The katana drops to **(10, 0, 0)**. At the end of C3, **smash cut** directly to the hero standing at the start of T0, **(0, 0, 2)**, facing +Z and holding the katana. The pickup happens between shots.
- **Cameras:**
  - C1 arrival, pick and sweet scene: **(0, 1.8, −11.2)**, aimed at **(0, 1.3, 0)**, 70° horizontal / 43.0° vertical FOV at 16:9.
  - C2 kidnapping, capture and drone exit: **(−7.5, 4, −6.5)**, aimed at **(0, 1, 0)**, 60° / 36.0°.
  - C3 katana: **(6.5, 2, 5)**, aimed at **(11.8, 1.2, 0)**, 50° / 29.4°.
  - Drawn camera cones are shortened.
- **Timing (proposed in GDD):** Target kidnapping 26 s: drone exits 20–23 s, katana and smash cut 23–26 s. MVP kidnapping 22 s: drone exits 16–19 s, katana and smash cut 19–22 s. Cutscenes are skippable (proposed in GDD).
- **Materials:** white main panels `#D9D8D3`, black hex display `#232429`, steel `#C8CBD0`, gold `#C9A45C`. Use purple `#8E5BD8` for the selected portrait on the pick screen. No red is used.

## 02 — 3D printer checkpoint

Plan: `printer_checkpoint_plan.png`. Panel 1, the reusable sector pre-boss checkpoint, is 82 px/m. Panel 2, the **home-base variant**, is 60 px/m. Local origin is the centre of the K1 entrance at floor level.

- **K1:** **14 × 16 m**, X = −7 to 7, Z = 0–16, ceiling **8 m**. Entry **4 m wide**, centred at (0, 0, 0), height 4 m (proposed in GDD). Exit **6 × 6 m** at (0, 0, 16). CP1 trigger spans the room at **Z = 2**; respawn **(0, 0, 4)**. K1 is reused for the home base and every later printer. Activating CP1 does not heal.
- **Printer:** 4 × 4 m footprint, X = −6 to −2, Z = 6–10, height 6 m, centre **(−4, 0, 8)**, facing +X. Interaction point U **(−1, 0, 8)**, facing −X; set `Printer.interactionPoint` to U. Interaction radius **2 m**, horizontal, excluding the printer collider. Open with E / RB; lock movement and combat while the UI is open. Printing takes 2 s.
- **Camera:** **(3, 2, 11)**, aimed at **(−2.2, 1.4, 8)**, 55° horizontal / 32.6° vertical at 16:9. Blend 0.4 s each way. The three-column UI is a translucent overlay (proposed in GDD).
- **Home base only:** one-time gold cache with **30 scrap** at **(−4, 0, 3)**. Auto-collect within **1 m** (proposed in GDD); it does not reset on death or scene load. Cache body **PROPOSED** as a 0.8 × 0.8 × 0.8 m gold block.
- **Home-base flow:** entry from T0 → CP1 → collect cache → U → first print (Tempered Edge, Posture Breaker or Reinforced Plating) → exit to Sector 1 CP0. Replace K2 and the boss gate with a **6 × 6 m** downward transfer lift at **Z = 16–22** (proposed in GDD), centred on X = 0 (**PROPOSED**). The lift unlocks after the first print (proposed in GDD) and fades to Sector 1 CP0.
- **Sector checkpoints:** **no scrap cache** in any pre-boss or post-boss printer room. Add the cache only to the home-base instance, not to the shared prefab.
- **Pre-boss:** K2 is **6 × 10 m**, Z = 16–26, with **6 m clearance**. CP2 respawn **(0, 0, 24)**, facing +Z; boss retries start at CP2. Boss gate at **Z = 26**, 6 × 6 m (proposed by the spec), with a purple seal. The optional bypass runs along +X, and the return route follows the −X side of K2.
- **Other PROPOSED dimensions:** walls 0.5 m thick, outside the clear interior; purple CP1 and CP2 pads 2 × 2 m and flush; route lines. Keep X = 1 to 7 free of fixed props in every instance. No enemies or hazards in these rooms.
- **Reuse:** Sector 1 base coordinates = local + (0, −26, 622); with the MVP S4 insertion, local + (0, −26, 642). Post-boss stops keep K1 and replace K2 with the required transition. The final Sector 3 printer leads to the 8 × 8 m drop shaft to the Bottom. Keep every instance upright.
- Sector 1 caches remain outside its printer rooms: O1 (30 scrap, (−25, −2, 155)) and O2 (35 scrap, (22, −26, 588)).

| Location | Materials (all swaps PROPOSED) |
|---|---|
| Home base and Sector 1 | Steel walls `#C8CBD0`, floor `#7C8086`, black hex `#232429`, gold trim `#C9A45C` |
| Sector 2 — Foundry Stacks (Target only) | Charcoal walls `#30343B`, floor `#45403C`, industrial underside `#3A3532` |
| Sector 3 — Crown Spire | Midnight-blue walls and printer `#1B2A4A`, floor `#1C273A`, steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C` |

Keep purple `#8E5BD8` for interactions, cyan for routes and the printer glow, and gold `#F2C94C` for scrap.

## Remaining documentation gaps

- The GDD marks the drone exit, hero exit, home-base lift, starter cache and its auto-collection as proposed.
- The hatch mechanism, materials, shaft depth and the space below Y = −4 m are not defined.
- Bosses speaking at radius 2.25 m are only 0.25 m outside the hatch edge. They return to 3.6 m before the drone exits, but the exact moment the hatch opens within the shot is not specified.
- The GDD gives the home-base lift's size and Z range but not its X position, travel distance or travel time. It does not give the cache's physical size.
- GDD §6.2 still describes the previous World blockout labels ("home base / tutorial"); this is explanatory and does not change the settled order.
- GDD §6.2.3 says Unity at `4f55c04` skipped T0 and the home-base printer; it is a historical hand-off note.
- The home-base materials are not specified separately; this plan proposes using the Sector 1 materials.
