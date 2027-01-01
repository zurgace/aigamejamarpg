# Unity TODO: Synthwave skybox and floor grid

The shared Synthwave textures are imported under `Assets/_Game/Environment/Shared/Synthwave/`. Sector 1's scene does not reference these texture names yet. Skybox and grid wiring stays a Unity TODO.

Unity TODO:
- Create `M_Synthwave_Skybox` from `T_Synthwave_Skybox_1024.png` and assign it in Lighting, as described in `Assets/_Game/Environment/Shared/Synthwave/SHARED_SETUP_NOTES.md`.
- Apply the floor grid with one of the two options below. Do not cover white or red telegraphs.

## Option A: URP Lit material swap

1. Traversal lanes (`M_Synthwave_FloorGrid_Lit`): Shader `Universal Render Pipeline/Lit`, Surface Opaque.
   - Base Map: `T_Synthwave_Grid_Cyan_Albedo.png` (Tiling `0.5, 0.5` per 1 m UV or `1, 1` per 2 m tile)
   - Emission ON, Emission Map `T_Synthwave_Grid_Cyan_Emission.png`, HDR Color `(1.15, 1.15, 1.15)`
   - Smoothness `0.18`
2. Combat arenas and squad pockets (`M_Synthwave_FloorGrid_CombatDim`): duplicate the above, swap the Emission Map to `T_Synthwave_Grid_Cyan_CombatDim_Emission.png` with HDR Color `(0.85, 0.85, 0.85)`.

## Option B: decal or unlit overlay

1. URP Decal Projector: material using `Shader Graphs/Decal` or built-in `Universal Render Pipeline/Decal`, Base Map `T_Synthwave_Grid_Cyan_Decal_Alpha.png`. Opacity `0.75` on traversal hallways, `0.25` over combat arenas and squad pockets.
2. Plain Unlit Overlay Quad, if the URP Decal Renderer Feature is disabled on Low: `Universal Render Pipeline/Unlit`, Surface Transparent, Base Map `T_Synthwave_Grid_Cyan_Decal_Alpha.png`, Base Color alpha `0.65` traversal / `0.25` combat. Place `0.008 m` above the floor. Keep telegraph decals at `0.02 m` (render queue `3000+`) so telegraphs render above the grid.
3. Optional radial attenuation: multiply grid opacity by `T_Synthwave_Grid_CombatMask.png` over circular arenas (S2 28 m, S3 48 m).
