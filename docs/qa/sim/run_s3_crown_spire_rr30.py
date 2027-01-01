#!/usr/bin/env python3
"""Re-review 30 crossing sim for Sector 3 Crown Spire kit (3374d76) and Sector 4 C1 gap.
Uses the exact ThirdPersonPlayerController physics from crossing_sim.py (MovementTuning.asset).
"""
import math
from crossing_sim import Sim, Box, OBox, DT, JUMP_V, G_UP, G_DOWN, DJ_V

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


# ---------------- Re-review 30: squad barrier bypass tests ----------------
from rr30_geometry import at, head, local, fwd, right, keys, pos

def s4_to_world_note():
    pass

def trigger_hit(route, w, sim):
    # SquadTrigger is now rotated with the deck (3374d76).
    x, y, z = sim.p
    dx = max(abs(x) - w / 2.0, 0.0)
    dz = max(abs(z - w / 2.0) - 1.0, 0.0)
    return dx * dx + dz * dz <= 0.35 ** 2 and y + 0.9 >= -1.0 and y - 0.9 <= 3.0

def sector3_deck(route, w):
    c = w / 2.0
    floors = [Box("deck", -c, c, -0.5, 0.0, 0.0, w, floor=True)]
    solids = [
        Box("exit", -c, c, 0.0, 6.0, w - 0.2, w + 0.2),
        Box("left", -c - 0.15, -c + 0.15, 0.0, 6.0, 0.0, w),
        Box("right", c - 0.15, c + 0.15, 0.0, 6.0, 0.0, w),
    ]
    # Entry stays open until triggered; add it dynamically.
    start_platforms = {
        "floor": Box("floor_start", -0.1, 0.1, -0.5, 0.0, w - 1.0, w - 0.5, floor=True),
        "pad": Box("pad", -3.0, 3.0, 0.0, 1.0, c + 2.0, c + 6.0, floor=True),
        "barricade": Box("barricade", 4.0, 8.0, 0.0, 2.0, c - 4.5, c - 3.5, floor=True),
    }
    for k in ("pad", "barricade"):
        floors.append(start_platforms[k])

    end = at(route, w)
    eh = head(route + w)
    rel = eh - head(route)
    for j in range(16):
        d = (j + 0.5) * 0.5
        a = math.radians(rel)
        x = math.sin(a) * d
        z = w + math.cos(a) * d
        top = -2.0 * d / 8.0
        floors.append(OBox("exit_ramp", x, top, z, 4.0, 0.52, rel))
    # checkpoint lane following the 8 m ramp
    cp_route = route + w + 8
    rel2 = head(cp_route) - head(route)
    p0 = local(route, at(cp_route, 3.0))
    floors.append(OBox("checkpoint", p0[0], p0[1], p0[2], 4.0, 6.0, rel2))
    return solids, floors

def nearest_exit(sim):
    best = None
    for f in sim.floors:
        if getattr(f, "name", "") in ("exit_ramp", "checkpoint", "exit_lane"):
            if isinstance(f, OBox):
                x, z = f.cx, f.cz
            else:
                x, z = (f.x0 + f.x1) / 2, (f.z0 + f.z1) / 2
            d = math.hypot(x - sim.p[0], z - sim.p[2])
            # prefer points beyond the exit edge
            if best is None or d < best[0]:
                best = (d, x, z)
    return best

