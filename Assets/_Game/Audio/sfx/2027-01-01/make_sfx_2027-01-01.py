#!/usr/bin/env python3
"""Original procedural combat and movement SFX set, 2027-01-01.
No third-party samples or voices. Writes 48 kHz, 24-bit mono WAV files and README.md.
"""
import numpy as np
from scipy import signal
import soundfile as sf
import os, sys

SR = 48000

def t_axis(dur):
    return np.arange(int(round(dur * SR))) / SR

def env_ad(t, attack, decay, curve=1.0):
    """Attack (raised cosine) then exponential decay with time-constant 'decay'."""
    a = np.clip(t / max(attack, 1e-6), 0, 1)
    a = 0.5 - 0.5 * np.cos(np.pi * a)
    d = np.exp(-np.maximum(t - attack, 0) / decay) ** curve
    return a * d

def sos_filt(x, kind, freqs, order=4):
    sos = signal.butter(order, freqs, btype=kind, fs=SR, output="sos")
    return signal.sosfilt(sos, x)

def fade_edges(x, fin=0.0005, fout=0.02):
    x = x.copy()
    n_in = int(fin * SR); n_out = int(fout * SR)
    if n_in > 0: x[:n_in] *= np.linspace(0, 1, n_in)
    if n_out > 0 and n_out < len(x): x[-n_out:] *= np.linspace(1, 0, n_out) ** 2
    return x

def norm_peak(x, peak_db):
    p = np.max(np.abs(x)) + 1e-12
    return x * (10 ** (peak_db / 20) / p)

def place(buf, x, at):
    i = int(round(at * SR))
    j = min(len(buf), i + len(x))
    if j > i: buf[i:j] += x[: j - i]
    return buf

# ---------------------------------------------------------------- layers
def blade_transient(rng, dur=0.05, hp=2500, decay=0.004, bright=1.0):
    """Very short bright noise burst + click: the blade edge biting metal."""
    t = t_axis(dur)
    n = rng.standard_normal(len(t))
    n = sos_filt(n, "highpass", hp, 4)
    n *= np.exp(-t / decay)
    click = np.zeros_like(t); click[0] = 1.0
    click = sos_filt(click, "highpass", 1500, 2)
    x = n / (np.max(np.abs(n)) + 1e-9) + 0.6 * bright * click / (np.max(np.abs(click)) + 1e-9)
    return x

def metal_clang(rng, dur, base, ratios, decays, amps, detune=0.004, shimmer=0.0):
    """Inharmonic modal ring, like a struck blade / metal plate."""
    t = t_axis(dur)
    out = np.zeros_like(t)
    for r, d, a in zip(ratios, decays, amps):
        f = base * r * (1 + rng.uniform(-detune, detune))
        ph = rng.uniform(0, 2 * np.pi)
        mode = np.sin(2 * np.pi * f * t + ph)
        if shimmer > 0:  # slow beating from a close second partial
            mode = 0.6 * mode + 0.4 * np.sin(2 * np.pi * f * (1 + shimmer) * t + ph)
        out += a * mode * env_ad(t, 0.0008, d)
    return out

def mid_crunch(rng, dur, lo, hi, decay, drive=4.0, crackles=7, crackle_span=0.05, body_tone=None):
    """Band-passed, distorted noise with a few crackles: armor/servo crunch."""
    t = t_axis(dur)
    n = rng.standard_normal(len(t))
    n = sos_filt(n, "bandpass", [lo, hi], 3)
    for _ in range(crackles):
        pos = int(rng.uniform(0.001, crackle_span) * SR)
        if pos < len(n) - 4:
            n[pos] += rng.uniform(2.0, 4.5) * rng.choice([-1, 1])
    x = n * env_ad(t, 0.0006, decay)
    x /= np.max(np.abs(x)) + 1e-9
    x = np.tanh(drive * x)
    if body_tone is not None:
        f0, f1, td = body_tone
        f = f1 + (f0 - f1) * np.exp(-t / td)
        ph = 2 * np.pi * np.cumsum(f) / SR
        tone = np.sin(ph) * env_ad(t, 0.001, decay * 1.6)
        x = 0.75 * x + 0.6 * np.tanh(2.0 * tone)
    return x

