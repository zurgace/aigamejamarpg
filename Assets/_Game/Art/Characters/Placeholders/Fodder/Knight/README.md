# Knight fodder placeholder

Placeholder rig for the knight fodder robot. The rig is placeholder quality, not final art. Elf owns the final art.

The knight biped keeps its 67 bones including fingers. The Humanoid mapping is clean enough for a placeholder avatar. Extra twist, eye, and end bones stay unmapped. The sword and gripping fingers are bound to `Right_Hand`, and the model is centred on its hips. The model faces Unity +Z. Mesh and textures are unchanged.

## Files

- `knight_fodder_placeholder.fbx` — rigged placeholder. Import as Humanoid.
- Original GLB (before rig cleanup) and preview renders: `concept-art/placeholders/2027-01-01/fodder-robots/3d/`
- Turnaround: `concept-art/placeholders/2027-01-01/fodder-robots/knight_turnaround.png`

Wired into hallway squads as a placeholder visual. There are no animation clips: `RobotRigDriver` poses the bones from the enemy's combat state. Keep Optimize Game Objects and Strip Bones off in the importer.

In game the model uses `M_FodderKnight.mat`, a URP Lit material assigned through `Resources/FodderModels.asset`. `Textures/knight_BaseMap.jpg` and `Textures/knight_Normal.jpg` are copied unchanged from the textures embedded in the FBX. `Textures/knight_MetallicSmoothness.png` packs the embedded metallic and roughness maps at 1024x1024 (R = metallic, A = smoothness).
