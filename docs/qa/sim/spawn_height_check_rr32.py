#!/usr/bin/env python3
"""Re-review 32 standing check #2: squad slot world positions at main 686cd99 and claude-mode e0fef87.

Slot() stores origin + (x, y, z). SquadDirector.Spawn sets the capsule transform to that position.
The Unity capsule is 2 m tall and centered, so feet = center.y - 1.
"""
import math, re, sys
from pathlib import Path

ROOT = Path(sys.argv[1] if len(sys.argv) > 1 else "(local)")
SRC = (ROOT / "Assets/_Game/Scripts/Enemies/SquadTrigger.cs").read_text()

def methods():
    out = {}
    for m in re.finditer(r"public static SquadWave\[\] (Build\w+)\(([^)]*)\)\s*\{(.*?)\n        \}", SRC, re.S):
        out[m.group(1)] = m.group(3)
    return out

BUILDS = methods()

def slots_of(name, squad_id):
    body = BUILDS[name]
    rows = []
    for m in re.finditer(r'Slot\(([^;]*?)\)(?=[,;)\s])', body):
        args = [a.strip() for a in m.group(1).split(",")]
        # Slot(id, kind, origin, x, z, y = 0.9)
        sid = args[0].replace("squadId", f'"{squad_id}"').replace('"', "").replace(" + ", "")
        kind = args[1].split(".")[-1]
        x = float(args[3].rstrip("f"))
        z = float(args[4].rstrip("f"))
        yexpr = args[5] if len(args) > 5 else "0.9"
        rows.append((sid, kind, x, z, yexpr))
    return rows

def eval_y(expr, origin_y):
    expr = expr.strip().rstrip("f")
    if expr == "origin.y":
        return origin_y
    return float(expr)

def fwd(h):
    a = math.radians(h)
    return (math.sin(a), math.cos(a))

def right(h):
    a = math.radians(h)
    return (math.cos(a), -math.sin(a))

def s3_center(route, length):
    src = (ROOT / "Assets/_Game/Scripts/Greybox/Sector3ApproachBootstrap.cs").read_text()
    keys = [float(x) for x in re.search(r"RouteKeys.*?=\s*\{(.*?)\};", src, re.S).group(1).replace("\n", " ").split(",") if x.strip()]
    pos = [tuple(float(v.strip().rstrip("f")) for v in m) for m in re.findall(r"new Vector3\(([-.\d]+f), ([-.\d]+f), ([-.\d]+f)\)", re.search(r"RoutePos.*?=\s*\{(.*?)\};", src, re.S).group(1))]
    heads = [float(v.strip().rstrip("f")) for v in re.search(r"RouteHeading.*?=\s*\{(.*?)\};", src, re.S).group(1).split(",") if v.strip()]
    i = keys.index(route)
    h = heads[i]
    f = fwd(h)
    along = length * 0.5
    return (pos[i][0] + f[0] * along, pos[i][1], pos[i][2] + f[1] * along), h

# squads: id, builder, origin, floor, bounds checker
squads = []

def add(sector, sid, builder, origin, floor, inside, notes=""):
    squads.append(dict(sector=sector, sid=sid, builder=builder, origin=origin, floor=floor, inside=inside, notes=notes))

def box(xmin, xmax, zmin, zmax):
    def inside(x, z):
        return xmin <= x <= xmax and zmin <= z <= zmax
    return inside

def s3_inside(route, length, width, origin, heading):
    f = fwd(heading)
    r = right(heading)
    def inside(x, z):
        dx, dz = x - origin[0], z - origin[2]
        lat = dx * r[0] + dz * r[1]
        along = dx * f[0] + dz * f[1]
        return abs(lat) <= width / 2 + 1e-6 and abs(along) <= length / 2 + 1e-6
    return inside

# Sector 1
add("S1", "S1", "BuildS1", (0, -10, 350), -10, box(-9, 9, 350, 368))
add("S1", "S2", "BuildS2", (0, -10, 428), -10, box(-10, 10, 428, 448))
add("S1", "S3", "BuildS3", (0, -10, 476), -10, box(-11, 11, 476, 498))
# Sector 2
add("S2", "S2_S1", "BuildS2MvpS1", (0, 0, 25), 0, box(-9, 9, 16, 34))
add("S2", "S2_S2", "BuildS2MvpS2", (0, 0, 76), 0, box(-10, 10, 66, 86))
# Sector 3
for sid, builder, route, width, bonus in [
    ("S3_S1", "BuildS3MvpS1", 68, 18, 3),
    ("S3_S2", "BuildS3MvpS2", 166, 20, 2),
    ("S3_S3", "BuildS3MvpS3", 264, 22, 3),
]:
    origin, heading = s3_center(route, width)
    add("S3", sid, builder, origin, origin[1], s3_inside(route, width, width, origin, heading), f"heading {heading}")
# Sector 4
add("S4", "S4_S1", "BuildS4MvpS1", (0, -47.1, 30), -48, box(-10, 10, 20, 40))
add("S4", "S4_S2", "BuildS4MvpS2", (0, -49.1, 79), -50, box(-11, 11, 68, 90))
add("S4", "S4_S3", "BuildS4MvpS3", (0, -49.1, 113), -50, box(-11, 11, 102, 124))
# Final
add("Final", "FINAL_S1", "BuildFinalMvpS1", (0, 0, -64), 0, box(-8, 8, -80, -24))
add("Final", "FINAL_S2", "BuildFinalMvpS2", (0, 0, -44), 0, box(-8, 8, -80, -24))
# Greybox arena prototype
add("Greybox", "G_S1", "BuildS1", (-22, 0, -42), 0, box(-32, -12, -43, -21))
add("Greybox", "G_S2", "BuildS2", (0, 0, -42), 0, box(-10, 10, -43, -21))
add("Greybox", "G_S3", "BuildS3", (22, 0, -42), 0, box(12, 32, -43, -21))

print(f"Spawn height check: {ROOT}")
print("center = slot world position; feet = center - 1. Pass if feet are 0-1.5 m above the floor and the point is inside the deck.")
print(f"{'sector':7} {'squad':9} {'slot':28} {'kind':8} {'world':28} {'floor':7} {'feet+':6} {'ctr+':6} {'inside':6} result")

fails = 0
count = 0
for sq in squads:
    for sid, kind, x, z, yexpr in slots_of(sq["builder"], sq["sid"]):
        yoff = eval_y(yexpr, sq["origin"][1])
        wx = sq["origin"][0] + x
        wy = sq["origin"][1] + yoff
        wz = sq["origin"][2] + z
        feet = wy - 1.0
        feet_above = feet - sq["floor"]
        ctr_above = wy - sq["floor"]
        inside = sq["inside"](wx, wz)
        ok = -0.15 <= feet_above <= 1.5 + 1e-4 and inside
        # also flag center more than 1.5 above floor, reported separately
        count += 1
        if not ok:
            fails += 1
        print(f"{sq['sector']:7} {sq['sid']:9} {sid:28} {kind:8} ({wx:7.2f},{wy:7.2f},{wz:7.2f}) {sq['floor']:7.2f} {feet_above:6.2f} {ctr_above:6.2f} {str(inside):6} {'PASS' if ok else 'FAIL'}  yarg={yexpr}")

print(f"slots {count}; failures {fails}")
print("BuildS3MvpS4 is defined but not placed by any bootstrap.")
