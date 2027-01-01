#!/usr/bin/env python3
"""Set 15: original procedural SFX for Mireille, slot 1 substitute boss:
rapier thrust, pirouette cut, leaping lunge, and separate echo layers fired 0.40 s later.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set15.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 25000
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

def phasy(x, rate, depth=.7, stages=4):
    """Sweeping all-pass phaser for the echo layers."""
    y = x.copy()
    t = np.arange(len(x))/SR
    # block-wise time-varying first-order all-pass, repeated for several stages
    blk = 64
    for s in range(stages):
        out = np.zeros_like(y)
        x1 = 0.0; y1 = 0.0
        for i in range(0, len(y), blk):
            fc = 900 * 2 ** (1.6*np.sin(2*np.pi*rate*t[i] + s*.5))
            tn = np.tan(np.pi*fc/SR)
            a = (tn-1)/(tn+1)
            for j in range(i, min(i+blk, len(y))):
                v = y[j]
                o = a*v + x1 - a*y1
                x1 = v; y1 = o
                out[j] = o
        y = out
    return (1-depth/2)*x + (depth/2)*y

def delay_tail(x, dt, fb, taps=4):
    y = x.copy()
    d = N(dt)
    for k in range(1, taps+1):
        if k*d < len(x):
            y[k*d:] += (fb**k) * x[:len(x)-k*d]
    return y

# Rapier thrust: thin fast blade swish with a light metallic zip.
for i, c in enumerate([[1800, 3800, 6000, 3200], [2000, 4200, 6500, 3600]]):
    d = .26
    x = whoosh(d, c, .3, .45)
    t = T(d)
    x += .25*glide(d, [3200+200*i, 5200, 2800], (1, .15))*swell(d, .3)
    add(f"mireille_rapier_thrust_{i+1:02d}", filt(x, "highpass", 250, 4), -9,
        f"Rapier thrust {i+1}: a thin, fast blade swish with a light metallic zip. Nothing below 250 Hz.",
        "OnEnemyAttackActive(bossId, attackId), Mireille M1a, M1b, M1c, M2b thrusts and the M5c riposte; white tells on OnEnemyAttackStarted reuse set 3 telegraph_white or set 13 sfx_telegraph_white_thrust_01")

# Pirouette cut: wider arcing swish with a soft shoe pivot.
for i, c in enumerate([[900, 2200, 4200, 2000], [1000, 2500, 4600, 2200]]):
    d = .36
    x = whoosh(d, c, .5, .55)
    x += .18*glide(d, [1400, 2600+150*i, 1500], (1, .2))*swell(d, .5)
    add(f"mireille_pirouette_cut_{i+1:02d}", filt(x, "highpass", 250, 4), -9,
        f"Pirouette cut {i+1}: a wider, arcing rapier swish as she turns through the cut. Nothing below 250 Hz.",
        "OnEnemyAttackActive(bossId, attackId), Mireille M2a Petal Turn 1 and M2c reverse pirouette; white tells reuse set 3 telegraph_white or set 13 sfx_telegraph_white_spin_01")

# Leaping lunge M3: longer rushing thrust through the air.
d = .48
x = whoosh(d, [600, 1500, 3200, 5000, 2600], .55, .55)
x += .2*glide(d, [900, 2200, 3000, 1600], (1, .25))*swell(d, .55)
add("mireille_lunge_01", filt(x, "highpass", 250, 4), -7,
    "Rising Curtain leaping lunge: a longer rushing thrust through the air over the 0.30 s active travel. Nothing below 250 Hz. The landing can reuse set 2 land_light.",
    "OnEnemyAttackActive(bossId, attackId), Mireille M3 Rising Curtain (red, no echo); the red tell on OnEnemyAttackStarted reuses set 3 telegraph_red")

# Echo layers: lighter, phasey, delayed copies fired separately at +0.40 s.
def echo_version(src, d, rate, dt, fb, bright):
    x = np.zeros(N(d))
    put(x, src, 0, 1)
    x = phasy(x, rate)
    x = delay_tail(x, dt, fb)
    shimmer = glide(d, [bright, bright*1.5, bright*1.2], (1, .3, .1))*swell(d, .25)*.25
    x += shimmer * (.6 + .4*np.sin(2*np.pi*11*T(d)))
    return filt(x, "highpass", 300, 4)

src = whoosh(.24, [1800, 3800, 6000, 3200], .3, .45) + .25*glide(.24, [3200, 5200, 2800], (1, .15))*swell(.24, .3)
add("mireille_echo_thrust_01", echo_version(src, .55, 7, .055, .45, 2600), -13,
    "Echo thrust: a lighter, phasey, delayed version of the rapier thrust with a short shimmer tail. Fired as its own sound 0.40 s after the original thrust; not baked into it.",
    f"OnMireilleEcho(bossId, sourceAttackId, echoAttackId, Active) {P}, 24f (0.40 s) after the first active frame of an M1 or M2b thrust; the echo's white warning on creation reuses set 13 sfx_telegraph_white_echo_01")

src = whoosh(.32, [900, 2200, 4200, 2000], .5, .55) + .18*glide(.32, [1400, 2600, 1500], (1, .2))*swell(.32, .5)
add("mireille_echo_pirouette_01", echo_version(src, .65, 5, .07, .45, 2200), -13,
    "Echo pirouette cut: a lighter, phasey, delayed version of the arcing pirouette swish with a shimmer tail. Fired separately 0.40 s after the original cut.",
    f"OnMireilleEcho(bossId, sourceAttackId, echoAttackId, Active) {P}, 24f (0.40 s) after the first active frame of M2a or M2c; the echo's white warning on creation reuses set 13 sfx_telegraph_white_echo_01")

README = """# Mireille placeholder SFX: set 15, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Source: docs/design/boss-slot1-mireille.md and docs/GDD.md v0.6.5 at claude-mode commit 9674c12. Events marked (proposed) are the spec's own proposed events.

The echo layers are separate files. The game fires them on OnMireilleEcho with state Active, exactly 0.40 s (24f) after the original hit's first active frame. The original thrust and cut clips contain no echo.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Telegraphs: set 3 telegraph_white_01-02 and telegraph_red_01-02; set 13 sfx_telegraph_white_thrust_01, sfx_telegraph_white_spin_01, sfx_telegraph_white_echo_01 for echoes, and sfx_telegraph_red_leap_01 or sfx_telegraph_red_volley_01 for red moves.
- Parries and defense: set 3 perfect_parry_01-04, set 1 parry_clang_01-04, set 4 player_guard_01-03. A parried echo can add a short crystalline layer; none was made in this set.
- Hits on the player: set 3 player_damage_01-03. Player hits on Mireille: set 1 katana_hit_01-04 or set 13 layered katana hits.
- Break, stagger, deathblow, intro and defeat: set 2 posture_break and deathblow_finisher; set 3 boss_stagger_01, deathblow_prompt_01, nameplate_slam_01 and boss_shutdown_01. Mireille shares the 180 BPM Duelist timing, so set 3 phase_transition_stinger_01 fits.
- Lunge landing: set 2 land_light_01-02.

## Playback notes

- Echoes are created on the original hit's first active frame and become active 0.40 s later. Play the echo warning shimmer on Created and the echo layer on Active.
- Stop pending echo sounds on Cancelled: stagger, break, deathblow, phase transition, player death, retry or reset.
- Not made in this set: shoe tap, en garde chime, riposte ring, echo shatter and volley release, which the spec names but this request did not include.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
