# AI disclosure

Entries will be logged from Jan 1, 2027 onward.

## License flags

These licenses restrict the model, the outputs, or both. They matter because the jam prize involves money.

- **FLAG: Anima `anima-aesthetic-v1.1` is non-commercial for the model weights.** CircleStone Labs Non-Commercial License. The license and the model card say generated images (Outputs) may be used commercially, including as concept art or assets for a paid game. Hosting, selling, or embedding the model itself needs a separate commercial license. Anima is also a Derivative Model of NVIDIA Cosmos-Predict2-2B-Text2Image, so the NVIDIA Open Model License applies to the model. NVIDIA does not claim ownership of outputs.
- **FLAG: FLUX 3 Image Klein restricts commercial use of outputs.** FLUX Kommunity License v1.0. Non-commercial use is allowed. Commercial use of Outputs is allowed only for a Qualifying User (you and your affiliates together under US$5,000,000 gross annualized revenue), and only if Content Filters are used or each Output is reviewed before distribution, with AI disclosures where the law requires them. Outputs may not be used to improve another model that performs a similar function. Other commercial use needs a license from Black Forest Labs.
- **FLAG: Grok Bot / xAI image and writing outputs need a terms check before commercial use.** The linked terms say the user retains or owns Output, and they also say that when using Output you are required to obtain permission and attribute generation to the Service. An unrestricted commercial-use grant is not stated in plain language.

## Model licenses

Looked up on 2027-01-01 from the publishers' model cards and license files. If a license could not be confirmed, the row says so.