def sub_drop(dur, f_start, f_end, glide, attack, decay, hold=0.0, drive=2.2, harm=(0.0, 0.0, 0.0)):
    """Sine dropping from f_start to f_end, saturated, plus explicit harmonics
    (2nd, 3rd, 4th) so the bass is implied on phone speakers."""
    t = t_axis(dur)
    f = f_end + (f_start - f_end) * np.exp(-t / glide)
    ph = 2 * np.pi * np.cumsum(f) / SR
    # envelope: attack, optional hold, exponential decay
    a = np.clip(t / attack, 0, 1); a = 0.5 - 0.5 * np.cos(np.pi * a)
    d = np.exp(-np.maximum(t - attack - hold, 0) / decay)
    env = a * d
    fund = np.sin(ph)
    sat = np.tanh(drive * fund * env)          # generates odd harmonics, keeps weight
    h2, h3, h4 = harm
    hs = (h2 * np.sin(2 * ph) + h3 * np.sin(3 * ph) + h4 * np.sin(4 * ph)) * env
    # harmonics decay a bit faster than the fundamental
    hs *= np.exp(-t / (decay * 1.2))
    return 0.55 * fund * env + 0.45 * sat + hs

def low_punch(dur, f, decay, drive=3.0):
    """Short 100-200 Hz punch that small speakers can reproduce."""
    t = t_axis(dur)
    x = np.sin(2 * np.pi * f * t) * env_ad(t, 0.0015, decay)
    return np.tanh(drive * x)

# ---------------------------------------------------------------- sounds
BLADE_RATIOS = [1.0, 1.593, 2.136, 2.296, 2.653, 2.918, 3.155, 3.501, 4.060]

def make_hit(seed, base, sub_start, sub_end, sub_decay, sub_hold, crunch_hi, clang_scale,
             dur=0.62, drive=2.4, punch_f=150, extra_sub=0.0, sub_len=0.6, clang_gain=0.62, crunch_gain=0.68):
    rng = np.random.default_rng(seed)
    buf = np.zeros(int(dur * SR))
    tr = blade_transient(rng, decay=0.0035)
    cl = metal_clang(rng, dur, base, BLADE_RATIOS,
                     decays=[0.16 * clang_scale, 0.12 * clang_scale, 0.09 * clang_scale, 0.08 * clang_scale,
                             0.06 * clang_scale, 0.05 * clang_scale, 0.04 * clang_scale, 0.035 * clang_scale, 0.03 * clang_scale],
                     amps=[1.0, 0.8, 0.7, 0.55, 0.5, 0.4, 0.35, 0.3, 0.22])
    cr = mid_crunch(rng, 0.25, 350, crunch_hi, decay=0.035, drive=4.5, body_tone=(420, 160, 0.03))
    sb = sub_drop(sub_len, sub_start, sub_end, glide=0.045, attack=0.004, decay=sub_decay, hold=sub_hold,
                  drive=drive, harm=(0.42, 0.30, 0.16))
    lp = low_punch(0.2, punch_f, decay=0.035, drive=3.5)
    place(buf, 0.75 * tr / np.max(np.abs(tr)), 0.0)
    place(buf, clang_gain * cl / np.max(np.abs(cl)), 0.0)
    place(buf, crunch_gain * cr / np.max(np.abs(cr)), 0.001)
    place(buf, 0.30 * lp / np.max(np.abs(lp)), 0.0)
    place(buf, 1.00 * sb / np.max(np.abs(sb)), 0.0)
    if extra_sub > 0:
        sb2 = sub_drop(0.6, sub_start * 0.8, sub_end * 0.8, glide=0.08, attack=0.006, decay=sub_decay * 1.5,
                       hold=sub_hold, drive=drive, harm=(0.35, 0.25, 0.12))
        place(buf, extra_sub * sb2 / np.max(np.abs(sb2)), 0.012)
    # gentle bus saturation to glue layers and add upper harmonics of the bass
    buf = np.tanh(1.4 * buf) / np.tanh(1.4)
    # keep the low end clean of DC / rumble below 25 Hz
    buf = sos_filt(buf, "highpass", 25, 2)
    return fade_edges(buf, fout=0.03)

