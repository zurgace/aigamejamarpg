#!/usr/bin/env python3
"""Original procedural SFX set 13, 2027-01-01.
Layered katana hits, attack-family telegraphs, boss gear-tear and scrap intake.
No samples, voices or music. 48 kHz, 24-bit PCM, mono.
"""
import os, sys, json
import numpy as np
from scipy import signal
import soundfile as sf

SR = 48000

def T(d): return np.arange(int(round(d * SR))) / SR
def B(d): return np.zeros(int(round(d * SR)))
def U(x): return x / (np.max(np.abs(x)) + 1e-12)
def F(x, kind, f, order=4):
    return signal.sosfilt(signal.butter(order, f, btype=kind, fs=SR, output="sos"), x)
def M(m): return 440.0 * 2 ** ((m - 69) / 12)

def edges(x, fin=0.001, fout=0.025):
    x = np.array(x, dtype=float, copy=True)
    a = min(len(x)//3, int(round(fin*SR)))
    b = min(len(x)//3, int(round(fout*SR)))
    if a: x[:a] *= np.sin(np.linspace(0, np.pi/2, a))**2
    if b: x[-b:] *= np.sin(np.linspace(np.pi/2, 0, b))**2
    x[0] = 0.0
    x[-1] = 0.0
    return x

def env(t, a=.002, d=.1):
    return np.sin(np.pi/2*np.clip(t/a,0,1))**2 * np.exp(-np.maximum(t-a,0)/d)

def put(out, x, at=0, g=1):
    i = int(round(at*SR))
    if i < len(out):
        n = min(len(x), len(out)-i)
        out[i:i+n] += g*x[:n]
    return out

def noise(r, d, lo, hi, a=.001, dec=.05):
    t=T(d)
    x=F(r.standard_normal(len(t)), "bandpass", [lo,hi], 3)
    return edges(U(x*env(t,a,dec)), .0006, min(.025,d/4))

def tone(d, f0, f1=None, a=.002, dec=.1, harm=(1,), curve=1., vib=0., vr=0., trem=0., tr=0.):
    t=T(d); u=t/d
    f1=f0 if f1 is None else f1
    f=f0*(f1/f0)**(u**curve)
    if vib: f=f*(1+vib*np.sin(2*np.pi*vr*t))
    ph=2*np.pi*np.cumsum(f)/SR
    x=np.zeros(len(t))
    for k,h in enumerate(harm,1):
        x += h*np.sin(k*ph)
    if trem: x *= 1-trem*(.5+.5*np.sin(2*np.pi*tr*t))
    return edges(x*env(t,a,dec),.0008,min(.025,d/4))

def bell(d, midi, kind="bell", dec=.13):
    f=M(midi) if isinstance(midi,(int,np.integer)) else M(float(midi))
    t=T(d)
    modes={
      "bell":[(1,1,1),(2,.24,.55),(2.76,.12,.35),(3,.06,.25)],
      "glass":[(1,1,1),(2.01,.32,.6),(3.01,.18,.4),(4.02,.06,.2)],
      "steel":[(1,1,1),(1.593,.30,.6),(2,.25,.5),(2.653,.12,.3)],
      "soft":[(1,1,1),(2,.12,.4)],
      "digital":[(1,1,1),(3,.20,.6),(5,.06,.3)],
    }[kind]
    x=np.zeros(len(t))
    for ratio,amp,dd in modes:
        if f*ratio < 16000:
            x += amp*np.sin(2*np.pi*f*ratio*t)*env(t,.0018,dec*dd)
    return edges(x,.001,min(.04,d/4))

def metal(r,d,base,dec=.12):
    t=T(d); x=np.zeros(len(t))
    ratios=[1,1.593,2.136,2.296,2.653,2.918,3.155,3.501,4.060]
    amps=[1,.8,.7,.55,.5,.4,.35,.3,.22]
    for k,(ratio,amp) in enumerate(zip(ratios,amps)):
        f=base*ratio*(1+r.uniform(-.004,.004))
        x += amp*np.sin(2*np.pi*f*t+r.uniform(-.3,.3))*env(t,.0008,dec/(1+.45*k))
    return edges(U(x),.0006,min(.04,d/4))

def sub(d, start=95, end=52, dec=.105):
    t=T(d)
    f=end+(start-end)*np.exp(-t/.035)
    ph=2*np.pi*np.cumsum(f)/SR
    e=env(t,.0035,dec)
    x=.65*np.sin(ph)*e + .35*np.tanh(1.8*np.sin(ph)*e)
    x += (.30*np.sin(2*ph)+.18*np.sin(3*ph)+.08*np.sin(4*ph))*e*np.exp(-t/.07)
    return edges(U(x),.001,min(.06,d/3))

def crunch(r,d=.25,lo=350,hi=4200,dec=.04,n=10):
    t=T(d)
    x=F(r.standard_normal(len(t)),"bandpass",[lo,hi],3)*.45
    for _ in range(n):
        at=r.uniform(0,min(d*.7,.10))
        put(x,noise(r,min(.018,d),max(300,lo),min(9000,hi*1.5),.0005,.003),at,r.uniform(.5,1.4))
    x=U(x*env(t,.0008,dec))
    x=np.tanh(3.5*x)
    x += .45*tone(d,420,170,a=.001,dec=dec*1.5)
    x=F(x,"highpass",130,3)
    return edges(U(x),.0006,min(.04,d/4))

def sweep_noise(r,d,c0,c1,width=.55):
    """Smooth spectral sweep, built from overlapping short FFT frames."""
    n=len(T(d)); z=r.standard_normal(n+2048)
    f,tt,Z=signal.stft(z,fs=SR,nperseg=1024,noverlap=768,boundary=None,padded=True)
    centers=c0*(c1/c0)**np.clip(tt/d,0,1)
    mask=np.exp(-.5*(np.log2(np.maximum(f[:,None],20)/centers[None,:])/width)**2)
    _,y=signal.istft(Z*mask,fs=SR,nperseg=1024,noverlap=768)
    # stft was not padded at start; align by a small amount is unnecessary for noise.
    y=np.pad(y,(0,max(0,n-len(y))))[:n]
    return U(y)

def shift(x,p):
    """Playback-rate pitch change, as Unity AudioSource.pitch does."""
    y=signal.resample_poly(x,1000,int(round(1000*p)))
    return y

sounds={}
def add(name,x,peak,desc,event,hp=25,fin=.001,fout=.03):
    x=np.asarray(x,float)
    x=F(x,"highpass",hp,4 if hp>25 else 2)
    x=edges(x,fin,min(fout,len(x)/SR/4))
    x=U(x)*10**(peak/20)
    x[0]=x[-1]=0
    sounds[name]=dict(x=x,desc=desc,event=event)

HIT="OnPlayerAttackResolved, result = Hit, on a boss or non-robot target; same frame as hit-stop"
# ------------------------------------------------------------------ katana
r=np.random.default_rng(13001)

def transient(r):
    d=.075; t=T(d)
    n=noise(r,d,2200,12500,.0004,.005)
    edge=tone(d,3900,2600,.0005,.006,harm=(1,.35))
    swish=sweep_noise(r,d,5200,2800,.6)*env(t,.001,.018)
    x=U(n)+.28*edge+.32*swish
    return edges(U(F(x,"highpass",1500,4)),.0005,.02)

layers={
 "transient": transient(r),
 "clang": edges(U(F(metal(r,.46,1150,.15),"highpass",650,4)),.0007,.08),
 "crunch": crunch(r,.25,350,4200,.038,10),
 "sub": None,
}
sb=sub(.50,95,52,.155)
put(sb,.22*tone(.18,150,125,.0015,.035),0,1)
layers["sub"]=edges(U(np.tanh(1.5*U(sb))),.001,.08)

# Alternate upper layers let Unity vary texture as well as pitch.
r2=np.random.default_rng(13002)
alt={
 "transient":transient(r2),
 "clang":edges(U(F(metal(r2,.46,1130,.14),"highpass",650,4)),.0007,.08),
 "crunch":crunch(r2,.25,380,4500,.035,12),
}

GAINS={"transient":.70,"clang":.58,"crunch":.78,"sub":.85}
OFFSETS={"transient":0,"clang":0,"crunch":.001,"sub":0}
DESC={
 "transient":"Katana layer: sharp blade snap with a very short high-frequency swish.",
 "clang":"Katana layer: inharmonic steel clang around 1.15 kHz.",
 "crunch":"Katana layer: distorted midrange armor crunch and short crackles.",
 "sub":"Katana layer: punchy sub-bass thump dropping to 52 Hz, with small harmonics for audibility.",
}

def combine(p=(1,1,1,1), gains=(0,0,0,0), selection=None):
    out=B(.68)
    for i,k in enumerate(GAINS):
        src=(selection or layers)[k] if selection is None or k in selection else layers[k]
        y=shift(src,p[i]) if p[i]!=1 else src
        put(out,y,OFFSETS[k],GAINS[k]*10**(gains[i]/20))
    out=F(out,"highpass",25,2)
    return edges(out,.0006,.06)

# Randomized pre-rendered combinations and a broad deterministically sampled envelope.
VARIANTS=[
 ((1.000,1.000,1.000,1.000),(0,0,0,0)),
 ((.958,.975,.980,.986),(-.5,.4,-.3,0)),
 ((1.042,1.040,1.025,1.014),(.2,-.5,.3,-.2)),
 ((.982,1.020,.992,1.006),(-.8,-.2,.5,-.4)),
 ((1.023,.955,1.012,.978),(-.3,.3,-.8,.1)),
 ((1.012,1.008,.970,.995),(-.1,-.8,.1,-.6)),
]

def select(i):
    if i%2==0: return layers
    return dict(alt,sub=layers["sub"])

raw=[combine(p,g,select(i)) for i,(p,g) in enumerate(VARIANTS)]
test=np.random.default_rng(1313)
worst=max(np.max(np.abs(x)) for x in raw)
for _ in range(120):
    pp=test.uniform([.96,.96,.97,.985],[1.04,1.04,1.03,1.015])
    gg=test.uniform(-1,.2,4)
    worst=max(worst,np.max(np.abs(combine(pp,gg,select(_)))))
SCALE=10**(-1.8/20)/worst

for idx in (1,2):
  src=layers if idx==1 else alt
  for k,x in src.items():
    y=F(x*GAINS[k]*SCALE,"highpass",25,2)
    y=edges(y,.0006,.03)
    name=f"sfx_combat_katana_layer_{k}_{idx:02d}"
    sounds[name]=dict(x=y,desc=DESC[k]+(" Alternate texture." if idx==2 else "")+" Relative mix level is baked in.",event=HIT+"; play four layers together, instead of a full hit")

for i,x in enumerate(raw,1):
    p=VARIANTS[i-1][0]
    sounds[f"sfx_combat_katana_layered_hit_{i:02d}"]=dict(
      x=x*SCALE,
      desc=f"Pre-varied full katana hit; transient/clang/crunch/sub pitch {p[0]:.3f}/{p[1]:.3f}/{p[2]:.3f}/{p[3]:.3f}.",
      event=HIT+"; fallback single-clip pool, do not also play separate layers")

# ------------------------------------------------------------------ telegraphs
# Entry: (enemy description, proposed/implemented lookup key, spec attack name, implemented?)
maps={}
def A(enemy, keys): 
    return [(enemy,k.strip()) for k in keys.split(",")]

EV="OnEnemyAttackStarted(enemyId, attackId, telegraphColor)"

def seqwhite(d, notes, kind="bell", dec=.12):
    out=B(d)
    for i,(at,m) in enumerate(notes):
        put(out,bell(d-at,m,kind,dec),at,.72+.28*i/max(1,len(notes)-1))
    return out

def white(key,x,desc,entries,peak=-6):
    name=f"sfx_telegraph_white_{key}_01"
    maps[name]=("white",entries)
    add(name,x,peak,"White: "+desc,EV+" with white; "+"; ".join(e+": "+", ".join(k for ee,k in entries if ee==e) for e in dict.fromkeys(e for e,k in entries)),hp=850,fin=.001,fout=.035)

def red(key,x,desc,entries,peak=-4.5):
    name=f"sfx_telegraph_red_{key}_01"
    maps[name]=("red",entries)
    x=F(x,"lowpass",1500,6)
    x=np.tanh(1.5*U(x))
    x=F(x,"lowpass",1800,6)
    add(name,x,peak,"Red: "+desc,EV+" with red; "+"; ".join(e+": "+", ".join(k for ee,k in entries if ee==e) for e in dict.fromkeys(e for e,k in entries)),hp=110,fin=.002,fout=.045)

rt=np.random.default_rng(13200)

white("blade",seqwhite(.33,[(0,88),(.085,95)],"steel"),
 "broad rising steel chime, E6 to B6.",
 A("G1 Lian / Duelist","blade_1,blade_2")+A("Heptarch","blades")
 +A("Heptarch assistant","?heptarch_assist_duelist"))

white("robot_slash",seqwhite(.29,[(0,84),(.055,88),(.11,91)],"digital",.08),
 "quick three-step digital blade chime, C6, E6, G6.",
 A("R-1 Striker / R-6 Captain","slash_1,slash_2")+A("R-6 Captain","?command_slash_1,?command_slash_2"))

white("thrust",seqwhite(.27,[(0,91),(.045,98)],"glass",.07),
 "very short, narrow upward leap, G6 to D7, for fast thrusts and follow-ups.",
 A("G1 Lian / Duelist","thrust_1,thrust_2,thrust_3,thrust_4")
 +A("R-2 Lancer","long_thrust")+A("G8 Mireille","?M1a,?M1b,?M5c"))

x=seqwhite(.42,[(0,86),(.12,89),(.24,95)],"bell",.10)
x*= .78+.22*np.cos(2*np.pi*24*T(.42))
white("spin",x,"fluttering three-note rise, D6, F6, B6.",
 A("G1 Lian","?spin_1,?spin_2,?spin_3")+A("G8 Mireille","?M2a,?M2b,?M2c"))

x=B(.62)
put(x,bell(.18,85,"bell",.06),0,.65)
put(x,tone(.43,M(85),M(96),a=.06,dec=.7,harm=(1,.22,.06),curve=1.5), .17,.85)
white("delayed",x,"short opening ping, a brief hold, then a long rising glide from C-sharp 6 to C7.",
 A("G1 Lian / Duelist","blade_3,thrust_5")+A("R-1 Striker / R-6 Captain","delayed_cut")+A("R-6 Captain","?command_slash_3")
 +A("G5 Kaede","?K2c,?K6")+A("G8 Mireille","?M1c")
 +A("Heptarch","?blades_4"))

x=seqwhite(.32,[(0,90),(.10,99)],"steel",.10)
put(x,noise(rt,.022,4500,10000,.0005,.003),0,.22)
white("quick_draw",x,"dry high tick followed by a rising steel chime, F-sharp 6 to D-sharp 7.",
 A("G5 Kaede","?K1,?K2a,?K2b"))

x=B(.48)
put(x,tone(.29,M(88),M(93),a=.18,dec=1,harm=(1,.18)),0,.65)
put(x,seqwhite(.25,[(0,95),(.07,100)],"glass",.08),.22,.9)
white("teleport",x,"inward swelling glide into two high chimes, B6 to E7.",
 A("G5 Kaede","?K3,?K5"))

x=B(.44)
put(x,tone(.20,M(89),M(93),a=.008,dec=.4,harm=(1,.2),vib=.012,vr=22),0,.8)
put(x,tone(.25,M(93),M(98),a=.008,dec=.16,harm=(1,.2),vib=.012,vr=28),.17,.9)
white("ring",x,"wobbling circular glide in two rising steps, F6 to A6 to D7.",
 A("G6 Iris","?I1a,?I1b,?I1c"))

white("acrobat",seqwhite(.37,[(0,85),(.07,92),(.19,88+9)],"bell",.09),
 "bouncy rising chimes with an uneven gap, C-sharp 6, G-sharp 6, C-sharp 7.",
 A("G6 Iris","?I2a,?I2b,?I2c,?I4")+A("G4 Noa","?N2a,?N2b,?N6,?N7a,?N7b,?N8"))

white("brawler",seqwhite(.36,[(0,84),(.075,84),(.15,91)],"steel",.12),
 "double-tapped C6 followed by a rise to G6, with a heavier steel timbre.",
 A("G2 Rhea","?jab_1,?hook_2")+A("R-3 Gunner","carbine_shove")+A("G7 Vela","?V5")+A("R-4 Bulwark","?shield_bash"))

x=B(.68)
put(x,tone(.43,M(84),M(91),a=.025,dec=.8,harm=(1,.3,.1)),0,.8)
put(x,bell(.30,96,"glass",.12),.36,.9)
white("uppercut",x,"thick rising glide from C6 to G6, finishing on a C7 bell.",
 A("G2 Rhea","?uppercut,?overdrive_4"))

white("flurry",seqwhite(.32,[(0,87),(.06,91),(.12,94),(.18,99)],"bell",.065),
 "rapid four-note rising run, E-flat 6, G6, B-flat 6, E-flat 7.",
 A("G2 Rhea","?overdrive_1,?overdrive_2,?overdrive_3"))

x=B(.36)
put(x,tone(.12,M(93),M(96),a=.003,dec=.15,harm=(1,.15)),0,.8)
put(x,tone(.16,M(96),M(101),a=.003,dec=.12,harm=(1,.15)),.13,.9)
white("projectile",x,"two short rising electronic chirps, A6 to C7, then C7 to F7.",
 A("R-3 Gunner","aimed_shot,twin_1,twin_2")+A("G3 Astra","bolts")
 +A("G7 Vela","?T1,?T2")+A("Heptarch assistant","?heptarch_assist_conductor"))

x=B(.70)
put(x,tone(.69,M(86),M(98),a=.012,dec=1.2,harm=(1,.30,.12),vib=.003,vr=9),0,1)
white("lance",x,"continuous straight glass-like glide from D6 to D7.",
 A("G3 Astra","lance"))

x=seqwhite(.42,[(0,88),(.11,92),(.22,96),(.22,100)],"glass",.14)
white("prism",x,"splitting glass arpeggio, E6, G-sharp 6, then C7 and E7 together.",
 A("G7 Vela","?V1,?V2a,?V2b,?V3"))

x=seqwhite(.30,[(0,86),(.09,93)],"digital",.07)
put(x,noise(rt,.015,3000,9000,.0005,.002),0,.28)
put(x,noise(rt,.015,3500,9000,.0005,.002),.045,.22)
white("revolver",x,"two metallic hammer ticks and a rising bell pair, D6 to A6.",
 A("G4 Noa","?N1,?N2c,?N4b,?N5a,?N5b,?N7c,?N7d"))

x=B(.34)
put(x,bell(.25,89,"soft",.10),0,.48)
put(x,bell(.20,96,"glass",.09),.085,.85)
put(x,bell(.14,96,"soft",.06),.19,.35)
white("echo",x,"soft high rising pair, F6 to C7, with a faint repeated upper note.",
 A("G8 Mireille","?M1a_echo,?M1b_echo,?M1c_echo,?M2a_echo,?M2b_echo,?M2c_echo"),peak=-8)

x=B(.58)
for i,m in enumerate([88,89+3,96,101]):
    put(x,tone(.22,M(m),M(m+1),a=.015,dec=.12,harm=(1,.18),trem=.55,tr=32),i*.09,.8)
white("missile",x,"four pulsing upward chirps in a rising sequence.",
 A("Heptarch","?missiles"))

x=B(.50)
put(x,tone(.49,M(84),M(91),a=.018,dec=.65,harm=(1,.28,.12)),0,.8)
put(x,tone(.49,M(91),M(96),a=.025,dec=.65,harm=(1,.20)),0,.65)
put(x,bell(.23,96,"bell",.12),.25,.6)
white("giant_punch",x,"wide pair of rising chimes, C6/G6 gliding to G6/C7, for spectacle punches.",
 A("G3 Astra / G7 Vela Titan","punch,double")+A("Heptarch","punch")
 +A("Heptarch","?double_punch"))

# Red family: all fundamentals stay low and fall.
H=(1,.78,.62,.48,.36,.26,.18,.12)
def buzz(d,f0,f1=None,a=.006,dec=.5,trem=.25,rate=32,curve=1,vib=0,vr=0):
    t=T(d)
    x=tone(d,f0,f0 if f1 is None else f1,a=a,dec=dec,harm=H,curve=curve,vib=vib,vr=vr,trem=trem,tr=rate)
    return edges(x,.004,min(.035,d/3))

def redseq(d,parts):
    out=B(d)
    for i,(at,ln,f0,f1) in enumerate(parts):
        put(out,buzz(ln,f0,f1),at,.9 if i==0 else 1)
    return out

x=redseq(.53,[(0,.15,330,300),(.17,.12,270,245),(.30,.10,220,200),(.41,.12,180,150)])
red("charge",x,"accelerating harsh pulses stepping downward, E4 to about 150 Hz.",
 A("G1 Lian / Duelist","charge")+A("R-2 Lancer","lunging_stab")
 +A("G2 Rhea","?shoulder_ram")+A("Heptarch","charge")+A("R-4 Bulwark","?shield_charge"))

x=buzz(.50,300,190,dec=.7,trem=.5,rate=18)
put(x,.23*edges(sweep_noise(rt,.50,1100,450)*env(T(.50),.025,.3),.01,.06))
red("sweep",x,"continuous rough downward slide with a gritty midrange scrape.",
 A("G1 Lian / Duelist","sweep")+A("R-1 Striker / R-6 Captain","low_sweep")+A("R-6 Captain","?sweeping_order")
 +A("R-2 Lancer","spear_sweep")+A("G3 Astra / G7 Vela Titan","sweep"))

x=redseq(.55,[(0,.16,349,340),(.19,.16,277,270),(.37,.18,208,165)])
red("leap",x,"three distinct descending steps for attacks landing from above or onto a circle.",
 A("G1 Lian / Duelist","leap")+A("G6 Iris","?I3")+A("G8 Mireille","?M3"))

x=B(.64)
put(x,buzz(.27,233,220,dec=.8,trem=.2,rate=12),0,.9)
put(x,buzz(.33,175,130,dec=.6,trem=.2,rate=12),.29,1)
red("slam",x,"two long, heavy falling blasts, the lowest red warning.",
 A("G2 Rhea","?ground_slam")+A("R-4 Bulwark","?shield_slam")+A("G3 Astra / G7 Vela Titan","stomp")
 +A("Heptarch assistant","?heptarch_assist_brawler"))

x=redseq(.46,[(0,.10,315,280),(.12,.10,280,250),(.27,.19,220,175)])
red("grab",x,"short double clamp-like buzz followed by a lower falling buzz.",
 A("G2 Rhea","?grab")+A("G4 Noa","?N4a"))

x=B(.58)
for at,ln,f in [(0,.14,320),(.17,.11,285),(.31,.09,250),(.42,.16,210)]:
    put(x,buzz(ln,f,f*.94,trem=.45,rate=40),at,1)
red("trap",x,"tightening alarm pulses that close together while falling from about 320 Hz.",
 A("G6 Iris","?I5"))

x=B(.62)
t=T(.62)
x=buzz(.62,290,140,a=.11,dec=.8,trem=.35,rate=9,curve=.8)
red("gravity",x,"inward-swelling rough alarm that sinks continuously, for pulls and gravity wells.",
 A("G3 Astra","pull")+A("G7 Vela","?V4a"))

x=redseq(.52,[(0,.23,260,245),(.26,.26,195,165)])
put(x,.65*edges(sweep_noise(rt,.52,900,700,.8)*env(T(.52),.06,.35),.01,.08))
red("vent",x,"two falling buzzes over a mid-band pressure hiss.",
 A("G2 Rhea","?vent_burst")+A("FD2 steam vents","?FD2"))

x=buzz(.54,310,200,dec=.65,trem=.65,rate=11,vib=.025,vr=11)
red("shockwave",x,"slow wobbling falling alarm with deep pulsing.",
 A("G3 Astra / G7 Vela Titan","flick")+A("CR4 energy rings","?CR4"))

x=B(.76)
put(x,buzz(.30,337,285,dec=1,trem=.3,rate=24),0,.85)
put(x,buzz(.31,224,150,dec=.6,trem=.3,rate=24),.43,1)
red("area_slash",x,"falling buzz, a distinct silent gap, then a lower falling buzz.",
 A("G5 Kaede","?K4"))

x=buzz(.68,360,210,dec=1.2,trem=.18,rate=46,curve=1.8)
red("laser",x,"long sustained falling buzz that drops faster near the end.",
 A("Heptarch","laser"))

x=redseq(.35,[(0,.07,300,285),(.085,.07,265,250),(.17,.07,230,218),(.255,.095,196,170)])
red("volley",x,"four rapid, rough falling bursts.",
 A("G4 Noa","?N3")+A("G8 Mireille","?M4a,?M4b,?M4c"))

# ------------------------------------------------------------------ gear tear
rg=np.random.default_rng(13300)

x=B(.90); t=T(.90)
tension=tone(.90,180,310,a=.15,dec=2,harm=(1,.5,.35,.2),trem=.25,tr=13)
put(x,.38*tension,0)
put(x,.30*edges(sweep_noise(rg,.90,500,1800)*np.linspace(.1,1,len(t))**1.4,.02,.04))
put(x,.25*tone(.90,440,660,a=.2,dec=2,harm=(1,.15)),0)
put(x,.60*metal(rg,.17,720,.035),.50)
put(x,.45*crunch(rg,.15,400,3000,.025,5),.50)
for at in [.61,.69,.76,.82,.865]:
    put(x,.28*metal(rg,.035,rg.uniform(900,1700),.009),at)
add("sfx_boss_gear_tear_tension_01",x,-7,
 "Astral threads tighten; metal clamps shut at 0.50 s, then armor fasteners ratchet until the tear. Ends at 0.90 s.",
 "OnBossGearTearStarted(bossId, gearId)")

def gear_tear(seed,heavy=False):
 r=np.random.default_rng(seed)
 d=1.05; out=B(d)
 put(out,.70*transient(r))
 put(out,1.0*sub(.65,100 if not heavy else 88,48 if not heavy else 44,.14),0)
 put(out,.72*crunch(r,.35,350,5500,.085,18))
 tear=sweep_noise(r,.38,3200,750,.85)
 tt=T(.38)
 grains=.35+.65*(.5+.5*np.sin(2*np.pi*np.cumsum(np.linspace(82,43,len(tt)))/SR))**2
 put(out,.72*edges(np.tanh(2*tear)*grains*np.exp(-tt/.20),.002,.08),0)
 put(out,.55*metal(r,.65,680 if heavy else 820,.17),0)
 for k,at in enumerate([.075,.13,.19,.26,.34,.44,.55,.67,.79,.90]):
   put(out,(.36-.025*k)*metal(r,.13,r.uniform(650,1400) if heavy else r.uniform(1000,2300),r.uniform(.018,.045)),at+r.uniform(-.008,.008))
 for k in range(12):
   at=r.uniform(.03,.43)
   put(out,.13*noise(r,.025,3500,11000,.0005,.004),at)
 return out

add("sfx_boss_gear_tear_01",gear_tear(13301),-2.0,
 "Mechanical gear and armor ripped free: metal snap, jagged tearing, 48 Hz thump, sparks and scattering armor parts.",
 "OnBossGearTear(bossId, gearId); final sector-boss deathblow only")
add("sfx_boss_gear_tear_heavy_01",gear_tear(13302,True),-2.0,
 "Heavy gear-tear for gauntlets, furnace armor and Titan plates; lower plates, 44 Hz thump and scattering metal.",
 "OnBossGearTear(bossId, gearId), Rhea G2, Astra G3 and Vela G7")

x=B(.42)
put(x,.65*metal(rg,.16,560,.035))
put(x,.40*crunch(rg,.14,400,2800,.025,6))
put(x,.38*metal(rg,.18,880,.04),.075)
put(x,.30*bell(.32,76,"soft",.12),.09)
put(x,.23*bell(.27,83,"soft",.12),.14)
add("sfx_boss_gear_refit_01",x,-7,
 "Stolen gear locks onto the hero equipment: two mechanical latches and a soft midrange confirmation.",
 "OnBossGearAcquired(bossId, gearId), once")

# ------------------------------------------------------------------ scrap intake
def intake(seed,f0=440,f1=660,d=.54,full=False):
 r=np.random.default_rng(seed)
 out=B(d); t=T(.40)
 # Granular magnetic pull, rising continuously; fragments arrive at 0.40 s.
 air=sweep_noise(r,.40,650,2400 if full else 1800,.65)
 grain=.65+.35*np.sin(2*np.pi*np.cumsum(np.linspace(15,39,len(t)))/SR)**2
 shape=np.sin(np.pi*.5*np.clip(t/.34,0,1))**1.5
 shape*=np.clip((.40-t)/.045,0,1)
 put(out,.48*edges(air*grain*shape,.025,.025))
 glide=np.sin(2*np.pi*np.cumsum(f0*(f1/f0)**(t/.40))/SR)
 put(out,.48*edges((glide+.15*np.sin(2*np.pi*np.cumsum(2*f0*(f1/f0)**(t/.40))/SR))*(.18+.82*shape)*(np.sin(np.pi*np.clip((t+.015)/.415,0,1))**.5),.025,.035))
 put(out,.55*tone(d-.40,f1,f1,a=.008,dec=.055,harm=(1,.12)),.40)
 put(out,.16*noise(r,.035,2200,5500,.0008,.004),.40)
 put(out,.12*metal(r,.05,1800,.009),.402)
 if full:
   put(out,.23*tone(d-.40,f1*1.5,f1*1.5,a=.01,dec=.06),.40)
 return out

for i,(a,b) in enumerate([(440,660),(392,587.33),(466.16,698.46)],1):
 add(f"sfx_world_scrap_intake_{i:02d}",intake(13400+i,a,b),-11,
 "Soft granular magnetic pull with a rising midrange tone; faint arrival tick at 0.40 s. No opening clink.",
 "OnScrapIntake(sourceId, amount, kind), kind = Enemy; once per nonzero reward",hp=280,fin=.012,fout=.035)

add("sfx_world_scrap_intake_cache_01",intake(13410,392,587.33,.62,True),-9.5,
 "Fuller scrap intake for caches and bonuses: wider granular pull and a soft two-tone arrival at 0.40 s.",
 "OnScrapIntake(sourceId, amount, kind), kind = Cache, SquadClear or ProgressionBonus",hp=280,fin=.012,fout=.035)

x=intake(13420,330,495,.55,True)
put(x,.20*crunch(rg,.12,500,2200,.025,5),.40)
add("sfx_boss_gear_intake_01",x,-9,
 "Heavier boss-gear pull into the astral hand, with a soft metallic seat at 0.40 s; gives no XP.",
 "OnScrapIntake(sourceId, amount, kind), kind = BossGear",hp=220,fin=.012,fout=.035)

x=intake(13430,330,440,.58,True)
t=T(.45)
put(x,.28*edges(tone(.45,220,300,a=.04,dec=.5,harm=(1,.45,.2),trem=.4,tr=18),.02,.08),0)
put(x,.30*metal(rg,.15,620,.03),.40)
add("sfx_world_printer_intake_01",x,-9,
 "Printer draws the stolen gear in: low motor flutter under a rising magnetic pull, closing with a soft latch at 0.40 s.",
 "FlowEvents.OnPrinterStarted(printerId), at the start of the free printer animation",hp=160,fin=.012,fout=.035)

# ------------------------------------------------------------------ write
def main():
 outdir=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
 os.makedirs(outdir,exist_ok=True)
 rows=[]
 script=os.path.basename(__file__)
 for name,s in sounds.items():
   sf.write(os.path.join(outdir,name+".wav"),s["x"],SR,subtype="PCM_24")
   event=s["event"]
   if name in maps:
     color,entries=maps[name]
     groups={}
     for e,k in entries:
       label=f"\x60{k[1:]}\x60 (proposed)" if k.startswith("?") else f"\x60{k}\x60"
       groups.setdefault(e,[]).append(label)
     event=f"\x60{EV}\x60, {color}; "+"; ".join(e+": "+", ".join(v) for e,v in groups.items())
     if name=="sfx_telegraph_white_giant_punch_01":
       event += "; defer to OnGiantPunchSlowMoStarted, once per punch"
     if name=="sfx_telegraph_red_vent_01":
       event += "; FD2 uses OnHazardStateChanged(hazardId, Warning, cycle index)"
     if name=="sfx_telegraph_red_shockwave_01":
       event += "; CR4 uses OnEnergyRingWarning(ringId)"
   rows.append(f"| {name}.wav | {len(s['x'])/SR:.3f} s | {s['desc']} | {event} | no | procedural, generated by {script}, original work |")

 text=f"""# Layered katana hits, distinct telegraphs, gear-tear and scrap intake — set 13, 2027-01-01

{len(sounds)} original procedural sounds. All files are 48 kHz, 24-bit PCM, mono WAV. No third-party samples, voices, AI music or music were used. Design source: GDD v0.6.5 and the boss and Sector 1 specs in docs/design/.

| File | Duration | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- |
"""+"\n".join(rows)+f"""

## Katana layers

Use either the four separate layers or one pre-varied full hit, never both. Layer relative levels are baked into the files. Start transient, clang and sub at 0 ms and crunch at 1 ms. Variant 02 of the upper three layers is an alternate texture; all combinations use sub 01. The pre-varied hits 01, 03 and 05 use layer set 01; 02, 04 and 06 use layer set 02. See the set 13 section of unity-audio-integration.md for randomization and combo escalation.

## Telegraphs and rewards

White warnings are bright rising chimes above 850 Hz. Red warnings are low, harsh falling alarms. Keep telegraph pitch fixed at 1.00. Each listed attack key is the stable hit or move identifier; the table above marks identifiers that are proposed because the local Unity snapshot does not define them.

Gear-tear follows GDD §2.2 and applies only to mechanical gear and armor. Scrap intake follows GDD §2.1: the fragments arrive after 0.40 s. The current printer reshapes stolen gear without consuming scrap, so the printer sound accompanies that animation.

## Regeneration

Run \x60Assets/_Game/Audio/.venv/bin/python {script}\x60 (Python 3 with numpy, scipy and soundfile). The script is standalone and writes into its own folder, or into the folder passed as its first argument. Seeded generation is repeatable. These sounds have been checked by measurement and still need a listening pass in game.
"""
 with open(os.path.join(outdir,"README.md"),"w") as f: f.write(text)

if __name__=="__main__":
 main()
