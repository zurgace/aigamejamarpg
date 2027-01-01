#!/usr/bin/env python3
"""Sector 3 inverted Crown Spire descent and Titan arena blockout.
Unity URP: +X right, +Y up, +Z forward. 1 Unity unit = 1 m."""
from pathlib import Path
import math, json, subprocess
from PIL import Image, ImageDraw, ImageFont

OUT=Path(__file__).resolve().parent
REPO=Path(__file__).resolve().parents[5]
REV="4f55c04"

def source(path):
    return subprocess.check_output(["git","-C",str(REPO),"show",f"{REV}:{path}"],text=True)

GDD=source("docs/GDD.md")
ASTRA=source("docs/design/boss-sector3-astra.md")
SPEC=source("docs/design/sector1-greybox-spec.md")
for doc,phrases in [
 (GDD,["v0.5.6","three tiers spiral around the hanging spire","for **48 m** in total","8 m in 2.0 s",
       "one teaching ring on **tier 1**","**48 m** flat circular floor","**52 m**","**8 m × 8 m** controlled drop shaft"]),
 (ASTRA,["(0, 0, −18)","(0, 0, 12)","F9 vestibule","1.5 m"]),
 (SPEC,["| K1 Printer room | 622–638 | 14 × 16 | -26 |","| K2 Approach corridor to boss gate | 638–648 | 6 × 10 | -26 |"]),
]:
 for ph in phrases:
  assert ph in doc,(ph)


BG="#202226"; PANEL="#292C31"
GRID="#30343A"; G10="#3D4148"
WHITE="#F1F1ED"; MUTED="#C8CACD"; DARK="#232429"
STEEL="#C8CBD0"; STEEL2="#7C8086"; UNDER="#AAA49D"
CYAN="#3CDFE7"; CYAN2="#62F9FA"; CYAN_D="#103F46"
PURPLE="#8E5BD8"; PURPLE_L="#C8ACF5"
GREEN="#35A853"; GREEN_L="#91DCA5"
GOLD="#F2C94C"; TRIM="#C9A45C"
RED="#E0402F"
WARM="#FBD6BD"; BLUE="#2878D0"
MID="#1B2A4A"; MIDF="#1C273A"
SQUAD="#7C8086"; RAMP="#D5AA96"
WALL="#30343B"
FD="/usr/share/fonts/truetype/dejavu/"
fonts={}
def F(n=32,b=False):
    key=(n,b)
    if key not in fonts:
        name="DejaVuSansCondensed-Bold.ttf" if b else "DejaVuSansCondensed.ttf"
        fonts[key]=ImageFont.truetype(FD+name,n)
    return fonts[key]

def rgb(h):
    h=h.lstrip("#")
    return tuple(int(h[i:i+2],16) for i in (0,2,4))

def fmt(v):
    if abs(v)<0.0005: v=0
    s=f"{v:.2f}".rstrip("0").rstrip(".")
    return s.replace("-","−")

def polar(r,a):
    t=math.radians(a)
    return (r*math.sin(t),r*math.cos(t))

def dist(a,b):
    return math.hypot(a[0]-b[0],a[1]-b[1])

RED="#E0402F"
MID="#1B2A4A"; MIDF="#1C273A"
SQUAD="#7C8086"; RAMP="#D5AA96"

# Route data. Distances are horizontal centreline metres.
# All element lengths and elevations other than tier boundaries are PROPOSED.
ROUTE_R=24.0
elements=[]
s=0.0
y=0.0

def add(tier,kind,name,length,width,drop=0,code=""):
 global s,y
 e=dict(tier=tier,kind=kind,name=name,s0=s,s1=s+length,length=length,width=width,
        y0=y,y1=y+drop,code=code or f"{tier}.{sum(1 for q in elements if q['tier']==tier)+1}")
 elements.append(e)
 s+=length;y+=drop
 return e

for t in range(1,4):
 start=8 if t==1 else (4 if t==3 else 6)
 add(t,"flat","Start" if t==1 else "Lane",start,4)
 add(t,"lift",f"L{t}",4,4,-8)
 add(t,"flat","Landing",6,4)
 if t in (1,3):
  add(t,"ring",f"R{1 if t==1 else 2}",12,12)
  add(t,"flat","Merge",4,4)
 else:
  add(t,"flat","Lane",14 if t==3 else 16,4)
 add(t,"ramp","Ramp",8,4,-2)
 add(t,"gap","4 m",4,4,-2)
 add(t,"flat","Landing",8,4)
 add(t,"gap","8 m",8,4,-2)
 add(t,"flat","Landing",6,4)
 sq={1:18,2:20,3:22}[t]
 add(t,"squad",f"S{t}",sq,sq)
 add(t,"ramp","Ramp",8,4,-2)
 add(t,"checkpoint",f"C{t}",6,4)
 assert abs(y-(-16*t))<1e-9,(t,y)

DESCENT_END=s
add(4,"squad","S4",20,20,code="S4")
add(4,"flat","Link",4,4,code="Link")
add(4,"printer","K1",16,14,code="K1")
add(4,"corridor","K2",10,6,code="K2")
add(4,"arena","Titan arena",48,48,code="Arena")
add(4,"flat","Exit bridge",8,4,code="Bridge")
add(4,"printer","Post-boss K1",16,14,code="Post")
add(4,"flat","Link",4,4,code="Link2")
add(4,"shaft","Drop shaft",8,8,code="Shaft")
TOTAL=s

def find(tier,kind=None,name=None):
 return next(e for e in elements if e["tier"]==tier and (kind is None or e["kind"]==kind) and (name is None or e["name"]==name))

K1=find(4,name="K1"); K2=find(4,name="K2"); ARENA=find(4,kind="arena")
POST=find(4,name="Post-boss K1"); SHAFT=find(4,kind="shaft")
assert sum(e["y0"]-e["y1"] for e in elements)==48
for a,b in zip(elements,elements[1:]):
 assert a["s1"]==b["s0"] and a["y1"]==b["y0"]
assert len([e for e in elements if e["kind"]=="ring"])==2

def reach(delta_y):
 return 8.0*(0.38+math.sqrt(2.0*(2.2-delta_y)/45.0))

# Spiral made of straight modular pieces whose endpoints lie on a circle (PROPOSED).
# Each centreline chord is exactly the element's length, and each piece is rectangular.
END_ANGLE=math.pi/2
CHAIN=[]
_a=END_ANGLE
for _e in reversed([e for e in elements if e["tier"]<=3]):
 _delta=2*math.asin(_e["length"]/(2*ROUTE_R))
 CHAIN.append(dict(e=_e,end=_a,start=_a+_delta))
 _a+=_delta
CHAIN.reverse()

# Rotate so the final straight piece travels +Z, and translate its end to (ROUTE_R, 0).
_last=CHAIN[-1]
_mid=(_last["start"]+_last["end"])/2
ROT=END_ANGLE-_mid

def _world(a):
 a+=ROT
 return (ROUTE_R*math.sin(a),ROUTE_R*math.cos(a))

_end=_world(END_ANGLE)
SHIFT=(0.0,0.0)

for _c in CHAIN:
 a0,a1=_c["start"],_c["end"]
 p0,p1=_world(a0),_world(a1)
 _c["p0"]=(p0[0]+SHIFT[0],p0[1]+SHIFT[1])
 _c["f"]=((p1[0]-p0[0])/_c["e"]["length"],(p1[1]-p0[1])/_c["e"]["length"])

