#!/usr/bin/env python3
"""Set 11: original procedural SFX for Kaede, slot 1 substitute boss:
quick draw, sheath clicks (single and rear double click), teleport cues, delayed area slash.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set11.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 21000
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

def click(base=2600, d=.07, body=700):
    x = np.zeros(N(d))
    put(x, noise(.012, 2000, 10000)*ad(.012,.0005,.003), 0, .8)
    put(x, metal(d, base, .012, 1.2), 0, .6)
    put(x, tone(d, 0, .001, .015, (1,)) * 0, 0, 0)
    tb = np.sin(2*np.pi*body*T(d))*ad(d,.001,.012)
    put(x, tb, 0, .35)
    return x

# Sheath click, single.
for i, b in enumerate([2500, 2800]):
    d = .12
    x = click(b, d, 650+40*i)
    add(f"kaede_sheath_click_{i+1:02d}", filt(x, "highpass", 250, 3), -12,
        f"Sheath click {i+1}: a single crisp lacquer-and-metal click as the blade seats or the thumb presses the sheath mouth. Mix below the shared warning sounds.",
        f"OnKaedeSheathed(bossId, moveId, hitIndex) {P}, start of each draw's startup and end of recovery; also OnKaedeTeleport Warning {P} for front or side teleports")

# Rear double click: two sharp clicks 0.10 s apart.
d = .30
x = np.zeros(N(d))
put(x, click(3000, .08, 800), 0, 1.0)
put(x, click(3200, .08, 850), .10, 1.0)
add("kaede_sheath_double_click_01", filt(x, "highpass", 250, 3), -10,
    "Rear double click: two sharp sheath clicks 0.10 s apart, the mandatory rear-teleport cue. Play mostly centered so mono and either channel carry it.",
    f"OnKaedeTeleport(bossId, Warning, isRear = true, ...) {P}; also on arrival when a front or side teleport converts to a rear attack")

# Quick draw: fast blade ring and cut.
for i, (b, dd) in enumerate([(3100, .38), (3400, .34)]):
    x = np.zeros(N(dd))
    put(x, noise(.02, 3000, 12000)*ad(.02,.0005,.005), 0, .5)
    put(x, metal(dd, b, .09, 1.4), 0, .55)
    put(x, metal(dd, b*1.47, .05, 1.2), .004, .25)
    put(x, whoosh(dd-.02, [2500, 4500, 6000, 3500], .3), .01, .7)
    add(f"kaede_draw_{i+1:02d}", filt(x, "highpass", 250, 4), -7,
        f"Quick draw {i+1}: a fast bright blade ring with a sharp cutting swish. Nothing below 250 Hz.",
        "OnEnemyAttackActive(bossId, attackId), K1, K2a-c, K3, K5 and K6 draws; white tells on OnEnemyAttackStarted reuse set 3 telegraph_white")

# Teleport out: departure whoosh over the 0.25 s transit.
d = .30
x = whoosh(d, [1200, 2600, 4200, 2400], .35)
x += .3*glide(d, [1800, 2600, 1400], (1,.2))*swell(d,.35)
x *= 1 + .2*np.sin(2*np.pi*45*T(d))
add("kaede_teleport_out_01", filt(x, "highpass", 250, 4), -10,
    "Teleport departure: a short airy whoosh with a shimmer as she fades out over the first 0.10 s of the 0.25 s transit.",
    f"OnKaedeTeleport(bossId, Departed, ...) {P}")

# Teleport in: short air snap on arrival.
d = .20
x = np.zeros(N(d))
put(x, noise(.015, 1500, 9000)*ad(.015,.0004,.004), 0, .9)
put(x, whoosh(.18, [3000, 1800, 1000], .08), .002, .6)
put(x, metal(.15, 2200, .03, 1.0), 0, .3)
add("kaede_teleport_in_01", filt(x, "highpass", 250, 4), -9,
    "Teleport arrival: a short air snap as she fades in at the destination.",
    f"OnKaedeTeleport(bossId, Arrived, ...) {P}; the attack's white warning then starts on OnEnemyAttackStarted")

# Delayed area slash K4: release after the 1.0 s hold.
d = .60
x = np.zeros(N(d))
put(x, metal(.08, 2800, .015), 0, .3)
put(x, whoosh(.50, [900, 2200, 4200, 2600, 1200], .3, .6), .01, .9)
put(x, metal(.5, 1900, .12, 1.2)*swell(.5,.25), .02, .35)
put(x, impact(.45, .7, 900), .06, .35)
add("kaede_delayed_slash_01", clear_mud(x, -4), -5,
    "Held Breath delayed area slash: after the still 1.0 s hold, a wide circular blade release with a bright ring and a short low accent.",
    "OnEnemyAttackActive(bossId, attackId), K4 Held Breath; the red tell on OnEnemyAttackStarted reuses set 3 telegraph_red. Player contact plays from OnParryResolved with Hit")

README = """# Kaede placeholder SFX: set 11, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: docs/design/boss-slot1-kaede.md and GDD v0.6.5. File names follow the spec's suggested audio IDs. Events marked (proposed) are the spec's own proposed events.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Telegraphs: set 3 telegraph_white_01-02 for draws, telegraph_red_01-02 for K4.
- Parries and defense: set 3 perfect_parry_01-04, set 1 parry_clang_01-04, set 4 player_guard_01-03.
- Draw hits on the player: set 3 player_damage_01-03. Player hits on Kaede: set 1 katana_hit_01-04.
- Break, stagger, deathblow, intro and defeat: set 2 posture_break, set 3 boss_stagger_01, deathblow_prompt_01, nameplate_slam_01, boss_shutdown_01, set 2 deathblow_finisher_01-02. Kaede shares the 180 BPM Duelist timing, so set 3 phase_transition_stinger_01 fits her phase transition.

## Playback notes

- Mix sheath clicks below the shared white and red warnings but keep them audible. During a rear pre-warning play only the double click.
- The rear cue must stay distinguishable with music muted.
- Teleports deal no damage, so the teleport cues never carry hit sub.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
