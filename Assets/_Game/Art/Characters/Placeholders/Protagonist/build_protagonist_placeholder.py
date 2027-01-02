"""Build a livestream-safe adult male protagonist placeholder.

Scale and silhouette only: hair over the eyes, sheathed katana at the left hip.
This is not a finished hero and does not treat unapproved character sheets as final.
"""
import math
import os

import bpy
from mathutils import Euler, Vector

OUT_DIR = os.path.dirname(os.path.abspath(__file__))
FBX_PATH = os.path.join(OUT_DIR, "protagonist_placeholder_rigged.fbx")
BLEND_PATH = os.path.join(OUT_DIR, "protagonist_placeholder_rigged.blend")


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.fps = 60


def mat(name, color, roughness=0.55, metallic=0.0):
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    bsdf = material.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    return material


def finish(obj, name, material):
    obj.name = name
    if obj.data.materials:
        obj.data.materials[0] = material
    else:
        obj.data.materials.append(material)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    return obj


def cube(name, material, location, scale):
    bpy.ops.mesh.primitive_cube_add(size=1, location=location)
    obj = bpy.context.active_object
    obj.scale = scale
    return finish(obj, name, material)


def sphere(name, material, location, scale):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=18, ring_count=12, location=location)
    obj = bpy.context.active_object
    obj.scale = scale
    return finish(obj, name, material)


def cylinder(name, material, location, radius, depth, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(radius=radius, depth=depth, location=location, vertices=14)
    obj = bpy.context.active_object
    obj.rotation_euler = Euler(rotation)
    return finish(obj, name, material)


def cylinder_between(name, material, start, end, radius):
    start = Vector(start)
    end = Vector(end)
    direction = end - start
    length = direction.length
    mid = (start + end) * 0.5
    bpy.ops.mesh.primitive_cylinder_add(radius=radius, depth=length, location=mid, vertices=14)
    obj = bpy.context.active_object
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = direction.to_track_quat("Z", "Y")
    return finish(obj, name, material)


def bone(arm, name, head, tail, parent=None):
    edit = arm.data.edit_bones.new(name)
    edit.head = Vector(head)
    edit.tail = Vector(tail)
    if parent:
        edit.parent = arm.data.edit_bones[parent]
        edit.use_connect = False
    return edit


def build_armature():
    arm_data = bpy.data.armatures.new("Armature")
    arm = bpy.data.objects.new("Armature", arm_data)
    bpy.context.scene.collection.objects.link(arm)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode="EDIT")

    bone(arm, "Hips", (0, 0, 0.96), (0, 0, 1.08))
    bone(arm, "Spine", (0, 0, 1.08), (0, 0, 1.22), "Hips")
    bone(arm, "Chest", (0, 0, 1.22), (0, 0, 1.38), "Spine")
    bone(arm, "UpperChest", (0, 0, 1.38), (0, 0, 1.50), "Chest")
    bone(arm, "Neck", (0, 0, 1.50), (0, 0, 1.60), "UpperChest")
    bone(arm, "Head", (0, 0, 1.60), (0, 0, 1.78), "Neck")

    bone(arm, "Left_Shoulder", (0.05, 0, 1.48), (0.18, 0, 1.48), "UpperChest")
    bone(arm, "Left_UpperArm", (0.18, 0, 1.48), (0.46, 0, 1.48), "Left_Shoulder")
    bone(arm, "Left_LowerArm", (0.46, 0, 1.48), (0.72, 0, 1.48), "Left_UpperArm")
    bone(arm, "Left_Hand", (0.72, 0, 1.48), (0.86, 0, 1.48), "Left_LowerArm")

    bone(arm, "Right_Shoulder", (-0.05, 0, 1.48), (-0.18, 0, 1.48), "UpperChest")
    bone(arm, "Right_UpperArm", (-0.18, 0, 1.48), (-0.46, 0, 1.48), "Right_Shoulder")
    bone(arm, "Right_LowerArm", (-0.46, 0, 1.48), (-0.72, 0, 1.48), "Right_UpperArm")
    bone(arm, "Right_Hand", (-0.72, 0, 1.48), (-0.86, 0, 1.48), "Right_LowerArm")

    bone(arm, "Left_UpperLeg", (0.10, 0, 0.96), (0.11, 0, 0.52), "Hips")
    bone(arm, "Left_LowerLeg", (0.11, 0, 0.52), (0.11, 0, 0.10), "Left_UpperLeg")
    bone(arm, "Left_Foot", (0.11, 0, 0.10), (0.11, -0.16, 0.04), "Left_LowerLeg")
    bone(arm, "Left_Toes", (0.11, -0.16, 0.04), (0.11, -0.24, 0.03), "Left_Foot")

    bone(arm, "Right_UpperLeg", (-0.10, 0, 0.96), (-0.11, 0, 0.52), "Hips")
    bone(arm, "Right_LowerLeg", (-0.11, 0, 0.52), (-0.11, 0, 0.10), "Right_UpperLeg")
    bone(arm, "Right_Foot", (-0.11, 0, 0.10), (-0.11, -0.16, 0.04), "Right_LowerLeg")
    bone(arm, "Right_Toes", (-0.11, -0.16, 0.04), (-0.11, -0.24, 0.03), "Right_Foot")

    bone(arm, "Katana_Hip", (0.16, 0.04, 1.02), (0.23, 0.40, 0.38), "Hips")

    bpy.ops.object.mode_set(mode="OBJECT")
    arm.data.bones["Katana_Hip"].use_deform = True
    return arm


