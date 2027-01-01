"""Shared humanoid skeleton and pose solver for the animation mock-up.

Poses are written in character space: (left, forward, up) in metres, with the
ground at 0. Rotations are (pitch, yaw, roll) in degrees: pitch leans forward,
yaw turns left, roll leans left.
"""
import numpy as np

FPS = 60

# Bone: (parent, head, tail) in Blender space. Faces -Y, +X is the left side.
# The rest pose is a T-pose with Unity Humanoid names, so Avatar mapping is automatic.
BONES = {
    "Hips": (None, (0, 0, 0.98), (0, 0, 1.08)),
    "Spine": ("Hips", (0, 0, 1.08), (0, 0, 1.24)),
    "Chest": ("Spine", (0, 0, 1.24), (0, 0, 1.49)),
    "Neck": ("Chest", (0, 0, 1.49), (0, 0, 1.58)),
    "Head": ("Neck", (0, 0, 1.58), (0, 0, 1.82)),
}
for _side, _s in (("Left", 1), ("Right", -1)):
    BONES.update({
        f"{_side}Shoulder": ("Chest", (0.04 * _s, 0, 1.44), (0.18 * _s, 0, 1.45)),
        f"{_side}UpperArm": (f"{_side}Shoulder", (0.18 * _s, 0, 1.45), (0.46 * _s, 0, 1.45)),
        f"{_side}LowerArm": (f"{_side}UpperArm", (0.46 * _s, 0, 1.45), (0.72 * _s, 0, 1.45)),
        f"{_side}Hand": (f"{_side}LowerArm", (0.72 * _s, 0, 1.45), (0.84 * _s, 0, 1.45)),
        f"{_side}UpperLeg": ("Hips", (0.095 * _s, 0, 0.93), (0.095 * _s, 0, 0.50)),
        f"{_side}LowerLeg": (f"{_side}UpperLeg", (0.095 * _s, 0, 0.50), (0.095 * _s, 0, 0.085)),
        f"{_side}Foot": (f"{_side}LowerLeg", (0.095 * _s, 0, 0.085), (0.095 * _s, -0.13, 0.025)),
        f"{_side}Toes": (f"{_side}Foot", (0.095 * _s, -0.13, 0.025), (0.095 * _s, -0.21, 0.025)),
    })

REST = {name: np.array(head, float) for name, (_, head, _) in BONES.items()}


def unit(v):
    v = np.asarray(v, float)
    return v / max(np.linalg.norm(v), 1e-9)


def to_blender(v):
    return np.array([v[0], -v[1], v[2]], float)


def euler(pyr):
    p, y, r = np.radians(np.asarray(pyr, float))
    cp, sp, cy, sy, cr, sr = np.cos(p), np.sin(p), np.cos(y), np.sin(y), np.cos(r), np.sin(r)
    rx = np.array([[1, 0, 0], [0, cp, -sp], [0, sp, cp]])
    ry = np.array([[cr, 0, sr], [0, 1, 0], [-sr, 0, cr]])
    rz = np.array([[cy, -sy, 0], [sy, cy, 0], [0, 0, 1]])
    return rz @ rx @ ry


def frame(a, b):
    """Orthonormal basis with the first axis along a and the second as close to b as possible."""
    a = unit(a)
    b = unit(np.asarray(b, float) - a * np.dot(a, b))
    return np.stack([a, b, np.cross(a, b)], axis=1)


def slerp(r0, r1, t):
    if t <= 0:
        return r0
    if t >= 1:
        return r1
    d = r0.T @ r1
    angle = np.arccos(np.clip((np.trace(d) - 1) / 2, -1, 1))
    if angle < 1e-6:
        return r0
    k = (d - d.T) / (2 * np.sin(angle))
    return r0 @ (np.eye(3) + np.sin(angle * t) * k + (1 - np.cos(angle * t)) * k @ k)


