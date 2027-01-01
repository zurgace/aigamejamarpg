#!/usr/bin/env python3
"""Sector 1 greybox blockout, drawn programmatically from the Designer spec.
Units are metres. Unity: +X right, +Y up, +Z forward."""
from pathlib import Path
import re, json, math, hashlib
from PIL import Image, ImageDraw, ImageFont

OUT = Path(__file__).resolve().parent
SPEC = Path("docs/design/sector1-greybox-spec.md")
text = SPEC.read_text()

def clean(s):
    return s.replace("**", "").replace(chr(96), "").strip()

def num(s):
    return float(clean(str(s)).replace("−", "-").replace("+", ""))

def rows(section):
    m = re.search(r"^#+ " + re.escape(section) + r"\.? .*$", text, re.M)
    if not m:
        raise ValueError(section)
    rest = text[m.end():]
    n = re.search(r"^#+ ", rest, re.M)
    src = rest[:n.start()] if n else rest
    return [[clean(c) for c in line.strip().strip("|").split("|")]
            for line in src.splitlines() if line.startswith("|")]

elements = []
for sec in ["4.1","4.2","4.3","4.4","4.5","4.7"]:
    for c in rows(sec):
        if len(c) >= 3 and re.fullmatch(r"\d+–\d+", c[1]):
            z0,z1 = map(float,c[1].split("–"))
            ident = c[0].split(" ")[0]
            gap = re.fullmatch(r"(\d+) m gap",c[2])
            size = re.fullmatch(r"(\d+) × (\d+)",c[2])
            if gap:
                assert float(gap.group(1)) == z1-z0, c
                e = dict(id=ident,name=c[0],z0=z0,z1=z1,gap=True,width=None,y=None)
            elif size:
                w,l = map(float,size.groups())
                assert l == z1-z0,c
                e = dict(id=ident,name=c[0],z0=z0,z1=z1,gap=False,width=w,
                         y=num(c[3]) if len(c)>3 else -26)
            else:
                raise ValueError(c)
            elements.append(e)
elements.sort(key=lambda e:e["z0"])
assert elements[0]["z0"] == 0
for a,b in zip(elements,elements[1:]):
    assert a["z1"] == b["z0"], ("discontinuity",a,b)
platform_total=sum(e["z1"]-e["z0"] for e in elements if not e["gap"])
gap_total=sum(e["z1"]-e["z0"] for e in elements if e["gap"])
total=platform_total+gap_total
assert total == 648 == elements[-1]["z1"]
E={e["id"]:e for e in elements}

beats=[]
for c in rows("3"):
    if len(c)>=4 and re.fullmatch(r"\d+–\d+",c[3]) and (c[0].isdigit() or c[0]=="—"):
        a,b=map(float,c[3].split("–"))
        beats.append(dict(id=c[0],name=c[1],z0=a,z1=b))
assert sum(b["z1"]-b["z0"] for b in beats if b["id"].isdigit())==648

def pairs(s):
    return [(num(a),num(b)) for a,b in re.findall(r"\(([−-]?\d+),\s*([−-]?\d+)\)",s)]

squads=[]
for c in rows("5"):
    if c[0] in ("S1","S2","S3"):
        q=dict(id=c[0],trigger=num(c[4]),spawns=pairs(c[5]),comp=c[3],cover=[],pads=[])
        for part in re.split(r"(?<=\.)\s+",c[6]):
            if "cover" in part.lower():
                q["cover"] += pairs(part)
            elif "pad" in part.lower() or "gunner deck" in part.lower():
                m=re.search(r"(\d+) × (\d+) m",part)
                q["pads"] += [(x,z,float(m[1]),float(m[2])) for x,z in pairs(part)]
        assert q["cover"] and q["pads"],c
        squads.append(q)

# palette_card_v2 colours. Backgrounds and grid use additional neutral greys.
BG="#202226"; PANEL="#292C31"
GRID2="#30343A"; GRID10="#3D4148"; GRID50="#626772"
WHITE="#F1F1ED"; MUTED="#C8CACD"; DARK="#232429"
STEEL="#C8CBD0"; STEEL2="#7C8086"; UNDER="#AAA49D"
CYAN="#3CDFE7"; CYAN2="#62F9FA"
PURPLE="#8E5BD8"; PURPLE_L="#C8ACF5"
GREEN="#35A853"; GREEN_L="#91DCA5"
AMBER="#F28C28"; GOLD="#F2C94C"

FD="/usr/share/fonts/truetype/dejavu/"
FC={}
def font(size,bold=False):
    k=(int(size),bold)
    if k not in FC:
        n="DejaVuSansCondensed-Bold.ttf" if bold else "DejaVuSansCondensed.ttf"
        FC[k]=ImageFont.truetype(FD+n,int(size))
    return FC[k]

def fmt(v):
    v=int(v) if float(v).is_integer() else v
    return ("−"+str(abs(v))) if v<0 else str(v)

S=24
LEFT=190
PANELS=[(0,196),(196,368),(368,498),(498,672)]
XR=[(-30,13),(-15,15),(-15,15),(-15,28)]
PLAN_W=196*S
SIDE_W=1430
W=LEFT+PLAN_W+90+SIDE_W
HEADER=245
OVERFLOWS=[]

def dashed(d,p1,p2,fill,width=2,dash=14,gap=10):
    x1,y1=p1; x2,y2=p2
    length=math.hypot(x2-x1,y2-y1)
    if not length: return
    ux,uy=(x2-x1)/length,(y2-y1)/length
    t=0
    while t<length:
        e=min(t+dash,length)
        d.line((x1+ux*t,y1+uy*t,x1+ux*e,y1+uy*e),fill=fill,width=width)
        t+=dash+gap

def arrow(d,p1,p2,fill,width=4,head=16):
    d.line((*p1,*p2),fill=fill,width=width)
    a=math.atan2(p2[1]-p1[1],p2[0]-p1[0])
    d.polygon([p2,(p2[0]-head*math.cos(a-.45),p2[1]-head*math.sin(a-.45)),
               (p2[0]-head*math.cos(a+.45),p2[1]-head*math.sin(a+.45))],fill=fill)

