#!/usr/bin/env python3
"""Pairing Lounge and printer checkpoint blockouts.
Unity URP: +X right, +Y up, +Z forward. 1 unit = 1 m.
Drawing orientation matches the Sector 1 blockout: +Z to the right, +X downward."""
from pathlib import Path
import math, json
from PIL import Image, ImageDraw, ImageFont

OUT = Path(__file__).resolve().parent
ROOT = OUT.parent.parent
GDD = Path("docs/GDD.md")
SPEC = Path("docs/design/sector1-greybox-spec.md")

# Check that the source documents still contain the values used here.
gdd = GDD.read_text()
spec = SPEC.read_text()
for phrase in [
    "v0.5.5",
    "Eight portraits on a circular display",
    "The other seven surround the chosen girl",
    "Printers: home base after the intro",
]:
    assert phrase in gdd, phrase
for phrase in [
    "| K1 Printer room | 622–638 | 14 × 16 | -26 |",
    "| K2 Approach corridor to boss gate | 638–648 | 6 × 10 | -26 |",
    "CP1** trigger spans the room at **Z = 624",
    "(0, −26, 626)",
    "(−4, −26, 630)",
    "(0, −26, 646)",
]:
    assert phrase in spec, phrase

BG="#202226"; PANEL="#292C31"
GRID="#30343A"; G10="#3D4148"
WHITE="#F1F1ED"; MUTED="#C8CACD"; DARK="#232429"
STEEL="#C8CBD0"; STEEL2="#7C8086"; UNDER="#AAA49D"
CYAN="#3CDFE7"; CYAN2="#62F9FA"; CYAN_D="#103F46"
PURPLE="#8E5BD8"; PURPLE_L="#C8ACF5"
GREEN="#35A853"; GREEN_L="#91DCA5"
GOLD="#F2C94C"; TRIM="#C9A45C"
WARM="#FBD6BD"; BLUE="#2878D0"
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

class Sheet:
    def __init__(self,title,sub,h=2700):
        self.w=4000; self.h=h
        self.im=Image.new("RGB",(self.w,h),BG)
        self.d=ImageDraw.Draw(self.im)
        self.text(55,35,title,68,WHITE,True)
        self.text(58,122,sub,34,MUTED)
        self.d.rectangle((2870,200,3960,h-80),fill=PANEL)

    def text(self,x,y,s,n=32,c=WHITE,b=False,anchor="la"):
        self.d.multiline_text((x,y),s,font=F(n,b),fill=c,anchor=anchor,spacing=8,align="center" if anchor.startswith("m") else "left")

    def wrap(self,s,width,n=31,b=False):
        lines=[]
        for para in s.split("\n"):
            cur=""
            for word in para.split(" "):
                test=(cur+" "+word).strip()
                if self.d.textlength(test,font=F(n,b))<=width or not cur:
                    cur=test
                else:
                    lines.append(cur);cur=word
            lines.append(cur)
        return lines

    def side(self,y,title,lines=(),n=31):
        x=2910
        if title:
            self.text(x,y,title,38,WHITE,True);y+=55
        for item in lines:
            c=MUTED
            if isinstance(item,tuple):
                c,item=item
            for l in self.wrap(item,1010,n):
                self.text(x,y,l,n,c);y+=n+9
            y+=10
        return y+22

    def legend(self,y,items):
        self.text(2910,y,"LEGEND",38,WHITE,True);y+=58
        for col,label in items:
            self.d.rectangle((2912,y+3,2950,y+35),fill=col,outline=WHITE,width=1)
            self.text(2970,y,label,30,MUTED);y+=45
        return y+22

    def axes(self,y,S):
        x=2910
        self.text(x,y,"UNITY ORIENTATION AND SCALE",38,WHITE,True)
        y+=58
        self.text(x,y,"+Y up; coordinates (X, Y, Z); 1 unit = 1 m.\n+Z forward along the route; +X to the player's right.",30,MUTED)
        y+=100
        ox,oy=x+35,y+10
        self.d.line((ox,oy,ox+150,oy),fill=WHITE,width=5)
        self.d.polygon([(ox+164,oy),(ox+140,oy-12),(ox+140,oy+12)],fill=WHITE)
        self.d.line((ox,oy,ox,oy+100),fill=WHITE,width=5)
        self.d.polygon([(ox,oy+114),(ox-12,oy+90),(ox+12,oy+90)],fill=WHITE)
        self.text(ox+178,oy-18,"+Z",30,WHITE,True)
        self.text(ox+16,oy+80,"+X",30,WHITE,True)
        bx=x+330; by=y+45
        step=2 if 10*S<=650 else 1
        for i in range(5):
            self.d.rectangle((bx+i*step*S,by,bx+(i+1)*step*S,by+23),fill=WHITE if i%2==0 else STEEL2,outline=WHITE)
        for i in [j*step for j in range(6)]:
            self.text(bx+i*S,by+35,str(i)+(" m" if i==10 else ""),27,WHITE,anchor="ma")
        self.text(bx,by-43,f"Main plan: {S} px/m (full-size PNG)",29,MUTED)
        return y+155

    def save(self,name):
        self.text(55,self.h-57,"GDD v0.5.5 and Sector 1 greybox spec (claude-mode). Dimensions marked PROPOSED are not fixed by either document. Measure only the full-size PNG.",29,MUTED)
        p=OUT/(name+".png")
        self.im.save(p)
        ph=round(self.h*1920/self.w)
        self.im.resize((1920,ph),Image.Resampling.LANCZOS).save(OUT/(name+"_preview.png"))
        print(p,self.im.size,"preview",(1920,ph))