| Component | Source | License | License URL | Outputs commercial use |
|---|---|---|---|---|
| Anima `anima-aesthetic-v1.1.safetensors` | [circlestone-labs/Anima](https://huggingface.co/circlestone-labs/Anima) | CircleStone Labs Non-Commercial License (current file is v1.2). Model use is non-commercial. | [LICENSE.md](https://huggingface.co/circlestone-labs/Anima/blob/main/LICENSE.md) | Yes, for Outputs. The model card says generated images may be used commercially, including as game concept art or assets. **FLAG: the model itself is non-commercial.** |
| NVIDIA Cosmos-Predict2-2B-Text2Image (Anima base) | [nvidia/Cosmos-Predict2-2B-Text2Image](https://huggingface.co/nvidia/Cosmos-Predict2-2B-Text2Image) | NVIDIA Open Model License | [NVIDIA Open Model License](https://www.nvidia.com/en-us/agreements/enterprise-software/nvidia-open-model-license/) | NVIDIA does not claim ownership of outputs. The Anima card says this NVIDIA license applies to Anima as a Derivative Model. |
| Text encoder `qwen_3_06b_base.safetensors` | Hosted in the Anima repo; upstream [Qwen/Qwen3-0.6B-Base](https://huggingface.co/Qwen/Qwen3-0.6B-Base) | Apache License 2.0 | [Qwen3-0.6B-Base LICENSE](https://huggingface.co/Qwen/Qwen3-0.6B-Base/blob/main/LICENSE) | Apache 2.0 allows commercial use of the encoder. Image outputs from the Anima pipeline still follow the Anima Output terms above. |
| VAE `qwen_image_vae.safetensors` | Anima card identifies this as the Qwen-Image VAE. Upstream [Qwen/Qwen-Image](https://huggingface.co/Qwen/Qwen-Image); single-file copy [Comfy-Org/Qwen-Image](https://huggingface.co/Comfy-Org/Qwen-Image) | Apache License 2.0 | [Qwen-Image LICENSE](https://huggingface.co/Qwen/Qwen-Image/blob/main/LICENSE) | Apache 2.0 allows commercial use. |
| Diffusion model `flux3-image-klein-Q8_0.gguf` | Quantized from [black-forest-labs/flux-3-image-klein](https://huggingface.co/black-forest-labs/flux-3-image-klein). Matching filename published at [leejet/flux-3-image-klein-GGUF](https://huggingface.co/leejet/flux-3-image-klein-GGUF) | FLUX Kommunity License v1.0. Quantized copies follow the original model license. | [FLUX 3 Image Klein LICENSE.md](https://huggingface.co/black-forest-labs/flux-3-image-klein/blob/main/LICENSE.md) | **FLAG: restricted.** Commercial use of Outputs only for a Qualifying User under US$5M revenue, with filtering or review. |
| Text encoder `Qwen3VL-4B-Instruct-Q8_0.gguf` | [Qwen/Qwen3-VL-4B-Instruct-GGUF](https://huggingface.co/Qwen/Qwen3-VL-4B-Instruct-GGUF), base [Qwen/Qwen3-VL-4B-Instruct](https://huggingface.co/Qwen/Qwen3-VL-4B-Instruct). The FLUX 3 Image Klein card also names Qwen3-VL-4B-Instruct as its text encoder and says it is Apache-2.0. | Apache License 2.0 | Hugging Face license tag `apache-2.0` on both repos; [Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0) | Apache 2.0 allows commercial use of the encoder. Shade-pass images still follow the FLUX Kommunity License Output terms. |
| VAE `flux2-vae.safetensors` | FLUX.2 autoencoder. Black Forest Labs: [flux2 README](https://github.com/black-forest-labs/flux2) and [FLUX.2-dev `ae.safetensors`](https://huggingface.co/black-forest-labs/FLUX.2-dev/blob/main/ae.safetensors) | Apache License 2.0. BFL states the autoencoder is released under Apache 2.0, separately from the FLUX.2 [dev] Non-Commercial License. | [Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0) as cited by the flux2 README | Apache 2.0 allows commercial use of the autoencoder. Shade-pass images still follow the FLUX Kommunity License Output terms. |
| stable-diffusion.cpp, commit `bb5af6a` | [leejet/stable-diffusion.cpp](https://github.com/leejet/stable-diffusion.cpp) | MIT License | [LICENSE](https://github.com/leejet/stable-diffusion.cpp/blob/master/LICENSE) | Inference software. Image rights follow the model licenses above. |

Unselected seeds, contact sheets, dropped-archetype prompt files, world-concept raw files, world-concept alternates, and staging prompts are kept outside the repository.

# 2027-01-01: Character style tests

**PLACEHOLDERS.** These are quick placeholder style-test concepts for the Asmongold AI Game Jam 2027 entry. They are not final designs. Peter's partner owns the final boss designs.

Scope after Peter's cut: two placeholder characters only.
1. **Hero (placeholder):** a young adult male swordsman. Peter did not specify the hero's gender, so making the hero male is an assumption.
2. **Glaive warrior boss archetype (placeholder):** an adult woman in futuristic armour inspired by ancient Chinese armour.

The brawler and energy-archer boss archetypes were dropped before any image of them was generated. Their prompt files were never run and are kept outside the repository. The prompt text is recorded below.

## Tools and models

All generation ran locally through stable-diffusion.cpp, commit `bb5af6a`. Only one image job ran at a time. No style LoRA was used, and no reference image from the MMO project or from the Dec 31 tests was used. Every prompt was written from scratch on 2027-01-01. Licenses for the models, text encoders, and VAEs are in the model-license table above.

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

Each pick got one Klein shade pass, using the same seed as the pick (hero 1102, glaive 2201). Unselected seeds (hero 1101, 1103, 1104; glaive 2202, 2203, 2204) and the ImageMagick contact sheet are kept outside the repository.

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
- **Output terms:**
  - Cursor Terms of Service, last updated September 3, 2026: the user retains rights in Inputs, and Anysphere assigns to the user all of its right, title, and interest, if any, in Suggestions. [https://cursor.com/terms-of-service](https://cursor.com/terms-of-service). The terms do not add a separate commercial-use ban on Suggestions. Which Cursor agreement applied to this cloud-agent run (standard Terms or an MSA) is needs check.
  - Anthropic Consumer Terms of Service, effective Oct 8, 2025: as between the user and Anthropic, the user retains rights in Inputs, and Anthropic assigns to the user all of its right, title, and interest, if any, in Outputs. [https://www.anthropic.com/legal/consumer-terms](https://www.anthropic.com/legal/consumer-terms). Anthropic Commercial Terms, effective Jun 17, 2025, say the customer owns Outputs and Anthropic assigns any rights it has in Outputs: [https://www.anthropic.com/legal/commercial-terms](https://www.anthropic.com/legal/commercial-terms). Which Anthropic agreement applied to this Cursor cloud-agent run is needs check.
  - Blender 5.2.6: the Blender manual says the GPL applies to the Blender application and not the artwork created with it. [https://docs.blender.org/manual/en/latest/getting_started/about/license.html](https://docs.blender.org/manual/en/latest/getting_started/about/license.html). The blender.org license page states that artwork created with Blender is the user's sole property and may be used commercially: [https://www.blender.org/about/license/](https://www.blender.org/about/license/).
  - Commercial use of the exported FBX, GLB, and `.blend` files is allowed under the Blender artwork statement above. Cursor and Anthropic output ownership is recorded above; the exact account agreement for this run is needs check.

# 2027-01-01: Stand-in humanoid robot concept

**Placeholder.** An original generic humanoid robot stand-in for NPCs, enemies and mannequins in the Asmongold AI Game Jam 2027 entry. The prompts were written from scratch on 2027-01-01 and name no company, product or existing character. No reference images and no LoRA were used.

## Tools and models

Generated locally with stable-diffusion.cpp, commit `bb5af6a`.

- Diffusion model: `anima-aesthetic-v1.1.safetensors`
- Text encoder: `qwen_3_06b_base.safetensors`
- VAE: `qwen_image_vae.safetensors`
- Settings: 30 steps, CFG 4.5, euler, 832x1216
- Contact sheet: Python with Pillow 13.0.0 (not an AI tool)
- No second-pass image edit was run.
- Licenses: see the model-license table above. **FLAG: Anima weights are non-commercial; Anima Outputs may be used commercially.**

## Seeds and pick

- Seeds: 3101, 3102, 3103, 3104
- Picked: **3101**, for its clean silhouette, readable panel shapes and relatively clear articulated hands.
- Unselected seeds 3102, 3103 and 3104, the contact sheet, and the unused prompt files are kept outside the repository.

## Prompt

A sleek, minimalist humanoid robot with adult human proportions, about seven heads tall, and a neutral athletic build. Glossy white shell panels and matte black shell panels cover dark grey mechanical joints. The head is smooth and faceless, shaped like a rounded helmet with swept-back side fins, and has a black visor with a single soft glowing cyan line across it. The torso is clean and segmented, with a white chest plate divided into a few simple sections, black side panels, and a dark grey mechanical midsection connecting to the hips. Articulated hands with five clearly separated fingers, open and empty. Simple plated legs and flat armoured feet. No weapons, no logos, no text, no symbols. Stylized anime character design. Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Full body, front view, standing upright and symmetrical, both arms relaxed and held slightly away from the body, both feet slightly apart. Plain light grey background, character-sheet framing, one character only, entire robot visible from head to feet.

## Negative prompt

worst quality, low quality, blurry, jpeg artifacts, text, watermark, signature, logo, brand, symbol, realistic, photorealistic, painterly, gradients, human face, eyes, mouth, hair, clothing, weapons, extra fingers, missing fingers, fused fingers, deformed hands, extra limbs, cropped, multiple characters, busy background

## Paths

Repo pick: `concept-art/placeholders/2027-01-01/robot-standin/robot_pick_seed3101.png`

The other three fronts, the prompt files, the generation script, the logs, and the contact sheet are kept outside the repository.

# AI log: world environment concepts, 2027-01-01

Asmongold AI Game Jam 2027 entry, world/environment concept mockups. All prompts were written fresh on 2027-01-01 and name no company, product, brand, franchise or real person.

## Tool

- **Cloud image tool**: Grok Bot's built-in image generation (GenerateImage). Date: 2027-01-01. Generation ran in the cloud.
- The tool does **not** expose the model name, seed or settings such as step count, CFG or sampler, so those cannot be recorded. Settings the tool did expose: `aspect_ratio: "16:9"`, `reference_image_paths` (two style references), output filename. Output size: 1280x720 JPEG.
- Terms: [xAI Terms of Service](https://x.ai/legal/terms-of-service). The live consumer terms page, last updated October 27, 2026, identifies the operator as SpaceX Super Intelligence LLC. As between the user and the operator, the user retains ownership rights to User Content, including Output. The same section says that when using Output, permission and attribution are required, as detailed in the Brand Guidelines. **FLAG: commercial use of these images needs check** against those terms before the jam submission. Cursor's Grok Bot Terms ([https://cursor.com/terms/grok-bot](https://cursor.com/terms/grok-bot), last updated October 31, 2026) supplement the Cursor agreement and do not themselves state image-output ownership.
- Style references (used for rendering style only):
  - `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png` (placeholder hero pick)
  - `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png` (placeholder glaive boss pick)
- Date: 2027-01-01, generated about 08:23-08:24 AM Eastern (07:23-07:24 AM Central).
- Contact sheet: made with Python/Pillow (not an AI tool). The contact sheet is kept outside the repository.

## Local generation

No images for this work were generated with the local stable-diffusion.cpp setup. Draft prompts and a runner script were kept outside the repository and were not used for the committed picks.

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
- The five selected world images are in `concept-art/world/2027-01-01/`. The raw files named beside each image, the three alternates, the contact sheet, and the staging prompts are kept outside the repository.

## Added 2027-01-01: combat and movement placeholder SFX set

20 original procedural sounds in `audio/sfx/2027-01-01/`: four variations each of katana hit, parry clang, katana whiff, running footstep and sprint whoosh. No third-party samples, recordings or voices were used.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | `make_sfx_2027-01-01.py`, the 20 placeholder SFX and README.md in `audio/sfx/2027-01-01/` | 2027-01-01 (ET) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). User retains ownership of Output; permission and attribution language applies when using Output. Commercial use needs check. |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Filtering, STFT synthesis and spectral verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit mono WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6 | Verified file formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |
| Matplotlib | 3.11.2 | Waveform plot used only for checking; not in the game | 2027-01-01 (ET) | [PSF-based](https://matplotlib.org/stable/project/license.html) |

# 2027-01-01: Design documents

`docs/GDD.md` asks for these entries when the doc is committed. Dates below are the dates already written in `docs/GDD.md` and `docs/overview.md`.

| File | Tool | What it produced | Date | Terms |
|---|---|---|---|---|
| `docs/GDD.md` | Grok Bot (Jam Game & Boss Designer) | GDD v0.1 first draft, based on the repo, Peter's pre-kickoff team plan and pre-kickoff planning notes | Jan 1, 2027 (America/Detroit) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |
| `docs/GDD.md` | Grok Bot (Jam Game & Boss Designer) | GDD v0.2 revision: Unity URP implementation, modular boss structure drawing bosses from the seven unpicked girls, and deathblow-only boss kills | Jan 1, 2027 (America/Detroit) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |
| `docs/GDD.md` | Grok Bot (Jam Game & Boss Designer) | GDD v0.3 revision: seeded random boss selection, seed display and debug override, data-driven final-boss banter and portraits, and updated QA plan | Jan 1, 2027 (America/Detroit) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |
| `docs/overview.md` | Grok Bot (Jam Game & Boss Designer and the coordinator) | Game overview for the current design (GDD v0.3). The file's own note says "Written with Grok Bot, Jan 1, 2027." | Jan 1, 2027 | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |

# Coding and writing agents

These tools were used on the repository. Add a dated row whenever one of them next touches the repo.

| Tool | Use | Dates | Terms |
|---|---|---|---|
| Grok Build cloud agents | Committing assets and docs on this repository | From 2027-01-01 | needs check |
| Cursor | Cloud agents and repository work, including the hero animation mock-up | 2027-01-01 | [Cursor Terms of Service](https://cursor.com/terms-of-service), last updated September 3, 2026. Suggestions assigned to the user, if Anysphere has any rights. Which agreement applied is needs check. |
| Claude Code | Repository work. The hero animation mock-up records Claude Opus 5.6 running as a Cursor cloud agent. | 2027-01-01 | Anthropic output ownership is recorded in the animation mock-up section. Which Anthropic agreement applied is needs check. |

Add a dated row for each later use of Grok Build, Cursor, Claude Code, or any other coding or writing agent.

## Added 2027-01-01: Sector 1 and Duelist music direction
- Grok Bot (AI), version not shown: wrote `docs/audio/sector1-duelist-music-direction.md` on Jan 1, 2027 (ET). Planning document only; no music generated and no licensed assets used. Suno prompts in it are drafts.

## Added 2027-01-01: combat, traversal, pickup and UI placeholder SFX set 2

27 original procedural sounds in audio/sfx/2027-01-01-set2/. No third-party samples or recordings were used. No real or synthesized voices were used.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set2.py, 27 placeholder SFX and README.md in audio/sfx/2027-01-01-set2/ | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Filtering, synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit mono WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6 | Verified file formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |
