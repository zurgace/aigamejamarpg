"""Headless Cycles previews for the Sector 3 Crown Spire kit.
Run from source/: blender -b --factory-startup sector3_crown_spire_kit.blend -P render_previews_s3.py
Coordinates below are Unity (X right, Y up, Z forward); converted to Blender (x, -z, y).
Route placement follows sector3-greybox-spec.md 4.1-4.3 and the section 15 gate replacements."""
import bpy, math, json, bmesh
from pathlib import Path
from mathutils import Vector

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
PREV = ROOT / "previews"; PREV.mkdir(exist_ok=True)
scene = bpy.context.scene
scene.render.engine = "CYCLES"
scene.cycles.samples = 40
scene.cycles.use_denoising = True
scene.cycles.device = "CPU"
scene.view_settings.view_transform = "Standard"

kit_cols = {c.name: c for c in scene.collection.children if c.name.startswith("s3_")}
meta = json.loads((HERE / "kit_meta.json").read_text())
order = [m["name"] for m in meta]

def U(x, y, z):
    return Vector((x, -z, y))

preview_col = bpy.data.collections.new("_noexport_preview")
scene.collection.children.link(preview_col)

def clear_preview():
    for o in list(preview_col.objects):
        bpy.data.objects.remove(o, do_unlink=True)

def place(name, pos=(0, 0, 0), rot_y=0.0, lod="LOD0", scale=1.0, mirror_x=False):
    src = next(o for o in kit_cols[name].objects if o.name.endswith("_" + lod))
    o = src.copy()
    o.hide_render = False
    preview_col.objects.link(o)
    piv = Vector(kit_cols[name]["export_pivot"])
    local = src.location - piv
    R = math.radians(rot_y)  # Unity yaw (clockwise from +Z) -> Blender Z rotation
    rx = local.x * math.cos(R) - local.y * math.sin(R)
    ry = local.x * math.sin(R) + local.y * math.cos(R)
    o.location = U(*pos) + Vector((rx, ry, local.z))
    o.rotation_euler = (0, 0, R)
    o.scale = (-scale if mirror_x else scale, scale, scale)
    return o

def hide_kit():
    for c in kit_cols.values():
        for o in c.objects:
            o.hide_render = True

def setup_lights():
    for o in list(scene.objects):
        if o.type == "LIGHT":
            bpy.data.objects.remove(o, do_unlink=True)
    def sun(name, energy, color, elev, azim, angle):
        li = bpy.data.lights.new(name, "SUN"); li.energy = energy; li.color = color; li.angle = math.radians(angle)
        ob = bpy.data.objects.new(name, li); scene.collection.objects.link(ob)
        ob.rotation_euler = (math.radians(90 - elev), 0, math.radians(azim))
    sun("Key", 3.0, (1.0, 0.95, 0.88), 38, -130, 4)
    sun("Fill_Cool", 0.9, (0.62, 0.72, 0.95), 50, 60, 20)
    sun("Rim", 0.6, (0.75, 0.82, 1.0), 15, 160, 10)

setup_lights()
hide_kit()
bg = scene.world.node_tree.nodes.get("Background")
if bg:
    bg.inputs["Strength"].default_value = 0.6

def camera(loc, target, lens=40, ortho=None):
    cam = bpy.data.cameras.get("PrevCam") or bpy.data.cameras.new("PrevCam")
    co = bpy.data.objects.get("PrevCamObj")
    if co is None:
        co = bpy.data.objects.new("PrevCamObj", cam); scene.collection.objects.link(co)
    scene.camera = co
    co.location = U(*loc)
    d = U(*target) - co.location
    co.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
    if ortho:
        cam.type = "ORTHO"; cam.ortho_scale = ortho
    else:
        cam.type = "PERSP"; cam.lens = lens

def render(path, w, h):
    scene.render.resolution_x = w; scene.render.resolution_y = h
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)
    print("RENDERED", path)

