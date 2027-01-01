#!/usr/bin/env python3
"""Re-review 33: walk and jump the Sector 3 arena exit at main ab4bf66.

Invisible walk deck: center (32, -0.25, 0), size (16, 0.5, 4) => x 24..40, y -0.5..0, z -2..2.
Printer pad: center (32, -0.25, 3), size (6, 0.5, 6) => x 29..35, y -0.5..0, z 0..6.
Arena floor halves cover x -24..24, top y 0.
Printer collider assumed 4x4 centered at (32, 4): x 30..34, z 2..6, from y 0 up.
Bridge rails are visual/collision on the mesh; the solid walk deck is the support.
"""
import sys
sys.path.insert(0, "(local)")
from crossing_sim import Sim, Box, DT

def floors():
    return [
        Box("arena", -24, 24, -0.5, 0.0, -24, 24, floor=True),
        Box("exit_deck", 24, 40, -0.5, 0.0, -2, 2, floor=True),
        Box("printer_pad", 29, 35, -0.5, 0.0, 0, 6, floor=True),
    ]

def solids():
    return [
        Box("printer", 30, 34, 0.0, 6.0, 2, 6),
    ]

def run(label, move, jump=False, target_x=36.0, start=(18.0, 0.9, 0.0), seconds=6.0):
    sim = Sim(solids(), floors(), -8.0, double_jump=True)
    sim.reset(start)
    jumped = False
    max_x = sim.p[0]
    min_y = sim.p[1]
    reached = False
    for _ in range(int(seconds / DT)):
        inp = {"move": move, "jump_held": True}
        if jump and not jumped and sim.p[0] >= 23.0:
            inp["jump_pressed"] = True
            jumped = True
        sim.step(inp)
        max_x = max(max_x, sim.p[0])
        min_y = min(min_y, sim.p[1])
        if sim.p[0] >= target_x and sim.p[1] > -1.0 and not sim.dead:
            reached = True
            break
        if sim.dead:
            break
    print(f"{'REACH' if reached else 'MISS '} | {label} pos=({sim.p[0]:.2f},{sim.p[1]:.2f},{sim.p[2]:.2f}) max_x={max_x:.2f} min_y={min_y:.2f} dead={sim.dead} grounded={sim.grounded}")
    return reached

print("Sector 3 arena exit traversal, ab4bf66")
print("deck x 24..40 z -2..2 top 0; printer pad x 29..35 z 0..6 top 0; trigger x>=36; fall y<-8")
run("walk east on centerline", (1.0, 0.0))
run("walk east, jump near edge", (1.0, 0.0), jump=True)
run("walk east offset z=1.4", (1.0, 0.0), start=(18.0, 0.9, 1.4))
run("walk east offset z=-1.4", (1.0, 0.0), start=(18.0, 0.9, -1.4))

# printer standing spot
sim = Sim(solids(), floors(), -8.0, double_jump=True)
sim.reset((18.0, 0.9, 0.0))
# go to printer spot (32, 2)
phase = 0
for _ in range(int(8.0 / DT)):
    if phase == 0:
        move = (1.0, 0.0)
        if sim.p[0] >= 32.0:
            phase = 1
    else:
        move = (0.0, 1.0)
        if sim.p[2] >= 1.9:
            break
    sim.step({"move": move})
    if sim.dead:
        break
dx = sim.p[0] - 32.0
dz = sim.p[2] - 2.0
dist = (dx*dx + dz*dz) ** 0.5
print(f"printer approach pos=({sim.p[0]:.2f},{sim.p[1]:.2f},{sim.p[2]:.2f}) horizontal_to_standing_spot={dist:.2f} radius=2.00 dead={sim.dead} grounded={sim.grounded}")

# side fall: walk north from deck center
sim = Sim(solids(), floors(), -8.0)
sim.reset((32.0, 0.9, 0.0))
for _ in range(int(3.0 / DT)):
    sim.step({"move": (0.0, -1.0)})
    if sim.dead:
        break
print(f"walk off south side from deck center: pos=({sim.p[0]:.2f},{sim.p[1]:.2f},{sim.p[2]:.2f}) dead={sim.dead}")
