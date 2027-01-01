#!/usr/bin/env python3
"""Set 19: original procedural SFX, Astra astrolabe disc gaps.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set19.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 29000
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
    n=len(x); f=np.fft.rfftfreq(n,1/SR)
    h=1/np.sqrt(1+(fc/np.maximum(f,1e-9))**(2*order))
    return np.fft.irfft(np.fft.rfft(x)*h, n=n)

def bell(d, f, dec, partials=((1,1),(2.76,.35),(5.4,.12),(8.93,.05))):
    t=T(d); x=np.zeros(N(d))
    for r,a in partials:
        x += a*np.sin(2*np.pi*f*r*t)*np.exp(-t/(dec/(1+.5*(r-1))))
    return x*np.minimum(t/.002,1)

def ptone(d, f, cycles_mod=0, depth=0.0):
    """Periodic sine at the nearest loop-periodic frequency."""
    t=T(d)
    x=np.sin(2*np.pi*q(f,d)*t)
    if cycles_mod:
        x *= 1-depth + depth*.5*(1+np.sin(2*np.pi*cycles_mod*t/d))
    return x

# Crystalline disc hum loop, 2.000 s, exactly periodic.
d=2.0
x = ptone(d, 587.33, 1, .25) + .5*ptone(d, 880.0, 2, .3) + .3*ptone(d, 1174.66, 3, .35)
x += .18*ptone(d, 1760.0, 1, .5) + .08*ptone(d, 2349.3, 5, .6)
x += .10*pnoise(d, 3000, 9000)*(.7+.3*np.sin(2*np.pi*2*T(d)/d))
add("astra_disc_hum_loop", chp(x, 250, 4), -22,
    "Astrolabe disc hum loop: a soft, crystalline shimmer on D5 with slow beating partials. Quiet cosmetic layer that never replaces a primary cue.",
    f"Astra idle and combat while the disc is active {P}; start on OnBossCombatStarted, stop on OnBossShutdown, OnEncounterReset or player death {P}", loop=True)

# Soft orbital whir loop, 1.500 s, exactly periodic.
d=1.5
t=T(d)
x = pnoise(d, 700, 3500)*(.55+.45*np.sin(2*np.pi*2*t/d)**2)
x += .35*ptone(d, 330, 2, .6) + .15*ptone(d, 660, 4, .5)
x += .12*pnoise(d, 3500, 8000)*(.5+.5*np.sin(2*np.pi*4*t/d + 1.0))
add("astra_disc_orbit_whir_loop", chp(x, 300, 4), -24,
    "Astrolabe orbital whir loop: a soft airy whir with a gentle rotation pulse, as the disc circles Astra. Quiet cosmetic layer.",
    f"Astra idle and combat, alongside astra_disc_hum_loop {P}; same start and stop", loop=True)

# Intro: disc rises and spins, 0-3.20 s of the first intro.
d=3.20
t=T(d); u=U(d)
x = np.zeros(N(d))
rise = np.minimum(t/2.6, 1)**1.5
f = 220*(900/220)**rise
ph = 2*np.pi*np.cumsum(f)/SR
spin = .5+.5*np.sin(2*np.pi*np.cumsum(1.5+6*rise)/SR)
x += (.25*np.sin(ph)+.12*np.sin(2*ph))*rise*(.6+.4*spin)
x += .5*sweep_noise(d, [500, 900, 1600, 2600, 3200])*rise*(.5+.5*spin)
for k, at in enumerate([.35, .95, 1.55, 2.05, 2.45, 2.75, 2.95]):
    put(x, bell(.5, 1174.66*(1+.0*k), .18), at, .18+.05*k)
put(x, bell(.6, 1760, .25), 3.0, .35)
add("astra_disc_intro_spin_01", filt(x, "highpass", 180, 3), -14,
    "Intro disc spin: the astrolabe rises and spins up over the first 3.20 s of the intro, with soft bell ticks that speed up and a clear bell as it reaches full spin at the nameplate.",
    f"OnBossIntroStarted(girl id, isRetry), isRetry false, Astra intro 0-3.20 s {P}; cosmetic under the intro music")

# Defeat: disc dims and settles beside her.
d=1.80
t=T(d)
x = np.zeros(N(d))
f = 880*(330/880)**np.minimum(t/1.3, 1)
ph = 2*np.pi*np.cumsum(f)/SR
x += (np.sin(ph)+.35*np.sin(2.76*ph))*np.exp(-t/.7)*np.minimum(t/.02,1)*.6
x += .35*sweep_noise(d, [3000, 2000, 1200, 700])*np.exp(-t/.6)
put(x, bell(.5, 1318.5, .12), .05, .25)
put(x, metal(.25, 900, .05, .6), 1.35, .35)
put(x, noise(.04, 1500, 5000)*ad(.04,.001,.01), 1.35, .2)
add("astra_disc_settle_01", filt(x, "highpass", 150, 3), -13,
    "Defeat disc settle: the astrolabe's hum falls and dims, then the disc settles beside her with a soft crystalline tap at about 1.35 s.",
    f"OnBossShutdown(girl id), Astra defeat staging {P}; quiet layer under boss_shutdown_01")

README = """# Astra astrolabe disc placeholder SFX: set 19, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Source: docs/design/boss-sector3-astra.md on claude-mode at 94900597, whose cosmetic audio lists clear bell-like chimes, soft orbital whir and crystalline disc hum. Events marked (proposed) are suggestions; the spec defines no disc events.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Titan growth: set 7 titan_growth_01 (P1 to P2), titan_growth_02 (P2 to P3), titan_growth_settle_01 and titan_core_absorb_01 already cover growth. Nothing new was made.
- Energy lance: set 7 astra_lance_tell_01 (0.90 s rising charge under the white telegraph) and astra_lance_launch_01 already cover the lance. Nothing new was made.
- Other Astra and Titan attacks, rings and spectacle: set 7.

## Playback notes

- Both loops are exactly periodic; loop the whole file. Keep them quieter than telegraphs and attacks.
- The intro spin is timed to the 3.20 s nameplate on the first intro only.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
