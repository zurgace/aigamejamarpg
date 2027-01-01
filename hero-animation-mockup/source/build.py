"""Builds both stand-in robots and every clip.

    blender -b --factory-startup --python source/build.py

Writes fbx/*.fbx, viewer/*.glb, viewer/timing.json and the editable .blend.
"""
import json
import math
import sys
from pathlib import Path

import bmesh
import bpy
import numpy as np
from mathutils import Matrix, Vector

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
sys.path.insert(0, str(HERE))
sys.dont_write_bytecode = True

from clips import CLIPS, EVENTS, FEEL, RULES  # noqa: E402
from rig import BONES, FPS, HAND_FRAME, HAND_GRIP, GRIP_TO_TSUBA, REST, SHEATH_FRAME, TSUBA, frame, solve  # noqa: E402

PALETTES = {
    "hero": {"Shell": "E9EDF0", "Joint": "23272E", "Visor": "0B0D12", "Accent": "16B8A6"},
    "mob": {"Shell": "4A4650", "Joint": "1B191D", "Visor": "0B0A0C", "Accent": "F0592A"},
}
KATANA = {"Steel": "F2F7FA", "Saya": "15181D", "Wrap": "0E6F66", "Brass": "C69A3E"}


def material(name, hex_colour):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    rgb = [int(hex_colour[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    rgb = [c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4 for c in rgb]
    m.use_nodes = True
    shader = m.node_tree.nodes["Principled BSDF"]
    shader.inputs["Base Color"].default_value = (*rgb, 1)
    shader.inputs["Roughness"].default_value = 0.25 if name.endswith("Visor") else 0.55
    m.diffuse_color = (*rgb, 1)
    return m


class Body:
    """Collects rounded solids, each rigidly bound to one bone."""

    def __init__(self, name, materials):
        self.name, self.bm, self.materials = name, bmesh.new(), materials
        self.groups, self.layer = [], self.bm.verts.layers.deform.new()

    def loft(self, bone, mat, a, b, sections, side=(1, 0, 0), square=2.0, n=18):
        """Rings from a to b. Each section is (position 0-1, half width, half depth[, depth offset[, width offset]])."""
        a, b = np.array(a, float), np.array(b, float)
        basis = frame(b - a, side)
        if bone not in self.groups:
            self.groups.append(bone)
        group, rings = self.groups.index(bone), []
        for section in sections:
            u, w, d = section[:3]
            shift, slide = (list(section[3:]) + [0, 0])[:2]
            ring = []
            for i in range(n):
                t = 2 * math.pi * i / n
                c, s = math.cos(t), math.sin(t)
                x = math.copysign(abs(c) ** (2 / square), c) * w + slide
                y = math.copysign(abs(s) ** (2 / square), s) * d + shift
                v = self.bm.verts.new(a + (b - a) * u + basis[:, 1] * x + basis[:, 2] * y)
                v[self.layer][group] = 1.0
                ring.append(v)
            rings.append(ring)
        faces = [self.bm.faces.new((p[i], p[(i + 1) % n], q[(i + 1) % n], q[i]))
                 for p, q in zip(rings, rings[1:]) for i in range(n)]
        faces += [self.bm.faces.new(rings[0][::-1]), self.bm.faces.new(rings[-1])]
        for f in faces:
            f.material_index, f.smooth = list(self.materials).index(mat), True

    def capsule(self, bone, mat, a, b, r0, r1, flat=1.0, side=(1, 0, 0), square=2.0):
        cap = 0.5
        length = np.linalg.norm(np.subtract(b, a))
        rows = []
        for k in range(5):
            t = math.radians(8 + 82 * k / 4)
            rows.append((-(r0 * cap / length) * math.cos(t), r0 * math.sin(t), r0 * math.sin(t) * flat))
        for k in range(5):
            t = math.radians(8 + 82 * (4 - k) / 4)
            rows.append((1 + (r1 * cap / length) * math.cos(t), r1 * math.sin(t), r1 * math.sin(t) * flat))
        self.loft(bone, mat, a, b, rows, side, square)

    def finish(self, armature):
        bmesh.ops.recalc_face_normals(self.bm, faces=self.bm.faces)
        mesh = bpy.data.meshes.new(self.name)
        for m in self.materials.values():
            mesh.materials.append(m)
        obj = bpy.data.objects.new(self.name, mesh)
        bpy.context.collection.objects.link(obj)
        for g in self.groups:
            obj.vertex_groups.new(name=g)
        self.bm.to_mesh(mesh)
        self.bm.free()
        mesh.update()
        obj.parent = armature
        obj.modifiers.new("Armature", "ARMATURE").object = armature
        return obj


def build_armature(name, katana):
    data = bpy.data.armatures.new(name)
    rig = bpy.data.objects.new(name, data)
    bpy.context.collection.objects.link(rig)
    bpy.context.view_layer.objects.active = rig
    bpy.ops.object.mode_set(mode="EDIT")
    for bone, (parent, head, tail) in BONES.items():
        b = data.edit_bones.new(bone)
        b.head, b.tail = head, tail
        b.align_roll((0, 1, 0) if not bone.endswith(("Foot", "Toes")) else (0, 0, 1))
        if parent:
            b.parent = data.edit_bones[parent]
    if katana:
        # Two sockets. Only one katana shows at a time: in the saya, or in the hand.
        for socket, parent, origin, axis in (
            ("Katana_Hip", "Hips", TSUBA - SHEATH_FRAME[:, 0] * GRIP_TO_TSUBA, SHEATH_FRAME[:, 0]),
            ("Katana_Hand", "RightHand", HAND_GRIP, HAND_FRAME[:, 0]),
        ):
            b = data.edit_bones.new(socket)
            b.head, b.tail, b.parent = origin, origin + axis * 0.15, data.edit_bones[parent]
    bpy.ops.object.mode_set(mode="OBJECT")
    for pb in rig.pose.bones:
        pb.rotation_mode = "QUATERNION"
    return rig


def build_robot(rig, kind):
    mats = {k: material(f"{kind.title()}_{k}", c) for k, c in PALETTES[kind].items()}
    g = 1.0 if kind == "hero" else 1.16
    body = Body("HeroBody" if kind == "hero" else "MobBody", mats)
    cap, loft = body.capsule, body.loft

    loft("Hips", "Shell", (0, 0, 0.865), (0, 0, 1.05),
         [(0, .05 * g, .05 * g), (.15, .105 * g, .082 * g), (.5, .142 * g, .102 * g), (.85, .125 * g, .092 * g), (1, .09, .07)], square=2.7)
    loft("Hips", "Accent", (0, 0, 1.012), (0, 0, 1.04), [(0, .128 * g, .097 * g), (1, .121 * g, .091 * g)], square=2.7)
    loft("Spine", "Joint", (0, 0, 1.02), (0, 0, 1.27),
         [(0, .085, .07), (.3, .098 * g, .077 * g), (.7, .102 * g, .08 * g), (1, .1, .08)])
    loft("Chest", "Shell", (0, 0, 1.20), (0, 0, 1.505),
         [(0, .085 * g, .07 * g), (.12, .118 * g, .092 * g), (.5, .165 * g, .118 * g, -.008), (.82, .172 * g, .112 * g), (.95, .12 * g, .085 * g), (1, .06, .05)], square=2.8)
    loft("Chest", "Accent", (0, -.117 * g, 1.40), (0, -.100 * g, 1.29), [(0, .006, .006), (.1, .016, .010), (.9, .016, .010), (1, .006, .006)], square=3)
    cap("Neck", "Joint", (0, 0, 1.49), (0, 0, 1.60), .05 * g, .047 * g)
    # Head: one smooth helmet and a blank dark plate. No eyes, mouth or other face.
    loft("Head", "Shell", (0, .008, 1.575), (0, .008, 1.835),
         [(0, .03, .035), (.06, .055, .066), (.25, .078, .096), (.55, .09, .112), (.8, .077, .096), (.94, .045, .058), (1, .012, .016)])
    loft("Head", "Visor", (0, -.022, 1.592), (0, -.022, 1.79),
         [(0, .02, .03), (.08, .046, .062), (.35, .068, .088), (.65, .074, .094), (.9, .052, .068), (1, .02, .028)])
    # Brow light and swept-back helmet fins, after the front view in concept-art/.../robot-standin.
    loft("Head", "Accent", (-.056, -.088, 1.712), (.056, -.088, 1.712),
         [(0, .003, .003), (.12, .005, .012, -.004), (.5, .005, .016, -.022), (.88, .005, .012, -.004), (1, .003, .003)], side=(0, 0, 1))
    for s in (1, -1):
        loft("Head", "Shell", (s * .070, -.072, 1.628), (s * .118, .066, 1.742),
             [(0, .010, .008), (.15, .030, .013), (.6, .040, .013), (.9, .022, .008), (1, .006, .004)], side=(0, -.6, .8), square=2.6)

    for side, s in (("Left", 1), ("Right", -1)):
        x = lambda v: v * s
        across = dict(side=(0, 0, 1))
        cap(f"{side}Shoulder", "Joint", (x(.10), 0, 1.45), (x(.17), 0, 1.45), .052 * g, .052 * g, **across)
        cap(f"{side}UpperArm", "Shell", (x(.185), 0, 1.45), (x(.245), 0, 1.45), .072 * g, .060 * g, **across)
        cap(f"{side}UpperArm", "Joint", (x(.24), 0, 1.45), (x(.45), 0, 1.45), .040 * g, .038 * g, **across)
        cap(f"{side}UpperArm", "Shell", (x(.29), 0, 1.45), (x(.415), 0, 1.45), .050 * g, .045 * g, **across)
        cap(f"{side}LowerArm", "Joint", (x(.45), 0, 1.45), (x(.47), 0, 1.45), .044 * g, .044 * g, **across)
        forearm = 1.0 if kind == "hero" else 1.25
        cap(f"{side}LowerArm", "Shell", (x(.505), 0, 1.45), (x(.69), 0, 1.45), .051 * g * forearm, .037 * g * forearm, **across)
        cap(f"{side}LowerArm", "Accent", (x(.672), 0, 1.45), (x(.692), 0, 1.45), .042 * g * forearm, .041 * g * forearm, **across)
        fist = 1.0 if kind == "hero" else 1.45
        cap(f"{side}Hand", "Joint", (x(.735), 0, 1.447), (x(.805), 0, 1.437), .040 * fist, .040 * fist, flat=.72, side=(0, 1, 0), square=2.8)
        cap(f"{side}Hand", "Joint", (x(.755), -.032 * fist, 1.437), (x(.79), -.040 * fist, 1.418), .015 * fist, .013 * fist)

        up = dict(side=(1, 0, 0))
        cap(f"{side}UpperLeg", "Joint", (x(.095), 0, .93), (x(.095), 0, .90), .078 * g, .078 * g, **up)
        cap(f"{side}UpperLeg", "Shell", (x(.097), 0, .86), (x(.095), -.004, .59), .083 * g, .058 * g, **up)
        cap(f"{side}UpperLeg", "Joint", (x(.095), 0, .62), (x(.095), 0, .51), .047 * g, .047 * g, **up)
        cap(f"{side}LowerLeg", "Accent", (x(.095), -.022, .515), (x(.095), -.022, .485), .046 * g, .044 * g, **up)
        loft(f"{side}LowerLeg", "Shell", (x(.095), .006, .49), (x(.095), .004, .115),
             [(0, .03, .035), (.06, .048 * g, .053 * g), (.3, .056 * g, .064 * g, -.006), (.7, .042 * g, .046 * g), (.95, .034 * g, .036 * g), (1, .026, .028)], **up)
        cap(f"{side}Foot", "Joint", (x(.095), 0, .115), (x(.095), 0, .07), .034 * g, .037 * g, **up)
        loft(f"{side}Foot", "Shell", (x(.095), .065, .042), (x(.095), -.135, .032),
             [(0, .025, .022), (.1, .038 * g, .036), (.45, .044 * g, .044), (.85, .047 * g, .030), (1, .044 * g, .026)], square=3, **up)
        loft(f"{side}Toes", "Shell", (x(.095), -.125, .030), (x(.095), -.215, .022),
             [(0, .043 * g, .024), (.5, .044 * g, .021), (.85, .034 * g, .016), (1, .018, .009)], square=3, **up)
    return body.finish(rig)


def build_katana(rig, name, bone, origin, basis, blade, saya):
    mats = {k: material(f"Katana_{k}", c) for k, c in KATANA.items()}
    sword = Body(name, mats)
    at = lambda along, edge=0.0: origin + basis[:, 0] * along + basis[:, 1] * edge
    edge = tuple(basis[:, 1])
    curve = lambda u: -0.030 * (u ** 2)
    if name != "Scabbard":
        sword.loft(bone, "Wrap", at(-.15), at(.088), [(0, .010, .008), (.04, .017, .013), (.5, .0155, .012), (1, .017, .013)], side=edge)
        sword.loft(bone, "Brass", at(.090), at(.100), [(0, .034, .030), (1, .034, .030)], side=edge)
    if blade or saya:
        mat, w, d, length = ("Saya", .025, .015, .74) if saya else ("Steel", .021, .005, .72)
        rows = [(u, w, d, 0, curve(u)) for u in np.linspace(0, .94, 12)]
        rows.append((1, w * (.8 if saya else .12), d * (.8 if saya else .3), 0, curve(1) - (0 if saya else .008)))
        sword.loft(bone, mat, at(.102), at(.102 + length), rows, side=edge, n=10)
    if saya:
        sword.loft(bone, "Accent" if "Accent" in mats else "Brass", at(.16), at(.185), [(0, .025, .019), (1, .025, .019)], side=edge)
    return sword.finish(rig)


def bake(rig, kind):
    rest = {b.name: np.array(b.matrix_local.to_3x3()) for b in rig.data.bones}
    rig.animation_data_create()
    for name, (owner, frames, _, pose_at) in CLIPS.items():
        if owner != kind:
            continue
        action = bpy.data.actions.new(name)
        action.use_fake_user = True
        rig.animation_data.action = action
        events, last = EVENTS[name], {}
        for f in range(frames + 1):
            R, P, _ = solve(pose_at(f))
            for bone, (parent, _, _) in BONES.items():
                pb = rig.pose.bones[bone]
                up = R[parent] if parent else np.eye(3)
                q = Matrix(rest[bone].T @ up.T @ R[bone] @ rest[bone]).to_quaternion()
                if bone in last and last[bone].dot(q) < 0:
                    q.negate()
                last[bone] = pb.rotation_quaternion = q
                pb.keyframe_insert("rotation_quaternion", frame=f)
                if bone == "Hips":
                    pb.location = Vector(rest[bone].T @ (P[bone] - REST[bone]))
                    pb.keyframe_insert("location", frame=f)
            if kind == "hero":
                drawn = (events.get("armed") or f >= events.get("draw", frames + 1)) and f < events.get("sheathe", frames + 1)
                for socket, shown in (("Katana_Hand", drawn), ("Katana_Hip", not drawn)):
                    pb = rig.pose.bones[socket]
                    pb.scale = (1, 1, 1) if shown else (0.001,) * 3
                    pb.keyframe_insert("scale", frame=f)
        action.use_frame_range = True
        action.frame_start, action.frame_end = 0, frames
        for marker in ("draw", "contact", "cancel_from", "sheathe"):
            if marker in events:
                action.pose_markers.new(marker).frame = events[marker]
    rig.animation_data.action = bpy.data.actions["Stand" if kind == "hero" else "Mob_Stand"]


def export(rig, actions_of, fbx, glb):
    """Export one character. Actions of the other character are set aside so they stay out of its file."""
    bpy.ops.object.select_all(action="DESELECT")
    for obj in [rig, *rig.children]:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = rig
    others = {a: a.name for a in bpy.data.actions if a.name not in actions_of}
    track_source = rig.animation_data.action
    rig.animation_data.action = None
    for name in actions_of:
        strip_track = rig.animation_data.nla_tracks.new()
        strip_track.name = name
        strip = strip_track.strips.new(name, 0, bpy.data.actions[name])
        strip.name = name
    bpy.ops.export_scene.fbx(
        filepath=str(fbx), use_selection=True, object_types={"ARMATURE", "MESH"}, add_leaf_bones=False,
        apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_anim=True,
        bake_anim_use_nla_strips=True, bake_anim_use_all_actions=False, bake_anim_simplify_factor=0.0,
        mesh_smooth_type="FACE")
    bpy.ops.export_scene.gltf(
        filepath=str(glb), export_format="GLB", use_selection=True, export_animation_mode="NLA_TRACKS",
        export_force_sampling=True, export_optimize_animation_size=True, export_yup=True)
    for t in list(rig.animation_data.nla_tracks):
        rig.animation_data.nla_tracks.remove(t)
    rig.animation_data.action = track_source
    assert all(a.name == n for a, n in others.items())


def main():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.fps, scene.frame_start, scene.frame_end = FPS, 0, 180
    (ROOT / "fbx").mkdir(exist_ok=True)
    (ROOT / "viewer").mkdir(exist_ok=True)

    hero = build_armature("HeroRig", katana=True)
    build_robot(hero, "hero")
    hip_grip = TSUBA - SHEATH_FRAME[:, 0] * GRIP_TO_TSUBA
    build_katana(hero, "Scabbard", "Hips", hip_grip, SHEATH_FRAME, blade=False, saya=True)
    build_katana(hero, "Katana_Sheathed", "Katana_Hip", hip_grip, SHEATH_FRAME, blade=False, saya=False)
    build_katana(hero, "Katana_Drawn", "Katana_Hand", HAND_GRIP, HAND_FRAME, blade=True, saya=False)
    mob = build_armature("MobRig", katana=False)
    build_robot(mob, "mob")

    for rig, kind, file in ((hero, "hero", "HeroRobot"), (mob, "mob", "MobRobot")):
        bake(rig, kind)
        names = [n for n, c in CLIPS.items() if c[0] == kind]
        export(rig, names, ROOT / "fbx" / f"{file}.fbx", ROOT / "viewer" / f"{file}.glb")
        tris = sum(len(p.vertices) - 2 for o in rig.children for p in o.data.polygons)
        print(f"{file}: {len(names)} clips, {tris} triangles")

    timing = {"fps": FPS, "feel": FEEL, "rules": RULES,
              "clips": {n: {"frames": c[1], "loop": c[2], **EVENTS[n]} for n, c in CLIPS.items()}}
    (ROOT / "viewer" / "timing.json").write_text(json.dumps(timing, indent=2) + "\n")

    mob.location.x = 1.6
    light = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
    light.rotation_euler = (0.9, 0.2, 0.6)
    scene.collection.objects.link(light)
    bpy.ops.wm.save_as_mainfile(filepath=str(HERE / "hero_mockup.blend"), compress=True)


main()
