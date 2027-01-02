# World style directions: comparison set (2027-01-01)

Decision material for REX MODE. **Nothing is committed.** Concept mock-ups only, not in-engine captures.

Four directions × the same three shots = 12 images, 16:9 (1280×720). Each shot starts from one fixed Blender greybox render, used as the reference image for every direction, so the camera and layout match across the row.

| Shot | Greybox reference | Source |
|---|---|---|
| A | `greybox_refs/greybox_A_s1_hallway.png` | S1 kit v2 pieces, FF13-style linear hallway opening into a combat pocket, 3 original robot enemies, red/white circle + cone telegraphs. Camera at 2.0 m, 24 mm. |
| B | `greybox_refs/greybox_B_s2_foundry_arena.png` | S2 Foundry kit, 28 m arena, four 8×6 m walls, two 1 m platforms, red/white circle + line telegraphs. |
| C | `greybox_refs/greybox_C_cradle.png` | New Blender greybox of the Cradle Chamber built from GDD v0.5.1 §8.4 numbers (40 m circle, 5 plinths at r=14 m on 1 m octagon bases, cyan holograms, 8×6 m cradle on a 1 m dais with a 10 m arch, ~12 m Engine, vestibule, dome 24 m centre / 16 m rim). No earlier 3D blockout existed. |

Files:
- `d1_futuretech_{A_s1_hallway,B_s2_foundry_arena,C_cradle}.png`
- `d2_cyberpunk_{A_s1_hallway,B_s2_foundry_arena,C_cradle}.png`
- `d3_darkfuture_{A_s1_hallway,B_s2_foundry_arena,C_cradle}.png`
- `d4_synthwave_{A_s1_hallway,B_s2_foundry_arena,C_cradle}.png`
- `comparison_grid_4x3.png`: 4 rows (directions) × 3 columns (shots), plus the greybox row. Labels drawn in code (`source/make_grids.py`).
- `readability_telegraph_crops.png`: crops around the floor telegraphs, same layout.
- `source/`: Blender scripts, greybox .blend files, grid script. `work/`: every generation pass, kept for the record.

Content rules kept: no people, faces, characters, brands, text or logos. Arenas are character-neutral. Robots are original blocky designs. Red and white appear only as floor telegraphs. Purple #8E5BD8 is not used as decoration. The plinth holograms in C are cyan, as in the greybox.

## One-line pitches

1. **More future tech:** a clean, bright, advanced megastructure in white, pale grey, cyan and gold. It is the closest to the current kits.
2. **Cyberpunk-like:** dense, wet, grimy high-tech at night, with cyan, yellow and teal neon made only of abstract shapes.
3. **Dark future:** a dying world of cracked concrete, ash haze, dead power and vines over the ruins.
4. **Synthwave:** a retro-80s sunset in magenta and orange, with a glowing magenta grid floor, chrome and neon cyan strips.

## Telegraph readability (white #FFFFFF + red #E0402F)

Judged by eye on the crops, plus measured contrast. Contrast is the WCAG ratio of the mean telegraph colour to the median floor around it. Colour difference is CIEDE2000-style ΔE between the red and the surrounding floor.

| Direction | Red vs floor, contrast (A / B / C) | White outline vs floor, contrast (A / B / C) | Red vs floor, ΔE (A / B / C) | Competing hues outside the telegraphs |
|---|---|---|---|---|
| 1 Future tech | 2.21 / 3.11 / 2.62 | **1.63 / 1.22 / 1.53** | 79 / 83 / 78 | none |
| 2 Cyberpunk | 2.25 / 2.57 / 2.32 | 12.8 / 13.5 / 13.1 | 73 / 79 / 74 | none after fixes (0% magenta) |
| 3 Dark future | 1.74 / 1.66 / 2.06 | 9.4 / 9.2 / 10.2 | 46 / 59 / 63 | 1.5% warm rust in A (vines), minor |
| 4 Synthwave | 2.34 / 3.22 / 2.10 | 9.0 / 12.1 / 8.4 | 56 / 80 / 57 | **11–20% magenta**, 2–5% red-orange sky |

**1. More future tech: PARTIAL. The red reads, the white outline does not.** The floors came out near-white marble, so the white outline of every telegraph nearly disappears (contrast 1.2–1.6). The red fill still separates by hue.
- Fix: keep combat floors mid-to-dark grey (value about 0.35–0.5), or add a thin dark outer keyline around the white outline.
- Alternative: make the outline a dark colour on pale floors only.