TIERS=4
class Panel:
    def __init__(self,i):
        self.i=i
        self.z0,self.z1=PANELS[i]
        self.xmin,self.xmax=XR[i]
        self.pw=int((self.z1-self.z0)*S)
        self.plan_top=190+TIERS*43+15
        self.plan_h=int((self.xmax-self.xmin)*S)
        self.plan_bottom=self.plan_top+self.plan_h
        self.prof_top=self.plan_bottom+TIERS*43+45
        self.prof_h=380
        self.h=self.prof_top+self.prof_h+25
        self.im=Image.new("RGB",(LEFT+PLAN_W+30,self.h),PANEL)
        self.d=ImageDraw.Draw(self.im)
        self.geo=Image.new("RGB",(self.pw+1,self.plan_h+1),PANEL)
        self.g=ImageDraw.Draw(self.geo)
        self.labels={"up":[],"down":[]}

    # +Z runs right and +X runs down: the correct handedness viewed from above.
    def p(self,x,z): return ((z-self.z0)*S,(x-self.xmin)*S)
    def rect(self,x0,x1,z0,z1,fill=None,outline=None,width=2):
        a=self.p(x0,z0); b=self.p(x1,z1)
        self.g.rectangle([a[0],a[1],b[0],b[1]],fill=fill,outline=outline,width=width)
    def drect(self,x0,x1,z0,z1,color,width=3,dash=12,gap=8):
        a=self.p(x0,z0); b=self.p(x1,z1)
        pts=[(a[0],a[1]),(b[0],a[1]),(b[0],b[1]),(a[0],b[1])]
        for j in range(4): dashed(self.g,pts[j],pts[(j+1)%4],color,width,dash,gap)
    def line(self,x0,z0,x1,z1,fill,width=3):
        self.g.line((*self.p(x0,z0),*self.p(x1,z1)),fill=fill,width=width)
    def circle(self,x,z,r,fill=None,outline=None,width=2,metric=False):
        px,py=self.p(x,z); rr=r*S if metric else r
        self.g.ellipse((px-rr,py-rr,px+rr,py+rr),fill=fill,outline=outline,width=width)
    def txt(self,x,z,s,size=23,fill=DARK,bold=False,anchor="mm",bg=None):
        px,py=self.p(x,z); f=font(size,bold)
        if bg:
            bb=self.g.multiline_textbbox((px,py),s,font=f,anchor=anchor,align="center",spacing=3)
            self.g.rectangle((bb[0]-5,bb[1]-3,bb[2]+5,bb[3]+3),fill=bg)
        self.g.multiline_text((px,py),s,font=f,fill=fill,anchor=anchor,align="center",spacing=3)
    def visible(self,a,b=None):
        if b is None: return self.z0<=a<=self.z1
        return b>=self.z0 and a<=self.z1
    def own(self,a,b=None):
        m=a if b is None else (a+b)/2
        return self.z0<=m<self.z1 or (self.i==3 and m==self.z1)
    def call(self,z,x,s,color=WHITE,side="up",size=24):
        self.labels[side].append(dict(z=z,x=x,s=s,color=color,size=size))

    def finish_labels(self):
        for side,labs in self.labels.items():
            tiers=[[] for _ in range(TIERS)]
            # Prefer tiers nearest the plan.
            for lab in sorted(labs,key=lambda l:l["z"]):
                f=font(lab["size"],True)
                tw=self.d.textlength(lab["s"],font=f)+14
                ax=LEFT+(lab["z"]-self.z0)*S
                cx=max(LEFT+tw/2,min(LEFT+self.pw-tw/2,ax))
                placed=next((j for j,t in enumerate(tiers)
                             if all(cx+tw/2+10<a or cx-tw/2-10>b for a,b in t)),None)
                if placed is None:
                    placed=min(range(TIERS),key=lambda j:len(tiers[j]))
                    OVERFLOWS.append([self.i+1,side,lab["s"]])
                tiers[placed].append((cx-tw/2,cx+tw/2))
                lab.update(cx=cx,tw=tw,tier=placed,ax=ax)
            for lab in labs:
                j=lab["tier"]; cx=lab["cx"]; ax=lab["ax"]
                ty=self.plan_top-27-j*43 if side=="up" else self.plan_bottom+27+j*43
                ay=self.plan_top+(lab["x"]-self.xmin)*S
                ey=self.plan_top if side=="up" else self.plan_bottom
                self.d.line((cx,ty+(16 if side=="up" else -16),ax,ey),fill="#858992",width=2)
                # Stop leader lines at the plan boundary to keep geometry clear.
                self.d.line((ax,ey,ax,ey+(12 if side=="up" else -12)),fill=lab["color"],width=3)
            for lab in labs:
                j=lab["tier"]; cx=lab["cx"]; tw=lab["tw"]
                ty=self.plan_top-27-j*43 if side=="up" else self.plan_bottom+27+j*43
                self.d.rectangle((cx-tw/2,ty-18,cx+tw/2,ty+18),fill=PANEL)
                self.d.text((cx,ty),lab["s"],font=font(lab["size"],True),fill=lab["color"],anchor="mm")

