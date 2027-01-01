#!/usr/bin/env python3
"""Re-review 28 crossing sim for Sector 3 Crown Spire kit (34c4984) and Sector 4 C1 gap.
Uses the exact ThirdPersonPlayerController physics from crossing_sim.py (MovementTuning.asset).
"""
import math
from crossing_sim import Sim, Box, DT, JUMP_V, G_UP, G_DOWN, DJ_V

def norm(x, z):
    L = math.hypot(x, z)
    return (x / L, z / L)

def run_straight_gap(gap_len, drop_y, land_len=6.0, land_w=4.0,
                     double_jump=True, dash=True, jump_z=-0.05,
                     dj_vy=0.0, dash_vy=-1.0, jump_held=True):
    floors = [
        Box("takeoff", -2.0, 2.0, -0.5, 0.0, -10.0, 0.0, floor=True),
        Box("landing", -land_w/2, land_w/2, -drop_y-0.5, -drop_y, gap_len, gap_len+land_len, floor=True),
    ]
    sim = Sim([], floors, -drop_y - 12.0, double_jump=double_jump)
    sim.reset((0.0, 0.9, -6.0))
    jumped = False
    dj_done = False
    dashed = False
    feet_at_edge = None
    for _ in range(int(6.0 / DT)):
        inp = {"move": (0.0, 1.0), "jump_held": jump_held}
        x, y, z = sim.p
        if not jumped and z >= jump_z:
            inp["jump_pressed"] = True
            jumped = True
        elif jumped and not sim.grounded:
            if double_jump and not dj_done and sim.v[1] <= dj_vy:
                inp["jump_pressed"] = True
                dj_done = True
            elif dash and not dashed and (not double_jump or dj_done) and sim.v[1] <= dash_vy:
                inp["dash_pressed"] = True
                dashed = True
        sim.step(inp)
        if feet_at_edge is None and sim.p[2] >= gap_len:
            feet_at_edge = sim.feet() - (-drop_y)
        if sim.dead:
            break
        if sim.grounded and getattr(sim, "land_name", None) in ("landing", "join_lane"):
            break
    ok = sim.grounded and getattr(sim, "land_name", None) in ("landing", "join_lane") and not sim.dead
    z_land = sim.p[2] if ok else None
    return ok, z_land, feet_at_edge, sim

def run_s3c(dash1=True, dash2=True, dj=True, jump_along1=8.5, jump_along2=19.5, sloppy=False):
    solids = [
        Box("S3C_Left", -2.35, -1.75, -4.0, 6.0, 1.0, 11.0, wallrun=True),
        Box("S3C_Right", 1.75, 2.35, -4.0, 6.0, 7.0, 22.0, wallrun=True),
        Box("S3C_Divider", -2.0, 0.0, -2.0, 6.0, 10.8, 11.2, wallrun=False),
    ]
    floors = [
        Box("takeoff", -2.0, 2.0, -0.5, 0.0, -8.0, 0.0, floor=True),
        Box("landing", -2.0, 2.0, -4.5, -4.0, 22.0, 26.0, floor=True),
        Box("join_lane", -2.0, 2.0, -4.5, -4.0, 26.0, 38.0, floor=True),
    ]
    sim = Sim(solids, floors, -16.0, double_jump=True)
    sim.reset((-1.0, 0.9, -6.0))
    phase = "approach"
    jumped = False
    dashed1 = False
    dashed2 = False
    dj_used = False
    for _ in range(int(10.0 / DT)):
        inp = {"jump_held": not sloppy}
        x, y, z = sim.p
        if phase == "approach":
            inp["move"] = norm(-0.25, 1.0) if x > -1.25 else (0.0, 1.0)
            if not jumped and z >= -0.2 and sim.grounded:
                inp["jump_pressed"] = True
                jumped = True
            if sim.wall and sim.wall_name == "S3C_Left":
                phase = "wall1"
        elif phase == "wall1":
            inp["move"] = (0.0, 1.0)
            if sim.wall and z >= jump_along1:
                inp["jump_pressed"] = True
                phase = "cross1"
        elif phase == "cross1":
            inp["move"] = norm(1.0, 0.8) if not sloppy else norm(0.7, 1.0)
            if dash1 and not dashed1 and not sim.wall and sim.p[0] > -1.0:
                inp["dash_pressed"] = True
                dashed1 = True
            if sim.wall and sim.wall_name == "S3C_Right":
                phase = "wall2"
        elif phase == "wall2":
            inp["move"] = (0.0, 1.0)
            if sim.wall and z >= jump_along2:
                inp["jump_pressed"] = True
                phase = "cross2"
            elif not sim.wall and z > 18.0:
                phase = "cross2"
        elif phase == "cross2":
            # Aim toward center of landing (x=0, z=24)
            dx = 0.0 - x
            dz = max(1.0, 24.0 - z)
            inp["move"] = norm(dx, dz) if not sloppy else (0.0, 1.0)
            if dash2 and not dashed2 and not sim.wall and z < 21.0:
                inp["dash_pressed"] = True
                dashed2 = True
            elif dj and not dj_used and not sim.wall and sim.v[1] < -1.0:
                inp["jump_pressed"] = True
                dj_used = True
        sim.step(inp)
        if sim.dead:
            break
        if sim.grounded and getattr(sim, "land_name", None) in ("landing", "join_lane"):
            break
    ok = sim.grounded and getattr(sim, "land_name", None) in ("landing", "join_lane") and not sim.dead
    return ok, sim