def axis():
 return SHIFT

def angle(d):
 # Direction from the spiral centre to the polyline, following the original circle.
 return END_ANGLE+ROT+(DESCENT_END-d)/ROUTE_R

def chain_at(d):
 for c in CHAIN:
  if d < c["e"]["s1"]:return c
 return CHAIN[-1]

def ep(e,d,offset=0):
 """Point in one element's own straight local frame, including its end."""
 if e["tier"]<=3:
  c=CHAIN[elements.index(e)]
  fx,fz=c["f"];u=d-e["s0"]
  return (c["p0"][0]+u*fx+offset*fz,c["p0"][1]+u*fz-offset*fx)
 if e is elements[-1] or (e["s0"]>=ARENA["s1"]):
  d=max(d,ARENA["s1"]+1e-6)
 return position(d,offset)

def position(d,offset=0):
 """offset > 0 is to the player's right."""
 if d < 0:
  # Crown Anchor approach: radial, from the central spire outward to the spiral start.
  a=CHAIN[0]["start"]+ROT
  p=CHAIN[0]["p0"]
  fx,fz=math.sin(a),math.cos(a)
  return (p[0]+d*fx+offset*fz,p[1]+d*fz-offset*fx)
 if d <= DESCENT_END:
  c=chain_at(d)
  fx,fz=c["f"];u=d-c["e"]["s0"]
  return (c["p0"][0]+u*fx+offset*fz,c["p0"][1]+u*fz-offset*fx)
 end=ep(_last["e"],DESCENT_END)
 if d <= ARENA["s1"]:
  return (end[0]+offset,end[1]+d-DESCENT_END)
 # Exit arena at local +X (90 degrees), travelling +X.
 az=end[1]+ARENA["s0"]+24-DESCENT_END
 return (end[0]+24+(d-ARENA["s1"]),az-offset)

AC=position(ARENA["s0"]+24)
def alocal(x,z):
 return (AC[0]+x,AC[1]+z)

def arena_local(p):
 return (p[0]-AC[0],p[1]-AC[1])

assert abs(dist(position(ARENA["s0"]),position(ARENA["s1"]))-48)<1e-8
assert math.hypot(*position(0))>0

# Verify the final arena does not overlap the spiral or central spire.
for e in elements:
 if e["tier"]<=3:
  for j in range(int(e["length"])+1):
   for off in [-e["width"]/2,e["width"]/2]:
    p=position(e["s0"]+j,off)
    assert dist(p,AC)>24,(e,p)
   inner=ROUTE_R-e["width"]/2
   core={1:9,2:7,3:5}[e["tier"]]
   assert inner>core,(e,inner,core)

for e in elements:
 if e["kind"]=="gap":
  rr=reach(e["y1"]-e["y0"])+(5 if e["length"]>6 else 0)
  assert rr>e["length"]

# ---------------- drawing ----------------
W,H=6400,5680
im=Image.new("RGB",(W,H),BG)
d=ImageDraw.Draw(im)

def text(x,y,s,n=30,c=WHITE,b=False,anchor="la"):
 d.multiline_text((x,y),s,font=F(n,b),fill=c,anchor=anchor,spacing=6,
                  align="center" if anchor[0]=="m" else ("right" if anchor[0]=="r" else "left"))

def label(x,y,s,n=26,c=WHITE,b=False,bg=BG,anchor="mm"):
 bb=d.multiline_textbbox((x,y),s,font=F(n,b),anchor=anchor,spacing=6,
                         align="center" if anchor[0]=="m" else ("right" if anchor[0]=="r" else "left"))
 if bg:
  d.rounded_rectangle((bb[0]-6,bb[1]-4,bb[2]+6,bb[3]+4),radius=5,fill=bg)
 d.multiline_text((x,y),s,font=F(n,b),fill=c,anchor=anchor,spacing=6,
                  align="center" if anchor[0]=="m" else ("right" if anchor[0]=="r" else "left"))

def dashed(pts,c,w=3,dash=18,gap=12):
 for a,b in zip(pts,pts[1:]):
  L=math.dist(a,b)
  if L==0:continue
  t=0
  while t<L:
   u=min(L,t+dash)
   d.line((a[0]+(b[0]-a[0])*t/L,a[1]+(b[1]-a[1])*t/L,
           a[0]+(b[0]-a[0])*u/L,a[1]+(b[1]-a[1])*u/L),fill=c,width=w)
   t+=dash+gap

def arrow(a,b,c=CYAN,w=5,head=16):
 d.line((a,b),fill=c,width=w)
 ang=math.atan2(b[1]-a[1],b[0]-a[0])
 d.polygon([b,(b[0]-head*math.cos(ang-.5),b[1]-head*math.sin(ang-.5)),
            (b[0]-head*math.cos(ang+.5),b[1]-head*math.sin(ang+.5))],fill=c)

def wrap(s,width,n=29,b=False):
 out=[]
 for para in s.split("\n"):
  cur=""
  for word in para.split():
   nxt=(cur+" "+word).strip()
   if d.textlength(nxt,font=F(n,b))<=width or not cur:cur=nxt
   else:out.append(cur);cur=word
  out.append(cur)
 return out

def para(x,y,s,width,n=29,c=MUTED,b=False):
 for l in wrap(s,width,n,b):
  text(x,y,l,n,c,b);y+=n+9
 return y+12

COL=dict(flat=STEEL,lift=BLUE,ring=STEEL,ramp=RAMP,squad=STEEL2,
         checkpoint=STEEL,printer=MID,corridor=MID,arena="#3A3E47",shaft=DARK)

def panel(box,title,sub=""):
 d.rectangle(box,fill=BG,outline=G10,width=3)
 text(box[0]+25,box[1]+18,title,43,WHITE,True)
 if sub:text(box[0]+25,box[1]+74,sub,28,MUTED)

def scalebar(x,y,S,metres,step):
 count=int(metres/step)
 for i in range(count):
  d.rectangle((x+i*step*S,y,x+(i+1)*step*S,y+18),fill=WHITE if i%2==0 else STEEL2,outline=WHITE)
  text(x+i*step*S,y+25,fmt(i*step),23,MUTED,anchor="ma")
 text(x+metres*S,y+25,f"{fmt(metres)} m",23,MUTED,anchor="ma")