def make_parry(seed, base, ring, dur=0.9, low_f=110):
    rng = np.random.default_rng(seed)
    buf = np.zeros(int(dur * SR))
    tr = blade_transient(rng, decay=0.0025, hp=3500, bright=1.2)
    ratios = [1.0, 2.756, 5.404, 8.933, 13.34, 18.64]
    dec = [ring, ring * 0.8, ring * 0.6, ring * 0.45, ring * 0.32, ring * 0.22]
    amps = [1.0, 0.75, 0.6, 0.45, 0.3, 0.2]
    cl = metal_clang(rng, dur, base, ratios, dec, amps, shimmer=0.003)
    # bright 'ting' partials
    ting = metal_clang(rng, dur, base * 2.0, [1.0, 1.51, 2.02], [ring * 0.5, ring * 0.35, ring * 0.25], [0.5, 0.35, 0.25])
    spark = mid_crunch(rng, 0.08, 2500, 9000, decay=0.012, drive=2.5, crackles=4, crackle_span=0.02)
    lp = low_punch(0.15, low_f, decay=0.03, drive=2.5)
    place(buf, 0.6 * tr / np.max(np.abs(tr)), 0.0)
    place(buf, 0.9 * cl / np.max(np.abs(cl)), 0.0)
    place(buf, 0.35 * ting / np.max(np.abs(ting)), 0.0)
    place(buf, 0.35 * spark / np.max(np.abs(spark)), 0.0)
    place(buf, 0.35 * lp / np.max(np.abs(lp)), 0.0)
    buf = sos_filt(buf, "highpass", 60, 2)
    return fade_edges(buf, fout=0.05)

def make_miss(seed, dur, lo, hi, sweep_down=True, dull_lp=4200):
    """Thin, dry, dull whoosh. Strictly high-passed so nothing sits below ~250 Hz."""
    rng = np.random.default_rng(seed)
    t = t_axis(dur)
    n = rng.standard_normal(len(t))
    # moving band-pass via STFT-free approach: blend two static band-passes with crossfade
    b1 = sos_filt(n, "bandpass", [lo, hi], 3)
    if sweep_down:
        b2 = sos_filt(n, "bandpass", [lo * 0.7, hi * 0.55], 3)
    else:
        b2 = sos_filt(n, "bandpass", [lo * 1.3, min(hi * 1.4, 12000)], 3)
    w = np.clip(t / dur, 0, 1)
    x = (1 - w) * b1 + w * b2
    # envelope: quick swell, quick fall (air passing by)
    env = np.sin(np.pi * np.clip(t / dur, 0, 1) ** 0.8) ** 1.6
    x *= env
    x = sos_filt(x, "lowpass", dull_lp, 4)      # dull
    # steep high-pass, applied twice (forward) for extra slope; then verify spectrally
    x = sos_filt(x, "highpass", 420, 8)
    x = sos_filt(x, "highpass", 380, 6)
    return fade_edges(x, fin=0.002, fout=0.015)

# ---------------------------------------------------------------- new movement sounds
def unit(x):
    return x / (np.max(np.abs(x)) + 1e-12)

def smooth_finish(x, peak_db, fin=0.001, fout=0.025):
    """Raised-cosine fades that start and end at exact zero."""
    x = np.asarray(x, dtype=np.float64).copy()
    x -= np.mean(x)
    ni, no = int(fin * SR), int(fout * SR)
    x[:ni] *= 0.5 - 0.5 * np.cos(np.linspace(0, np.pi, ni))
    x[-no:] *= 0.5 + 0.5 * np.cos(np.linspace(0, np.pi, no))
    x[0] = 0.0
    x[-1] = 0.0
    return norm_peak(x, peak_db)

def sweep_air(rng, dur, centers, width=0.65):
    """Noise through a smooth time-varying band, synthesized in the STFT domain."""
    n = int(round(dur * SR))
    noise = rng.standard_normal(n + 2048)
    f, tt, z = signal.stft(noise, fs=SR, nperseg=1024, noverlap=768)
    u = np.clip((tt - 512 / SR) / dur, 0, 1)
    positions = np.linspace(0, 1, len(centers))
    center = np.exp(np.interp(u, positions, np.log(centers)))
    lf = np.log(np.maximum(f[:, None], 1.0) / center[None, :])
    mask = np.exp(-0.5 * (lf / width) ** 2)
    _, y = signal.istft(z * mask, fs=SR, nperseg=1024, noverlap=768)
    return unit(y[:n])

