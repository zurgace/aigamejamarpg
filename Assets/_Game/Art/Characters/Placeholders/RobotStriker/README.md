# Robot Striker 3D Placeholder (R-1 Striker)

Tripo HD v3.0 multiview-to-3D placeholder for **R-1 Striker** (final art owned by Elf), generated from `combat_turnaround.png` and colour-matched to `combat-android_r3_pick.jpg` + spec teal `#1FC79A` with a 2K worn-chrome Unity URP PBR texture set.

- **Mesh & Rig:** 19,960 tris, 67-bone Tripo Unity Humanoid rig, 1.90 m tall, Unity +Z forward.
- **Textures (2048x2048):** `Textures/striker_BaseMap.png`, `Textures/striker_MetallicSmoothness.png` (R=Metallic, A=Smoothness, Linear), `Textures/striker_Normal.png` (OpenGL), `Textures/striker_Emission.png` (teal `#1FC79A` visor).
- **Import:** Set Rig → Humanoid on `striker_rigged.fbx`. Let Unity generate `.meta` files.

In game, `RobotRigDriver` poses the bones procedurally from the enemy's combat state and keeps both hands on the sword in every pose. `RobotLoadout` adds a flat two-handed grip, keeps the body's own colours and shows telegraphs on the blade and an overhead marker.
