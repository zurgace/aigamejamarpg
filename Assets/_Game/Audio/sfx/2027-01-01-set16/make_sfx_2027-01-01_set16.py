#!/usr/bin/env python3
"""Set 16: original procedural SFX for Noa, slot 2 substitute boss:
revolver shots, reload, ricochet for perfectly parried shots, lasso throw and lasso pull.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set16.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 26000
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

# Revolver shot: sharp crack, short body thump with sub, brief tail.
for i, (bp, subf) in enumerate([(1.0, 58), (1.08, 55), (0.93, 61)]):
    d = .55
    x = np.zeros(N(d))
    crack = noise(.05, 1200*bp, 11000)*ad(.05, .0004, .009)
    put(x, crack, 0, 1.0)
    body = noise(.18, 300, 2200*bp)*ad(.18, .001, .035)
    put(x, body, 0, .7)
    put(x, sub(.45, subf+6, subf-8, hold=.03, dec=.09), 0, .55)
    put(x, metal(.2, 1900*bp, .03, 1.0), 0, .25)
    tail = filt(noise(.4, 500, 3500), "lowpass", 3000)*ad(.4, .02, .12)
    put(x, tail, .03, .18)
    add(f"noa_revolver_shot_{i+1:02d}", clear_mud(x, -4), -4,
        f"Revolver shot {i+1}: a sharp green-round crack with a short punchy thump and a brief tail.",
        f"OnNoaShotFired(bossId, projectileId, attackId, hand, shotsRemaining) {P}, Noa N1, N2c, N4b, N5a, N5b, N7c and N7d white shots; alternate variants. White tells on OnEnemyAttackStarted reuse set 3 telegraph_white or set 13 sfx_telegraph_white_revolver_01")

# Reload, 1.50 s: open cylinders, eject cells, slot fresh ones, spin, two closing clicks.
d = 1.50
x = np.zeros(N(d))
put(x, metal(.08, 2100, .015), .02, .5)
put(x, metal(.08, 1500, .02), .10, .45)
for k in range(6):
    put(x, metal(.05, 2600+90*k, .008, 1.2), .22 + .045*k, .3)
spin_d = .45
ts = T(spin_d)
clicks = np.zeros(N(spin_d))
for k in range(14):
    put(clicks, metal(.02, 3000, .004), .02 + k*.03, .25 + .1*(k % 2))
put(x, clicks, .55, 1)
for k in range(6):
    put(x, metal(.05, 1800+60*k, .01), .98 + .04*k, .35)
put(x, metal(.1, 1300, .025), 1.30, .7)
put(x, metal(.12, 1000, .03), 1.40, .8)
add("noa_reload_01", filt(x, "highpass", 180, 3), -9,
    "Reload: over 1.50 s she opens both cylinders, ejects spent cells, spins and slots fresh ones, and closes with two clicks.",
    f"OnNoaReloadStarted(bossId, reason) {P}; the clip is 1.50 s, matching the reload. Stop on interruption (break or stagger); OnNoaReloadEnded {P} marks completion")

# Ricochet: bright zing off the katana, distinct from the parry clang; meant to layer on top of perfect_parry.
for i, f0 in enumerate([4200, 4700]):
    d = .55
    t = T(d)
    f = (1400+100*i) + (f0 - 1400 - 100*i)*np.exp(-t/.09)
    ph = 2*np.pi*np.cumsum(f)/SR
    zing = (np.sin(ph) + .35*np.sin(2*ph) + .15*np.sin(3.01*ph)) * ad(d, .001, .16)
    zing *= 1 + .25*np.sin(2*np.pi*(28+4*i)*t)
    x = zing.copy()
    put(x, noise(.03, 4000, 14000)*ad(.03, .0003, .006), 0, .35)
    x += .2*metal(d, 5200+300*i, .08, 1.4)
    add(f"noa_bullet_ricochet_{i+1:02d}", filt(x, "highpass", 800, 3), -8,
        f"Bullet ricochet {i+1}: a bright rising-then-falling metallic zing as a perfectly parried shot bounces off the katana and flies back. Layer on top of the perfect parry; it is not a replacement.",
        f"OnParryResolved with Perfect against a Noa white shot; layer over set 3 perfect_parry. The spec calls this clip noa_bullet_deflect. Normal parry and guard keep their shared sounds")

# Lasso throw: rope whirl release and whistling flight over 0.20 s.
d = .45
t = T(d)
whirl = np.zeros(N(d))
for k in range(3):
    put(whirl, filt(noise(.12, 500, 2500), "highpass", 300)*swell(.12, .5), .07*k, .35)
x = whirl.copy()
put(x, whoosh(.30, [800, 1800, 3200, 2400], .3), .18, .8)
put(x, glide(.25, [1200, 2000, 1500], (1, .2))*swell(.25, .3), .18, .15)
add("noa_lasso_throw_01", filt(x, "highpass", 250, 4), -9,
    "Lasso throw: the overhead rope whirl releases and the loop whistles down the lane. Nothing below 250 Hz.",
    f"OnNoaLassoChanged(bossId, Thrown) {P}, first active frame of N4a; the red tell on OnEnemyAttackStarted reuses set 3 telegraph_red or set 13 sfx_telegraph_red_grab_01")

# Lasso pull: rope snaps taut and drags over 0.30 s, with a catch tug carrying some low end.
d = .55
t = T(d)
x = np.zeros(N(d))
put(x, noise(.03, 600, 4000)*ad(.03, .0005, .008), 0, .7)
put(x, tone(.25, 45, .002, .07, (1, .2)), 0, .5)
creak = noise(.32, 400, 2200) * (.6 + .4*np.tanh(3*np.sin(2*np.pi*38*T(.32))))
put(x, creak*swell(.32, .3), .03, .45)
put(x, glide(.3, [300, 520, 380], (1, .4, .2))*swell(.3, .4), .02, .25)
put(x, metal(.08, 1600, .015), .34, .3)
add("noa_lasso_pull_01", filt(x, "highpass", 60, 2), -6,
    "Lasso pull: the loop snaps taut with a short tug, the rope creaks under tension while the hero is dragged 4 m over 0.30 s, and a small release click.",
    f"OnNoaLassoChanged(bossId, Caught) {P}; capture damage plays from OnParryResolved with Hit. Release on OnNoaLassoChanged Released {P}")

README = """# Noa placeholder SFX: set 16, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Source: docs/design/boss-slot2-noa.md and docs/GDD.md v0.6.5 at claude-mode commit 9674c12. Events marked (proposed) are the spec's own proposed events.

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Telegraphs: set 3 telegraph_white_01-02 and telegraph_red_01-02; set 13 sfx_telegraph_white_revolver_01 for shots, sfx_telegraph_white_acrobat_01 for gun-kata, and sfx_telegraph_red_volley_01 (spray) and sfx_telegraph_red_grab_01 (lasso).
- Parries and defense: set 3 perfect_parry_01-04 (the ricochet layers on top), set 1 parry_clang_01-04 for normal parries, set 4 player_guard_01-03.
- Hits on the player: set 3 player_damage_01-03. Player hits on Noa: set 1 katana_hit_01-04 or set 13 layered katana hits.
- Gun-kata melee swings and hits: set 4 striker_swing and striker_hit can stand in; set 3 glaive_swing for kicks.
- Break, stagger, deathblow, intro and defeat: set 2 posture_break and deathblow_finisher; set 3 boss_stagger_01, deathblow_prompt_01, nameplate_slam_01 and boss_shutdown_01. Steam vents: set 8 vent sounds.

## Playback notes

- Ricochet: only a perfect parry returns a Noa shot. Play noa_bullet_ricochet on top of the perfect parry, about 2-3 dB below it. It is bright and above 800 Hz, so it reads differently from the clang.
- Reload is exactly 1.50 s. Cancel it if the reload is interrupted.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
