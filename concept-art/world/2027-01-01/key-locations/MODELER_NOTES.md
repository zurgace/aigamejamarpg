# Key locations concept art

02 alcove: no separate image; use concept-art/world/2027-01-01/sector1-skybridge/printer_checkpoint_room_v2.jpg (stream-safe checked 2027-01-01).

Date: 2027-01-01. Follows the format of `concept-art/world/2027-01-01/sector1-skybridge/README.md` on `claude-mode`, with the Modeler notes expanded into piece tables.

- `key-locations/03_heptarch_engine_arena_cradle_chamber_v2.jpg` supersedes the four-plinth v1. Keep v1 for history.
- `sector1-skybridge/printer_checkpoint_room_v2.jpg` supersedes `key-locations/02_printer_checkpoint_alcove_sector1.jpg`.
- Purple `#8E5BD8` marks checkpoints, printers, boss gates and the operator plinths.
- Red `#E0402F` and white are reserved for attack telegraphs (red = unparryable, white = parryable; GDD v0.4 §8).

## Modeler notes

### Sources and naming

- **Spec** = `docs/design/sector1-greybox-spec.md`. **GDD** = GDD v0.4. Values without a tag in the tables cite one of these.
- **GDD v0.5.1** = `docs/GDD.md` (2027-01-01). The Cradle Chamber section follows its §8.4. GDD v0.5.1 changes nothing for 01 or 04.
- **(proposed)** = this note's own suggestion. The Designer has not confirmed it.
- Existing kit IDs A1–A6, B1–B6 and C1–C24 are the labels on the Sector 1 kit sheets A, B and C1–C4. **NEW** pieces have IDs H (hub), F (final arena) and P (Pairing Lounge).
- Build to the numbers here where they differ from the concept images.

### Shared grid, materials and export

- Unity URP. +Z forward, +X right, +Y up; Y is the walkable top surface. 2 m module, 4 m lanes, decks 0.5 m thick (Spec §1, §11). Walls use B2 thickness, 0.5 m.
- Each location below uses its own local origin at the centre of its floor, unless stated otherwise **(proposed)**.
- All three locations: no real logos, brand marks or baked text. Portraits and printer screens are blank surfaces filled by UI at runtime.
- Export through the Blender pipeline as FBX for Unity. Put each piece's pivot at the centre of its base **(proposed)**. Non-overlapping lightmap UVs go in UV channel 2 (Unity `uv2`); separate collision meshes use the `_COL` suffix (`jam-pipeline` README).

| Material | Hex | Source |
|---|---|---|
| Stainless steel, lit / shadow | `#C8CBD0` / `#7C8086` | `palette_card_v2.png` |
| Heat tile, black hex | `#232429` | `palette_card_v2.png` |
| Gold trim / filigree | `#C9A45C` | `palette_card_v2.png` |
| Industrial underside | `#3A3532` | `palette_card_v2.png` |
| Cyan route / print glow, core and glow | `#62F9FA`, `#3CDFE7` | `palette_card_v2.png` |
| Interaction purple | `#8E5BD8` | Spec §10 |
| Optional route green | `#35A853` | Spec §10 |
| Telegraph red / white | `#E0402F` / `#FFFFFF` | red: `palette_card_v2.png`; white: **(proposed)** exact value |
| Hub midnight blue, wall / floor | `#1B2A4A` / `#1C273A` | **(proposed)** |
| Lounge white panel | `#D9D8D3` | **(proposed)** |
| Lounge warm gold light | `#F2C94C` | Spec §10 scrap gold, reused here **(proposed)** |
| Final arena floor | `#3A3E47` | **(proposed)**, neutral cool grey |

Use one shared URP toon material family with a shared trim sheet. Recolour existing pieces with material variants rather than duplicating meshes **(proposed)**. Keep floor patterns faint and flat.

### Shared budgets

The performance target is 60 FPS on Ryzen 7 2700X / RTX 2070 (GDD §1), Low/Medium settings, baked lighting, and an itch.io ZIP under 512 MiB.

