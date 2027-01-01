#!/usr/bin/env python3
"""Set 17: original procedural SFX, Mireille and Noa extras.
Mireille: shoe tap, en garde chime, riposte ring, echo shatter, volley release.
Noa: fan-the-hammer burst, pistol whip, returned-shot hit, lasso retract.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set17.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 27000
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

def bell(d, f, dec, partials=((1,1),(2.0,.3),(2.76,.25),(5.4,.08))):
    t=T(d); x=np.zeros(N(d))
    for r,a in partials:
        x += a*np.sin(2*np.pi*f*r*t)*np.exp(-t/(dec/(1+.45*(r-1))))
    return x*np.minimum(t/.002,1)

# ---- Mireille ----
for i,(f,dd) in enumerate([(1800,.09),(2100,.08)]):
    x = np.zeros(N(dd))
    put(x, noise(.012, 1500, 7000)*ad(.012,.0004,.003), 0, .6)
    put(x, bell(dd, f, .018, ((1,1),(2.4,.3),(3.9,.1))), 0, .5)
    add(f"mireille_shoe_tap_{i+1:02d}", filt(x, "highpass", 300, 3), -16,
        f"Ballet shoe tap {i+1}: a light, dry tap on the floor. Mix below the warning sounds.",
        "OnEnemyAttackActive(bossId, attackId), Mireille physical hits, alongside mireille_rapier_swish (set 15 thrust or pirouette cut); cosmetic")

d = .90
x = bell(d, 1318.5, .35, ((1,1),(2,.25),(3,.12),(4.2,.05)))
put(x, .5*bell(d-.08, 1975.5, .3, ((1,1),(2,.2))), .08)
x *= 1 + .08*np.sin(2*np.pi*5*T(d))
add("mireille_en_garde_chime_01", filt(x, "highpass", 300, 3), -14,
    "En garde chime: a soft, gentle bell as Mireille lowers into her counter stance. No telegraph colour.",
    f"OnMireilleStance(bossId, Started) {P}")

d = .60
x = np.zeros(N(d))
put(x, noise(.015, 3000, 12000)*ad(.015,.0003,.004), 0, .6)
put(x, bell(d, 2637, .18, ((1,1),(2.76,.5),(5.4,.25),(8.1,.08))), 0, .8)
put(x, bell(d, 3520, .10, ((1,1),(2.1,.3))), .004, .35)
add("mireille_riposte_ring_01", filt(x, "highpass", 500, 3), -8,
    "Riposte ring: a bright metallic blade ring as Mireille deflects the hero's attack in her stance, before the M5c thrust.",
    f"OnMireilleStance(bossId, Triggered) {P}; the triggering player attack resolves as OnPlayerAttackResolved with Blocked, which plays set 5 enemy_block. Play the ring instead of, or layered quietly with, enemy_block (assumption)")

d = .50
x = np.zeros(N(d))
for k in range(9):
    at = float(rng.uniform(0, .12))
    put(x, bell(.35, float(rng.uniform(3000, 7500)), .06, ((1,1),(2.3,.3))), at, float(rng.uniform(.3, 1)))
put(x, noise(.04, 5000, 14000)*ad(.04,.0005,.01), 0, .4)
add("mireille_echo_shatter_01", filt(x, "highpass", 800, 3), -11,
    "Echo shatter: a short crystalline shatter as a parried phantom echo dissolves.",
    "OnParryResolved with Perfect or Normal against a Mireille echo; short layer added through the same handler, on top of the shared parry sound")

d = .40
x = np.zeros(N(d))
put(x, whoosh(.32, [700, 1600, 3000, 1800], .2), 0, .7)
put(x, glide(.3, [500, 900, 600], (1,.4,.15))*ad(.3,.004,.1), 0, .35)
put(x, bell(.3, 880, .1, ((1,1),(2.5,.3))), 0, .25)
add("mireille_volley_release_01", filt(x, "highpass", 200, 3), -8,
    "Encore Volley release: a low, darker phantom-rapier shot. Play once per volley shot, after one primary red alarm at the start.",
    "OnEnemyAttackActive(bossId, attackId), Mireille M4a, M4b and M4c Encore Volley shots; the spec's mireille_volley_release")

# ---- Noa ----
d = .42
x = np.zeros(N(d))
for k in range(6):
    at = .06*k
    shot = np.zeros(N(.16))
    put(shot, noise(.04, 1200, 10000)*ad(.04,.0004,.008), 0, 1)
    put(shot, noise(.1, 300, 2000)*ad(.1,.001,.025), 0, .5)
    put(shot, sub(.14, 60, 48, hold=.02, dec=.04), 0, .35)
    put(x, shot, at, .8 + .04*k)
add("noa_fan_burst_01", clear_mud(x, -4), -4,
    "Fan-the-hammer burst: six rapid cosmetic revolver shots spread evenly across the 0.30 s spray. Damage happens at most once per spray.",
    f"OnNoaSpray(bossId, burstIndex) {P}, N3 Fan-the-hammer spray active frames; the red tell reuses set 3 telegraph_red or set 13 sfx_telegraph_red_volley_01")

for i, f in enumerate([900, 1050]):
    d = .30
    x = np.zeros(N(d))
    put(x, whoosh(.22, [700, 1600, 2600], .55), 0, .7)
    put(x, metal(.12, f, .03, .8), .17, .6)
    put(x, noise(.02, 1500, 6000)*ad(.02,.0005,.005), .17, .4)
    add(f"noa_pistol_whip_{i+1:02d}", filt(x, "highpass", 200, 3), -8,
        f"Pistol whip {i+1}: a short swing ending in a hard metal-grip knock.",
        "OnEnemyAttackActive(bossId, attackId), Noa N2a right pistol-whip and N7a left pistol-whip (Target)")

d = .50
x = np.zeros(N(d))
put(x, impact(d, .7, 1100), 0, .8)
put(x, metal(.25, 2400, .05, 1.2), 0, .45)
put(x, bell(.3, 3300, .08, ((1,1),(2.7,.3))), .01, .25)
add("noa_return_hit_01", clear_mud(x, -4), -5,
    "Returned-shot hit: Noa's own deflected bullet strikes her gun rig with a metallic ping and a short punch.",
    f"OnNoaProjectileEnded(bossId, projectileId, ReturnedImpact) {P}, when a perfectly parried shot reaches Noa")

d = .40
x = np.zeros(N(d))
put(x, whoosh(.30, [2400, 1600, 900, 600], .25), 0, .8)
for k in range(4):
    put(x, noise(.03, 800, 3000)*ad(.03,.001,.008), .24 + .03*k, .25)
put(x, metal(.08, 1200, .015), .34, .3)
add("noa_lasso_retract_01", filt(x, "highpass", 250, 4), -11,
    "Lasso retract: the rope whips back and coils with small rope flicks and a soft catch. Nothing below 250 Hz.",
    f"OnNoaLassoChanged(bossId, Missed) {P}, retract over 0.20 s; also Released {P} after a pull, quieter")

README = """# Mireille and Noa extras placeholder SFX: set 17, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: docs/design/boss-slot1-mireille.md, docs/design/boss-slot2-noa.md and docs/GDD.md v0.6.5 on claude-mode at 94900597. Events marked (proposed) are the specs' own proposed events. File names follow the specs' audio IDs.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Mireille: set 15 thrusts, pirouette cuts, lunge and echo layers; set 3 and set 13 telegraphs; set 3 perfect_parry, set 1 parry_clang, set 4 player_guard, set 3 player_damage; set 5 enemy_block for the stance's Blocked result.
- Noa: set 16 revolver shots, reload, ricochet (spec ID noa_bullet_deflect), lasso throw and pull; set 3 and set 13 telegraphs; shared parries and damage.
- Break, stagger, deathblow, intro and defeat: set 2 and set 3 shared sounds.

## Playback notes

- Shoe taps stay below the warning sounds.
- The echo shatter is a layer on the parry sound, not a replacement.
- Not made: mireille_echo_shimmer (echo creation shimmer) and Noa's hammer click, which were not requested.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
