"""Every clip in the mock-up, as poses over time. Edit numbers here, then rerun build.py.

Units and axes are described in rig.py. Frames are at 60 FPS.
All clips are in place. Code moves the character.
"""
import math

import numpy as np

# --- Locomotion tuning ------------------------------------------------------
# speed is the ground speed the feet are built for. Play the clip at
# (actual speed / speed) and planted feet do not slide.
JOG = dict(
    frames=42, speed=3.8, duty=0.30, lean=7, chest_lean=5, drop=-0.075, bob=0.032,
    sway=0.018, hip_yaw=7, hip_roll=4, chest_yaw=9, width=0.075, plant_ahead=0.53,
    lift=[(0, 0), (0.2, 0.20), (0.42, 0.33), (0.68, 0.22), (0.88, 0.085), (1, 0)],
    travel=[(0, 0), (0.12, -0.05), (0.42, 0.42), (0.72, 0.95), (0.9, 1.05), (1, 1)],
    foot=[(0, 52), (0.2, 72), (0.42, 50), (0.7, 8), (0.9, -8), (1, -3)], toe_off=52, land=-3,
)
SPRINT = dict(
    frames=30, speed=8.0, duty=0.20, lean=19, chest_lean=10, drop=-0.13, bob=0.026,
    sway=0.010, hip_yaw=11, hip_roll=4, chest_yaw=7, width=0.055, plant_ahead=0.52,
    lift=[(0, 0), (0.18, 0.30), (0.40, 0.50), (0.66, 0.40), (0.88, 0.15), (1, 0)],
    travel=[(0, 0), (0.10, -0.08), (0.38, 0.34), (0.68, 1.02), (0.88, 1.16), (1, 1)],
    foot=[(0, 60), (0.18, 84), (0.40, 66), (0.68, 14), (0.9, -2), (1, 8)], toe_off=60, land=8,
)

# --- Event frames and code-side feel values ----------------------------------
# build.py writes these to timing.json for the viewer and for Unity animation events.
EVENTS = {
    "Stand": {}, "Jog": {"speed": JOG["speed"]}, "Sprint": {"speed": SPRINT["speed"]},
    "Attack_Light1": {"draw": 5, "active": [11, 14], "contact": 12, "cancel_from": 20, "sheathe": 50},
    "Attack_Light1_Whiff": {"draw": 5, "active": [11, 14], "contact": 12, "cancel_from": 38, "sheathe": 68},
    "Hit_Light": {"cancel_from": 18}, "Hit_Heavy": {"cancel_from": 42},
    "Dodge": {"invulnerable": [2, 13], "cancel_from": 15,
              "move": {"frames": [0, 12], "left": 0.95, "forward": 0.0}},
    "Mob_Stand": {},
    "Mob_Attack": {"telegraph": [0, 27], "active": [31, 34], "contact": 32, "cancel_from": 58,
                   "move": {"frames": [25, 32], "left": 0.0, "forward": 0.40}},
    "Mob_Attack_Whiff": {"telegraph": [0, 27], "active": [31, 34], "contact": 32, "cancel_from": 84,
                         "move": {"frames": [25, 32], "left": 0.0, "forward": 0.40}},
    "Mob_Hit_Light": {"cancel_from": 20}, "Mob_Hit_Heavy": {"cancel_from": 48},
    "Mob_Dodge": {"invulnerable": [2, 13], "cancel_from": 17,
                  "move": {"frames": [1, 13], "left": 0.0, "forward": -0.75}},
}
FEEL = {
    "blend_seconds": 0.12,
    "hitstop_light_frames": 4,
    "hitstop_heavy_frames": 7,
    "counter_hitstop_frames": 12,
    "counter_slowdown_frames": 16,
    "counter_slowdown_scale": 0.5,
    "near_miss_slowdown_frames": 12,
    "near_miss_slowdown_scale": 0.5,
    "victim_shake_metres": 0.035,
    "knockback_light_metres": 0.35,
    "knockback_heavy_metres": 0.95,
    "camera_kick_metres": 0.05,
}

# --- Keying helpers -----------------------------------------------------------


