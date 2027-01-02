# Spider fodder placeholder

Placeholder rig for the spider fodder robot. The rig is placeholder quality, not final art. Elf owns the final art.

Rebuilt 30-bone octopod rig: `Root` > `Body`, with `Head`, `Fang_L`, `Fang_R`, `Abdomen` and eight three-bone legs named `Leg1_L_Upper` (front left) to `Leg4_R_Foot` (rear right). The model faces Unity +Z. Mesh and textures are unchanged.

## Files

- `spider_fodder_placeholder.fbx` — rigged placeholder. Import as Generic.
- Original GLB (before rig cleanup) and preview renders: `concept-art/placeholders/2027-01-01/fodder-robots/3d/`
- Turnaround: `concept-art/placeholders/2027-01-01/fodder-robots/spider_turnaround.png`

Wired into hallway squads as a placeholder visual. There are no animation clips: `RobotRigDriver` poses the bones from the enemy's combat state. Keep Optimize Game Objects and Strip Bones off in the importer.

In game the model uses `M_FodderSpider.mat`, a URP Lit material assigned through `Resources/FodderModels.asset`. `Textures/spider_BaseMap.jpg` and `Textures/spider_Normal.jpg` are copied unchanged from the textures embedded in the FBX. `Textures/spider_MetallicSmoothness.png` packs the embedded metallic and roughness maps at 1024x1024 (R = metallic, A = smoothness).
