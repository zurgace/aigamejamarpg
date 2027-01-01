# AI disclosure

Entries will be logged from Jan 1, 2027 onward.

# 2027-01-01: Character style tests

**PLACEHOLDERS.** These are quick placeholder style-test concepts for the Asmongold AI Game Jam 2027 entry. They are not final designs. Peter's partner owns the final boss designs.

Scope after Peter's cut: two placeholder characters only.
1. **Hero (placeholder):** a young adult male swordsman. Peter did not specify the hero's gender, so making the hero male is an assumption.
2. **Glaive warrior boss archetype (placeholder):** an adult woman in futuristic armour inspired by ancient Chinese armour.

The brawler and energy-archer boss archetypes were dropped before any image of them was generated. Their prompt files are still in `prompts/` but were never run.

## Tools and models

All generation ran on Peter's Framework Desktop (Tailscale `llm`, user `halo`) through stable-diffusion.cpp, commit `bb5af6a`. Every job went through `/home/halo/entertainerllm/deploy/systemd/image-run.sh`, so only one image job ran at a time. The coder service was inactive. No style LoRA was used, and no reference image from the MMO project or from the Dec 31 tests was used. Every prompt was written from scratch on 2027-01-01.

| Role | Files | Settings |
|---|---|---|
| Fronts | diffusion model `anima-aesthetic-v1.1.safetensors`, text encoder `qwen_3_06b_base.safetensors`, VAE `qwen_image_vae.safetensors` | 30 steps, CFG 4.5, euler, 832x1216 |
| Shade pass (reference-image edit, `-r`) | diffusion model `flux3-image-klein-Q8_0.gguf`, text encoder `Qwen3VL-4B-Instruct-Q8_0.gguf`, VAE `flux2-vae.safetensors` | 16 steps, CFG 1, euler, 832x1216, seed = the picked front's seed |
| Contact sheet | ImageMagick 7.1.2-39 (not an AI tool) | labelled montage |

## Seeds and picks

| Character | Seeds run | Picked | Pick reason |
|---|---|---|---|
| Hero (placeholder) | 1101, 1102, 1103, 1104 | **1102** | Cleanest shape. The blade sits on his back, his hands are empty, and he reads clearly adult. |
| Glaive warrior (placeholder) | 2201, 2202, 2203, 2204 | **2201** | Best hourglass silhouette and a clearly adult face, with empty hands. |

Each pick got one Klein shade pass, using the same seed as the pick (hero 1102, glaive 2201).

## Prompts (full text)

### Hero front (Anima)
A young adult man in his late twenties, an athletic swordsman with a jacked V-shaped build, broad shoulders, a wide chest and a narrow waist, about six heads tall, with a mature adult face and a firm jaw. Short dark brown hair swept back, in clear locks. He wears a sleek dark charcoal sci-fi combat suit with fitted armoured panels, a high collar, segmented forearm guards, a utility belt and dark armoured boots. A katana-style blade in a dark sheath is strapped diagonally across his back, with the hilt showing above his shoulder. His accent colour is a small amber stripe on the chest plate. Stylized anime character design for a sharp, clean action game. Clean thin dark outlines. Crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Large expressive eyes with one white highlight, a small nose, a calm mouth. Hair drawn in clear locks. Natural colours with one strong accent colour. Full body, standing, front view, facing the viewer, empty hands relaxed at the sides, plain light grey background, character sheet framing, one character only.

### Glaive warrior front (Anima)
A young adult woman in her late twenties, a warrior with a clear hourglass figure, a narrow waist and full hips, about six heads tall, with a mature adult face. Long black hair tied in a high ponytail with a gold hair ornament, in clear locks. She wears ornate futuristic armour inspired by ancient Chinese armour: layered lacquered plates over the chest and shoulders, a fitted armoured bodysuit underneath that fully covers her torso and legs, plated skirt panels over the hips, and tall armoured boots. The armour is deep crimson with gold trim, and gold is the accent colour. A long futuristic glaive with a curved blade is strapped upright on her back, its shaft rising past her shoulder. Stylized anime character design for a sharp, clean action game. Clean thin dark outlines. Crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Large expressive eyes with one white highlight, a small nose, a calm mouth. Hair drawn in clear locks. Natural colours with one strong accent colour. Full body, standing, front view, facing the viewer, empty hands relaxed at the sides, plain light grey background, character sheet framing, one character only.