def curve(keys, t):
    """Monotone cubic through (frame, value) keys: smooth, and it never overshoots a key."""
    xs = [k[0] for k in keys]
    ys = [np.asarray(k[1], float) for k in keys]
    if t <= xs[0]:
        return ys[0].copy()
    if t >= xs[-1]:
        return ys[-1].copy()
    i = max(j for j, x in enumerate(xs) if x <= t)
    h = [b - a for a, b in zip(xs, xs[1:])]
    d = [(b - a) / g for a, b, g in zip(ys, ys[1:], h)]

    def slope(j):
        if j == 0 or j == len(xs) - 1:
            return np.zeros_like(ys[0])
        a, b = d[j - 1], d[j]
        w1, w2 = 2 * h[j] + h[j - 1], h[j] + 2 * h[j - 1]
        with np.errstate(divide="ignore", invalid="ignore"):
            m = (w1 + w2) / (w1 / a + w2 / b)
        return np.where(a * b > 0, np.nan_to_num(m), 0.0)

    u = (t - xs[i]) / h[i]
    return ((1 + 2 * u) * (1 - u) ** 2 * ys[i] + u * (1 - u) ** 2 * h[i] * slope(i)
            + u * u * (3 - 2 * u) * ys[i + 1] + u * u * (u - 1) * h[i] * slope(i + 1))


def smooth(t, a, b):
    u = min(max((t - a) / (b - a), 0), 1)
    return u * u * (3 - 2 * u)


def ease_out(t, a, b):
    """Matches the root-motion curve the viewer uses, so planted feet can counter it."""
    u = min(max((t - a) / (b - a), 0), 1)
    return 1 - (1 - u) ** 2


# --- Base poses -----------------------------------------------------------------

HERO = dict(
    hips_pos=(0, 0, -0.045), hips_rot=(2, -14, 0), spine=(2, 4, 0), chest=(2, 6, 0), head=(0, 0, 0),
    lfoot=(0.13, 0.20, 0), lfoot_rot=(0, 4), lknee=(0.15, 1, 0), ltoe=0,
    rfoot=(-0.14, -0.06, 0), rfoot_rot=(0, -32), rknee=(-0.45, 1, 0), rtoe=0,
    lhand=(0.28, 0.05, 1.0), lhand_rot=(0, 0, 0), lelbow=(0.55, -0.8, -0.1), lclav=(0, 0, 0), on_saya=1.0,
    rhand=(-0.30, 0.10, 0.95), rhand_rot=(0, 0, 0), relbow=(-0.45, -0.9, 0), rclav=(0, 0, 0),
    on_hilt=0.0, sword=None, sword_to_hilt=0.0,
)
MOB = dict(
    HERO, hips_pos=(0, -0.02, -0.10), hips_rot=(8, -18, 0), spine=(8, 4, 0), chest=(8, 6, 0), head=(6, 0, 0),
    lfoot=(0.16, 0.24, 0), rfoot=(-0.17, -0.18, 0), on_saya=0.0,
    lhand=(0.24, 0.46, 1.22), rhand=(-0.24, 0.36, 1.14),
    lelbow=(0.7, -0.3, -0.7), relbow=(-0.7, -0.3, -0.7),
)


def carry_hands(pose, base, names=("lhand", "rhand")):
    """Hand keys are written for the base stance. Move them with the torso as it is thrown around."""
    delta = np.asarray(pose["hips_pos"], float) - base["hips_pos"]
    lean = sum(pose[b][0] - base[b][0] for b in ("hips_rot", "spine", "chest")) * 0.75
    tilt = sum(pose[b][2] - base[b][2] for b in ("hips_rot", "spine", "chest")) * 0.75
    delta = delta + 0.45 * np.sin(np.radians([tilt, lean, 0]))
    for name in names:
        pose[name] = pose[name] + delta
    return pose


def keyed(base, channels, t):
    pose = dict(base)
    for name, keys in channels.items():
        pose[name] = curve([(f, base[name] if v is None else v) for f, v in keys], t)
    return pose


# --- Standing, jog, sprint --------------------------------------------------------


def stand(t, n=180):
    w = 2 * math.pi * t / n
    breath, drift = math.sin(2 * w), math.sin(w)
    pose = dict(HERO)
    pose["hips_pos"] = (0.008 * drift, 0, -0.045 + 0.004 * breath)
    pose["chest"] = (2 - 1.4 * breath, 6 + 1.0 * drift, 0)
    pose["head"] = (0.6 * breath, 1.5 * drift, 0)
    pose["rhand"] = (-0.30 - 0.006 * breath, 0.10 + 0.010 * drift, 0.95 + 0.007 * breath)
    return pose