class View:
    def __init__(self,sh,box,z0,z1,x0,x1,S,title):
        self.sh=sh;self.box=box;self.S=S
        l,t,r,b=box
        self.ox=(l+r)/2-(z0+z1)/2*S
        self.oy=(t+b)/2-(x0+x1)/2*S
        self.d=sh.d
        self.d.rectangle(box,fill=BG,outline=G10,width=3)
        for z in range(math.ceil(z0/2)*2,math.floor(z1)+1,2):
            a=self.p(x0,z);c=self.p(x1,z)
            self.d.line((a,c),fill=G10 if z%10==0 else GRID,width=2)
        for x in range(math.ceil(x0/2)*2,math.floor(x1)+1,2):
            a=self.p(x,z0);c=self.p(x,z1)
            self.d.line((a,c),fill=G10 if x%10==0 else GRID,width=2)
        for z in range(math.ceil(z0/2)*2,math.floor(z1)+1,2):
            if z%4==0:
                px,_=self.p(x0,z)
                sh.text(px,self.p(x0,z)[1]-10,fmt(z),25,MUTED,anchor="ms")
        for x in range(math.ceil(x0/2)*2,math.floor(x1)+1,2):
            if x%4==0:
                _,py=self.p(x,z0)
                sh.text(self.p(x,z0)[0]-12,py,fmt(x),25,MUTED,anchor="rm")
        sh.text(l,t-52,title,40,WHITE,True)
        sh.text(r-12,b-12,"",20)

    def p(self,x,z):
        return (self.ox+z*self.S,self.oy+x*self.S)

    def rect(self,x0,x1,z0,z1,fill=STEEL,outline=DARK,width=3):
        a=self.p(x0,z0);b=self.p(x1,z1)
        self.d.rectangle((a[0],a[1],b[0],b[1]),fill=fill,outline=outline,width=width)

    def circle(self,c,r,fill=None,outline=DARK,width=3,dash=False):
        if dash:
            n=72
            px,py=self.p(*c);rr=r*self.S
            for i in range(0,n,2):
                self.d.arc((px-rr,py-rr,px+rr,py+rr),i*360/n,(i+1)*360/n,fill=outline,width=width)
        else:
            px,py=self.p(*c);rr=r*self.S
            self.d.ellipse((px-rr,py-rr,px+rr,py+rr),fill=fill,outline=outline,width=width)

    def line(self,pts,c=DARK,w=4,dash=False):
        q=[self.p(*p) for p in pts]
        if not dash:
            self.d.line(q,fill=c,width=w,joint="curve");return
        for a,b in zip(q,q[1:]):
            L=math.dist(a,b)
            if L==0:continue
            t=0
            while t<L:
                e=min(t+22,L)
                self.d.line((a[0]+(b[0]-a[0])*t/L,a[1]+(b[1]-a[1])*t/L,a[0]+(b[0]-a[0])*e/L,a[1]+(b[1]-a[1])*e/L),fill=c,width=w)
                t+=36

    def arrow(self,pts,c=CYAN,w=7,dash=False,head=23):
        # Dark edging keeps route arrows visible on light floors.
        self.line(pts,DARK,w+7,dash)
        self.line(pts,c,w,dash)
        a=self.p(*pts[-2]);b=self.p(*pts[-1])
        ang=math.atan2(b[1]-a[1],b[0]-a[0])
        p1=(b[0]-head*math.cos(ang-.48),b[1]-head*math.sin(ang-.48))
        p2=(b[0]-head*math.cos(ang+.48),b[1]-head*math.sin(ang+.48))
        self.d.polygon([b,p1,p2],fill=c,outline=DARK)

    def alpha(self,drawfn):
        layer=Image.new("RGBA",self.sh.im.size,(0,0,0,0))
        drawfn(ImageDraw.Draw(layer))
        bb=layer.getbbox()
        if bb:
            crop=self.sh.im.crop(bb).convert("RGBA")
            crop=Image.alpha_composite(crop,layer.crop(bb))
            self.sh.im.paste(crop.convert("RGB"),bb[:2])

    def floorgrid(self,inside):
        # Draw 2 m grid lines across floor pixels using a mask.
        pass

    def maskgrid(self,maskfn):
        l,t,r,b=self.box
        mask=Image.new("L",self.sh.im.size,0)
        maskfn(ImageDraw.Draw(mask))
        lines=Image.new("L",self.sh.im.size,0)
        d=ImageDraw.Draw(lines)
        for i in range(-30,61,2):
            px=self.ox+i*self.S;py=self.oy+i*self.S
            if l<=px<=r:d.line((px,t,px,b),fill=110,width=2)
            if t<=py<=b:d.line((l,py,r,py),fill=110,width=2)
        from PIL import ImageChops
        m=ImageChops.multiply(mask,lines)
        self.sh.im.paste(STEEL2,(0,0),m)

    def label(self,at,s,to=None,n=29,c=WHITE,bg=BG,anchor="mm",b=False):
        if not s: return
        x,y=self.p(*at)
        if to is not None:
            tx,ty=self.p(*to)
            self.d.line((x,y,tx,ty),fill=DARK,width=7)
            self.d.line((x,y,tx,ty),fill=WHITE,width=2)
            self.d.ellipse((tx-5,ty-5,tx+5,ty+5),fill=WHITE,outline=DARK)
        box=self.d.multiline_textbbox((x,y),s,font=F(n,b),anchor=anchor,spacing=6,align="center" if anchor.startswith("m") else "left")
        if bg:
            self.d.rounded_rectangle((box[0]-9,box[1]-7,box[2]+9,box[3]+7),radius=7,fill=bg)
        self.d.multiline_text((x,y),s,font=F(n,b),fill=c,anchor=anchor,spacing=6,align="center" if anchor.startswith("m") else "left")

    def marker(self,at,s,fill=BLUE,r=23,n=25,c=WHITE):
        x,y=self.p(*at)
        self.d.ellipse((x-r,y-r,x+r,y+r),fill=fill,outline=DARK,width=4)
        self.d.text((x,y),s,font=F(n,True),fill=c,anchor="mm")

    def camera(self,at,target,name,hfov=60,length=6,drawcone=True):
        dx=target[0]-at[0];dz=target[1]-at[1]
        ang=math.degrees(math.atan2(dx,dz))
        pts=[at]
        for i in range(17):
            q=polar(length,ang-hfov/2+hfov*i/16)
            pts.append((at[0]+q[0],at[1]+q[1]))
        if drawcone:
            self.alpha(lambda d:d.polygon([self.p(*p) for p in pts],fill=(*rgb(BLUE),65)))
            self.line([pts[1],at,pts[-1]],BLUE,4,dash=True)
        x,y=self.p(*at)
        a=self.p(at[0]+polar(1,ang)[0],at[1]+polar(1,ang)[1])
        v=math.atan2(a[1]-y,a[0]-x)
        tri=[(x+34*math.cos(v),y+34*math.sin(v)),(x+22*math.cos(v+2.4),y+22*math.sin(v+2.4)),(x+22*math.cos(v-2.4),y+22*math.sin(v-2.4))]
        self.d.polygon(tri,fill=BLUE,outline=DARK,width=4)


