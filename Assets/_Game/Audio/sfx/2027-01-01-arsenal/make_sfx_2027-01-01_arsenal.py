#!/usr/bin/env python3
"""Robot arsenal set: original procedural SFX for docs/design/robot-arsenal-spec.md (GDD v0.7.0).
No third-party samples, no voices, no music.
Usage: python make_sfx_2027-01-01_arsenal.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal
SEED=24000
P="(proposed)"
# ---- shared synthesis helpers (from the set 7 generator) ----
SR = 48000
rng = np.random.default_rng(SEED)

def midi(n):
    return 440.0 * 2 ** ((n - 69) / 12)

def N(d):
    return int(round(d * SR))

def T(d):
    return np.arange(N(d)) / SR

def U(d):
    return np.linspace(0, 1, N(d))

def filt(x, kind, f, order=3):
    return signal.sosfilt(signal.butter(order, f, btype=kind, fs=SR, output="sos"), x)

def noise(d, lo, hi):
    x = filt(rng.standard_normal(N(d)), "bandpass", [lo, hi], 2)
    return x / (np.std(x) + 1e-12)

def put(dst, x, at=0.0, g=1.0):
    i = N(at)
    n = min(len(x), len(dst) - i)
    if n > 0:
        dst[i:i+n] += g * x[:n]

def ad(d, a=.003, dec=.1):
    t = T(d)
    attack = np.sin(.5 * np.pi * np.minimum(t / a, 1)) ** 2
    end = np.minimum((d - t) / min(.015, d / 4), 1)
    return attack * np.exp(-t / dec) * np.clip(end, 0, 1)

def tone(d, m, a=.003, dec=.1, harm=(1, .25, .08), end=None):
    t = T(d)
    f0 = midi(m)
    f1 = midi(m if end is None else end)
    f = f0 * (f1 / f0) ** (t / d)
    ph = 2 * np.pi * np.cumsum(f) / SR
    return sum(h * np.sin((k+1) * ph) for k, h in enumerate(harm)) * ad(d, a, dec)

def sweep_noise(d, centers, width=.55):
    u = U(d)
    pos = np.linspace(0, 1, len(centers))
    bands = [noise(d, max(40, c * 2 ** -width), min(18000, c * 2 ** width)) for c in centers]
    x = bands[0].copy()
    for j in range(len(centers)-1):
        w = np.clip((u-pos[j]) / (pos[j+1]-pos[j]), 0, 1)
        mask = (u >= pos[j]) & (u <= pos[j+1])
        x[mask] = (np.cos(.5*np.pi*w[mask]) * bands[j][mask] +
                   np.sin(.5*np.pi*w[mask]) * bands[j+1][mask])
    return x

def swell(d, peak=.4):
    u = U(d)
    x = np.where(u < peak, np.sin(.5*np.pi*u/peak), np.cos(.5*np.pi*(u-peak)/(1-peak)))
    return x ** 2

def pnoise(d, lo, hi, tilt=0):
    n = N(d)
    f = np.fft.rfftfreq(n, 1/SR)
    ff = np.maximum(f, 1)
    shape = 1 / np.sqrt(1+(lo/ff)**8) / np.sqrt(1+(ff/hi)**8)
    shape *= (ff/500) ** tilt
    shape[0] = 0
    X = np.fft.rfft(rng.standard_normal(n)) * shape
    x = np.fft.irfft(X, n=n)
    return x / (np.std(x)+1e-12)

def q(f, d):
    return round(f*d)/d

def room(x, amount=.12, length=.35, cutoff=3500):
    d = min(length, len(x)/SR)
    ir = noise(d, 180, cutoff) * np.exp(-T(d)/(d/5))
    ir[:N(.006)] *= np.linspace(0, 1, N(.006))
    wet = signal.fftconvolve(x, ir)[:len(x)]
    wet *= (np.std(x) / (np.std(wet)+1e-12)) if np.std(wet) else 0
    return x + amount * wet

sounds = []
def add(name, x, peak, desc, event, loop=False):
    sounds.append((name, np.asarray(x, dtype=float), peak, desc, event, loop))

def metal(d, base, dec=.15, bright=1.0):
    t=T(d); x=np.zeros(N(d))
    for k,(r,a) in enumerate([(1,1),(1.506,.55),(2.017,.42),(2.713,.25*bright),(3.61,.16*bright)]):
        x += a*np.sin(2*np.pi*base*r*t+rng.uniform(0,.5))*ad(d,.0015,dec/(1+.18*k))
    return x

def glide(d, points, harm=(1,.3,.1)):
    t=T(d); u=t/d
    f=np.exp(np.interp(u,np.linspace(0,1,len(points)),np.log(points)))
    ph=2*np.pi*np.cumsum(f)/SR
    return sum(a*np.sin((k+1)*ph) for k,a in enumerate(harm))

def grains(d, count, lo, hi, dec=.5, at_rise=False):
    x=np.zeros(N(d))
    for _ in range(count):
        at=float(rng.uniform(.01,max(.02,d-.06)))
        gd=float(rng.uniform(.025,.055))
        amp=float(rng.uniform(.3,1))*(np.sin(np.pi*at/d) if at_rise else np.exp(-at/dec))
        put(x,noise(gd,lo,hi)*ad(gd,.003,gd/4),at,amp)
    return x

def sub(d, start=63, end=43, hold=.12, dec=.30):
    t=T(d)
    f=end+(start-end)*np.exp(-t/.075)
    x=np.sin(2*np.pi*np.cumsum(f)/SR)
    e=np.sin(.5*np.pi*np.minimum(t/.004,1))**2
    e *= np.where(t<hold,1,np.exp(-np.maximum(t-hold,0)/dec))
    e *= np.clip((d-t)/.08,0,1)
    return np.tanh(1.35*x*e)/np.tanh(1.35)

def clear_mud(x, db=-7):
    A=10**(db/40); w=2*np.pi*220/SR; alpha=np.sin(w)/(2*.8)
    b=np.array([1+alpha*A,-2*np.cos(w),1-alpha*A])
    a=np.array([1+alpha/A,-2*np.cos(w),1-alpha/A])
    return signal.lfilter(b/a[0],a/a[0],x,axis=0)

def impact(d, heavy=1.0, metallic=650):
    x=np.zeros(N(d))
    put(x,sub(d,64,42 if heavy>1 else 45,hold=.10+.06*heavy,dec=.22+.13*heavy),0,.85)
    crack=noise(d,700,6500)*ad(d,.002,.035)
    body=noise(d,500,2400)*ad(d,.004,.18+.05*heavy)
    armor=metal(d,metallic,.28+.08*heavy)
    upper=np.zeros(N(d))
    put(upper,np.tanh(.45*crack),0,.32)
    put(upper,np.tanh(.45*body),0,.48)
    put(upper,armor/max(np.max(abs(armor)),1e-9),0,.40)
    debris=grains(d,int(12+8*heavy),800,5000,dec=.35+.1*heavy)
    put(upper,np.tanh(.25*debris),0,.16)
    x+=upper*(2.2 if heavy<1.3 else 2.5)
    return x

def whoosh(d, centers, peak_at=.4, width=.5):
    """Air whoosh with nothing below 250 Hz."""
    return filt(sweep_noise(d, centers, width) * swell(d, peak_at), "highpass", 250, 4)

def norm(x):
    return x / (np.max(np.abs(x)) + 1e-12)

SHORT_FADE = set()

def finish(name,x,peak,loop):
    x=np.asarray(x,dtype=float).copy()
    if loop:
        x-=np.mean(x,axis=0)
        return x/np.max(np.abs(x))*10**(peak/20)
    x=filt(x,"highpass",32,3)
    fi=min(N(.0015),len(x)//8)
    fo=min(N(.06),len(x)//5)
    if name in SHORT_FADE:
        fo=N(.015)
    e=np.ones(len(x))
    e[:fi]=np.sin(np.linspace(0,np.pi/2,fi))**2
    e[-fo:]=np.cos(np.linspace(0,np.pi/2,fo))**2
    x*=e if x.ndim==1 else e[:,None]
    x[0]=0;x[-1]=0
    return x/np.max(np.abs(x))*10**(peak/20)

def write_all(outdir, readme_text):
    os.makedirs(outdir,exist_ok=True)
    script=os.path.basename(__file__)
    rows=[]
    for name,x,peak,desc,event,loop in sounds:
        y=finish(name,x,peak,loop)
        sf.write(os.path.join(outdir,name+".wav"),y,SR,subtype="PCM_24")
        ch="mono" if y.ndim==1 else "stereo"
        rows.append(f"| {name}.wav | {len(y)/SR:.3f} s | {ch} | {desc} | {event} | {'yes' if loop else 'no'} | procedural, generated by {script}, original work |")
    with open(os.path.join(outdir,"README.md"),"w") as fh:
        fh.write(readme_text.replace("{ROWS}","\n".join(rows)).replace("{COUNT}",str(len(sounds))).replace("{SCRIPT}",script))


def band(x,lo=None,hi=None):
    """Zero-phase spectral band limiting."""
    f=np.fft.rfftfreq(len(x),1/SR)
    h=np.ones(len(f))
    if lo: h/=np.sqrt(1+(lo/np.maximum(f,1e-9))**8)
    if hi: h/=np.sqrt(1+(f/hi)**8)
    h[0]=0
    return np.fft.irfft(np.fft.rfft(x)*h,n=len(x))

def bell(d,f,dec=.2):
    t=T(d)
    x=sum(a*np.sin(2*np.pi*f*r*t)*np.exp(-t/(dec/k)) for r,a,k in [(1,1,1),(2,.25,1.8),(3,.08,2.6)])
    return x*np.sin(.5*np.pi*np.minimum(t/.008,1))**2*np.clip((d-t)/min(.03,d/4),0,1)

def clack(f=900,d=.10):
    return .55*metal(d,f,.025,.8)+.35*noise(d,700,4500)*ad(d,.002,.012)

def env(d,points):
    a=np.array(points,dtype=float)
    return np.interp(T(d),a[:,0],a[:,1])

S="OnEnemyAttackStarted(enemyId, attackId, telegraphColor)"
A="OnEnemyAttackActive(enemyId, attackId)"


import json
META=[]
tier=""

# ---- robot arsenal set ----
META=[]
tier=""
def z(d): return np.zeros(N(d))

PEAK={"loop":-24,"layer":-13,"tell":-12,"active":-9,"reflect":-7,"impact":-4,"tick":-14,"lock":-9}

def cue(name,x,desc,event,group,kind,aid=None,loop=False,spec_id=True):
    pk=PEAK[kind]
    if name=="robot_glyph_charge_01": pk=-19  # keep the red trap alarm clear (worst active window)
    add(name,np.asarray(x,float),pk,desc,event,loop)
    META.append(dict(name=name,tier=tier,desc=desc,event=event,group=group,kind=kind,
                     aid=aid or name.removesuffix("_01").removesuffix("_loop"),loop=loop,
                     duration=len(x)/SR,spec_id=spec_id))

def fm(d,points,ratio=1.41,index=2.,dec=.15,attack=.004):
    t=T(d);u=t/d
    f=np.exp(np.interp(u,np.linspace(0,1,len(points)),np.log(points)))
    ph=2*np.pi*np.cumsum(f)/SR
    return np.sin(ph+index*np.exp(-t/max(dec*1.5,.01))*np.sin(ratio*ph))*ad(d,attack,dec)

def glide(d, points, harm=(1,.3,.1)):
    t=T(d); u=t/d
    f=np.exp(np.interp(u,np.linspace(0,1,len(points)),np.log(points)))
    ph=2*np.pi*np.cumsum(f)/SR
    return sum(a*np.sin((k+1)*ph) for k,a in enumerate(harm))

def band(x,lo=None,hi=None):
    f=np.fft.rfftfreq(len(x),1/SR)
    h=np.ones(len(f))
    if lo: h/=np.sqrt(1+(lo/np.maximum(f,1e-9))**8)
    if hi: h/=np.sqrt(1+(f/hi)**8)
    h[0]=0
    return np.fft.irfft(np.fft.rfft(x)*h,n=len(x))

def metal(d, base, dec=.15, bright=1.0):
    t=T(d); x=np.zeros(N(d))
    for k,(r,a) in enumerate([(1,1),(1.506,.55),(2.017,.42),(2.713,.25*bright),(3.61,.16*bright)]):
        x += a*np.sin(2*np.pi*base*r*t+rng.uniform(0,.5))*ad(d,.0015,dec/(1+.18*k))
    return x

def click(d=.05,lo=1800,hi=7000,dec=.006):
    return noise(d,lo,hi)*ad(d,.0006,dec)

def norm(x): return x/(np.max(np.abs(x))+1e-12)

def whoosh(d, centers, peak_at=.4, width=.5):
    return filt(sweep_noise(d, centers, width) * swell(d, peak_at), "highpass", 250, 4)

def refl(d,points,ratio,index,air,dec=.13,mod=0,crackle=0):
    """Set 22 reflection family."""
    x=.65*fm(d,points,ratio,index,dec)
    x+=.7*norm(whoosh(d,air,.32,.5))
    put(x,.3*noise(.035,2500,9000)*ad(.035,.002,.008),0)
    if mod: x*=1-.35*(.5+.5*np.sin(2*np.pi*mod*T(d)))
    if crackle: x+=crackle*norm(grains(d,14,1800,9000,.15))
    return band(x,220,12000)

def sub(d, start=63, end=43, hold=.12, dec=.30):
    t=T(d)
    f=end+(start-end)*np.exp(-t/.075)
    x=np.sin(2*np.pi*np.cumsum(f)/SR)
    e=np.sin(.5*np.pi*np.minimum(t/.004,1))**2
    e *= np.where(t<hold,1,np.exp(-np.maximum(t-hold,0)/dec))
    e *= np.clip((d-t)/.08,0,1)
    return np.tanh(1.35*x*e)/np.tanh(1.35)

# Periodic (seamless) loop helpers: every component completes whole cycles in d.
def pnoise(d, lo, hi, tilt=0):
    n=N(d); f=np.fft.rfftfreq(n,1/SR); ff=np.maximum(f,1)
    shape=1/np.sqrt(1+(lo/ff)**8)/np.sqrt(1+(ff/hi)**8)
    shape*=(ff/500)**tilt; shape[0]=0
    ph=rng.uniform(0,2*np.pi,len(f))
    x=np.fft.irfft(shape*np.exp(1j*ph),n=n)
    return x/(np.std(x)+1e-12)

def q(f,d): return round(f*d)/d

def psine(d,f,ph=0.0): return np.sin(2*np.pi*q(f,d)*T(d)+ph)

def plfo(d,rate,depth,ph=0.0): return 1-depth*(.5+.5*np.sin(2*np.pi*q(rate,d)*T(d)+ph))

def pulse_train(d, rate, width, shape_hz=None):
    """Periodic train of short pulses at an integer-cycle rate."""
    t=T(d); r=q(rate,d)
    ph=(t*r)%1.0
    p=np.exp(-ph/(width*r))
    if shape_hz: p*=np.sin(2*np.pi*q(shape_hz,d)*t)
    return p-np.mean(p)

def telegraph_notch(x, depth_db=-14):
    """Circular (zero-phase, seam-preserving) reduction of 150-5200 Hz in loops."""
    f=np.fft.rfftfreq(len(x),1/SR)
    g=np.full(len(f),float(depth_db))
    a=f<150; g[a]=depth_db*(f[a]/150)**2*0  # keep lows
    a=(f>=90)&(f<150); g[a]=depth_db*(f[a]-90)/60
    g[f<90]=0
    a=(f>5200)&(f<6500); g[a]=depth_db*(1-(f[a]-5200)/1300)
    g[f>=6500]=0
    g[f>15000]=-12
    return np.fft.irfft(np.fft.rfft(x)*10**(g/20),n=len(x))

ROBOT="SFX/SFX_Enemy/SFX_Enemy_Robot"
TEL="SFX/SFX_Telegraph"
PARRY="SFX/SFX_Combat/SFX_Parry"
HITG="SFX/SFX_Combat/SFX_Hit"
S="OnEnemyAttackStarted"
A="OnEnemyAttackActive"
PR="OnParryResolved"

# ======================= MVP 1: Shardline Edge =======================
tier="MVP 1: Shardline Edge (energy blade)"
d=2.0
x=(.55*pnoise(d,6500,11000)*plfo(d,3,.35)+.25*pnoise(d,11000,15000)*plfo(d,7,.5)
   +.18*psine(d,7200)*plfo(d,2,.4)+.10*psine(d,9630,1.1)*plfo(d,5,.6))
x+= .05*pulse_train(d,11,.004)*pnoise(d,7000,13000)
cue("robot_eblade_idle_loop",telegraph_notch(x,-10),
 "Shardline Edge idle: 2.00 s quiet high electrical shimmer and faint crackle above 6.5 kHz. Deliberately not a low musical hum (spec §1).",
 "Robot spawn/enable for r1_striker, r1_sidearm and R-6 Captain (proposed); stop on shutdown, death or reset; limit to robots within 12 m (proposed, as for the saw)",
 ROBOT,"loop",loop=True,spec_id=False)

def ezip(d,f0,f1,clickf=2600,tail=.5):
    x=z(d)
    put(x,click(.03,2200,8000,.004),0,.9)
    put(x,metal(.05,clickf,.012,.6),0,.35)
    zz=fm(d,[f0,f1,f1*.8],ratio=2.0,index=1.6,dec=d*tail,attack=.004)
    zz+=.45*norm(whoosh(d,[f0*.8,f1,f1*1.3,f0],.3,.45))
    put(x,zz,.004,1.0)
    return band(x,300,14000)

cue("robot_eblade_swing_01",ezip(.26,1800,4200,2600),"Shardline Edge swing 1: dry electronic zip rising over a short mechanical click.",
 f"{A}, r1_striker / r1_sidearm / R-6 Captain, slash_1",ROBOT,"active")
cue("robot_eblade_swing_02",ezip(.28,3600,1900,3000,.45),
 "Shardline Edge swing 2: dry electronic zip falling back, with a short mechanical click.",
 f"{A}, r1_striker / r1_sidearm / R-6 Captain, slash_2",ROBOT,"active")
cue("robot_eblade_swing_03",ezip(.25,2100,5200,2800,.4),"Shardline Edge swing 3: quick high electronic zip and click.",
 f"{A}, r1_striker / r1_sidearm / R-6 Captain, low_sweep (proposed reuse)",ROBOT,"active")
d=.36;x=ezip(d,1200,3400,1900,.7); put(x,.5*fm(.18,[900,1500],1.5,2.2,.08),.02)
cue("robot_eblade_swing_heavy_01",x,"Shardline Edge delayed cut: heavier, longer electronic zip with a lower body and the mechanical click.",
 f"{A}, r1_striker / r1_sidearm / R-6 Captain, delayed_cut",ROBOT,"active")

d=.32;x=z(d)
put(x,click(.02,3000,11000,.003),0,1)
put(x,metal(d,1850,.07,1.2),0,.55)
put(x,metal(d,2930,.05,1.0),.002,.35)
put(x,fm(.16,[3200,1400],2.7,3.0,.05),0,.6)
put(x,norm(grains(.24,10,3000,11000,.08)),.01,.25)
cue("robot_eblade_clash_01",band(x,500,15000),"Shardline Edge clash (proposed): hard ceramic-edged energy crack, short bright ring and a spray of crackle.",
 f"{PR}(result = Normal or Perfect), hero parries a Shardline Edge attack: slash_1, slash_2, delayed_cut (proposed). Layer with the shared parry, or replace it (proposed)",PARRY,"reflect",spec_id=False)

# ======================= MVP 2: Longspur Projector =======================
tier="MVP 2: Longspur Projector (plasma rifle)"
d=.07;x=z(d)
put(x,click(.012,3500,9000,.0018),0,1)
put(x,fm(.05,[2600,3100],3.1,.8,.012),0,.5)
cue("robot_plasma_sight_tick_01",band(x,1500,14000),"Longspur sight-sweep tick (proposed): tiny dry electronic tick while the red dashed sight sweeps.",
 f"{S}, red, r3_gunner rifle_beam, repeated every 6f (0.10 s) (proposed) during frames 0-42 (0-0.70 s); stop at frame 42",
 ROBOT,"tick",spec_id=False)

d=.16;x=z(d)
put(x,metal(.06,1500,.015,.7),0,.7)
put(x,click(.015,2000,7000,.003),0,.5)
put(x,fm(.13,[520,520],1.0,.6,.05),.012,.8)
put(x,fm(.09,[780,760],1.0,.4,.04),.05,.45)
cue("robot_plasma_beam_lock_01",band(x,250,12000),"Longspur lock-on cue (proposed): mechanical latch clack and a short steady two-part lock tone, clearly not a chime or alarm.",
 f"Fires off the 60 Hz startup clock at frame 42 (0.70 s after OnEnemyAttackStarted), r3_gunner rifle_beam, when the sight locks into the solid red lane; exactly 0.50 s (30 frames) before the beam on {A} at frame 72",
 ROBOT,"lock",spec_id=False)

d=1.0;u=U(d)
x=(.6*glide(d,[300,520,900],(1,.35,.15))+.35*norm(sweep_noise(d,[500,900,1600,2600],.5)))*(.15+.85*u**1.4)
x*=1-.25*(.5+.5*np.sin(2*np.pi*18*T(d)))
put(x,click(.02,2000,6000,.004),0,.4)
cue("robot_plasma_charge_01",band(x,180,12000),"Longspur plasma bolt charge: rising capacitor whine with a light flutter, ending at the firing frame.",
 f"{S}, white, r3_gunner aimed_shot (Plasma bolt), startup 60f (1.00 s); layer under sfx_telegraph_white_projectile_01; stop on {A} or interruption",
 ROBOT,"layer")

d=1.2;t=T(d);u=U(d)
f=np.where(t<.7,140+90*(t/.7),230+40*((t-.7)/.5))
x=sum(a*np.sin(2*np.pi*np.cumsum(f*(k+1))/SR) for k,a in enumerate([1,.5,.3,.18]))
x*= (.2+.8*u**1.2)
x*= np.where(t<.7, 1-.3*(.5+.5*np.sin(2*np.pi*9*t)), 1.0)
x+= .25*norm(sweep_noise(d,[300,500,800,1100],.6))*u
put(x,click(.02,1500,5000,.004),0,.35)
cue("robot_plasma_beam_charge_01",band(x,90,6000),"Longspur beam charge: low capacitor drone that climbs while the sight sweeps (0-0.70 s), then holds steadier through the 0.50 s lock. Cosmetic layer under the red alarm.",
 f"{S}, red, r3_gunner rifle_beam, startup 72f (1.20 s); layer under sfx_telegraph_red_laser_01; stop on {A} or interruption",
 ROBOT,"layer")

d=.38;x=z(d)
put(x,fm(d,[1500,700,380],1.5,2.5,.09),0,1)
put(x,norm(whoosh(d,[2500,1400,700],.08,.5)),0,.4)
put(x,click(.02,2500,8000,.003),0,.5)
cue("robot_plasma_rifle_fire_01",band(x,200,13000),"Longspur plasma bolt fire: compact electric discharge snapping downward.",
 f"{A}, r3_gunner aimed_shot (Plasma bolt), firing frame",ROBOT,"active")

d=.60;t=T(d)
sus=np.clip(t/.01,0,1)*np.clip((.20+.12-t)/.12,0,1)
beam=(glide(d,[190,180,170],(1,.6,.4,.25,.15))+.5*norm(pnoise(d,900,5000))*0)*sus
beam+= .35*noise(d,1200,6000)*sus
beam*= 1-.2*(.5+.5*np.sin(2*np.pi*70*t))
x=beam
put(x,fm(.12,[900,400],1.41,3,.04),0,.8)
put(x,sub(.4,70,45,.05,.12),0,.5)
put(x,norm(grains(.25,8,2000,8000,.1)),.2,.15)
cue("robot_plasma_beam_fire_01",band(x,40,13000),"Longspur beam fire: hard ignition crack, a straight sustained beam for the 12 active frames (0.20 s), then a short crackling tail.",
 f"{A} to end of active frames, r3_gunner rifle_beam (12f, 0.20 s); stop on OnEnemyAttackEnded",ROBOT,"active")

# ======================= MVP 3: plasma pistols =======================
tier="MVP 3: Flickerpump P35 sidearm and Skipjack Pair (plasma pistols)"
d=.11;x=z(d)
put(x,glide(.10,[1760,2350],(1,.15))*ad(.10,.002,.035),0,1)
put(x,click(.008,4000,10000,.0015),0,.35)
cue("robot_plasma_pistol_tell_01",band(x,850,14000),"Plasma pistol per-shot warning blip: very short bright rising chirp in the white language (high and rising), quieter than the primary white chime.",
 f"{S}, white, each pistol shot: sidearm_1-3 and twinpistols_1-4; cosmetic layer under the primary white warning (proposed: sfx_telegraph_white_projectile_01)",
 TEL,"tell")

def pshot(d,f0,f1,body):
    x=z(d)
    put(x,fm(d,[f0,f1,f1*.7],1.9,2.8,.05),0,1)
    put(x,metal(.05,body,.012,.6),0,.35)
    put(x,click(.012,3000,9000,.002),0,.6)
    return band(x,250,14000)
cue("robot_plasma_pistol_fire_01",pshot(.20,1900,650,1100),"Plasma pistol shot 1: short boxy plasma pop with a metallic vent tick.",
 f"{A}, sidearm_1 or twinpistols_1 (firing frame)",ROBOT,"active")
cue("robot_plasma_pistol_fire_02",pshot(.20,2100,720,1250),"Plasma pistol shot 2: slightly higher plasma pop variant.",
 f"{A}, sidearm_2 or twinpistols_2 (firing frame)",ROBOT,"active")
cue("robot_plasma_pistol_fire_03",pshot(.21,1750,600,1000),"Plasma pistol shot 3: slightly lower plasma pop variant; reuse for twinpistols_4.",
 f"{A}, sidearm_3, twinpistols_3 or twinpistols_4 (firing frame)",ROBOT,"active")

# Removed robot_plasma_reflect_01: every default plasma reflect uses set 22 gunner_shot_reflect_01.
# Keep the random sequence of the later sounds unchanged by rendering the old variant and discarding it.
_discard = refl(.36,[800,2400,1300],.5,2.8,[1000,3200,6500,2000],.10)

d=.30;x=z(d)
put(x,click(.015,2500,9000,.003),0,.8)
put(x,fm(.2,[1300,500],2.3,2.5,.06),0,.7)
put(x,metal(d,700,.06,.8),0,.5)
put(x,norm(grains(.22,8,2500,9000,.08)),.01,.25)
cue("robot_plasma_reflect_hit_01",band(x,200,13000),"Reflected plasma shot hitting a robot: electric burst and armour spark crackle.",
 "Reflected shot or orb hits a robot (proposed event: reflected-projectile impact); contact audio stays on the parry/contact path",HITG,"impact")

# ======================= MVP 4: Gristmill Saw =======================
tier="MVP 4: Gristmill Saw (Heavy Striker chainsaw greatsword)"
d=2.0;t=T(d)
teeth=pulse_train(d,32,.010)
motor=(.5*psine(d,64)+.3*psine(d,128,0.7)+.18*psine(d,192,1.3))
chain=norm(teeth)*pnoise(d,700,3500)
x=motor+.35*chain+.25*pnoise(d,40,140)+.12*psine(d,6600)*plfo(d,1,.3)
x*=plfo(d,2,.08)
cue("robot_saw_idle_loop_01",telegraph_notch(x,-12),"Gristmill Saw idle: 2.00 s heavy motor drone with a slow toothed-belt chatter.",
 "Heavy Striker spawn/enable; stop on shutdown, death or reset; only for Heavy Strikers within 12 m",ROBOT,"loop",loop=True)

d=1.10;t=T(d);u=U(d)
f=70*np.exp(u*np.log(3.2))
rev=sum(a*np.sin(2*np.pi*np.cumsum(f*(k+1))/SR+k) for k,a in enumerate([1,.55,.35,.2,.12]))
rate=18+30*u
ph=np.cumsum(rate)/SR
teeth=np.exp(-((ph%1.0))*6)
x=rev*(.25+.75*u**1.1)+.35*norm(teeth)*norm(sweep_noise(d,[600,1200,2200,3000],.6))*(.2+.8*u)
x+=.2*norm(sweep_noise(d,[300,700,1400,2000],.6))*u**1.5
put(x,metal(.08,420,.03,.6),0,.4)
# Trim the original 1.10 s rev to the 1.00 s red startup, with an 80 ms cosine fade to silence.
x=band(x,60,7000)[:N(1.00)].copy()
fade=N(.08)
x[-fade:]*=np.cos(np.linspace(0,np.pi/2,fade))**2
cue("robot_saw_rev_01",x,"Gristmill Saw rev windup: trimmed to 1.00 s (48,000 samples) with a clean 80 ms fade-out, matching the red startup. Motor climbs from idle to a strained rev while the belt teeth accelerate. Same sound for white and red moves; always under the normal chime or alarm.",
 f"{S}, same frame as the white or red telegraph, r1_heavy saw_slam (66f), saw_grind (60f) or saw_grab (60f); stop on {A} or interruption",
 ROBOT,"layer")

d=.45;x=z(d)
put(x,metal(.10,900,.02,.8),0,.6)
put(x,norm(whoosh(.30,[700,1400,900],.3,.5)),0,.5)
put(x,glide(.30,[260,200],(1,.5,.3))*ad(.30,.01,.12),.02,.5)
cue("robot_saw_lunge_01",band(x,80,9000),"Gristmill Saw grab lunge: servo launch clank and a short revving rush forward.",
 f"{A}, r1_heavy saw_grab, first active frame",ROBOT,"active")

d=.55;x=z(d)
put(x,metal(.12,520,.035,.8),0,.9)
put(x,metal(.10,780,.03,.7),.015,.5)
put(x,noise(.08,400,2500)*ad(.08,.002,.02),0,.5)
grip=pulse_train(.30,28,.01)*norm(pnoise(.30,500,3000))
put(x,.45*norm(grip)*np.linspace(1,.3,N(.30)),.05)
put(x,sub(.4,80,48,.04,.12),.0,.6)
put(x,norm(whoosh(.25,[1200,600,350],.2,.5)),.22,.45)
cue("robot_saw_grab_shove_01",band(x,40,10000),"Gristmill Saw grab and shove: heavy clamp clack, a brief grinding grip, then a shoving push.",
 f"{PR}(result = Hit), r1_heavy saw_grab contact; the grab holds 30f and shoves 2 m",HITG,"impact")

d=.75;x=z(d)
put(x,sub(d,75,40,.10,.22),0,.9)
put(x,noise(.10,300,3000)*ad(.10,.002,.03),0,.6)
put(x,metal(d,240,.18,.7),0,.5)
sawb=pulse_train(.35,34,.01)*norm(pnoise(.35,400,2800))
put(x,.5*norm(sawb)*np.exp(-T(.35)/.12),.01)
put(x,norm(grains(.5,14,1500,6000,.2)),.02,.2)
cue("robot_saw_slam_01",band(x,35,11000),"Gristmill Saw overhead slam impact: deep floor thud, heavy steel clang and a short burst of saw teeth biting.",
 f"{A}, r1_heavy saw_slam, first active frame (floor impact) (proposed); hero contact stays on {PR}",ROBOT,"impact")

# ======================= Target: Returnwheel =======================
tier="Target: Returnwheel (chakram)"
d=.42;x=z(d)
put(x,metal(.06,1300,.02,.6),0,.5)
put(x,norm(whoosh(d,[900,2200,3600,2000],.3,.5)),0,.8)
put(x,glide(d,[700,1300,1100],(1,.2))*swell(d,.3),.0,.25)
x*=1-.3*(.5+.5*np.sin(2*np.pi*26*T(d)))
cue("robot_chakram_throw_01",band(x,250,12000),"Returnwheel throw: release clack and a spinning whir launching outward.",
 f"{A}, r2_lancer chakram_out, release",ROBOT,"active")

d=1.0
x=(pnoise(d,1200,5000)*plfo(d,22,.55)+.35*pnoise(d,400,1200)*plfo(d,11,.4)+.2*psine(d,1450)*plfo(d,22,.6))
cue("robot_chakram_loop_01",telegraph_notch(x,-10),"Returnwheel flight whir: 1.00 s spinning ring whir with a fast blade flutter.",
 "During chakram flight, outbound and return; attached to the chakram; stop on knockdown, shatter, catch or OnEnemyAttackEnded",ROBOT,"loop",loop=True)

d=1.0
x=(.6*pnoise(d,900,3200)*plfo(d,9,.45)+.3*psine(d,880)*plfo(d,9,.5)+.25*pnoise(d,3500,7000)*plfo(d,4,.5))
x*=(.9+.1*np.cos(2*np.pi*T(d)/d))
cue("robot_chakram_hover_loop",telegraph_notch(x,-10),"Returnwheel hover whir (proposed): 1.00 s slower, lighter hovering flutter for the harmless 60f hover before the red return.",
 f"{A} end of chakram_out at the far endpoint; runs through the 60f (1.00 s) hover; the red return warning {S} chakram_return fires when the hover begins (spec §7); stop when the return launches",
 ROBOT,"loop",loop=True,spec_id=False)

d=.55;x=z(d)
put(x,norm(whoosh(d,[3000,2000,1200,800],.15,.5)),0,.9)
fl=glide(d,[1500,900,600],(1,.3,.15))*swell(d,.15)
put(x,fl*(1-.45*(.5+.5*np.sin(2*np.pi*30*T(d)))),.0,.5)
put(x,metal(.05,1000,.015,.6),0,.35)
cue("robot_chakram_return_01",band(x,200,12000),"Returnwheel return: descending spinning flutter as the ring drops low and launches back along the lane.",
 f"{A}, r2_lancer chakram_return, first active frame (return launch). Layer irisRingReturnFlutter fallback",ROBOT,"active")

# ======================= Target: Tessera Loom =======================
tier="Target: Tessera Loom (techno-sorcery)"
d=1.2;t=T(d);u=U(d)
steps=np.floor(t*10)/10
f=900*2**(-0.9*steps)
x=sum(a*np.sin(2*np.pi*np.cumsum(f*(k+1))/SR) for k,a in enumerate([1,.4,.25,.12]))
gate=.55+.45*np.cos(2*np.pi*(t*10)%1.0)
x*=gate*(.25+.75*u)
x+=.3*norm(sweep_noise(d,[2500,1800,1200,800],.5))*u**1.3
x+=.2*glide(d,[300,220],(1,.3))*u
cue("robot_glyph_charge_01",band(x,120,8000),"Tessera Loom glyph charge: stepped digital pattern tightening downward over 1.20 s with a rising circuit hiss. Cosmetic layer under the red trap alarm.",
 f"{S}, red, r2_sorcerer glyph, startup 72f (1.20 s); layer under sfx_telegraph_red_trap_01; stop on {A} or interruption",
 ROBOT,"layer")

d=.70;x=z(d)
put(x,sub(d,90,45,.06,.18),0,.8)
put(x,noise(.25,600,5000)*ad(.25,.002,.07),0,.7)
put(x,fm(.35,[1800,600,300],2.2,3,.1),0,.6)
put(x,norm(grains(.55,16,2000,9000,.2)),.03,.3)
put(x,metal(.4,520,.12,.8),0,.3)
cue("robot_glyph_erupt_01",band(x,35,13000),"Tessera Loom glyph eruption: vertical burst of crackling geometric energy with a short low thump.",
 f"{A}, r2_sorcerer glyph, eruption (8 active frames)",ROBOT,"impact")

d=1.5
x=(.5*psine(d,520)*plfo(d,6,.3)+.25*psine(d,1040,0.5)*plfo(d,4,.4)+.3*pnoise(d,1500,4200)*plfo(d,8,.4)+.12*pnoise(d,6500,9500))
cue("robot_orb_loop_01",telegraph_notch(x,-10),"Homing orb hum: 1.50 s soft hovering energy hum with a gentle digital shimmer.",
 "Each orb from launch until contact, reflection, expiry or OnEnemyAttackEnded; attached to the orb",ROBOT,"loop",loop=True)

cue("robot_orb_reflect_01",refl(.44,[500,1200,1900,1000],2,2.6,[700,2000,4200,1300],.15,mod=18),
 "Homing orb reflect (proposed), optional alternative, Target only: set 22 reflection family; rounded upward plasma sweep with a soft flutter, related to astra_bolt_reflect_01.",
 f"Optional alternative, Target only: {PR}(result = Perfect), r2_sorcerer orb_1 or orb_2. Default for every orb reflect is set 22 gunner_shot_reflect_01; play one or the other, never both",PARRY,"reflect",spec_id=False)


# ======================= MVP extras =======================
rng=np.random.default_rng(24001)
tier="MVP 1: Shardline Edge (energy blade)"
d=.36;x=z(d)
for k in range(3):
    at=.06*k
    put(x,click(.025,2200+400*k,9000,.004),at,.7)
    put(x,metal(.05,2400+350*k,.012,.6),at,.3)
    ld=.10 if k<2 else .20
    put(x,fm(ld,[1500+300*k,2300+400*k],2.0,1.2,.04),at+.004,.35)
put(x,noise(.30,6500,11000)*swell(.30,.3),.03,.12)
cue("robot_eblade_on_01",band(x,600,14000),"Shardline Edge power-on: three short dry electronic ticks in rising steps, one per flat segment, ending in a brief high electrical shimmer.",
 "Existing spawn, r1_striker / r1_sidearm / R-6 Captain (Captain shares the blade as a visual reskin), once, as the three flat segments extend from the bracer; then fade in robot_eblade_idle_loop (proposed). Fallback: no sound, or a very short quiet mechanical click",
 ROBOT,"layer")

tier="MVP 4: Gristmill Saw (Heavy Striker chainsaw greatsword)"
d=.40;t=T(d)
# Smooth periodic tooth envelope, so there is no discontinuity at any tooth or at the seam.
tooth=(.5+.5*np.cos(2*np.pi*50*t))**3
x=(.55*pnoise(d,700,2200)*(.35+.65*tooth)
   +.35*pnoise(d,2500,5200)*(.5+.5*tooth)
   +.30*psine(d,70)+.18*psine(d,140,.6)
   +.30*pnoise(d,5500,10000)*plfo(d,15,.5))
cue("robot_saw_grind_loop_01",telegraph_notch(x,-8),"Gristmill Saw grind: 0.40 s seamless loop of a rough saw biting into the floor, with low motor rumble and high spark hiss; reduced in the telegraph range.",
 f"{A}, r1_heavy saw_grind -> end of active frames (24f, 0.40 s); stop on OnEnemyAttackEnded, interruption, stagger, shutdown, death or reset, with a short fade. Fallback: lowSweepScrape",
 ROBOT,"loop",loop=True)

d=.38;x=z(d)
put(x,noise(d,300,2200)*ad(d,.0015,.025),0,.6)
put(x,metal(d,310,.09,.35),0,.8)
put(x,metal(d,465,.06,.3),.003,.35)
put(x,sub(d,85,55,.01,.06),0,.35)
put(x,norm(grains(.25,7,1200,4500,.08)),.015,.18)
cue("robot_saw_armor_clang_01",band(x,45,6500),"Heavy Striker armour clang: dull, short steel clang with a low knock and a few small armour chips. No deep bass hit.",
 "OnPlayerAttackResolved, hero hits r1_heavy during startup or active frames (Armored); no flinch. Replaces enemyArmoredHit for this contact (proposed). Fallback: enemyArmoredHit",
 "SFX/SFX_Combat/SFX_Miss","active")

d=.70;t=T(d);u=U(d)
f=210*np.exp(-np.log(210/45)*np.minimum(u/.75,1))
ph=2*np.pi*np.cumsum(f)/SR
motor=sum(a*np.sin((k+1)*ph) for k,a in enumerate([1,.55,.35,.2]))
rate=f*.25
tp=np.cumsum(rate)/SR
tooth=np.exp(-((tp%1.0))*6)
x=(motor+.5*tooth*noise(d,500,2500))*np.clip(1-u/.78,0,1)**1.2
put(x,click(.02,1200,6000,.004),0,.8)
put(x,metal(.15,700,.035,.7),0,.5)
put(x,metal(.15,280,.04,.4),.52,.45)
put(x,noise(.04,700,3000)*ad(.04,.001,.01),.52,.3)
cue("robot_saw_stall_01",band(x,40,7000),"Gristmill Saw stall: jolt, a strained motor and belt running down, then a final dead mechanical clunk.",
 f"{PR}(result = Perfect or Normal), r1_heavy saw_slam (perfect 72f, normal 48f stagger), and any posture break of r1_heavy (proposed). Stagger stops the saw: fade out rev, grind and idle loops; restart the idle loop when the stagger ends (proposed). Fallback: enemyBlock",
 ROBOT,"active")

# ---------------- README ----------------
ORDER=["MVP 1: Shardline Edge (energy blade)","MVP 2: Longspur Projector (plasma rifle)",
 "MVP 3: Flickerpump P35 sidearm and Skipjack Pair (plasma pistols)","MVP 4: Gristmill Saw (Heavy Striker chainsaw greatsword)",
 "Target: Returnwheel (chakram)","Target: Tessera Loom (techno-sorcery)"]
README_HEAD=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),"README_head.md")).read() if os.path.exists(os.path.join(os.path.dirname(os.path.abspath(__file__)),"README_head.md")) else ""

def build_readme(outdir):
    script=os.path.basename(__file__)
    L=[README_HEAD.rstrip(),"","{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, no music, and no AI music tools were used. Source: docs/design/robot-arsenal-spec.md (GDD v0.7.0, PROPOSED tuning), added to claude-mode in e0fef87.",""]
    txt="\n".join(L).replace("{COUNT}",str(len(sounds)))
    out=[txt]
    for t in ORDER:
        out.append(f"## {t}\n\n| File | Duration | Description | Event | Loop | Source / license |\n| --- | --- | --- | --- | --- | --- |")
        for (name,x,peak,desc,event,loop),m in zip(sounds,META):
            if m["tier"]!=t: continue
            y=finish(name,x,peak,loop)
            sf.write(os.path.join(outdir,name+".wav"),y,SR,subtype="PCM_24")
            out.append(f"| {name}.wav | {len(y)/SR:.3f} s | {desc} | {event} | {'yes' if loop else 'no'} | procedural, generated by {script}, original work |")
        out.append("")
    tail=os.path.join(os.path.dirname(os.path.abspath(__file__)),"README_tail.md")
    if os.path.exists(tail): out.append(open(tail).read())
    with open(os.path.join(outdir,"README.md"),"w") as fh: fh.write("\n".join(out))
    built=os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","build-2027-01-01-arsenal")
    if os.path.isdir(built):
        json.dump(META,open(os.path.join(built,"meta.json"),"w"),indent=1)

if __name__=="__main__":
    outdir=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(outdir,exist_ok=True)
    build_readme(outdir)
    print(len(sounds),"files")