class Map:
 # True top-down view: +X right, +Z up on screen.
 def __init__(self,box,cx,cz,S):
  self.box=box;self.S=S
  self.ox=(box[0]+box[2])/2-cx*S
  self.oy=(box[1]+box[3])/2+cz*S
 def p(self,x,z):return (self.ox+x*self.S,self.oy-z*self.S)
 def q(self,p):return self.p(*p)
 def circle(self,c,r,fill=None,outline=WHITE,w=3,dash=False):
  x,y=self.q(c);rr=r*self.S
  if dash:
   n=max(48,int(rr/12))
   if n%2:n+=1
   pts=[(x+rr*math.cos(2*math.pi*i/n),y+rr*math.sin(2*math.pi*i/n)) for i in range(n+1)]
   for i in range(0,n,2):d.line((pts[i],pts[i+1]),fill=outline,width=w)
  else:d.ellipse((x-rr,y-rr,x+rr,y+rr),fill=fill,outline=outline,width=w)
 def poly(self,pts,fill=None,outline=DARK,w=2):
  q=[self.q(p) for p in pts]
  d.polygon(q,fill=fill)
  if outline:d.line(q+[q[0]],fill=outline,width=w,joint="curve")
 def line(self,pts,c=WHITE,w=3,dash=False):
  q=[self.q(p) for p in pts]
  if dash:dashed(q,c,w)
  else:d.line(q,fill=c,width=w,joint="curve")
 def dot(self,p,s="",fill=PURPLE,r=17,c=WHITE,n=21):
  x,y=self.q(p)
  d.ellipse((x-r,y-r,x+r,y+r),fill=fill,outline=DARK,width=3)
  if s:text(x,y,s,n,c,True,anchor="mm")
 def lab(self,p,s,**kw):
  x,y=self.q(p);label(x,y,s,**kw)
 def axes(self,x,y):
  arrow((x,y),(x+110,y),WHITE,4)
  arrow((x,y),(x,y-110),WHITE,4)
  text(x+122,y,"+X",27,WHITE,True,anchor="lm")
  text(x,y-122,"+Z",27,WHITE,True,anchor="ms")
  text(x,y+18,"+Y up",25,MUTED,anchor="ma")
 def grid(self,step=2,major=10):
  l,t,r,b=self.box
  x0=(l-self.ox)/self.S;x1=(r-self.ox)/self.S
  z0=(self.oy-b)/self.S;z1=(self.oy-t)/self.S
  for x in range(math.ceil(x0/step)*step,math.floor(x1)+1,step):
   px=self.p(x,0)[0]
   d.line((px,t,px,b),fill=G10 if x%major==0 else GRID,width=2 if x%major==0 else 1)
  for z in range(math.ceil(z0/step)*step,math.floor(z1)+1,step):
   py=self.p(0,z)[1]
   d.line((l,py,r,py),fill=G10 if z%major==0 else GRID,width=2 if z%major==0 else 1)

def strip(m,e,fill=None,off0=None,off1=None,outline=DARK):
 if off0 is None:off0=-e["width"]/2
 if off1 is None:off1=e["width"]/2
 left=[ep(e,e["s0"],off0),ep(e,e["s1"],off0)]
 right=[ep(e,e["s0"],off1),ep(e,e["s1"],off1)]
 m.poly(left+right[::-1],fill=COL.get(e["kind"],STEEL) if fill is None else fill,outline=outline)

def hull(points):
 pts=sorted(set(points))
 def cross(o,a,b):return (a[0]-o[0])*(b[1]-o[1])-(a[1]-o[1])*(b[0]-o[0])
 lo=[];hi=[]
 for q in pts:
  while len(lo)>=2 and cross(lo[-2],lo[-1],q)<=0:lo.pop()
  lo.append(q)
 for q in reversed(pts):
  while len(hi)>=2 and cross(hi[-2],hi[-1],q)<=0:hi.pop()
  hi.append(q)
 return lo[:-1]+hi[:-1]

def mid(e,off=0):
 return position((e["s0"]+e["s1"])/2,off)

text(55,30,"SECTOR 3 — INVERTED CROWN SPIRE DESCENT AND TITAN ARENA",72,WHITE,True)
text(58,120,"MVP · GDD v0.5.6 and boss-sector3-astra.md · Unity URP: +X right, +Y up, +Z forward · 1 unit = 1 m · P = PROPOSED · No separate Sector 3 greybox spec was found in docs/design/",32,MUTED)

# UNFOLDED PLAN AND SIDE PROFILE
S=13
LEFT=250
DMIN=-26
def X(v):return LEFT+(v-DMIN)*S

panel((40,190,6360,2400),"1  UNFOLDED TOP-DOWN PLAN AND SIDE PROFILE — SAME HORIZONTAL AND VERTICAL SCALE",
      "Route straightened for measurement; the crown approach and the arena's 90° exit turn are also unfolded. GDD fixes: 3 tiers × 16 m = 48 m, rings, arena and named openings. All individual route lengths and intermediate elevations are P.")

TOP=300
# top-down route center
TC=720
def planbox():
 pass

for v in range(-26,435,2):
 px=X(v)
 if v%10==0:
  d.line((px,370,px,1025),fill=G10,width=1)
for o in range(-24,25,2):
 if o%10==0:
  d.line((X(-26),TC+o*S,X(TOTAL),TC+o*S),fill=GRID,width=1)

# tier header bands
for t in range(1,5):
 es=[e for e in elements if e["tier"]==t]
 a,b=es[0]["s0"],es[-1]["s1"]
 d.line((X(a),305,X(b),305),fill=CYAN if t<4 else PURPLE_L,width=6)
 title=(f"TIER {t}: Y = {fmt(-16*(t-1))} → {fmt(-16*t)} m (GDD)   |   {fmt(b-a)} m horizontal (P)" if t<4
        else f"TIP: Y = −48 m   |   MVP squad → printer → Titan arena → exit turn → Bottom")
 text(X(a)+8,320,title,32,WHITE,True)

text(X(-26),320,"CROWN ANCHOR",32,WHITE,True)

# anchor approach
d.rectangle((X(-24),TC-6*S,X(-12),TC+6*S),fill=STEEL2,outline=DARK,width=2)
d.rectangle((X(-21),TC-3*S,X(-15),TC+3*S),fill=BLUE,outline=DARK,width=2)
d.line((X(-12),TC-3*S,X(-12),TC+3*S),fill=WHITE,width=8)
d.rectangle((X(-12),TC-2*S,X(0),TC+2*S),fill=STEEL,outline=DARK,width=2)
label(X(-18),TC+105,"Anchor (P)",25)
label(X(-6),TC+65,"6 × 6 m gate",23)

def short(e):
 k=e["kind"]
 if k=="ramp":return "−2"
 if k=="gap":return fmt(e["length"])
 if k=="lift":return e["name"]
 return e["name"]