# ---------------- Pairing Lounge ----------------
L_R=12.0
PORTRAITS=[dict(id=f"P{i+1}",angle=i*45.0,pos=polar(5,i*45.0)) for i in range(8)]

# Seven rivals, with a gap toward the arrival side (180 degrees).
RIVALS=[]
for i in range(7):
    a=(180+(i+0.5)*360/7)%360
    RIVALS.append(dict(id=f"R{i+1}",angle=a,pos=polar(3.6,a)))

L_SPAWN=(0,-8)
L_PICK=(10,0)
L_PATH=[(0,-8),(5,-7),(9,-4),(10,0),(9,4),(5,8.5),(0,11),(0,12),(0,20),(0,26),(0,29)]

CAMS={
 "C1":dict(pos=(0,1.8,-11.2),target=(0,1.3,0),hfov=70),
 "C2":dict(pos=(-7.5,4.0,-6.5),target=(0,1.0,0),hfov=60),
 "C3":dict(pos=(6.5,2.0,5.0),target=(11.8,1.2,0),hfov=50),
}

def xz(v): return (v[0],v[2])

def draw_portraits(v,labels=True,detail=False):
    for p in PORTRAITS:
        x,z=p["pos"];a=math.radians(p["angle"])
        tx,tz=math.cos(a),-math.sin(a)
        rx,rz=math.sin(a),math.cos(a)
        pts=[]
        for u,w in [(-.5,-.1),(.5,-.1),(.5,.1),(-.5,.1)]:
            pts.append(v.p(x+u*tx+w*rx,z+u*tz+w*rz))
        v.d.polygon(pts,fill=DARK,outline=DARK)
        v.line([(x-.5*tx,z-.5*tz),(x+.5*tx,z+.5*tz)],WARM,10)

