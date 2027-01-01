#!/usr/bin/env python3
"""Set 20: Rhea stop-time hold and release, Mireille echo shimmer, Noa hammer click.
Original procedural audio. No third-party samples, no voices, no music.
Usage: python make_sfx_2027-01-01_set20.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 30000
P = "(proposed)"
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

def chp(x, fc, order=4):
    f=np.fft.rfftfreq(len(x),1/SR)
    h=1/np.sqrt(1+(fc/np.maximum(f,1e-9))**(2*order))
    h[0]=0
    return np.fft.irfft(np.fft.rfft(x)*h,n=len(x))

def bell(d,f,dec=.08,partials=((1,1),(2.0,.22),(2.76,.18),(4.1,.05))):
    t=T(d); x=np.zeros(N(d))
    for r,a in partials:
        x+=a*np.sin(2*np.pi*f*r*t)*np.exp(-t/(dec/(1+.35*(r-1))))
    a=np.sin(.5*np.pi*np.minimum(t/.004,1))**2
    return x*a*np.clip((d-t)/min(.015,d/4),0,1)

# Held furnace pressure: steady, muffled, with no rhythmic ticks or rising pitch.
d=1.0; t=T(d)
def pt(f, phase=0):
    return np.sin(2*np.pi*q(f,d)*t+phase)
x=.55*pt(164)+.38*pt(247,.7)+.30*pt(329,1.3)+.16*pt(493,2.1)+.10*pt(658,.4)
x*=.94+.06*pt(1,.5)
x+=.12*pnoise(d,180,1100,-.3)
# A faint high partial gives the frozen hold a glassy edge without sounding like a telegraph.
x+=.045*pt(1318,1.1)
add("sfx_boss_brawler_stop_time_hold_loop",chp(x,120),-18,
    "Stop-time hold: a steady, muffled furnace drone with a faint glassy edge. No ticks and no rise, so it fits any random hold of 0.40-0.90 s.",
    f"OnBossStopTimeStart(bossId, attackId, holdSeconds, telegraphColor) {P}, Rhea Piston uppercut or Overdrive flurry 4; fade in over 20 ms. OnBossStopTimeRelease {P} fades it out over 15 ms, whether cancelled or not. Audio ID and hold audio: {P}",loop=True)

# Distinct bright release tick, 0.30 s before impact.
d=.16
x=np.zeros(N(d))
put(x,noise(.03,2500,9000)*ad(.03,.002,.006),0,.32)
put(x,bell(d,2349.32,.045),0,.85)
put(x,bell(d,3520,.028,((1,1),(1.5,.2))),.003,.35)
add("sfx_boss_brawler_stop_time_release_01",filt(x,"highpass",600,3),-7,
    "Stop-time release: one sharp, bright, dry tick. Distinct from the steady hold and shorter than the 0.30 s to impact.",
    f"OnBossStopTimeRelease(bossId, attackId, cancelled, secondsToImpact) {P}, only when cancelled is false; 0.30 s before impact. Replaces OnTelegraphFlash audio for this hit. Audio ID: {P}")

# Bright white echo shimmer, shorter than set 17's 0.40 s red volley release.
d=.28
x=np.zeros(N(d))
for k,(at,f,g) in enumerate([(0,1568,.55),(.035,1976,.62),(.070,2349,.70),(.105,3136,.40)]):
    put(x,bell(d-at,f,.065),at,g)
x+=.16*noise(d,4500,11000)*swell(d,.35)
add("mireille_echo_shimmer_01",filt(x,"highpass",1000,3),-10,
    "White echo shimmer: four quick, bright rising crystal tones with a light airy sparkle. Brighter and shorter than the red volley release.",
    f"OnMireilleEcho(bossId, sourceAttackId, echoAttackId, Created) {P}, white echoes of Mireille M1 and M2. Replaces the full primary white chime for the echo; keep the shared flash tick 0.20 s before impact")

# Small double mechanical cock: metallic hammer draw, then a firmer latch.
d=.14
x=np.zeros(N(d))
put(x,metal(.05,1450,.012,.9),0,.35)
put(x,noise(.025,1200,5000)*ad(.025,.002,.005),0,.20)
put(x,metal(.07,980,.016,.8),.052,.55)
put(x,noise(.03,800,4200)*ad(.03,.002,.007),.052,.32)
add("noa_hammer_click_01",filt(x,"highpass",400,3),-18,
    "Noa hammer click: a quiet dry double click, the revolver hammer drawing back and latching into place. Cosmetic.",
    "OnEnemyAttackStarted(enemyId, attackId, telegraphColor), Noa shots, including the fan-the-hammer spray; once per shot startup, below the primary warning. Not for the lasso")

SHORT_FADE.update({"sfx_boss_brawler_stop_time_release_01","noa_hammer_click_01"})
README="""# Stop-time, echo shimmer and hammer click SFX: set 20, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: docs/GDD.md v0.6.7 and docs/design/boss-sector2-rhea.md, boss-slot1-mireille.md and boss-slot2-noa.md on claude-mode at 9e8d0c9. Events marked (proposed) are the specs' proposed events unless the row says otherwise.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Playback notes

- The stop-time hold loop is exactly periodic; loop the whole file. The hold lasts a random 0.40-0.90 s. Only the music drops during the hold; do not duck telegraphs. The existing set 13 note about not looping Rhea's startup telegraph still applies to that telegraph; this is a separate hold layer.
- On a cancelled release, stop the hold loop and do not play the release tick. Also stop the loop on encounter reset.
- On a normal release, do not also play a separate OnTelegraphFlash sound.
- The echo shimmer replaces set 13 sfx_telegraph_white_echo_01 as Mireille's echo creation warning. Do not play both. Fade out the shimmer if the echo is cancelled.
- The hammer click stays below the primary warning volume.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__=="__main__":
    out=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out,README)