for idx,e in enumerate(elements):
 a,b=X(e["s0"]),X(e["s1"])
 w=e["width"]
 k=e["kind"]
 cy=TC
 if k=="arena":
  cx=(a+b)/2
  d.ellipse((a,TC-24*S,b,TC+24*S),fill=COL[k],outline=STEEL,width=4)
  label(cx,TC-55,"TITAN ARENA",32,WHITE,True,bg=None)
  label(cx,TC-12,"48 m diameter (GDD)",27,WHITE,bg=None)
  label(cx,TC+28,"No hazards",25,MUTED,bg=None)
 else:
  if k=="gap":
   dashed([(a,TC),(b,TC)],MUTED,3,10,8)
  else:
   outline=STEEL2 if k in ("printer","corridor") else DARK
   d.rectangle((a,TC-w/2*S,b,TC+w/2*S),fill=COL[k],outline=outline,width=2)
  if k=="ring":
   # Separate bypass on player's right; planar unfolded view: +offset downward.
   d.rectangle((a,TC+6*S,b,TC+10*S),fill=GREEN,outline=DARK,width=2)
   cx=(a+b)/2;r=4*S
   d.ellipse((cx-r,TC-r,cx+r,TC+r),fill=None,outline=RED,width=5)
   for ang in [0,120,240]:
    t=math.radians(ang);px=cx+r*math.cos(t);py=TC+r*math.sin(t)
    d.polygon([(px,py-7),(px-7,py+6),(px+7,py+6)],fill=RED)
   label(cx,TC+8*S,"bypass",18,DARK,True,bg=None)
  if k=="checkpoint":
   cx=(a+b)/2
   d.rectangle((cx-S,TC-S,cx+S,TC+S),fill=PURPLE)
  if k=="squad":
   d.line((a+2*S,TC-w/2*S,a+2*S,TC+w/2*S),fill=CYAN,width=2)
  if k=="printer":
   # printer on player's left (-X), x=-4, local z=8
   px=a+8*S;py=TC-4*S
   d.rectangle((px-2*S,py-2*S,px+2*S,py+2*S),fill=MIDF,outline=PURPLE_L,width=3)
   d.line((a+2*S,TC-7*S,a+2*S,TC+7*S),fill=PURPLE,width=3)
   d.rectangle((a+3*S,TC-S,a+5*S,TC+S),fill=PURPLE)
   pxu=a+8*S;pyu=TC-S
   d.ellipse((pxu-2*S,pyu-2*S,pxu+2*S,pyu+2*S),outline=PURPLE_L,width=2)
  if k=="corridor":
   d.line((b-4*S,TC-3*S,b-4*S,TC+3*S),fill=PURPLE_L,width=2)
   d.rectangle((b-3*S,TC-S,b-1*S,TC+S),fill=PURPLE)
   d.line((b,TC-3*S,b,TC+3*S),fill=PURPLE,width=10)
  if k=="shaft":
   d.rectangle((a,TC-4*S,b,TC+4*S),outline=CYAN,width=4)

 # staggered labels
 cx=(a+b)/2
 if e["tier"]<=3:
  names={"lift":e["name"]+" lift","ring":e["name"]+" ring","squad":e["name"]+f"  {fmt(e['width'])}×{fmt(e['length'])} m","checkpoint":e["name"]}
  if k in names:
   yy=440 if k in ("lift","ring") else 865
   label(cx,yy,names[k],25,WHITE,True)
   edge=TC-max(2,w/2)*S-3 if yy<TC else TC+(10 if k=="ring" else max(2,w/2))*S+3
   d.line((cx,yy+(18 if yy<TC else -18),cx,edge),fill=STEEL2,width=2)

for v in range(0,int(TOTAL)+1,20):
 text(X(v),1050,fmt(v),23,MUTED,anchor="mm")
text(X(-26)+10,1050,"Distance (m)",23,MUTED,anchor="lm")

for e,txt,yy in [
 (find(4,name="S4"),"S4 MVP squad\n20 × 20 m (P)",440),
 (K1,"K1 printer room\n14 × 16 m",465),
 (K2,"K2 6 × 10 m",830),
 (find(4,name="Exit bridge"),"Exit bridge (P)",880),
 (POST,"Post-boss K1\n14 × 16 m",465),
 (SHAFT,"Drop shaft\n8 × 8 m",830),
]:
 txt=txt.replace(chr(92)+"n",chr(10))
 cx=X((e["s0"]+e["s1"])/2)
 label(cx,yy,txt,24,WHITE,True)

# SIDE PROFILE
YMAX=18
def Y(v):return 1135+(YMAX-v)*S

text(70,1090,"SIDE PROFILE — 13 px/m, equal vertical and horizontal scale",36,WHITE,True)
scalebar(5050,1095,S,40,10)

for v in range(-26,435,2):
 if v%10==0:
  d.line((X(v),Y(18),X(v),Y(-64)),fill=GRID,width=1)
for yy in range(-64,19,2):
 d.line((X(-26),Y(yy),X(TOTAL),Y(yy)),fill=G10 if yy%10==0 else GRID,width=2 if yy%10==0 else 1)
 if yy%8==0 or yy in (-64,):
  text(X(-26)-18,Y(yy),fmt(yy),25,MUTED,anchor="rm")

# Hull above crown anchor.
d.rectangle((X(-25),Y(14),X(8),Y(12)),fill=WALL)
d.rectangle((X(-25),Y(2),X(8),Y(0)),fill=WALL)

# Transfer lift.
d.rectangle((X(-21),Y(12),X(-15),Y(0)),fill=PANEL,outline=BLUE,width=3)
d.line((X(-21),Y(12),X(-15),Y(12)),fill=BLUE,width=9)
d.line((X(-21),Y(0),X(-15),Y(0)),fill=BLUE,width=9)
arrow((X(-18),Y(11)),(X(-18),Y(1)),CYAN,5)
d.rectangle((X(-12),Y(0),X(0),Y(0)+7),fill=STEEL)
d.line((X(-12),Y(0),X(-12),Y(6)),fill=WHITE,width=6)
label(X(-8),Y(16),"Transfer lift: 12 m (P)",27,WHITE,True)
label(X(-12),Y(-3),"Crown Anchor\nY = 0",25,WHITE,True)

for yy,tt in [(0,"Y = 0 m"),(-16,"Y = −16 m"),(-32,"Y = −32 m"),(-48,"Y = −48 m")]:
 dashed([(X(0),Y(yy)),(X(DESCENT_END),Y(yy))],CYAN_D,3,26,14)

for idx,e in enumerate(elements):
 a,b=X(e["s0"]),X(e["s1"])
 ya,yb=Y(e["y0"]),Y(e["y1"])
 k=e["kind"]
 cx=(a+b)/2
 if k=="gap":
  # Schematic jump arc; endpoint elevations and horizontal gap are exact.
  pts=[]
  for j in range(21):
   u=j/20
   hh=e["y0"]+(e["y1"]-e["y0"])*u+1.2*math.sin(math.pi*u)
   pts.append((a+(b-a)*u,Y(hh)))
  dashed(pts,CYAN,3,10,7)
  label(cx,min(ya,yb)-88 if e["length"]==4 else min(ya,yb)-58,f"{fmt(e['length'])} m"+(" + dash" if e["length"]==8 else ""),21,CYAN2,True)
  label(cx,max(ya,yb)+30,"−2",20,MUTED)
 elif k=="lift":
  d.rectangle((a,ya,b,yb),fill=PANEL,outline=BLUE,width=3)
  d.line((a,ya,b,ya),fill=BLUE,width=7)
  d.line((a,yb,b,yb),fill=BLUE,width=7)
  arrow((cx,ya+10),(cx,yb-10),CYAN,4,12)
  label(cx,ya-35,f"{e['name']} −8 m",23,WHITE,True)
 else:
  c=COL[k]
  if k in ("printer","corridor","arena"):
   c=STEEL2
  d.polygon([(a,ya),(b,yb),(b,yb+max(4,.5*S)),(a,ya+max(4,.5*S))],fill=c)
  d.line((a,ya,b,yb),fill=c,width=5)
  if k=="ramp":
   label(cx,(ya+yb)/2-30,"−2 m ramp",21,RAMP,True)
  elif k=="ring":
   d.rectangle((cx-4*S,Y(e["y0"]+3),cx+4*S,ya),outline=RED,width=4)
   label(cx,Y(e["y0"]+3)-30,f"{e['name']}: r=4 m",23,RED,True)
  elif k=="squad":
   label(cx,ya-30,e["name"]+(" MVP" if e["name"]=="S4" else ""),25,WHITE,True)
  elif k=="checkpoint":
   d.rectangle((cx-S,ya-S*1.5,cx+S,ya),fill=PURPLE)
   label(cx,ya+32,e["name"],23,PURPLE_L,True)
  elif k=="printer":
   d.rectangle((a,Y(e["y0"]+8),b,ya),outline=STEEL2,width=3)
   d.rectangle((a+6*S,Y(e["y0"]+6),a+10*S,ya),fill=MID,outline=PURPLE_L,width=3)
   label(cx,Y(e["y0"]+8)-28,"K1 (8 m ceiling, P)" if e is K1 else "Post-boss K1",23,WHITE,True)
  elif k=="corridor":
   d.rectangle((a,Y(e["y0"]+6),b,ya),outline=STEEL2,width=3)
   d.rectangle((b-5,Y(e["y0"]+6),b+5,ya),fill=PURPLE)
   d.line((b-2*S-10,ya-8,b-2*S+10,ya-8),fill=PURPLE,width=7)