def contact(rng, base, decay, metal, noise_band):
    """One short boot contact: damped sole thump, plate/composite modes, grip noise."""
    dur = 0.12
    t = t_axis(dur)
    f = base * (1 + 0.35 * np.exp(-t / 0.008))
    sole = np.sin(2 * np.pi * np.cumsum(f) / SR) * env_ad(t, 0.0015, decay)
    grip = sos_filt(rng.standard_normal(len(t)), "bandpass", noise_band, 3)
    grip = unit(grip) * env_ad(t, 0.0012, decay * 0.75)
    ratios = [1.0, 1.47, 2.09] if metal else [1.0, 1.21, 1.83]
    plate_base = base * (3.1 if metal else 1.8)
    plate = metal_clang(rng, dur, plate_base, ratios,
                        decays=[decay * (1.5 if metal else 0.8), decay, decay * 0.55],
                        amps=[1.0, 0.55, 0.3])
    x = 0.75 * sole + 0.55 * grip + (0.30 if metal else 0.16) * unit(plate)
    return x

def make_footstep(seed, base, metal, decay, contacts, noise_band, dur):
    rng = np.random.default_rng(seed)
    buf = np.zeros(int(round(dur * SR)))
    for at, gain, pitch in contacts:
        c = contact(rng, base * pitch, decay, metal, noise_band)
        place(buf, gain * unit(c), at)
    buf = sos_filt(buf, "highpass", 110, 3)
    buf = sos_filt(buf, "lowpass", 3800, 3)
    return buf

def make_sprint(seed, dur, centers, burst, peak_at=0.35, width=0.7):
    rng = np.random.default_rng(seed)
    t = t_axis(dur)
    u = t / dur
    air = sweep_air(rng, dur, centers, width=width)
    rise = np.clip(u / peak_at, 0, 1)
    fall = np.clip((1 - u) / (1 - peak_at), 0, 1)
    env = np.where(u < peak_at, np.sin(0.5 * np.pi * rise) ** 2, np.sin(0.5 * np.pi * fall) ** 2)
    x = air * env
    if burst:
        # Short cloth/composite launch puff and a subtle filtered electronic sweep.
        puff = sweep_air(rng, dur, [240, 320, 200], width=0.55)
        x = 0.8 * x + 0.45 * puff * env_ad(t, 0.018, 0.065)
        ft = np.linspace(180, 420, len(t)) if burst == 1 else np.linspace(260, 520, len(t))
        tone = np.sin(2 * np.pi * np.cumsum(ft) / SR)
        x += 0.07 * tone * env
    # No deep sub: sprint remains lighter than a landed katana hit.
    x = sos_filt(x, "highpass", 150, 3)
    x = sos_filt(x, "lowpass", 6500, 3)
    return x

def make_whiff(seed, dur, centers, peak_at=0.4, cutoff=4400):
    rng = np.random.default_rng(seed)
    t = t_axis(dur)
    u = t / dur
    x = sweep_air(rng, dur, centers, width=0.55)
    rise = np.sin(0.5 * np.pi * np.clip(u / peak_at, 0, 1)) ** 1.5
    fall = np.sin(0.5 * np.pi * np.clip((1 - u) / (1 - peak_at), 0, 1)) ** 1.8
    x *= np.where(u < peak_at, rise, fall)
    x = sos_filt(x, "lowpass", cutoff, 4)
    x = sos_filt(x, "highpass", 480, 6)
    return x

def add_scrape(x, seed, at, dur, lo, hi, gain):
    """Short bright metallic scrape after the parry impact."""
    rng = np.random.default_rng(seed)
    t = t_axis(dur)
    s = sos_filt(rng.standard_normal(len(t)), "bandpass", [lo, hi], 3)
    s = unit(s) * np.sin(np.pi * t / dur) ** 2
    out = x.copy()
    place(out, gain * np.max(np.abs(x)) * s, at)
    return out

# ---------------------------------------------------------------- selected set
sounds = {}
def add(name, x, peak, desc, fin=0.001, fout=0.025):
    sounds[name] = (x, peak, desc, fin, fout)