def draw_grid(P):
    d=P.d
    for z in range(int(P.z0),int(P.z1)+1,2):
        col=GRID50 if z%50==0 else GRID10 if z%10==0 else GRID2
        P.line(P.xmin,z,P.xmax,z,col,3 if z%50==0 else 1)
    for x in range(math.ceil(P.xmin/2)*2,math.floor(P.xmax)+1,2):
        P.line(x,P.z0,x,P.z1,"#686D75" if x==0 else GRID10 if x%10==0 else GRID2,2 if x==0 else 1)

    d.text((30,25),f"PLAN {P.i+1} OF 4    |    Z = {P.z0}–{P.z1} m",font=font(38,True),fill=WHITE,anchor="lt")
    d.text((LEFT+P.pw,28),"Route direction  +Z  →",font=font(29,True),fill=WHITE,anchor="rt")
    for b in beats:
        a=max(b["z0"],P.z0); c=min(b["z1"],P.z1)
        if c<=a: continue
        xa=LEFT+(a-P.z0)*S; xc=LEFT+(c-P.z0)*S
        bi=int(b["id"]) if b["id"].isdigit() else 0
        fill="#3B4048" if bi%2 else "#343941"
        if b["id"] in ("11","12","—"): fill="#433E39" if bi%2 else "#393633"
        d.rectangle((xa,78,xc-2,128),fill=fill)
        label="Boss arena · +24 m" if b["id"]=="—" else f"Beat {b['id']} · {b['name']} · {int(b['z1']-b['z0'])} m"
        if d.textlength(label,font=font(25,True))>xc-xa-8 and b["id"]!="—":
            label=f"B{b['id']} · {int(b['z1']-b['z0'])} m"
        size=25
        while d.textlength(label,font=font(size,True))>xc-xa-8 and size>14: size-=1
        d.text(((xa+xc)/2,103),label,font=font(size,True),fill=WHITE,anchor="mm")

    yr=184
    d.line((LEFT,yr,LEFT+P.pw,yr),fill=MUTED,width=2)
    for z in range(int(P.z0),int(P.z1)+1,2):
        xx=LEFT+(z-P.z0)*S
        ln=30 if z%50==0 else 18 if z%10==0 else 8
        d.line((xx,yr-ln,xx,yr),fill=WHITE if z%50==0 else MUTED,width=3 if z%50==0 else 1)
        if z%50==0:
            anchor="mb"
            if z==P.z0: anchor="lb"
            if z==P.z1: anchor="rb"
            d.text((xx,yr-31),f"{z} m",font=font(24,True),fill=WHITE,anchor=anchor)
        elif z%10==0:
            d.text((xx,yr-20),str(z),font=font(18),fill=MUTED,anchor="mb")
    d.text((LEFT-18,yr-8),"Z (m)",font=font(24,True),fill=WHITE,anchor="rm")
    for x in range(math.ceil(P.xmin/2)*2,math.floor(P.xmax)+1,2):
        yy=P.plan_top+(x-P.xmin)*S
        ln=26 if x%10==0 else 10
        d.line((LEFT-ln,yy,LEFT,yy),fill=MUTED,width=2 if x%10==0 else 1)
        if x%10==0:
            d.text((LEFT-34,yy),f"+{x}" if x>0 else fmt(x),font=font(23,x==0),fill=WHITE if x==0 else MUTED,anchor="rm")
    d.text((25,P.plan_top+P.plan_h/2),"X (m)",font=font(24,True),fill=WHITE,anchor="lm")

def cp(P,x,z):
    px,py=P.p(x,z); r=16
    P.g.polygon([(px,py-r),(px+r,py),(px,py+r),(px-r,py)],fill=PURPLE,outline=WHITE,width=3)

def cache(P,x,z):
    px,py=P.p(x,z)
    P.g.rectangle((px-14,py-14,px+14,py+14),fill=GOLD,outline=DARK,width=3)

def draw_base(P):
    for e in elements:
        if not P.visible(e["z0"],e["z1"]): continue
        a,b=e["z0"],e["z1"]; ident=e["id"]
        if e["gap"]:
            dashed(P.g,P.p(0,a),P.p(0,b),"#9A9DA3",3,10,8)
            continue
        if ident in ("C2","C3","C4","C5","S1","S2","S3","K1","K2"): continue
        w=e["width"]/2
        P.rect(-w,w,a,b,fill=UNDER if a>=498 else STEEL,outline=DARK,width=2)
        if ident.startswith("FB"):
            P.line(-w,a,w,a,CYAN,7)
            P.line(-w,b,w,b,AMBER,7)
        elif a<304 and ident!="R1":
            P.line(-w+.25,a,-w+.25,b,CYAN,4)
            P.line(w-.25,a,w-.25,b,CYAN,4)

def draw_early(P):
    if P.i!=0: return
    P.line(-6.5,0,6.5,0,WHITE,10)
    cp(P,0,2)
    P.call(2,0,"CP0 · start (0, 0, 2)",PURPLE_L,"down",25)
    P.rect(5,6,5.5,6.5,fill=DARK,outline=WHITE,width=2)
    P.call(6,5.5,"kit C18 loudspeaker · Z 6 · X approx.",WHITE,"down")
    P.txt(0,24,"kit C2 / A1\nY = 0",28,DARK,True)
    P.call(40,0,"Jump prompt · Z 40",MUTED,"down",22)
    P.call(54,0,"Air-dash prompt · Z 54",MUTED,"down",22)

    for ident,ghosts in [("FB1",[(4,0),(-4,0)]),("FB2",[(0,4)]),("FB3",[(0,8)])]:
        e=E[ident]
        for dx,dz in ghosts:
            P.drect(-4+dx,4+dx,e["z0"]+dz,e["z1"]+dz,AMBER,3)
        P.txt(0,(e["z0"]+e["z1"])/2,"kit B1",22,DARK,True,bg=STEEL)
    arrow(P.g,P.p(1.5,98),P.p(7.5,98),WHITE,4,15)
    arrow(P.g,P.p(-1.5,98),P.p(-7.5,98),WHITE,4,15)
    arrow(P.g,P.p(5,132),P.p(5,136),AMBER,4,14)
    arrow(P.g,P.p(5,170),P.p(5,178),AMBER,4,14)
    P.call(96,-8,"FB1 moves X −4…+4 m",AMBER,"up",23)
    P.call(134,5,"FB2 moves Z 0…+4 m",AMBER,"down",23)
    P.call(174,5,"FB3 moves Z 0…+8 m",AMBER,"down",23)

    for x0,x1 in [(-14,-8),(-28,-22)]:
        P.rect(x0,x1,152,158,fill=STEEL,outline=GREEN,width=5)
    for a,b in [(-4,-8),(-14,-22)]:
        dashed(P.g,P.p(a,155),P.p(b,155),GREEN,4,12,8)
    cache(P,-25,155)
    P.txt(-11,155,"O1a",24,DARK,True)
    P.txt(-25,158.8,"O1b · 6×6 m · 30 scrap · kit C19",23,GOLD,True,anchor="lm",bg=PANEL)
    P.txt(-11,158.8,"O1a · 6×6 m · Y −2",22,WHITE,anchor="lm",bg=PANEL)
    P.txt(-6,156.4,"4 m",21,GREEN_L,True)
    P.txt(-18,158.8,"8 m air dash",21,GREEN_L,True,anchor="lm")
    P.txt(-18,151.2,"O1 optional detour",26,GREEN_L,True,anchor="rm",bg=PANEL)

