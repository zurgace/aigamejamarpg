#!/usr/bin/env python3
"""Set 7: original procedural SFX for the Sector 3 Astra and Titan boss.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SR = 48000
rng = np.random.default_rng(15000)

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
    """Smoothly morph between band-limited noise bands."""
    u = U(d)
    pos = np.linspace(0, 1, len(centers))
    x = np.zeros(N(d))
    for c in centers:
        lo = max(40, c * 2 ** -width)
        hi = min(18000, c * 2 ** width)
    bands = [noise(d, max(40, c * 2 ** -width), min(18000, c * 2 ** width)) for c in centers]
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
 # Peaking cut around 220 Hz.
 A=10**(db/40); w=2*np.pi*220/SR; alpha=np.sin(w)/(2*.8)
 b=np.array([1+alpha*A,-2*np.cos(w),1-alpha*A])
 a=np.array([1+alpha/A,-2*np.cos(w),1-alpha/A])
 return signal.lfilter(b/a[0],a/a[0],x,axis=0)

def impact(d, heavy=1.0, metallic=650):
 x=np.zeros(N(d))
 put(x,sub(d,64,42 if heavy>1 else 45,hold=.10+.06*heavy,dec=.22+.13*heavy),0,.85)
 # Shape upper layers separately so brief peaks do not force the whole impact down.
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

def widen(x, amount=.22, length=1.2):
 """Centered low end; independent diffuse upper-band reverb for cinematic stereo."""
 n=len(x)
 dry_low=filt(x,"lowpass",180,3)
 dry_high=x-dry_low
 out=np.zeros((n,2))
 d=min(length,n/SR)
 for c in range(2):
  ir=noise(d,350,6000)*np.exp(-T(d)/(d/4.5))
  ir[:N(.012)]*=np.linspace(0,1,N(.012))
  wet=signal.fftconvolve(dry_high,ir)[:n]
  wet*=np.std(dry_high)/(np.std(wet)+1e-12)
  out[:,c]=x+amount*wet
 return out

S="OnEnemyAttackStarted (startup frame 0)"
A="OnEnemyAttackActive (first active frame)"
P="(proposed)"

# Phase 1: crystalline astrolabe energy.
for i in range(3):
 d=[.36,.38,.34][i]
 t=T(d)
 base=[1318.51,1479.98,1174.66][i]
 x=.35*glide(d,[base*1.35,base,base*.5],(1,.35,.12))*ad(d,.002,.09)
 x+=.18*metal(d,base*.75,.10)
 x+=.20*sweep_noise(d,[4500,2800,1200])*ad(d,.003,.10)
 x+=.10*np.sin(2*np.pi*base*1.5*t)*ad(d,.005,.07)*(1+.4*np.sin(2*np.pi*38*t))
 add(f"astra_bolt_launch_{i+1:02d}",filt(x,"highpass",280),-10,
     f"Astra energy bolt launch {i+1}: bright crystalline zap and short orbital shimmer. No sub-bass.",
     f"{A}, Astra / Sector 3 Conductor Energy bolt volley, bolt {i+1}")

d=.90;t=T(d);u=U(d)
x=.35*glide(d,[midi(76),midi(83),midi(88)],(1,.22,.08))*(.15+.85*u**1.5)
x+=.12*np.sin(2*np.pi*np.cumsum(midi(83)*2*(1+.004*np.sin(2*np.pi*9*t)))/SR)*u
x+=.12*sweep_noise(d,[1200,2400,4200])*u**1.4
x*=.8+.2*np.sin(2*np.pi*np.cumsum(12+20*u)/SR)
add("astra_lance_tell_01",filt(x,"highpass",350),-17,
 "Thin rising crystalline lance charge, 0.90 s; quiet layer under the white telegraph.",
 f"{S}, white Energy lance; layer with telegraph_white")

d=.65;t=T(d)
x=.38*glide(d,[1760,1318.5,659.25,493.88],(1,.45,.22,.08))*ad(d,.0015,.18)
x+=.30*sweep_noise(d,[6500,4000,1800,1000])*ad(d,.002,.16)

put(x,metal(.60,987.77,.18),0,.20)
put(x,sub(.40,64,55,hold=.03,dec=.07),0,.18)
add("astra_lance_launch_01",x,-7,
 "Energy lance launch: focused bright beam, crystalline snap and a brief light low pulse.",
 f"{A}, Energy lance launch")

d=.90;t=T(d);u=U(d)
x=.40*sweep_noise(d,[450,900,1600,2800,5000])*u**1.8
x+=.18*glide(d,[midi(52),midi(55),midi(59),midi(64)],(1,.5,.25))*u**1.5
x*=.8+.2*np.sin(2*np.pi*np.cumsum(6+18*u)/SR)
add("astra_pull_suction_01",filt(x,"highpass",150),-13,
 "Pull wave warning: reversed-feeling inward suction rising for 0.90 s. No sub-bass.",
 f"{S}, red Pull wave; layer with telegraph_red")

d=.48
x=.40*sweep_noise(d,[2200,1300,650,400])*swell(d,.20)
x+=.30*glide(d,[midi(71),midi(64),midi(52)],(1,.35,.1))*ad(d,.008,.12)
add("astra_pull_release_01",filt(x,"highpass",150),-10,
 "Pull wave release: short inward-to-outward vortex and descending electronic sweep.",
 f"{A}, Pull wave")

# Growth and core.
d=1.40;t=T(d);u=U(d)
x=.25*sweep_noise(d,[700,1400,2600,4200,1800])*swell(d,.72)
x+=.16*glide(d,[midi(64),midi(71),midi(76),midi(83)],(1,.3,.12))*swell(d,.75)*(.65+.35*np.sin(2*np.pi*7*t))
x+=.12*metal(d,midi(83),.22,.7)
put(x,sub(.58,60,49,.06,.14),.82,.55)
put(x,metal(.55,740,.16),.82,.25)
put(x,noise(.15,1000,6000)*ad(.15,.002,.025),.82,.18)
add("titan_core_absorb_01",x,-6,
 "Titan Core absorption: crystalline energy streams upward, then locks into the gauntlet with a metallic pulse at 0.82 s.",
 f"OnTitanCoreAbsorbed {P}; lock point at 0.82 s into the clip")

for i in range(2):
 d=2.40;t=T(d);u=U(d)

 # Low harmonic modulation kept above the sub region; sub only as a restrained swell.
 ph=2*np.pi*np.cumsum(midi(40)*(1+.08*u))/SR
 x=.20*(np.sin(2*ph)+.65*np.sin(3*ph)+.4*np.sin(4*ph)+.2*np.sin(6*ph))
 x+=.16*np.sin(2*np.pi*np.cumsum(49+12*u)/SR)*(0.4+.6*u)
 x+=.20*sweep_noise(d,[600,900,1500,2400,1800])*(.35+.65*np.sin(np.pi*u))
 x*=.78+.22*np.sin(2*np.pi*np.cumsum(5+9*u+2*i)/SR)
 for k,at in enumerate([.12,.48,.82,1.12,1.43,1.73,2.02]):
  put(x,metal(.30,[520,650,780,610][(k+i)%4]*(1-.12*i),.07),at,.13+.02*i)
  put(x,noise(.12,1000,4500)*ad(.12,.004,.025),at,.10)
 put(x,glide(.9,[midi(76-5*i),midi(83-5*i)],(1,.2))*swell(.9,.5),.35,.08)
 x*=np.minimum(t/.10,1)*np.minimum((d-t)/.12,1)
 add(f"titan_growth_{i+1:02d}",widen(clear_mud(x),.18,.8),-5 if i else -6,
     ("P1 to P2 growth, 2.40 s: rising mechanical strain, locking armor plates and a restrained low swell."
      if i==0 else "P2 to P3 growth, 2.40 s: heavier armor grind, denser plate locks and a deeper low swell."),
     f"OnTitanGrowthStarted {P}, growth to phase {i+2}")

d=1.30
x=impact(d,.85,520)
x+=.10*metal(d,midi(76),.35)
add("titan_growth_settle_01",clear_mud(x),-4,
 "Growth settle: heavy armor lock and controlled 64–45 Hz impact with a short metallic ring.",
 f"OnTitanGrowthEnded {P}")

# Giant attacks.
for name,d,desc,event in [
 ("titan_sweep_tell_01",1.10,"Giant palm sweep warning, 1.10 s: increasing air displacement and armor creaks under the red alarm.","Giant palm sweep"),
 ("titan_stomp_tell_01",1.20,"Giant stomp warning, 1.20 s: tightening leg servos, creaking armor and a light rising low pulse under the red alarm.","Giant stomp")]:
 t=T(d);u=U(d)
 x=.30*sweep_noise(d,[500,750,1100,1700] if "sweep" in name else [600,850,1200,1400])*(.15+.85*u**1.3)
 x+=.12*glide(d,[midi(52),midi(55),midi(59)],(1,.5,.25))*u*(.7+.3*np.sin(2*np.pi*11*t))
 x+=.08*pnoise(d,45,75)*u**2
 for at in ([.20,.52,.82] if "stomp" in name else [.18,.60]):
  put(x,metal(.22,830 if "sweep" in name else 570,.05),at,.10)
 add(name,filt(clear_mud(x),"highpass",40),-13,desc,f"{S}, red {event}; layer with telegraph_red; 2D")

d=.78
x=.40*sweep_noise(d,[550,900,1800,1200,550])*swell(d,.32)
x+=.12*noise(d,2500,6000)*swell(d,.3)
x+=.18*glide(d,[75,65,60])*swell(d,.35)
add("titan_palm_sweep_01",clear_mud(x),-8,
 "Giant palm sweep: broad, heavy air displacement passing quickly, without a heavy impact.",
 f"{A}, Giant palm sweep")

d=1.80
x=impact(d,1.25,480)
x+=.10*sweep_noise(d,[1800,1400,800,600])*ad(d,.01,.40)
add("titan_stomp_01",clear_mud(x),-2.5,
 "Giant stomp: sharp floor crack, armor clank, scattering debris and a long 64–42 Hz impact. Low mids are reduced to avoid mud.",
 f"{A}, Giant stomp foot contact")

d=.32
x=.35*noise(d,1200,6500)*ad(d,.0015,.018)
x+=.30*metal(d,1174.66,.045)
x+=.20*sweep_noise(d,[3000,1500,800])*swell(d,.25)
put(x,sub(.28,62,52,.02,.06),0,.35)
add("titan_flick_launch_01",x,-6,
 "Finger flick launch: sharp metallic snap releasing an expanding shockwave.",
 f"{A}, Finger flick shockwave")

d=1.50
x=.30*pnoise(d,550,3000)*(.7+.3*np.sin(2*np.pi*6*T(d)))
x+=.13*pnoise(d,3000,6500)*(.6+.4*np.sin(2*np.pi*11*T(d)))
x+=.18*np.sin(2*np.pi*q(midi(64),d)*T(d))
x+=.10*np.sin(2*np.pi*q(midi(71),d)*T(d))
add("titan_shockwave_travel_loop",x,-12,
 "Moving shockwave: rushing air, gritty debris and a faint E/B electronic edge. Follow the traveling ring.",
 f"{A}, Finger flick shockwave; stop when the ring reaches the rim, breaks or resets; optional quieter reuse after the stomp",True)

d=1.20
x=impact(d,.75,880)
x+=.18*sweep_noise(d,[3500,2200,1000,600])*ad(d,.005,.22)
add("titan_shockwave_impact_01",clear_mud(x),-4,
 "Shockwave impact: bright pressure burst and debris over a medium-heavy 64–45 Hz hit.",
 "OnParryResolved with Hit from Sector 3 Conductor, Finger flick shockwave; replaces player_damage")

# Cinematic giant punch.
d=1.20;t=T(d);u=U(d)
rise=.12+.88*np.clip(t/1.10,0,1)**1.7
x=.42*glide(d,[82.41,98,110,123.47,146.83],(1,.65,.45,.28,.15))*rise
x+=.28*sweep_noise(d,[400,650,1100,1900,3200,5200])*rise
x+=.18*glide(d,[55,58,61,64],(1,))*rise
x+=.10*glide(d,[midi(76),midi(77),midi(83),midi(87)],(1,.2))*u**2
x*=.82+.18*np.sin(2*np.pi*np.cumsum(4+20*u**1.5)/SR)
for at,g in [(0,.25),(.40,.30),(.80,.38)]:
 put(x,metal(.25,610,.055),at,g)
 put(x,noise(.16,900,4000)*ad(.16,.004,.035),at,g*.6)
# Brief dip at the very end creates a moment of suspense before slow motion.
x*=1-.55*np.clip((t-1.12)/.08,0,1)
add("titan_punch_windup_01",widen(clear_mud(x),.20,.7),-4,
 "Giant punch wind-up, exactly 1.20 s: three rising mechanical pulses, accelerating energy and low rumble, dipping just before slow motion. For gameplay and the trailer.",
 f"{S}, giant punch or each strike of double giant punch; do not also trigger from OnGiantPunchWindupStarted {P}")

d=.90;t=T(d)
x=.30*sweep_noise(d,[1600,1100,650,500])*swell(d,.3)
x+=.18*glide(d,[midi(59),midi(58),midi(55)],(1,.35,.1))*swell(d,.35)
x+=.15*glide(d,[61.74,58.27,55],(1,))*swell(d,.4)
x+=.06*np.sin(2*np.pi*midi(87)*t)*swell(d,.5)
add("titan_punch_slowmo_01",widen(x,.25,.6),-11,
 "Slow-motion fist approach: stretched dark air movement and an uneasy sustained tone. Lasts 0.90 s for the assist window; cut on the outcome, or fade at 0.60 s in the normal window.",
 f"OnGiantPunchSlowMoStarted {P}; real time; stop on OnParryResolved")

d=2.65;t=T(d)
x=impact(d,1.45,990)
x+=.38*noise(d,2200,10000)*ad(d,.001,.018)
for f,g in [(1480,.30),(2217,.22),(2963,.16),(3951,.10),(1110,.12)]:
 x+=g*np.sin(2*np.pi*f*t+.3*np.sin(2*np.pi*5*t))*ad(d,.0015,.65)

# Stretch a synthetic metallic burst by slowing its playback, preserving a long cinematic tail.
srcd=.40;st=T(srcd)
src=.5*metal(srcd,1320,.13)+.25*noise(srcd,1800,8000)*ad(srcd,.002,.10)
stretched_d=.75
# Playback rate moves from 1/4 toward normal over the 0.60 s + 0.15 s reference span.
tt=T(stretched_d)
rate=np.interp(tt,[0,.10,.60,.75],[.30,.30,.48,1.0])
pos=np.cumsum(rate)
pos=np.clip(pos,0,len(src)-1)
stretched=np.interp(pos,np.arange(len(src)),src)
stretched*=np.clip((stretched_d-tt)/.12,0,1)
put(x,stretched,.10,.45)

# Resonant elongated chord, dark during the stretched section and brighter after it.
tail=np.zeros(N(d))
for m,g in [(64,.24),(71,.18),(76,.16),(79,.12),(83,.08)]:
 tail+=g*np.sin(2*np.pi*midi(m)*t+.15*np.sin(2*np.pi*3*t))
te=np.sin(.5*np.pi*np.clip((t-.06)/.14,0,1))**2*np.exp(-np.maximum(t-.2,0)/.75)
x+=tail*te
open_env=np.clip((t-.60)/.25,0,1)*np.exp(-np.maximum(t-.85,0)/.45)
x+=.16*sweep_noise(d,[1000,1800,3500,5000,2500])*open_env
x+=.08*grains(d,24,2500,9000,dec=.65)
add("titan_spectacle_parry_01",widen(clear_mud(x),.35,1.7),-1,
 "Spectacle parry: immediate bright blade crack and the strongest sustained 64–42 Hz impact, followed by a stretched metallic tail and opening cinematic reverb. Designed around 0.60 s slow motion plus the 0.15 s return to normal speed; full tail 2.65 s.",
 "OnParryResolved with Perfect from Sector 3 Conductor, giant punch or double giant punch; replaces perfect_parry; real time")

d=1.50
add("titan_punch_hit_01",clear_mud(impact(d,1.0,550)+.15*sweep_noise(d,[1800,900,500])*ad(d,.01,.3)),-3.5,
 "Missed giant punch: heavy gauntlet blow and outward air burst with a 64–45 Hz impact.",
 "OnParryResolved with Hit from Sector 3 Conductor, giant punch or double giant punch; replaces player_damage")

# Traversal energy rings.
d=1.20;t=T(d);u=U(d)
x=.32*glide(d,[midi(52),midi(55),midi(59),midi(64)],(1,.5,.3,.15))*(.15+.85*u)
x+=.13*sweep_noise(d,[600,1000,1800,2600])*u
x*=.75+.25*np.sin(2*np.pi*np.cumsum(5+12*u)/SR)
add("energy_ring_warning_01",filt(x,"highpass",150),-13,
 "Energy ring warning: 1.20 s rising hum and electric shimmer.",
 f"OnEnergyRingWarning(ringId) {P}, start of the 1.2 s warning for a Sector 3 traversal ring")

d=.45
x=.35*glide(d,[midi(52),midi(64),midi(71)],(1,.4,.2))*ad(d,.006,.13)
x+=.25*sweep_noise(d,[700,1800,3200,1600])*swell(d,.25)
put(x,sub(.35,60,48,.02,.07),0,.30)
add("energy_ring_spawn_01",x,-9,
 "Energy ring activation: quick upward electric surge and a light low pulse.",
 f"OnEnergyRingActivated(ringId) {P}, start of the 0.8 s active phase")

d=1.60;t=T(d)
x=.25*pnoise(d,700,3500)*(.65+.35*np.sin(2*np.pi*5*t))
x+=.25*np.sin(2*np.pi*q(164.8138,d)*t)
x+=.12*np.sin(2*np.pi*q(329.6276,d)*t+.5)
x+=.10*np.sin(2*np.pi*q(493.883,d)*t)*( .6+.4*np.sin(2*np.pi*2.5*t))
x+=.06*pnoise(d,3500,7000)*(.5+.5*np.sin(2*np.pi*7.5*t))
add("energy_ring_active_loop",x,-14,
 "Energy ring active field: steady E/B electrical hum and rotating shimmer. The traversal ring is active for 0.8 s, so it uses only the beginning of this loop.",
 f"OnEnergyRingActivated(ringId) {P}; loop until the active phase ends",True)

for i in range(2):
 d=[.55,.62][i]
 x=.40*sweep_noise(d,[700,1400,3200,1600,600] if i==0 else [850,1800,2800,1300,650])*swell(d,.45)
 x+=.16*glide(d,[midi(83),midi(80),midi(76)] if i==0 else [midi(76),midi(79),midi(74)],(1,.25))*swell(d,.45)
 x*=.85+.15*np.sin(2*np.pi*28*T(d))
 add(f"energy_ring_passby_{i+1:02d}",filt(x,"highpass",250),-12,
     f"Energy ring or shockwave pass-by {i+1}: brief electric air sweep without an impact or sub-bass.",
     f"OnEnergyRingPassBy(ringId) {P}, player passes near a ring or jumps over a Finger flick shockwave; alternate variants")

def finish(name,x,peak,loop):
 x=np.asarray(x,dtype=float).copy()
 if loop:
  x-=np.mean(x,axis=0)
  cost=x*x+4*(x-np.roll(x,1,axis=0))**2
  # Preserve the periodic signal while choosing a gentle starting point.
  w=N(.2)
  best=None
  candidates=np.argsort(cost)[:min(len(x),N(.1))]
  for c in candidates[::8]:
   if c<w or c+w>len(x): continue
   left=np.mean(x[c-w:c]**2);right=np.mean(x[c:c+w]**2)
   score=abs(10*np.log10(left/right))+cost[c]/np.mean(x*x)
   if best is None or score<best[0]:best=(score,int(c))
  x=np.roll(x,-best[1],axis=0)
  return x/np.max(np.abs(x))*10**(peak/20)
 x=filt(x,"highpass",32,3)
 fi=min(N(.0015),len(x)//8)
 fo=min(N(.06),len(x)//5)
 if name in ("astra_pull_suction_01","astra_lance_tell_01","titan_punch_windup_01","titan_sweep_tell_01","titan_stomp_tell_01","energy_ring_warning_01"):
  fo=N(.015)
 e=np.ones(len(x))
 e[:fi]=np.sin(np.linspace(0,np.pi/2,fi))**2
 e[-fo:]=np.cos(np.linspace(0,np.pi/2,fo))**2
 x*=e if x.ndim==1 else e[:,None]
 x[0]=0;x[-1]=0
 return x/np.max(np.abs(x))*10**(peak/20)

def main():
 outdir=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
 os.makedirs(outdir,exist_ok=True)
 script=os.path.basename(__file__)
 rows=[]
 for name,x,peak,desc,event,loop in sounds:
  y=finish(name,x,peak,loop)
  sf.write(os.path.join(outdir,name+".wav"),y,SR,subtype="PCM_24")
  ch="mono" if y.ndim==1 else "stereo"
  rows.append(f"| {name}.wav | {len(y)/SR:.3f} s | {ch} | {desc} | {event} | {'yes' if loop else 'no'} | procedural, generated by {script}, original work |")
 text=f"""# Sector 3 Astra and Titan placeholder SFX — set 7, 2027-01-01

