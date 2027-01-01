"""Headless Cycles previews for the Sector 2 Foundry kit.
Run: blender -b --factory-startup sector2_foundry_kit.blend -P render_previews_s2.py
Coordinates below are Unity (X right, Y up, Z forward); converted to Blender (x, -z, y)."""
import bpy, math, json, bmesh
from pathlib import Path
from mathutils import Vector

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
PREV = ROOT / "previews"; PREV.mkdir(exist_ok=True)
scene = bpy.context.scene
scene.render.engine = "CYCLES"
scene.cycles.samples = 48
scene.cycles.use_denoising = True
scene.cycles.device = "CPU"
scene.view_settings.view_transform = "Standard"

kit_cols = {c.name: c for c in scene.collection.children if c.name.startswith("s2_")}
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
    R = math.radians(-rot_y)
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
    sun("Key_Warm", 3.2, (1.0, 0.80, 0.62), 22, -125, 3)       # low warm side key
    sun("Fill_Cool", 0.7, (0.55, 0.65, 0.85), 50, 60, 20)      # cool ambient fill
    sun("Furnace_Bounce", 0.9, (1.0, 0.55, 0.22), -35, 200, 30)  # warm bounce from furnaces below

setup_lights()
hide_kit()
bg = scene.world.node_tree.nodes.get("Background")
if bg:
    bg.inputs["Strength"].default_value = 0.55

def camera(loc, target, lens=40):
    cam = bpy.data.cameras.get("PrevCam") or bpy.data.cameras.new("PrevCam")
    co = bpy.data.objects.get("PrevCamObj")
    if co is None:
        co = bpy.data.objects.new("PrevCamObj", cam); scene.collection.objects.link(co)
    scene.camera = co
    co.location = U(*loc)
    d = U(*target) - co.location
    co.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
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

def arena(C, furnace=True):
    place("s2_arena_floor_half_28m", (0, 0, C), 0)
    place("s2_arena_floor_half_28m", (0, 0, C), 180)
    for k in range(12):
        ang = 30 * k + 15
        if ang in (165, 195, 345, 15):
            continue
        place("s2_arena_curb_30deg", (0, 0, C), ang - 90)
    for a in (30, 150, 210, 330):
        nx, nz = math.sin(math.radians(a)), math.cos(math.radians(a))
        yaw = math.degrees(math.atan2(nx, nz)) + 90
        place("s2_arena_wall_panel_8x6", (14.25 * nx, 0, C + 14.25 * nz), yaw)
        place("s2_arena_wall_apron", (14.0 * nx, 0, C + 14.0 * nz), yaw)
    for a in (55, 235):
        x = 11.0 * math.sin(math.radians(a)); z = 11.0 * math.cos(math.radians(a))
        yaw = math.degrees(math.atan2(math.sin(math.radians(a)), math.cos(math.radians(a))))
        place("s2_arena_platform_4x4x1", (x, 0, C + z), yaw + 45)
        if a == 55:
            place("s2_ramp_platform_2x4", (x, 0, C + z + 6.0), 180)
        else:
            place("s2_ramp_platform_2x4", (x, 0, C + z - 6.0), 0)
    for sx in (-10, 10):
        place("s2_fd2_vent_socket_4x4", (sx, 0.0, C))
    if furnace:
        for k in range(10):
            a = 36 * k + 18
            if a in (162, 198, 342, 18):
                continue
            nx, nz = math.sin(math.radians(a)), math.cos(math.radians(a))
            yaw = math.degrees(math.atan2(-nx, -nz)) + 180
            place("s2_fd7_furnace_wall_8x12", (21.0 * nx, -0.5, C + 21.0 * nz), yaw)

# ---------- 01 lineup tiles ----------
tmp = PREV / "_tiles"; tmp.mkdir(exist_ok=True)
for n in order:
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
    render(tmp / (n + ".png"), 640, 480)

