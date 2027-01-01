#!/usr/bin/env python3
"""Set 9: original procedural SFX for the Sector 2 boss Iris (boomerang rings, ring trap,
thruster dive, wall kick, Cobalt Cartwheel, knockdown).
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
Usage: python make_sfx_2027-01-01_set9.py [output_dir]
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SEED = 19000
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
    """Circular (FFT) high-pass that keeps loops periodic."""
    n=len(x); f=np.fft.rfftfreq(n,1/SR)
    h=1/np.sqrt(1+(fc/np.maximum(f,1e-9))**(2*order))
    return np.fft.irfft(np.fft.rfft(x)*h, n=n)

def spin(d, rate, base=520, depth=.6, harm=(1,.35,.12)):
    """Ring spin whir: tonal ring partials amplitude-modulated at the spin rate."""
    t = T(d)
    x = sum(a*np.sin(2*np.pi*base*r*t + .3*k) for k,(r,a) in enumerate(zip((1,2.76,5.4),harm)))
    am = 1 - depth + depth*(.5+.5*np.sin(2*np.pi*rate*t))
    air = noise(d, 1500, 6000) * .25
    return (x + air) * am

# Boomerang ring throw: launcher clack, spinning whoosh leaving the hand.
for i,(c,rate) in enumerate([([900,2200,3600,1800], 14), ([1000,2500,3900,2000], 16)]):
    d = .42
    x = np.zeros(N(d))
    put(x, metal(.12, 1400+150*i, .03), 0, .35)
    put(x, whoosh(.40, c, .25), .01, .8)
    put(x, spin(.40, rate, 700+60*i) * swell(.40, .2), .01, .35)
    add(f"iris_ring_throw_{i+1:02d}", filt(x, "highpass", 250, 4), -8,
        f"Boomerang ring throw {i+1}: launcher clack and a spinning whoosh as the ring leaves her hand. No low end.",
        "OnEnemyAttackActive(bossId, attackId), I1a Boomerang ring outbound and the Phase 2 I1c second boomerang; the white tell on OnEnemyAttackStarted reuses set 3 telegraph_white")

# Flight whir loop, 1.000 s, periodic.
d = 1.0
t = T(d)
rate = q(12, d)
x = np.zeros(N(d))
for k,(r,a) in enumerate(zip((1, 2.76, 5.4), (1, .3, .1))):
    x += a*np.sin(2*np.pi*q(640*r, d)*t + .4*k)
am = .45 + .55*(.5 + .5*np.sin(2*np.pi*rate*t))
flutter = .85 + .15*np.sin(2*np.pi*q(3, d)*t)
air = pnoise(d, 1800, 7000) * .18
x = (x*am + air*(.6+.4*np.sin(2*np.pi*rate*t))) * flutter
add("iris_ring_whir_loop", chp(x, 250), -14,
    "Boomerang ring in flight: steady spinning whir with a light flutter, for outbound, return and reflected flight.",
    f"OnIrisRingChanged(bossId, ringIndex, state) {P}, states Outbound, Returning and Reflected; stop or fade on Ended, and on break, stagger, defeat or OnEncounterReset", loop=True)

# Return flutter: the ring hangs and turns at the turning point (0.50 s).
d = .50
t = T(d)
fl = .5 + .5*np.sin(2*np.pi*22*t)**2
x = spin(d, 18, 760) * fl * swell(d, .35)
x += .5*glide(d, [900, 1500, 1250], (1,.2)) * swell(d, .4)
add("iris_ring_return_flutter_01", filt(x, "highpass", 250, 4), -11,
    "Boomerang return flutter: the ring hangs and turns at the turning point over its 0.50 s turn, with a quick flutter.",
    f"OnIrisRingChanged(bossId, ringIndex, Turning) {P}; the I1b white tell on OnEnemyAttackStarted reuses set 3 telegraph_white")

# Catch: ring snaps into the launcher.
for i, base in enumerate([1250, 1450]):
    d = .30
    x = np.zeros(N(d))
    put(x, metal(d, base, .05, 1.2), 0, .8)
    put(x, noise(.05, 2500, 9000)*ad(.05,.001,.012), 0, .5)
    put(x, metal(.2, base*.5, .06), .035, .35)
    put(x, spin(.18, 20, 600)*ad(.18,.002,.04), .01, .2)
    add(f"iris_ring_catch_{i+1:02d}", filt(x, "highpass", 200, 3), -9,
        f"Ring catch {i+1}: a bright metallic snap as the ring locks back into her forearm launcher, with a short spin-down.",
        f"OnIrisRingChanged(bossId, ringIndex, Ended) {P}, when the ring returns to Iris unparried; also the intro ring toss catch and the phase-transition catch of both rings (cosmetic)")

# Ring trap arm: red circle contracts over 1.20 s, rising mechanical spin.
d = 1.20
t = T(d); u = t/d
x = np.zeros(N(d))
put(x, metal(.25, 900, .08), 0, .4)
wh = glide(d, [380, 520, 760, 1100], (1,.3,.1))
wh *= (.25 + .75*u) * (1 + .3*np.sin(2*np.pi*(6+14*u)*t))
x += .6*wh
x += .25*sweep_noise(d, [1200, 2000, 3200, 4500]) * u
clicks = np.zeros(N(d))
k = 0
at = .1
while at < d-.05:
    put(clicks, metal(.04, 1800, .008), at, .3+.5*at/d)
    k += 1
    at += .16 - .09*at/d
x += clicks
SHORT_FADE.add("iris_ring_trap_arm_01")
add("iris_ring_trap_arm_01", filt(x, "highpass", 180, 3), -10,
    "Ring trap arm: both rings lift and the red circle contracts over 1.20 s, with a rising spin and accelerating ratchet clicks. Layer under the red telegraph.",
    f"OnEnemyAttackStarted(bossId, attackId, telegraphColor) with red, I5 Ring trap, Phase 2; layer quietly under set 3 telegraph_red")

# Ring trap trigger: rings snap shut.
d = .70
x = np.zeros(N(d))
put(x, impact(d, .9, 820), 0, 1.0)
put(x, metal(d, 1500, .12, 1.3), 0, .5)
put(x, metal(.4, 980, .1), .012, .35)
add("iris_ring_trap_trigger_01", clear_mud(x, -5), -4,
    "Ring trap trigger: the rings snap shut with a hard metallic clamp and a short sub thump.",
    "OnEnemyAttackActive(bossId, attackId), I5 Ring trap closes after 72f (1.20 s); contact with the player still plays only from OnParryResolved (Hit)")

# Thruster dive: flare and descent over the 1.00 s startup, ending at the dive.
d = 1.00
t = T(d); u = t/d
x = np.zeros(N(d))
put(x, noise(.12, 600, 4000)*ad(.12,.004,.04), 0, .5)
jet = sweep_noise(d, [900, 1600, 2600, 3800, 3000]) * (.3 + .7*np.sin(.5*np.pi*u))
jet *= 1 + .25*np.sin(2*np.pi*38*t)
x += .8*jet
x += .25*glide(d, [500, 700, 1000, 1300], (1,.4,.15)) * u
SHORT_FADE.add("iris_thruster_dive_01")
add("iris_thruster_dive_01", filt(x, "highpass", 250, 4), -8,
    "Thruster dive: thrusters flare and roar as she rises and dives over the 1.00 s red startup. Air and jet noise only, no low end.",
    "OnEnemyAttackStarted(bossId, attackId, telegraphColor) with red, I3 Thruster dive kick; layer under set 3 telegraph_red")

# Dive landing impact.
d = .95
x = impact(d, 1.25, 560)
put(x, noise(.25, 500, 3000)*ad(.25,.003,.07), .0, .3)
add("iris_thruster_dive_land_01", clear_mud(x, -6), -3,
    "Thruster dive landing: heavy boot and thruster slam inside the 3 m landing circle, with sub and a short burst of debris.",
    f"OnIrisStateChanged(bossId, Grounded) {P} at the end of the I3 dive (assumption: state change marks the landing); contact with the player plays from OnParryResolved with Hit")

# Wall kick: boot plants on the wall, then kicks off.
d = .45
x = np.zeros(N(d))
put(x, metal(.15, 480, .04), 0, .55)
put(x, noise(.06, 400, 2500)*ad(.06,.001,.015), 0, .5)
put(x, whoosh(.36, [700, 1800, 3200, 2200], .3), .05, .8)
put(x, spin(.25, 16, 650)*ad(.25,.01,.08), .06, .2)
add("iris_wall_kick_01", filt(x, "highpass", 160, 3), -7,
    "Wall-kick rebound launch: her boot pushes off the wall with a metallic plant and a spinning kick whoosh.",
    "OnEnemyAttackActive(bossId, attackId), I4 Wall-kick rebound, first active frame; the wall plant during startup is OnIrisStateChanged(bossId, WallContact) " + P + ", which can reuse this clip quietly or play nothing")

# Cartwheel kick swings.
for i,(c,dd) in enumerate([([600,1400,2600,1500], .26), ([700,1700,3000,1800], .30), ([800,2000,3400,2400], .28)]):
    x = whoosh(dd, c, .45)
    x += .2*filt(spin(dd, 20+3*i, 800)*swell(dd,.45), "highpass", 250, 4)
    add(f"iris_cartwheel_swing_{i+1:02d}", filt(x, "highpass", 250, 4), -10,
        f"Cobalt Cartwheel {i+1} swing: {'low sweep' if i==0 else 'palm-supported spin' if i==1 else 'rising heel'} kick whoosh. Nothing below 250 Hz.",
        f"OnEnemyAttackActive(bossId, attackId), I2{'abc'[i]} Cobalt Cartwheel {i+1}; white tells on OnEnemyAttackStarted reuse set 3 telegraph_white")

# Cartwheel hits.
for i,(hv,mb) in enumerate([(.8, 700), (.95, 640), (1.1, 600)]):
    d = .55 + .08*i
    x = impact(d, hv, mb)
    put(x, noise(.08, 1500, 6000)*ad(.08,.001,.02), 0, .25)
    add(f"iris_cartwheel_hit_{i+1:02d}", clear_mud(x, -5), -4 + .5*i,
        f"Cobalt Cartwheel {i+1} hit: {'light' if i==0 else 'medium' if i==1 else 'heavier'} boot impact with sub around 45-60 Hz and an armor knock.",
        f"OnParryResolved with Hit, I2{'abc'[i]} Cobalt Cartwheel {i+1}; replaces player_damage for these hits. Parries, guards and dodges keep their own sounds")

# Knockdown.
d = 1.10
x = np.zeros(N(d))
put(x, impact(d, 1.3, 420), 0, 1.0)
put(x, metal(.6, 330, .18), .01, .35)
put(x, grains(.7, 14, 900, 4500, dec=.3), .05, .25)
add("iris_knockdown_01", clear_mud(x, -6), -3,
    "Iris knockdown: she drops to the floor within 0.25 s with a body-and-armor thud, sub, and a scatter of small parts.",
    f"OnIrisStateChanged(bossId, Knockdown) {P}; fallback OnBossBroken (normal or forced) or OnBossStaggered when she reaches the floor")

README = """# Sector 2 Iris placeholder SFX: set 9, 2027-01-01