def draw_walls(P):
    walls=[("G09",1,194,210,200),("G10",-1,216,232,222),("G11",1,238,254,244)]
    for gid,sg,a,b,m in walls:
        if not P.visible(a,b): continue
        x0,x1=sorted((sg*4,sg*4.5))
        P.rect(x0,x1,a,b,fill=CYAN,outline=DARK,width=1)
        P.drect(-3,3,m,m+4,"#E0E1E3",3)
        if P.own(a,b):
            P.call((a+b)/2,sg*4.5,f"{gid} wall-run · 2× kit B2",CYAN2,"down" if sg>0 else "up",23)
            P.call(m+2,-sg*3,"MVP platform · 6×4 m",MUTED,"up" if sg>0 else "down",22)
    if P.visible(264,304):
        for i in (1,2):
            z=264+40*i/3
            P.line(-6,z,6,z,STEEL2,2)
        arrow(P.g,P.p(0,268),P.p(0,300),DARK,5,20)
        P.txt(-3,284,"kit C3",25,DARK,True,bg=STEEL)
        P.call(284,6,"R1 descent · 8.5° · Y −4 → −10",WHITE,"down",25)

STRIPS=[(-12,-8,"walk"),(-8,-4,"L1"),(-4,-2,"med"),(-2,2,"L2"),(2,4,"med"),(4,8,"L3"),(8,12,"walk")]

def draw_traffic(P):
    for name,a,b in [("C2",316,348),("C3",370,426),("C5",450,474)]:
        if not P.visible(a,b): continue
        parts=[(a,b)] if name!="C3" else [(370,386),(410,426)]
        for pa,pb in parts:
            for x0,x1,k in STRIPS:
                P.rect(x0,x1,pa,pb,fill=STEEL if k in ("walk","med") else "#59616A",outline=DARK,width=2)
        positions={"C2":[322,340],"C3":[379,418],"C5":[454,468]}[name]
        for x0,x1,k in STRIPS:
            cx=(x0+x1)/2
            if not k.startswith("L"): continue
            for zz in (a,b-2):
                P.rect(x0,x1,zz,zz+2,fill=DARK,outline=AMBER,width=5)
                P.txt(cx,zz+1,"P",23,AMBER,True)
            for zz in positions+([394,402] if name=="C3" else []):
                s0,s1=(zz-1.5,zz+1.5) if k!="L3" else (zz+1.5,zz-1.5)
                arrow(P.g,P.p(cx,s0),P.p(cx,s1),CYAN2,5,16)
            if name=="C3":
                dashed(P.g,P.p(x0,386),P.p(x0,410),CYAN,3,18,10)
                dashed(P.g,P.p(x1,386),P.p(x1,410),CYAN,3,18,10)

def block(P,x0,x1,z):
    P.line(x0,z,x1,z,WHITE,8)

def draw_city_details(P):
    for x0,x1,a,b in [(-8,-4,328,332),(-2,2,458,462),(4,8,458,462)]:
        if not P.visible(a,b): continue
        P.rect(x0,x1,a,b,fill="#DDD9CF",outline=AMBER,width=4)
        xx=x0+.5
        while xx<x1:
            P.line(xx,a+.3,xx,b-.3,"#8A8D91",4)
            xx+=1
        P.circle(x1+.5,(a+b)/2,11,fill=AMBER,outline=DARK,width=3)

    if P.own(316,348):
        # Left sidewalk is blocked from Z 334 to the end of C2.
        for zz in range(335,348,2):
            P.line(-11.8,zz,-8.2,zz+1.2,STEEL2,3)
        P.line(-12,334,-8,334,DARK,10)
        P.call(330,-8,"kit C14 crossing · Z 328–332",AMBER,"up",23)
        P.call(341,-12,"Left sidewalk closed · Z 334–348",WHITE,"up",23)
        block(P,-8,12,316)
        block(P,-12,-4,348); block(P,-2,2,348); block(P,4,8,348) 
        P.call(317,12,"C2 entry: left sidewalk only · barriers approx.",WHITE,"down",23)
        P.call(347,12,"kit C12 portals (P) · amber warning",AMBER,"down",23)
    if P.visible(304,314):
        P.txt(0,309,"kit C10\nY −10",25,DARK,True)

    if P.own(370,426):
        block(P,-8,-4,370); block(P,-2,12,370)
        P.drect(-8,-4,372,386,CYAN2,4)
        P.call(379,-12,"Board L1 car · Z 372–386",CYAN2,"up",24)
        P.call(398,-8,"G12 · kit C13 guide strips · 24 m",CYAN2,"up",24)
        P.call(400,12,"All 3 traffic lanes cross G12",MUTED,"down",23)
        P.call(418,0,"Leave car in C4 · Z 410–426",WHITE,"down",23)
        P.call(371,12,"C3 entry: left sidewalk or Median A · barriers approx.",WHITE,"down",23)

    if P.own(450,474):
        block(P,-12,-4,450); block(P,-2,12,450)
        block(P,-12,8,474)
        P.call(460,-2,"kit C14 crossings · Z 458–462",AMBER,"up",23)
        P.call(451,-10,"C5 entry: Median A only",WHITE,"up",22)
        P.call(473,12,"C5 exit: right sidewalk only · barriers approx.",WHITE,"down",23)