{len(sounds)} original procedural sounds. All files are 48 kHz, 24-bit PCM WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: boss-sector3-astra.md and GDD v0.5.7 on claude-mode at 266231b6.

Cinematic growth, wind-up, slow-motion and spectacle-parry sounds are stereo, with the low end centered. Other files are mono for placement in the arena. Event names and their status follow the boss spec; events marked (proposed) are not yet implemented.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
"""+"\n".join(rows)+f"""

## Reused sounds

- White and red telegraphs: set 3 telegraph_white_01–02, telegraph_white_long_01 for the energy lance, and telegraph_red_01–02.
- Parries and damage: set 1 parry_clang_01–04; set 3 perfect_parry_01–04 for normal attacks; set 4 player_guard_01–03 with set 3 guard_block fallback; set 3 player_damage_01–03 for human-scale attacks.
- Player attacks on the boss and gauntlet: set 1 katana_hit; set 5 enemy_block and enemy_armored_hit; set 2 posture_break; set 3 boss_stagger and deathblow_prompt.
- Deathblows and other cinematic moments: set 2 deathblow_finisher_01–02 and land_heavy_01–02; set 3 nameplate_slam_01 and boss_shutdown_01. Use land_heavy for the Titan gauntlet landing.
- Set 3 phase_transition_stinger_01 is 2.667 s and built for 180 BPM. Do not use it for the Sector 3 growth transition; the new growth sounds and the transition music cover that sequence.

See /workspace/jam-audio/unity-audio-integration.md for exact trigger and reuse mappings.

## Playback notes

- Stop tells when an attack is interrupted. Stop shockwave and energy-ring loops on reset, player death or scene change.
- Titan Core absorb: the spec does not define the exact absorb duration. If the intent is to start this sound when the core leaves CR8, the gauntlet lock lands 0.82 s later. If OnTitanCoreAbsorbed fires only when absorption is complete, start the sound earlier from the growth Timeline **(assumption)**.
- Giant punch wind-up and spectacle parry are suitable for the trailer's optional giant-punch shot.
- Play the slow-motion and spectacle sounds in real time at pitch 1. Changing pitch would also change their duration.
- Impact clips contain sub-bass concentrated around 40–65 Hz. Warnings and pass-by sounds avoid heavy sub-bass.
- Both loops are exactly periodic; loop the whole file.

Run python {script} (Python 3 with numpy, scipy and soundfile) to regenerate. The script writes into its own folder, or into the folder passed as its first argument. These are placeholder sounds awaiting a listening pass in game.
"""
 with open(os.path.join(outdir,"README.md"),"w") as fh:
  fh.write(text)

if __name__=="__main__":
 main()