def build_body(arm):
    jacket = mat("Placeholder_Jacket", (0.27, 0.31, 0.38), 0.58)
    pants = mat("Placeholder_Pants", (0.20, 0.18, 0.16), 0.68)
    skin = mat("Placeholder_Skin", (0.74, 0.60, 0.50), 0.52)
    hair = mat("Placeholder_Hair", (0.03, 0.03, 0.035), 0.42)
    boot = mat("Placeholder_Boot", (0.10, 0.09, 0.08), 0.48)
    saya = mat("Placeholder_Saya", (0.05, 0.05, 0.06), 0.35, 0.2)
    hilt = mat("Placeholder_Hilt", (0.42, 0.32, 0.18), 0.4, 0.15)
    wrap = mat("Placeholder_Wrap", (0.55, 0.16, 0.14), 0.55)

    parts = [
        (cube("Pelvis", pants, (0, 0.00, 0.98), (0.34, 0.22, 0.20)), "Hips"),
        (cube("Torso", jacket, (0, 0.00, 1.26), (0.40, 0.24, 0.40)), "Chest"),
        (cube("Shoulders", jacket, (0, 0.00, 1.46), (0.46, 0.22, 0.12)), "UpperChest"),
        (cylinder("NeckMesh", skin, (0, 0.00, 1.56), 0.055, 0.12), "Neck"),
        (sphere("HeadMesh", skin, (0, 0.00, 1.68), (0.11, 0.125, 0.125)), "Head"),
        (cube("Jaw", skin, (0, -0.03, 1.60), (0.14, 0.12, 0.08)), "Head"),
        (sphere("HairCap", hair, (0, 0.015, 1.735), (0.125, 0.135, 0.105)), "Head"),
        (cube("HairBangs", hair, (0, -0.128, 1.675), (0.20, 0.045, 0.11)), "Head"),
        (cube("HairSideL", hair, (0.105, -0.02, 1.64), (0.045, 0.14, 0.18)), "Head"),
        (cube("HairSideR", hair, (-0.105, -0.02, 1.64), (0.045, 0.14, 0.18)), "Head"),
        (cube("HairBack", hair, (0, 0.10, 1.66), (0.18, 0.06, 0.16)), "Head"),
        # Limb pieces overlap at every joint so a raised arm or bent knee stays closed.
        (sphere("ShoulderL", jacket, (0.18, 0, 1.48), (0.078, 0.078, 0.078)), "Left_UpperArm"),
        (cylinder_between("UpperArmL", jacket, (0.12, 0, 1.48), (0.52, 0, 1.48), 0.062), "Left_UpperArm"),
        (sphere("ElbowL", jacket, (0.46, 0, 1.48), (0.068, 0.068, 0.068)), "Left_UpperArm"),
        (cylinder_between("LowerArmL", jacket, (0.40, 0, 1.48), (0.76, 0, 1.48), 0.054), "Left_LowerArm"),
        (sphere("WristL", jacket, (0.72, 0, 1.48), (0.058, 0.058, 0.058)), "Left_LowerArm"),
        (cube("HandL", skin, (0.80, 0, 1.48), (0.14, 0.07, 0.045)), "Left_Hand"),
        (sphere("ShoulderR", jacket, (-0.18, 0, 1.48), (0.078, 0.078, 0.078)), "Right_UpperArm"),
        (cylinder_between("UpperArmR", jacket, (-0.12, 0, 1.48), (-0.52, 0, 1.48), 0.062), "Right_UpperArm"),
        (sphere("ElbowR", jacket, (-0.46, 0, 1.48), (0.068, 0.068, 0.068)), "Right_UpperArm"),
        (cylinder_between("LowerArmR", jacket, (-0.40, 0, 1.48), (-0.76, 0, 1.48), 0.054), "Right_LowerArm"),
        (sphere("WristR", jacket, (-0.72, 0, 1.48), (0.058, 0.058, 0.058)), "Right_LowerArm"),
        (cube("HandR", skin, (-0.80, 0, 1.48), (0.14, 0.07, 0.045)), "Right_Hand"),
        (sphere("HipL", pants, (0.105, 0, 0.94), (0.092, 0.092, 0.092)), "Left_UpperLeg"),
        (cylinder_between("ThighL", pants, (0.105, 0, 1.00), (0.11, 0, 0.46), 0.080), "Left_UpperLeg"),
        (sphere("KneeL", pants, (0.11, 0, 0.52), (0.078, 0.078, 0.078)), "Left_UpperLeg"),
        (cylinder_between("ShinL", pants, (0.11, 0, 0.58), (0.11, 0, 0.06), 0.062), "Left_LowerLeg"),
        (sphere("AnkleL", pants, (0.11, 0, 0.10), (0.064, 0.064, 0.064)), "Left_LowerLeg"),
        (cube("BootL", boot, (0.11, -0.06, 0.055), (0.13, 0.26, 0.12)), "Left_Foot"),
        (sphere("HipR", pants, (-0.105, 0, 0.94), (0.092, 0.092, 0.092)), "Right_UpperLeg"),
        (cylinder_between("ThighR", pants, (-0.105, 0, 1.00), (-0.11, 0, 0.46), 0.080), "Right_UpperLeg"),
        (sphere("KneeR", pants, (-0.11, 0, 0.52), (0.078, 0.078, 0.078)), "Right_UpperLeg"),
        (cylinder_between("ShinR", pants, (-0.11, 0, 0.58), (-0.11, 0, 0.06), 0.062), "Right_LowerLeg"),
        (sphere("AnkleR", pants, (-0.11, 0, 0.10), (0.064, 0.064, 0.064)), "Right_LowerLeg"),
        (cube("BootR", boot, (-0.11, -0.06, 0.055), (0.13, 0.26, 0.12)), "Right_Foot"),
    ]
    for obj, bone_name in parts:
        bind_rigid(obj, arm, bone_name)

    bpy.ops.object.select_all(action="DESELECT")
    for obj, _bone in parts:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = parts[0][0]
    bpy.ops.object.join()
    body = bpy.context.active_object
    body.name = "Protagonist_Body"
    bpy.ops.object.shade_smooth()

    # Sheathed katana on the left hip, angled down and back so it clears the thigh.
    hilt_top = (0.145, -0.01, 1.20)
    guard_pos = (0.175, 0.08, 0.98)
    saya_tip = (0.24, 0.46, 0.32)
    katana_parts = [
        cylinder_between("Katana_Saya", saya, guard_pos, saya_tip, 0.028),
        cylinder_between("Katana_Hilt", hilt, hilt_top, guard_pos, 0.020),
        cube("Katana_Guard", wrap, guard_pos, (0.10, 0.024, 0.024)),
    ]
    bpy.ops.object.select_all(action="DESELECT")
    for obj in katana_parts:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = katana_parts[0]
    bpy.ops.object.join()
    katana = bpy.context.active_object
    katana.name = "Katana_Sheathed"

    bind_rigid(katana, arm, "Katana_Hip")
    return body, katana