def run_foot(q, c, period):
    """Ball position, foot pitch and toe bend at cycle phase q, where 0 is touchdown."""
    stance = c["speed"] * c["duty"] * period
    front, back = stance * c["plant_ahead"], -stance * (1 - c["plant_ahead"])
    if q < c["duty"]:
        u = q / c["duty"]
        pitch = float(curve([(0, c["land"]), (0.2, 0), (0.5, 4), (1, c["toe_off"])], u))
        lift = 0.13 * math.sin(math.radians(max(-pitch, 0)))
        return front - stance * u, lift, pitch, max(pitch, 0)
    s = (q - c["duty"]) / (1 - c["duty"])
    fwd = back + (front - back) * float(curve(c["travel"], s))
    # Blend in the ground speed at lift-off and touchdown so the foot does not snap.
    pitch = float(curve(c["foot"], s))
    return fwd, float(curve(c["lift"], s)), pitch, c["toe_off"] * (1 - smooth(s, 0, 0.2))


def locomotion(t, c, sprinting):
    p = t / c["frames"]
    period = c["frames"] / 60
    w = 2 * math.pi
    mid = c["duty"] / 2
    stride = math.cos(w * p)
    weight = math.cos(w * (p - mid))
    bounce = -math.cos(2 * w * (p - mid))
    pose = dict(HERO)
    pose["hips_pos"] = (c["sway"] * weight, 0, c["drop"] + c["bob"] * bounce)
    pose["hips_rot"] = (c["lean"], -c["hip_yaw"] * stride, -c["hip_roll"] * weight)
    pose["spine"] = (c["chest_lean"] * 0.5, c["chest_yaw"] * stride, c["hip_roll"] * 0.6 * weight)
    pose["chest"] = (c["chest_lean"] * 0.5 + 1.5 * bounce, c["chest_yaw"] * stride, c["hip_roll"] * 0.4 * weight)
    pose["head"] = (8 if sprinting else 2, 0, 0)
    for k, s, phase in (("l", 1, p), ("r", -1, p + 0.5)):
        fwd, up, pitch, toe = run_foot(phase % 1, c, period)
        pose[f"{k}foot"] = (s * c["width"], fwd, up)
        pose[f"{k}foot_rot"] = (pitch, -4 * s)
        pose[f"{k}knee"] = (0.10 * s, 1, 0.25)
        pose[f"{k}toe"] = toe
    if sprinting:
        # Low and trailing: the free arm streams behind, the other pins the scabbard.
        pose["rhand"] = (-0.36 - 0.02 * bounce, -0.20 + 0.05 * stride, 1.13 + 0.025 * bounce)
        pose["relbow"] = (-0.8, -0.3, 0.5)
        pose["rhand_rot"] = (0, 0, 0)
        pose["rclav"] = (0, 12, 0)
        pose["lelbow"] = (0.75, -0.6, 0.3)
    else:
        pose["rhand"] = (-0.27 + 0.05 * (stride + 1) / 2, 0.16 + 0.24 * stride, 1.08 + 0.09 * stride)
        pose["relbow"] = (-0.45, -0.9, -0.25)
    return pose


# --- Attack: quick-draw cut, then resheathe ------------------------------------------

DRAW = EVENTS["Attack_Light1"]["draw"]


