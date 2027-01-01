#!/usr/bin/env python3
"""Original procedural ambience loops, 2027-01-01.
48 kHz, 24-bit stereo WAV. No samples, voices or AI music tools.
Every layer is periodic over the full loop, and event tails wrap around.
"""
import os, sys, subprocess, re, tempfile
import numpy as np
from scipy import signal
import soundfile as sf

SR = 48000

def rms(x):
    return np.sqrt(np.mean(x * x)) + 1e-12

def unit_rms(x):
    return x / rms(x)

class Loop:
    def __init__(self, dur, seed):
        self.dur = dur
        self.n = int(round(dur * SR))
        self.t = np.arange(self.n) / SR
        self.rng = np.random.default_rng(seed)
        self.out = np.zeros((self.n, 2), dtype=np.float64)

    def noise(self, lo, hi, slope=0.0, peaks=()):
        f = np.fft.rfftfreq(self.n, 1 / SR)
        ff = np.maximum(f, 1)
        z = self.rng.standard_normal(len(f)) + 1j * self.rng.standard_normal(len(f))
        shape = 1 / np.sqrt((1 + (lo / ff) ** 6) * (1 + (ff / hi) ** 6))
        shape *= (ff / 500.0) ** slope
        for c, w, a in peaks:
            shape *= 1 + a * np.exp(-0.5 * ((ff - c) / w) ** 2)
        z *= shape
        z[0] = 0
        x = np.fft.irfft(z, n=self.n)
        return unit_rms(x)

    def stereo_noise(self, lo, hi, slope=0.0, width=0.65, peaks=()):
        c = self.noise(lo, hi, slope, peaks)
        l = self.noise(lo, hi, slope, peaks)
        r = self.noise(lo, hi, slope, peaks)
        a = np.sqrt(1 - width ** 2)
        return np.stack([a * c + width * l, a * c + width * r], axis=1)

    def drift(self, lo=0.65, hi=1.35, cycles=(1, 2, 3, 4, 5, 7, 8, 11, 13)):
        """Smooth, irregular periodic modulation."""
        x = np.zeros(self.n)
        for k in cycles:
            x += self.rng.uniform(0.3, 1.0) / np.sqrt(k) * np.sin(
                2 * np.pi * k * self.t / self.dur + self.rng.uniform(0, 2 * np.pi))
        x = (x - x.min()) / (x.max() - x.min())
        return lo + (hi - lo) * x

    def varying(self, x, lo=0.65, hi=1.35):
        a = self.drift(lo, hi)
        b = self.drift(lo, hi)
        return x * np.stack([0.75 * a + 0.25 * b, 0.25 * a + 0.75 * b], axis=1)

    def osc(self, freq, phase=None):
        # Snap to an integer number of cycles over the whole loop.
        f = round(freq * self.dur) / self.dur
        if phase is None:
            phase = self.rng.uniform(0, 2 * np.pi)
        return np.sin(2 * np.pi * f * self.t + phase)

    def hum(self, base, harmonics):
        l = np.zeros(self.n)
        r = np.zeros(self.n)
        common = self.rng.uniform(0, 2 * np.pi)
        for h, a in enumerate(harmonics, 1):
            v = self.osc(base * h, common * h)
            w = self.osc(base * h + self.rng.choice([-2, -1, 1, 2]) / self.dur)
            l += a * (0.85 * v + 0.15 * w)
            r += a * (0.85 * v - 0.15 * w + 0.10 * (w - self.osc(base * h, common * h + 0.3)))
        return unit_rms(np.stack([l, r], axis=1))

    def tone_pair(self, freq, detune_cycles=1):
        d = detune_cycles / self.dur
        a = self.osc(freq)
        b = self.osc(freq + d)
        c = self.osc(freq - d)
        return unit_rms(np.stack([a + 0.45 * b + 0.25 * c, a + 0.25 * b + 0.45 * c], axis=1))

    def add(self, x, gain):
        self.out += gain * x

    def event(self, x, at, gain=1.0, pan=0.0):
        """Place a mono event with equal-power panning; wrap across the seam."""
        x = np.asarray(x, dtype=np.float64)
        x = edge(x)
        angle = (np.clip(pan, -1, 1) + 1) * np.pi / 4
        idx = (int(round(at * SR)) + np.arange(len(x))) % self.n
        np.add.at(self.out[:, 0], idx, gain * np.cos(angle) * x)
        np.add.at(self.out[:, 1], idx, gain * np.sin(angle) * x)

    def times(self, min_gap, max_gap, start=None):
        result = []
        at = self.rng.uniform(0.2, max_gap) if start is None else start
        while at < self.dur - min_gap * 0.6:
            result.append(at)
            at += self.rng.uniform(min_gap, max_gap)
        return result

    def diffuse(self, amount=0.25, decay=1.2, cutoff=3000):
        """Circular convolution reverb; preserves exact periodicity."""
        n_ir = int(min(self.dur, decay * 5) * SR)
        t = np.arange(n_ir) / SR
        dry = self.out.copy()
        # Bound memory by processing one channel at a time.
        for ch in range(2):
            ir = self.rng.standard_normal(n_ir) * np.exp(-t / decay)
            ir = filt(ir, 180, cutoff)
            pre = int(0.025 * SR)
            ir[:pre] = 0
            ir[:pre + 240] *= np.linspace(0, 1, pre + 240) ** 2
            ir /= np.sqrt(np.sum(ir ** 2)) + 1e-12
            src = 0.8 * dry[:, ch] + 0.2 * dry[:, 1 - ch]
            wet = np.fft.irfft(np.fft.rfft(src) * np.fft.rfft(ir, n=self.n), n=self.n)
            self.out[:, ch] += amount * wet

