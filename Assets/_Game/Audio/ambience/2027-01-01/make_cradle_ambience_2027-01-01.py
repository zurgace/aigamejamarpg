#!/usr/bin/env python3
"""Original procedural Cradle Chamber ambience, 2027-01-01.
48 kHz, 24-bit WAV. Final-boss arena of the Heptarch Engine (GDD section 8.4).
No samples, voices or AI music tools. All layers are periodic over each loop.
"""
import os, sys, subprocess, re
import numpy as np
import soundfile as sf

SR = 48000

def note(m):
    return 440.0 * 2 ** ((m - 69) / 12.0)

E2, B2, E3, G3, B3, E4, G4, B4, E5 = [note(m) for m in (40, 47, 52, 55, 59, 64, 67, 71, 76)]

def rms(x):
    return np.sqrt(np.mean(x * x)) + 1e-12

def unit(x):
    return x / rms(x)

class Periodic:
    def __init__(self, dur, seed):
        self.dur = dur
        self.n = int(round(dur * SR))
        self.t = np.arange(self.n) / SR
        self.r = np.random.default_rng(seed)

    def noise(self, lo, hi, slope=0.0):
        f = np.fft.rfftfreq(self.n, 1 / SR)
        ff = np.maximum(f, 1)
        z = self.r.standard_normal(len(f)) + 1j * self.r.standard_normal(len(f))
        z /= np.sqrt((1 + (lo / ff) ** 6) * (1 + (ff / hi) ** 6))
        z *= (ff / 500) ** slope
        z[0] = 0
        z[-1] = z[-1].real
        return unit(np.fft.irfft(z, n=self.n))

    def drift(self, lo, hi):
        x = np.zeros(self.n)
        for k in (1, 2, 3, 5, 7, 8, 11):
            x += self.r.uniform(.4, 1) / np.sqrt(k) * np.sin(
                2 * np.pi * k * self.t / self.dur + self.r.uniform(0, 2 * np.pi))
        x = (x - x.min()) / (x.max() - x.min())
        return lo + (hi - lo) * x

    def osc(self, freq, offset=0):
        f = max(1, round(freq * self.dur) + offset) / self.dur
        return np.sin(2 * np.pi * f * self.t + self.r.uniform(0, 2 * np.pi))

    def stereo(self, x, pan=0.0):
        a = (np.clip(pan, -1, 1) + 1) * np.pi / 4
        return np.stack([np.cos(a) * x, np.sin(a) * x], axis=1)

def pulse(P, dst, at, dur, gain=1.0, shape=1.0):
    """Smooth periodic bump; wraps around the end of the loop."""
    m = max(8, int(round(dur * SR)))
    env = np.sin(np.pi * np.linspace(0, 1, m, endpoint=False)) ** (2 * shape)
    idx = (int(round(at * SR)) + np.arange(m)) % P.n
    np.add.at(dst, idx, gain * env)

def schedule(P, count_min_gap, max_gap):
    times = []
    at = P.r.uniform(.2, 1.0)
    while at < P.dur - 1.2:
        times.append(at)
        at += P.r.uniform(count_min_gap, max_gap)
    return times

def flicker_layers(P, assignments):
    """Irregular flickers: dropouts, double and triple stutters, or longer wavering bursts."""
    dips = [np.zeros(P.n) for _ in assignments]
    zaps = [np.zeros(P.n) for _ in assignments]
    log = []
    for at, p in assignments:
        r = P.r
        kind = int(r.choice([0, 1, 2, 3]))
        strength = r.uniform(.45, .9)
        if kind == 0:
            d = r.uniform(.12, .35)
            pulse(P, zaps[p], at, d, strength)
            pulse(P, dips[p], at, d * 1.2, .35 * strength)
        elif kind in (1, 2):
            count = 2 if kind == 1 else int(r.integers(3, 5))
            offset = 0.0
            for k in range(count):
                d = r.uniform(.045, .12)
                g = strength * r.uniform(.5, 1.0)
                pulse(P, zaps[p], at + offset, d, g)
                pulse(P, dips[p], at + offset, d * 1.3, .45 * g)
                offset += d + r.uniform(.025, .11)
        else:
            d = r.uniform(.45, .95)
            m = int(round(d * SR))
            tt = np.arange(m) / SR
            rate = r.uniform(9, 23)
            env = np.sin(np.pi * np.linspace(0, 1, m, endpoint=False)) ** 2
            wobble = .55 + .45 * np.sin(2 * np.pi * rate * tt + r.uniform(0, 6.28))
            idx = (int(round(at * SR)) + np.arange(m)) % P.n
            np.add.at(zaps[p], idx, .65 * strength * env * wobble)
            np.add.at(dips[p], idx, .30 * strength * env)
        log.append((at, p, kind))
    return dips, zaps, log

