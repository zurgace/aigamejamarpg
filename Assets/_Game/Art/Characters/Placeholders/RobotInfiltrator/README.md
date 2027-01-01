# Robot Infiltrator 3D placeholder

Meshy image-to-3D placeholder for R-2 Lancer (infiltrator). About 20k tris, one 2K texture, Meshy auto-rig (Humanoid-compatible, 28 bones, no fingers), walk/run clips.

## Files

- `infiltrator_rigged.fbx` — rigged character
- `infiltrator_rigged.glb` — same rigged character
- `infiltrator_walk.fbx` — walk clip
- `infiltrator_run.fbx` — run clip
- `infiltrator_walk_texture.png` — 2K base-color texture

Preview renders: `concept-art/placeholders/2027-01-01/3d/infiltrator/`

## Known issues

- Trim is white, not gold.
- Body is mid-grey (recolor pending).

## Import notes

Set Rig → Humanoid on all three FBX files. Use the `infiltrator_rigged.fbx` avatar for the walk and run clips. Unity will generate ModelImporter `.meta` files; do not hand-write them.
