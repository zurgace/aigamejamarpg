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