def hologram(P, freq):
    carrier = np.zeros(P.n)
    for h, a in enumerate((1.0, .48, .30, .16, .10, .05), 1):
        carrier += a * P.osc(freq * h, offset=int(P.r.choice([-1, 0, 1])))
    rate = P.r.choice([2, 3, 5, 7]) 
    # Slow, quiet buzzing modulation.
    mod = .88 + .12 * np.sin(2 * np.pi * round(P.r.uniform(31, 47) * P.dur) * P.t / P.dur
                             + P.r.uniform(0, 6.28))
    carrier = unit(carrier * mod)
    static = P.noise(1400, 5200, slope=-.25)
    return carrier, static, rate

def periodic_filter(x, fn):
    f = np.fft.rfftfreq(len(x), 1 / SR)
    g = fn(np.maximum(f, 1))
    g[0] = 0
    return np.fft.irfft(np.fft.rfft(x, axis=0) * (g[:, None] if x.ndim == 2 else g), n=len(x), axis=0)

def dome(P, x, amount=.42, decay=1.65):
    m = int(min(P.dur - .1, decay * 5) * SR)
    t = np.arange(m) / SR
    out = x.copy()
    for ch in range(x.shape[1]):
        ir = P.r.standard_normal(m) * np.exp(-t / decay)
        ir = periodic_filter(ir, lambda f: (1 / np.sqrt(1 + (180 / f) ** 4)) *
                             (1 / np.sqrt(1 + (f / 2600) ** 4)))
        pre = int((.035 + .008 * ch) * SR)
        ir[:pre] = 0
        ir[:pre + 480] *= np.linspace(0, 1, pre + 480) ** 2
        ir /= np.sqrt(np.sum(ir ** 2)) + 1e-12
        src = .75 * x[:, ch] + .25 * x[:, 1 - ch]
        out[:, ch] += amount * np.fft.irfft(np.fft.rfft(src) * np.fft.rfft(ir, n=P.n), n=P.n)
    return out

def cradle():
    P = Periodic(28.0, 12001)
    r = P.r
    # Heavy engine hum under a 24 m dome. E2 is above the 60 Hz combat range.
    engine = np.zeros((P.n, 2))
    for midi, amp, width in [(40, 1.0, .12), (47, .55, .25), (52, .48, .35),
                             (55, .25, .55), (59, .17, .60), (64, .08, .65)]:
        for h, ha in enumerate((1.0, .32, .16, .07), 1):
            base = P.osc(note(midi) * h)
            side = P.osc(note(midi) * h, offset=int(r.choice([-2, -1, 1, 2])))
            v = amp * ha * (base + .18 * side)
            w = amp * ha * width * P.osc(note(midi) * h, offset=int(r.choice([-1, 1])))
            engine[:, 0] += v + w
            engine[:, 1] += v - w
    engine = unit(engine)
    engine *= P.drift(.78, 1.15)[:, None]

    # Slow, uneven mechanical rotation of the Heptarch Engine.
    mech = np.stack([P.noise(90, 420, -.4), P.noise(90, 420, -.4)], axis=1)
    rotation = .7 + .3 * P.drift(0, 1)
    mech *= rotation[:, None]

    common = P.noise(120, 1500, -.45)
    air = np.stack([.55 * common + .835 * P.noise(120, 1500, -.45),
                    .55 * common + .835 * P.noise(120, 1500, -.45)], axis=1)
    air *= P.drift(.6, 1.3)[:, None]

    # Five operator plinths, panned by their GDD X positions when facing the cradle.
    xs = [0.0, 13.31, 8.23, -8.23, -13.31]
    pans = [x / 13.31 * .78 for x in xs]
    pitches = [E4, B3, G4, E5, B4]

    times = schedule(P, .65, 2.65)
    # Guarantee every plinth flickers; shuffle the rest without a fixed cycle.
    order = list(range(5)) * 2
    while len(order) < len(times):
        order.append(int(r.integers(0, 5)))
    r.shuffle(order)
    for i in range(1, len(order)):
        if order[i] == order[i - 1]:
            j = next((j for j in range(i + 1, len(order)) if order[j] != order[i]), None)
            if j is not None:
                order[i], order[j] = order[j], order[i]
    assignments = list(zip(times, order[:len(times)]))
    dips, zaps, log = flicker_layers(P, assignments)

    holo = np.zeros((P.n, 2))
    for p in range(5):
        carrier, static, _ = hologram(P, pitches[p])
        level = P.drift(.65, 1.15)
        gain = .85 if p in (2, 3) else 1.0  # rear plinths slightly farther at entry
        dry = .30 * carrier * level * (1 - np.clip(dips[p], 0, .8))
        buzz = zaps[p] * (.55 * carrier + .30 * static)
        holo += P.stereo(gain * (dry + .65 * buzz), pans[p])

    # A few faint metallic resonances from the dome, using E-minor notes.
    rings = np.zeros((P.n, 2))
    for at, midi, pan in [(4.7, 76, -.45), (12.9, 71, .55), (18.4, 79, -.15), (24.6, 74, .35)]:
        d = r.uniform(1.8, 2.8)
        tt = np.arange(int(d * SR)) / SR
        f = note(midi)
        x = (np.sin(2 * np.pi * f * tt) + .35 * np.sin(2 * np.pi * f * 2.01 * tt)) 
        x *= (1 - np.exp(-tt / .18)) * np.exp(-tt / .65) * np.minimum(1, (d - tt) / .2)
        idx = (int(at * SR) + np.arange(len(tt))) % P.n
        rings[idx] += P.stereo(x, pan)

    upper = .30 * unit(air) + .40 * unit(holo) + .10 * rings
    upper = dome(P, upper)
    out = .85 * engine + .30 * unit(mech) + upper
    return P, out, log