def draw_squads(P):
    for q in squads:
        e=E[q["id"]]; a,b=e["z0"],e["z1"]
        if not P.visible(a,b): continue
        w=e["width"]/2
        P.rect(-w,w,a,b,fill="#B0B3B8",outline=DARK,width=3)
        for x in (-w,w):
            P.line(x,a,x,b,DARK,12)
            P.line(x,a,x,b,"#60636A",4)
        P.line(-w,a+.15,w,a+.15,PURPLE,10)
        P.line(-w,b-.15,w,b-.15,PURPLE,10)
        dashed(P.g,P.p(-w,q["trigger"]),P.p(w,q["trigger"]),DARK,3,8,7)
        for x,z in q["cover"]:
            P.rect(x-2,x+2,z-.5,z+.5,fill="#45484E",outline=DARK,width=3)
        for x,z,pw,pl in q["pads"]:
            rz1=z-pl/2
            rz0=rz1-1/math.tan(math.radians(20))
            P.rect(x-1,x+1,rz0,rz1,fill="#B0B3B8")
            P.drect(x-1,x+1,rz0,rz1,DARK,3,8,5)
            P.rect(x-pw/2,x+pw/2,z-pl/2,z+pl/2,fill="#E1E1DC",outline=DARK,width=4)
            P.txt(x,z,"+1 m",22 if pw>=4 else 18,DARK,True)
        for x,z in q["spawns"]:
            px,py=P.p(x,z); r=10
            P.g.line((px-r,py-r,px+r,py+r),fill=DARK,width=5)
            P.g.line((px-r,py+r,px+r,py-r),fill=DARK,width=5)
        if P.own(a,b):
            P.call(b-1,w,f"{q['id']} · {q['comp']} · kit C17 closures",PURPLE_L,"down",24)
            P.call(a+2,-w,f"{q['id']} · kit B4 perimeter · kit B5 cover",WHITE,"up",23)

def draw_under_back(P):
    if P.i!=3:return
    P.rect(-6,6,506,622,fill="#3B3835")
    P.rect(6,26,582,594,fill="#3B3835")
    wall="#D0CBC4"
    P.line(-6,506,-6,622,wall,5)
    P.g.line([P.p(6,506),P.p(6,582),P.p(26,582),P.p(26,594),P.p(6,594),P.p(6,622)],fill=wall,width=5)

def draw_under(P):
    if P.i!=3:return
    P.rect(-4.5,-4,498,506,fill=MUTED)
    P.rect(4,4.5,498,506,fill=MUTED)
    P.line(-3.5,498.4,3.5,505.6,STEEL2,3)
    P.line(3.5,498.4,-3.5,505.6,STEEL2,3)
    P.call(502,4.5,"D1 drop shaft · kit C5 · 14 m down",WHITE,"down",24)

    for e in elements:
        if 498<=e["z0"]<622 and not e["gap"] and e["id"] not in ("T3","T6","D1"):
            w=e["width"]/2
            P.line(-w,e["z0"],w,e["z0"],CYAN,5)
            P.line(-w,e["z1"],w,e["z1"],CYAN,5)
    for ident in ("T3","T6"):
        e=E[ident]
        P.rect(-1,1,e["z0"],e["z1"],fill=STEEL2,outline=DARK,width=3)
        P.rect(-.8,.8,e["z0"],e["z1"],fill=STEEL)
        P.call((e["z0"]+e["z1"])/2,1,f"{ident} · kit C8 pipe Ø 2 m",WHITE,"down",23)

    for x0,x1 in [(8,12),(20,24)]:
        P.rect(x0,x1,586,590,fill=STEEL,outline=GREEN,width=5)
    for a,b in [(4,8),(12,20)]:
        dashed(P.g,P.p(a,588),P.p(b,588),GREEN,4,12,8)
    cache(P,22,588)
    P.txt(10,588,"O2a",22,DARK,True)
    P.txt(22,594.8,"O2b · 4×4 m",22,WHITE,True,anchor="lm",bg=PANEL)
    P.txt(16,594.8,"O2 alcove · kit C7 · 20×12 m",24,GREEN_L,True,anchor="lm",bg=PANEL)
    P.txt(10,581.2,"O2a · 4×4 m",22,WHITE,anchor="rm",bg=PANEL)

    P.call(588,23,"O2 cache · 35 scrap · kit C19",GOLD,"down",24)
    P.call(520,6,"Tunnel · kit C6 · 12 m wide · ceiling Y −16",WHITE,"down",23)
    P.call(560,6,"Coolant fall recovery Y −30 · kit C9",MUTED,"down",23)

    P.rect(-7,7,622,638,fill=STEEL,outline=PURPLE,width=5)
    P.rect(-3,3,638,648,fill=STEEL,outline=DARK,width=3)
    dashed(P.g,P.p(-7,624),P.p(7,624),PURPLE,4,9,6)
    cp(P,0,626)
    P.drect(-6,-2,628,632,PURPLE,3)
    P.rect(-5,-3,629,631,fill=PURPLE,outline=WHITE,width=3)
    arrow(P.g,P.p(-4.7,630),P.p(-3.2,630),WHITE,3,10)
    cp(P,0,646)
    P.call(630,-6,"kit C20 printer · (−4, −26, 630)",PURPLE_L,"up",23)
    P.call(626,7,"CP1 · K1 · trigger Z 624",PURPLE_L,"down",23)
    P.call(646,3,"CP2 retry · (0, −26, 646)",PURPLE_L,"down",23)

    P.circle(0,660,12,fill="#B9BBC0",outline=DARK,width=5,metric=True)
    P.rect(-3,3,648,650.5,fill=STEEL)
    for i in range(0,120,2):
        pts=[]
        for j in (i,i+1):
            ang=2*math.pi*j/120
            pts.append(P.p(10*math.sin(ang),660+10*math.cos(ang)))
        P.g.line(pts,fill="#686C73",width=3)
    P.line(-3,648,3,648,PURPLE,18)
    for x in (-3.4,3.4):
        P.rect(x-.4,x+.4,647.6,648.4,fill=DARK,outline=WHITE,width=2)
    dashed(P.g,P.p(-3,650),P.p(3,650),DARK,3,6,5)
    P.circle(0,654,12,fill=WHITE,outline=DARK,width=3)
    P.circle(0,662,12,fill=DARK,outline=WHITE,width=3)
    px,py=P.p(0,660)
    P.g.line((px-7,py,px+7,py),fill=DARK,width=2)
    P.g.line((px,py-7,px,py+7),fill=DARK,width=2)
    P.line(-3,672,3,672,CYAN,12)
    P.txt(-6,660,"kit C22\nØ 24 m",25,DARK,True)
    P.call(648,-3,"Boss gate · kit C23 · 6×6 m · purple seal",PURPLE_L,"up",24)
    P.call(654,0,"Player start Z 654",WHITE,"down",23)
    P.call(662,0,"Boss start Z 662",WHITE,"down",23)
    P.call(665,-10,"Boss arena · beyond gate",WHITE,"up",23)

