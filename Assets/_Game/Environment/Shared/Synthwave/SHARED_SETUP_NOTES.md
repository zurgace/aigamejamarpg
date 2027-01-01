# Unity URP 6000.7.1f1 Setup Notes — Shared Synthwave Skybox & Floor Grid

No `.meta` files are hand-authored here; let Unity generate GUIDs on import, then wire the slots below.

## 1. Panoramic Sunset Skybox
1. Import `T_Synthwave_Skybox_1024.png` (High/Medium) and `T_Synthwave_Skybox_512.png` (Low).
   - Texture Shape: **2D**, sRGB: **ON**, Wrap Mode: **Repeat (U) / Clamp (V)**, Compression: **Normal Quality** (High/Med) / **Low Quality** (512).
   - On Low quality tier (or via QualitySettings texture mip limit / material swap), use `T_Synthwave_Skybox_512.png`.
2. Create Material `M_Synthwave_Skybox.mat` using built-in shader **`Skybox/Panoramic`**:
   - `Spherical (HDR)` slot: assign `T_Synthwave_Skybox_1024.png`
   - `Mapping`: **Latitude Longitude Layout (Cylindrical)**
   - `Image Type`: **360 Degrees**
   - `Exposure`: `1.0` (keep <= 1.05 so sky never blooms into telegraph red)
   - `Rotation`: rotate per-sector so the retro sun sits behind the forward sightline (+Z in S1 hallway, behind boss backdrop in S2/S3 arenas).
3. Assign `M_Synthwave_Skybox` in **Window → Rendering → Lighting → Environment → Skybox Material**.

## 2. Shader-Graph-Free Floor Grid (URP Lit + Unlit Overlay Fallback)
Choose either option — both require **zero Shader Graph** and hit 60 FPS on RTX 2070 Low/Medium:

### Option A (Cheapest — Plain URP Lit Material Swap on Traversal vs Combat Floors)
1. **Traversal lanes** (`M_Synthwave_FloorGrid_Lit`): Shader `Universal Render Pipeline/Lit`, Surface Opaque:
   - `Base Map`: `T_Synthwave_Grid_Cyan_Albedo.png` (Tiling `0.5, 0.5` per 1m UV or `1, 1` per 2m tile)
   - `Emission`: ON, `Emission Map`: `T_Synthwave_Grid_Cyan_Emission.png`, HDR Color `(1.15, 1.15, 1.15)`
   - `Smoothness`: `0.18` (matte floor prevents glossy reflections from washing out telegraphs)
2. **Combat arenas & squad pockets** (`M_Synthwave_FloorGrid_CombatDim`): Duplicate above, swap `Emission Map` to `T_Synthwave_Grid_Cyan_CombatDim_Emission.png` with HDR Color `(0.85, 0.85, 0.85)`.

### Option B (Zero Mesh Re-UV — URP Decal Projector or Unlit Transparent Overlay)
1. **URP Decal Projector**: Material using `Shader Graphs/Decal` or built-in `Universal Render Pipeline/Decal`, Base Map = `T_Synthwave_Grid_Cyan_Decal_Alpha.png`. Set Opacity = `0.75` on traversal hallways, `0.25` over combat arenas and squad pockets.
2. **Plain Unlit Overlay Quad** (if URP Decal Renderer Feature is disabled on Low): Material `Universal Render Pipeline/Unlit`, Surface **Transparent**, Base Map = `T_Synthwave_Grid_Cyan_Decal_Alpha.png`, Base Color alpha `0.65` (traversal) / `0.25` (combat). Place `0.008 m` above floor; keep telegraph decals at `0.02 m` (render queue `3000+`) so telegraphs always render strictly above the grid.
3. Optional radial attenuation: multiply grid opacity by `T_Synthwave_Grid_CombatMask.png` (0.25 center → 1.0 rim) over circular arenas (S2 28 m, S3 48 m).

## 3. Low-Quality Fallback (Bloom OFF)
- Disable URP Volume **Bloom** on the Low quality profile.
- Because `T_Synthwave_Grid_Cyan_Albedo.png` has bright cyan `#22D6EC` lines baked into albedo against `#0F1426` navy, and all kit emission strips use high-contrast cyan albedo, the Synthwave look stays crisp and readable at 0 bloom cost.