def swing_to(a, b):
    """Shortest rotation taking unit vector a onto unit vector b."""
    v, c = np.cross(a, b), float(np.dot(a, b))
    k = np.array([[0, -v[2], v[1]], [v[2], 0, -v[0]], [-v[1], v[0], 0]])
    return np.eye(3) + k + k @ k / max(1 + c, 1e-6)


# --- Katana -----------------------------------------------------------------
# The sheathed katana hangs off the Hips. The saya runs back and down, edge out.
TSUBA = np.array([0.215, -0.17, 1.03])
SAYA_DIR = unit([0.16, 0.88, -0.42])
SHEATH_FRAME = frame(SAYA_DIR, np.cross(SAYA_DIR, [0, 0, 1]))
GRIP_TO_TSUBA = 0.10
HILT_GRIP = TSUBA - SAYA_DIR * GRIP_TO_TSUBA

# How the right fist holds it in the rest pose: thumb side is -Y, knuckles -X.
_K, _T = np.array([-1.0, 0, 0]), np.array([0, -1.0, 0])
HAND_FRAME = frame(0.75 * _K + 0.66 * _T, 0.66 * _K - 0.75 * _T)
HAND_GRIP = REST["RightHand"] + np.array([-0.075, 0, -0.022])
LEFT_HAND_FRAME = frame(-0.75 * _K + 0.66 * _T, -0.66 * _K - 0.75 * _T)
LEFT_GRIP_BACK = 0.095  # How far behind the right fist the left one holds a two-handed grip.


def sword_hand_rotation(blade, edge, hand_frame=HAND_FRAME):
    return frame(blade, edge) @ hand_frame.T


def two_bone(root, target, pole, l1, l2):
    d = target - root
    dist = np.linalg.norm(d)
    reach = np.clip(dist, abs(l1 - l2) + 1e-3, (l1 + l2) * 0.998)
    d = d / max(dist, 1e-9)
    p = np.asarray(pole, float)
    p = unit(p - d * np.dot(d, p))
    cos_a = (l1 ** 2 + reach ** 2 - l2 ** 2) / (2 * l1 * reach)
    a = np.arccos(np.clip(cos_a, -1, 1))
    mid = root + d * l1 * np.cos(a) + p * l1 * np.sin(a)
    return mid, root + d * reach, p, max(0.0, dist - (l1 + l2))


