#!/usr/bin/env python3
"""Set 12: original procedural SFX for Vela, slot 3 substitute boss:
turret deploy and fire, gadget beeps, gravity-well hum loop.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set12.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 22000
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

def beep(f, d=.06, harm=(1,.25,.08)):
    t = T(d)
    x = sum(a*np.sin(2*np.pi*f*(k+1)*t) for k,a in enumerate(harm))
    e = np.minimum(t/.003,1) * np.minimum((d-t)/.008,1)
    return x*np.clip(e,0,1)

# Turret deploy: 0.60 s toss, landing clack and tripod legs unfolding.
d = .62
x = np.zeros(N(d))
put(x, whoosh(.30, [800, 1500, 2200], .4), 0, .5)
put(x, metal(.12, 900, .03), .30, .7)
put(x, noise(.04, 600, 4000)*ad(.04,.001,.01), .30, .5)
for k, at in enumerate([.38, .44, .49]):
    put(x, metal(.08, 1500+200*k, .015), at, .45)
put(x, beep(1320, .05), .53, .25)
add("vela_turret_deploy_clack_01", filt(x, "highpass", 140, 3), -8,
    "Turret deploy: the 0.60 s toss, a landing clack, three tripod legs snapping out and a small ready chirp.",
    f"OnVelaGadgetDeployed(bossId, gadgetId, type = Turret, position) {P}; drones can reuse it quietly or use their own buzz later")

# Turret fire.
for i, b in enumerate([1800, 2050]):
    d = .28
    x = np.zeros(N(d))
    put(x, noise(.03, 1200, 8000)*ad(.03,.0005,.008), 0, .6)
    put(x, glide(.18, [2600+200*i, 1200, 700], (1,.35,.1))*ad(.18,.001,.05), 0, .6)
    put(x, metal(.15, b, .03), 0, .3)
    put(x, whoosh(.2, [2500, 1600, 900], .1), .01, .4)
    add(f"vela_turret_fire_{i+1:02d}", filt(x, "highpass", 200, 3), -8,
        f"Turret fire {i+1}: a compact electronic bolt discharge with a short mechanical tick.",
        "OnEnemyAttackActive(gadgetId, attackId), T1 Turret bolt launch; the 0.80 s white warning on OnEnemyAttackStarted reuses set 3 telegraph_white")

# Gadget beeps.
d = .26
x = np.zeros(N(d))
put(x, beep(1568, .07), 0, 1)
put(x, beep(2093, .09), .10, 1)
add("vela_gadget_beep_ready_01", filt(x, "highpass", 300, 3), -14,
    "Gadget ready beep: two rising electronic tones, a harmless status chirp. Never a telegraph.",
    f"OnVelaGadgetReady(bossId, gadgetId) {P}, optional; for example when a deployed gadget becomes able to fire")

d = .36
x = np.zeros(N(d))
for k in range(3):
    put(x, beep(880, .06), .11*k, 1)
add("vela_gadget_beep_warning_01", filt(x, "highpass", 300, 3), -13,
    "Gadget warning beep: three quick low electronic beeps for a gadget about to expire or malfunction. Not white or red telegraph audio.",
    f"OnVelaMisfireWarning(bossId, deviceId) {P} at 11.0 s, as a beep layer beside the spec's vela_misfire_sputter; or shortly before a gadget's lifetime ends {P}")

# Gravity-well hum loop, 2.000 s, periodic.
d = 2.0
t = T(d)
x = np.zeros(N(d))
for f0, a in [(110, 1.0), (165, .45), (220, .35), (330, .15), (440, .08)]:
    x += a*np.sin(2*np.pi*q(f0, d)*t + rng.uniform(0, 6))
pulse = .8 + .2*np.sin(2*np.pi*q(2, d)*t)
swirl = .88 + .12*np.sin(2*np.pi*q(0.5, d)*t + 1)
air = pnoise(d, 400, 2500, tilt=-.5) * .12
x = x*pulse*swirl + air*(.7+.3*np.sin(2*np.pi*q(2, d)*t))
x = np.tanh(1.3*x/np.max(np.abs(x)))
add("vela_gravity_well_hum_loop", chp(x, 80, 4), -14,
    "Gravity-well hum loop: a low pulsing hum with a slow swirl, for the well from its red warning through the pull. Raise pitch slightly at lock (0.40 s) as the spec describes.",
    f"OnVelaGravityChanged(bossId, state, ...) {P}: start on Warning, raise pitch on Locked, continue through Pulling, stop on Slam or Ended; also cleared on break, stagger, misfire, deathblow, player death or reset", loop=True)

README = """# Vela placeholder SFX: set 12, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: docs/design/boss-slot3-vela.md and GDD v0.6.5. Events marked (proposed) are the spec's own proposed events or are not yet implemented.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Telegraphs: set 3 telegraph_white_01-02 for beams, wrench, turret and drone bolts; telegraph_red_01-02 for the gravity well and slam and the Titan red attacks.
- Parries and defense: set 3 perfect_parry_01-04, set 1 parry_clang_01-04, set 4 player_guard_01-03; reflected bolts and beams reuse the perfect parry.
- Player damage: set 3 player_damage_01-03. Player hits on Vela: set 1 katana_hit_01-04. Gadgets: set 2 robot_enemy_hit_01-03 and robot_enemy_destroy_01-02 for gadget hits and destruction.
- Titan phases: set 7 titan_sweep_tell_01, titan_palm_sweep_01, titan_stomp_tell_01, titan_stomp_01, titan_punch_windup_01, titan_punch_slowmo_01, titan_spectacle_parry_01, titan_punch_hit_01, titan_flick_launch_01, titan_shockwave_travel_loop, titan_shockwave_impact_01, titan_growth_01-02, titan_growth_settle_01 and titan_core_absorb_01.
- Energy bolt launches for drone bolts: set 7 astra_bolt_launch_01-03.
- Break, deathblow and defeat: set 2 posture_break, set 3 boss_stagger_01, deathblow_prompt_01, nameplate_slam_01, boss_shutdown_01, set 2 deathblow_finisher_01-02.

## Playback notes

- Deployment, misfire and banter never use white or red telegraph overlays, so the beeps are plain status sounds.
- The gravity hum loop is exactly periodic; loop the whole file. Pitching it up at lock is fine because it is a loop.
- Not made in this set: prism chime, drone buzz, misfire sputter, wrench clank and gravity slam, which the spec names but this request did not include.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