{COUNT} original procedural sounds. All files are 48 kHz, 24-bit PCM mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: docs/design/boss-sector2-iris.md (same as claude-mode) and GDD v0.6.5. Events marked (proposed) are the spec's own proposed events or are not yet implemented.

Sound language: hits and impacts carry sub around 40-65 Hz; throws, swings, whir and thruster sounds have nothing below 250 Hz; parries stay bright (reused); telegraphs stay white or red (reused).

| File | Duration | Channels | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
{ROWS}

## Reused sounds

- Telegraphs: set 3 telegraph_white_01-02 for I1, I2 and I4; telegraph_red_01-02 for I3 and I5; the optional OnTelegraphFlash tick is not a separate clip.
- Parries and defense: set 3 perfect_parry_01-04, set 1 parry_clang_01-04 (normal parry), set 4 player_guard_01-03. Reflected rings reuse the parry sound; no separate reflect clip.
- Player damage from other Iris hits (dive, wall kick, trap): set 3 player_damage_01-03.
- Breaks and stagger: set 2 posture_break_01-02 and set 3 boss_stagger_01 can layer with the knockdown.
- Deathblow, intro and defeat: set 2 deathblow_finisher_01-02, set 3 deathblow_prompt_01, nameplate_slam_01 and boss_shutdown_01. Iris uses fixed seconds, so the 180 BPM phase_transition_stinger_01 is not reused.
- Steam vents in Phase 2: set 8 steam vent warning, burst and loop.

## Playback notes

- Start iris_ring_whir_loop on the throw and keep it through the turn; optionally raise its pitch slightly on Reflected. Stop it on Ended.
- Stop the trap arm sound if the attack is interrupted.
- The whir loop is exactly periodic; loop the whole file.

Run python {SCRIPT} (Python 3 with numpy, scipy and soundfile) to regenerate. It writes into its own folder, or into the folder passed as its first argument. Placeholder sounds awaiting a listening pass in game.
"""

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    write_all(out, README)
