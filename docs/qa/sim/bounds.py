
import bpy, sys, os
from mathutils import Vector
d = "/tmp/hp"
names = ["hp_printer_core","hp_boss_gate_seal","hp_s2_foundry_crucible_gantry","hp_s2_foundry_stack_chunk"]
for n in names:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=os.path.join(d, n + ".fbx"))
    print("==", n)
    for o in bpy.context.scene.objects:
        if o.type != 'MESH':
            continue
        pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
        mn = [min(p[i] for p in pts) for i in range(3)]
        mx = [max(p[i] for p in pts) for i in range(3)]
        print("  %-40s min %s max %s" % (o.name, ["%.2f" % v for v in mn], ["%.2f" % v for v in mx]))
