# Hawk fodder placeholder

Placeholder rig for the hawk fodder robot. The rig is placeholder quality, not final art. Elf owns the final art.

The hawk is a cyan-blue #25AEF5 flying diver. Rebuilt 19-bone avian rig: `Root` > `Body` > `Chest` > `Neck` > `Head`, three bones per wing (`Wing_L_Upper`, `_Lower`, `_Tip`), `Tail_1`, `Tail_2` and three bones per leg (`Leg_L_Upper`, `_Lower`, `_Foot`). The duplicate wing chain was merged. In game it is scaled to a 1.6 m wingspan. The model faces Unity +Z. Mesh and textures are unchanged.

## Files

- `hawk_fodder_placeholder.fbx` — rigged placeholder. Import as Generic.
- Original GLB (before rig cleanup) and preview renders: `concept-art/placeholders/2027-01-01/fodder-robots/3d/`
- Turnaround: `concept-art/placeholders/2027-01-01/fodder-robots/hawk_turnaround.png`

Wired into hallway squads as a placeholder visual. There are no animation clips: `RobotRigDriver` poses the bones from the enemy's combat state. Keep Optimize Game Objects and Strip Bones off in the importer.

In game the model uses `M_FodderHawk.mat`, a URP Lit material assigned through `Resources/FodderModels.asset`. `Textures/hawk_BaseMap.jpg` and `Textures/hawk_Normal.jpg` are copied unchanged from the textures embedded in the FBX. `Textures/hawk_MetallicSmoothness.png` packs the embedded metallic and roughness maps at 1024x1024 (R = metallic, A = smoothness).