### Negative prompt (Anima fronts)
worst quality, low quality, blurry, jpeg artifacts, text, watermark, signature, realistic, photorealistic, painterly, gradients, child, teenager, school uniform, nude, nsfw, extra fingers, missing fingers, deformed hands, extra limbs, cropped, multiple characters

### Hero shade pass (Klein)
Add crisp cel shadows to this image and keep the character, pose, colours, linework and background exactly the same. Add a darker shadow under the chin across the neck. Add a thin darker shadow on the face along the hairline. Add a darker shadow tone on the sides of the hair and behind the head. Add a darker shadow inside the high collar of the combat suit. Add a darker shadow on the combat suit under the chest plate and along the sides of the torso. Add a darker shadow under each arm and on the inner side of each forearm guard. Add a darker shadow in the folds at the elbows. Add a darker shadow on the inner legs of the trousers. Add a darker shadow in the folds at the knees and at the tops of the boots. Add a darker shadow along the sheath of the blade on his back. Keep every shadow a crisp-edged darker tone of the same colour, with no gradients.

### Glaive warrior shade pass (Klein)
Add crisp cel shadows to this image and keep the character, pose, colours, linework and background exactly the same. Add a darker shadow under the chin across the neck. Add a thin darker shadow on the face along the hairline. Add a darker shadow tone on the sides of the hair and behind the head. Add a darker shadow under the shoulder armour plates. Add a darker shadow beneath the chest armour plates. Add a darker shadow under each arm and on the inner side of each arm guard. Add a darker shadow under the plated skirt panels at the hips. Add a darker shadow on the inner legs of the bodysuit. Add a darker shadow in the folds at the knees and at the tops of the boots. Add a darker shadow along the shaft and blade of the glaive. Keep every shadow a crisp-edged darker tone of the same colour, with no gradients.

### Written but not run (dropped by the scope cut)
Brawler: A tall young adult woman in her early thirties, a powerhouse brawler, muscular with broad shoulders and strong arms, and still a clear hourglass figure with a narrow waist and full hips, about six and a half heads tall, with a mature adult face and a confident calm expression. Short spiky copper hair, in clear locks. She wears a fitted dark grey sleeveless combat top with a high neck, dark fitted combat trousers, a wide belt and heavy boots. She wears oversized armoured mechanical gauntlets on both forearms and hands, dark metal with glowing violet power lines, and violet is the accent colour. Stylized anime character design for a sharp, clean action game. Clean thin dark outlines. Crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Large expressive eyes with one white highlight, a small nose, a calm mouth. Hair drawn in clear locks. Natural colours with one strong accent colour. Full body, standing, front view, facing the viewer, empty hands relaxed at the sides, plain light grey background, character sheet framing, one character only.

Archer: An elegant young adult woman in her late twenties, a long-range energy archer with a clear hourglass figure, a narrow waist and full hips, about six heads tall, with a mature adult face and a serene expression. Long straight silver-white hair falling past her waist, in clear locks. She wears a sleek white futuristic bodysuit with a high collar and long sleeves, cyan glowing lines along the seams, white armoured shoulder pieces, a slim belt and white knee-high boots. Cyan is the accent colour. A slim futuristic bow is strapped across her back. Stylized anime character design for a sharp, clean action game. Clean thin dark outlines. Crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Large expressive eyes with one white highlight, a small nose, a calm mouth. Hair drawn in clear locks. Natural colours with one strong accent colour. Full body, standing, front view, facing the viewer, empty hands relaxed at the sides, plain light grey background, character sheet framing, one character only.

## Output paths

Repo: `concept-art/placeholders/2027-01-01/`

