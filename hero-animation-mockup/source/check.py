"""Checks the clips without Blender: python3 check.py (needs numpy). Exits 1 on any failure."""
import sys

import numpy as np

from clips import CLIPS, EVENTS, JOG, SPRINT
from rig import FPS, solve

failures = []


def expect(ok, message):
    print(("ok    " if ok else "FAIL  ") + message)
    if not ok:
        failures.append(message)


for name, (_, frames, loop, pose_at) in CLIPS.items():
    solved = [solve(pose_at(f)) for f in range(frames + 1)]
    over = max(i["overreach"] for _, _, i in solved)
    wrist = {s: max(i[f"{s}_wrist"] for _, _, i in solved) for s in ("Left", "Right")}
    miss = max(i["Right_arm_miss"] for _, _, i in solved)
    low = min(P[f"{s}{b}"][2] for _, P, _ in solved for s in ("Left", "Right") for b in ("Toes", "Foot"))
    step = max(np.linalg.norm(b[1][k] - a[1][k]) for a, b in zip(solved, solved[1:])
               for k in ("Hips", "Head", "LeftLowerLeg", "RightLowerLeg"))
    print(f"\n{name}: wrist L{wrist['Left']:.0f} R{wrist['Right']:.0f} deg, right hand miss {miss * 100:.1f} cm, "
          f"max body step {step * 100:.1f} cm/frame")
    expect(over < 0.02, f"{name}: legs reach their targets (worst gap {over * 100:.1f} cm)")
    expect(low > 0.015, f"{name}: feet stay above the floor")
    expect(max(wrist.values()) < 85, f"{name}: wrists stay in range")
    if loop:
        gap = max(np.linalg.norm(solved[0][1][b] - solved[-1][1][b]) for b in solved[0][1])
        expect(gap < 1e-6, f"{name}: loop closes")
    else:
        rest = solve(CLIPS["Stand" if CLIPS[name][0] == "hero" else "Mob_Stand"][3](0))
        gap = max(np.linalg.norm(rest[1][b] - solved[-1][1][b]) for b in rest[1])
        expect(gap < 0.01, f"{name}: ends in the standing pose ({gap * 100:.1f} cm off)")

for name, c in (("Jog", JOG), ("Sprint", SPRINT)):
    planted = [solve(CLIPS[name][3](f))[1]["LeftToes"] for f in range(1, int(c["duty"] * c["frames"]) + 1)]
    speeds = [(b[1] - a[1]) * FPS for a, b in zip(planted, planted[1:])]
    worst = max(abs(s - c["speed"]) for s in speeds)
    expect(worst < 0.05, f"{name}: planted foot matches {c['speed']} m/s (worst error {worst:.3f} m/s)")

for hit, whiff in (("Attack_Light1", "Attack_Light1_Whiff"), ("Mob_Attack", "Mob_Attack_Whiff")):
    contact = EVENTS[hit]["contact"]
    gap = max(np.linalg.norm(solve(CLIPS[hit][3](f))[1][b] - solve(CLIPS[whiff][3](f))[1][b])
              for f in range(contact + 1) for b in ("RightHand", "Hips", "Head", "LeftFoot", "RightFoot"))
    expect(gap < 0.01, f"{whiff}: same as the hit version up to contact ({gap * 100:.2f} cm apart)")
    expect(EVENTS[whiff]["cancel_from"] > EVENTS[hit]["cancel_from"], f"{whiff}: recovers later than on hit")

for name in ("Attack_Light1", "Attack_Light1_Whiff"):
    for event in ("draw", "sheathe"):
        _, _, i = solve(CLIPS[name][3](EVENTS[name][event]))
        gap = np.linalg.norm(i["grip"] - i["hilt"])
        expect(gap < 0.01, f"{name}: hand is on the hilt at the {event} frame ({gap * 100:.1f} cm off)")

seconds = EVENTS["Attack_Light1"]["contact"] / FPS
expect(0.18 <= seconds <= 0.22, f"Attack_Light1 connects at {seconds:.2f} s (GDD asks for 0.18-0.22 s)")
total = EVENTS["Attack_Light1"]["cancel_from"] / FPS
expect(0.28 <= total <= 0.35, f"Attack_Light1 can be cancelled at {total:.2f} s (GDD asks for 0.28-0.35 s)")

print(f"\n{len(failures)} failure(s)")
sys.exit(bool(failures))
