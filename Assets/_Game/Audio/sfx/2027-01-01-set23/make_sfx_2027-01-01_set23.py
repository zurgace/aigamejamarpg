#!/usr/bin/env python3
"""Set 23: original procedural SFX for claude-mode 6466d10; audio requirements rechecked at e0fef87 (GDD v0.7.0).
No third-party samples, no voices, no music.
Usage: python make_sfx_2027-01-01_set23.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal
SEED=33000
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


META=[]
BOSS="SFX/SFX_Enemy/SFX_Enemy_Boss"
def cue(name,x,peak,desc,event,priority,group=BOSS,vol=.80,spatial="3D, 0.7",loop=False):
    add(name,x,peak,desc,event,loop)
    META.append(dict(name=name,desc=desc,event=event,priority=priority,group=group,vol=vol,spatial=spatial,loop=loop,duration=len(x)/SR))

def wood(d=.22,f=620):
    t=T(d)
    x=(np.sin(2*np.pi*f*t)*ad(d,.0015,.045)
       +.45*np.sin(2*np.pi*f*1.58*t)*ad(d,.0015,.025)
       +.18*noise(d,800,3500)*ad(d,.001,.008))
    return x

def circ(dst,src,at,g=1):
    idx=(N(at)+np.arange(len(src)))%len(dst)
    np.add.at(dst,idx,g*src)

# Staff
d=.55;x=np.zeros(N(d))
put(x,.75*wood(.3,540),0)
put(x,.45*sub(d,110,70,.005,.06),0)
put(x,.13*metal(.4,880,.10,.4),.012)
put(x,.07*metal(.25,1370,.06,.3),.035)
cue("miyako_staff_knock_01",x,-9,
 "Intro staff tap: a single dry wooden knock, a small floor thud and a faint lantern rattle.",
 "OnBossIntroStarted(boss id, isRetry), Miyako, once on the staff-tap animation frame; first intro and retry", "P2")

for i,d in enumerate([.32,.48],1):
 cs=[500,1100,1900,900] if i==1 else [400,800,1400,1800,650]
 x=norm(whoosh(d,cs,.35 if i==1 else .48))
 t=T(d)
 if i==2:x*=.8+.2*np.sin(2*np.pi*11*t)
 put(x,.16*wood(.10,760),0)
 cue(f"miyako_staff_swing_{i:02d}",x,-9,
   "M1 staff strike: short, hollow wooden staff swish." if i==1 else "M5 staff sweep: longer circular swish with a gentle spinning flutter.",
   f"OnEnemyAttackActive, Miyako {'M1 staff strike combo, each of the two hits' if i==1 else 'M5 staff sweep'}", "P2")

# Curse bolts and stacks
d=.48;t=T(d)
x=.35*norm(sweep_noise(d,[3500,2800,1800,900],.65))*swell(d,.18)
x+=.30*glide(d,[520,700,390],(1,.15,.05))*swell(d,.20)*(.8+.2*np.sin(2*np.pi*23*t))
cue("miyako_curse_bolt_launch_01",band(x,280,9000),-11,
 "Curse bolt launch: soft serpentine hiss with a wavering low-mid tone.",
 "OnProjectileFired(projectile id, shooter id), Miyako M2, M4 and M7, each curse bolt","P1")

d=.45;t=T(d)
x=.65*sub(d,105,58,.005,.09)
x+=.22*noise(d,500,2800)*ad(d,.003,.05)
x+=.35*glide(d,[480,350,310],(1,.3))*ad(d,.008,.12)
cue("miyako_curse_bolt_hit_01",x,-6,
 "Curse bolt hit: muffled body thump and a short sinking hiss.",
 "OnParryResolved(result = Hit), Miyako M2, M4 or M7 curse bolt","P1","SFX/SFX_Combat/SFX_Hit",.90,"Partial 3D, 0.3")

for i in range(1,4):
 d=.32;t=T(d)
 f=[440,554.365,698.456][i-1]
 x=glide(d,[f,f*1.12,f*1.25],(1,.18))*env(d,[(0,0),(.025,1),(.20,.65),(d,0)])
 x+=.025*noise(d,1500,4000)*swell(d,.3)
 cue(f"miyako_curse_stack_{i:02d}",x,-17+i,
   f"Curse stack {i}: short, soft smooth tone rising slightly; each stack starts higher than the previous one.",
   f"OnCurseStackChanged(stacks = {i}), only when the curse stack count increases; if a new curse is applied at 3 stacks, do not repeat","P1","UI",.70,"2D, 0")

d=.50;t=T(d)
x=glide(d,[1050,850,600],(1,.1))*ad(d,.01,.13)*.55
x+=.25*norm(whoosh(d,[2400,1600,800],.25))
put(x,.18*bell(.3,1250,.06),.02)
cue("miyako_curse_strip_01",x,-12,
 "Curse strip: a soft descending release that lifts away after the perfect parry.",
 "OnCurseStackStripped(stacks); fallback only if that event is absent: OnParryResolved(result = Perfect), Miyako M1, M5 or M8, when the player had a curse stack","P2","UI",.70,"2D, 0")

# Heal
d=2.;t=T(d)
x=.5*np.sin(2*np.pi*q(100,d)*t)+.5*np.sin(2*np.pi*q(75,d)*t+.4)
x+=.12*pnoise(d,55,115)
x*=.8+.15*np.sin(2*np.pi*t/d)
# Keep a quiet midrange heal shimmer, well below the warning level.
x+=.06*(np.sin(2*np.pi*392*t)+.6*np.sin(2*np.pi*588*t))*(.75+.25*np.sin(2*np.pi*t/d))
x+=.025*pnoise(d,5500,8500)
cue("miyako_heal_channel_loop",x,-21,
 "Heal channel: 2.00 s seamless soft hum with a faint jade-like shimmer.",
 "OnMiyakoHealStarted, Miyako M3 (2.50 s) or M9 (2.00 s); continue through any lethal-warning hold; stop on OnMiyakoHealCompleted(stacksHit), OnMiyakoHealInterrupted, death or reset","P1",BOSS,.55,"Partial 3D, 0.5",True)

d=1.10;x=np.zeros(N(d))
for k,m in enumerate([76,80,83]):
 put(x,.35*bell(d-k*.07,midi(m),.28),k*.07)
x+=.06*norm(whoosh(d,[900,1600,2200],.3))
cue("miyako_heal_complete_01",x,-12,
 "Completed heal without curse: three soft, consonant rising chimes.",
 "OnMiyakoHealCompleted(stacksHit = 0); not when the player is killed by the curse","P2")

def sour(d):
 t=T(d)
 x=np.zeros(N(d))
 bend=np.clip((t-.18)/max(d-.25,.1),0,1)
 f=midi(76)*(2**(-7*bend/12))
 ph=2*np.pi*np.cumsum(f)/SR
 e=env(d,[(0,0),(.012,.7),(.16,.65),(.30,.85),(d*.75,.4),(d,0)])
 x=.4*(np.sin(ph)+.25*np.sin(2*ph))*e
 f2=midi(76)*(2**((1.0*np.minimum(t/.3,1)-8*bend)/12))
 ph2=2*np.pi*np.cumsum(f2)/SR
 x+=.35*np.sin(ph2)*e*np.minimum(t/.18,1)
 x+=.12*np.tanh(2*np.sin(ph*1.414))*e*np.minimum(t/.4,1)
 return x

d=.95;x=sour(d)
x+=.5*sub(d,90,48,.02,.16)
cue("miyako_heal_sour_01",x,-7,
 "Completed heal on a cursed player: the heal chime warps into a dissonant, sinking tone with a low thump.",
 "OnMiyakoHealCompleted(stacksHit), when stacksHit > 0 and the player survives","P1","SFX/SFX_Combat/SFX_Hit",.90,"Partial 3D, 0.3")

d=.50

x=.5*glide(d,[700,420,180],(1,.4,.2))*ad(d,.003,.12)
x+=.25*norm(whoosh(d,[2500,1400,600],.15))
x+=.08*grains(d,10,1500,6000,.15)
put(x,.35*wood(.2,430),0)
cue("miyako_heal_interrupt_01",x,-9,
 "Heal interrupted: a dry staff jolt and a chime that breaks apart and drops away.",
 "OnMiyakoHealInterrupted, Miyako","P2")

# M6 and M8
d=1.;t=T(d)
x=.75*sub(d,85,43,.04,.22)
x+=.35*norm(sweep_noise(d,[4000,2200,1000,400],.7))*ad(d,.012,.20)
x+=.12*grains(d,16,1200,7000,.25)
put(x,.25*wood(.25,380),0)
cue("miyako_lantern_burst_01",x,-4,
 "M6 lantern burst: staff plant, expanding flame burst and crackling embers.",
 "OnEnemyAttackActive, Miyako M6 lantern burst; play once even if several targets are hit","P2",BOSS,.90,"Partial 3D, 0.5")

d=.65;t=T(d)
x=.65*norm(whoosh(d,[350,700,1600,2400,1000],.30))
x+=.18*glide(d,[780,1050,600],(1,.2))*swell(d,.35)
cue("miyako_staff_wave_01",x,-8,
 "M8 staff wave: low sweeping staff followed by a smooth traveling air wave.",
 "OnProjectileFired(projectile id, shooter id), Miyako M8; if no projectile event fires, OnEnemyAttackActive for M8","P2",BOSS,.85,"Partial 3D, 0.5")

# Lethal warning: two heavy dry knocks, brief gap, then a strained rising dissonant tone.
d=1.00;t=T(d);x=np.zeros(N(d))
for at,f in [(0,710),(.14,590)]:
 k=.85*wood(.10,f)
 k+=.80*sub(.10,120,65,.015,.045)
 k*=np.clip((.10-T(.10))/.025,0,1)
 put(x,k,at)
dd=.69;tt=T(dd);u=U(dd)
f=880*2**(u*1.0)
ph=2*np.pi*np.cumsum(f)/SR
# Tritone pair with rough 31-49 Hz modulation.
rough=.55+.45*np.sin(2*np.pi*np.cumsum(31+18*u)/SR)**2
tone_x=(np.sin(ph)+.55*np.sin(ph*np.sqrt(2))+.25*np.sin(2*ph))*rough
tone_x*=env(dd,[(0,0),(.025,.65),(.55,1),(.66,.9),(.69,0)])
put(x,.62*tone_x,.31)
put(x,.25*glide(dd,[55,65,80])*env(dd,[(0,0),(.04,1),(.69,0)]),.31)
x=np.tanh(1.6*norm(x))
cue("miyako_curse_lethal_warning_01",x,-1.5,
 "Lethal-curse warning: two heavy dry knocks, a brief gap, then a high, rough, dissonant tone rising a full octave. Signals that the heal will kill the player.",
 "OnCurseLethalWarning(projectedDamage, lethal), only when lethal = true; play once at the start of the warning","P1","UI",1.00,"2D, 0")

d=.22
x=.65*wood(d,710)+.45*wood(d,1004)
ph=2*np.pi*np.cumsum(1450+300*U(d))/SR
x+=.35*np.sin(ph)*(.55+.45*np.sin(2*np.pi*40*T(d))**2)*ad(d,.008,.065)
cue("miyako_curse_lethal_tick_01",x,-5,
 "Lethal curse repeat: short dry knock with a rough rising double tone from the lethal warning.",
 "While OnCurseLethalWarning remains lethal, every 0.5 s starting 1.0 s after the initial warning; stop on OnCurseLethalWarningCleared, heal completion, interruption, death or reset","P2","UI",.90,"2D, 0")

d=1.60
x=sour(d)
x+=.8*sub(d,100,38,.08,.40)
x+=.18*norm(sweep_noise(d,[1800,1000,500,200]))*ad(d,.02,.40)
cue("miyako_curse_kill_01",x,-3,
 "Curse death: sour heal chime collapsing into a long falling tail and a deep final thump.",
 "OnPlayerKilledByCurse; play instead of miyako_heal_sour_01 for the same heal","P2","SFX/SFX_Combat/SFX_Finisher",1.00,"2D, 0")

# Wards
d=.65;x=np.zeros(N(d))
x+=.35*norm(whoosh(d,[500,1000,1500,900],.25))
put(x,.35*bell(.55,midi(72),.20),.06)
cue("miyako_ward_lit_01",x,-15,
 "Ward lantern lights: a soft flame ignition and one warm chime.",
 "OnCurseStackChanged(stacks), when the curse goes from 0 to 1 or more; once for both ward lanterns; also on reset of a lantern after 8 s if it relights while the player is cursed","P2","SFX/SFX_World",.60,"Partial 3D, 0.5")

d=.75;x=np.zeros(N(d))
for k,m in enumerate([79,84,91]):
 put(x,.28*bell(d-.065*k,midi(m),.16),.065*k)
x+=.25*norm(whoosh(d,[700,1400,3000,1800],.2))
cue("miyako_ward_cleanse_01",x,-12,
 "Ward cleanse: airy pass through the lantern followed by three gentle rising notes.",
 "OnWardLanternCleansed(lanternId, stacks)","P2","SFX/SFX_World",.80,"Partial 3D, 0.3")

# Sector ambience, stereo to match earlier sector ambience.
d=12.;t=T(d)
channels=[]
for ch in range(2):
 gust=.72+.16*np.sin(2*np.pi*t/d+ch*.8)+.08*np.sin(2*np.pi*3*t/d+1.2+ch)
 x=.32*pnoise(d,80,850,-.4)*gust
 x+=.07*pnoise(d,3000,8500)*(.7+.2*np.sin(2*np.pi*2*t/d+ch))
 x+=.10*np.sin(2*np.pi*q(73.5,d)*t+ch*.3)+.05*np.sin(2*np.pi*q(110,d)*t)
 for at in [.7,1.13,2.8,3.05,3.4,5.1,6.6,7.2,7.34,9.0,10.4,11.25]:
   dd=float(rng.uniform(.025,.07))
   circ(x,noise(dd,1200,5000)*ad(dd,.003,.012),at+float(rng.uniform(0,.08)),float(rng.uniform(.015,.05)))
 for at,f in [(1.8,620),(5.7,740),(8.6,555),(10.9,660)]:
   circ(x,wood(.25,f),at,.035 if (ch==0)==(at<6) else .018)
 channels.append(x)
amb=np.stack(channels,axis=1)
cue("ambience_lantern_ward_loop",amb,-22,
 "Lantern Ward ambience: 12.00 s stereo seamless loop of gentle wind, low building hum, faint lantern flames and occasional distant wooden creaks.",
 "Enter Sector 4 Lantern Ward; crossfade in over 1-2 s, continue through the Miyako fight, and crossfade out when leaving through the drop shaft or unloading the scene","P3","Ambience/Ambience_Bed",.70,"2D, 0",True)

README="""# Miyako and Sector 4 placeholder SFX: set 23, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM; one-shots and the heal loop are mono, and the Sector 4 ambience is stereo. No third-party samples, no real or synthesized voices, and no music. Source: docs/design/sector4-handoff.md and docs/design/sector4-miyako-stretch-spec.md on claude-mode; audio requirements generated from 6466d10 and rechecked against e0fef87 (GDD v0.7.0). These are placeholders pending a listening pass.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

The handoff's two music entries and four banter entries were not generated. Music is on hold; banter remains subtitles only. The list has no separate lantern ambience loop; lantern flames are included in ambience_lantern_ward_loop, and ward lanterns have lighting and cleanse sounds.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument.
"""

if __name__=="__main__":
    out=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out,README)
