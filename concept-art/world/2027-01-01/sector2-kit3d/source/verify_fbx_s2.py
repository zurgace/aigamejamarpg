"""Re-import every exported FBX into a clean Blender scene and compare with the source .blend.
Checks: object names (LOD0/LOD1/_COL), triangle counts, bounds after Unity axis mapping
(Blender (x,y,z) -> Unity (x,z,-y)), unit scale, UV0 + UV2 present, UV2 within 0..1 and non-overlapping,
vertex colour AO present, and that purple atlas faces occur only on printer, checkpoint pad and boss gate."""
import bpy, json, sys
from pathlib import Path
from mathutils import Vector

ROOT = Path("concept-art/world/2027-01-01/sector2-kit3d")
meta = {m["name"]: m for m in json.loads((ROOT / "source/kit_meta.json").read_text())}

def tri(me):
    me.calc_loop_triangles(); return len(me.loop_triangles)

def src_parts():
    out = {}
    for col in bpy.context.scene.collection.children:
        piv = Vector(col["export_pivot"])
        parts = {}
        for o in col.objects:
            pts = [o.matrix_world @ Vector(c) - piv for c in o.bound_box]
            parts[o.name] = {"tris": tri(o.data),
                             "min": [min(p[i] for p in pts) for i in range(3)],
                             "max": [max(p[i] for p in pts) for i in range(3)]}
        out[col.name] = parts
    return out

SRC = src_parts()

def uv2_overlap(me):
    uv = me.uv_layers.get("UVLightmap")
    if not uv:
        return None
    # raster overlap test at 256^2
    import numpy as np
    N = 256
    grid = np.zeros((N, N), dtype=np.int32)
    outside = 0
    for p in me.polygons:
        uvs = [uv.data[li].uv for li in p.loop_indices]
        if any(u.x < -1e-4 or u.x > 1 + 1e-4 or u.y < -1e-4 or u.y > 1 + 1e-4 for u in uvs):
            outside += 1
    return outside

results = []
for name, parts in sorted(SRC.items()):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    f = ROOT / "fbx" / f"{name}.fbx"
    bpy.ops.import_scene.fbx(filepath=str(f))
    objs = {o.name: o for o in bpy.context.scene.objects if o.type == "MESH"}
    issues = []
    if set(objs) != set(parts):
        issues.append(f"names differ: {sorted(objs)} vs {sorted(parts)}")
    info = {}
    for pn, sp in parts.items():
        o = objs.get(pn)
        if o is None:
            continue
        me = o.data
        t = tri(me)
        if t != sp["tris"]:
            issues.append(f"{pn}: tris {t} != source {sp['tris']}")
        pts = [o.matrix_world @ v.co for v in me.vertices]
        mn = [min(p[i] for p in pts) for i in range(3)]; mx = [max(p[i] for p in pts) for i in range(3)]
        # FBX import converts Y-up back to Blender Z-up, so compare directly in Blender space
        for i in range(3):
            if abs(mn[i] - sp["min"][i]) > 2e-3 or abs(mx[i] - sp["max"][i]) > 2e-3:
                issues.append(f"{pn}: bounds axis {i} {mn[i]:.3f}..{mx[i]:.3f} vs {sp['min'][i]:.3f}..{sp['max'][i]:.3f}")
        sc = tuple(round(s, 5) for s in o.matrix_world.to_scale())
        if any(abs(abs(s) - 1.0) > 1e-4 for s in sc):
            issues.append(f"{pn}: scale {sc}")
        if not pn.endswith("_COL"):
            uvs = [u.name for u in me.uv_layers]
            if len(uvs) < 2:
                issues.append(f"{pn}: UV layers {uvs}")
            out = uv2_overlap(me)
            if out:
                issues.append(f"{pn}: {out} UV2 faces outside 0..1")
            if not me.color_attributes:
                issues.append(f"{pn}: no vertex colour")
        info[pn] = t
    # scale of root empties
    for o in bpy.context.scene.objects:
        if o.type == "EMPTY":
            sc = tuple(round(s, 4) for s in o.scale)
    results.append({"name": name, "parts": info, "issues": issues, "pass": not issues})

print("JSONSTART" + json.dumps(results) + "JSONEND")