def try_jump(solids, floors, start, target, options, hit=None, s4=False):
    solids = list(solids)
    sim = Sim(solids, floors, -12.0, double_jump=True)
    sim.reset((start[0], start[1] + 0.9, start[2]))
    jump_delay, dash_mode, steer = options
    jumped = dj = dashed = False
    triggered = False
    maxfeet = start[1]
    trace_cross = None
    for _ in range(int(3.5 / DT)):
        x, y, z = sim.p
        if steer == "nearest" and sim.t > 0.35:
            b = nearest_exit(sim)
            mv = norm(b[1] - x, b[2] - z) if b and b[0] > 0.15 else None
        else:
            tx, tz = target
            mv = norm(tx - x, tz - z) if math.hypot(tx-x, tz-z) > 0.15 else None
        inp = {"move": mv, "jump_held": True}
        if not jumped and sim.t >= jump_delay:
            inp["jump_pressed"] = True
            jumped = True
        elif jumped and not sim.grounded:
            if not dj and sim.v[1] <= 0.0:
                inp["jump_pressed"] = True
                dj = True
            elif dj and not dashed:
                if dash_mode == "peak" and sim.v[1] <= 0.0:
                    inp["dash_pressed"] = True; dashed = True
                elif dash_mode == "late" and sim.v[1] <= -8.0:
                    inp["dash_pressed"] = True; dashed = True
                elif dash_mode == "very late" and sim.v[1] <= -14.0:
                    inp["dash_pressed"] = True; dashed = True
        sim.step(inp)
        maxfeet = max(maxfeet, sim.feet())
        if hit and not triggered and hit(sim):
            triggered = True
            entry = make_entry
            if entry is not None and entry not in sim.solids:
                sim.solids.append(entry)
        if sim.dead:
            break
        if jumped and sim.grounded and sim.t > jump_delay + 0.05:
            break
    landed = getattr(sim, "land_name", None) if sim.grounded and not sim.dead else None
    return landed, triggered, maxfeet, sim

make_entry = None

def search(label, builder, starts, targets, hit=None, success=("exit_ramp", "checkpoint", "exit_lane"), require_untriggered=False):
    best = None
    count = 0
    wins = 0
    for start in starts:
        for target in targets:
            for delay in (0.0, 0.15, 0.3, 0.45):
                for dash in ("none", "peak", "late", "very late"):
                    for steer in ("target", "nearest"):
                        solids, floors = builder()
                        landed, trig, mf, sim = try_jump(solids, floors, start, target, (delay, dash, steer), hit)
                        count += 1
                        if landed in success and (not require_untriggered or not trig):
                            wins += 1
                            if best is None:
                                best = (start, target, delay, dash, steer, landed, trig, mf, tuple(sim.p), sim.t)
    if best:
        start, target, delay, dash, steer, landed, trig, mf, p, t = best
        print(f"BYPASS | {label}: {wins}/{count} trials escaped | start={tuple(round(v,2) for v in start)} target={tuple(round(v,2) for v in target)} delay={delay:.2f} dash={dash} steer={steer} -> {landed} ({p[0]:.2f},{p[1]:.2f},{p[2]:.2f}) after {t:.2f}s, max feet={mf:.2f}, triggered={trig}")
    else:
        print(f"NO BYPASS | {label}: 0/{count} trials")
    return best

def sector4_deck(w, length):
    c=w/2
    floors=[Box("deck",-c,c,-0.5,0,0,length,floor=True),
            Box("incoming",-2,2,-0.5,0,-12,0,floor=True),
            Box("exit_lane",-2,2,-0.5,0,length,length+12,floor=True)]
    solids=[
        Box("exit",-2,2,0,5.2,length-0.15,length+0.15),
        Box("exit span",-c,c,0,6,length-0.2,length+0.2),
        Box("frame exit L",-2.75,-2,0,6,length-0.5,length+0.5),
        Box("frame exit R",2,2.75,0,6,length-0.5,length+0.5),
        Box("frame entry L",-2.75,-2,0,6,-0.5,0.5),
        Box("frame entry R",2,2.75,0,6,-0.5,0.5),
    ]
    curbs=[
        Box("curb exit L",-c,-2,0,1,length-.25,length),
        Box("curb exit R",2,c,0,1,length-.25,length),
        Box("curb entry L",-c,-2,0,1,0,.25),
        Box("curb entry R",2,c,0,1,0,.25),
        Box("curb side L",-c,-c+.25,0,1,0,length),
        Box("curb side R",c-.25,c,0,1,0,length),
        Box("incoming curb L",-2,-1.76,0,1,-12,0),
        Box("incoming curb R",1.76,2,0,1,-12,0),
        Box("exit curb L",-2,-1.76,0,1,length,length+12),
        Box("exit curb R",1.76,2,0,1,length,length+12),
    ]
    solids += curbs
    for b in curbs:
        floors.append(Box(b.name,b.x0,b.x1,b.y0,b.y1,b.z0,b.z1,floor=True))
    return solids,floors