add("katana_hit_01", make_hit(101, base=1150, sub_start=95, sub_end=52, sub_decay=0.11, sub_hold=0.05,
    crunch_hi=3800, clang_scale=1.0), -1.5,
    "Balanced robot hit: sharp blade transient, metallic clang, mid crunch and bass drop near 52 Hz.")
add("katana_hit_02", make_hit(202, base=980, sub_start=88, sub_end=46, sub_decay=0.13, sub_hold=0.06,
    crunch_hi=3200, clang_scale=1.15, punch_f=135, drive=2.8), -1.5,
    "Heavier robot hit: lower clang, thick crunch and deeper bass near 46 Hz.")
add("katana_hit_03", make_hit(303, base=1380, sub_start=105, sub_end=58, sub_decay=0.10, sub_hold=0.045,
    crunch_hi=4600, clang_scale=0.85, punch_f=170), -1.5,
    "Sharp slicing hit: bright clang, crisp crunch and bass near 58 Hz.")
add("katana_hit_04", make_hit(1040, base=1060, sub_start=100, sub_end=62, sub_decay=0.09, sub_hold=0.055,
    crunch_hi=4000, clang_scale=0.95, dur=0.58, drive=2.7, punch_f=185, clang_gain=0.7, crunch_gain=0.78), -1.5,
    "Snappy follow-up hit: extra armor crunch and a tighter bass thump near 62 Hz.")

parries = [
    ("parry_clang_01", make_parry(505, base=1250, ring=0.28, dur=0.80, low_f=320), -2.5,
     "Bright ringing blade clash with a long shimmering ring around 1.25 kHz."),
    ("parry_clang_02", make_parry(606, base=1500, ring=0.22, dur=0.70, low_f=380), -2.5,
     "Higher, tighter parry ring around 1.5 kHz."),
    ("parry_clang_03", add_scrape(make_parry(1503, base=1120, ring=0.24, dur=0.78, low_f=340),
     1603, 0.012, 0.09, 2800, 7500, 0.22), -2.5,
     "Deflection around 1.1 kHz followed by a short bright blade scrape."),
    ("parry_clang_04", add_scrape(make_parry(1504, base=1720, ring=0.30, dur=0.85, low_f=420),
     1604, 0.020, 0.06, 3500, 8500, 0.14), -2.5,
     "High, glassy steel ring around 1.7 kHz with a light spark."),
]
for name, x, pk, desc in parries:
    add(name, sos_filt(x, "highpass", 350, 4), pk, desc, fout=0.06)

add("katana_whiff_01", make_whiff(1701, 0.17, [2200, 1700, 1000]), -10.0,
    "Thin, dry miss whoosh sweeping downward.", fin=0.003, fout=0.015)
add("katana_whiff_02", make_whiff(1702, 0.14, [1800, 2600, 1500], peak_at=0.35, cutoff=4800), -10.5,
    "Quick, thin miss whoosh for a fast swing.", fin=0.003, fout=0.015)
add("katana_whiff_03", make_whiff(1703, 0.21, [1100, 1600, 2100], peak_at=0.45, cutoff=3800), -10.0,
    "Slightly longer, dull miss whoosh sweeping upward.", fin=0.003, fout=0.015)
add("katana_whiff_04", make_whiff(1704, 0.18, [2800, 2100, 1300, 900], peak_at=0.30, cutoff=4100), -10.5,
    "Short brush-like miss with an early peak and a falling tail.", fin=0.003, fout=0.015)

add("footstep_run_01", make_footstep(1801, 190, True, 0.014,
    [(0.0, 1.0, 1.0), (0.038, 0.48, 1.35)], [500, 2600], 0.145), -14.0,
    "Metal floor: clear heel followed by a softer toe, 38 ms apart.")
add("footstep_run_02", make_footstep(1802, 230, False, 0.012,
    [(0.0, 0.70, 1.30), (0.025, 1.0, 1.0)], [350, 1800], 0.130), -15.0,
    "Composite floor: quick double tap, forefoot first, muted and rounded.")
add("footstep_run_03", make_footstep(1803, 165, True, 0.017,
    [(0.0, 1.0, 1.0), (0.052, 0.35, 1.55)], [700, 3000], 0.160), -14.5,
    "Metal floor: lower heel with a faint damped plate tone and a late, light toe.")
