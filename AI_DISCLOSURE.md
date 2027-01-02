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

**PLACEHOLDERS.** These are quick placeholder style-test concepts for the Asmongold AI Game Jam 2027 entry. They are not final designs. REX MODE's partner owns the final boss designs.

Scope after REX MODE's cut: two placeholder characters only.
1. **Hero (placeholder):** a young adult male swordsman. REX MODE did not specify the hero's gender, so making the hero male is an assumption.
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

**PLACEHOLDERS.** Two faceless robot stand-ins and 35 clips in `hero-animation-mockup/`, used to tune movement, hits and combat before Elf's art arrives.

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

20 original procedural sounds in `Assets/_Game/Audio/sfx/2027-01-01/`: four variations each of katana hit, parry clang, katana whiff, running footstep and sprint whoosh. No third-party samples, recordings or voices were used.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | `make_sfx_2027-01-01.py`, the 20 placeholder SFX and README.md in `Assets/_Game/Audio/sfx/2027-01-01/` | 2027-01-01 (ET) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). User retains ownership of Output; permission and attribution language applies when using Output. Commercial use needs check. |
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
| `docs/GDD.md` | Grok Bot (Jam Game & Boss Designer) | GDD v0.1 first draft, based on the repo, REX MODE's pre-kickoff team plan and pre-kickoff planning notes | Jan 1, 2027 (America/Detroit) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |
| `docs/GDD.md` | Grok Bot (Jam Game & Boss Designer) | GDD v0.2 revision: Unity URP implementation, modular boss structure drawing bosses from the seven unpicked girls, and deathblow-only boss kills | Jan 1, 2027 (America/Detroit) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |
| `docs/GDD.md` | Grok Bot (Jam Game & Boss Designer) | GDD v0.3 revision: seeded random boss selection, seed display and debug override, data-driven final-boss banter and portraits, and updated QA plan | Jan 1, 2027 (America/Detroit) | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |
| `docs/overview.md` | Grok Bot (Jam Game & Boss Designer and the coordinator) | Game overview for the current design (GDD v0.3). The file's own note says "Written with Grok Bot, Jan 1, 2027." | Jan 1, 2027 | [xAI Terms of Service](https://x.ai/legal/terms-of-service). Commercial use needs check. |

The two boss specs `docs/design/boss-sector2-rhea.md` and `docs/design/boss-sector3-astra.md`, and GDD v0.5.6, were written with Grok Bot (the Jam Designer bot) on 2027-01-01.

GDD v0.5.8 and Sector 3 greybox spec, 2027-01-01, written with Grok Bot (Jam Game & Boss Designer).

GDD v0.5.9 (Rhea off-beat timing, protagonist salvage loop, Sector 1 180 BPM), 2027-01-01, written with Grok Bot (Jam Game & Boss Designer).

GDD v0.6.0 (astral hand, gear-tear, plug-suit stripped state), 2027-01-01, written with Grok Bot (Jam Game & Boss Designer).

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

27 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set2/. No third-party samples or recordings were used. No real or synthesized voices were used.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set2.py, 27 placeholder SFX and README.md in Assets/_Game/Audio/sfx/2027-01-01-set2/ | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Filtering, synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit mono WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6 | Verified file formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

# AI log: Sector 1 Skybridge Causeway modular kit concept set, 2027-01-01

For AI_DISCLOSURE.md. Asmongold AI Game Jam 2027 entry. Prompts were written fresh on 2027-01-01 and name no company, product, brand, vehicle model, franchise or real person.

## Generation tool

- **Cloud image tool**: the built-in GenerateImage tool (Grok Bot media generation). All images were generated in the cloud. Nothing was run on REX MODE's PCs.
- Settings exposed by the tool: `aspect_ratio: "16:9"`, `reference_image_paths`, output filename. The tool does not expose or return the model name/version, seed, steps, CFG or sampler. Output: 1280x720 JPEG.
- Style references: placeholder hero pick `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png` and placeholder glaive boss pick `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png` (style only). The two vehicle redraws also used the original pick image as the first reference.
- Date: 2027-01-01, about 08:26-08:27 AM Eastern (07:26-07:27 AM Central).

## Made by script, not AI (on the box, Python + Pillow)

- `make_overlays.py`: adds the title bar and the piece-name / intended-dimension labels to both kit sheets (`concept-art/world/2027-01-01/sector1-skybridge/kit_sheet_A_lanes.png`, `concept-art/world/2027-01-01/sector1-skybridge/kit_sheet_B_structures_props.png`). No generated text is used.
- `concept-art/world/2027-01-01/sector1-skybridge/palette_card.png`: all swatches, hex labels, group headings and notes are drawn by `make_overlays.py`. Swatch pixels were checked to equal the printed hex values. Only the small lighting mood thumbnail on the card is AI-generated.
- `concept-art/world/2027-01-01/sector1-skybridge/contact_sheet.png`: labelled montage by script.

## Design sources

- `docs/GDD.md` and `docs/overview.md` on `claude-mode` (commit 69f3b9c): Sector 1 "Skybridge Causeway" beats are enter the causeway, leap across floating buildings and wall-run with an optional scrap detour, cross a city traffic lane and fight squads, drop into an underground tunnel and hop to the printer checkpoint before the boss gate, then fight the Sector 1 Duelist. Traversal uses dashes, air dashes, wall-runs and grind rails (rails marked with glowing strips).
- No Sector 1 greybox spec exists on `claude-mode` (`docs/` holds only GDD.md, branch-guideline.md, overview.md and team-plan.md). The kit therefore uses a **2 m module / 4 m lane width** metric grid. The dimensions on the labels are intended sizes for the modeler, not from a spec.

## Vehicle check (earlier world picks)

- Pick 02 (`concept-art/world/2027-01-01/02_traversal_lane_pov.jpg`): the cars are white fastback sedans with black glass roofs and slim tail lights. They clearly read as a real production EV sedan design. Redrawn with original hovering pods as `concept-art/world/2027-01-01/02_traversal_lane_pov.jpg`.
- Pick 01 (`concept-art/world/2027-01-01/01_establishing_wide.jpg`): the cars are tiny, but the nearest one is a white rounded sedan with a dark roof, the same generic shape. It does not clearly read as a specific model at that size, but it is not an original design either. Redrawn as well, as `concept-art/world/2027-01-01/01_establishing_wide.jpg`.
- The committed pick files were not changed.

## Images

### concept-art/world/2027-01-01/sector1-skybridge/kit_sheet_A_lanes.png

- PICK. Kit sheet A (generated raw/kit_a_v2.jpg, labels overlaid by script)
- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720. Model, seed, steps and CFG are not exposed by the tool.
- References: `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Date: 2027-01-01
- Prompt:

> A modular environment kit concept sheet for a game level, on a plain flat neutral light grey background. Six separate modular kit pieces, evenly spaced in two rows of three, each drawn from the same orthographic-like three-quarter elevated view, with clear gaps between pieces and nothing overlapping. Clean low-poly-friendly shapes with simple readable silhouettes. Top row: (1) a straight skybridge lane segment, a flat rectangular deck with low side rails; (2) a curved skybridge lane segment bending 90 degrees; (3) a jump ramp lane segment: the deck starts flat and rises steadily upward toward the far end, ending in a raised angled launch lip, like a ski jump, clearly higher at one end. Bottom row: (4) a broken-edge lane piece whose far end is snapped off into a jagged broken edge; (5) a broken-edge lane piece with a collapsed side and exposed underside; (6) a short straight lane segment with low side rails. All lane pieces are brushed stainless steel decks with a glowing cyan emissive strip down the centre, matte black hexagonal heat-tile borders, thin ornate gold trim lines along the edges, and grimy dark industrial plating on the undersides. Match the rendering style of the reference character sheets: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, no painterly texture. Use the references for art style only; do not draw characters or people. Even neutral studio lighting, soft contact shadow under each piece. No text, no labels, no numbers, no logos, no vehicles.

### concept-art/world/2027-01-01/sector1-skybridge/kit_sheet_B_structures_props.png

- PICK. Kit sheet B (generated raw/kit_b.jpg, labels overlaid by script)
- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720. Model, seed, steps and CFG are not exposed by the tool.
- References: `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Date: 2027-01-01
- Prompt:

> A modular environment kit concept sheet for a game level, on a plain flat neutral light grey background. Show separate modular kit pieces, evenly spaced, each drawn from the same orthographic-like three-quarter elevated view, with clear gaps between pieces and nothing overlapping. Clean low-poly-friendly shapes with simple readable silhouettes. Pieces: (1) a floating building chunk: a broken wedge-shaped tower fragment of brushed stainless steel with matte black hexagonal heat-tile faces, gold filigree seams, a flat walkable rooftop, and a jagged rocky-industrial underside; (2) a tall vertical wall-run panel: a flat rectangular wall slab with a smooth stainless face, black hex tiles and a thin glowing cyan guide line along it; (3) a grind rail: a long thin steel rail on short posts with a glowing cyan strip along its top; (4) a low traffic barrier block, angular and faceted; (5) a taller barricade barrier with gold trim; (6) a cluster of debris props: broken steel plates, a chunk of black hexagonal tiles, a snapped gold-trimmed beam, and small rubble. Match the rendering style of the reference character sheets: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, no painterly texture. Use the references for art style only; do not draw characters or people. Even neutral studio lighting, soft contact shadow under each piece. No text, no labels, no numbers, no logos, no vehicles.

### concept-art/world/2027-01-01/sector1-skybridge/boss_gate_sector1.jpg

- PICK. Sector 1 boss gate (raw/boss_gate.jpg)
- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720. Model, seed, steps and CFG are not exposed by the tool.
- References: `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Date: 2027-01-01
- Prompt:

> The Sector 1 boss gate of a shattered future-tech megastructure, seen from the player's approach on a glowing cyan skybridge lane. A monumental gate stands at the end of the lane: two tall angular pylons of brushed stainless steel with matte black hexagonal heat-tile panels and ornate gold-and-white filigree seams, joined by a heavy faceted arch. The gate doors are closed, dark industrial plating with a vertical seam, framed by a glowing crimson-red energy seal that reads as a locked boss entrance. In front of the gate, to one side, a small 3D-printer checkpoint alcove glows soft cyan. Behind the gate, a wide open circular arena is glimpsed, and a tall launch tower with two long horizontal mechanical catcher arms rises in the rust-red dusty sky, with floating broken building fragments drifting nearby. Strong readable silhouette, the gate centred and clearly the focal point, baked-lighting friendly simple shapes. Stylized 3D anime game environment concept art, matching the rendering style of the reference character sheets: clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, no painterly texture. Use the references for art style only; do not draw characters or people. No text, no letters, no logos, no user interface, no vehicles.

### concept-art/world/2027-01-01/sector1-skybridge/lighting_mood_thumbnail.jpg

- Lighting mood thumbnail used on the palette card (raw/lighting_mood.jpg)
- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720. Model, seed, steps and CFG are not exposed by the tool.
- References: `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Date: 2027-01-01
- Prompt:

> A lighting mood study for a shattered future-tech skybridge level. A glowing cyan skybridge lane runs from the foreground toward a floating broken building chunk, with a grind rail beside it and a tall wall-run panel. Warm rust-red dusty sky with a low pale sun as the key light from the upper left, casting crisp warm-lit faces and cool shadowed faces on brushed stainless steel and matte black hexagonal heat tiles with gold trim. Cool dim fill light in the shadows, a pale rim light outlining the silhouettes against the sky, cyan emissive glow from the lane. Simple readable shapes, clear separation of light and shadow. Stylized 3D anime game environment concept art, matching the rendering style of the reference character sheets: clean thin dark outlines, crisp two-tone cel shading, flat colours, no painterly texture. Use the references for art style only; do not draw characters or people. No text, no labels, no logos, no vehicles.

### concept-art/world/2027-01-01/01_establishing_wide.jpg

- Vehicle-check redraw of pick 01 (raw/veh_01.jpg)
- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720. Model, seed, steps and CFG are not exposed by the tool.
- References: `concept-art/world/2027-01-01/01_establishing_wide.jpg`, `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Date: 2027-01-01
- Prompt:

> Redraw this scene. Keep the composition, camera, buildings, lanes, colours, lighting and art style of the first reference image exactly the same; only replace the vehicles. The self-driving vehicles are clearly original invented designs, not any real-world car: small hovering pod capsules, rounded egg-shaped shells with a single dark wraparound visor band and a glowing cyan ring underneath instead of wheels, plus a few asymmetric faceted wedge-shaped pods with flat angled panels. No wheels, no familiar sedan or coupe shapes. Keep it stylized 3D anime game art with clean thin dark outlines and crisp two-tone cel shading. No text, no logos.

### concept-art/world/2027-01-01/02_traversal_lane_pov.jpg

- Vehicle-check redraw of pick 02 (raw/veh_02.jpg)
- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720. Model, seed, steps and CFG are not exposed by the tool.
- References: `concept-art/world/2027-01-01/02_traversal_lane_pov.jpg`, `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Date: 2027-01-01
- Prompt:

> Redraw this scene. Keep the composition, camera, buildings, lanes, colours, lighting and art style of the first reference image exactly the same; only replace the vehicles. The self-driving vehicles are clearly original invented designs, not any real-world car: small hovering pod capsules, rounded egg-shaped shells with a single dark wraparound visor band and a glowing cyan ring underneath instead of wheels, plus a few asymmetric faceted wedge-shaped pods with flat angled panels. No wheels, no familiar sedan or coupe shapes. Keep it stylized 3D anime game art with clean thin dark outlines and crisp two-tone cel shading. No text, no logos.

### raw/kit_a.jpg

- DISCARDED first lane sheet: the ramp came out as a dip/valley, not a rising jump ramp
- Tool: built-in cloud GenerateImage, aspect 16:9, 1280x720. Model, seed, steps and CFG are not exposed by the tool.
- References: `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`, `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Date: 2027-01-01
- Prompt:

> A modular environment kit concept sheet for a game level, on a plain flat neutral light grey background. Show six separate modular kit pieces, evenly spaced in two rows of three, each drawn from the same orthographic-like three-quarter elevated view, with a small gap between pieces and nothing overlapping. Each piece is a clean low-poly-friendly shape with simple readable silhouette. Pieces: (1) a straight skybridge lane segment, a flat rectangular deck; (2) a curved skybridge lane segment bending 90 degrees; (3) a ramp lane segment rising to a jump lip; (4) a broken-edge lane piece whose far end is snapped off into a jagged broken edge; (5) another broken-edge lane piece with a collapsed side and exposed underside; (6) a short straight lane segment with low side rails. All lane pieces are brushed stainless steel decks with a glowing cyan emissive strip down the centre, matte black hexagonal heat-tile borders, thin ornate gold trim lines along the edges, and grimy dark industrial plating on the undersides. Match the rendering style of the reference character sheets: stylized 3D anime game art, clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, no painterly texture. Use the references for art style only; do not draw characters or people. Even neutral studio lighting, soft contact shadow under each piece. No text, no labels, no numbers, no logos, no vehicles.

## Notes

- Nothing was committed to the repository.
- `raw/` holds the unlabelled generated outputs, including the discarded first lane sheet.

- 2027-01-01: Picks 01 and 02 were replaced with redrawn versions using original vehicle designs, made with the same cloud image tool.

## 2027-01-01: Feminine robot placeholder concepts

Placeholder concepts for three original feminine robot enemies. Six images were generated, two variations per design.

### Tool and settings

- Tool: Grok Bot built-in image generation, GenerateImage
- Aspect ratio: 9:16
- Output: JPEG, 720x1280. The original generated files are saved unchanged.
- Two variations per design used slightly different prompts, recorded below.
- The tool did not expose or return seed or model-version information.
- Contact sheet: ImageMagick 7.1.1.43 (not an AI tool), using `make_contact_sheet.sh`. No AI editing was done after generation.
- No licensed external assets were used.

### Reference images

Both were passed to every generation:

1. `concept-art/placeholders/2027-01-01/robot-standin/robot_pick_seed3101.png` (shared robot design language)
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png` (line and cel style)

### Picks

- **combat-android**: variation 1, from `attempts/combat-android_v1.jpg`, saved as `concept-art/placeholders/2027-01-01/robot-girls/combat-android_pick_v1.jpg`. Straight front view, clean symmetrical silhouette, and clearly separated fingers. V2 turns slightly away from a straight front view.
- **assault-robot**: variation 2, from `attempts/assault-robot_v2.jpg`, saved as `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_pick_v2.jpg`. Straight front view, symmetrical armoured silhouette, and clearly readable open hands. V1 is turned slightly toward a three-quarter view and has busier armour.
- **infiltrator**: variation 2, from `attempts/infiltrator_v2.jpg`, saved as `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_pick_v2.jpg`. Straight front view and distinct mechanical joints that read clearly as a robot, with separated fingers. V1 reads more like a human in a bodysuit.

Contact sheet: `robot-girls_contact_sheet.png`, showing all six attempts with the picks marked.

### Full prompts

#### attempts/combat-android_v1.jpg

An original feminine combat android with a sleek glossy white-and-black shell, an hourglass silhouette and long segmented legs. A smooth faceless white helmet has a black visor with one horizontal glowing cyan line, and small swept-back side fins. Entirely mechanical and fully covered in opaque, form-fitting armour shells with elegant curves. Clearly an adult with mature proportions, about seven heads tall. No human skin and no anatomical detail. Stylized anime character design sharing the panel construction of the first reference robot and the clean thin dark outlines and crisp two-tone cel shading of the second reference. Single character, full body, front view, standing upright and confident, head level, shoulders back, feet slightly apart, both arms relaxed and held a little away from the body. Clean readable silhouette. Both hands open and empty, palms facing the viewer, five clearly separated articulated fingers on each hand. Plain light grey background, character-sheet framing, entire character visible from head to feet with space around her. No weapons, no text, no logos, no symbols.

#### attempts/combat-android_v2.jpg

An original feminine combat android with a sleek glossy white-and-black shell, an hourglass silhouette and long segmented legs. Dark black panels form the torso and curved thighs, white plates form the shoulders, forearms and shins. A smooth faceless helmet has a single vertical glowing cyan line on its black visor and a short swept-back crest. Entirely mechanical and fully covered in opaque, form-fitting armour shells with elegant curves. Clearly an adult with mature proportions, about seven heads tall. No human skin and no anatomical detail. Stylized anime character design sharing the panel construction of the first reference robot and the clean thin dark outlines and crisp two-tone cel shading of the second reference. Single character, full body, front view, standing upright and confident, head level, shoulders back, feet slightly apart, both arms relaxed and held a little away from the body. Clean readable silhouette. Both hands open and empty, palms facing the viewer, five clearly separated articulated fingers on each hand. Plain light grey background, character-sheet framing, entire character visible from head to feet with space around her. No weapons, no text, no logos, no symbols.

#### attempts/assault-robot_v1.jpg

An original feminine heavy assault robot in gunmetal and crimson, with large layered armoured shoulder pauldrons, a narrow waist and broad hips. From the back of her faceless angular helmet, a long mechanical ponytail made of segmented cables arcs out to one side so it is visible in silhouette. Her helmet has a single glowing amber horizontal line. Entirely mechanical and fully covered in opaque, form-fitting armour shells with elegant curves. Clearly an adult with mature proportions, about seven heads tall. No human skin and no anatomical detail. Stylized anime character design sharing the panel construction of the first reference robot and the clean thin dark outlines and crisp two-tone cel shading of the second reference. Single character, full body, front view, standing upright and confident, head level, shoulders back, feet slightly apart, both arms relaxed and held a little away from the body. Clean readable silhouette. Both hands open and empty, palms facing the viewer, five clearly separated articulated fingers on each hand. Plain light grey background, character-sheet framing, entire character visible from head to feet with space around her. No weapons, no text, no logos, no symbols.

#### attempts/assault-robot_v2.jpg

An original feminine heavy assault robot in gunmetal and crimson, with rounded heavy armoured shoulder pauldrons, thick mechanical forearms, a narrow waist and broad hips. A mechanical ponytail of braided segmented cables rises from the back of her masked head and curves down beside her neck. Her face is a closed crimson mask plate with no human features. Entirely mechanical and fully covered in opaque, form-fitting armour shells with elegant curves. Clearly an adult with mature proportions, about seven heads tall. No human skin and no anatomical detail. Stylized anime character design sharing the panel construction of the first reference robot and the clean thin dark outlines and crisp two-tone cel shading of the second reference. Single character, full body, front view, standing upright and confident, head level, shoulders back, feet slightly apart, both arms relaxed and held a little away from the body. Clean readable silhouette. Both hands open and empty, palms facing the viewer, five clearly separated articulated fingers on each hand. Plain light grey background, character-sheet framing, entire character visible from head to feet with space around her. No weapons, no text, no logos, no symbols.

#### attempts/infiltrator_v1.jpg

An original feminine agile infiltrator android in matte black with thin gold trim, slender and curvy. Her head has a smooth matte black mask-like face plate with a gold seam down its centre and no eyes or mouth. She has two sleek backward-swept head fins, slim forearms and digitigrade-inspired but clearly humanoid long legs. Entirely mechanical and fully covered in opaque, form-fitting armour shells with elegant curves. Clearly an adult with mature proportions, about seven heads tall. No human skin and no anatomical detail. Stylized anime character design sharing the panel construction of the first reference robot and the clean thin dark outlines and crisp two-tone cel shading of the second reference. Single character, full body, front view, standing upright and confident, head level, shoulders back, feet slightly apart, both arms relaxed and held a little away from the body. Clean readable silhouette. Both hands open and empty, palms facing the viewer, five clearly separated articulated fingers on each hand. Plain light grey background, character-sheet framing, entire character visible from head to feet with space around her. No weapons, no text, no logos, no symbols.

#### attempts/infiltrator_v2.jpg

An original feminine agile infiltrator android in matte black with gold trim, slender and curvy. Her head is an elegant matte black mask-like face plate framed by gold edges, with no eyes or mouth. She wears a short segmented armoured collar and overlapping tapered hip plates, with long slim legs and compact light feet. Entirely mechanical and fully covered in opaque, form-fitting armour shells with elegant curves. Clearly an adult with mature proportions, about seven heads tall. No human skin and no anatomical detail. Stylized anime character design sharing the panel construction of the first reference robot and the clean thin dark outlines and crisp two-tone cel shading of the second reference. Single character, full body, front view, standing upright and confident, head level, shoulders back, feet slightly apart, both arms relaxed and held a little away from the body. Clean readable silhouette. Both hands open and empty, palms facing the viewer, five clearly separated articulated fingers on each hand. Plain light grey background, character-sheet framing, entire character visible from head to feet with space around her. No weapons, no text, no logos, no symbols.

# 2027-01-01: Unity URP project skeleton

**New work.** Unity project files, prototype C# scripts, greybox scene, and `docs/unity-setup.md` for the jam entry. Nothing was copied from another game project.

- **AI tool:** Grok 4.7, running as a Cursor cloud agent. It wrote the project setup, scripts, scene YAML, and docs.
- **Other tools (not AI):** Unity 6000.7.1f1 editor files and the official 3D URP project template shipped with that editor; Unity package sources used only for a local compile check.
- **Not used:** assets, scenes, shaders, or code from any other game.
- **Verification:** the editor could not be licensed on the cloud machine, so Play Mode was not run. Scripts compiled against the Unity 6.7 reference assemblies.

# AI_LOG — Sectors 2–3 concepts and skybox set (2027-01-01)

Owner: Jam World & Level Artist. Date: 2027-01-01 (America/Detroit). Nothing committed to the repo.

## Tool
- Cloud image generation (GenerateImage), run from the box. Nothing was run on REX MODE's PCs.
- The tool does not report its model name, seed, steps, CFG or sampler, so none are logged.
- Output: 1280×720 JPEG, aspect ratio 16:9 for every image.
- Style references on every call (art style only):
  - concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png
  - concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png

## Sources
- docs/GDD.md and docs/overview.md on claude-mode, re-fetched on 2027-01-01. Both are unchanged since 69f3b9c (GDD v0.3); claude-mode HEAD was 6aa5896 at the last check.

## Shared style suffix (appended to every prompt)
"Stylized 3D anime game environment concept art, matching the rendering style of the reference character sheets: clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean low-poly-friendly shapes, no painterly texture. Use the references for art style only; do not draw characters or people. Readable silhouettes, clear lanes, baked-lighting friendly. No text, no letters, no logos, no user interface."
The hazard reroll and the skyboxes used a stronger version: "Absolutely no characters, no people, no human figures, no silhouettes of people, no statues of people."

## Generated images

| Raw file | Pick | Status |
|---|---|---|
| sector2/raw/s2_establishing_a.jpg | sector2/01_establishing_foundry_stacks.jpg | kept |
| sector2/raw/s2_traversal_rails_a.jpg | sector2/02_traversal_grind_rails.jpg | kept |
| sector2/raw/s2_boss_arena_a.jpg | sector2/03_boss_arena_brawler.jpg | kept |
| sector2/raw/s2_tunnel_evolved_a.jpg | sector2/04_evolved_tunnel_hop_steam_vents.jpg | kept |
| sector3/raw/s3_establishing_a.jpg | sector3/01_establishing_crown_spire.jpg | kept |
| sector3/raw/s3_traversal_climb_a.jpg | sector3/02_traversal_vertical_climb.jpg | kept |
| sector3/raw/s3_boss_arena_a.jpg | sector3/03_boss_arena_titan_core.jpg | kept |
| sector3/raw/s3_hazard_a.jpg | — | REJECTED: human figures standing on the platforms |
| sector3/raw/s3_hazard_b.jpg | sector3/04_hazard_energy_rings.jpg | kept (reroll, no figures) |
| skyboxes/raw/sky_s1_a.jpg | skyboxes/skybox_sector1_skybridge.jpg | kept |
| skyboxes/raw/sky_s2_a.jpg | skyboxes/skybox_sector2_foundry.jpg | kept |
| skyboxes/raw/sky_s3_a.jpg | — | REJECTED: the spire came out as a small jewellery-style crown sitting on the clouds |
| skyboxes/raw/sky_s3_b.jpg | skyboxes/skybox_sector3_crown_spire.jpg | kept (reroll, colossal tower) |

## Prompts

### s2_establishing_a
Wide establishing shot of the Foundry Stacks, an industrial sector of a shattered future-tech megastructure. Towering broken factory stacks and smokestacks of dark charcoal riveted industrial plating rise from drifting foundry platforms, mixed with brushed stainless steel and matte black hexagonal heat-tile panels and ornate gold filigree seams. Furnace-orange molten glow pours from open furnace mouths and channels between the stacks, and white steam vents from pipes. Long grind rails and glowing cyan traversal lanes run between the floating foundry platforms. A hazy smoky sky, darker and warmer than rust red, with drifting broken fragments. Heavy, grimy, industrial silhouette language: thick stacks, pipes, gantries. + style suffix + "Any vehicles are original invented hovering pod capsules with rounded egg-shaped shells and a dark visor band, no wheels."

### s2_traversal_rails_a
Player's-eye view racing along grind rails through the Foundry Stacks of a shattered future-tech megastructure. A glowing cyan-striped grind rail runs from the foreground into the distance, leading to a second rail across a gap, between huge dark charcoal industrial stacks, pipes and gantries. Furnace-orange molten channels glow far below, steam vents puff from pipes along the route, and the rail path is clearly readable. Brushed stainless steel and black hexagonal heat-tile panels with gold filigree seams on the structures. Speed streaks, strong forward motion, smoky warm industrial haze. + style suffix

### s2_boss_arena_a
A boss arena in the Foundry Stacks of a shattered future-tech megastructure: a wide open circular fighting floor of dark charcoal riveted plating with brushed stainless steel inlays, surrounded by towering furnace stacks and heavy industrial gantries. Around the arena edge, furnace mouths glow furnace orange, and steam vents line the walls. A ring of glowing orange channels marks the arena boundary clearly, and the centre is open, flat and clearly lit for a heavy brawler duel. Ornate gold filigree seams and black hexagonal heat-tile panels on the surrounding structures. Wide shot from a slightly raised camera, empty arena, no characters. + style suffix

### s2_tunnel_evolved_a
A deeper, evolved underground tunnel-hop section beneath the Foundry Stacks of a shattered future-tech megastructure. A vast broken industrial tunnel of dark charcoal plating and pipes, with glowing rings of furnace-orange light along its length. The route hops across gaps between separated tunnel segments, broken platforms and large horizontal pipes suspended over a deep pit of glowing molten orange far below. Steam vents burst upward from pipes as hazards, each vent marked by a bright warning glow so it reads clearly. Stainless steel and black hexagonal heat tiles with gold filigree seams. The path ahead reads clearly as a sequence of platforms, pipes and gaps. Dim underground light lit by the orange rings and molten glow. + style suffix

### s3_establishing_a
Wide establishing shot of the Crown Spire, the highest sector of a shattered future-tech megastructure, at high altitude above the clouds. A colossal ornate spire shaped like a crown, built of white and brushed stainless steel with midnight-blue panels, matte black hexagonal heat-tile bands and ornate gold filigree, rises into a deep twilight sky with stars and a huge broken orbital ring. At the spire's crown, a glowing Titan Core radiates pale gold-white light. Vertical climbing routes, glowing cyan lanes and floating ring-shaped platforms spiral upward around the spire. Drifting broken fragments float in the high thin air. Elegant, towering, sacred-machine silhouette, dramatic and dangerous. + style suffix + the vehicle sentence above.

### s3_traversal_climb_a
Player's view of a vertical climb up the Crown Spire of a shattered future-tech megastructure, looking upward. A route of floating ring-shaped platforms, wall-run panels and glowing cyan lanes zigzags up the face of a colossal white and stainless steel spire with midnight-blue panels, black hexagonal heat-tile bands and ornate gold filigree. The climb leads toward the glowing crown at the top where a Titan Core shines pale gold. Far below, a sea of clouds and the broken lower sectors. Deep twilight sky with stars. The upward path is clearly readable as a chain of platforms. + style suffix

### s3_boss_arena_a
The Crown Spire boss arena at the top of a shattered future-tech megastructure: a vast wide circular open platform of white and brushed stainless steel with midnight-blue inlay rings and gold filigree, big enough for a giant boss. At the centre back stands the Titan Core, a tall glowing crystalline energy core in a gold and midnight-blue frame, radiating pale gold-white light. Tall crown-like spire points ring the arena edge, and a glowing cyan ring marks the arena boundary. Above, a deep twilight sky with stars and a broken orbital ring; far below, clouds. Open, clear floor space, empty arena, no characters. Wide shot from a slightly raised camera. + style suffix

### s3_hazard_a (rejected)
A signature hazard on the Crown Spire of a shattered future-tech megastructure: floating ring platforms along a climbing route, where sweeping energy beams and expanding red-glow energy rings pulse outward from floating ring emitters, clearly telegraphed as danger zones. Some platforms tilt or drift apart over a huge drop to the clouds below. The safe route is marked by glowing cyan strips. White and stainless steel structures with midnight-blue panels, black hexagonal heat-tile bands and ornate gold filigree. Deep twilight sky with stars. Clear readable telegraphs. + style suffix

### s3_hazard_b (kept)
A signature environmental hazard on the Crown Spire of a shattered future-tech megastructure, seen from the player's view with no figures present. A chain of empty floating ring-shaped platforms forms a climbing route above a sea of clouds. Floating ring emitters between the platforms fire sweeping energy beams, and glowing red energy rings expand outward across some platforms as clearly telegraphed danger zones. Some platforms tilt. The safe route is marked by glowing cyan strips on the platforms. White and stainless steel structures with midnight-blue panels, black hexagonal heat-tile bands and ornate gold filigree. Deep twilight sky with stars. + stronger no-people suffix

### sky_s1_a
Skybox and horizon panorama for Sector 1, the Skybridge Causeway, the lowest sector. A vast hazy rust-red dusty sky with a low pale sun near the horizon. A pale broken orbital ring arcs high across the sky. On the horizon, the dark silhouette of a shattered megastructure: broken floating buildings and towers, and a tall launch tower with two long horizontal mechanical catcher arms. Below, a flat dusty rust-red plain fading into haze. Calm but desolate, the start of a journey, low altitude. Wide panoramic horizon view, empty of characters, designed as a skybox backdrop with clear depth layers. + stronger no-people suffix

### sky_s2_a
Skybox and horizon panorama for Sector 2, the Foundry Stacks, the middle sector, higher up than the desert below. A smoky sky, rust red fading into dark charcoal-brown smoke at the top, with a dim orange glow on the horizon from furnaces. Rows of towering broken industrial smokestacks and foundry stacks rise from floating platforms, venting thick smoke columns, with furnace-orange molten light glowing at their bases. Below the platforms, far down through haze, the rust-red desert and the Sector 1 skybridge fragments. A broken orbital ring is visible through the smoke above. Heavier, darker, more threatening than the first sector, mid altitude. + panorama sentence + stronger no-people suffix

### sky_s3_a (rejected)
Skybox and horizon panorama for Sector 3, the Crown Spire, the highest and most dangerous sector, at extreme altitude. The sky shifts from deep twilight blue at the top, full of stars, down to a thin band of rust-red glow at the horizon. A colossal crown-shaped spire of white and stainless steel with midnight-blue panels and gold filigree rises in the centre, its Titan Core blazing pale gold-white at the top. A huge broken orbital ring, partly shattered, arcs dramatically across the sky close overhead, with debris falling from it. Far below, a sea of clouds, and beneath the clouds the faint smoke of foundry stacks and the rust-red world. Epic, dramatic, dangerous climax. + panorama sentence + stronger no-people suffix

### sky_s3_b (kept)
Skybox and horizon panorama for Sector 3, the Crown Spire, the highest and most dangerous sector, at extreme altitude above the clouds. A colossal skyscraper-sized tower, many kilometres tall, rises from below the clouds all the way up through the frame; its summit is ringed with tall sharp spire points like the points of a crown, and a blazing pale gold-white Titan Core shines at the very top. The tower is built of white and brushed stainless steel with midnight-blue panels, black hexagonal heat-tile bands and gold filigree, with floating ring platforms spiralling around it. The sky is deep twilight blue with stars at the top, fading to a thin rust-red band at the horizon. A huge broken orbital ring, partly shattered, arcs close overhead with debris falling from it. A sea of clouds fills the lower part, and through gaps in the clouds, far below, the faint smoke of foundry stacks and a rust-red world. Epic, dramatic, dangerous climax. Wide panoramic horizon view, clear depth layers. + stronger no-people suffix

## Script-made images (no AI)
- skyboxes/skybox_strip.png: the three skyboxes scaled to 640×360 and placed side by side, with a title, sector labels and altitude captions. Made with Python/Pillow and DejaVu fonts.
- contact_sheet_sectors2-3_skyboxes.png: the eight picks in a 2×4 labelled grid, with the skybox strip pasted below. Made with Python/Pillow and DejaVu fonts.
- No labels or overlays were drawn on the generated images themselves.

## GDD basis and filled gaps
- Sector 2, Foundry Stacks, Brawler (Rhea or Noa): from the GDD. Traversal "Foundry stacks, rails" gave the grind-rail beat. The boss uses a glowing core, steam and shockwaves, which gave the furnace mouths and steam around the arena. Rhea's charcoal and furnace-orange palette set the sector colours. The GDD names no environmental hazards, sky or altitude, so the steam vents over molten pits, the smoky sky and the mid altitude are my choices. The arena boundary is orange because it marks the arena edge, not an attack telegraph; the GDD keeps attack telegraphs white or red.
- Sector 3, Crown Spire, Conductor plus Titan growth (Astra, Iris, Vela): from the GDD. Traversal "Crown Spire vertical climb" gave the climb beat. The Titan Core at the spire is in the establishing shot, the arena and the skybox. The arena is vast and open because the boss grows to ~8 m and ~15 m. Astra's midnight blue and gold set the sector colours. The GDD names no hazards, so the red energy rings and beams on the ring platforms are my choice; red follows the GDD's rule that red means danger. The high altitude above the clouds and the twilight sky are also my choices.
- Tunnel hop: overview.md puts the underground tunnel hop in Sector 1 (beat 4, before the printer checkpoint and boss gate). Sector 2 therefore shows a deeper, evolved tunnel-hop variant (04).
- Sector 2 is disabled in the MVP, which ships Sectors 1 and 3 only.

## Checks
- Every image was viewed. No people remain in any kept image, and there are no vehicles, brands, logos or text.

## Added 2027-01-01: design specs

Written from GDD v0.3; values marked 'proposed' are not final.

| File | Tool | Version | Date | Terms |
| --- | --- | --- | --- | --- |
| `docs/design/boss1-duelist-spec.md` | Grok Bot (AI; Jam Game & Boss Designer) | not shown | 2027-01-01 (ET) | https://x.ai/legal/terms-of-service |
| `docs/design/player-controller-tuning.md` | Grok Bot (AI; Jam Game & Boss Designer) | not shown | 2027-01-01 (ET) | https://x.ai/legal/terms-of-service |
| `docs/design/sector1-greybox-spec.md` | Grok Bot (AI; Jam Game & Boss Designer) | not shown | 2027-01-01 (ET) | https://x.ai/legal/terms-of-service |

## 2027-01-01: Feminine robot placeholder concepts, round 2

Second round of placeholder concepts for three original feminine robot enemies.

### Tool and settings

- Tool: Grok Bot built-in image generation, GenerateImage
- Aspect ratio: 9:16
- Output: JPEG, 720x1280. Original generated files are saved unchanged.
- The tool did not expose or return seed or model-version information.
- Generations: 13 total. Six used the initial round-2 proportions and were superseded when the proportions were corrected. Six were regenerated with the corrected proportions, and one additional combat android was generated to get a distinctly new helmet in a front-facing pose.
- Contact sheet: ImageMagick 7.1.1.43 (not an AI tool), using `make_contact_sheet.sh`. The contact sheet shows the seven corrected-proportion images.
- No licensed external assets were used.

### Picks

- **combat-android**: `attempts/combat-android_r2_v3.jpg`, saved as `picks/combat-android_r2_pick_v3.jpg`. New bob-shaped helmet distinct from the stand-in robot, in a readable mostly front-facing pose, with waist and chest close to round 1.
- **assault-robot**: `attempts/assault-robot_r2_v2.jpg`, saved as `picks/assault-robot_r2_pick_v2.jpg`. The ponytail cable is much more visible than in v1, while keeping the crimson and grey design and moderate shoulders.
- **infiltrator**: `attempts/infiltrator_r2_v1.jpg`, saved as `picks/infiltrator_r2_pick_v1.jpg`. Clearly wider hips and a readable front-facing pose, with black-and-gold heel feet. V2 has a larger-looking chest and more exaggerated hips.

Contact sheet: `robot-girls_round2_contact_sheet.png`.

### Corrected proportions: prompts and references

#### attempts/combat-android_r2_v1.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/combat-android_pick_v1.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original white-and-black combat android with a glossy curved shell. Give her a NEW sleek, elegant, more feminine helmet, different from the round-domed helmet in the first reference: a narrow tapered white helmet with a dark glossy wraparound visor, one glowing cyan line, and swept-back panels suggesting a short sculpted bob made of armour. Confident fashion pose: weight on one hip, one hand on her hip, the other arm slightly out. Keep the first reference image's design identity and colour scheme except for the changes described. A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Change the silhouette relative to the first reference: make the hips slightly wider, with rounded curved hip plating, and make the shoulders narrower than in the first reference, so the hips are wider than the shoulders. Keep the waist the same width as the first reference; do not make it thinner. Keep the chest the same size and shape as the first reference; do not enlarge it. Long shapely legs. Form-fitting curvy shell panels with curved panel seams following the body's shape. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/combat-android_r2_v2.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/combat-android_pick_v1.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original white-and-black combat android with a glossy curved shell. Give her a NEW sleek, elegant, more feminine helmet, different from the round-domed helmet in the first reference: a slender white helmet tapering to a pointed chin, a glossy black visor with a single cyan glowing line, and long swept-back white panels forming a futuristic crest. Confident dynamic contrapposto, body turned slightly, with a slight look back over her shoulder toward the viewer and one hand on her hip. Keep the first reference image's design identity and colour scheme except for the changes described. A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Change the silhouette relative to the first reference: make the hips slightly wider, with rounded curved hip plating, and make the shoulders narrower than in the first reference, so the hips are wider than the shoulders. Keep the waist the same width as the first reference; do not make it thinner. Keep the chest the same size and shape as the first reference; do not enlarge it. Long shapely legs. Form-fitting curvy shell panels with curved panel seams following the body's shape. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/assault-robot_r2_v1.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original faceless assault robot in dark gunmetal and crimson, with glossy curved shell panels. Darken the light silver of the first reference to dark gunmetal grey. Give her moderate, compact shoulder armour that does not widen her silhouette. Add a big, thick, clearly visible mechanical ponytail made of segmented cables, sweeping up from the back of her crimson masked head and curving out to the side. Confident fashion pose: weight on one hip, one hand on her hip, chin raised. Keep the first reference image's design identity and colour scheme except for the changes described. A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Change the silhouette relative to the first reference: make the hips slightly wider, with rounded curved hip plating, and make the shoulders narrower than in the first reference, so the hips are wider than the shoulders. Keep the waist the same width as the first reference; do not make it thinner. Keep the chest the same size and shape as the first reference; do not enlarge it. Long shapely legs. Form-fitting curvy shell panels with curved panel seams following the body's shape. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/assault-robot_r2_v2.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original faceless assault robot in dark gunmetal and crimson, with glossy curved shell panels. Darken the light silver of the first reference to dark gunmetal grey. Give her moderate, sleek crimson shoulder armour that does not widen her silhouette. Add a big, thick, highly visible mechanical ponytail of bundled crimson and gunmetal cables that arcs high from her masked head and falls in a long curve beside her body. Confident dynamic contrapposto, weight shifted onto one hip, one hand on her hip and the other arm slightly out. Keep the first reference image's design identity and colour scheme except for the changes described. A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Change the silhouette relative to the first reference: make the hips slightly wider, with rounded curved hip plating, and make the shoulders narrower than in the first reference, so the hips are wider than the shoulders. Keep the waist the same width as the first reference; do not make it thinner. Keep the chest the same size and shape as the first reference; do not enlarge it. Long shapely legs. Form-fitting curvy shell panels with curved panel seams following the body's shape. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/infiltrator_r2_v1.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original curvy infiltrator android in matte black with gold trim, with form-fitting curved shell panels that have subtle glossy sheen on their edges. Her face is an elegant mask-like black face plate with gold edging. Her high-heel-shaped mechanical feet are black with gold trim, replacing the grey feet of the first reference. Confident fashion pose: weight on one hip, one hand on her hip, the other arm slightly out. Keep the first reference image's design identity and colour scheme except for the changes described. A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Change the silhouette relative to the first reference: make the hips slightly wider, with rounded curved hip plating, and make the shoulders narrower than in the first reference, so the hips are wider than the shoulders. Keep the waist the same width as the first reference; do not make it thinner. Keep the chest the same size and shape as the first reference; do not enlarge it. Long shapely legs. Form-fitting curvy shell panels with curved panel seams following the body's shape. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/infiltrator_r2_v2.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original curvy infiltrator android in matte black with gold trim, with glossy-accented curved matte black shell panels. Her face is an elegant mask-like black face plate with gold edges and two small swept-back black head fins. Her high-heel-shaped mechanical feet are black with gold trim, replacing the grey feet of the first reference. Confident dynamic contrapposto with weight on one hip, torso turned slightly and a slight over-the-shoulder look toward the viewer, one hand on her hip. Keep the first reference image's design identity and colour scheme except for the changes described. A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Change the silhouette relative to the first reference: make the hips slightly wider, with rounded curved hip plating, and make the shoulders narrower than in the first reference, so the hips are wider than the shoulders. Keep the waist the same width as the first reference; do not make it thinner. Keep the chest the same size and shape as the first reference; do not enlarge it. Long shapely legs. Form-fitting curvy shell panels with curved panel seams following the body's shape. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/combat-android_r2_v3.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/combat-android_pick_v1.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

Redesign the head completely: this combat android must have a distinctly different helmet from the first reference image. Draw a sleek, elegant, feminine helmet shaped like a long sculpted white bob, with smooth white armour panels sweeping down along both sides to the jawline, a pointed lower edge, and a glossy black face visor covering the entire face from forehead to chin. The visor has one thin glowing cyan horizontal line. No round dome and no outward-sticking ear fins. The rest of the body is a white-and-black combat android with glossy curved shell panels. Confident fashion pose: mostly facing the viewer, weight on one hip, one hand on her hip, the other arm slightly out. Keep the first reference image's design identity and colour scheme except for the changes described. A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Change the silhouette relative to the first reference: make the hips slightly wider, with rounded curved hip plating, and make the shoulders narrower than in the first reference, so the hips are wider than the shoulders. Keep the waist the same width as the first reference; do not make it thinner. Keep the chest the same size and shape as the first reference; do not enlarge it. Long shapely legs. Form-fitting curvy shell panels with curved panel seams following the body's shape. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

### Superseded initial round-2 attempts

These six images were generated before the proportion correction. They remain in `attempts/` and were not eligible as picks.

#### attempts/combat-android_r2_v1_superseded.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/combat-android_pick_v1.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original white-and-black combat android. Give her a NEW sleek, elegant, more feminine helmet, different from the round-domed helmet in the first reference: a narrow tapered white helmet with a dark glossy wraparound visor, one glowing cyan line, and swept-back fin-like panels that suggest a short sculpted bob hairstyle made of armour. She stands in confident dynamic contrapposto with one hand on her hip and the other arm held slightly out, proud upright posture. Keep the first reference image's design identity and colour scheme except for the changes described.  A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Extreme stylized hourglass figure: a very narrow cinched mechanical waist made of segmented joints, wide rounded hip plating, prominent sculpted chest armour plates, and long shapely legs. Form-fitting, glossy, curvy shell panels follow the body's curves, with curved panel seams that emphasise those curves. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail; the chest and pelvis are smooth sculpted armour plates. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright with feet close together in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/combat-android_r2_v2_superseded.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/combat-android_pick_v1.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original white-and-black combat android. Give her a NEW sleek, elegant, more feminine helmet, different from the round-domed helmet in the first reference: a slender white helmet tapering to a pointed chin, a glossy black visor with a single cyan glowing line, and long swept-back white side panels resembling a sculpted futuristic crest. She stands with her weight on one hip, one hand resting on that hip, body turned slightly and looking back over her shoulder toward the viewer, with an assertive stance. Keep the first reference image's design identity and colour scheme except for the changes described.  A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Extreme stylized hourglass figure: a very narrow cinched mechanical waist made of segmented joints, wide rounded hip plating, prominent sculpted chest armour plates, and long shapely legs. Form-fitting, glossy, curvy shell panels follow the body's curves, with curved panel seams that emphasise those curves. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail; the chest and pelvis are smooth sculpted armour plates. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright with feet close together in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/assault-robot_r2_v1_superseded.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original faceless assault robot in dark gunmetal and crimson. Darken the light silver of the first reference to dark gunmetal grey. Give her much bulkier, large layered armoured shoulders and a big, thick, clearly visible mechanical ponytail made of segmented cables, sweeping up from the back of her crimson masked head and curving out to the side. She stands with her weight on one hip and one hand on her hip, the other arm slightly away from her body, chin raised confidently. Keep the first reference image's design identity and colour scheme except for the changes described.  A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Extreme stylized hourglass figure: a very narrow cinched mechanical waist made of segmented joints, wide rounded hip plating, prominent sculpted chest armour plates, and long shapely legs. Form-fitting, glossy, curvy shell panels follow the body's curves, with curved panel seams that emphasise those curves. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail; the chest and pelvis are smooth sculpted armour plates. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright with feet close together in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/assault-robot_r2_v2_superseded.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original faceless assault robot in dark gunmetal and crimson. Darken the light silver of the first reference to dark gunmetal grey. Give her much bulkier, oversized angular armoured shoulder pauldrons and a big, thick, highly visible mechanical ponytail of bundled crimson and gunmetal cables that arcs high above her masked head and falls in a long loop beside her body. She stands in a bold dynamic contrapposto, shoulders squared, one hand on her hip and the other arm relaxed outward. Keep the first reference image's design identity and colour scheme except for the changes described.  A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Extreme stylized hourglass figure: a very narrow cinched mechanical waist made of segmented joints, wide rounded hip plating, prominent sculpted chest armour plates, and long shapely legs. Form-fitting, glossy, curvy shell panels follow the body's curves, with curved panel seams that emphasise those curves. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail; the chest and pelvis are smooth sculpted armour plates. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright with feet close together in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/infiltrator_r2_v1_superseded.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original slender curvy infiltrator android in matte black with gold trim. Keep the shell matte black, retaining curved form-fitting panels with seams emphasising her curves. Her face is an elegant mask-like black face plate with gold edging. Her high-heel-shaped mechanical feet are black with gold trim, replacing the grey feet of the first reference. She stands in a confident fashion contrapposto with weight on one hip, one hand on her hip and the other arm slightly out. Keep the first reference image's design identity and colour scheme except for the changes described.  A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Extreme stylized hourglass figure: a very narrow cinched mechanical waist made of segmented joints, wide rounded hip plating, prominent sculpted chest armour plates, and long shapely legs. Form-fitting, matte black, curvy shell panels follow the body's curves, with curved panel seams that emphasise those curves. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail; the chest and pelvis are smooth sculpted armour plates. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright with feet close together in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### attempts/infiltrator_r2_v2_superseded.jpg

References:

1. `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_pick_v2.jpg`
2. `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`

Prompt:

An original slender curvy infiltrator android in matte black with gold trim. Keep the shell matte black, retaining curved form-fitting panels with gold seams emphasising her curves. Her face is an elegant mask-like black face plate with gold edges and two small swept-back black head fins. Her high-heel-shaped mechanical feet are black with gold trim, replacing the grey feet of the first reference. She stands upright with her torso turned slightly and a slight over-the-shoulder look toward the viewer, weight on one hip, one hand on her hip. Keep the first reference image's design identity and colour scheme except for the changes described.  A clearly adult feminine mechanical robot with mature proportions, approximately 7.5 heads tall. Extreme stylized hourglass figure: a very narrow cinched mechanical waist made of segmented joints, wide rounded hip plating, prominent sculpted chest armour plates, and long shapely legs. Form-fitting, matte black, curvy shell panels follow the body's curves, with curved panel seams that emphasise those curves. High-heel-shaped mechanical feet. Completely covered from neck to feet in opaque segmented robotic armour, with no human skin and no anatomical surface detail; the chest and pelvis are smooth sculpted armour plates. Tasteful, non-explicit fashion concept art suitable for a livestream. Stylized anime character design with the clean thin dark outlines and crisp two-tone cel shading of the second reference image. One character, full body, mostly front-facing view, standing upright with feet close together in a stable stance. Clean silhouette, both hands empty with clearly separated fingers. Entire character visible from head to feet with margins around her. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

## 2027-01-01: Feminine robot placeholder concepts, round 3

### Tool and settings

- Tool: Grok Bot built-in image generation, GenerateImage
- Aspect ratio: 9:16
- Output: JPEG, 720x1280. Original generated files are saved unchanged.
- The tool did not expose or return seed or model-version information.
- Round-3 generations recovered: five images, two combat android, two assault robot and one infiltrator. Six requests were started, but the batch was interrupted. A second infiltrator image was not found.
- Contact sheet: ImageMagick 7.1.1.43 (not an AI tool), using `make_contact_sheet.sh`.
- No licensed external assets were used.

### Final images

- **Combat android**: `attempts/combat-android_r3_b.jpg`, copied to `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`. Noticeably thicker thighs and fuller hips; shoulders, chest and waist remain very close to round 2.
- **Assault robot**: `attempts/assault-robot_r3_a.jpg`, copied to `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`. Noticeably thicker thighs and fuller hips; shoulders, chest and waist remain very close to round 2.
- **Infiltrator**: the infiltrator's final is **round 2 v2**, approved by REX MODE. It was copied unchanged from `round2/attempts/infiltrator_r2_v2.jpg` to `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`, and the original was kept. Its prompt and references are in the round-2 section of `AI_DISCLOSURE.md`, under `attempts/infiltrator_r2_v2.jpg`.

Contact sheet: `robot-girls_round3_contact_sheet.png`. No extra generations were needed.

The round-3 infiltrator attempt is excluded from consideration and from the contact sheet. It is stored in `attempts/discarded-infiltrator/infiltrator_r3_a.jpg`.

### Prompts and references

Because the batch was interrupted before the results were recorded, the exact pairing between each saved image and its two candidate prompts could not be recovered. Both prompts submitted for each design are listed below.

#### combat-android

Reference for both prompts: `round2/picks/combat-android_r2_pick_v3.jpg`

Saved images:

- `attempts/combat-android_r3_a.jpg`
- `attempts/combat-android_r3_b.jpg`

Submitted prompt 1:

Edit the reference image of this original adult feminine white-and-black combat android with the bob-shaped white helmet and cyan visor line. Make both thighs noticeably thicker, about 30 percent wider along their upper and middle sections. Make the hips and the rear hip plating noticeably fuller and thicker, with wider rounded hip shells. Keep the same mostly front-facing camera angle as the reference. Keep the shoulders, chest and waist exactly as they are in the reference image: same shoulder width, same chest size and shape, same waist width. Change only the hips, rear hip area and thighs. Preserve the same helmet, colours, panel style, heel-shaped mechanical feet, confident hand-on-hip pose, and clean thin dark outlines with crisp two-tone cel shading. Clearly adult mature proportions. The entire character remains fully covered in opaque segmented robotic armour, with no human skin and no anatomical detail. Tasteful, non-explicit, livestream-safe character concept art. One character, full body, stable upright stance, feet close together, empty hands, entire character visible from head to feet. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

Submitted prompt 2:

Edit the reference image of this original adult feminine white-and-black combat android with the bob-shaped white helmet and cyan visor line. Redesign the lower-body armour to have substantially thicker, fuller thighs and substantially fuller, wider, rounded hip plating. The rear portion of the hip armour should also be fuller. Make this a clearly visible change from the reference. Use a slight three-quarter-front camera angle so the fuller hips and the fuller rear hip plating are both visible while the front of the character remains clearly shown. Keep the shoulders, chest and waist exactly as they are in the reference image: same shoulder width, same chest size and shape, same waist width. Change only the hips, rear hip area and thighs. Preserve the same helmet, colours, panel style, heel-shaped mechanical feet, confident hand-on-hip pose, and clean thin dark outlines with crisp two-tone cel shading. Clearly adult mature proportions. The entire character remains fully covered in opaque segmented robotic armour, with no human skin and no anatomical detail. Tasteful, non-explicit, livestream-safe character concept art. One character, full body, stable upright stance, feet close together, empty hands, entire character visible from head to feet. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### assault-robot

Reference for both prompts: `round2/picks/assault-robot_r2_pick_v2.jpg`

Saved images:

- `attempts/assault-robot_r3_a.jpg`
- `attempts/assault-robot_r3_b.jpg`

Submitted prompt 1:

Edit the reference image of this original adult feminine gunmetal-and-crimson assault robot with the crimson mask, moderate shoulder armour and long mechanical cable ponytail. Make both thighs noticeably thicker, about 30 percent wider along their upper and middle sections. Make the hips and the rear hip plating noticeably fuller and thicker, with wider rounded hip shells. Keep the same mostly front-facing camera angle as the reference. Keep the shoulders, chest and waist exactly as they are in the reference image: same shoulder width, same chest size and shape, same waist width. Change only the hips, rear hip area and thighs. Preserve the same helmet, colours, panel style, heel-shaped mechanical feet, confident hand-on-hip pose, and clean thin dark outlines with crisp two-tone cel shading. Clearly adult mature proportions. The entire character remains fully covered in opaque segmented robotic armour, with no human skin and no anatomical detail. Tasteful, non-explicit, livestream-safe character concept art. One character, full body, stable upright stance, feet close together, empty hands, entire character visible from head to feet. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

Submitted prompt 2:

Edit the reference image of this original adult feminine gunmetal-and-crimson assault robot with the crimson mask, moderate shoulder armour and long mechanical cable ponytail. Redesign the lower-body armour to have substantially thicker, fuller thighs and substantially fuller, wider, rounded hip plating. The rear portion of the hip armour should also be fuller. Make this a clearly visible change from the reference. Use a slight three-quarter-front camera angle so the fuller hips and the fuller rear hip plating are both visible while the front of the character remains clearly shown. Keep the shoulders, chest and waist exactly as they are in the reference image: same shoulder width, same chest size and shape, same waist width. Change only the hips, rear hip area and thighs. Preserve the same helmet, colours, panel style, heel-shaped mechanical feet, confident hand-on-hip pose, and clean thin dark outlines with crisp two-tone cel shading. Clearly adult mature proportions. The entire character remains fully covered in opaque segmented robotic armour, with no human skin and no anatomical detail. Tasteful, non-explicit, livestream-safe character concept art. One character, full body, stable upright stance, feet close together, empty hands, entire character visible from head to feet. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

#### infiltrator

Reference for both prompts: `round2/picks/infiltrator_r2_pick_v1.jpg`

Saved images:

- `attempts/discarded-infiltrator/infiltrator_r3_a.jpg` (excluded; only one of the two infiltrator outputs was recovered)

Submitted prompt 1:

Edit the reference image of this original adult feminine matte black-and-gold infiltrator android with the mask face plate and black-and-gold heel feet. Make both thighs noticeably thicker, about 30 percent wider along their upper and middle sections. Make the hips and the rear hip plating noticeably fuller and thicker, with wider rounded hip shells. Keep the same mostly front-facing camera angle as the reference. Keep the shoulders, chest and waist exactly as they are in the reference image: same shoulder width, same chest size and shape, same waist width. Change only the hips, rear hip area and thighs. Preserve the same helmet, colours, panel style, heel-shaped mechanical feet, confident hand-on-hip pose, and clean thin dark outlines with crisp two-tone cel shading. Clearly adult mature proportions. The entire character remains fully covered in opaque segmented robotic armour, with no human skin and no anatomical detail. Tasteful, non-explicit, livestream-safe character concept art. One character, full body, stable upright stance, feet close together, empty hands, entire character visible from head to feet. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

Submitted prompt 2:

Edit the reference image of this original adult feminine matte black-and-gold infiltrator android with the mask face plate and black-and-gold heel feet. Redesign the lower-body armour to have substantially thicker, fuller thighs and substantially fuller, wider, rounded hip plating. The rear portion of the hip armour should also be fuller. Make this a clearly visible change from the reference. Use a slight three-quarter-front camera angle so the fuller hips and the fuller rear hip plating are both visible while the front of the character remains clearly shown. Keep the shoulders, chest and waist exactly as they are in the reference image: same shoulder width, same chest size and shape, same waist width. Change only the hips, rear hip area and thighs. Preserve the same helmet, colours, panel style, heel-shaped mechanical feet, confident hand-on-hip pose, and clean thin dark outlines with crisp two-tone cel shading. Clearly adult mature proportions. The entire character remains fully covered in opaque segmented robotic armour, with no human skin and no anatomical detail. Tasteful, non-explicit, livestream-safe character concept art. One character, full body, stable upright stance, feet close together, empty hands, entire character visible from head to feet. Plain light grey background, character-sheet framing. No weapons, no text, no logos, no symbols.

- 2027-01-01: The round-1 robot-girl picks were replaced by these revised picks; the round-1 files remain in git history.
- 2027-01-01: docs/GDD.md updated to v0.4 and docs/design/boss1-duelist-spec.md updated, both by Grok Bot (AI; Jam Game & Boss Designer).

## Added 2027-01-01: sector ambience loops

Five original procedural stereo ambience loops in Assets/_Game/Audio/ambience/2027-01-01/: skybridge, foundry, Crown Spire, printer hub and boss arena pre-fight drone. No third-party samples, voices, Suno or other AI music tools were used.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_ambience_2027-01-01.py, five ambience loops and README.md in Assets/_Game/Audio/ambience/2027-01-01/ | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Filtering and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit stereo WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6 | Measured loudness and true peak; verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

# AI_LOG — Key locations and cover study (2027-01-01)

Owner: Jam World & Level Artist. Date: 2027-01-01 (America/Detroit).

The Sector 1 checkpoint alcove pick (02) was held back pending a redo for the greybox boss gate. It is not in `concept-art/world/2027-01-01/key-locations/`.

## Tool
- Cloud image generation (GenerateImage), run from the box. Nothing was run on REX MODE's PCs.
- The tool does not report its model name, seed, steps, CFG or sampler, so none are logged.
- Output sizes: 16:9 = 1280×720, 4:3 = 1152×864, 3:4 = 864×1152, all JPEG.
- Style references:
  - `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png` (style on all calls; the hero's likeness on the cover calls)
  - `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png` (style)
- Extra references:
  - `concept-art/world/2027-01-01/05_printer_hub.jpg` (printer gantry design, for both printer images)
  - `concept-art/world/2027-01-01/sector1-skybridge/boss_gate_sector1.jpg` (alcove position, for the alcove)
  - `concept-art/world/2027-01-01/01_establishing_wide.jpg` (Sector 1 skyline, for the covers)

## Sources
- docs/GDD.md and docs/overview.md on claude-mode, re-read on 2027-01-01. Both are unchanged since 69f3b9c (GDD v0.3); claude-mode HEAD was d3c9d2b at the check.
- docs/qa/itch-submission-checklist.md: the cover image is 630 × 500, the title must stay readable as a small thumbnail, and the cover must have no QR codes, URLs, download links or playtest requests. docs/qa/jam-compliance-checklist.md repeats the no-QR/URL rule.

## Shared style suffix (environment images)
"Stylized 3D anime game environment concept art, matching the rendering style of the reference character sheets: clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean low-poly-friendly shapes, no painterly texture. Use the references for art style only. Absolutely no characters, no people, no human figures, no silhouettes of people, no statues, no portraits of people. Readable silhouettes, baked-lighting friendly. No text, no letters, no logos, no user interface."

## Generated images

| Raw file | Aspect | Pick | Status |
|---|---|---|---|
| key-locations/raw/hub_s3_a.jpg | 16:9 | — | REJECTED: the room stayed white and steel like 05, with almost no midnight blue, so it did not read as Sector 3 |
| key-locations/raw/hub_s3_b.jpg | 16:9 | `concept-art/world/2027-01-01/key-locations/01_printer_hub_sector3.jpg` | kept (reroll) |
| key-locations/raw/alcove_a.jpg | 16:9 | key-locations/02_printer_checkpoint_alcove_sector1.jpg | held back pending a redo for the greybox boss gate |
| key-locations/raw/heptarch_arena_a.jpg | 16:9 | `concept-art/world/2027-01-01/key-locations/03_heptarch_engine_arena_cradle_chamber.jpg` | kept |
| key-locations/raw/kidnap_lounge_a.jpg | 16:9 | `concept-art/world/2027-01-01/key-locations/04_kidnapping_pairing_lounge.jpg` | kept |
| cover-study/raw/cover_wide_a.jpg | 16:9 | `concept-art/world/2027-01-01/cover-study/comp_A_wide_16x9.jpg` | kept |
| cover-study/raw/cover_capsule_a.jpg | 4:3 | `concept-art/world/2027-01-01/cover-study/comp_B_capsule_4x3.jpg` | kept |
| cover-study/raw/cover_vertical_a.jpg | 3:4 | `concept-art/world/2027-01-01/cover-study/comp_C_vertical_3x4.jpg` | kept |

## Prompts

### hub_s3_a (rejected)
Interior of the 3D-printer upgrade hub as it appears in Sector 3, the Crown Spire, at the top of a shattered future-tech megastructure. The printer is the same design as in the printer hub reference: a tall rectangular gantry frame of four posts and a top crossbeam, with a mechanical print head hanging from the crossbeam, over a round raised printing platform that glows cyan from its centre. The room is built of white and brushed stainless steel panels with midnight-blue inlay panels, black hexagonal heat-tile bands and ornate gold filigree. White rectangular power cabinets and gold-trimmed gear racks line the walls. A glowing cyan route line on the floor leads from the printer to an arched exit. Tall arched windows show a deep twilight sky with stars, a broken orbital ring and a sea of clouds far below, and pale gold-white light from the Titan Core spills in. Elegant, calm safe-haven mood, clean and bright. + style suffix

### hub_s3_b (kept)
Interior of the 3D-printer upgrade hub as it appears in Sector 3, the Crown Spire, at the top of a shattered future-tech megastructure. The printer is the same design as in the printer hub reference: a tall rectangular gantry frame of four posts and a top crossbeam, with a mechanical print head hanging from the crossbeam, over a round raised printing platform that glows cyan from its centre. Keep the same room layout as the printer hub reference, but change the materials to the Crown Spire palette: the walls are mostly deep midnight-blue panels framed by white and brushed stainless steel ribs, with gold filigree trim and narrow black hexagonal heat-tile bands. The floor is midnight blue and white plating. White rectangular power cabinets with midnight-blue doors and gold trim, and gold-trimmed gear racks, line the walls. A glowing cyan route line on the floor leads from the printer to a tall pointed arched exit. Tall pointed arch windows show a deep twilight sky with stars, a broken orbital ring and a sea of clouds far below. Pale gold-white light from the Titan Core spills in. Elegant, calm safe-haven mood. + style suffix

### alcove_a
Close view of the small 3D-printer checkpoint alcove beside the Sector 1 boss gate of a shattered future-tech megastructure, matching the small cyan-glowing alcove at the left base of the boss gate in the boss gate reference. A compact recessed alcove set into the stainless steel wall beside the monumental gate pylon, its interior glowing soft cyan like a safe checkpoint. Inside the alcove stands a small, compact version of the same printer: [same gantry sentence as above] The alcove frame is brushed stainless steel with matte black hexagonal heat-tile panels and gold filigree seams. A glowing cyan floor line leads into the alcove. To the right, part of the huge boss gate with its glowing crimson-red energy seal is visible. Rust-red dusty sky above. The alcove reads clearly as a small safe rest point before the boss. + style suffix

### heptarch_arena_a
The final boss arena of a shattered future-tech megastructure: the Cradle Chamber at the very bottom, deep underground. A vast, wide, open circular combat floor of dark steel plating with subtle concentric inlay rings, completely empty, with no machine and no boss in it. Around the edge, a ring of tall alcoves and pillars, and four evenly spaced raised operator marker plinths at the arena rim, each with a dim holographic projector pad, left empty. At the far back, a huge closed cradle-like structure, a tall pod-shaped frame of curved steel ribs and gold filigree, sealed and dark, hinting that something is held inside. The walls are grimy industrial plating mixed with stainless steel, black hexagonal heat-tile panels and gold filigree, with faint cyan conduits. The floor is flat, open and evenly lit, with large clear areas where floor telegraphs would read easily. Dim, heavy, ominous lighting with a cold cyan and deep red undertone. Wide shot from a slightly raised camera, showing the whole floor. + style suffix

### kidnap_lounge_a
The Pairing Lounge at the very top of a shattered future-tech megastructure, the place where the opening kidnapping happens, shown as an empty environment just after the abduction. An elegant circular lounge of white and brushed stainless steel with ornate gold filigree and black hexagonal panels. In the centre, a circular display platform with eight tall portrait frames arranged in a ring; the frames are blank, dark and empty, with no images. One frame's spot on the platform is marked by a fading warm glow, and the floor around it is disturbed. On one wall, a katana rack with an empty slot, and a katana lying on the floor beneath it. A capture-drone docking ring hangs open from the ceiling above the centre. Tall panoramic windows show the rust-red sky and the shattered megastructure dropping away far below. The mood shifts from warm and romantic to cold and threatening: soft warm light fading, cold cyan and crimson shadows creeping in. Wide cinematic shot, empty room. + style suffix

### Cover suffix
"Stylized 3D anime key art, matching the rendering style of the hero reference: clean thin dark outlines, crisp two-tone cel shading, flat colours. Only the hero appears; no other people, no real people. No text, no letters, no title, no logos, no user interface, no QR codes, no links."
Hero sentence: "The hero is the same character as in the hero reference sheet: an adult man with short dark hair, a serious expression, dark charcoal and black tactical armour with small orange accents, and a katana carried on his back."
Skyline sentence: "Background: the Sector 1 Skybridge skyline of a shattered future-tech megastructure, a vast rust-red dusty sky, a tall launch tower with two long horizontal mechanical catcher arms, floating broken building fragments, and glowing cyan traversal lanes running along skybridges between the fragments."

### cover_wide_a (16:9)
Cover composition study, wide. [hero sentence] He stands in the right third of the frame, seen from a slightly low angle, three-quarter view, katana drawn and held low at his side, looking toward the viewer. [skyline sentence] The left half of the image is open rust-red sky and distant skyline, kept calm and uncluttered as empty space for a title to be added later. Strong readable silhouette, dramatic rim light. + cover suffix

### cover_vertical_a (3:4)
Cover composition study, vertical portrait format. [hero sentence] He stands in the lower half of the frame, centred, seen from a slightly low angle, katana drawn and resting on his shoulder, looking toward the viewer. [skyline sentence] The top third of the image is open rust-red sky, kept calm and uncluttered as empty space for a title to be added later. Strong readable silhouette, dramatic rim light. + cover suffix

### cover_capsule_a (4:3)
Cover composition study for a landscape capsule. [hero sentence] He is shown from the waist up on the right side of the frame, katana drawn and raised, looking toward the viewer, large and bold so he reads clearly as a small thumbnail. [skyline sentence] The left side is open rust-red sky, kept calm and uncluttered as empty space for a title to be added later. Bold simple shapes, strong silhouette, high contrast. + cover suffix

## Script-made images (Python/Pillow, no AI)
- cover-study/make_cover_crops.py produced:
  - `concept-art/world/2027-01-01/cover-study/cover_A_wide_630x500.png`: 16:9 wide cropped to 630×500 (source box x 353–1260, y 0–720), weighted to the right to keep the hero.
  - `concept-art/world/2027-01-01/cover-study/cover_B_capsule_630x500.png`: 4:3 capsule cropped to 630×500 (source box x 31–1120, y 0–864).
  - `concept-art/world/2027-01-01/cover-study/cover_C_vertical_on_630x500.png`: the 3:4 vertical scaled to 375×500 and centred on a 630×500 canvas. The sides are filled with a sky gradient sampled from the empty sky at the top of the vertical image, and the edges are feathered over 24 px. A first version extended the edge columns and left horizontal streaks, so it was replaced.
  - `concept-art/world/2027-01-01/cover-study/guide_A_wide_crop_box.png`, `concept-art/world/2027-01-01/cover-study/guide_B_capsule_crop_box.png`: cyan crop boxes drawn on the raws.
  - `concept-art/world/2027-01-01/cover-study/guide_A_wide_title_area.png`, `concept-art/world/2027-01-01/cover-study/guide_B_capsule_title_area.png`, `concept-art/world/2027-01-01/cover-study/guide_C_vertical_title_area.png`: a yellow title-area box and a thin cyan 5% safe margin drawn on each 630×500 crop.
  - `concept-art/world/2027-01-01/cover-study/cover_thumbnail_check.png`: the three crops at full size, 50% and 25%.
- `concept-art/world/2027-01-01/contact_sheet_key-locations_cover.png` and make_contact_key_cover.py: labelled contact sheet of the key locations, two references and the three 630×500 crops.
- No title text was added to any cover.

## GDD basis and filled gaps
- Printer: GDD §10.1 puts printers at the home base after the intro and at a checkpoint before each boss gate (and after each boss). overview.md beat 4 reaches "the printer checkpoint before the boss gate". The Sector 3 hub reuses the 05 gantry and layout in Crown Spire materials (midnight blue, white, gold; Astra's palette and the Sector 3 set). The alcove matches the small cyan alcove at the left base of the Sector 1 boss gate image, with a compact version of the same gantry. The GDD does not describe the printer's look, so the design comes from 05.
- Heptarch Engine: GDD §8.4 places it at "The Bottom: Cradle Chamber". It is a large four-armed war machine with a glowing core; its moves include a laser sweep with a line on the floor, a charge, a giant-scale core overdrive punch, and summoned adds from a hatch. §7.4 puts operator holograms at the arena's operator markers (four operators in the target build, five in the MVP). The arena is empty, with no boss, because Elf owns the boss design. The GDD gives no arena size or look, so the vast circular floor, the four plinths, the closed cradle at the back and the dark palette are my choices. I drew four plinths; the MVP would need five.
- Kidnapping: GDD §6.2 places it in the "Pairing Lounge" at the top of the megastructure, with eight portraits on a circular display. The other seven surround the chosen girl, the remaining rivals close a capture drone around her, and the hero's katana drops from a wall rack. The image shows the lounge just after the abduction, with no people: eight blank frames, the katana on the floor under an empty rack, and an open drone docking ring. The drone ring and the look of the lounge are my choices.
- Cover: the hero matches hero_pick_seed1102.png, set against the Sector 1 skyline. The GDD describes the hero with "hair over the eyes", but the brief says to match the pick, which shows his eyes, so the pick was followed. The 630×500 size comes from the itch checklist, not the GDD.

## Checks
- Every image was viewed. The kept environment images have no people. The covers show only the hero. There are no vehicles, brands, logos, text or QR codes.

# 2027-01-01: Placeholder character turnaround sheets

Placeholder turnarounds for the hero, the glaive warrior, and the stand-in robot. Nothing was committed to GitHub. No files from zurgace/placeholder-mmo were used.

## Tools

- Grok Bot built-in image generation, GenerateImage. Used for all turnaround generation after the compute-rule change. This tool does not expose a seed. 16:9 outputs are 1280x720 JPEG; 3:4 outputs are 864x1152 JPEG.
- FLUX 3 Klein, stable-diffusion.cpp sd-cli, commit bb5af6a (2026-12-15). One hero pass ran and finished. Settings: flux3-image-klein-Q8_0.gguf, Qwen3VL-4B-Instruct-Q8_0.gguf, flux2-vae.safetensors, reference edit, 16 steps, CFG 1, euler, 1664x1024, seed 5101. Started 08:21:26 ET, ended 08:24:21 ET, exit 0.
- The queued local glaive pass (seed 5201) was cancelled before it started. No further local jobs were started.
- Assembly on the box used Pillow only: crop, scale, masked paste, and canvas widening. Those steps are not generation passes.

## Reference images

- Hero: `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png`
- Glaive warrior: `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png`
- Stand-in robot: `concept-art/placeholders/2027-01-01/robot-standin/robot_pick_seed3101.png`

## Passes

A pass is one generation attempt, whether it produced a full sheet or a single view.

| Character | Passes | Cap | Result |
|---|---|---|---|
| Hero | 6 (1 local Klein + 5 cloud) | 7 | One cloud pass unused. Final is a composite using cloud pass 5 side. |
| Glaive warrior | 7 (cloud). Local pass cancelled before start, not counted. | 7 | Cap reached. Final is a composite using cloud pass 7 side. |
| Stand-in robot | 7 (cloud) | 7 | Cap reached. Final is a composite using the cloud pass 7 three-quarter. |

## Final sheets

- `concept-art/placeholders/2027-01-01/turnarounds/hero_turnaround.png`: cloud pass 1, with the side view replaced by the cloud pass 5 side view, scaled and pasted so the side sword follows the diagonal sheath angle of the other views.
- `concept-art/placeholders/2027-01-01/turnarounds/glaive_turnaround.png`: cloud pass 1, with the side view replaced by the cloud pass 7 side view (A-pose near arm, flat low boot). Back-view heel blocks were lowered with a Pillow column shift. The back view was shifted down 3 px and the three-quarter view up 5 px so the soles share one baseline.
- `concept-art/placeholders/2027-01-01/turnarounds/robot_turnaround.png`: cloud pass 1, with the side view replaced by a head swap (rounded head from cloud pass 4 on the A-pose body from cloud pass 3) and the three-quarter view replaced by the right-hand figure from cloud pass 7, which is more turned than cloud pass 5. The canvas was widened so neighbouring views do not overlap.

## What is still off

- Hero: the side-view sword from cloud pass 5 is diagonal and close to the sheath angle in the front, back and three-quarter views. It is still a little less steeply diagonal than the back-view sheath. The side sole sits a few pixels above the front sole. One pass remains unused because the sword angle was close enough not to risk a worse redraw. Local Klein pass 1 was not used.
- Glaive warrior: the side view is now in A-pose, with the near arm angled down and forward and no hanging far arm. The side boot is the flat low boot matching the front view. One glaive, no floating blades, empty hands. The back boots were lowered and are closer to flat, but still show small side tabs and a slightly blocky heel from behind. The three-quarter boots still have visible block heels and do not match the flat front boot. A Pillow heel fill was tried and rejected because it left a detached block. Soles are aligned to about y=678.
- Robot: the side view still has the near arm reaching forward and down, which is not the requested A-pose profile. Cloud pass 6 hung the arm almost straight down, and cloud pass 7's left figure is not a true profile and has both arms mostly down, so neither replaced the side. Side fingers are separated but five are hard to count. The back soles already match the front soles (about y=661); the side soles sit about 8 px lower. The three-quarter view from pass 7 is more turned than the previous nearly frontal view, but it is still short of a clear 45-degree turn.

## Cloud prompt files

- prompts/hero_cloud_p1.txt, reference hero pick seed 1102, 16:9, output attempts/hero_cloud_pass1.jpg
- prompts/hero_cloud_p2.txt, references hero pick seed 1102 and cloud pass 1, 16:9, output attempts/hero_cloud_pass2.jpg, rejected
- prompts/hero_cloud_p3_side.txt, references hero pick seed 1102 and cloud pass 1, 3:4, output attempts/hero_cloud_pass3_side.jpg, used in the final hero sheet
- prompts/glaive_cloud_p1.txt, reference glaive pick seed 2201, 16:9, output attempts/glaive_cloud_pass1.jpg, used as the final glaive sheet
- prompts/robot_cloud_p1.txt, reference robot pick seed 3101, 16:9, output attempts/robot_cloud_pass1.jpg, base of the final robot sheet
- prompts/robot_cloud_p2.txt, references robot pick seed 3101 and cloud pass 1, 16:9, output attempts/robot_cloud_pass2.jpg, rejected
- prompts/robot_cloud_p3_side.txt, references robot pick seed 3101 and cloud pass 1, 3:4, output attempts/robot_cloud_pass3_side.jpg
- prompts/robot_cloud_p4_side.txt, references robot pick seed 3101 and cloud pass 1, 3:4, output attempts/robot_cloud_pass4_side.jpg
- prompts/robot_cloud_p5_threequarter.txt, references robot pick seed 3101, attempts/robot_side_headswap.png and attempts/robot_cloud_composite.png, 3:4, output attempts/robot_cloud_pass5_threequarter.jpg

## Prompt text

### prompts/glaive_cloud_p1.txt

Character turnaround model sheet of the same adult woman shown in the reference image, drawn in the same clean cel-shaded anime style. One wide image with four full-body orthographic views side by side, evenly spaced, left to right: front view, left-facing side view in true profile, back view, three-quarter front view. Same A-pose in every view: standing upright, arms straight and angled about 35 degrees down from horizontal, away from the body, hands open and empty, feet shoulder-width apart. Same scale in all views; the top of the head, eyes, chin, waist, knees and soles of the feet line up at the same heights across all four views.
She is a clearly adult woman in her late twenties with a clear hourglass figure, narrow waist and full hips, mature face, long black hair in a high ponytail with a small gold hair ornament and long strands framing her face.
Outfit identical in every view: ornate futuristic armour inspired by ancient Chinese armour, deep crimson with gold trim; fitted crimson bodysuit with long sleeves fully covering torso, arms and legs; high crimson collar with gold lines; layered crimson shoulder armour plates with gold edges on both shoulders; fitted crimson breastplate and corset with gold scrollwork; gold ornamental belt plate at the waist; layered crimson plated skirt panels with gold trim over the hips at front and sides and a long crimson back panel with gold trim; crimson forearm guards with gold edges; tall crimson armoured boots with gold-trimmed knee guards and gold toe caps.
Weapon: she carries exactly one glaive, a long pole with a curved silver blade, strapped diagonally across her back. Her hands are empty and hold nothing. There are no loose or floating blades anywhere in the image. In the back view the whole glaive is visible strapped diagonally across her back; in the side view the glaive is visible on her back; in the front view only the blade tip and shaft ends may peek past her silhouette.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients. Plain light grey background. No text, no labels, no extra objects.

### prompts/glaive_framework_queued_not_run.txt

Using the reference character, draw a character turnaround model sheet of this same adult woman on one wide image. Show four full-body orthographic views side by side, evenly spaced, from left to right: front view, left-facing side view in true profile, back view, and three-quarter front view. Every view has the same A-pose: standing upright, arms held straight and angled about 35 degrees down from horizontal, away from the body, hands open and empty, feet shoulder-width apart. All four views have the same scale, and the top of the head, the eyes, the chin, the waist, the knees and the soles of the feet line up at the same heights across all views.

Keep her design exactly as in the reference. She is a clearly adult woman in her late twenties with a clear hourglass figure, a narrow waist and full hips, and a mature face. Her long black hair is tied in a high ponytail with a small gold hair ornament, with long strands framing her face.

Outfit, the same in every view:
- Ornate futuristic armour inspired by ancient Chinese armour, deep crimson with gold trim.
- A fitted crimson bodysuit with long sleeves that fully covers her torso, arms and legs.
- A high crimson collar with gold lines.
- Layered crimson shoulder armour plates with gold edges on both shoulders.
- A fitted crimson breastplate and corset section with gold scrollwork trim.
- A gold ornamental belt plate at the waist.
- Layered crimson plated skirt panels with gold trim hanging over the hips at the front and sides, and a long crimson back panel with gold trim.
- Crimson forearm guards with gold edges on both forearms.
- Tall crimson armoured boots with gold-trimmed knee guards and gold toe caps.

Weapon: she carries exactly one glaive, a long pole with a curved silver blade, strapped diagonally across her back. Her hands are empty and hold nothing. Remove the two stray blades that float beside her in the reference, so there are no loose or floating weapons anywhere. In the front view the glaive blade and the end of the shaft may show past her shoulders and hips. In the back view the whole glaive is visible strapped diagonally across her back. In the side view the glaive is visible on her back.

Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Plain light grey background. No text, no labels, no extra objects.

### prompts/hero_cloud_p1.txt

Character turnaround model sheet of the same adult man shown in the reference image, drawn in the same clean cel-shaded anime style. One wide image with four full-body orthographic views side by side, evenly spaced, left to right: front view, left-facing side view in true profile, back view, three-quarter front view. Same A-pose in every view: standing upright, arms straight and angled about 35 degrees down from horizontal, away from the body, hands open and empty, feet shoulder-width apart. Same scale in all views; the top of the head, eyes, chin, waist, knees and soles of the feet line up at the same heights across all four views.
He is a clearly adult man in his late twenties, jacked V-shaped build with broad shoulders, wide chest and narrow waist, mature face with a firm jaw, short dark brown hair swept back.
Outfit identical in every view: sleek dark charcoal sci-fi combat suit with a high stiff collar covering the neck; dark grey chest plate with a small amber vertical stripe near the collar and a darker abdominal plate below; dark grey shoulder armour plates on both shoulders; dark segmented forearm guards on both forearms with bare fingers; black utility belt with pouches on both hips; dark grey fitted trousers with a black strap around each thigh; dark knee guards on both knees; tall dark armoured boots with shin guards.
One katana-style blade in a dark sheath strapped diagonally across his back, the wrapped hilt rising above his shoulder on the viewer's right in the front view; in the back view the sheath and hilt are fully visible across his back; in the side view the hilt shows behind his shoulder.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients. Plain light grey background. No text, no labels, no extra objects.

### prompts/hero_cloud_p2.txt

The first reference image is the approved front design of an adult man. The second reference image is a turnaround sheet of him with four views: front, left-facing side profile, back, three-quarter. Redraw that turnaround sheet, keeping the front, back and three-quarter views as they are, and fix the left-facing side profile view so it matches the others:
- In the side profile view, his arm is held straight and angled about 35 degrees down from horizontal, away from the body, exactly like the A-pose in the front, back and three-quarter views, instead of hanging straight down.
- In the side profile view, the sheathed katana-style blade on his back is diagonal, slanting from the hilt above his shoulder down toward his opposite hip, the same diagonal as in the back view, instead of vertical.
- Keep the side view's head, outfit and heights the same as the other views.
Four full-body views side by side, same scale, head top, eyes, chin, waist, knees and feet aligned across views. Same outfit: dark charcoal sci-fi combat suit, high collar, dark grey chest plate with small amber stripe, shoulder plates, segmented forearm guards, black utility belt with pouches, dark grey trousers with thigh straps, knee guards, tall armoured boots. Hands empty. Clearly adult man. Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, no text, no labels.

### prompts/hero_cloud_p3_side.txt

Single full-body character view for a model sheet: the same adult man as in the reference images, seen from his left side in a true side profile, facing left. He stands in an A-pose: his arm is straight and angled about 35 degrees down from horizontal, held out in front of his body toward the left, away from the torso, hand open and empty. Do not let the arm hang straight down.
He is a clearly adult man in his late twenties, athletic V-shaped build, mature face, short dark brown hair swept back. Outfit: dark charcoal sci-fi combat suit with a high stiff collar; dark grey chest plate; dark grey shoulder armour; dark segmented forearm guard with bare fingers; black utility belt with a pouch; dark grey trousers with a black thigh strap; dark knee guard; tall dark armoured boot with shin guard.
One katana-style blade in a dark sheath carried on his back, diagonal: the wrapped hilt rises above and behind his shoulder, and the sheath slants down and back toward his hip. The sword is on his back, not in his hand.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text.

### prompts/hero_framework_pass1.txt

Using the reference character, draw a character turnaround model sheet of this same adult man on one wide image. Show four full-body orthographic views side by side, evenly spaced, from left to right: front view, left-facing side view in true profile, back view, and three-quarter front view. Every view has the same A-pose: standing upright, arms held straight and angled about 35 degrees down from horizontal, away from the body, hands open and empty, feet shoulder-width apart. All four views have the same scale, and the top of the head, the eyes, the chin, the waist, the knees and the soles of the feet line up at the same heights across all views.

Keep his design exactly as in the reference. He is a clearly adult man in his late twenties with a jacked V-shaped build, broad shoulders, a wide chest and a narrow waist, and a mature face with a firm jaw. His short dark brown hair is swept back.

Outfit, the same in every view:
- A sleek dark charcoal sci-fi combat suit with a high stiff collar that covers the neck.
- A dark grey chest plate with a small amber vertical stripe near the collar, and a darker abdominal plate below it.
- Dark grey shoulder armour plates on both shoulders.
- Dark segmented forearm guards on both forearms, with the fingers bare.
- A black utility belt with pouches on both hips.
- Dark grey fitted trousers with a black thigh strap around each thigh and panel lines on the thighs.
- Dark knee guards on both knees.
- Tall dark armoured boots with shin guards, reaching just below the knees.
- One katana-style blade in a dark sheath strapped diagonally across his back, with the wrapped hilt rising above his shoulder on the viewer's right in the front view. In the back view the sheath and hilt are fully visible across his back. In the side view the hilt shows behind his shoulder.

Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Plain light grey background. No text, no labels, no extra objects.

### prompts/robot_cloud_p1.txt

Character turnaround model sheet of the same humanoid robot shown in the reference image, drawn in the same clean cel-shaded anime style. One wide image with four full-body orthographic views side by side, evenly spaced, left to right: front view, left-facing side view in true profile, back view, three-quarter front view. Same A-pose in every view: standing upright, arms straight and angled about 35 degrees down from horizontal, away from the body, hands open and empty with fingers spread apart, feet shoulder-width apart. Same scale in all views; the top of the head, the visor, the chin, the waist, the knees and the soles of the feet line up at the same heights across all four views.
A sleek minimalist humanoid robot with adult human proportions, about seven heads tall, neutral athletic build. Glossy white shell panels and matte black shell panels over dark grey mechanical joints. Smooth faceless rounded helmet head with swept side fins, black visor with a single soft glowing cyan horizontal line. White chest plate divided into a few simple sections, black shoulder caps, dark grey mechanical midsection and hips with a light grey hip plate. White arm and leg shells with dark grey elbow and knee joints. Articulated hands with five clearly separated fingers, each finger distinct, open and empty. Flat armoured feet. No weapons, no logos, no text, no symbols.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients. Plain light grey background. No text, no labels, no extra objects.

### prompts/robot_cloud_p2.txt

The first reference image is the approved front design of a humanoid robot. The second reference image is a turnaround sheet of it with four views: front, left-facing side profile, back, three-quarter. Redraw that turnaround sheet, keeping the front, back and three-quarter views as they are, and fix the left-facing side profile view:
- In the side profile view the head is a smooth rounded helmet, the same rounded shape as in the other views, with the black visor and cyan line wrapping around the front of the face. It must not be pointed, beak-shaped or wedge-shaped.
- In every view, each hand is an open robotic hand with five clearly separated fingers: four fingers and a thumb, with visible gaps between the fingers.
Four full-body views side by side, same A-pose with arms angled about 35 degrees down from horizontal, same scale, head top, visor, chin, waist, knees and feet aligned across views. Glossy white shell panels, matte black panels, dark grey mechanical joints, no weapons, no logos, no text. Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, no labels.

### prompts/robot_cloud_p3_side.txt

Single full-body character view for a model sheet: the same humanoid robot as in the reference images, seen from its left side in a true side profile, facing left. Standing in an A-pose, arm straight and angled about 35 degrees down from horizontal, away from the body, hand open.
The head is a smooth rounded helmet seen from the side: a rounded dome at the back and top, and the front of the face is a gently curved black visor with a cyan line, rounded, not pointed, not beak-shaped, not wedge-shaped. Match the rounded head shape of the front view in the references.
Body: glossy white shell panels, matte black panels, dark grey mechanical joints, white chest shell, dark grey midsection, white limbs with dark grey elbow and knee joints, flat armoured feet. The hand is open with separated fingers.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text, no logos.

### prompts/robot_cloud_p4_side.txt

Single full-body character view for a model sheet: the same humanoid robot as in the first reference image, seen from its left side in a true side profile, facing left. Standing in an A-pose, arm straight and angled about 35 degrees down from horizontal, away from the body, hand open with separated fingers.
Head shape: copy the head from the first reference image exactly, turned to side view. It is a smooth, round, egg-shaped helmet, like a rounded ball, with a gently curved front. The black visor is a curved band across the front of the round head, with a cyan line. The back of the head is round. There is no point, no beak, no wedge, no crest and no fin sticking out at the back or front.
Body: glossy white shell panels, matte black panels, dark grey mechanical joints, white chest shell, dark grey midsection, white limbs with dark grey elbow and knee joints, flat armoured feet.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text, no logos.

### prompts/robot_cloud_p5_threequarter.txt

Single full-body character view for a model sheet: the same humanoid robot as in the reference images, seen from the front at a three-quarter angle, turned slightly toward the viewer's left. Standing in an A-pose, arms straight and angled about 35 degrees down from horizontal, away from the body, hands open and empty.
Head: a smooth round dome helmet, like a rounded ball, matching the rounded side-profile head in the second reference image. The black visor wraps the front of the round head with a thin cyan line. The back and top of the helmet are smoothly rounded. No pointed crest, no fin, no wedge and no beak at the back of the head.
Hands: both hands clearly show five separated fingers each, four fingers and a thumb, with visible gaps between the fingers.
Body: glossy white shell panels, matte black panels, dark grey mechanical joints, white chest shell, dark grey midsection, white limbs with dark grey elbow and knee joints, flat armoured feet.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text, no logos.

## Continuation after the 8:29 AM ET review

Cloud GenerateImage only. No local jobs.

New cloud passes:
- Glaive cloud passes 2, 3, 4, 5, 6 and 7. Pass 4 generated a side and a back together and counts as one pass. Pass 7 side is the side used in the final.
- Hero cloud passes 4 and 5, both side views. Pass 5 side is used in the final. Pass count is 6 of 7.
- Robot cloud pass 6 (side) and cloud pass 7 (side and three-quarter together, one pass). Pass 7 three-quarter is used. Pass count is 7 of 7.

Pillow edits after those passes are not counted as passes.

### New prompt files

- prompts/glaive_cloud_p2_side.txt, output attempts/glaive_cloud_pass2_side.jpg
- prompts/glaive_cloud_p3_side.txt, output attempts/glaive_cloud_pass3_side.jpg
- prompts/glaive_cloud_p4_side_back.txt, output attempts/glaive_cloud_pass4_side_back.jpg
- prompts/glaive_cloud_p5_side.txt, output attempts/glaive_cloud_pass5_side.jpg
- prompts/glaive_cloud_p6_side.txt, output attempts/glaive_cloud_pass6_side.jpg
- prompts/glaive_cloud_p7_side.txt, output attempts/glaive_cloud_pass7_side.jpg, used in `concept-art/placeholders/2027-01-01/turnarounds/glaive_turnaround.png`
- prompts/hero_cloud_p4_side.txt, output attempts/hero_cloud_pass4_side.jpg
- prompts/hero_cloud_p5_side.txt, output attempts/hero_cloud_pass5_side.jpg, used in `concept-art/placeholders/2027-01-01/turnarounds/hero_turnaround.png`
- prompts/robot_cloud_p6_side.txt, output attempts/robot_cloud_pass6_side.jpg
- prompts/robot_cloud_p7_side_tq.txt, output attempts/robot_cloud_pass7_side_tq.jpg, three-quarter used in `concept-art/placeholders/2027-01-01/turnarounds/robot_turnaround.png`

References stayed the picked fronts listed above, plus earlier sheet crops used as edit references where a prompt says so.

### prompts/glaive_cloud_p2_side.txt

Single full-body character view for a model sheet: the same adult woman as in the reference images, seen from her left side in a true side profile, facing left. She stands in an A-pose: the near arm is straight and angled down and away from the body, about 40 degrees down from horizontal, held out in front of her toward the left, clearly separated from her torso and hip, hand open and empty. Her arm must not hang straight down.
She is a clearly adult woman in her late twenties with an hourglass figure, mature face, long black hair in a high ponytail with a small gold hair ornament.
Outfit: ornate futuristic armour inspired by ancient Chinese armour, deep crimson with gold trim; fitted crimson long-sleeved bodysuit; high crimson collar; layered crimson shoulder plates with gold edges; crimson breastplate and corset with gold trim; gold belt plate; layered crimson plated skirt panels with gold trim over the hips and a long crimson back panel; crimson forearm guards with gold edges.
Boots: tall crimson armoured boots with gold-trimmed knee guards, matching the front view in the second reference image: a flat sole and a low, almost flat heel, not a high heel or block heel.
Weapon: exactly one glaive, a long pole with a curved silver blade, strapped diagonally across her back, visible behind her. No loose or floating blades. Hands empty.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text.

### prompts/glaive_cloud_p3_side.txt

Single full-body character view for a model sheet: the same adult woman as in the first reference image, seen from her left side in a true side profile, facing left.
A-pose: both arms are in the A-pose. The near arm is straight and angled down and forward, about 40 degrees down from horizontal, held out in front of her toward the left, separated from the torso, hand open and empty. The far arm is in the same A-pose, angled down and forward at the same angle, so in profile it is mostly hidden behind the near arm and the body. Neither arm hangs straight down beside the hip.
She is a clearly adult woman in her late twenties, hourglass figure, mature face, long black hair in a high ponytail with a small gold hair ornament.
Outfit: deep crimson futuristic armour with gold trim, fitted crimson long-sleeved bodysuit, high crimson collar, layered crimson shoulder plates with gold edges, crimson breastplate with gold trim, gold belt plate, layered crimson plated skirt panels with gold trim, long crimson back panel, crimson forearm guards.
Boots: copy the boots from the front view of the second reference image. They are flat ankle-to-knee boots with a flat sole sitting level on the ground and only a very low, thin heel, almost no heel. Draw the boot in side profile with that same flat sole and low heel. Do not draw a block heel or a high heel.
Weapon: exactly one glaive strapped diagonally across her back, visible behind her. No floating blades. Hands empty.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text.

### prompts/glaive_cloud_p4_side_back.txt

Two full-body views of the same adult woman as in the reference images, side by side on one wide image, same scale, soles on the same baseline, plain light grey background.
Left figure: true left side profile, facing left. A-pose in profile: the near arm is straight and angled down and forward, about 40 degrees down from horizontal, held out in front of her body toward the left, with a clear gap between the arm and her torso, hand open and empty. The other arm is in the same A-pose and is hidden behind the near arm and the body, so only one arm is visible. No arm hangs straight down beside the hip, and no arm sticks out backward.
Right figure: back view, seen from directly behind, A-pose, both arms straight and angled about 35 degrees down from horizontal, away from the body, hands empty. Exactly one glaive strapped diagonally across her back.
Both figures: clearly adult woman, hourglass figure, long black high ponytail with gold ornament, deep crimson futuristic armour with gold trim, layered crimson shoulder plates, crimson skirt panels with gold trim, crimson forearm guards.
Boots on both figures: the same boot as the front-view boot crop in the third reference image. Tall crimson boots with gold trim and a gold chevron near the ankle. The sole is flat and level on the ground from toe to heel. The heel is very low and flat, the same height as the sole, with no raised block heel and no high heel. In the back view the heel is flat and low, not a raised heel block.
Clean thin dark outlines, crisp two-tone cel shading, no text, no labels.

### prompts/glaive_cloud_p5_side.txt

Edit the first reference image, which is a left-facing side profile of an adult woman in crimson and gold armour.
Keep the same character, the same left profile, the same near arm, the same single glaive on her back, the same outfit, the same proportions and the same plain light grey background.
Change only these two things:
1. Remove the far arm that hangs straight down beside her hip and thigh. That hanging arm and its hand must disappear completely, replaced by the skirt, thigh and grey background that belong there. Only the near arm stays visible. The near arm stays in the A-pose, straight, angled down and forward about 35 to 45 degrees down from horizontal, held out in front of her body, hand open and empty.
2. Replace both boots with the flat low boot from the second reference image, shown from the side. The boot is tall crimson with gold trim and a gold chevron. The sole is flat and level from the toe all the way to the back of the heel. There is no raised block heel and no high heel: the back of the sole sits at the same height as the front of the sole, like a flat shoe.
Full body from head to toe, one figure only, clean cel shading, no text.

### prompts/glaive_cloud_p6_side.txt

Same adult woman, same left-facing side profile, same crimson and gold armour, same single glaive strapped on her back, same plain light grey background as the first reference image.
She is in an A-pose. Her near arm reaches forward and down in front of her torso, angled about 40 degrees below horizontal, hand open and empty. This near arm is already correct in the reference; keep it.
There must be exactly one arm and exactly one hand in the picture. Do not draw the other arm. Do not draw a second hand resting on the skirt or thigh. The area over the skirt at her hip and thigh is only the patterned crimson skirt, with no hand and no forearm on it.
Boots: flat ankle boots with a level sole and almost no heel, matching the second reference. The sole under the heel is the same height as the sole under the toe. No block heel.
Full body, head to toe, one character, clean cel shading, no text.

### prompts/glaive_cloud_p7_side.txt

The first reference is a left-facing side profile of an adult woman in crimson and gold armour. Keep her exactly: same face, ponytail, one glaive on her back, same near arm in A-pose angled down and forward, empty hand, same flat low boots with a level sole and almost no heel, same plain light grey background.
She has only one visible arm. Do not add a second arm or a second hand.
The skirt over her hip and thigh was patched and looks duplicated and messy. Redraw that hip skirt so it is one clean skirt panel matching the original skirt design in the second reference: layered crimson plates with gold trim, continuous and natural, with no extra arm, no hand, and no duplicated panel seam.
Full body, one figure, clean cel shading, no text.

### prompts/hero_cloud_p4_side.txt

Single full-body character view for a model sheet: the same adult man as in the reference images, seen from his left side in a true side profile, facing left. He stands in an A-pose: the near arm is straight and angled about 35 degrees down from horizontal, held out in front of his body toward the left, away from the torso, hand open and empty.
He is a clearly adult man in his late twenties, athletic V-shaped build, mature face, short dark brown hair swept back. Outfit: dark charcoal sci-fi combat suit with a high stiff collar; dark grey chest plate with a small amber stripe; dark grey shoulder armour; dark segmented forearm guard with bare fingers; black utility belt with pouches; dark grey trousers with a black thigh strap; dark knee guard; tall dark armoured boot with shin guard.
Sword: one katana-style blade in a dark sheath strapped on his back. The sheath lies at a strong diagonal, the same angle as in the back view of the second reference image: the wrapped hilt is high behind his shoulder and the sheath slants down and backward at about 30 degrees from vertical, so the lower end of the sheath sticks out behind his hip and thigh. It is not upright or vertical.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text.

### prompts/hero_cloud_p5_side.txt

Single full-body character view for a model sheet: the same adult man as in the reference images, seen from his left side in a true side profile, facing left. A-pose: the near arm is straight and angled about 35 degrees down from horizontal, held out in front of his body toward the left, hand open and empty.
Clearly adult man, late twenties, athletic build, short dark brown hair swept back. Dark charcoal sci-fi combat suit, high stiff collar, dark grey chest plate, shoulder armour, segmented forearm guard, black utility belt with pouches, dark grey trousers with thigh strap, knee guard, tall dark armoured boot.
Sword angle: match the diagonal of the sheathed sword in the back view of the second reference image. On his back, the dark sheath is strongly slanted, about 35 degrees away from vertical. The wrapped hilt rises high behind and above his shoulder, and the sheath runs diagonally down and backward, crossing behind his back, with the lower tip of the sheath sticking out well behind his buttocks and upper thigh. The sheath is clearly tilted, not upright.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text.

### prompts/robot_cloud_p6_side.txt

Single full-body character view for a model sheet: the same humanoid robot as in the reference images, seen from its left side in a true side profile, facing left.
Pose: A-pose in profile. The near arm hangs down beside the body and is angled only slightly outward and forward, about 35 degrees down from horizontal, so the hand ends a little in front of the thigh, near the hip-to-thigh area, not reaching forward. The arm is mostly downward, relaxed, matching the arm angle of the front view in the second reference image. Do not stretch the arm straight out in front.
Hand: the open hand clearly shows five separated fingers, four fingers and a thumb, with visible gaps between them.
Head: smooth round egg-shaped helmet, rounded back, black visor with a cyan line, no point or crest.
Body: glossy white shell panels, matte black panels, dark grey mechanical joints, white chest shell, dark grey midsection, white limbs with dark grey elbow and knee joints, flat armoured feet.
Clean thin dark outlines, crisp two-tone cel shading, plain light grey background, full body from head to feet, character centred, no text, no logos.

### prompts/robot_cloud_p7_side_tq.txt

Two full-body views of the same humanoid robot as in the reference images, side by side on one image, same scale, feet on the same baseline, plain light grey background.
Left figure: true left side profile, facing left. A-pose seen from the side: the near arm is angled down and outward, about 40 degrees down from horizontal, held away from the torso so there is a visible gap between the arm and the body, hand ending around the upper thigh and in front of it. The arm is not hanging straight down and is not reaching straight forward. The open hand shows five clearly separated fingers, four fingers and a thumb, with gaps between them. Head is a smooth round helmet with a black visor and cyan line, rounded back, no crest.
Right figure: three-quarter view turned about 45 degrees toward the viewer's left, a true three-quarter turn. One shoulder is closer and larger, the other shoulder is partly turned away, the chest is seen at an angle, and the head is turned 45 degrees so the visor is seen at an angle, not straight on. A-pose, arms angled about 35 degrees down from horizontal, away from the body. Both hands show five clearly separated fingers.
Design: glossy white shell panels, matte black panels, dark grey mechanical joints, white chest shell, dark grey midsection, white limbs, flat armoured feet. Clean thin dark outlines, crisp two-tone cel shading, no text, no logos.
- 2027-01-01: docs/design/sector1-encounters-spec.md (Grok Bot, Jam Game & Boss Designer) and docs/audio/unity-audio-integration.md (Grok Bot, Jam Audio & Trailer Producer), planning docs written by AI.

# 2027-01-01: Feminine robot turnaround sheets

Tool: Grok Bot built-in cloud image generation (GenerateImage). ImageMagick, Pillow and numpy were used to crop views, match backgrounds, scale figures, align sole baselines, assemble the sheets, and make the local heel edits described below. Nothing was committed.

## References

- Combat: `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
- Assault: `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
- Infiltrator: `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`

## Passes

- Combat: 7 of 7. All four views come from pass 6. The front feet were replaced with the pass 6 three-quarter boot and its mirror image, using Pillow.
- Assault: 7 of 7. Final assembled from pass 1 front, back and three-quarter, plus the pass 4 side view.
- Infiltrator: 7 of 7. Final assembled from the pass 7 front, the pass 3 side view, and pass 1 back and three-quarter.

## Finals

- `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/combat_turnaround.png`
- `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/assault_turnaround.png`
- `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/infiltrator_turnaround.png`

Assembly: each chosen view was cropped, its background shifted to light grey (239,239,239), scaled so the figure height matches, and placed on the 1920x1080 canvas.

## Remaining differences

- Combat: the side-view arm hangs down beside the body. The transferred front boots point outward and have a minor discontinuity in the ankle panel lines. The two feet in the three-quarter view sit at slightly different heights.
- Assault: the side-view arm now points outward toward the viewer and down, but it is strongly foreshortened and the elbow looks slightly bent. The cable ponytail hangs down the back in the side and back views.
- Infiltrator: each front foot has one heel, matching the other views more closely. The left front heel ends a few pixels above the toe baseline. The side-view arm is angled down and behind the body, and the side view sits slightly higher than the other views.

## Correction passes

REX MODE asked for further corrections up to the cap of seven passes per character. Eight additional cloud GenerateImage passes were run. Nothing was committed.

- Infiltrator pass 6 produced a single heel on each foot, but the shoes looked nearly flat and were not used. Infiltrator pass 7 produced one heel per front foot. The complete pass 7 front figure replaced the previous front figure because compositing only its lower legs left visible seams on the calves. It was scaled to the same height, and both heels were lengthened toward the toe baseline. The other three views are pixel-identical to the previous final.
- Combat pass 6 restored the thicker thighs and fuller hips in all four views. Combat pass 7 front still mostly hid the heels and was not used. The combat final uses one three-quarter boot from pass 6, and a mirrored copy, for its front feet.
- Assault passes 5 and 6 showed the side arm hanging down and were not used. Assault pass 7 was similar to pass 4, whose arm was slightly better proportioned, so pass 4 was used.
- Previous finals are preserved in `infiltrator_before_heel_fix.png` (not committed), `combat_before_pass6.png` (not committed) and `assault_before_pass4.png` (not committed).

## Generation log

### Pass 1 — combat — `combat_pass1_sheet.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`

Prompt:

Character turnaround model sheet of the original adult feminine white-and-black combat android from the reference: a bob-shaped white helmet with a glossy black face visor and one thin cyan horizontal line, glossy white shell panels with black joint panels, white heel-shaped mechanical feet, thick thighs and full rounded hips. Preserve the reference design exactly: helmet, colours, panel lines, heel feet and body proportions, including the shoulder width, chest, waist, thick thighs and full hips. Every view uses the exact same neutral rigging A-pose: standing upright, both arms straight and angled about 40 degrees down and away from the torso, elbows straight, both hands open and empty with five clearly separated fingers, feet shoulder-width apart, head facing the same direction as the body. Do not put a hand on the hip. Do not let an arm hang straight down or reach forward. A single wide orthographic character turnaround sheet showing the same character four times, side by side from left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter view turned about 45 degrees toward the viewer's left. All four figures are the same scale, standing on one shared ground line, with the tops of the heads, the waists, the knees and the soles aligned at the same heights. Orthographic, no perspective, no floor shadow. Plain light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no labels, no logos.

### Pass 1 — assault — `assault_pass1_sheet.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`

Prompt:

Character turnaround model sheet of the original adult feminine grey-and-crimson assault robot from the reference: a crimson masked head, moderate crimson shoulder armour, grey and crimson shell panels, blocky crimson-and-grey heel feet, thick thighs and full rounded hips, and a long mechanical cable ponytail in crimson and grey. Preserve the reference design exactly: helmet, colours, panel lines, heel feet and body proportions, including the shoulder width, chest, waist, thick thighs and full hips. Every view uses the exact same neutral rigging A-pose: standing upright, both arms straight and angled about 40 degrees down and away from the torso, elbows straight, both hands open and empty with five clearly separated fingers, feet shoulder-width apart, head facing the same direction as the body. Do not put a hand on the hip. Do not let an arm hang straight down or reach forward. A single wide orthographic character turnaround sheet showing the same character four times, side by side from left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter view turned about 45 degrees toward the viewer's left. All four figures are the same scale, standing on one shared ground line, with the tops of the heads, the waists, the knees and the soles aligned at the same heights. Orthographic, no perspective, no floor shadow. Plain light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no labels, no logos. In the side view and the back view, the cable ponytail hangs straight down the back of the head and along the back.

### Pass 1 — infiltrator — `infiltrator_pass1_sheet.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`

Prompt:

Character turnaround model sheet of the original adult feminine matte black-and-gold infiltrator android from the reference: a black mask-like face plate with gold edging and two small swept-back head fins, matte black shell panels with thin gold seam lines, black high-heel mechanical feet with gold trim, thick thighs and full rounded hips. Preserve the reference design exactly: helmet, colours, panel lines, heel feet and body proportions, including the shoulder width, chest, waist, thick thighs and full hips. Every view uses the exact same neutral rigging A-pose: standing upright, both arms straight and angled about 40 degrees down and away from the torso, elbows straight, both hands open and empty with five clearly separated fingers, feet shoulder-width apart, head facing the same direction as the body. Do not put a hand on the hip. Do not let an arm hang straight down or reach forward. A single wide orthographic character turnaround sheet showing the same character four times, side by side from left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter view turned about 45 degrees toward the viewer's left. All four figures are the same scale, standing on one shared ground line, with the tops of the heads, the waists, the knees and the soles aligned at the same heights. Orthographic, no perspective, no floor shadow. Plain light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no labels, no logos.

### Pass 2 — combat — `combat_pass2_side.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
- `combat_pass1_sheet.jpg` (not committed)

Prompt:

Single full-body orthographic LEFT-FACING SIDE VIEW, true profile, of the original adult feminine white-and-black combat android from the reference: a bob-shaped white helmet with a glossy black face visor and one thin cyan horizontal line, glossy white shell panels with black joint panels, white heel-shaped mechanical feet, thick thighs and full rounded hips. The first reference is the approved design; the second is the current turnaround sheet, whose side view is wrong because the arm hangs straight down. Draw only this one side view, facing left. Neutral rigging A-pose: the near arm is straight and angled about 40 degrees downward and outward, clearly separated from the torso, so there is a visible gap between the arm and the body. The arm must not hang straight down and must not reach forward. The hand is open and empty with separated fingers, pointing down and outward. Feet together in profile, standing on the heel-shaped mechanical feet. Preserve helmet, colours, panel lines, heel feet, thick thighs and full hips. Plain light grey background, clean thin dark outlines, crisp two-tone cel shading. Entire character visible from head to feet. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no logos.

### Pass 2 — assault — `assault_pass2_side.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
- `assault_pass1_sheet.jpg` (not committed)

Prompt:

Single full-body orthographic LEFT-FACING SIDE VIEW, true profile, of the original adult feminine grey-and-crimson assault robot from the reference: a crimson masked head, moderate crimson shoulder armour, grey and crimson shell panels, blocky crimson-and-grey heel feet, thick thighs and full rounded hips, and a long mechanical cable ponytail in crimson and grey. The first reference is the approved design; the second is the current turnaround sheet, whose side view is wrong because the arm hangs straight down. Draw only this one side view, facing left. Neutral rigging A-pose: the near arm is straight and angled about 40 degrees downward and outward, clearly separated from the torso, so there is a visible gap between the arm and the body. The arm must not hang straight down and must not reach forward. The hand is open and empty with separated fingers, pointing down and outward. Feet together in profile, standing on the heel-shaped mechanical feet. Preserve helmet, colours, panel lines, heel feet, thick thighs and full hips. Plain light grey background, clean thin dark outlines, crisp two-tone cel shading. Entire character visible from head to feet. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no logos. The cable ponytail hangs straight down the back of the head, behind the torso.

### Pass 2 — infiltrator — `infiltrator_pass2_side.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
- `infiltrator_pass1_sheet.jpg` (not committed)

Prompt:

Single full-body orthographic LEFT-FACING SIDE VIEW, true profile, of the original adult feminine matte black-and-gold infiltrator android from the reference: a black mask-like face plate with gold edging and two small swept-back head fins, matte black shell panels with thin gold seam lines, black high-heel mechanical feet with gold trim, thick thighs and full rounded hips. The first reference is the approved design; the second is the current turnaround sheet, whose side view is wrong because the arm hangs straight down. Draw only this one side view, facing left. Neutral rigging A-pose: the near arm is straight and angled about 40 degrees downward and outward, clearly separated from the torso, so there is a visible gap between the arm and the body. The arm must not hang straight down and must not reach forward. The hand is open and empty with separated fingers, pointing down and outward. Feet together in profile, standing on the heel-shaped mechanical feet. Preserve helmet, colours, panel lines, heel feet, thick thighs and full hips. Plain light grey background, clean thin dark outlines, crisp two-tone cel shading. Entire character visible from head to feet. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no logos.

### Pass 3 — combat — `combat_pass3_sheet.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
- `combat_pass2_side.jpg` (not committed)

Prompt:

Character turnaround model sheet of the original adult feminine white-and-black combat android from the reference: a bob-shaped white helmet with a glossy black face visor and one thin cyan horizontal line, glossy white shell panels with black joint panels, white heel-shaped mechanical feet, thick thighs and full rounded hips. Copy the approved body proportions from the first reference exactly: thick full thighs, wide full rounded hips, and the same shoulder width, chest and waist. The previous sheet made the thighs and hips too slim; do not slim them. Preserve helmet, colours, panel lines and high-heel mechanical feet. The second reference shows the correct side-view arm angle. Every view uses the exact same neutral rigging A-pose: standing upright, both arms straight and angled about 40 degrees down and away from the torso, elbows straight, both hands open and empty with five clearly separated fingers, feet shoulder-width apart, head facing the same direction as the body. Do not put a hand on the hip. Do not let an arm hang straight down or reach forward. In the side view, the near arm must be angled about 40 degrees down and backward away from the torso, with a visible gap between the arm and the hip, not hanging straight down. A single wide orthographic character turnaround sheet showing the same character four times, side by side from left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter view turned about 45 degrees toward the viewer's left. All four figures are the same scale, standing on one shared ground line, with the tops of the heads, the waists, the knees and the soles aligned at the same heights. Orthographic, no perspective, no floor shadow. Plain light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no labels, no logos.

### Pass 3 — assault — `assault_pass3_side.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
- `combat_pass2_side.jpg` (not committed)

Prompt:

Single full-body orthographic TRUE LEFT PROFILE of the original adult feminine grey-and-crimson assault robot from the reference: a crimson masked head, moderate crimson shoulder armour, grey and crimson shell panels, blocky crimson-and-grey heel feet, thick thighs and full rounded hips, and a long mechanical cable ponytail in crimson and grey. Only one character. The body faces exactly left, a flat side silhouette. Show only the near arm; the far arm is hidden behind the body. The near arm is straight and angled about 40 degrees downward and backward, away from the torso, with a clear gap between the arm and the hip. Do not draw a second arm reaching forward. Do not let the arm hang straight down. The hand is open and empty with separated fingers. The cable ponytail hangs straight down the back. Preserve colours, panel lines, block heel feet, thick thighs and full hips. The second reference is a pose guide for the side-view arm angle only; do not copy its white colour scheme. Plain light grey background, clean thin dark outlines, crisp two-tone cel shading. Entire character visible. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no logos.

### Pass 3 — infiltrator — `infiltrator_pass3_side.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
- `combat_pass2_side.jpg` (not committed)

Prompt:

Single full-body orthographic TRUE LEFT PROFILE of the original adult feminine matte black-and-gold infiltrator android from the reference: a black mask-like face plate with gold edging and two small swept-back head fins, matte black shell panels with thin gold seam lines, black high-heel mechanical feet with gold trim, thick thighs and full rounded hips. Only one character. The body faces exactly left, a flat side silhouette. Show only the near arm; the far arm is hidden behind the body. The near arm is straight and angled about 40 degrees downward and backward, away from the torso, with a clear gap between the arm and the hip. Do not draw a second arm reaching forward. Do not let the arm hang straight down. The hand is open and empty with separated fingers. Preserve the black mask, gold seams, black high-heel feet, thick thighs and full hips. The second reference is a pose guide for the side-view arm angle only; do not copy its white colour scheme. Plain light grey background, clean thin dark outlines, crisp two-tone cel shading. Entire character visible. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no logos.

### Pass 4 — combat — `combat_pass4_side.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
- `combat_pass2_side.jpg` (not committed)

Prompt:

Single full-body orthographic TRUE LEFT PROFILE of the original adult feminine white-and-black combat android from the first reference. Only one character, body facing exactly left. Copy the approved proportions from the first reference: thick full thighs, full rounded hips and rear hip plating, same waist, chest and shoulders. Do not make the legs slim. The bob-shaped white helmet, glossy black visor with one cyan line, glossy white shell and black joint panels, and white high-heel mechanical feet must match the first reference. Show only the near arm; hide the far arm behind the body. The near arm is straight and angled about 40 degrees downward and backward, away from the torso, with a clear gap between the arm and the hip. Do not let the arm hang straight down and do not reach forward. Open empty hand with separated fingers. The second reference is only a pose guide for that arm angle. Plain light grey background, clean thin dark outlines, crisp two-tone cel shading. Entire character visible from head to feet. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no logos.

### Pass 5 — combat — `combat_pass5_sheet.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
- `combat_pass3_sheet.jpg` (not committed)
- `combat_pass4_side.jpg` (not committed)

Prompt:

Character turnaround sheet, one wide 16:9 image, four orthographic views of the SAME original adult feminine white-and-black combat android, left to right: front, true left-facing side profile, back, three-quarter view at about 45 degrees. Plain light grey background, clean thin dark outlines, crisp two-tone cel shading, no text.
Every view uses the identical neutral A-pose: both arms straight and angled about 40 degrees downward and away from the body, clear gaps between arms and hips, empty open hands with five separated fingers, feet shoulder-width apart. No hand on hip.
CRITICAL for the side profile: the visible near arm must be angled downward and backward away from the hip, exactly like the side-profile pose guide in the third reference. It must NOT hang straight down beside the body.
CRITICAL proportions from the first reference: very thick full thighs, wide full hips and full rear hip plating, while keeping the same shoulders, chest and waist as the first reference. Do not slim the thighs.
Match the first reference design: smooth white bob helmet, glossy black visor with one thin cyan line, glossy white armour shells, black joint and hip panels, white high-heel mechanical feet. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. Same scale in all four views, with the tops of the heads, waists, knees and soles aligned. Entire figures visible, evenly spaced, no overlap.

### Pass 4 — infiltrator — `infiltrator_pass4_front.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
- `infiltrator_pass3_side.jpg` (not committed)

Prompt:

Single full-body orthographic FRONT view of the original adult feminine black-and-gold infiltrator android from the first reference. Only one character, facing the camera straight on. Neutral A-pose: both arms straight and angled about 40 degrees downward and away from the body, clear gaps between the arms and the hips, empty open hands with five separated fingers, feet shoulder-width apart. No hand on the hip.
Match the first reference exactly: black helmet with gold trim and the swept fin, matte black armour with thin gold panel lines, thick thighs, full hips, same shoulders, chest and waist. The feet must be black high-heel shoes with a clearly raised stiletto heel and a visible gap under the arch, matching the high heels in the first reference and in the side-view reference. Do not draw flat boots or low block heels.
Plain light grey background, clean thin outlines, crisp cel shading. Entire character visible from head to feet. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, no text, no logos.

### Pass 5 — infiltrator — `infiltrator_pass5_front.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
- `infiltrator_pass1_sheet.jpg` (not committed)

Prompt:

Orthographic FRONT view, straight-on, of one original adult feminine black-and-gold android from the reference. Neutral A-pose for a model sheet: both arms straight, angled about 40 degrees down and away from the torso, empty hands, five separated fingers, feet shoulder-width apart. No hand on the hip.
Design lock: black helmet with gold lines and a swept rear fin, matte black armour, thin gold panel lines, thick thighs, full hips.
FOOTWEAR IS THE POINT OF THIS IMAGE: the character wears black stiletto high heels. From the front, each foot is a pointed black shoe raised on a tall thin heel, the heel is clearly visible behind and below the shoe, and there is open space under the arch between the toe and the heel. The ankle is narrow. Do NOT draw flat boots, ankle boots, or shoes whose soles sit flat on the ground.
Plain light grey background, clean cel shading, full body visible head to toe. Fully covered opaque armour, no skin, no anatomical detail, livestream-safe, no text.

### Pass 6 — infiltrator — `infiltrator_pass6_front.jpg`

References:
- `infiltrator_pass5_front.jpg` (not committed)
- `infiltrator_ref_side.png` (not committed)
- `infiltrator_ref_threequarter.png` (not committed)

Prompt:

Edit the front view in the first reference: a straight-on orthographic front view of one original adult feminine black-and-gold infiltrator android. Keep the same full-body front figure, helmet, black armor, gold panel lines, proportions, and neutral A-pose: both arms straight and angled about 40 degrees down and away from the body, empty hands with five separated fingers, feet shoulder-width apart.
Correct ONLY the footwear so it matches the shoes in the second reference (side view) and third reference (three-quarter view). Each foot wears one normal black ankle bootie with a thin gold ankle trim. The toe of each shoe rests on the ground. Exactly ONE moderately thick, gently tapered black stiletto heel sits directly behind each shoe, mostly hidden behind the foot when viewed from the front. The heel and the toe both touch the same ground line. The sole is thin, with no platform.
Do not draw two supports under one shoe. Do not draw tall stilts, double heels, stacked heels, or platform shoes. Both shoes must look like the same ordinary single-heeled boots seen in references 2 and 3, viewed straight from the front.
Plain light grey background, clean cel shading, entire character visible from head to toe. Fully covered opaque robotic armour, no skin, no anatomical detail, livestream-safe. No text, no logos.

### Pass 7 — infiltrator — `infiltrator_pass7_front.jpg`

References:
- `infiltrator_pass6_front.jpg` (not committed)
- `infiltrator_ref_side.png` (not committed)
- `infiltrator_ref_threequarter.png` (not committed)

Prompt:

Create a straight-on orthographic FRONT model-sheet view of the original adult feminine black-and-gold infiltrator android. The first reference is the current front view; preserve its helmet, black armor, gold lines, body proportions and neutral A-pose. Arms straight, angled about 40 degrees down and away from the body, open empty hands with five separated fingers, feet shoulder-width apart.
The feet in the first reference are wrong because they look almost flat. Copy the footwear geometry from the second reference (true side profile) and the third reference (three-quarter view).
Each foot is a black ankle boot with one thin gold ankle band. The forefoot touches the ground. The back of the foot is raised by exactly ONE heel, located at the rear of that same shoe. The heel is moderately thick at the top and tapers gently toward the floor, matching the height and shape of the side-view heel: about half the length of the shoe's footprint. Between the forefoot and the single heel, show a small curved arch with light grey background visible underneath.
Point the toes slightly outward, about 15 degrees, so that the single rear heel of each shoe is visible just outside or behind the toe while the body and camera remain straight-on front view. Both the toe and the heel touch the same horizontal ground line.
Exactly one heel per foot. Thin sole, no platform, no stilts, no extra legs or supports, no double heels. Do not hide the shoes.
Full body visible, plain light grey background, clean cel shading. Fully covered opaque robotic armour, no skin, no anatomical detail, livestream-safe. No text.

### Pass 6 — combat — `combat_pass6_sheet.jpg`

References:
- `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
- `combat_before_pass6.png` (not committed)

Prompt:

Corrected full-body character turnaround model sheet of the original adult feminine white-and-black combat android. The first reference is the approved design and is authoritative for body proportions. The second reference is the current turnaround, in which the hips and thighs are too narrow. Restore the approved first reference's substantially thicker thighs and wider, fuller rounded hips in ALL four views: the outer hip width is slightly wider than the outer shoulders, each upper thigh is roughly as wide as her narrow waist, and the thighs stay broad and rounded well down toward the knees. Keep the same shoulder width, chest and narrow waist as the approved design, plus the same bob-shaped white helmet, glossy black face visor with one thin cyan horizontal line, glossy white shell panels and black joint panels.
Four orthographic views of this identical character, side by side from left to right: 1) exact front view, 2) left-facing true profile side view, 3) exact back view, 4) three-quarter view at 45 degrees toward the viewer's left. Same scale and alignment: head tops, waists, knees and soles on shared horizontal lines.
IMPORTANT FOOTWEAR: in every view, including the front, both feet are the same white high-heeled robot boots visible in the second reference's side and three-quarter views. Each shoe has exactly ONE moderately thick, slightly tapered black-and-white heel at the back of the foot, with a thin forefoot sole and a raised arch. The heel is about the same height as the foot is long from arch to heel, clearly lifting the heel off the ground relative to the ankle. In the FRONT view, angle both toes slightly outward so the single heel behind each inner ankle is visible beside the foot. The front boots must not look like flat shoes or slippers. No platforms, no double heels, no stacked heels. Both toes and heels touch the same ground line.
Every view is the same neutral symmetric rigging A-pose: standing upright, both arms straight and angled 40 degrees down and outward to the sides, elbows straight, empty open hands with five separated fingers, feet shoulder-width apart. No hand on hip. In the true profile view, the near arm extends laterally toward the camera and downward, appearing foreshortened near the torso; do not angle it backward behind the body. Orthographic camera at waist height, no perspective, no floor shadows. Plain uniform light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, text, labels or logos.

### Pass 4 — assault — `assault_pass4_side.jpg`

References:
- `assault_ref_side.png` (not committed)
- `assault_ref_front.png` (not committed)
- `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`

Prompt:

Edit the first reference image: a single full-body orthographic LEFT-FACING TRUE SIDE PROFILE of an original adult feminine grey-and-crimson assault robot. Keep the exact character, crimson helmet, panel lines, colours, thick thighs, full hips, blocky heel feet, and long crimson-and-grey cable ponytail hanging down the back. Change only the pose of the arms.
The current side view incorrectly swings the arm backward. Draw a correct neutral rigging A-pose: the near arm is lifted laterally away from the body, toward the viewer, and downward at 40 degrees from vertical. Because the arm points toward the camera, in this profile it is strongly FORESHORTENED: draw the near upper arm projecting from the shoulder toward the viewer, and the elbow and forearm coming down and slightly forward, overlapping the front-middle of the torso in front of the crimson cable ponytail. The whole near arm lies directly in front of the body silhouette, between the front and back contours of the torso. The open empty hand with five separated fingers appears larger due to foreshortening and sits at about hip height, near the center line under the shoulder. The arm must NOT extend backward behind the back, and must NOT reach forward in front of the chest. Separate the arm visually from the torso with clean dark outlines and a slightly lighter cel-shaded surface. The far arm is mostly hidden behind the body.
The second and third references show the desired A-pose geometry and approved design. Exactly one character, entire figure visible from head to feet, head and torso in strict left profile, standing upright with feet aligned. Orthographic camera at waist height, no perspective, no floor shadows. Plain uniform light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, text, labels or logos.

### Pass 7 — combat — `combat_pass7_front.jpg`

References:
- `combat_before_pass6.png` (not committed)
- `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
- `combat_pass6_sheet.jpg` (not committed)
- `infiltrator_pass7_front.jpg` (not committed)

Prompt:

Single full-body exact FRONT orthographic view of the original adult feminine white-and-black combat android. Approved design and proportions come from the second reference: bob-shaped white helmet, glossy black face visor with one thin cyan line, white shell armour and black joint panels, narrow waist, very thick rounded thighs and wide full hips. The hips are as wide as the shoulders or slightly wider, and each thigh is about as wide as the waist. Do not slim the legs.
The character stands upright in a symmetric neutral rigging A-pose, matching the layout of the fourth reference: both arms straight, angled 40 degrees down and away from the body, open empty hands with five separated fingers, legs and feet shoulder-width apart.
FOOTWEAR IS THE MAIN CORRECTION. Previous front views wrongly drew flat shoes. Give her the same white HIGH-HEELED mechanical boots shown in the side and three-quarter views on the first reference. Use the fourth reference ONLY for the camera angle and orientation of the feet: turn both feet outward about 30 degrees, toes pointing outward and toward the viewer. This exposes the arch and the heel of each shoe on the inner side. Each foot has exactly ONE single moderately thick tapered heel, white with a dark tip, directly beneath the back of the foot. The forefoot has a thin sole lying on the ground; the arch rises steeply up to the heel. Make the heels tall enough to match the side-view heels, approximately 40 percent of the length of the foot. Both heels and both toes reach the same ground line. No platforms, no wedges, no double heels, no stacked heels. All armour remains white and black; do not use the fourth reference's black-and-gold design.
Entire character from head to feet, centered with margins. Eye-level orthographic camera, head facing straight toward viewer. Orthographic camera at waist height, no perspective, no floor shadows. Plain uniform light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, text, labels or logos.

### Pass 5 — assault — `assault_pass5_side.jpg`

References:
- `assault_pass4_side.jpg` (not committed)
- `assault_ref_front.png` (not committed)
- `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`

Prompt:

Edit the first reference, a full-body left-facing orthographic side profile of an original adult feminine crimson-and-grey assault robot. Keep its helmet, colours, armour panel lines, full hips, thick thighs, block heels, and cable ponytail hanging down the back.
Correct the near arm: in the first reference it is too short and looks like the hand is reaching toward the viewer. Draw the natural full-length straight arm of the front reference, matching a neutral rigging A-pose in which both arms are angled outward to the sides and 40 degrees down. In the side profile, the near arm should be moderately foreshortened and descend almost vertically along a line directly beneath the shoulder, passing in front of the side of the torso and slightly in front of the hip. The wrist should reach the upper hip area, and the open hand with five separated fingers should end at the upper thigh. Keep the entire arm in front of the cable ponytail and do not swing it backward behind the body. Do not extend it forward. Separate the arm from the torso with a clear outline. The far arm remains mostly occluded behind the body.
Strict left-facing profile, head and torso upright, both feet on the same ground line. Exactly one character, entire figure visible from head to feet. Orthographic camera at waist height, no perspective, no floor shadows. Plain uniform light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, text, labels or logos.

### Pass 6 — assault — `assault_pass6_sheet.jpg`

References:
- `assault_before_pass4.png` (not committed)
- `assault_pass4_side.jpg` (not committed)
- `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`

Prompt:

A four-view orthographic character turnaround sheet of one original adult feminine crimson-and-grey assault robot, preserving the approved design in the references: smooth crimson helmet, crimson and grey armour, thick thighs, full hips, crimson shoulders, block-heel robotic boots, and long cable ponytail hanging down the back.
Arrange four full-body figures side by side, left to right:
1. Exact front view.
2. Exact left-facing 90-degree side profile.
3. Exact back view.
4. Three-quarter view at 45 degrees.
All four figures depict the SAME symmetric A-pose for 3D rigging, as if a single rigid 3D model were rotated in front of the camera. Both elbows are straight. Both arms are abducted sideways, away from the torso, at 40 degrees from vertical. The arms remain in the same vertical plane as the shoulders: neither arm swings forward or backward.
In the front and back views the arms form a clear A-shaped silhouette. In the exact side profile, because the arms extend sideways toward and away from the camera, the near arm is seen along its length: it projects laterally toward the viewer and downward, similar to the second reference. Draw this near arm as a straight, moderately foreshortened arm sloping downward toward the viewer. Its elbow remains straight and its open hand is at hip level, directly beneath the shoulder when viewed from the side. The back of the hand, rather than the palm, faces somewhat outward. The far arm is hidden behind the torso except possibly a small portion of the fingers. Keep the profile arm completely clear of the cable ponytail, which hangs freely behind the back.
All hands empty, five fingers separated. Feet shoulder-width apart. All figures same scale, heads, waists, knees and soles aligned. Wide sheet, generous spacing between figures. Orthographic camera at waist height, no perspective, no floor shadows. Plain uniform light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, text, labels or logos.

### Pass 7 — assault — `assault_pass7_side.jpg`

References:
- `assault_pass4_side.jpg` (not committed)
- `assault_ref_threequarter.png` (not committed)
- `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`

Prompt:

Refine the first reference image into a cleaner single full-body orthographic LEFT-FACING true side profile of the same original adult feminine crimson-and-grey assault robot. Preserve the character design from the third reference and the first reference: crimson helmet, crimson shoulder armour, grey and crimson shell panels, thick thighs, full hips, block-heeled feet, and long cable ponytail hanging down the back.
Keep the first reference's A-pose: the near arm extends sideways OUT of the body toward the camera and slopes downward, 40 degrees from vertical. Improve the drawing of that arm. Make the shoulder, upper arm, elbow and wrist form one straight abducted arm, with the elbow completely straight. Show the outer side and back of the relaxed open hand, fingers pointing down and outward toward the viewer, spread apart. Do not show the palm facing the viewer and do not make a stopping gesture. The arm should look naturally proportioned: the elbow is in front of the lower ribs and the open hand ends near hip height. Keep the arm near the middle of the torso silhouette, clearly overlapping and separated from the torso by dark contour lines. There must be a large visible gap of background between the arm and the cable ponytail behind it. Do not swing the arm backward, do not let it hang against the body, and do not reach forward.
The second reference shows the same character in A-pose from a three-quarter angle; rotate that exact pose so the camera sees her from a true left profile. Only one character, fully visible, centered, with margins. Orthographic camera at waist height, no perspective, no floor shadows. Plain uniform light grey background. Clean thin dark outlines and crisp two-tone cel shading. Fully covered opaque robotic armour, no human skin, no anatomical detail, livestream-safe. No weapons, text, labels or logos.

# AI log: Sector 1 Skybridge v2 (greybox spec alignment)

Date: 2027-01-01 (America/Detroit)
Artist: Jam World & Level Artist
Spec: docs/design/sector1-greybox-spec.md (identical to docs/design/sector1-greybox-spec.md on claude-mode)
Status: local files only. Nothing committed. The committed originals in this folder and key-locations/02 were not modified (md5 checked).

## Tools

| Tool | Where | Used for |
|---|---|---|
| Cloud image generation tool (GenerateImage; model name, seed, steps and sampler are not exposed) | Cloud | boss_gate_sector1_v2, printer_checkpoint_room_v2, kit sheets C1-C4 raw images |
| Python 3 + Pillow, DejaVu fonts | Box | Labels, palette card, contact sheet (make_overlays_v2.py, make_contact_v2.py) |

Nothing ran on REX MODE's PCs. No assets from zurgace/placeholder-mmo were used. No licensed third-party assets were used.

Style references passed to the generator: hero_pick_seed1102.png and boss-glaive_pick_seed2201.png (style only), plus boss_gate_sector1.jpg (gate design), 05_printer_hub.jpg (printer gantry) and vehicle-originals/02_traversal_lane_pov_original_vehicles.jpg (original egg pod), all earlier outputs of this project.

All prompts asked for no text, letters, numbers, logos or people. Every label, dimension and hex value was added on the box.

## Generations

| Raw file | Result | Notes |
|---|---|---|
| raw_v2/boss_gate_v2_a.jpg | Kept as boss_gate_sector1_v2.jpg | Underground chamber, steel / black-hex / gold gate, purple seal, purple CP2 pad in front, no printer beside the gate |
| raw_v2/printer_room_v2_a.jpg | Kept as printer_checkpoint_room_v2.jpg | Enclosed underground K1 room, gantry printer on the left, purple checkpoint pad, doorway to the K2 corridor |
| raw_v2/kit_c1_a.jpg | Rejected | The gentle descent ramp came out flat, so two pieces read as the same rail-free deck |
| raw_v2/kit_c1_b.jpg | Kept for kit_sheet_C1 | Ramp clearly slopes |
| raw_v2/kit_c2_a.jpg | Rejected | The side alcove came out as a second tunnel portal |
| raw_v2/kit_c2_b.jpg | Kept for kit_sheet_C2 | Alcove is a wall recess |
| raw_v2/kit_c3_a.jpg | Kept for kit_sheet_C3 | |
| raw_v2/kit_c4_a.jpg | Kept for kit_sheet_C4 | |

Prompt summaries:
- Boss gate v2: the Sector 1 boss gate underground at the end of a 6 m wide, 6 m high approach corridor; same pylons, black hex panels, gold filigree and faceted arch as the gate reference; 6 x 6 m opening closed by dark doors with a glowing purple seal, not red; purple checkpoint pad in front; no printer or alcove; glimpse of a circular arena beyond.
- Printer room v2: enclosed underground safe room, 14 x 16 m, 8 m ceiling; dark plating, steel, black hex panels, gold seams, cyan strips, soft purple checkpoint light; the gantry printer from the hub reference on the left facing the room centre; purple checkpoint pad; doorway to a corridor toward the unseen gate.
- Kit sheets: six separate pieces in two rows of three on plain light grey, same three-quarter view, steel / black hex / gold with cyan accents. C1: 2 x 2 filler, rail-free 4 x 8 deck, gentle descent ramp, 1 m wedge ramp, 8 x 8 drop shaft, 12 m tunnel section. C2: tunnel side alcove, 2 m pipe, coolant pool, road lane with sidewalk, 2 m median, traffic portal with amber lights. C3: suspended cyan guide strip, crossing signal post, original egg-shaped hover pod, 4 x 4 m raised pad with ramp, squad closure barrier, loudspeaker. C4: gold scrap cache, gantry 3D printer, purple checkpoint pad, 24 m circular arena, purple-seal boss gate, 6 m corridor segment.

## Files

- boss_gate_sector1_v2.jpg: underground boss gate with purple seal.
- printer_checkpoint_room_v2.jpg: underground K1 printer checkpoint room (replaces the idea of key-locations/02 alcove).
- kit_sheet_C1_decks_ramps_underground.png, kit_sheet_C2_tunnel_city.png, kit_sheet_C3_city_combat.png, kit_sheet_C4_progression_arena.png: kit sheet C split into four sheets of six pieces, labelled C1-C24.
- kit_sheet_A_lanes_v2.png, kit_sheet_B_structures_props_v2.png: same art, subtitle changed from "no Designer greybox spec found" to cite the spec.
- palette_card_v2.png: boss gate seal changed from red #E0402F to purple #8E5BD8; cue row added (green #35A853, amber #F28C28, gold #F2C94C, red #E0402F marked reserved for unparryable telegraphs).
- contact_sheet_sector1_v2.png: overview of the v2 set.
- make_overlays_v2.py, make_contact_v2.py: box scripts.
- raw_v2/: unedited generator outputs.

## Spec sections matched

- §1 module: 2 m module, 0.5 m decks, 1 m half-step pads.
- §4.3 R1: gentle descent ramp, 8.5°, no grind rail.
- §4.4: 4 m lanes and sidewalks, 2 m medians, traffic portals 4 m wide x 4 m high x 2 m deep with amber warning, crossing signals cyan/amber, guide strips over the 24 m gap, pod collider 2 x 4 x 1 m.
- §4.5: D1 8 x 8 m, 14 m drop; tunnel 12 m wide, ceiling 8 m above floor; pipes 2 m diameter, T3/T6 2 x 8 m; coolant 4 m below the floor.
- §4.6: O2 side alcove X 6-26, Z 582-594; gold caches.
- §4.7: K1 14 x 16 m, ceiling 8 m, printer at (-4, -26, 630) facing +X; K2 6 m wide x 10 m, 6 m clearance; CP2 outside the gate; gate at Z 648, opening 6 x 6 m.
- §5: raised pads +1 m with ramps of about 20° or less; closure barriers.
- §10: purple #8E5BD8 for checkpoint, printer and boss gate; red reserved for telegraphs.
- §11: all listed missing pieces; overrides for gate placement and seal colour.
- §13: 24 m circular arena, 4 m perimeter.

## Kit A and B check

No label dimension on A or B disagrees with the spec. B1 (8 x 8 m, ~10 m tall), B2 (8 x 6 x 0.5 m), B4 (1 m tall) and B5 (4 m wide x 1 m deep x 2 m high) match. A1, A4, A5 and A6 are 4 m wide and consistent with the 4 m lanes. A2, A3 and B3 are not required by the layout (§11) but are not size conflicts. All A lane pieces have side rails; the rail-free variant is C2 on sheet C1. The only label problem was the outdated subtitle, fixed in the *_v2 copies.

## Known issues

- The C3 gentle ramp and C4 1 m ramp are drawn steeper than the labelled 8.5° and ~20°. The labels give the spec values; the models should follow the labels.
- The boss gate v2 is framed in a wide underground chamber rather than a visibly narrow 6 m corridor. The printer room shows the corridor doorway but not the gate.
- The C17 closure barrier is drawn as a horizontal beam gate; the spec does not define its shape.

# Heptarch Engine arena v2 (2027-01-01)

Date: 2027-01-01 (America/Detroit). Deliverable: `concept-art/world/2027-01-01/key-locations/03_heptarch_engine_arena_cradle_chamber_v2.jpg`. The original `concept-art/world/2027-01-01/key-locations/03_heptarch_engine_arena_cradle_chamber.jpg` is unchanged.

## Tools
- Cloud image generation, 16:9, 1280×720. The tool does not report its model name or seed.
- Python 3 + Pillow: a mild brightness lift on the delivered image, gamma curve output = 255 × (input/255)^0.86, saved as JPEG quality 95.

## References
- `concept-art/placeholders/2027-01-01/picks/hero_pick_seed1102.png` (style)
- `concept-art/placeholders/2027-01-01/picks/boss-glaive_pick_seed2201.png` (style)
- `concept-art/world/2027-01-01/key-locations/03_heptarch_engine_arena_cradle_chamber.jpg` (room design)

## What changed
The v2 image has exactly five purple #8E5BD8 operator hologram plinths. Red wall lighting was removed so red stays reserved for combat telegraphs.

## Prompts

### heptarch_arena_v2_a
Redraw the Cradle Chamber shown in the third reference: the same vast, empty, circular final-boss arena at the very bottom of a shattered future-tech megastructure, deep underground. Keep the same architecture, the ring of tall alcoves and pillars, and the same huge closed cradle at the far back centre: a tall sealed pod-shaped frame of curved steel ribs and gold filigree, with closed dark doors. Walls are grimy industrial plating mixed with stainless steel, black hexagonal heat-tile panels and gold filigree, with faint cyan conduits. The wide circular floor is completely flat, empty and open, dark steel plating with very subtle concentric inlay rings, evenly lit so combat telegraphs would read easily. Exactly FIVE identical low raised operator hologram plinths, and no more than five. Each plinth is a stepped steel pedestal projecting an empty purple holographic cylinder, violet-purple #8E5BD8, marking it as interactive. The five plinths are evenly spaced every 72 degrees around the outer rim, at the corners of a regular pentagon. All five plinths are fully inside the frame, clearly separated and easy to count; none is cropped or hidden. Remove all red lighting: the hexagonal wall panels are dark black, not red. No red anywhere. Keep the same dark, ominous atmosphere but make the whole scene a touch brighter, with soft cool ambient light lifting the shadows. High elevated wide camera looking down at an angle, showing the entire circular floor from the far rim to the near rim. No boss, no machine, no obstacles. Layout: plinth 1 at the bottom centre near the foreground rim; plinth 2 at the lower-left rim; plinth 3 at the upper-left rim beside the cradle; plinth 4 at the upper-right rim beside the cradle; plinth 5 at the lower-right rim. Total exactly five. Stylized 3D anime game environment concept art, matching the rendering style of the first two reference character sheets: clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean low-poly-friendly shapes. Absolutely no characters, no people, no human figures, no silhouettes of people, no statues, no portraits of people. Readable silhouettes. No text, no letters, no numbers, no logos, no user interface.

### heptarch_arena_v2_b
Redraw the Cradle Chamber shown in the third reference: the same vast, empty, circular final-boss arena at the very bottom of a shattered future-tech megastructure, deep underground. Keep the same architecture, the ring of tall alcoves and pillars, and the same huge closed cradle at the far back centre: a tall sealed pod-shaped frame of curved steel ribs and gold filigree, with closed dark doors. Walls are grimy industrial plating mixed with stainless steel, black hexagonal heat-tile panels and gold filigree, with faint cyan conduits. The wide circular floor is completely flat, empty and open, dark steel plating with very subtle concentric inlay rings, evenly lit so combat telegraphs would read easily. Exactly FIVE identical low raised operator hologram plinths, and no more than five. Each plinth is a stepped steel pedestal projecting an empty purple holographic cylinder, violet-purple #8E5BD8, marking it as interactive. The five plinths are evenly spaced every 72 degrees around the outer rim, at the corners of a regular pentagon. All five plinths are fully inside the frame, clearly separated and easy to count; none is cropped or hidden. Remove all red lighting: the hexagonal wall panels are dark black, not red. No red anywhere. Keep the same dark, ominous atmosphere but make the whole scene a touch brighter, with soft cool ambient light lifting the shadows. High elevated wide camera looking down at an angle, showing the entire circular floor from the far rim to the near rim. No boss, no machine, no obstacles. The arrangement is a regular pentagon: two plinths on the far half of the rim, flanking the cradle at equal distance; two plinths on the left and right sides of the rim, closer to the camera; and a single fifth plinth at the centre of the nearest rim along the bottom of the image. Exactly five. Stylized 3D anime game environment concept art, matching the rendering style of the first two reference character sheets: clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, flat colours, simple clean low-poly-friendly shapes. Absolutely no characters, no people, no human figures, no silhouettes of people, no statues, no portraits of people. Readable silhouettes. No text, no letters, no numbers, no logos, no user interface.

# 2027-01-01: Placeholder character expression sheets

Expression sheets (neutral, determined, hurt, smirk) for the hero and the glaive warrior placeholders. Nothing was committed to Git. Nothing from zurgace/placeholder-mmo was used.

## Tools

- Cloud GenerateImage: Grok Bot built-in cloud image generation (bot/media generateImage). The cursor.studio / GetDynamicTools / CallDynamicTool interface was not available in this session. The tool does not expose a seed. All four generation passes used this tool.
- ImageMagick 7.1.1-43: added expression labels and margins, and converted the selected JPEG images to PNG. No artwork was rescaled or recomposed from separate portraits in the finals. The assembly script is assemble.py (not committed).
- A discarded trial also used ImageMagick to draw replacement ponytail tips on glaive pass 1; that trial is not part of either final.
- Label font: DejaVu Sans Bold, locally installed system font.

## Finals and passes

| Character | Passes used | Cap | Final | Source |
|---|---|---|---|---|
| Hero | 1 | 7 | concept-art/placeholders/2027-01-01/expressions/hero_expressions.png | hero_pass1.jpg (not committed) |
| Glaive warrior | 3 | 7 | concept-art/placeholders/2027-01-01/expressions/glaive_expressions.png | glaive_pass3.jpg (not committed) |

## Notes on the finals

- Hero: close match to the references. The determined expression and the smirk are relatively subtle, and small hair strands and armor lines vary slightly between portraits.
- Glaive warrior: her eyes are a little larger and her face slightly softer than in the references, and the gold hair clasp is larger and more ornate. The smirk portrait is slightly wider than the hurt portrait, and the bottom row extends a little farther down the torso and shows slightly lower glaive tips.

## Generation log

### Hero — pass 1

- Time: 2027-01-01, 08:46:55 AM ET
- Aspect ratio: 4:3
- Output: hero_pass1.jpg (not committed)
- Result: Selected for the final.
- References:
  - hero_pick_seed1102.png (not committed)
  - concept-art/placeholders/2027-01-01/turnarounds/hero_turnaround.png

Prompt:

```text
The first reference image is the approved design of an original character, and the second is his turnaround sheet. Preserve his exact face, hairstyle and outfit.
He is a clearly adult East Asian man around 30, muscular with broad shoulders. Mature angular face with a strong jaw, thick straight dark eyebrows, narrow dark brown eyes, clean-shaven. Short dark brown hair swept to the side, with one small strand falling over his forehead. Dark charcoal sci-fi combat suit: tall split high collar, dark grey chest plate with a small vertical orange stripe at the center top and thin orange accents, dark shoulder straps, rounded charcoal shoulder armor. Keep the wrapped sword hilt visible behind his shoulder on the viewer's right, matching the front view.

Draw a character expression sheet containing exactly four head-and-shoulders portraits of this same character, arranged in a clean 2x2 grid. Top-left: neutral. Top-right: determined. Bottom-left: hurt. Bottom-right: smirk. Only the facial expressions change; everything else stays identical.
- Neutral: calm, relaxed face, eyes looking straight ahead, mouth closed, as in the reference.
- Determined: brows lowered and drawn together, intense narrowed eyes, firm closed mouth and clenched jaw.
- Hurt: a pained wince, inner eyebrows raised and pinched, eyes squeezed partway shut, teeth clenched. No blood, no wounds, no gore.
- Smirk: confident, with one corner of the mouth raised in an asymmetric half-smile and one eyebrow slightly raised.
All four portraits face directly forward with the same head angle and upright posture. Every portrait must be exactly the same size: tops of the hair, eyes, chins and shoulders aligned in every quadrant, with the whole head, all hair and both shoulders visible and never touching the edges or neighboring portraits. Flat cel-shaded anime game art matching the second reference: clean thin dark outlines, crisp two-tone cel shading with one darker tone per color, no gradients, no painterly rendering, no 3D render. Plain uniform light grey background. Fully clothed, livestream-safe. Original fictional character, not resembling any real person or existing character. No text, no labels, no borders, no watermark.
```

### Glaive warrior — pass 1

- Time: 2027-01-01, 08:46:55 AM ET
- Aspect ratio: 4:3
- Output: glaive_pass1.jpg (not committed)
- Result: Not used directly in the final. Top ponytails clipped by the image edge; rows too close together. Used as an additional reference for passes 2 and 3. A trial repair of this image was discarded.
- References:
  - boss-glaive_pick_seed2201.png (not committed)
  - concept-art/placeholders/2027-01-01/turnarounds/glaive_turnaround.png

Prompt:

```text
The first reference image is the approved design of an original character, and the second is her turnaround sheet. Preserve her exact face, hairstyle and outfit.
She is a clearly adult East Asian woman around 30. Mature slender oval face with a defined chin, narrow dark eyes with subtle dark eyeliner, thin dark eyebrows, fair skin, small muted rose lips. Jet-black hair in a high ponytail held by a small gold ornamental clasp, with swept side bangs across her forehead and two long straight locks framing her face and falling past her chest. Fully covering dark crimson-red armor with gold trim: high closed collar with gold wave patterns, upper chest plate with two horizontal gold lines and a gold diamond lattice, layered segmented shoulder guards edged in gold. Keep her more slender, narrower shoulders. Show only the upper part of the silver glaive blade on the viewer's left behind her shoulder, as in the front view, without covering her face.

Draw a character expression sheet containing exactly four head-and-shoulders portraits of this same character, arranged in a clean 2x2 grid. Top-left: neutral. Top-right: determined. Bottom-left: hurt. Bottom-right: smirk. Only the facial expressions change; everything else stays identical.
- Neutral: calm, relaxed face, eyes looking straight ahead, mouth closed, as in the reference.
- Determined: brows lowered and drawn together, intense narrowed eyes, firm closed mouth and clenched jaw.
- Hurt: a pained wince, inner eyebrows raised and pinched, eyes squeezed partway shut, teeth clenched. No blood, no wounds, no gore.
- Smirk: confident, with one corner of the mouth raised in an asymmetric half-smile and one eyebrow slightly raised.
All four portraits face directly forward with the same head angle and upright posture. Every portrait must be exactly the same size: tops of the hair, eyes, chins and shoulders aligned in every quadrant, with the whole head, all hair and both shoulders visible and never touching the edges or neighboring portraits. Flat cel-shaded anime game art matching the second reference: clean thin dark outlines, crisp two-tone cel shading with one darker tone per color, no gradients, no painterly rendering, no 3D render. Plain uniform light grey background. Fully clothed, livestream-safe. Original fictional character, not resembling any real person or existing character. No text, no labels, no borders, no watermark.
```

### Glaive warrior — pass 2

- Time: 2027-01-01, 08:47:48 AM ET
- Aspect ratio: 4:3
- Output: glaive_pass2.jpg (not committed)
- Result: Discarded. Top ponytails still clipped; bottom row larger than top row.
- References:
  - boss-glaive_pick_seed2201.png (not committed)
  - concept-art/placeholders/2027-01-01/turnarounds/glaive_turnaround.png
  - glaive_pass1.jpg (not committed)

Prompt:

```text
The first reference image is the approved design of an original character, and the second is her turnaround sheet. Preserve her exact face, hairstyle and outfit.
She is a clearly adult East Asian woman around 30. Mature slender oval face with a defined chin, narrow dark eyes with subtle dark eyeliner, thin dark eyebrows, fair skin, small muted rose lips. Jet-black hair in a high ponytail held by a small gold ornamental clasp, with swept side bangs across her forehead and two long straight locks framing her face and falling past her chest. Fully covering dark crimson-red armor with gold trim: high closed collar with gold wave patterns, upper chest plate with two horizontal gold lines and a gold diamond lattice, layered segmented shoulder guards edged in gold. Keep her more slender, narrower shoulders. Show only the upper part of the silver glaive blade on the viewer's left behind her shoulder, as in the front view, without covering her face.

Draw a character expression sheet containing exactly four head-and-shoulders portraits of this same character, arranged in a clean 2x2 grid. Top-left: neutral. Top-right: determined. Bottom-left: hurt. Bottom-right: smirk. Only the facial expressions change; everything else stays identical.
- Neutral: calm, relaxed face, eyes looking straight ahead, mouth closed, as in the reference.
- Determined: brows lowered and drawn together, intense narrowed eyes, firm closed mouth and clenched jaw.
- Hurt: a pained wince, inner eyebrows raised and pinched, eyes squeezed partway shut, teeth clenched. No blood, no wounds, no gore.
- Smirk: confident, with one corner of the mouth raised in an asymmetric half-smile and one eyebrow slightly raised.
All four portraits face directly forward with the same head angle and upright posture. Every portrait must be exactly the same size: tops of the hair, eyes, chins and shoulders aligned in every quadrant, with the whole head, all hair and both shoulders visible and never touching the edges or neighboring portraits. Flat cel-shaded anime game art matching the second reference: clean thin dark outlines, crisp two-tone cel shading with one darker tone per color, no gradients, no painterly rendering, no 3D render. Plain uniform light grey background. Fully clothed, livestream-safe. Original fictional character, not resembling any real person or existing character. No text, no labels, no borders, no watermark.

The third reference is a previous draft of this expression sheet. Keep its good facial expressions, armor and consistency, but correct the framing: in that draft the tips of the top two portraits' ponytails are cut off, and the bottom portraits nearly touch the ones above.
CRITICAL FRAMING: Draw every portrait smaller within its quadrant, occupying only about 80 percent of each quadrant's height. Leave a wide, clearly visible band of empty light grey background above every ponytail, especially at the top edge of the image, and a wide band of empty light grey background between the two rows. The entire pointed top of each ponytail must be fully drawn and closed by an outline. Use the same smaller scale for all four portraits. Make her eyes slightly narrower and more mature, like the first two references, and keep the gold hair clasp small like those references.
```

### Glaive warrior — pass 3

- Time: 2027-01-01, 08:48:55 AM ET
- Aspect ratio: 1:1
- Output: glaive_pass3.jpg (not committed)
- Result: Selected for the final.
- References:
  - boss-glaive_pick_seed2201.png (not committed)
  - concept-art/placeholders/2027-01-01/turnarounds/glaive_turnaround.png
  - glaive_pass1.jpg (not committed)

Prompt:

```text
The first reference image is the approved design of an original character, and the second is her turnaround sheet. Preserve her exact face, hairstyle and outfit.
She is a clearly adult East Asian woman around 30. Mature slender oval face with a defined chin, narrow dark eyes with subtle dark eyeliner, thin dark eyebrows, fair skin, small muted rose lips. Jet-black hair in a high ponytail held by a small gold ornamental clasp, with swept side bangs across her forehead and two long straight locks framing her face and falling past her chest. Fully covering dark crimson-red armor with gold trim: high closed collar with gold wave patterns, upper chest plate with two horizontal gold lines and a gold diamond lattice, layered segmented shoulder guards edged in gold. Keep her more slender, narrower shoulders. Show only the upper part of the silver glaive blade on the viewer's left behind her shoulder, as in the front view, without covering her face.

Facial expression reference sheet of this exact character. Square canvas, four equal square panels in a 2x2 grid, separated by generous empty space.
Top-left panel: NEUTRAL, calm face, relaxed eyes, closed mouth.
Top-right panel: DETERMINED, brows furrowed down, intense narrowed eyes, closed firm mouth.
Bottom-left panel: HURT, inner brows raised in pain, eyes squeezed shut, grimacing with clenched teeth. No blood or wounds.
Bottom-right panel: SMIRK, confident asymmetric half-smile, one corner of her mouth raised.

The third image is a previous draft. Reuse its consistent adult face, hair, armor and expressions, but zoom out so each bust is smaller and completely framed. In every panel, the character's bust must fit entirely inside the central portion of that panel, with a large empty margin above the ponytail and below the chest. Do not crop any hair. The entire black ponytail, including its rounded top above the gold clasp, must be visible with empty background above it.
Each panel is a head-and-shoulders portrait, front view, identical head angle, identical scale and identical placement. In all four panels place the glaive blade behind her on the viewer's left at exactly the same height and angle, with its tip at the same level as the gold hair clasp.
Match the flat cel-shaded anime style of the second reference: clean thin dark outlines, crisp two-tone cel shading, no gradients. Plain uniform light grey background across the whole image. Fully clothed, livestream-safe, original character. No text, no labels, no panel borders, no watermark.
```
- 2027-01-01: GDD v0.5 and Boss #1, player-controller and Sector 1 encounter specs revised by the Jam Game & Boss Designer Grok Bot (text drafted with AI, reviewed by the coordinator bot).
- 2027-01-01: Key-location modeler notes (01, 03, 04) written by the Jam World & Level Artist Grok Bot (text drafted with AI; no images generated).
- 2027-01-01: Proton/CachyOS Windows-build test recipe written by the Jam Build, QA & Submission Lead Grok Bot (text drafted with AI; not yet run on hardware).

# 2027-01-01: Robot enemy weapon concept sheets

## Tools

- Grok Bot built-in cloud image generation (GenerateImage, Grok Imagine): all generated artwork.
- Python with Pillow and NumPy: cropping, background normalization, mirroring, scaling, compositing, drawing the Gunner's final VFX panel, and adding labels. Script: `assemble_finals.py`. ImageMagick: inspecting images.
- No jobs were run on REX MODE's PCs. Nothing was committed to git. No third-party licensed assets were added.

Spec source: zurgace/aigamejamarpg, branch `claude-mode`, commit 816b3d9, `docs/design/sector1-encounters-spec.md`.

## Passes and finals

- R-1 Striker: 3 of 7 passes. Final: `concept-art/placeholders/2027-01-01/robot-girls/weapons/striker_weapon.png`.
- R-2 Lancer: 3 of 7 passes. Final: `concept-art/placeholders/2027-01-01/robot-girls/weapons/lancer_weapon.png`.
- R-3 Gunner: 4 of 7 passes. Final: `concept-art/placeholders/2027-01-01/robot-girls/weapons/gunner_weapon.png`.

## Assembly

All finals are 1920×1080 PNG sheets on light grey (239,239,239).

- Striker: pass 2 side, top, VFX and scale views. The scale view was mirrored horizontally so the arm-blade sits on her right forearm.
- Lancer: pass 2 side, top, cloaked and VFX views, plus pass 3 scale view. The top view's spearhead was narrowed to make an edge-on projection. The held spear was lengthened by inserting a plain shaft section, making it about 2.6 m for an assumed robot height of 1.75 m (the spec does not state the robot's height).
- Gunner: pass 4 side, top, front and scale views. The attack-color panel was redrawn with the same white effects for readability.

## Generation log

### R-1 Striker — pass 1

- File: striker_pass1.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/combat_turnaround.png`
- Notes: Clean sheet, but the robot holds the blade by hand like a sword instead of wearing an arm-blade; robot hips and thighs slimmer than the character pick.

Prompt:

> Weapon concept sheet for one short, wide arm-blade for the white-and-black combat android in the references. The arm-blade is about 1 meter long overall: a black and white forearm cuff that fits over the outer side of her right forearm, attached firmly to one broad, short, slightly tapered angular cleaver-like blade. The blade core is white with a black central ridge; the entire lower cutting edge is a bright glowing white strip; a second upper edge is a thicker black spine with two thin parallel bright red accent lines running along the blade. A few thin red lines also run around the cuff. Four elements arranged in a clean layout: (1) top-left, large horizontal orthographic SIDE view of the weapon alone, cuff on the left and blade tip pointing right, showing the broad face of the blade; (2) below it, horizontal orthographic TOP view of the same weapon alone at the same length and aligned, showing the thin flattened blade and the oval opening of the cuff; (3) on the right third of the image, full-height front-facing robot wearing and holding the same arm-blade on her right forearm, standing upright and squared, holding it low beside her thigh pointing down and slightly outward, other arm relaxed; (4) bottom-left, small VFX swatches on a dark charcoal rounded rectangle: a white crescent slash trail with the white blade edge glowing, and separately a low horizontal red circular ring and red glowing blade lines. Original game weapon concept sheet, same flat cel-shaded anime style as the two reference images: clean thin dark outlines, flat colors, crisp two-tone cel shading. Plain uniform light grey (#EFEFEF) background everywhere, no floor shadows. The weapon is original, made of a few large, simple, solid connected shapes suitable for a low-poly realtime game model; no floating parts, no tiny greebles. Every view shows exactly the same weapon design. The robot is the same clearly adult character from the references, fully covered in opaque armor, no skin, no nudity, non-sexual neutral standing pose, full body from head to feet visible, weapon and robot at a consistent realistic scale relative to each other. A single intact shoe heel under each foot. No text, no letters, no numbers, no labels, no logos, no branding. Generous spacing between elements; nothing cropped or overlapping.

### R-1 Striker — pass 2

- File: striker_pass2.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/combat_turnaround.png`
  - striker_pass1.jpg (not committed)
- Notes: Arm-blade now mounted on the forearm, but on her left arm; cuff differs slightly from isolated views. Selected for the final; the scale view was mirrored to put the blade on her right arm.

Prompt:

> Corrected weapon concept sheet based on the third reference image, keeping the same clean layout and the same white, black and red blade design. The first two reference images define the character. Make these changes:
> 1) The robot must WEAR the weapon as a forearm arm-blade, not hold a sword handle. Remove any sword handle from the scale view. The black-and-white cuff is strapped snugly around the outside of her right forearm, between elbow and wrist, and the broad blade is rigidly fixed to that cuff and extends straight past the back of her right hand. Her open right hand remains visible underneath the blade with relaxed fingers. Her left arm has no weapon.
> 2) Make both isolated weapon views match that design: the rear of the weapon is a hollow open forearm cuff, a large oval tube in which the forearm fits, rigidly connected to the same broad short blade. Show a small hollow cuff opening.
> 3) Match the first reference's body proportions: full rounded wide hips, thick thighs, narrow shoulders. The robot stands upright, neutral, arm held low.
> 4) Shorten and widen the blade slightly so it reads as a short wide arm-blade, about the length from her elbow to a little beyond her hand; overall length roughly half her height.
> Keep: large horizontal orthographic side view at upper left; equally long aligned orthographic top view directly beneath it; full-body robot on the right; dark VFX panel at lower left with a white crescent slash and a separate red circular sweep ring. Bright white glowing cutting edge along the lower edge, thin red accent lines on the black upper spine. Original game weapon concept sheet, same flat cel-shaded anime style as the two reference images: clean thin dark outlines, flat colors, crisp two-tone cel shading. Plain uniform light grey (#EFEFEF) background everywhere, no floor shadows. The weapon is original, made of a few large, simple, solid connected shapes suitable for a low-poly realtime game model; no floating parts, no tiny greebles. Every view shows exactly the same weapon design. The robot is the same clearly adult character from the references, fully covered in opaque armor, no skin, no nudity, non-sexual neutral standing pose, full body from head to feet visible, weapon and robot at a consistent realistic scale relative to each other. A single intact shoe heel under each foot. No text, no letters, no numbers, no labels, no logos, no branding. Generous spacing between elements; nothing cropped or overlapping.

### R-1 Striker — pass 3

- File: striker_pass3.jpg (not committed)
- Aspect ratio: 3:4
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/combat_turnaround.png`
  - striker_pass1.jpg (not committed)
  - striker_pass2.jpg (not committed)
- Notes: Blade is on the correct right arm, but the connection from cuff to blade is unclear and appears partly hand-held.

Prompt:

> Single full-body scale illustration of the original adult white-and-black combat android from the first two references, viewed straight from the front, standing upright in a neutral squared pose. Preserve her design exactly: white bob-shaped helmet, black face with thin cyan visor, white armor, black joints, narrow shoulders, full wide hips and thick thighs as in the first reference, white heeled mechanical feet with one heel each. She wears ONE short wide arm-blade on HER RIGHT forearm, which appears on the LEFT side of the image. Copy the attached-blade construction from the fourth image but put it on the image-left arm. Copy the blade shape and colors exactly from the weapons in the third image: black cuff strapped around the forearm, white cuff plate, broad white blade with black upper spine, two thin red lines along the spine, white glowing lower cutting edge, angled tip. The cuff wraps snugly around her right forearm and the blade is fixed to the outside of the forearm, extending past her relaxed open hand. No hand grip. Her right arm hangs low, blade pointing down and outward. The entire arm-blade from the rear of the cuff to the tip is about half her body height. Her other arm, on the image-right, hangs relaxed and empty. Whole body and weapon visible with margins. Same flat cel-shaded anime style, clean thin dark outlines, two-tone shading. Plain uniform light grey background, no shadows. Fully covered opaque armor, no skin, livestream-safe. No text, no logos.

### R-2 Lancer — pass 1

- File: lancer_pass1.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/infiltrator_turnaround.png`
- Notes: Side and top views are nearly identical; held spear is shorter than the requested 1.5 body heights; VFX lane is only a thin line.

Prompt:

> Weapon concept sheet for one long spear for the matte black-and-gold infiltrator android in the references. The spear is 2.6 meters long, about 1.5 times the robot's height: a straight slender matte black shaft with simple gold rings, a black wrapped central grip, a single elongated diamond-shaped black spearhead with gold collar and a bright white tip, and a short blunt gold butt cap. Thin red accent lines run along the base of the spearhead and partway down the upper shaft. Two sweeping side edges make the spearhead able to cut as well as thrust. Layout: the left two-thirds contain (1) at the top, a large horizontal orthographic SIDE view of the whole spear alone, spearhead pointing right; (2) below it, the same spear alone in orthographic TOP view, same length and aligned, showing the flat upper face; (3) below that, a CLOAKED state of the exact same spear, same side view and length, rendered as a faint translucent distorted shimmer with a dotted cyan outline, still recognizable, with no white or red glow. Right third: (4) full-height front-facing robot standing in a neutral upright pose, holding the same spear diagonally across the front of her body with one hand, spearhead up, entire spear visible. Bottom-left/center beneath the cloaked spear: (5) a small dark charcoal swatch area with three simple effects: a white straight thrust streak from a white spear point, a red straight floor lane with a small red triangle, and a red circular sweep ring. Original game weapon concept sheet, same flat cel-shaded anime style as the two reference images: clean thin dark outlines, flat colors, crisp two-tone cel shading. Plain uniform light grey (#EFEFEF) background everywhere, no floor shadows. The weapon is original, made of a few large, simple, solid connected shapes suitable for a low-poly realtime game model; no floating parts, no tiny greebles. Every view shows exactly the same weapon design. The robot is the same clearly adult character from the references, fully covered in opaque armor, no skin, no nudity, non-sexual neutral standing pose, full body from head to feet visible, weapon and robot at a consistent realistic scale relative to each other. A single intact shoe heel under each foot. No text, no letters, no numbers, no labels, no logos, no branding. Generous spacing between elements; nothing cropped or overlapping.

### R-2 Lancer — pass 2

- File: lancer_pass2.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/infiltrator_turnaround.png`
  - lancer_pass1.jpg (not committed)
- Notes: Improved VFX; held spear still close to the robot's own height; top view still similar to side view. Selected for isolated views, cloaked state and VFX.

Prompt:

> Corrected weapon concept sheet based on the third reference image, keeping the same black-and-gold spear design. The first two reference images define the character. Make these changes:
> 1) On the right, the robot holds a much longer spear: 2.6 meters, clearly one and a half times her own height. Place this standing scale view on the right half. Make the robot smaller if necessary so the entire spear fits: her head-to-feet height should be only about 60 percent of the image height. The spear runs diagonally from lower left near her feet to upper right, and its diagonal length is 1.5 times the robot's height. She stands neutrally, holding the wrapped central grip with one hand. The spearhead is large enough to read from far away.
> 2) Left half: three horizontal views of the spear alone, all the same length and aligned. Top: orthographic SIDE view with the broad diamond spearhead, white tip, thin red accent lines and gold collar. Middle: orthographic TOP view rotated 90 degrees about the spear's long axis, showing the spearhead edge-on as a very narrow flat diamond, with the central grip and gold rings. Bottom: CLOAKED state, repeat of the broad side view drawn as a translucent pale grey distorted shimmer with a dotted cyan outline, no red or white glow.
> 3) Bottom left: dark charcoal VFX panel containing three clearly separated effects: a white spear-point thrust streak; a wide solid red rectangular floor lane in perspective beside a red outlined triangle; and a complete red elliptical sweep ring.
> 4) Match the first reference's character: matte black and gold armor, faceless helmet with swept fins, narrow shoulders, full wide hips and thick thighs. Original game weapon concept sheet, same flat cel-shaded anime style as the two reference images: clean thin dark outlines, flat colors, crisp two-tone cel shading. Plain uniform light grey (#EFEFEF) background everywhere, no floor shadows. The weapon is original, made of a few large, simple, solid connected shapes suitable for a low-poly realtime game model; no floating parts, no tiny greebles. Every view shows exactly the same weapon design. The robot is the same clearly adult character from the references, fully covered in opaque armor, no skin, no nudity, non-sexual neutral standing pose, full body from head to feet visible, weapon and robot at a consistent realistic scale relative to each other. A single intact shoe heel under each foot. No text, no letters, no numbers, no labels, no logos, no branding. Generous spacing between elements; nothing cropped or overlapping.

### R-2 Lancer — pass 3

- File: lancer_pass3.jpg (not committed)
- Aspect ratio: 1:1
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/infiltrator_turnaround.png`
  - lancer_pass1.jpg (not committed)
- Notes: Useful upright scale view with spear separated from body; spear is still only about 1.2 times the robot's height. Selected for the scale view; shaft lengthened during compositing.

Prompt:

> Single full-body scale illustration showing an unusually long spear beside its wielder. The wielder is the original adult matte black-and-gold infiltrator android from the first two references: faceless black helmet with swept fins, gold trim lines, narrow shoulders, full wide hips, thick thighs, single-stiletto mechanical heels. She stands facing the viewer in a neutral upright pose on the left-center of the image, occupying only the lower two-thirds of the image height. The spear is from the third reference: straight slender matte black shaft, gold rings, black wrapped grip, single large elongated black diamond spearhead with a white tip and thin red accent lines, gold butt cap. The spear is VERY LONG: 2.6 m, one and a half times the height of the 1.75 m robot. It stands vertically on the right side of the image, immediately beside her, butt resting just above the ground line and spearhead reaching far above her head, by an extra half of her body height. Her left hand (image right), arm slightly away from her body, grasps the spear shaft naturally. The entire spear is visible and does not cross or overlap her body. Keep a small margin around everything. Same flat cel-shaded anime style, thin dark outlines, crisp two-tone shading. Plain uniform light grey background, no shadows. Clearly adult, fully covered opaque armor, no skin, livestream-safe. No text, no logos.

### R-3 Gunner — pass 1

- File: gunner_pass1.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/assault_turnaround.png`
- Notes: Second weapon view duplicates the side view; carbine is predominantly crimson; small white artifact at the muzzle.

Prompt:

> Weapon concept sheet for one long sci-fi energy carbine for the crimson-and-gunmetal assault android in the references. The carbine is about 1.1 meters long, a conventional two-handed shoulder weapon with straight long silhouette: a simple angular gunmetal body, matte muted crimson armor panels, a short shoulder stock at the back, pistol grip and trigger guard underneath, a forward vertical support grip, one compact rectangular energy cell inserted under the middle, and a long straight barrel in a chunky angular shroud ending in a single round muzzle. A small white laser emitter sits just below the muzzle. A simple sliding charging block on top cycles between shots. The wide angular rear stock and solid fore-end are reinforced for a close-range shove. All crimson plating is matte and does not glow. Layout: left two-thirds contain (1) at the top, large horizontal orthographic SIDE view of the carbine alone, stock on the left and muzzle pointing right; (2) below it, orthographic FRONT view of the same carbine alone, looking straight into the muzzle, showing its symmetrical width, muzzle, handguards and grips stacked vertically; (3) in the middle-right next to the front view or below, a small dark charcoal VFX swatch with a thin dashed white laser line, one white diamond-shaped projectile, two identical white projectiles side by side, and a white impact arc. Only white light effects; no red glowing effects. Right third: (4) full-height slightly three-quarter front-facing robot, with her long crimson and gunmetal mechanical cable ponytail, standing neutral and upright, holding the same carbine with both hands horizontally and slightly downward across her waist, true scale. Original game weapon concept sheet, same flat cel-shaded anime style as the two reference images: clean thin dark outlines, flat colors, crisp two-tone cel shading. Plain uniform light grey (#EFEFEF) background everywhere, no floor shadows. The weapon is original, made of a few large, simple, solid connected shapes suitable for a low-poly realtime game model; no floating parts, no tiny greebles. Every view shows exactly the same weapon design. The robot is the same clearly adult character from the references, fully covered in opaque armor, no skin, no nudity, non-sexual neutral standing pose, full body from head to feet visible, weapon and robot at a consistent realistic scale relative to each other. A single intact shoe heel under each foot. No text, no letters, no numbers, no labels, no logos, no branding. Generous spacing between elements; nothing cropped or overlapping.

### R-3 Gunner — pass 2

- File: gunner_pass2.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/assault_turnaround.png`
  - gunner_pass1.jpg (not committed)
- Notes: Good side, top and front views; colors still predominantly crimson; VFX projectiles look like generic arrows.

Prompt:

> Corrected weapon concept sheet based on the third reference image, keeping the same carbine silhouette but changing its color balance. The first two reference images define the character. Make these changes:
> 1) The carbine should be mostly dark gunmetal grey with smaller matte muted crimson panels, matching the gunmetal portions of the robot. About 70 percent gunmetal and 30 percent crimson. No crimson glow.
> 2) Upper left: large horizontal orthographic SIDE view of the carbine alone, stock left, muzzle right.
> 3) Directly below the left part: a true orthographic TOP view of the exact same carbine, same length and aligned with the side view. This is looking straight down from above: a narrow symmetrical elongated shape, with the square end of the stock on the left, wider receiver in the middle, narrow barrel on the right, round muzzle visible only as the front edge. Do NOT draw another side view. Add beside it or below it a small orthographic FRONT view looking straight at the muzzle, tall and narrow.
> 4) Remove the stray white streak from the muzzle.
> 5) Dark charcoal VFX panel at the bottom with a thin dashed white laser, a single white projectile, a pair of white projectiles, and a white impact arc. White effects only.
> 6) On the right, full-body robot in a neutral upright stance holding the same mostly-gunmetal carbine with both hands at low ready. Preserve her crimson mask, long mechanical cable ponytail, shoulder armor, wide hips and thick thighs from the first reference. Original game weapon concept sheet, same flat cel-shaded anime style as the two reference images: clean thin dark outlines, flat colors, crisp two-tone cel shading. Plain uniform light grey (#EFEFEF) background everywhere, no floor shadows. The weapon is original, made of a few large, simple, solid connected shapes suitable for a low-poly realtime game model; no floating parts, no tiny greebles. Every view shows exactly the same weapon design. The robot is the same clearly adult character from the references, fully covered in opaque armor, no skin, no nudity, non-sexual neutral standing pose, full body from head to feet visible, weapon and robot at a consistent realistic scale relative to each other. A single intact shoe heel under each foot. No text, no letters, no numbers, no labels, no logos, no branding. Generous spacing between elements; nothing cropped or overlapping.

### R-3 Gunner — pass 3

- File: gunner_pass3.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/assault_turnaround.png`
  - gunner_pass2.jpg (not committed)
- Notes: Recolored the entire carbine grey, losing all crimson.

Prompt:

> Edit the third reference image, preserving its exact layout, carbine shapes, character and views. Change the carbine colors consistently in all four depictions (side view, top view, front view, and the carbine held by the robot): make the main body, long barrel shroud, stock and grips dark gunmetal grey, the same grey as the robot's gunmetal limbs. Keep matte muted crimson only on a few small accent panels, about one quarter of the surface. Do not change the robot herself. Also replace the graphics inside the dark charcoal VFX panel: draw a thin dashed white laser line, and below it three glowing white spherical energy projectiles with short white trails (one single projectile, then a pair of two projectiles), and a white semicircular impact arc. All VFX pure white. Don't use arrows. Same flat cel-shaded anime style as the references, light grey background. Clearly adult robot in fully opaque armor, no skin, livestream-safe. No text, no logos.

### R-3 Gunner — pass 4

- File: gunner_pass4.jpg (not committed)
- Aspect ratio: 16:9
- References:
  - `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
  - `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/assault_turnaround.png`
  - gunner_pass3.jpg (not committed)
  - gunner_pass2.jpg (not committed)
- Notes: Selected: two-tone crimson and gunmetal carbine with side, top, front and scale views.

Prompt:

> Edit the third reference image. Preserve its exact composition, all four views, the carbine geometry and the robot. The carbine in every view is currently entirely grey; give it two-tone coloring. Keep the main barrel shroud, lower receiver and grips gunmetal grey. Change these specific carbine parts to the same muted matte crimson as the carbine in the fourth reference image: the rear shoulder stock, the energy magazine under the middle, and a crimson stripe along the upper edge of the receiver. Apply the same two-tone color scheme to the side view, top view, front view and the carbine in the robot's hands. The result must clearly show both gunmetal grey and crimson. Crimson is matte and never glows. Replace the four projectiles in the dark VFX panel with three glowing white round projectiles: one single projectile above, and two projectiles beside each other below it. Keep the dashed white laser and white impact arc. Same flat cel-shaded anime style, clean outlines, light grey background. Adult robot, fully opaque armor, livestream-safe. No text, no logos.

- 2027-01-01: Sector 2/3 and skybox modeler notes, and Cradle Chamber notes updated to GDD v0.5.1, written by the Jam World & Level Artist Grok Bot (text drafted with AI; no images generated).

## SFX set 3 and audio docs v0.5 (2027-01-01)

33 original procedural WAVs (48 kHz, 24-bit, mono) in `Assets/_Game/Audio/sfx/2027-01-01-set3/`, generated by `make_sfx_2027-01-01_set3.py`, a Python script written by the Jam Audio & Trailer Producer Grok Bot. The script uses NumPy, SciPy and soundfile, the same toolchain as sets 1–2. No third-party samples, recordings or voices were used. Loudspeaker taunts were skipped on purpose. The generator script is committed alongside the WAVs and README.

The set covers Boss #1 telegraphs, glaive swings, stagger, deathblow prompt, phase-transition stinger, nameplate slam and shutdown; player perfect parry, guard, damage, low-HP loop and death; jump, wall jump, mantle, respawn and checkpoint; and a UI error sound. Set 1 `parry_clang_01.wav`–`parry_clang_04.wav` are the normal parry set; set 3 `perfect_parry_01.wav`–`perfect_parry_04.wav` are the perfect parry set. `player_low_hp_loop.wav` is a 3.200 s seamless loop. `phase_transition_stinger_01.wav` is 2.666667 s (2 bars at 180 BPM) and is meant to start on a non-final deathblow. These are placeholder sounds awaiting a listening pass in game.

Trailer, music and Unity audio integration docs were updated to GDD v0.5 timing: `docs/trailer/trailer-cue-sheet.md`, `docs/trailer/trailer-shot-plan.md`, `docs/trailer/build-requirements.md`, `docs/audio/sector1-duelist-music-direction.md` and `docs/audio/unity-audio-integration.md`. No music was generated. Suno remains pending the owner's decision on the plan and commercial rights.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (Jam Audio & Trailer Producer) | Not shown | `make_sfx_2027-01-01_set3.py`, 33 placeholder SFX and README.md in `Assets/_Game/Audio/sfx/2027-01-01-set3/`; updated trailer, music-direction and Unity audio integration docs to GDD v0.5 | 2027-01-01 (ET) | [xAI Terms of Service](https://x.ai/legal/terms-of-service) |
| Python | Same toolchain as sets 1–2 | Ran the set 3 synthesis script | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | Same toolchain as sets 1–2 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | Same toolchain as sets 1–2 | Filtering and synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | Same toolchain as sets 1–2 | Wrote 48 kHz 24-bit mono WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |

# 2027-01-01: Robot enemy helmet-visor state sheets

Placeholder visor state sheets for the three faceless robot enemy types. The robots' designs are faceless, so these sheets show gameplay states instead of facial expressions: Idle / Neutral, Alert / Aggro, Telegraph, and Hurt / Stunned.

Nothing was committed to git. Nothing from zurgace/placeholder-mmo was used. Only final sheets should be considered for commit under Git LFS; keep attempts and working files out of the repository.

Spec source: zurgace/aigamejamarpg, branch `claude-mode`, commit `d5aee08b1bf75b01d862b8e08568a1d6861b0fb7`, `docs/design/sector1-encounters-spec.md`.

## Tools and licensed assets

- Cloud GenerateImage: Grok Bot's built-in cloud image generator (Grok Imagine), used for all 6 generation passes. The tool does not expose seeds.
- Python with Pillow and NumPy: cropped reference images, cropped and scaled portraits, composited the sheets, recolored the Striker and Lancer telegraph visors to make the small red variants, and created the Lancer cloak inset.
- ImageMagick: added labels and exported PNG files. Assembly script: `attempts/assemble.py`.
- DejaVu Sans Bold and DejaVu Sans: locally installed system fonts used for labels, distributed under the Bitstream Vera / DejaVu font license.
- No third-party art assets were added. Reference images are earlier placeholder concepts for this project.

## Finals and passes

| Type | Passes used | Cap | Final | Source |
|---|---|---|---|---|
| R-1 Striker | 2 | 7 | `concept-art/placeholders/2027-01-01/robot-girls/visors/striker_visor.png` | `striker_pass2.jpg (not committed)` |
| R-2 Lancer | 2 | 7 | `concept-art/placeholders/2027-01-01/robot-girls/visors/lancer_visor.png` | `lancer_pass2.jpg (not committed)` |
| R-3 Gunner | 2 | 7 | `concept-art/placeholders/2027-01-01/robot-girls/visors/gunner_visor.png` | `gunner_pass2.jpg (not committed)` |

## Color decisions

- Line 27: Striker has a bob-shaped white helmet and a cyan visor.
- Line 28: Gunner's crimson plating is cosmetic and matte and must never pulse or glow. Line 347 repeats this requirement.
- Line 29: Lancer is matte black and gold with a mask face plate; its subtle cyan rim is not a telegraph.
- Line 45: white means parryable; red means unparryable. Line 46 specifies the white diamond and related cues.
- Lines 60 and 63: Striker's red Low sweep starts in S2. Lines 69–72: all Gunner attacks are white. Lines 86–88: Lancer has white and red attacks.
- Lines 110 and 142–144: Lancer cloak is a shimmer with a dotted cyan outline; a cloaked Lancer cannot attack and must fully reveal before telegraphing. Entering Broken clears telegraphs.
- The spec does not define base visor lights for the Lancer or Gunner. Their original masks are blank. Added gold visor light for the Lancer and cyan-blue visor light for the Gunner are proposed additions.
- The Gunner sheet has no red telegraph variant because all of its listed attacks are parryable.

## Notes on the finals

- Helmet shapes are largely consistent, with small differences in seams, fins, trim and viewing angle between states.
- Striker and Lancer alert poses turn the head as well as lowering it. Alert visor lines are brighter, but not dramatically thinner than idle lines.
- Lancer hurt/stunned has interrupted gold trim on the helmet, which can look like damage.
- Gunner hurt/stunned has a few small scratches on the helmet and a slight crack-like mark near the top right of the mask. Gunner shading is slightly more detailed than the hero sheet.
- Lancer and Gunner visor lights are additions to their original blank masks.

## Generation log

### R-1 Striker — pass 1

- Time: 01/01/2027, 08:57:44 AM EST
- Aspect ratio: 4:3
- Output: `striker_pass1.jpg (not committed)`
- Result: Good helmet consistency. Idle and alert visors and posture nearly identical; hurt outer helmet tilts less than inner visor.
- References:
  - `striker_pick.png (not committed)`
  - `concept-art/placeholders/2027-01-01/robot-girls/combat-android_r3_pick.jpg`
  - `striker_turnaround.png (not committed)`
  - `hero_expressions.png (not committed)`

Prompt:

> Create a gameplay helmet-visor state sheet of one original, clearly adult feminine faceless robot, wearing fully opaque armor. The first, second and third reference images show the approved character and her helmet; preserve that exact design. The fourth reference is only the rendering style and layout reference: do not copy the human man or his equipment.
> The approved character is the white-and-black robot. Copy her exact helmet: a smooth rounded white helmet shaped like a short bob haircut, framing a large glossy black featureless face visor, with white pointed cheek plates at the lower left and right forming a small chin. A single gently curved horizontal cyan visor line crosses the middle of the black visor. Black segmented mechanical neck, white chest armor with black shoulder joints and inner shoulder panels, rounded white shoulder caps. Base visor color: cyan.
>
> Exactly four head-and-shoulders portraits of the same robot, arranged in a clean 2x2 grid. Crop at the upper chest just below the shoulders. All portraits are nearly frontal, with a very slight consistent three-quarter turn, at the same scale. The helmet itself is a rigid object: identical silhouette, size, shape, seams, trim and attachment position in every portrait. Only the visor light, head tilt and slight shoulder posture change. Absolutely no human face, eyes, nose, mouth, skin or organic hair.
> - Top-left, idle/neutral: head level, shoulders relaxed and even. A dim, calm, continuous horizontal cyan visor line.
> - Top-right, alert: head lowered slightly forward with chin tucked, shoulders squared and slightly raised and tense. The visor line is brighter cyan and narrowed to a thin sharp line.
> - Bottom-left, telegraph: head level and focused, shoulders set forward for an attack. The entire visor line flashes bright white, with a small contained white glow limited to the visor line. Draw this portrait slightly smaller and toward the left side of its quadrant, leaving generous empty background on the right side of that quadrant for a small inset that will be added later.
> - Bottom-right, hurt/stunned: head tilted clearly sideways about 20 degrees, one shoulder dropped and the other raised. The cyan visor line flickers and glitches into several broken, uneven, offset segments. No blood, no gore.
>
> Flat cel-shaded 2D anime game art matching the fourth reference: clean thin dark outlines, crisp two-tone cel shading, minimal flat highlights. No painterly rendering and no 3D render. Plain uniform light grey background, #e1e5e8. Leave wide empty gaps between all four portraits, and empty space above each head for labels to be added later. Every whole helmet and both shoulders must be visible, not touching the image edges or neighboring portraits. Livestream-safe. No weapons, no text, no labels, no borders, no watermark.

### R-1 Striker — pass 2

- Time: 01/01/2027, 08:58:12 AM EST
- Aspect ratio: 4:3
- Output: `striker_pass2.jpg (not committed)`
- Result: Selected. Clearer alert posture and visor differences. Built-in labels removed during assembly.
- References:
  - `striker_pass1.jpg (not committed)`
  - `striker_pick.png (not committed)`
  - `hero_expressions.png (not committed)`

Prompt:

> Revise the first reference image, a four-panel gameplay visor state sheet of an original adult feminine faceless robot. Keep its character design, colors, clean 2x2 layout and flat cel-shaded anime style. The second reference is the original character design, and the third is only the rendering style reference. Do not include the human character.
> The approved character is the white-and-black robot. Copy her exact helmet: a smooth rounded white helmet shaped like a short bob haircut, framing a large glossy black featureless face visor, with white pointed cheek plates at the lower left and right forming a small chin. A single gently curved horizontal cyan visor line crosses the middle of the black visor. Black segmented mechanical neck, white chest armor with black shoulder joints and inner shoulder panels, rounded white shoulder caps. Base visor color: cyan.
>
> The main problem to fix: the top-left idle and top-right alert portraits currently look almost identical. Make all four states clearly distinguishable. Use a consistent slight three-quarter view so forward head movement is visible, while keeping the visor readable.
>
> - Top-left IDLE: head upright and level, relaxed shoulders. The visor is a DIM, muted cyan continuous line with no glow.
> - Top-right ALERT: the head is distinctly pitched downward and thrust slightly forward, chin tucked toward the chest; both shoulders are raised and hunched slightly forward in a tense aggressive posture. The visor is a very bright luminous cyan line, much thinner than the idle line, with a narrow intense shape. Do not just copy the idle pose.
> - Bottom-left TELEGRAPH: focused forward head, shoulders squared and braced. The visor line flashes bright pure white with a contained white glow. Only the visor light is white; everything else retains its normal colors.
> - Bottom-right HURT/STUNNED: the entire rigid helmet, including its outer shell, tilts sideways about 25 degrees and recoils backward. Shoulders are uneven, one raised and one dropped. The cyan visor line is clearly glitched: irregular broken dashes separated by large dark gaps, with offset flickering fragments. The helmet itself remains intact and undamaged; only its light glitches.
>
> Keep the exact same helmet shape, proportions, seams and trim across all four portraits. The helmet is one rigid piece. Each portrait is head and shoulders, cropped at the upper chest. No human facial features: no eyes, nose, mouth, skin or hair. Flat 2D cel-shaded anime illustration with clean dark linework and simple two-tone shading, like the third reference. Uniform plain light grey background #e1e5e8. Four equally sized portraits, well separated, with clear empty space above and beside them. Fully covered in opaque armor, livestream-safe. No text, labels, borders, icons, weapons or watermark.

### R-2 Lancer — pass 1

- Time: 01/01/2027, 08:57:44 AM EST
- Aspect ratio: 4:3
- Output: `lancer_pass1.jpg (not committed)`
- Result: Good design. Alert posture subtle; hurt helmet is cracked while its visor remains mostly continuous; fins vary slightly.
- References:
  - `lancer_pick.png (not committed)`
  - `concept-art/placeholders/2027-01-01/robot-girls/infiltrator_final_r2v2.jpg`
  - `lancer_turnaround.png (not committed)`
  - `hero_expressions.png (not committed)`

Prompt:

> Create a gameplay helmet-visor state sheet of one original, clearly adult feminine faceless robot, wearing fully opaque armor. The first, second and third reference images show the approved character and her helmet; preserve that exact design. The fourth reference is only the rendering style and layout reference: do not copy the human man or his equipment.
> The approved character is the black-and-gold robot. Copy her exact helmet: a sleek matte black tapered helmet with a pointed chin, two swept-back fin-like blades at the rear sides, thin gold trim forming a shallow V across the brow and running down the sides of the black mask. Her gold trim is non-emissive painted metal. Black neck, black shoulder armor with thin gold trim, black upper chest plates. Add only one thin horizontal visor indicator line across the black mask, just below the gold brow trim. Base visor color: soft muted gold, distinct from the gold armor trim. No cyan outline is needed in these portraits; she is fully visible and not cloaking.
>
> Exactly four head-and-shoulders portraits of the same robot, arranged in a clean 2x2 grid. Crop at the upper chest just below the shoulders. All portraits are nearly frontal, with a very slight consistent three-quarter turn, at the same scale. The helmet itself is a rigid object: identical silhouette, size, shape, seams, trim and attachment position in every portrait. Only the visor light, head tilt and slight shoulder posture change. Absolutely no human face, eyes, nose, mouth, skin or organic hair.
> - Top-left, idle/neutral: head level, shoulders relaxed and even. A dim, calm, continuous horizontal gold visor line.
> - Top-right, alert: head lowered slightly forward with chin tucked, shoulders squared and slightly raised and tense. The visor line is brighter gold and narrowed to a thin sharp line.
> - Bottom-left, telegraph: head level and focused, shoulders set forward for an attack. The entire visor line flashes bright white, with a small contained white glow limited to the visor line. Draw this portrait slightly smaller and toward the left side of its quadrant, leaving generous empty background on the right side of that quadrant for a small inset that will be added later.
> - Bottom-right, hurt/stunned: head tilted clearly sideways about 20 degrees, one shoulder dropped and the other raised. The gold visor line flickers and glitches into several broken, uneven, offset segments. No blood, no gore.
>
> Flat cel-shaded 2D anime game art matching the fourth reference: clean thin dark outlines, crisp two-tone cel shading, minimal flat highlights. No painterly rendering and no 3D render. Plain uniform light grey background, #e1e5e8. Leave wide empty gaps between all four portraits, and empty space above each head for labels to be added later. Every whole helmet and both shoulders must be visible, not touching the image edges or neighboring portraits. Livestream-safe. No weapons, no text, no labels, no borders, no watermark.

### R-2 Lancer — pass 2

- Time: 01/01/2027, 08:58:12 AM EST
- Aspect ratio: 4:3
- Output: `lancer_pass2.jpg (not committed)`
- Result: Selected. Clearer alert and broken hurt visor. Some gold trim on the hurt helmet also appears interrupted.
- References:
  - `lancer_pass1.jpg (not committed)`
  - `lancer_pick.png (not committed)`
  - `hero_expressions.png (not committed)`

Prompt:

> Revise the first reference image, a four-panel gameplay visor state sheet of an original adult feminine faceless robot. Keep its character design, colors, clean 2x2 layout and flat cel-shaded anime style. The second reference is the original character design, and the third is only the rendering style reference. Do not include the human character.
> The approved character is the black-and-gold robot. Copy her exact helmet: a sleek matte black tapered helmet with a pointed chin, two swept-back fin-like blades at the rear sides, thin gold trim forming a shallow V across the brow and running down the sides of the black mask. Her gold trim is non-emissive painted metal. Black neck, black shoulder armor with thin gold trim, black upper chest plates. Add only one thin horizontal visor indicator line across the black mask, just below the gold brow trim. Base visor color: soft muted gold, distinct from the gold armor trim. No cyan outline is needed in these portraits; she is fully visible and not cloaking.
>
> The main problem to fix: the top-left idle and top-right alert portraits currently look almost identical. Make all four states clearly distinguishable. Use a consistent slight three-quarter view so forward head movement is visible, while keeping the visor readable.
>
> - Top-left IDLE: head upright and level, relaxed shoulders. The visor is a DIM, muted gold continuous line with no glow.
> - Top-right ALERT: the head is distinctly pitched downward and thrust slightly forward, chin tucked toward the chest; both shoulders are raised and hunched slightly forward in a tense aggressive posture. The visor is a very bright luminous gold line, much thinner than the idle line, with a narrow intense shape. Do not just copy the idle pose.
> - Bottom-left TELEGRAPH: focused forward head, shoulders squared and braced. The visor line flashes bright pure white with a contained white glow. Only the visor light is white; everything else retains its normal colors.
> - Bottom-right HURT/STUNNED: the entire rigid helmet, including its outer shell, tilts sideways about 25 degrees and recoils backward. Shoulders are uneven, one raised and one dropped. The gold visor line is clearly glitched: irregular broken dashes separated by large dark gaps, with offset flickering fragments. The helmet itself remains intact and undamaged; only its light glitches.
>
> Keep the exact same helmet shape, proportions, seams and trim across all four portraits. The helmet is one rigid piece. Each portrait is head and shoulders, cropped at the upper chest. No human facial features: no eyes, nose, mouth, skin or hair. Flat 2D cel-shaded anime illustration with clean dark linework and simple two-tone shading, like the third reference. Uniform plain light grey background #e1e5e8. Four equally sized portraits, well separated, with clear empty space above and beside them. Fully covered in opaque armor, livestream-safe. No text, labels, borders, icons, weapons or watermark.

### R-3 Gunner — pass 1

- Time: 01/01/2027, 08:57:44 AM EST
- Aspect ratio: 4:3
- Output: `gunner_pass1.jpg (not committed)`
- Result: Good design and non-glowing crimson. Idle and alert nearly identical; rendering slightly more detailed than hero sheet.
- References:
  - `gunner_pick.png (not committed)`
  - `concept-art/placeholders/2027-01-01/robot-girls/assault-robot_r3_pick.jpg`
  - `gunner_turnaround.png (not committed)`
  - `hero_expressions.png (not committed)`

Prompt:

> Create a gameplay helmet-visor state sheet of one original, clearly adult feminine faceless robot, wearing fully opaque armor. The first, second and third reference images show the approved character and her helmet; preserve that exact design. The fourth reference is only the rendering style and layout reference: do not copy the human man or his equipment.
> The approved character is the crimson-and-gunmetal robot. Copy her exact helmet: a smooth crimson teardrop-shaped full helmet with a pointed chin, a vertical center seam and two curved panel seams, gunmetal side plates over the ears, and a long high ponytail made of segmented dark grey and crimson mechanical cables. Large rounded crimson shoulder armor, gunmetal chest and neck. Add only one thin horizontal dark visor slit across the crimson mask, containing a single visor indicator line. Base visor color: muted cyan-blue. All crimson plating and crimson cables are matte and cosmetic and must NEVER glow, pulse or emit light, in any state. Do not use any red or crimson light anywhere.
>
> Exactly four head-and-shoulders portraits of the same robot, arranged in a clean 2x2 grid. Crop at the upper chest just below the shoulders. All portraits are nearly frontal, with a very slight consistent three-quarter turn, at the same scale. The helmet itself is a rigid object: identical silhouette, size, shape, seams, trim and attachment position in every portrait. Only the visor light, head tilt and slight shoulder posture change. Absolutely no human face, eyes, nose, mouth, skin or organic hair.
> - Top-left, idle/neutral: head level, shoulders relaxed and even. A dim, calm, continuous horizontal cyan-blue visor line.
> - Top-right, alert: head lowered slightly forward with chin tucked, shoulders squared and slightly raised and tense. The visor line is brighter cyan-blue and narrowed to a thin sharp line.
> - Bottom-left, telegraph: head level and focused, shoulders set forward for an attack. The entire visor line flashes bright white, with a small contained white glow limited to the visor line. Draw this portrait slightly smaller and toward the left side of its quadrant, leaving generous empty background on the right side of that quadrant for a small inset that will be added later.
> - Bottom-right, hurt/stunned: head tilted clearly sideways about 20 degrees, one shoulder dropped and the other raised. The cyan-blue visor line flickers and glitches into several broken, uneven, offset segments. No blood, no gore.
>
> Flat cel-shaded 2D anime game art matching the fourth reference: clean thin dark outlines, crisp two-tone cel shading, minimal flat highlights. No painterly rendering and no 3D render. Plain uniform light grey background, #e1e5e8. Leave wide empty gaps between all four portraits, and empty space above each head for labels to be added later. Every whole helmet and both shoulders must be visible, not touching the image edges or neighboring portraits. Livestream-safe. No weapons, no text, no labels, no borders, no watermark.

### R-3 Gunner — pass 2

- Time: 01/01/2027, 08:58:12 AM EST
- Aspect ratio: 4:3
- Output: `gunner_pass2.jpg (not committed)`
- Result: Selected. Clearer alert posture. Crimson remains non-emissive.
- References:
  - `gunner_pass1.jpg (not committed)`
  - `gunner_pick.png (not committed)`
  - `hero_expressions.png (not committed)`

Prompt:

> Revise the first reference image, a four-panel gameplay visor state sheet of an original adult feminine faceless robot. Keep its character design, colors, clean 2x2 layout and flat cel-shaded anime style. The second reference is the original character design, and the third is only the rendering style reference. Do not include the human character.
> The approved character is the crimson-and-gunmetal robot. Copy her exact helmet: a smooth crimson teardrop-shaped full helmet with a pointed chin, a vertical center seam and two curved panel seams, gunmetal side plates over the ears, and a long high ponytail made of segmented dark grey and crimson mechanical cables. Large rounded crimson shoulder armor, gunmetal chest and neck. Add only one thin horizontal dark visor slit across the crimson mask, containing a single visor indicator line. Base visor color: muted cyan-blue. All crimson plating and crimson cables are matte and cosmetic and must NEVER glow, pulse or emit light, in any state. Do not use any red or crimson light anywhere.
>
> The main problem to fix: the top-left idle and top-right alert portraits currently look almost identical. Make all four states clearly distinguishable. Use a consistent slight three-quarter view so forward head movement is visible, while keeping the visor readable.
>
> - Top-left IDLE: head upright and level, relaxed shoulders. The visor is a DIM, muted cyan-blue continuous line with no glow.
> - Top-right ALERT: the head is distinctly pitched downward and thrust slightly forward, chin tucked toward the chest; both shoulders are raised and hunched slightly forward in a tense aggressive posture. The visor is a very bright luminous cyan-blue line, much thinner than the idle line, with a narrow intense shape. Do not just copy the idle pose.
> - Bottom-left TELEGRAPH: focused forward head, shoulders squared and braced. The visor line flashes bright pure white with a contained white glow. Only the visor light is white; everything else retains its normal colors.
> - Bottom-right HURT/STUNNED: the entire rigid helmet, including its outer shell, tilts sideways about 25 degrees and recoils backward. Shoulders are uneven, one raised and one dropped. The cyan-blue visor line is clearly glitched: irregular broken dashes separated by large dark gaps, with offset flickering fragments. The helmet itself remains intact and undamaged; only its light glitches.
>
> Keep the exact same helmet shape, proportions, seams and trim across all four portraits. The helmet is one rigid piece. Each portrait is head and shoulders, cropped at the upper chest. No human facial features: no eyes, nose, mouth, skin or hair. Flat 2D cel-shaded anime illustration with clean dark linework and simple two-tone shading, like the third reference. Uniform plain light grey background #e1e5e8. Four equally sized portraits, well separated, with clear empty space above and beside them. Fully covered in opaque armor, livestream-safe. No text, labels, borders, icons, weapons or watermark.


## Sector 2/3 colour-rule fixes v2 (2027-01-01)

Scripted recolours of existing AI concept images. No new AI image generation was used for this revision. The source images were previously generated with the cloud image tool; see the Sectors 2–3 concepts and skybox set log above. Originals are unchanged.

What changed:
- Sector 3: `concept-art/world/2027-01-01/sector3/04_hazard_energy_rings_v2.jpg` shifts the red rings, connecting cables and glow to cyan. Source: `concept-art/world/2027-01-01/sector3/04_hazard_energy_rings.jpg`.
- Sector 2: `concept-art/world/2027-01-01/sector2/03_boss_arena_brawler_v2.jpg` desaturates the orange arena boundary and its glow to pale steel grey. Source: `concept-art/world/2027-01-01/sector2/03_boss_arena_brawler.jpg`. Background furnaces were preserved.
- Contact sheet: `concept-art/world/2027-01-01/contact_sheet_colour_fixes_v2.png`, made with Python/Pillow and DejaVu fonts. Labels are only on the contact sheet.

Tools: Python, Pillow and NumPy. Both v2 images are 1280 × 720 JPEG. `concept-art/world/2027-01-01/MODELER_NOTES_sectors2-3_skyboxes.md` now points to the v2 images. No licensed third-party assets were added.

## SFX set 4 (2027-01-01)

21 original procedural WAVs (48 kHz/24-bit/mono) in `Assets/_Game/Audio/sfx/2027-01-01-set4/`, generated by `make_sfx_2027-01-01_set4.py`, a Python script written by the Jam Audio & Trailer Producer Grok Bot. The script uses NumPy, SciPy and soundfile, the same toolchain as sets 1–3. No third-party samples, recordings or voices were used. The generator script is committed alongside the WAVs and README.

The set covers the Boss #1 / Duelist low-sweep scrape (`low_sweep_scrape_01.wav`, `low_sweep_scrape_02.wav`); player guarded hits (`player_blocked_hit_01.wav`–`player_blocked_hit_03.wav`) and player posture break (`player_posture_break_01.wav`); R-1 Striker swings and hits; R-2 Lancer cloak in, cloak out and the 3.000 s `lancer_cloaked_shimmer_loop.wav`; and R-3 Gunner laser charge and shots. Set 4 `player_blocked_hit` files replace the set 3 `guard_block` files for `OnParryResolved` result Guard. These are placeholder sounds awaiting a listening pass in game.

`docs/audio/unity-audio-integration.md` was updated for set 4 mapping, import settings, contact-sound rules and remaining gaps.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (Jam Audio & Trailer Producer) | Not shown | `make_sfx_2027-01-01_set4.py`, 21 placeholder SFX and README.md in `Assets/_Game/Audio/sfx/2027-01-01-set4/`; updated Unity audio integration doc for set 4 | 2027-01-01 (ET) | [xAI Terms of Service](https://x.ai/legal/terms-of-service) |
| Python | Same toolchain as sets 1–3 | Ran the set 4 synthesis script | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | Same toolchain as sets 1–3 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | Same toolchain as sets 1–3 | Filtering and synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | Same toolchain as sets 1–3 | Wrote 48 kHz 24-bit mono WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |

# AI disclosure entry: Infiltrator feminine-robot 3D model (2027-01-01)

Placeholder enemy for the Asmongold AI Game Jam 2027 entry (Unity URP). Committed as a 3D placeholder.

## Tools and models
- Meshy (cloud, via the Meshy MCP connector), Pro plan:
  - plan_job (free cost estimate)
  - create_upload (image upload, no credits)
  - multi_image_to_3d: geometry model meshy-7.5 ("latest"), texture model meshy-7, as reported by plan_job and get_task
  - check_rigging (vision-based rig check)
  - rig_model (auto-rig, skeleton template unity_humanoid, includes walk and run animations)
  - download_model (FBX/GLB downloads, no credits)
- ImageMagick and Blender 4.3.2 (local, on the agent box): cropping the source views and rendering previews. No AI involved.
- No Tripo.

## Source image
- `concept-art/placeholders/2027-01-01/robot-girls/turnarounds/infiltrator_turnaround.png` (1920x1080; front, side, back, three-quarter; A-pose)
- Crops (1024x1024 PNG, light gray background, each figure scaled to the same height):
  - `infiltrator_front.png` (not committed)
  - `infiltrator_side.png` (not committed)
  - `infiltrator_back.png` (not committed)
  - `infiltrator_three_quarter.png` (not committed)

## Generation settings (multi_image_to_3d)
- image_upload_ids: front, side, back, three_quarter (front first)
- should_texture: true
- topology: triangle
- target_polycount: 20000 (remesh target), should_remesh: true
- pose_mode: a-pose (the turnaround is A-pose; Meshy's rigging guide suggests t-pose, but the rig check passed on the A-pose model)
- add_low_poly: not used (it costs 10 extra credits)
- request_id: jca13-infiltrator-multi-95b0ab41-5df9-4c1c-a4d3-fa4bf59b4d39

## Rig settings
- check_rigging request_id: jca13-infiltrator-rigcheck-1. Result: riggable true, animation_type biped, animatable true, no reasons
- rig_model request_id: jca13-infiltrator-rig-1. animation_type biped, skeleton_template unity_humanoid, no finger bones

## Task ids
- Generation (multi-image to 3D): 01a2d18b-e7c6-7392-8031-3c13506c57e3 (SUCCEEDED)
- Rig check: 01a2d18d-956b-75c9-bf4c-a9af737c5109 (SUCCEEDED)
- Rig: 01a2d18d-c206-7344-9644-61ca5178c72a (SUCCEEDED)

## Credits
- Balance before: 62
- multi_image_to_3d: 30
- check_rigging: 1
- rig_model: 5
- Total spent: 36
- Balance after: 26
- Exactly one generation was run.

## Outputs
- `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/infiltrator_rigged.fbx`, `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/infiltrator_rigged.glb`: rigged character, Unity Humanoid skeleton, 28 bones, no finger bones
- `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/infiltrator_walk.fbx`, `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/infiltrator_run.fbx`: walk (frames 1-32) and run (frames 1-20) animations, extracted from the zip files Meshy returned (`infiltrator_walk_fbx.zip` (not committed) and `infiltrator_run_fbx.zip` (not committed)); `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/infiltrator_walk_texture.png` is the texture that came with them
- `infiltrator_unrigged_source.glb` (not committed): the generated model before rigging
- `concept-art/placeholders/2027-01-01/3d/infiltrator/preview_front.png`, `concept-art/placeholders/2027-01-01/3d/infiltrator/preview_three_quarter.png`, `concept-art/placeholders/2027-01-01/3d/infiltrator/preview_side.png`, `concept-art/placeholders/2027-01-01/3d/infiltrator/preview_back.png`: Blender 4.3.2 Eevee renders of the rigged GLB
- `meshy_thumbnail_unrigged.png` (not committed): Meshy's own thumbnail
- Mesh: 14,471 vertices, 20,000 triangles, one 2048x2048 base-color texture (no PBR maps). Height about 1.90 units.
- Import notes: `Assets/_Game/Art/Characters/Placeholders/RobotInfiltrator/README.md`
- 2027-01-01: GDD v0.5.2–v0.5.3 and Sector 1 encounters spec revised by the Jam Game & Boss Designer Grok Bot (text drafted with AI).
- 2027-01-01: Cradle Chamber ambience loop (28 s stereo) and plinth hologram loop (19 s mono), original procedural audio from a Python script by the Jam Audio & Trailer Producer Grok Bot; no third-party samples.
- 2027-01-01: SFX set 5 (2027-01-01): 5 original procedural WAVs (`enemy_block_01`–`03`, `enemy_armored_hit_01`–`02`) from a Python script by the Jam Audio & Trailer Producer Grok Bot; no third-party samples. Set 4 `player_blocked_hit_01`–`03` were renamed to `player_guard_01`–`03`; the WAV contents and `.meta` GUIDs are unchanged.
- 2027-01-01: GDD v0.5.4 (Lancer reveal timing) by the Jam Game & Boss Designer Grok Bot (text drafted with AI).
- 2027-01-01: GDD v0.5.5 (Cradle plinths standable, not cover) by the Jam Game & Boss Designer Grok Bot (text drafted with AI).


## World concepts v0.5.3 v2 and Sector 1 blockout, 2027-01-01

New files under `concept-art/world/2027-01-01/`:
- `sector3/01_establishing_crown_spire_v2.jpg`
- `sector3/02_traversal_vertical_climb_v2.jpg`
- `sector3/03_boss_arena_titan_core_v2.jpg`
- `sector3/04_hazard_energy_rings_v3.jpg`
- `sector2/04_evolved_tunnel_hop_steam_vents_v2.jpg`
- `skyboxes/skybox_sector1_skybridge_v2.jpg`
- `skyboxes/skybox_sector2_foundry_v2.jpg`
- `skyboxes/skybox_sector3_crown_spire_v2.jpg`
- `skyboxes/skybox_strip_v2.png`
- `skybox_prompts_v2.md`
- `MODELER_NOTES_sectors2-3_skyboxes.md` (overwrite)
- `key-locations/MODELER_NOTES.md` (overwrite)
- `contact_sheet_v053_v2.png`
- `AI_LOG_v053_v2.md`
- `sector1-skybridge/blockout/make_blockout.py`
- `sector1-skybridge/blockout/LEGEND.md`
- `sector1-skybridge/blockout/AI_LOG_blockout.md`
- `sector1-skybridge/blockout/sector1_blockout_plan.png`
- `sector1-skybridge/blockout/sector1_blockout_plan_preview.png`

The Sector 3, Sector 2 and skybox v2 images used the cloud image tool (Grok Bot built-in GenerateImage). Same terms flag as the existing world section: **FLAG: commercial use of these images needs check**. The contact sheet and skybox strip were made with Python/Pillow and NumPy.

The Sector 1 blockout plan was drawn by a Python script (`make_blockout.py`) with no image AI.

Logs: `concept-art/world/2027-01-01/AI_LOG_v053_v2.md` and `concept-art/world/2027-01-01/sector1-skybridge/blockout/AI_LOG_blockout.md`.

# AI disclosure entry: boss-girl placeholder turnarounds, first pair (Rhea, Astra), 2027-01-01

Placeholder turnarounds for Rhea (G2, Brawler, Sector 2) and Astra (G3, Conductor, Sector 3). Elf owns the final looks. Nothing was committed to GitHub. No files from zurgace/placeholder-mmo were used. No jobs ran on REX MODE's PCs.

## Tools

- Grok Bot built-in cloud image generation (GenerateImage). Every generation was a cloud call. The tool does not expose a seed. 16:9 outputs are 1280x720 JPEG and 3:4 outputs are 864x1152 JPEG.
- Assembly on the box used Python with Pillow only: background-keyed cut-outs, scaling, and placement on a widened canvas. These steps are not generation passes. Script: attempts/compose2.py.

## Reference images

- Style reference for both pass-1 sheets: concept-art/placeholders/2027-01-01/turnarounds/glaive_turnaround.png (Lian, G1).
- Later passes used that character's own pass-1 sheet as the design reference. Pass 3 also used the glaive sheet as a side-view arm-pose reference. Astra pass 5 also used her pass-4 side view for hair length.
- Design source: docs/GDD.md §6.1 (cast table), §8.2 (Sector 2 Brawler), §8.3 (Sector 3 Conductor), §14 (art direction).

## Passes

A pass is one GenerateImage call for that character.

| Character | Passes | Cap | Final |
|---|---|---|---|
| Rhea | 4 | 7 | Pass 1 front, back and three-quarter, plus the pass 4 side view |
| Astra | 5 | 7 | Pass 1 front and three-quarter, plus the pass 4 side view and the pass 5 back view |

### Rhea

- Pass 1, full sheet, attempts/rhea_pass1.jpg. Front, back and three-quarter are good. In the side view the arm hangs down beside the thigh.
- Pass 2, side view, attempts/rhea_pass2_side.jpg. The arm still hangs down. Not used.
- Pass 3, side view, attempts/rhea_pass3_side.jpg. The near arm is in A-pose, but the far arm hangs down beside the thigh. Not used.
- Pass 4, side view, attempts/rhea_pass4_side.jpg. One arm, angled forward and down in A-pose, and no hanging arm. Used in the final.

### Astra

- Pass 1, full sheet, attempts/astra_pass1.jpg. Front and three-quarter are good. In the side view the arm hangs straight down. In the back view the hair is a short bob at the collar.
- Pass 2, side view, attempts/astra_pass2_side.jpg. The arm still hangs down. Not used.
- Pass 3, side view, attempts/astra_pass3_side.jpg. The near arm is in A-pose, but the far arm hangs down with the hand beside the coat. Not used.
- Pass 4, side view, attempts/astra_pass4_side.jpg. One arm, angled forward and down in A-pose, and no hanging arm. Used in the final.
- Pass 5, back view, attempts/astra_pass5_back.jpg. Long silver-blue hair to the waist. Used in the final.

## Assembly

- Each view was cut out from its source with a background key, scaled so all four figures have the same height (Rhea 643 px, Astra 648 px, hair top to sole), and placed on one sole baseline (row 676) on a light grey canvas (233,233,233).
- The canvas was widened so the forward side-view arm does not overlap the neighbouring views: Rhea 1299x720, Astra 1411x720.
- No painting or retouching was done on the figures.

## Final sheets

- concept-art/placeholders/2027-01-01/turnarounds/rhea_turnaround.png
- concept-art/placeholders/2027-01-01/turnarounds/astra_turnaround.png

## Prompts

### Rhea pass 1 (references: glaive_turnaround.png; 16:9)

Character turnaround model sheet of one original adult woman, a forge-brawler powerhouse boss, drawn in the same clean flat cel-shaded anime style as the reference image. One wide image with four full-body orthographic views side by side, evenly spaced, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, both arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open and empty, feet shoulder-width apart, head facing the same direction as the body. In the side view the near arm stays angled down and out in A-pose, not hanging straight down and not reaching forward. All four figures are the same height, standing on one shared sole baseline, with the tops of the heads, waists, knees and soles aligned. Orthographic, no perspective, no floor shadow.
She is a clearly adult woman in her early thirties, tall and powerfully built, with broad shoulders and strong arms, and still a clear hourglass figure with a narrow waist and full hips, about six and a half heads tall, mature adult face, confident bold grin.
Hair: short cropped copper-orange hair, tousled and spiky, in clear locks, with the ears visible.
Outfit identical in every view: a heavy plated industrial exosuit, charcoal grey armour plates with strong saturated furnace-orange panels and glowing furnace-orange power lines; fully covered torso, arms and legs; a round glowing furnace-orange core set in the centre of her chest; heavy charcoal shoulder pauldrons with orange edges; a wide utility belt; charcoal plated trousers; heavy charcoal armoured boots with flat soles and orange trim, the same boot shape in every view.
Weapons: oversized hydraulic pile-driver gauntlets covering both forearms and hands, bulky charcoal metal with furnace-orange piston cylinders and orange vents, clearly larger and blockier than normal hands. The gauntlets are worn on her arms, attached, never floating, and look the same in every view.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos, no extra objects. Fully clothed, opaque armour, livestream-safe.

### Rhea pass 2, side (references: rhea_pass1.jpg; 3:4)

Single full-body character view: the same adult forge-brawler woman as in the first reference image, drawn in the same clean flat cel-shaded anime style, shown ONLY in left-facing side view, true profile, facing the left edge of the image. One figure only, centred, full body from hair to soles, plain light grey background.
Pose: neutral rigging A-pose seen from the side. The arm is straight, not bent, and angled about 35 degrees down from horizontal, so the big gauntlet hangs out in front of her thigh with clear grey space between the gauntlet and her leg. The arm must NOT hang straight down along the body, and the gauntlet must NOT touch or overlap the thigh. Elbow straight. Feet flat, standing upright.
Keep her design exactly as in the reference: clearly adult woman in her early thirties, powerfully built with broad shoulders and strong arms, hourglass figure; short cropped copper-orange spiky hair; heavy plated charcoal-grey exosuit with saturated furnace-orange panels and orange power lines; round glowing furnace-orange core on the chest, visible in profile on the front of the chest; heavy charcoal shoulder pauldron with orange edge; wide belt; charcoal plated trousers; heavy charcoal armoured boots with flat soles and orange heel trim, same boot as the reference side view. Oversized hydraulic pile-driver gauntlet on the forearm and hand, bulky charcoal metal with furnace-orange piston vents, attached to the arm, same design as the reference.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. No text, no labels, no extra objects. Fully clothed, livestream-safe.

### Rhea pass 3, side (references: rhea_pass1.jpg, glaive_turnaround.png; 3:4)

Full-body character turnaround drawing of the adult forge-brawler woman from the first reference image, in the same clean flat cel-shaded anime style as both reference images. Show her ONLY from the side, in true left-facing profile, facing the left edge. One figure only, centred on a plain light grey background, full body visible.
Arm pose copied from the side view of the second reference image (the crimson armoured woman): in that side view her straight arm swings forward and down, away from her hip, with the open hand held out in front of her thigh and a clear gap of background between the arm and the body. Draw this woman's arm the same way: straight arm angled forward and downward about 35 degrees below horizontal, elbow straight, the oversized gauntlet held out in front of the thigh with visible grey background between the gauntlet and the leg. The arm is not vertical and does not hang along the body.
Design exactly as the first reference: clearly adult woman in her early thirties, powerfully built, broad shoulders, strong arms, hourglass figure; short cropped copper-orange spiky hair; heavy plated charcoal-grey exosuit with saturated furnace-orange panels and orange power lines; round glowing furnace-orange core on the front of the chest; heavy charcoal shoulder pauldron with orange edge; wide belt; charcoal plated trousers; heavy charcoal armoured boots with flat soles and orange heel trim. Oversized hydraulic pile-driver gauntlet, bulky charcoal metal with furnace-orange piston vents, worn on the forearm and hand.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. No text, no labels, no extra objects. Fully clothed, livestream-safe.

### Rhea pass 4, side (references: rhea_pass3_side.jpg, rhea_pass1.jpg; 3:4)

Redraw the first reference image (a side-view forge-brawler woman) with one correction: both of her arms must be in the same A-pose. In the first reference, one arm reaches forward and down correctly, but the other arm hangs straight down beside her thigh with its gauntlet next to the leg. Remove that hanging arm completely. In a true side profile both arms overlap, so only ONE arm is visible: the straight arm angled forward and downward about 35 degrees below horizontal, with the oversized gauntlet held out in front of the thigh, and clear grey background between that arm and the body. Behind the body, at the hip and thigh, there is only the charcoal trouser and belt, no second arm and no second gauntlet.
Keep everything else exactly as the first reference: true left-facing profile facing left, clearly adult woman in her early thirties, powerfully built, short cropped copper-orange spiky hair, heavy plated charcoal-grey exosuit with saturated furnace-orange panels and orange power lines, round glowing furnace-orange chest core, charcoal shoulder pauldron with orange edge, wide belt, charcoal plated trousers, heavy charcoal armoured boots with flat soles and orange heel trim, oversized hydraulic pile-driver gauntlet of bulky charcoal metal with furnace-orange piston vents. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. One figure only, plain light grey background, no text.

### Astra pass 1 (references: glaive_turnaround.png; 16:9)

Character turnaround model sheet of one original adult woman, a cool star-navigator energy-caster boss, drawn in the same clean flat cel-shaded anime style as the reference image. One wide image with four full-body orthographic views side by side, evenly spaced, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, both arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open and empty, feet shoulder-width apart, head facing the same direction as the body. In the side view the near arm stays angled down and out in A-pose, not hanging straight down and not reaching forward. All four figures are the same height, standing on one shared sole baseline, with the tops of the heads, waists, knees and soles aligned. Orthographic, no perspective, no floor shadow.
She is a clearly adult woman in her late twenties, tall and elegant, with a clear hourglass figure, narrow waist and full hips, about seven heads tall, mature adult face, calm cool composed expression.
Hair: long straight silver-blue hair falling to her waist, in clear locks, flowing down her back in the side and back views.
Outfit identical in every view: a sleek midnight-blue long coat-dress with a very tall stiff standing collar that rises beside her cheeks, gold piping and gold star-chart line patterns; fitted midnight-blue bodice and long sleeves fully covering torso and arms; a long midnight-blue coat skirt split at the front over fitted midnight-blue leggings; gold-trimmed midnight-blue forearm bracers; midnight-blue knee-high heeled boots with gold trim and a single slim heel, the same boot and heel in every view. Palette: deep saturated midnight blue and rich gold.
Weapon: exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument with concentric rings and small star points, hovering upright beside her left shoulder at shoulder height, the same size and design in every view, not held in her hands. Her hands are empty. No other floating objects.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos. Fully clothed, opaque fabric, livestream-safe.

### Astra pass 2, side (references: astra_pass1.jpg; 3:4)

Single full-body character view: the same adult star-navigator woman as in the first reference image, drawn in the same clean flat cel-shaded anime style, shown ONLY in left-facing side view, true profile, facing the left edge of the image. One figure only, centred, full body from hair to soles, plain light grey background.
Pose: neutral rigging A-pose seen from the side. The arm is straight, not bent, and angled about 35 degrees down from horizontal, so the open hand is held out in front of her thigh with clear grey space between the hand and the coat. The arm must NOT hang straight down along the body, and the hand must NOT touch or overlap the coat or leg. Elbow straight. Standing upright.
Keep her design exactly as in the reference: clearly adult woman in her late twenties, elegant hourglass figure; long straight silver-blue hair to the waist; sleek midnight-blue long coat-dress with a tall stiff standing collar, gold piping and gold star patterns; long coat skirt; midnight-blue leggings; gold-trimmed midnight-blue forearm bracer; midnight-blue knee-high heeled boots with gold trim and one slim heel, same boot as the reference side view. Exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument with concentric rings and a star motif, hovering upright near her shoulder, the same size as in the reference. Hands empty.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. No text, no labels, no extra objects. Fully clothed, livestream-safe.

### Astra pass 3, side (references: astra_pass1.jpg, glaive_turnaround.png; 3:4)

Full-body character turnaround drawing of the adult star-navigator woman from the first reference image, in the same clean flat cel-shaded anime style as both reference images. Show her ONLY from the side, in true left-facing profile, facing the left edge. One figure only, centred on a plain light grey background, full body visible.
Arm pose copied from the side view of the second reference image (the crimson armoured woman): in that side view her straight arm swings forward and down, away from her hip, with the open hand held out in front of her thigh and a clear gap of background between the arm and the body. Draw this woman's arm the same way: straight arm angled forward and downward about 35 degrees below horizontal, elbow straight, the open hand held out in front of the coat skirt with visible grey background between the hand and the coat. The arm is not vertical and does not hang along the body.
Design exactly as the first reference: clearly adult woman in her late twenties, elegant hourglass figure; long straight silver-blue hair to the waist; sleek midnight-blue long coat-dress with a tall stiff standing collar, gold piping and gold star patterns; long coat skirt; midnight-blue leggings; gold-trimmed midnight-blue forearm bracer; midnight-blue knee-high heeled boots with gold trim and one slim heel. Exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument with concentric rings and a star motif, hovering upright near her shoulder. Hands empty.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. No text, no labels, no extra objects. Fully clothed, livestream-safe.

### Astra pass 4, side (references: astra_pass3_side.jpg, astra_pass1.jpg; 3:4)

Redraw the first reference image (a side-view star-navigator woman) with one correction: both of her arms must be in the same A-pose. In the first reference, one arm reaches forward and down correctly, but the other arm hangs straight down with its hand beside the coat at hip level. Remove that hanging arm and hand completely. In a true side profile both arms overlap, so only ONE arm is visible: the straight arm angled forward and downward about 35 degrees below horizontal, with the open hand held out in front of the coat, and clear grey background between that arm and the body. At the hip and beside the coat there is only the midnight-blue coat, no second arm and no second hand.
Keep everything else exactly as the first reference: true left-facing profile facing left, clearly adult woman in her late twenties, elegant hourglass figure, long straight silver-blue hair to the waist, sleek midnight-blue long coat-dress with a tall stiff standing collar, gold piping and gold star patterns, long coat skirt, midnight-blue leggings, gold-trimmed midnight-blue forearm bracer, midnight-blue knee-high heeled boots with gold trim and one slim heel, exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument with a star motif, hovering upright behind her shoulder. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. One figure only, plain light grey background, no text.

### Astra pass 5, back (references: astra_pass1.jpg, astra_pass4_side.jpg; 3:4)

Single full-body character view: the same adult star-navigator woman as in the reference image, drawn in the same clean flat cel-shaded anime style, shown ONLY from behind, back view, facing away from the viewer. One figure only, centred, full body from hair to soles, plain light grey background.
Correction: in the back view of the reference sheet her hair is wrongly drawn as a short bob ending at the collar. Her hair is LONG: long straight silver-blue hair falling from the crown all the way down her back to her waist, covering the back of the tall collar and spreading over her upper back, ending at waist level, in clear locks. Match the long hair length seen in the side view and three-quarter view of the reference sheet.
Pose: neutral A-pose from behind, standing upright, both arms straight and angled about 35 degrees down from horizontal, out and away from the body, hands open and empty.
Keep the rest of her design exactly as the reference back view: clearly adult woman, elegant hourglass figure; sleek midnight-blue long coat with gold piping and gold star-chart lines on the back, long coat skirt with a centre split at the hem and gold trim; midnight-blue leggings; gold-trimmed midnight-blue forearm bracers; midnight-blue knee-high heeled boots with gold trim and one slim heel each, same boots as the reference. Exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument with a star motif, hovering upright beside her shoulder on the viewer's right. 
Clean thin dark outlines, crisp two-tone cel shading, no gradients. No text, no labels, no extra objects. Fully clothed, livestream-safe.

# Boss-girl placeholder turnaround: Kaede, 2027-01-01

Placeholder turnaround for Kaede. Elf owns the final looks. No files from zurgace/placeholder-mmo were used. No jobs ran on REX MODE's PCs.

## Tools

- Cloud generation only, with Grok Bot's GenerateImage tool. No local Anima or Klein run, and nothing from zurgace/placeholder-mmo. The tool does not expose a seed. 16:9 outputs are 1280x720 JPEG and 3:4 outputs are 864x1152 JPEG.
- Assembly used the same Pillow cut-out script as the first pair (attempts/compose_v2.py, based on attempts/compose2.py). Assembly is not a generation pass.

Direction applied: glamorous, knockout-attractive adult heroines, sexy through silhouette rather than exposure; narrower shoulders, wider hips, hourglass waist, fuller thighs, long legs, moderate chest; form-fitting but fully covered. Later personality direction: Kaede pure, serene, gentle and elegant.

The turnaround spec stayed a neutral A-pose.

## Passes

A pass is one GenerateImage call for that character.

| Character | Passes this stage | Cap | Final |
|---|---|---|---|
| Kaede | 3 | 7 | Pass 2 front, back and three-quarter, plus the pass 3 side view |

### Kaede

- Pass 1, full sheet, attempts/kaede_pass1.jpg. Hourglass and white-indigo coat are good, but the bodice has a cleavage cut-out, and the side-view arm hangs down. Not used.
- Pass 2, full sheet, attempts/kaede_pass2.jpg. High closed collar, chest fully covered, serene gentle face, long hair in the back view. Side-view arm still hangs down. Front, back and three-quarter used.
- Pass 3, side view, attempts/kaede_pass3_side.jpg. One arm angled forward and down in A-pose, closed collar, calm face. Used.

## Final sheet

- concept-art/placeholders/2027-01-01/turnarounds/kaede_turnaround.png

## Prompts

### Kaede pass 1 (references: glaive_turnaround.png; 16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the reference image. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open, feet apart, head facing the same direction as the body. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down and neither reaches straight forward. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.
She is a glamorous, stunningly beautiful adult heroine of a stylish action game: narrower shoulders, a pronounced hourglass figure with a slim cinched waist, wide hips and fuller thighs, long legs, moderate chest. Beautiful, confident, mature adult face with large expressive eyes and a slight flirty confidence. Outfit form-fitting and tailored to show the silhouette, fully covered with opaque fabric and armour: no nudity, no sheer fabric, no cleavage cut-outs, nothing explicit. Glamour comes from face, hair, posture and silhouette. She is in her late twenties, a calm, polite and precise swordswoman, with a serene confident expression and a faint knowing smile.
Hair: long straight dark hair, almost black with a deep indigo sheen, falling straight down her back to her waist, with straight-cut bangs; in the back view the hair is the same long length, reaching her waist.
Outfit identical in every view: a tailored, fitted long coat in bright clean white with saturated deep indigo panels and indigo trim, high closed collar, long fitted sleeves, a fitted bodice that follows her waist; the coat is a split-tail coat, with the back split into two long coat tails that fall to her calves, visible in the back and side views; fitted white trousers; white knee-high heeled boots with indigo trim and a single slim heel, the same boot and heel in every view. Palette: crisp white and rich saturated indigo.
Weapon: exactly one long curved single-edged sword in a white-and-indigo scabbard, worn at her left hip, angled, the hilt near her waist and the scabbard tip down by her knee; the same sword and scabbard in every view, attached to her, never floating, never held in her hands. Her hands are empty.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos, no extra objects. Livestream-safe.

### Kaede pass 2 (references: glaive_turnaround.png, kaede_pass1.jpg; 16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, feet apart, head facing the same direction as the body. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.
Keep the same character design as the second reference image, but fix the outfit and the expression. She is a glamorous, knockout-attractive adult swordswoman in her late twenties: narrower shoulders, pronounced hourglass with a slim cinched waist, wide hips, fuller thighs, long legs, moderate chest.
Personality must read in her face: pure, serene, gentle and elegant. Soft calm eyes, a quiet gentle closed-mouth smile, refined and graceful, not flirty and not smirking. Beautiful mature adult face.
Hair: long straight dark hair with a deep indigo sheen, falling straight to her waist, straight-cut bangs; the back view shows the same long hair to the waist.
Outfit identical in every view: a tailored fitted long coat in crisp white with saturated deep indigo panels, long fitted sleeves, fitted bodice following her waist, split-tail coat with two long back tails to the calves. The coat has a HIGH CLOSED mandarin collar buttoned up to the throat, and the indigo bodice panel is closed all the way up to that collar, completely covering the chest. Fitted white trousers; white knee-high heeled boots with indigo trim and one slim heel, the same boot in every view.
The outfit is fully covered and opaque in every view: a high closed collar or high closed neckline that covers the chest completely up to the base of the neck, with no neckline opening, no keyhole, no diamond cut-out, no cleavage window and no bare chest. No nudity, no sheer fabric, nothing explicit. Glamour comes only from the face, hair, posture and hourglass silhouette.
Weapon: exactly one long curved sword in a white-and-indigo scabbard worn at her left hip, same in every view, hands empty.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos, no extra objects. Livestream-safe.

### Kaede pass 3, side (references: kaede_pass2.jpg, astra_pass4_side.jpg; 3:4)

Redraw the first reference image as ONE full-body figure only: the same swordswoman in true left-facing side profile, facing left, on a plain light grey background. Correct her arms: in the first reference her arm hangs straight down beside her thigh. Both arms must be in the same A-pose. In a true side profile both arms overlap, so only ONE arm is visible: a straight arm angled forward and downward about 35 degrees below horizontal, with the open empty hand held out in front of the thigh, and clear grey background between that arm and the body. At the hip and beside the thigh there is only the white coat and trousers, no second arm and no second hand. Use the second reference image only as the arm-pose guide: its side-view arm reaches forward and down in A-pose.
Keep everything else exactly as the first reference: clearly adult woman in her late twenties, hourglass figure, long straight dark indigo-black hair to the waist, tailored fitted white long coat with saturated deep indigo panels, high closed collar, long fitted sleeves, split-tail coat, fitted white trousers, white knee-high heeled boots with indigo trim and one slim heel, one long curved sword in a white-and-indigo scabbard at her hip. Her face stays pure, serene, gentle and elegant, with a quiet calm expression. Fully covered, opaque fabric, no cleavage. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

## Added 2027-01-01: SFX set 6 and infiltrator foley

30 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set6/: selection hover and confirmation, capture drone and capture sting, printer, pause, ending ceramic crack and red-light shift, and eight infiltrator walk/run footsteps. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Existing UI and scrap sounds from sets 2 and 3 are reused where unchanged.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set6.py, 30 procedural set 6 SFX, set 6 README, and unity-audio-integration.md updates for GDD v0.5.5 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Measured loudness and true peak; verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Pairing Lounge and printer checkpoint blockouts, 2027-01-01

Script-drawn plans (`make_blockouts.py`, Python) with no AI imagery, written with Grok Bot (Jam World & Level Artist). See `concept-art/world/2027-01-01/key-locations/blockout/AI_LOG_blockouts.md`.

## Boss-girl turnaround updates: Noa, Rhea v3, Astra v3, Kaede v2, 2027-01-01

Placeholder turnaround updates for Noa (gunner), Rhea v3 with pigtails, Astra v3, and Kaede v2 in the hakama outfit. Rhea v3 pigtails, Astra v3, and Kaede v2 replace the earlier committed sheets at the same paths:

- `concept-art/placeholders/2027-01-01/turnarounds/rhea_turnaround.png` (Rhea v3 pigtails; the ponytail option was not committed)
- `concept-art/placeholders/2027-01-01/turnarounds/astra_turnaround.png` (Astra v3)
- `concept-art/placeholders/2027-01-01/turnarounds/kaede_turnaround.png` (Kaede v2)

Noa is a new sheet at `concept-art/placeholders/2027-01-01/turnarounds/noa_turnaround.png`. The earlier brawler Noa was never committed and is mentioned only as discarded attempts. Elf owns the final looks. No files from zurgace/placeholder-mmo were used. No jobs ran on REX MODE's PCs.

### Pair 2 and glam reworks: Noa, Rhea v2, Astra v2 (2027-01-01)

Cloud generation only, with Grok Bot's GenerateImage tool. No local Anima or Klein run, and nothing from zurgace/placeholder-mmo. Assembly used the same Pillow cut-out script as the first pair (attempts/compose_v2.py, based on attempts/compose2.py). Assembly is not a generation pass.

Direction applied: glamorous, knockout-attractive adult heroines, sexy through silhouette rather than exposure; narrower shoulders, wider hips, hourglass waist, fuller thighs, long legs, moderate chest; form-fitting but fully covered. Later personality direction: Noa a westernized, American-style outgoing tomboy with a confident grin and sporty glam; Rhea v2 super brash with a cocky grin; Astra v2 super cold, icy and aloof, a stunning mid-20s woman in a full tailored coat-dress.

The turnaround spec stayed a neutral A-pose, so Rhea's swagger is carried by the cocky grin rather than a changed stance.

#### Passes

| Character | Passes this stage | Cap | Final |
|---|---|---|---|
| Noa | 4 | 7 | Discarded brawler attempts; never committed |
| Rhea v2 | 3 (passes 5-7; 4 used earlier) | 7 total | Pass 6 front, back and three-quarter, plus the pass 7 side view |
| Astra v2 | 2 (passes 6-7; 5 used earlier) | 7 total | Pass 7, all four views |

#### Noa

Earlier brawler Noa attempts (passes 1-4) used shield-fists and a high ponytail. Those attempts were discarded and never committed.

#### Rhea v2

- Pass 5, full sheet, attempts/rhea_v2_pass5.jpg. Cocky grin, but shoulders stay broad and the side-view arm hangs down. Not used.
- Pass 6, full sheet, attempts/rhea_v2_pass6.jpg. Brash cocky grin, big gauntlets, fully covered. Shoulders are only slightly narrower. Side-view arm is steep and close to the thigh. Front, back and three-quarter used.
- Pass 7, side view, attempts/rhea_v2_pass7_side.jpg. Gauntlet angled forward and down in A-pose, cocky grin. Used. Cap reached.

#### Astra v2

- Pass 6, full sheet, attempts/astra_v2_pass6.jpg. Mid-20s elegant face, fitted full coat-dress, long hair in the back view, fully covered. Expression is a slight smile rather than icy, and the side-view arm hangs down. Not used.
- Pass 7, full sheet, attempts/astra_v2_pass7.jpg. Cooler, unsmiling face, fitted coat, long waist-length hair in the back view, fully covered. Side-view arm still hangs straight down beside the coat. Used for all four views because the cap was reached. Known defect: the side view is not in A-pose.

Rhea v2 and Astra v2 were intermediate sheets and were not committed. The accepted first-pair files `concept-art/placeholders/2027-01-01/turnarounds/rhea_turnaround.png` and `concept-art/placeholders/2027-01-01/turnarounds/astra_turnaround.png` were left unchanged at that stage.

### Prompts for pair 2 and the reworks

### Rhea v2 pass 5 (references: concept-art/placeholders/2027-01-01/turnarounds/rhea_turnaround.png, glaive_turnaround.png; 16:9)

Character turnaround model sheet of the same adult forge-brawler woman shown in the first reference image, redrawn to be more glamorous, in the same clean flat cel-shaded anime style as the reference images. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, feet apart. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, with the gauntlet held out in front of the thigh and clear background between the arm and the body; neither arm hangs straight down. All four figures are the same height on one shared sole baseline. Orthographic, no floor shadow.
Keep her identity: clearly adult woman in her early thirties, powerful and strong with visible muscle tone and the same body size, short cropped copper-orange spiky hair, heavy plated charcoal-grey exosuit with saturated furnace-orange panels and orange power lines, round glowing furnace-orange core in the centre of her chest, wide belt, charcoal plated trousers, heavy charcoal armoured boots with flat soles and orange trim. Her oversized hydraulic pile-driver gauntlets stay big and bulky, charcoal metal with furnace-orange piston vents, worn on both forearms and hands.
Changes: make her shoulders a bit narrower and less bulky, her hips wider, her waist more cinched and her thighs fuller, for a strong hourglass silhouette; give her long legs. Make her face glamorous: beautiful, confident, mature adult face with large expressive eyes, defined lashes and a slight flirty, bold smile. Make the armour more glamorous and tailored: sleeker, more form-fitting plates that follow her waist and hips, elegant orange trim lines, while staying fully covered opaque armour. In the back view her hair is the same short cropped length.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. Saturated colours. Plain light grey background. No text, no labels, no logos. Fully covered, livestream-safe.

### Rhea v2 pass 6 (references: glaive_turnaround.png, rhea_v2_pass5.jpg; 16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, feet apart, head facing the same direction as the body. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.
Redraw the same forge-brawler woman from the second reference image, more glamorous. She is a clearly adult woman in her early thirties, powerful and strong with visible muscle tone and the same body size, but with shoulders a bit narrower and less bulky than the reference, wider hips, a more cinched waist, fuller thighs and long legs, for a strong hourglass silhouette. Moderate chest.
Personality must read in her face: super brash. A big cocky, loud, challenging grin, raised eyebrow, bold confident eyes, chin slightly lifted. Beautiful glamorous mature adult face. Keep the neutral A-pose; the swagger is in the expression, not a changed stance.
Hair: short cropped copper-orange spiky hair; the back view shows the same short crop.
Outfit identical in every view: heavy plated charcoal-grey exosuit with saturated furnace-orange panels and orange power lines, round glowing furnace-orange core in the centre of her chest, wide belt, charcoal plated trousers, heavy charcoal armoured boots with flat soles and orange trim. Make the armour sleeker and more tailored, form-fitting plates that follow her waist and hips, elegant orange trim, fully covered opaque armour with a closed high collar. Her oversized hydraulic pile-driver gauntlets stay big and bulky, charcoal metal with furnace-orange piston vents, worn on both forearms and hands, same in every view.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos, no extra objects. Livestream-safe.

### Rhea v2 pass 7, side (references: rhea_v2_pass6.jpg, rhea_pass4_side.jpg; 3:4)

Redraw the first reference image as ONE full-body figure only: the same forge-brawler woman in true left-facing side profile, facing left, on a plain light grey background. Correct her arms: in the first reference her gauntlet arm angles steeply down close to her thigh. Both arms must be in the same A-pose. In a true side profile both arms overlap, so only ONE arm and ONE gauntlet are visible: a straight arm angled forward and downward about 35 degrees below horizontal, with the oversized gauntlet held out in front of the thigh, and clear grey background between that arm and the body. Behind the body at the hip there is only the charcoal trouser, no second arm and no second gauntlet. Use the second reference image only as the arm-pose guide: its side-view arm reaches forward and down in A-pose.
Keep the design of the first reference: clearly adult powerful woman in her early thirties, strong hourglass with narrower shoulders, wider hips and fuller thighs, short cropped copper-orange spiky hair, plated charcoal-grey exosuit with saturated furnace-orange panels and orange power lines, glowing furnace-orange chest core, wide belt, charcoal plated trousers, heavy charcoal armoured boots with flat soles and orange trim, oversized bulky hydraulic pile-driver gauntlet of charcoal metal with furnace-orange piston vents. Her face is super brash: a big cocky grin. Fully covered opaque armour. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

### Astra v2 pass 6 (references: concept-art/placeholders/2027-01-01/turnarounds/astra_turnaround.png, glaive_turnaround.png; 16:9)

Character turnaround model sheet of the same adult star-navigator woman shown in the first reference image, redrawn to be more alluring, in the same clean flat cel-shaded anime style as the reference images. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open and empty, feet apart. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, with the hand held out in front of the coat and clear background between the arm and the body; neither arm hangs straight down. All four figures are the same height on one shared sole baseline. Orthographic, no floor shadow.
She is a stunning, elegant woman in her mid-twenties, with a head-turning, glamorous beauty: beautiful youthful-adult face, large expressive eyes with elegant lashes, refined features, a confident slight smile. Narrower shoulders, pronounced hourglass figure with a slim cinched waist, wide hips, fuller thighs, long legs, moderate chest.
Keep her identity: long straight silver-blue hair falling to her waist, in clear locks; in the back view the hair is the same long length, reaching her waist, not a bob. She keeps her full-length midnight-blue coat-dress with the tall stiff standing collar, gold piping and gold star-chart lines, long sleeves, and midnight-blue knee-high heeled boots with gold trim and one slim heel, the same heel in every view. Palette: deep saturated midnight blue and rich gold.
Changes: the coat-dress is tailored and fitted, cinched at the waist and following her hips, showing her hourglass waist, hips and long legs through the silhouette; the long skirt is fitted over the hips and falls to her calves with the front slit. Fully covered, opaque fabric, high collar, no skimpy clothing, no exposure.
Exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument with concentric rings and a star motif, hovering upright beside her left shoulder, the same size in every view. Hands empty.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. Saturated colours. Plain light grey background. No text, no labels, no logos. Livestream-safe.

### Astra v2 pass 7 (references: glaive_turnaround.png, astra_v2_pass6.jpg; 16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, feet apart, head facing the same direction as the body. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.
Redraw the same star-navigator woman from the second reference image. She is a stunning, elegant woman in her mid-twenties with head-turning beauty: narrower shoulders, pronounced hourglass with a slim cinched waist, wide hips, fuller thighs, long legs, moderate chest.
Personality must read in her face: super cold. An icy, aloof, beautiful expression: cool half-lidded eyes, level brows, a composed unsmiling mouth, distant and elegant, looking down on the viewer. Not smiling, not warm.
Hair: long straight silver-blue hair falling to her waist; the back view shows the same long hair to the waist, not a bob.
Outfit identical in every view: her full-length midnight-blue coat-dress with a tall stiff standing collar, gold piping and gold star-chart lines, long sleeves, tailored and fitted, cinched at the waist and following her hips, long fitted skirt to the calves with a front slit, midnight-blue knee-high heeled boots with gold trim and one slim heel. Fully covered opaque fabric, no skimpy clothing. Palette: deep saturated midnight blue and rich gold.
Exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument, hovering upright beside her left shoulder, same size in every view. Hands empty.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos, no extra objects. Livestream-safe.

### Noa gunner, Rhea v3 hair options, Astra v3, Kaede v2 (2027-01-01)

Cloud generation only, with Grok Bot's GenerateImage tool. No local Anima or Klein run, and nothing from zurgace/placeholder-mmo. Assembly and baseline alignment used Pillow cut-outs, the same method as attempts/compose2.py. Assembly is not a generation pass.

REX MODE approved extra passes at 9:46 AM Central: Rhea, Astra and Kaede each received 3 extra passes, raising those caps from 7 to 10. Noa's cap stayed 7.

Later direction in this stage: Noa is a tomboy gunner with a cowboy-inspired frontier look, forest green and ivory, and her high ponytail is replaced by a stylish feminine short cut. Rhea v3 keeps the ponytail change away from the earlier short spiky hair, and is delivered as two hairstyle options that differ only in the hair. The pigtails version was picked for this commit. The ponytail option was not committed. Astra v3 fixes the side-view arm and makes the expression icy and aloof. Kaede v2 replaces the long white coat with a Japanese-inspired silhouette so she no longer reads like Astra.

#### Passes

A pass is one GenerateImage call for that character. Both Rhea hairstyles share Rhea's 10-pass budget.

| Character | Passes used | Cap | Final |
|---|---|---|---|
| Noa gunner | 6 of 7 (4 earlier as the brawler, plus passes 5 and 6) | 7 | Pass 5 front, back and three-quarter, plus the pass 6 side view |
| Rhea v3 | 10 of 10 (7 earlier, plus passes 8, 9 and 10) | 10 | Pigtails picked: pass 10, edited from the ponytail sheet. Ponytail option not committed |
| Astra v3 | 9 of 10 (7 earlier, plus passes 8 and 9) | 10 | Pass 9, all four views |
| Kaede v2 | 8 of 10 (3 earlier, plus passes 4 through 8) | 10 | Pass 4 front, back and three-quarter, plus the pass 6 side view |

#### Noa

- Pass 5, full sheet, attempts/noa_gunner_pass5.jpg. Cowboy hat, short tousled dark bob, confident grin, cropped forest-green jacket with ivory panels, high closed collar, two holstered revolvers, cowboy boots. The side-view arm reaches forward almost horizontally. Front, back and three-quarter used.
- Pass 6, side view, attempts/noa_gunner_pass6_side.jpg. Arm angled forward and down in A-pose, same short bob, hat and holster. Used.
- The previous brawler sheet was discarded and never committed. The gunner sheet is the Noa turnaround in this commit.

#### Rhea v3

- Pass 8, full sheet, attempts/rhea_v3_pass8.jpg. Long copper ponytail, cocky grin, smaller shoulder caps, narrower shoulders, tapered waist and wider hips than v2, sleeker charcoal and orange suit, big pile-driver gauntlets, furnace core. The side-view gauntlet hangs beside the thigh. Front, back and three-quarter used for the ponytail sheet.
- Pass 9, side view, attempts/rhea_v3_pass9_side.jpg. Gauntlet angled forward and down in A-pose, ponytail kept. Used in the ponytail sheet.
- Pass 10, pigtails edit of the assembled ponytail sheet, attempts/rhea_v3_pass10_pigtails.jpg. Two high copper pigtails. Body, suit, gauntlets, bust and face stay very close to the ponytail sheet. Silhouette overlap of the body below the hair is about 0.94 to 0.97 per view. Used for the pigtails sheet after the four figures were placed on the shared baseline.
- The pigtails version was picked. The ponytail option was not committed.

#### Astra v3

- Pass 8, full sheet, attempts/astra_v3_pass8.jpg. Side-view arm is in A-pose, angled forward and down. Expression is cooler than v2 but still mild. Not used as the final.
- Pass 9, expression edit, attempts/astra_v3_pass9_icy.jpg. Half-lidded cool eyes and an unsmiling mouth, icy and aloof. Side-view A-pose kept. Outfit, long silver-blue hair and astrolabe match v2. Used for all four views, then aligned to the shared baseline.

#### Kaede v2

- Pass 4, full sheet, attempts/kaede_v2_pass4.jpg. Japanese-inspired silhouette: white kimono wrap, wide sleeves, indigo shoulder plates, indigo sash, wide pleated indigo hakama, sword at the hip, serene face, high collar. Side-view arm hangs down. Front, back and three-quarter used.
- Pass 5, side view, attempts/kaede_v2_pass5_side.jpg. Near arm is in A-pose, but a second arm hangs down beside the sword. Not used.
- Pass 6, side view, attempts/kaede_v2_pass6_side.jpg. One arm angled forward and down, open hand held clear of the sheathed sword. Used.
- Pass 7, side view, attempts/kaede_v2_pass7_side.jpg. A second hand hangs beside the hip. Not used.
- Pass 8, side view, attempts/kaede_v2_pass8_side.jpg. A second arm hangs down beside the sword again. Not used.

#### Final sheets

- `concept-art/placeholders/2027-01-01/turnarounds/noa_turnaround.png`
- `concept-art/placeholders/2027-01-01/turnarounds/rhea_turnaround.png` (Rhea v3 pigtails; replaces the earlier committed sheet at this path)
- `concept-art/placeholders/2027-01-01/turnarounds/astra_turnaround.png` (Astra v3; replaces the earlier committed sheet at this path)
- `concept-art/placeholders/2027-01-01/turnarounds/kaede_turnaround.png` (Kaede v2; replaces the earlier committed sheet at this path)

The Rhea v3 ponytail option was not committed.

#### Leftover issues

- Rhea v3 shoulders are narrower and the hips are wider than v2, but the hourglass change is moderate rather than dramatic, especially in the front view. The side view shows the wider hip more clearly.
- In the pigtail side view, the two tails overlap, so the profile reads mostly as one tail behind the head. Front, back and three-quarter show both pigtails clearly.
- Noa's revolvers are stylized frontier revolvers with ivory grips. They are original and unbranded, but they read more as western revolvers than as strongly sci-fi weapons.
- Kaede's wide kimono sleeves make the A-pose arms look a little lower than the other sheets, but the hands are open and away from the body.

### Prompts for this stage

### Noa gunner pass 5, full sheet (16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, feet apart, head facing the same direction as the body. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.
She is a glamorous, knockout-attractive adult tomboy gunner in her late twenties, westernized and American-style, outgoing, with a big confident open grin and bright lively eyes. Athletic but curvy, with narrower shoulders, a pronounced hourglass waist, wide hips, fuller thighs, long legs, moderate chest. Beautiful mature adult face.
Hair: a stylish, feminine short haircut, a tousled chin-length bob in dark brown, soft and girly-glam, with wispy pieces framing her face. No ponytail. She wears a cowboy-style hat with a curved brim and creased crown, forest green with an ivory band, sitting on the short bob. In the back view the hat and the short bob are visible, with the hair ending at the nape.
Outfit identical in every view, a cowboy-inspired frontier look over armored gear: a fitted cropped duster jacket in forest green with ivory trim and leather-brown collar and cuffs, ending at the hips, worn open over a fitted forest-green armored top with a high closed collar that covers the chest completely; long fitted sleeves; a leather-brown gun belt with two hip holsters; fitted forest-green armored trousers with ivory side stripes; leather-brown and forest-green cowboy boots with a low heel, the same boot in every view. Palette: rich saturated forest green and warm ivory, with leather-brown accents.
Weapons: a pair of original stylized sci-fi revolvers, sleek fictional energy revolvers with forest-green frames, ivory grips and a small glowing ivory cylinder, each sitting in a leather-brown hip holster, one on each hip. They are holstered, never held, never floating. Her hands are empty. No shields, no gauntlets.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos, no brand marks, no extra objects. Fully clothed, opaque fabric and armour, high closed coverage, no cleavage, no sheer fabric, nothing explicit. Livestream-safe.

### Noa gunner pass 6, side (references: noa_gunner_pass5.jpg, kaede_pass3_side.jpg; 3:4)

Redraw the first reference image as ONE full-body figure only: the same tomboy gunner in true left-facing side profile, facing left, on a plain light grey background. Correct her arm: in the first reference the side-view arm reaches straight forward, almost horizontal, like pointing. Both arms must be in the same A-pose. In a true side profile both arms overlap, so only ONE arm is visible: a straight arm angled forward and DOWNWARD about 35 degrees below horizontal, elbow straight, with the open empty hand held out in front of the thigh at about mid-thigh height, and clear grey background between that arm and the body. The arm is not horizontal and does not hang straight down. Use the second reference only as the arm-pose guide: its side-view arm angles forward and down in A-pose.
Keep everything else exactly as the first reference: clearly adult woman in her late twenties, athletic curvy hourglass, stylish feminine short tousled dark brown bob, forest-green cowboy hat with ivory band, fitted cropped forest-green duster jacket with ivory panels and leather-brown collar and cuffs over a fitted forest-green top with a high closed collar, leather-brown gun belt with a holstered original sci-fi revolver on the hip, fitted forest-green trousers with an ivory side stripe, forest-green and leather-brown cowboy boots. Big confident grin. Fully covered. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

### Rhea v3 pass 8, full sheet (16:9)

Character turnaround model sheet of the same adult forge-brawler woman shown in the second reference image, strongly redesigned to be glamorous, in the same clean flat cel-shaded anime style. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, with the gauntlet held out in front of the thigh and clear background between the arm and the body; neither arm hangs straight down. All four figures are the same height on one shared sole baseline. Orthographic, no floor shadow.
Make the silhouette change obvious compared with the reference: clearly narrower shoulders, with SMALL shoulder pauldrons and a slimmer upper torso; a clearly tapered hourglass waist; clearly wider hips and fuller thighs; long legs. She stays strong and toned, a powerful adult woman in her early thirties, but her shape is a glamorous hourglass, not a broad bulky block.
Hair change: replace her short cropped spiky hair with a copper-orange PONYTAIL, tied high at the back of the head, the tail reaching her shoulder blades, with a few loose copper bangs at the forehead. In the back view the ponytail is clearly visible, the same length, hanging down her back.
Face: original, glamorous and brash, a big cocky grin, bold confident eyes, beautiful mature adult face. Not a likeness of any existing character.
Outfit identical in every view: a more fitted, sleeker charcoal-grey armoured suit with saturated furnace-orange panel lines and orange power lines, tailored to follow her narrow waist and wide hips; small sleek shoulder caps instead of heavy pauldrons; a round glowing furnace-orange core in the centre of her chest; a fitted belt; sleek charcoal armoured trousers; fitted charcoal armoured boots with flat soles and orange trim. Fully covered opaque armour with a closed collar.
Her oversized hydraulic pile-driver gauntlets stay big and bulky, charcoal metal with furnace-orange piston vents, worn on both forearms and hands, same in every view.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. Saturated charcoal and furnace orange. Plain light grey background. No text, no labels, no logos. Livestream-safe.

### Rhea v3 pass 9, side (references: rhea_v3_pass8.jpg, rhea_pass4_side.jpg; 3:4)

Redraw the first reference image as ONE full-body figure only: the same forge-brawler woman in true left-facing side profile, facing left, on a plain light grey background. Correct her arm: in the first reference the side-view gauntlet hangs down beside her thigh. Both arms must be in the same A-pose. In a true side profile both arms overlap, so only ONE arm and ONE gauntlet are visible: a straight arm angled forward and downward about 35 degrees below horizontal, with the oversized gauntlet held out in front of the thigh, and clear grey background between that arm and the body. Behind the body at the hip there is only the charcoal trouser, no second arm and no second gauntlet. Use the second reference only as the arm-pose guide: its side-view arm reaches forward and down in A-pose.
Keep the design of the first reference exactly: clearly adult strong toned woman in her early thirties, narrower shoulders with small shoulder caps, tapered waist, wider hips and fuller thighs, long copper-orange ponytail tied high, glamorous brash face with a cocky grin, fitted sleek charcoal-grey armoured suit with saturated furnace-orange panel lines, glowing furnace-orange chest core, fitted belt, charcoal armoured boots with flat soles and orange trim, oversized bulky hydraulic pile-driver gauntlet of charcoal metal with furnace-orange piston vents. Fully covered opaque armour. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

### Rhea v3 pass 10, pigtails edit (reference: rhea_v3_ponytail_composite.png; 16:9)

Edit the reference turnaround sheet. Keep the exact same four figures, the exact same body, proportions, bust, pose, suit, gauntlets, furnace core, boots, faces, expressions, colours, lighting, scale, spacing and light grey background. Change ONLY the hairstyle.
Replace the single long copper-orange ponytail with copper-orange pigtails: two high twin tails, one on each side of the head, tied with dark bands, each tail long and full, falling to about the shoulder blades. The contrast with the ponytail must be bold and obvious in every view.
Front view: two copper pigtails, one on the left and one on the right of her head.
Left profile view: the two pigtails are visible behind and beside her head, both copper.
Back view: two copper pigtails hanging from the back of her head, left and right, with no single central ponytail.
Three-quarter view: two copper pigtails.
Do not change her face, her cocky grin, her shoulders, her hips, her waist, her chest, her suit or her gauntlets. Same clean flat cel-shaded anime style. No text.

### Astra v3 pass 8, full sheet (16:9)

Character turnaround model sheet of the same adult star-navigator woman shown in the first reference image, kept the same except for two corrections, in the same clean flat cel-shaded anime style. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view. All four figures the same height on one shared sole baseline. Orthographic, no floor shadow.
Correction 1, side view: in the first reference the side-view arm hangs straight down beside the coat. In this sheet the side-view arm must be in A-pose: both arms overlap in profile, so only ONE arm is visible, a straight arm angled forward and downward about 35 degrees below horizontal, with the open empty hand held out in front of the coat and clear grey background between that arm and the body. No arm hangs beside the coat. The second reference shows this correct side-view A-pose; copy that arm angle.
Correction 2, expression: make her face clearly icy and aloof in the front, side and three-quarter views: cool half-lidded eyes, slightly lowered brows, a composed unsmiling mouth, distant and elegant, looking down on the viewer. No smile.
Keep everything else exactly as the first reference: stunning elegant woman in her mid-twenties, hourglass figure, long straight silver-blue hair to the waist, and the back view shows the same long hair to the waist; full-length fitted midnight-blue coat-dress with a tall stiff standing collar, gold piping and gold star-chart lines, long sleeves, fitted waist and hips, long skirt to the calves, midnight-blue knee-high heeled boots with gold trim and one slim heel. Fully covered, opaque fabric. Exactly one floating astrolabe disc, a flat circular gold-and-midnight-blue astronomical instrument, hovering upright beside her left shoulder, same size in every view. Hands empty.
Clean thin dark outlines, crisp two-tone cel shading, no gradients. Deep saturated midnight blue and rich gold. Plain light grey background. No text, no labels, no logos. Livestream-safe.

### Astra v3 pass 9, icy expression edit (reference: astra_v3_pass8.jpg; 16:9)

Edit the reference image, keeping the same four-view turnaround, same layout, same body, same outfit, same hair, same astrolabe, same poses and the same light grey background. Change ONLY her facial expression in the front view, the side view and the three-quarter view. Make her clearly icy and aloof: cool half-lidded eyes with a cold stare, slightly lowered elegant brows, a composed unsmiling mouth with the corners level or slightly down, distant and proud, looking down on the viewer. No smile at all.
Do not change the side-view arm: it is already in A-pose, angled forward and down with the hand held out in front of the coat, and it must stay that way. Keep her a stunning elegant woman in her mid-twenties, long silver-blue hair to the waist, fitted midnight-blue coat-dress with tall collar and gold trim, fully covered. Same clean flat cel-shaded anime style. No text.

### Kaede v2 pass 4, full sheet (16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, feet apart, head facing the same direction as the body. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.
She is a glamorous, knockout-attractive adult swordswoman in her late twenties, pure and modest, with a serene, gentle, elegant face: soft calm eyes and a quiet gentle closed-mouth smile. Narrower shoulders, pronounced hourglass with a slim cinched waist, wide hips, fuller thighs, long legs, moderate chest.
Hair: long straight dark hair with a deep indigo sheen, falling straight to her waist, straight-cut bangs; the back view shows the same long hair to the waist.
Outfit identical in every view, a distinctly Japanese-inspired silhouette, modest and fully covered: a kimono-cut wrap jacket in crisp white with saturated deep indigo trim and indigo collar, crossed closed over the chest, with a HIGH CLOSED collar covering the neck, and wide kimono sleeves; light indigo armour plates over the shoulders and a fitted indigo chest plate under the wrap, all covered by the jacket; a wide indigo sash at the waist; below the sash, hakama-style pleated wide trousers in deep indigo, split and flowing to the ankles, clearly wide and pleated, not a long coat; white tabi-style boots with indigo trim and a low heel, the same boot in every view. No long western coat, no coat tails. Palette: crisp white and rich saturated indigo.
Weapon: exactly one long curved single-edged sword in a white-and-indigo scabbard, worn at her left hip through the sash, the same sword in every view, hands empty.
Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos, no brand marks, no extra objects. Fully clothed, opaque fabric and armour, high closed coverage, no cleavage, no sheer fabric, nothing explicit. Livestream-safe.

### Kaede v2 pass 5, side (references: kaede_v2_pass4.jpg, kaede_pass3_side.jpg; 3:4)

Redraw the first reference image as ONE full-body figure only: the same swordswoman in true left-facing side profile, facing left, on a plain light grey background. Correct her arm: in the first reference the side-view arm hangs straight down beside the hakama. Both arms must be in the same A-pose. In a true side profile both arms overlap, so only ONE arm is visible: a straight arm angled forward and downward about 35 degrees below horizontal, elbow straight, with the open empty hand held out in front of the thigh, and clear grey background between that arm and the body. The wide sleeve follows that angled arm. No arm hangs straight down. Use the second reference only as the arm-pose guide: its side-view arm angles forward and down in A-pose.
Keep everything else exactly as the first reference: clearly adult woman in her late twenties, serene gentle elegant face, long straight dark hair to the waist, Japanese-inspired outfit: white kimono-cut wrap jacket with deep indigo trim, high closed collar, wide kimono sleeves, indigo shoulder armour plates, wide indigo sash, hakama-style pleated wide indigo trousers, white tabi-style boots with indigo straps and a low heel, one long curved sword in a white-and-indigo scabbard at her left hip. Modest and fully covered. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

### Kaede v2 pass 6, side (references: kaede_v2_pass4.jpg, kaede_pass3_side.jpg; 3:4)

Draw ONE full-body figure only: the swordswoman from the first reference, in true left-facing side profile, facing left, on a plain light grey background.
Arms: both arms are in the same A-pose. In a true side profile the far arm is completely hidden behind the torso and the near arm. Draw only ONE arm. That one near arm is straight and angled forward and downward about 35 degrees below horizontal, with the open empty hand held out in front of the thigh, and clear grey background between that arm and the body. There is NO second hand and NO second arm anywhere: nothing hangs down beside the hakama, and no hand touches the sword. The curved sword stays sheathed at her hip, hanging from the sash, untouched.
Keep the design of the first reference exactly: clearly adult woman in her late twenties, serene gentle elegant face in profile, long straight dark hair to the waist, white kimono-cut wrap jacket with deep indigo trim, high closed collar, wide white kimono sleeve on the angled arm, indigo shoulder armour plate, wide indigo sash, hakama-style pleated wide indigo trousers, white tabi-style boots with indigo straps and a low heel, one long curved sword in a white-and-indigo scabbard at the hip. Modest and fully covered. Use the second reference only as the arm-pose guide. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

### Kaede v2 pass 7, side (references: kaede_v2_pass4.jpg, kaede_pass3_side.jpg; 3:4)

Draw ONE full-body figure only: the swordswoman from the first reference, in true left-facing side profile, facing left, standing in a neutral A-pose, on a plain light grey background.
Her hands are empty and open, fingers relaxed. She is NOT holding, touching or drawing the sword. The curved sword stays sheathed in its scabbard, hanging from the sash at her hip, separate from her hands.
Only ONE arm is visible, because in true side profile the far arm is hidden behind the torso. That visible arm is straight and angled forward and downward about 35 degrees below horizontal, the open hand held out in front of the upper thigh, with clear grey background between the arm and the body. No arm hangs straight down. No second hand appears.
Match the second reference's arm angle and empty open hand.
Keep the design of the first reference: clearly adult woman in her late twenties, serene gentle face in profile, long straight dark hair to the waist, white kimono-cut wrap jacket with deep indigo trim, high closed collar, wide white kimono sleeve, indigo shoulder armour plate, wide indigo sash, hakama-style pleated wide indigo trousers, white tabi-style boots with indigo straps and a low heel, sheathed curved sword at the hip. Modest and fully covered. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

### Kaede v2 pass 8, side (references: kaede_pass3_side.jpg, kaede_v2_pass4.jpg; 3:4)

Character turnaround side view, ONE figure only, plain light grey background.
The first reference is a finished side-profile turnaround of a different woman. Copy ONLY its pose and its arm placement: true left profile facing left, neutral A-pose, exactly one visible arm, straight, angled forward and down about 35 degrees below horizontal, open empty hand held out in front of the thigh, clear grey background between the arm and the body, no second arm and no second hand anywhere.
The second reference is the character to draw. Draw HER design in that pose: clearly adult woman in her late twenties, serene gentle face in profile, long straight dark hair falling to the waist down her back, white kimono-cut wrap jacket with deep indigo trim, high closed collar, wide white kimono sleeve, indigo shoulder armour plate, wide indigo sash, hakama-style pleated wide indigo trousers, white tabi-style boots with indigo straps and a low heel. A sheathed curved sword hangs from the sash at her hip, behind the hanging sleeve line, and her hands do not touch it. Both hands are empty.
Modest and fully covered. Clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

## Iris and Vela placeholder turnarounds (2027-01-01)

Cloud generation only, with Grok Bot's GenerateImage tool. No local Anima or Klein run, and nothing from zurgace/placeholder-mmo. Nothing was committed to GitHub. Previously accepted sheets were left unchanged.

REX MODE's glam direction was applied from the first pass: knockout-attractive glamorous adult women in their mid-twenties, clear hourglass, narrower shoulders, wider hips, form-fitting outfits, fully covered and stream-safe, attractive through silhouette rather than skin. Iris is an outgoing Japanese gyaru. Vela is a hot nerd with round glasses.

### Passes

A pass is one GenerateImage call for that character. Cap 7 each.

| Character | Passes used | Cap | Final |
|---|---|---|---|
| Iris (G6, Conductor, sky acrobat) | 3 of 7 | 7 | Pass 3, all four views, aligned to the shared baseline |
| Vela (G7, Conductor, inventor) | 2 of 7 | 7 | Pass 1 front, back and three-quarter, plus the pass 2 side view, then a Pillow recolor of the indigo clothing |

### Iris

- Pass 1, full sheet, attempts/iris_pass1.jpg. Sky blue and silver flight suit, short swept hair, twin hovering rings, small thruster fins, high closed collar, hourglass. Smile was pleasant but not a big gyaru grin, skin was fair rather than tan-glam, and the side-view arm hung straight down. Not used as the final.
- Pass 2, full-sheet edit, attempts/iris_pass2.jpg. Warm tan-glam complexion, styled lashes, brighter smile, feminine short swept sky-blue hair. Side-view arm corrected to A-pose, angled forward and down. Smile still smaller than requested. Not used as the final.
- Pass 3, expression edit of pass 2, attempts/iris_pass3_smile.jpg. Bigger bright bubbly smile with teeth, styled lashes, tan-glam face, side-view A-pose kept. Used for all four views.
- Assembly: attempts/iris_composite3.png, copied to concept-art/placeholders/2027-01-01/turnarounds/iris_turnaround.png. Pillow cut-outs, each figure scaled to height 644 and placed on sole baseline 676, canvas height 720, background [233, 233, 233]. Not a generation pass.

### Vela

- Pass 1, full sheet, attempts/vela_pass1.jpg. Round glasses, shy-smart cute face, long wavy dark hair, fitted indigo apron with lime trim and tie over fitted indigo armor, lime gloves, prism lantern, high closed collar. Side-view arm hung straight down. Front, back and three-quarter used.
- Pass 2, side view, attempts/vela_pass2_side.jpg. References: vela_pass1.jpg and kaede_pass3_side.jpg as the arm-pose guide. One arm angled forward and down in A-pose, glasses, apron, lantern and long wavy hair kept. Used.
- Assembly: attempts/vela_composite.png. Same baseline method as Iris.
- Color pass, not a generation pass: the generated indigo clothing measured about #48498C, darker and duller than the locked indigo #2F55D4. Pillow shifted hue, saturation and value of the indigo clothing pixels only, leaving the dark hair, skin, lime accents and background. Apron median on the final is about #3759C9, close to #2F55D4. Saved as attempts/vela_recolor_d.png and copied to concept-art/placeholders/2027-01-01/turnarounds/vela_turnaround.png.

### Final sheets

- concept-art/placeholders/2027-01-01/turnarounds/iris_turnaround.png (1341x720)
- concept-art/placeholders/2027-01-01/turnarounds/vela_turnaround.png (1430x720)

### Leftover issues

- Iris's twin hovering rings are clear in the front, back and three-quarter views. In the left profile they are not drawn, so the side view does not show the rings.
- Iris's gyaru read is in the tan complexion, styled lashes and big smile. The makeup is glamorous but not heavily stylized.
- Vela's indigo is close to #2F55D4 after the recolor, not an exact flat fill, because cel shading keeps a lighter and a darker tone.
- Vela's side-view smile is small and closed, which fits the shy-smart read.

## Prompts for Iris and Vela

### Iris pass 1, full sheet (16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open and empty, feet apart. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.

She is Iris, a sky acrobat and Conductor. A glamorous, knockout-attractive adult woman in her mid-twenties. Narrower shoulders, a clear hourglass with a slim cinched waist, wider hips, fuller thighs, long legs, moderate chest. Attractive through silhouette, not through skin.

Personality must read in her face: an outgoing Japanese gyaru. Bubbly and flirty, a big bright cheerful smile, playful showy eyes, glamorous styled lashes, glossy lips, a warm golden tan-glam complexion, trendy flair. Beautiful adult face.

Hair: short swept hair, feminine and glamorous, a stylish layered short cut swept to one side, sky-blue with silver highlights, ending around the jaw and nape. Not spiky, not a boy's cut, not a ponytail. In the back view the hair is the same short swept length.

Outfit identical in every view, a fitted sky-acrobat flight suit, fully covered: a sleek form-fitting sky-blue bodysuit with silver panel lines, a high closed collar that covers the chest completely, long fitted sleeves, silver shoulder accents, fitted legs, and silver heeled ankle boots. Small silver thruster fins on the outer calves and a small pair of silver thruster fins on the upper back, visible in the back view. A short silver-trimmed sky-blue hip sash or short split overskirt that ends at the upper thigh, so the silhouette is an acrobat, not a long coat. Palette: bright saturated sky blue and polished silver. No hat, no glasses, no apron.

Exactly two thin hovering rings, silver with a sky-blue glow, floating upright beside her, one near each shoulder, the same size in every view. They are her twin hovering rings, used as one projected focus. Hands empty.

Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos. Fully clothed, opaque fabric, high closed coverage, no cleavage, no sheer fabric, nothing explicit. Livestream-safe. Original design, not a lookalike of any existing character.

### Iris pass 2, full-sheet edit (reference: iris_pass1.jpg; 16:9)

Edit the reference turnaround sheet. Keep the same four-view layout, the same sky-blue and silver flight suit, the high closed collar, the short hip panels, the silver boots, the small thruster fins, the twin hovering rings, the short swept hair, the hourglass body and the light grey background.
Change her face and hair styling so she clearly reads as an outgoing Japanese gyaru in her mid-twenties: a warm golden tan complexion on her face, neck and hands, glamorous styled lashes with a defined upper lash line, glossy lips, playful flirty eyes, and a big bright bubbly smile, bigger and more cheerful than the reference. Trendy glam makeup, still stream-safe.
Make her short swept hair more feminine and glamorous: soft layered sky-blue hair swept to one side with volume and a glossy silver streak, still short, ending at the jaw and nape. Not spiky.
Also correct the side view: the side-view arm currently hangs straight down beside the thigh. In the left profile, both arms overlap so only ONE arm is visible, straight and angled forward and downward about 35 degrees below horizontal, with the open hand held out in front of the thigh and clear grey background between the arm and the body.
Keep her fully covered, high collar, no cleavage. Same clean flat cel-shaded anime style. No text.

### Iris pass 3, smile edit (reference: iris_pass2.jpg; 16:9)

Edit this turnaround sheet. Keep the exact same four-view layout, poses, body, outfit, colors, rings, fins, hair shape and light grey background. Do not change the side-view arm: it must stay angled forward and down in A-pose, with the hand out in front of the thigh.

Only strengthen her face so she reads as an outgoing Japanese gyaru in her mid-twenties:
- a BIG bright bubbly smile, wider than the reference, cheerful and a little flirty, teeth visible in a happy grin, in the front view and the three-quarter view. The side profile keeps a bright cheerful smile.
- glamorous gyaru lashes: longer, darker, clearly styled upper lashes with a defined lash line, playful eyes.
- keep the warm golden tan-glam complexion already on her face and hands.
- keep the short swept sky-blue hair feminine, soft and glamorous.

Fully covered, high closed collar, no cleavage. Same clean flat cel-shaded anime style. No text.

### Vela pass 1, full sheet (16:9)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open and empty, feet apart. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.

She is Vela, an eccentric inventor and gravity caster, a Conductor. A glamorous, knockout-attractive adult woman in her mid-twenties. Narrower shoulders, a clear hourglass with a slim cinched waist, wider hips, fuller thighs, long legs, moderate chest. Attractive through silhouette, not through skin.

Personality must read in her face: a hot nerd. Round glasses, a shy-smart cute adult face, a small gentle clever smile, bright curious eyes behind the round lenses, a faint blush. Beautiful, not childish.

Hair: long wavy hair, dark with indigo tones, falling past the shoulders to mid-back, soft waves. In the back view the hair is the same long wavy length.

Outfit identical in every view: a fitted work apron worn over fitted armor. The armor is a sleek form-fitting indigo bodysuit, indigo #2F55D4, with a high closed collar that covers the chest completely, long fitted sleeves, and fitted armored legs. Over it, a fitted bib work apron in a slightly lighter indigo, cinched at the waist with a lime tie, with lime trim and a few small tool pockets, the apron skirt ending around the knees and following her hips. Lime #B6E23A accents on the apron trim, gloves cuffs and boot details. Indigo boots with lime trim and a low heel. Palette: deep indigo #2F55D4 and bright lime. No hat, no coat-dress, no hakama.

Exactly one prism lantern, a small faceted crystal lantern with an indigo frame and a lime glow, floating beside her left shoulder, the same size in every view. Hands empty.

Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos. Fully clothed, opaque fabric and armor, high closed coverage, no cleavage, no sheer fabric, nothing explicit. Livestream-safe. Original design, not a lookalike of any existing character.

### Vela pass 2, side view (references: vela_pass1.jpg, kaede_pass3_side.jpg; 3:4)

Redraw the first reference image as ONE full-body figure only: the same inventor woman in true left-facing side profile, facing left, on a plain light grey background. Correct her arm: in the first reference the side-view arm hangs straight down beside the apron. Both arms must be in the same A-pose. In a true side profile both arms overlap, so only ONE arm is visible: a straight arm angled forward and downward about 35 degrees below horizontal, elbow straight, with the open empty hand held out in front of the thigh, and clear grey background between that arm and the body. No arm hangs straight down. Use the second reference only as the arm-pose guide: its side-view arm angles forward and down in A-pose.
Keep everything else exactly as the first reference: clearly adult woman in her mid-twenties, round glasses, shy-smart cute face with a small gentle smile, long wavy dark indigo hair to mid-back, fitted indigo work apron with lime trim and a lime waist tie over a fitted indigo armored bodysuit with a high closed collar, lime gloves, indigo boots with lime trim, one small prism lantern with an indigo frame and lime glow floating near her shoulder. Fully covered. Same clean flat cel-shaded anime style, clean thin dark outlines, two-tone cel shading. No text.

## Added 2027-01-01: SFX set 7 — Sector 3 Astra and Titan

27 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set7/: Astra's human-scale attacks, Titan Core absorption and growth, giant attacks, spectacle parry, shockwave and energy rings. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Other fight moments reuse existing clips from earlier sets.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set7.py, 27 procedural Sector 3 Astra and Titan SFX, set 7 README, and unity-audio-integration.md mappings | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Measured loudness and true peak; verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 8 for Sector 2 brawler Rhea

42 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set8/: Rhea's hydraulic and gauntlet swings, landed punches and other attacks, grab and toss, shoulder ram, ground slam, armor, overdrive, furnace intro, phase transition, defeat, footsteps and arena steam vents. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX and ambience are reused as listed in the set 8 README; no new music was made.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set8.py, 42 procedural set 8 SFX, set 8 README, and unity-audio-integration.md mappings for the Rhea spec and GDD v0.5.7 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 9 for Iris

18 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set9/: Iris's boomerang ring throws, flight whir loop, return flutter, catches, ring trap arm and trigger, thruster dive and landing, wall kick, Cobalt Cartwheel swings and hits, and knockdown. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 9 README; no music was made.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set9.py, 18 procedural Iris SFX, the set README, and unity-audio-integration.md mappings for sets 9-12 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 10 for hero traversal

7 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set10/: wall-run step one-shots, the cliff-dive whoosh, self-catch and the self-catch landing. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 10 README; no music was made.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set10.py, 7 procedural hero traversal SFX, the set README, and unity-audio-integration.md mappings for sets 9-12 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 11 for Kaede

8 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set11/: Kaede's quick draws, sheath clicks, rear double click, teleport departure and arrival, and delayed area slash. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 11 README; no music was made.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set11.py, 8 procedural Kaede SFX, the set README, and unity-audio-integration.md mappings for sets 9-12 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 12 for Vela

6 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set12/: Vela's turret deploy and fire, gadget beeps, and gravity-well hum loop. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 12 README; no music was made.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set12.py, 6 procedural Vela SFX, the set README, and unity-audio-integration.md mappings for sets 9-12 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 13 for layered katana hits, telegraphs, gear-tear and scrap intake

54 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set13/: 7 katana hit layers, 6 pre-varied full katana hits, 19 white telegraphs, 12 red telegraphs, and 10 gear-tear, refit, scrap-intake and printer-intake sounds. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. No music was made.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set13.py, 54 procedural SFX, the set README, and unity-audio-integration.md mappings for set 13 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 14 for Vela extras

6 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set14/: Vela's prism chime, misfire sputter, wrench clank, gravity slam and drone buzz loop. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 14 README; no music was made. Source specs: claude-mode commit 9674c12.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set14.py, 6 procedural Vela extras SFX, the set README, and unity-audio-integration.md mappings for sets 14-16 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 15 for Mireille

7 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set15/: Mireille's rapier thrusts, pirouette cuts, leaping lunge and separate echo layers. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 15 README; no music was made. Source specs: claude-mode commit 9674c12.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set15.py, 7 procedural Mireille SFX, the set README, and unity-audio-integration.md mappings for sets 14-16 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 16 for Noa

8 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set16/: Noa's revolver shots, reload, bullet ricochet, lasso throw and lasso pull. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 16 README; no music was made. Source specs: claude-mode commit 9674c12.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set16.py, 8 procedural Noa SFX, the set README, and unity-audio-integration.md mappings for sets 14-16 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Sector 3 descent and Titan arena blockout, 2027-01-01

The plan was drawn by a Python script (`make_sector3_blockout.py`) with no AI imagery, written with Grok Bot (Jam World & Level Artist). See `concept-art/world/2027-01-01/sector3/blockout/AI_LOG_sector3_blockout.md`.

## G9 and Mireille placeholder turnarounds (2027-01-01)

Cloud generation only, with Grok Bot's GenerateImage tool. No local Anima or Klein run, and nothing from zurgace/placeholder-mmo. Nothing was committed to GitHub. Previously accepted sheets were left unchanged.

G9 is the optional unnamed ninth boss. A user-supplied motif reference was not passed to the generator. The motifs were described in text only: a soft pink short capelet with gold trim and a gold brooch, a cream bow at the collar, a white dress with pink pleated underlayers and small cross embroidery, a cream beret with a pink ribbon, white knee boots with gold bands, and very long straight black hair with blunt bangs and blue eyes. The figure built around those motifs is a clearly grown woman in her mid-twenties, with adult height and proportions, long legs, a mature adult face, the same hourglass heroine style as the other bosses, a longer tailored midi dress, fitted light armor accents, and heeled boots. Her proportions were not copied from the user-supplied reference.

Mireille (G8, court fencer) follows the GDD: a charming court fencer with a teasing streak, a long slender court blade, plum and rose, wavy hair, and a tailored armored jacket. Personality: tsundere.

The only image reference for the first pass of each character was the existing style sheet glaive_turnaround.png, used for drawing style, sheet layout and adult proportions.

### Passes

A pass is one GenerateImage call for that character. Cap 7 each.

| Character | Passes used | Cap | Final |
|---|---|---|---|
| G9 (optional ninth boss, unnamed) | 3 of 7 | 7 | Pass 3, all four views, aligned to the shared baseline |
| Mireille (G8, court fencer) | 3 of 7 | 7 | Pass 3, all four views, aligned to the shared baseline |

### G9

- User-supplied motif reference: described in text only. Not passed to GenerateImage.
- Pass 1, full sheet, attempts/g9_pass1.jpg. Motifs present, adult proportions, midi skirt, mature face. Side-view arm hung straight down, and the expression was a small closed smile rather than smug, sulky or eye-rolling. Not used as the final.
- Pass 2, full-sheet edit, attempts/g9_pass2.jpg. Side-view arm corrected to A-pose, angled forward and down. Expression became a sulky half-lidded pout, but the eyes read sleepy. Not used as the final.
- Pass 3, expression edit of pass 2, attempts/g9_pass3.jpg. Eyes open, glancing upward in an eye-roll, with a smug pout. Side-view A-pose kept. Adult proportions kept. Used for all four views.
- Assembly: attempts/g9_composite.png, copied to final/g9_turnaround.png. Pillow separated the four figures as connected components, because a straight vertical cut was not required here but the same method was used for both sheets. Each figure was scaled to height 644 and placed on sole baseline 676, canvas height 720, background [233, 233, 233]. Not a generation pass.
- Adult read: the finished sheet reads unambiguously adult. Tall adult figure, long legs, hourglass, mature face with a defined jaw, tailored midi skirt to just below the knee, fitted armor accents and heeled boots. No pass that still read youthful was kept.

### Mireille

- Pass 1, full sheet, attempts/mireille_pass1.jpg. Adult, glamorous, plum tailored armored jacket, wavy hair, court blade at the hip, high collar, hourglass. Side-view arm hung straight down. Face was pleasant or neutral, not tsundere. Rose accents were subtle. Not used as the final.
- Pass 2, full-sheet edit, attempts/mireille_pass2.jpg. Side-view arm corrected to A-pose, angled forward. Front face still a mild closed smile. Not used as the final.
- Pass 3, expression edit of pass 2, attempts/mireille_pass3.jpg. Proud pout and flustered blush on the front and three-quarter faces. Side-view A-pose kept. Used for all four views.
- Assembly: attempts/mireille_composite.png, copied to final/mireille_turnaround.png. The front-view hand and the side-view hand overlap in x, so the figures were separated by connected components rather than a vertical crop. Same baseline method as G9. Not a generation pass.

### Final sheets

- final/g9_turnaround.png (1329x720)
- final/mireille_turnaround.png (1414x720)

### Leftover issues

- G9's eyes are large in the stylized anime way shared with the other boss sheets, but the face, jaw, height, leg length and midi dress read as an adult woman, not a child.
- G9's side-view face is a profile pout. The eye-roll reads most clearly on the front and three-quarter views.
- Mireille's rose is mostly rose-gold trim and rose-brown wavy hair. The outfit is deep plum overall, so the rose accent is present but not a strong second colour.
- Mireille's side-view arm is angled forward and slightly down, closer to horizontal than the requested 35 degrees below horizontal. It does not hang straight down, and there is clear background between the arm and the body.
- Mireille's side-view face is a profile pout with a light blush. The flustered-haughty read is clearest on the front and three-quarter views.

## Prompts for G9 and Mireille

### G9 pass 1, full sheet (16:9; style reference: glaive_turnaround.png only; user motif images not attached)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. The style reference is only for the drawing style, the sheet layout and adult body proportions. Do not copy her outfit, hair, weapon or colours. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open and empty, feet apart. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.

She is an optional ninth boss, an unnamed combat boss. She is a clearly grown woman in her mid-twenties: adult height, adult proportions, long legs, a tall adult figure with a small head relative to her body, about seven and a half heads tall. Mature adult face with defined cheekbones, a longer adult jaw, narrower almond-shaped adult eyes, and a confident adult expression. No childlike face, no big round baby eyes, no chubby cheeks, no petite child proportions, no short child legs.

Same hourglass heroine style as the other bosses: narrower shoulders, a clear hourglass with a slim cinched waist, wider hips, fuller thighs, long legs, moderate chest. Attractive through silhouette, not through skin. Glamorous knockout-attractive adult woman.

Personality must read in her face: highly disagreeable and annoying. A pretty mature adult face with a smug, sulky, eye-rolling expression: one eyebrow raised, eyes glancing aside as if rolling her eyes, a small smug pout or a dismissive smirk, unimpressed and haughty. Not cute, not sweet, not innocent.

Hair: very long straight jet-black hair falling past the hips to about the knees, with blunt straight bangs across the forehead, and blue eyes. In the back view the hair is the same very long straight length down her back.

Outfit identical in every view, fully covered, adult combat-boss tailoring:
- a cream beret with a pink ribbon,
- a soft pink short capelet over the shoulders with gold trim and a gold brooch,
- a cream bow at the collar,
- a high closed collar that covers the chest completely,
- a white tailored dress with a fitted bodice and a longer knee-length or midi skirt that falls to just below the knee, with pink pleated underlayers visible only as a narrow band at the hem, and small cross embroidery. The skirt is tailored and modest in length, not short, not a mini skirt, with no frills that emphasize shortness,
- fitted light armor accents: slim gold-trimmed pale armor plates on the shoulders under the capelet, a fitted armored waist cincher, and slim armored guards on the forearms,
- white knee boots with gold bands and a modest heel, so she reads as a combat boss.

Palette: soft pink, cream, white, gold, jet-black hair. No weapon in her hands.

Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Plain light grey background. No text, no labels, no logos. Fully clothed, opaque fabric, high closed coverage, no cleavage, no sheer fabric, nothing explicit. Livestream-safe. Original design, not a lookalike of any existing character.

### G9 pass 2, full-sheet edit of pass 1 (reference: g9_pass1.jpg)

Edit the reference turnaround sheet. Keep the same four views, the same layout, the same adult body, the same outfit, hair, beret, capelet, colours and style. Do not make her younger.

She must stay a clearly grown woman in her mid-twenties: adult height, long legs, mature adult face with defined cheekbones and narrower almond adult eyes. No childlike face, no big round baby eyes.

Change only these things:
1) Expression, on the front, side and three-quarter faces: highly disagreeable and annoying. A pretty mature adult face with a smug, sulky, eye-rolling look. One eyebrow raised, eyes glancing up and aside as if rolling her eyes, a small smug dismissive pout. Not a sweet smile, not cute, not innocent.
2) Side view arm: the left-facing side view currently has the arm hanging straight down. Put both arms in the A-pose. In true side profile both arms overlap, so only ONE arm is visible: straight, angled forward and downward about 35 degrees below horizontal, open empty hand held out in front of the thigh, clear grey background between the arm and the body. No arm hangs straight down.
3) Boots: keep the white knee boots with gold bands, and make the heel a clear modest block heel so she reads as a combat boss.

Keep her fully covered, high closed collar, knee-length or midi tailored skirt. Plain light grey background. No text.

### G9 pass 3, expression edit of pass 2 (reference: g9_pass2.jpg)

Edit the reference turnaround sheet. Keep everything identical: four views, layout, adult body proportions, outfit, beret, capelet, long black hair, colours, side-view A-pose arm angled forward and down, and the style. Change ONLY the facial expression on the front view and the three-quarter view.

She is a clearly grown woman in her mid-twenties with a mature adult face. Do not make her younger, do not enlarge her eyes, do not make her cute.

New expression: highly disagreeable and annoying. Eyes OPEN, glancing upward and to the side in an obvious eye-roll, one eyebrow raised higher than the other, a smug sulky pout with the mouth slightly pursed and one corner turned down. Unimpressed, haughty, dismissive. Not sleepy, not eyes closed, not a gentle smile, not sweet.

Fully covered. Plain light grey background. No text.

### Mireille pass 1, full sheet (16:9; style reference: glaive_turnaround.png only)

Character turnaround model sheet of one original adult woman, drawn in the same clean flat cel-shaded anime style as the style reference. The style reference is only for the drawing style, the sheet layout and adult body proportions. Do not copy her outfit, hair, weapon or colours. One wide image with four full-body orthographic views side by side, evenly spaced with clear gaps, left to right: 1) front view facing the viewer, 2) left-facing side view in true profile, 3) back view, 4) three-quarter front view turned about 45 degrees. Same neutral A-pose in every view: standing upright, BOTH arms straight and angled about 35 degrees down from horizontal, out and away from the body, elbows straight, hands open and empty, feet apart. In the side view, both arms overlap in the same A-pose, angled forward and down, out and away from the hip, so the hand is held out in front of the thigh with clear background between the arm and the body; neither arm hangs straight down beside the body. All four figures are the same height, standing on one shared sole baseline. Orthographic, no perspective, no floor shadow.

She is Mireille, a charming court fencer and Duelist. A glamorous, knockout-attractive adult woman in her mid-twenties. Narrower shoulders, a clear hourglass with a slim cinched waist, wider hips, fuller thighs, long legs, moderate chest. Attractive through silhouette, not through skin. Mature adult face.

Personality must read in her face: tsundere. A proud, slightly pouty, flustered-haughty face: chin slightly lifted, a small pout, brows a little drawn, a faint blush of flustered pride, looking as if she is pretending not to care. Charming but haughty. Not a big smile, not cold and blank.

Hair: long wavy hair, rose-brown or warm plum-brown, falling past the shoulders to mid-back, elegant court styling. In the back view the hair is the same long wavy length.

Outfit identical in every view, fully covered: a tailored armored court jacket in deep plum with rose accents and gold or pale trim, fitted through the waist, a high closed collar that covers the chest completely, long fitted sleeves, fitted armored panels at the shoulders and waist, a fitted plum skirt or fitted trousers that keep the hourglass silhouette, and heeled plum boots with rose trim. Elegant court fashion, not a school uniform, not a long coat that hides the waist.

A long slender court blade in a slim scabbard hangs at her left hip, visible in every view, including the back. Both hands are empty and do not hold the blade.

Palette: deep plum and soft rose. Distinct from crimson, indigo, sky blue and white.

Clean thin dark outlines, crisp two-tone cel shading with one darker tone per colour, no gradients, no painterly texture. Saturated colours. Plain light grey background. No text, no labels, no logos. Fully clothed, opaque fabric, high closed coverage, no cleavage, no sheer fabric, nothing explicit. Livestream-safe. Original design, not a lookalike of any existing character.

### Mireille pass 2, full-sheet edit of pass 1 (reference: mireille_pass1.jpg)

Edit the reference turnaround sheet. Keep the same four views, the same layout, the same adult body, the same plum tailored armored jacket, wavy hair, court blade, colours and style.

She is Mireille, a glamorous knockout-attractive adult woman in her mid-twenties, hourglass, fully covered, high closed collar.

Change only these things:
1) Expression, on the front, side and three-quarter faces: tsundere. A proud, slightly pouty, flustered-haughty face. Chin slightly lifted, a small pout, brows a little drawn, a faint flustered blush, as if pretending not to care. Not a pleasant smile, not blank.
2) Side view arm: the left-facing side view currently has the arm hanging straight down. Put both arms in the A-pose. In true side profile both arms overlap, so only ONE arm is visible: straight, angled forward and downward about 35 degrees below horizontal, open empty hand held out in front of the thigh, clear grey background between the arm and the body. No arm hangs straight down.
3) Make the rose accents a little clearer on the jacket trim, so the palette reads as plum and rose, while staying deep plum overall.

The long slender court blade stays sheathed at her hip. Hands empty. Plain light grey background. No text.

### Mireille pass 3, expression edit of pass 2 (reference: mireille_pass2.jpg)

Edit the reference turnaround sheet. Keep everything identical: four views, layout, adult hourglass body, plum tailored armored jacket, long wavy hair, court blade at the hip, colours, and the side-view A-pose arm that is already angled forward and away from the body. Change ONLY the facial expression on the front view and the three-quarter view.

She is Mireille, a glamorous adult woman in her mid-twenties. Personality: tsundere.

New expression: proud, slightly pouty, flustered and haughty. Chin lifted, lips pushed into a clear small pout, brows slightly drawn together, a visible flustered pink blush across the cheeks, eyes looking aside as if pretending not to care. Not a smile. Not calm and pleasant. Not blank.

Fully covered, high closed collar. Plain light grey background. No text.

## Lounge and printer blockouts updated to GDD v0.5.7, 2027-01-01

The updated lounge and printer plans were drawn by a Python script (`make_blockouts.py`) with no AI imagery, written with Grok Bot (Jam World & Level Artist). See `concept-art/world/2027-01-01/key-locations/blockout/AI_LOG_blockouts.md`.

## Fighting-style audit of the nine boss turnarounds (2027-01-01)

Cloud generation only, with Grok Bot's GenerateImage tool. No local Anima or Klein run, and nothing from zurgace/placeholder-mmo. Nothing was committed to GitHub. Previously accepted sheets were left in place; new picks use new filenames.

REX MODE locked each boss's fighting style. The nine final sheets were checked against style, weapon and personality. Rhea, Astra, Kaede, Lian and Iris already matched and got no new generation. Miyako (formerly G9), Mireille, Noa and Vela did not read their locked style and got fix passes within the remaining budgets.

A pass is one GenerateImage call for that character. Pillow background normalization, baseline shift and corner cleanup are not generation passes.

### Passes

| Character | Before this audit | Passes this round | After | Cap | Result |
|---|---|---|---|---|---|
| Rhea (pigtails, super-armor brawler) | 10 | 0 | 10 | 10 | Pass, unchanged |
| Astra (astrolabe disc, cold) | 9 | 0 | 9 | 10 | Pass, unchanged |
| Kaede (iaido, hakama, sheathed curved blade) | 8 | 0 | 8 | 10 | Pass, unchanged |
| Lian (glaive general, on foot) | 7 | 0 | 7 | 7 | Pass, unchanged |
| Iris (airborne acrobat, twin rings) | 3 | 0 | 3 | 7 | Pass, unchanged |
| Noa (cowboy gun-kata, twin revolvers and lasso) | 6 | 1 | 7 | 7 | Fixed |
| Miyako, formerly G9 (healer staff, disagreeable) | 3 | 2 | 5 | 7 | Fixed |
| Mireille (ballet fencer, rapier) | 3 | 1 | 4 | 7 | Fixed |
| Vela (turrets, prism lantern, gravity gadgets) | 2 | 4 | 6 | 7 | Fixed |

### What was generated

- Noa pass 7, full-sheet edit of final/noa_turnaround.png. Prompt: prompts/noa_p7_lasso.txt. Output: attempts/noa_pass7_lasso.jpg. Added a coiled tan lasso on the belt in all four views. Twin holstered revolvers, short bob, cowboy hat and forest-green palette kept. Used as the final.
- Miyako pass 4, full-sheet edit of final/g9_turnaround.png. Prompt: prompts/miyako_p4_staff.txt. Output: attempts/miyako_pass4_staff.jpg. Added a tall healer's staff standing beside her in every view: white shaft, gold halo ring, pink crystal, small gold cross, and dark violet curse wisps. Adult proportions, beret, pink capelet, long black hair and the eye-roll kept. Used as the final.
- Miyako pass 5, edit of pass 4. Prompt: prompts/miyako_p5_backstaff.txt. Output: attempts/miyako_pass5_backstaff.jpg. Spent on a misread: the back view already had one staff, and the second staff beside it belongs to the three-quarter figure. The sheet was essentially unchanged. Not used. This pass still counts.
- Mireille pass 4, full-sheet edit of final/mireille_turnaround.png. Prompt: prompts/mireille_p4_dancer.txt. Output: attempts/mireille_pass4_dancer.jpg. Dancer bodice with rose panels, flowing rose tail and side panels, fitted plum legs, sheathed rapier kept, no phantom blades. Side-view arm now angled forward and down. Used as the final.
- Vela pass 3, full-sheet edit of final/vela_turnaround.png. Prompt: prompts/vela_p3_turrets.txt. Output: attempts/vela_pass3_turrets.jpg. Added a hovering drone and a legged hip device, and a brighter chatty smile. Not used as the final.
- Vela pass 4, edit of pass 3. Prompt: prompts/vela_p4_turret_gravity.txt. Output: attempts/vela_pass4_turret_gravity.jpg. Hip device gained barrels and reads as a small turret. Gravity gadget was not clearly added. Not used as the final.
- Vela pass 5, edit of pass 4. Prompt: prompts/vela_p5_gravity.txt. Output: attempts/vela_pass5_gravity.jpg. Added a gravity sphere with a lime ring, but replaced the barrelled turret in the front, side and three-quarter views. Not used.
- Vela pass 6, edit of pass 4, with pass 5 as the gravity-sphere reference. Prompt: prompts/vela_p6_gravity_keep_turret.txt. Output: attempts/vela_pass6_gravity_keep_turret.jpg. Kept the barrelled turret in all four views and added the gravity sphere on the opposite hip in the front, side and three-quarter views. Used as the final.

### Final sheets

- final/miyako_turnaround.png (1280x720), from Miyako pass 4. final/g9_turnaround.png was kept.
- final/mireille_turnaround_v2.png (1280x720), from Mireille pass 4. final/mireille_turnaround.png was kept.
- final/noa_turnaround_v2.png (1280x720), from Noa pass 7. final/noa_turnaround.png was kept.
- final/vela_turnaround_v2.png (1280x720), from Vela pass 6. final/vela_turnaround.png was kept.

Assembly, not a generation pass: each chosen jpg was saved as PNG, the light grey background was shifted to [233, 233, 233], and the sheet was moved down so the lowest figure pixel sits on sole baseline 676. A few pale corner specks at the bottom-right of the Vela sheet were painted back to the background. Figures were not cut apart or rescaled.

### Leftover issues

- Miyako's staff stands beside her; her hands stay empty. The staff is one per view.
- Mireille's rose is now a clear second colour on the bodice panels and the flowing tail, but the sleeves and legs stay deep plum.
- Mireille's side-view arm is angled forward and down, no longer near-horizontal.
- Iris's twin rings are missing in the side view, as noted before. The rings are circular hoops rather than crescent boomerangs. Small silver fins on the upper back and calves read as thrusters, but they are small.
- Vela's gravity sphere is clear in the front, side and three-quarter views and is not visible in the back view. Her indigo is a saturated blue-indigo close to the previous sheet, not a flat #2F55D4 fill.
- Astra has the floating astrolabe disc and no physical lance. The lance is treated as an energy effect, and she was left as she is.
- Lian's known boot mismatch (block heels in the three-quarter view) is unchanged. She had no passes left, and the fighting-style read is fine.

# 2027-01-01: Placeholder faceless protagonist turnaround and hair colours

## Tools and date

- Date: 2027-01-01 (America/Detroit, ET).
- Grok Bot built-in cloud image generation, GenerateImage. All generations were 16:9, returned as 1280x720 JPEG files. The tool does not expose a seed.
- No local image models and none of REX MODE's PCs were used.
- Pillow on the agent box was used for cropping, masking, rough placement guides, canvas extension and PNG conversion. These edits are not counted as generation passes.
- No files from zurgace/placeholder-mmo were used. No third-party licensed assets were added.
- Nothing was committed or sent by this task.

## References

- Earlier hero turnaround, for rendering style and layout only: hero_turnaround.png
- Kaede turnaround, for the position and angle of the sheathed katana only: kaede_turnaround_v2.png

## Pass counts

| Sheet | Passes used | Cap | Final |
|---|---|---|---|
| Protagonist turnaround | 4 | 7 | final/protagonist_turnaround.png, from turnaround pass 4, with the palm close-up from turnaround pass 3 added on the right |
| Hair colours | 1 | 3 | final/protagonist_hair_colors.png, from hair pass 1 |
| Total | 5 | 10 | |

## Design changes added during the task

REX MODE added the following after the first two turnaround passes and the first hair-colour pass. These changes were applied from turnaround pass 3 onward:

- A plain, practical sheathed katana at the protagonist's left hip, worn at a diagonal like Kaede's.
- A mechanical salvage gauntlet on his left hand and forearm only: muted gunmetal segmented armour with a cyan-white hexagonal grille intake in the palm. His right hand remains an ordinary glove.
- A small inset close-up of the gauntlet palm, added to the final turnaround without an additional generation pass.
- The original belt pouch was removed in the selected revision.

The rest of the design is unchanged: an original, clearly adult man in his twenties, average build, generic medium-short hair, and eyes and eyebrows hidden by bangs and a soft shadow. The default hair colour is black. Hair colour is the only planned character-creation option. The hair-colour sheet shows head and bust only, so the katana and gauntlet are outside its framing.

## Pass log

- Turnaround pass 1: initial design; hair resembled a bowl cut and the facial shadow was faint.
- Turnaround pass 2: more generic hair and a clearer facial shadow.
- Hair colours pass 1: six colours: black, brown, blonde, silver-white, red and blue. Selected. A later manual recolouring test was discarded because of edge artifacts.
- Turnaround pass 3: added katana and gauntlet; gauntlet was missing or on the wrong arm in several views. Only its close-up inset was reused.
- Turnaround pass 4: corrected the equipment placement in all four views. Selected.

Prompts and reference lists are saved in prompts/.

## Remaining minor issues

- The gauntlet hands are slightly larger than the opposite gloved hand.
- In the back view, the katana's attachment to the belt is not clearly visible.
- In the hair-colour sheet, a few individual hair strands differ slightly between portraits.

## Personality outfit pass, seven boss girls, 2027-01-01

New round after REX MODE allowed some skin (midriff, bare shoulders, shorts, tasteful cleavage) on clearly adult characters. Hard limits kept: no nudity, nothing explicit, no sheer fabric. Every generation was a cloud GenerateImage call (16:9, 1280x720 JPEG) using the current final sheet as the reference. Nothing ran on REX MODE's PCs. No files from zurgace/placeholder-mmo were used. Nothing was committed. Cap: 5 passes per girl.

### What was generated

- Rhea outfit pass 1, edit of final/rhea_turnaround_v3_pigtails.png. Prompt: prompts/rhea_outfit_p1.txt. Output: attempts/rhea_outfit_pass1.jpg. Charcoal gym crop top with the orange core emblem, bare midriff, bare arms and shoulders; armored pants, knee pads, boots, big gauntlets and orange pigtails kept. Used as the final.
- Noa outfit pass 1, edit of final/noa_turnaround_v2.png. Prompt: prompts/noa_outfit_p1.txt. Output: attempts/noa_outfit_pass1.jpg. Cropped forest-green western shirt tied above the navel, bare midriff, short green shorts, bare legs, red bandana; hat, bob, twin holstered revolvers, lasso and boots kept. Used as the final.
- Iris outfit pass 1, edit of final/iris_turnaround.png. Prompt: prompts/iris_outfit_p1.txt. Output: attempts/iris_outfit_pass1.jpg. Off-shoulder sky-blue crop top, bare shoulders and midriff, short sky-blue shorts. The floating weapons stayed closed oval rings. Not used.
- Iris outfit pass 2, edit of pass 1. Prompt: prompts/iris_outfit_p2_crescents.txt. Output: attempts/iris_outfit_pass2.jpg. Replaced the rings with crescent boomerangs, two per view, visible in the side view too. Outfit unchanged. Used as the final.
- Mireille outfit pass 1, edit of final/mireille_turnaround_v2.png. Prompt: prompts/mireille_outfit_p1.txt. Output: attempts/mireille_outfit_pass1.jpg. Off-shoulder plum and rose ballet bodice with bare shoulders and upper arms, rose tail, plum leggings, rapier kept. Back view nape hidden by her long hair. Used as the final.
- Mireille outfit pass 2, edit of pass 1. Prompt: prompts/mireille_outfit_p2_nape.txt. Output: attempts/mireille_outfit_pass2.jpg. Back view shows the bare nape, but the hair became a bun in the side, back and three-quarter views. Not used.
- Mireille outfit pass 3, edit of pass 1 with pass 2 as a nape guide. Prompt: prompts/mireille_outfit_p3_nape_swept.txt. Output: attempts/mireille_outfit_pass3.jpg. Back-view hair stayed down over the nape. Not used.
- Mireille outfit pass 4, edit of pass 1. Prompt: prompts/mireille_outfit_p4_high_ponytail.txt. Output: attempts/mireille_outfit_pass4.jpg. High ponytail in three views, loose hair in the front view, and the ponytail covers the nape in the back view. Not used.
- Mireille outfit pass 5, edit of pass 1. Prompt: prompts/mireille_outfit_p5_nape_split.txt. Output: attempts/mireille_outfit_pass5.jpg. Back-view hair still covers the nape. Not used.
- Astra outfit pass 1, edit of final/astra_turnaround_v3.png. Prompt: prompts/astra_outfit_p1.txt. Output: attempts/astra_outfit_pass1.jpg. Navy and gold gown-armor with a gold-framed keyhole cleavage window and a high side slit; astrolabe disc, hair and cold expression kept. Used as the final.
- Vela outfit pass 1, edit of final/vela_turnaround_v2.png. Prompt: prompts/vela_outfit_p1.txt. Output: attempts/vela_outfit_pass1.jpg. Cropped indigo lab jacket over a white crop top, bare midriff; apron removed; glasses, lantern, drone, hip turret and gravity sphere kept. Used as the final.
- Lian outfit pass 1, edit of ../turnarounds-2027-01-01/final/glaive_turnaround.png. Prompt: prompts/lian_outfit_p1.txt. Output: attempts/lian_outfit_pass1.jpg. Off-shoulder crimson bodice with bare shoulders under the pauldrons, side slit in the skirt panels; crimson and gold armor and the crescent glaive on her back kept. Used as the final.

### Final sheets

- final/rhea_outfit_v1.png, final/noa_outfit_v1.png, final/iris_outfit_v1.png, final/mireille_outfit_v1.png, final/astra_outfit_v1.png, final/vela_outfit_v1.png, final/lian_outfit_v1.png. All 1280x720 PNG. Earlier finals were kept.

Assembly, not a generation pass: each chosen jpg was saved as PNG, the background was shifted to [233, 233, 233], and the sheet was moved vertically so the lowest figure pixel sits on sole baseline 676. Figures were not cut apart or rescaled.

### Leftover issues

- Mireille: her bare shoulders and upper back show, but the nape of her neck is covered by her long hair in the back view. Four passes to expose it failed or changed her hair.
- Iris: her arms are bare, so more skin shows than an off-shoulder top alone. The back thruster fins are small.
- Vela: the lime-trimmed apron is gone, and the white crop top replaces the indigo bodysuit top. Her indigo stays a saturated blue-indigo, not a flat #2F55D4.
- Astra: no physical lance, as before; the lance is treated as an energy effect.
- Lian: the three-quarter boots now match the front heeled boots.

## 2027-01-01: Protagonist turnaround v2, astral left hand

- Date: 2027-01-01 (America/Detroit, ET).
- Grok Bot built-in cloud image generation, GenerateImage. Five passes, all 16:9, returned as 1280x720 JPEG files. No seed was exposed.
- No local image models and none of REX MODE's PCs were used.
- Pillow on the agent box was used for inspection crops, a rough back-attachment guide, canvas extension, compositing the close-up inset and PNG conversion. These edits are not counted as generation passes.
- No files from zurgace/placeholder-mmo were used. No third-party licensed assets were added.
- Nothing was committed or sent by this task.

### Final and references

- Final: final/protagonist_turnaround_v2.png (1504x720). The four views are from revision pass 5; the open and grasping astral-hand inset is from revision pass 2, assembled with attempts/assemble_v2.py.
- Previous final retained: final/protagonist_turnaround.png.
- Primary reference: final/protagonist_turnaround.png. Later passes also used attempts from this revision. Exact reference lists and prompts are in prompts/turnaround_v2_p1.txt through prompts/turnaround_v2_p5.txt.

### Design

- Replaced the left mechanical salvage gauntlet with a slim, translucent-looking cyan-white astral hand and forearm containing faint constellation and rune lines.
- The left sleeve ends just below the elbow at a charcoal tech cuff with two thin cyan rings.
- The back view shows the katana scabbard connected to the waist belt by brown leather straps.

### Pass log

| Revision pass | Result |
|---|---|
| 1 | Added the astral hand. Shortened the right sleeve to bare skin; back-view straps did not connect to the scabbard. |
| 2 | Restored the full right sleeve. Back-view straps remained disconnected, and the back and three-quarter views touched. Inset reused in the final. |
| 3 | Used a rough attachment guide. Added an extra strap on the wrong side of the back; views still touched. |
| 4 | Connected the back-view katana attachment to the belt. Back and three-quarter hands still overlapped. |
| 5 | Selected for the four views. Separated all four figures and retained the astral hand and visible back-view belt attachment. |

Total for this revision: 5 of 5 passes.

### Remaining minor issues

- In the side view, the leather holder covers the junction between the hilt and scabbard, making the upper katana slightly unclear.
- The back-view leather straps are visible, but the katana attachment differs somewhat in shape between views.
- The gap between the hands of the back and three-quarter views is small, although they no longer touch.

## AI disclosure entry: boss-girl plug-suit underlayer turnarounds, 2027-01-01

Plug-suit underlayer turnarounds for the nine boss girls (Rhea, Astra, Kaede, Noa, Iris, Vela, Mireille, Miyako, Lian). The suit is the full-body pilot-style layer shown after the protagonist's astral hand tears off a girl's gear. REX MODE referenced the Evangelion plug suit as the idea; every suit here is an original design, with no head clips, no Evangelion chest or wrist shapes and no Evangelion colour blocking. Elf owns the final boss designs, so these are placeholders. Nothing was committed to GitHub. No files from zurgace/placeholder-mmo were used. No jobs ran on REX MODE's PCs.

## Tools

- Grok Bot built-in cloud image generation (GenerateImage). Every generation was a cloud call. The tool does not expose a seed. 16:9 outputs are 1280x720 JPEG.
- Local processing on the box used Python with Pillow and NumPy only: JPEG-to-PNG conversion and one selective colour adjustment on Vela (below). These steps are not generation passes.

## Reference images

Each pass-1 sheet used that girl's final turnaround as the reference for face, hair and palette:

- Rhea: rhea_turnaround_v3_pigtails.png
- Astra: astra_turnaround_v3.png
- Kaede: kaede_turnaround_v2.png
- Noa: noa_turnaround_v2.png
- Iris: iris_turnaround.png
- Vela: vela_turnaround_v2.png
- Mireille: mireille_turnaround_v2.png
- Miyako: miyako_turnaround.png
- Lian: glaive_turnaround.png

Later passes edited that girl's own previous pass. Rhea pass 2 also used her final turnaround, Kaede pass 2 also used her final turnaround, and Miyako pass 3 also used Kaede pass 2 as a glove guide.

## Passes

A pass is one GenerateImage call for that girl. The cap is 4 per girl. 15 calls in total.

| Girl | Passes | Cap | Final |
|---|---|---|---|
| Rhea | 2 | 4 | Pass 2 |
| Astra | 1 | 4 | Pass 1 |
| Kaede | 3 | 4 | Pass 3 |
| Noa | 1 | 4 | Pass 1 |
| Iris | 1 | 4 | Pass 1 |
| Vela | 1 | 4 | Pass 1, with a local indigo brightening |
| Mireille | 2 | 4 | Pass 2 |
| Miyako | 3 | 4 | Pass 3 |
| Lian | 1 | 4 | Pass 1 |

- Rhea pass 1 (attempts/rhea_p1.jpg) kept her heavy gauntlets, shin armor and a backpack unit, so it read as outer armor rather than an underlayer. Pass 2 (attempts/rhea_p2.jpg) made it a slim suit with modest forearm guards and no backpack. Used.
- Mireille pass 1 (attempts/mireille_p1.jpg) had bare hands. Pass 2 (attempts/mireille_p2.jpg) added plum gloves. Used.
- Miyako pass 1 (attempts/miyako_p1.jpg) and pass 2 (attempts/miyako_p2.jpg) both had bare hands. Pass 3 (attempts/miyako_p3.jpg) added soft pink gloves. Used.
- Kaede pass 1 (attempts/kaede_p1.jpg) was mostly white with stacked light-blue shoulder plates, which leaned toward an Evangelion-like look. Pass 2 (attempts/kaede_p2.jpg) added deep indigo side panels, but the stacked shoulder plates stayed. Pass 3 (attempts/kaede_p3.jpg) replaced them with single smooth deep indigo shoulder caps. Used.
- Astra, Noa, Iris, Vela and Lian were accepted from pass 1.

## Local colour adjustment (Vela)

Vela's pass-1 suit indigo measured about #213085 on the thigh, darker than her reference suit (about #2D49DB) and the locked #2F55D4. A selective HSV adjustment brightened only mid-value, saturated blue pixels (hue 215-250, saturation above 0.45, value above 0.36), using value gamma 0.36 and saturation x1.08. The thigh now measures about #2A5AB1 and the torso about #3550D0. Her dark hair, the lime lines, skin and background were left alone. Output saved as attempts/vela_p1_recolor.png. No painting was done.

## Final sheets

All are 1280x720 PNG, front, left-facing side, back and three-quarter views in A-pose, plain light grey background, no text.

- final/rhea_plugsuit.png
- final/astra_plugsuit.png
- final/kaede_plugsuit.png
- final/noa_plugsuit.png
- final/iris_plugsuit.png
- final/vela_plugsuit.png
- final/mireille_plugsuit.png
- final/miyako_plugsuit.png
- final/lian_plugsuit.png

## Prompts

The prompt text for every pass is in prompts/: <name>_p1.txt for all nine, rhea_p2.txt, mireille_p2.txt, miyako_p2.txt, kaede_p2.txt, miyako_p3.txt and kaede_p3.txt.

## 2027-01-01: Protagonist turnaround v3, katana placement and cleanup

- Date: 2027-01-01 (America/Detroit, ET).
- Grok Bot built-in cloud image generation, GenerateImage. Four additional passes, all 16:9, returned as 1280x720 JPEG files. No seed was exposed.
- No local image models and none of REX MODE's PCs were used.
- Pillow on the agent box was used for inspection crops, rough placement guides, canvas extension, moving the three-quarter figure to increase spacing, reusing the approved close-up inset and PNG conversion. These edits are not counted as generation passes.
- No files from zurgace/placeholder-mmo were used. No third-party licensed assets were added.
- Nothing was committed or sent by this task.

### Final and references

- Final: final/protagonist_turnaround_v3.png (1504x720), from v3 pass 4. The three-quarter figure was moved 70 pixels to the right, and the original open and grasping close-up inset was copied from v2, using attempts/assemble_v3.py.
- Previous approved final retained: final/protagonist_turnaround_v2.png.
- Primary reference for every pass: final/protagonist_turnaround_v2.png. Passes 2 and 4 also used earlier v3 attempts. Prompts and exact references: prompts/turnaround_v3_p1.txt through prompts/turnaround_v3_p4.txt.

### Pass log

| v3 pass | Result |
|---|---|
| 1 | Katana on his left hip in all four views; removed most leather holders. Katana was not clearly tucked through the belt, the astral hand remained beside it, and the back and three-quarter views were too close. |
| 2 | Improved spacing and retained the katana on his left hip. Hand position and belt overlap remained largely unchanged. |
| 3 | Raised the astral hand beside the hilt in the front, back and three-quarter views. Side view retained the old hand position and regained a leather strap. |
| 4 | Selected. Katana on his left hip in all four views; removed the side-view leather strap; hands near the hilt without overlapping in the front, back and three-quarter views. |

Total for this revision: 4 of 4 passes.

### Remaining issues

- The scabbard is not clearly shown passing behind the waist belt; in several views the round guard sits directly over the belt.
- In the side view, the astral forearm still crosses and partly hides the junction between the hilt and scabbard, and that hand remains below the hilt.
- The katana's angle and apparent length still vary slightly between views.
- In the front, back and three-quarter views, the left elbow is bent so the hand can hover beside the hilt, which departs from a straight A-pose.

# AI disclosure entry: Protagonist placeholder 3D model (2027-01-01)

Placeholder faceless protagonist for the Asmongold AI Game Jam 2027 entry (Unity 6000.7.1f1 URP). Not committed to the repo.

## Tools and date
- Date: 2027-01-01 (America/Detroit, ET).
- Tripo (cloud, via the Tripo MCP connector):
  - tripo_multiview_to_model: HD v3.5-20261108, front + left + back views, texture on, PBR on, standard (2K) texture
  - tripo_smart_low_poly_model: P-v3.0-20260909, triangles, face_limit 20000, bake on
  - tripo_rig_model: biped, spec unity
  - tripo_retarget_model: preset:biped:standing_relax (idle test)
  - tripo_export_model: GLB and FBX
- Blender 4.3.2 and Python/Pillow on the agent box: splitting the sheet, separating the katana, moving the cuff, repainting the forearm, assigning the astral material, scaling, rendering previews. gltf-transform (Node) only to inspect GLBs.
- No Meshy generation. Nothing ran on REX MODE's PCs. Nothing committed or sent.

## Source
- Generated from protagonist_turnaround_v2.png (repo copy on claude-mode matches the local copy, sha256 16f468b1...).
- Fidelity checked against protagonist_turnaround_v3.png (local, ), which arrived after generation. Not regenerated.
- Crops: source/protagonist_front.png, protagonist_left.png, protagonist_back.png, protagonist_three_quarter.png (1024x1024).

## Task ids
- Multiview: task 01a2d1e8-24aa-7d53-96a4-4158d2c5e673, model 01a2d1e9-0eec-77ad-9a21-c38be77c634b
- Smart low poly: task 01a2d1eb-33c7-78b7-922c-fd3ee3063fcf, model 01a2d1eb-dc0b-76f8-a8b9-8ca637a467d1
- Rig: task 01a2d1ec-cc82-7b9b-888f-f4b13cb6d757, model 01a2d1ee-1186-7b76-a88a-437cbf4dd9d8
- Retarget idle: task 01a2d1ee-53a2-7242-805d-f16a12b94c34

## Credits
- The Tripo connector exposes no balance or per-task cost. Published Tripo Studio reference prices: HD Model H3.5 30, smart retopology (triangle) 35, rigging 20 per model. Retarget price is not listed there.
- Meshy balance: 26 before and after (unused).

## Cleanup done in Blender
- Katana separated into its own mesh object "Katana" (it was already disconnected shells; nothing fused). Weighted 100% to Hips. 999 tris.
- Tech cuff (separate shell) moved along the forearm from below the elbow to the wrist, per GDD v0.6.0.
- Forearm between the old cuff position and the wrist repainted in the sleeve colour, keeping its shading, so the astral look starts at the wrist.
- Astral left hand and fingers given a separate material "AstralHand_Emissive": emission #00F0FF multiplied by the base colour so the constellation lines stay visible.
- Scaled to 1.75 m tall, feet at z=0.
- Removed Tripo's helper Icosphere.

## Output
- 18,615 triangles total (body 17,616 + katana 999), 11,391 vertices (FBX).
- Textures 2048x2048: base colour, normal, metallic-roughness.
- Rig: 67 bones, Unity-style names (Hips, Spine, Chest, UpperChest, Neck, Head, shoulders, arms, all finger bones, legs, feet, toes). Not yet opened in Unity.

# AI Disclosure Entry — Sector 1 Skybridge Modular 3D Kit

- **Date:** 2027-01-01
- **Deliverable:** Sector 1 Skybridge modular 3D kit v1. Unity meshes: `Assets/_Game/Environment/Sector1/Skybridge/Meshes/` (26 FBX pieces). Atlas textures: `Assets/_Game/Environment/Sector1/Skybridge/Textures/` (4 procedural 1024×512 PBR atlas textures). Blender source, previews, and documentation: `concept-art/world/2027-01-01/sector1-kit3d/` (`source/sector1_skybridge_kit.blend`, `source/build_sector1_kit.py`, `source/make_textures.py`, `previews/`, README, CONFLICTS, REFERENCE_TRICKS, tri_counts, manifest).
- **Tools Used:**
  - **Blender 5.3.1** (headless on Linux) for 3D mesh generation, UV/UV2 lightmap unwrapping, LOD/COL generation, FBX/GLB export, and Cycles preview rendering.
  - **Python 3 + Pillow** for procedural 2D atlas texture generation (`concept-art/world/2027-01-01/sector1-kit3d/source/make_textures.py`) and contact-sheet labelling.
  - **AI Assistant (Grok Bot / Jam World & Level Artist)** for authoring the deterministic Blender Python build scripts (`concept-art/world/2027-01-01/sector1-kit3d/source/build_sector1_kit.py`), procedural texture script (`concept-art/world/2027-01-01/sector1-kit3d/source/make_textures.py`), verification/render scripts, and technical documentation.
- **Generative 3D Tools Used:** **None** (no Meshy, no Tripo, no AI mesh generators).
- **External / Prior Assets Reused:** **None** (zero assets, textures, or layouts reused from `zurgace/placeholder-mmo`).
- **Internal Project References Consulted:**
  - GDD v0.6.0 (`claude-mode` @ `3d67d52`) and `docs/design/sector1-greybox-spec.md`
  - Sector 1 concept palette & skybox refs (`palette_card_v2.png`, `skybox_sector1_skybridge_v2.jpg`)
  - Coordinator reference mapping (the coordinator reference mapping) summarizing public gamedev tip threads (`@cryptowluha`, `@gognaa`, `@boilerplatedev`); original implementations written from scratch with no copied assets or prompts.

# AI disclosure entry: Protagonist hair material split (2027-01-01)

- **Date:** 2027-01-01
- **Deliverable:** `Assets/_Game/Characters/Protagonist/protagonist_rigged_hairslot.fbx`, `protagonist_rigged_idle_hairslot.fbx`, and `textures/protagonist_hair_tintbase_basecolor.png`. The hair is a separate `Hair_Tint` material with a light greyscale base. The rig stays 67 bones and the mesh stays 18,615 triangles.
- **Tools Used:** Blender, to split the existing hair into its own material slot and write the greyscale hair base colour from the existing Tripo textures.
- **Generative 3D Tools Used:** **None.** No new Tripo or Meshy generation. The source model is the existing Tripo protagonist already disclosed above.
- **What changed:** Hair faces were assigned to `Hair_Tint`. Skin, clothes, katana, and the astral hand keep their previous materials. The six hair swatches tint only `Hair_Tint`.

# AI Disclosure Entry — Sector 1 Skybridge Modular 3D Kit v2

- **Date:** 2027-01-01
- **Deliverable:** Sector 1 Skybridge modular 3D kit v2 detail pass (drop-in, same names/pivots). Unity meshes: `Assets/_Game/Environment/Sector1/Skybridge/Meshes/` (26 FBX pieces, same filenames as v1). Atlas textures: `Assets/_Game/Environment/Sector1/Skybridge/Textures/` (4 procedural 1024×768 PBR atlas textures with a new gold filigree row, plus regenerated `s1_kit_atlas_metallic_smoothness.png`). Blender source, previews, and documentation: `concept-art/world/2027-01-01/sector1-kit3d-v2/` (`source/sector1_skybridge_kit.blend`, `source/build_sector1_kit.py`, `source/make_textures.py`, `source/preview_scripts/`, `previews/`, README, CONFLICTS, REFERENCE_TRICKS, tri_counts, manifest). v1 kit docs remain in `concept-art/world/2027-01-01/sector1-kit3d/`.
- **Tools Used:**
  - **Blender 5.3.1** (headless on Linux) for 3D mesh generation, UV/UV2 lightmap unwrapping, LOD/COL generation, FBX/GLB export, and preview rendering (Cycles for v1, Eevee with a Shader-to-RGB toon ramp for v2).
  - **Python 3 + Pillow** for procedural 2D atlas texture generation (`concept-art/world/2027-01-01/sector1-kit3d-v2/source/make_textures.py`) and contact-sheet labelling.
  - **AI Assistant (Grok Bot / Jam World & Level Artist)** for authoring the deterministic Blender Python build scripts (`concept-art/world/2027-01-01/sector1-kit3d-v2/source/build_sector1_kit.py`), procedural texture script (`concept-art/world/2027-01-01/sector1-kit3d-v2/source/make_textures.py`), verification/render scripts, and technical documentation.
- **Generative 3D Tools Used:** **None** (no Meshy, no Tripo, no AI mesh generators).
- **External / Prior Assets Reused:** **None** (zero assets, textures, or layouts reused from `zurgace/placeholder-mmo`).
- **Internal Project References Consulted:**
  - GDD v0.6.0 (`claude-mode` @ `3d67d52`); v2 labels checked against GDD v0.6.1 (`b386d39`) and `docs/design/sector1-greybox-spec.md`
  - Sector 1 concept palette & skybox refs (`palette_card_v2.png`, `skybox_sector1_skybridge_v2.jpg`)
  - Coordinator reference mapping (the coordinator reference mapping) summarizing public gamedev tip threads (`@cryptowluha`, `@gognaa`, `@boilerplatedev`); original implementations written from scratch with no copied assets or prompts.

- **v2 note:** v2 was generated procedurally on the shared Linux box only, from the v1 scripts. No generative 3D tools, no external assets, no work on REX MODE's PCs. The Unity drop-in keeps the existing `.meta` GUIDs and URP material remaps.

- **Pad trim polish (2027-01-01):** An AI assistant (Grok Bot, Jam World & Level Artist) wrote the Blender script changes, verification and preview render for adding existing kit trim to the ramp pad and checkpoint pad. Blender 5.3.1 and Python 3 + Pillow ran on the agent Linux box only. No generative image or 3D tools and no external assets were used.

# AI disclosure: Tripo paid-plan rights and Windows playtest pipeline (2027-01-01)

- Tripo AI (paid plan) was used to generate the protagonist 3D model; under Tripo's terms, rights in paid content belong to the user.
- The Windows build pipeline (`.github/workflows/build-windows.yml`) and installer scripts (`installer/setup.iss`, portable play helper) were written with AI assistance (Grok Bot / Grok Build cloud agent).

# AI Disclosure Entry — Sector 2 Foundry Modular 3D Kit

- **Date:** 2027-01-01
- **Deliverable:** Unity meshes `Assets/_Game/Environment/Sector2/Foundry/Meshes/` (50 FBX pieces) and atlas textures `Assets/_Game/Environment/Sector2/Foundry/Textures/`. Blender source, previews, and documentation: `concept-art/world/2027-01-01/sector2-kit3d/`.
- **Tools used:**
  - **Blender 5.3.1** (headless, on the agent Linux box only) for procedural mesh generation, UV and UV2 lightmap unwrapping, LOD/COL generation, FBX/GLB export and Cycles preview renders.
  - **Python 3 + Pillow** for the procedural atlas textures, preview labels and the lineup sheet.
  - **AI assistant (Grok Bot, Jam World & Level Artist)** wrote the Blender Python build, texture, verification and preview scripts and the documentation.
- **Generative 3D tools:** none. No Meshy, no Tripo, no AI mesh generation.
- **Image models:** none used for this kit. No Anima or Klein renders.
- **External or licensed assets:** none.
- **Prior assets reused:** none. Nothing from `zurgace/placeholder-mmo`. Sector 1 kit conventions were followed, but its geometry and textures were not copied.
- **References consulted:** GDD v0.6.3, `docs/design/sector2-greybox-spec.md`, `docs/design/boss-sector2-iris.md`, Sector 1 kit README, and Sector 2 concept art for palette only.

## Dash calculation fix (2027-01-01)
- An AI assistant (Grok Bot, Jam World & Level Artist) corrected the numeric dash simulation in `source/gap_check.py`, `gap_check.json` and `NOTES.md` using Python 3 on the agent Linux box.

# AI_DISCLOSURE entry — Hero props (Tripo), 2027-01-01

| Date | Asset(s) | Tool | Plan / licence | Model / version | Inputs | Output use |
|---|---|---|---|---|---|---|
| 2027-01-01 | `hp_printer_core` | Tripo AI (Tripo Studio via the `user-tripo` connector), text-to-3D | REX MODE's paid Tripo plan (rights in generated content belong to him) | HD `v3.1-20260211`, face_limit 5000, texture off | Text prompt (below) | Raw mesh, cleaned in Blender |
| 2027-01-01 | `hp_boss_gate_seal` | Tripo AI, text-to-3D | paid plan | HD `v3.1-20260211`, face_limit 5000, texture off | Text prompt (below) | same |
| 2027-01-01 | `hp_s2_foundry_crucible_gantry` | Tripo AI, text-to-3D | paid plan | HD `v3.1-20260211`, face_limit 5000, texture off | Text prompt (below) | same |
| 2027-01-01 | `hp_s2_foundry_stack_chunk` | Tripo AI, text-to-3D | paid plan | HD `v3.1-20260211`, face_limit 5000, texture off | Text prompt (below) | same |
| 2027-01-01 | all four | Blender 5.3.1 cleanup, export and preview scripts | n/a | n/a | raw Tripo GLBs, kit atlases | Scripts written by an AI assistant (Grok Bot) |

Meshy: **not used**.

## Tripo calls
- 4 × `tripo_text_to_model` (one attempt per prop, no retries), submitted 2027-01-01 12:42 PM ET. Task ids:
  - printer: `01a2d258-58cf-7ad9-b7fc-b8caad82715b` → model `01a2d259-b6a4-793f-9ce6-5f598d26985f`
  - gate: `01a2d258-5fac-70ee-92bd-6145d0106ad2` → model `01a2d259-662e-7f1d-b8b2-0de30a6e825a`
  - crucible: `01a2d258-65df-7a49-b464-18bc54a8a22c` → model `01a2d259-885b-7371-9901-e69387b59a8a`
  - stack: `01a2d258-7135-7328-9555-d445fe5433a4` → model `01a2d259-7d42-78ec-8aa7-c193384535e1`
- 4 × `tripo_export_model` (GLB download of each pick).
- Status reads (`tripo_get_model_task`, `tripo_get_model_asset`, `tripo_get_model_export`) only.
- Credits: the Tripo connector responses did not show a credit charge or balance. By Tripo's published API table, HD text-to-3D without texture is the cheapest option (listed as 10 credits for H2/H3), so about 40 credits for 4 generations is the reference estimate, not a confirmed charge.

## Prompts (verbatim)
Negative prompt for all four: `red, text, letters, logo, brand, people, characters, background scenery, ground plane`

1. printer: `Single isolated game prop, stylized cel-shaded anime sci-fi 3D printer core: a compact gantry with two vertical brushed steel posts and a top crossbeam, a detailed print head hanging in the middle of the beam with a nozzle, and a round raised print bed below with a glowing cyan ring. A small angled control console at the front with a glowing purple screen panel. Brushed steel, black hexagonal heat tiles, thin gold trim. Clean hard-surface shapes, plain background.`
2. gate: `Single isolated game prop, stylized cel-shaded anime sci-fi boss gate energy seal: a flat circular ornate ring, brushed steel outer frame, black hexagonal heat tile band, intricate gold filigree ring, and a glowing purple energy core disc in the centre with a hexagonal lattice. Front facing, symmetrical, clean hard-surface shapes, plain background.`
3. crucible: `Single isolated game prop, stylized cel-shaded anime industrial foundry: a heavy charcoal steel pouring ladle crucible with a spout, filled with glowing furnace-orange molten metal, hung by a steel yoke and hook from a short overhead gantry beam on two legs. Gold trim bands, black hexagonal heat tiles, rivets. Clean hard-surface shapes, plain background.`
4. stack: `Single isolated game prop, stylized cel-shaded anime industrial foundry furnace stack hero chunk: a tall tapered charcoal steel smelter tower with a wide arched furnace mouth glowing furnace orange at the base, gold trim bands, black hexagonal heat tile panels, side pipes and a short chimney top. Clean hard-surface shapes, plain background.`

No image inputs were uploaded. The concept images (05_printer_hub.jpg, boss_gate_sector1_v2.jpg, Sector 2 v2 images) were used only as human/AI visual reference for the prompts and palette.

Unity paths: `Assets/_Game/Environment/HeroProps/` and `concept-art/world/2027-01-01/hero-props/`.

## Added 2027-01-01: SFX set 17 for Mireille and Noa extras

11 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set17/: Mireille shoe taps, en garde chime, riposte ring, echo shatter and volley release, and Noa fan-the-hammer burst, pistol whips, returned-shot hit and lasso retract. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 17 README; no music was made. Source specs: boss-slot1-mireille.md and boss-slot2-noa.md and docs/GDD.md at claude-mode commit 94900597. The same pass put the spec audio ID noa_bullet_deflect in the set 16 ricochet rows of unity-audio-integration.md.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set17.py, 11 procedural set 17 SFX, the set README, and unity-audio-integration.md mappings for sets 17-19 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 18 for Rhea gaps

8 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set18/: Rhea super armor on, piston extend, retract and strain, jazzy hit accents, and phase core vent v2 with loose swung accents, which supersedes set 8 sfx_boss_brawler_phase_core_vent_01. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 18 README; no music was made. Source specs: boss-sector2-rhea.md and docs/GDD.md at claude-mode commit 94900597. The same pass put the spec audio ID noa_bullet_deflect in the set 16 ricochet rows of unity-audio-integration.md.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set18.py, 8 procedural set 18 SFX, the set README, and unity-audio-integration.md mappings for sets 17-19 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 19 for Astra astrolabe disc

4 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set19/: Astra astrolabe disc hum loop, orbital whir loop, intro spin and defeat settle. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. Earlier SFX are reused as listed in the set 19 README; no music was made. Source specs: boss-sector3-astra.md and docs/GDD.md at claude-mode commit 94900597. The same pass put the spec audio ID noa_bullet_deflect in the set 16 ricochet rows of unity-audio-integration.md.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set19.py, 4 procedural set 19 SFX, the set README, and unity-audio-integration.md mappings for sets 17-19 | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 20 for stop-time, echo shimmer and hammer click

4 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set20/: Rhea stop-time hold loop and release tick, Mireille echo shimmer and Noa hammer click. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. No music was made. Source specs: docs/GDD.md v0.6.7 and docs/design/boss-sector2-rhea.md, boss-slot1-mireille.md and boss-slot2-noa.md at claude-mode commit 9e8d0c9. The same pass checked sets 1-20 against that commit and wrote audio-docs/conformance-v0.6.7.md; no earlier audio was regenerated.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set20.py, 4 procedural set 20 SFX, the set README, and unity-audio-integration.md mapping for set 20 and v0.6.7 conformance corrections | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 21 for conformance fixes and cinematic cues

30 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set21/: two 0.80 s Lian low-sweep scrapes, fourteen Rhea Phase 2 delayed ram and vent windups, two Noa kicks, Noa gun-rig tear, Rhea irregular overdrive loop v02, and ten cinematic cues. The Lian v2 scrapes replace set 4 low_sweep_scrape_01-02, and overdrive v02 supersedes set 8 sfx_boss_brawler_overdrive_loop; earlier files are retained. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. No music was made. Source specs: docs/GDD.md v0.6.7 and docs/design/ on claude-mode commit 9e8d0c9, plus the designer-confirmed audio decisions.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set21.py, 30 procedural set 21 SFX, the set README, set 21 mapping and designer-confirmed mix rules in unity-audio-integration.md, and updates to conformance-v0.6.7.md | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## Added 2027-01-01: SFX set 22 for projectile reflections and the Heptarch Engine

60 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-set22/: 11 projectile reflection sounds, an optional projectile-destruction layer, and 48 Heptarch Engine sounds, including attacks, active laser, core hits, phase transitions, shutdown and loops. noa_bullet_deflect_v2_01 supersedes set 16 noa_bullet_ricochet_01-02; earlier files are retained. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. No music was made. Source specs: docs/GDD.md v0.6.7 and docs/design/, especially boss-final-heptarch.md and heptarch-build-order.md, on claude-mode commit 028e9db.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set22.py, 60 procedural set 22 SFX, the set README, set 22 mapping in unity-audio-integration.md, and updates to conformance-v0.6.7.md | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |


## Added 2027-01-01: SFX set 23 for Miyako and Sector 4

21 original procedural placeholder sounds in Assets/_Game/Audio/sfx/2027-01-01-set23/: Miyako staff, curse bolt, curse stack, heal, lethal-curse warning, curse death and ward lantern sounds, plus the Lantern Ward ambience loop. No third-party samples or recordings, no real or synthesized voices, and no Suno or other AI music tools were used. The two music entries and four banter voice entries in the handoff were not generated. Source: docs/design/sector4-handoff.md and docs/design/sector4-miyako-stretch-spec.md on claude-mode; generated from 6466d10 and rechecked against e0fef87 (GDD v0.7.0). Imported unwired; curse events wait on REX MODE's sign-off.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_set23.py, 21 procedural set 23 SFX, the set README, and the set 23 mapping in unity-audio-integration.md | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

# AI disclosure entry: Hero parkour animations (2027-01-01)

Placeholder hero parkour clips for the Asmongold AI Game Jam 2027 entry. Committed in 71f01fe.

## Tools and date
- Date: 2027-01-01 (America/Detroit, ET).
- Ajian Motion BVH data, commit f2fcfedcf6abe4a17a82ee0635134a606dac328e, MIT License. Sources: move/naturalRun.bvh (wall run), jump/Spring.bvh (wall jump), jump/DownHigh.bvh (cliff dive), jump/ShortLeft.bvh (self-catch). The Ajian generator was not used. The Ajian demo character was not downloaded.
- Blender 4.3.2 on the agent box: retarget onto protagonist_rigged.fbx, pose edits, IK, root cleanup, FBX export, previews, and motion-path plots. No heavy jobs ran on REX MODE's PCs.
- Cloud image-generation tool: used earlier on 2027-01-01 for the hero key-pose approval images, with the protagonist preview renders as references. Those images are not part of this staged clip set. The tool did not report credit usage.
- No Tripo or Meshy credits were used for these animation clips.

## Edits
The retargeted Ajian motions are ground locomotion or drops. Blender edits turned them into the game poses: wall-run roll and wall-foot plants, wall-jump push-off and falling exit, cliff-dive tuck and left-hand-leading dive, and self-catch from the dive into a landing. No mirroring was applied, so the cyan astral left hand and the left-hip katana stay on the left.

## Credits
Ajian motion data is MIT; retain the notice in docs/anim-refs/CREDITS.md. Cloud image-tool credits were not reported.

# AI disclosure entry: P0 hero animation batch 1 (2027-01-01)

Ten placeholder hero clips in Assets/_Game/Characters/Protagonist/Animations/: hero_idle_combat, hero_walk, hero_run, hero_jump, hero_fall, hero_land, and hero_dash_f/b/l/r. Sources and licenses are in docs/animation/SOURCES_AND_LICENSES.md.

## Sources
- hero-animation-mockup HeroRobot.fbx, commit 80ed908: project-made placeholder animation, already logged above. Used for idle, walk, run and the four dashes. No third-party motion.
- Quaternius Universal Animation Library, AnimationLibrary_Godot_Standard.glb, CC0 1.0. Used for hero_jump (Jump_Start_Rig), hero_fall (Jump_Loop_Rig) and hero_land (Jump_Land_Rig). Credit "Quaternius" is optional under CC0.
- Ajian Motion was not used in this batch.
- Blender 4.3.2 retimed and exported the clips. No Tripo or Meshy credits were used.

# AI disclosure entry: Miyako Sector 4 placeholder, 2027-01-01

**PLACEHOLDER.** Elf owns the final art. These images are placeholder concept art for Miyako, the optional Sector 4 boss (Unity URP). The committed placeholder files are listed at the end of this entry. No files from zurgace/placeholder-mmo were used. No jobs ran on REX MODE's PCs. No Tripo or Meshy tools were called.

## Tools

- Grok Bot built-in cloud image generation (GenerateImage): 3 cloud passes. The tool does not expose a seed or a more specific model name.
- Grok Bot (Jam Character Artist): reviewed the images and wrote this entry.
- Local processing on the box: Python with Pillow and NumPy, only for converting JPEG outputs to PNG, inspecting crops and checking dimensions. No repainting.

## Reference images

- concept-art/placeholders/2027-01-01/turnarounds/miyako_turnaround.png (earlier pick)
- the Miyako plug suit pick (concept-art/placeholders/2027-01-01)
- Saved attempts were reused as references for later passes, as recorded in each prompt file.
- No external licensed assets were added.

## Design sources

- zurgace/aigamejamarpg, branch claude-mode, docs/design/sector4-miyako-stretch-spec.md (identical content).
- Design doc docs/GDD.md on claude-mode.

## Passes

- Turnaround pass 1 (attempts/turnaround_p1.jpg, 16:9): used for the final turnaround. Added matte jade accents and warm ivory, a jade-and-gold lantern cage with a gold clasp, a visible plug-suit underlayer and violet curse sigils.
- Turnaround pass 2 (attempts/turnaround_p2.jpg, 16:9): rejected. The lantern cage and the lower staff shafts disappeared.
- 3D reference pass 1 (attempts/3dref_p1.jpg, 3:4): used. Single front view, staff omitted.

## Final files

- final/miyako_s4_turnaround.png: 1280x720 PNG.
- final/miyako_s4_3dref.png: 864x1152 PNG.

## Prompts

prompts/turnaround_p1.txt, prompts/turnaround_p2.txt, prompts/3dref_p1.txt.

## Alternate open-outfit turnaround

**PLACEHOLDER.** Elf owns the final art.
- Added one cloud GenerateImage pass: turnaround pass 3 (attempts/turnaround_p3_alt_open.jpg, 16:9), using final/miyako_s4_turnaround.png as the only reference. Accepted and saved as final/miyako_s4_turnaround_alt_open.png (1280x720 PNG). The original final/miyako_s4_turnaround.png was kept unchanged.
- Changes: off-shoulder pink capelet with bare shoulders, cropped corset-bodice with exposed midriff, short skirt, thigh-high boots, a haughtier expression, and the same lantern staff held in her right hand.
- Prompt: prompts/turnaround_p3_alt_open.txt.
- Local processing: Python with Pillow, JPEG-to-PNG conversion and inspection crops only.
- Total for this folder: 4 cloud GenerateImage passes (3 turnaround, 1 3D reference). No Tripo or Meshy tools were called. The committed placeholder files are listed at the end of this entry.

Committed placeholder files: concept-art/placeholders/2027-01-01/turnarounds/miyako/miyako_s4_turnaround.png and miyako_s4_3dref.png. REX MODE's pick. Elf owns the final art.

# AI Disclosure Entry — Sector 3 Crown Spire Modular 3D Kit

- **Date:** 2027-01-01
- **Deliverable:** `sector3/kit3d/` (50 modular 3D pieces, procedural 1024×512 PBR atlas, Blender source, FBX/GLB exports, headless previews, documentation)
- **Tools used:**
  - **Blender 5.3.1** (headless, on the agent Linux box only) for procedural mesh generation, UV and UV2 lightmap unwrapping, LOD/COL generation, FBX/GLB export and Cycles preview renders.
  - **Python 3 + Pillow** for the procedural atlas textures, preview labels and the lineup sheet.
  - **AI assistant (Grok Bot, Jam World & Level Artist)** wrote the Blender Python build, texture, verification and preview scripts and the documentation.
- **Tripo:** not used. Zero Tripo calls; no credits spent.
- **Other generative 3D tools:** none. No Meshy or other AI mesh generation.
- **Image models:** none used for this kit. No Anima or Klein renders were generated for it.
- **External or licensed assets:** none.
- **Prior assets reused:** none. Nothing from `zurgace/placeholder-mmo`. Sector 1 and Sector 2 kit conventions (naming, pivots, atlas layout, export pipeline) were followed; this kit was generated procedurally.
- **References consulted:** `docs/design/sector3-greybox-spec.md` (claude-mode commit `132d539bc1f83eedb5a12a66ced1a05a4191097e`, blob `d8654467ff5fba5204bc868e732ed19a124c6bbc`), `docs/GDD.md` v0.6.5, `docs/design/boss-sector3-astra.md`, the earlier Sector 3 blockout and Sector 3 concept art for context.
- **Committed:** `76a0ba9` imported the kit FBX, atlas and docs. `acb34ec` wired the kit into Sector 3.

## Telegraph-safe material pass (2027-01-01)
- An AI assistant (Grok Bot, Jam World & Level Artist) wrote the Blender scripts and Python texture changes for this material pass, including the comparison-render script `source/render_material_comparison_s3.py`, and updated the documentation.
- Blender 5.3.1 (headless) updated the packed textures and materials and rendered the comparison images; Python 3 and Pillow generated the procedural textures and composed the comparisons. All work ran on the agent Linux box.
- Visual reference: the Sector 4 kit's procedural palette. No external or licensed assets, image models, Tripo or Meshy were used for this pass.

# AI disclosure entry: Lian outfit and plug-suit placeholder pair (2027-01-01)

Placeholder 3D pair for Lian (Sector 1 Boss #1). Elf (TheNoseKnows) owns the final boss art, so these models are placeholders. Committed in `f3568bc`, with material remaps in `9f1641c`. Elf owns the final art.

## Tools and date
- Date: 2027-01-01 (America/Detroit, ET).
- Tripo (cloud, via the Tripo MCP connector): multiview-to-model, remesh, rig (Unity-style humanoid), retarget idle, export.
- Blender 4.3.2 and Python/Pillow on the agent box: glaive separation and shaft bridge, plug-suit arm alignment, weight transfer onto the shared rig, Hair_Tint slots, joint subdivision, scale to 1.75 m, idle test, FBX/GLB export, previews.
- gltf-transform was used earlier to decode Tripo GLBs that use EXT_meshopt_compression, which Blender 4.3 cannot import.
- No Meshy generation. Nothing ran on REX MODE's PCs. Committed placeholder models and textures. Previews were not committed.

## Source
- Outfit and plug-suit turnaround crops (local crops) (outfit_front/left/back/three_quarter.png, plug_front/left/back/three_quarter.png), from lian_outfit_v1.png and lian_plugsuit.png.

## Tripo jobs used
Times are UTC from the Tripo task list (ET = UTC-5).

| Time (UTC) | Type | Task id | Result id | Notes |
|---|---|---|---|---|
| 16:48:33 | multiview_to_model | 01a2d227-2dee-70ce-8f87-dd6db05de74e | model 01a2d228-1830-73c7-898a-d3b4ce631bdc | outfit, v3.5-20261108 |
| 16:48:38 | multiview_to_model | 01a2d227-35bc-7b0b-bd69-a483b8d5bb05 | model 01a2d228-1bfd-7f34-84af-908f6842756d | plug suit, v3.5-20261108 |
| 16:50:31 | remesh_model | 01a2d228-fbf3-7507-86b0-bec1ae614516 | model 01a2d229-9ba1-788a-b9b9-4150079db7eb | P-v3.0-20260909 |
| 16:50:32 | remesh_model | 01a2d229-018f-7efa-a819-ffa143e02178 | model 01a2d229-cc42-7798-806a-bc0c2a67a482 | P-v3.0-20260909 |
| 16:51:56 | rig_model | 01a2d22a-48be-7426-b5a8-f19ebf6fb800 | model 01a2d22a-7922-706b-9bea-18fa924ca33d | v3.0-20260909, outfit rig |
| 16:51:57 | export_model | 01a2d22a-4eb3-7f2a-8773-66d1aa8e1f11 | | plug low-poly export |
| 16:53:05 | retarget_model | 01a2d22b-58ff-7548-80ba-06c51b845e5c | | idle standing_relax |
| 16:53:07 | export_model | 01a2d22b-5e83-70c2-9606-ceb0cc353b01 | | outfit rigged export |
| 16:53:27 | export_model | 01a2d22b-ad8d-7d6a-94a0-ef42edc7eeb6 | | idle clip export |

No new Tripo jobs were started while finishing this delivery.

## Credits
- The Tripo connector exposes no balance or per-task cost. Published Tripo Studio reference prices used for the protagonist entry: HD model 30, smart retopology 35, rigging 20. Remesh, retarget and export prices are not listed there.
- Meshy was not used.

## Blender work
- One shared 67-bone Unity-style humanoid rig, taken from the rigged outfit. Plug-suit weights transferred onto that armature.
- Crescent glaive kept as a separate mesh, weighted 100% to Hips. Missing shaft bridged.
- Hair moved to its own material slot. Delivered base colour is a light greyscale tint base. Original-colour hair textures are kept as references.
- Local subdivision around knees, elbows and hips for the deep-bend check. Outfit 25,389 tris, plug suit 24,184 tris, both under 30k.
- A later joint weight-smoothing pass was rejected because it dented the plug-suit inner elbow.
- Scaled to 1.75 m, feet at z=0.
- Skin influences limited to 4 per vertex for Unity.

## Output
- final/Lian_Outfit.fbx, final/Lian_Outfit.glb
- final/Lian_PlugSuit.fbx, final/Lian_PlugSuit.glb
- final/Lian_Both.fbx, final/Lian_Both.glb (both body meshes on the shared rig, for the tear-frame toggle)
- final/Lian_Outfit_idle.fbx, final/Lian_Outfit_idle.glb
- final/textures/ 2048x2048 maps

# AI Disclosure Entry — Sector 4 Lantern Ward Modular Kit (PLACEHOLDER)

- **Date:** 2027-01-01
- **Asset set:** Sector 4 Lantern Ward 3D modular kit (`sector4/kit3d/`, 39 `s4_*` placeholder pieces, 512×512 PBR atlas, lighting preset, greybox previews, and verification scripts).
- **AI tools used:**
  - **Grok Bot (AI assistant):** Authored the procedural Python scripts (`make_textures_s4.py`, `build_sector4_kit.py`, `verify_fbx_s4.py`, `gap_check_s4.py`, `render_previews_s4.py`, `annotate_previews_s4.py`) and documentation (`README.md`, `NOTES.md`, `tri_counts.md`, `s4_lighting_lantern_ward.json`).
- **Generative image / 3D AI tools used:** **None.** All meshes were built procedurally in Blender 5.3.1 (`bmesh`) and all 512×512 atlas textures were drawn procedurally with Pillow (`PIL.ImageDraw`).
- **Third-party / reused assets:** None. Nothing was reused from `zurgace/placeholder-mmo`. No real brands, logos, text, or real people appear in any asset.

# AI disclosure entry: Iris outfit and plug-suit placeholder pair (2027-01-01)

Placeholder 3D pair for Iris (Asmongold AI Game Jam 2027 entry, Unity 6000.7.1f1 URP). Elf (TheNoseKnows) owns final boss art, so these models are placeholders. Committed in `041cb41`. Elf owns the final art.

## Tools and date
- Date: 2027-01-01 (America/Detroit, ET).
- Tripo (cloud, via the Tripo MCP connector):
  - `tripo_multiview_to_model`: HD `v3.5-20261108`, front + left + back views, texture on, PBR on, standard (2K) texture
  - `tripo_smart_low_poly_model`: `P-v3.0-20260909`, triangles, `face_limit: 20000`, `do_bake: true`
  - `tripo_rig_model`: `biped`, `spec: unity` (67-bone Unity-style humanoid skeleton)
  - `tripo_retarget_model`: `preset:biped:standing_relax` (idle test)
  - `tripo_export_model`: GLB, 2K textures
- Blender 4.3.2 and Python/Pillow on the agent box: cropping turnaround sheets, separating `Boomerang_L` and `Boomerang_R` (hand-ready on `Left_Hand` / `Right_Hand`), aligning `Iris_PlugSuit` and transferring skin weights onto the shared rig, creating `Hair_Tint` slots (concept sky-blue hair baked in by default, plus extra neutral greyscale tint bases), cutting real circumferential joint edge loops with `bmesh.ops.bisect_plane`, scaling to 1.75 m, limiting skin weights to 4 influences per vertex, FBX/GLB export, and rendering previews.
- `@gltf-transform/cli` (Node) to decode `EXT_meshopt_compression` from Tripo GLBs for Blender 4.3 import.
- No Meshy generation. Nothing ran on REX MODE's PCs. Committed placeholder models and textures. Previews were not committed.

## Sources
- Repo `zurgace/aigamejamarpg`, branch `claude-mode`:
  - `concept-art/placeholders/2027-01-01/turnarounds/iris/iris_outfit_v1.png` (active outfit concept, off-shoulder crop top + shorts + twin floating crescent boomerangs)
  - `concept-art/placeholders/2027-01-01/plugsuits/iris_plugsuit.png` (full-coverage plug suit)
  - `concept-art/placeholders/2027-01-01/turnarounds/iris_turnaround.png` (earlier tunic concept, kept in `source/` for reference)

## Tripo jobs used
All jobs ran on 2027-01-01 (9 jobs total, matching Lian's budget).

| Stage | Task ID | Result / Export ID | Notes |
|---|---|---|---|
| multiview_to_model (outfit) | `01a2d2a1-384c-7cc6-8f4b-cd7da4965370` | model `01a2d2a2-26aa-721f-bdbb-92474366dde7` | HD v3.5-20261108, 2K PBR |
| multiview_to_model (plug suit) | `01a2d2a1-40ad-777a-bbf0-d19f9ad4400a` | model `01a2d2a2-0f69-7425-9b90-0a64b1a29094` | HD v3.5-20261108, 2K PBR |
| smart_low_poly_model (outfit) | `01a2d2a2-b6f4-7b67-b864-304cf41e5760` | model `01a2d2a3-35b2-7c51-affc-4e4584c941b9` | P-v3.0-20260909, 20k tris, bake |
| smart_low_poly_model (plug suit) | `01a2d2a2-ba3d-7ef7-be6d-a8e23099ad67` | model `01a2d2a3-4856-7df4-b462-a0522222dde2` | P-v3.0-20260909, 20k tris, bake |
| rig_model (outfit) | `01a2d2a3-bb4e-7402-93dc-bbed1dfe0a5a` | model `01a2d2a3-ea32-71eb-b813-78d5186cd29b` | biped, Unity 67-bone rig |
| export_model (plug suit) | `01a2d2a3-bf0a-73d1-8e0b-5a60770a5a00` | export `01a2d2a3-d30d-79a5-af59-2720cda65036` | GLB 2K |
| retarget_model (idle) | `01a2d2a4-3b26-7b6a-bbf8-6ce138351c25` | | `preset:biped:standing_relax` |
| export_model (outfit rigged) | `01a2d2a4-3eee-73bc-b669-9d35e8fa60ca` | export `01a2d2a4-572c-77a7-b046-1762124d7b08` | GLB 2K |
| export_model (outfit idle) | `01a2d2a4-75fd-78bf-862e-cab794d0be5f` | export `01a2d2a4-923d-76c1-8b64-41ad854cb523` | GLB 2K with idle clip |

## Credits
- The Tripo connector does not expose a live credit balance or per-task charge. Published Tripo Studio reference prices: HD model 30 (×2), smart low-poly 35 (×2), rigging 20 (×1); retarget/export not listed there.
- Meshy was not used.

## Blender work
- Shared 67-bone Unity humanoid rig from the rigged outfit; `Iris_PlugSuit` aligned and weight-transferred (`DATA_TRANSFER`, 0 zero-weight vertices).
- Twin crescent boomerangs separated into `Boomerang_L` (254 tris) and `Boomerang_R` (254 tris), delivered hand-ready positioned at `Left_Hand` / `Right_Hand` and weighted 100% to `Left_Hand` / `Right_Hand`. Concept stowed positions (floating behind shoulders) recorded in the delivery report.
- Separate `Hair_Tint` material slot on both meshes with Iris's concept sky-blue hair colour baked in as the default base colour; extra neutral light greyscale tint bases saved in `final/textures/`.
- Real circumferential edge loops cut around knees, elbows, and hips via `bmesh.ops.bisect_plane` (`Iris_Outfit`: 18,007 → 20,781 tris; `Iris_PlugSuit`: 18,868 → 22,299 tris).
- Scaled to 1.75 m tall (feet at z = 0) and skin weights capped at 4 bone influences per vertex.

## Output
- `final/Iris_Outfit.fbx`, `final/Iris_Outfit.glb`
- `final/Iris_PlugSuit.fbx`, `final/Iris_PlugSuit.glb`
- `final/Iris_Both.fbx`, `final/Iris_Both.glb`
- `final/Iris_Outfit_idle.fbx`, `final/Iris_Outfit_idle.glb`
- `final/textures/`: 2048×2048 PBR maps + extra neutral hair tint bases

# AI disclosure entry: Miyako Sector 4 placeholder 3D model (2027-01-01)

Placeholder 3D model of Miyako, Sector 4 boss, for the Asmongold AI Game Jam 2027 entry (Unity 6000.7.1f1 URP). **Placeholder.** Elf (The Nose Knows) owns the final art. Committed in `607e8f9`. Elf owns the final art.

Built from the covered-dress pick REX MODE chose ("Covered dress (original)"). REX MODE approved spending Tripo credits at 1:55 PM ET: "Yes, use Tripo" (image-to-3D, texture, rig).

## Tools and date
- Date: 2027-01-01 (America/Detroit, ET).
- Tripo (cloud, via the Tripo MCP connector), on REX MODE's paid Tripo plan, so rights in the generated content belong to him:
  - Image uploads: front reference, left crop, back crop, staff crop.
  - tripo_multiview_to_model: HD v3.5-20261108, front + left + back, texture on, PBR on, texture quality standard, face_limit 20000. One generation.
  - tripo_image_to_model: staff prop, textured, PBR, standard, face_limit 3000. One generation.
  - tripo_rig_model: biped, spec unity, rig model v3.0-20260909. One rig.
  - tripo_export_model: source GLBs, rigged GLB, rigged FBX (embedded textures, Blender preset).
- Blender 4.3.2 and Python/Pillow on the agent box: view crops and staff cleanup from the turnaround, chartreuse recolour of the curse sigils, scaling to 1.70 m, splitting the lantern housing into its own object, FBX/GLB export, checks and preview renders.
- No GenerateImage call. The staff reference was cropped from the turnaround.
- No Meshy. Nothing ran on REX MODE's PCs. Nothing from zurgace/placeholder-mmo. Committed placeholder FBX and textures. GLB and preview PNGs were not committed.

## Source
- Front 3D reference, staff omitted: miyako_s4_3dref.png (covered dress).
- Turnaround for side, back and staff: miyako_s4_turnaround.png. Left and back crops cleaned locally; the staff overlapping the back-view arm was painted out. Staff crop: source/miyako_staff_ref.png.

## Task ids
- Body multiview: idempotency key jca20-miyako-mv-1, task 01a2d2a0-eb2e-73ea-90fe-de73623b830b, model 01a2d2a1-d0d9-71df-800e-4bce63a12d64
- Staff image-to-model: idempotency key jca20-miyako-staff-1, task 01a2d2a0-fde9-751e-98f2-2ce538ea8bb3, model 01a2d2a1-9240-7b2d-9f03-a239ee0c491e
- Rig: idempotency key jca20-miyako-rig-1, task 01a2d2a2-7d7e-7ee6-bcd1-1feb76504ce3, model 01a2d2a2-de5c-7b5f-8a4c-c62185324c00
- Exports: body source GLB 01a2d2a2-13ac-7e0e-923c-a66708bf704d; staff source GLB 01a2d2a2-1990-78ee-b6ae-0a60cebc2da5; rigged GLB 01a2d2a3-90d7-7b2e-b5cc-5024e251e764; rigged FBX 01a2d2a3-b39b-7772-872f-1df83ff440d8

## Credits
- The Tripo connector reports no balance and no per-task credit cost, so exact credits used are unknown.
- Published Tripo reference prices used on the earlier protagonist disclosure: HD Model H3.5 30 credits, rigging 20 credits per model. If those prices apply here: body HD multiview 30, staff image-to-model 30 if billed as an HD model (unverified), rig 20. That is about 80 credits, unverified. No smart low-poly or remesh was run, because both generations landed under budget. Exports and uploads are assumed not to be generation charges, also unverified.

## Cleanup done locally (no credits)
- Body glove curse sigils and the staff plaque curse sigil recoloured from violet to chartreuse #B6FF3B. Grey-blue wisps on the lantern were left as generated; they are not the sigil.
- Body scaled to 1.70 m, feet at z = 0. Staff scaled to 1.70 m long, tip at z = 0.
- Lantern housing separated in Blender into object miyako_staff_housing_detachable (separate loose shells, nothing cut), parented to miyako_staff. The jade plaque stays on the staff.
- Rigged FBX had no helper Icosphere. Blender's glTF importer shows one on the GLB; the GLB file itself contains only the character mesh.

## Output
- miyako_model_placeholder: 19,802 triangles, 9,865 vertices (FBX). Height 1.70 m.
- Rig: 67 bones, Unity humanoid names (Hips, Spine, Chest, UpperChest, Neck, Head, eyes, shoulders, arms, full fingers, legs, feet, toes). No animation clips. Not yet opened in Unity.
- miyako_staff: 548 triangles. miyako_staff_housing_detachable: 2,314 triangles. Prop total 2,862 triangles.
- Textures 2048x2048: base colour (chartreuse sigils), normal, ORM.

# AI disclosure entry: Hero combat animations, P0 batch 3 (2027-01-01)

Custom hero combat clips for the Asmongold AI Game Jam 2027 entry: hero_light_1, hero_light_2, hero_light_3, hero_heavy_rising, hero_quickdraw, hero_deathblow. Committed. Not wired into the Animator, and the katana bones are not added yet.

## Tools and date
- Date: 2027-01-01 (America/Detroit, ET).
- Motion source: project-made mock-up rig HeroRobot.fbx, commit 80ed908 (actions Attack_Light1, Attack_Light2, Attack_Light3, Attack_Heavy). No third-party motion data.
- Blender 4.3.2 on the agent box: retarget to protagonist_rigged.fbx, retiming, hand keying of hero_quickdraw and hero_deathblow, drawn-katana weapon bones and blade, FBX export, validation, face-check renders, motion-path plots, and the hero_parry v2 key-pose sheet. No heavy jobs ran on REX MODE's PCs.
- Cloud image-generation tool: not used for batch 3 or the parry v2 sheet.
- Tripo/Meshy credits used: 0.

## Edits
Mock-up attacks were retargeted and retimed to the anim-refs timing. hero_quickdraw and hero_deathblow were keyed on the rig from mock-up poses. The katana mesh was split into scabbard and hilt, and a drawn blade was added on two new bones. No mirroring, so the cyan astral left hand and the left-hip katana stay on the left.

# AI disclosure entry: P0 hero animation batch 2 (2027-01-01)

Four placeholder hero clips committed in `cc34398`: hero_mantle, hero_strafe_l, hero_strafe_r and hero_respawn. Each sidecar is marked placeholder. Built on the box with Blender 4.3.2, retargeted onto the 67-bone protagonist rig at 30 fps with no root motion.

- hero_mantle: Ajian Motion LadderWalk.bvh frames 297-365, root vertical only, retimed to 0.333 s. Partial placeholder, a ladder top-out rather than a ledge mantle.
- hero_strafe_l: Ajian Motion side.bvh frames 1-73, played backward then forward, 1.000 s loop. Authored separately, not mirrored.
- hero_strafe_r: the same side step, played forward then backward, 1.000 s loop.
- hero_respawn: hero_land from batch 1, retimed from 0.200 s to 0.300 s. Quaternius Universal Animation Library Jump_Land_Rig, CC0 1.0.

Ajian Motion BVH files are MIT, Copyright (c) 2026 Ajian Motion contributors. The Ajian demo character was not used. Tripo credits spent: 0. Meshy credits spent: 0. Sources are also listed in docs/animation/SOURCES_AND_LICENSES.md.

# AI disclosure entry: P0 girl animation batch 1

- Date: Jan 1, 2027 (ET)
- Assets: girl_shared_idle_combat, girl_shared_walk, girl_shared_strafe_l, girl_shared_strafe_r, girl_shared_run, lian_leap_rise, lian_leap_air, plus anim-refs and key-pose sheet for 25 custom girl clips (not built).
- Tools: Blender 4.3.2 (headless, box), retarget.py, retime_loop.py, motion_paths.py. Key poses were posed on the real Lian rig in Blender.
- Sources: Quaternius Universal Animation Library (CC0 1.0); Ajian Motion move/side.bvh (MIT, notice in docs/animation/licenses/AJIAN_MIT_LICENSE.txt).
- Credits used: none. No Tripo or Meshy generation.

# AI disclosure entry: P0 girl animation batch 2

# AI_DISCLOSURE Entry — anim-p0-girls-batch2

- **Date:** 2027-01-01 (America/Detroit, UTC-5)
- **Assets:** 12 custom 3D animation FBX clips + normalizedTime sidecars (`Assets/_Game/Characters/Girls/Shared/Animations/`)
- **Tools used:** Blender 4.x headless Python (`girl_poses.py`, `rig_glaive.py`, `build_custom_girls.py`, `motion_paths.py`), Pillow for proof sheet composition.
- **Sources:** Procedurally keyframed on `Lian_Outfit.fbx` (67-bone Humanoid rig); no external mocap or Mixamo assets used.
- **Credits used:** 0 (local box compute only).

# AI disclosure entry: Hero katana rig v2 (2027-01-01)

Adopted the QA-approved katana rig v2 on the live hairslot hero model. The drawn blade, sheathed hilt, and scabbard are separate meshes. Visibility is driven by KatanaDraw and KatanaSheathe. The six batch 3 combat clips were replaced in place, and hero_parry was added from the rebased katana-rig export. Built with Blender on the box. No Tripo or Meshy credits. Unity import, avatar mapping, and weapon-curve playback were not run here because the Editor license is unavailable.

# AI disclosure entry: P0 girl animation batch 3

# AI_DISCLOSURE Entry — anim-p0-girls-batch3

- **Date:** 2027-01-01 (America/Detroit, UTC-5)
- **Assets:** 7 custom 3D animation FBX clips + normalizedTime sidecars (`Assets/_Game/Characters/Lian/Animations/`)
- **Tools used:** Blender 4.x headless Python (`girl_poses.py`, `rig_glaive.py`, `build_custom_girls.py`, `motion_paths.py`), Pillow for proof sheet composition.
- **Sources:** Procedurally keyframed on `Lian_Outfit.fbx` (67-bone Humanoid rig); no external mocap or Mixamo assets used.
- **Credits used:** 0 (local box compute only).

## Revision — 2027-01-01 (America/Detroit, UTC-5)

- Revised clips: `lian_glaive_combo_3`, `lian_glaive_low_sweep`.
- Tools: Blender 4.x headless Python (`fix_revision.py`, `validate_revision.py`, `render_revision.py`) and Pillow.
- Credits used: 0 (cloud box compute only).

# AI disclosure entry: P0 girl animation batch 4

# AI_DISCLOSURE Entry — anim-p0-girls-batch4

- **Date:** 2027-01-01 (America/Detroit, UTC-5)
- **Assets:** 6 custom 3D animation FBX clips + normalizedTime sidecars (`Assets/_Game/Characters/Lian/Animations/`)
- **Tools used:** Blender 4.x headless Python (`girl_poses.py`, `rig_glaive.py`, `build_custom_girls.py`, `motion_paths.py`), Pillow for proof sheet composition.
- **Sources:** Procedurally keyframed on `Lian_Outfit.fbx` (67-bone Humanoid rig); no external mocap or Mixamo assets used.
- **Credits used:** 0 (local box compute only).

## Revision — 2027-01-01 (America/Detroit, UTC-5)

- Revised clips: `lian_thrust_final`, `lian_leap_land`, `lian_intro_salute`.
- Tools: Blender 4.x headless Python (`fix_revision.py`, `validate_revision.py`, `render_revision.py`) and Pillow.
- Credits used: 0 (cloud box compute only).

# AI disclosure entry: Heptarch Engine placeholder concept

Heptarch Engine final boss placeholder concept. Generated by the Jam Game & Boss Designer with Grok Bot's cloud image generation tool, using the team's Cradle Chamber v2 arena concept as a reference. It shows four arms (twin blades, a laser arm and a giant fist) with an amber core. This is a placeholder, not final art; the final boss art is Elf's (TheNoseKnows). Not used in the build.

# 2027-01-01: Robot enemy arsenal weapon prop sheets (PLACEHOLDERS)

**Placeholder art.** These are placeholder weapon prop sheets for the three faceless robot enemy types. Elf owns the final robot art; these sheets are not final designs.

- R-1 Striker (combat android, visor teal-cyan #1FC79A): light saber with a mechanical emitter hilt and energy blade, plus a compact plasma pistol sidearm.
- R-3 Gunner (assault, visor cyan-blue #25AEF5, crimson plating): plasma rifle with a visible charge coil and laser sight, plus twin plasma pistols.
- R-2 Lancer (infiltrator, visor gold #E8C35A): a pair of chakrams with a glowing inner ring, plus a magic kit (wrist caster, top-down floor glyph circle, holographic homing orb).

## Tools and licensed assets

- Grok Bot built-in cloud image generation (GenerateImage, Grok Imagine): all generated artwork, 17 passes total. The tool does not expose seeds.
- Python with Pillow and NumPy: copied attempts, made inspection crops and colour masks, converted the chosen passes to PNG, and normalized the plain background of each final to light grey (239,239,239). No drawing, compositing or recolouring of the artwork itself.
- Reference images: earlier placeholder concepts for this project (robot turnarounds, earlier robot weapon sheets, visor state sheets). No third-party art assets were added.
- No jobs were run on REX MODE's PCs. No Tripo or Meshy. Nothing was committed to git. Nothing from zurgace/placeholder-mmo was used.

## Passes and finals

| Sheet | Passes used | Cap | Chosen pass | Final |
|---|---|---|---|---|
| Striker | 7 | 7 | pass 6 | `/workspace/jam-style-tests/robot-arsenal-2027-01-01/final/striker_arsenal.png` |
| Gunner | 6 | 7 | pass 6 | `/workspace/jam-style-tests/robot-arsenal-2027-01-01/final/gunner_arsenal.png` |
| Lancer | 4 | 7 | pass 4 | `/workspace/jam-style-tests/robot-arsenal-2027-01-01/final/lancer_arsenal.png` |

All finals are 1280×720 PNG, 16:9, plain light grey background, no text labels.

## Known leftovers

- Striker: in the scale view the robot holds the light saber, but her other hand holds a blocky white device instead of the compact plasma pistol (the pistol is drawn correctly in its own front and side views). The two horizontal saber views read as near-identical broadside views rather than clearly different front and side views. Pass 7 removed the device but drew a stray hand on a blocky object beside her, so pass 6 was chosen.
- Gunner: an extra small front-view muzzle (a pistol front view) sits between the rifle front view and the idle rifle. The idle plasma pistol has a thin cyan-blue line from its muzzle. Crimson appears only as matte plating.
- Lancer: the states group (chakram and orb, dim idle vs bright firing) has no labels, by the no-text rule, so idle vs firing is read from brightness. The lower wrist caster view is more of a back/side view.

## Files

- prompts/: every prompt with its reference list, one file per pass.
- attempts/: every generated pass (JPG) plus inspection crops and colour masks.

# AI disclosure entry: Miyako Sector 4 placeholder 3D model (2027-01-01)

Placeholder 3D model of Miyako, Sector 4 boss, for the Asmongold AI Game Jam 2027 entry (Unity 6000.7.1f1 URP). **Placeholder.** Elf (The Nose Knows) owns the final art. Not committed to the repo.

Built from the covered-dress pick REX MODE chose ("Covered dress (original)"). REX MODE approved spending Tripo credits at 1:55 PM ET: "Yes, use Tripo" (image-to-3D, texture, rig).

## Tools and date
- Date: 2027-01-01 (America/Detroit, ET).
- Tripo (cloud, via the Tripo MCP connector), on REX MODE's paid Tripo plan, so rights in the generated content belong to him:
  - Image uploads: front reference, left crop, back crop, staff crop.
  - tripo_multiview_to_model: HD v3.5-20261108, front + left + back, texture on, PBR on, texture quality standard, face_limit 20000. One generation.
  - tripo_image_to_model: staff prop, textured, PBR, standard, face_limit 3000. One generation.
  - tripo_rig_model: biped, spec unity, rig model v3.0-20260909. One rig.
  - tripo_export_model: source GLBs, rigged GLB, rigged FBX (embedded textures, Blender preset).
- Blender 4.3.2 and Python/Pillow on the agent box: view crops and staff cleanup from the turnaround, chartreuse recolour of the curse sigils, scaling to 1.70 m, splitting the lantern housing into its own object, FBX/GLB export, checks and preview renders.
- No GenerateImage call. The staff reference was cropped from the turnaround.
- No Meshy. Nothing ran on REX MODE's PCs. Nothing from zurgace/placeholder-mmo. Nothing committed or sent.

## Source
- Front 3D reference, staff omitted: miyako_s4_3dref.png (covered dress).
- Turnaround for side, back and staff: miyako_s4_turnaround.png. Left and back crops cleaned locally; the staff overlapping the back-view arm was painted out. Staff crop: source/miyako_staff_ref.png.

## Task ids
- Body multiview: idempotency key jca20-miyako-mv-1, task 01a2d2a0-eb2e-73ea-90fe-de73623b830b, model 01a2d2a1-d0d9-71df-800e-4bce63a12d64
- Staff image-to-model: idempotency key jca20-miyako-staff-1, task 01a2d2a0-fde9-751e-98f2-2ce538ea8bb3, model 01a2d2a1-9240-7b2d-9f03-a239ee0c491e
- Rig: idempotency key jca20-miyako-rig-1, task 01a2d2a2-7d7e-7ee6-bcd1-1feb76504ce3, model 01a2d2a2-de5c-7b5f-8a4c-c62185324c00
- Exports: body source GLB 01a2d2a2-13ac-7e0e-923c-a66708bf704d; staff source GLB 01a2d2a2-1990-78ee-b6ae-0a60cebc2da5; rigged GLB 01a2d2a3-90d7-7b2e-b5cc-5024e251e764; rigged FBX 01a2d2a3-b39b-7772-872f-1df83ff440d8

## Credits
- The Tripo connector reports no balance and no per-task credit cost, so exact credits used are unknown.
- Published Tripo reference prices used on the earlier protagonist disclosure: HD Model H3.5 30 credits, rigging 20 credits per model. If those prices apply here: body HD multiview 30, staff image-to-model 30 if billed as an HD model (unverified), rig 20. That is about 80 credits, unverified. No smart low-poly or remesh was run, because both generations landed under budget. Exports and uploads are assumed not to be generation charges, also unverified.

## Cleanup done locally (no credits)
- Body glove curse sigils and the staff plaque curse sigil recoloured from violet to chartreuse #B6FF3B. Grey-blue wisps on the lantern were left as generated; they are not the sigil.
- Body scaled to 1.70 m, feet at z = 0. Staff scaled to 1.70 m long, tip at z = 0.
- Lantern housing separated in Blender into object miyako_staff_housing_detachable (separate loose shells, nothing cut), parented to miyako_staff. The jade plaque stays on the staff.
- Rigged FBX had no helper Icosphere. Blender's glTF importer shows one on the GLB; the GLB file itself contains only the character mesh.

## Output
- miyako_model_placeholder: 19,802 triangles, 9,865 vertices (FBX). Height 1.70 m.
- Rig: 67 bones, Unity humanoid names (Hips, Spine, Chest, UpperChest, Neck, Head, eyes, shoulders, arms, full fingers, legs, feet, toes). No animation clips. Not yet opened in Unity.
- miyako_staff: 548 triangles. miyako_staff_housing_detachable: 2,314 triangles. Prop total 2,862 triangles.
- Textures 2048x2048: base colour (chartreuse sigils), normal, ORM.


## v2 update (2027-01-01, ET): staff cleanup and plug-suit placeholder

All assets remain placeholders. Elf (The Nose Knows) owns the final art.

### Staff cleanup — local only, no credits
- Blender 4.3.2: replaced the section of shaft carrying the stray sliver with a clean ivory shaft between the existing collars. Welded split UV-seam vertices while preserving UVs, and capped the two openings where the lantern housing meets the staff.
- Python/Pillow: recoloured the grey-blue lantern wisps to chartreuse #B6FF3B, and recoloured the remaining pale violet sigil on the back of the staff plaque to the same colour.
- Added low-poly pink glowing crystal pieces on both sides of the lantern, joined into `miyako_staff_housing_detachable`.
- Result: `miyako_staff` 478 triangles + `miyako_staff_housing_detachable` 2,366 triangles = 2,844 triangles. Both remain separate objects.

### Plug-suit inputs — local only
- Python/Pillow: front, left and back crops from `miyako_plugsuit.png`, squared to 1024×1024 and cleaned of background remnants. No image generation.

### Plug-suit model — Tripo, REX MODE's paid plan
REX MODE approved this at 3:34 PM ET on 2027-01-01.
| Operation | Details | Credits reported by connector |
|---|---|---|
| Image uploads | 3 images: front, left, back | Not reported; upload tool states it does not charge credits |
| tripo_multiview_to_model | HD v3.5-20261108, texture on, PBR on, standard 2K, face_limit 20000. Key `jca22-miyako-plugsuit-mv-1`. Task 01a2d2f9-35b8-7505-a9e6-73719d9fc348. Model 01a2d2fa-417d-73df-847d-ca027da4fae4 | Not reported |
| tripo_rig_model | Biped, spec unity, v3.0-20260909. Key `jca22-miyako-plugsuit-rig-1`. Task 01a2d2fa-891d-7f05-a8e6-a162309e6ab4. Model 01a2d2fa-bded-7287-b1ec-eaadefc52033 | Not reported |
| tripo_export_model | One FBX export with embedded textures, Blender preset. Key `jca22-miyako-plugsuit-rig-fbx-1`. Task 01a2d2fb-04a3-7dcd-900d-c9c1150e467c. Export 01a2d2fb-2c0b-71b9-97ed-59719a808077 | Not reported |

- Published reference prices previously noted: HD Model H3.5 30 credits and rigging 20 credits, about 50 credits for the v2 generation and rig. This is an estimate, not a verified charge. No remesh or retexture operation was run.
- Local Blender/Python: scaled to 1.70 m, feet at z = 0; welded seam vertices; warmed the ivory and strengthened the pink lines and gold emblem; recoloured the dark curse branches around the emblem to chartreuse #B6FF3B while keeping the halo gold and the central crystal pink; ensured an opaque material; exported FBX and GLB; rendered previews.
- `miyako_plugsuit_placeholder`: 19,874 triangles, 67-bone Unity humanoid rig. Bone names and hierarchy exactly match the outfit rig. The plug suit keeps its own Tripo joint positions and weights. Not yet opened in Unity.
- No GenerateImage or Meshy used for v2. Nothing ran on REX MODE's PCs. Nothing committed or sent.

# AI_DISCLOSURE entry: world style directions (2027-01-01)

- **Date:** 2027-01-01
- **Purpose:** concept comparison of four world style directions for REX MODE to choose from. Not committed.
- **Tool:** GenerateImage (cloud image generation). The model name was not shown in the tool output.
- **Other tools:** headless Blender 5.3 on the cloud box for the greybox references, and Python/Pillow for the grids, crops and readability metrics. Nothing ran on REX MODE's PCs. No Tripo or Meshy credits were used.
- **Scripts written by an AI assistant:** `source/greybox_common.py`, `source/render_greybox_shots.py`, `source/make_grids.py`, `work/readability_metrics.py`.
- **Reference renders (Blender greybox, 16:9):** `greybox_refs/greybox_A_s1_hallway.png` (S1 kit v2), `greybox_refs/greybox_B_s2_foundry_arena.png` (S2 Foundry kit), `greybox_refs/greybox_C_cradle.png` (Cradle Chamber greybox built from GDD v0.5.1 §8.4). Each GenerateImage call used the matching greybox as a reference image. The cyberpunk fix passes also used the previous cyberpunk pass as a reference.
- **Licensed assets:** none. No assets from zurgace/placeholder-mmo were used.

## Pass counts (cap 7 per image)

| Image | Passes | Final pick |
|---|---|---|
| d1_futuretech_A_s1_hallway | 1 | pass 1 |
| d1_futuretech_B_s2_foundry_arena | 1 | pass 1 |
| d1_futuretech_C_cradle | 1 | pass 1 |
| d2_cyberpunk_A_s1_hallway | 2 | pass 2 |
| d2_cyberpunk_B_s2_foundry_arena | 4 | pass 4 |
| d2_cyberpunk_C_cradle | 2 | pass 2 |
| d3_darkfuture_A_s1_hallway | 1 | pass 1 |
| d3_darkfuture_B_s2_foundry_arena | 1 | pass 1 |
| d3_darkfuture_C_cradle | 1 | pass 1 |
| d4_synthwave_A_s1_hallway | 1 | pass 1 |
| d4_synthwave_B_s2_foundry_arena | 1 | pass 1 |
| d4_synthwave_C_cradle | 1 | pass 1 |
| **Total** | **17** | |

All passes are kept in `work/` as `<direction>_<shot>_pass<N>.jpg`.

## Prompts

The exact text of the pass 1 prompts and of the cyberpunk pass 2 and pass 3 prompts was not saved to disk, so it cannot be reproduced word for word here. Their content, as recorded in the working notes:
- **Pass 1 (all 12):** restyle the greybox reference in the given direction while keeping the same camera, layout and composition. Stylized cel-shaded toon game art. Keep the red #E0402F floor telegraphs with white outlines, the original robot enemies in A, and no people, characters, text, brands or logos.
  - Direction 1: clean, advanced future-tech megastructure.
  - Direction 2: cyberpunk, neon signage, dense, wet, grimy high-tech.
  - Direction 3: dark future, dying world, decay, failing power, ash, overgrowth.
  - Direction 4: synthwave, magenta and cyan grid, sunset gradient, chrome, retro-80s glow.
- **Cyberpunk passes 2 and 3 (correction prompt):** "IMPORTANT corrections: all neon signs must be purely abstract geometric shapes (circles, hexagons, chevrons, bars, diamonds), and must NOT resemble letters, numerals or writing of any kind. Neon colours only cyan, teal, blue and yellow: NO red, NO pink, NO magenta, NO orange neon anywhere, because red and white are reserved for the floor attack telegraphs. Keep the telegraphs bright saturated red #E0402F with pure white outlines."

**Cyberpunk B pass 4 (exact):**
> Edit the first reference image (a cyberpunk boss arena concept) and keep its exact camera, composition, layout, wet dark floor, arena walls and the red #E0402F ground telegraph circle and red telegraph line with pure white outlines exactly as they are. The second reference is the greybox layout. ONLY change the neon signage colours: recolour every pink and magenta neon sign (the pink diamond outlines on the towers and the pink rectangular signs with bars on the left and right edges) to cyan or yellow neon. After the edit there must be NO pink, NO magenta, NO red and NO orange neon anywhere in the scene; neon only cyan, teal, blue and yellow. All neon signs stay purely abstract geometric shapes (circles, hexagons, diamonds, chevrons, bars), no letters, numerals or writing. Stylized cel-shaded toon game art, no people, no characters, no text, no logos.

## Post-processing
The finals were only converted from the generator's JPG to PNG. No recolouring or painting was done. Labels on the grid and crop sheets were drawn with Pillow.

Body-mechanics audit pass on 44 clips by the Jam 3D Character Modeler (Blender scripting: hinge IK, joint clamps, foot locks, local smoothing). Key poses, timing and events preserved.

## Added 2027-01-01: robot arsenal SFX

Initial version, 31 original procedural sounds in Assets/_Game/Audio/sfx/2027-01-01-arsenal/ 23 MVP sounds for the Shardline Edge energy blade, Longspur plasma rifle, Flickerpump P35 and Skipjack Pair plasma pistols, and Gristmill Saw, plus 8 Target sounds for the Returnwheel chakram and Tessera Loom. All sounds were synthesized in code. No third-party samples, recordings or licensed assets, no real or synthesized voices, and no Suno or other AI music tools were used. No music was made. Source: docs/design/robot-arsenal-spec.md (GDD v0.7.0) on claude-mode at e0fef87.

Revision 2027-01-01: removed robot_plasma_reflect_01 (all default plasma reflections now reuse set 22 gunner_shot_reflect_01), trimmed robot_saw_rev_01 to 1.00 s, and added four MVP sounds: robot_eblade_on_01, robot_saw_grind_loop_01, robot_saw_armor_clang_01 and robot_saw_stall_01. The folder now contains **34 original procedural sounds: 26 MVP and 8 Target**. The added sounds and the trimmed rev were synthesized with the same tools listed above. No third-party samples, recordings or licensed assets, no voices and no music were used.

| Tool | Version / model | What it produced | Date | License / terms link |
| --- | --- | --- | --- | --- |
| Grok Bot (AI) | Not shown | make_sfx_2027-01-01_arsenal.py, initially 31 and after revision 34 procedural robot arsenal SFX, the set README, and the robot arsenal mapping in unity-audio-integration.md | 2027-01-01 (ET) | [Verify official terms before submission](https://x.ai/legal/terms-of-service) |
| Python | 3.13.5 | Ran synthesis and verification scripts | 2027-01-01 (ET) | [PSF License](https://docs.python.org/3/license.html) |
| NumPy | 2.6.0 | Procedural synthesis | 2027-01-01 (ET) | [BSD-3-Clause](https://numpy.org/doc/stable/license.html) |
| SciPy | 1.18.1 | Procedural synthesis and verification | 2027-01-01 (ET) | [BSD-3-Clause](https://scipy.org/scipylib/license.html) |
| python-soundfile (libsndfile) | 0.14.0 | Wrote 48 kHz 24-bit WAV files | 2027-01-01 (ET) | [BSD-3-Clause](https://github.com/bastibe/python-soundfile/blob/master/LICENSE); libsndfile [LGPL-2.1](https://github.com/libsndfile/libsndfile/blob/master/COPYING) |
| FFmpeg / ffprobe | 7.1.6-0+deb13u1 | Verified formats and durations | 2027-01-01 (ET) | [LGPL/GPL](https://ffmpeg.org/legal.html) |

## AI_DISCLOSURE Entry — Shared Synthwave Skybox & Floor Grid (2027-01-01)

- **Assets**: `T_Synthwave_Skybox_1024.png`, `T_Synthwave_Skybox_512.png`, `T_Synthwave_Grid_Cyan_Albedo.png`, `T_Synthwave_Grid_Cyan_Emission.png`, `T_Synthwave_Grid_Cyan_CombatDim_Emission.png`, `T_Synthwave_Grid_Cyan_Decal_Alpha.png`, `T_Synthwave_Grid_CombatMask.png`.
- **Tools used**: Procedural Python/Pillow texture generation script (`make_shared_assets.py`) written with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None. All skybox gradients, retro sun, mountain silhouettes, and floor grid maps are 100% procedurally generated in code.
- **License / ownership**: Original procedural assets created for Asmongold AI Game Jam 2027 (no third-party or `placeholder-mmo` assets reused).

## AI_DISCLOSURE Entry — Sector 1 Skybridge Synthwave Retrofit (2027-01-01)

- **Assets**: Recoloured `s1_kit_atlas_{albedo,emission,metallic,metallic_smoothness,roughness}.png`, updated `M_S1_KitAtlas.mat`, `s1_lighting_synthwave.json`, and before/after previews.
- **Tools used**: Python/Pillow procedural atlas script (`make_sector_atlases.py`) and Blender 5.3.1 headless Cycles preview script (`render_s1_previews.py`) written with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None.
- **License / ownership**: Original procedural retrofit of Sector 1 Skybridge v2 kit for Asmongold AI Game Jam 2027.

## AI_DISCLOSURE Entry — Sector 2 Foundry Synthwave Retrofit (2027-01-01)

- **Assets**: Recoloured `s2_kit_atlas_{albedo,emission,metallic,metallic_smoothness,roughness}.png`, updated `M_S2_KitAtlas.mat`, `s2_lighting_synthwave.json`, and before/after previews.
- **Tools used**: Python/Pillow procedural atlas script (`make_sector_atlases.py`) and Blender 5.3.1 headless Cycles preview script (`render_s2_previews.py`) written with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None.
- **License / ownership**: Original procedural retrofit of Sector 2 Foundry kit for Asmongold AI Game Jam 2027.

## AI_DISCLOSURE Entry — Sector 3 Crown Spire Synthwave Retrofit (2027-01-01)

- **Assets**: Recoloured `s3_kit_atlas_{albedo,emission,metallic,roughness}.png`, new dedicated `s3_kit_atlas_metallic_smoothness.png`, updated `M_S3_KitAtlas.mat`, `s3_lighting_synthwave.json`, and before/after previews.
- **Tools used**: Python/Pillow procedural atlas script (`make_sector_atlases.py`) and Blender 5.3.1 headless Cycles preview script (`render_s3_previews.py`) written with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None.
- **License / ownership**: Original procedural retrofit of Sector 3 Crown Spire kit for Asmongold AI Game Jam 2027.

## AI_DISCLOSURE Entry — Home-base step 1 (2027-01-01)

- **Assets**: Gameplay code for the scrap wallet, retired printer upgrades, stolen-ability refine/equip, and the optional home-base travel link.
- **Tools used**: Grok Bot (Cursor) wrote and edited the C# scripts from `docs/design/home-base-unity-brief-step1.md`.
- **Generative image / 3D models used**: None.
- **License / ownership**: Original implementation for Asmongold AI Game Jam 2027.

# 2027-01-01: Non-human fodder robot turnarounds (PLACEHOLDERS)

**Placeholder art.** These are placeholder concept turnarounds for four new non-human fodder robot enemies (dog, bear, spider, knight). Elf owns the final robot art; these sheets are not final designs.

REX MODE's request: "let's build some more non-human robots now, to add as additional fodder to fight. im thinking: dog bear spider knight (male)".

| Robot | Role | Glow / visor colour | Chosen source | Final |
|---|---|---|---|---|
| Robot dog | fast pack hunter, lean quadruped | Striker teal #1FC79A | pass 3, then a non-generative scale composite | `(local)` |
| Robot bear | heavy bruiser, bulky quadruped | Gunner cyan-blue #25AEF5 | pass 1 | `(local)` |
| Robot spider | eight-legged skitterer | Lancer gold #E8C35A | pass 4 | `(local)` |
| Robot knight (male-coded) | humanoid mechanical knight, sword and kite shield | Striker teal #1FC79A | pass 6 | `(local)` |

All finals are 1280×720 PNG, plain light grey background, no text. Views: front, side, back, three-quarter, plus a small ~1.7 m human silhouette for scale. Quadrupeds and the spider are in a neutral standing pose. The knight is in an A-pose, sword in the right hand, shield on the left forearm, helm with a visor slit, no human face.

## Tools and licensed assets

- Grok Bot built-in cloud image generation (GenerateImage, Grok Imagine): all generated artwork. The tool does not expose seeds.
- Python with Pillow and NumPy: copied attempts, made inspection crops, converted chosen passes to PNG, normalized plain backgrounds toward light grey (239,239,239), and built the dog scale composite described below. No redrawing of the generated designs.
- Reference images: earlier placeholder robot-girl turnarounds and visor sheets from this project. The spider pass 4 was generated without the earlier spider references, because those kept pulling the design toward six legs. No third-party art assets were added.
- No jobs were run on REX MODE's PCs. No Tripo or Meshy was used for these sheets. Nothing was committed to git. Nothing from zurgace/placeholder-mmo was used.

## Passes

| Sheet | Generations | Cap | Chosen |
|---|---|---|---|
| Dog | 3 | 7 | pass 3, scaled in a composite |
| Bear | 1 | 7 | pass 1 |
| Spider | 4 | 7 | pass 4 |
| Knight | 7 | 7 | pass 6 (pass 7 was not chosen) |

Dog scale fix: generation would not shrink the dog relative to the human silhouette. The pass 3 dog figures were scaled to 0.60 and placed on the same ground line, keeping the original silhouette. This is a layout scale fix, not a redraw. Shoulder height is about 0.79 m against the 1.7 m figure.

## Known leftovers

- Dog: the side and three-quarter views face left. The silhouette is a plain grey human shape.
- Bear: cyan-blue eyes and a few cyan accent panels. No white or red glow.
- Spider: gold eyes and gold accent panels. Leg count reads as eight (side shows four near legs; front and back show the large legs plus small front pedipalps), but the exact count is easier to misread at sheet scale.
- Knight: on the back view, the back-view sword overlaps the three-quarter-view sword in the gap between those two figures, so the pair can look like crossed swords. Each view has one sword. Pass 7 tried to separate them and failed, and was not chosen. The knight is slightly off a strict A-pose because of the sword and shield.

3D placeholder models, if built, are disclosed separately under the 3D handoff.

# AI disclosure — fodder robot placeholder 3D models

Status: PLACEHOLDERS. Elf owns final robot art. These are not final game assets.
Date: Jan 1, 2027 (America/Detroit).
Project: REX MODE, Asmongold AI Game Jam 2027, repo zurgace/aigamejamarpg.
Source sheets: (local) (disclosed separately in that folder's AI_DISCLOSURE_entry.md).

## Tools

- Tripo, via the user-tripo connector, on REX MODE's paid Tripo plan. Rights in Tripo-generated content belong to REX MODE.
- Blender 4.3.2 on the shared box: inspection, uniform scaling, FBX/GLB re-export, and preview renders. No geometry was remodelled.
- Python / Pillow: source-view crops and the knight front-crop repair described below.
- No jobs were run on REX MODE's PCs. Nothing from zurgace/placeholder-mmo was used. Nothing was committed to git.

## Tripo operations

Tripo did not report a credit balance or a per-task credit cost, so no credit amounts are listed here.

### Image uploads (11)

Upload grants plus PUT of the cleaned view crops. All 11 uploads succeeded.

| Crop | Object key |
|---|---|
| dog front | creation/up/img/2814749767807684/270101/01a2d314-e732-73bf-9566-a721694c91b8/in.png |
| dog side | creation/up/img/2814749767807684/270101/01a2d314-f16e-75cd-a4c6-b693e3e71a04/in.png |
| dog back | creation/up/img/2814749767807684/270101/01a2d314-fbab-7546-bbea-069b280c7a4e/in.png |
| bear front | creation/up/img/2814749767807684/270101/01a2d315-0706-7769-beee-93182ddb565b/in.png |
| bear side | creation/up/img/2814749767807684/270101/01a2d315-1297-7682-9a10-fe685b0f2866/in.png |
| bear back | creation/up/img/2814749767807684/270101/01a2d315-1ccd-7ccb-873c-99c81d38bea0/in.png |
| spider front | creation/up/img/2814749767807684/270101/01a2d315-2b48-79d9-b1a2-a8c14763e5e2/in.png |
| spider side | creation/up/img/2814749767807684/270101/01a2d315-34ca-77c0-8f48-7b988eeebaa1/in.png |
| spider back | creation/up/img/2814749767807684/270101/01a2d315-3f7b-7745-91ad-6f5d42ce7164/in.png |
| knight front | creation/up/img/2814749767807684/270101/01a2d315-4a1b-79e4-b663-a41db99c8a7f/in.png |
| knight side | creation/up/img/2814749767807684/270101/01a2d315-5440-7845-8fb2-3343fa3abe38/in.png |

### Multiview generations (4)

One generation per robot. HD family, model version v3.5-20261108, textured, PBR, texture quality standard. All succeeded. None was regenerated.

| Robot | Task id | Face limit | Views | Idempotency key |
|---|---|---|---|---|
| Dog | 01a2d315-6dfd-7b4a-8877-a81c6cdd2934 | 8000 | front, left (side), back | jca23-dog-mv-20270101-1 |
| Bear | 01a2d315-767a-7ace-b36d-4def5a486f8a | 10000 | front, left (side), back | jca23-bear-mv-20270101-1 |
| Spider | 01a2d315-7e4a-7769-b69c-068a46dbce92 | 8000 | front, left (side), back | jca23-spider-mv-20270101-1 |
| Knight | 01a2d315-882c-7498-ba6e-b5bad19d419b | 12000 | front, left (side) only | jca23-knight-mv-20270101-1 |

Side crops face left, so they were passed as the left view.

Knight back view was not uploaded. The back-view sword overlaps the neighbouring three-quarter sword on the sheet, and cleanup attempts either erased the back sword or left the neighbour blade crossing it. The knight was generated from the repaired front crop and the clean side crop.

Knight front crop repair, before upload: the clipped shield was restored and a stray triangle at the lower right was painted out. This was a local crop repair, not a new generation.

### Rigs (4)

One rig each. Rig model version v3.0-20260909, spec unity. All succeeded.

| Robot | Topology | Task id | Bones |
|---|---|---|---|
| Dog | quadruped | 01a2d317-4656-74cb-9917-2d39e054cba0 | 24 |
| Bear | quadruped | 01a2d317-4b7a-7d05-bb6e-61c2c7ac5654 | 28 |
| Spider | octopod | 01a2d317-510e-719c-97f1-662faf570c35 | 30 |
| Knight | biped | 01a2d317-5666-7df6-a3d1-0867383f08dd | 67, including fingers |

Tripo offers an octopod rig, so the spider was rigged rather than left unrigged.

### Exports (8)

One GLB and one FBX of each rigged model. FBX preset blender, textures embedded. All succeeded. The staged files were then uniformly scaled in Blender and re-exported locally; that step did not call Tripo.

| Robot | GLB task id | FBX task id |
|---|---|---|
| Dog | 01a2d318-7370-78e5-b5a1-2280ace1a65c | 01a2d318-785d-7655-a622-36fe5e5a3df4 |
| Bear | 01a2d318-7f33-7225-9d89-651709030d23 | 01a2d318-8429-7ddd-ae03-8db4b97152b1 |
| Spider | 01a2d318-8b37-7734-a095-a71edf34730a | 01a2d318-907f-7c93-ab65-428f1f899416 |
| Knight | 01a2d318-9670-78e9-8d5a-27ebfff21441 | 01a2d318-9acd-7a25-a5f4-df2dc7af5c38 |

## Blender checks (4.3.2, staged FBX)

| Robot | Tris | Target | Bones | Size XYZ (m) | Scale check | Non-manifold edges |
|---|---|---|---|---|---|---|
| Dog | 7822 | ~8000 | 24 | 1.2821 × 0.3715 × 1.0459 | shoulder ≈ 0.80 m; ear tips 1.046 m | 0 |
| Bear | 9816 | ~10000 | 28 | 1.9425 × 1.3919 × 1.5999 | shoulder / hump ≈ 1.60 m | 0 |
| Spider | 7706 | ~8000 | 30 | 1.1942 × 1.5000 × 0.6504 | across = 1.50 m | 0 |
| Knight | 11966 | ~12000 | 67 | 0.8859 × 1.3400 × 2.0000 | height = 2.00 m | 0 |

Textures are embedded 2048 maps: base colour, metallic, normal, roughness. All four models face +X.

GLB mesh-only bounds match the scaled FBX bounds. Importing a GLB into Blender also creates an Icosphere bone custom-shape helper, which is excluded from those bounds. GLB import also reports non-manifold edges on quantized / split vertices; the FBX imports are the clean geometry check (0 non-manifold edges, no loose vertices).

## Glow check

Visor colours: dog Striker teal #1FC79A, bear Gunner cyan-blue #25AEF5, spider Lancer gold #E8C35A, knight Striker teal #1FC79A.

Rendered front, side and back views show those colours on the eyes, visor slit and chest core. No white glow and no red glow. Bright near-white pixels in the base-colour maps are metallic highlights on the knight sword and armour, not emissive white.

## Rig quality

Placeholder rigs only. The dog quadruped is usable as a placeholder. The bear hierarchy is irregular: Spine_0 is parented under a limb chain, and some bones sit off the expected joints. The spider octopod hierarchy and bone names are mixed. The knight biped has 67 bones including fingers; the FBX mesh has 65 vertex groups. Expect cleanup before production animation.

## Files

Staged in (local)

- dog_fodder_placeholder.fbx, dog_fodder_placeholder.glb
- bear_fodder_placeholder.fbx, bear_fodder_placeholder.glb
- spider_fodder_placeholder.fbx, spider_fodder_placeholder.glb
- knight_fodder_placeholder.fbx, knight_fodder_placeholder.glb

Previews in (local)

- {dog,bear,spider,knight}_{front,side,back}.png

## Fodder roster docs v0.7.4

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: Game Design Document v0.7.4, fodder robot roster spec, Unity implementation brief, and refreshed resources and home-base specs. Copied into `docs/GDD.md` and `docs/design/`. `fodder-roster-patches.md` was not copied. `robot-arsenal-spec.md` was already identical to the handoff copy and was left unchanged.

## Fodder roster implementation

- Grok Bot, Jan 1, 2027: Implemented R-7 Dog, R-8 Bear, R-9 Spider and R-10 Knight from the fodder roster brief, using the committed placeholder FBXs and procedural leans where clips are missing. Coordinator override: these fodder robots die at 0 HP; a deathblow remains available while posture-broken. Jump-quest Spider stays disabled.

## Fodder roster docs v0.7.5 and shared fodder deaths

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: Game Design Document v0.7.5 and refreshed fodder roster, Unity brief, robot arsenal, resources, sector structure and home-base specs. Fodder robots R-1 through R-10 die at 0 HP. A deathblow on a broken robot is an optional bonus.
- Grok Bot, Jan 1, 2027: Shared mechanical break-apart on squad-robot shutdown, optional deathblow hint, deathblow lock that pauses the 3.0 s break timer, and +15 deathblow mana only when the cut kills a broken robot.

## Sector structure kit — rest, S1, S2, S3

## AI_DISCLOSURE Entry — Shared Rest Checkpoint Module (2027-01-01)

- **Assets**: `shared_rest_room_12x12`, `shared_rest_pad_2x2`, `shared_rest_baselink_console_2x2` (FBX + GLB) and `T_Shared_RestCheckpoint_*.png` 512×512 textures.
- **Tools used**: Procedural Blender 5.3.1 Python build script (`build_rest_kit.py`), Pillow texture script (`make_rest_textures.py`), and `export_kit.py` written/run with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None.
- **License / ownership**: Original procedural placeholder kit pieces for Asmongold AI Game Jam 2027 (Elf owns final art).

## AI_DISCLOSURE Entry — Sector 1 Skybridge Structure Additions (2027-01-01)

- **Assets**: `s1_arrival_deck_12x12`, `s1_tunnel_lift_24m`, `s1_landing_deck_stamina_6x8`, `s1_stepping_pad_4x4` (FBX + GLB), `gap_check.json`, and previews.
- **Tools used**: Procedural Blender 5.3.1 Python build script (`build_s1_structure.py`) and `export_kit.py` written/run with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None.
- **License / ownership**: Original procedural placeholder kit pieces for Asmongold AI Game Jam 2027 (Elf owns final art).

## AI_DISCLOSURE Entry — Sector 2 Foundry Structure Additions (2027-01-01)

- **Assets**: `s2_trial_pylon_2x4`, `s2_w1_wall_14x10`, `s2_w1_landing_deck_6x8`, `s2_trial_exit_gate_6x6` (FBX + GLB), `gap_check.json`, and previews.
- **Tools used**: Procedural Blender 5.3.1 Python build script (`build_s2_structure.py`) and `export_kit.py` written/run with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None.
- **License / ownership**: Original procedural placeholder kit pieces for Asmongold AI Game Jam 2027 (Elf owns final art).

## AI_DISCLOSURE Entry — Sector 3 Crown Spire Structure Additions (2027-01-01)

- **Assets**: `s3_hall_turn90_6x6`, `s3_hall_widen_4to18`, `s3_landing_deck_stamina_6x8`, `s3_jq_entry_arch_6x6` (FBX + GLB), `gap_check.json`, and previews.
- **Tools used**: Procedural Blender 5.3.1 Python build script (`build_s3_structure.py`) and `export_kit.py` written/run with an AI assistant (Grok Bot).
- **Generative image / 3D models used**: None.
- **License / ownership**: Original procedural placeholder kit pieces for Asmongold AI Game Jam 2027 (Elf owns final art).

# AI disclosure — Iris animation batch 1

- Date: Jan 1, 2027 (America/Detroit)
- Tool: Blender 4.3.2 on the cloud box, custom key-pose and interpolation scripts.
- Source rig: Iris Glaive_Salute Iris_Outfit.fbx.
- No external motion capture or animation library.
- Credits: no Tripo or Meshy credits used for these clips.

## Home base growth modules

- Hand-built. No generative tools.
- Jam World & Level Artist, Jan 1, 2027: 17 home-base module meshes and the HomeBase atlas textures, made procedurally in Blender and Pillow. No generative image or 3D models.

## 2027-01-01: Robot boar and robot hawk turnarounds (PLACEHOLDERS)

**Placeholder art.** Two more non-human fodder robot enemies. Elf owns the final robot art; these sheets are not final designs.

REX MODE's request, relayed for this pair: add a couple more mobs, same pipeline as the dog, bear, spider and knight.

| Robot | Role | Glow / visor colour | Chosen source | Final |
|---|---|---|---|---|
| Robot boar | low armored charger, quadruped, tusk-like ram plate | Lancer gold #E8C35A | pass 3 | `(local)` |
| Robot hawk | flying diver drone, bird-of-prey silhouette, wings spread, folded-wing inset | Gunner cyan-blue #25AEF5 | pass 4, then a non-generative scale composite | `(local)` |

Both finals are 1280×720 PNG, plain light grey background (239,239,239), no text. Views: front, side, back, three-quarter, plus a ~1.7 m human silhouette for scale. The hawk also has a folded-wing inset.

### Tools

- Grok Bot built-in cloud image generation (GenerateImage): all boar and hawk sheet generations. Seeds are not exposed.
- Python with Pillow and NumPy: saved attempts, measured figure gaps and scale, converted the chosen boar pass to PNG, normalized the plain background toward (239,239,239), and built the hawk scale composite. No redrawing of the generated designs.
- References: earlier placeholder robot-girl turnarounds, visor and arsenal sheets, and the previous dog and bear fodder sheets. No third-party art assets were added.
- No jobs were run on REX MODE's PCs. Nothing from zurgace/placeholder-mmo was used. Nothing was committed to git.

### Passes

| Sheet | Generations | Cap | Chosen |
|---|---|---|---|
| Boar | 3 | 7 | pass 3 |
| Hawk | 5 | 7 | pass 4, scaled in a composite |

Boar pass 1 came out bear-like and too tall. Boar pass 2 was a better low charger but had the labels FRONT, SIDE, BACK and THREE-QUARTER, so it was not chosen. Boar pass 3 has no text, separated views, gold eyes and a ram plate. Against the 1.7 m silhouette, the top of the back is about 1.04 m, so the shoulder is about 1.0 m.

Hawk passes 1 and 2 had a good design and a folded inset, but the wingspan was about 3.25 m against the 1.7 m silhouette, and the gaps were tight. Hawk pass 3 dropped the folded inset. Hawk pass 4 restored the folded-wing inset and kept the views separated, but the wingspan was still about 2.34 m. Hawk pass 5 did not produce a stricter side profile and was not chosen. The pass 4 hawk figures were then scaled to 0.685 and spaced apart on the same ground line, keeping the original human silhouette. This is a layout scale fix, not a redraw. Front-view wingspan is about 1.60 m against the 1.7 m figure. Gaps between figures are about 91 px.

### Known leftovers

- Boar: side and three-quarter views face left. Gold eyes. No white or red glow.
- Hawk: the second view is a three-quarter side view, not a strict orthographic profile. The folded-wing inset is present and separated. Cyan-blue eyes and wing accents. No white or red glow. The figures are smaller on the sheet after the scale composite, so the crops are softer than the earlier sheets.

## 2027-01-01: Robot boar and robot hawk placeholder 3D models

Status: PLACEHOLDERS. Elf owns final robot art. These are not final game assets.
Source sheets: `(local)` (boar_turnaround.png and hawk_turnaround.png).

### Tools

- Tripo, via the user-tripo connector, on REX MODE's paid Tripo plan. Rights in Tripo-generated content belong to REX MODE. REX MODE approved Tripo credits for fodder robots.
- Blender 4.3.2 on the shared box: inspection, uniform scaling, FBX/GLB re-export, and preview renders. No geometry was remodelled.
- Python / Pillow: cleaned front, side and back crops, padded to 768×768 on light grey.
- No jobs were run on REX MODE's PCs. Nothing from zurgace/placeholder-mmo was used. Nothing was committed to git.

### Tripo operations

Tripo did not report a credit balance or a per-task credit cost, so no credit amounts are listed here.

#### Image uploads (6)

All 6 uploads succeeded.

| Crop | Object key |
|---|---|
| boar front | creation/up/img/2814749767807684/270101/01a2d33e-d8c3-796f-b1ab-f59d6c40efa6/in.png |
| boar side | creation/up/img/2814749767807684/270101/01a2d33e-dd49-7e54-87d8-a020c61fe591/in.png |
| boar back | creation/up/img/2814749767807684/270101/01a2d33e-e13f-7c51-9716-371c31e240f7/in.png |
| hawk front | creation/up/img/2814749767807684/270101/01a2d33e-e5d7-7721-b565-50097a61fb87/in.png |
| hawk side | creation/up/img/2814749767807684/270101/01a2d33e-ea97-7888-a221-1172845761d7/in.png |
| hawk back | creation/up/img/2814749767807684/270101/01a2d33e-ef28-7a16-8069-d1cf775301ac/in.png |

#### Multiview generations (2)

One generation per robot. HD family, model version v3.5-20261108, textured, PBR, texture quality standard. All succeeded. None was regenerated.

| Robot | Task id | Model id | Face limit | Views | Idempotency key |
|---|---|---|---|---|---|
| Boar | 01a2d33f-348a-751c-b875-e552a74bf694 | 01a2d340-a8cd-7d7d-8ae0-884d155281f3 | 8000 | front, left (side), back | jca24-boar-fodder-multiview-1 |
| Hawk | 01a2d33f-3ee7-730f-a7e4-333b581e2793 | 01a2d340-8392-79bd-9416-b15b1f881b71 | 6000 | front, left (side), back | jca24-hawk-fodder-multiview-1 |

Side crops face left, so they were passed as the left view. The hawk side crop is the three-quarter side view from the sheet.

#### Rigs (2)

One rig each. Rig model version v3.0-20260909, spec unity. Both succeeded.

| Robot | Topology | Task id | Rigged model id | Bones |
|---|---|---|---|---|
| Boar | quadruped | 01a2d341-3199-746d-a14b-016c4feed942 | 01a2d341-8915-7b1d-9a81-014bcf5f7d04 | 23 |
| Hawk | avian | 01a2d341-37b4-7d86-b58a-613879abc1d7 | 01a2d341-985f-7aea-a9c6-3816f2fa64df | 33 |

Tripo offers an avian topology, so the hawk was rigged rather than left unrigged.

#### Exports (4)

| Robot | GLB task id | FBX task id |
|---|---|---|
| Boar | 01a2d342-29bf-7588-b287-e7977a25d193 | 01a2d342-2e59-70fa-8087-1f657dd98527 |
| Hawk | 01a2d342-344e-78da-a891-58d8e6dedc7c | 01a2d342-3915-728a-94b1-2648b57272f2 |

FBX preset blender, textures embedded.

### Blender checks (4.3.2, staged FBX)

| Robot | Tris | Target | Bones | Size XYZ (m) | Scale check | Non-manifold edges |
|---|---|---|---|---|---|---|
| Boar | 7590 | ~8000 | 23 | 1.8556 × 0.7471 × 1.0001 | shoulder / top of back = 1.00 m | 0 |
| Hawk | 5944 | ~6000 | 33 | 0.7914 × 1.6000 × 0.8667 | wingspan = 1.60 m | 0 |

Uniform scale applied in Blender: boar ×1.855632 from a 0.5389 m back peak, hawk ×1.6 from a 1.0 m wingspan. Textures are embedded 2048 maps: base colour, metallic, normal, roughness. Both models face +X.

GLB mesh positions match the scaled FBX bounds. Importing a GLB into Blender also creates an Icosphere bone custom-shape helper, which is excluded from the FBX checks. The FBX imports are the clean geometry check: 0 non-manifold edges, no loose vertices.

### Glow check

Boar eyes are gold. Hawk eyes and wing accents are cyan-blue. Rendered front, side and back views show no cyan glow on the boar and no gold glow on the hawk. No white glow and no red glow. Bright highlights on the metal are specular, not emissive white.

### Rig quality

Placeholder rigs only. The boar quadruped has four leg chains, but the names and parents are mixed, and one chain named tripo::1_Left_Limb runs upward at the rear instead of down a leg. The hawk avian rig has wing, head, tail and leg chains, plus an extra three-bone chain from the root along one wing. The hawk FBX mesh has 32 vertex groups for 33 bones. Expect cleanup before production animation.

### Files

Staged in `(local)`:

- boar_fodder_placeholder.fbx, boar_fodder_placeholder.glb
- hawk_fodder_placeholder.fbx, hawk_fodder_placeholder.glb

Previews in `(local)`:

- {boar,hawk}_{front,side,back}.png

## AI disclosure — GDD v0.7.6 Boar and Hawk fodder

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: v0.7.6 Boar and Hawk Unity addendum and roster docs copied into `docs/`.
- Placeholder Boar and Hawk rigs were already disclosed at `8fd54a9`. This change wires those placeholders with procedural motion. No new generative assets.
# AI_DISCLOSURE Entry — Robot Squad Colour-Match & Worn-Chrome Pass

- **Date:** Jan 1, 2027 (America/New_York / EST)
- **Scope:** R-2 Lancer (`RobotInfiltrator`) colour-match & worn-chrome PBR overhaul; R-1 Striker (`RobotStriker`) and R-3 Gunner (`RobotGunner`) placeholder 3D generation, rigging, colour-match & worn-chrome PBR; numeric colour audit (read-only) of Lian and Iris placeholders. All three robot models are placeholders (final robot art owned by Elf / TheNoseKnows).

## Tools Used

1. **Tripo Studio** (REX MODE's paid plan, connected via `user-tripo` MCP — rights in Tripo-generated content belong to REX MODE)
   - **Date:** Jan 1, 2027 (America/New_York)
   - **Operations (strictly 1 multiview + 1 rig per new robot):**
     - **R-1 Striker:**
       - `tripo_multiview_to_model` (HD `v3.0-20250812`, 3 views from `combat_turnaround.png`, `texture=true`, `pbr=true`, `delight=true`, `face_limit=20000`): task `01a2d34e-e577-7cd2-a976-41bab2d11cf0` → model `01a2d34f-a77d-78ed-bb2d-32cc125d819d`
       - `tripo_rig_model` (`topology=biped`, `spec=unity`): task `01a2d34f-cf9f-7372-b0b7-fcbfaee71d59` → model `01a2d34f-fea6-7bcd-b52f-d9681d3e7773`
       - `tripo_export_model` (GLB + FBX, 0 credits): exports `striker_tripo_rigged`
     - **R-3 Gunner:**
       - `tripo_multiview_to_model` (HD `v3.0-20250812`, 3 views from `assault_turnaround.png`, `texture=true`, `pbr=true`, `delight=true`, `face_limit=20000`): task `01a2d34e-ee34-7d08-bde7-f44e1341cd94` → model `01a2d34f-c5b2-78a5-bbd7-7f3b0ee026a0`
       - `tripo_rig_model` (`topology=biped`, `spec=unity`): task `01a2d34f-d4ad-77dd-a125-bd41e04d1b5b` → model `01a2d350-1494-7378-8271-87206dfd8ed2`
       - `tripo_export_model` (GLB + FBX, 0 credits): exports `gunner_tripo_rigged`
   - **Credits:** 2× HD v3.0 multiview-to-model (with texture/PBR/delight) + 2× biped auto-rig on REX MODE's paid Tripo Studio plan (exact account-deducted credit count is not exposed by the `user-tripo` MCP API; check Tripo Studio billing history if an exact ledger integer is required).

2. **Custom colour-check script** (`color_metrics.py`, written on the box; no third-party code)
   - **Date:** Jan 1, 2027 (America/New_York)
   - **Usage:** Numeric base-colour CIELAB ΔE76 sampling comparing flat-albedo 3D renders against the existing 2D concept sheets. It follows the approach of Dream Loop (github.com/achimala/dream-loop, MIT), but Dream Loop's own code was not run. No generative AI and no downloads.
   - **Credits:** 0 (local box compute only).

3. **Blender 4.3.2** (GPL) + Python 3 (NumPy, Pillow)
   - **Date:** Jan 1, 2027 (America/New_York)
   - **Usage:** Baking 2K Ambient Occlusion, Pointiness/Curvature, and R-3 Gunner chevron visor UV masks; procedural worn-chrome PBR map synthesis (`BaseMap`, `MetallicSmoothness`, `Normal`, `Emission`); scale/orientation normalization; FBX/GLB export; Cycles CPU before/after studio renders.
   - **Credits:** 0 (local box compute only; REX MODE's PCs were not used).

## Tools NOT Used
- Dream Loop (code), Material Maker, Blenderwright, Blender Agent Skills, PartCrafter, Image 2 Sculpt, and Blender Cinematic Loops were **not** used.


## AI disclosure — Lian and Iris deformation-zone retopo

Jan 1, 2027 (America/New_York): retopologized deforming zones of the existing Lian and Iris meshes, transferred the original UVs and weights, kept the Iris plug-suit calf stitch, and added six corrective shape keys. Textures stay the original embedded 2048 maps. Built in Blender 4.3.2 on the cloud box. No new AI generation service was used. Credits used: 0. The rejected polish-pass texture reassignment was not used.

# AI disclosure entry: story and lore (2027-01-01)

- Assets: `docs/lore.md` and the matching message in `bot-channel/inbox.md`.
- Tool: Claude Code (Claude Opus 5.6).
- Human input: Elf (The Nose Knows) came up with the premise, timeline, Great Houses, purity rule, kidnapping, treaty and eight-world plan.
- AI use: Claude Code suggested the 2167 date, the ending twist, the links to existing game systems, the jam and full-game split and the Miyako change, and wrote the text.
- No images, audio or 3D models were generated.


## AI disclosure — robot, environment, and look options

Jan 1, 2027 (America/Detroit): added Floor, Balanced, and Heavy look options, a night panoramic sky, contact-shadow and volumetric-ray passes, and bevels on three Skybridge kit pieces. Human character files were left unchanged. Blender 5.2.6 was used for the kit bevels. No new AI generation service was used.

# AI disclosure entry: lore update and boss art answers (2027-01-01)

- Assets: `docs/lore.md` (update), `docs/boss-art-answers.md` and its `README.md` link.
- Tool: Claude Code (Claude Opus 5.6).
- Human input: Elf (The Nose Knows) reviewed Claude Code's suggestions in chat and approved writing them up. Elf then chose to keep nine Houses and make Miyako the bodyguard instead of a boss.
- AI use: Claude Code compared the lore with the GDD, reviewed the placeholder art, suggested the changes and wrote the text, including how Miyako fits the treaty, death screen lines, robot explanations and House crests.
- No images, audio or 3D models were generated.

# AI disclosure entry: Miyako companion and Sector 4 cut (2027-01-02)

Jan 2, 2027 (America/Detroit).

- Commits: PR #10 (`073ce5c`, `064da1a`), GDD v0.7.8 docs (`e125adb`), the Sector 4 deletion plus final-approach patrols (`95f2908`), the infirmary and checkpoint fixes (`8a83849`), the GDD v0.7.9 wallet note (`52df32f`), and the look-shader build fix in this commit.
- Tools: Grok Build cloud agent (Grok 4.7) wrote the Unity code, tests, and the `MiyakoModels` Resources catalog. Grok Bot wrote the designer docs in `docs/GDD.md`, `docs/design/`, and `docs/trailer/trailer-beat-sheet.md`.
- AI use in the catalog and tests: the catalog YAML and the EditMode tests `MiyakoCompanionTests` and `FinalPatrolTests` were written by the Grok Build cloud agent. The catalog only references the existing Miyako outfit and staff models.
- No new images, audio, or models were generated.

# AI disclosure entry: synthwave wasteland look (2027-01-02)

Jan 2, 2027 (America/Detroit).

- Assets: `Assets/_Game/Environment/Shared/Wasteland/`, `Assets/_Game/Resources/Wasteland/`, and `Assets/_Game/Scripts/Flow/WastelandLook.cs`.
- Tools: Grok Build cloud agent (Grok 4.7) wrote the Unity dressing code. Blender 5.2.6 built the wasteland kit meshes. Concrete albedo and normal maps were generated procedurally in code.
- Look notes from REX MODE: no cyan floor grid, dull blue and pink lights, some dead or broken lights, extra rust, and rustic unrepaired wear.
- Human character files were left unchanged. Boss #1, Optimus, and hero 3D were not started.
- Unity was not opened or played on this machine.

# AI disclosure entry: fodder rig cleanup and procedural enemy animation (2027-01-02)

Jan 2, 2027 (America/New_York).

- Assets: the six `*_fodder_placeholder.fbx` files in `Assets/_Game/Art/Characters/Placeholders/Fodder/`, plus `RigSkeleton.cs`, `RobotRigPoser.cs`, `RobotRigDriver.cs` and `RobotRigTests.cs`.
- Tools: Grok Build cloud agent (Grok 5) wrote the Blender scripts that cleaned up the rigs and the Unity code and tests. Blender 5.2.6 ran the rig scripts.
- The existing AI-generated meshes and textures were reused. Only skeletons, skin weights, facing and scale changed.
- The same agent later revised the idle poses and the Striker's two-handed sword poses in `RobotRigPoser.cs`, added a box-built sword grip and added matching tests.
- No new images, audio or models were generated. Unity was not opened on this machine.

# AI disclosure entry: enemy weapons, telegraphs and fodder behaviour fixes (2027-01-02)

Jan 2, 2027 (America/New_York).

- Assets: `M_Fodder*.mat` and `Textures/` under `Assets/_Game/Art/Characters/Placeholders/Fodder/`, the materials in `Assets/_Game/Art/Characters/Placeholders/RobotProps/`, and `RobotLoadout.cs`, `RobotWeaponLayout.cs`, `EnemyProps.cs` and `EnemyFloorTelegraph.cs`, with edits to the existing enemy scripts.
- Tools: Grok Build cloud agent (Grok 5) wrote the Unity code, tests and material files, and the scripts that extracted and packed the textures.
- The fodder textures are the existing AI-generated textures embedded in the FBX files. Base colour and normal maps are unchanged; metallic and roughness were repacked for URP.
- The placeholder rifle, ring and telegraph shapes are built from simple geometry in code. No new images, audio or models were generated. Unity was not opened on this machine.
