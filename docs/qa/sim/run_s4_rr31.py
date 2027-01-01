#!/usr/bin/env python3
"""Re-review 31: Sector 4 side walls at 4816ddd, reusing the rr30 movement sim."""
import re, math, contextlib, io, runpy, itertools
from multiprocessing import Pool
import run_s3_crown_spire_rr30 as r
from crossing_sim import Sim, Box, DT

SRC = open("docs/qa/unity-rereview31/Assets/_Game/Scripts/Greybox/Sector4LanternWardBootstrap.cs").read()
body = SRC.split("void PlaceSquadSideWalls(string")[1].split("GameObject Place(string")[0]
def num(pattern, text):
    return float(re.search(pattern, text).group(1))

extra = num(r"float length = exitZ - entryZ \+ ([0-9.]+)f;", body)
offset = num(r"float half = width \* 0.5f \+ ([0-9.]+)f;", body)
center_y = num(r"floorY \+ ([0-9.]+)f", body)
dims = re.search(r"new Vector3\(([0-9.]+)f, ([0-9.]+)f, length\)", body)
thick, height = float(dims.group(1)), float(dims.group(2))
DECKS = []
for m in re.finditer(r'PlaceSquadSideWalls\("(S4_S\d)", ([^;]+)\);', SRC):
    vals = [float(v.strip().rstrip("f")) for v in m.group(2).split(",")]
    DECKS.append((m.group(1), vals[0], vals[1], vals[2], vals[3], int(vals[4])))

original = r.sector4_deck

def walled(w, length, state="closed", n=None):
    solids, floors = original(w, length)
    c = w / 2
    if n == 1:
        floors.append(Box("cache", 11, 15, .5, 1, 24, 28, floor=True))
    if state != "cleared":
        for side in (-1, 1):
            a, b = sorted((side*c + side*(offset-thick/2), side*c + side*(offset+thick/2)))
            wall = Box("side left" if side < 0 else "side right", a, b,
                       center_y-height/2, center_y+height/2, -extra/2, length+extra/2)
            solids.append(wall)
            floors.append(Box(wall.name, a, b, wall.y0, wall.y1, wall.z0, wall.z1, floor=True))
    if state == "closed":
        solids.append(Box("entry span", -c, c, 0, 6, -.2, .2))
    if state == "cleared":
        solids = [b for b in solids if b.name not in ("exit", "exit span")]
    return solids, floors

def overlap_start(solids, start):
    feet = start[1]
    # Ignore curbs directly supporting the player.
    relevant = [b for b in solids if not ("curb" in b.name and b.y1 <= feet + .01)]
    return r.point_hits_box((start[0], feet+.9+.01, start[2]), relevant)

def waypoint_jump(solids, floors, start, waypoints, delay, dash, home):
    sim = Sim(list(solids), floors, -12, double_jump=True)
    sim.reset((start[0], start[1]+.9, start[2]))
    jumped = dj = dashed = False
    idx = 0
    maxfeet = start[1]
    for _ in range(int(3.5/DT)):
        x, y, z = sim.p
        pts = list(waypoints) + [home]
        while idx < len(pts)-1 and (math.hypot(pts[idx][0]-x, pts[idx][1]-z) < .7 or sim.t > .45*(idx+1)):
            idx += 1
        tx, tz = pts[idx]
        mv = r.norm(tx-x, tz-z) if math.hypot(tx-x, tz-z) > .15 else None
        inp = {"move": mv, "jump_held": True}
        if not jumped and sim.t >= delay:
            inp["jump_pressed"] = True
            jumped = True
        elif jumped and not sim.grounded:
            if not dj and sim.v[1] <= 0:
                inp["jump_pressed"] = True
                dj = True
            elif dj and not dashed:
                if (dash == "peak" and sim.v[1] <= 0) or (dash == "late" and sim.v[1] <= -8):
                    inp["dash_pressed"] = True
                    dashed = True
        sim.step(inp)
        maxfeet = max(maxfeet, sim.feet())
        if sim.dead or (jumped and sim.grounded and sim.t > delay+.05):
            break
    landed = getattr(sim, "land_name", None) if sim.grounded and not sim.dead else None
    return landed, maxfeet, sim

