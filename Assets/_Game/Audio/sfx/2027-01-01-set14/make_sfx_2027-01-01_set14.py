#!/usr/bin/env python3
"""Set 14: original procedural SFX, Vela extras: prism chime, misfire sputter, wrench clank,
gravity slam, and a short drone buzz loop (Target tier).
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set14.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 24000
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

# Prism chime: glassy rising three-note chime for beam warnings, layered quietly under the white telegraph.
for i, notes in enumerate([(1568, 2093, 2637), (1760, 2349, 2794)]):
    d = .70
    x = np.zeros(N(d))
    for k, f in enumerate(notes):
        put(x, bell(d-.12*k, f, .22+.04*k), .12*k, .8-.15*k)
    x += .08*noise(d, 4000, 11000)*swell(d, .3)
    add(f"vela_prism_chime_{i+1:02d}", filt(x, "highpass", 400, 3), -12,
        f"Prism chime {i+1}: a glassy rising three-note chime as Vela's lantern opens for a beam. Layer quietly under the white telegraph.",
        "OnEnemyAttackStarted(bossId, attackId, telegraphColor) with white, Vela V1, V2a, V2b and V3 beams; quieter layer under set 3 telegraph_white or set 13 sfx_telegraph_white_prism_01")

# Misfire sputter: quiet coughing electrical sputter at 11.0 s.
d = .80
x = np.zeros(N(d))
at = 0.0
k = 0
while at < .7:
    gd = float(rng.uniform(.025, .06))
    burst = noise(gd, 700, 5000)*ad(gd, .002, gd/3)
    burst *= 1 + .5*np.sign(np.sin(2*np.pi*float(rng.uniform(60, 140))*T(gd)))
    put(x, burst, at, float(rng.uniform(.4, 1.0)))
    if k % 2 == 0:
        put(x, bell(.12, float(rng.uniform(900, 1500)), .03), at, .2)
    at += float(rng.uniform(.05, .11))
    k += 1
put(x, noise(.15, 500, 2500)*ad(.15, .01, .05), .62, .3)
add("vela_misfire_sputter_01", filt(x, "highpass", 250, 3), -15,
    "Misfire sputter: a quiet, irregular electrical cough from the device that will misfire, with lime and indigo sparks. Not an attack warning.",
    f"OnVelaMisfireWarning(bossId, deviceId) {P}, at 11.0 s, 1.0 s before the misfire starts")

# Wrench clank: repair finished.
d = .45
x = np.zeros(N(d))
put(x, metal(d, 1150, .09, 1.1), 0, .8)
put(x, metal(.3, 640, .07, .8), .002, .5)
put(x, noise(.02, 1500, 7000)*ad(.02, .0005, .005), 0, .5)
put(x, metal(.25, 1700, .04, 1.0), .07, .3)
put(x, tone(.2, 48, .003, .05, (1, .1)), 0, .25)
add("vela_wrench_clank_01", filt(x, "highpass", 120, 2), -8,
    "Wrench clank: a firm metal clank with a small second tap as Vela finishes the 2.0 s repair and the device comes back.",
    f"OnVelaMisfireEnded(bossId, deviceId, interrupted = false) {P}, only when the repair completes")

# Gravity slam: implosion then heavy downward slam, local hit.
d = 1.00
x = np.zeros(N(d))
inhale = sweep_noise(.10, [3000, 1800, 900]) * swell(.10, .8)
put(x, filt(inhale, "highpass", 250, 3), 0, .35)
put(x, impact(d-.10, 1.35, 520), .10, 1.0)
put(x, glide(.5, [420, 180, 90], (1, .3))*ad(.5, .005, .15), .10, .25)
add("vela_gravity_slam_01", clear_mud(x, -6), -3,
    "Gravity slam: a short inward suck, then a heavy downward slam inside the 4 m circle with sub around 45-60 Hz and a falling gravity tone. Local hit, no traveling wave.",
    f"OnVelaGravityChanged(bossId, Slam, ...) {P}, 1.80 s after the V4a red warning; V4b fires on OnEnemyAttackActive(bossId, attackId). Player contact plays only from OnParryResolved with Hit")

# Drone buzz loop, 1.000 s, periodic (Target tier only).
d = 1.0
t = T(d)
x = np.zeros(N(d))
for f0, a in [(180, 1.0), (360, .5), (540, .3), (720, .15), (900, .08)]:
    x += a*signal.sawtooth(2*np.pi*q(f0, d)*t, .5)
x *= .75 + .25*np.sin(2*np.pi*q(24, d)*t)
x += pnoise(d, 1500, 6000) * .15 * (.8 + .2*np.sin(2*np.pi*q(6, d)*t))
add("vela_drone_buzz_loop", chp(x, 150, 4), -16,
    "Drone buzz loop: a light hovering motor buzz for a Vela drone (Target tier, Phase 2-3). Quiet background layer.",
    f"OnVelaGadgetDeployed(bossId, gadgetId, type = Drone, position) {P}; stop on OnVelaGadgetRemoved {P} for any reason, and on reset", loop=True)

README = """# Vela extras placeholder SFX: set 14, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Source: docs/design/boss-slot3-vela.md and docs/GDD.md v0.6.5 at claude-mode commit 9674c12. Events marked (proposed) are the spec's own proposed events.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Set 12: vela_turret_deploy_clack_01, vela_turret_fire_01-02, vela_gadget_beep_ready_01, vela_gadget_beep_warning_01, vela_gravity_well_hum_loop. Stop the gravity hum when the slam plays.
- Telegraphs: set 3 telegraph_white_01-02 and telegraph_red_01-02; set 13 sfx_telegraph_white_prism_01 for beams and sfx_telegraph_red_gravity_01 for the gravity well.
- Parries, guard and damage: set 3 perfect_parry_01-04, set 1 parry_clang_01-04, set 4 player_guard_01-03, set 3 player_damage_01-03.
- Titan phases: set 7 Titan sounds. Gadgets: set 2 robot_enemy_hit and robot_enemy_destroy.

## Playback notes

- The prism chime is a quiet layer, not a replacement for the primary white warning.
- The drone buzz loop is exactly periodic; loop the whole file.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
