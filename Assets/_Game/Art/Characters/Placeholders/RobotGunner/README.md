# Robot Gunner 3D Placeholder (R-3 Gunner)

Tripo HD v3.0 multiview-to-3D placeholder for **R-3 Gunner** (final art owned by Elf), generated from `assault_turnaround.png` and colour-matched to `assault-robot_r3_pick.jpg` + spec cyan-blue `#25AEF5` with a 2K worn-chrome Unity URP PBR texture set.

- **Mesh & Rig:** 19,868 tris, 67-bone Tripo Unity Humanoid rig, 1.90 m tall, Unity +Z forward.
- **Textures (2048x2048):** `Textures/gunner_BaseMap.png`, `Textures/gunner_MetallicSmoothness.png` (R=Metallic, A=Smoothness, Linear), `Textures/gunner_Normal.png` (OpenGL), `Textures/gunner_Emission.png` (cyan-blue `#25AEF5` chevron visor).
- **Import:** Set Rig → Humanoid on `gunner_rigged.fbx`. Let Unity generate `.meta` files.

In game, `RobotRigDriver` poses the bones procedurally from the enemy's combat state. `RobotLoadout` gives it a placeholder Longspur Projector rifle built from boxes, held in both hands. Shots and the beam sight start at the muzzle. Telegraphs show on the rifle and an overhead marker.