# Tier dimension brackets beneath each tier.
for t in range(1,4):
 es=[e for e in elements if e["tier"]==t]
 a=X(es[0]["s0"]);b=X(es[-1]["s1"])
 d.line((b,Y(2),b,Y(-50)),fill=G10,width=2)
 bx=a+25
 top=Y(-16*(t-1));bot=Y(-16*t)
 # Place dimension on the right end, where the route is lower? left end is clear below.
 d.line((bx,top,bx,bot),fill=CYAN,width=3)
 d.line((bx-12,top,bx+12,top),fill=CYAN,width=3)
 d.line((bx-12,bot,bx+12,bot),fill=CYAN,width=3)
 label(bx+18,(top+bot)/2,f"Tier {t}\n−16 m",25,CYAN2,True,anchor="lm")

# Arena headroom and Titan heights.
ax0,ax1=X(ARENA["s0"]),X(ARENA["s1"])
ac=(ax0+ax1)/2
floor=-48
dashed([(ax0,Y(floor)),(ax0,Y(floor+30)),(ax1,Y(floor+30)),(ax1,Y(floor))],PURPLE_L,3)
label(ac,Y(floor+30)-28,"Open above: at least 30 m (GDD)",27,PURPLE_L,True)

def titan(cx,h,diam,name,col):
 # Stylized scale marker; height is exact.
 top=Y(floor+h);base=Y(floor)
 width=diam*S
 head=max(8,min(width*.32,h*S*.12))
 d.ellipse((cx-head,top,cx+head,top+2*head),fill=col,outline=WHITE,width=2)
 bodytop=top+2*head
 d.rounded_rectangle((cx-width/2,bodytop,cx+width/2,base),radius=min(12,width/3),fill=col,outline=WHITE,width=2)
 label(cx,base+34,name,23,WHITE,True)

titan(ac-15*S,1.8,.8,"Hero 1.8 m",CYAN)
titan(ac-7*S,8,4,"P2 ≈ 8 m",STEEL2)
titan(ac+4*S,15,8,"P3 ≈ 15 m",STEEL2)

# Slam example beside the Phase 3 marker.
slamx=ac+13*S
d.rectangle((slamx-2*S,Y(floor+1),slamx+2*S,Y(floor)),fill=STEEL2,outline=WHITE,width=2)
sx,sy=slamx,Y(floor+1.5)
d.polygon([(sx,sy-12),(sx+12,sy),(sx,sy+12),(sx-12,sy)],fill=WARM,outline=DARK)
label(ac+14*S,Y(floor+23),"Core slam on break",23,WARM,True)
label(ac+14*S,Y(floor+21.3),"1.5 m above floor",23,WARM,True)
d.line((slamx,Y(floor+20.3),slamx,Y(floor+1.5)-14),fill=WARM,width=2)
label(ac,Y(floor)+85,"Titan size comparison; positions within this comparison are schematic.",22,MUTED)



# Final drop.
a,b=X(SHAFT["s0"]),X(SHAFT["s1"])
d.rectangle((a,Y(floor),b,Y(floor-8)),fill=PANEL,outline=CYAN,width=3)
arrow(((a+b)/2,Y(floor-1)),((a+b)/2,Y(floor-7.5)),CYAN,5)
label((a+b)/2-80,Y(floor-11),"To the Bottom\nDepth not defined",25,CYAN2,True)

# Total drop bracket.
bx=X(DESCENT_END)+18
d.line((bx,Y(0),bx,Y(-48)),fill=WHITE,width=3)
d.line((bx-12,Y(0),bx+12,Y(0)),fill=WHITE,width=3)
d.line((bx-12,Y(-48),bx+12,Y(-48)),fill=WHITE,width=3)
label(bx+15,Y(-18),"TOTAL\n48 m",29,WHITE,True,anchor="lm")


# Elevation schedule in the open lower-left area of the side profile.
tx=X(2);ty=Y(-34)
text(tx,ty,"ELEVATION SCHEDULE — walkable top, Y in metres",32,WHITE,True)
cols=[0,570,850,1040,1230]
rows=[["Element (order along each tier)","Length (P)","Tier 1","Tier 2","Tier 3"]]
steps=[
 ("Start of tier",None,0),
 ("CR2 lift",4,-8),
 ("Energy ring (tiers 1, 3) / plain lane",None,0),
 ("Descending ramp, 14.0°",8,-2),
 ("4 m gap: jump",4,-2),
 ("8 m gap: jump + air dash",8,-2),
 ("Squad deck",None,0),
 ("Descending ramp, 14.0°",8,-2),
 ("Tier checkpoint (P)",6,0),
]
yy=ty+52
for j,h in enumerate(rows[0]):text(tx+cols[j],yy,h,25,CYAN2,True)
level={1:0,2:-16,3:-32}
for i,(nm,ln,dr) in enumerate(steps):
 yy+=35
 d.line((tx,yy-4,tx+1430,yy-4),fill=G10,width=1)
 text(tx,yy,nm,25,MUTED)
 text(tx+cols[1],yy,fmt(ln) if ln else "see panel 1",25,MUTED)
 for t in (1,2,3):
  before=level[t];level[t]+=dr
  val=fmt(before) if dr==0 else f"{fmt(before)} → {fmt(level[t])}"
  text(tx+cols[t+1],yy,val,25,WHITE)


# Hanging spire section, placed in the remaining open area.

# Separate overview elevation showing the hanging, tapering spire.
d.rectangle((4660,1175,6330,1548),fill=BG,outline=G10,width=2)
text(4685,1190,"HANGING SPIRE — OVERVIEW (not the same scale)",29,WHITE,True)
ES=3.8
def ev(v):return 1240+(16-v)*ES
ex=5050
d.rectangle((ex-300,ev(14),ex+300,ev(0)),fill=WALL,outline=STEEL2)
d.polygon([(ex-9*ES,ev(0)),(ex+9*ES,ev(0)),(ex+5*ES,ev(-48)),(ex-5*ES,ev(-48))],fill=MID,outline=TRIM)
for t in (1,2,3):
 h0=-16*(t-1);h1=-16*t
 if t%2:
  d.line((ex-24*ES,ev(h0),ex+24*ES,ev(h1)),fill=STEEL,width=6)
 else:
  d.line((ex+24*ES,ev(h0),ex-24*ES,ev(h1)),fill=STEEL,width=6)
 text(ex+145,ev(h0),f"Y {fmt(h0)}",21,MUTED,anchor="lm")
