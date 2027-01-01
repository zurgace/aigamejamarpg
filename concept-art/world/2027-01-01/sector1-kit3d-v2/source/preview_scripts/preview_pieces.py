
import bpy, math, sys
from mathutils import Vector, Euler
args = sys.argv[sys.argv.index("--") + 1:]
kit, out = args[0], args[1]
bpy.ops.wm.open_mainfile(filepath=kit + "/source/sector1_skybridge_kit.blend")
scene = bpy.context.scene
scene.render.engine = 'BLENDER_EEVEE'
scene.render.resolution_x = 900
scene.render.resolution_y = 600
scene.view_settings.view_transform = 'Standard'
try:
    scene.eevee.taa_render_samples = 32
except Exception:
    pass

# Toon ramp: quantize the kit material's diffuse into 3 bands via Shader to RGB
for mname in ("M_S1_KitAtlas", "M_S1_GirlAccent_Swappable"):
    m = bpy.data.materials.get(mname)
    if not m: continue
    nt = m.node_tree
    bsdf = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    outn = next(n for n in nt.nodes if n.type == "OUTPUT_MATERIAL")
    s2rgb = nt.nodes.new("ShaderNodeShaderToRGB")
    ramp = nt.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.interpolation = 'CONSTANT'
    ramp.color_ramp.elements[0].position = 0.0
    ramp.color_ramp.elements[0].color = (0.42, 0.45, 0.58, 1)   # cool toon shadow
    e = ramp.color_ramp.elements.new(0.32)
    e.color = (0.78, 0.78, 0.82, 1)
    ramp.color_ramp.elements[1].position = 0.62
    ramp.color_ramp.elements[1].color = (1.0, 0.98, 0.95, 1)
    mix = nt.nodes.new("ShaderNodeMix")
    mix.data_type = 'RGBA'
    mix.blend_type = 'MULTIPLY'
    mix.inputs[0].default_value = 1.0
    base_link = bsdf.inputs["Base Color"].links
    emis = nt.nodes.new("ShaderNodeEmission")
    nt.links.new(s2rgb.inputs[0], bsdf.outputs[0])
    nt.links.new(ramp.inputs["Fac"], s2rgb.outputs["Color"])
    # multiply base color by ramp
    alb = None
    for l in nt.links:
        if l.to_socket == bsdf.inputs["Base Color"]:
            alb = l.from_socket
    if alb:
        nt.links.new(mix.inputs[6], alb)
    else:
        mix.inputs[6].default_value = bsdf.inputs["Base Color"].default_value
    nt.links.new(mix.inputs[7], ramp.outputs["Color"])
    nt.links.new(emis.inputs["Color"], mix.outputs[2])
    # add emission
    add = nt.nodes.new("ShaderNodeAddShader")
    em2 = nt.nodes.new("ShaderNodeEmission")
    for l in list(nt.links):
        if l.to_socket == bsdf.inputs["Emission Color"]:
            nt.links.new(em2.inputs["Color"], l.from_socket)
    nt.links.new(add.inputs[0], emis.outputs[0])
    nt.links.new(add.inputs[1], em2.outputs[0])
    nt.links.new(outn.inputs["Surface"], add.outputs[0])

for o in bpy.data.objects:
    if o.name.endswith("_LOD1") or o.name.endswith("_COL"):
        o.hide_render = True

for o in list(bpy.data.objects):
    if o.type == 'LIGHT':
        bpy.data.objects.remove(o, do_unlink=True)
sun = bpy.data.lights.new("Key", 'SUN'); sun.energy = 3.2; sun.color = (0.984, 0.839, 0.741)
so = bpy.data.objects.new("Key", sun); scene.collection.objects.link(so)
so.rotation_euler = Euler((math.radians(76), 0, math.radians(-40)), 'XYZ')
fill = bpy.data.lights.new("Fill", 'SUN'); fill.energy = 0.9; fill.color = (0.55, 0.62, 0.80)
fo = bpy.data.objects.new("Fill", fill); scene.collection.objects.link(fo)
fo.rotation_euler = Euler((math.radians(55), 0, math.radians(140)), 'XYZ')

cam_d = bpy.data.cameras.new("Cam"); cam = bpy.data.objects.new("Cam", cam_d)
scene.collection.objects.link(cam); scene.camera = cam
def aim(pos, target, lens=40):
    cam.location = Vector(pos)
    cam.rotation_euler = (Vector(target) - Vector(pos)).to_track_quat('-Z', 'Y').to_euler()
    cam_d.lens = lens

cols = sorted([c for c in bpy.data.collections if c.name.startswith("s1_")], key=lambda c: c.name)
shots = {
 "s1_a1_lane_railed_4x8": None,
 "s1_c20_printer_4x4": None,
 "s1_c23_boss_gate_6x6": None,
 "s1_bg_launch_tower": None,
 "s1_bg_floating_fragments": None,
}
for c in cols:
    c.hide_render = c.name not in shots
for c in cols:
    if c.name not in shots: continue
    for cc in cols: cc.hide_render = cc.name != c.name
    lod0 = [o for o in c.objects if o.name.endswith("_LOD0")]
    pts = [o.matrix_world @ Vector(b) for o in lod0 for b in o.bound_box]
    mn = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    mx = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    ctr = (mn + mx) * 0.5
    rad = max((mx - mn).length * 0.5, 1.0)
    d = rad * 2.1
    aim(ctr + Vector((d * 0.72, -d * 0.78, d * 0.5)), ctr, 40)
    scene.render.filepath = f"{out}/{c.name}.png"
    bpy.ops.render.render(write_still=True)
print("done")