def attack(t, whiff):
    """Startup and contact are identical on hit and whiff, so code can pick the branch at contact."""
    whiff = whiff and t > EVENTS["Attack_Light1"]["contact"]
    sheathe = EVENTS["Attack_Light1_Whiff" if whiff else "Attack_Light1"]["sheathe"]
    end = sheathe + 16
    channels = {
        "hips_pos": [(0, None), (5, (0.01, 0.02, -0.13)), (12, (0, 0.26, -0.17))],
        "hips_rot": [(0, None), (5, (9, 16, 0)), (12, (9, -12, 0))],
        "spine": [(0, None), (5, (7, 12, 0)), (12, (5, -4, 0))],
        "chest": [(0, None), (5, (6, 16, 0)), (12, (3, -6, 0))],
        "head": [(0, None), (5, (4, 0, 0)), (12, (2, 0, 0))],
        "rfoot": [(0, None), (2, None), (7, (-0.10, 0.28, 0.09)), (11, (-0.09, 0.56, 0)), (12, (-0.09, 0.56, 0))],
        "rfoot_rot": [(0, None), (4, (18, -18)), (9, (-10, -4)), (11, (0, -2)), (12, (0, -2))],
        "lfoot_rot": [(0, None), (5, (4, 10)), (12, (34, 16))],
        "ltoe": [(0, 0), (5, 4), (12, 34)],
        "rclav": [(0, None), (5, (0, 14, 0)), (12, (0, 8, 0))],
        "relbow": [(0, None), (5, (-0.7, 0.1, -0.7)), (12, (-0.5, -0.2, -0.8))],
    }
    grip = [(DRAW, (0.19, 0.27, 1.0)), (8, (0.16, 0.58, 1.15)), (10, (0.12, 0.82, 1.24)), (12, (-0.04, 0.98, 1.28))]
    blade = [(DRAW, (0.16, -0.88, -0.42)), (8, (0.86, -0.42, -0.14)), (10, (0.90, 0.40, 0)), (12, (0.40, 0.91, 0.03))]
    if whiff:
        # Nothing stops the blade: it carries past, drags the body round, and the stance breaks.
        late = {
            "hips_pos": [(17, (-0.05, 0.36, -0.20)), (24, (-0.08, 0.38, -0.21)), (36, (-0.04, 0.30, -0.17)), (54, (0, 0.10, -0.08)), (end, None)],
            "hips_rot": [(17, (13, -42, -5)), (24, (15, -50, -7)), (36, (11, -34, -3)), (54, (4, 0, 0)), (end, None)],
            "spine": [(17, (9, -16, -4)), (24, (11, -20, -6)), (36, (8, -12, -2)), (54, (3, 6, 0)), (end, None)],
            "chest": [(17, (8, -20, -4)), (24, (10, -24, -5)), (36, (7, -14, -2)), (54, (3, 12, 0)), (end, None)],
            "head": [(17, (8, -22, 0)), (24, (12, -26, -4)), (36, (4, -6, 0)), (54, (2, 2, 0)), (end, None)],
            "rfoot": [(44, (-0.09, 0.56, 0)), (51, (-0.11, 0.26, 0.07)), (58, None), (end, None)],
            "rfoot_rot": [(44, (0, -2)), (51, (12, -16)), (58, None), (end, None)],
            "lfoot_rot": [(20, (46, 20)), (36, (36, 16)), (48, (4, 8)), (end, None)],
            "ltoe": [(20, 46), (36, 36), (48, 4), (end, 0)],
            "on_saya": [(0, 1), (13, 1), (18, 0), (42, 0), (56, 1), (end, 1)],
            "lhand": [(0, None), (13, (0.30, 0.10, 1.0)), (20, (0.46, 0.34, 1.16)), (40, (0.42, 0.34, 1.08)), (56, None), (end, None)],
            "rclav": [(24, (0, -14, 0)), (50, (0, 6, 0)), (end, None)],
            "relbow": [(24, (-0.2, -0.6, -0.8)), (50, (-0.7, 0, -0.7)), (end, None)],
        }
        grip += [(14, (-0.34, 0.90, 1.26)), (18, (-0.72, 0.44, 1.12)), (24, (-0.78, 0.26, 1.04)),
                 (36, (-0.64, 0.50, 1.04)), (48, (-0.24, 0.70, 1.14)), (60, (0.10, 0.50, 1.22)), (sheathe, (0.19, 0.27, 1.0))]
        blade += [(14, (-0.52, 0.85, 0)), (18, (-0.95, 0.28, -0.18)), (24, (-0.96, 0.12, -0.26)),
                  (36, (-0.72, 0.60, -0.34)), (48, (0.25, 0.92, -0.28)), (54, (0.90, 0.30, -0.30)),
                  (60, (0.45, -0.80, -0.40)), (sheathe, (0.16, -0.88, -0.42))]
    else:
        late = {
            "hips_pos": [(16, (-0.02, 0.31, -0.18)), (20, (-0.02, 0.31, -0.18)), (38, (0, 0.10, -0.08)), (end, None)],
            "hips_rot": [(16, (8, -28, 0)), (20, (8, -30, 0)), (38, (3, 2, 0)), (end, None)],
            "spine": [(16, (4, -8, 0)), (20, (4, -9, 0)), (38, (3, 7, 0)), (end, None)],
            "chest": [(16, (1, -10, 0)), (20, (1, -11, 0)), (38, (3, 13, 0)), (end, None)],
            "head": [(20, (2, 0, 0)), (38, (4, 4, 0)), (end, None)],
            "rfoot": [(26, (-0.09, 0.56, 0)), (33, (-0.11, 0.26, 0.07)), (40, None), (end, None)],
            "rfoot_rot": [(26, (0, -2)), (33, (12, -16)), (40, None), (end, None)],
            "lfoot_rot": [(20, (38, 18)), (32, (4, 8)), (end, None)],
            "ltoe": [(20, 38), (32, 4), (end, 0)],
            "rclav": [(20, (0, -6, 0)), (36, (0, 8, 0)), (end, None)],
            "relbow": [(20, (-0.3, -0.4, -0.85)), (36, (-0.7, 0, -0.7)), (end, None)],
        }
        grip += [(14, (-0.34, 0.90, 1.29)), (17, (-0.60, 0.66, 1.28)), (20, (-0.62, 0.62, 1.26)),
                 (30, (-0.28, 0.68, 1.16)), (42, (0.10, 0.50, 1.22)), (sheathe, (0.19, 0.27, 1.0))]
        blade += [(14, (-0.46, 0.89, 0.06)), (17, (-0.80, 0.58, 0.12)), (20, (-0.84, 0.52, 0.12)),
                  (30, (-0.05, 0.94, -0.30)), (36, (0.88, 0.35, -0.30)), (42, (0.45, -0.80, -0.40)),
                  (sheathe, (0.16, -0.88, -0.42))]
    for name, keys in late.items():
        channels[name] = channels.get(name, []) + keys
    pose = keyed(HERO, channels, t)
    if DRAW <= t <= sheathe:
        pose["sword"] = (curve(grip, t), curve(blade, t))
        pose["sword_to_hilt"] = max(1 - smooth(t, DRAW, DRAW + 3), smooth(t, sheathe - 8, sheathe))
    elif t < DRAW:
        pose["on_hilt"] = smooth(t, 0, DRAW - 0.5)
    else:
        pose["on_hilt"] = 1 - smooth(t, sheathe + 1, end)
    return pose