- Picks: `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Shaded: `concept-art/placeholders/2027-01-01/shaded/hero_shaded_seed1102.png`, `concept-art/placeholders/2027-01-01/shaded/boss-glaive_shaded_seed2201.png`

## Notes

- The Klein shade pass changed very little. A difference image shows mostly edge shifts, and no clear new cel shadow bands were added.
- Glaive seed 2201 has extra loose blades: one floats beside her head and one sits by her legs. Seeds 2203 and 2204 hold the glaive in hand, so their hands are not empty. Hero seeds 1101 and 1104 have the sheathed blade crossing the front of the body.
- No costume drifted toward colonial dress. Every character reads as an adult. Nothing is explicit, and there are no school elements.

# 2027-01-01: Hero animation mock-up

**PLACEHOLDERS.** Two faceless robot stand-ins and 14 clips in `hero-animation-mockup/`, used to tune movement and hits before Elf's art arrives.

- **AI tool:** Claude Opus 5.6, running as a Cursor cloud agent. It wrote the Python code that defines the meshes, skeleton and every pose, and the browser viewer.
- **Other tools (not AI):** Blender 5.2.6 for building and export, three.js 0.170.0 (MIT) for the viewer.
- **Not used:** image or 3D generators, motion capture, Mixamo, or assets, animations or code from any game.
- **Reference:** written descriptions, public frame data and guides for Sekiro, Metal Gear Rising, Guilty Gear Strive, Tekken 7 and 8, Street Fighter 6 and Melee.

# 2027-01-01: Stand-in humanoid robot concept

**Placeholder.** An original generic humanoid robot stand-in for NPCs, enemies and mannequins in the Asmongold AI Game Jam 2027 entry. The prompts were written from scratch on 2027-01-01 and name no company, product or existing character. No reference images and no LoRA were used.

## Tools and models

Generated locally on Peter's Framework Desktop (user `halo`) with stable-diffusion.cpp, commit `bb5af6a`, launched through `/home/halo/entertainerllm/deploy/systemd/image-run.sh`.

- Diffusion model: `anima-aesthetic-v1.1.safetensors`
- Text encoder: `qwen_3_06b_base.safetensors`
- VAE: `qwen_image_vae.safetensors`
- Settings: 30 steps, CFG 4.5, euler, 832x1216
- Contact sheet: Python with Pillow 13.0.0 on the box (not an AI tool)
- No second-pass image edit was run.

## Seeds and pick

- Seeds: 3101, 3102, 3103, 3104
- Picked: **3101**, for its clean silhouette, readable panel shapes and relatively clear articulated hands.

## Prompt

A sleek, minimalist humanoid robot with adult human proportions, about seven heads tall, and a neutral athletic build. Glossy white shell panels and matte black shell panels cover dark grey mechanical joints. The head is smooth and faceless, shaped like a rounded helmet with swept-back side fins, and has a black visor with a single soft glowing cyan line across it. The torso is clean and segmented, with a white chest plate divided into a few simple sections, black side panels, and a dark grey mechanical midsection connecting to the hips. Articulated hands with five clearly separated fingers, open and empty. Simple plated legs and flat armoured feet. No weapons, no logos, no text, no symbols. Stylized anime character design. Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Full body, front view, standing upright and symmetrical, both arms relaxed and held slightly away from the body, both feet slightly apart. Plain light grey background, character-sheet framing, one character only, entire robot visible from head to feet.

## Negative prompt

worst quality, low quality, blurry, jpeg artifacts, text, watermark, signature, logo, brand, symbol, realistic, photorealistic, painterly, gradients, human face, eyes, mouth, hair, clothing, weapons, extra fingers, missing fingers, fused fingers, deformed hands, extra limbs, cropped, multiple characters, busy background

## Paths

Framework: `/home/halo/Pictures/jam-concepts/robot-standin/2027-01-01/`
- `fronts/robot_seed3101.png`, `fronts/robot_seed3102.png`, `fronts/robot_seed3103.png`, `fronts/robot_seed3104.png`
- Prompts in `prompts/`, generation script `run_robot.sh`, logs in `run_robot.log` and `fronts/*.log`

Box: `/workspace/jam-style-tests/robot-standin-2027-01-01/`
- All four fronts and the other original files: `2027-01-01/`
- Pick: `concept-art/placeholders/2027-01-01/robot-standin/robot_pick_seed3101.png`
- Contact sheet: `robot_contact_sheet.png`

The pick copy and contact sheet were created on the box only.

# AI log: world environment concepts, 2027-01-01

For AI_DISCLOSURE.md. Asmongold AI Game Jam 2027 entry, world/environment concept mockups. All prompts were written fresh on 2027-01-01 and name no company, product, brand, franchise or real person.

## Tool

- **Cloud image tool**: the built-in GenerateImage tool (Grok Bot media generation). Generation ran in the cloud, not on Peter's PCs.
- Settings exposed by the tool: `aspect_ratio: "16:9"`, `reference_image_paths` (two style references), output filename. The tool does **not** expose or return the model name/version, seed, step count, CFG or sampler, so those cannot be recorded. Output size: 1280x720 JPEG.
- Style references (used for rendering style only):
  - `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png` (placeholder hero pick)
  - `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png` (placeholder glaive boss pick)
- Date: 2027-01-01, generated about 08:23-08:24 AM Eastern (07:23-07:24 AM Central).
- Contact sheet: made on the box with Python/Pillow (not an AI tool).

## Framework Desktop

No images were generated on the Framework for this work. A Character Artist turnaround job (sd-cli, Klein) was running there when I checked; I did not touch it and queued nothing. No files were created under `~/Pictures/jam-concepts/world/`. Draft prompts and a runner script were staged only on the box, in `staging/`, and never copied to or run on the Framework.

## Images

### concept-art/world/2027-01-01/01_establishing_wide.jpg (PICK 1; raw: raw/establishing_a.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> A wide establishing shot of a shattered future-tech megacity floating in a hazy rust-red sky. Huge broken buildings and towers, built from brushed stainless steel panels and matte black hexagonal heat tiles, drift apart as separate floating fragments, linked by long glowing cyan high-speed traversal lanes and thin bridges. A tall launch tower with two long horizontal mechanical catcher arms rises in the middle distance. Angular faceted wedge-shaped towers, clean white rectangular solar panels, ornate gold-and-white filigree seams tracing the steel modules, and grimy dark industrial plating on the broken undersides of the fragments. Small sleek driverless self-driving cars glide along the city lanes between the fragments. A pale broken orbital ring arcs across the sky, and derelict building fragments drift far away. Empty and quiet. Wide cinematic composition, the route through the city readable as one bright glowing line. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

### concept-art/world/2027-01-01/02_traversal_lane_pov.jpg (PICK 2; raw: raw/lane_pov_c.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> First-person player's view racing along a glowing traversal lane in a shattered future-tech city. In the middle of the image, close ahead, the bright cyan lane ends abruptly at a broken, jagged edge with a glowing launch lip, and beyond a wide open gap the lane continues on the next floating fragment, clearly visible as the landing. The gap shows deep rust-red haze far below. Broken floating towers of brushed stainless steel and matte black hexagonal heat tiles with ornate gold-and-white filigree seams flank the route. Sleek driverless self-driving cars travel on separate parallel lanes to the left and right, not on the player's lane. Rust-red dusty sky, speed streaks at the edges, strong forward motion. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

### concept-art/world/2027-01-01/03_tunnel_hop.jpg (PICK 3; raw: raw/tunnel_hop_a.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> An underground bored transit tunnel, a huge circular tube lined with glowing rings spaced along its length. The tunnel is broken open in several places, and the player's route hops across gaps between separated tunnel segments, from one broken platform edge to the next, with glowing cyan guide strips marking each landing. Stainless steel tunnel walls, black hexagonal tiles, gold filigree seams, glowing energy conduits. Through the breaches, rust-red dust and floating city fragments are visible outside. The path ahead reads clearly as a sequence of platforms and gaps. Dim underground light lit by the glowing rings. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

### concept-art/world/2027-01-01/04_boss_arena.jpg (PICK 4; raw: raw/boss_arena_a.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> A boss arena inside a shattered future-tech megastructure: a large circular flat fighting platform of brushed stainless steel with a ring of matte black hexagonal heat tiles, floating in open space. Around its rim stand tall broken pillars and ornate gold-and-white filigree arches, with grimy dark industrial plating on the outer walls. Glowing cyan energy conduits trace the floor edge so the arena boundary reads clearly. Behind the arena, a huge launch tower with two long horizontal mechanical catcher arms, broken floating building fragments, and a pale broken orbital ring in a rust-red dusty sky. The centre of the arena is open and empty, clearly lit, ready for a boss fight. Wide shot from a slightly raised camera. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

### concept-art/world/2027-01-01/05_printer_hub.jpg (PICK 5; raw: raw/printer_hub_a.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> Interior of a 3D-printer hub, the player's safe base inside a shattered future-tech megastructure. A large central fabrication printer: a tall gantry frame with mechanical arms over a round printing platform, glowing cyan print light. Around it, clean white rectangular power and solar storage cabinets, brushed stainless steel walls with ornate gold-and-white filigree seams, matte black hexagonal panels, and grimy industrial floor plating. Weapon and gear racks along the walls, a glowing cyan route line on the floor leading to a large exit doorway that opens onto the rust-red sky and floating city fragments outside. Warm, readable interior lighting with the printer as the bright focal point. Wide interior shot. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

### alternates/alt_traversal_lane_a_road.jpg (ALTERNATE; raw: raw/lane_pov_a.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> Player's-eye view racing at high speed along a glowing traversal lane through a shattered future-tech city. The lane is a long straight strip of bright cyan light rushing toward a clear vanishing point, bordered by low steel rails. On both sides, broken floating buildings of brushed stainless steel and matte black hexagonal heat tiles, with ornate gold-and-white filigree seams and angular faceted walls. Sleek driverless self-driving cars travel in parallel lanes beside the route. Ahead, the lane leaps across a gap between two floating building fragments. Subtle speed streaks, rust-red dusty sky above, strong sense of forward motion. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

### alternates/alt_traversal_lane_b_elevated.jpg (ALTERNATE; raw: raw/lane_pov_b.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> Third-person player's view from behind and slightly above, racing at high speed along an elevated glowing traversal lane high above a shattered future-tech city. A small sleek driverless hover-car shape is not needed; the lane itself is the subject. The lane is a narrow bright cyan ribbon of light on brushed stainless steel, with glowing edge rails, rushing toward a clear vanishing point. It runs between floating broken towers of brushed stainless steel and matte black hexagonal heat tiles with ornate gold-and-white filigree seams. Ahead, the lane ends at a broken edge and jumps across a wide open gap to the next floating fragment, where the glowing lane continues. Below the gap, deep haze and drifting debris. Sleek driverless self-driving cars travel on parallel lanes to the sides. Rust-red dusty sky, subtle speed streaks, strong sense of forward motion and height. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

### alternates/alt_skybox_horizon.jpg (ALTERNATE; raw: raw/skybox_a.jpg)

- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720, with the two style references above
- Model / seed / steps / CFG: not exposed by the tool
- Date: 2027-01-01
- Prompt:

> A skybox and horizon study for a shattered future-tech world. A vast hazy rust-red sky with a pale dusty sun low on the horizon. Across the upper sky, a huge broken orbital ring, partly shattered into drifting segments. On the horizon, the dark silhouette of an enormous shattered megastructure: broken towers, a tall launch tower with two long horizontal mechanical catcher arms, and floating fragments of brushed stainless steel and black hexagonal tiles with faint gold filigree glints. Far below, a flat dusty rust-red plain. Simple, clean, low-detail distant shapes suitable as a painted skybox backdrop, with clear depth layers: foreground haze, mid silhouette, sky. Match the rendering style of the reference character sheets exactly: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean shapes, no painterly texture. Use the references for art style only; do not draw any characters or people. Strong readable silhouettes, clear lighting with a bright path against darker surroundings, desolate future-tech mood. No text, no letters, no logos, no user interface.

## Notes

- Modular kit sheet: not generated (brief update prioritised 3-5 strong picks; the three required shots plus boss arena and hub make five).
- Nothing was committed to the repository.

## Added 2027-01-01: combat and movement placeholder SFX set

20 original procedural sounds in `audio/sfx/2027-01-01/`: four variations each of katana hit, parry clang, katana whiff, running footstep and sprint whoosh. No third-party samples, recordings or voices were used.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | `make_sfx_2027-01-01.py`, the 20 placeholder SFX and README.md in `audio/sfx/2027-01-01/` | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Filtering, STFT synthesis and spectral verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit mono WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6 | Verified file formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |
| Matplotlib | 3.11.2 | Waveform plot used only for checking; not in the game | 2027-01-01 (ET) | [PSF-based](https://matplotlib.org/stable/project/license.html) |