armx=5480
d.line((ex,ev(-48),armx+24*ES,ev(-48)),fill=STEEL2,width=8)
d.line((armx-24*ES,ev(-48),armx+24*ES,ev(-48)),fill=WHITE,width=8)
dashed([(armx-24*ES,ev(-48)),(armx-24*ES,ev(-18)),(armx+24*ES,ev(-18)),(armx+24*ES,ev(-48))],PURPLE_L,2,10,8)
text(armx,ev(-23),"≥ 30 m open",22,PURPLE_L,True,anchor="mm")
text(armx,ev(-40),"48 m arena",22,WHITE,True,anchor="mm")
para(5650,1245,"Spire hangs from the megastructure and narrows downward. All decks stay upright. Schematic support arm below the arena (P); horizontal spacing is compressed in this inset only.",650,25)

text(75,2290,"Each tier (P): one 8 m CR2 lift + two 2 m ramps + two 2 m downward jumps = 16 m.   Lift: 8 m in 2.0 s (GDD).   Ramps: 2 m over 8 m = 14.0°.",30,WHITE)
text(75,2340,f"Jump reach for a −2 m landing: {reach(-2):.2f} m with a full jump; {reach(-2)+5:.2f} m with air dash.   Use 4 m jumps and 8 m jump + air dash; at least 3 m run-up.   MVP needs no wall-runs.",30,MUTED)

# ---------------- spiral tier plans ----------------
TURNS=[math.degrees(sum(c["start"]-c["end"] for c in CHAIN if c["e"]["tier"]==t)) for t in (1,2,3)]
panel((40,2430,3540,5080),"2  SPIRAL TOP-DOWN PLANS — ONE PANEL PER TIER",
      f"P: straight rectangular modules with joints on a 24 m radius circle around (0, 0). Turn angles: {' / '.join(f'{v:.1f}°' for v in TURNS)}. Central spire radius 9 → 7 → 5 m (P).")

def crown(m):
 a=angle(0)
 def rv(r,o=0):return position(-(ROUTE_R-r),o)
 # Crown Anchor and radial connector.
 m.poly([rv(0,-6),rv(12,-6),rv(12,6),rv(0,6)],fill=STEEL2,outline=DARK)
 m.poly([rv(12,-2),rv(24,-2),rv(24,2),rv(12,2)],fill=STEEL,outline=DARK)
 m.circle(position(0),2,fill=STEEL,outline=None)
 m.poly([rv(3,-3),rv(9,-3),rv(9,3),rv(3,3)],fill=BLUE,outline=DARK)
 m.line([rv(12,-3),rv(12,3)],WHITE,7)

for t in range(1,4):
 l=60+(t-1)*1155
 box=(l,2595,l+1135,3745)
 m=Map(box,0,0,13.5)
 m.grid(2,10)
 text(l+575,2565,f"TIER {t}   Y {fmt(-16*(t-1))} → {fmt(-16*t)} m",32,WHITE,True,anchor="mm")
 for rr in ({1:[9],2:[9,7],3:[9,7,5]}[t]):
  m.circle((0,0),rr,fill=None,outline=STEEL2,w=2,dash=True)
 core={1:9,2:7,3:5}[t]
 m.circle((0,0),core,fill=MID,outline=TRIM,w=3)
 m.lab((0,0) if t>1 else (-position(0)[0]*.22,-position(0)[1]*.22),"SPIRE",n=23,c=WHITE,b=True,bg=None)

 if t==1:crown(m)

 es=[e for e in elements if e["tier"]==t]
 for e in es:
  if e["kind"]=="gap":
   m.line([position(e["s0"]),position(e["s1"])],CYAN,3,dash=True)
  else:
   strip(m,e)
  if e["kind"]=="ring":
   strip(m,e,fill=GREEN,off0=6,off1=10)
   # Connecting wedges to and from the bypass.
   m.poly([ep(e,e["s0"]-3,2),ep(e,e["s0"],6),ep(e,e["s0"],10),ep(e,e["s0"]-3,-2)],fill=GREEN)
   m.poly([ep(e,e["s1"],6),ep(e,e["s1"]+3,2),ep(e,e["s1"]+3,-2),ep(e,e["s1"],10)],fill=GREEN)
   m.circle(mid(e),4,outline=RED,w=4)
  if e["kind"]=="checkpoint":
   m.dot(mid(e),"",PURPLE,12)

 # Flush joints between straight modules (PROPOSED).
 for prev,nxt in zip(elements,elements[1:]):
  if prev["tier"]==t and prev["kind"]!="gap" and nxt["kind"]!="gap":
   pts=[ep(prev,prev["s1"],o) for o in (-2,2)]+[ep(nxt,nxt["s0"],o) for o in (-2,2)]
   joint=COL[nxt["kind"]] if nxt["kind"] not in ("printer","corridor") else STEEL2
   m.poly(hull(pts),fill=joint,outline=None)
   m.circle(position(nxt["s0"]),2,fill=joint,outline=None)

 # Direction arrows.
 for frac in [0.12,0.42,0.72,0.94]:
  q=(t-1)*100
  # place arrows on outer side to avoid covering narrow decks
  a=position(q+100*frac,13)
  b=position(q+100*frac+4,13)
  arrow(m.q(a),m.q(b),CYAN,4,14)

 for e in es:
  if e["kind"] in ("lift","ring","squad","checkpoint"):
   if e["kind"]=="squad":
    m.lab(mid(e),e["name"],n=30,c=DARK,b=True,bg=None)
   else:
    off=-12 if e["kind"]=="checkpoint" else (-9 if e["kind"]!="ring" else -10)
    m.lab(mid(e,off),e["name"],n=25,c=PURPLE_L if e["kind"]=="checkpoint" else WHITE,b=True)

 st=es[0]["s0"];en=es[-1]["s1"]
 m.dot(position(st),"",CYAN,10)
 m.dot(position(en),"",CYAN,10)
 for v,stxt in [(st,"IN"),(en,"OUT")]:
  p=position(v);L=math.hypot(*p)
  m.lab((p[0]/L*(ROUTE_R+14),p[1]/L*(ROUTE_R+14)),stxt,n=23,c=CYAN2,b=True)
 m.axes(l+75,3690)
 text(l+1115,3690,"13.5 px/m",23,MUTED,anchor="rs")

# Lower details in panel 2: ring and printer.
text(75,3780,"DETAIL A — ENERGY RING (same layout for R1 and R2)",32,WHITE,True)
text(1790,3780,"DETAIL B — SECTOR 3 PRINTER CHECKPOINT",32,WHITE,True)

# Local detail maps: use horizontal = local forward Z, vertical = local X downward.
class Detail:
 def __init__(self,ox,oy,S):self.ox=ox;self.oy=oy;self.S=S
 def p(self,z,x):return(self.ox+z*self.S,self.oy+x*self.S)
 def rect(self,z0,z1,x0,x1,fill,outline=DARK,w=2):
  d.rectangle((*self.p(z0,x0),*self.p(z1,x1)),fill=fill,outline=outline,width=w)
 def circ(self,z,x,r,fill=None,outline=WHITE,w=3):
  px,py=self.p(z,x);rr=r*self.S
  d.ellipse((px-rr,py-rr,px+rr,py+rr),fill=fill,outline=outline,width=w)