**2. Cyberpunk-like: PASS, with a condition.** On the dark wet floors both red and white pop strongly.
- The condition: the first passes put pink and magenta neon signs in the scene, and some shapes looked like glyphs. Passes 2–4 removed them. The final B is pass 4, with no magenta left.
- In production, restrict neon to cyan, teal, blue and yellow, and keep sign shapes abstract. No red, pink or magenta neon, and no letter-like glyphs.
- Wet-floor reflections of neon are fine as long as they stay in those colours.

**3. Dark future: PASS, the best of the four.** Dark floors and low saturation make both colours stand out, and nothing competes.
- Minor caveat: the red came out slightly duller and darker here (ΔE 19–32 from #E0402F, the largest drift of the four). Keep telegraph materials unlit and at full saturation so ash and fog don't mute them.
- Keep rust and ember accents away from the floor plane.

**4. Synthwave: PASS on the floor, with a caveat.** The dark navy floor keeps red and white clear, and the thin magenta grid lines don't hide the shapes.
- The caveat: magenta and pink fill 11–20% of the frame (sky, grid, chrome reflections), and the sunset is red-orange. At speed, or with bloom, magenta grid lines crossing a red telegraph can blur the edge, and the red-orange sky sits close to the telegraph hue.
- Fix: make the grid cyan-dominant, or dim the magenta lines near combat areas. Keep the sunset behind the play space, not on the floor.
- Also: lower bloom on emissive magenta, and give telegraphs a white outline plus a dark keyline.

## Retrofit cost for the current kits

Effort is rough: S = under half a day, M = 1–2 days, L = 3+ days, across all four sectors. "Materials only" means atlas recolour, material values, skybox, fog and baked lighting. Perf is judged against 60 FPS Low/Medium on an RTX 2070 with baked lighting.

The current kits: S1 v2 is white/grey with cyan and gold filigree. S2 Foundry is charcoal with gold and molten orange. S3 Crown Spire is pale steel with midnight blue. S4 Lantern Ward is placeholder matte jade and warm grey, and Elf owns its final art.

| Direction | Materials / atlas / skybox / lighting only | Needs new meshes or props | Effort | Perf impact (low-spec) |
|---|---|---|---|---|
| 1 Future tech | Most of it. S1 and S3 are already close. Recolour S2 charcoal and molten cells to pale ceramic and white, and S4 jade to white/grey. Bright skybox, soft baked light. Darken combat floor cells so white outlines read. | Little: optional cleaner panel trims. Existing gold filigree and cyan lanes carry over. | **S** (S4 placeholder: S, but coordinate with Elf) | Negligible. Same atlases, same emissive count. |
| 2 Cyberpunk | Dark, grimy atlas recolour, wet low-roughness floors, night skybox, darker baked light, grime in the albedo. | **Yes:** neon signage clusters (abstract shapes), cable and pipe bundles, clutter, vents, puddle decals. Signage can be a small atlas-mapped quad kit reused everywhere. | **M–L** (materials M, props M) | Moderate. Many emissives plus bloom cost fill rate. Wet floors want reflections: use cheap baked reflection probes or a planar fake, not real-time SSR. Rain is optional and costs transparency overdraw, so skip it on Low. Puddle decals are cheap. |
| 3 Dark future | Desaturated, cracked atlas recolour, ash-grey skybox, heavier distance fog, dim baked light with a few failing emissives. | **Yes:** overgrowth (vine cards, moss), rubble and debris piles, broken panels, hanging cables. Can be shared across sectors. | **M** (materials S–M, props M) | Low to moderate. Fog is cheap. Vine cards use alpha-test, which is fine in moderation. Debris adds tris and draw calls, so instance them and LOD them. Keep ash particles sparse. |
| 4 Synthwave | Atlas recolour to deep navy and purple, sunset gradient skybox, magenta/cyan emissive strips, chrome via low roughness plus metallic on trim. | **Yes:** grid floor. Best done as a shader or emissive decal on existing floors, not new meshes. Optional chrome trim and sun disc backdrop. | **M** (materials M, grid shader S–M) | Moderate. Grid and strips are emissive and rely on bloom, which costs on Low. Use a cheap grid shader (no transparency) and keep bloom modest. Chrome reflections need probes only. |

Notes:
- Every direction keeps the colour rules: red only for telegraphs, purple #8E5BD8 only for interactables. Synthwave's magenta must stay clearly separate from both the telegraph red and the interactable purple. Magenta grid lines are thin and dark-floored here, but a filled magenta surface would be a problem.
- Cyberpunk and synthwave both lean on emissives. Budget bloom carefully on Low.
- The S4 kit is placeholder art owned by Elf. Any S4 restyle should be agreed with Elf.

## Known limits
- These are generated concept images. The generator followed the greybox camera and layout closely but not exactly. For example, the future-tech floors turned pale, and small props differ between directions.
- Shot C's Engine and dome are interpreted from the greybox.