def draw_profile(P):
    d=P.d; top=P.prof_top
    d.line((LEFT,top-12,LEFT+P.pw,top-12),fill="#555961",width=2)
    VS=6.5
    prof=Image.new("RGB",(P.pw+1,P.prof_h),PANEL)
    pd=ImageDraw.Draw(prof)
    def q(z,y): return ((z-P.z0)*S,105+(2-y)*VS)
    for y in (0,-10,-20,-30):
        yy=top+105+(2-y)*VS
        d.line((LEFT,yy,LEFT+P.pw,yy),fill=GRID10,width=1)
        d.text((LEFT-15,yy),fmt(y),font=font(21),fill=MUTED,anchor="rm")
    d.text((30,top+8),"SIDE",font=font(25,True),fill=WHITE,anchor="lt")
    d.text((30,top+38),"Y (m)",font=font(22),fill=MUTED,anchor="lt")

    for z in range(int(P.z0),int(P.z1)+1):
        if z%50==0:
            xx=(z-P.z0)*S
            pd.line((xx,38,xx,P.prof_h-5),fill=GRID10,width=2)

    if P.i==3:
        pd.rectangle((*q(506,-16),*q(622,-30)),fill="#34312F")
        pd.line((*q(506,-16),*q(622,-16)),fill="#D0CBC4",width=4)
        pd.line((*q(622,-18),*q(638,-18)),fill="#D0CBC4",width=4)
        pd.line((*q(638,-20),*q(648,-20)),fill="#D0CBC4",width=4)
        dashed(pd,q(506,-30),q(648,-30),"#9A9DA3",3,14,8)
        pd.line((*q(506,-16),*q(506,-4)),fill=WHITE,width=5)
        arrow(pd,q(502,-10),q(502,-23.5),WHITE,4,16)
        pd.text(q(502,-3),"D1 drop\n14 m",font=font(23,True),fill=WHITE,anchor="mm",align="center")

    prev=None
    for e in elements:
        if e["gap"]: continue
        y0=e["y"]; y1=-10 if e["id"]=="R1" else e["y"]
        if P.visible(e["z0"],e["z1"]):
            pd.line((*q(e["z0"],y0),*q(e["z1"],y1)),fill=STEEL,width=8)
        if prev is not None and prev[0]<e["z0"] and P.visible(prev[0],e["z0"]):
            dashed(pd,q(prev[0],prev[1]),q(e["z0"],y0),"#777C85",2,8,8)
        prev=(e["z1"],y1)

    if P.visible(386,410):
        dashed(pd,q(372,-9),q(426,-9),CYAN,3,16,10)
    for sq in squads:
        e=E[sq["id"]]
        if P.visible(e["z0"],e["z1"]):
            for x,z,pw,pl in sq["pads"]:
                pd.line((*q(z-pl/2,-9),*q(z+pl/2,-9)),fill=WHITE,width=7)

    if P.visible(264,304):
        pd.text(q(284,-1),"R1 descent · 8.5°",font=font(25,True),fill=WHITE,anchor="mm")
        pd.text(q(284,-13),"40 m run · 6 m drop",font=font(21),fill=MUTED,anchor="mm")

    if P.i==3:
        pd.line((*q(648,-26),*q(672,-26)),fill=STEEL,width=8)
        pd.line((*q(648,-26),*q(648,-20)),fill=PURPLE,width=12)
        pd.text(q(660,-17),"C22 arena",font=font(22,True),fill=WHITE,anchor="mm")
        pd.text(q(555,-13),"Ceiling Y −16",font=font(21),fill=MUTED,anchor="mm")
        pd.text(q(555,-33),"Coolant Y −30",font=font(21),fill=MUTED,anchor="mm")

    # Composite profile over the background grid.
    mask=Image.new("L",prof.size,0)
    # Build mask by difference from the profile background.
    import numpy as np
    arr=np.asarray(prof)
    m=np.any(arr!=np.array([41,44,49],dtype=np.uint8),axis=2)
    mask=Image.fromarray(np.uint8(m)*255)
    P.im.paste(prof,(LEFT,top),mask)
    d=ImageDraw.Draw(P.im); P.d=d

    d.text((LEFT+8,top+1),"Side profile · horizontal scale matches plan · vertical scale 6.5 px/m (compressed relative to horizontal)",font=font(23,True),fill=WHITE,anchor="lt")

    runs=[]
    for e in elements:
        if e["gap"]:continue
        if e["id"]=="R1":
            runs.append([e["z0"],e["z1"],None]);continue
        if runs and runs[-1][2] is not None and runs[-1][2]==e["y"]:
            runs[-1][1]=e["z1"]
        else: runs.append([e["z0"],e["z1"],e["y"]])
    for a,b,y in runs:
        if y is None:continue
        aa=max(a,P.z0); bb=min(b,P.z1)
        if bb-aa<6:continue
        mid=(aa+bb)/2
        xx=LEFT+(mid-P.z0)*S
        yy=top+105+(2-y)*VS
        d.text((xx,yy-16),f"Y {fmt(y)}",font=font(23,True),fill=WHITE,anchor="mb",stroke_width=3,stroke_fill=PANEL)