| Item | Budget | Source |
|---|---|---|
| Simple floor, wall or ceiling module, LOD0 | 100–500 triangles, hard limit under 1,000 | `jam-pipeline` README |
| Detailed structural module, LOD0 | 1,000–3,000 triangles | `jam-pipeline` README |
| Hero or landmark module, LOD0 | under 10,000 triangles | `jam-pipeline` README |
| Collision | primitives or simple convex shapes; under about 100 triangles for typical modules | `jam-pipeline` README |
| Textures | 1024² default, 512² small props, 2048² only shared atlases, trim sheets or skyboxes; BC7/BC1 colour, BC5 normals, mipmaps | `jam-pipeline` README |
| Lightmaps | compressed; 0.2–0.5 m per texel | `jam-pipeline` README |
| Each of these three rooms, environment only | under 80,000 visible triangles, under 120 draw calls, at most 6 shared materials **(proposed)** | **(proposed)** |
| Each room's lightmaps | one 2048² compressed lightmap; two at most for the 40 m final arena **(proposed)** | **(proposed)** |

Put gold filigree on the trim sheet instead of modelling each curl. Characters, the Heptarch Engine and cutscene VFX are outside these environment budgets.

### Shared baked-lighting notes

- Mark floors, walls, ceilings and fixed props static and bake all main lights. Add light probes through each walkable area for characters; add one baked reflection probe per room **(proposed)**.
- Separate movable parts (print head, doors, cradle, drone, holograms) from the bake and light them with probes.
- Use emissive strips for cyan and purple accents. Bake their contribution once; if an accent changes state at runtime, change only its emission and avoid a second baked state **(proposed)**.
- No realtime shadow-casting lights in the hub or lounge. Allow at most one for the final boss **(proposed)**.

---

## 01 — Sector 3 printer hub (Crown Spire)

Reference: `key-locations/01_printer_hub_sector3.jpg`. GDD §10.1 puts a printer at the home base after the intro and a checkpoint before each boss gate (and after each boss). Use this room as the Crown Spire printer checkpoint before the Sector 3 boss gate **(proposed use)**; the same prefab can serve the post-boss stop.

Layout: reuse the K1 printer room, 14 × 16 m (Spec §4.7). In local coordinates measured from the centre of the entrance edge, as in Sector 1, the entrance is at Z = 0 and the exit is at Z = 16.
- Checkpoints: CP trigger spans the room 2 m inside the entrance, respawn at X = 0, 4 m inside; printer at X = −4, 8 m inside, facing +X (offsets taken from Spec §4.7 K1).
- Ceiling 8 m high (Spec §4.7, where it is itself a proposal for K1).
- Exit door 6 m wide and 6 m high into a 6 m wide corridor, 10 m long (Spec §4.7 K2 and boss gate).
- Safe room: no enemies or hazards (Spec §4.7).

| ID | Piece | Dimensions | Status / reuse |
|---|---|---|---|
| C20 | 3D printer gantry: four posts, crossbeam, moving print head, round print platform | Footprint 4 × 4 m, height 6 m **(proposed; the kit label gives only the position)** | Reuse C20 with midnight-blue material variant |
| C21 | Checkpoint marker | 2 × 2 m, flush with floor **(proposed)** | Reuse C21, purple |
| C1, C2, A6 | Floor filler 2 × 2 m; rail-free deck 4 × 8 m; short deck 4 × 4 m; all 0.5 m thick | as listed | Reuse; midnight-blue floor variant |
| B2 | Wall panel, 8 m wide × 6 m tall × 0.5 m thick | as listed | Reuse as plain wall, with wall-run disabled |
| C24 | Approach corridor | 6 m wide × 10 m long, 6 m clearance | Reuse C24 |
| C18 | Loudspeaker | kit size, wall-mounted | Reuse; GDD §6.2 has rivals speaking through sector loudspeakers |
| H1 | Upper wall and ceiling panel | 4 × 2 m wall strip above B2; ceiling 4 × 8 m | **NEW** |
| H2 | Window wall with arch frame | 8 × 8 m panel; opening 6 m wide × 6 m tall **(proposed)** | **NEW** |
| H3 | Power cabinet | 2 × 1 × 2 m **(proposed)** | **NEW**, instance several |
| H4 | Gear rack | 4 m long × 1 m deep × 2 m tall **(proposed)**; close to B5's 4 × 1 × 2 m, which can supply its collider | **NEW** visual on B5 collider |
| H5 | Floor route strip | flat decal, 0.2 m wide **(proposed)** | **NEW** decal |