# --- Receiving a hit -------------------------------------------------------------------


def hit(t, base, side, heavy):
    """side is the way the blow pushes: +1 to the victim's left, -1 to the right.

    Frame 0 is already the impact pose. Play it with no blend-in and hold it through hit-stop.
    """
    def add(name, delta):
        return tuple(np.asarray(base[name], float) + np.asarray(delta, float))

    s = side
    if not heavy:
        c = {
            "hips_pos": [(0, add("hips_pos", (0.03 * s, -0.05, -0.03))), (4, add("hips_pos", (0.05 * s, -0.10, -0.06))), (13, add("hips_pos", (0, -0.02, -0.03))), (26, None)],
            "hips_rot": [(0, add("hips_rot", (-4, 8 * s, 3 * s))), (4, add("hips_rot", (-7, 14 * s, 5 * s))), (14, add("hips_rot", (3, -3 * s, 0))), (26, None)],
            "spine": [(0, add("spine", (-5, 10 * s, 6 * s))), (3, add("spine", (-9, 15 * s, 9 * s))), (13, add("spine", (4, -3 * s, 0))), (26, None)],
            "chest": [(0, add("chest", (-5, 14 * s, 7 * s))), (3, add("chest", (-9, 20 * s, 10 * s))), (13, add("chest", (5, -4 * s, 0))), (26, None)],
            "head": [(0, (-10, 34 * s, 16 * s)), (3, (-18, 46 * s, 22 * s)), (12, (14, 6 * s, -2 * s)), (26, None)],
            "rhand": [(0, add("rhand", (-0.05, 0.04, 0.05))), (5, add("rhand", (-0.16, 0.10, 0.14))), (15, add("rhand", (-0.02, 0.02, 0))), (26, None)],
            "lhand": [(0, add("lhand", (0.05, 0.02, 0.03))), (5, add("lhand", (0.16, -0.04, 0.10))), (15, add("lhand", (0, 0, -0.02))), (26, None)],
        }
        return carry_hands(keyed(base, c, t), base)
    back = np.asarray(base["rfoot"], float) + (-0.06, -0.34, 0)
    c = {
        "hips_pos": [(0, add("hips_pos", (0.03 * s, -0.08, -0.04))), (5, add("hips_pos", (0.07 * s, -0.24, -0.08))), (14, add("hips_pos", (0.04 * s, -0.30, -0.20))), (24, add("hips_pos", (0, -0.24, -0.24))), (36, add("hips_pos", (0, -0.12, -0.12))), (52, None)],
        "hips_rot": [(0, add("hips_rot", (-10, 12 * s, 4 * s))), (5, add("hips_rot", (-18, 20 * s, 7 * s))), (15, add("hips_rot", (6, 8 * s, 2 * s))), (26, add("hips_rot", (16, 0, 0))), (52, None)],
        "spine": [(0, add("spine", (-10, 12 * s, 7 * s))), (5, add("spine", (-17, 18 * s, 10 * s))), (16, add("spine", (10, 4 * s, 2 * s))), (26, add("spine", (16, 0, 0))), (52, None)],
        "chest": [(0, add("chest", (-10, 14 * s, 8 * s))), (5, add("chest", (-18, 22 * s, 11 * s))), (17, add("chest", (10, 5 * s, 2 * s))), (26, add("chest", (14, 0, 0))), (52, None)],
        "head": [(0, (-24, 36 * s, 18 * s)), (4, (-40, 48 * s, 24 * s)), (16, (26, 10 * s, 4 * s)), (26, (30, 0, 0)), (38, (8, 0, 0)), (52, None)],
        "rfoot": [(0, None), (3, None), (8, tuple(back + (0, 0.14, 0.08))), (13, tuple(back)), (36, tuple(back)), (42, tuple(back + (0.03, 0.18, 0.05))), (49, None), (52, None)],
        "rfoot_rot": [(0, None), (8, (22, -36)), (13, (0, -40)), (36, (0, -40)), (42, (16, -36)), (49, None), (52, None)],
        "lfoot_rot": [(0, None), (6, (-16, 6)), (14, (0, 6)), (52, None)],
        "lfoot": [(0, None), (6, add("lfoot", (0, 0, 0.035))), (14, None), (52, None)],
        "rhand": [(0, add("rhand", (-0.10, 0.10, 0.12))), (6, add("rhand", (-0.26, 0.00, 0.16))), (18, add("rhand", (-0.10, 0.06, -0.12))), (28, add("rhand", (-0.06, 0.04, -0.18))), (52, None)],
        "on_saya": [(0, 0.5 * base["on_saya"]), (4, 0), (28, 0), (44, None), (52, None)],
        "lhand": [(0, add("lhand", (0.10, 0.06, 0.08))), (6, add("lhand", (0.26, 0.10, 0.24))), (18, add("lhand", (0.08, -0.08, -0.14))), (28, add("lhand", (0.02, -0.06, -0.20))), (52, None)],
    }
    return carry_hands(keyed(base, c, t), base)


