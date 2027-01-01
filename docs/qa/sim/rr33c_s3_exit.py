#!/usr/bin/env python3
"""Re-review 33c: rerun rr33 Sector 3 exit traversal with the 4cb3f2e rail boxes."""
import sys, re, runpy, io, contextlib
from pathlib import Path
sys.path.insert(0, "(local)")
from crossing_sim import Sim, Box, DT

root = Path("(local)")
src = (root/"Assets/_Game/Scripts/Greybox/Sector3ArenaBootstrap.cs").read_text()

def vec(s):
    return [float(v.strip().rstrip("f")) for v in s.split(",")]

def boxes(kind):
    out = []
    parsed=[]
    for line in src.splitlines():
        t=line.strip()
        if t.startswith(kind+'("'):
            name=t.split('"')[1]
            bits=t.split("new Vector3(")
            parsed.append((name,bits[1].split(")")[0],bits[2].split(")")[0]))
    for name, c, z in parsed:
        c, z = vec(c), vec(z)
        out.append(Box(name, c[0]-z[0]/2, c[0]+z[0]/2, c[1]-z[1]/2, c[1]+z[1]/2, c[2]-z[2]/2, c[2]+z[2]/2, floor=(kind=="WalkDeck")))
    return out

decks = boxes("WalkDeck")
rails = boxes("RailBox")
assert len(decks)==2 and len(rails)==3, (decks, rails)
printer = Box("printer", 30, 34, 0.0, 6.0, 2, 6)

def floors():
    return [Box("arena", -24, 24, -0.5, 0.0, -24, 24, floor=True)] + decks

def solids():
    return [printer] + rails

print("Sector 3 arena exit traversal, claude-mode 4cb3f2e")
for b in decks + rails:
    print(f"{b.name}: x {b.x0:g}..{b.x1:g}, y {b.y0:g}..{b.y1:g}, z {b.z0:g}..{b.z1:g}")

def run(label, move, jump=False, target_x=36.0, start=(18.0, 0.9, 0.0), seconds=6.0):
    sim = Sim(solids(), floors(), -8.0, double_jump=True)
    sim.reset(start)
    jumped = False
    reached = False
    min_y = sim.p[1]
    for _ in range(int(seconds / DT)):
        inp = {"move": move, "jump_held": True}
        if jump and not jumped and sim.p[0] >= 23.0:
            inp["jump_pressed"] = True
            jumped = True
        sim.step(inp)
        min_y = min(min_y, sim.p[1])
        if sim.p[0] >= target_x and sim.p[1] > -1.0 and not sim.dead:
            reached = True
            break
        if sim.dead:
            break
    print(f"{'REACH' if reached else 'MISS '} | {label} pos=({sim.p[0]:.2f},{sim.p[1]:.2f},{sim.p[2]:.2f}) min_y={min_y:.2f} dead={sim.dead} grounded={sim.grounded}")

run("walk east on centerline", (1.0, 0.0))
run("walk east, jump near edge", (1.0, 0.0), jump=True)
run("walk east offset z=1.4", (1.0, 0.0), start=(18.0, 0.9, 1.4))
run("walk east offset z=-1.4", (1.0, 0.0), start=(18.0, 0.9, -1.4))

sim = Sim(solids(), floors(), -8.0, double_jump=True)
sim.reset((18.0, 0.9, 0.0))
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
dist = ((sim.p[0]-32)**2 + (sim.p[2]-2)**2)**0.5
print(f"rr33 printer approach pos=({sim.p[0]:.2f},{sim.p[1]:.2f},{sim.p[2]:.2f}) horizontal_to_standing_spot={dist:.2f} radius=2.00 dead={sim.dead} grounded={sim.grounded}")

def side(label, start, move, seconds=1.0, stop=None):
    sim = Sim(solids(), floors(), -8.0, double_jump=True)
    sim.reset(start)
    for _ in range(int(seconds/DT)):
        sim.step({"move":move})
        if sim.dead:
            break
        if stop and stop(sim):
            break
    d=((sim.p[0]-32)**2+(sim.p[2]-2)**2)**0.5
    print(f"{label}: pos=({sim.p[0]:.2f},{sim.p[1]:.2f},{sim.p[2]:.2f}) to_standing_spot={d:.2f} dead={sim.dead} grounded={sim.grounded}")
    return sim

for x in [26.0, 28.5, 29.4, 29.5, 32.0, 34.5, 34.6, 37.0, 39.5]:
    side(f"walk north from x={x:g}, stop on pad", (x,0.9,0.0), (0.0,1.0), seconds=1.5, stop=lambda s: s.p[2]>=3.0)

for x, name in [(29.5,"west"),(34.5,"east")]:
    side(f"walk north through gap {name} side and continue off pad", (x,0.9,0.0), (0.0,1.0), seconds=3.0)
    side(f"walk outward off {name} pad edge", (x,0.9,3.0), ((-1.0 if x<32 else 1.0),0.0), seconds=3.0)
    side(f"walk back south from west/east pad onto bridge ({name})", (x,0.9,3.0), (0.0,-1.0), seconds=1.5, stop=lambda s:s.p[2]<=0.0)

side("walk south into south rail", (32.0,0.9,0.0),(0.0,-1.0),seconds=1.5)

missing=[]
count=0
x=29.0
while x<=35.0001:
    z=-2.0
    while z<=6.0001:
        count+=1
        if True:
            # Use direct bounds because this sim's boxes store coordinates separately.
            supported=any(f.x0-1e-6<=x<=f.x1+1e-6 and f.z0-1e-6<=z<=f.z1+1e-6 for f in decks)
            if not supported:
                missing.append((x,z))
        z=round(z+0.1,3)
    x=round(x+0.1,3)
print(f"support samples across x 29..35, z -2..6: {count}; unsupported: {len(missing)}")