rd=Detail(300,4050,27)
rd.rect(-6,0,-2,2,STEEL)
rd.rect(12,16,-2,2,STEEL)
rd.rect(0,12,-6,6,STEEL)
rd.rect(0,12,6,10,GREEN)
d.polygon([rd.p(-3,0),rd.p(0,6),rd.p(0,10),rd.p(-3,-2)],fill=GREEN)
d.polygon([rd.p(12,6),rd.p(15,0),rd.p(15,-2),rd.p(12,10)],fill=GREEN)
rd.circ(6,0,4,outline=RED,w=6)
rd.circ(6,0,1,fill=DARK,outline=DARK)
for ang in range(0,360,60):
 a=math.radians(ang);px,py=rd.p(6+4*math.sin(a),4*math.cos(a))
 d.polygon([(px,py-9),(px-8,py+7),(px+8,py+7)],fill=RED)
arrow(rd.p(0,8),rd.p(12,8),DARK,4,14)
text(940,3870,"",28)
yy=3860
for st in [
 "12 × 12 m deck; separate 4 m green bypass on the player's right (outward side on the spiral).",
 "Red telegraph: radius 4 m, floor to 3 m high; triangular marks, filling outward, plus rising hum.",
 "Cycle 4.0 s: 1.2 s warning → 0.8 s active → 2.0 s idle. Starts idle with a dark housing.",
 "Damage 10 HP / 15 posture. No push. Leave the area or dash through with i-frames; jumping does not clear it.",
 "GDD §8.6 marks all hazard values as proposed. R1: tier 1, Y=−8 m; R2: tier 3, Y=−40 m (elevations P)."
]:
 yy=para(940,yy,st,760,27)

# Printer detail
pd=Detail(1900,4320,25)
pd.rect(0,16,-7,7,MID,STEEL2,4)
pd.rect(16,26,-3,3,MID,STEEL2,4)
d.line((pd.p(2,-7),pd.p(2,7)),fill=PURPLE,width=4)
pd.rect(3,5,-1,1,PURPLE)
pd.rect(6,10,-6,-2,MIDF,PURPLE_L,4)
pd.circ(8,-4,1.3,outline=CYAN,w=3)
pd.circ(8,-1,2,outline=PURPLE_L,w=3)
px,py=pd.p(8,-1);d.ellipse((px-8,py-8,px+8,py+8),fill=WHITE)
d.line((pd.p(22,-3),pd.p(22,3)),fill=PURPLE_L,width=3)
pd.rect(23,25,-1,1,PURPLE)
pd.rect(26,26.5,-3.2,3.2,PURPLE,PURPLE)
arrow(pd.p(.3,3),pd.p(15.5,3),CYAN,4)
arrow(pd.p(16.5,2.2),pd.p(25.5,2.2),CYAN,4)
label(*pd.p(8,-4),"",22)
label(*pd.p(13,-4.5),"K1",29,WHITE,True,bg=None)
label(*pd.p(19,-1.5),"K2",25,WHITE,True,bg=None)
text(1900,4535,"Detail A and B: forward → right; player-right ↓",24,MUTED)

yy=3860
for st in [
 "Sector Y=−48 m. K1 14 × 16 m; K2 6 × 10 m.",
 "CP1 trigger 2 m inside; respawn 4 m inside. Printer (−4, 0, 8) local, facing player-right. CP2 in the last 4 m of K2, 2 m before the purple boss gate.",
 "P: printer footprint 4 × 4 m, interaction radius 2 m, checkpoint pads, and use of K2's final 4 m as the vestibule.",
 "Sector 3 materials (P): walls and printer #1B2A4A, floor represented here in midnight blue; actual floor #1C273A. Steel #C8CBD0 and gold #C9A45C trim.",
]:
 yy=para(2650,yy,st,840,27)
text(300,4610,"",20)

# ---------------- arena and tip ----------------
panel((3560,2430,6360,5080),"3  SPIRE TIP, TITAN ARENA AND DROP TO THE BOTTOM",
      "Arena-local coordinates; arena floor Y = −48 m in sector coordinates.")

# Include full lock-on circle and post-boss exit.
AS=18.0
am=Map((3580,2570,6340,4950),AC[0]+4,AC[1]-10,AS)
text(6325,2504,f"Sector arena centre (P): X = {fmt(AC[0])}, Z = {fmt(AC[1])}",28,MUTED,anchor="ra")
am.grid(2,10)
# redraw? no

C=AC
am.circle(C,52,outline=CYAN2,w=5,dash=True)

for e in elements:
 if e["tier"]==4 and e["kind"]!="arena":
  strip(am,e,outline=STEEL2 if e["kind"] in ("printer","corridor") else DARK)

am.circle(C,24,fill="#3A3E47",outline=STEEL,w=8)

def A(x,z):return alocal(x,z)

# CR8 behind back rim.
am.poly([A(-4,24),A(4,24),A(4,28),A(-4,28)],fill=MID,outline=TRIM,w=4)
am.dot(A(0,26),"",WARM,11)

# Entry and exit gates.
am.line([A(-3,-24),A(3,-24)],PURPLE,12)
am.line([A(24,-3),A(24,3)],WHITE,12)

# safe inner limit for gauntlet: 2 m from rim
am.circle(C,22,outline=STEEL2,w=2,dash=True)

# Slam reach from centred boss.
am.circle(C,6,outline=WARM,w=2,dash=True)
am.circle(C,10,outline=WARM,w=3,dash=True)

# Titan body footprints at centre.
am.circle(C,4,fill=STEEL2,outline=WHITE,w=3)
am.circle(C,2,fill=STEEL,outline=DARK,w=2)
am.dot(C,"B",DARK,15,n=18)

# Example slam toward entry.
am.line([A(0,-4),A(0,-10)],WARM,12)
sx,sy=am.q(A(0,-10))
d.polygon([(sx,sy-17),(sx+17,sy),(sx,sy+17),(sx-17,sy)],fill=WARM,outline=DARK)

am.dot(A(0,-18),"P",CYAN,17,c=DARK,n=21)
am.dot(A(0,12),"M",TRIM,16,c=DARK,n=20)

# Printer details
def local_el(e,z,x=0):
 return position(e["s0"]+z,x)

for e in [K1,POST]:
 am.line([local_el(e,2,-7),local_el(e,2,7)],PURPLE,4)
 am.dot(local_el(e,4), "",PURPLE,9)
 am.poly([local_el(e,6,-6),local_el(e,6,-2),local_el(e,10,-2),local_el(e,10,-6)],fill=MIDF,outline=PURPLE_L,w=3)
 am.circle(local_el(e,8,-1),2,outline=PURPLE_L,w=2)

am.dot(position(ARENA["s0"]-2),"",PURPLE,10)
strip(am,SHAFT,fill=DARK,outline=CYAN)
am.circle(mid(SHAFT),2.5,outline=CYAN,w=3)

def call(p,target,s,n=27,c=WHITE,b=False,anchor="mm"):
 x,y=am.q(p);tx,ty=am.q(target)
 d.line((x,y,tx,ty),fill=c,width=2)
 label(x,y,s,n,c,b,anchor=anchor)

