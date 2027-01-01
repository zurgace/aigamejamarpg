#!/usr/bin/env python3
"""Set 22: original procedural SFX for claude-mode 028e9db (GDD v0.6.7).
No third-party samples, no voices, no music.
Usage: python make_sfx_2027-01-01_set22.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal
SEED=32000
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
def z(d): return np.zeros(N(d))

def cue(name,x,desc,event,group="boss",kind="fx",aid=None,known=False,loop=False):
    if name.startswith("h_"): name="heptarch_"+name[2:]
    if loop:
        f=np.fft.rfftfreq(len(x),1/SR)
        gain=np.full(len(f),-32.)
        gain[f<=120]=0
        a=(f>120)&(f<170); gain[a]=-32*(f[a]-120)/50
        a=(f>=4500)&(f<5200); gain[a]=-32+32*(f[a]-4500)/700
        gain[f>=5200]=0
        gain[f>14000]=-20
        x=np.fft.irfft(np.fft.rfft(x)*10**(gain/20),n=len(x))
    peak={"reflect":-7,"windup":-13,"active":-9,"impact":-4,"fx":-7,"loop":-24}[kind]
    add(name,x,peak,desc,event,loop)
    ident=aid or name.removesuffix("_01").removesuffix("_loop")
    META.append(dict(name=name,tier=tier,desc=desc,event=event,group=group,kind=kind,
                     aid=ident,known=known,loop=loop,duration=len(x)/SR))

def fm(d,points,ratio=1.41,index=2.,dec=.15,attack=.004):
    t=T(d);u=t/d
    f=np.exp(np.interp(u,np.linspace(0,1,len(points)),np.log(points)))
    ph=2*np.pi*np.cumsum(f)/SR
    return np.sin(ph+index*np.exp(-t/max(dec*1.5,.01))*np.sin(ratio*ph))*ad(d,attack,dec)

def mech(d,a=85,b=160):
    u=U(d)
    x=.25*glide(d,[a,(a+b)/2,b],(1,.6,.35,.2))
    x+=.18*norm(sweep_noise(d,[300,600,1100,700],.6))
    return x*(.15+.85*u**1.2)

def wind(d,a=85,b=160,lock=None,extra=None):
    x=mech(d,a,b)
    put(x,clack(a*4,.10),0,.5)
    if lock is not None: put(x,clack(760,.10),lock,.65)
    if extra:
        x+=.13*glide(d,extra,(1,.2))*U(d)**1.5
    return x

def swing(d,c,width=.5):
    return norm(whoosh(d,c,.28,width))

def hit(d,f=400,heavy=1.):
    return norm(impact(d,heavy,f))

def zap(d,points,ratio=1.41,index=2.,dec=.12):
    return fm(d,points,ratio,index,dec)

def refl(d,points,ratio,index,air,dec=.13,mod=0,crackle=0):
    x=.65*fm(d,points,ratio,index,dec)
    x+=.7*norm(whoosh(d,air,.32,.5))
    put(x,.3*noise(.035,2500,9000)*ad(.035,.002,.008),0)
    if mod: x*=1-.35*(.5+.5*np.sin(2*np.pi*mod*T(d)))
    if crackle: x+=crackle*norm(grains(d,14,1800,9000,.15))
    return band(x,220,12000)

def PR(who,res="Perfect"):
    return f"OnParryResolved(result = {res}), {who}"

def ST(key,color="white"):
    return f"OnEnemyAttackStarted, {color}, Heptarch {key}"
def AC(key):
    return f"OnEnemyAttackActive, Heptarch {key}"
def HI(key):
    return f"OnParryResolved(result = Hit), Heptarch {key}"

# Earlier-encounter MVP reflections.
tier="MVP + Target, reflections"
cue("gunner_shot_reflect_01",refl(.36,[700,2300,1100],.5,3,[900,3000,6000,1800],.10),
 "Gunner shot reflection: compressed electric zap kicking upward, then snapping away.",
 PR("R-3 Gunner, aimed_shot, twin_1 or twin_2; includes summoned Gunner adds"),"parry","reflect")
tier="Target, other reflections"
cue("noa_bullet_deflect_v2_01",refl(.32,[4200,1900,650],.73,1.2,[5000,3500,1800,900],.075,crackle=.15),
 "Noa bullet deflection: dry ballistic crack and fast falling whistle. Supersedes set 16 noa_bullet_ricochet_01-02.",
 PR("Noa, N1, N2c, N4b, N5a, N5b, N7c or N7d white shot"),"parry","reflect","noa_bullet_deflect",True)
tier="MVP + Target, reflections"
cue("iris_ring_reflect_01",refl(.46,[420,650,980,520],1,2.4,[500,1200,2200,700],.22,mod=32),
 "Iris ring reflection: fluttering spinning swish bending upward and back.",
 PR("Iris, I1a, I1b or I1c, including the return pass","Perfect or Normal"),"parry","reflect")
cue("astra_bolt_reflect_01",refl(.40,[300,1100,1700,900],2,2.8,[600,1800,4000,1200],.13),
 "Astra energy bolt reflection: rounded upward plasma sweep.",
 PR("Astra, bolts"),"parry","reflect")
cue("astra_lance_reflect_01",refl(.58,[1800,1200,500,1400],.37,4,[400,900,2500,5000,800],.23,crackle=.3),
 "Astra energy lance reflection: thick granular reversal dipping low before surging forward.",
 PR("Astra, lance"),"parry","reflect")
d=.48
x=refl(d,[900,1600,700],3,.8,[1500,4500,2500,1000],.18)
for k,f in enumerate([1050,1320,1570,1890]):
 put(x,.18*fm(d-.025*k,[f,f*1.35],2.41,.6,.07),.025*k)
cue("vela_prism_reflect_01",x,"Vela prism reflection: four rapid glass-like chirps scattering upward.",
 PR("Vela, V1, V2a, V2b or V3"),"parry","reflect")
cue("vela_turret_bolt_reflect_01",np.tanh(2.2*refl(.34,[500,500,1500,800],1.5,3.5,[1200,2000,1000],.12)),
 "Vela turret bolt reflection: gritty stepped electronic bounce.",
 PR("Vela turret, T1"),"parry","reflect")

# Build order step 1.
tier="MVP + Target, step 1"
d=1.2;x=mech(d,75,55)*np.linspace(.7,.2,N(d))
put(x,hit(.55,210,1.2),.65)
cue("h_door_seal_01",x,"Entrance seals: heavy door travel and a locking impact.",
 "OnBossIntroStarted(boss id, isRetry), Heptarch","world")

# Step 2: Phase 1.
tier="MVP + Target, step 2"
for suffix,ds,da,base,key in [
 ("1",.70,.32,650,"blades, hit 1"),
 ("2",.50,.36,850,"blades, hits 2 and 3"),
 ("4",.85,.52,450,"blades_4 (proposed), hit 4")]:
 w=wind(ds,base/8,base/4,lock=ds-.12,extra=[600,1000,1600] if suffix=="4" else None)
 cue(f"h_blade_windup_{suffix}_01",w,
   {"1":"Hit 1 windup: heavy arms cross and blades lock.","2":"Hits 2 and 3 windup: shorter servo movement and blade catch.","4":"Hit 4 delayed windup: slow overhead pull and rising blade scrape."}[suffix],
   ST(key),"boss","windup")
 a=.8*swing(da,[base,base*2,base*3,base])+.12*glide(da,[base*1.7,base*1.2])*swell(da,.25)
 cue(f"h_blade_active_{suffix}_01",a,
   {"1":"Hit 1: broad heavy blade cutting through air.","2":"Hits 2 and 3: faster reverse blade swipe.","4":"Hit 4: deep overhead cleave."}[suffix],
   AC(key),"boss","active")

cue("h_blade_impact_01",hit(.65,520,.9),"Twin blade impact: heavy steel strike. Use for hits 1-3.",HI("blades, hits 1-3"),"boss","impact")
cue("h_blade_impact_4_01",hit(.85,300,1.4)+.08*grains(.85,18,600,5000,.3),
 "Fourth blade impact: crushing overhead hit and scattering debris.",HI("blades_4 (proposed), hit 4"),"boss","impact")

cue("h_laser_windup_01",wind(1.10,70,180,.80,[300,600,1200])+
 .15*norm(sweep_noise(1.10,[900,1800,3500]))*U(1.10)**2,
 "Laser windup, 1.10 s: rising emitter charge; locking clack at 0.80 s.",ST("laser","red"),"boss","windup")

d=.60;t=T(d)
x=.40*glide(d,[120,105,95],(1,.8,.55,.4,.3,.2))
x+=.25*norm(sweep_noise(d,[500,700,1800,3000,1200],.6))*(.8+.2*np.sin(2*np.pi*37*t))
x+=.025*grains(d,20,3000,9000,2)
x*=env(d,[(0,0),(.015,1),(.52,.85),(.60,0)])
put(x,.4*zap(.16,[900,180],1,1,.06),0)
cue("h_laser_active_01",x,
 "Active laser, 0.60 s: ignition burst, buzzing and sizzling beam, then cutoff at the end of the sweep.",
 AC("laser")+"; fade out over 20 ms if interrupted","boss","active")
d=.55
cue("h_laser_impact_01",.6*sub(d,95,50,.02,.12)+.25*noise(d,1800,8500)*ad(d,.003,.12)+.35*zap(d,[1400,700,250],1.73),
 "Laser impact: electrical burn and low concussive thump.",HI("laser"),"boss","impact")

d=4.;t=T(d)
x=(.55*np.sin(2*np.pi*55*t)+.3*np.sin(2*np.pi*82.5*t+.3)+.45*pnoise(d,40,115))
x*=.85+.1*np.sin(2*np.pi*t/d)+.05*np.sin(2*np.pi*3*t/d)
x+=.035*pnoise(d,5500,10000)
cue("h_engine_core_loop",x,"Engine core: 4.00 s low reactor hum with faint high electrical air.",
 "OnBossCombatStarted, Heptarch; one source across phases until OnBossShutdown, player death or OnEncounterReset","loop","loop",loop=True)

# Step 3: core, transitions, defeat.
tier="MVP + Target, step 3"
for i,f in enumerate([680,790],1):
 d=.40
 x=.55*zap(d,[f,f*1.4,480],2.76,2.5,.08)+.55*sub(d,85,50,.01,.09)+.08*grains(d,9,2500,9000,.12)
 cue(f"h_core_hit_{i:02d}",x,f"Exposed core hit {i}: energy discharge, low thump and sparks.",
   "OnPlayerAttackResolved(Hit), Heptarch, while the core is exposed, from OnHeptarchCoreLanded (proposed) until recovery or deathblow","hit","fx","heptarch_core_hit")

cue("h_core_kneel_01",mech(.5,120,65)*swell(.5,.5),"Core-down kneel, 0.50 s: armor releases and core housing lowers.",
 "OnBossBroken, Heptarch, normal or forced","boss","windup")
d=.8;x=hit(d,260,1.2)
put(x,.18*glide(.45,[180,360])*swell(.45,.5),.15)
cue("h_core_land_01",x,"Core housing lands with a heavy impact; the exposed core opens.",
 "OnHeptarchCoreLanded (proposed), 0.50 s after OnBossBroken")

d=2.;t=T(d)
x=.5*np.sin(2*np.pi*65*t+1.2*np.sin(2*np.pi*1.5*t))+.18*pnoise(d,45,110)
x+=.06*pnoise(d,5200,11000)*(.7+.3*np.sin(2*np.pi*2.5*t))
cue("h_core_exposed_loop",x,"Exposed core: 2.00 s unstable low energy hum and faint static.",
 "OnHeptarchCoreLanded (proposed); stop on OnDeathblowStarted, OnBossRecovered, OnBossShutdown, player death or OnEncounterReset","loop","loop",loop=True)
cue("h_recover_01",wind(.60,65,130,.45),"Recovery, 0.60 s: engine raises and locks its core housing.",
 "OnBossRecovered, Heptarch","boss","windup")

d=.75
cue("h_core_deathblow_01",.6*hit(d,350)+.4*zap(d,[1200,600,200],1.41,3,.12)+.08*grains(d,20,2000,10000,.2),
 "Core deathblow layer: mechanical core fractures and releases energy.",
 "OnDeathblowImpact(segment, isFinal = false), Heptarch, at 0.40 s; layer under deathblow_standard","finisher")

for ph in [2,3]:
 d=48/7-.90;u=U(d);base=55 if ph==2 else 65
 x=.22*glide(d,[base,base*1.25,base*1.6,base*2],(1,.7,.45,.3,.15))*(.25+.75*u)
 x+=.15*norm(sweep_noise(d,[180,350,700,1200,2200]))*(.2+.8*u)
 times=[.05,.72,1.15,1.93,2.61,3.02,3.78,4.40,4.91,5.37] if ph==2 else [.03,.38,.81,1.06,1.52,1.88,2.23,2.51,2.96,3.32,3.71,4.02,4.38,4.72,5.05,5.38]
 for k,at in enumerate(times):
   put(x,clack((280 if ph==2 else 390)+37*(k%6),.16),at,.22+.015*k)
 for at in ([1.45,3.25] if ph==2 else [.65,2.15,3.25,4.55]):
   put(x,.5*hit(.8,300,1.2),at)
 put(x,.08*noise(.8,2000,7000)*ad(.8,.02,.22),4.1)
 if ph==3:x+=.08*glide(d,[200,300,500,800])*u**2
 cue(f"h_phase{ph}_transition_01",band(x,40,10000),
   f"Phase {ph} transition: non-musical mechanical rise and re-arming, from 0.90 s to 48/7 s after the deathblow starts.",
   f"OnPhaseTransitionStarted(upcoming phase = {ph}), Heptarch, 0.90 s after the non-final deathblow starts","stinger")

d=.7;x=.6*hit(d,300,.8)+.1*noise(d,1500,6000)*ad(d,.01,.15)
put(x,.35*clack(620,.2),0)
cue("h_phase_ready_01",x,"Final armor lock and short pressure release.","OnPhaseChanged(new phase), Heptarch Phase 2 or 3")

d=1.1
cue("h_core_final_01",hit(d,220,1.5)+.3*zap(d,[1800,900,300],1.37,4,.18)+.1*grains(d,35,1200,11000,.35),
 "Final core opening: fracturing impact, falling energy burst and sparks.",
 "OnDeathblowImpact(segment = 3, isFinal = true), Heptarch, at 0.40 s; layer under deathblow_final","finisher")

d=2.4;u=U(d)
x=.35*glide(d,[150,100,55,32],(1,.6,.35,.2))*(1-u)**1.4
for k,at in enumerate([0,.25,.5,.75]):
 put(x,.16*zap(.18,[1800-150*k,900],2,.8,.04),at)
put(x,.9*hit(1.2,190,1.5),.55)
put(x,.5*hit(.8,300,.9),1.05)
put(x,.2*metal(.4,450,.08),1.4)
x+=.05*grains(d,25,700,6000,.6)
x*=env(d,[(0,1),(1.5,1),(1.9,.45),(2.4,0)])
cue("h_shutdown_01",x,
 "Heptarch defeat: reactor powers down, four holograms flicker out, and the engine collapses; the tail lowers as the cradle opens.",
 "OnBossShutdown(boss id), Heptarch, 0.90 s after the final deathblow starts; replaces boss_shutdown for Heptarch")

# Step 4: Charge and Core overdrive punch.
tier="MVP + Target, step 4"
cue("h_charge_windup_01",wind(1.,60,115,.70,[100,160,240])+.2*norm(pnoise(1.,40,120))*U(1.),
 "Charge windup, 1.00 s: engine crouches and thrusters build; path-lock clack at 0.70 s.",
 ST("charge","red"),"boss","windup")

d=.92;t=T(d)
x=.35*glide(d,[100,85,75],(1,.7,.4,.2))+.3*norm(sweep_noise(d,[500,1200,1800,900],.7))
for at in [.04,.29,.57,.80]:
 put(x,.4*hit(.12,250,.8),at)
x*=env(d,[(0,0),(.02,1),(.85,.8),(.92,0)])
cue("h_charge_active_01",x,
 "Charge active: thruster rush and heavy running steps. 0.92 s covers the maximum 22 m at 24 m/s; stop earlier if the charge stops.",
 AC("charge")+"; fade out over 40 ms when the charge ends","boss","active")

d=.9
cue("h_charge_impact_01",hit(d,240,1.5),"Charge impact: massive body collision and armor crash.",HI("charge"),"boss","impact")
d=.80
x=.3*norm(sweep_noise(d,[1600,1000,500]))*ad(d,.02,.25)
x+=.12*metal(d,310,.15,.7)
cue("h_charge_skid_01",x,"Charge ends without hitting the player: heavy feet skid across the floor.",
 "OnHeptarchChargeEnded (proposed), only if the charge ends without a Hit; otherwise stop the active charge sound","boss","active")

d=1.2;u=U(d)
x=.5*norm(pnoise(d,40,130))*(.2+.8*u)+.2*glide(d,[50,70,95],(1,.5,.25))*u
x+=.1*norm(sweep_noise(d,[300,500,900,1400]))*u**2
put(x,.3*clack(300,.15),0)
cue("h_punch_windup_01",x,
 "Core overdrive punch windup, 1.20 s: deep rumble and gathering energy. Used for both strikes of the Target double punch.",
 ST("punch, or double_punch (proposed); prototype code uses double")+"; play once per punch and do not also trigger from OnGiantPunchWindupStarted","boss","windup")

d=.75
x=.7*swing(d,[300,500,900,1400,700],.7)+.3*norm(pnoise(d,45,110))*swell(d,.4)
cue("h_punch_active_01",x,
 "Giant fist approach: broad air displacement in real time during slow motion.",
 "OnGiantPunchSlowMoStarted (proposed), Heptarch punch or double punch; stop with a 30 ms fade on resolution; unscaled real time","boss","active")

d=1.25
cue("h_punch_impact_01",hit(d,180,1.8)+.15*noise(d,100,1200)*ad(d,.01,.3),
 "Missed-parry giant punch: the heaviest impact in the set, with a long debris tail.",
 HI("punch or double_punch (proposed); prototype code uses double"),"boss","impact")
cue("h_stagger_01",.5*mech(.8,150,60)*ad(.8,.01,.3)+.1*grains(.8,15,1000,7000,.3),
 "Engine stagger: unbalanced servos and electrical stutter.",
 "OnBossStaggered(duration), Heptarch; includes spectacle-parry stagger","boss","fx")

# Step 7a: missiles.
tier="Target, step 7a"
d=1.
x=wind(d,100,180)
put(x,.35*noise(.3,1000,5000)*ad(.3,.01,.08),.08)
put(x,.35*clack(520,.12),.08)
cue("h_missile_windup_01",x,"Missile windup, 1.00 s: shoulder pods unlock and open.",ST("missiles (proposed)"),"boss","windup")
d=.45
cue("h_missile_active_01",.3*noise(d,400,3500)*ad(d,.015,.16)+.35*zap(d,[180,320,140],1,1,.1)+.3*swing(d,[800,1600,3000,1200]),
 "Missile launch: short ignition burst and rushing exhaust.",
 "OnProjectileFired(projectile id, shooter id), each Heptarch missile; four launches 18f (0.30 s) apart","boss","active")

d=1.5;t=T(d)
cue("h_missile_flight_loop",.35*pnoise(d,55,115)+.08*pnoise(d,5500,10000)*(.8+.2*np.sin(2*np.pi*4*t)),
 "Missile flight: 1.50 s quiet low rush and fine exhaust texture.",
 "OnProjectileFired, each Heptarch missile, attached to that missile; stop on its OnProjectileEnded, break, death or reset","loop","loop",loop=True)

d=.8
cue("h_missile_impact_01",.8*hit(d,600,.9)+.2*noise(d,250,3000)*ad(d,.005,.2),
 "Missile explosion: concussive blast and short fiery tail.",
 "OnParryResolved(result = Hit), Heptarch missiles (proposed); also once when a reflected missile hits the engine or an add, on OnProjectileEnded (proposed impact result)","boss","impact")

cue("heptarch_missile_reflect_01",
 refl(.50,[260,400,900,600],.5,2,[400,800,1600,700],.22)+.12*norm(grains(.50,10,500,3000,.2)),
 "Heptarch missile reflection: low reversal followed by redirected exhaust.",
 PR("Heptarch, missiles (proposed)"),"parry","reflect")

cue("projectile_destroy_01",.5*zap(.25,[900,250],2.3,2,.05)+.08*grains(.25,7,1500,7000,.08),
 "Projectile destroyed: small energy pop. Optional quiet layer for a normal parry or guard against a projectile.",
 PR("any destructible projectile listed in set 22","Normal or Guard"),"parry","windup")

# Step 7b: summon.
tier="Target, step 7b"
d=1.5;x=z(d)
put(x,.5*clack(330,.15),0)
put(x,mech(1.1,70,140)*swell(1.1,.4),.03,.7)
put(x,.08*noise(.7,1000,5000)*ad(.7,.03,.2),.1)
put(x,.45*clack(420,.15),1.32)
cue("h_summon_hatch_01",x,"Summon hatch, 1.50 s: back hatch unlatches, releases pressure and closes. No colored warning.",
 "OnAddsSummoned(count) (proposed), Heptarch, at the start of the 1.50 s hatch animation; play once for both adds","boss","active")
d=.65
cue("h_add_land_01",.7*hit(d,700,.6)+.15*zap(d,[200,500],1,1,.18),
 "Summoned robot landing: mechanical foot impact and short power-up.",
 "OnHeptarchAddLanded (proposed), once per summoned Striker or Gunner when it lands","boss","impact")

# Step 7c: operator assists.
tier="Target, step 7c"
for key,d,points,desc,color in [
 ("duelist",.90,[500,750,1100],"holographic blade-like air rising","white"),
 ("conductor",.90,[350,700,1050],"two soft rising electronic swells","white"),
 ("brawler",1.10,[120,160,220],"low pulsing energy gathering","red")]:
 aid="heptarch_assist_"+key+" (proposed)"
 if key=="conductor":
   x=.2*glide(d,points)*swell(d,.3)
   put(x,.25*glide(.5,[450,700,1200])*swell(.5,.5),.4)
   x+=.15*swing(d,[700,1400,2200])
 elif key=="duelist":
   x=.3*norm(whoosh(d,[600,1000,1800,2400],.75))+.12*glide(d,points,(1,.2))*U(d)
 else:
   x=.35*norm(pnoise(d,45,150))*U(d)+.2*glide(d,points,(1,.5,.3))*U(d)*(.7+.3*np.sin(2*np.pi*9*T(d)))
 cue(f"h_assist_{key}_windup_01",x,f"Operator {key} windup, {d:.2f} s: {desc}.",
   f"OnOperatorAssistStarted (proposed), {aid}; deduplicate with OnEnemyAttackStarted","boss","windup")

 if key=="duelist":
   a=.7*swing(.45,[1200,2400,3600,1000])+.15*zap(.45,[900,500],2,.7,.15)
   b=.5*zap(.5,[1100,400],1.7,2,.1)+.6*hit(.5,550,.6)
   adesc="projected blade arc slicing through air";bdesc="projected blade dispersing on contact"
   r=refl(.42,[1500,900,1800,1200],.25,1.5,[3000,1800,4000,1500],.14,mod=18)
   rdesc="reflecting the operator blade arc: a reversed airy slash with a fluttering holographic tail."
 elif key=="conductor":
   a=.45*zap(.30,[1600,700,1000],1.5,1.5,.09)+.3*swing(.30,[2000,3000,1500])
   b=.45*zap(.45,[800,300,150],2,3,.1)+.15*noise(.45,1500,6000)*ad(.45,.003,.06)
   adesc="single operator bolt firing as a chirp";bdesc="operator bolt bursting into static"
   r=refl(.38,[1000,3000,2000,3200],1.25,1,[1000,4000,7000,3000],.10,mod=45)
   rdesc="reflecting the operator bolt: rapid digital flutter sweeping upward."
 else:
   a=.4*zap(.65,[140,90,60],1,.5,.22)+.4*norm(sweep_noise(d:=.65,[1200,700,350]))*ad(.65,.02,.22)
   b=hit(.75,350,.9)
   adesc="red pulse expanding as a low pressure wave";bdesc="pulse striking with a heavy low impact"

 cue(f"h_assist_{key}_active_01",a,"Operator "+key+" active: "+adesc+".",
   (f"OnProjectileFired(projectile id, shooter id), Heptarch assistant {aid}; once per projectile" if key!="brawler" else f"OnEnemyAttackActive, Heptarch assistant {aid}"),"boss","active")
 cue(f"h_assist_{key}_impact_01",b,"Operator "+key+" impact: "+bdesc+".",
   f"OnParryResolved(result = Hit), Heptarch assistant {aid}","boss","impact")
 if key!="brawler":
   cue(f"h_assist_{key}_reflect_01",r,"Sound of "+rdesc,PR("Heptarch assistant, "+aid),"parry","reflect")

# Target reflection from an earlier sector.
tier="Target, other reflections"
cue("vela_drone_bolt_reflect_01",
 refl(.32,[1200,2400,1400,2200,800],2.5,2.5,[1800,5000,2500],.12,mod=65),
 "Vela drone bolt reflection: high buzzing zigzag with a rapid flutter.",
 PR("Vela drone, T2"),"parry","reflect")

README="""# Projectile reflections and Heptarch Engine SFX: set 22, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, no music, and no AI music tools were used. Source: docs/GDD.md v0.6.7, docs/design/boss-final-heptarch.md, docs/design/heptarch-build-order.md and the other projectile specs on claude-mode at 028e9db.

