"""Check atlas colour usage per piece: purple only on interactables, no telegraph red."""
import bpy, json
from pathlib import Path
HERE = Path(__file__).resolve().parent
imgs = {n: bpy.data.images.load(str(HERE / "textures" / f"s3_kit_atlas_{n}.png")) for n in ("albedo", "emission")}
px = {n: list(im.pixels) for n, im in imgs.items()}
W, H = imgs["albedo"].size
def cell_of(u, v):
    return (min(3, int((u % 1.0) * 4)), min(1, int((v % 1.0) * 2)))
def sample(n, u, v):
    x = min(W - 1, int((u % 1.0) * W)); y = min(H - 1, int((v % 1.0) * H))
    i = (y * W + x) * 4
    return px[n][i:i+3]
def srgb(c):
    return c * 12.92 if c <= 0.0031308 else 1.055 * c ** (1 / 2.4) - 0.055
out = {}
for c in bpy.context.scene.collection.children:
    if not c.name.startswith("s3_"):
        continue
    cells = set(); mats = set(); red = 0; purple = 0
    for o in c.objects:
        if o.type != "MESH" or o.name.endswith("_COL"):
            continue
        mats.update(m.name for m in o.data.materials if m)
        uv = o.data.uv_layers.get("UVMap")
        if not uv:
            continue
        for poly in o.data.polygons:
            mi = poly.material_index
            mname = o.data.materials[mi].name if mi < len(o.data.materials) and o.data.materials[mi] else ""
            us = [uv.data[li].uv for li in poly.loop_indices]
            cu = sum(p.x for p in us) / len(us); cv = sum(p.y for p in us) / len(us)
            if "Bypass" in mname:
                cells.add("bypass_green")
                continue
            cells.add(str(cell_of(cu, cv)))
            r, g, b = [srgb(x) for x in sample("albedo", cu, cv)]
            if r > 0.6 and g < 0.45 and b < 0.4 and r - g > 0.3:
                red += 1
            if b > 0.6 and r > 0.35 and g < 0.5 and b - g > 0.25 and r - g > 0.1:
                purple += 1
    out[c.name] = {"cells": sorted(cells), "materials": sorted(mats), "red_faces": red, "purple_faces": purple}
for k, v in sorted(out.items()):
    print("C", k, v)