- Supplied outside view: reuse `skyboxes/skybox_sector3_crown_spire.jpg`. Distant floating fragments can be low-detail instances of B1 (8 × 8 m, 10 m tall) or B6 debris, without collision **(proposed)**.
- Materials: midnight blue `#1B2A4A`, floor `#1C273A`, steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C`. Keep the cyan print glow from the art, and add a purple `#8E5BD8` interaction ring at the printer's front **(proposed)**.
- Lighting: calm and brighter than the other two rooms. Bake cool fill with pale gold-white light `#F3E6D8` entering through the window, plus neutral ceiling fixtures. Bake the cyan printer glow softly onto the nearby floor. Keep the route to the exit evenly lit **(proposed mix)**.
- Collision: one simple floor collider or merged box colliders. Printer: box colliders around the base and gantry. Cabinets and racks: box colliders. Windows: invisible blockers. Route strips: no collision.
- Gameplay: attach the Spec §12 `Printer` and `Checkpoint` fields. Separate the print head so it can move during the 2 s printing animation (GDD §10.3). Leave a clear path at least 4 m wide from entrance to exit **(proposed)**.
- Difference from the art: the image shows the printer near the centre and an open view to the sky behind it. Follow the room layout above and give the room a defined exit to the boss corridor.

---

## 03 — Heptarch Engine arena (Cradle Chamber)

Reference: `key-locations/03_heptarch_engine_arena_cradle_chamber_v2.jpg` (five plinths). All arena dimensions in this section are from **GDD v0.5.1 §8.4** unless tagged otherwise. Plinth collision follows **GDD v0.5.3 §8.4**.

Local origin at the floor centre. 0° is +Z (cradle at the back) and 180° is −Z (entry at the front). Angles run from +Z toward +X, so +90° is +X (GDD v0.5.1 §8.4).

- Floor: flat 40 m circle, radius 20 m, with no pits or hazards. The walls rise at the rim. The floor pattern is **concentric rings every 2 m of radius**, at radii 2, 4, 6 … 20 m.
- Plinths: 5 at radius **14 m**, at 180°, 108°, 36°, 324° and 252° (72° apart). Each base is an octagon 4 m across and 1 m tall, with solid collision matching the visible 1 m height. Players can jump onto and stand on these bases. Plinths give **no cover**: the engine's sweeps and missiles still hit a player on or behind one. Each hologram is 2 m in diameter and **2 m tall**, does not collide, and contains a life-size operator.
- Cradle: 8 m wide × 6 m deep on a 1 m dais, recessed into a back-wall alcove, front face at the rim (Z = 20). Arch 10 m tall. Stays closed during the fight and opens on the final deathblow.
- Engine: about 12 m tall, with an approximately 8 m footprint. Starts docked at radius 12 m on the 0° axis (0, 0, 12), then moves to centre. The engine itself belongs to Elf's boss design; model only the room and markers.
- Entry: 6 × 6 m doorway centred at (0, −20), seals behind the player. Outside it, a **6 m wide × 4 m deep vestibule** runs from Z = −20 to Z = −24 and holds the boss-gate checkpoint; retries start there.
- Ceiling: dome, 24 m at the centre and 16 m at the rim.

| Plinth | Angle | X, Z at radius 14 m (GDD v0.5.1 §8.4) |
|---|---|---|
| F2-1 (front) | 180° | (0.00, −14.00) |
| F2-2 | 108° | (13.31, −4.33) |
| F2-3 | 36° | (8.23, 11.33) |
| F2-4 | 324° | (−8.23, 11.33) |
| F2-5 | 252° | (−13.31, −4.33) |

### Placement and module rules (resolved by GDD v0.5.1 §8.4)