{ROWS}

## Playback notes

- Primary warnings reuse the existing set 13 white and red telegraphs; see unity-audio-integration.md. New windups are quieter layers underneath them.
- Reflection sounds replace the shared normal or perfect parry sound for that contact. Noa's existing returned-shot hit, set 17 noa_return_hit_01, is still used when the reflected bullet reaches her.
- Stop attack sounds and loops on break, deathblow, death or OnEncounterReset as appropriate. Fade windups over 30-50 ms.
- All three loops are periodic. Duck them under white and red telegraphs; never duck the telegraphs.
- Phases: Heptarch transition sounds are mechanical SFX, not the musical 4-bar transition stinger mentioned by the spec.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. A listening pass in game is still needed.
"""

ORDER=["MVP + Target, reflections","MVP + Target, step 1","MVP + Target, step 2","MVP + Target, step 3","MVP + Target, step 4","Target, step 7a","Target, step 7b","Target, step 7c","Target, other reflections"]
_order=sorted(range(len(sounds)),key=lambda i:ORDER.index(META[i]["tier"]))
sounds[:]=[sounds[i] for i in _order]
META[:]=[META[i] for i in _order]

if __name__=="__main__":
    out=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(out,exist_ok=True)
    rows=[]
    last=None
    for (name,x,peak,desc,event,loop),m in zip(sounds,META):
        if m["tier"]!=last:
            rows.append(f"\n## {m['tier']}\n\n| File | Duration | Description | Event | Loop | Source / license |\n| --- | --- | --- | --- | --- | --- |")
            last=m["tier"]
        y=finish(name,x,peak,loop)
        sf.write(os.path.join(out,name+".wav"),y,SR,subtype="PCM_24")
        rows.append(f"| {name}.wav | {len(y)/SR:.3f} s | {desc} | {event} | {'yes' if loop else 'no'} | procedural, generated by {os.path.basename(__file__)}, original work |")
    with open(os.path.join(out,"README.md"),"w") as fh:
        fh.write(README.replace("{ROWS}","\n".join(rows).strip()).replace("{COUNT}",str(len(sounds))).replace("{SCRIPT}",os.path.basename(__file__)))