def plinth():
    # Different length from the room loop so the two layers gradually drift apart.
    P = Periodic(19.0, 12002)
    carrier, static, _ = hologram(P, E4)
    times = schedule(P, .9, 3.3)
    dips, zaps, log = flicker_layers(P, [(at, 0) for at in times])
    x = .38 * carrier * P.drift(.78, 1.12) * (1 - np.clip(dips[0], 0, .8))
    x += .065 * static * P.drift(.5, 1.2)
    x += zaps[0] * (.55 * carrier + .30 * static)
    x += .10 * P.osc(B4) * P.drift(.4, 1.0)
    return P, x, log

def loudness(path):
    p = subprocess.run(["ffmpeg", "-hide_banner", "-nostats", "-i", path,
                        "-af", "ebur128=peak=true", "-f", "null", "-"],
                       capture_output=True, text=True, check=True)
    s = p.stderr[p.stderr.rfind("Summary:"):]
    return (float(re.search(r"I:\s*(-?[\d.]+)\s*LUFS", s).group(1)),
            float(re.search(r"Peak:\s*(-?[\d.]+)\s*dB", s).group(1)))

def spectrum(y):
    y = y * np.hanning(len(y))[:, None]
    p = np.sum(np.abs(np.fft.rfft(y, axis=0)) ** 2, axis=1)
    f = np.fft.rfftfreq(len(y), 1 / SR)
    e = np.geomspace(60, 12000, 13)
    bands = np.array([p[(f >= a) & (f < b)].sum() for a, b in zip(e[:-1], e[1:])])
    # Ignore negligible high-frequency residue below 45 dB under the strongest band.
    floor = max(bands.max(), 1e-20) * 10 ** (-4.5)
    return 10 * np.log10(np.maximum(bands, floor) + 1e-20)

def master(x):
    x = periodic_filter(x, lambda f: 1 / np.sqrt(1 + (78 / f) ** 12))
    if x.ndim == 2:
        x = periodic_filter(x, lambda f: 1 / np.sqrt(1 + (f / 8500) ** 4))
    x2 = x[:, None] if x.ndim == 1 else x
    # Search for a stable boundary in both level and spectrum.
    candidates = []
    for c in range(SR, len(x) - SR, int(.1 * SR)):
        sc = rms(x2[c-SR//4:c+SR//4]) / rms(x2) * .4
        for wsec in (.25, 1.0):
            w = int(wsec * SR)
            a, b = x2[c-w:c], x2[c:c+w]
            sc += .5 * abs(20 * np.log10(rms(a) / rms(b)))
            sc += .3 * np.sqrt(np.mean((spectrum(a) - spectrum(b)) ** 2))
        candidates.append((sc, c))
    c = min(candidates)[1]
    # Nudge to a low-amplitude point with a small sample-to-sample step.
    around = np.arange(c - 240, c + 240)
    cost = np.sum(x2[around] ** 2 + 4 * (x2[around] - x2[around - 1]) ** 2, axis=1)
    c = int(around[np.argmin(cost)])
    return np.roll(x, -c, axis=0)

def write(outdir, name, x, target):
    path = os.path.join(outdir, name + ".wav")
    x = master(x)
    x = x * (.1 / np.max(np.abs(x)))
    sf.write(path, x, SR, subtype="PCM_24")
    measured, _ = loudness(path)
    x *= 10 ** ((target - measured) / 20)
    sf.write(path, x, SR, subtype="PCM_24")
    final, peak = loudness(path)
    print(f"{name}: {len(x)/SR:.3f} s, {final:.1f} LUFS, true peak {peak:.1f} dBTP")

if __name__ == "__main__":
    outdir = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(outdir, exist_ok=True)
    for name, fn, target in [
        ("ambience_cradle_chamber_loop", cradle, -30.0),
        ("sfx_plinth_hologram_loop", plinth, -36.0),
    ]:
        P, x, log = fn()
        print(name, "flickers:", " ".join(f"{at:.2f}/p{p+1}/k{k}" for at, p, k in log))
        write(outdir, name, x, target)
