#!/usr/bin/env python3
"""Set 18: original procedural SFX, Rhea gaps: super armor, pistons, jazzy accents, phase core vent v2.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SR = 48000
rng = np.random.default_rng(28000)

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


import json

sounds = []
def add(short, x, peak, desc, event, kind="fx", loop=False, group="boss"):
    prefix = "sfx_world_" if group == "world" else "sfx_boss_"
    # short contains the action and optional variant
    name = prefix + "brawler_" + short
    sounds.append(dict(name=name, x=np.asarray(x, dtype=float), peak=peak, desc=desc,
                       event=event, kind=kind, loop=loop, group=group))

def Z(d):
    return np.zeros(N(d))

def osc(d, f0, f1=None, curve=1.0):
    u = U(d)
    f1 = f0 if f1 is None else f1
    f = f0 * (f1/f0) ** (u ** curve)
    return 2*np.pi*np.cumsum(f)/SR

def sub(d, f=48, dec=.13, g=1.0):
    t=T(d)
    # Brief onset, then settle at a punchy 40-65 Hz fundamental.
    freq=f+38*np.exp(-t/.012)
    ph=2*np.pi*np.cumsum(freq)/SR
    return g*np.sin(ph+.15)*ad(d,.0015,dec)

def plate(d=.16, f=520, dec=.035):
    """Damped gauntlet plate: thick low-mid clank, not a ringing blade."""
    t=T(d)
    x=np.zeros(N(d))
    for r,a,k in [(1,1,1),(1.47,.65,.8),(2.13,.42,.6),(2.91,.22,.4),(4.17,.1,.25)]:
        x += a*np.sin(2*np.pi*f*r*t+.2*r)*np.exp(-t/(dec*k))
    return x*np.minimum(t/.001,1)*np.clip((d-t)/.015,0,1)

def anvil(d=.7, f=midi(76), dec=.18):
    t=T(d)
    x=np.zeros(N(d))
    for r,a in [(1,1),(1.5,.48),(2,.35),(2.76,.28),(3.71,.16)]:
        x += a*np.sin(2*np.pi*f*r*t)*np.exp(-t/(dec/(1+.18*r)))
    return x*np.minimum(t/.0015,1)*np.clip((d-t)/.03,0,1)

def click(f=700, d=.07):
    return .65*plate(d,f,.014)+.35*noise(d,700,4500)*ad(d,.001,.009)

def hiss(d, a=.025, fall=True):
    u=U(d)
    n=sweep_noise(d,[4200,3100,1800,1000] if fall else [900,1600,2800,4500],.7)
    if fall:
        e=np.minimum(T(d)/a,1)*np.exp(-2.3*u)
    else:
        e=.12+.88*u**1.6
    return n*e*np.clip((1-u)/.08,0,1)

def crackle(d, rate=35, lo=700, hi=5500):
    x=Z(d)
    count=max(1,int(rate*d))
    for _ in range(count):
        at=rng.uniform(0,max(.001,d-.025))
        cd=rng.uniform(.008,.025)
        put(x,noise(cd,lo,hi)*ad(cd,.001,cd/4),at,rng.uniform(.2,1))
    return x

def fire(d, mod=11):
    t=T(d)
    flutter=.72+.16*np.sin(2*np.pi*mod*t+.4)+.12*np.sin(2*np.pi*(mod*1.71)*t+1.1)
    return (noise(d,90,700)*.65+noise(d,700,2600)*.22)*flutter + .10*crackle(d,45)

def whoosh(d, centers, peak=.18):
    u=U(d)
    e=swell(d,peak)
    # Air fades like a deflating release after the peak.
    return sweep_noise(d,centers,.65)*e

def punch(d, f=52, body=175, plates=510, dec=.13, heavy=1.0):
    x=Z(d)
    put(x,sub(d,f,dec),0,1.15)
    t=T(d)
    # Broad, blunt body: heavy gauntlet meeting armor.
    bf=body*(1+.65*np.exp(-t/.018))
    put(x,np.sin(2*np.pi*np.cumsum(bf)/SR)*ad(d,.001,.045*heavy),0,.85)
    put(x,noise(d,180,1100)*ad(d,.001,.038*heavy),0,.62)
    put(x,noise(d,900,3800)*ad(d,.0008,.012),0,.38)
    put(x,plate(min(d,.22),plates,.035*heavy),0,.38)
    # Piston bottoms out just after the fist connects.
    put(x,click(plates*1.32,.06),.028,.24)
    put(x,hiss(min(.18,d-.04),.008),0.04,.12)
    return np.tanh(1.35*x)


S="OnEnemyAttackStarted(enemyId, attackId, telegraphColor)"
A="OnEnemyAttackActive(enemyId, attackId)"
P="(proposed)"

def servo(d, f0, f1, rough=7):
    """Hydraulic piston motor: a gritty tone that slides in pitch."""
    t=T(d)
    f=f0*(f1/f0)**(t/d)
    ph=2*np.pi*np.cumsum(f)/SR
    x=np.sin(ph)+.45*np.sin(2*ph)+.2*np.sin(3*ph)
    x*= .8+.2*np.sin(2*np.pi*rough*t)
    return x

# ---------- super armor on ----------
d=.45; x=Z(d)
put(x,.6*plate(.14,300,.03),0)
put(x,.5*plate(.14,380,.03),.055)
put(x,.25*hiss(.25,.01),.02)
t=T(d)
put(x,.35*np.sin(2*np.pi*midi(40)*t)*np.minimum(t/.03,1)*np.exp(-t/.18),.02)
add("super_armor_on_01",x,-13,
    "Super armor on: two heavy gauntlet plates lock and a low furnace hum settles, shorter and heavier than the 1.00 s armor_engage shimmer. Cosmetic, kept under the telegraph.",
    f"OnEnemyAttackStarted(enemyId, attackId, telegraphColor), first frame of an armored move: Piston uppercut, Ground slam, Grab and toss, Charging shoulder ram, every Overdrive flurry hit, and a stop-time hold {P}; alongside the primary telegraph")

# ---------- piston sounds ----------
d=.32; x=Z(d)
put(x,.35*click(600,.05),0)
put(x,.5*servo(.24,180,420),.02)
put(x,.35*noise(.24,900,3500)*swell(.24,.7),.02)
put(x,.7*plate(.12,420,.025),.25)
put(x,.3*noise(.03,300,2500)*ad(.03,.0015,.008),.25)
add("piston_extend_01",x,-10,
    "Piston extend: the gauntlet piston motor drives out and bottoms with a hard mechanical stop.",
    f"{A}, Piston jab and Piston uppercut, layered under the set 8 swing {P}")

d=.36; x=Z(d)
put(x,.5*plate(.1,520,.02),0)
put(x,.45*servo(.28,380,150),.02)
put(x,.4*hiss(.3,.02),.03)
put(x,.3*click(450,.05),.30)
add("piston_retract_01",x,-13,
    "Piston retract: the piston draws back with a falling motor tone and a short pressure release, ending in a soft latch.",
    f"Recovery start of Piston jab, hook and Piston uppercut {P}; cosmetic, no event defined")

d=.70; x=Z(d)
put(x,.3*click(650,.05),0)
put(x,.45*servo(.62,160,300,5),.02)
# strained, trembling motor while the fist is held cocked
tt=T(.62)
trem=.75+.25*np.sin(2*np.pi*11*tt)
put(x,.3*noise(.62,500,2200)*trem*np.minimum(tt/.1,1),.02)
put(x,.25*hiss(.6,.05,False),.05)
add("piston_strain_01",x,-14,
    "Delayed-swing piston strain: a stretched, trembling hydraulic motor while Rhea holds the fist cocked and hitches. Cosmetic.",
    f"{S}, Delayed swing variant (Rhea spec 13.1: the hydraulic hiss stretches out), Piston jab, hook, Piston uppercut and Overdrive flurry 1 and 4 {P}; alongside the set 8 hydraulic hiss")

# ---------- jazzy hit accents ----------
# One-shots placed on each hit's own active frame, so the swung or irregular
# spacing comes from the jazz timing variants, never from a fixed grid.
for i,(f,g) in enumerate([(midi(76),1.0),(midi(79),.9)]):
    d=.38; x=Z(d)
    put(x,.8*anvil(d,f,.09),0)
    put(x,.5*click(f*1.4,.04),0)
    put(x,.25*noise(.05,2500,8000)*ad(.05,.0005,.01),0)
    add(f"jazz_accent_{i+1:02d}",x,-11,
        f"Jazzy hit accent {i+1}: a short, bright anvil clank with a loose ring, like a ride-cymbal bell hit. Play it on each hit of a multi-hit string; the swung spacing comes from the timing variant.",
        f"{A}, each hit of Piston jab to hook and Overdrive flurry 1-4, layered quietly under the set 8 swing {P}")

d=.30; x=Z(d)
put(x,.7*anvil(d,midi(71),.05),0)
put(x,.4*plate(.08,700,.015),0)
add("jazz_accent_short_01",x,-13,
    "Short swung accent: a damped, muted anvil tap for the short (early) hit of a swung pair, so short and long hits sound different.",
    f"{A}, a hit whose rolled variant is the short swung swing {P}; optional alternative to jazz_accent_01-02")

# ---------- phase core vent v2 ----------
d=1.98; t=T(d); u=U(d)
x=Z(d)
put(x,.55*plate(.25,350,.06),0)
put(x,.40*plate(.20,520,.045),.10)
put(x,.45*hiss(.85,.025),.12)
x+=.30*fire(d)*(.25+.35*u+.40*np.sin(np.pi*np.minimum(u*1.2,1)))
f=np.interp(t,[0,.6,1.3,1.98],[midi(52),midi(55),midi(59),midi(64)])
ph=2*np.pi*np.cumsum(f)/SR
x+=.13*(np.sin(ph)+.4*np.sin(2*ph)+.18*np.sin(3*ph))*np.minimum(t/.2,1)*(.4+.6*u)
# Loose, swung accents instead of the straight 160 BPM grid (beats at
# 0.105, 0.48, 0.855, 1.23, 1.605 s). Long-short swing pairs with uneven gaps,
# and the last pair rushes slightly, so nothing lines up with a beat.
accents=[(.14,440,.20),(.40,360,.14),(.78,440,.22),(1.00,360,.13),(1.31,470,.24),(1.62,380,.16),(1.80,500,.26)]
for at,pf,g in accents:
    put(x,g*plate(.16,pf,.035),at)
    put(x,.35*g*anvil(.22,pf*2.2,.05),at)
put(x,.30*np.sin(osc(.40,300,700))*swell(.40,.8),1.58)
add("phase_core_vent_02",room(x,.10,.3,2200),-8,
    "Phase transition v2: same core unlatch, opening and long furnace blast as set 8, then a build of loose, swung long-short anvil accents with uneven gaps instead of the straight 160 BPM grid. Supersedes set 8 sfx_boss_brawler_phase_core_vent_01.",
    "OnPhaseTransitionStarted(upcoming phase), non-final deathblow only; in addition to the reused phase_transition_stinger")

README = """# Rhea gap placeholder SFX: set 18, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Source: docs/design/boss-sector2-rhea.md on claude-mode at 94900597 (GDD v0.5.9 jazz timing, section 13) and set 8. Events marked (proposed) are suggestions.