- **Polar placement:** place the plinths, cradle, engine start and entry by angle and radius from the arena centre. Do not snap them to world-grid points. The earlier 1.1–1.2 m offsets from the Cartesian grid are expected, because no set of 2 m grid points forms an even pentagon. At radius 14 m the offsets remain and are intentional.
- **What uses the 2 m module:** the pieces themselves (4 m plinth bases, 8 × 6 m cradle, 6 m doorway, 2 m holograms) and the floor pattern (concentric rings every 2 m of radius). Size the wall segments to the rim. The holograms are now 2 m tall, which resolves the earlier 2.4 m flag.
- **Half-module props:** the 1 m plinth bases and the 1 m cradle dais stay as intentional half-module heights, the same exception used for car roofs and combat pads. They are optional vantage points, not required traversal.
- **Plinth collision (GDD v0.5.3):** each base collider is an octagon 4 m across and **1 m tall**, matching the visible height and footprint. Do not add invisible taller collision. The flat top is standable, and the player's 2.2 m jump reaches it (GDD §5). Standing on a plinth or hiding behind one gives no protection or combat advantage. Holograms remain non-colliding.
- **Entry clearance:** the 180° plinth's base spans radius 12–16 m, leaving **4 m** of clear floor between the doorway and the plinth, plus the 4 m vestibule. Put the player start marker inside that clear floor or bring the player in from the vestibule along the centre line **(proposed marker placement)**.
- Other clearances given by GDD v0.5.1: rear plinth bases to the docked engine about 2.2 m; every plinth base at least 4 m from the rim wall; adjacent plinth centres 16.5 m apart.

| ID | Piece | Dimensions | Status / reuse |
|---|---|---|---|
| F1 | Circular floor | 40 m diameter, 0.5 m thick (thickness from Spec §1); concentric rings every 2 m of radius | **NEW**, based on the C22 pattern. C22 is only 24 m across; do not scale its mesh. Rebuild the rings at the 2 m spacing and reuse C22's materials and flat floor construction |
| C1, C2 | Underlying floor | 2 × 2 m and 4 × 8 m, 0.5 m thick | Not needed for the visible floor; use F1's polar rings so the visible pattern stays concentric |
| F2 | Operator plinth, 5 instances | Octagon base 4 m across, 1 m tall | **NEW**. C16 raised combat pad (4 × 4 m, +1 m) has the same height and can inform the collider, but it is square and has a ramp |
| F3 | Operator hologram | Cylinder 2 m diameter × 2 m tall | **NEW**; purple `#8E5BD8` |
| F4 | Cradle | 8 m wide × 6 m deep, arch 10 m tall | **NEW** |
| F5 | Cradle dais and back alcove | Dais 1 m tall; alcove 10 m wide × 6 m deep × 12 m tall to enclose the cradle **(alcove size proposed)** | **NEW**; can adapt the wall recess idea of C7 |
| F6 | Dome | 40 m diameter, 24 m centre, 16 m rim | **NEW**; 10 segments of 36° **(proposed segmentation)** |
| F7 | Perimeter wall alcove segment | 10 segments, 16 m tall at the rim, matching the dome **(proposed segmentation)**; each spans 36° of the rim, about 12.57 m of arc | **NEW**; B2 wall panels are only 8 × 6 m and can stack as filler, but are straight |
| C23 | Sealing entry gate | Opening 6 × 6 m | Reuse C23, whose opening is already 6 m wide × 6 m tall, with a purple seal `#8E5BD8` |
| F9 | Entry vestibule | 6 m wide × 4 m deep, Z = −20 to −24; height 6 m **(proposed height)** | **NEW**, shortened variant of C24 (6 m wide × 10 m long, 6 m clearance). Holds the boss-gate checkpoint |
| C21 | Boss-gate checkpoint marker | 2 × 2 m, flush; place at (0, 0, −22) **(proposed marker position)** | Reuse C21, purple |
| C24 | Entry corridor | 6 m wide × 10 m long, 6 m clearance | Reuse C24 behind the vestibule, starting at Z = −24 |
| F8 | Summon hatch | 4 × 4 m on the outer rim **(proposed size)**, flush when closed | **NEW**. GDD §8.4 summons 2 robot adds from a hatch in phase 2 |
| C4 | 1 m ramp to dais | 2 m wide, rise 1 m, about 20° | Optional reuse only if the dais must be walkable; default is to keep the player off it **(proposed)** |

