#!/usr/bin/env python3
"""Re-review 32: can the player reach x >= 36 in the Sector 3 arena after the boss?
Arena floor ends at x = 24. The new exit trigger is player.x >= 36.
"""
from crossing_sim import Sim, Box, DT

def attempt(jump_at, dj, dash, label):
    floors = [Box("arena", -24, 24, -0.5, 0.0, -24, 24, floor=True)]
    sim = Sim([], floors, -8.0, double_jump=True)
    sim.reset((18.0, 0.9, 0.0))
    jumped = False
    did_dj = False
    dashed = False
    max_x = sim.p[0]
    reached = False
    for _ in range(int(4.0 / DT)):
        inp = {"move": (1.0, 0.0), "jump_held": True}
        if not jumped and sim.p[0] >= jump_at:
            inp["jump_pressed"] = True
            jumped = True
        elif jumped and not sim.grounded and dj and not did_dj and sim.v[1] <= 0.0:
            inp["jump_pressed"] = True
            did_dj = True
        elif jumped and did_dj and dash and not dashed and sim.v[1] <= 0.0:
            inp["dash_pressed"] = True
            dashed = True
        elif jumped and not dj and dash and not dashed and not sim.grounded:
            inp["dash_pressed"] = True
            dashed = True
        sim.step(inp)
        if sim.p[1] >= -8.0:
            max_x = max(max_x, sim.p[0])
        if sim.p[0] >= 36.0 and sim.p[1] >= -8.0:
            reached = True
            break
        if sim.dead:
            break
    return reached, max_x, sim.p[1], sim.dead

print("Sector 3 arena exit reach, 686cd99")
print("floor edge x=24; trigger x>=36; fall respawn when center y < -8")
best = -1e9
for jump_at in [22.0, 23.0, 23.5, 23.9, 24.0, 24.2]:
    for dj in (False, True):
        for dash in (False, True):
            reached, mx, y, dead = attempt(jump_at, dj, dash, "")
            best = max(best, mx)
            print(f"{'REACH' if reached else 'MISS '} | jump_at={jump_at:.1f} double={dj} dash={dash} max_x_before_fall={mx:.2f} end_y={y:.2f} dead={dead}")
# no jump, just run off
reached, mx, y, dead = attempt(99, False, False, "")
print(f"{'REACH' if reached else 'MISS '} | run off edge, no jump: max_x_before_fall={mx:.2f}")
print(f"best max x before fall plane: {best:.2f}; needed 36.00; shortfall {36-best:.2f} m")