# ---------- 02 G1 gap close-up ----------
clear_preview()
place("s2_g1_takeoff_4x12", (0, 0, 40))
place("s2_g1_landing_4x8", (0, 0, 62))
for k in range(4):
    place("s2_fd3_molten_surface_8x8", (-4 + 8 * (k % 2), -10, 44 + 8 * (k // 2)))
place("s2_bg_foundry_stack_24m", (26, -14, 70), scale=1.2)
place("s2_bg_smoke_cards", (30, 8, 76))
bar((3.2, 1.2, 46), (3.2, 1.2, 58), 0.07, (1, 1, 1, 1), "dim_line")
bar((3.2, 0.0, 46), (3.2, 1.6, 46), 0.06, (1, 1, 1, 1), "dim_tick_a")
bar((3.2, 0.0, 58), (3.2, 1.6, 58), 0.06, (1, 1, 1, 1), "dim_tick_b")
camera((17, 11, 36), (1.0, 0, 52), lens=38)
render(PREV / "02_g1_double_jump_gap_12m.png", 1920, 1080)

# ---------- 03 arena overview ----------
clear_preview()
arena(0.0)
place("s2_arena_connector_6x2", (0, 0, -14), 180)
place("s2_arena_connector_6x2", (0, 0, 16), 0)
place("s2_c23_boss_gate_6x6", (0, 0, -16))
place("s2_boss_banner_frame", (-6.5, 0, -15.5))
place("s2_boss_banner_frame", (6.5, 0, -15.5))
for (x, z) in ((-34, 20), (36, 26), (-30, -30)):
    place("s2_bg_foundry_stack_24m", (x, -6, z), scale=1.3)
place("s2_bg_smoke_cards", (34, 10, 30))
camera((0, 30, -40), (0, 0, 1), lens=32)
render(PREV / "03_foundry_arena_overview.png", 1920, 1080)

# ---------- 04 test scene: full MVP route in spec order (MVP Z coordinates) ----------
clear_preview()
def lanes(z0, z1):
    z = z0
    while z < z1 - 1e-6:
        if z1 - z >= 8:
            place("s2_a1_corridor_railed_4x8", (0, 0, z + 4)); z += 8
        else:
            place("s2_a6_corridor_short_4x4", (0, 0, z + 2)); z += 4
def b5s(zc):
    for sx in (-6, 6):
        place("s2_b5_barrier_tall_4x2", (sx, 0, zc - 4))
place("s2_deck_arrival_8x8", (0, 0, 4))                 # 0-8 CP0
lanes(8, 16)                                            # 8-16 entry lane
place("s2_squad_deck_18x18", (0, 0, 25)); b5s(25)        # 16-34 S1
place("s2_g1_takeoff_4x12", (0, 0, 40))                 # 34-46 CP-G1
place("s2_g1_landing_4x8", (0, 0, 62))                  # 58-66 (gap 46-58)
for k in range(6):
    place("s2_fd3_molten_surface_8x8", (-4 + 8 * (k % 2), -10, 42 + 8 * (k // 2)))
place("s2_squad_deck_20x20", (0, 0, 76)); b5s(76)        # 66-86 S2
lanes(86, 94)                                           # 86-94 breather, O1 left
lanes(94, 106)                                          # 94-106 final breather
place("s2_k1_printer_room_14x16", (0, 0, 106))          # 106-122 CP1
place("s2_c20_printer_4x4", (-4, 0, 114), -90)
place("s2_c21_checkpoint_pad_2x2", (0, 0, 110))
place("s2_c24_k2_corridor_6x10", (0, 0, 122))           # 122-132
place("s2_c21_checkpoint_pad_2x2", (0, 0, 130))
place("s2_c23_boss_gate_6x6", (0, 0, 132))
place("s2_arena_connector_6x2", (0, 0, 134), 180)       # 132-134
arena(148.0)                                            # 134-162
place("s2_arena_connector_6x2", (0, 0, 164), 0)         # 162-164
place("s2_k1_printer_room_14x16", (0, 0, 164))          # 164-180 CP3
place("s2_c20_printer_4x4", (-4, 0, 172), -90)
place("s2_c21_checkpoint_pad_2x2", (0, 0, 168))
place("s2_deck_arrival_8x8", (0, 0, 184))               # 180-188 CP-A1 teaching deck
# G2 188-208: left wall d -2..10 -> Z 186..198, inner face X -2 (body extends -X)
place("s2_g2_wall_left_12x10", (-2, 0, 186), 0, mirror_x=True)
# right wall d +6..20 -> Z 194..208, inner face X +2 (body extends +X)
place("s2_g2_wall_right_14x10", (2, 0, 194), 0)
place("s2_g2_divider_2m", (0, 0, 190))                  # divider 1, d +2, X 0..+2
place("s2_g2_divider_2m", (0, 0, 198), 0, mirror_x=True)  # divider 2, d +10, X -2..0
place("s2_g2_landing_6x8", (0, 0, 212))                 # 208-216 CP-A2
place("s2_g3_dive_edge_6x2", (0, 0, 215))               # dive edge at Z 216
place("s2_g3_hard_floor_6x8", (0, -8, 220))             # 216-224 at Y -8
place("s2_exit_deck_6x6", (0, -8, 227))                 # 224-230 CP4
place("s2_exit_portal_frame_4x4", (0, -8, 230))
# preview wall-run route on the right (+X)
place("s2_preview_ledge_4x4", (26, 8, 38))
# spec 4.2: cyan marked wall X 28, Z 40-52 (12 m), Y +6..+14 (8 m). Panel is 8 x 6 m, so scale Z x1.5, Y x4/3 about its base-centre pivot.
_pw = place("s2_arena_wall_panel_8x6", (28.25, 6, 46), 0)
_pw.scale = (1.0, 1.5, 8.0 / 6.0)
place("s2_preview_ledge_4x4", (26, 8, 54))
# O1 cache route left
place("s2_cache_platform_4x4", (-8, 0, 90))
place("s2_cache_platform_4x4", (-12, 5, 90))
# backdrop
place("s2_bg_stack_cluster", (-50, -20, 60), 20)
place("s2_bg_stack_cluster", (55, -22, 150), -30)
place("s2_bg_foundry_stack_24m", (40, -16, 20), scale=1.4)
place("s2_bg_lower_fragments", (0, -26, 110))
place("s2_bg_smoke_cards", (-46, -4, 66))
place("s2_bg_smoke_cards", (52, -6, 160))
camera((-150, 150, 5), (0, -2, 118), lens=32)
render(PREV / "04_test_scene_mvp_route.png", 2400, 1200)
camera((-34, 26, 4), (0, 0, 50), lens=32)
render(PREV / "05_test_scene_corridor_pocket_gap.png", 1920, 1080)
print("DONE previews")