def bind_auto(mesh, arm):
    bpy.ops.object.select_all(action="DESELECT")
    mesh.select_set(True)
    arm.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.parent_set(type="ARMATURE_AUTO")
    mesh.parent = arm


def bind_rigid(mesh, arm, bone_name):
    mesh.parent = arm
    mod = mesh.modifiers.new("Armature", "ARMATURE")
    mod.object = arm
    group = mesh.vertex_groups.new(name=bone_name)
    group.add([v.index for v in mesh.data.vertices], 1.0, "REPLACE")


def strip_group(mesh, name):
    group = mesh.vertex_groups.get(name)
    if group:
        mesh.vertex_groups.remove(group)


def add_idle(arm):
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode="POSE")
    action = bpy.data.actions.new("Idle")
    arm.animation_data_create()
    arm.animation_data.action = action

    def key(name, frame, rot):
        pb = arm.pose.bones[name]
        pb.rotation_mode = "XYZ"
        pb.rotation_euler = Euler(rot)
        pb.keyframe_insert(data_path="rotation_euler", frame=frame)

    for frame, breath, sway in ((1, 0.0, 0.0), (30, 0.035, 0.025), (60, 0.0, 0.0)):
        key("Spine", frame, (breath, 0.0, sway * 0.3))
        key("Chest", frame, (breath * 0.6, 0.0, 0.0))
        key("Head", frame, (-breath * 0.35, 0.0, -sway * 0.3))
        key("Left_UpperArm", frame, (0.0, 0.0, 0.06 + sway))
        key("Right_UpperArm", frame, (0.0, 0.0, -0.06 - sway))
    bpy.ops.object.mode_set(mode="OBJECT")
    action.use_fake_user = True
    bpy.context.scene.frame_start = 1
    bpy.context.scene.frame_end = 60


def export_fbx():
    bpy.ops.export_scene.fbx(
        filepath=FBX_PATH,
        use_selection=False,
        object_types={"ARMATURE", "MESH"},
        add_leaf_bones=False,
        bake_anim=True,
        bake_anim_use_all_actions=True,
        bake_anim_force_startend_keying=True,
        armature_nodetype="NULL",
        axis_forward="-Z",
        axis_up="Y",
        apply_scale_options="FBX_SCALE_ALL",
        path_mode="AUTO",
        embed_textures=False,
    )


def main():
    reset_scene()
    arm = build_armature()
    build_body(arm)
    add_idle(arm)
    bpy.ops.wm.save_as_mainfile(filepath=BLEND_PATH)
    export_fbx()
    print("WROTE", FBX_PATH)


if __name__ == "__main__":
    main()