def jobs_for(n, z0, z1, w):
    L = z1-z0
    c = w/2
    jobs = []
    for side in (-1, 1):
        groups = {
          "exit corners": [(c-.36,1,L-1),(c-.36,1,L-2),(c-.65,0,L-1.5),(c-.76,0,L-1),(3.5,1,L-.65),(0,0,L-1)],
          "middle side": [(c-.36,1,L/2),(c-.65,0,L/2)],
          "entry corners": [(c-.36,1,1),(c-.65,0,1),(c-1.5,0,1.5),(c-.36,1,3)],
          "incoming lane": [(1.88,1,-1.2),(0,0,-.5),(1.88,1,-3)],
        }
        targets = {
          "exit corners": [[(c+1.5,L+2)],[(c+1.5,L+1),(c+1.5,L+3)],[(0,L+3)]],
          "middle side": [[(c+1.5,L/2),(c+1.5,L+1)],[(c+1.5,L+2)]],
          "entry corners": [[(c+1.5,1)],[(c,-1.2),(c+1.5,-1.2),(c+1.5,4)],[(c+2,-1.5),(c+1.5,L+1)]],
          "incoming lane": [[(c+1.5,-1.2),(c+1.5,L+1)],[(0,L+3)],[(c+1.5,1)]],
        }
        for g, starts in groups.items():
          for sx, sy, sz in starts:
            for wp in targets[g]:
              for state in ("pretrigger","closed"):
                jobs.append((n,g,state,(side*sx,sy,sz),[(side*a,b) for a,b in wp]))
        if n == 1 and side == 1:
          jobs.append((n,"exit corners","pretrigger",(c-.76,0,L-1),[(c+1.5,L+1),(13,L+6)]))
    return jobs

def run_job(job):
    n,g,state,start,wp = job
    _,z0,z1,w,_,_ = DECKS[n-1]
    L=z1-z0
    solids,floors=walled(w,L,state,n)
    if overlap_start(solids,start):
        return n,g,state,0,1,[],0
    escapes=[]; count=0; maxfeet=0
    for delay in (0,.2):
      for dash in ("peak","late"):
        home=(min(1.5,max(-1.5,start[0])),L+3)
        landed,mf,sim=waypoint_jump(solids,floors,start,wp,delay,dash,home)
        count+=1
        maxfeet=max(maxfeet,mf)
        if landed in ("exit_lane", "cache", "exit curb L", "exit curb R"):
          escapes.append((state,start,wp,delay,dash,landed,tuple(round(v,2) for v in sim.p)))
    return n,g,state,count,0,escapes,maxfeet