# --- Dodging a hit -------------------------------------------------------------------------


def dodge(t):
    """Low sidestep to the left, under the swing. Feet counter the root move, so they stay planted."""
    move = EVENTS["Dodge"]["move"]
    root = move["left"] * ease_out(t, *move["frames"])
    c = {
        "hips_pos": [(0, None), (3, (0.06, 0, -0.17)), (9, (0.03, 0.02, -0.27)), (15, (0, 0, -0.16)), (26, None)],
        "hips_rot": [(0, None), (4, (12, -10, 12)), (9, (17, -20, 7)), (16, (8, -18, -5)), (26, None)],
        "spine": [(0, None), (4, (12, -2, 9)), (9, (14, -4, 5)), (16, (7, 0, -3)), (26, None)],
        "chest": [(0, None), (4, (12, 0, 9)), (9, (14, 2, 5)), (16, (6, 4, -2)), (26, None)],
        "head": [(0, None), (4, (10, -4, 10)), (9, (8, -10, 6)), (16, (4, -4, -2)), (26, None)],
        "rhand": [(0, None), (5, (-0.42, 0.20, 0.90)), (11, (-0.44, 0.24, 0.86)), (26, None)],
        "rfoot_rot": [(0, None), (5, (38, -30)), (9, (24, -28)), (14, (0, -32)), (26, None)],
        "rtoe": [(0, 0), (5, 38), (9, 6), (14, 0), (26, 0)],
    }
    pose = keyed(HERO, c, t)
    lx, lf, _ = HERO["lfoot"]
    rx, rf, _ = HERO["rfoot"]
    step = smooth(t, 1, 7)
    planted = lx + (move["left"] + 0.10) * step - root
    settle = smooth(t, 16, 24)
    pose["lfoot"] = (planted - 0.10 * settle, lf, 0.07 * math.sin(math.pi * step) + 0.03 * math.sin(math.pi * settle))
    drag = smooth(t, 2, 12)
    pose["rfoot"] = (rx + move["left"] * drag - root, rf, 0.08 * math.sin(math.pi * drag))
    return pose


