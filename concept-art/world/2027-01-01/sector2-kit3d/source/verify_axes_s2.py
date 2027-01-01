import bpy, json
from pathlib import Path
ROOT = Path("concept-art/world/2027-01-01/sector2-kit3d")
names = sorted(p.stem for p in (ROOT / "fbx").glob("*.fbx"))
rep = {}
hdr = {}
for n in names:
    b = (ROOT / "fbx" / (n + ".fbx")).read_bytes()
    def prop(key):
        i = b.find(key.encode())
        if i < 0: return None
        j = b.find(b"I", i)
        return int.from_bytes(b[j+1:j+5], "little", signed=True) if j > 0 else None
    hdr[n] = {"UpAxis": prop("UpAxis"), "FrontAxis": prop("FrontAxis"), "CoordAxis": prop("CoordAxis"), "UnitScaleFactor": prop("UnitScaleFactor")}
rep["fbx_headers_unique"] = sorted({json.dumps(v, sort_keys=True) for v in hdr.values()})

def parts_bounds(path, kind):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    if kind == "fbx":
        bpy.ops.import_scene.fbx(filepath=str(path))
    else:
        bpy.ops.import_scene.gltf(filepath=str(path))
    out = {}
    for o in bpy.context.scene.objects:
        if o.type != "MESH": continue
        pts = [o.matrix_world @ v.co for v in o.data.vertices]
        out[o.name] = ([round(min(p[i] for p in pts), 3) for i in range(3)], [round(max(p[i] for p in pts), 3) for i in range(3)],
                       [u.name for u in o.data.uv_layers], len(o.data.color_attributes))
    return out

mism = []
uvinfo = []
for n in names:
    a = parts_bounds(ROOT / "fbx" / (n + ".fbx"), "fbx")
    g = parts_bounds(ROOT / "glb" / (n + ".glb"), "glb")
    gn = {k.replace("-colonly", "_COL"): v for k, v in g.items()}
    if set(a) != set(gn):
        mism.append((n, "names", sorted(a), sorted(gn)))
        continue
    for k in a:
        if any(abs(a[k][j][i] - gn[k][j][i]) > 2e-3 for j in range(2) for i in range(3)):
            mism.append((n, k, a[k][:2], gn[k][:2]))
        if not k.endswith("_COL"):
            uvinfo.append((n, k, len(a[k][2]), a[k][3], len(gn[k][2])))
rep["glb_vs_fbx_mismatches"] = mism
rep["uv_layer_counts"] = {"fbx_min_uv_layers": min(u[2] for u in uvinfo), "glb_min_uv_layers": min(u[4] for u in uvinfo),
                          "fbx_min_color_attrs": min(u[3] for u in uvinfo)}
rep["k1_fbx_reimport_bounds"] = parts_bounds(ROOT / "fbx" / "s2_k1_printer_room_14x16.fbx", "fbx")
print("JSONSTART" + json.dumps(rep) + "JSONEND")