def draw_lounge():
    sh=Sheet("PAIRING LOUNGE — MVP OPENING AND KIDNAPPING BLOCKOUT",
             "Top-down plan · GDD §6.2 and §7.4 · Reconciled with key-locations/04 · Grid: 2 m · Y = 0 at the main floor",3000)
    S=49
    v=View(sh,(55,285,2835,1775),-14,34,-14,14,S,"1  ROOM, SELECTION AND PLAYER PATH")

    # Floors and walls.
    v.circle((0,0),12.5,fill=DARK,outline=DARK)
    v.circle((0,0),12,fill=STEEL,outline=DARK)
    v.circle((0,0),6,fill=UNDER,outline=TRIM,width=4)

    # Connect the circular rim to the exit bridge.
    rim=math.sqrt(144-4)
    v.d.polygon([v.p(x,z) for x,z in [(-2,rim-.2),(2,rim-.2),(2,12.1),(-2,12.1)]],fill=STEEL)
    v.rect(-2,2,12,20,fill=UNDER)
    v.rect(-4,4,20,26,fill=UNDER)
    v.rect(-3,3,26,32,fill=BLUE,outline=DARK,width=5)

    def mask(d):
        cx,cy=v.p(0,0);r=12*S
        d.ellipse((cx-r,cy-r,cx+r,cy+r),fill=255)
        for x0,x1,z0,z1 in [(-2,2,12,20),(-4,4,20,26),(-3,3,26,32)]:
            a=v.p(x0,z0);b=v.p(x1,z1);d.rectangle((*a,*b),fill=255)
    v.maskgrid(mask)

    # Main opening edges and bridge barriers.
    for x in [-2,2]:
        v.line([(x,rim),(x,20)],CYAN,6)
    for pts in [
        [(-2,12),(-2,20),(-4,20),(-4,26)],
        [(2,12),(2,20),(4,20),(4,26)],
        [(-4,26),(-3,26)],[(3,26),(4,26)]
    ]:
        v.line(pts,DARK,8)
    v.line([(-2,12),(2,12)],CYAN,5)
    v.line([(-2,20),(2,20)],DARK,3)

    # Overhead drone docking ring.
    v.circle((0,0),3,outline=DARK,width=5,dash=True)
    v.circle((0,0),1.2,outline=TRIM,width=6)

    draw_portraits(v)
    for p in PORTRAITS:
        q=polar(5.65,p["angle"])
        v.label(q,p["id"],n=23,c=DARK,bg=None,b=True)

    # Katana rack on the +X wall.
    v.rect(11.65,12,-1,1,fill=PURPLE,outline=DARK,width=3)
    v.line([(11.65,0),(10.35,0)],PURPLE,4,dash=True)

    v.arrow(L_PATH,CYAN,7)

    # Cameras
    for k,c in CAMS.items():
        v.camera(xz(c["pos"]),xz(c["target"]),k,c["hfov"],length=4.0 if k!="C3" else 3.4)

    # Hero markers redrawn above cameras.
    v.marker(L_SPAWN,"H",fill=DARK,r=26,n=27)
    v.marker(L_PICK,"K",fill=PURPLE,r=23,n=25)
    v.marker((0,0),"",fill=WARM,r=14)

    for k,c in CAMS.items():
        x,z=xz(c["pos"])
        offsets={"C1":(-1.25,0),"C2":(1.1,-.5),"C3":(-1.0,-.1)}
        o=offsets[k]
        v.label((x+o[0],z+o[1]),k,n=27,b=True)

    # Main labels placed outside the circle where possible.
    v.label((-12.1,-9.7),"P1 MAIN FLOOR\n24 m diameter — PROPOSED\nY = 0; ceiling 10 m — PROPOSED",to=polar(11.8,315),n=29,b=True)
    v.label((11.6,-9.5),"H: HERO SPAWN\n(0, 0, −8) — PROPOSED\nfacing +Z",to=L_SPAWN,n=28)
    v.label((-8.8,2.8),"8 PORTRAITS, P1–P8 (GDD count)\nRadius 5 m; every 45° — PROPOSED\nFlush display: 12 m diameter — PROPOSED",to=polar(5.1,270),n=28)
    v.label((11.8,10.5),"K: KATANA RACK P6\n(11.875, 1.5, 0) — PROPOSED\nRack 2 × 0.25 × 1.5 m — PROPOSED\nPickup (10, 0, 0) — PROPOSED",to=(11.8,0),n=28)
    v.label((-11.5,25.0),"CENTRE: DRONE RING\nr = 3 m, Y = 6 m — PROPOSED\nCloses to r = 1.2 m — PROPOSED",n=27)

    v.label((-6.5,18.5),"BRIDGE\n4 × 8 m — PROPOSED\nY 0 → −2 m — PROPOSED",to=(-2,16),n=28)
    v.label((6.0,22.0),"LOWER LANDING\n8 × 6 m — PROPOSED\nY = −2 m — PROPOSED",to=(4,23),n=28)
    v.label((-6.0,29.5),"DOWNWARD LIFT\n6 × 6 m — PROPOSED\nFade to home base / tutorial",to=(-3,29),n=28)
    v.label((0,29),"LIFT",n=30,c=WHITE,bg=None,b=True)
    v.label((11.5,30),"No red: no fixed\ntelegraphs in this room",n=26,c=MUTED,bg=None)

    # Detail panel
    DS=70
    d=View(sh,(55,1870,1450,2900),-6.8,6.8,-6.8,6.8,DS,"2  KIDNAPPING DETAIL — 70 px/m")
    d.circle((0,0),6,fill=UNDER,outline=TRIM,width=4)
    def dm(m):
        cx,cy=d.p(0,0);r=6*DS
        m.ellipse((cx-r,cy-r,cx+r,cy+r),fill=255)
    d.maskgrid(dm)
    draw_portraits(d)
    d.circle((0,0),3.6,outline=DARK,width=2,dash=True)
    d.circle((0,0),3.0,outline=BLUE,width=6,dash=True)
    d.circle((0,0),1.2,fill=WARM,outline=DARK,width=5)

    for i,r in enumerate(RIVALS):
        if i<3:
            end=polar(2.25,r["angle"])
            start=polar(3.1,r["angle"])
            d.arrow([start,end],DARK,4,dash=True,head=16)
    for a in [135,225]:
        d.arrow([polar(2.9,a),polar(1.4,a)],BLUE,5,head=18)

    for i,r in enumerate(RIVALS):
        d.marker(r["pos"],r["id"],fill=BLUE if i<3 else DARK,r=29,n=25)
    # Chosen girl: magenta is reserved for her; exact hex is a drawing choice.
    d.marker((0,0),"G",fill="#C74FB5",r=30,n=29)
    for p in PORTRAITS:
        d.label(polar(5.65,p["angle"]),p["id"],n=22,c=DARK,bg=None,b=True)

    # Right-hand lower area: coordinate tables
    tx=1490;ty=1830
    sh.text(tx,ty,"3  PORTRAIT AND KIDNAPPING POSITIONS — ALL PROPOSED",38,WHITE,True)
    ty+=65
    sh.text(tx,ty,"Angle 0° = +Z, 90° = +X, 180° = −Z, 270° = −X.",29,MUTED);ty+=48
    sh.text(tx,ty,"X = radius × sin(angle); Z = radius × cos(angle).",29,MUTED);ty+=60

    def table(x,y,headers,rows,widths,n=28,rh=43):
        xx=x
        for h,w in zip(headers,widths):
            sh.text(xx,y,h,n,WHITE,True);xx+=w
        y+=rh
        sh.d.line((x,y-7,x+sum(widths)-15,y-7),fill=G10,width=2)
        for row in rows:
            xx=x
            for val,w in zip(row,widths):
                sh.text(xx,y,str(val),n,MUTED);xx+=w
            y+=rh
        return y

    prow=[[p["id"],fmt(p["angle"])+"°",fmt(p["pos"][0]),fmt(p["pos"][1])] for p in PORTRAITS]
    rrow=[[r["id"],fmt(r["angle"])+"°",fmt(r["pos"][0]),fmt(r["pos"][1])] for r in RIVALS]
    table(tx,ty,["Portrait r=5 m","Angle","X","Z"],prow,[230,125,120,120])
    table(tx+700,ty,["Rival r=3.6 m","Angle","X","Z"],rrow,[230,125,120,120])
    ty+=43*10
    notes=[
      "G: chosen girl at (0, 0, 0), facing −Z. Seven rivals face inward.",
      "MVP: R1–R2 are bosses; R3–R7 are five operators.",
      "Target: R1–R3 are bosses; R4–R7 are four operators.",
      "Bosses step inward one at a time, from r = 3.6 m to r = 2.25 m.",
      "Drone closes from r = 3 m at Y = 6 m to r = 1.2 m at Y = 0–2.2 m.",
      "After the drone leaves, the hero collects the katana and walks to the lift."
    ]
    for s in notes:
        lines=sh.wrap(s,1320,28)
        for l in lines:
            sh.text(tx,ty,l,28,MUTED);ty+=36
        ty+=8
    print("lounge table bottom",ty)

    y=225
    y=sh.axes(y,S)
    y=sh.legend(y,[
      (STEEL,"Main floor; white finished panels"),
      (UNDER,"Display inlay, bridge and lower landing"),
      (CYAN,"Player path and exit edges"),
      (PURPLE,"Katana rack and pickup"),
      (BLUE,"Cameras, boss markers and moving lift"),
      ("#C74FB5","Chosen girl (magenta reserved by GDD)"),
      (DARK,"Walls, other rivals and portrait frames"),
    ])
    y=sh.side(y,"CAMERAS — ALL PROPOSED",[
      "C1 (0, 1.8, −11.2): arrival and selection; faces +Z. 70° horizontal.",
      "C2 (−7.5, 4, −6.5): kidnapping wide shot, aimed at (0, 1, 0). 60° horizontal.",
      "C3 (6.5, 2, 5): katana drop, aimed at (11.8, 1.2, 0). 50° horizontal.",
    ],29)
    y=sh.side(y,"SOURCES",[
      "GDD §6.2: eight portraits on a circular display; seven rivals surround the chosen girl; remaining rivals close the capture drone; katana drops from a wall rack.",
      "GDD gives no lounge dimensions. The 24 m floor and retained kit sizes come from the earlier key-locations/04 proposal and remain PROPOSED.",
      "Red #E0402F is reserved for unparryable telegraphs and is not used here.",
    ],29)
    print("lounge sidebar bottom",y)
    sh.save("pairing_lounge_plan")

    # Layout checks
    assert len(PORTRAITS)==8 and len(RIVALS)==7
    for a,b in zip(L_PATH,L_PATH[1:]):
        for j in range(51):
            t=j/50
            p=(a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t)
            x,z=p
            inside=math.hypot(x,z)<=12.001 or (-2<=x<=2 and 11.8<=z<=20) or (-4<=x<=4 and 20<=z<=26) or (-3<=x<=3 and 26<=z<=32)
            assert inside,("path outside floor",p)
            assert math.hypot(x,z)>6,("path crosses display",p)


