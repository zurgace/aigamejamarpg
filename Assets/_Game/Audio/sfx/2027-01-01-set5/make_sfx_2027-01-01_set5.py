#!/usr/bin/env python3
"""Set 5: original procedural SFX for player attacks blocked by enemies or armor.
No third-party samples or voices. Writes 48 kHz, 24-bit mono WAV files and README.md.
"""
import os
import sys
import numpy as np
import soundfile as sf
from scipy import signal

SR = 48000

def axis(d):
    return np.arange(int(round(d * SR))) / SR

def filt(x, kind, f, order=3):
    return signal.sosfilt(signal.butter(order, f, btype=kind, fs=SR, output="sos"), x)

def noise(rng, d, lo, hi):
    x = filt(rng.standard_normal(len(axis(d))), "bandpass", [lo, hi])
    return x / (np.std(x) + 1e-12)

def add(dst, x, at=0.0, gain=1.0):
    i = int(round(at * SR))
    n = min(len(x), len(dst) - i)
    if n > 0:
        dst[i:i+n] += gain * x[:n]

def env(t, attack, decay):
    return np.minimum(t / attack, 1.0) * np.exp(-t / decay)

def damped_metal(rng, d, base, decay, bright=1.0):
    t = axis(d)
    x = np.zeros_like(t)
    ratios = [1.0, 1.47, 2.09, 2.83, 3.41]
    amps = [1.0, .72, .52 * bright, .30 * bright, .18 * bright]
    for k, (r, a) in enumerate(zip(ratios, amps)):
        # Slightly sagging pitch makes the metal sound damped and lifeless.
        f = base * r * (1 + .025 * np.exp(-t / .025))
        ph = 2 * np.pi * np.cumsum(f) / SR
        x += a * np.sin(ph + rng.uniform(-.4, .4)) * env(t, .0015, decay / (1 + .3 * k))
    return x

def descending(d, start, end, dissonant=.45):
    t = axis(d)
    u = t / d
    f = start * (end / start) ** u
    ph = 2 * np.pi * np.cumsum(f) / SR
    x = np.sin(ph) + dissonant * np.sin(1.059463 * ph + .7)
    x += .22 * np.sin(2 * ph)
    return x * np.sin(np.pi * np.minimum(u * 1.0, 1)) ** .6 * np.minimum(u / .04, 1)

def enemy_block(seed, v):
    """Katana glances off armor: short dull clank, dry downward scrape, weak falling tone."""
    rng = np.random.default_rng(seed)
    d = [.36, .38, .34][v]
    out = np.zeros(len(axis(d)))
    t = axis(.16)
    base = [455, 505, 415][v]
    add(out, damped_metal(rng, .16, base, [.032, .036, .028][v]), 0, .43)
    add(out, noise(rng, .16, 500, 2300) * env(t, .0012, .009), 0, .30)
    # A small, weak secondary rattle as the blade kicks away.
    add(out, damped_metal(rng, .10, base * 1.13, .015), [ .052, .061, .045][v], .13)

    sd = [.245, .27, .225][v]
    st = axis(sd)
    u = st / sd
    scrape = np.zeros_like(st)
    # Crossfade three noise bands downward to imitate a blade sliding off.
    bands = [noise(rng, sd, 1600, 3000), noise(rng, sd, 950, 1900), noise(rng, sd, 500, 1100)]
    centers = [0, .5, 1]
    weights = [np.maximum(0, 1 - np.abs(u-c) / .5) for c in centers]
    for b, w in zip(bands, weights):
        scrape += b * w
    grain = filt(rng.standard_normal(len(st)), "lowpass", 95, 1)
    grain /= np.std(grain) + 1e-12
    rough = .65 + .25 * np.tanh(grain)
    shape = np.minimum(st / .018, 1) * (1-u) ** 1.5
    add(out, scrape * rough * shape, .025, [.17, .16, .18][v])

    td = [.20, .22, .18][v]
    add(out, descending(td, [710, 760, 660][v], [350, 380, 325][v]), .09, .10)
    return filt(filt(out, "highpass", 300, 4), "lowpass", 3200, 4)