def mob_dodge(t):
    """Back-hop with the torso swaying away first, so the miss reads before the feet move."""
    move = EVENTS["Mob_Dodge"]["move"]
    root = move["forward"] * ease_out(t, *move["frames"])
    c = {
        "hips_pos": [(0, None), (4, (0, -0.10, -0.15)), (10, (0, -0.06, -0.10)), (16, (0, -0.02, -0.19)), (30, None)],
        "hips_rot": [(0, None), (4, (-9, -16, 0)), (10, (-7, -18, 0)), (17, (13, -18, 0)), (30, None)],
        "spine": [(0, None), (4, (-13, 4, 0)), (10, (-9, 4, 0)), (17, (12, 4, 0)), (30, None)],
        "chest": [(0, None), (4, (-14, 6, 0)), (10, (-9, 6, 0)), (17, (11, 6, 0)), (30, None)],
        "head": [(0, None), (4, (-14, 0, 0)), (10, (-4, 0, 0)), (17, (8, 0, 0)), (30, None)],
        "lhand": [(0, None), (6, (0.30, 0.44, 1.30)), (16, (0.26, 0.42, 1.10)), (30, None)],
        "rhand": [(0, None), (6, (-0.32, 0.30, 1.26)), (16, (-0.28, 0.34, 1.04)), (30, None)],
    }
    pose = carry_hands(keyed(MOB, c, t), MOB)
    for k, a, b in (("r", 1, 9), ("l", 2, 12)):
        x, f, _ = MOB[f"{k}foot"]
        step = smooth(t, a, b)
        pose[f"{k}foot"] = (x, f + move["forward"] * step - root, 0.08 * math.sin(math.pi * step))
        pose[f"{k}foot_rot"] = (22 * math.sin(math.pi * step), MOB[f"{k}foot_rot"][1])
    return pose


# --- Mob -------------------------------------------------------------------------------------


def mob_stand(t, n=120):
    w = 2 * math.pi * t / n
    sway, pulse = math.sin(w), math.sin(2 * w)
    pose = dict(MOB)
    pose["hips_pos"] = (0.018 * sway, -0.02, -0.10 + 0.008 * pulse)
    pose["chest"] = (8 + 1.5 * pulse, 6 + 2 * sway, 0)
    pose["lhand"] = (0.24 + 0.01 * sway, 0.46, 1.22 + 0.014 * pulse)
    pose["rhand"] = (-0.24 + 0.01 * sway, 0.36, 1.14 - 0.014 * pulse)
    return pose


