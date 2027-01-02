# Dog fodder placeholder

Placeholder rig for the dog fodder robot. The rig is placeholder quality, not final art. Elf owns the final art.

Cleaned 21-bone quadruped rig: `Root` > `Hips` > `Spine` > `Chest` > `Neck` > `Head`, with three bones per leg (`FrontLeg_L_Upper`, `_Lower`, `_Foot`, and the same for `FrontLeg_R`, `RearLeg_L`, `RearLeg_R`), plus `Tail_1` to `Tail_3`. Stray rear-leg weights on a front foot were removed. The model is 0.8 m tall. The model faces Unity +Z. Mesh and textures are unchanged.

## Files

- `dog_fodder_placeholder.fbx` — rigged placeholder. Import as Generic.
- Original GLB (before rig cleanup) and preview renders: `concept-art/placeholders/2027-01-01/fodder-robots/3d/`
- Turnaround: `concept-art/placeholders/2027-01-01/fodder-robots/dog_turnaround.png`

Wired into hallway squads as a placeholder visual. There are no animation clips: `RobotRigDriver` poses the bones from the enemy's combat state. Keep Optimize Game Objects and Strip Bones off in the importer.

In game the model uses `M_FodderDog.mat`, a URP Lit material assigned through `Resources/FodderModels.asset`. `Textures/dog_BaseMap.jpg` and `Textures/dog_Normal.jpg` are copied unchanged from the textures embedded in the FBX. `Textures/dog_MetallicSmoothness.png` packs the embedded metallic and roughness maps at 1024x1024 (R = metallic, A = smoothness).
