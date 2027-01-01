# Sectors 2–3 and skyboxes concept art

Date: 2027-01-01. Follows the format of `key-locations/MODELER_NOTES.md`. Paths are relative to `concept-art/world/2027-01-01/`.

- **Sector 3 (Crown Spire) is in the MVP.** Build it first.
- **Sector 2 (Foundry Stacks) is disabled in the MVP** and belongs to the Target build (GDD v0.5.1 §7.2, §11, §12). Its notes are shorter and reuse Sector 3's new pieces where possible. Exclude its scene, unique meshes and skybox from the MVP build **(proposed packaging)**.
- Purple `#8E5BD8` marks checkpoints, printers, boss gates and other interactables.
- Red `#E0402F` is used **only for unparryable telegraphs**, including unparryable environmental hazards. White `#FFFFFF` marks parryable telegraphs (GDD v0.5.1 §8; white's exact value is **(proposed)**).

## Modeler notes

### Sources and naming

- **Spec** = `docs/design/sector1-greybox-spec.md`. **GDD** = `docs/GDD.md`, v0.5.1. Checked 2027-01-01 against `claude-mode` at `70378c0`, which now contains the same GDD v0.5.1 as the local copy. v0.5.1 changes only the Cradle Chamber (§8.4), so it does not change Sector 2, Sector 3, the Sector 3 printer hub (01) or the Pairing Lounge (04).
- **(proposed)** = this note's own suggestion. The Designer has not confirmed it. **Every layout, new-piece dimension, sector-specific colour, hazard behaviour, fog value and per-piece budget that has no source citation is proposed**, including all rows of the new-piece tables.
- Existing kit IDs A1–A6, B1–B6 and C1–C24 are the labels on the Sector 1 kit sheets A, B and C1–C4. H and F pieces come from the key-locations notes. **NEW** pieces use CR (Crown Spire), FD (Foundry Stacks) and SK (sky backdrops).
- "As-is" means the same mesh, original materials and original function. A material swap keeps the same mesh and collider and changes only the material variant.
- Build to the numbers here where they differ from the concept images.

### Shared grid, materials and export

- Unity URP. +Z forward, +X right, +Y up; Y is the walkable top surface. 2 m module, 4 m lanes, decks 0.5 m thick (Spec §1, §11). Walls use B2 thickness, 0.5 m. Combine rail-free 4 m lanes into wider 8 m or 12 m decks.
- Main platform heights and gap distances are multiples of 2 m. Start each sector at its own origin at the centre of the entrance, as in Spec §1 **(proposed use in later sectors)**.
- Gaps: reuse Spec §2 values: 4 m for level jumps, 8 m for level jump + air dash, 12 m for wall-runs with an MVP fallback. Use −2 m drops only where needed. Do not require double jumps on the critical path **(proposed)**.
- Circular boss arenas follow the polar placement rule from GDD v0.5.1 §8.4: place anchors by angle and radius, and use concentric floor rings every 2 m **(proposed extension to these two arenas)**.
- No real logos, brand marks or baked text. Any vehicles are original designs.
- Export FBX for Unity. Use the `jam-pipeline` pivots: floors at top centre, walls at bottom centre. Non-overlapping lightmap UVs in UV channel 2 (Unity `uv2`); separate collision meshes use `_COL`.

| Material / cue | Hex | Source |
|---|---|---|
| Stainless steel, lit / shadow | `#C8CBD0` / `#7C8086` | `palette_card_v2.png` |
| Heat tile, black hex | `#232429` | `palette_card_v2.png` |
| Gold trim / filigree | `#C9A45C` | `palette_card_v2.png` |
| Industrial underside | `#3A3532` | `palette_card_v2.png` |
| Cyan route, core and glow | `#62F9FA`, `#3CDFE7` | `palette_card_v2.png` |
| Interaction purple | `#8E5BD8` | Spec §10 |
| Optional route green | `#35A853` | Spec §10 |
| Scrap cache gold | `#F2C94C` | Spec §10 |
| Moving platform cue blue | `#2878D0` | Spec §10 greybox; reuse as a thin finished-art stripe **(proposed)** |
| Telegraph red / white | `#E0402F` / `#FFFFFF` | red: `palette_card_v2.png`; white: **(proposed)** |
| Sector 3 midnight blue wall / floor | `#1B2A4A` / `#1C273A` | **(proposed)**, same as key-locations 01 |
| Sector 2 charcoal / floor | `#30343B` / `#45403C` | `#30343B`: Spec §10; reuse and floor colour **(proposed)** |
| Vela environment accent, blue-leaning indigo | `#2F55D4` | **(proposed)**. Applies only to Vela-specific environmental accents in Sector 3, such as the runtime tint of the CR8 Titan Core accent. GDD §6.1 still defines Vela as deep violet and lime; character files are unchanged |
| Sector 2 muted furnace amber | `#D98A2B` | **(proposed)**, yellow-leaning amber |

Use one shared URP toon material family and the existing trim sheet. Make sector variants by swapping a palette texture or material, not by duplicating meshes **(proposed)**.

### Shared budgets

The performance target is 60 FPS on Ryzen 7 2700X / RTX 2070 (GDD §1), Low/Medium settings, baked lighting, and an itch.io ZIP under 512 MiB.

| Item | Budget | Source |
|---|---|---|
| Simple floor, wall or ceiling module, LOD0 | 100–500 triangles, hard limit under 1,000 | `jam-pipeline` README |
| Detailed structural module, LOD0 | 1,000–3,000 triangles | `jam-pipeline` README |
| Hero or landmark module, LOD0 | under 10,000 triangles | `jam-pipeline` README |
| LOD1 / LOD2 | about 50% / 20–25% of LOD0 | `jam-pipeline` README |
| Collision | primitives or simple convex shapes; under about 100 triangles for typical modules | `jam-pipeline` README |
| Textures per sector | one 2048² shared trim sheet, one 1024² detail texture, shared 512² hazard/VFX atlas **(proposed allocation)** | sizes within `jam-pipeline` limits; BC7/BC1 colour, BC5 normals |
| Reused pieces | keep Sector 1 triangles and UVs; material swaps add no geometry | **(proposed)** |
| Each sector, environment only | under 250,000 visible triangles, under 300 draw calls, at most 8 shared materials in view **(proposed)** | **(proposed)**, tighter than the pipeline's general scene budget |
| Boss arena lightmaps | one 2048² compressed lightmap per arena; two at most for the Titan arena **(proposed)** | **(proposed)** |

Bosses, characters and their VFX are outside these environment budgets.

### Shared baked-lighting notes

- Mark floors, walls and fixed structures static and bake all main lights. Lightmaps at 0.2–0.5 m per texel on walkable surfaces; use coarser values or light probes for background meshes (`jam-pipeline` README; background choice **(proposed)**).
- Split each sector into separate lightmaps per climb tier or tunnel section so each can be culled **(proposed)**.
- Add light probes along walkable routes and vertically through lifts. Add one baked reflection probe per enclosed room and per boss arena **(proposed)**.
- Lifts, moving buildings, doors and hazard effects are not static. Light them with probes and bake only their housing.
- Hazard telegraphs never change the baked lightmap. Switch their emission or a separate transparent decal at runtime.
- No realtime shadow-casting lights during traversal. Allow at most one realtime shadow-casting light in a boss arena **(proposed)**.

### Shared hazard and colour rules

The GDD does not define environmental hazards for either sector. Steam vents, molten pits and energy rings come from the concept art (`AI_LOG_sectors2-3_skyboxes.md`). All mechanics in these hazard sections are **(proposed)**.

| State | Appearance |
|---|---|
| Idle hazard | Dark black-hex `#232429` housing with a visible physical shape. No red, no purple |
| Unparryable warning | Red `#E0402F` outline that exactly matches the damage area, plus a filling inner pattern and a sound cue |
| Active unparryable hazard | Keep the red outline on the damage area. Turn it off when the hazard becomes safe |
| Parryable attack | White `#FFFFFF`, never red |
| Interactable | Purple `#8E5BD8`, only when the player can use it |
| Route | Cyan `#62F9FA` / `#3CDFE7`; optional route green `#35A853` |

- Pair every colour cue with a shape or pattern (Spec §10). Do not use red for decoration, idle emitters, checkpoints or boundaries.
- Start each hazard cycle in a harmless state. Teach each hazard first on a wide, safe platform with a bypass, and never place one inside a printer room, checkpoint or boss-gate corridor **(proposed)**.
- Give every required landing at least 3 m of run-up (Spec §2). Keep hazard zones off that run-up where possible **(proposed)**.
- Falls: respawn at the last safe platform and lose 10% HP (GDD §5). Use the Spec §7 recovery timings: 0.30 s transition and 0.50 s protection.

---

## Sector 3 — Crown Spire (MVP, first priority)

References: `sector3/01_establishing_crown_spire.jpg`, `sector3/02_traversal_vertical_climb.jpg`, `sector3/03_boss_arena_titan_core.jpg`, `sector3/04_hazard_energy_rings_v2.jpg` (supersedes the original `04`; keep the original for history).

GDD: a vertical climb, 2.5 min traversal, 3 squads including a Captain (GDD §9.2, §11). The MVP adds one extra squad built from existing Strikers and Gunners (§11). In the MVP, Sector 3 follows Sector 1 directly. GDD §6 describes the campaign as a descent, while this particular sector is a vertical climb; both can coexist if the climb is local to the spire.

### Proposed layout (proposed)

- Three climb tiers, each rising 16 m, for a total of **48 m**. Each tier ends in an 18 × 18 m or 20 × 20 m squad deck (sizes borrowed from Spec §5).
- Each tier: two 8 m lifts, connected by 4 m lanes, with one wall-run section and one energy-ring hazard. Put a C21 checkpoint at the end of each tier except where the printer room follows **(proposed)**.
- Add one MVP-only 20 × 20 m squad deck before the printer room, matching the Spec §5 S4 size.
- Add 1–2 optional side caches (GDD §5), built like Spec §4.6.
- End with the existing Sector 3 printer hub (key-locations 01), C24 corridor, C23 gate and the Titan arena.

### Reuse

| ID | Piece | Dimensions | Use in Sector 3 |
|---|---|---|---|
| C19, C20, C21, C18 | Scrap cache, printer, checkpoint marker, loudspeaker | Scrap gold `#F2C94C`; checkpoint and printer interaction purple `#8E5BD8` | **As-is** along the climb. Inside the printer hub, C20 keeps its midnight-blue variant from key-locations 01 |
| C23 | Boss gate | Opening 6 × 6 m, purple seal | **As-is** |
| C17, C14 | Squad closure barrier; crossing signal | kit sizes | **As-is**; C14 can mark the timing of moving platforms |
| A1, A2, A4, A5, A6 | Straight, 90° curve, broken-edge and short lanes | A1 4 × 8 m; A2 4 m wide, 8 m centre radius; A4/A5 4 × 8 m; A6 4 × 4 m | Rematerial: midnight-blue floor `#1C273A`, steel edges `#C8CBD0`, more gold `#C9A45C`; keep cyan route strips |
| C1, C2 | Deck filler; rail-free deck | 2 × 2 m; 4 × 8 m | Rematerial as above. Main building blocks for squad decks |
| A3 | Ramp / jump | 4 m wide × 8 m long, rise 2 m | Rematerial as above |
| B1 | Floating building chunk | 8 × 8 m footprint, about 10 m tall | Rematerial; reuse static and moving versions from Spec §4.2 |
| B2 | Wall-run panel | 8 m wide × 6 m tall × 0.5 m | Rematerial; keep cyan wall-run strips |
| B4, B5, B6 | Low barrier, tall cover, debris | B4 4 × 1 × 1 m; B5 4 × 1 × 2 m; B6 0.5–2 m | Rematerial to steel, midnight blue and gold |
| C4, C16 | 1 m squad pad ramp; raised combat pad | C4 2 m wide, rise 1 m; C16 4 × 4 m, +1 m | Rematerial; keep 1 m half-step exception |
| C13 | Suspended guide strip | over 24 m gap | **As-is**, optional, only as a visual guide |
| C24 | Approach corridor | 6 m wide × 10 m long, 6 m clearance | Rematerial to midnight blue |
| F9 | Checkpoint vestibule | 6 m wide × 4 m deep | Reuse from key-locations 03 outside the Titan arena **(proposed extension)** |
| Hub | Sector 3 printer hub | K1 room 14 × 16 m, including H1–H5 | Reuse key-locations 01 in full |

Not needed: C5–C12 underground and traffic pieces, and C15 hover pod. Skip C22 as a mesh; its 24 m floor pattern is only a reference for CR6. B3 grind rails are optional for the Target build only; the GDD introduces rails in Sector 2 (Spec §4.3).

### New pieces (all dimensions and budgets proposed)

| ID | Piece | Dimensions | Materials | Collision and gameplay | LOD0 triangles / texture |
|---|---|---|---|---|---|
| CR1 | Crown Spire exterior shaft segment | 16 × 16 m square shaft, 8 m tall, stackable on the 2 m module | steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C`, cyan vertical seams | Box collider around the shaft. Builds the central tower that the climb wraps around | 2,000–3,000; shared trim |
| CR2 | Vertical lift | Platform 4 × 4 × 0.5 m; rises **8 m** between stops; housing 6 × 6 m | steel; moving-platform stripe `#2878D0`; cyan arrival edge; purple `#8E5BD8` only if the player must activate it | Kinematic box collider carrying the player. Automatic by default, so no purple is needed. 8 m rise in 2.0 s, 1.5 s wait at each stop. Shaft has invisible side blockers | 800–1,500; shared trim |
| CR3 | Octagonal climb platform | 8 × 8 m, 0.5 m thick, chamfered corners | floor `#1C273A`, steel, gold; cyan `#3CDFE7` edge strips | Convex or simple box-combination floor. Safe platform after 0.50 s | 300–600; shared trim |
| CR4 | Energy-ring emitter platform | 12 × 12 m deck, 0.5 m thick; emitter 2 m diameter, flush; damage radius 4 m | floor `#1C273A`, emitter black hex `#232429`; red `#E0402F` only during warning and active state | Flat floor collider; emitter is part of the floor. Damage is a separate trigger. Leaves a safe outer margin and a bypass on one side | 400–800 plus VFX; shared trim and 512² VFX atlas |
| CR5 | Energy-ring control console | 2 × 2 m footprint, 1 m tall | steel `#7C8086`, black hex; purple `#8E5BD8` when usable | Box collider. Optional interactable that disables one CR4 or opens an optional cache route | 500–1,000; 512² or shared trim |
| CR6 | Titan arena floor | **48 m diameter** (radius 24 m), 0.5 m thick; concentric rings every 2 m | floor `#3A3E47` (same neutral floor as the final arena), faint gold and midnight-blue inlays | One flat collider, or several simple colliders. No pits, cover or hazards inside | 2,000–3,000 across segments; shared trim |
| CR7 | Titan arena perimeter segment | 12 curved segments of 30°, each 4 m tall; some carry taller decorative spires 8 m tall | steel, midnight blue `#1B2A4A`, gold; dim cyan `#3CDFE7` boundary strip | 4 m perimeter collision, invisible collision continuing to 8 m. Decorative spires are outside the playable rim and have no camera collision | 500–1,200 per segment; shared trim |
| CR8 | Titan Core housing and core | Housing 8 m wide × 4 m deep × 16 m tall; core 4 m wide × 8 m tall, floating 4 m above its base | steel and gold frame; core pale gold-white `#F3E6D8` with cyan `#3CDFE7` accents. Neutral enough for Astra, Iris or Vela; when Vela is assigned, use indigo `#2F55D4` for her accent **(proposed)** | Placed behind the back rim, outside the playable circle. Housing has a simple box collider; core has none. Separate the core so it can dim and disappear when the boss absorbs it | under 6,000 total; shared trim |
| CR9 | Arena underside support | 16 × 16 m, tapering 12 m downward; repeat under the arena | midnight blue `#1B2A4A`, underside `#3A3532`, steel | No collision. Visible only from exterior camera shots and the final approach | 1,000–2,000; shared trim |
| CR10 | Finish / exit arch | 6 × 6 m opening | C23 geometry with a different surround; cyan `#3CDFE7` when open | Place at the front or reuse the entry as the exit. Opens after defeat and leads to the post-boss printer | reuse C23; if new, under 1,500 |

### Titan arena (proposed size)

The GDD gives the boss heights only: human scale in phase 1, **about 8 m in phase 2** after absorbing the Titan Core, and **about 15 m in phase 3** (GDD §8.3). No document gives the Sector 3 arena dimensions.

**Proposal: one flat, open-sky circle, 48 m in diameter (radius 24 m), used for all three phases.** It is larger than the 24 m Sector 1 arena (Spec §13) and the 40 m Cradle Chamber for the roughly 12 m Heptarch Engine (GDD v0.5.1 §8.4). Keeping one fixed floor avoids moving geometry during growth.

| Phase | Boss height | Proposed boss footprint | Proposed gameplay space |
|---|---|---|---|
| 1 | Human scale | existing humanoid collider | Boss starts at centre. Keep the floor open for reflected projectiles and the red pull wave |
| 1 → 2 | grows to ~8 m | — | Boss moves to the growth marker before absorbing the core. Transition does no damage (GDD §8.3) |
| 2 | ~8 m (GDD) | 4 m diameter capsule | 48 m floor; room for palm sweeps and the giant punch |
| 3 | ~15 m (GDD) | 8 m diameter capsule | About 20 m of free floor between a centred boss's capsule edge and the rim |

- Coordinates: 0° is +Z, where the Titan Core stands; 180° is −Z at the entry, as in GDD v0.5.1 §8.4.
- Entry: C23, 6 × 6 m, centred at (0, 0, −24). F9 vestibule outside it from Z = −24 to −28, with the C21 retry checkpoint **(proposed extension)**. Use CR10 or the same entry as the exit; if both share the entry, reopen it after defeat.
- Titan Core CR8: front face at Z = 24, housing from Z = 24 to 28. It takes no playable floor space.
- Markers: player start (0, 0, −18), boss start and boss centre (0, 0, 0), growth marker (0, 0, 12) near the core **(proposed)**. If the player is within 8 m of the boss at a growth transition, move the player outward without damage **(proposed)**; the GDD only says to move away.
- Keep the entire inner floor free of obstacles so projectiles, palm sweeps and finger-flick shockwaves read clearly. Do not put traversal energy rings in the arena.
- No ceiling. Leave the sky above the arena open to at least 30 m for the 15 m boss and camera **(proposed)**.
- Camera: normal orbit is 4.5 m behind the player (GDD §5). Add camera volumes that pull back to 6 m in phase 2 and 8 m in phase 3 and tilt upward **(proposed)**. Keep the low side angle of the giant-punch camera clear of the perimeter spires.
- Lighting: bake an even, cool fill over the floor, with pale gold key light from above. Bake faint light from the Titan Core, but keep it subtle so it still looks acceptable after the core is absorbed. Let the boss and the punch camera use the arena's single realtime shadow-casting light, if enabled **(proposed)**.
- Reuse one neutral core design and tint a small accent with the assigned girl's colour at runtime **(proposed)**. For Vela, use `#2F55D4` for this environmental accent. The core's appearance is still an open question for Elf (GDD §15).

### Energy rings (proposed)

1. **Idle:** dark emitter with a dim cyan `#3CDFE7` ring, matching the cyan rings and connecting cables in `sector3/04_hazard_energy_rings_v2.jpg` **(proposed)**. Keep it dimmer than the red warning.
2. **Warning, 1.2 s:** red `#E0402F` circular outline at radius 4 m on the floor, filling outward from the centre. Show triangular warning marks. The player cannot parry it; they must leave the circle.
3. **Active, 0.8 s:** a red horizontal energy ring rises from floor level to 2 m inside the same radius, then disappears.
4. **Safe, 2.0 s:** return to idle.

- Default: damage and a short push, without killing the player outright. Designer to set damage. Do not push the player off the platform **(proposed)**.
- Use the 12 × 12 m CR4 deck: a damage radius of 4 m leaves 2 m between the circle and each side midpoint. Put a separate 4 m bypass lane beside the first one.
- Offset neighbouring emitters so two adjacent rings are never active together.
- CR5 console is optional and purple. Keep purple off the energy rings themselves.
- The boss's phase 1 pull wave is a different effect: a red ring around her feet (GDD §8.3). Her finger-flick shockwave is a jumpable ring in phase 3. Keep environmental rings out of boss arenas.

### Sector 3 lighting, collision and differences from art

- Materials: midnight blue, steel and gold, matching key-locations 01. Keep walkable floors mid-dark and evenly lit.
- Lighting: bake a pale gold-white key `#F3E6D8` and cool blue fill. Add a light probe column every 4 m through each lift **(proposed)**. Lifts and moving B1 buildings use light probes. Fog and ambient colours are in the skybox section.
- Collision: box colliders for decks and ramps; convex colliders for CR3. Wall-runs use pairs of B2 panels with the Spec §4.3 MVP fallback of intermediate platforms, because wall-running is Target tier (GDD §12). Build the MVP climb from jumps, air dashes and lifts.
- Squad decks: 3 in the Target build, plus 1 in the MVP. Use B5 cover, C16 pads and C17 barriers. Put no energy rings on squad decks **(proposed)**.
- Include a fall volume 8 m below each tier's lowest deck **(proposed)**, with excluded zones around the lifts.
- Differences from art: `02` shows a narrow zigzag path drawn almost vertically up the spire; build walkable 4 m lanes, platforms and lifts instead. `03` has a very bright white floor with many decorative rings; darken it to `#3A3E47` so white parry flashes remain visible, and use faint rings every 2 m. Its tall perimeter spires stay outside the playable area. **Resolved in the art (2027-01-01):** `sector3/04_hazard_energy_rings_v2.jpg` changes the continuously red rings, connecting cables and their glow to cyan. In game, use red only during the warning and active states.

---

## Sector 2 — Foundry Stacks (disabled in MVP; Target build)

References: `sector2/01_establishing_foundry_stacks.jpg`, `sector2/02_traversal_grind_rails.jpg`, `sector2/03_boss_arena_brawler_v2.jpg` (supersedes the original `03`; keep the original for history), `sector2/04_evolved_tunnel_hop_steam_vents.jpg`.

**Do not build Sector 2 for the MVP.** GDD §7.2 and §12 disable it there; the MVP goes from Sector 1 to Sector 3. Put any Sector 2 content under a separate scene or `Target_Only` group and exclude it from the MVP release **(proposed packaging)**.

GDD: "Foundry stacks, rails", 2.5 min traversal, 3 squads including Bulwark, then the Brawler (GDD §9.2, §11). Rails are introduced here (Spec §4.3). Grind speed is 11 m/s and the player can jump off the rail (GDD §5).

### Proposed layout (proposed)

- Open foundry platforms, followed by a grind-rail section, then the deeper tunnel-hop variant, then the printer room and boss arena.
- Same squad deck sizes as Spec §5: 18 × 18 m, 20 × 20 m and 22 × 22 m. Include 1–2 optional caches.

### Reuse

| ID | Piece | Dimensions | Use in Sector 2 |
|---|---|---|---|
| C18, C19, C20, C21, C23 | Loudspeaker, scrap cache, printer, checkpoint marker, boss gate | kit sizes; C23 opening 6 × 6 m | **As-is**, preserving functional purple, cyan and gold cues |
| C17, C14 | Squad closure barrier; crossing signal | kit sizes | **As-is**, C14 optional |
| A1, A2, A3, A4, A5, A6 | Lane pieces | 4 m wide; A3 rises 2 m | Rematerial: charcoal floor `#45403C`, industrial underside `#3A3532`, less gold; keep cyan routes |
| B1, B2 | Floating building; wall-run panel | B1 8 × 8 m, ~10 m tall; B2 8 × 6 × 0.5 m | Rematerial to charcoal `#30343B` and black hex |
| B3 | Grind rail | 8 m long, rail top 1 m high (existing kit height) | Rematerial to charcoal supports; **keep cyan glow** on the rail as the route cue |
| B4, B5, B6 | Barriers and debris | B4 1 m tall; B5 2 m tall | Rematerial; B5 remains squad cover |
| C1, C2, C3, C4 | Filler, rail-free deck, gentle ramp, 1 m ramp | 2 × 2 m; 4 × 8 m; C3 4 × 8 m at 8.5°; C4 2 m wide | Rematerial to foundry floor |
| C5, C6, C7, C8 | Drop shaft, tunnel, side alcove, walkable pipe | C5 8 × 8 m, 14 m drop; C6 12 m wide, 8 m ceiling; C7 20 × 12 m; C8 2 m diameter × 8 m long | Rematerial for the deeper tunnel hop. Keep C8's flat walkable collider (Spec §4.5) |
| C16, C13 | Raised combat pad; suspended guide strip | C16 4 × 4 m, +1 m | C16 rematerial; C13 optional as-is |
| C24, F9 | Approach corridor; checkpoint vestibule | C24 6 × 10 m, 6 m clearance; F9 6 × 4 m | Rematerial. F9 reuse is **(proposed)** |

FD2 can reuse CR4's hazard controller and VFX atlas **(proposed)**. Not needed: C10–C12 traffic pieces, C15 hover pod. C9 coolant is replaced by FD3 molten pits but its fall-recovery function is reused.

### New pieces (all dimensions and budgets proposed)

| ID | Piece | Dimensions | Materials | Collision and gameplay | LOD0 triangles / texture |
|---|---|---|---|---|---|
| FD1 | Foundry stack | 8 × 8 m base, 16 m or 24 m tall by stacking one 8 m base and 8 m sections | charcoal `#30343B`, underside `#3A3532`, black hex `#232429`; muted amber furnace mouth `#D98A2B` | Box collider on the base if reachable. Furnaces are background scenery, not interactive | 1,500–3,000 per section; shared trim |
| FD2 | Steam vent | 2 × 2 m flush grate; damage area 2 × 4 m in front, or 4 × 4 m directly above | black hex `#232429`, steel `#7C8086`; red `#E0402F` warning; grey-beige steam `#8F8982` | Grate is part of the floor collider. Separate damage trigger | 100–300; shared trim and VFX atlas |
| FD3 | Molten pit surface and rim | 4 × 8 m surface tile plus 4 m rim; surface **4 m below** the walkable floor, as with Spec §4.5 coolant | amber `#D98A2B` with darker crust `#3A3532`; rim black hex with a raised lip | No walkable collision on the molten surface. Trigger at the surface uses fall recovery. Rim is part of the deck | 50–100 per surface; 512² scrolling texture shared by all pits |
| FD4 | Grind rail, descending | 8 m long, drops 2 m; rail top starts 1 m above the deck like B3 | charcoal, cyan `#62F9FA` rail strip | Spline or rail trigger. Use only on Target paths. End on a deck at least 4 × 8 m | 100–300; shared trim |
| FD5 | Rail transfer landing | 8 × 8 m, 0.5 m thick | charcoal floor `#45403C`, cyan landing marks | Box collider; safe platform between rails | 200–500; shared trim |
| FD6 | Brawler arena | **28 m diameter** (radius 14 m), flat floor, 0.5 m thick | floor neutral `#3A3E47`; perimeter charcoal with a pale steel boundary `#C8CBD0` | One flat floor collider. 4 m perimeter collision | 1,500–3,000; shared trim |
| FD7 | Brawler arena furnace wall segment | 10 curved segments, 12 m tall | charcoal, black hex, gold; muted amber furnace interior | Segmented box or convex colliders behind the arena perimeter. No damage from background furnaces | 500–1,000 per segment; shared trim |

### Brawler arena (proposed size)

Neither the GDD nor the specs give a Sector 2 arena size. **Proposed: 28 m diameter, flat and open**, slightly larger than Sector 1's 24 m for charges and shockwaves. Rebuild the C22 pattern at this size rather than scaling C22.

- Entry at 180°, far exit at 0°. Both use C23, 6 × 6 m. Retry checkpoint in the F9 vestibule outside the entry **(proposed)**.
- Player start (0, 0, −6), boss start (0, 0, 2), 8 m apart as in Spec §13 **(proposed positions)**.
- No cover, steam vents or molten pits inside the playable floor **(proposed)**, following Spec §13.
- The Brawler's vent burst requires the player to stay beyond 3 m (GDD §8.2, only documented combat distance here). Leave the whole floor clear so its ground-slam shockwave, grab and charging ram remain readable.
- Ceiling at least 12 m, or open **(proposed)**. Bake warm, even light. Keep background furnaces dim enough that the boss core and telegraphs stand out.
- The arena is shared by Rhea and Noa. Keep architecture neutral; only the boss's core, steam and shockwaves take the girl's colour (GDD §8.2).

### Steam vents and molten pits (proposed)

- **Steam vents:** idle for 2.0 s with a small, faint grey wisp from the grate. Then **1.0 s warning**: red `#E0402F` floor outline matching the damage area, a filling pattern and a hiss. Then **1.0 s active**: damaging steam burst, red outline remains. The burst is unparryable; the player sidesteps or waits.
- Active steam is grey-beige `#8F8982` with low opacity, not pure white and not red throughout. The red floor marking carries the telegraph. Decorative background steam is always outside walkable routes and never has a red marking.
- Place the first vent on an 8 m wide deck with a bypass. On 4 m lanes, use a vent that covers the full width only if the player can wait safely before it. Do not place vents on landing edges.
- **Molten pits:** permanent fall hazards below the route. They are not timed attacks, so do not outline them in continuous red. Make them visibly amber `#D98A2B` with a dark crust, and give the deck edge a cyan route strip or a plain raised lip. Touching the pit triggers the normal fall respawn (10% HP loss, GDD §5).
- Keep the molten surface 4 m below the floor, matching the C9 coolant offset (Spec §4.5). Exclude the C5 drop shaft from the pit trigger.
- If the Designer later wants a timed molten eruption, give that eruption a red `#E0402F` warning outline like the steam vent.
- Any switch that turns off a vent is purple `#8E5BD8`; reuse CR5. No other yellow-orange or red object should look interactive.

### Sector 2 lighting, collision and differences from art

- Lighting: bake a warm key and neutral fill so charcoal floors remain readable. Bake a soft amber bounce from molten pits onto nearby undersides. Limit molten brightness near the floor edges so landing edges stay visible. No realtime lights for individual vents **(proposed)**.
- Collision: same deck, pipe and perimeter conventions as Sector 1. Rails use triggers or rail splines; their visible supports do not need detailed collision. FD1 stacks outside the route need no detailed collision.
- Particles: pool steam emitters; cap at 4 active gameplay vents in view and about 30 particles per vent **(proposed)**.
- Differences from art: `04` shows orange fire-like plumes from the vents; make the vents emit grey-beige steam and add cyan landing edges. Its irregular slabs should become straight 4 m and 2 m modules. **Resolved in the art (2027-01-01):** in the original `03`, the glowing orange arena boundary could be mistaken for a shockwave; `sector2/03_boss_arena_brawler_v2.jpg` makes it pale steel grey. Model it as a physical pale steel and charcoal curb. The furnaces remain orange. A few small orange decorative floor seams remain outside the boundary and should still be toned down in the model.

---

## Skyboxes

References: `skyboxes/skybox_sector1_skybridge.jpg`, `skyboxes/skybox_sector2_foundry.jpg`, `skyboxes/skybox_sector3_crown_spire.jpg`, and `skyboxes/skybox_strip.png`.

**The current three 1280 × 720 images are concept references, not final sky textures.** They are flat 16:9 perspective images and do not cover a full sphere or join at their left and right edges. Do not assign them as skybox materials.

### Unity URP setup (all settings proposed unless cited)

- Master file: a full **360° × 180° equirectangular panorama, 4096 × 2048**, kept outside the game build.
- Recommended runtime format: import that panorama into Unity with **Texture Shape = Cubemap**, mapping **Latitude-Longitude**, and use Unity's **Skybox/Cubemap** shader. Cubemaps avoid stretching at the poles and make seams easier to control. Use the same setup for all three sectors.
- Runtime resolution: **1024 × 1024 per cubemap face** on Medium; let Low cap it at **512** through a quality-level texture setting **(proposed)**. This stays within the pipeline's 2048² maximum. If the import settings cannot produce the desired cubemap, use **Skybox/Panoramic** with a **2048 × 1024** texture as a simpler fallback.
- Use **LDR sRGB** textures. Compress with **BC7** to reduce banding in smooth sky gradients. **BC1** is acceptable on Low if banding is checked. 
- Disable mipmaps on the sky texture to save memory, or keep them if the sky sparkles in motion; test both. Turn **Read/Write Enabled off** so Unity does not keep a CPU copy.
- Give each sector its own skybox material and Lighting settings. Set environment lighting to a gradient or fixed ambient colour and bake it. Bake one reflection cubemap per sector at 128² or 256²; no realtime reflection probes.
- Load only the active sector's skybox. Preload the next one when its transition begins **(proposed)**. Exclude the Sector 2 sky from the MVP build.

| Format | Approximate GPU memory per sky, without mipmaps |
|---|---|
| Cubemap, 6 × 1024², BC7 | 6 MiB |
| Cubemap, 6 × 1024², BC1 | 3 MiB |
| Cubemap, 6 × 512², BC7 | 1.5 MiB |
| Panoramic, 2048 × 1024, BC7 | 2 MiB |

These are calculated from 8 bits per pixel for BC7 and 4 bits per pixel for BC1.

### Painted elements and distant meshes (proposed)

Put gradients, clouds, stars, the sun and the farthest hazy horizon in the sky texture. Build recognizable landmarks as distant low-poly meshes so they keep their shape and show slight parallax, especially during Sector 3's climb.

| Sector | Painted into the sky | Distant low-poly meshes |
|---|---|---|
| 1 — Skybridge Causeway | Rust-red gradient, soft clouds, low pale sun | **SK1**: broken launch tower and surrounding ruins, about 2,000 triangles; **SK4**: broken orbital ring overhead |
| 2 — Foundry Stacks | Dark brown smoke gradient, upper smoke clouds, faint amber horizon glow | **SK2**: grouped foundry stacks and floating lower fragments, 2–3 variants at about 500–1,000 triangles each; build from reduced FD1 shapes |
| 3 — Crown Spire | Deep blue twilight, stars, pale horizon band, cloud layer below | **SK3**: outer broken spires, 2–3 variants at about 500–1,000 triangles each. The central Crown Spire is the actual playable CR1 tower. **SK4**: shattered orbital ring |

- SK4 can be split into 8–12 segments and instanced. Budget the whole ring at under 4,000 triangles.
- Total distant background budget per sector: under **12,000 triangles** and **4 draw calls**, sharing one vertex-colour or 512² palette material.
- Use URP Unlit or simple baked vertex colours. Disable shadows, collision and lightmap generation for these meshes.
- Place near background landmarks inside the camera far plane, suggested at 300–600 m with a far plane of 800 m. For objects meant to appear infinitely far away, parent a separate background group to follow the camera position without rotating, and draw it before the main scene. Test this against depth and post-processing.
- Tint distant meshes toward the sector's fog colour so they blend into the horizon.
- Do not duplicate a landmark in both the painted sky and a mesh.
- Sector 1's underground tunnels and the Cradle Chamber can use a simple dark background; they do not need another skybox.

### Fog, ambient and light colours (all proposed)

Linear fog is recommended because its start and end are easy to control. Match the fog colour to the painted horizon.

| Sector | Fog colour | Linear fog start → end | Ambient sky / equator / ground | Baked key light |
|---|---|---|---|---|
| 1 — Skybridge Causeway | `#A65641`, sampled midpoint of the concept sky; palette horizon is `#B4624C` | 80 → 450 m | `#8A5A50` / `#6E5552` / `#3A3532` | `#FBD6BD` (palette card) |
| 2 — Foundry Stacks | `#6E4438` | 60 → 320 m | `#5E4A44` / `#55443E` / `#3A3532` | `#F3D2A8` |
| 3 — Crown Spire | `#59617F` | 120 → 600 m | `#56658C` / `#4A5170` / `#1C273A` | `#F3E6D8` (palette card) |

- Sector 1 sky palette remains upper `#7E4033`, mid `#9E5242`, horizon `#B4624C`, sun `#F6C9B0` from `palette_card_v2.png`. Spec §11 allows the warm rust-red sky to remain.
- Sector 3's concept horizon is a pale `#C1B7BA`. A slightly darker fog keeps the midnight-blue structures readable; blend the lowest painted sky toward `#59617F` locally, or test whether a lighter fog is better.
- Keep fog from hiding the next landing. The player must see cyan landing edges at least 30 m ahead.
- Underground Sector 1 and Sector 2 tunnels: use a separate darker fog only if the project supports changing fog per area; otherwise keep the sector fog and rely on baked lighting. Do not use volumetric fog.
- Sky gradient starting points: Sector 2 upper `#2F2422`, mid `#4E332D`, horizon `#6E4438`; Sector 3 upper `#0C2448`, mid `#313E62`, horizon `#C1B7BA`, clouds `#B1B4C2`. These are approximate samples from the concept images.

### Producing the final sky textures (proposed workflow)

1. In Blender, set up a sky gradient and stylized clouds using the colours above. Render a full equirectangular panorama with a **panoramic equirectangular camera** at 4096 × 2048. This gives correct geometry at the horizon and poles without stretching the existing images.
2. If painted cloud detail is wanted, generate cloud-only reference patches in the cloud image tool, following the same rules: stylized anime look, no people, text, brands or logos. Blend those patches into the Blender panorama and paint over any seams. Use the existing 1280 × 720 concepts only as colour and composition references.
3. Keep large landmarks out of the panorama and place the SK meshes in Unity instead.
4. Check the result in Unity by looking in all directions, straight up and straight down. Fix the left/right seam, pinching at the poles, and any colour mismatch with the fog.
5. Convert or import to the cubemap format above, apply compression, and check banding after compression on the Low and Medium settings.
6. Log every AI tool, prompt and licensed asset used for the final textures in `AI_DISCLOSURE.md`. Do not ship the 4096 × 2048 master files or concept JPGs in the release build.

---

## Reuse summary

| Sector / area | As-is | Rematerial or palette swap | New |
|---|---|---|---|
| Sector 3 — Crown Spire | C18, C19, C20 (outside hub), C21, C23, C17, C14; optional C13; F9; printer hub | A1–A6, B1, B2, B4–B6, C1, C2, C4, C16, C24 | CR1–CR10 |
| Sector 2 — Foundry Stacks (Target only) | C18–C21, C23, C17; optional C14, C13 | A1–A6, B1–B6, C1–C8, C16, C24, F9; optional CR4 controller and CR5 | FD1–FD7 |
| Sky backdrops | — | reduced FD1 and CR1 shapes | SK1–SK4 |

## Questions for the Designer

1. Confirm the proposed arena sizes: Sector 3 Titan **48 m**, Sector 2 Brawler **28 m**. Neither is in the GDD.
2. Lock-on releases beyond **25 m** (GDD §5). In a 48 m arena the player can easily get farther than that from the boss. Decide whether the Titan arena needs a longer lock-on range or keeps the boss near the player.
3. How does the player perform the final deathblow on the 15 m Titan? The arena assumes the boss lowers herself to the floor.
4. Titan Core appearance is still open for Elf (GDD §15). CR8 is a neutral placeholder design.
5. Confirm that environmental hazards are wanted at all, and set their damage and timings. Only the concept art introduces them.
6. **Resolved for the environment (2027-01-01):** Vela-specific environmental accents now use blue-leaning indigo `#2F55D4` **(proposed)**, 38° of hue from interaction purple `#8E5BD8`. GDD §6.1 still defines Vela as deep violet and lime and was not changed; the coordinator should pass the new hex to the character team if they want to match it. Rhea's furnace orange and the foundry's amber should stay distinct from red telegraphs.
7. Confirm lift mechanics for Sector 3 and whether the MVP Crown Spire climb needs any extra time beyond the added MVP squad.
8. GDD §6.2 calls the sector sequence a descent, while Sector 3 is a vertical climb. Confirm the intended connection from Sector 1 or Sector 2 into the base of the spire.