def main():
    print(f"Re-review 31, 4816ddd: side walls thickness {thick:.2f} m, height {height:.2f} m, center offset outside edge {offset:.2f} m, extra length {extra:.2f} m")
    print(f"Curb double jump: {1+3.80:.2f} m; margin below wall top: {height-4.80:.2f} m")
    for i,(name,z0,z1,w,y,lock) in enumerate(DECKS,1):
        c=w/2
        print(f"{name}: exit lock {lock}; walls x=±{c:.2f}..±{c+offset+thick/2:.2f}, y={y+center_y-height/2:.2f}..{y+center_y+height/2:.2f}, z={z0-extra/2:.2f}..{z1+extra/2:.2f}")
        print(f"  locks span x={-c:.2f}..{c:.2f}; wall extends {extra/2-.2:.2f} m beyond outer faces of both locks")

    print("\nBoundary continuity with closed entry and exit")
    for name,z0,z1,w,y,lock in DECKS:
        c=w/2; L=z1-z0
        solids,_=walled(w,L,"closed")
        walls=[b for b in solids if b.name.startswith("side ")]
        for wn in walls:
          for lockname in ("entry span","exit span"):
            lb=next(b for b in solids if b.name==lockname)
            dx=max(lb.x0,wn.x0)-min(lb.x1,wn.x1)
            dz=max(lb.z0,wn.z0)-min(lb.z1,wn.z1)
            dy=max(lb.y0,wn.y0)-min(lb.y1,wn.y1)
            ok=dx<=1e-6 and dz<=1e-6 and dy<=1e-6
            print(f"{'PASS' if ok else 'FAIL'} | {name} {wn.name} / {lockname}: x separation {max(dx,0):.2f} m, z overlap {-min(dz,0):.2f} m, vertical overlap {-min(dy,0):.2f} m")

    print("\nOriginal rr30 edge search")
    with contextlib.redirect_stdout(io.StringIO()):
        edge=runpy.run_path("docs/qa/sim/rr30_check_edge.py")
    for label,builder in [("rr30 baseline",original),("rr31 side walls",walled)]:
        r.sector4_deck=builder
        for i,(name,z0,z1,w,*_) in enumerate(DECKS,1):
            out=edge["check"](w,z1-z0)
            print(f"{label} | {name}: {sum(not o[5] for o in out)} escapes from valid starts; {len(out)} total including overlapping starts")
    r.sector4_deck=walled

    print("\nAdditional jumps around entry, sides and exit")
    jobs=[]
    for i,(name,z0,z1,w,*_) in enumerate(DECKS,1):
        jobs+=jobs_for(i,z0,z1,w)
    summary={}
    with Pool() as pool:
        for n,g,state,count,skipped,esc,mf in pool.imap_unordered(run_job,jobs,chunksize=4):
            s=summary.setdefault((n,g,state),[0,0,0,[],0])
            s[0]+=count;s[1]+=skipped;s[2]+=len(esc);s[3]+=esc;s[4]=max(s[4],mf)
    for key in sorted(summary):
        count,skipped,ne,esc,mf=summary[key]
        print(f"{'BYPASS' if ne else 'NO BYPASS'} | S4_S{key[0]} {key[1]} ({key[2]}): {ne}/{count} reached exit lane or cache; skipped overlapping starts={skipped}; max feet={mf:.2f}",esc[:2] if esc else "")

    print("\nIntended routes")
    allwalls=[]
    for name,z0,z1,w,y,lock in DECKS:
        solids,_=walled(w,z1-z0,"pretrigger")
        walls=[b for b in solids if b.name.startswith("side ")]
        for b in walls:
            allwalls.append((name,Box(b.name,b.x0,b.x1,b.y0+y,b.y1+y,b.z0+z0,b.z1+z0)))
        for state in ("pretrigger","cleared"):
            ss,_=walled(w,z1-z0,state)
            hits=0;samples=0
            # Walk in through the central lane, spread across the deck, and walk back.
            paths=[]
            for x in (-1.6,-.8,0,.8,1.6):
                paths.append([(x,z/4) for z in range(-48,9)])
            for k in range(-int((w/2-.4)*4),int((w/2-.4)*4)+1):
                x=k/4
                end=z1-z0+4 if state=="cleared" and abs(x)<=1.6 else z1-z0-1
                paths.append([(x,1), (x,end)])
            for path in paths:
                pts=path
                if len(path)==2:
                    a,b=path; steps=max(1,int(abs(b[1]-a[1])*4))
                    pts=[(a[0],a[1]+(b[1]-a[1])*j/steps) for j in range(steps+1)]
                for x,z in pts:
                    samples+=1
                    if r.point_hits_box((x,.9,z),[b for b in ss if b.name.startswith("side ")]):
                        hits+=1
            print(f"{'PASS' if hits==0 else 'FAIL'} | {name} {state}: {hits}/{samples} entry, deck and backtracking samples hit side walls")

    routes={
      "cache S4-O1":[(2+(11-2)*j/100,-48+j/100,46) for j in range(101)] + [(13,-47,z) for z in (44,46,48)],
      "S4 C1 crossing":[(0,-48-2*j/100,52+8*j/100) for j in range(101)],
      "S4 C1 return":[(0,-50+2*j/100,60-8*j/100) for j in range(101)],
      "S4 central route":[(0,-48 if z<60 else -50,z/2) for z in range(0,445)],
      "shaft":[(0,y,222) for y in range(-80,-48)],
    }
    for label,pts in routes.items():
        hits=0;best=(1e9,"")
        for x,y,z in pts:
          for name,b in allwalls:
            if r.point_hits_box((x,y+.9,z),[b]):hits+=1
            d=math.hypot(max(b.x0-x,0,x-b.x1),max(b.z0-z,0,z-b.z1))
            if d<best[0]:best=(d,name)
        print(f"{'PASS' if not hits else 'FAIL'} | {label}: {hits} side-wall hits; minimum horizontal distance {best[0]:.2f} m ({best[1]})")

    cache_runs=[]
    ok=0; attempts=0
    for y0,startz in [(1,46),(1,45),(0,46),(0,45)]:
      for dash in ("none","peak","late"):
        solids,floors=walled(20,20,"cleared",1)
        # Start from the exit lane after S4_S1, local z = world z - 20.
        sx=1.88 if y0 else 1.5
        sim=Sim(solids,floors,-12,True)
        sim.reset((sx,.9+y0,startz-20))
        dj=dashed=False
        hits=0
        for k in range(int(3/DT)):
          x,y,z=sim.p
          tx,tz=13,26
          mv=r.norm(tx-x,tz-z) if math.hypot(tx-x,tz-z)>.2 else None
          inp={"move":mv,"jump_held":True}
          if k==0:inp["jump_pressed"]=True
          elif not sim.grounded:
            if not dj and sim.v[1]<=0:
              inp["jump_pressed"]=True;dj=True
            elif dj and not dashed and dash!="none":
              if (dash=="peak" and sim.v[1]<=0) or (dash=="late" and sim.v[1]<=-8):
                inp["dash_pressed"]=True;dashed=True
          sim.step(inp)
          if r.point_hits_box(tuple(sim.p),[b for b in solids if b.name.startswith("side ")]):hits+=1
          if sim.dead or (k>5 and sim.grounded):break
        attempts+=1
        if sim.grounded and getattr(sim,"land_name",None)=="cache":
          ok+=1
    print(f"{'PASS' if ok else 'FAIL'} | jump from S4-C1 lane to cache after clearing S4_S1: {ok}/{attempts} landed on cache")

    print("\nS4 C1 unchanged crossing")
    ok,z,fe,sim=r.run_straight_gap(8,2,land_len=8,land_w=4,double_jump=True,dash=False)
    print(f"{'PASS' if ok else 'FAIL'} | S4 C1 8 m gap, double jump without dash: landing {z:.2f} m")

if __name__=="__main__":
    main()
