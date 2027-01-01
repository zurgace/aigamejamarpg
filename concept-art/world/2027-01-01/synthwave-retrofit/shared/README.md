# Shared Synthwave Assets — Skybox & Cyan Floor Grid (2027-01-01)

Shared retro-80s Synthwave environment assets for Sectors 1, 2, and 3 (S4 Lantern Ward is owned by Elf and out of scope).
Zero new meshes added (0 extra triangles, 0 new mesh GUIDs).

## Repo-relative paths to commit

| Staged file | Repo target path | Notes |
|---|---|---|
| `Assets/_Game/Environment/Shared/Synthwave/Textures/T_Synthwave_Skybox_1024.png` | Same | 2048×1024 panoramic skybox (High/Medium). Dark indigo zenith → magenta-plum → warm amber horizon, banded retro sun, distant mountains & cyan horizon grid. |
| `Assets/_Game/Environment/Shared/Synthwave/Textures/T_Synthwave_Skybox_512.png` | Same | 1024×512 panoramic skybox (Low quality). Readable banded sun and horizon at 512px. |
| `Assets/_Game/Environment/Shared/Synthwave/Textures/T_Synthwave_Grid_Cyan_Albedo.png` | Same | 512×512 tileable cyan-dominant floor grid on dark navy-indigo `#0F1426`. Zero magenta. |
| `Assets/_Game/Environment/Shared/Synthwave/Textures/T_Synthwave_Grid_Cyan_Emission.png` | Same | 512×512 cyan grid emission for traversal lanes (non-combat). |
| `Assets/_Game/Environment/Shared/Synthwave/Textures/T_Synthwave_Grid_Cyan_CombatDim_Emission.png` | Same | 512×512 combat-dimmed emission (30% intensity) for boss arenas, squad pockets, and telegraph zones. |
| `Assets/_Game/Environment/Shared/Synthwave/Textures/T_Synthwave_Grid_Cyan_Decal_Alpha.png` | Same | 512×512 transparent RGBA cyan grid overlay for URP Decal Projector or plain Unlit Transparent quad. |
| `Assets/_Game/Environment/Shared/Synthwave/Textures/T_Synthwave_Grid_CombatMask.png` | Same | 512×512 radial combat dim mask (0.25 center → 1.0 perimeter) for arena shader/decal attenuation. |
| `Assets/_Game/Environment/Shared/Synthwave/SHARED_SETUP_NOTES.md` | Same | Unity URP 6000.7.1f1 setup guide (skybox, shader-graph-free floor grid, Low bloom-OFF fallback). |
| `concept-art/world/2027-01-01/synthwave-retrofit/shared/previews/shared_skybox_and_grid_sheet.png` | Same | Visual contact sheet of 1024/512 skyboxes and all 5 grid textures. |
| `concept-art/world/2027-01-01/synthwave-retrofit/shared/AI_DISCLOSURE_entry.md` | Append to `AI_DISCLOSURE.md` | Disclosure entry. |

## Colour & Readability Rules Enforced
- **Cyan-dominant floor grid**: `#22D6EC` major / `#125C76` minor lines on `#0F1426` dark navy-indigo. **Zero magenta on combat floors.**
- **Sunset on skybox only**: warm amber-orange `#EC9844` / `#F6D460` stays strictly in the skybox behind the play space; never projected onto combat floors.
- **Telegraph colour lock**: no pure white `#FFFFFF` and no telegraph red `#E0402F` anywhere in the skybox or grid textures. Purple `#8E5BD8` is unused here (reserved for interactables).
- **Low-quality bloom-OFF fallback**: grid lines have high albedo contrast (`#22D6EC` on `#0F1426`) and crisp 3px cores so they read cleanly with Post-Processing Bloom completely disabled.
