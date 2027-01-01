#!/usr/bin/env python3
"""Re-review 22 crossing runs. Usage: python3 run_crossings.py

G2 intended: wall-run the left wall, wall-jump, air-dash diagonally toward the right wall,
wall-run the right wall, wall-jump, air-dash toward the landing.
G2 sloppy: same wall jumps, but hold the stick and do not dash.
S3: jump from T3_Lane onto the left wall and ride it to its end.
"""
import math
from crossing_sim import Sim, g2_world, s3_world, OBox, DT

def norm(x, z):
    L = math.hypot(x, z)
    return (x / L, z / L)

def run_g2(dash=True, jump_z=192.5, second_z=206.0, verbose=False):
    solids, floors = g2_world()
    sim = Sim(solids, floors, -6.0, double_jump=True)
    sim.reset((0.0, 0.9, 183.0))
    phase, jumped, dashed, dashed2 = "approach", False, False, False
    for _ in range(int(10 / DT)):
        inp = {"jump_held": True}
        x, y, z = sim.p
        if phase == "approach":
            inp["move"] = norm(-1.0, 1.0) if z > 185.0 else (0, 1)
            if not jumped and z >= 187.2 and sim.grounded:
                inp["jump_pressed"] = True
                jumped = True
            if sim.wall and z > 188.2:
                phase = "wall1"
        elif phase == "wall1":
            inp["move"] = (0, 1)
            if sim.wall and z >= jump_z:
                inp["jump_pressed"] = True
                phase = "cross1"
        elif phase == "cross1":
            inp["move"] = norm(1, 1) if dash else (0, 1)
            if dash and not dashed and not sim.wall:
                inp["dash_pressed"] = True
                dashed = True
            if sim.wall and sim.wall_name == "G2_right":
                phase = "wall2"
        elif phase == "wall2":
            inp["move"] = (0, 1)
            if sim.wall and z >= second_z:
                inp["jump_pressed"] = True
                phase = "cross2"
        elif phase == "cross2":
            inp["move"] = norm(-0.5, 1) if dash else (0, 1)
            if dash and not dashed2 and not sim.wall:
                inp["dash_pressed"] = True
                dashed2 = True
        sim.step(inp)
        if sim.dead:
            break
        if sim.grounded and getattr(sim, "land_name", None) == "G2_landing":
            break
    ok = sim.grounded and getattr(sim, "land_name", None) == "G2_landing" and not sim.dead
    if verbose:
        for e in sim.events:
            print("   ", e)
    return ok, sim

def run_s3(jump=True, wall_jump_after=None, verbose=False):
    solids, floors = s3_world()
    sim = Sim(solids, floors, -54.0, double_jump=True)
    sim.reset((-8.69, -31.1, 22.37))
    route = norm(-19.59 - (-13.97), 13.87 - 19.52)
    jumped = False
    t_wall = None
    wj = False
    for _ in range(int(8 / DT)):
        inp = {"move": route, "jump_held": True}
        if jump and sim.grounded and sim.p[2] < 18.0 and not jumped:
            inp["jump_pressed"] = True
            jumped = True
        if sim.wall and t_wall is None:
            t_wall = sim.t
        if wall_jump_after is not None and sim.wall and t_wall is not None and not wj and sim.t - t_wall >= wall_jump_after:
            inp["jump_pressed"] = True
            wj = True
        sim.step(inp)
        if sim.dead:
            break
        if sim.grounded and getattr(sim, "land_name", None) in ("T3_Land", "S3_C_Land", "R2_Deck") and sim.p[1] < -38.5:
            break
    ok = sim.grounded and getattr(sim, "land_name", None) in ("T3_Land", "S3_C_Land", "R2_Deck") and not sim.dead
    if verbose:
        for e in sim.events:
            print("   ", e)
    return ok, sim

def margin_g2(sim):
    x, y, z = sim.p
    # landing x -3..3, z 208..216
    return {
        "x_to_left_edge": x - (-3.75),
        "x_to_right_edge": 3.75 - x,
        "z_past_near_edge": z - 208.0,
        "z_before_far_edge": 216.0 - z,
    }

def margin_r2(sim):
    r2 = OBox("R2", -22.42, -40, 8.57, 12, 12, 186.5)
    lx, lz = r2.local(sim.p[0], sim.p[2])
    return {"local": (lx, lz), "edge_margin": min(6 - abs(lx), 6 - abs(lz))}

if __name__ == "__main__":
    print("dt", DT, "jump launch", round(2 * 2.2 / 0.38, 3))
    for label, kw in [
        ("G2 intended: wall jumps plus air dash after each", dict(dash=True)),
        ("G2 sloppy: hold forward, no dash", dict(dash=False)),
        ("G2 intended, earlier first jump z 191.5", dict(dash=True, jump_z=191.5)),
        ("G2 intended, later second jump z 207.2", dict(dash=True, second_z=207.2)),
    ]:
        ok, sim = run_g2(verbose=True, **kw)
        print(label, "->", "CROSSED" if ok else "FAILED", sim.pos(), getattr(sim, "land_name", None))
        if ok:
            print("   margins", {k: round(v, 2) for k, v in margin_g2(sim).items()})
    print()
    for label, kw in [
        ("S3 ride left wall to its end", dict()),
        ("S3 wall-jump after 0.30 s on the left wall", dict(wall_jump_after=0.30)),
        ("S3 late wall-jump after 1.0 s, no dash", dict(wall_jump_after=1.0)),
    ]:
        ok, sim = run_s3(verbose=True, **kw)
        print(label, "->", "CROSSED" if ok else "FAILED", sim.pos(), getattr(sim, "land_name", None))
        if ok:
            m = margin_r2(sim)
            print("   R2 edge margin %.2f m" % m["edge_margin"], "local", tuple(round(v, 2) for v in m["local"]))