def filt(x, lo=None, hi=None, order=3):
    if lo and hi:
        sos = signal.butter(order, [lo, hi], btype="bandpass", fs=SR, output="sos")
    elif lo:
        sos = signal.butter(order, lo, btype="highpass", fs=SR, output="sos")
    else:
        sos = signal.butter(order, hi, btype="lowpass", fs=SR, output="sos")
    return signal.sosfilt(sos, x, axis=0)

def edge(x, fin=0.003, fout=0.03):
    x = x.copy()
    a = min(int(fin * SR), len(x) // 3)
    b = min(int(fout * SR), len(x) // 3)
    x[:a] *= np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    x[-b:] *= np.cos(np.linspace(0, np.pi / 2, b)) ** 2
    return x

def axis(d):
    return np.arange(int(round(d * SR))) / SR

def swell(t, attack, decay):
    return (1 - np.exp(-t / attack)) * np.exp(-np.maximum(t - attack, 0) / decay)

def burst(rng, d, lo, hi, attack=0.03, decay=0.4):
    t = axis(d)
    return edge(filt(rng.standard_normal(len(t)), lo, hi) * swell(t, attack, decay))

def metal(rng, d, base, decay):
    t = axis(d)
    x = np.zeros(len(t))
    for r, a, k in [(1, 1, 1), (1.47, .6, .8), (2.09, .4, .65), (2.76, .25, .45), (3.41, .15, .3)]:
        x += a * np.sin(2 * np.pi * base * r * t + rng.uniform(0, 6.28)) * np.exp(-t / (decay * k))
    return edge(x)

def norm(x):
    return x / (np.max(np.abs(x)) + 1e-12)

# Note frequencies, A4 = 440 Hz.
E2, B2, E3, G3, B3, E4, G4, B4 = [440 * 2 ** ((m - 69) / 12) for m in [40, 47, 52, 55, 59, 64, 67, 71]]

def skybridge():
    L = Loop(48, 6101); r = L.rng
    L.add(L.varying(L.stereo_noise(100, 650, -0.25), .45, 1.35), .75)
    L.add(L.varying(L.stereo_noise(450, 2200, -0.35), .20, 1.35), .40)
    L.add(L.varying(L.stereo_noise(1200, 4500, -.4, width=.85), .05, 1.2), .10)
    # Distant hovering traffic: muted hum and airy movement, mostly centered lows.
    L.add(L.varying(L.stereo_noise(75, 260, -.3, width=.3), .75, 1.2), .38)
    L.add(L.hum(E2, [1, .5, .32, .16]) + .45 * L.hum(B2, [1, .3, .12]), .10)
    # Distant fly-bys crossing the stereo field.
    for at in L.times(4.5, 9.0):
        d = r.uniform(3.0, 5.8)
        t = axis(d)
        u = t / d
        env = np.sin(np.pi * u) ** 2
        x = norm(filt(r.standard_normal(len(t)), 110, r.uniform(450, 1100))) 
        f0 = r.choice([E3, B2 * 1.0, E3 * 1.5]) 
        # Slight downward Doppler glide ending and starting on compatible pitches.
        f = f0 * (1 + .035 * np.tanh((.5 - u) * 5))
        engine = np.sin(2 * np.pi * np.cumsum(f) / SR) + .35 * np.sin(4 * np.pi * np.cumsum(f) / SR)
        snd = edge((.8 * x + .12 * engine) * env, .05, .1)
        direction = r.choice([-1, 1])
        pan = direction * r.uniform(.4, .85) * (2 * u - 1)
        angle = (pan + 1) * np.pi / 4
        idx = (int(at * SR) + np.arange(len(t))) % L.n
        g = r.uniform(.22, .48)
        np.add.at(L.out[:, 0], idx, g * np.cos(angle) * snd)
        np.add.at(L.out[:, 1], idx, g * np.sin(angle) * snd)
    # Occasional faint creak/ring from broken bridge structures.
    for at in L.times(7, 12, start=3.7):
        d = r.uniform(1.5, 2.8)
        x = metal(r, d, r.choice([E4, B3, G4, B4]) , r.uniform(.35, .7))
        x *= np.minimum(1, axis(d) / .08)
        L.event(norm(x), at, r.uniform(.035, .075), r.uniform(-.8, .8))
    L.diffuse(.35, 1.6, 2200)
    return L

def foundry():
    L = Loop(48, 6201); r = L.rng
    L.add(L.varying(L.hum(E2, [1, .8, .55, .45, .3, .22, .16, .1, .08]), .8, 1.2), .23)
    L.add(L.varying(L.hum(123.47, [1, .4, .5, .2, .15]), .6, 1.25), .12)
    L.add(L.varying(L.stereo_noise(100, 1000, -.2, width=.5, peaks=[(240, 35, 2), (480, 60, 1.5)]), .65, 1.3), .40)
    L.add(L.varying(L.stereo_noise(800, 3500, -.3), .4, 1.2), .10)

    # Main press line: loose rhythm with occasional skipped or double strokes.
    at = 1.1
    i = 0
    while at < L.dur - 1.0:
        if i % 7 != 5 or r.random() < .35:
            d = .85
            t = axis(d)
            f = r.uniform(95, 125)
            th = np.sin(2 * np.pi * np.cumsum(f + 45 * np.exp(-t / .025)) / SR) * swell(t, .004, .10)
            knock = norm(burst(r, d, 180, r.uniform(1200, 2200), .002, r.uniform(.06, .12)))
            ring = norm(metal(r, d, r.uniform(210, 330), r.uniform(.12, .25)))
            x = .65 * th + .45 * knock + .22 * ring
            pan = -.35 + r.uniform(-.15, .15)
            L.event(x, at, r.uniform(.65, 1.05), pan)
            if r.random() < .25:
                L.event(norm(metal(r, .45, r.uniform(380, 650), .08)), at + r.uniform(.22, .34), .18, pan)
        at += r.uniform(1.35, 1.85)
        i += 1

    # Second, more distant press on the other side, independent rhythm.
    for at in L.times(2.3, 3.6, start=2.4):
        d = .7
        t = axis(d)
        x = .6 * np.sin(2 * np.pi * r.uniform(130, 165) * t) * swell(t, .008, .08)
        x += .5 * norm(burst(r, d, 150, 900, .005, .09))
        x += .25 * norm(metal(r, d, r.uniform(430, 580), .14))
        L.event(x, at, r.uniform(.25, .48), r.uniform(.35, .75))

    # Steam releases at irregular intervals.
    for at in [3.2, 9.7, 14.1, 22.8, 29.3, 36.6, 39.2, 45.8]:
        at += r.uniform(-.25, .25)
        d = r.uniform(1.1, 2.8)
        t = axis(d)
        attack = r.uniform(.04, .18)
        env = (1 - np.exp(-t / attack)) * np.exp(-np.maximum(0, t - attack) / (d * .32))
        flutter = 1 + .12 * np.sin(2 * np.pi * r.uniform(5, 11) * t + r.uniform(0, 6))
        x = filt(r.standard_normal(len(t)), r.uniform(1200, 1800), r.uniform(4500, 7000))
        x = norm(x * env * flutter)
        L.event(x, at, r.uniform(.35, .65), r.uniform(-.75, .75))

    # Sparse small metallic ticks from cooling metal.
    for at in L.times(.8, 2.7):
        L.event(norm(metal(r, .18, r.uniform(900, 2400), r.uniform(.015, .04))),
                at, r.uniform(.025, .09), r.uniform(-.9, .9))
    L.diffuse(.4, 1.1, 3000)
    return L

def crown_spire():
    L = Loop(45, 6301); r = L.rng
    L.add(L.varying(L.stereo_noise(180, 1100, -.15, width=.8), .35, 1.4), .65)
    L.add(L.varying(L.stereo_noise(900, 3800, -.25, width=.85), .15, 1.4), .32)
    L.add(L.varying(L.stereo_noise(1300, 1700, width=.7), .05, 1.3), .055)
    # Titan Core energy hum: E and B, with slow independent swells.
    for freq, gain in [(E2, .16), (B2, .12), (E3, .14), (B3, .09), (E4, .065), (B4, .035)]:
        L.add(L.varying(L.tone_pair(freq, int(r.choice([1, 2, 3]))), .35, 1.35), gain)
    shimmer = L.tone_pair(E4 * 2, 2)
    L.add(L.varying(shimmer, .05, 1.3), .018)
    # Soft resonant energy swells, each different in length and position.
    for at in L.times(5.0, 9.5, start=4.0):
        d = r.uniform(2.5, 4.5)
        t = axis(d)
        f = r.choice([E4, B4, G4, E4 * 2])
        x = (np.sin(2 * np.pi * f * t) + .2 * np.sin(2 * np.pi * 2 * f * t)) * np.sin(np.pi * t / d) ** 3
        L.event(x, at, r.uniform(.025, .06), r.uniform(-.8, .8))
    L.diffuse(.45, 2.0, 3500)
    return L

def printer_hub():
    L = Loop(40, 6401); r = L.rng
    L.add(L.varying(L.stereo_noise(100, 850, -.35, width=.45), .85, 1.12), .60)
    L.add(L.varying(L.stereo_noise(700, 2600, -.4, width=.6), .8, 1.15), .13)
    L.add(L.hum(E3, [1, .25, .08]), .055)
    # Very soft, warm sustained notes; G major shares notes with E minor.
    for freq, g in [(196.0, .055), (B3, .045), (E4, .035)]:
        L.add(L.varying(L.tone_pair(freq, 1), .65, 1.2), g)

    # Gentle carriage movements at irregular intervals.
    for at in L.times(1.8, 4.6, start=1.3):
        count = int(r.integers(1, 4))
        pan = r.uniform(-.6, .6)
        local = at
        for k in range(count):
            d = r.uniform(.35, 1.25)
            t = axis(d)
            u = t / d
            f0 = r.uniform(180, 290)
            f1 = f0 * r.uniform(.85, 1.25)
            # Accelerate, cruise, decelerate.
            motion = np.sin(np.pi * u) ** .7
            f = f0 + (f1 - f0) * motion
            ph = 2 * np.pi * np.cumsum(f) / SR
            env = np.sin(np.pi * u) ** 1.5
            motor = .55 * np.sin(2 * ph) + .25 * np.sin(4 * ph) + .1 * np.sin(6 * ph)
            friction = norm(filt(r.standard_normal(len(t)), 400, 1800)) 
            x = norm((.45 * motor + .22 * friction) * env)
            L.event(x, local, r.uniform(.10, .20), pan)
            click = norm(burst(r, .06, 600, 2400, .002, .008))
            L.event(click, local + d - .015, r.uniform(.035, .07), pan)
            local += d + r.uniform(.08, .35)
            pan = np.clip(pan + r.uniform(-.3, .3), -.8, .8)

    # Infrequent soft status chimes, quieter than gameplay pickups.
    for at, f in [(8.4, E4 * 2), (23.7, B4 * 2), (33.1, G4 * 2)]:
        t = axis(1.8)
        x = np.sin(2 * np.pi * f * t) * swell(t, .025, .38)
        x += .15 * np.sin(2 * np.pi * f * 2 * t) * swell(t, .025, .18)
        L.event(x, at, .045, r.uniform(-.4, .4))
    L.diffuse(.25, .65, 2500)
    return L

def boss_arena():
    # 48 s = 30 bars at 150 BPM = 36 bars at 180 BPM (4/4).
    L = Loop(48, 6501); r = L.rng
    # E minor chord tones only. Slow beating creates tension without a conflicting note.
    for freq, g, det in [
        (E2, .32, 2), (B2, .20, 3), (E3, .25, 4),
        (G3, .15, 3), (B3, .13, 5), (E4, .08, 3), (G4, .045, 4)
    ]:
        L.add(L.varying(L.tone_pair(freq, det), .35, 1.3), g)
        # Upper harmonics add presence without adding low sub.
        L.add(L.varying(L.tone_pair(freq * 3, det + 1), .1, 1.0), g * .10)

    L.add(L.varying(L.stereo_noise(120, 700, -.3, width=.75), .35, 1.3), .30)
    L.add(L.varying(L.stereo_noise(1500, 4500, -.3, width=.9), .1, 1.0), .045)

    # Irregular, soft muffled pulses and rising reverse-like swells.
    # Not locked to one tempo, so they do not impose a competing strong rhythm.
    for at in L.times(1.7, 3.4, start=1.0):
        d = r.uniform(.8, 1.4)
        t = axis(d)
        x = norm(burst(r, d, 85, 320, .025, r.uniform(.15, .28)))
        x += .45 * np.sin(2 * np.pi * E2 * t) * swell(t, .02, .22)
        L.event(x, at, r.uniform(.18, .38), r.uniform(-.4, .4))
        if r.random() < .45:
            L.event(x[:int(.5 * SR)], at + r.uniform(.25, .38), r.uniform(.08, .16), r.uniform(-.4, .4))

    for at in L.times(5.5, 9.0, start=3.5):
        d = r.uniform(2.0, 3.8)
        t = axis(d)
        u = t / d
        env = np.where(u < .72, (u / .72) ** 2, np.cos((u - .72) / .28 * np.pi / 2) ** 2)
        x = norm(filt(r.standard_normal(len(t)), 300, r.uniform(1200, 2400))) * env
        L.event(x, at, r.uniform(.12, .24), r.uniform(-.7, .7))
    L.diffuse(.5, 1.8, 2400)
    return L

TRACKS = [
    ("ambience_skybridge_loop", skybridge, -28.0,
     "Shattered skybridge: shifting wind, distant traffic hum and fly-bys, faint ringing from damaged structures."),
    ("ambience_foundry_loop", foundry, -28.0,
     "Foundry: continuous machinery, two varied rhythmic press lines, irregular steam bursts and small metallic ticks."),
    ("ambience_crown_spire_loop", crown_spire, -28.0,
     "Crown Spire: high-altitude gusting wind and a slowly shifting E/B energy hum."),
    ("ambience_printer_hub_idle_loop", printer_hub, -31.0,
     "Calm printer hub: soft fan, gentle intermittent servo movements and quiet status chimes."),
    ("ambience_boss_arena_prefight_drone_loop", boss_arena, -28.0,
     "Tense pre-fight drone built from E, G and B, with slow beating, soft pulses and air swells. 48 s fits both 150 BPM (30 bars) and 180 BPM (36 bars) in 4/4."),
]

def loudness(path):
    p = subprocess.run(["ffmpeg", "-hide_banner", "-nostats", "-i", path,
                        "-af", "ebur128=peak=true", "-f", "null", "-"],
                       capture_output=True, text=True, check=True)
    s = p.stderr[p.stderr.rfind("Summary:"):]
    integrated = float(re.search(r"I:\s*(-?[\d.]+)\s*LUFS", s).group(1))
    peak = float(re.search(r"Peak:\s*(-?[\d.]+)\s*dBFS", s).group(1))
    return integrated, peak

def master(L):
    # Periodic high-pass keeps the area below 60 Hz light.
    f = np.fft.rfftfreq(L.n, 1 / SR)
    ff = np.maximum(f, 1)
    hp = 1 / np.sqrt(1 + (78 / ff) ** 12)
    hp[0] = 0
    x = np.empty_like(L.out)
    for ch in range(2):
        x[:, ch] = np.fft.irfft(np.fft.rfft(L.out[:, ch]) * hp, n=L.n)
    # Rotate all channels together to a representative, low-amplitude boundary.
    # Choose among candidates in the first two seconds, away from major events if possible.
    win = int(.05 * SR)
    candidates = np.arange(0, 2 * SR, int(.01 * SR))
    def score(c):
        idx = np.arange(c - win, c + win) % L.n
        return rms(x[idx]) + 2 * np.max(np.abs(x[c])) + 2 * np.max(np.abs(x[c - 1]))
    c = int(min(candidates, key=score))
    return np.roll(x, -c, axis=0)

if __name__ == "__main__":
    args = sys.argv[1:]
    outdir = args[0] if args else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(outdir, exist_ok=True)
    selected = set(args[1:])
    rows = []
    for name, fn, target, desc in TRACKS:
        if selected and name not in selected:
            continue
        L = fn()
        x = master(L)
        n = len(x)
        del L
        path = os.path.join(outdir, name + ".wav")
        scale = .1 / np.max(np.abs(x))
        x *= scale
        sf.write(path, x, SR, subtype="PCM_24")
        measured, _ = loudness(path)
        x *= 10 ** ((target - measured) / 20)
        sf.write(path, x, SR, subtype="PCM_24")
        final, peak = loudness(path)
        print(f"{name}: {n / SR:.3f} s, {final:.1f} LUFS, true peak {peak:.1f} dBTP", flush=True)
        volume = "0 dB (-31 LUFS)" if name.startswith("ambience_printer") else "0 dB (-28 LUFS)"
        rows.append(f"| {name}.wav | {n / SR:.3f} s | 2 (stereo) | {desc} | 0 to {n} (end exclusive; whole file) | {volume} | procedural, generated by make_ambience_2027-01-01.py, original work |")
        del x
    if not selected:
        readme = """# Sector ambience loops — 2027-01-01

Five original procedural ambience loops in 48 kHz, 24-bit stereo PCM WAV. Stereo gives width to wind, moving traffic and machinery. Use them as 2D AudioSources (Spatial Blend 0), with Force To Mono disabled on import. Keep the imported levels as delivered rather than normalizing them. No third-party samples, voices or AI music tools were used.

| File | Duration | Channels | Description | Loop points (samples) | Suggested volume | Source / license |
| --- | --- | --- | --- | --- | --- | --- |
""" + "\n".join(rows) + """

## Mixing
- Loudness is already baked in: **-28 LUFS integrated** for the four sector/arena loops and **-31 LUFS** for the calmer printer hub. Start at AudioSource volume 1.0. Adjust between -3 and +2 dB in game to keep ambience roughly 8–12 dB below the music. Aim for -28 to -32 LUFS during gameplay.
- Route all five to a dedicated Ambience mixer group. Duck ambience by about 2–3 dB under loud combat or boss music if needed.
- Content below 60 Hz is strongly reduced with a 78 Hz high-pass, leaving room for the 45–65 Hz hit sub-bass.
- The tonal layers use notes compatible with E minor. The printer hub and other tonal beds should still be checked against the final music.

## Looping and import
Each entire file is a seamless loop. The last sample flows directly into the first; there is no extra silent padding and no fade at the boundaries. Enable Loop on the AudioSource. In Unity, use Compressed In Memory or Streaming with Vorbis at high quality. Crossfade between locations over about 1–2 seconds. Fade out the boss pre-fight drone when the fight starts.

## Regeneration
Run /workspace/jam-audio/sfx/.venv/bin/python make_ambience_2027-01-01.py (Python 3 with numpy, scipy and soundfile, plus ffmpeg). It writes into its own folder or the folder given as the first argument.
"""
        with open(os.path.join(outdir, "README.md"), "w") as fh:
            fh.write(readme)
