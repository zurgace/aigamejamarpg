import bpy, json
from mathutils import Vector
out = []
for col in bpy.context.scene.collection.children:
    row = {"name": col.name, "pivot": list(col.get("export_pivot", []))}
    for o in col.objects:
        me = o.data
        me.calc_loop_triangles()
        tris = len(me.loop_triangles)
        pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
        bb = [round(min(p[i] for p in pts) - col["export_pivot"][i], 3) for i in range(3)] + [round(max(p[i] for p in pts) - col["export_pivot"][i], 3) for i in range(3)]
        uvs = [u.name for u in me.uv_layers]
        attrs = [a.name for a in me.color_attributes]
        mats = [m.name for m in me.materials]
        # purple UV check: faces mapped into purple cell (u 0.5-0.75, v 0-0.5)
        purp = 0
        if me.uv_layers.get("UVMap"):
            uvl = me.uv_layers["UVMap"].data
            for p in me.polygons:
                us = [uvl[li].uv for li in p.loop_indices]
                if all(0.5 <= u.x <= 0.75 and 0.0 <= u.y <= 0.5 for u in us):
                    purp += 1
        row[o.name[len(col.name):]] = {"tris": tris, "bb": bb, "uvs": uvs, "attrs": attrs, "mats": mats, "purple_faces": purp}
    out.append(row)
print("JSONSTART" + json.dumps(out) + "JSONEND")