Rhea's fight should feel loose and jazzy, with attacks that are not locked to a beat. The new accents are one-shots placed on each hit's own active frame, so their spacing follows the rolled swing variant (straight, swung, delayed or rushed) instead of a grid.

| File | Duration | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- |
{ROWS}

## Superseded file

- sfx_boss_brawler_phase_core_vent_02.wav supersedes set 8 sfx_boss_brawler_phase_core_vent_01.wav. Same length (1.98 s), same event, same opening; only the accents change. Keep the set 8 file only as a fallback.

## Reused sounds

- Armor-absorbed hit: set 5 enemy_armored_hit_01-02 already covers OnPlayerAttackResolved with result Armored (a short, hard knock on an armor plate with a muted ring). No new absorbed-hit ping was made.
- Set 8 armor_engage_01 stays for the separate 1.0 s armor after a break timeout or phase transition (OnBossRecovered, OnPhaseChanged). It is not the move super armor, so super_armor_on_01 is new.
- Piston launches and hits: set 8 jab, hook, uppercut and flurry swings and hits, hydraulic hiss and flurry hiss.
- Telegraphs, parries, hits, break, deathblow, intro and defeat: as listed in the set 8 README.

## Playback notes

- Keep super_armor_on and piston_strain under the telegraph.
- Do not quantize the accents or the phase vent v2 to music.
- Stop-time hold and release have no dedicated sound in this set; the spec's release tick is a visual flash.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