add("footstep_run_04", make_footstep(1804, 275, False, 0.010,
    [(0.0, 1.0, 1.0), (0.018, 0.55, 0.82)], [900, 2300], 0.120), -15.5,
    "Composite floor: short, higher toe-led step with a close second contact.")

add("sprint_whoosh_01", make_sprint(1901, 0.38, [350, 1100, 1600, 700], burst=1, peak_at=0.22), -7.0,
    "Sprint start: quick launch puff opening into a rising rush, with a faint tonal sweep.", fin=0.004, fout=0.05)
add("sprint_whoosh_02", make_sprint(1902, 0.55, [500, 900, 1800, 1200, 450], burst=0, peak_at=0.40), -8.0,
    "Smooth air rush that swells and falls away.", fin=0.005, fout=0.06)
add("sprint_whoosh_03", make_sprint(1903, 0.32, [600, 1800, 2400, 1000], burst=2, peak_at=0.18, width=0.6), -7.5,
    "Short, sharper sprint burst with a brighter rush and a faint tonal sweep.", fin=0.004, fout=0.05)
add("sprint_whoosh_04", make_sprint(1904, 0.62, [1600, 1200, 750, 400], burst=0, peak_at=0.32, width=0.85), -8.5,
    "Broader, softer air rush descending as it passes.", fin=0.005, fout=0.06)

if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(out, exist_ok=True)
    rows = []
    for name, (x, pk, desc, fin, fout) in sounds.items():
        if name.startswith("katana_whiff"):
            # Remove any low-frequency residue from filtering before final fade.
            x = sos_filt(x, "highpass", 450, 4)
        y = smooth_finish(x, pk, fin=fin, fout=fout)
        filename = name + ".wav"
        sf.write(os.path.join(out, filename), y, SR, subtype="PCM_24")
        rows.append(f"| {filename} | {len(y) / SR:.3f} s | {desc} | procedural, generated by make_sfx_2027-01-01.py, original work |")
    readme = """# Combat and movement placeholder SFX — 2027-01-01

20 original procedural sounds, four variations in each category. All files are 48 kHz, 24-bit PCM, mono WAV. No third-party samples or voices were used. Created on 2027-01-01 (Eastern).

| File | Duration | Description | Source / license |
| --- | --- | --- | --- |
""" + "\n".join(rows) + """

## Regeneration
Use Python 3 with numpy, scipy and soundfile:
`/workspace/jam-audio/sfx/.venv/bin/python make_sfx_2027-01-01.py`
The script is standalone and writes into its own folder unless another output folder is passed as the first argument. Seeded noise makes regeneration repeatable.

## Suggested use
- **Hits:** play `katana_hit_*` on hit confirmation, at the start of hit-stop, through SFX_Hit. The bass includes harmonics so it still reads on small speakers.
- **Misses:** play `katana_whiff_*` through SFX_Miss if the swing ends its active frames without a hit. They are quieter and have no deep bass.
- **Parries:** play `parry_clang_*` on parry confirmation through SFX_Hit.
- **Movement:** play `footstep_run_*` at each foot contact and `sprint_whoosh_*` when sprinting starts. Route both to a separate movement or world SFX group.
- Randomize within each category without immediately repeating the same file. Suggested pitch variation: 0.95–1.05 for hits and parries, 0.94–1.06 for whiffs, 0.96–1.04 for footsteps. Volume variation: about 0.9–1.0 of the file level.
- Levels are baked in per category: footsteps peak at -14 to -15.5 dBFS, whiffs at -10 to -10.5 dBFS, sprint whooshes at -7 to -8.5 dBFS, parries at -2.5 dBFS and hits at -1.5 dBFS. Do not normalize footsteps up to the level of the hits.
- Unity import: Force To Mono, Decompress On Load, Preload Audio Data.

The Unity mixer and music-ducking details remain as described in `/workspace/jam-audio/sfx/proto/README.md`. These are placeholder sounds awaiting a listening pass in game.
"""
    with open(os.path.join(out, "README.md"), "w") as fh:
        fh.write(readme)
    print(f"Wrote {len(sounds)} WAV files and README.md to {out}")