# Record Crown Spire crossing trajectories and bring them into deck coordinates.
recorded = []
_original_step = Sim.step
def _recording_step(self, inp):
    _original_step(self, inp)
    self.__dict__.setdefault("trace", []).append(tuple(self.p))
Sim.step = _recording_step

def point_hits_box(pt, walls):
    x, y, z = pt
    feet, head_y = y - 0.9, y + 0.9
    for b in walls:
        if head_y <= b.y0 or feet >= b.y1:
            continue
        cx = min(max(x, b.x0), b.x1)
        cz = min(max(z, b.z0), b.z1)
        if (x-cx)**2 + (z-cz)**2 < 0.35**2:
            return b.name
    return None

def wall_distance(pt, w):
    x,y,z=pt
    best=1e9
    c=w/2
    for side in (-1,1):
        dx=max(abs(x-side*c)-0.15,0)
        dz=max(-z,z-w,0)
        best=min(best,math.hypot(dx,dz))
    return best

def _recording_runner(fn, kind):
    def wrapped(*args, **kw):
        result=fn(*args,**kw)
        recorded.append((kind,args,kw,result[-1].__dict__.get("trace",[])))
        return result
    return wrapped

run_straight_gap = _recording_runner(run_straight_gap,"gap")
run_s3c = _recording_runner(run_s3c,"s3c")


