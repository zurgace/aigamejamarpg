
import bpy, json
from pathlib import Path
from mathutils import Vector
def stats(path):
    bpy.ops.wm.open_mainfile(filepath=path)
    out = {}
    for c in bpy.data.collections:
        if not c.name.startswith("s1_"): continue
        piv = Vector(c["export_pivot"])
        d = {}
        for o in c.objects:
            pts = [o.matrix_world @ Vector(b) - piv for b in o.bound_box]
            mn = [round(min(p[i] for p in pts), 3) for i in range(3)]
            mx = [round(max(p[i] for p in pts), 3) for i in range(3)]
            o.data.calc_loop_triangles()
            d[o.name.replace(c.name, "")] = (mn, mx, len(o.data.loop_triangles), tuple(round(v,3) for v in piv))
        out[c.name] = d
    return out
HERE = Path(__file__).resolve().parent
a = stats(str(HERE.parents[2] / "sector1-kit3d" / "source" / "sector1_skybridge_kit.blend"))
b = stats(str(HERE.parent / "sector1_skybridge_kit.blend"))
for n in sorted(a):
    for part in a[n]:
        va, vb = a[n][part], b[n].get(part)
        flag = "" if vb and va[0]==vb[0] and va[1]==vb[1] and va[3]==vb[3] else "  <-- BOUNDS/PIVOT DIFF"
        print(f"{n:30s}{part:6s} v1={va[2]:5d} v2={vb[2] if vb else '-':>5} {flag}")
        if flag: print("    ", va, vb)