def enemy_armored_hit(seed, v):
    """Shorter, harder plate knock: the hit lands on armor but does not break posture."""
    rng = np.random.default_rng(seed)
    d = [.25, .27][v]
    out = np.zeros(len(axis(d)))
    t = axis(d)
    base = [690, 755][v]
    add(out, damped_metal(rng, d, base, [.042, .047][v], bright=1.2), 0, .43)
    add(out, noise(rng, d, 900, 4200) * env(t, .001, .012), 0, .32)
    add(out, noise(rng, d, 400, 1200) * env(t, .002, .028), 0, .18)
    return filt(filt(out, "highpass", 300, 4), "lowpass", 4500, 4)

def finish(x, peak):
    n = len(x)
    X = np.fft.rfft(x)
    f = np.fft.rfftfreq(n, 1 / SR)
    X[f < 250] = 0
    x = np.fft.irfft(X, n=n)
    X = np.fft.rfft(x)
    X[0] = 0
    # Remove any residual offset before fading.
    x -= np.mean(x)
    fi, fo = int(.001 * SR), int(.035 * SR)
    x[:fi] *= np.linspace(0, 1, fi)
    x[-fo:] *= np.linspace(1, 0, fo)
    x[0] = 0
    x[-1] = 0
    return x / np.max(np.abs(x)) * 10 ** (peak / 20)

def main():
    outdir = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(outdir, exist_ok=True)
    sounds = []
    block_desc = [
        "Dulled metallic clank, weak secondary rattle, dry downward blade scrape and a thin falling dissonant tone.",
        "Slightly higher muted clank with a longer dry downward scrape and falling tail.",
        "Lower, duller clank and a shorter dry scrape; same deflating falling tail.",
    ]
    armor_desc = [
        "Short, hard knock on an armor plate with a brief muted metallic ring.",
        "Armor-plate knock variant, slightly higher and a little longer.",
    ]
    for v in range(3):
        sounds.append((f"enemy_block_{v+1:02d}", finish(enemy_block(13001+v, v), -9.0), block_desc[v],
                       "OnPlayerAttackResolved with result Blocked"))
    for v in range(2):
        sounds.append((f"enemy_armored_hit_{v+1:02d}", finish(enemy_armored_hit(13101+v, v), -8.0), armor_desc[v],
                       "OnPlayerAttackResolved with result Armored"))
    script = os.path.basename(__file__)
    rows = []
    for name, y, desc, event in sounds:
        sf.write(os.path.join(outdir, name+".wav"), y, SR, subtype="PCM_24")
        rows.append(f"| {name}.wav | {len(y)/SR:.3f} s | {desc} | {event} | no | procedural, generated by {script}, original work |")
    readme = f"""# Enemy block and armor placeholder SFX — set 5, 2027-01-01

{len(sounds)} original procedural sounds. All files are 48 kHz, 24-bit PCM, mono WAV. No third-party samples and no real or synthesized voices were used.

Triggers follow GDD v0.5.3 §13.

| File | Duration | Description | Spec event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- |
""" + "\n".join(rows) + f"""

## Notes

- enemy_block: the player's katana is deflected by a boss or enemy. Play only this contact sound for Blocked. Do not layer katana_hit or robot_enemy_hit, play a whiff, or trigger hit ducking. The sounds are dry and slightly frustrating, with no sub-bass.
- enemy_armored_hit: the player's attack connects while the target is armored, for example during Boss #1's 1.0 s armor after recovering from a break or after a phase transition. GDD v0.5.3 proposes that armor ignores posture gain while HP damage still applies. Play only this contact sound for Armored.
- The player guarding an enemy attack is a different event: OnParryResolved with result Guard plays set 4 player_guard, with set 3 guard_block as fallback.
- No Sector 1 enemy or Boss #1 blocks yet (GDD v0.5.3), so enemy_block is unused until a blocking AI ships.
- Intended repository folder: Assets/_Game/Audio/sfx/2027-01-01-set5/.

Run python {script} (Python 3 with numpy, scipy and soundfile) to regenerate. The script writes into its own folder, or into the folder passed as its first argument. These are placeholder sounds awaiting a listening pass in game.
"""
    with open(os.path.join(outdir, "README.md"), "w") as fh:
        fh.write(readme)

if __name__ == "__main__":
    main()
