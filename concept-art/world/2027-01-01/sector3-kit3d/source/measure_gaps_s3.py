"""Measure assembled Sector 3 traversal gaps from the placed preview meshes.
Straight-line (chord) distance between the take-off edge centre and the landing edge centre,
plus the deck-top height difference. Writes source/measured_gaps_s3.json."""
import json
exec(open("render_previews_s3.py").read())
clear_preview()
build_route()
bpy.context.view_layer.update()
objs = list(preview_col.objects)

def uverts(o):
    out = []
    for v in o.data.vertices:
        w = o.matrix_world @ v.co
        out.append((w.x, w.z, -w.y))
    return out

def end_centre(i, top_y, which):
    """Centre of the deck edge at the far ('far') or near ('near') end of piece i, using top vertices."""
    o = objs[i]
    yaw = o.rotation_euler.z
    fx, fz = math.sin(yaw), math.cos(yaw)
    vs = [p for p in uverts(o) if abs(p[1] - top_y) < 0.35]
    ds = [(p[0] * fx + p[2] * fz) for p in vs]
    target = max(ds) if which == "far" else min(ds)
    edge = [p for p, d in zip(vs, ds) if abs(d - target) < 0.05]
    cx = sum(p[0] for p in edge) / len(edge)
    cz = sum(p[2] for p in edge) / len(edge)
    cy = max(p[1] for p in edge)
    return (cx, cy, cz)

def gap(name, a, ay, b, by):
    pa = end_centre(a, ay, "far")
    pb = end_centre(b, by, "near")
    horiz = math.hypot(pb[0] - pa[0], pb[2] - pa[2])
    return {"name": name, "takeoff_piece": objs[a].name.split("_LOD0")[0], "landing_piece": objs[b].name.split("_LOD0")[0],
            "takeoff_edge": [round(v, 2) for v in pa], "landing_edge": [round(v, 2) for v in pb],
            "horizontal_m": round(horiz, 2), "dy_m": round(pb[1] - pa[1], 2)}

res = [
 gap("S3-A cliff dive: takeoff end (route 6) to hard-floor start", 5, 0.0, 6, -8.0),
 gap("Tier 1 downward jump route 42-46", 13, -10.0, 14, -12.0),
 gap("Tier 1 downward jump route 54-62", 14, -12.0, 15, -14.0),
 gap("S3-B double-jump gap route 116-128", 22, -24.0, 23, -24.0),
 gap("Tier 2 downward jump route 140-144", 24, -26.0, 25, -28.0),
 gap("Tier 2 downward jump route 152-160", 25, -28.0, 26, -30.0),
 gap("S3-C wall-run gate route 238-260", 40, -42.0, 44, -46.0),
]
for r in res:
    print("G", json.dumps(r))
(HERE / "measured_gaps_s3.json").write_text(json.dumps(res, indent=1))
