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
# Combat numbers follow docs/GDD.md v0.4, section 4, and docs/design/player-controller-tuning.md. At 60 FPS, 0.10 s is 6 frames.
#   active       first and last frame that can hit; the first one is also the contact frame
#   cancel_from  first frame that can be cancelled into a dash or a parry
#   free_from    first frame that can be cancelled into anything, such as the next attack
#   chain_from   first frame that can become the next hit of the light string
#   parry_from   first frame of a dash that can be cancelled into a parry
#   armed        the katana is already in the hand at frame 0
# Damage for the mob is borrowed from the Duelist's blade combo and dash charge, because the
# GDD gives its robots no attack numbers yet.


def strike(startup, active, recovery, damage, posture, **more):
    last = startup + active - 1
    return {"active": [startup, last], "contact": startup, "cancel_from": last + 1,
            "free_from": startup + active + recovery, "damage": damage, "posture": posture, **more}


def rush(frames, left, forward):
    return {"frames": frames, "left": left, "forward": forward}


_dash = {"invulnerable": [3, 13], "parry_from": 6, "cancel_from": 14, "free_from": 14}
_hook = dict(damage=12, posture=20, parryable=True, reach=1.35, move=rush([25, 32], 0.0, 0.40))
EVENTS = {
    "Stand": {}, "Jog": {"speed": JOG["speed"]}, "Sprint": {"speed": SPRINT["speed"]},
    "Sheathe": {"armed": True, "sheathe": 30, "cancel_from": 0, "free_from": 0},
    "Attack_Light1": strike(6, 5, 13, 10, 8, draw=2, reach=1.8, chain_from=14),
    "Attack_Light1_Whiff": strike(6, 5, 23, 10, 8, draw=2, reach=1.8),
    "Attack_Light2": strike(5, 5, 13, 10, 8, armed=True, reach=1.8, chain_from=13),
    "Attack_Light3": strike(6, 6, 21, 14, 12, armed=True, reach=2.0),
    "Attack_Heavy": strike(21, 7, 27, 25, 30, draw=6, reach=1.8, heavy=True),
    "Attack_Dash": strike(4, 6, 15, 12, 10, draw=1, reach=1.9, move=rush([0, 7], 0.0, 4.0)),
    "Deathblow": {"draw": 3, "contact": 14, "cancel_from": 54, "free_from": 54, "invulnerable": [0, 54], "slash": [30, 33], "distance": 1.35},
    "Parry": {"draw": 1, "cancel_from": 6, "free_from": 6},
    "Guard": {"armed": True},
    "Parry_Perfect": {"armed": True, "cancel_from": 0, "free_from": 0},
    "Parry_Normal": {"armed": True, "cancel_from": 0, "free_from": 0},
    "Guard_Hit": {"armed": True, "cancel_from": 12, "free_from": 16},
    "Stagger": {"armed": True, "cancel_from": 72, "free_from": 72},
    "Hit_Light": {"cancel_from": 12, "free_from": 12}, "Hit_Heavy": {"cancel_from": 42, "free_from": 42},
    "Dash_F": {**_dash, "move": rush([0, 11], 0.0, 5.0)},
    "Dash_B": {**_dash, "move": rush([0, 11], 0.0, -5.0)},
    "Dash_L": {**_dash, "move": rush([0, 11], 5.0, 0.0)},
    "Dash_R": {**_dash, "move": rush([0, 11], -5.0, 0.0)},
    "Mob_Stand": {},
    "Mob_Attack": {**strike(32, 3, 23, **_hook), "telegraph": [6, 31]},
    "Mob_Attack_Whiff": {**strike(32, 3, 49, **_hook), "telegraph": [6, 31]},
    "Mob_Attack2": {**strike(24, 3, 25, **{**_hook, "move": rush([17, 24], 0.0, 0.35)}), "telegraph": [4, 23]},
    "Mob_Attack_Red": strike(48, 4, 38, 25, 35, parryable=False, heavy=True, reach=1.5, telegraph=[18, 47],
                             move=rush([38, 48], 0.0, 0.50)),
    "Mob_Hit_Light": {"cancel_from": 26, "free_from": 26}, "Mob_Hit_Heavy": {"cancel_from": 48, "free_from": 48},
    "Mob_Parried": {"cancel_from": 24, "free_from": 24},
    "Mob_Broken": {"cancel_from": 180, "free_from": 180},
    "Mob_Deathblow": {"contact": 14, "hold": True}, "Mob_Shutdown": {"hold": True},
    "Mob_Dodge": {"invulnerable": [2, 13], "cancel_from": 17, "free_from": 17, "move": rush([1, 13], 0.0, -0.75)},
}
RULES = {
    "parry_perfect_frames": 6, "parry_normal_frames": 12, "parry_spam_frames": 18, "parry_spam_reset_frames": 36,
    "parry_spam_shrink": 0.30, "parry_min_frames": 4.8,
    "perfect_posture_multiplier": 1.5, "normal_parry_posture_fraction": 0.25, "guard_posture_fraction": 0.60,
    "hero_health": 100, "hero_posture": 100, "hero_posture_recovery": 15, "hero_posture_delay": 1.5,
    "mob_health": 40, "mob_posture": 40, "mob_posture_recovery": 8, "mob_posture_delay": 2.0,
    "stagger_damage_multiplier": 1.25, "stagger_vulnerable_frames": 120, "deathblow_range": 2.2, "combo_buffer_frames": 12, "action_buffer_frames": 7, "heavy_hold_frames": 15, "dash_cooldown_frames": 27,
    "run_acceleration": 40, "run_deceleration": 50,
}
FEEL = {
    "blend_seconds": 0.12,
    "hitstop_light_frames": 2,
    "hitstop_heavy_frames": 4,
    "hitstop_parry_frames": 6,
    "hitstop_normal_parry_frames": 4,
    "hitstop_guard_frames": 2,
    "hitstop_hurt_frames": 3,
    "hitstop_break_frames": 7,
    "hitstop_deathblow_frames": 7,
    "counter_hitstop_frames": 5,
    "counter_slowdown_frames": 16,
    "counter_slowdown_scale": 0.5,
    "near_miss_slowdown_frames": 12,
    "near_miss_slowdown_scale": 0.5,
    "victim_shake_metres": 0.035,
    "knockback_light_metres": 0.15,
    "knockback_ender_metres": 0.45,
    "knockback_heavy_metres": 0.95,
    "knockback_parry_metres": 0.35,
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
    on_hilt=0.0, sword=None, sword_to_hilt=0.0, two_hands=0.0,
    grip=(0.19, 0.27, 1.0), blade=(0.16, -0.88, -0.42), edge=(0.88, 0.16, 0),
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


# --- Katana: shared stances ------------------------------------------------------------
# grip is the right fist, blade points to the tip, edge is the cutting side (it leads the swing).


def flow(keys, t):
    """Blend through whole or partial poses. The first and last key must be whole poses."""
    first = keys[0][1]
    return {name: first[name] if first[name] is None else
            curve([(f, pose[name]) for f, pose in keys if pose.get(name) is not None], t) for name in first}


def wield(pose, t, draw=0, blend=0, sheathe=None):
    """Put the katana in the hand from the draw frame to the sheathe frame."""
    if t < draw:
        pose["on_hilt"] = smooth(t, 0, draw - 0.5)
    elif sheathe is None or t <= sheathe:
        pose["sword"] = (pose["grip"], pose["blade"], pose["edge"])
        out = 1 - smooth(t, draw, draw + blend) if blend else 0
        pose["sword_to_hilt"] = max(out, smooth(t, sheathe - 8, sheathe) if sheathe else 0)
    else:
        pose["on_hilt"] = 1 - smooth(t, sheathe + 1, sheathe + 14)
    return pose


LUNGE = dict(rfoot=(-0.09, 0.56, 0), rfoot_rot=(0, -2), lfoot_rot=(34, 16), ltoe=34)
STEP_BACK = dict(rfoot=(-0.11, 0.26, 0.06), rfoot_rot=(10, -16), lfoot_rot=(6, 8), ltoe=6)
# Every armed clip ends here, so any of them can lead into Sheathe or the next attack.
READY = dict(
    HERO, hips_pos=(0, 0.02, -0.08), hips_rot=(4, -10, 0), spine=(3, 2, 0), chest=(3, 2, 0),
    relbow=(-0.5, -0.7, -0.4),
    grip=(-0.24, 0.38, 1.00), blade=(0.12, 0.90, -0.42), edge=(-0.45, -0.3, -0.84),
)
GUARD = dict(
    READY, hips_pos=(0, -0.03, -0.13), hips_rot=(6, -8, 0), spine=(4, 2, 0), chest=(4, 4, 0), head=(3, 0, 0),
    relbow=(-0.8, -0.1, -0.6), grip=(-0.23, 0.44, 1.30), blade=(0.88, 0.10, 0.46), edge=(-0.10, 0.99, 0),
)
# Where Light 1 and Light 2 finish. The next cut starts from the same pose.
AFTER_LIGHT1 = dict(
    READY, **LUNGE, hips_pos=(-0.02, 0.30, -0.18), hips_rot=(8, -30, 0), spine=(4, -9, 0), chest=(1, -11, 0),
    head=(2, 0, 0), rclav=(0, -6, 0), relbow=(-0.5, -0.3, -0.8),
    grip=(-0.60, 0.58, 1.24), blade=(-0.86, 0.46, 0.20), edge=(0.46, 0.86, 0),
)
AFTER_LIGHT2 = dict(
    AFTER_LIGHT1, hips_pos=(0.01, 0.30, -0.17), hips_rot=(8, 14, 0), spine=(4, 8, 0), chest=(3, 12, 0),
    rclav=(0, 12, 0), relbow=(-0.8, 0, -0.5),
    grip=(0.26, 0.58, 1.22), blade=(0.86, 0.30, 0.42), edge=(-0.2, 0.95, -0.25),
)


# --- Katana: attacks -------------------------------------------------------------------


def light1(t, whiff=False):
    """Quick-draw cut, left to right. Hit and whiff match up to contact, so code picks the branch there."""
    cut = [
        (0, HERO),
        (2, dict(hips_pos=(0.01, 0.02, -0.13), hips_rot=(9, 16, 0), spine=(7, 12, 0), chest=(6, 16, 0), head=(4, 0, 0),
                 rclav=(0, 14, 0), relbow=(-0.7, 0.1, -0.7), rfoot=(-0.12, 0.10, 0.06), rfoot_rot=(14, -20), ltoe=4, lfoot_rot=(4, 10))),
        (4, dict(rfoot=(-0.10, 0.44, 0.06), rfoot_rot=(-8, -6), grip=(0.15, 0.62, 1.16), blade=(0.92, -0.32, -0.12), edge=(0.3, 0.95, 0))),
        (5, dict(grip=(0.11, 0.84, 1.24), blade=(0.88, 0.46, 0), edge=(-0.46, 0.88, 0))),
        (6, dict(LUNGE, hips_pos=(0, 0.26, -0.17), hips_rot=(9, -12, 0), spine=(5, -4, 0), chest=(3, -6, 0), head=(2, 0, 0),
                 rclav=(0, 8, 0), relbow=(-0.5, -0.2, -0.8), grip=(-0.04, 0.98, 1.28), blade=(0.40, 0.91, 0.03), edge=(-0.91, 0.40, 0))),
        (7, dict(grip=(-0.34, 0.90, 1.28), blade=(-0.46, 0.89, 0.05), edge=(-0.89, -0.46, 0))),
    ]
    if whiff and t > 6:
        # Nothing stops the blade: it carries past, drags the body round, and the stance breaks.
        cut += [
            (10, dict(hips_pos=(-0.05, 0.36, -0.20), hips_rot=(13, -42, -5), spine=(9, -16, -4), chest=(8, -20, -4), head=(8, -22, 0),
                      lfoot_rot=(46, 20), ltoe=46, on_saya=0, lhand=(0.44, 0.34, 1.14),
                      grip=(-0.72, 0.44, 1.12), blade=(-0.95, 0.28, -0.18), edge=(-0.28, -0.95, 0))),
            (16, dict(hips_pos=(-0.08, 0.38, -0.21), hips_rot=(15, -50, -7), spine=(11, -20, -6), chest=(10, -24, -5), head=(12, -26, -4),
                      rclav=(0, -14, 0), relbow=(-0.2, -0.6, -0.8), lhand=(0.46, 0.34, 1.14),
                      grip=(-0.78, 0.26, 1.04), blade=(-0.96, 0.12, -0.26), edge=(-0.12, -0.96, 0))),
            (30, dict(LUNGE, hips_pos=(-0.04, 0.28, -0.17), hips_rot=(10, -32, -3), on_saya=0, lhand=(0.40, 0.30, 1.06),
                      grip=(-0.58, 0.44, 1.00), blade=(-0.70, 0.55, -0.45), edge=(-0.5, -0.3, -0.8))),
            (40, STEP_BACK), (50, READY),
        ]
    else:
        cut += [
            (9, dict(hips_rot=(8, -28, 0), rclav=(0, -6, 0), grip=(-0.60, 0.66, 1.28), blade=(-0.80, 0.58, 0.12), edge=(-0.58, -0.80, 0.1))),
            (12, dict(hips_pos=(-0.02, 0.31, -0.18), grip=(-0.62, 0.62, 1.26), blade=(-0.86, 0.50, 0.14), edge=(-0.5, -0.80, 0.3))),
            (17, dict(edge=(0, 0.15, 1))), (21, dict(edge=(0.40, 0.75, 0.5))),
            (24, AFTER_LIGHT1), (32, STEP_BACK), (42, READY),
        ]
    return wield(flow(cut, t), t, draw=2, blend=2)


def light2(t):
    """Return cut, right to left, out of Light 1."""
    return wield(flow([
        (0, AFTER_LIGHT1),
        (2, dict(hips_rot=(8, -36, 0), chest=(1, -17, 0), grip=(-0.60, 0.46, 1.32), blade=(-0.95, 0.12, 0.28), edge=(0.12, 0.98, 0))),
        (4, dict(grip=(-0.42, 0.82, 1.32), blade=(-0.72, 0.68, 0.14), edge=(0.68, 0.72, 0))),
        (5, dict(hips_pos=(0.01, 0.36, -0.19), hips_rot=(10, -4, 0), spine=(5, 5, 0), chest=(3, 8, 0), rclav=(0, 8, 0), relbow=(-0.7, -0.2, -0.7),
                 grip=(-0.12, 0.99, 1.28), blade=(-0.20, 0.97, 0.06), edge=(0.97, 0.20, 0))),
        (6, dict(grip=(0.10, 0.95, 1.24), blade=(0.40, 0.91, 0), edge=(0.91, -0.40, 0))),
        (8, dict(hips_rot=(10, 16, 0), spine=(5, 11, 0), chest=(3, 17, 0), grip=(0.30, 0.76, 1.16), blade=(0.88, 0.46, -0.08), edge=(0.46, -0.88, 0))),
        (11, dict(hips_rot=(10, 20, 0), chest=(3, 19, 0), rclav=(0, 14, 0), grip=(0.34, 0.68, 1.13), blade=(0.95, 0.28, -0.08), edge=(0.28, -0.95, 0.2))),
        (16, dict(edge=(0, 0.1, 1))), (20, dict(edge=(-0.3, 0.8, 0.5))),
        (23, AFTER_LIGHT2), (31, STEP_BACK), (40, READY),
    ], t), t)


def light3(t):
    """Two-handed downward ender with a full step through."""
    return wield(flow([
        (0, AFTER_LIGHT2),
        (1, dict(edge=(0, 0.9, 0.35), two_hands=0)),
        (2, dict(on_saya=0.4, grip=(0.06, 0.52, 1.60), blade=(0.52, -0.16, 0.84), edge=(0.3, 0.9, 0.1))),
        (3, dict(hips_pos=(0, 0.34, -0.09), hips_rot=(-2, 0, 0), spine=(-5, 0, 0), chest=(-8, 0, 0), head=(4, 0, 0), two_hands=1,
                 lfoot=(0.13, 0.56, 0.10), lfoot_rot=(14, 6), ltoe=0, relbow=(-0.8, 0.5, 0.2), lelbow=(0.8, 0.7, 0), on_saya=0,
                 grip=(-0.03, 0.54, 1.88), blade=(0.15, -0.45, 0.88), edge=(0, 0.89, 0.45))),
        (4, dict(grip=(-0.05, 0.76, 1.84), blade=(0.08, -0.10, 0.99), edge=(0, 1, 0.1))),
        (6, dict(hips_pos=(0, 0.56, -0.16), hips_rot=(12, 2, 0), spine=(8, 0, 0), chest=(8, 0, 0), lfoot=(0.13, 0.94, 0), lfoot_rot=(0, 4),
                 rfoot_rot=(26, -10), rtoe=26, grip=(-0.04, 1.34, 1.08), blade=(0, 0.95, 0.30), edge=(0, 0.30, -0.95))),
        (8, dict(hips_pos=(0, 0.62, -0.24), hips_rot=(18, 4, 0), spine=(11, 0, 0), chest=(11, 0, 0), head=(6, 0, 0),
                 rfoot_rot=(40, -10), rtoe=40, grip=(-0.04, 1.16, 0.66), blade=(0.03, 0.89, -0.45), edge=(0, -0.45, -0.89))),
        (11, dict(hips_pos=(0, 0.63, -0.26), grip=(-0.05, 1.11, 0.60), blade=(0.05, 0.84, -0.54), edge=(0, -0.54, -0.84))),
        (20, dict(hips_pos=(0, 0.60, -0.24), hips_rot=(17, 3, 0), two_hands=1, rfoot_rot=(38, -10), rtoe=38, lfoot=(0.13, 0.94, 0), rfoot=(-0.09, 0.56, 0),
                  on_saya=0, relbow=(-0.8, 0.2, 0), lelbow=(0.9, 0.1, 0), grip=(-0.06, 1.08, 0.62), blade=(0.05, 0.84, -0.54))),
        (30, dict(hips_pos=(0, 0.38, -0.15), two_hands=0.5, on_saya=0.5, grip=(-0.18, 0.74, 0.74), blade=(0.07, 0.86, -0.5), lfoot=(0.13, 0.66, 0.07), lfoot_rot=(12, 4), rfoot_rot=(6, -14), rtoe=6)),
        (37, dict(two_hands=0, lfoot=(0.13, 0.20, 0), rfoot=(-0.11, 0.34, 0.06))),
        (46, READY),
    ], t), t)


def heavy(t):
    """Rising Cut: drop low with the blade behind, hold, then drive up through the target."""
    return wield(flow([
        (0, HERO),
        (6, dict(hips_pos=(0.01, 0, -0.14), hips_rot=(10, 12, 0), spine=(8, 10, 0), chest=(7, 12, 0), rclav=(0, 12, 0), relbow=(-0.7, 0.1, -0.7))),
        (8, dict(grip=(0.12, 0.54, 1.08), blade=(0.85, -0.35, -0.30), edge=(0.3, 0.9, 0))),
        (10, dict(grip=(-0.08, 0.56, 1.02), blade=(0.45, 0.80, -0.38), edge=(-0.3, 0.6, 0.7))),
        (12, dict(grip=(-0.38, 0.38, 0.80), blade=(-0.52, 0.50, -0.70), edge=(0.5, 0.75, 0.1))),
        (15, dict(hips_pos=(-0.04, -0.05, -0.27), hips_rot=(16, -34, -3), spine=(9, -10, 0), chest=(9, -14, 0), head=(0, 0, 0),
                  rclav=(0, -8, 0), relbow=(-0.5, -0.8, 0), grip=(-0.46, -0.10, 0.72), blade=(-0.42, -0.70, -0.45), edge=(0.1, 0.5, -0.85))),
        (19, dict(hips_pos=(-0.04, -0.04, -0.29), hips_rot=(18, -34, -3), chest=(10, -14, 0), on_saya=0.9, rfoot=None, grip=(-0.48, -0.12, 0.71), blade=(-0.38, -0.75, -0.45), edge=(0, 0.5, -0.85),
                  rfoot_rot=(0, -32))),
        (20, dict(rfoot=(-0.12, 0.30, 0.05), grip=(-0.34, 0.42, 0.72), blade=(-0.20, 0.35, -0.90), edge=(0, 0.92, 0.36))),
        (21, dict(LUNGE, hips_pos=(0, 0.28, -0.18), hips_rot=(8, -4, 0), spine=(4, 2, 0), chest=(2, 2, 0), head=(-4, 0, 0), two_hands=0,
                  relbow=(-0.6, -0.3, -0.7), rclav=(0, 6, 0), grip=(-0.10, 0.92, 1.12), blade=(-0.05, 0.99, -0.05), edge=(0, 0.05, 0.99))),
        (23, dict(hips_pos=(0.01, 0.34, -0.07), hips_rot=(-2, 8, 0), spine=(-4, 5, 0), chest=(-6, 6, 0), grip=(0.02, 0.84, 1.58), blade=(0.08, 0.60, 0.80), edge=(0, -0.80, 0.60))),
        (26, dict(hips_pos=(0.01, 0.36, -0.02), hips_rot=(-7, 14, 0), spine=(-7, 7, 0), chest=(-10, 8, 0), head=(-10, 0, 0), relbow=(-0.8, 0.5, 0),
                  grip=(0.06, 0.62, 1.88), blade=(0.22, 0.02, 0.97), edge=(0.05, -1, 0.05))),
        (36, dict(hips_pos=(0.01, 0.33, -0.04), hips_rot=(-5, 12, 0), rfoot=(-0.09, 0.56, 0), rfoot_rot=(0, -2), lfoot_rot=(30, 16), ltoe=30,
                  grip=(0.06, 0.60, 1.84), blade=(0.28, 0.05, 0.96), edge=(0.2, -0.95, 0))),
        (48, dict(hips_pos=(0, 0.20, -0.10), grip=(-0.10, 0.60, 1.42), blade=(0.30, 0.70, 0.60), edge=(-0.4, -0.5, 0.2), relbow=(-0.8, -0.1, -0.4))),
        (55, STEP_BACK), (66, READY),
    ], t), t, draw=6, blend=2)


def dash_strike(t):
    """Gap closer: one long skimming lunge behind a draw-cut."""
    low = dict(hips_pos=(0, 0.24, -0.24), hips_rot=(24, 10, 0), spine=(10, 6, 0), chest=(6, 10, 0), head=(0, 0, 0))
    return wield(flow([
        (0, HERO),
        (1, dict(low, rclav=(0, 14, 0), relbow=(-0.7, 0.1, -0.7), rfoot=(-0.10, 0.36, 0.06), rfoot_rot=(0, -10), lfoot_rot=(40, 12), ltoe=40)),
        (3, dict(low, rfoot=(-0.09, 0.66, 0.02), rfoot_rot=(-6, -4), lfoot=(0.12, -0.16, 0.04), lfoot_rot=(54, 12), ltoe=46, grip=(0.12, 0.70, 1.00), blade=(0.95, 0.20, -0.05), edge=(-0.2, 0.95, 0.2))),
        (4, dict(hips_pos=(0, 0.34, -0.25), hips_rot=(22, -6, 0), spine=(8, -2, 0), chest=(4, -4, 0), rfoot=(-0.09, 0.72, 0), rfoot_rot=(0, -2), grip=(-0.02, 1.08, 1.14), blade=(0.45, 0.89, 0), edge=(-0.89, 0.45, 0))),
        (5, dict(grip=(-0.34, 1.00, 1.14), blade=(-0.45, 0.89, 0.02), edge=(-0.89, -0.45, 0))),
        (8, dict(hips_pos=(-0.02, 0.38, -0.25), hips_rot=(18, -32, 0), spine=(6, -12, 0), chest=(4, -14, 0), rclav=(0, -8, 0), relbow=(-0.3, -0.4, -0.8),
                 grip=(-0.68, 0.66, 1.12), blade=(-0.92, 0.40, 0), edge=(-0.40, -0.92, 0))),
        (13, dict(hips_pos=(-0.02, 0.36, -0.24), hips_rot=(16, -36, 0), rfoot=(-0.09, 0.72, 0), lfoot=(0.12, -0.10, 0), lfoot_rot=(50, 14), ltoe=50,
                  grip=(-0.70, 0.58, 1.08), blade=(-0.95, 0.28, -0.08), edge=(-0.28, -0.95, 0))),
        (25, dict(hips_pos=(0, 0.20, -0.15), lfoot=(0.13, 0.08, 0.05), lfoot_rot=(20, 8), ltoe=14, rfoot=(-0.10, 0.62, 0), rfoot_rot=(4, -6),
                  grip=(-0.48, 0.52, 1.02), blade=(-0.50, 0.75, -0.36), edge=(-0.6, -0.4, -0.5))),
        (30, dict(lfoot=(0.13, 0.20, 0), rfoot=(-0.12, 0.28, 0.05))),
        (40, READY),
    ], t), t, draw=1, blend=2)


def deathblow(t):
    """Thrust through the core, hold, rip it out and flick the blade clean. Pairs with Mob_Deathblow."""
    drive = dict(LUNGE, hips_pos=(0, 0.40, -0.30), hips_rot=(18, 16, 0), spine=(8, 6, 0), chest=(5, 8, 0), head=(6, 0, 0),
                 rclav=(0, 12, 0), relbow=(-0.8, 0.1, -0.5), rfoot=(-0.08, 0.74, 0), lfoot_rot=(44, 14), ltoe=44,
                 grip=(-0.06, 1.01, 1.00), blade=(0.03, 0.97, -0.20), edge=(1, 0, 0.2))
    return wield(flow([
        (0, HERO),
        (3, dict(hips_rot=(8, 12, 0), spine=(6, 10, 0), chest=(5, 12, 0), rclav=(0, 12, 0), relbow=(-0.7, 0.1, -0.7), hips_pos=(0, 0, -0.10))),
        (5, dict(grip=(0.06, 0.56, 1.14), blade=(0.80, 0.50, -0.1), edge=(-0.3, 0.6, 0.7))),
        (9, dict(hips_pos=(-0.03, -0.06, -0.20), hips_rot=(6, -34, 0), spine=(4, -14, 0), chest=(2, -18, 0), rclav=(0, -14, 0), relbow=(-0.7, -0.7, 0.1),
                 rfoot=(-0.14, -0.06, 0), rfoot_rot=(0, -32), lfoot_rot=(0, 4), ltoe=0,
                 grip=(-0.40, 0.14, 1.24), blade=(0.06, 0.99, 0.02), edge=(0.5, 0, 0.85))),
        (11, dict(grip=(-0.38, 0.20, 1.22), rfoot=(-0.12, 0.20, 0.07))),
        (14, drive),
        (28, dict(drive, hips_pos=(0, 0.44, -0.31))),
        (31, dict(hips_pos=(-0.02, 0.32, -0.22), hips_rot=(8, 26, 0), spine=(4, 10, 0), chest=(2, 14, 0), rclav=(0, 14, 0), relbow=(-0.8, 0, -0.5),
                  grip=(0.24, 0.80, 1.20), blade=(0.86, 0.48, 0.10), edge=(0.48, -0.86, 0))),
        (35, dict(hips_rot=(6, 30, 0), grip=(0.30, 0.66, 1.20), blade=(0.97, 0.20, 0.10), edge=(0.2, -0.95, 0.2), rfoot=(-0.08, 0.74, 0), lfoot_rot=(36, 14), ltoe=36)),
        (39, dict(grip=(0.06, 0.66, 1.26), blade=(0.50, 0.75, 0.40), edge=(-0.6, 0.3, 0.2))),
        (43, dict(hips_pos=(-0.01, 0.20, -0.12), hips_rot=(5, -24, 0), chest=(3, -6, 0), rclav=(0, -4, 0), relbow=(-0.5, -0.6, -0.5),
                  grip=(-0.46, 0.36, 0.92), blade=(-0.42, 0.60, -0.68), edge=(-0.6, -0.3, -0.6),
                  rfoot=(-0.10, 0.50, 0.05), rfoot_rot=(6, -10), lfoot_rot=(10, 8), ltoe=10)),
        (54, READY),
    ], t), t, draw=3, blend=2)


def sheathe(t):
    """Short beat in the ready stance, then home. Any input can interrupt it."""
    return wield(flow([
        (0, READY), (8, READY),
        (14, dict(hips_rot=(3, -4, 0), chest=(3, 8, 0), rclav=(0, 6, 0), relbow=(-0.7, -0.1, -0.7), grip=(-0.08, 0.60, 1.14), blade=(0.50, 0.80, -0.20), edge=(-0.8, 0.5, 0))),
        (19, dict(grip=(0.10, 0.58, 1.20), blade=(0.95, 0.15, -0.25), edge=(-0.15, 0.95, 0))),
        (24, dict(hips_rot=(3, 2, 0), chest=(4, 14, 0), head=(6, 6, 0), rclav=(0, 12, 0), grip=(0.14, 0.50, 1.18), blade=(0.45, -0.80, -0.40), edge=(0.8, 0.45, 0))),
        (30, dict(HERO, chest=(4, 13, 0), head=(6, 6, 0), rclav=(0, 12, 0), relbow=(-0.7, 0, -0.7))),
        (46, HERO),
    ], t), t, sheathe=30)


# --- Katana: parry, guard and posture break ----------------------------------------------


def parry(t):
    """Blade up by frame 3. Nothing meets it here: the tail is the lowered guard after a missed parry."""
    return wield(flow([
        (0, HERO),
        (1, dict(hips_rot=(5, 8, 0), chest=(4, 14, 0), rclav=(0, 12, 0), relbow=(-0.7, 0.1, -0.7), hips_pos=(0, 0, -0.10))),
        (2, dict(grip=(-0.02, 0.50, 1.22), blade=(0.97, -0.10, 0.10), edge=(0.1, 0.99, 0))),
        (3, GUARD), (12, GUARD), (20, dict(grip=(-0.25, 0.43, 1.12), blade=(0.55, 0.70, 0), edge=(-0.6, 0.4, -0.5))), (28, READY),
    ], t), t, draw=1, blend=1)


def guard(t, n=90):
    breath = math.sin(2 * math.pi * t / n)
    pose = dict(GUARD)
    pose["hips_pos"] = (0, -0.03, -0.13 + 0.005 * breath)
    pose["chest"] = (4 - 1.5 * breath, 4, 0)
    pose["grip"] = (-0.23, 0.44, 1.30 + 0.008 * breath)
    return wield(pose, t)


def parry_perfect(t):
    """The blade turns the blow aside and the body drives in behind it."""
    return wield(flow([
        (0, dict(GUARD, hips_pos=(0, 0.06, -0.15), hips_rot=(10, 6, 0), chest=(6, 14, 0), grip=(-0.14, 0.54, 1.38), blade=(0.74, 0.46, 0.50), edge=(-0.5, 0.85, 0))),
        (3, dict(hips_pos=(-0.01, 0.12, -0.14), hips_rot=(8, -14, 0), spine=(4, -6, 0), chest=(3, -10, 0), grip=(-0.38, 0.58, 1.44), blade=(0.05, 0.70, 0.72), edge=(-0.9, 0.1, 0))),
        (6, dict(hips_rot=(6, -26, 0), chest=(2, -18, 0), relbow=(-0.8, -0.3, -0.5), grip=(-0.56, 0.48, 1.38), blade=(-0.55, 0.55, 0.62), edge=(-0.7, -0.6, 0))),
        (12, dict(hips_pos=(-0.01, 0.10, -0.13), hips_rot=(6, -26, 0), grip=(-0.56, 0.44, 1.32), blade=(-0.58, 0.60, 0.50), edge=(-0.6, -0.6, -0.2))),
        (28, READY),
    ], t), t)


def block(t, weight, settle):
    """The blow lands on the blade and pushes the hero back. Heavier for a late guard than for a normal parry."""
    w = weight
    return wield(flow([
        (0, dict(GUARD, hips_pos=(0, -0.03 - 0.07 * w, -0.13 - 0.02 * w), hips_rot=(6 - 10 * w, -8 - 6 * w, 0), chest=(4 - 9 * w, 4 - 8 * w, 0), head=(3 + 8 * w, 0, 0),
                 grip=(-0.23 - 0.02 * w, 0.44 - 0.13 * w, 1.30 + 0.03 * w), blade=(0.88, 0.10 - 0.25 * w, 0.46 - 0.1 * w))),
        (4, dict(hips_pos=(0, -0.05 - 0.12 * w, -0.14 - 0.05 * w), hips_rot=(6 - 12 * w, -8 - 9 * w, 0), chest=(4 - 11 * w, 4 - 10 * w, 0),
                 grip=(-0.24 - 0.03 * w, 0.42 - 0.17 * w, 1.29), blade=(0.88, 0.10 - 0.35 * w, 0.44 - 0.14 * w))),
        (settle, GUARD),
    ], t), t)


def stagger(t):
    """Posture break: guard blown open, a knee hits the floor, and the katana holds the hero up."""
    kneel = dict(hips_pos=(0, -0.10, -0.44), hips_rot=(18, -8, 0), spine=(14, 0, 0), chest=(14, 4, 0), head=(32, 0, 0),
                 rfoot=(-0.15, -0.44, 0), rfoot_rot=(62, -8), rtoe=62, rknee=(-0.15, 1, -0.9), lfoot=(0.15, 0.26, 0),
                 on_saya=0, lhand=(0.20, 0.34, 0.62), lelbow=(0.7, -0.5, 0.2), relbow=(-0.8, -0.3, 0),
                 grip=(-0.22, 0.42, 0.84), blade=(0.04, 0.16, -0.98), edge=(0, 0.98, 0.16))
    return wield(flow([
        (0, dict(GUARD, hips_pos=(0, -0.12, -0.10), hips_rot=(-10, -16, -3), spine=(-8, -6, 0), chest=(-10, -10, 0), head=(-20, -8, 0), on_saya=0, lhand=(0.44, 0.20, 1.26),
                 relbow=(-0.8, -0.4, -0.2), grip=(-0.50, 0.24, 1.48), blade=(-0.35, -0.10, 0.93), edge=(-0.2, 0.97, 0))),
        (7, dict(hips_pos=(0, -0.26, -0.15), hips_rot=(-15, -20, -4), chest=(-15, -12, 0), head=(-26, -8, 0), rfoot=(-0.18, -0.40, 0), lhand=(0.50, 0.06, 1.34), lfoot_rot=(-10, 4),
                 grip=(-0.58, 0.02, 1.42), blade=(-0.55, -0.35, 0.75), edge=(-0.3, 0.9, 0.2))),
        (14, dict(grip=(-0.46, 0.26, 1.16), blade=(-0.50, 0.60, 0.10), edge=(0, -0.1, -0.99), hips_rot=(6, -12, 0))),
        (22, kneel), (34, dict(hips_pos=(0, -0.10, -0.455), chest=(17, 4, 0), head=(38, 0, 0))),
        (50, dict(kneel, head=(24, 0, 0))),
        (60, dict(hips_pos=(0, -0.04, -0.24), hips_rot=(12, -8, 0), head=(6, 0, 0), rfoot=(-0.14, -0.20, 0.05), rfoot_rot=(24, -24), rtoe=20, grip=(-0.28, 0.42, 0.94), blade=(0.06, 0.60, -0.78), edge=(0, 0.6, 0.5))),
        (72, READY),
    ], t), t)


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


# --- Dashing through a hit ------------------------------------------------------------------


def dash(t, left, forward):
    """5 m burst, low to the ground. Code moves the character; the feet skim instead of planting."""
    base, w = HERO, max(abs(left), abs(forward))
    lean = (13 + 17 * forward * (1 if forward > 0 else 0.9), -12 + 10 * forward, 15 * left)
    chest = (8 + 6 * forward, 6, 7 * left)
    wide = 0.10 * abs(left)
    feet = {
        "l": ((0.12 + wide + 0.16 * left, 0.06 + 0.34 * forward, 0.05), (18 + 14 * forward, 4)),
        "r": ((-0.12 - wide + 0.16 * left, -0.04 - 0.36 * forward, 0.07), (34 + 22 * forward, -18)),
    }
    fly = dict(hips_pos=(0.05 * left, 0.06 * forward, -0.24), hips_rot=lean, spine=chest, chest=chest, head=(6, 0, 4 * left),
               lfoot=feet["l"][0], lfoot_rot=feet["l"][1], rfoot=feet["r"][0], rfoot_rot=feet["r"][1], ltoe=12, rtoe=22,
               rhand=(-0.42 - 0.10 * left, 0.02 - 0.22 * max(forward, 0), 0.98), relbow=(-0.8, -0.5, 0.2))
    land = dict(hips_pos=(-0.06 * left, -0.05 * forward, -0.22), hips_rot=(12 - 12 * forward, -14, -9 * left), spine=(8 - 4 * forward, 2, -4 * left),
                chest=(8 - 4 * forward, 4, -4 * left), head=(6, 0, 0), rhand=(-0.40, 0.18, 0.92),
                lfoot=(0.15 + wide, 0.22 + 0.06 * forward, 0), rfoot=(-0.16 - wide, -0.10 - 0.06 * abs(forward), 0),
                lfoot_rot=(0, 4), rfoot_rot=(0, -30), ltoe=0, rtoe=0)
    return flow([(0, base), (2, fly), (8, fly), (12, land), (15, land), (20, dict(rfoot=(-0.15, -0.08, 0.03 * w))), (26, base)], t)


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


def mob_attack2(t):
    """Second half of the string: a slower left hook from the other side."""
    move = EVENTS["Mob_Attack2"]["move"]
    root = move["forward"] * ease_out(t, *move["frames"])
    step = smooth(t, 17, 24)
    pose = flow([
        (0, {**mob_attack(44, False), "rfoot": MOB["rfoot"], "lfoot": MOB["lfoot"]}),
        (13, dict(hips_pos=(0.05, -0.08, -0.15), hips_rot=(0, 30, 4), spine=(-3, 12, 3), chest=(-4, 18, 4), head=(2, 0, 0),
                  lhand=(0.52, -0.20, 1.50), lelbow=(0.6, -0.5, 0.2), rhand=(-0.18, 0.48, 1.32), rfoot_rot=(0, -32), rtoe=0)),
        (19, dict(hips_rot=(0, 34, 5), chest=(-5, 22, 5), lhand=(0.54, -0.28, 1.54), lelbow=(0.6, -0.5, 0.3))),
        (22, dict(lhand=(0.54, 0.34, 1.48), lelbow=(0.9, 0, 0.3))),
        (24, dict(hips_pos=(-0.02, 0.12, -0.15), hips_rot=(12, -34, -2), spine=(10, -14, -2), chest=(10, -18, -2), head=(8, 0, 0),
                  lhand=(0.10, 0.76, 1.42), lelbow=(0.9, 0.1, 0.35), rhand=(-0.34, 0.14, 1.12), lfoot_rot=(16, 8), ltoe=16)),
        (29, dict(hips_pos=(-0.05, 0.18, -0.17), hips_rot=(13, -46, -3), chest=(9, -22, -2), lhand=(-0.22, 0.66, 1.32), lelbow=(0.7, 0.4, 0.1))),
        (36, dict(hips_pos=(-0.04, 0.14, -0.16), hips_rot=(12, -42, -2), lhand=(-0.16, 0.56, 1.18), lelbow=(0.8, 0, -0.5), lfoot_rot=(14, 8), ltoe=14)),
        (56, MOB),
    ], t)
    planted = move["forward"] * step - root
    pose["rfoot"] = (MOB["rfoot"][0], MOB["rfoot"][1] + planted, 0.07 * math.sin(math.pi * step))
    pose["lfoot"] = (MOB["lfoot"][0], MOB["lfoot"][1] + planted, 0)
    return pose


def mob_red(t):
    """Both fists overhead, held long enough to read, then a slam. Cannot be parried."""
    move = EVENTS["Mob_Attack_Red"]["move"]
    root = move["forward"] * ease_out(t, *move["frames"])
    up = dict(hips_pos=(0, -0.10, -0.06), hips_rot=(-5, -6, 0), spine=(-9, 0, 0), chest=(-12, 2, 0), head=(4, 0, 0),
              lhand=(0.13, 0.02, 1.98), rhand=(-0.13, 0.00, 1.98), lelbow=(0.9, 0.4, 0.1), relbow=(-0.9, 0.4, 0.1))
    down = dict(hips_pos=(0, 0.20, -0.30), hips_rot=(28, 0, 0), spine=(18, 0, 0), chest=(16, 0, 0), head=(-4, 0, 0),
                lhand=(0.13, 0.86, 0.74), rhand=(-0.13, 0.86, 0.72), lelbow=(0.9, -0.1, -0.3), relbow=(-0.9, -0.1, -0.3), rfoot_rot=(30, -14), rtoe=30)
    pose = flow([
        (0, MOB), (10, dict(hips_pos=(0, -0.06, -0.20), hips_rot=(14, -8, 0), lhand=(0.24, 0.34, 0.92), rhand=(-0.24, 0.30, 0.90))),
        (24, up), (40, dict(up, hips_pos=(0, -0.13, -0.05), chest=(-15, 2, 0), rfoot_rot=(0, -32), rtoe=0)),
        (45, dict(lhand=(0.13, 0.52, 1.82), rhand=(-0.13, 0.50, 1.82))),
        (48, down), (52, dict(down, hips_pos=(0, 0.22, -0.33), lhand=(0.14, 0.84, 0.62), rhand=(-0.14, 0.84, 0.60))),
        (68, dict(down, hips_pos=(0, 0.20, -0.31), head=(10, 0, 0))), (78, dict(rfoot_rot=(14, -24), rtoe=8)), (96, MOB),
    ], t)
    step = smooth(t, 38, 47)
    pose["lfoot"] = (MOB["lfoot"][0], MOB["lfoot"][1] + move["forward"] * step - root + 0.12 * step * (1 - smooth(t, 78, 92)), 0.10 * math.sin(math.pi * step))
    pose["rfoot"] = (MOB["rfoot"][0], MOB["rfoot"][1] + move["forward"] * smooth(t, 38, 50) - root, 0.03 * math.sin(math.pi * smooth(t, 38, 50)))
    return pose


def mob_parried(t):
    """The fist is thrown back the way it came and the chest is left open."""
    return flow([
        (0, dict(MOB, hips_pos=(-0.02, -0.04, -0.12), hips_rot=(-6, -20, -4), spine=(-6, -6, -3), chest=(-8, -12, -4), head=(-8, -10, 0),
                 rhand=(-0.48, 0.30, 1.66), relbow=(-0.8, -0.4, 0), lhand=(0.46, 0.18, 1.24), lelbow=(0.8, -0.4, -0.2))),
        (5, dict(hips_pos=(-0.04, -0.20, -0.16), hips_rot=(-13, -32, -6), spine=(-10, -10, -4), chest=(-13, -18, -5), head=(-18, -14, 0),
                 rhand=(-0.66, -0.06, 1.62), lhand=(0.60, 0.00, 1.20), rfoot=(-0.18, -0.20, 0.06), lfoot_rot=(-14, 6))),
        (10, dict(rfoot=(-0.20, -0.44, 0), hips_pos=(-0.03, -0.24, -0.20), lfoot_rot=(-8, 6))),
        (16, dict(hips_rot=(4, -26, -2), spine=(6, -4, 0), chest=(6, -8, 0), head=(6, -4, 0), rhand=(-0.50, 0.02, 1.14), lhand=(0.46, 0.14, 1.08), rfoot=(-0.20, -0.44, 0), lfoot_rot=(0, 4))),
        (26, dict(rfoot=(-0.18, -0.28, 0.05))), (34, MOB),
    ], t)


BROKEN = dict(
    MOB, hips_pos=(0, -0.10, -0.46), hips_rot=(4, -6, 0), spine=(8, 0, 2), chest=(6, 2, 2), head=(30, 6, 6),
    rfoot=(-0.17, -0.46, 0), rfoot_rot=(64, -8), rtoe=64, rknee=(-0.15, 1, -0.9), lfoot=(0.20, 0.24, 0),
    rhand=(-0.36, 0.02, 0.60), lhand=(0.38, 0.14, 0.62), lelbow=(0.7, -0.7, 0), relbow=(-0.7, -0.7, 0),
)
DOWN = dict(
    MOB, hips_pos=(0.02, -0.34, -0.83), hips_rot=(-80, 6, 0), spine=(-4, 0, 0), chest=(-3, 0, 0), head=(-72, 20, 0),
    rfoot=(-0.24, 0.26, 0), rfoot_rot=(0, -22), lfoot=(0.22, 0.42, 0.01), lfoot_rot=(-20, 24), lknee=(0.4, 0.3, 1), rknee=(-0.3, 0.3, 1),
    rhand=(-0.62, -0.72, 0.09), lhand=(0.58, -0.50, 0.09), lelbow=(0.6, -0.1, 0.4), relbow=(-0.6, -0.1, 0.4),
)


def mob_broken(t):
    """Posture break: reels, drops to a knee and hangs open until frame 180, then gets up."""
    sag = math.sin(2 * math.pi * (t - 24) / 52) * smooth(t, 24, 40) * (1 - smooth(t, 150, 165))
    pose = flow([
        (0, dict(MOB, hips_pos=(0, -0.10, -0.12), hips_rot=(-12, -24, -4), spine=(-10, -6, 0), chest=(-14, -10, 0), head=(-26, -10, 0),
                 rhand=(-0.62, 0.02, 1.58), lhand=(0.60, 0.06, 1.50))),
        (7, dict(hips_pos=(0, -0.24, -0.18), hips_rot=(-16, -26, -5), chest=(-18, -12, 0), head=(-34, -10, 0), rfoot=(-0.18, -0.44, 0), rhand=(-0.70, -0.16, 1.44), lhand=(0.66, -0.06, 1.38), lfoot_rot=(-12, 6))),
        (15, dict(hips_pos=(0, -0.20, -0.30), lfoot_rot=(0, 4))),
        (24, BROKEN), (165, BROKEN),
        (186, dict(hips_pos=(0, -0.06, -0.26), hips_rot=(16, -12, 0), head=(10, 0, 0), rfoot=(-0.17, -0.24, 0.05), rfoot_rot=(26, -28), rtoe=20)),
        (204, MOB),
    ], t)
    pose["chest"] = pose["chest"] + np.array([2.5 * sag, 0, 1.5 * sag])
    pose["head"] = pose["head"] + np.array([5 * sag, 0, 3 * sag])
    pose["hips_pos"] = pose["hips_pos"] + np.array([0, 0, 0.006 * sag])
    return pose


def mob_deathblow(t):
    """Run through at frame 14, hangs on the blade, then drops when it is ripped out at 30."""
    shudder = 0.5 * (-1) ** int(t) if 15 <= t <= 28 else 0
    pose = flow([
        (0, BROKEN), (12, BROKEN),
        (14, dict(hips_pos=(0, -0.14, -0.44), hips_rot=(-4, -6, 0), spine=(-2, 0, 0), chest=(4, 2, 0), head=(-24, 4, 0), rhand=(-0.50, 0.16, 0.86), lhand=(0.50, 0.24, 0.88))),
        (18, dict(hips_rot=(-6, -6, 0), chest=(2, 2, 0), head=(-34, 4, 0), rhand=(-0.54, 0.10, 0.96), lhand=(0.54, 0.18, 0.98))),
        (28, dict(hips_pos=(0, -0.14, -0.44), hips_rot=(-4, -6, 0), head=(-20, 4, 0), rfoot=(-0.17, -0.46, 0), rfoot_rot=(64, -8), rtoe=64)),
        (32, dict(hips_pos=(0, -0.10, -0.46), hips_rot=(-12, 10, 0), chest=(-6, 10, 0), head=(-10, 20, 0), rhand=(-0.50, 0.10, 0.74), lhand=(0.50, 0.12, 0.76))),
        (41, dict(hips_pos=(0.01, -0.24, -0.62), hips_rot=(-44, 8, 0), rfoot=(-0.21, -0.06, 0.05), rfoot_rot=(20, -14), rtoe=0, rhand=(-0.62, -0.26, 0.62), lhand=(0.60, -0.16, 0.62))),
        (49, DOWN), (52, dict(hips_pos=(0.02, -0.34, -0.80))), (56, DOWN), (70, DOWN),
    ], t)
    pose["chest"] = pose["chest"] + np.array([shudder, 0, shudder])
    return pose


def mob_shutdown(t):
    """Health reaches zero without a deathblow: the last hit folds the legs and the robot drops."""
    return flow([
        (0, hit(0, MOB, 1, True)),
        (8, dict(hips_pos=(0.04, -0.22, -0.20), hips_rot=(-20, 14, 5), spine=(-12, 8, 4), chest=(-16, 10, 4), head=(-36, 20, 8), rhand=(-0.56, 0.02, 1.34), lhand=(0.60, 0.00, 1.38))),
        (20, dict(hips_pos=(0.03, -0.24, -0.44), hips_rot=(-8, 8, 2), spine=(6, 2, 0), chest=(8, 2, 0), head=(20, 8, 0), rhand=(-0.44, 0.00, 0.72), lhand=(0.44, 0.04, 0.74))),
        (30, dict(hips_pos=(0.02, -0.28, -0.64), hips_rot=(-42, 8, 0))),
        (38, DOWN), (41, dict(hips_pos=(0.02, -0.34, -0.80))), (45, DOWN), (60, DOWN),
    ], t)


# Clip: (character, frame count, loops, pose function)
CLIPS = {
    "Stand": ("hero", 180, True, stand),
    "Jog": ("hero", JOG["frames"], True, lambda t: locomotion(t, JOG, False)),
    "Sprint": ("hero", SPRINT["frames"], True, lambda t: locomotion(t, SPRINT, True)),
    "Sheathe": ("hero", 46, False, sheathe),
    "Attack_Light1": ("hero", 42, False, light1),
    "Attack_Light1_Whiff": ("hero", 50, False, lambda t: light1(t, True)),
    "Attack_Light2": ("hero", 40, False, light2),
    "Attack_Light3": ("hero", 46, False, light3),
    "Attack_Heavy": ("hero", 66, False, heavy),
    "Attack_Dash": ("hero", 40, False, dash_strike),
    "Deathblow": ("hero", 54, False, deathblow),
    "Parry": ("hero", 28, False, parry),
    "Guard": ("hero", 90, True, guard),
    "Parry_Perfect": ("hero", 28, False, parry_perfect),
    "Parry_Normal": ("hero", 18, False, lambda t: block(t, 0.45, 18)),
    "Guard_Hit": ("hero", 22, False, lambda t: block(t, 1.0, 22)),
    "Stagger": ("hero", 72, False, stagger),
    "Hit_Light": ("hero", 26, False, lambda t: hit(t, HERO, -1, False)),
    "Hit_Heavy": ("hero", 52, False, lambda t: hit(t, HERO, -1, True)),
    "Dash_F": ("hero", 26, False, lambda t: dash(t, 0, 1)),
    "Dash_B": ("hero", 26, False, lambda t: dash(t, 0, -1)),
    "Dash_L": ("hero", 26, False, lambda t: dash(t, 1, 0)),
    "Dash_R": ("hero", 26, False, lambda t: dash(t, -1, 0)),
    "Mob_Stand": ("mob", 120, True, mob_stand),
    "Mob_Attack": ("mob", 64, False, lambda t: mob_attack(t, False)),
    "Mob_Attack_Whiff": ("mob", 90, False, lambda t: mob_attack(t, True)),
    "Mob_Attack2": ("mob", 56, False, mob_attack2),
    "Mob_Attack_Red": ("mob", 96, False, mob_red),
    "Mob_Hit_Light": ("mob", 26, False, lambda t: hit(t, MOB, 1, False)),
    "Mob_Hit_Heavy": ("mob", 52, False, lambda t: hit(t, MOB, 1, True)),
    "Mob_Parried": ("mob", 34, False, mob_parried),
    "Mob_Broken": ("mob", 204, False, mob_broken),
    "Mob_Deathblow": ("mob", 70, False, mob_deathblow),
    "Mob_Shutdown": ("mob", 60, False, mob_shutdown),
    "Mob_Dodge": ("mob", 30, False, mob_dodge),
}
