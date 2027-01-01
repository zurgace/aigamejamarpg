# Sectors 2–3 and skyboxes concept art

Date: 2027-01-01. Follows the format of `key-locations/MODELER_NOTES.md`. Paths are relative to `concept-art/world/2027-01-01/`.

- **Sector 3 (Crown Spire) is in the MVP.** Build it first.
- **Sector 2 (Foundry Stacks) is disabled in the MVP** and belongs to the Target build (GDD v0.5.3 §7.2, §11, §12). Its notes are shorter and reuse Sector 3's new pieces where possible. Exclude its scene, unique meshes and skybox from the MVP build **(proposed packaging)**.
- Purple `#8E5BD8` marks checkpoints, printers, boss gates and other interactables.
- Red `#E0402F` is used **only for unparryable telegraphs**, including unparryable environmental hazards. White `#FFFFFF` marks parryable telegraphs (GDD v0.5.3 §8; white's exact value is **(proposed)**).

## Modeler notes

### Sources and naming

- **Spec** = `docs/design/sector1-greybox-spec.md`. **GDD** = `docs/GDD.md`, **v0.5.3**, checked 2027-01-01 in `docs/GDD.md` and on `claude-mode` at `60d518a`. The later local v0.5.4 changes only Lancer reveal timing. Use the current image references listed in each section; older images are kept for history.
- **(proposed)** = this note's own suggestion. The Designer has not confirmed it. **Every layout, new-piece dimension, sector-specific colour, hazard behaviour, fog value and per-piece budget that has no source citation is proposed**, including all rows of the new-piece tables.
- Existing kit IDs A1–A6, B1–B6 and C1–C24 are the labels on the Sector 1 kit sheets A, B and C1–C4. H and F pieces come from the key-locations notes. **NEW** pieces use CR (Crown Spire), FD (Foundry Stacks) and SK (sky backdrops).
- "As-is" means the same mesh, original materials and original function. A material swap keeps the same mesh and collider and changes only the material variant.
- Build to the numbers here where they differ from the concept images.

### Shared grid, materials and export

- Unity URP. +Z forward, +X right, +Y up; Y is the walkable top surface. 2 m module, 4 m lanes, decks 0.5 m thick (Spec §1, §11). Walls use B2 thickness, 0.5 m. Combine rail-free 4 m lanes into wider 8 m or 12 m decks.
- Main platform heights and gap distances are multiples of 2 m. Start each sector at its own origin at the centre of the entrance, as in Spec §1 **(proposed use in later sectors)**.
- Gaps: reuse Spec §2 values: 4 m for level jumps, 8 m for level jump + air dash, 12 m for wall-runs with an MVP fallback. Use −2 m drops only where needed. Do not require double jumps on the critical path **(proposed)**.
- Circular boss arenas follow the polar placement rule from GDD §8.4: place anchors by angle and radius **(proposed extension to these two arenas)**. Use plain or radial floor panels in the Titan arena, without concentric rings **(proposed)**.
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
| Vela environment accent, blue-leaning indigo | `#2F55D4` | GDD v0.5.3 §6.1, §8.3. Vela's Sector 3 accents and her small Titan Core accent |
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
- Split each sector into separate lightmaps per descent tier or tunnel section so each can be culled **(proposed)**.
- Add light probes along walkable routes and vertically through lifts. Add one baked reflection probe per enclosed room and per boss arena **(proposed)**.
- Lifts, moving buildings, doors and hazard effects are not static. Light them with probes and bake only their housing.
- Hazard telegraphs never change the baked lightmap. Switch their emission or a separate transparent decal at runtime.
- No realtime shadow-casting lights during traversal. Allow at most one realtime shadow-casting light in a boss arena **(proposed)**.

### Shared hazard and colour rules

GDD v0.5.3 §8.6 defines the environmental hazards. All hazard values and timings there remain **(proposed)**.

| Kept hazard | Location |
|---|---|
| Steam vents (FD2) | Brawler arena only, Phase 2 only: two vertical vents |
| Molten pits (FD3) | Sector 2 tunnel hop only, below the gaps |
| Energy rings (CR4) | Sector 3 path only: exactly two, one on tier 1 and one on tier 3 |

The Titan arena has no environmental hazards in any phase.

**Cut (do not build):** traversal and forward steam vents; molten pits outside the Sector 2 tunnel hop; molten eruptions; the Brawler orange channel; Sector 3 sweeping beams and tilting or drifting platforms; Titan-arena rings; hazard consoles and vent shutoff switches. Optional caches use the existing cache routes.

Background furnaces, ambient steam and similar scenery may remain **outside walkable areas only**, with no damage and no red markings (GDD §8.6).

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

References: `sector3/01_establishing_crown_spire_v2.jpg`, `sector3/02_traversal_vertical_climb_v2.jpg`, `sector3/03_boss_arena_titan_core_v2.jpg`, `sector3/04_hazard_energy_rings_v3.jpg`. Earlier versions are kept for history only. The `02` filename retains `vertical_climb` to match the original; the image now shows a descent.

GDD: an **inverted Crown Spire**, 2.5 min traversal, 3 squads including a Captain (GDD §6.2, §9.2, §11). The MVP adds one extra squad built from existing Strikers and Gunners (§11). The campaign descends continuously: Pairing Lounge → Sector 1 → Sector 2 (Target only) → Sector 3 → the Bottom. The MVP goes directly from Sector 1 to Sector 3.

### Layout (GDD §6.2, except where proposed)

- **Entry:** a downward transfer lift from the previous sector's post-boss printer passes through the megastructure's lower hull and stops at the **Crown Anchor**, a deck inside the attachment point on the megastructure's underside. The player walks horizontally through the Anchor's **6 × 6 m** gate onto the first outer deck.
- **Shape:** the Crown Spire hangs from the megastructure's underside. It is widest at the Anchor and narrows toward its tip. Rebuild or reorient the decorative shaft and outer spires accordingly. **Gravity is normal:** keep every walkable deck, printer and character upright, and do not rotate whole rooms upside down.
- **Descent:** three tiers spiral down around the spire, each descending **16 m**, for **48 m** in total. Use downward CR2 lifts, descending 4 m lanes and jumps down to lower platforms. Each tier ends in an 18 × 18 m or 20 × 20 m squad deck (sizes borrowed from Spec §5).
- Each tier: two 8 m lifts and one Target-tier wall-run section **(proposed counts)**, connected by 4 m lanes. Only tiers 1 and 3 have an energy ring. Put a C21 checkpoint at the end of each tier except where the printer room follows **(proposed)**.
- Add one MVP-only 20 × 20 m squad deck before the printer room, matching the Spec §5 S4 size **(proposed)**.
- Add 1–2 optional side caches (GDD §5), built like Spec §4.6.
- **Tip:** the descent ends at the existing Sector 3 printer hub (key-locations 01), kept upright, then the C24 corridor, C23 gate and Titan arena at the lowest tip.
- **Exit:** after the Titan is defeated, the player leaves through the exit arch onto a short bridge attached to the tip. The bridge reaches the post-boss printer platform, followed by an **8 × 8 m** controlled drop shaft with a cyan edge. The player drops straight down to the Bottom. A fade covers the scene load, and a braking field lands the player without damage.

### Reuse### Reuse

| ID | Piece | Dimensions | Use in Sector 3 |
|---|---|---|---|
| C19, C20, C21, C18 | Scrap cache, printer, checkpoint marker, loudspeaker | Scrap gold `#F2C94C`; checkpoint and printer interaction purple `#8E5BD8` | **As-is** along the descent. Inside the printer hub, C20 keeps its midnight-blue variant from key-locations 01 |
| C23 | Boss gate | Opening 6 × 6 m, purple seal | **As-is** |
| C17, C14 | Squad closure barrier; crossing signal | kit sizes | **As-is**; C14 can mark the timing of lifts |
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
| CR1 | Inverted Crown Spire exterior shaft segment | 16 × 16 m upper module, 8 m tall, stackable on the 2 m module; decorative variants narrow downward | steel `#C8CBD0` / `#7C8086`, black hex `#232429`, gold `#C9A45C`, cyan vertical seams | Box collider around the shaft. Hanging central spire that the descent wraps around, wide at the Anchor and narrow at the tip. Connect the lowest segments to suspension arms outside and beneath the arena **(proposed support layout)** | 2,000–3,000; shared trim |
| CR2 | Vertical lift | Platform 4 × 4 × 0.5 m; descends **8 m** between stops; housing 6 × 6 m | steel; moving-platform stripe `#2878D0`; cyan arrival edge; purple `#8E5BD8` only if the player must activate it | Kinematic box collider carrying the player. Automatic by default, so no purple is needed. 8 m descent in 2.0 s (GDD §6.2), the same lift running in reverse; 1.5 s wait at each stop. Shaft has invisible side blockers | 800–1,500; shared trim |
| CR3 | Octagonal descent platform | 8 × 8 m, 0.5 m thick, chamfered corners | floor `#1C273A`, steel, gold; cyan `#3CDFE7` edge strips | Convex or simple box-combination floor. Static, safe platform | 300–600; shared trim |
| CR4 | Energy-ring emitter platform | 12 × 12 m deck, 0.5 m thick; emitter 2 m diameter, flush; damage radius 4 m | floor `#1C273A`, emitter black hex `#232429`; red `#E0402F` only during warning and active state | Flat floor collider; emitter is part of the floor. Damage is a separate trigger. Leaves a safe outer margin and a bypass on one side | 400–800 plus VFX; shared trim and 512² VFX atlas |
| CR6 | Titan arena floor | **48 m diameter** (radius 24 m), 0.5 m thick; plain or radial floor panels, no concentric rings | floor `#3A3E47` (same neutral floor as the final arena), faint gold and midnight-blue inlays | One flat collider, or several simple colliders. No pits, cover or hazards inside | 2,000–3,000 across segments; shared trim |
| CR7 | Titan arena perimeter segment | 12 curved segments of 30°, each 4 m tall; some carry taller decorative spires 8 m tall | steel, midnight blue `#1B2A4A`, gold; dim cyan `#3CDFE7` boundary strip | 4 m perimeter collision, invisible collision continuing to 8 m. Decorative spires are outside the playable rim and have no camera collision | 500–1,200 per segment; shared trim |
| CR8 | Titan Core housing and core | Housing 8 m wide × 4 m deep × 16 m tall; core 4 m wide × 8 m tall, floating 4 m above its base | steel and gold frame; core pale gold-white `#F3E6D8` with cyan `#3CDFE7` accents. Neutral enough for Astra, Iris or Vela; when Vela is assigned, use indigo `#2F55D4` for her accent (GDD §8.3) | Placed behind the back rim, outside the playable circle. Housing has a simple box collider; core has none. Separate the core so it can dim and disappear when the boss absorbs it | under 6,000 total; shared trim |
| CR9 | Arena underside support | 16 × 16 m, tapering 12 m downward; repeat under the arena | midnight blue `#1B2A4A`, underside `#3A3532`, steel | No collision. Visible only from exterior camera shots and the final approach | 1,000–2,000; shared trim |
| CR10 | Finish / exit arch | 6 × 6 m opening | C23 geometry with a different surround; cyan `#3CDFE7` when open | Place at the front or reuse the entry as the exit. Opens after defeat and leads across a short bridge to the post-boss printer and the 8 × 8 m drop shaft | reuse C23; if new, under 1,500 |
| CR11 | Crown Anchor, transfer lift and final drop shaft | Crown Anchor gate 6 × 6 m; final drop shaft 8 × 8 m (GDD); other dimensions **(proposed)** | steel, midnight blue, gold; cyan edge on the final drop shaft | Crown Anchor sits inside the megastructure underside. Reuse CR2 at a larger size for the transfer lift and C5 for the final drop shaft **(proposed)**. Exclude both transitions from fall-damage volumes | reuse existing budgets **(proposed)** |

### Titan arena (48 m, confirmed in GDD v0.5.3)

Boss heights: human scale in phase 1, **about 8 m in phase 2** after absorbing the Titan Core, and **about 15 m in phase 3** (GDD §8.3).

**Confirmed: one flat circle, 48 m in diameter (radius 24 m), at the lowest tip of the inverted spire, used for all three phases.** It has no cover, pits or environmental hazards (GDD §8.3). It is larger than the 24 m Sector 1 arena (Spec §13) and the 40 m Cradle Chamber for the roughly 12 m Heptarch Engine (GDD §8.4). One fixed floor avoids moving geometry during growth.

- **Lock-on:** set the Titan's `lockOnReleaseDistance` to **52 m** in every phase (GDD §4.5, §5). The Brawler uses the default 25 m. Measure horizontal distance between the player and the boss root; Titan reacquisition also uses 52 m **(GDD §5, proposed measurement)**.

| Phase | Boss height | Proposed boss footprint | Proposed gameplay space |
|---|---|---|---|
| 1 | Human scale | existing humanoid collider | Boss starts at centre. Keep the floor open for reflected projectiles and the red pull wave |
| 1 → 2 | grows to ~8 m | — | Boss moves to the growth marker before absorbing the core. Transition does no damage (GDD §8.3) |
| 2 | ~8 m (GDD) | 4 m diameter capsule | 48 m floor; room for palm sweeps and the giant punch |
| 3 | ~15 m (GDD) | 8 m diameter capsule | About 20 m of free floor between a centred boss's capsule edge and the rim |

- Coordinates: 0° is +Z, where the Titan Core housing stands; 180° is −Z at the entry (GDD §8.3).
- Entry: C23, 6 × 6 m, centred at (0, 0, −24). F9 vestibule outside it from Z = −24 to −28, with the C21 retry checkpoint **(proposed extension)**. Use CR10 or the same entry as the exit; if both share the entry, reopen it after defeat.
- Titan Core CR8: front face at Z = 24, housing from Z = 24 to 28. It takes no playable floor space.
- Markers: player start (0, 0, −18), boss start and boss centre (0, 0, 0), growth marker (0, 0, 12) near the core **(proposed)**. If the player is within 8 m of the boss at a growth transition, move the player outward without damage **(proposed)**; the GDD only says to move away.
- Keep the entire inner floor free of obstacles so projectiles, palm sweeps and finger-flick shockwaves read clearly. The arena has no hazards in any phase; avoid concentric decorative rings that could be mistaken for hazards **(proposed decoration rule)**.
- No ceiling over the arena. Leave the space above it open to at least **30 m** for the 15 m boss and camera; the megastructure underside is visible far above (GDD §6.2). Below the arena are only the underside supports and the void.
- Camera: Phase 1 uses the normal orbit, 4.5 m behind the player (GDD §5). In Phase 2 the lock-on camera pulls back to 6 m and targets a point 5 m above her feet, aiming 3 m above the player's floor. In Phase 3 it pulls back to 8 m and targets her upper body 10 m above her feet, aiming 4.5 m above the floor. Blend over 0.8 s **(GDD §5, proposed values)**. Keep the low side angle of the giant-punch camera clear of the perimeter spires.
- Lighting: bake an even, cool fill over the floor, with pale gold key light from above. Bake faint light from the Titan Core, but keep it subtle so it still looks acceptable after the core is absorbed. Let the boss and the punch camera use the arena's single realtime shadow-casting light, if enabled **(proposed)**.
- **Titan Core (GDD §8.3):** CR8 houses the core behind the back rim. At the start of Phase 2 the core transfers into the Titan's **right gauntlet/bracer**, and CR8 dims. It mounts on the outer back of the gauntlet, which throws every giant punch. On a normal or forced break in Phases 2–3, she kneels and slams that gauntlet down at 0.50 s, leaving the core **1.5 m** above the floor. The deathblow targets the core's `deathblowAnchor`. The core lands up to 10 m from her centre in Phase 3 and up to 6 m in Phase 2; keep the whole gauntlet inside the arena and at least 2 m from the rim **(GDD §8.3, proposed placement)**. **Elf decides how the core looks**; CR8 remains a neutral placeholder. Keep its glow distinct from white and red attack telegraphs. Tint a small accent with the assigned girl's colour; for Vela, use `#2F55D4`.

### Energy rings (GDD §8.6, values proposed there)

Exactly **two** CR4 rings exist, both on the Sector 3 descent: one teaching ring on **tier 1** and one on **tier 3**. Neither is placed with squads or on required landing run-ups.

1. **Idle:** dark black-hex emitter housing, no red.
2. **Warning, 1.2 s:** red `#E0402F` circular outline at radius 4 m, filling outward from the centre, with triangular warning marks and a rising hum.
3. **Active, 0.8 s:** a red horizontal energy ring rises within the same circle, up to 3 m high. Damage **10 HP / 15 posture**, once per cycle. No push.
4. **Idle, 2.0 s:** return to the dark state. Total cycle **4.0 s**.

- The player must leave the area or use dash i-frames. The hazard cannot be parried or guarded, and jumping alone does not clear it.
- Use the 12 × 12 m CR4 deck: a damage radius of 4 m leaves 2 m between the circle and each side midpoint. Add a separate **4 m bypass lane beside both rings**. All surrounding decks are static.
- Offset the two emitters so both are never active together **(proposed)**. Keep purple off the energy rings.
- The boss's phase 1 pull wave is a different effect: a red ring around her feet (GDD §8.3). Her finger-flick shockwave is a jumpable ring in phase 3. Environmental rings never appear in the Titan arena.

### Sector 3 lighting, collision and differences from art

- Materials: midnight blue, steel and gold, matching key-locations 01. Keep walkable floors mid-dark and evenly lit.
- Lighting: bake a pale gold-white key `#F3E6D8` and cool blue fill. Add a light probe column every 4 m through each lift **(proposed)**. Lifts and moving B1 buildings use light probes. Fog and ambient colours are in the skybox section.
- Collision: box colliders for decks and ramps; convex colliders for CR3. Wall-runs use pairs of B2 panels with the Spec §4.3 MVP fallback of intermediate platforms, because wall-running is Target tier (GDD §12). Build the MVP descent from jumps, air dashes and lifts.
- Squad decks: 3 in the Target build, plus 1 in the MVP. Use B5 cover, C16 pads and C17 barriers. Put no energy rings on squad decks **(proposed)**.
- Include a fall volume 8 m below each tier's lowest deck **(proposed)**, with excluded zones around the lifts and the final controlled drop shaft.
- Differences from art: `02_v2` shows a clear downward zigzag but ends in a pointed tip and shows neither a lift nor the Titan arena; end the modelled descent at the 48 m arena and include downward lifts. In `01_v2`, the spire tip touches the centre of the arena, and the floor has faint concentric marks: suspend the arena from outside and underneath, keep its centre clear, and use plain floor panels. `03_v2` shows the arena hanging over the void, with a plain floor and the core housing on a separate outer balcony. A large support still meets the back edge of that floor, and structure continues below the arena; keep all supports outside the playable circle, place CR8 behind the back rim at 0°, and darken the floor to `#3A3E47` so white parry flashes remain visible. Perimeter spires stay outside the playable area. `04_v3` shows exactly two cyan rings and no beams, but draws the rings close together on neighbouring platforms: separate them onto tiers 1 and 3. In game, idle rings are dark, and red appears only during warning and active states.

---

## Sector 2 — Foundry Stacks (disabled in MVP; Target build)

References: `sector2/01_establishing_foundry_stacks.jpg`, `sector2/02_traversal_grind_rails.jpg`, `sector2/03_boss_arena_brawler_v2.jpg`, `sector2/04_evolved_tunnel_hop_steam_vents_v2.jpg`. Earlier versions are kept for history only. The `04_v2` filename retains `steam_vents` to match the original, but the image shows only the molten tunnel hop.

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

FD2 can reuse CR4's hazard controller and VFX atlas **(proposed)**. Not needed: C10–C12 traffic pieces, C15 hover pod. C9 coolant is replaced by FD3 molten pits in the tunnel hop only, but its fall-recovery function is reused.

### New pieces (all dimensions and budgets proposed)

| ID | Piece | Dimensions | Materials | Collision and gameplay | LOD0 triangles / texture |
|---|---|---|---|---|---|
| FD1 | Foundry stack | 8 × 8 m base, 16 m or 24 m tall by stacking one 8 m base and 8 m sections | charcoal `#30343B`, underside `#3A3532`, black hex `#232429`; muted amber furnace mouth `#D98A2B` | Box collider on the base if reachable. Furnaces are background scenery, not interactive | 1,500–3,000 per section; shared trim |
| FD2 | Steam vent, vertical | Flush grate; damage area **4 × 4 m**, floor to 3 m high (GDD §8.6). Build exactly two, in the Brawler arena | black hex `#232429`, steel `#7C8086`; red `#E0402F` warning; grey-beige steam `#8F8982` | Grate is part of the floor collider. Separate damage trigger. Phase 2 only | 100–300; shared trim and VFX atlas |
| FD3 | Molten pit surface and rim, tunnel hop only | 4 × 8 m surface tile plus 4 m rim; surface **4 m below** the walkable floor, as with Spec §4.5 coolant | amber `#D98A2B` with darker crust `#3A3532`; rim black hex with a raised lip | No walkable collision on the molten surface. Trigger at the surface uses fall recovery. Rim is part of the deck | 50–100 per surface; 512² scrolling texture shared by all pits |
| FD4 | Grind rail, descending | 8 m long, drops 2 m; rail top starts 1 m above the deck like B3 | charcoal, cyan `#62F9FA` rail strip | Spline or rail trigger. Use only on Target paths. End on a deck at least 4 × 8 m | 100–300; shared trim |
| FD5 | Rail transfer landing | 8 × 8 m, 0.5 m thick | charcoal floor `#45403C`, cyan landing marks | Box collider; safe platform between rails | 200–500; shared trim |
| FD6 | Brawler arena | **28 m diameter** (radius 14 m), flat floor, 0.5 m thick | floor neutral `#3A3E47`; perimeter charcoal with a physical gold boundary `#C9A45C` | One flat floor collider. 4 m perimeter collision | 1,500–3,000; shared trim |
| FD7 | Brawler arena furnace wall segment | 10 curved segments, 12 m tall | charcoal, black hex, gold; muted amber furnace interior | Segmented box or convex colliders behind the arena perimeter. No damage from background furnaces | 500–1,000 per segment; shared trim |

### Brawler arena (28 m, confirmed in GDD v0.5.3)

**28 m diameter (radius 14 m), flat and open (GDD §8.2).** Rebuild the C22 pattern at this size rather than scaling C22. Lock-on releases at the default **25 m** (GDD §4.5).

- Entry at 180°, far exit at 0°. Both use C23, 6 × 6 m. Retry checkpoint in the F9 vestibule outside the entry **(proposed)**.
- Player start (0, 0, −6), boss start (0, 0, 2), 8 m apart as in Spec §13 **(proposed positions)**.
- Boundary: a **physical gold and charcoal curb**, non-glowing (GDD §8.6).
- No cover or molten pits inside the playable floor. The only environmental hazard is the two FD2 steam vents in Phase 2 (GDD §8.2, §8.6).
- The Brawler's own vent burst requires the player to stay beyond 3 m (GDD §8.2). Keep the floor flat and flush so its ground-slam shockwave, grab and charging ram remain readable.
- Ceiling at least 12 m, or open (GDD §8.2). Bake warm, even light. Keep background furnaces dim enough that the boss core and telegraphs stand out.
- The arena is shared by Rhea and Noa. Keep architecture neutral; only the boss's core, steam and shockwaves take the girl's colour (GDD §8.2).

### Steam vents and molten pits (GDD §8.6, values proposed there)

- **Steam vents:** exactly two flush FD2 vents in the Brawler arena, at **(10, 0, 0)** and **(−10, 0, 0)**. Both fire vertically together as one hazard, with a **4 × 4 m** damage area from the floor to 3 m high. They operate in **Phase 2 only**. There are no gameplay steam vents on the open foundry platforms, grind rails, tunnel hop or landing areas.
- Idle: dark black-hex housing, no red. First warning starts **3.0 s** after Phase 2 combat begins. Cycle **5.2 s**: **1.2 s warning**, with a red `#E0402F` floor outline, triangular marks filling inward and a rising hiss → **1.0 s active**, with translucent grey-beige steam and the red outline remaining → **3.0 s idle**. Damage **10 HP / 15 posture**, once per cycle. No push.
- The vents cannot be parried or guarded; leave the area or use dash i-frames. Jumping alone does not clear them.
- Delay a vent warning while the Brawler is telegraphing or performing a red attack. If she breaks or enters a transition, cancel warnings and active bursts immediately. After a normal break, restart with 3.0 s idle. Disable the vents on the final deathblow and reset them on retry.
- Active steam is grey-beige `#8F8982` with low opacity. Decorative background steam is always outside walkable routes and never has a red marking.
- **Molten pits:** only below the gaps in the Sector 2 **tunnel hop**. They are permanent fall hazards, visibly amber `#D98A2B` with a dark crust, with no timed red telegraph. Give the deck edge a cyan route strip or a plain raised lip. Touching a pit deals **10% of max HP / 0 posture** and respawns the player at the last safe platform: 0.30 s transition and 0.50 s protection.
- Keep the molten surface **4 m below** the floor. Every deck, platform and C8 walkable pipe above it is safe. Use standard 4 m jumps or 8 m jump + air dash, with at least 3 m of safe landing run-up. Exclude the C5 drop shaft from the pit trigger. Do not make yellow-orange objects look interactive.

### Sector 2 lighting, collision and differences from art

- Lighting: bake a warm key and neutral fill so charcoal floors remain readable. Bake a soft amber bounce from molten pits onto nearby undersides. Limit molten brightness near the floor edges so landing edges stay visible. No realtime lights for individual vents **(proposed)**.
- Collision: same deck, pipe and perimeter conventions as Sector 1. Rails use triggers or rail splines; their visible supports do not need detailed collision. FD1 stacks outside the route need no detailed collision.
- Particles: pool steam emitters; cap at 2 active gameplay vents in view and about 30 particles per vent **(proposed)**.
- Differences from art, checked against GDD v0.5.3:
  - `sector2/01_establishing_foundry_stacks.jpg`: kept. Its main feature is the foundry stacks. Molten streams pour from furnaces beside some cyan lanes, and steam rises from side platforms. Treat these as background furnaces and ambient scenery only; remove any molten flow that borders a walkable route from the model, and place no gameplay vents there.
  - `sector2/02_traversal_grind_rails.jpg`: kept. Its main feature is the pair of cyan grind rails. The molten channel below the rails and the steam beside them do not match the retained hazard list. Replace that channel with a dark industrial drop **(proposed)**, and keep only ambient steam outside the route.
  - `sector2/03_boss_arena_brawler_v2.jpg`: kept. The earlier colour fix already removed the orange boundary channel. Change its pale steel boundary to a physical **gold and charcoal curb**, and add the two FD2 vents at (10, 0, 0) and (−10, 0, 0), which are not pictured. Steam and furnaces outside the arena remain background scenery. Tone down the small orange seams outside the boundary.
  - `sector2/04_evolved_tunnel_hop_steam_vents_v2.jpg`: replaces the original, whose main feature was a series of traversal steam vents that would mislead the modeler. The v2 removes every vent and keeps the molten channel below the tunnel hop. The depicted molten surface is deeper than 4 m; build it **4 m below** the floor, and use straight 4 m and 2 m modules.

---

## Skyboxes

References: `skyboxes/skybox_sector1_skybridge_v2.jpg`, `skyboxes/skybox_sector2_foundry_v2.jpg`, `skyboxes/skybox_sector3_crown_spire_v2.jpg`, and `skyboxes/skybox_strip_v2.png`. The revised prompts are in `skybox_prompts_v2.md` and `AI_LOG_v053_v2.md`.

The journey descends from **Sector 1, the highest and brightest sector → Sector 2, the darker middle foundry level → Sector 3, beneath the megastructure**, where the inverted Crown Spire hangs above the void leading to the Bottom (GDD §6.2). The MVP skips Sector 2 but follows the same downward direction.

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

Put gradients, clouds, stars, the sun and the farthest hazy horizon in the sky texture. Build recognizable landmarks as distant low-poly meshes so they keep their shape and show slight parallax, especially during Sector 3's descent.

| Sector | Painted into the sky | Distant low-poly meshes |
|---|---|---|
| 1 — Skybridge Causeway | Brighter muted rust gradient, soft clouds, pale sun above the horizon | **SK1**: broken launch tower and surrounding ruins, about 2,000 triangles; **SK4**: broken orbital ring overhead |
| 2 — Foundry Stacks | Dark brown smoke gradient, upper smoke clouds, faint amber horizon glow, darker blue-grey haze below | **SK2**: grouped foundry stacks and floating lower fragments, 2–3 variants at about 500–1,000 triangles each; build from reduced FD1 shapes |
| 3 — Crown Spire | Deep blue twilight darkening toward the void below, thin mist in the lower distance | **SK3**: megastructure underside far above and outer broken spires hanging downward, 2–3 variants at about 500–1,000 triangles each; faint distant remains of the Bottom far below. The central inverted Crown Spire is the actual playable CR1 structure |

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
| 1 — Skybridge Causeway | `#B47763`, approximating the brighter v2 sky; palette horizon is `#B4624C` | 80 → 450 m | `#8A5A50` / `#6E5552` / `#3A3532` | `#FBD6BD` (palette card) |
| 2 — Foundry Stacks | `#6E4438` | 60 → 320 m | `#5E4A44` / `#55443E` / `#3A3532` | `#F3D2A8` |
| 3 — Crown Spire | `#1E2D4D` | 120 → 600 m | `#56658C` / `#4A5170` / `#1C273A` | `#F3E6D8` (palette card) |

- Sector 1's original palette remains available as a reference: upper `#7E4033`, mid `#9E5242`, horizon `#B4624C`, sun `#F6C9B0` from `palette_card_v2.png`. For the v2, lighten it toward muted rust, around `#BA745F` to `#CB8C77` **(proposed, approximate samples)**.
- Sector 3's v2 has no bright horizon; the atmosphere darkens downward into the void. Keep fog dark blue, but keep walkable platforms lit by baked light so the next landing remains readable **(proposed)**.
- Keep fog from hiding the next landing. The player must see cyan landing edges at least 30 m ahead.
- Underground Sector 1 and Sector 2 tunnels: use a separate darker fog only if the project supports changing fog per area; otherwise keep the sector fog and rely on baked lighting. Do not use volumetric fog.
- Sky gradient starting points **(proposed, approximate samples from v2)**: Sector 2 upper `#312A2B`, mid `#4E332D`, horizon `#61443B`, lower haze `#2C3645`; Sector 3 upper underside `#0C182C`, mid `#162C55`, lower void `#0A1328`, clouds `#394661`.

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
| Sector 3 — Crown Spire | C18, C19, C20 (outside hub), C21, C23, C17, C14; optional C13; F9; printer hub | A1–A6, B1, B2, B4–B6, C1, C2, C4, C16, C24 | CR1–CR4, CR6–CR11 |
| Sector 2 — Foundry Stacks (Target only) | C18–C21, C23, C17; optional C14, C13 | A1–A6, B1–B6, C1–C8, C16, C24, F9; optional CR4 controller | FD1–FD7 |
| Sky backdrops | — | reduced FD1 and CR1 shapes | SK1–SK4 |

## Questions for the Designer

1. **Resolved (GDD v0.5.3):** the Titan arena is **48 m** and the Brawler arena is **28 m**.
2. **Resolved (GDD v0.5.3):** Titan lock-on releases at **52 m**.
3. **Resolved (GDD v0.5.3):** on a Phase 2 or 3 break, the Titan slams down her right gauntlet so the Titan Core rests **1.5 m** above the floor.
4. **Open for Elf:** the Titan Core's appearance (GDD §8.3, §15). CR8 remains a neutral placeholder.
5. **Resolved (GDD v0.5.3):** only the three hazard types in §8.6 remain; their values are still proposed there.
6. **Resolved (GDD v0.5.3):** Vela and her Sector 3 accents use indigo `#2F55D4`. Rhea's furnace orange and the foundry's amber should stay distinct from red telegraphs.
7. **Resolved (GDD v0.5.3):** a lift drops the player to the Crown Anchor; the player descends 48 m around the inverted spire, fights at the tip, then drops to the Bottom. No extra traversal time is needed.