def solve(pose):
    """Turn one pose dict into per-bone world rotations (as deltas from rest) and head positions."""
    R, P = {}, {}

    def place(name, rotation):
        parent = BONES[name][0]
        P[name] = P[parent] + R[parent] @ (REST[name] - REST[parent])
        R[name] = rotation

    R["Hips"] = euler(pose["hips_rot"])
    P["Hips"] = REST["Hips"] + to_blender(pose["hips_pos"])
    place("Spine", R["Hips"] @ euler(pose["spine"]))
    place("Chest", R["Spine"] @ euler(pose["chest"]))
    head = euler(pose["head"])
    place("Neck", slerp(R["Chest"], head, 0.5))
    place("Head", head)

    info = {"overreach": 0.0}
    hips = lambda rest_point: P["Hips"] + R["Hips"] @ (rest_point - REST["Hips"])

    hilt_rot = R["Hips"] @ sword_hand_rotation(SHEATH_FRAME[:, 0], SHEATH_FRAME[:, 1])
    sword_rot, sword_pos = hilt_rot, hips(HILT_GRIP)
    if pose["sword"] is not None:
        grip, blade, edge = (to_blender(v) for v in pose["sword"])
        # Ease onto the exact sheathed transform at the swap frames, so the katana never pops.
        near = pose["sword_to_hilt"]
        sword_rot = slerp(sword_hand_rotation(blade, edge), hilt_rot, near)
        sword_pos = grip * (1 - near) + sword_pos * near

    for side, s, k in (("Left", 1, "l"), ("Right", -1, "r")):
        # Legs: the ball of the foot is the target, so planted toes never slide.
        place(f"{side}UpperLeg", np.eye(3))
        pitch, yaw = pose[f"{k}foot_rot"]
        foot = euler((pitch, yaw, 0))
        ball = to_blender(pose[f"{k}foot"]) + [0, 0, REST["LeftToes"][2]]
        ankle = ball - foot @ (REST[f"{side}Toes"] - REST[f"{side}Foot"])
        hip = P[f"{side}UpperLeg"]
        knee, ankle, pole, over = two_bone(hip, ankle, to_blender(pose[f"{k}knee"]), 0.43, 0.415)
        info["overreach"] = max(info["overreach"], over)
        rest = frame([0, 0, -1], [0, -1, 0])
        R[f"{side}UpperLeg"] = frame(knee - hip, pole) @ rest.T
        place(f"{side}LowerLeg", frame(ankle - knee, pole) @ rest.T)
        place(f"{side}Foot", foot)
        place(f"{side}Toes", foot @ euler((-pose[f"{k}toe"], 0, 0)))

        # Arms
        place(f"{side}Shoulder", R["Chest"] @ euler(pose[f"{k}clav"]))
        place(f"{side}UpperArm", np.eye(3))
        shoulder = P[f"{side}UpperArm"]
        rest = frame([s, 0, 0], [0, 1, 0])
        pole_in = to_blender(pose[f"{k}elbow"])
        free_wrist = to_blender(pose[f"{k}hand"])

        def arm(wrist):
            elbow, w, pole, _ = two_bone(shoulder, wrist, pole_in, 0.28, 0.26)
            return frame(elbow - shoulder, pole) @ rest.T, frame(w - elbow, pole) @ rest.T

        free_hand = arm(free_wrist)[1] @ euler(pose[f"{k}hand_rot"])
        if side == "Left":
            grip_rot = R["Hips"] @ frame(-SAYA_DIR, [-0.8, 0, -0.55]) @ frame([0, -1, 0], [1, 0, 0]).T
            grip_pos = hips(TSUBA + SAYA_DIR * 0.075)
            weight = pose["on_saya"]
            offset = np.array([0.075, 0, -0.022])
            both = pose["two_hands"]
            if both > 0:
                held = sword_rot @ HAND_FRAME
                grip_rot = slerp(grip_rot, held @ LEFT_HAND_FRAME.T, both)
                grip_pos = grip_pos * (1 - both) + (sword_pos - held[:, 0] * LEFT_GRIP_BACK) * both
                weight = max(weight, both)
        else:
            grip_rot, grip_pos = sword_rot, sword_pos
            weight = pose["on_hilt"] if pose["sword"] is None else 1.0
            offset = HAND_GRIP - REST["RightHand"]
        hand = slerp(free_hand, grip_rot, weight)
        wrist = free_wrist * (1 - weight) + (grip_pos - grip_rot @ offset) * weight
        upper, lower = arm(wrist)
        # Share the wrist's twist with the forearm, like a real one, so a skinned arm will not candy-wrap.
        axis = np.array([s, 0, 0.0])
        hand_dir = hand @ axis
        fore_dir = lower @ axis
        info[f"{side}_wrist"] = np.degrees(np.arccos(np.clip(hand_dir @ fore_dir, -1, 1)))
        local = lower.T @ hand
        swing = swing_to(axis, local @ axis)
        lower = lower @ slerp(np.eye(3), swing.T @ local, 0.5)
        R[f"{side}UpperArm"] = upper
        place(f"{side}LowerArm", lower)
        place(f"{side}Hand", hand)
        info[f"{side}_arm_miss"] = float(np.linalg.norm(P[f"{side}Hand"] - wrist))
    info["grip"] = P["RightHand"] + R["RightHand"] @ (HAND_GRIP - REST["RightHand"])
    info["blade"] = R["RightHand"] @ HAND_FRAME[:, 0]
    info["hilt"] = hips(HILT_GRIP)
    return R, P, info