def render_panel(i):
    P=Panel(i)
    draw_grid(P)
    draw_under_back(P)
    draw_base(P)
    draw_traffic(P)
    draw_early(P)
    draw_walls(P)
    draw_city_details(P)
    draw_squads(P)
    draw_under(P)
    for idx,e in enumerate(elements):
        if not P.own(e["z0"],e["z1"]):continue
        z=(e["z0"]+e["z1"])/2; l=e["z1"]-e["z0"]
        if e["gap"]:
            P.call(z,0,f"{e['id']} · gap {fmt(l)} m",MUTED,"down",23)
        elif l<=2:
            P.call(z,e["width"]/2,f"{e['id']} · 2 m",MUTED,"up",22)
        else:
            P.call(z,-e["width"]/2,f"{e['id']} · {fmt(e['width'])}×{fmt(l)} m",WHITE,"up",25)
    P.im.paste(P.geo,(LEFT,P.plan_top))
    P.d=ImageDraw.Draw(P.im)
    P.d.rectangle((LEFT,P.plan_top,LEFT+P.pw,P.plan_bottom),outline="#777C85",width=2)
    P.finish_labels()
    draw_profile(P)
    return P

def wrap(d,s,f,width):
    out=[]
    for paragraph in s.split("\n"):
        line=""
        for word in paragraph.split(" "):
            test=(line+" "+word).strip()
            if d.textlength(test,font=f)<=width: line=test
            else:
                out.append(line); line=word
        out.append(line)
    return out

def draw_side(canvas,y0):
    d=ImageDraw.Draw(canvas)
    x=LEFT+PLAN_W+90; w=SIDE_W-45
    d.rectangle((x,y0,x+w,canvas.height-110),fill=PANEL)
    x0=x+45
    state={"y":y0+40}

    def heading(s):
        d.text((x0,state["y"]),s,font=font(40,True),fill=WHITE,anchor="lt")
        state["y"]+=62
    def para(s,size=27,fill=MUTED,gap=14):
        for line in wrap(d,s,font(size),w-90):
            d.text((x0,state["y"]),line,font=font(size),fill=fill,anchor="lt")
            state["y"]+=size+9
        state["y"]+=gap
    def add(n): state["y"]+=n

    heading("ORIENTATION AND SCALE")
    y=state["y"]
    arrow(d,(x0+20,y+35),(x0+330,y+35),WHITE,6,24)
    d.text((x0+355,y+35),"+Z   route forward",font=font(30,True),fill=WHITE,anchor="lm")
    add(75); y=state["y"]
    arrow(d,(x0+35,y),(x0+35,y+100),WHITE,6,24)
    d.text((x0+75,y+50),"+X   (player's right)",font=font(30,True),fill=WHITE,anchor="lm")
    d.text((x0+650,y+50),"No compass north in spec",font=font(27),fill=MUTED,anchor="lm")
    add(135); y=state["y"]
    for i in range(5):
        d.rectangle((x0+i*10*S,y,x0+(i+1)*10*S,y+24),fill=WHITE if i%2==0 else "#555961",outline=WHITE,width=2)
    for m in (0,10,20,30,40,50):
        d.text((x0+m*S,y+34),f"{m} m" if m==50 else str(m),font=font(23),fill=WHITE,anchor="mt")
    add(85); y=state["y"]
    for i in range(5):
        d.rectangle((x0+i*2*S,y,x0+(i+1)*2*S,y+14),fill=CYAN if i%2==0 else "#555961",outline=CYAN,width=1)
    d.text((x0+10*S+20,y+7),"Detail: 5 × 2 m = 10 m",font=font(23),fill=MUTED,anchor="lm")
    add(48)
    para(f"Plan scale: {S} px/m on both axes. Grid and ticks: faint 2 m, medium 10 m, bold 50 m. Z is the running distance from the entrance.")
    add(15)

    heading("LEGEND")
    items=[
        ("rect",STEEL,"Walkable deck / squad deck"),
        ("rect",UNDER,"Underground deck"),
        ("dash",MUTED,"Gap between decks (edge to edge)"),
        ("line",CYAN,"Cyan route, lane or wall-run cue"),
        ("rect","#59616A","Traffic lane, 4 m wide; arrows show direction"),
        ("portal",AMBER,"Traffic portal / waiting or crossing cue"),
        ("dash","#E0E1E3","MVP-only wall-run fallback platform"),
        ("dash",AMBER,"Moving-building position at travel extreme"),
        ("rect",GREEN,"Optional detour"),
        ("cache",GOLD,"Scrap cache (gold)"),
        ("cp",PURPLE,"Checkpoint CP0 / CP1 / CP2"),
        ("rect",PURPLE,"Printer, boss-gate seal, squad closure barrier"),
        ("rect","#45484E","Squad cover, kit B5 (4×1 m, 2 m tall)"),
        ("rect","#E1E1DC","Raised combat pad (+1 m)"),
        ("cross",WHITE,"Enemy spawn point"),
    ]
    for kind,col,label in items:
        cy=state["y"]+18
        if kind=="rect": d.rectangle((x0,cy-16,x0+70,cy+16),fill=col,outline="#111111",width=2)
        elif kind=="line": d.line((x0,cy,x0+70,cy),fill=col,width=8)
        elif kind=="dash": dashed(d,(x0,cy),(x0+70,cy),col,5,12,8)
        elif kind=="portal":
            d.rectangle((x0,cy-17,x0+70,cy+17),fill=DARK,outline=col,width=4)
            d.text((x0+35,cy),"P",font=font(23,True),fill=col,anchor="mm")
        elif kind=="cache": d.rectangle((x0+20,cy-15,x0+50,cy+15),fill=col,outline=WHITE,width=2)
        elif kind=="cp":
            cx=x0+35
            d.polygon([(cx,cy-18),(cx+18,cy),(cx,cy+18),(cx-18,cy)],fill=col,outline=WHITE,width=3)
        elif kind=="cross":
            cx=x0+35
            d.line((cx-11,cy-11,cx+11,cy+11),fill=col,width=5)
            d.line((cx-11,cy+11,cx+11,cy-11),fill=col,width=5)
        d.text((x0+95,cy),label,font=font(27),fill=WHITE,anchor="lm")
        add(48)
    add(12)
    para("No fixed telegraph zones are defined in the spec, so no red is used. Purple = #8E5BD8.",25)
    add(15)

    heading("ROAD CROSS-SECTION")
    strips=[(-12,-8,"SW",STEEL),(-8,-4,"L1","#59616A"),(-4,-2,"A",STEEL),(-2,2,"L2","#59616A"),
            (2,4,"B",STEEL),(4,8,"L3","#59616A"),(8,12,"SW",STEEL)]
    y=state["y"]; rs=50
    for a,b,lab,col in strips:
        xa=x0+(a+12)*rs; xb=x0+(b+12)*rs
        d.rectangle((xa,y,xb,y+75),fill=col,outline=DARK,width=2)
        d.text(((xa+xb)/2,y+37),lab,font=font(30,True),fill=DARK if col==STEEL else WHITE,anchor="mm")
    for xx in (-12,-8,-4,-2,2,4,8,12):
        d.text((x0+(xx+12)*rs,y+90),fmt(xx),font=font(23),fill=MUTED,anchor="mt")
    add(140)
    para("X coordinates in metres. SW = sidewalk; A and B = medians.\nL1: +Z, 6 m/s · L2: +Z, 8 m/s · L3: −Z, 10 m/s.\nPortals occupy the first and last 2 m of each lane in every traffic segment. Cars are original hover pods, kit C15, 2×4×1 m.")
    add(15)

    heading("SQUAD ZONES")
    for q in squads:
        e=E[q["id"]]
        pads="; ".join(f"{fmt(pw)}×{fmt(pl)} m at X {fmt(px)}, Z {fmt(pz)}" for px,pz,pw,pl in q["pads"])
        para(f"{q['id']}: Z {fmt(e['z0'])}–{fmt(e['z1'])}, {fmt(e['width'])} m wide. Trigger Z {fmt(q['trigger'])} (dashed). Pad: {pads}.",26,WHITE,6)
    add(8)
    para("Perimeters: kit B4, 1 m tall, with invisible collision to 4 m. Entry and exit close with kit C17. Dashed outlines on the approach side of pads show kit C4 ramps (~20°); ramp positions are approx.")
    para("MVP variant: S3 uses 2× Gunner + 1× Striker. An extra 20×20 m S4 is inserted at Z 622–642, shifting the printer room, corridor, gate and arena +20 m. This plan shows the base 648 m layout.")
    add(15)

    heading("ELEVATION AND RECOVERY")
    para("Start Y 0 → floating buildings Y −2 and −4 → R1 descent at 8.5° to Y −10 → D1 drop of 14 m to Y −24 → tunnel from T6 onward at Y −26.\nFall volumes: Y −16 for Z 0–304; Y −18 for Z 304–498; coolant Y −30 for Z 498–648.")
    add(15)

    heading("LABELS AND APPROXIMATIONS")
    para("Route element IDs such as A1, C1 and C2 come from the spec. Kit piece IDs are always prefixed with 'kit', because the two naming schemes overlap.\nPlatform labels: ID · width X × length Z.")
    para("approx.: loudspeaker X position; traffic entry and exit barrier geometry; raised-pad ramp positions; printer footprint (4×4 m, previously proposed). Checkpoints and caches mark exact points; their symbol sizes are not to scale.")
    add(15)

    heading("CHECKPOINTS (X, Y, Z)")
    para("CP0   (0, 0, 2) — sector start\nCP1   (0, −26, 626) — printer room K1\nCP2   (0, −26, 646) — boss retries",27,WHITE)

