# Robot Infiltrator 3D Placeholder (R-2 Lancer)

Placeholder for **R-2 Lancer** (final art owned by Elf). Colour-matched to `infiltrator_final_r2v2.jpg` and spec gold `#E8C35A` with a 2K worn-chrome Unity URP PBR texture set.

- **Mesh & Rig:** 20,000 tris, 28-bone Meshy Humanoid rig (unchanged from original; compatible with existing `infiltrator_walk.fbx` / `infiltrator_run.fbx`).
- **Textures (2048x2048):** `Textures/infiltrator_BaseMap.png`, `Textures/infiltrator_MetallicSmoothness.png` (R=Metallic, A=Smoothness, Linear), `Textures/infiltrator_Normal.png` (OpenGL), `Textures/infiltrator_Emission.png` (gold `#E8C35A`).
- **GUID Preservation:** Overwrite `infiltrator_rigged.fbx`, `infiltrator_rigged.glb`, and `infiltrator_walk_texture.png` in place without replacing existing `.meta` files.

In game, `RobotRigDriver` poses the bones procedurally from the enemy's combat state. `RobotLoadout` gives it a placeholder Returnwheel ring built from boxes, used for its existing moves. Telegraphs show on the ring, an overhead marker and the floor. While cloaked, the body swaps to `RobotProps/M_RobotCloak.mat`.