def bar(p0, p1, thick=0.08, color=(1, 1, 1, 1), name="bar"):
    a, b = U(*p0), U(*p1)
    me = bpy.data.meshes.new(name)
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); preview_col.objects.link(o)
    d = b - a
    o.location = (a + b) / 2
    o.rotation_euler = d.to_track_quat("X", "Z").to_euler()
    o.scale = (d.length, thick, thick)
    m = bpy.data.materials.get("M_Annot") or bpy.data.materials.new("M_Annot")
    m.use_nodes = True
    bs = next(x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED")
    bs.inputs["Base Color"].default_value = color
    bs.inputs["Emission Color"].default_value = color
    bs.inputs["Emission Strength"].default_value = 1.5
    me.materials.append(m)
    return o

def dim(p0, p1, off=(0, 1.2, 0), tick=0.6):
    a = tuple(p0[i] + off[i] for i in range(3)); b = tuple(p1[i] + off[i] for i in range(3))
    bar(a, b, 0.07)
    for p, q in ((p0, a), (p1, b)):
        qq = tuple(q[i] + (off[i] / max(1e-6, math.sqrt(sum(v * v for v in off)))) * tick for i in range(3))
        bar(p, qq, 0.05)

# ---------------- route table (spec 4.2), start centre and heading ----------------
T = {
 0: ((23.96, 0, 1.41), 347.0), 8: ((22.16, 0, 9.21), 332.7), 12: ((20.33, -8, 12.76), 320.7),
 18: ((16.53, -8, 17.40), 299.0), 30: ((6.04, -8, 23.23), 279.8), 34: ((2.09, -8, 23.91), 265.4),
 42: ((-5.88, -10, 23.27), 251.0), 46: ((-9.66, -12, 21.97), 236.7), 54: ((-16.35, -12, 17.57), 217.5),
 62: ((-21.21, -14, 11.22), 200.7), 68: ((-23.33, -14, 5.61), 171.5), 86: ((-20.67, -14, -12.19), 139.9),
 94: ((-15.52, -16, -18.31), 123.1),
 100: ((-10.49, -16, -21.59), 108.7), 106: ((-4.81, -16, -23.51), 96.8), 110: ((-0.84, -24, -23.99), 84.8),
 116: ((5.14, -24, -23.44), 58.2), 132: ((18.73, -24, -15.00), 29.1), 140: ((22.62, -26, -8.01), 14.7),
 144: ((23.64, -28, -4.15), 0.4), 152: ((23.69, -28, 3.85), 341.2), 160: ((21.11, -30, 11.43), 324.4),
 166: ((17.61, -30, 16.30), 292.6), 186: ((-0.85, -30, 23.98), 258.4), 194: ((-8.69, -32, 22.37), 241.6),
 200: ((-13.97, -32, 19.52), 229.6), 204: ((-17.01, -32, 16.93), 220.1), 208: ((-19.59, -40, 13.87), 208.1),
 214: ((-22.42, -40, 8.57), 186.5), 226: ((-23.76, -40, -3.35), 167.2), 230: ((-22.88, -40, -7.25), 152.8),
 238: ((-19.22, -42, -14.37), 138.4), 242: ((-16.57, -44, -17.36), 124.1), 250: ((-9.94, -44, -21.84), 104.9),
 258: ((-2.21, -46, -23.90), 88.1), 264: ((3.78, -46, -23.70), 53.6), 286: ((21.50, -46, -10.66), 16.8),
 294: ((23.81, -48, -3.00), 0.0),
}

def at(route, d=0.0, y=None, lat=0.0):
    """Position d metres along the element that starts at 'route', lat metres to the right."""
    (x, yy, z), h = T[route]
    hr = math.radians(h)
    fx, fz = math.sin(hr), math.cos(hr)
    rx, rz = math.cos(hr), -math.sin(hr)
    return (x + fx * d + rx * lat, yy if y is None else y, z + fz * d + rz * lat), h

def put(name, route, d=0.0, y=None, lat=0.0, mirror=False, yaw_add=0.0):
    p, h = at(route, d, y, lat)
    return place(name, p, h + yaw_add, mirror_x=mirror)

PLACED = []

def build_route():
    # Crown Anchor and transfer lift (4.1)
    place("s3_transfer_lift_6x6", (0, 12, 0))
    place("s3_crown_anchor_deck_12x12", (0, 0, 0))
    # connector from axis out to route 0: entry at axis, heading toward route 0 start
    (sx, sy, sz), h0 = T[0]
    hc = math.degrees(math.atan2(sx, sz))
    place("s3_connector_4x12", (0, 0, 0), hc)
    place("s3_connector_4x12", (sx * 0.5, 0, sz * 0.5), hc)  # second 12 m: spec connector is 12 m but axis to route 0 is 24 m (PROPOSED repeat)
    place("s3_anchor_gate_6x6", (sx * 0.5, 0, sz * 0.5), hc)
    # Tier 1 with S3-A (15): takeoff 0-6, hard floor 6-14 at Y -8, landing 14-18
    put("s3_s3a_dive_takeoff_4x6", 0)
    put("s3_s3a_hard_floor_6x8", 0, 6, y=-8)
    put("s3_lane_4x4", 12, 2)
    put("s3_ring_deck_12x12", 18)
    # bypass on the outer side (away from axis): PROPOSED side, offset 8 m
    (rx_, ry_, rz_), hr_ = T[18]
    outward = 1.0 if (rx_ * math.cos(math.radians(hr_)) - rz_ * math.sin(math.radians(hr_))) > 0 else -1.0
    put("s3_ring_bypass_4x12", 18, 0, lat=outward * 8.0)
    put("s3_bypass_wedge_4x3", 18, -3, lat=outward * 8.0)
    put("s3_bypass_wedge_4x3", 18, 12, lat=outward * 8.0)
    put("s3_lane_4x4", 30)
    put("s3_ramp_descend_4x8", 34)
    put("s3_jump_landing_4x8", 46)
    put("s3_jump_landing_4x6", 62)
    put("s3_squad_deck_18x18", 68)
    put("s3_ramp_descend_4x8", 86)
    put("s3_lane_4x6", 94)
    p, h = at(94, 3); place("s3_checkpoint_pad_2x2", p, h)
    # Tier 2 with S3-B: deck 110-116, gap 116-128, deck 128-132
    put("s3_lane_4x6", 100)
    put("s3_cr2_lift_4x4", 106)
    put("s3_s3b_takeoff_4x6", 110)
    put("s3_s3b_landing_4x4", 116, 12)
    put("s3_ramp_descend_4x8", 132)
    put("s3_jump_landing_4x8", 144)
    put("s3_jump_landing_4x6", 160)
    put("s3_squad_deck_20x20", 166)
    put("s3_ramp_descend_4x8", 186)
    put("s3_lane_4x6", 194)
    p, h = at(194, 3); place("s3_checkpoint_pad_2x2", p, h)
    # Tier 3 with S3-C: gap 238-260, landing 260-264
    put("s3_lane_4x4", 200)
    put("s3_cr2_lift_4x4", 204)
    put("s3_lane_4x6", 208)
    put("s3_ring_deck_12x12", 214)
    (rx_, ry_, rz_), hr_ = T[214]
    outward2 = 1.0 if (rx_ * math.cos(math.radians(hr_)) - rz_ * math.sin(math.radians(hr_))) > 0 else -1.0
    put("s3_ring_bypass_4x12", 214, 0, lat=outward2 * 8.0)
    put("s3_bypass_wedge_4x3", 214, -3, lat=outward2 * 8.0)
    put("s3_bypass_wedge_4x3", 214, 12, lat=outward2 * 8.0)
    put("s3_cache_platform_4x4", 214, 12, lat=outward2 * 12.0)   # O4 at far end of R2 bypass (PROPOSED)
    put("s3_lane_4x4", 226)
    put("s3_s3c_takeoff_ramp_4x8", 230)
    # S3-C walls: left wall inner face X -2 (route left), route 239-249; right wall inner face +2, route 245-260
    put("s3_s3c_wall_left_10m", 238, 1, lat=-2.0, mirror=True)
    put("s3_s3c_wall_right_15m", 238, 7, lat=2.0)
    put("s3_s3c_divider_left_2m", 238, 11)
    put("s3_s3c_landing_4x4", 258, 2)
    put("s3_squad_deck_22x22", 264)
    put("s3_ramp_descend_4x8", 286)
    put("s3_lane_4x6", 294)
    p, h = at(294, 3); place("s3_checkpoint_pad_2x2", p, h)
    p, h = at(0, 2); place("s3_checkpoint_pad_2x2", p, h)   # CP0
    # Optional side branches (spec 15-16), positions PROPOSED
    # S3-E: cache 5 m above C2 (C2 Y -32 -> Y -27), off the right side of C2
    p, h = at(194, 3, y=-27, lat=7.0); place("s3_cache_platform_4x4", p, h)
    # S3-D: side dive platform Y -38 beside S3, cache 4x4 at Y -46 below it
    p, h = at(264, 4, y=-38, lat=15.0); place("s3_s3d_dive_platform_4x4", p, h)
    p, h = at(264, 4, y=-46, lat=15.0); place("s3_cache_platform_4x4", p, h)
    # S3-F: 16 m level gap off C3 to the right, marked wall along the far side, cache at the end
    put("s3_s3f_wall_16m", 294, 5.6, lat=2.0, yaw_add=90)  # wall runs +X along the +Z side of the 16 m gap
    put("s3_s3f_wall_16m", 294, 0.4, lat=18.0, yaw_add=-90)  # return wall segment on the -Z side (PROPOSED)
    p, h = at(294, 3, lat=20.0); place("s3_cache_platform_4x4", p, h)
    # Tip (4.3), heading 0 along +Z from x 23.81
    X = 23.81; Y = -48
    place("s3_squad_deck_20x20", (X, Y, 3.0), 0)  # entry at route 300 -> Z 3.00
    place("s3_lane_4x4", (X, Y, 23.0), 0)
    place("s3_k1_printer_room_14x16", (X, Y, 27.0), 0)
    place("s3_printer_4x4", (X - 4, Y, 35.0), -90)
    place("s3_checkpoint_pad_2x2", (X, Y, 31.0))
    place("s3_k2_corridor_6x10", (X, Y, 43.0), 0)
    place("s3_checkpoint_pad_2x2", (X, Y, 51.0))
    place("s3_c23_boss_gate_6x6", (X, Y, 53.0))
    arena((X, Y, 77.0))
    place("s3_exit_bridge_4x8", (47.81, Y, 77.0), 90)
    place("s3_k1_printer_room_14x16", (55.81, Y, 77.0), 90)
    place("s3_printer_4x4", (63.81, Y, 77.0 + 4), 0)
    place("s3_lane_4x4", (71.81, Y, 77.0), 90)
    place("s3_drop_shaft_8x8", (79.81, Y, 77.0))
    # spire shaft, decorative, centred on axis, from Y 0 down to -48
    place("s3_cr1_spire_segment_t1", (0, 0, 0))
    place("s3_cr1_spire_segment_t2", (0, -16, 0))
    place("s3_cr1_spire_segment_t3", (0, -32, 0))
    place("s3_bg_underside_slab", (0, 14, 0))
    place("s3_bg_support_fins", (0, 14, 0))

def arena(C):
    cx, cy, cz = C
    place("s3_arena_floor_half_48m", (cx, cy, cz), 0)
    place("s3_arena_floor_half_48m", (cx, cy, cz), 180)
    # CR7 perimeter, gaps at entry (180 deg) and exit (90 deg)
    for k in range(12):
        a = 30 * k + 15
        if a in (165, 195, 75, 105):
            continue
        place("s3_cr7_perimeter_30deg", (cx, cy, cz), a - 90)
    place("s3_cr8_titan_core_housing", (cx, cy, cz + 24.0), 0)  # body extends behind the back rim, local Z 24-28
    place("s3_cr10_exit_arch_6x6", (cx + 24.0, cy, cz), 90)
    place("s3_boss_banner_frame", (cx - 5.0, cy, cz - 25.5))
    place("s3_boss_banner_frame", (cx + 5.0, cy, cz - 25.5))


# ---------------- preview renders ----------------
TILES = PREV / "_tiles"; TILES.mkdir(exist_ok=True)
import os
for n in (order if not os.environ.get("S3_SKIP_TILES") else []):
    clear_preview()
    src = next(o for o in kit_cols[n].objects if o.name.endswith("_LOD0"))
    piv = Vector(kit_cols[n]["export_pivot"])
    pts = [src.matrix_world @ Vector(c) - piv for c in src.bound_box]
    mn = Vector([min(p[i] for p in pts) for i in range(3)]); mx = Vector([max(p[i] for p in pts) for i in range(3)])
    ctr = (mn + mx) / 2; size = max((mx - mn).length, 1.0)
    o = src.copy(); o.hide_render = False; preview_col.objects.link(o); o.location = src.location - piv
    dist = size * 1.35
    cam_loc = ctr + Vector((dist * 0.75, -dist * 0.85, dist * 0.55))
    to_unity = lambda v: (v.x, v.z, -v.y)
    camera(to_unity(cam_loc), to_unity(ctr), lens=50)
    render(TILES / (n + ".png"), 640, 480)

def hide_bg():
    for o in preview_col.objects:
        if "underside" in o.name or "support_fins" in o.name:
            o.hide_render = True

def frame(points, margin=3.0):
    xs = [p[0] for p in points]; ys = [p[1] for p in points]; zs = [p[2] for p in points]
    c = ((min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2, (min(zs) + max(zs)) / 2)
    span = max(max(xs) - min(xs), max(zs) - min(zs), (max(ys) - min(ys)) * 1.4) + margin * 2
    return c, span

# 02 S3-A cliff dive, tier 1 route 6-14
clear_preview(); build_route(); hide_bg()
a = at(0, 6)[0]; b = at(0, 6, y=-8)[0]
dim((a[0] + 3.6, 0.0, a[2]), (b[0] + 3.6, -8.0, b[2]), off=(1.2, 0, 0))
f0 = at(0, 6, y=-8)[0]; f1 = at(0, 14, y=-8)[0]
dim(f0, f1, off=(0, 0.9, 0))
c, span = frame([at(0, 0)[0], at(0, 18, y=-8)[0], (a[0], -8, a[2])])
camera((c[0] - 24, 9, c[2] - 16), (c[0], -4, c[2]), lens=38)
render(PREV / "02_s3a_cliff_dive_8m.png", 1920, 1080)

# 03 tier 1 downward jumps 4 m and 8 m
clear_preview(); build_route(); hide_bg()
p0 = at(34, 8, y=-10)[0]; p1 = at(46)[0]
dim(p0, p1, off=(0, 1.4, 0))
p2 = at(46, 8, y=-12)[0]; p3 = at(62)[0]
dim(p2, p3, off=(0, 1.4, 0))
c, span = frame([at(34)[0], at(62, 6, y=-14)[0]])
camera((c[0] - 2, 14, c[2] + 40), (c[0], -12, c[2]), lens=36)
render(PREV / "03_tier1_downward_jumps_4m_8m.png", 1920, 1080)

# 04 S3-B 12 m double-jump gap
clear_preview(); build_route(); hide_bg()
p0 = at(110, 6)[0]; p1 = at(116, 12)[0]
dim(p0, p1, off=(0, 1.4, 0))
c, span = frame([at(106)[0], at(132)[0]])
camera((c[0] + 2, -4, c[2] - 34), (c[0], -24, c[2]), lens=36)
render(PREV / "04_s3b_double_jump_gap_12m.png", 1920, 1080)

# 05 tier 2 downward jumps
clear_preview(); build_route(); hide_bg()
p0 = at(132, 8, y=-26)[0]; p1 = at(144)[0]
dim(p0, p1, off=(0, 1.4, 0))
p2 = at(144, 8, y=-28)[0]; p3 = at(160)[0]
dim(p2, p3, off=(0, 1.4, 0))
c, span = frame([at(132)[0], at(160, 6, y=-30)[0]])
camera((c[0] + 40, -6, c[2] + 2), (c[0], -28, c[2]), lens=36)
render(PREV / "05_tier2_downward_jumps_4m_8m.png", 1920, 1080)

# 06 S3-C wall-run gate
clear_preview(); build_route(); hide_bg()
p0 = at(238)[0]; p1 = at(258, 2, y=-46)[0]
dim(p0, (p1[0], -42.0, p1[2]), off=(0, 11.0, 0))
wl0 = at(238, 1, lat=-2.0)[0]; wl1 = at(238, 11, lat=-2.0)[0]
dim((wl0[0], -33.5, wl0[2]), (wl1[0], -33.5, wl1[2]), off=(0, 0.8, 0))
wr0 = at(238, 7, lat=2.0)[0]; wr1 = at(238, 22, lat=2.0)[0]
dim((wr0[0], -33.5, wr0[2]), (wr1[0], -33.5, wr1[2]), off=(0, 0.8, 0))
c, span = frame([at(230)[0], at(258, 4, y=-46)[0]])
camera((c[0] + 6, -14, c[2] + 36), (c[0], -41, c[2]), lens=34)
render(PREV / "06_s3c_wall_run_gate_22m.png", 1920, 1080)

# 07 optional S3-D dive and S3-E cache
clear_preview(); build_route(); hide_bg()
d = at(264, 4, y=-38, lat=15.0)[0]
dim((d[0] + 2.6, -38.0, d[2]), (d[0] + 2.6, -46.0, d[2]), off=(1.0, 0, 0))
c, span = frame([at(264)[0], (d[0], -46, d[2]), at(264, 22)[0]], margin=4)
camera((c[0] + 30, -24, c[2] - 30), (c[0], -42, c[2]), lens=36)
render(PREV / "07_s3d_optional_dive_8m.png", 1920, 1080)

clear_preview(); build_route(); hide_bg()
e = at(194, 3, y=-27, lat=7.0)[0]
c2 = at(194, 3)[0]
dim((e[0] + 2.6, -27.0, e[2]), (e[0] + 2.6, -32.0, e[2]), off=(1.0, 0, 0))
c, span = frame([at(194)[0], e, at(194, 6)[0]], margin=5)
camera((c[0] - 26, -14, c[2] + 22), (c[0], -30, c[2]), lens=38)
render(PREV / "08_s3e_optional_cache_5m_above_c2.png", 1920, 1080)

# 09 S3-F optional wall-run cache
clear_preview(); build_route(); hide_bg()
dim((25.81, -46.6, 0.0), (41.81, -46.6, 0.0), off=(0, 0.8, 0))
camera((34.0, -26.0, -26.0), (33.8, -48.0, 0.0), lens=34)
render(PREV / "09_s3f_optional_wall_run_16m.png", 1920, 1080)

# 10 arena overview
clear_preview(); build_route(); hide_bg()
for o in preview_col.objects:
    if any(k in o.name for k in ("cr1_spire", "transfer")):
        o.hide_render = True
camera((23.81, -14.0, 20.0), (23.81, -48.0, 76.0), lens=30)
render(PREV / "10_astra_arena_overview_48m.png", 1920, 1080)
camera((23.81, 40.0, 77.0), (23.81, -48.0, 77.0), ortho=62)
render(PREV / "11_astra_arena_top_48m.png", 1400, 1400)

# 12 full route test scene
clear_preview(); build_route(); hide_bg()
camera((105.0, 34.0, -78.0), (18.0, -26.0, 28.0), lens=32)
render(PREV / "12_test_scene_spec_route.png", 2400, 1400)
for o in preview_col.objects:
    if "underside" in o.name or "support_fins" in o.name or "transfer_lift" in o.name:
        o.hide_render = True
camera((18.0, 150.0, 38.0), (18.0, -20.0, 38.0), ortho=130)
co = scene.camera; co.rotation_euler = (0, 0, 0)
render(PREV / "13_test_scene_top.png", 1800, 1800)
camera((70.0, -6.0, 10.0), (0.0, -24.0, 0.0), lens=32)
render(PREV / "14_test_scene_spiral_side.png", 2000, 1300)
print("DONE previews")