_deck_cache = {}
def sector3_deck_cached(route,w):
    key=(route,w)
    if key not in _deck_cache:
        _deck_cache[key]=sector3_deck(route,w)
    return _deck_cache[key]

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

    print("S3 squad barrier bypass search (closed 6 m exit)")
    for n,(route,w) in enumerate([(68,18),(166,20),(264,22)],1):
        c=w/2
        make_entry=Box("entry",-c,c,0,6,-.2,.2)
        builder=lambda route=route,w=w: sector3_deck(route,w)
        hit=lambda sim,route=route,w=w: trigger_hit(route,w,sim)
        rel=math.radians(head(route+w)-head(route))
        ramp=(math.sin(rel)*3,w+math.cos(rel)*3)
        search(f"S3_S{n} from floor at exit",builder,[(0,0,w-1.5),(0,0,w-3)],[(0,w+3),ramp],hit)
        search(f"S3_S{n} from 1 m combat pad",builder,[(0,1,c+3),(0,1,c+5.5)],[(0,w+3),ramp],hit)
        search(f"S3_S{n} from 2 m barricade over side",builder,[(7.5,2,c-4)],[(c+1,c+1),(c+1,w+0.5),ramp],hit)

    print("\nS4 squad barrier bypass search")
    for n,w in enumerate([20,22,22],1):
        length=20 if n==1 else 22
        c=w/2
        make_entry=Box("entry",-c,c,0,6,-.2,.2)
        builder=lambda w=w,length=length:sector4_deck(w,length)
        s4hit=lambda sim,c=c: abs(sim.p[0])<=c+.35 and 0.5-.35<=sim.p[2]<=3.5+.35 and sim.p[1]+.9>=-2 and sim.p[1]-.9<=4
        search(f"S4_S{n} around exit barrier",builder,[(3.5,0,length-2),(5,0,length-1.5)],[(3.5,length+.6),(2,length+2),(0,length+3)],s4hit)
        search(f"S4_S{n} avoid entry trigger from incoming curb",builder,[(1.88,1,-.3),(1.88,1,-2),(0,0,-.5)],[(6,8),(8,12),(5,6)],s4hit,
               success=("deck",),require_untriggered=True)

    print("\nDash into closed S3 exit")
    solids,floors=sector3_deck(68,18)
    sim=Sim(solids,floors,-12)
    sim.reset((0,.9,16))
    for i in range(240):
        sim.step({"move":(0,1),"dash_pressed":i==0 or i==120})
    print(f"dash result: z={sim.p[2]:.2f}, exit near face z=17.80, dead={sim.dead}")

    print("\nLift continuity")
    def smooth(u):
        u=max(0,min(1,u));return u*u*(3-2*u)
    def shuttle(t,amp,hold,travel):
        if t<hold:return 0
        t-=hold
        if t<travel:return amp*2*smooth(t/travel)
        t-=travel
        if t<hold:return amp*2
        t-=hold
        if t<travel:return amp*2*(1-smooth(t/travel))
        return 0
    for name,amp,hold,travel in [("Transfer",6,2,3),("L2",(abs(-24-at(106)[1]))/2,1.5,2),("L3",(abs(-40-at(204)[1]))/2,1.5,2)]:
        period=(hold+travel)*2
        vals=[shuttle((i/60)%period,amp,hold,travel) for i in range(int(period*3*60)+1)]
        dmax=max(abs(b-a) for a,b in zip(vals,vals[1:]))
        end=shuttle(period-1e-6,amp,hold,travel)
        print(f"{name}: period={period:.1f}s range={min(vals):.2f}..{max(vals):.2f}m max 60Hz step={dmax:.3f}m end-of-cycle={end:.6f}")

    print("\nRe-review 30 additional checks")
    route_text=open("docs/qa/unity-rereview30/Assets/_Game/Scripts/Greybox/Sector3ApproachBootstrap.cs").read()
    switch=route_text.split("static float FallPlane",1)[1].split("void BuildRoute",1)[0]
    planes={}
    pending=[]
    import re
    for line in switch.splitlines():
        m=re.search(r'case "([^"]+)"',line)
        if m: pending.append(m.group(1))
        m=re.search(r'return (-?[\d.]+)f',line)
        if m:
            if "default:" in line:
                planes["default"]=float(m.group(1))
            for name in pending: planes[name]=float(m.group(1))
            pending=[]
        elif "default:" in line:
            pending.append("default")
    segments=[
        ("S3_Start",0,97),("C1",94,197),("C2",194,297),
        ("C3",294,297),("S3_CP1",294,297),("S3_GATE",294,297)]
    # Use conservative full segments; later checkpoints are on the -48 tip.
    for name,lo,hi in segments:
        floors=[]
        if name in ("C3","S3_CP1","S3_GATE"):
            lo_floor=-48.0
        else:
            for k,v in zip(keys,pos):
                if lo<=k<=hi:
                    floors.append(v[1])
            if name=="S3_Start": floors += [-16.0,-16.0]
            if name=="C1": floors += [-32.0]
            if name=="C2": floors += [-48.0]
            lo_floor=min(floors)
        plane=planes.get(name,planes["default"])
        print(f"{'PASS' if plane < lo_floor+.9 else 'FAIL'} | fall plane {name}: {plane:.1f}; lowest floor {lo_floor:.1f}; player center {lo_floor+.9:.1f}; clearance {lo_floor+.9-plane:.1f} m")

    print("\nRotated S3 trigger coverage")
    for n,(route,w) in enumerate([(68,18),(166,20),(264,22)],1):
        c=w/2
        missed=[]
        air_avoided=0
        lines=0
        x=-c+.35
        while x<=c-.35+1e-6:
            lines+=1
            class P: pass
            hit=False
            air=False
            for j in range(0,w*10+1):
                q=P();q.p=[x,.9,j/10]
                hit |= trigger_hit(route,w,q)
                q.p=[x,3.8+.9,j/10]
                air |= trigger_hit(route,w,q)
            if not hit: missed.append(round(x,2))
            if not air: air_avoided+=1
            x+=.25
        print(f"{'PASS' if not missed else 'FAIL'} | S3_S{n}: {lines-len(missed)}/{lines} ground lines across the deck hit trigger; at double-jump apex {air_avoided}/{lines} lines avoid it (exit remains closed)")

    print("\nSide-seal interference with intended S3 paths")
    for n,(route,w) in enumerate([(68,18),(166,20),(264,22)],1):
        c=w/2
        solids,_=sector3_deck(route,w)
        side=[b for b in solids if b.name in ("left","right")]
        hits=0
        # Walk from incoming centre through the deck; cleared exit is omitted.
        for x in [i*.25 for i in range(-8,9)]:
            for j in range(-12,w*4+1):
                if point_hits_box((x,.9,j/4),side): hits+=1
        angles=[]
        end=at(route,w)
        rel=math.radians(head(route+w)-head(route))
        for x in [-1.65,0,1.65]:
            for j in range(33):
                d=j/4
                xx=math.sin(rel)*d+math.cos(rel)*x
                zz=w+math.cos(rel)*d-math.sin(rel)*x
                if point_hits_box((xx,-2*d/8+.9,zz),side):hits+=1
        print(f"{'PASS' if hits==0 else 'FAIL'} | S3_S{n}: entry, deck and exit walking samples intersecting side seals: {hits}")

    for kind,args,kw,trace in recorded:
        if kind=="gap":
            # Landing platform routes in the existing crossing scenarios.
            if kw.get("gap_len")==4:
                mappings=[("route 46",46,4)]
            elif kw.get("gap_len")==8 and kw.get("land_len")==6:
                mappings=[("route 62",62,6),("route 160",160,6)]
            else:
                mappings=[]
            for label,route,length in mappings:
                target_route={46:None,62:68,160:166}[route]
                # Continue counting all decks; transform each point through world space.
                best=(1e9,None)
                hits=0
                for x,y,z in trace:
                    along=length+(z-kw["gap_len"])
                    world=at(route,along,y=at(route)[1]+y,lat=x)
                    for deck,w in [(68,18),(166,20),(264,22)]:
                        q=local(deck,world)
                        solids,_=sector3_deck_cached(deck,w)
                        if point_hits_box((q[0],q[1],q[2]),[b for b in solids if b.name in ("left","right")]):hits+=1
                        d=wall_distance((q[0],q[1],q[2]),w)
                        vy=max(0,-(q[1]+1.8),q[1]-.9-6)
                        d=math.hypot(d,vy)
                        if d<best[0]:best=(d,deck)
                print(f"{'PASS' if hits==0 else 'FAIL'} | {kw['gap_len']:.0f} m gap toward {label}: side-seal hits={hits}, minimum 3D separation={best[0]:.2f} m (deck route {best[1]})")
        else:
            h=138.4
            start=at(238)
            best=(1e9,None);hits=0
            for x,y,z in trace:
                f=fwd(h);rr=right(h)
                world=(start[0]+rr[0]*x+f[0]*z,-42+y-.9+.9,start[2]+rr[2]*x+f[2]*z)
                for deck,w in [(68,18),(166,20),(264,22)]:
                    q=local(deck,world)
                    solids,_=sector3_deck_cached(deck,w)
                    if point_hits_box((q[0],q[1],q[2]),[b for b in solids if b.name in ("left","right")]):hits+=1
                    d=wall_distance((q[0],q[1],q[2]),w)
                    vy=max(0,-(q[1]+.9),q[1]-.9-6)
                    d=math.hypot(d,vy)
                    if d<best[0]:best=(d,deck)
            print(f"{'PASS' if hits==0 else 'FAIL'} | S3-C wall-run {kw}: side-seal hits={hits}, minimum 3D separation={best[0]:.2f} m (deck route {best[1]})")

    print("\nAdditional edge and raised-platform bypass attempts")
    for n,(route,w) in enumerate([(68,18),(166,20),(264,22)],1):
        c=w/2
        make_entry=Box("entry",-c,c,0,6,-.2,.2)
        builder=lambda route=route,w=w:sector3_deck(route,w)
        hit=lambda sim,route=route,w=w:trigger_hit(route,w,sim)
        search(f"S3_S{n} from 2 m barricade toward exit",builder,[(6,2,c-4.0),(5,2,c-4.0)],[(0,w+3),(6,w+3)],hit)
        search(f"S3_S{n} around exit corners",builder,[(c-.5,0,w-.5),(-c+.5,0,w-.5)],[(c+1.5,w+2),(-c-1.5,w+2),(0,w+4)],hit)

    for n,w in enumerate([20,22,22],1):
        length=20 if n==1 else 22
        c=w/2
        make_entry=Box("entry",-c,c,0,6,-.2,.2)
        builder=lambda w=w,length=length:sector4_deck(w,length)
        s4hit=lambda sim,c=c: abs(sim.p[0])<=c+.35 and .5-.35<=sim.p[2]<=3.5+.35 and sim.p[1]+.9>=-2 and sim.p[1]-.9<=4
        search(f"S4_S{n} from 1 m curbs and deck edges",builder,
               [(3.5,1,length-.12),(c-.12,1,length-.12),(-c+.12,1,length-.12),(c-.5,0,length-1.5)],
               [(0,length+3),(3.5,length+1),(c+1.5,length+2),(-c-1.5,length+2)],s4hit)