def main():
    panels=[render_panel(i) for i in range(4)]
    H=HEADER+sum(p.h+24 for p in panels)+100
    canvas=Image.new("RGB",(W,H),BG)
    d=ImageDraw.Draw(canvas)
    d.text((40,28),"SECTOR 1 — SKYBRIDGE CAUSEWAY TO BOSS GATE",font=font(76,True),fill=WHITE,anchor="lt")
    d.text((42,124),"Unity greybox blockout plan · to scale · 1 unit = 1 m · +Z forward → · +X ↓ · +Y up · origin = centre of Sector 1 entrance",font=font(34),fill=MUTED,anchor="lt")
    d.text((42,177),f"Route 0–648 m = {fmt(platform_total)} m of decks, rooms and shafts + {fmt(gap_total)} m of gaps. Boss arena Z 648–672 m is additional. Read panels 1 → 4.",font=font(32,True),fill=WHITE,anchor="lt")
    y=HEADER
    for p in panels:
        canvas.paste(p.im,(0,y)); y+=p.h+24
    draw_side(canvas,HEADER)
    d=ImageDraw.Draw(canvas)
    d.text((40,H-65),"Drawn programmatically from sector1-greybox-spec.md · 2027-01-01 · 'approx.' marks placements not fully specified · kit IDs refer to Sector 1 kit sheets A, B and C1–C4",font=font(28),fill=MUTED,anchor="lt")
    canvas.save(OUT/"sector1_blockout_plan.png",optimize=True)
    canvas.resize((1920,round(H*1920/W)),Image.Resampling.LANCZOS).save(OUT/"sector1_blockout_plan_preview.png",optimize=True)
    print(json.dumps(dict(width=W,height=H,pixels_per_metre=S,elements=len(elements),
        platform_m=platform_total,gap_m=gap_total,total_m=total,arena_m=24,end_z=672,
        label_overflows=OVERFLOWS,spec_sha256=hashlib.sha256(SPEC.read_bytes()).hexdigest()),indent=2))

if __name__=="__main__":
    main()
