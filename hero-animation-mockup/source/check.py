"""Checks the clips without Blender: python3 check.py (needs numpy). Exits 1 on any failure."""
import sys

import numpy as np

from clips import CLIPS, EVENTS, FEEL, JOG, SPRINT
from rig import FPS, solve

failures = []


def expect(ok, message):
    print(("ok    " if ok else "FAIL  ") + message)
    if not ok:
        failures.append(message)


def at(name, f):
    return solve(CLIPS[name][3](f))


def apart(a, b):
    """Largest distance between matching joints, in metres."""
    return max(np.linalg.norm(a[1][k] - b[1][k]) for k in a[1])


for name, (owner, frames, loop, _) in CLIPS.items():
    solved = [at(name, f) for f in range(frames + 1)]
    events = EVENTS[name]
    over = max(i["overreach"] for _, _, i in solved)
    wrist = {s: max((i[f"{s}_wrist"], f) for f, (_, _, i) in enumerate(solved)) for s in ("Left", "Right")}
    miss = max((i["Right_arm_miss"], f) for f, (_, _, i) in enumerate(solved))
    low = min(P[f"{s}{b}"][2] for _, P, _ in solved for s in ("Left", "Right") for b in ("Toes", "Foot"))
    step = max(np.linalg.norm(b[1][k] - a[1][k]) for a, b in zip(solved, solved[1:])
               for k in ("Hips", "Head", "LeftLowerLeg", "RightLowerLeg"))
    print(f"\n{name}: wrist L{wrist['Left'][0]:.0f} at {wrist['Left'][1]}, R{wrist['Right'][0]:.0f} at {wrist['Right'][1]}; "
          f"right hand miss {miss[0] * 100:.1f} cm at {miss[1]}; max body step {step * 100:.1f} cm/frame")
    expect(over < 0.02, f"{name}: legs reach their targets (worst gap {over * 100:.1f} cm)")
    expect(low > 0.015, f"{name}: feet stay above the floor")
    expect(max(w for w, _ in wrist.values()) < 85, f"{name}: wrists stay in range")
    armed = [f for f in range(frames + 1) if events.get("armed") or f >= events.get("draw", 999)]
    armed = [f for f in armed if f < events.get("sheathe", 999)]
    if armed:
        tip = min((solved[f][2]["grip"] + solved[f][2]["blade"] * 0.82)[2] for f in armed)
        expect(tip > -0.03, f"{name}: blade stays out of the floor (lowest tip {tip * 100:.0f} cm)")
    if loop:
        expect(apart(solved[0], solved[-1]) < 1e-6, f"{name}: loop closes")
    elif not events.get("hold"):
        end = "Mob_Stand" if owner == "mob" else "Stand" if "sheathe" in events or not armed else \
            "Guard" if name in ("Parry_Normal", "Guard_Hit") else "Sheathe"
        gap = apart(at(end, 0), solved[-1])
        expect(gap < 0.01, f"{name}: ends where {end} starts ({gap * 100:.1f} cm off)")
    for event in ("draw", "sheathe"):
        if event in events:
            i = solved[events[event]][2]
            gap = np.linalg.norm(i["grip"] - i["hilt"])
            expect(gap < 0.015, f"{name}: hand is on the hilt at the {event} frame ({gap * 100:.1f} cm off)")

print()
for name, c in (("Jog", JOG), ("Sprint", SPRINT)):
    planted = [at(name, f)[1]["LeftToes"] for f in range(1, int(c["duty"] * c["frames"]) + 1)]
    speeds = [(b[1] - a[1]) * FPS for a, b in zip(planted, planted[1:])]
    worst = max(abs(s - c["speed"]) for s in speeds)
    expect(worst < 0.05, f"{name}: planted foot matches {c['speed']} m/s (worst error {worst:.3f} m/s)")

for hit, whiff in (("Attack_Light1", "Attack_Light1_Whiff"), ("Mob_Attack", "Mob_Attack_Whiff")):
    gap = max(apart(at(hit, f), at(whiff, f)) for f in range(EVENTS[hit]["contact"] + 1))
    expect(gap < 0.01, f"{whiff}: same as the hit version up to contact ({gap * 100:.2f} cm apart)")
    expect(EVENTS[whiff]["free_from"] > EVENTS[hit]["free_from"], f"{whiff}: recovers later than on hit")

for a, b in (("Attack_Light1", "Attack_Light2"), ("Attack_Light2", "Attack_Light3")):
    gap = apart(at(a, EVENTS[a]["free_from"]), at(b, 0))
    expect(gap < 0.01, f"{b}: starts where {a} can first be cancelled into it ({gap * 100:.1f} cm off)")

# docs/GDD.md v0.3: startup, active and recovery seconds.
GDD = {"Attack_Light1": (0.10, 0.08, 0.22), "Attack_Light2": (0.08, 0.08, 0.22), "Attack_Light3": (0.10, 0.10, 0.35),
       "Attack_Heavy": (0.35, 0.12, 0.45), "Attack_Dash": (0.06, 0.10, 0.25)}
for name, wanted in GDD.items():
    e = EVENTS[name]
    got = (e["active"][0], e["active"][1] + 1 - e["active"][0], e["free_from"] - e["active"][1] - 1)
    worst = max(abs(g / FPS - w) for g, w in zip(got, wanted))
    expect(worst <= 0.5 / FPS + 1e-9, f"{name}: startup, active, recovery are {got} frames (GDD {wanted} s)")
expect(EVENTS["Deathblow"]["free_from"] == round(0.9 * FPS), "Deathblow lasts 0.9 s")
expect(EVENTS["Stagger"]["free_from"] == round(1.2 * FPS), "Stagger lasts 1.2 s")
expect(EVENTS["Mob_Broken"]["free_from"] == round(3.0 * FPS), "Mob_Broken lasts 3.0 s")
expect(EVENTS["Mob_Parried"]["free_from"] == round(0.4 * FPS), "Mob_Parried lasts 0.4 s")
red = EVENTS["Mob_Attack_Red"]
expect(red["contact"] - red["telegraph"][0] >= 0.5 * FPS, "Red glow shows at least 0.5 s before impact")
loudest = max(v for k, v in FEEL.items() if k.startswith("hitstop") and "deathblow" not in k and "break" not in k)
expect(FEEL["hitstop_parry_frames"] == loudest, "A perfect parry freezes longer than any ordinary hit")

print(f"\n{len(failures)} failure(s)")
sys.exit(bool(failures))
