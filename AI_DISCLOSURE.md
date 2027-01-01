# AI disclosure

## 2026-12-31 character style tests

Generated locally with `stable-diffusion.cpp` (`sd-cli`), through `image-run.sh` so only one image job ran at a time. No style LoRA.

### Front views

- Model: Anima Aesthetic v1.1 (`anima-aesthetic-v1.1.safetensors`)
- Text encoder: `qwen_3_06b_base.safetensors`
- VAE: `qwen_image_vae.safetensors`
- Settings: 30 steps, CFG 4.5, euler, 832×1216
- Seeds: 1–4 for each of the three characters
- Prompts: [`concept-art/style-tests/2026-12-31/prompts.txt`](concept-art/style-tests/2026-12-31/prompts.txt)

### Shade pass

- Model: FLUX.3 Image Klein (`flux3-image-klein-Q8_0.gguf`)
- Text encoder: `Qwen3VL-4B-Instruct-Q8_0.gguf`
- VAE: `flux2-vae.safetensors`
- Settings: 8 steps, CFG 1, euler, 832×1216, seed 1
- Second reference: Hero 3 clothes close-up
- Prompts: `woman-navy/shade_prompt.txt`, `woman-silver/shade_prompt.txt`, `man-vest/shade_prompt.txt`

### Picks

- woman-navy: seed 4
- woman-silver: seed 2
- man-vest: seed 3

Notes from the generating session: the shade pass kept the same person and added lighter shadows than Hero 3. The front template was copied from Hero 3 word for word, so the prompts still contained “colonial, 18th century” and “1700s colonial American clothing,” and some fronts picked up colonial costume pieces.