def mob_attack(t, whiff):
    """Wide right hook: a big held wind-up to read, then a fast swing that commits the whole body."""
    whiff = whiff and t > EVENTS["Mob_Attack"]["contact"]
    move = EVENTS["Mob_Attack"]["move"]
    root = move["forward"] * ease_out(t, *move["frames"])
    lx, lf, _ = MOB["lfoot"]
    rx, rf, _ = MOB["rfoot"]
    c = {
        "hips_pos": [(0, None), (18, (-0.05, -0.12, -0.14)), (27, (-0.06, -0.14, -0.16)), (32, (0.02, 0.12, -0.15))],
        "hips_rot": [(0, None), (18, (0, -40, -4)), (27, (0, -45, -5)), (32, (12, 14, 2))],
        "spine": [(0, None), (18, (-4, -10, -3)), (27, (-5, -13, -4)), (32, (10, 14, 2))],
        "chest": [(0, None), (18, (-5, -14, -4)), (27, (-6, -18, -5)), (32, (10, 20, 2))],
        "head": [(0, None), (18, (2, 0, 0)), (32, (8, 0, 0))],
        "rhand": [(0, None), (18, (-0.50, -0.26, 1.54)), (27, (-0.52, -0.34, 1.58)), (30, (-0.52, 0.32, 1.50)), (32, (-0.10, 0.74, 1.42))],
        "relbow": [(0, None), (18, (-0.6, -0.5, 0.2)), (27, (-0.6, -0.5, 0.3)), (30, (-0.9, 0, 0.3)), (32, (-0.9, 0.1, 0.35))],
        "lhand": [(0, None), (18, (0.20, 0.50, 1.34)), (27, (0.18, 0.52, 1.36)), (32, (0.34, 0.12, 1.12))],
        "rfoot_rot": [(0, None), (27, None), (32, (32, -14))],
        "rtoe": [(0, 0), (27, 0), (32, 32)],
    }
    if whiff:
        late = {
            "hips_pos": [(38, (0.08, 0.24, -0.20)), (48, (0.08, 0.26, -0.26)), (62, (0.05, 0.18, -0.22)), (90, None)],
            "hips_rot": [(38, (20, 42, 8)), (48, (24, 50, 9)), (62, (18, 34, 5)), (90, None)],
            "spine": [(38, (16, 18, 5)), (48, (20, 18, 6)), (62, (17, 10, 3)), (90, None)],
            "chest": [(38, (15, 22, 5)), (48, (18, 22, 6)), (62, (16, 12, 3)), (90, None)],
            "head": [(38, (22, 34, 6)), (48, (26, 32, 8)), (64, (16, 6, 0)), (90, None)],
            "rhand": [(35, (0.34, 0.66, 1.24)), (39, (0.56, 0.38, 1.02)), (48, (0.54, 0.30, 0.88)), (64, (0.10, 0.50, 0.86)), (90, None)],
            "relbow": [(39, (-0.3, 0.8, 0.1)), (48, (-0.3, 0.7, -0.4)), (90, None)],
            "lhand": [(39, (0.50, -0.20, 1.10)), (48, (0.52, -0.24, 1.14)), (66, (0.40, 0.16, 1.04)), (90, None)],
            "rfoot_rot": [(36, (40, -4)), (44, (0, 10)), (66, (0, 6)), (72, (14, -12)), (80, None), (90, None)],
            "rtoe": [(36, 40), (42, 0), (90, 0)],
        }
    else:
        late = {
            "hips_pos": [(37, (0.05, 0.18, -0.17)), (44, (0.04, 0.14, -0.16)), (64, None)],
            "hips_rot": [(37, (12, 26, 3)), (44, (11, 20, 2)), (64, None)],
            "spine": [(37, (9, 16, 2)), (44, (9, 12, 1)), (64, None)],
            "chest": [(37, (9, 20, 2)), (44, (9, 14, 1)), (64, None)],
            "head": [(44, (7, 0, 0)), (64, None)],
            "rhand": [(36, (0.22, 0.68, 1.34)), (42, (0.16, 0.58, 1.20)), (64, None)],
            "relbow": [(36, (-0.7, 0.4, 0.1)), (44, (-0.8, 0, -0.5)), (64, None)],
            "lhand": [(42, (0.32, 0.20, 1.12)), (64, None)],
            "rfoot_rot": [(40, (30, -14)), (52, None), (64, None)],
            "rtoe": [(40, 30), (52, 0), (64, 0)],
        }
    for name, keys in late.items():
        c[name] = c[name] + keys
    pose = keyed(MOB, c, t)
    lunge = smooth(t, 25, 31)
    pose["lfoot"] = (lx, lf + (move["forward"] + 0.12) * lunge - root - 0.12 * smooth(t, 48, 60),
                     0.09 * math.sin(math.pi * lunge))
    follow = smooth(t, 25, 38)
    if whiff:
        # A catching step across the body: off balance and easy to punish.
        back = smooth(t, 66, 82)
        pose["rfoot"] = (rx + 0.16 * (follow - back), rf + move["forward"] * follow - root + 0.40 * (follow - back),
                         0.07 * math.sin(math.pi * follow) + 0.05 * math.sin(math.pi * back))
    else:
        pose["rfoot"] = (rx, rf + move["forward"] * follow - root, 0.05 * math.sin(math.pi * follow))
    return pose


# Clip: (character, frame count, loops, pose function)
CLIPS = {
    "Stand": ("hero", 180, True, stand),
    "Jog": ("hero", JOG["frames"], True, lambda t: locomotion(t, JOG, False)),
    "Sprint": ("hero", SPRINT["frames"], True, lambda t: locomotion(t, SPRINT, True)),
    "Attack_Light1": ("hero", 66, False, lambda t: attack(t, False)),
    "Attack_Light1_Whiff": ("hero", 84, False, lambda t: attack(t, True)),
    "Hit_Light": ("hero", 26, False, lambda t: hit(t, HERO, -1, False)),
    "Hit_Heavy": ("hero", 52, False, lambda t: hit(t, HERO, -1, True)),
    "Dodge": ("hero", 26, False, dodge),
    "Mob_Stand": ("mob", 120, True, mob_stand),
    "Mob_Attack": ("mob", 64, False, lambda t: mob_attack(t, False)),
    "Mob_Attack_Whiff": ("mob", 90, False, lambda t: mob_attack(t, True)),
    "Mob_Hit_Light": ("mob", 26, False, lambda t: hit(t, MOB, 1, False)),
    "Mob_Hit_Heavy": ("mob", 52, False, lambda t: hit(t, MOB, 1, True)),
    "Mob_Dodge": ("mob", 30, False, mob_dodge),
}