- Materials: dark steel floor `#3A3E47`, steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C`, cyan conduits `#3CDFE7`, purple plinths `#8E5BD8`. No red lighting; the v1 red hexagonal wall panels are already removed in v2.
- Lighting: dark mood, slightly brighter than v1. Bake a broad, neutral cool fill over the whole floor so white and red telegraphs and the engine's landing shadow stay readable (as in the Boss #1 spec's arena lighting note). Bake faint cyan from wall conduits. Keep blue-grey shadows; avoid strong black patches or bright baked spots on the floor. Hologram glow is emissive; bake only a faint purple pool around each plinth.
- Collision: one flat floor collider. Perimeter collision on the full rim, 4 m visible with invisible collision continuing upward, following Spec §13's 4 m perimeter **(extension proposed for this arena)**. Plinths: convex octagon colliders, 1 m tall, with walkable top surfaces. They physically block movement but do not block attacks or protect the player. Add the sides as NavMesh obstacles and include the tops as reachable surfaces if supported **(proposed NavMesh setup)**. Holograms: no collision. Entry gate: collider enabled when sealed. Cradle front: closed collider until the final deathblow.
- Gameplay: five empty operator markers, one hologram per operator from `RunLineup.operatorIds`; show only those needed, 4 in the target build and 5 in the MVP (GDD §7.4). Name the markers `Operator_01` to `Operator_05` **(proposed names)**. Fill plinths 1 → 5 in roster order (GDD v0.5.1 §8.4). In the target build, plinths 1–4 are lit and plinth 5 stays dark; in the MVP, all five are lit. All five bases are standable and none gives cover.
- Add markers for engine dock (0, 0, 12), engine centre (0, 0, 0), player start, the retry checkpoint in the vestibule, and two add spawn points. Unlike the Sector 1 arena, this fight has adds (GDD §8.4). Keep the centre of the floor clear for charges and the giant punch.
- The 24 m centre clearance covers the roughly 12 m engine. At the dock position, radius 12 m, confirm the dome is still well above 12 m; it is roughly 19.2 m for a straight conical slope and 21–22 m for a rounded dome **(estimate, depends on profile)**.
- Camera: third-person orbit 4.5 m behind, with collision pull-in (GDD §5). Exclude holograms from camera collision.

### Differences between the v2 concept art and GDD v0.5.1 §8.4

- **Plinth positions:** the art has two plinths flanking the cradle at the back, two at the left and right sides, and one at the near centre. This roughly matches the five angles, including the 180° plinth just in front of the entry. In the art, however, the plinths sit close to the outer rim; GDD v0.5.1 places them at radius 14 m, 6 m inside the 20 m rim, leaving a wider walkable band behind them.
- **Plinth size:** the concept plinths look smaller and lower than 4 m across and 1 m tall, and read as decorative markers. Build them as solid, standable 4 m × 1 m octagons that give no cover.
- **Holograms:** the art shows empty purple cylinders. The final holograms contain life-size operators and are 2 m in diameter and 2 m tall.
- **Cradle:** the art shows the closed cradle on three low steps at floor level, slightly forward into the room. The Designer puts it on a 1 m dais, recessed into a back-wall alcove, with its front face at the rim. The arch in the art looks narrower and lower relative to the room than an 8 m wide, 10 m tall cradle would in a precisely measured build; build to the numbers.
- **Cradle opening:** the art shows the cradle permanently closed. The model must open on the final deathblow, so split the doors.
- **Ceiling:** the art shows a dark, mostly flat ceiling with ribs, and the dome is not visible. Model the 24 m / 16 m dome.
- **Entry:** the entry doorway is behind the camera and not shown in the art. Add the 6 × 6 m sealing doorway at 180°, the 4 m of clear floor inside it, and the 6 × 4 m checkpoint vestibule outside it.
- **Floor pattern:** the art has a few faint concentric rings at irregular apparent spacing with radial and rectangular seams. Rebuild it as concentric rings every 2 m of radius.
- **Summon hatch:** not shown in the art.
- **Engine:** the art is empty by design. Leave dock and centre markers for the roughly 12 m engine.

---

## 04 — Kidnapping lounge (Pairing Lounge)

Reference: `key-locations/04_kidnapping_pairing_lounge.jpg`. From GDD §6.2: the lounge is atop the megastructure; eight portraits sit on a circular display; the other seven surround the chosen girl; the remaining rivals close a capture drone around her; the hero's katana drops from a wall rack. It is a cutscene set (GDD §13).

Layout **(proposed unless cited)**: a circular main floor 24 m in diameter, with a concentric display platform 12 m in diameter at its centre. The art shows another level below the main floor; simplify it into a lower katana landing 8 × 6 m, reached by a 4 m wide bridge.
- Display platform: flush with the main floor so the cutscene characters move freely **(proposed)**. The art's taller circular structure then becomes the side of the main floor, seen from the lower level.
- Ceiling: 10 m above the main floor **(proposed)**.

