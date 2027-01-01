#!/usr/bin/env python3
import math, re
from pathlib import Path
root=Path("(local)")

def posture(s):
 t=(root/f"Sector{s}.asset").read_text()
 m=re.search(r"posturePerPhase:\n((?:\s+- .*\n)+)".encode().decode(),t)
 return m

for s in [1,2,3,4]:
 lines=(root/f"Sector{s}.asset").read_text().splitlines()
 vals={}
 ps=[]
 grab=False
 for l in lines:
  if grab:
   if l.strip().startswith("- "):
    ps.append(float(l.strip()[2:])); continue
   grab=False
  if "posturePerPhase:" in l:
   grab=True
  elif ":" in l:
   k,v=l.strip().split(":",1)
   if v.strip(): vals[k]=v.strip()
 segs=int(vals["healthSegments"])
 hp=float(vals.get("mvpHpPerSegment",0) or 0) or float(vals["hpPerSegment"])
 print(f"Sector {s}: {segs} x {hp:g} HP; posture {ps}")
 for level,d,p,cd in [(4,20,22,4),(8,28,30,3)]:
  for mult in [1.0,1.2,1.4]:
   q=p*mult; dd=d*mult
   ph=[math.ceil(x/q) for x in ps]
   hh=math.ceil(hp/dd)
   print(f"  player level {level}, scale {mult:.1f}: {dd:g} HP / {q:g} posture per hit; hits to break {ph}; hits to empty HP segment {hh}")