def finish(s):
 x=s["x"].copy()
 x-=np.mean(x) if not s["loop"] else 0
 if s["loop"]:
   return x/np.max(np.abs(x))*10**(s["peak"]/20)
 if s["kind"]=="high":
   # Zero-phase spectral high-pass. Hard cut leaves no energy below 250 Hz.
   n=len(x)
   pad=N(.05)
   xp=np.pad(x,(pad,pad))
   X=np.fft.rfft(xp)
   f=np.fft.rfftfreq(len(xp),1/SR)
   g=np.ones_like(f)
   g[f<=280]=0
   m=(f>280)&(f<380)
   g[m]=np.sin(.5*np.pi*(f[m]-280)/100)**2
   x=np.fft.irfft(X*g,n=len(xp))[pad:pad+n]
 else:
   x=filt(x,"highpass",28,2)
 fi=min(N(.002 if s["kind"]=="hit" else .004),len(x)//8)
 fo=min(N(.04),len(x)//5)
 x[:fi]*=np.sin(np.linspace(0,np.pi/2,fi))**2
 x[-fo:]*=np.cos(np.linspace(0,np.pi/2,fo))**2
 x[0]=x[-1]=0
 return x/np.max(np.abs(x))*10**(s["peak"]/20)
def main():
    outdir=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(outdir,exist_ok=True)
    script=os.path.basename(__file__)
    rows=[]
    for s in sounds:
        y=finish(s)
        fn=s["name"]+".wav"
        sf.write(os.path.join(outdir,fn),y,SR,subtype="PCM_24")
        rows.append(f"| {fn} | {len(y)/SR:.3f} s | {s['desc']} | {s['event']} | {'yes' if s['loop'] else 'no'} | procedural, generated by {script}, original work |")
    text=README.replace("{COUNT}",str(len(sounds))).replace("{ROWS}",chr(10).join(rows)).replace("{SCRIPT}",script)
    with open(os.path.join(outdir,"README.md"),"w") as fh:
        fh.write(text)

if __name__=="__main__":
    main()
