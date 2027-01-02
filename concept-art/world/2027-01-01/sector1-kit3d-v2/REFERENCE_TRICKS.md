# v2 — Sector 1 Skybridge — Reference Tricks Mapping (X Realism Thread)

**Authority:** the coordinator reference mapping (coordinator's card-by-card mapping against GDD v0.6.0 and REX MODE's Jan 1 decisions).  
**Source thread:** `https://x.com/cryptowluha/status/2138267182588911958` ("20 tricks to make a 3D game look realistic", post `2138267182588911958`).  
**Style & Budget Guardrail:** All **USE** items are kept in **stylized cel-shaded anime toon style** (not photoreal) for Unity URP at 60 FPS Low/Medium on an RTX 2070 with baked lighting. Fog, edge highlights, and floor crack decals stay **neutral or cool and low saturation** so nothing competes with **white/red attack telegraphs**, **magenta chosen-girl cues**, or **purple `#8E5BD8` interactables**.

## Coordinator USE Items Applied / Noted for World Art

- **Distance fog (Card #05):** Applied — URP linear/exponential fog tinted to terracotta horizon `#B4624C` matching `skybox_sector1_skybridge_v2.jpg`; far backdrop silhouettes (`s1_bg_*`) pre-graded to matte atmospheric terracotta `#5A332A`.
- **Low side sun with cool toon shadows (Card #06):** Applied — low side directional light (~14° elevation, warm `#FBD6BD`) paired with cool blue-violet toon shadow bands (`#4A5568`), matching `palette_card_v2.png`.
- **Warm furnace light vs. cool ambient (Card #12):** Noted for **Sector 2 (Foundry Stacks)** — keep cool blue ambient across the stacks with warm orange local furnace pools around select arenas; Sector 1 retains its warm terracotta sky vs. cool shadow/cyan-lane balance.
- **Scale framing for the Heptarch Engine (Card #11):** Noted for **Cradle Chamber** (not Sector 1) — frame the Heptarch entrance from a low camera angle beside small catwalks/drones; in Sector 1, human-scale 1.0 m railings and 2.0 m barriers establish megastructure scale against distant `s1_bg_launch_tower` and `s1_bg_orbital_ring_arc`.
- **Broken-up floor panels with crack decals (Card #17):** Applied — subtle, low-saturation neutral crack/panel seam lines painted into the hex deck atlas tile (`s1_kit_atlas_albedo.png`), paired with 90°/180° tile rotation and broken variants (`s1_a4`, `s1_a5`).
- **Painted edge highlights on the kit (Card #20):** Applied — neutral-cool painted edge highlight frames (`#E0E6EC` / `#A2AAB4`) on the brushed steel and dark steel atlas cells, reinforced by selective 1-segment bevel chamfers on primary LOD0 structural edges.
- **Early unreachable ledges & wall-run surfaces (Thread 2 #19 & #01 in `mapping.md`):** Applied — added Piece #26 `s1_optional_ledge_4x4` (cantilever steel ledge; v2 recolours its plinth to dark steel, because GDD v0.6.1 §4.8 says Sector 1 preview ledges must not hold an unreachable missable cache). Two labelled preview spots are shown on `previews/04_assembled_skybridge_vignette_v2.png` and `previews/05_vignette_player_height_v2.png`, relabelled for GDD v0.6.1: **`[OPT-A]`** 5 m side ledge preview (+5.0 m), reachable with double jump granted by boss slot 1; **`[OPT-B]`** marked wall-run facade + ledge preview (+5.0 m), reachable with the acrobatics pack granted by boss slot 2 (Iris by default; slot-owned).

## Card-by-Card Status (All 20 Realism Tricks)

| # | Trick | Mapping Verdict | S1 Kit Status | One-Line Reason |
|---|---|---|---|---|
| 01 | Wet the Ground (wet floors & puddles) | MAYBE (S2) | **Rejected (S1)** | Conflicts with dry elevated steel skybridge & SSR/planar reflection cost; defer darkened glossy patches to S2 Foundry pipes with painted reflections only. |
| 02 | Fill the Ground (thousands of grass blades) | SKIP | **Rejected** | Linear steel megastructure has no organic fields; use hand-placed modular cover (`B4`/`B5`) and broken deck slabs (`A4`/`A5`) without silhouette clutter. |
| 03 | Give Water a Bottom (depth-colored water) | SKIP | **Rejected** | No water section in the hallway run; skip water shaders for the jam. |
| 04 | Life in the Eyes (cornea specular catchlight) | USE (Char) | **Rejected (Out of Scope)** | Character-only shader/texture trick owned by Character Artist (waifu selection & ending; hero eyes stay hidden). |
| 05 | Fade the Distance (sky-colored distance fog) | USE | **Applied** | URP distance fog matched to `#B4624C` horizon haze plus pre-graded `s1_bg_*` silhouettes so distant megastructure recedes cleanly without competing with foreground cues. |
| 06 | Lower the Sun (low side sun, warm/cool) | USE | **Applied** | Low ~14° side directional sun (`#FBD6BD`) with cool blue-violet toon shadow bands (`#4A5568`) for crisp silhouette separation. |
| 07 | Let the Light Through (SSS / translucency) | MAYBE (Char) | **Rejected (Env)** | No foliage or translucent wings in S1 steel architecture; simple backlit rim light belongs on character coats/hair. |
| 08 | Nothing Is Clean (dirt & worn surfaces) | MAYBE (Char/S2) | **Adapted** | Avoid photoreal grime on S1 anime steel; use subtle brushed-metal roughness variation, dark underside grounding (`#3A3532`), and vertex-color crevice darkening. |
| 09 | Give Metal a Sky (environment reflections) | USE | **Applied** | Shared baked URP Reflection Probe + `skybox_sector1_skybridge_v2.jpg` cubemap + stepped/clean metallic roughness in `M_S1_KitAtlas`. |
| 10 | Let It Glow (selective bloom) | USE (Unity) | **Applied (Atlas)** | Emission mask restricted strictly to cyan `#3CDFE7`/`#62F9FA` lane guides and purple `#8E5BD8` interactables so thresholded URP bloom never washes out telegraphs. |
| 11 | Show How Big It Is (scale cues & low camera) | USE | **Applied + Noted** | S1 pairs 1 m railings & 2 m barriers against distant `s1_bg_launch_tower` / `s1_bg_orbital_ring_arc`; full low-angle giant scale framing reserved for the Heptarch Engine in Cradle Chamber. |
| 12 | Mix Warm and Cold (warm local vs. cool ambient) | USE | **Applied + Noted** | S1 contrasts warm low sun/terracotta sky against cool toon shadows & cyan lanes; primary warm-furnace vs. cool-ambient pass noted for S2 Foundry Stacks. |
| 13 | Show the Sunbeams (volumetric light shafts) | MAYBE (S3/Cradle) | **Rejected (S1)** | Real-time volumetric fog exceeds RTX 2070 budget; defer to 1–2 cheap static alpha cards in Crown Spire descent or Cradle Chamber if needed. |
| 14 | Darken the Corners (subtle ambient occlusion) | USE | **Applied** | Non-overlapping `UVLightmap` UV2 on all 26 pieces for baked Unity AO/lightmaps plus subtle baked vertex-color grounding (`Color` attribute) on LOD0 meshes. |
| 15 | Blur the Background (depth of field) | MAYBE (Unity) | **Rejected (Gameplay)** | Strictly OFF during traversal and combat to protect parry readability; optional mild DoF for Pairing Lounge close-ups & ending only. |
| 16 | Leave Footprints (deformable snow/mud tracks) | SKIP | **Rejected** | Rigid steel/hex megastructure decks do not deform; landing dust VFX handles movement feedback cheaply. |
| 17 | Break the Repeat (hide repeating textures) | USE | **Applied** | Low-saturation neutral crack/seam lines painted into the hex deck atlas tile, combined with 90°/180° tile rotation, `A4`/`A5` damaged lanes, and optional Unity URP decal stamps. |
| 18 | Rooms Behind the Glass (interior mapping) | MAYBE | **Rejected (S1)** | No walkable glass skyscrapers in S1; distant tower facades use simple matte silhouettes (flat painted window textures can wait for Pairing Lounge / backdrop polish). |
| 19 | Blur the Speed (speed-scaled motion blur) | SKIP / Off | **Rejected (Combat)** | Keep OFF during normal camera turns and combat to avoid motion sickness and preserve crisp white/red telegraph frames. |
| 20 | Round Every Edge (bevel / painted edge highlight) | USE | **Applied** | Neutral-cool painted edge highlights in `s1_kit_atlas_albedo.png` plus selective 1-segment bevel chamfers on primary LOD0 edges for clean toon highlight catch under budget. |
