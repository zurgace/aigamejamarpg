# AI Disclosure Entry — Sector 2 Foundry Modular 3D Kit

- **Date:** 2027-01-01
- **Deliverable:** `sector2/kit3d/` (50 modular 3D pieces, procedural 1024×512 PBR atlas, Blender source, FBX/GLB exports, headless previews, documentation)
- **Tools used:**
  - **Blender 5.3.1** (headless, on the agent Linux box only) for procedural mesh generation, UV and UV2 lightmap unwrapping, LOD/COL generation, FBX/GLB export and Cycles preview renders.
  - **Python 3 + Pillow** for the procedural atlas textures, preview labels and the lineup sheet.
  - **AI assistant (Grok Bot, Jam World & Level Artist)** wrote the Blender Python build, texture, verification and preview scripts and the documentation.
- **Generative 3D tools:** none. No Meshy, no Tripo, no AI mesh generation.
- **Image models:** none used for this kit. No Anima or Klein renders.
- **External or licensed assets:** none.
- **Prior assets reused:** none. Nothing from `zurgace/placeholder-mmo`. Sector 1 kit conventions (naming, pivots, atlas layout, export pipeline) were followed, but its geometry and textures were not copied.
- **References consulted:** GDD v0.6.3, `docs/design/sector2-greybox-spec.md`, `docs/design/boss-sector2-iris.md` (claude-mode `fb7053a`), Sector 1 kit README and pipeline README, Sector 2 concept art for palette only.

## Dash calculation fix (2027-01-01)
- An AI assistant (Grok Bot, Jam World & Level Artist) corrected the numeric dash simulation in `source/gap_check.py`, `gap_check.json` and `NOTES.md` using Python 3 on the agent Linux box.
