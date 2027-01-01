#!/usr/bin/env python3
"""Set 21: original procedural SFX for claude-mode 9e8d0c9 (GDD v0.6.7).
No third-party samples, no voices, no music.
Usage: python make_sfx_2027-01-01_set21.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal
SEED=31000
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

# ---- Lian low sweep ----
for v in range(2):
    d=.80;t=T(d);u=t/d
    base=[780,1050][v]
    phase=2*np.pi*np.cumsum([38,47][v]+22*u)/SR
    stick=.55+.45*(.5+.5*np.sin(phase+1.4*np.sin(2*np.pi*3.1*t)))**2
    x=.65*norm(sweep_noise(d,[base,base*1.4,base*1.9,base*1.5],.45))*stick
    x+=.035*noise(d,700,6500)*stick
    x+=[.16,.20][v]*glide(d,[base*2.1,base*2.35,base*2.6],(1,.35,.12))*(.6+.4*stick)
    peak=[.78,.72][v]
    x*=np.where(u<peak,(.18+.82*np.sin(.5*np.pi*np.minimum(u/peak,1))**2),np.cos(.5*np.pi*np.clip((u-peak)/(1-peak),0,1)))
    x+=.12*grains(d,[8,11][v],2500,8000,dec=.55)
    add(f"low_sweep_scrape_v2_{v+1:02d}",band(x,450,8500),-7,
        f"Lian low-sweep scrape v2, variant {v+1}: gritty blade-on-floor friction, thin rising blade squeal and sparks, rebuilt over the 0.80 s startup. Replaces set 4 low_sweep_scrape_{v+1:02d}.",
        f"{S}, red, Lian Low spinning sweep, startup frame 0; 0.80 s (48f). Layer under the primary red telegraph; fade out over 30 ms if interrupted")

# ---- Rhea delayed windups: every allowed 0.05 s step ----
for k in range(7):
    for kind in ["ram","vent"]:
        d=round((1.10 if kind=="ram" else 1.00)+.05*k,2)
        t=T(d);u=t/d;ms=int(round(d*1000))
        # Initial drive, a lower strained hold, then a rise in the final 0.20 s.
        e=env(d,[(0,.18),(.18,.48),(d-.38,.57),(d-.20,.64),(d-.035,1),(d,.7)])
        if kind=="ram":
            x=.13*glide(d,[300,390,440,620],(1,.4))*(e)
            x+=.28*sweep_noise(d,[500,800,1100,1400,2200])*e
            put(x,.40*clack(550),0)
            put(x,.65*clack(850,.12),d-.30)
            name=f"sfx_boss_brawler_ram_windup_delayed_{ms}ms"
            desc=f"Rhea Phase 2 delayed ram windup: {d:.2f} s furnace drive with a strained middle hold and a final rise; locking clack at {d-.30:.2f} s, 0.30 s before the charge."
            move="Charging shoulder ram"
        else:
            x=.35*sweep_noise(d,[900,1300,1800,2400,4500],.7)*e
            x+=.16*glide(d,[330,440,520,660],(1,.2))*e*(.85+.15*np.sin(2*np.pi*np.cumsum(17+9*u)/SR))
            for frac,f in [(0,600),(.19,680),(.43,760),(.67,840),(.86,920)]:
                put(x,clack(f,.06),frac*d,.30)
            put(x,.25*metal(.18,430,.04,.7),0)
            name=f"sfx_boss_brawler_vent_pressure_delayed_{ms}ms"
            desc=f"Rhea Phase 2 delayed vent windup: {d:.2f} s of opening furnace valves and rising pressure, with uneven valve clicks and a stronger final 0.20 s."
            move="Vent burst"
        add(name,band(x,280,10000),-14,desc,
            f"{S}, red, Rhea Phase 2, {move}, Delayed swing with startupSeconds = {d:.2f} s, from OnBossTimingVariant {P}; replaces the set 8 base windup for this startup only")

# ---- Noa ----
for v in range(2):
    d=[.25,.28][v]
    x=.8*norm(whoosh(d,[[650,1500,2800,1500],[550,1200,2400,1300]][v],.28))
    put(x,noise(.045,900,3500)*ad(.045,.003,.012),.015,.10)
    put(x,.20*metal(.10,[3100,3500][v],.025,.6),.035)
    put(x,.12*metal(.08,[4200,4600][v],.018,.5),.060)
    add(f"noa_kick_{v+1:02d}",band(x,280,10000),-9,
        f"Noa kick {v+1}: a quick boot swing with a leather snap and a small spur rattle. Movement only; contact audio remains on OnParryResolved.",
        f"{A}, Noa N2b roundhouse kick, N6 Wall-off boot kick, N7b front kick and N8 Sliding heel kick. Do not play another swing for the same kick")

d=1.05
x=impact(d,1.0,720)*.65
x+=.32*sweep_noise(d,[3200,2400,1300,900])*(.45+.55*np.sin(2*np.pi*np.cumsum(55+20*np.sin(2*np.pi*3*T(d)))/SR)**2)*ad(d,.008,.18)
for at,f,g in [(.015,1250,.35),(.09,1800,.30),(.18,920,.40),(.29,1450,.30),(.41,1100,.25),(.56,1650,.20),(.73,980,.15),(.86,1350,.10)]:
    put(x,clack(f,.12),at,g)
x+=.10*grains(d,26,1800,9000,dec=.30)
# Lasso spool unwinds briefly after the frame breaks free.
sp=.48
x[N(.12):N(.12)+N(sp)] += .10*glide(sp,[700,520,360],(1,.5,.2))*(.6+.4*np.sin(2*np.pi*38*T(sp)))*swell(sp,.25)
add("noa_gun_rig_tear_01",x,-4,
    "Noa gun-rig tear: a heavy snap as both holsters and the hip frame break free, with electrical sparks, falling metal parts and the lasso spool briefly unwinding.",
    "OnBossGearTear(G4, gun_rig), at 0.90 s in Noa's final gear-tear beat; replaces the shared set 13 sfx_boss_gear_tear_01 for Noa. Keep the separate boss-gear intake")

# ---- Rhea overdrive v02 ----
d=8.0;t=T(d)
def circ(dst,src,at,g=1):
    idx=(N(at)+np.arange(len(src)))%len(dst)
    np.add.at(dst,idx,g*src)

x=np.zeros(N(d))
# Aperiodic smooth drift made from several non-repeating knots.
knots=np.array([0,.43,1.21,1.56,2.37,3.08,3.41,4.46,5.02,5.83,6.11,7.02,7.64,8.0])
vals=rng.uniform(.55,1.0,len(knots)-1)
drift=np.zeros(N(d))
for i in range(len(knots)-1):
    a,b=knots[i],knots[i+1]
    va=vals[i];vb=vals[(i+1)%len(vals)]
    m=(t>=a)&(t<b)
    z=(t[m]-a)/(b-a)
    drift[m]=va+(vb-va)*(.5-.5*np.cos(np.pi*z))
x=.55*pnoise(d,45,125)*drift
x+=.22*np.sin(2*np.pi*q(61,d)*t+.8*np.sin(2*np.pi*t/d))*drift

throb_times=[.12,.79,1.31,2.46,2.91,3.37,4.62,5.18,6.37,6.69,7.51]
hiss_times=[.28,.94,1.83,2.17,3.02,3.71,4.19,5.36,5.89,6.52,7.23,7.82]
for k,at in enumerate(throb_times):
    dd=float(rng.uniform(.24,.48));tt=T(dd)
    f=rng.uniform(52,72)+22*np.exp(-tt/.06)
    th=np.sin(2*np.pi*np.cumsum(f)/SR)*swell(dd,.23)
    circ(x,th,at,float(rng.uniform(.35,.95)))
for k,at in enumerate(hiss_times):
    dd=float(rng.uniform(.18,.62))
    h=band(noise(dd,4800,10000),4600,11000)*swell(dd,float(rng.uniform(.15,.4)))
    circ(x,h,at,float(rng.uniform(.10,.30)))

# Leave the red (150-1200 Hz) and white (1000-4500 Hz) telegraph regions clear.
f=np.fft.rfftfreq(len(x),1/SR)
h=np.full(len(f),10**(-30/20))
h[f<=115]=1
m=(f>115)&(f<165);z=(f[m]-115)/50
h[m]=10**((-30*z)/20)
m=(f>=4500)&(f<5200);z=(f[m]-4500)/700
h[m]=10**((-30+30*z)/20)
h[f>=5200]=1
h[f>12000]=10**(-30/20)
h[0]=0
x=np.fft.irfft(np.fft.rfft(x)*h,n=len(x))
add("sfx_boss_brawler_overdrive_v02_loop",x,-24,
    "Rhea Phase 2 overdrive v02: 8.00 s seamless loop of irregular low hydraulic throbs, furnace rumble and uneven high hydraulic hisses. No regular pulse. The 165-4500 Hz telegraph range is strongly reduced. Supersedes set 8 sfx_boss_brawler_overdrive_loop.",
    "OnPhaseChanged(new phase), Rhea Phase 2 only; loop until OnBossShutdown, OnEncounterReset or player death. Dedicated source; duck during white and red telegraphs and never duck the telegraphs",loop=True)

# ---- Cinematics ----
d=6.0;t=T(d)
gust=.72+.13*np.sin(2*np.pi*t/d+.4)+.08*np.sin(2*np.pi*3*t/d+1.2)+.05*np.sin(2*np.pi*5*t/d+2)
x=.38*pnoise(d,120,1100,-.35)*gust
x+=.12*pnoise(d,900,3200,-.25)*(.7+.18*np.sin(2*np.pi*2*t/d+1))
x+=.12*np.sin(2*np.pi*120*t)+.06*np.sin(2*np.pi*240*t)+.025*np.sin(2*np.pi*360*t)
add("amb_lounge_air_loop",band(x,80,6000),-22,
    "Lounge ambience: 6.00 s seamless high-altitude wind with gentle gusts and a soft electrical hum.",
    "Title screen, fade in with the title over 0-1.0 s; continue through arrival (TL_Arrival 0.0 s), picking and TL_Sweet. Keep one source. Lower by about 6 dB at TL_Kidnapping 24.2 s; hard-stop at 26.0 s or on skip",loop=True)

d=1.20;x=np.zeros(N(d))
put(x,bell(1.2,midi(76),.32),0,.7)
put(x,bell(1.08,midi(83),.30),.12,.5)
put(x,bell(.90,midi(88),.22),.24,.16)
x+=.035*noise(d,2000,6000)*swell(d,.15)
add("lounge_display_on_01",band(x,300),-15,
    "Lounge display on: a soft three-part chime with a faint electronic shimmer.",
    "TL_Arrival at 1.0 s, start of the 1.0-2.5 s Pairing Lounge location card")

d=.50;x=np.zeros(N(d))
t=T(d)
x+=.25*sweep_noise(d,[1200,2500,4500,3000])*swell(d,.3)
for k,m in enumerate([88,91,95]):
    put(x,bell(d-k*.035,midi(m),.11),k*.035,.35)
add("lounge_chosen_appear_01",band(x,600),-14,
    "Chosen girl appears: a light, warm crystal shimmer resolving quickly, 0.50 s.",
    "OnCinematicStarted(\"sweet\"), TL_Sweet at 0.0 s; ends by 0.5 s")

d=1.0;x=np.zeros(N(d))
x+=.40*sweep_noise(d,[300,650,1400,700])*swell(d,.25)
x+=.45*glide(d,[110,98,82],(1,.35,.1))*ad(d,.04,.30)
for at,f in [(0,midi(64)),(.11,midi(65)),(.23,midi(70)),(.39,midi(71))]:
    put(x,bell(d-at,f,.16),at,.20)
put(x,.30*metal(.3,480,.07,.5),0)
add("lounge_rival_appear_01",band(x,60,7000),-12,
    "Rivals appear: a single low metallic swell and a darker, unsettled cluster of tones lasting 1.0 s. Separate footsteps remain on the Timeline.",
    "OnCinematicStarted(\"kidnapping\"), TL_Kidnapping at 0.0 s, as the portrait display fades out over 0.0-1.0 s")

d=.35;x=np.zeros(N(d))
x+=.18*whoosh(d,[1800,3500,2200],.25)
put(x,bell(.30,midi(84),.065),.01,.65)
put(x,bell(.22,midi(91),.055),.08,.30)
add("lounge_sector_card_01",band(x,700),-17,
    "Sector card: a short, quiet interface flick and a soft two-note tick.",
    "OnSectorCard(sectorId, girlId), TL_Kidnapping at 3.4, 7.4 and 11.4 s; keep quieter than the surrounding cues")

def hatch(opening):
    d=.60;t=T(d);u=t/d
    x=np.zeros(N(d))
    move=.58 if opening else .50
    fr=[180,260] if opening else [250,170]
    motor=glide(move,fr,(1,.55,.3,.15))*(.75+.25*np.sin(2*np.pi*23*T(move)))
    air=sweep_noise(move,[500,1000,1600,800] if opening else [1400,1000,650,400])
    put(x,(.35*motor+.35*air)*np.sin(np.pi*np.linspace(0,1,N(move)))**.6,.01 if opening else 0)
    if opening:
        put(x,clack(620,.10),0,.55)
        put(x,noise(.40,1800,6500)*ad(.40,.015,.13),.025,.20)
        put(x,.65*metal(.12,310,.035,.6),.48)
    else:
        put(x,clack(740,.08),0,.30)
        put(x,.85*impact(.10,.7,360),.50)
        put(x,.45*metal(.08,730,.02,.6),.52)
    return x
add("lounge_hatch_open_01",hatch(True),-10,
    "Lounge hatch opens over 0.60 s: latch release and pressure hiss, two sliding leaves, and a damped stop near the end.",
    "OnLoungeHatchOpening, TL_Kidnapping at 20.0 s; ends at 20.6 s")
add("lounge_hatch_close_01",hatch(False),-9,
    "Lounge hatch closes over 0.60 s: sliding leaves, followed by a heavy closing impact and locking latch in the final 0.10 s.",
    "OnLoungeHatchClosing, TL_Kidnapping at 22.4 s; ends when OnLoungeHatchClosed fires at 23.0 s")

d=.30;x=np.zeros(N(d))
put(x,clack(1300,.08),0,.65)
put(x,clack(950,.10),.075,.55)
put(x,.45*whoosh(.25,[1800,1200,700],.3),.04)
put(x,.14*metal(.18,2100,.05,.7),.08)
add("lounge_rack_release_01",band(x,300),-12,
    "Rack release: two small mechanical unlatching clicks and a brief slip of the sheathed katana.",
    "OnKatanaDropped, TL_Kidnapping at 23.0 s; the katana slips from the wall rack")

d=.80;x=np.zeros(N(d))
put(x,sub(d,80,58,hold=.01,dec=.055),0,.65)
put(x,noise(d,300,3200)*ad(d,.002,.025),0,.55)
put(x,.35*metal(d,640,.07,.8),0)
put(x,.45*metal(.25,880,.05,.7),.13)
put(x,.30*noise(.08,700,4000)*ad(.08,.002,.015),.13)
put(x,.22*metal(.16,1050,.035,.7),.23)
put(x,.12*noise(.12,1000,3500)*ad(.12,.003,.025),.32)
add("lounge_katana_drop_01",x,-9,
    "Katana drop: the sheathed katana lands on the floor with a dull body impact, then two smaller metallic scabbard bounces.",
    "TL_Kidnapping at 23.6 s, when the katana reaches the floor, 0.60 s after OnKatanaDropped")

d=2.0;t=T(d);u=t/d
e=env(d,[(0,0),(.12,.65),(.45,.85),(1.4,.75),(1.82,.5),(2,0)])
x=.50*pnoise(d,45,180)*e
x+=.18*glide(d,[95,120,105],(1,.4,.2))*e
x+=.16*sweep_noise(d,[350,700,1100,600])*e
put(x,.65*metal(.4,180,.10,.5),0,.8)
put(x,.5*clack(340,.15),.015)
put(x,.35*metal(.25,240,.07,.5),1.73)
for k,m in enumerate([60,64,67,72]):
    put(x,.10*bell(1.5,midi(m),.55)*np.minimum(T(1.5)/.25,1),.35+k*.08)
add("ending_cradle_open_01",x,-8,
    "Cradle doors open over 2.0 s: heavy locks release, a deep mechanism grinds as the doors split, and a soft warm shimmer enters as light spills out.",
    "OnCradleOpened, TL_Ending at 2.50 s after the final deathblow starts; ends at 4.50 s")

README="""# Conformance fixes and cinematic SFX: set 21, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: docs/GDD.md v0.6.7 and docs/design/ on claude-mode at 9e8d0c9. Events marked (proposed) are the specs' proposed events or, where noted, audio suggestions.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Playback notes

- Lian: the two 0.80 s low-sweep scrapes replace set 4 low_sweep_scrape_01-02. Keep the old 0.70 s files as legacy.
- Rhea: select the delayed windup whose duration equals the startupSeconds rolled at frame 0. All seven allowed delays are rendered for both moves, at pitch 1.00. Straight startups keep the set 8 base windups. Fade out interrupted windups over 20-40 ms.
- Rhea overdrive v02 supersedes set 8 sfx_boss_brawler_overdrive_loop. Both loops in this set are periodic; loop the whole file.
- Noa gun-rig tear starts at 0.90 s in the gear-tear beat and lasts 1.05 s, like the shared gear-tear. It continues under the 1.30 s refit; the existing rule fades remaining gear-tear audio at 2.50 s.
- Cinematic one-shots: stop the current segment's one-shots when that segment is skipped, and do not play skipped cues. Lounge ambience should persist across the opening sequences rather than restart at each one.
- Mixer: Astra and Vela's shutdown sound is ducked under the gear-tear; Rhea's overdrive loop is ducked under white and red telegraphs. See unity-audio-integration.md. Both choices were confirmed by the designer.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__=="__main__":
    out=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out,README)