| ID | Piece | Dimensions | Status / reuse |
|---|---|---|---|
| P1 | Lounge main floor | 24 m diameter, 0.5 m thick (diameter from C22; use here **proposed**) | Reuse C22 floor and its 24 m diameter with white material; remove C22's boss entrance and dark inlay, or override with a material variant |
| P2 | Circular display platform | 12 m diameter **(proposed)**, black hex top | **NEW** surface inlay on P1 |
| P3 | Portrait frame, 8 instances (count from GDD §6.2) | 1 × 0.2 × 2.4 m; frames on a ring of radius 5 m, 45° apart **(proposed)** | **NEW**; one mesh instanced 8 times. Portraits supplied at runtime |
| P4 | Curved panoramic window segment | 12 segments around the 24 m floor, each about 6 m long and 6 m tall **(proposed)** | **NEW**; one mesh instanced |
| P5 | Capture-drone docking ring | 6 m diameter, hanging 6 m above the floor **(proposed)** | **NEW**; the drone itself may be a separate animated prop |
| P6 | Katana wall rack | 2 m wide × 0.25 m deep × 1.5 m tall **(proposed)** | **NEW** |
| P7 | Katana prop | about 1 m long **(proposed)** | Reuse the hero's existing katana prefab if available; otherwise **NEW**. Keep separate for the drop animation |
| C2 | Bridge | 4 m wide × 8 m long × 0.5 m thick | Reuse C2 rail-free deck, white variant; add B4 low barriers only if the player can walk here |
| C1, A6 | Lower landing floor | 2 × 2 m and 4 × 4 m tiles, 0.5 m thick | Reuse C1 and A6 |
| P8 | Lower wall with katana niche and window | 8 m wide × 4 m tall **(proposed)** | **NEW**, can be built from B2 cropped in Blender |
| P9 | Ceiling | 24 m diameter, with gold ring | **NEW**, simple ring mesh |

- Outside view: reuse `skyboxes/skybox_sector1_skybridge.jpg` for the rust-red sky and orbital rings, or build a backdrop from it. Distant megastructure silhouettes can use flattened B1 instances with no collision **(proposed)**.
- Materials: white panel `#D9D8D3`, steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C`, cyan ceiling strips `#3CDFE7`. Mark the selected portrait frame with purple `#8E5BD8` if it needs an interaction cue **(proposed)**; the art uses a warm gold glow `#F2C94C`.
- Lighting: the art shifts from warm and romantic to cold and threatening. Bake two lighting scenarios only if the timeline needs it; cheaper option **(proposed)**: bake one neutral-warm base, then drive cold cyan and dim lighting through emissive changes, a post-process volume and one realtime light without shadows. Warm light `#FBD6BD`, cold fill `#4A5568`. The rust-red sky `#7E4033` / `#9E5242` / `#B4624C` is scenery only; do not put red light on the floor.
- Collision: the lounge is a cutscene. Add simple colliders for the floors and a perimeter blocker 4 m high (as Spec §13) if any gameplay occurs here; otherwise disable gameplay collision and use invisible blockers **(proposed)**. No collision on portrait frames beyond a simple box, and none on the docking ring.
- Gameplay: place 8 character markers in the centre, named for the chosen girl and the other seven. Place boss markers for the bosses stepping forward: three in the target build, two in the MVP. Provide a drone start point under the docking ring and a katana landing point. GDD §7.4 uses one reusable Timeline, so keep all markers generic.
- Differences from the art: the art is an after-the-abduction view, with disrupted tiles on the display and a katana already on the floor. The cutscene starts before the abduction. Build intact floor tiles, with a few separate broken-tile variants for the later shot, and start the katana on the rack **(proposed)**. The art also leaves open drops beside the bridge; either close them with glass or barriers or keep the player from reaching them.

---

## Reuse summary

| Location | Reused kit pieces | New pieces |
|---|---|---|
| 01 Sector 3 printer hub | C20, C21, C1, C2, A6, B2, C24, C18, B5 collider; optional B1, B6 | H1–H5 |
| 03 Cradle Chamber | C21, C23, C24; C22 pattern only; optional C4, B2; C16 as reference for plinth height | F1–F9 |
| 04 Pairing Lounge | C22, C2, C1, A6; optional B2, B4, B1; hero katana | P2–P6, P8, P9; P1 variant of C22; P7 only if no hero katana exists |

Nothing from `zurgace/placeholder-mmo` is to be used.