call(A(-15,-31),A(-3,-24),"PURPLE BOSS GATE",26,PURPLE_L,True)
call(A(-35,-43),local_el(K1,12,0),"K1 / K2\nPrinter checkpoint",26,WHITE,True)
call(A(-11,-18),A(0,-18),"P: player start (0, 0, −18)",24,WHITE)
call(A(12,-10),A(0,-10),"Core slam (0, 1.5, −10)",24,WARM,True)
call(A(-12,10),A(0,0),"B: boss start (0, 0, 0)",26,WHITE,True)
label(*am.q(A(0,18)),"P1 human → P2 ≈ 8 m → P3 ≈ 15 m",25,WHITE,True)
call(A(14,13),A(0,12),"M: growth marker\n(0, 0, 12) (P)",24,WHITE)
call(A(17,32),A(4,27),"CR8 Titan Core housing",25,WARM,True)

am.lab(local_el(K1,-14,0),"S4\nMVP (P)",n=25,c=DARK,b=True,bg=None)
call(A(43,18),local_el(POST,8,0),"Post-boss printer",25,WHITE,True)
call(A(48,-15),mid(SHAFT),"8 × 8 m drop shaft\n→ the Bottom",26,CYAN2,True)
am.lab(A(28,-5),"EXIT",n=22,c=WHITE,b=True)

label(*am.q(A(0,46.5)),"LOCK-ON RELEASE — 52 m radius from centred boss",30,CYAN2,True)

# Bottom annotation area within arena panel.
label(3600,4970,"Arena: 48 m diameter, flat; NO hazards in any phase.",28,WHITE,True,anchor="lm")
label(3600,5012,"Inner dashed grey circle: 2 m clearance from rim. Warm dashed circles: maximum core reach, P2 6 m / P3 10 m from boss (P).",25,MUTED,anchor="lm")

am.axes(6160,4590)
scalebar(3600,2590,AS,20,5)


# Lock-on explanation placed inside the open left side.

label(*am.q(A(-36,17)),"52 m lock-on ring is entirely",27,CYAN2,True)
label(*am.q(A(-36,15)),"outside the arena (radius 24 m).",27,CYAN2,True)
label(*am.q(A(-36,13)),"Separation: 52 − 24 = 28 m.",27,CYAN2,True)
label(*am.q(A(35,-31)),"Arena floor Y = −48 m\nOpen above ≥ 30 m\nNo hazards in any phase",28,WHITE,True)

# dimension lines
# Diameter dimensions outside the arena floor are given in panel 1.
d.line((*am.q(A(-24,0)),*am.q(A(-10,0))),fill=WHITE,width=2)
label(*am.q(A(-16.5,0)),"r = 24 m",23,WHITE,True)

label(3600,5050,"Entry gate: (0, 0, −24), 6 × 6 m. Slam point shown is one example of a Phase 3 break; it moves with the boss and player. P = PROPOSED.",25,MUTED,anchor="lm")

# ---------------- footer legend and checks ----------------
FY=5110
d.rectangle((40,FY,6360,H-65),fill=PANEL)
text(75,FY+20,"LEGEND AND CHECKS",40,WHITE,True)

legend=[
 (STEEL,"Flat lane / deck"),
 (RAMP,"Descending ramp"),
 (BLUE,"Lift"),
 (STEEL2,"Squad deck"),
 (MID,"Sector 3 printer / corridor"),
 (PURPLE,"Checkpoint, printer, boss gate"),
 (GREEN,"Safe bypass"),
 (RED,"Energy-ring telegraph only"),
 (CYAN,"Route / drop-shaft edge"),
 (WARM,"Titan Core / slam"),
]
for i,(c,s) in enumerate(legend):
 col=i//5;row=i%5
 x=80+col*650;y=FY+85+row*49
 d.rectangle((x,y,x+38,y+32),fill=c,outline=WHITE,width=1)
 text(x+55,y-2,s,28,MUTED)

text(80,FY+350,"Unfolded view and details A/B: forward → right; player-right ↓.",27,MUTED)
text(80,FY+392,"Spiral and arena maps: +X → right; +Z ↑ on screen; +Y up.",27,MUTED)
text(80,FY+434,"1 Unity unit = 1 m. Colours: palette_card_v2 and Sector 3 notes.",27,MUTED)

x=1450;y=FY+22
text(x,y,"VERIFIED SUMS",36,WHITE,True);y+=58
for s in [
 "Vertical: per tier, 8 m lift + 2 m ramp + 2 m jump + 2 m jump + 2 m ramp = 16 m. Three tiers × 16 m = 48 m.",
 f"Descent centreline: 100 + 100 + 100 = {fmt(DESCENT_END)} m (P). Tip section: {fmt(TOTAL-DESCENT_END)} m (P). Total: {fmt(TOTAL)} m (P).",
 "Arena entry to opposite rim: 48 m; radius 24 m. Arena centre to lock-on ring: 52 m. With the boss at the centre, the ring is 28 m beyond the rim.",
 "P or PROPOSED = not fixed by the docs: datum, spire radii, route lengths, intermediate elevations, drops, gaps, squad and checkpoint placement, bypass connections, exit side and supports. GDD §8.6 itself marks all energy-ring values as proposed.",
]:
 y=para(x,y,s,2350,28)

x=3920;y=FY+22
text(x,y,"SQUADS AND CHECKPOINTS",36,WHITE,True);y+=58
for s in [
 "GDD §9.2: S1 = Bulwark + 2 Lancers; S2 = Captain + 3 Strikers; S3 = 2 Gunners + Bulwark + Striker. The GDD does not specify MVP replacements for the Sector 3 enemies that are absent from the MVP.",
 "PROPOSED for MVP: S1 = 3 Strikers; S2 = 2 Strikers + Gunner; S3 = 2 Gunners + 2 Strikers. S4 = extra MVP squad, 2 Strikers + 2 Gunners (GDD §11 requires one extra squad; composition and position are P).",
 "Documented checkpoints: sector start, K1 printer, K2 boss gate and post-boss printer. C1–C3 at the ends of the three tiers are additional proposed checkpoints.",
 "Only the two energy rings are drawn in red. Boss attacks create temporary telegraphs that follow the boss; see LEGEND.md.",
]:
 y=para(x,y,s,2370,27)

text(55,H-47,"Sources pinned to claude-mode 4f55c04. Measure the full-size image only. Script-generated; no AI imagery.",26,MUTED)

im.save(OUT/"sector3_blockout_plan.png")
im.resize((1920,round(H*1920/W)),Image.Resampling.LANCZOS).save(OUT/"sector3_blockout_plan_preview.png")

summary={
 "descent_m":sum(e["y0"]-e["y1"] for e in elements),
 "tier_drops_m":[sum(e["y0"]-e["y1"] for e in elements if e["tier"]==t) for t in (1,2,3)],
 "tier_lengths_m":[sum(e["length"] for e in elements if e["tier"]==t) for t in (1,2,3)],
 "descent_horizontal_m":DESCENT_END,
 "tip_horizontal_m":TOTAL-DESCENT_END,
 "total_horizontal_m":TOTAL,
 "arena_center":[AC[0],-48,AC[1]],
 "arena_diameter_m":dist(position(ARENA["s0"]),position(ARENA["s1"])),
 "arena_clearance_from_spire_axis_m":math.hypot(*AC)-24,
}
for e in elements:
 if e["kind"]=="gap":
  assert abs(dist(ep(e,e["s0"]),ep(e,e["s1"]))-e["length"])<1e-8
assert abs(dist(A(-24,0),A(24,0))-48)<1e-8
print(json.dumps(summary,indent=2))
