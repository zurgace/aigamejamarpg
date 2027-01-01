
import bpy, math, sys, json
from pathlib import Path
from mathutils import Vector
args = sys.argv[sys.argv.index("--") + 1:]
kit, out = args[0], args[1]
src = open(Path(__file__).resolve().parent / "preview_pieces.py").read()
exec(src.split("cols = sorted")[0])
scene.render.resolution_x = 384
scene.render.resolution_y = 288
scene.render.film_transparent = False
cols = sorted([c for c in bpy.data.collections if c.name.startswith("s1_")], key=lambda c: c.name)
for c in cols:
    for cc in cols: cc.hide_render = cc.name != c.name
    lod0 = [o for o in c.objects if o.name.endswith("_LOD0")]
    pts = [o.matrix_world @ Vector(b) for o in lod0 for b in o.bound_box]
    mn = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    mx = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    ctr = (mn + mx) * 0.5
    rad = max((mx - mn).length * 0.5, 1.0)
    d = rad * 2.15
    aim(ctr + Vector((d * 0.72, -d * 0.78, d * 0.56)), ctr, 40)
    scene.render.filepath = f"{out}/{c.name}.png"
    bpy.ops.render.render(write_still=True)
print("thumbs done")
