
import bpy, math, sys, json
from pathlib import Path
from mathutils import Vector, Euler
args = sys.argv[sys.argv.index("--") + 1:]
kit, out, tag = args[0], args[1], args[2]
src = open(Path(__file__).resolve().parent / "preview_pieces.py").read()
exec(src.split("cols = sorted")[0])   # opens kit, sets Eevee + toon ramp + lights
manifest = json.loads(open(kit + "/manifest.json").read())
scene.render.resolution_x = 1280
scene.render.resolution_y = 720
cols = [c for c in bpy.data.collections if c.name.startswith("s1_")]
for c in cols: c.hide_render = True

piece_lod0 = {}
for c in cols:
    piv = Vector((0, 0, 0))
    for a in manifest["assets"]:
        if a["name"] == c.name: piv = Vector(a["pivot_blender"])
    piece_lod0[c.name] = [(o.data, o.location - piv, o.rotation_euler.copy()) for o in c.objects if o.name.endswith("_LOD0")]

def place(col, name, loc, rot_z_deg=0.0, scale=(1, 1, 1)):
    for me, off, rot in piece_lod0[name]:
        obj = bpy.data.objects.new(f"V_{name}", me)
        col.objects.link(obj)
        rz = math.radians(rot_z_deg)
        ox = off.x * math.cos(rz) - off.y * math.sin(rz)
        oy = off.x * math.sin(rz) + off.y * math.cos(rz)
        obj.location = Vector((loc[0] + ox, loc[1] + oy, loc[2] + off.z))
        obj.rotation_euler = Euler((rot.x, rot.y, rot.z + rz), 'XYZ')
        obj.scale = scale

def newcol(n):
    c = bpy.data.collections.new(n); scene.collection.children.link(c); return c

# fog: world mist via compositor? Use simple distance haze: blend world already. Add mist pass not available in Eevee easily.
# Use Eevee? skip volumetrics for budget-faithful preview.

vig = newcol("Vignette")
place(vig, "s1_c3_ramp_gentle_4x8", (0, -24, 1.2), 0)
place(vig, "s1_a1_lane_railed_4x8", (0, -16, 0), 0)
place(vig, "s1_pillar_support_2x10", (0, -16, -10.5), 0)
place(vig, "s1_underside_strut_4x6", (0, -12, -0.5), 0)
place(vig, "s1_a4_lane_broken_end_4x8", (0, -8, 0), 0)
place(vig, "s1_b2_wallrun_panel_8x6", (-2.6, -2, 0), 0)
place(vig, "s1_a5_lane_collapse_side_4x8", (0, 2, 0), 0)
place(vig, "s1_pillar_support_2x10", (0, 2, -10.5), 0)
place(vig, "s1_pocket_widen_4to12", (0, 10, 0), 0)
for x in (-4, 0, 4):
    place(vig, "s1_c2_lane_open_4x8", (x, 18, 0), 0)
place(vig, "s1_pillar_support_2x10", (-4, 18, -10.5), 0)
place(vig, "s1_pillar_support_2x10", (4, 18, -10.5), 0)
place(vig, "s1_b4_barrier_low_4x1", (-3.2, 16, 0), 0)
place(vig, "s1_b5_barrier_tall_4x2", (3.2, 19, 0), 0)
for y in (16, 20):
    place(vig, "s1_railing_4m", (-6.0, y, 0), 90)
    place(vig, "s1_railing_4m", (6.0, y, 0), -90)
place(vig, "s1_k1_printer_room_14x16", (0, 29, 0), 90)
place(vig, "s1_c20_printer_4x4", (0, 30, 0), 0)
place(vig, "s1_c21_checkpoint_pad_2x2", (0, 25, 0), 0)
place(vig, "s1_c24_k2_corridor_6x10", (0, 41, 0), 0)
place(vig, "s1_c23_boss_gate_6x6", (0, 46, 0), 0)
place(vig, "s1_boss_banner_frame", (-4.4, 44.5, 0), 0)
place(vig, "s1_boss_banner_frame", (4.4, 44.5, 0), 0)
# Preview spots at +5.0 m (GDD v0.6.1 section 4.8: 5 m high side ledge)
place(vig, "s1_optional_ledge_4x4", (5.5, -14, 5.0), 90)
place(vig, "s1_b2_wallrun_panel_8x6", (-7.0, 10, 2.2), 0)
place(vig, "s1_optional_ledge_4x4", (-8.5, 19, 5.0), -90)
# backdrop
place(vig, "s1_bg_launch_tower", (-120, 330, -40), 15, (1.7, 1.7, 1.7))
place(vig, "s1_bg_orbital_ring_arc", (40, 420, 40), -14, (1.6, 1.6, 1.6))
place(vig, "s1_bg_floating_fragments", (120, 260, 5), 25, (1.3, 1.3, 1.3))
place(vig, "s1_bg_floating_fragments", (-150, 230, -10), -30, (1.2, 1.2, 1.2))

# Establishing shot (same camera both versions)
aim((30, -28, 18), (0, 16, 2), 32)
scene.render.filepath = f"{out}/04_assembled_skybridge_vignette_{tag}.png"
bpy.ops.render.render(write_still=True)

# Player-height camera: eye 1.65 m above deck, standing on the A1 lane looking down the run
aim((0.6, -19.0, 1.65), (0.0, 4.0, 1.2), 24)
scene.render.filepath = f"{out}/05_vignette_player_height_{tag}.png"
bpy.ops.render.render(write_still=True)

# Player-height looking toward boss gate from pocket
aim((0.3, 36.6, 1.65), (0.0, 46.0, 2.8), 24)
scene.render.filepath = f"{out}/06_vignette_player_to_gate_{tag}.png"
bpy.ops.render.render(write_still=True)

vig.hide_render = True
hub = newcol("Hub")
for x in (-4, 0, 4):
    for y in (-4, 4):
        place(hub, "s1_c2_lane_open_4x8", (x, y, 0), 0)
place(hub, "s1_c20_printer_4x4", (0, 2.5, 0), -90)
place(hub, "s1_c21_checkpoint_pad_2x2", (0, -2.5, 0), 0)
place(hub, "s1_boss_banner_frame", (-4.8, 3.8, 0), 18)
place(hub, "s1_boss_banner_frame", (4.8, 3.8, 0), -18)
place(hub, "s1_b4_barrier_low_4x1", (-4.5, -2.5, 0), 90)
place(hub, "s1_b5_barrier_tall_4x2", (4.5, -2.5, 0), -90)
aim((6.8, -8.5, 4.4), (0, 1.2, 2.0), 36)
scene.render.filepath = f"{out}/02_closeup_printer_hub_{tag}.png"
bpy.ops.render.render(write_still=True)

hub.hide_render = True
gate = newcol("Gate")
place(gate, "s1_a1_lane_railed_4x8", (0, -8, 0), 0)
place(gate, "s1_c2_lane_open_4x8", (0, 0, 0), 0)
place(gate, "s1_c23_boss_gate_6x6", (0, 4.5, 0), 0)
place(gate, "s1_boss_banner_frame", (-4.4, 2.8, 0), 12)
place(gate, "s1_boss_banner_frame", (4.4, 2.8, 0), -12)
place(gate, "s1_b2_wallrun_panel_8x6", (-4.5, -5.0, 0.5), 0)
place(gate, "s1_optional_ledge_4x4", (4.8, -4.0, 5.0), 90)
aim((8.2, -10.5, 4.6), (0, 2.0, 3.0), 34)
scene.render.filepath = f"{out}/03_closeup_boss_gate_corridor_{tag}.png"
bpy.ops.render.render(write_still=True)
print("rendered", tag)
