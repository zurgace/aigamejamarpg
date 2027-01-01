#!/usr/bin/env python3
"""Set 10: original procedural SFX for hero traversal unlocked by boss slot 2:
wall-run step one-shots, cliff-dive whoosh and self-catch (plus its landing).
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set10.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 20000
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

# Wall-run steps: boot slap on the wall plus a short scrape. One-shots to layer over wall_run_loop.
for i in range(4):
    d = .16 + .01*i
    x = np.zeros(N(d))
    put(x, noise(.05, 500, 3000+400*i)*ad(.05,.001,.012), 0, .7)
    put(x, metal(.10, 260+25*i, .025, .6), 0, .35)
    put(x, tone(.09, 50+i, .002, .025, (1,.2)), 0, .45)
    sc = .07
    put(x, noise(sc, 1800, 6500)*swell(sc,.3), .025, .25+.05*(i%2))
    add(f"wall_run_step_{i+1:02d}", filt(x, "highpass", 90, 2), -9,
        f"Wall-run step {i+1}: short boot contact on the wall with a light scrape, for layering over the set 2 wall_run_loop.",
        f"Anim_WallRunStep {P}, foot contact animation event during WallRun; alternate the four variants")

# Cliff dive whoosh: falling rush that builds, about 0.9 s.
d = .90
t = T(d); u = t/d
x = sweep_noise(d, [500, 900, 1600, 2600, 3400]) * (.25 + .75*u**.7)
x *= 1 + .12*np.sin(2*np.pi*9*t)
x += .15*glide(d, [700, 1100, 1700], (1,.2)) * u
SHORT_FADE.add("cliff_dive_whoosh_01")
add("cliff_dive_whoosh_01", filt(x, "highpass", 250, 4), -9,
    "Cliff dive whoosh: a falling air rush that builds as the hero dives at 10 m/s. Nothing below 250 Hz. Fade it out on self-catch or landing.",
    f"OnCliffDiveStarted {P} (controller enters the cliff dive after the 0.10 s tuck); stop on self-catch, landing or respawn")

# Self-catch: thruster catch, upward whoosh and a short hover flutter.
d = .55
x = np.zeros(N(d))
put(x, noise(.08, 800, 5000)*ad(.08,.002,.025), 0, .6)
put(x, whoosh(.45, [900, 1800, 3000, 3800], .25), .01, .8)
put(x, glide(.40, [600, 950, 1200], (1,.3))*swell(.40,.3), .02, .3)
fl = .5+.5*np.sin(2*np.pi*30*T(.3))
put(x, noise(.3, 1500, 5000)*fl*ad(.3,.02,.12), .12, .2)
add("self_catch_01", filt(x, "highpass", 250, 4), -8,
    "Self-catch: the thruster pack catches the hero with a short burst and an upward whoosh, then a brief flutter as downward speed stops.",
    f"OnSelfCatch {P}, Jump pressed during a cliff dive or qualifying fall; once per airtime")

# Self-catch landing: controlled, lighter than land_heavy.
d = .40
x = np.zeros(N(d))
put(x, tone(.25, 43, .003, .07, (1,.15)), 0, .6)
put(x, noise(.08, 400, 2500)*ad(.08,.001,.02), 0, .5)
put(x, metal(.2, 380, .05, .5), 0, .25)
put(x, noise(.12, 1500, 5000)*ad(.12,.002,.03), .01, .15)
add("self_catch_landing_01", clear_mud(x, -4), -6,
    "Self-catch landing: a controlled, medium boot landing with a modest low thump, lighter than land_heavy, since a self-catch prevents fall damage.",
    "Landing after a self-catch: become grounded from the post-catch descent (at most 6 m/s); play instead of land_light or land_heavy (assumption: trigger)")

README = """# Hero traversal placeholder SFX: set 10, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: player-controller-tuning.md, sector2-greybox-spec.md and GDD v0.6.5 in docs/design/. Wall run, wall jump, cliff dive and self-catch unlock from boss slot 2. Events marked (proposed) are not in the specs or code yet.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Wall jump: set 3 wall_jump_01-02. No spec asks for distinct wall-jump variants, so none were added.
- Wall run: set 2 wall_run_loop continues as the sustained layer; the new steps are one-shots on top of it.
- Ordinary landings: set 2 land_light_01-02 and land_heavy_01-02. A missed self-catch on a marked hard floor can use land_heavy.
- Jump and air dash: set 3 jump_01-02 and set 2 dash_air_01-02.

## Playback notes

- Wall-run steps: play at the foot contacts of the wall-run animation, quieter than ground footsteps, and keep them under the loop.
- Cliff-dive whoosh can be looped by crossfading if a dive lasts longer than 0.9 s, or retriggered; it is a one-shot with a short fade at the end.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