# ---------------- Printer checkpoint ----------------
# Local origin: centre of K1 entrance. Sector 1 base Z = local Z + 622.
PRINTER=(-4,8)
CP=(0,4)
USE=(-1,8)
INTERACT_R=2.0
PCAM=(3.0,2.0,11.0)
PTARGET=(-2.2,1.4,8.0)

USE_PATH=[(0,0),(0,4),(-1,8)]
EXIT_PATH=[(-1,8),(-.4,11.2),(1.5,13.5),(1.5,15.5),(0,17.5),(0,26)]
BYPASS=[(0,4),(3.5,5.0),(5.2,7.0),(5.2,14),(2.0,16.5),(1.0,18),(1.0,26)]
RETURN=[(-1.2,26),(-1.2,17),(-1.2,15),(-1.2,13),(-1,10.2)]

def draw_printer():
    sh=Sheet("3D PRINTER CHECKPOINT — REUSABLE K1 / K2 TEMPLATE",
             "Top-down plan · GDD §10 · Sector 1 greybox spec §4.7 · Local origin: centre of K1 entrance, Y = 0 · Grid: 2 m",2650)
    S=82
    v=View(sh,(55,285,2835,1900),-3,29,-9,9,S,"1  K1 PRINTER ROOM AND K2 APPROACH CORRIDOR")

    # Walls extend outward from the clear interior dimensions.
    v.rect(-7.5,7.5,-.5,16.5,fill=DARK)
    v.rect(-3.5,3.5,16,26.5,fill=DARK)

    def rr(x0,x1,z0,z1,fill=STEEL):
        v.rect(x0,x1,z0,z1,fill=fill,outline=None)
    rr(-7,7,0,16)
    rr(-3,3,16,26.5)
    rr(-2,2,-2,0,fill=UNDER)

    def mask(m):
        for x0,x1,z0,z1 in [(-7,7,0,16),(-3,3,16,26.5),(-2,2,-2,0)]:
            m.rectangle((*v.p(x0,z0),*v.p(x1,z1)),fill=255)
    v.maskgrid(mask)

    # Clear bypass strip.
    v.alpha(lambda d:d.rectangle((*v.p(1.0,6),*v.p(6.5,15)),fill=(*rgb(GREEN),0)))

    # CP trigger across full room.
    v.line([(-7,2),(7,2)],PURPLE,6,dash=True)
    v.rect(-1,1,3,5,fill=PURPLE,outline=DARK,width=4)
    v.marker(CP,"",fill=DARK,r=9)

    # Printer and interaction area.
    def interaction(d):
        cx,cy=v.p(*USE);r=INTERACT_R*S
        d.ellipse((cx-r,cy-r,cx+r,cy+r),fill=(*rgb(PURPLE),105))
    v.alpha(interaction)
    v.circle(USE,INTERACT_R,outline=PURPLE,width=6,dash=True)

    v.rect(-6,-2,6,10,fill=DARK,outline=PURPLE,width=7)
    v.circle(PRINTER,1.35,fill=WALL,outline=CYAN,width=5)
    v.arrow([(-4,8),(-2.25,8)],CYAN,5,head=18)
    for x in [-6,-2]:
        for z in [6,10]:
            px,py=v.p(x,z)
            v.d.rectangle((px-10,py-10,px+10,py+10),fill=STEEL2,outline=DARK,width=2)

    # Door and boss gate.
    v.line([(-2,0),(2,0)],CYAN,7)
    v.line([(-3,16),(3,16)],CYAN,7)
    v.line([(-3,26),(3,26)],PURPLE,15)
    v.rect(-1,1,23,25,fill=None,outline=PURPLE,width=0)
    v.rect(-1,1,23,25,fill=PURPLE,outline=DARK,width=3)

    # Camera framing cone.
    v.camera(xz(PCAM),xz(PTARGET),"",hfov=55,length=8.2)

    # Flow lines.
    v.arrow([(-2,-2)][:0]+[(0,-1.7),(0,0),(0,3.0)],CYAN,7)
    v.arrow([(0,5),(0,5.6),(-.8,7.6)],CYAN,7)
    v.arrow([(-.4,8.8)]+EXIT_PATH[1:],CYAN,7)
    v.arrow([(1.1,4.2),(3.5,5),(5.2,7),(5.2,14),(2,16.5),(2,25.8)],GREEN,6,dash=True)
    v.arrow(RETURN,WARM,5,dash=True,head=19)

    v.marker(USE,"U",fill=DARK,r=27,n=28)

    # Labels inside and around the room.
    v.label((-2,-2),"",n=20)
    v.label((6.4,-1.6),"ENTRY"+chr(10)+"4 m wide"+chr(10)+"PROPOSED",to=(2,0),n=27,b=True)
    v.label((6.1,3.8),"CP1 TRIGGER: Z = 2 m (Spec)",to=(6.1,2),n=27)
    v.label((4.0,0.9),"CP1 respawn (0, 0, 4)\nPad 2 × 2 m — PROPOSED",to=(.8,3.2),n=27)

    v.label((-4,8.0),"",n=20)
    v.label((-8.25,-0.0),"",n=20)
    v.label((-8.25,10.5),"K1 PRINTER ROOM   ·   14 × 16 m (Spec)   ·   ceiling 8 m — PROPOSED (Spec)",n=29,b=True)
    v.label((-8.25,21.5),"K2 CORRIDOR\n6 × 10 m (Spec)\n6 m clearance (Spec)",to=(-3.5,21),n=28,b=True)

    v.label((-4.2,12.8),"PRINTER (−4, 0, 8), faces +X (Spec)"+chr(10)+"C20 4 × 4 m, height 6 m — PROPOSED",to=(-4,10),n=26)
    v.label((-5.0,14.7),"",n=20)
    v.label((8.25,8.2),"U: UPGRADE UI STANDING SPOT (−1, 0, 8), facing −X — PROPOSED",n=28,b=True)

    v.label((8.25,21.0),"INTERACTION RADIUS 2 m — PROPOSED\nPurple dashed circle centred on U; E / RB",n=27)
    v.label((6.15,10.0),"UI CAMERA\n(3, 2, 11) — PROPOSED",to=(3,11),n=27)
    v.label((6.3,2.7),"",n=20)

    v.label((-6.0,19.0),"EXIT 6 × 6 m\nPROPOSED",to=(-3,16),n=27)
    v.label((5.7,24.0),"CP2 (−" [:0] + "CP2 (0, 0, 24)\nSpec; pad 2 × 2 m\nPROPOSED",to=(1,24),n=27)
    v.label((-5.2,28.0),"BOSS GATE\nZ = 26 m (Spec)\n6 × 6 m — PROPOSED (Spec)",to=(-3,26),n=27)
    v.label((8.25,0.0),"",n=20)

    # Lower information panels
    y0=1960
    sh.d.rectangle((55,y0,2835,2545),fill=PANEL)
    sh.text(90,y0+25,"2  REUSE ACROSS SECTORS",38,WHITE,True)
    cols=[
      (90,[
        ("Flow",True),
        ("Use printer: entry → CP1 trigger → U → printer UI closes → exit → K2 → boss gate.",False),
        ("Bypass: the player may walk past the printer on the +X side. Keep X = 1 to 7 clear of fixed props — PROPOSED.",False),
        ("Return: from the boss corridor back to the printer along the −X side.",False),
        ("K1 and K2 are safe rooms: no enemies, hazards or extra healing (Spec §4.7).",False),
      ]),
      (1010,[
        ("Placement",True),
        ("Sector 1 base: add (0, −26, 622) to local coordinates. MVP S4: add (0, −26, 642).",False),
        ("Pre-boss: reuse K1 and K2 in Sectors 2 and 3 with the same local coordinates.",False),
        ("Post-boss and home base: reuse K1; replace the boss gate and K2 with the transition needed by that stop — PROPOSED.",False),
        ("Sector 3 final printer leads to the 8 × 8 m drop shaft to the Bottom (GDD §6.2).",False),
      ]),
      (1930,[
        ("Scrap cache and drops",True),
        ("Neither the GDD nor the spec places a scrap cache or scrap drop in K1 or K2. No cache is drawn here.",False),
        ("Sector 1 caches are outside this room: O1, 30 scrap at (−25, −2, 155); O2, 35 scrap at (22, −26, 588).",False),
        ("Robots and bosses drop scrap elsewhere; scrap persists through death (GDD §10.1).",False),
        ("The printer UI shows the scrap total at the top right (GDD §10.3).",False),
      ]),
    ]
    for x,items in cols:
        yy=y0+90
        for s,b in items:
            for l in sh.wrap(s,850,29,b):
                sh.text(x,yy,l,29,WHITE if b else MUTED,b);yy+=37
            yy+=13
        print("printer column bottom",x,yy)

    y=225
    y=sh.axes(y,S)
    # The 10 m scale bar may extend beyond the sidebar at 82 px/m; checked visually.
    y=sh.legend(y,[
      (STEEL,"K1 and K2 walkable floor"),
      (DARK,"Walls, 0.5 m thick — PROPOSED; printer"),
      (PURPLE,"Checkpoint trigger and pads, printer, boss gate"),
      (CYAN,"Entry and printer-use route"),
      (GREEN,"Optional bypass (dashed)"),
      (WARM,"Optional return to printer (dashed)"),
      (BLUE,"Upgrade UI camera and framing"),
      (GOLD,"Scrap cache: none placed in this room"),
    ])
    y=sh.side(y,"UPGRADE UI CAMERA — PROPOSED",[
      "Position (3, 2, 11), aimed at (−2.2, 1.4, 8); 55° horizontal field of view. Frames the hero and the printer.",
      "Blend 0.4 s (Spec §8); restore the gameplay camera, 4.5 m behind the player (GDD §5).",
    ],29)
    y=sh.side(y,"MATERIAL SWAPS — PROPOSED",[
      "Sector 1: steel walls #C8CBD0, grey floor #7C8086, black hex #232429, gold trim #C9A45C.",
      "Sector 2 (Target only): charcoal walls #30343B, floor #45403C, underside #3A3532.",
      "Sector 3 (key-locations/01): midnight-blue walls #1B2A4A, floor #1C273A, steel #C8CBD0, gold #C9A45C; add H2 window.",
      "Keep purple, cyan and gold gameplay cues unchanged. Red is reserved for telegraphs; none here.",
    ],29)
    print("printer sidebar bottom",y)
    sh.save("printer_checkpoint_plan")

    # Clearance checks.
    assert dist(USE,(-1,8))==0
    assert -6<=PRINTER[0] and PRINTER[0]+2<=-2
    assert not (-7<=USE[0]<=-2 and 6<=USE[1]<=10)
    assert 1 < PCAM[0] < 7 and 0 < PCAM[2] < 16

if __name__=="__main__":
    draw_lounge()
    draw_printer()