if __name__ == "__main__":
    h1 = (JUMP_V ** 2) / (2 * G_UP)
    h2 = (DJ_V ** 2) / (2 * G_UP)
    print(f"Single jump apex: {h1:.2f} m | Double jump apex (at peak): {h1+h2:.2f} m\n")

    tests = [
        ("T1/T2 4m (-2m drop) intended (single jump)", dict(gap_len=4.0, drop_y=2.0, land_len=8.0, double_jump=False, dash=False, jump_z=-0.05)),
        ("T1/T2 4m (-2m drop) sloppy (early 1.0m, full jump)", dict(gap_len=4.0, drop_y=2.0, land_len=8.0, double_jump=False, dash=False, jump_z=-1.0)),
        ("T1/T2 8m (-2m drop) intended (DJ, no dash)", dict(gap_len=8.0, drop_y=2.0, land_len=6.0, double_jump=True, dash=False, jump_z=-0.05)),
        ("T1/T2 8m (-2m drop) sloppy (early 0.8m, single+dash)", dict(gap_len=8.0, drop_y=2.0, land_len=6.0, double_jump=False, dash=True, jump_z=-0.8)),
        ("S3-B 12m (0m drop) intended (edge + peak DJ + peak dash)", dict(gap_len=12.0, drop_y=0.0, land_len=4.0, double_jump=True, dash=True, jump_z=0.0, dj_vy=0.0, dash_vy=0.0)),
        ("S3-B 12m (0m drop) coyote (+0.5m) + peak DJ + peak dash", dict(gap_len=12.0, drop_y=0.0, land_len=4.0, double_jump=True, dash=True, jump_z=0.5, dj_vy=0.0, dash_vy=0.0)),
        ("S3-B 12m (0m drop) sloppy (early 0.5m + late DJ + dash)", dict(gap_len=12.0, drop_y=0.0, land_len=4.0, double_jump=True, dash=True, jump_z=-0.5, dj_vy=-3.0, dash_vy=-2.0)),
        ("S3-B 12m (0m drop) DJ only (no dash, coyote +0.5m)", dict(gap_len=12.0, drop_y=0.0, land_len=4.0, double_jump=True, dash=False, jump_z=0.5, dj_vy=0.0)),
        ("S4 C1 8m (-2m drop) intended (DJ, no dash)", dict(gap_len=8.0, drop_y=2.0, land_len=8.0, double_jump=True, dash=False, jump_z=-0.05)),
        ("S4 C1 8m (-2m drop) sloppy (early 0.8m, single+dash)", dict(gap_len=8.0, drop_y=2.0, land_len=8.0, double_jump=False, dash=True, jump_z=-0.8)),
    ]
    for label, kw in tests:
        ok, z_land, fe, sim = run_straight_gap(**kw)
        if ok:
            print(f"PASS | {label:58s} | land z={z_land:5.2f} (margin +{z_land-kw['gap_len']:.2f}m, feet_at_edge={fe:+.2f}m)")
        else:
            print(f"FAIL | {label:58s} | feet_at_edge={fe if fe is not None else -99:+.2f}m, final z={sim.p[2]:5.2f}")

    print()
    s3c_tests = [
        ("S3-C 22m intended (L->R dash + wall-jump to pad)", dict(dash1=True, dash2=False, dj=True, jump_along1=8.5, jump_along2=19.5)),
        ("S3-C 22m sloppy (no dashes, wall-jump + DJ)", dict(dash1=False, dash2=False, dj=True, jump_along1=9.0, jump_along2=20.0, sloppy=True)),
        ("S3-C 22m early jump off L (along=6.5)", dict(dash1=True, dash2=True, dj=True, jump_along1=6.5, jump_along2=19.5)),
        ("S3-C 22m late jump off L (along=10.2)", dict(dash1=True, dash2=True, dj=True, jump_along1=10.2, jump_along2=20.5)),
    ]
    for label, kw in s3c_tests:
        ok, sim = run_s3c(**kw)
        zm = sim.p[2] - 22.0
        xm = 2.0 - abs(sim.p[0])
        print(f"{'PASS' if ok else 'FAIL'} | {label:46s} | pos=({sim.p[0]:+.2f},{sim.p[1]:+.2f},{sim.p[2]:+.2f}) z_m={zm:+.2f}m x_m={xm:+.2f}m")
