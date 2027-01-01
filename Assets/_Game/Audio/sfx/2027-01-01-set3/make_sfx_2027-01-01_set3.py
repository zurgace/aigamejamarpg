#!/usr/bin/env python3
"""Original procedural boss, player, traversal and UI SFX set 3, 2027-01-01.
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
        if pos < len(n) - 12:
            # short filtered burst instead of a single-sample impulse (which clicks)
            burst = rng.standard_normal(10) * np.hanning(10)
            n[pos:pos + 10] += rng.uniform(1.5, 3.0) * rng.choice([-1, 1]) * burst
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

# ---------------------------------------------------------------- set 2 helpers
def S(t):
    return int(round(t * SR))

def buf(dur):
    return np.zeros(S(dur))

def mix(dst, x, at=0.0, gain=1.0):
    place(dst, gain * unit(x), at)
    return dst

def cplace(dst, x, at=0.0, gain=1.0):
    """Add a sound to a loop, wrapping its tail back to the beginning."""
    idx = (S(at) + np.arange(len(x))) % len(dst)
    np.add.at(dst, idx, gain * x)
    return dst

def noise(rng, dur, lo, hi, attack=0.001, decay=0.03):
    t = t_axis(dur)
    x = sos_filt(rng.standard_normal(len(t)), "bandpass", [lo, hi], 3)
    return fade_edges(unit(x) * env_ad(t, attack, decay), fin=0.0003, fout=min(0.01, dur / 4))

def tone(dur, freqs, attack=0.002, decay=0.1, harmonics=(1.0,), vib=0.0):
    """Oscillator following an exponential glide through the given frequencies."""
    t = t_axis(dur)
    u = np.linspace(0, 1, len(t))
    f = np.exp(np.interp(u, np.linspace(0, 1, len(freqs)), np.log(freqs)))
    if vib:
        f = f * (1 + vib * np.sin(2 * np.pi * 31 * t))
    ph = 2 * np.pi * np.cumsum(f) / SR
    x = sum(a * np.sin((k + 1) * ph) for k, a in enumerate(harmonics))
    return fade_edges(x * env_ad(t, attack, decay), fin=0.0003, fout=min(0.015, dur / 4))

def ring(rng, dur, base, decay=0.15, glass=False):
    ratios = [1.0, 1.73, 2.41, 3.17, 4.29] if glass else [1.0, 1.51, 2.13, 2.76, 3.62]
    amps = [1.0, 0.7, 0.5, 0.32, 0.2]
    r, dd, aa = [], [], []
    for ratio, a in zip(ratios, amps):
        if base * ratio < 18000:
            r.append(ratio); dd.append(decay / (1 + 0.25 * len(dd))); aa.append(a)
    x = metal_clang(rng, dur, base, r, dd, aa, shimmer=0.002)
    return fade_edges(x, fout=min(0.02, dur / 4))

def sparks(rng, dur, count, decay=0.3):
    out = buf(dur)
    for _ in range(count):
        at = min(rng.exponential(decay), max(0.0, dur - 0.015))
        d = rng.uniform(0.004, 0.014)
        lo = rng.uniform(2200, 4500)
        g = rng.uniform(0.2, 1.0) * np.exp(-at / (decay * 2.0))
        mix(out, noise(rng, d, lo, min(lo * 2.8, 16000), attack=0.0003, decay=d / 3), at, g)
    return out

def tail_reverb(x, rng, dur, decay=0.35, amount=0.25, cutoff=4500):
    """Add a synthetic diffuse tail and extend the sound to dur."""
    out = buf(dur)
    place(out, x, 0)
    ir_t = t_axis(min(dur, decay * 5))
    ir = rng.standard_normal(len(ir_t)) * np.exp(-ir_t / decay)
    ir = sos_filt(ir, "lowpass", cutoff, 2)
    ir = sos_filt(ir, "highpass", 180, 2)
    ir[:S(0.012)] *= np.linspace(0, 1, S(0.012))
    ir /= np.sqrt(np.sum(ir ** 2)) + 1e-12
    wet = signal.fftconvolve(out, ir)[:len(out)]
    return out + amount * wet

def glide(x):
    return np.tanh(1.5 * x) / np.tanh(1.5)

def bass(dur, start, end, decay, hold=0.08, drive=2.8):
    return unit(sub_drop(dur, start, end, glide=0.055, attack=0.003, decay=decay,
                         hold=hold, drive=drive, harm=(0.42, 0.30, 0.16)))

# ---------------------------------------------------------------- combat
def posture_break(seed, glassy=True):
    rng = np.random.default_rng(seed)
    dur = 1.15
    out = buf(dur)
    mix(out, blade_transient(rng, decay=0.006, hp=1200), 0, 0.85)
    mix(out, bass(dur, 100, 43 if glassy else 48, 0.18, hold=0.09), 0, 1.0)
    mix(out, mid_crunch(rng, 0.35, 400, 5500, decay=0.055, drive=5, crackles=14, crackle_span=0.12), 0, 0.7)
    mix(out, ring(rng, dur, 680 if glassy else 540, 0.25), 0, 0.42)
    for i in range(16 if glassy else 10):
        at = 0.004 + (i / 16) ** 1.7 * 0.30 + rng.uniform(0, 0.018)
        f = rng.uniform(1800, 5200) if glassy else rng.uniform(900, 2800)
        mix(out, ring(rng, 0.28, f, rng.uniform(0.025, 0.09), glass=glassy), at,
            rng.uniform(0.12, 0.30) * (1 - 0.5 * at / 0.35))
    mix(out, low_punch(0.25, 125, 0.06, 3.5), 0, 0.45)
    return tail_reverb(glide(out), rng, dur, decay=0.25, amount=0.20, cutoff=6500)

def deathblow(seed, double=False):
    rng = np.random.default_rng(seed)
    dur = 1.85
    out = buf(dur)
    hit = make_hit(seed + 10, base=900 if not double else 1040, sub_start=100,
                   sub_end=45 if not double else 49, sub_decay=0.20, sub_hold=0.12,
                   crunch_hi=3600, clang_scale=1.5, dur=1.1, drive=3.2, punch_f=135,
                   sub_len=1.1, clang_gain=0.8, crunch_gain=0.9)
    # Use the prototype's upper layers and a single phase-coherent, stronger bass.
    upper = sos_filt(hit, "highpass", 220, 4)
    mix(out, upper, 0, 0.85)
    if double:
        hit2 = make_hit(seed + 20, base=1250, sub_start=90, sub_end=42, sub_decay=0.24,
                        sub_hold=0.10, crunch_hi=4200, clang_scale=1.3, dur=1.0,
                        drive=3.0, punch_f=120, sub_len=1.0)
        mix(out, sos_filt(hit2, "highpass", 220, 4), 0.085, 0.65)
    t = t_axis(1.70)
    fend = 41.2 if not double else 43.0
    f = fend + 45 * np.exp(-t / 0.045)
    ph = 2 * np.pi * np.cumsum(f) / SR
    e = env_ad(t, 0.002, 0.40) * np.exp(np.clip(t - 0.002, 0, 0.178) / 0.40)
    low = np.sin(ph) * e
    sat = np.tanh(2.6 * np.sin(ph)) * e
    extra = 0.65 * low + 0.35 * sat + (0.22 * np.sin(2 * ph) + 0.12 * np.sin(3 * ph)) * e
    mix(out, fade_edges(extra, fout=0.2), 0, 1.25)
    mix(out, mid_crunch(rng, 0.4, 300, 3200, decay=0.065, drive=5, crackles=12, crackle_span=0.1), 0, 0.45)
    mix(out, ring(rng, dur, 1318.5 if not double else 1174.7, 0.42, glass=True), 0.008, 0.25)
    mix(out, sparks(rng, 0.65, 18, 0.16), 0.02, 0.30)
    out = tail_reverb(out, rng, dur, decay=0.42, amount=0.38, cutoff=3800)
    out = sos_filt(out, "highpass", 28, 2)
    # Soft saturation increases density while preserving the impact.
    return np.tanh(2.8 * unit(out)) / np.tanh(2.8)

# ---------------------------------------------------------------- movement
def dash(seed, air=False, variant=0):
    rng = np.random.default_rng(seed)
    dur = (0.26 if variant == 0 else 0.29) if air else (0.28 if variant == 0 else 0.31)
    out = buf(dur)
    t = t_axis(dur)
    centers = ([1800, 4200, 2800, 1400] if variant == 0 else [2400, 5000, 3200, 1800]) if air else \
              ([900, 2400, 1300, 550] if variant == 0 else [1200, 2800, 1100, 650])
    air_layer = sweep_air(rng, dur, centers, width=0.65)
    out += 0.85 * unit(air_layer * env_ad(t, 0.008 if not air else 0.012, 0.065 if not air else 0.075))
    mix(out, noise(rng, 0.06, 1500 if air else 700, 9000 if air else 6500, 0.001, 0.012), 0, 0.40)
    if air:
        mix(out, tone(dur, [900, 1500, 1100] if variant == 0 else [1100, 1750, 1250],
                      attack=0.015, decay=0.07, harmonics=(1.0, 0.2)), 0, 0.10)
        out = sos_filt(out, "highpass", 550, 3)
    else:
        mix(out, tone(0.16, [190, 105, 85], attack=0.003, decay=0.04, harmonics=(1.0, 0.35)), 0, 0.55)
        mix(out, noise(rng, 0.18, 200, 900, 0.003, 0.045), 0, 0.35)
        out = sos_filt(out, "highpass", 75, 2)
    return sos_filt(out, "lowpass", 10000, 2)

def periodic_noise(rng, n, shape):
    """Exactly periodic filtered noise, built in the frequency domain."""
    f = np.fft.rfftfreq(n, 1 / SR)
    z = rng.standard_normal(len(f)) + 1j * rng.standard_normal(len(f))
    z *= shape(np.maximum(f, 1.0))
    z[0] = 0
    z[-1] = z[-1].real
    x = np.fft.irfft(z, n=n)
    return x / (np.std(x) + 1e-12)

def band_shape(lo, hi):
    def shape(f):
        return 1 / np.sqrt((1 + (lo / f) ** 6) * (1 + (f / hi) ** 6))
    return shape

def wall_run():
    rng = np.random.default_rng(3101)
    dur = 2.0
    n = S(dur)
    t = np.arange(n) / SR
    air = periodic_noise(rng, n, band_shape(350, 3200))
    air *= 0.8 + 0.12 * np.sin(2 * np.pi * t / dur) + 0.08 * np.cos(2 * np.pi * 2 * t / dur)
    out = 0.13 * air
    # Ten steps in 2 seconds: five steps per second.
    for i in range(10):
        base = (205 if i % 2 == 0 else 235) * rng.uniform(0.95, 1.05)
        st = make_footstep(3110 + i, base, True, 0.011,
                           [(0, 1.0, 1.0), (0.027, 0.35, 1.4)], [550, 2800], 0.12)
        st = fade_edges(st, fin=0.001, fout=0.025)
        at = 0.05 + i * 0.2 + rng.uniform(-0.004, 0.004)
        cplace(out, unit(st), at, 0.65 * (1.0 if i % 2 == 0 else 0.85))
    # Start the loop midway between steps, at a low-amplitude upward zero crossing.
    candidates = range(S(0.14), S(0.19))
    best = min(candidates, key=lambda c: abs(out[c]) + abs(out[c] - out[c - 1]) + abs(out[c - 1]))
    return np.roll(out, -best)

def rail_loop():
    rng = np.random.default_rng(3201)
    dur = 2.0
    n = S(dur)
    t = np.arange(n) / SR
    def shape(f):
        s = band_shape(250, 8500)(f) * 0.35
        for c, w, a in [(480, 45, 1.4), (920, 80, 1.2), (1570, 130, 1.5),
                        (2640, 220, 1.3), (4100, 450, 0.8)]:
            s += a * np.exp(-0.5 * ((f - c) / w) ** 2)
        return s
    friction = periodic_noise(rng, n, shape)
    mod = 0.78 + 0.10 * np.sin(2 * np.pi * 12 * t) + 0.07 * np.sin(2 * np.pi * 1.5 * t) \
          + 0.05 * np.cos(2 * np.pi * 23.5 * t)
    out = 0.20 * friction * mod
    # Integer numbers of cycles per loop for every tonal component.
    hum = np.zeros(n)
    for f, a in [(156, 0.10), (312, 0.07), (624, 0.06), (1248.5, 0.045), (2180, 0.025)]:
        hum += a * np.sin(2 * np.pi * f * t + rng.uniform(0, 2 * np.pi))
    out += hum * (0.75 + 0.25 * np.sin(2 * np.pi * 3 * t))
    for _ in range(65):
        d = rng.uniform(0.004, 0.025)
        lo = rng.uniform(2500, 5000)
        p = noise(rng, d, lo, 13000, 0.0003, d / 3)
        cplace(out, unit(p), rng.uniform(0, dur), rng.uniform(0.08, 0.38))
        if rng.random() < 0.25:
            cplace(out, unit(ring(rng, 0.12, rng.uniform(3000, 6000), 0.025, glass=True)),
                   rng.uniform(0, dur), 0.06)
    # Rotate so the boundary falls in a relatively quiet patch near zero.
    size = S(0.01)
    candidates = np.flatnonzero(np.diff(np.signbit(out))) + 1
    best = None
    for c in candidates[::3]:
        win = out[np.arange(c - size, c + size) % n]
        score = np.mean(win ** 2) + 4 * out[c] ** 2 + 8 * out[c - 1] ** 2 + 8 * (out[c] - out[c - 1]) ** 2
        if best is None or score < best[0]:
            best = (score, c)
    return np.roll(out, -int(best[1]))

def rail_start():
    rng = np.random.default_rng(3202)
    dur = 0.38
    out = buf(dur)
    mix(out, noise(rng, 0.04, 1200, 7000, 0.0005, 0.006), 0, 0.45)
    mix(out, ring(rng, 0.20, 820, 0.045), 0, 0.40)
    mix(out, ring(rng, 0.30, 610, 0.075), 0.055, 0.65)
    mix(out, tone(0.15, [210, 130], 0.001, 0.035, (1, 0.4)), 0.055, 0.65)
    loop = rail_loop()
    seg = loop[:S(0.30)].copy()
    tt = np.arange(len(seg)) / SR
    env = np.clip(tt / 0.06, 0, 1)
    mix(out, seg * env, 0.075, 0.48)
    mix(out, sparks(rng, 0.22, 9, 0.07), 0.065, 0.35)
    return out

def rail_stop():
    rng = np.random.default_rng(3203)
    dur = 0.36
    out = buf(dur)
    loop = rail_loop()
    seg = loop[-S(0.16):].copy()
    seg *= np.linspace(1, 0, len(seg)) ** 1.5
    mix(out, seg, 0, 0.55)
    mix(out, noise(rng, 0.05, 1000, 6500, 0.001, 0.008), 0.025, 0.45)
    mix(out, ring(rng, 0.28, 1050, 0.055), 0.027, 0.48)
    mix(out, tone(0.16, [480, 300, 260], 0.003, 0.04, (1, 0.3)), 0.03, 0.22)
    mix(out, noise(rng, 0.25, 500, 3000, 0.015, 0.06), 0.04, 0.28)
    return out

def landing(seed, heavy=False):
    rng = np.random.default_rng(seed)
    dur = (0.75 if heavy else 0.24)
    out = buf(dur)
    pitch = rng.uniform(0.94, 1.06)
    if heavy:
        mix(out, bass(dur, 90 * pitch, 48 * pitch, 0.12, hold=0.035, drive=2.2), 0, 0.90)
        mix(out, noise(rng, 0.35, 150, 1800, 0.002, 0.055), 0, 0.65)
        mix(out, ring(rng, 0.65, 180 * pitch, 0.12), 0, 0.25)
        mix(out, contact(rng, 210 * pitch, 0.018, True, [400, 2400]), 0.035, 0.35)
        for i in range(4):
            mix(out, ring(rng, 0.12, rng.uniform(900, 2200), 0.025), 0.07 + i * rng.uniform(0.035, 0.065), 0.10)
        return glide(out)
    mix(out, tone(dur, [180 * pitch, 115 * pitch, 100 * pitch], 0.002, 0.035, (1, 0.25)), 0, 0.75)
    mix(out, noise(rng, dur, 300, 2600, 0.002, 0.030), 0, 0.55)
    mix(out, contact(rng, 240 * pitch, 0.012, True, [500, 2200]), 0.022, 0.40)
    return sos_filt(out, "highpass", 85, 2)

# ---------------------------------------------------------------- robot enemy
def servo(rng, dur, f0, f1):
    t = t_axis(dur)
    x = tone(dur, [f0, f1, (f0 + f1) * 0.5], attack=0.012, decay=dur * 0.65,
             harmonics=(1.0, 0.65, 0.45, 0.30, 0.20, 0.12))
    x *= 0.75 + 0.25 * np.sin(2 * np.pi * rng.uniform(45, 75) * t)
    x = sos_filt(x, "bandpass", [300, 3500], 2)
    return fade_edges(x, fin=0.005, fout=0.03)

def robot_hit(seed, i):
    rng = np.random.default_rng(seed)
    dur = 0.65
    out = buf(dur)
    bases = [820, 940, 760]
    ends = [51, 56, 47]
    hit = make_hit(seed + 1, base=bases[i], sub_start=95, sub_end=ends[i],
                   sub_decay=0.11, sub_hold=0.05, crunch_hi=3000 + 400 * i,
                   clang_scale=0.8, dur=dur, punch_f=145 + 10 * i)
    mix(out, hit, 0, 0.9)
    mix(out, ring(rng, 0.30, [620, 740, 560][i], 0.055), 0, 0.40)
    mix(out, servo(rng, 0.24, [420, 520, 360][i], [250, 330, 280][i]), 0.035, 0.48)
    mix(out, sparks(rng, 0.25, 7, 0.06), 0.01, 0.30)
    return np.tanh(1.8 * unit(out)) / np.tanh(1.8)

def robot_destroy(seed, i):
    rng = np.random.default_rng(seed)
    dur = 1.65 if i == 0 else 1.50
    out = buf(dur)
    mix(out, make_hit(seed + 1, base=780 + 100 * i, sub_start=100, sub_end=46 + 4 * i,
                      sub_decay=0.16, sub_hold=0.07, crunch_hi=3500, clang_scale=1.1,
                      dur=0.8, drive=3, sub_len=0.8), 0, 0.85)
    mix(out, noise(rng, 0.7, 200, 3000, 0.002, 0.13), 0.01, 0.50)
    # Electronic power-down: a descending harmonic oscillator, not a voice.
    wd = 0.85 if i == 0 else 0.70
    t = t_axis(wd)
    f0 = 1500 if i == 0 else 1150
    x = tone(wd, [f0, f0 * 0.65, f0 * 0.32, 110, 55], attack=0.015, decay=0.55,
             harmonics=(1.0, 0.45, 0.28, 0.15), vib=0.025)
    stutter = 0.78 + 0.22 * np.sin(2 * np.pi * (18 * t - 5 * t ** 2))
    mix(out, x * stutter, 0.06, 0.32)
    mix(out, servo(rng, 0.30, 380, 180), 0.05, 0.15)
    mix(out, sparks(rng, 1.2, 55, 0.32), 0.015, 0.48)
    for k in range(11 if i == 0 else 9):
        at = 0.22 + k * rng.uniform(0.045, 0.075) + rng.uniform(0, 0.03)
        gain = rng.uniform(0.12, 0.30) * (1 - 0.55 * at / dur)
        mix(out, ring(rng, 0.20, rng.uniform(650, 2600), rng.uniform(0.02, 0.06)), at, gain)
        mix(out, noise(rng, 0.06, 300, 3000, 0.001, 0.012), at, gain * 0.7)
    return tail_reverb(glide(out), rng, dur, decay=0.28, amount=0.20)

# ---------------------------------------------------------------- pickup and UI
def bell(dur, f, decay=0.18):
    t = t_axis(dur)
    x = np.zeros(len(t))
    for ratio, a, d in [(1, 1, 1), (2, 0.32, 0.65), (2.76, 0.22, 0.45), (4.07, 0.10, 0.25)]:
        x += a * np.sin(2 * np.pi * f * ratio * t) * env_ad(t, 0.0015, decay * d)
    return fade_edges(x, fin=0.0005, fout=0.025)

def scrap(seed, i):
    rng = np.random.default_rng(seed)
    dur = 0.55
    out = buf(dur)
    sequences = [
        [(0, 1318.51), (0.065, 1975.53)],
        [(0, 1174.66), (0.05, 1479.98), (0.105, 1760.0)],
        [(0, 1567.98), (0.075, 2093.00)],
    ][i]
    for k in range(2):
        mix(out, ring(rng, 0.12, rng.uniform(2200, 3400), 0.018, glass=True), k * 0.025, 0.22)
    for k, (at, f) in enumerate(sequences):
        mix(out, bell(dur - at, f, 0.13), at, 0.65 if k == 0 else 0.85)
    return out

def ui(notes, spacing, dur, decay=0.035):
    out = buf(dur)
    for k, f in enumerate(notes):
        at = k * spacing
        d = dur - at
        t = t_axis(d)
        x = (np.sin(2 * np.pi * f * t) + 0.18 * np.sin(2 * np.pi * 2 * f * t)) * env_ad(t, 0.003, decay)
        place(out, fade_edges(x, fin=0.001, fout=0.015), at)
    return out

# ---------------------------------------------------------------- set 3 helpers
def S(t):
    return int(round(t * SR))

def buf(dur):
    return np.zeros(S(dur))

def mix(dst, x, at=0.0, gain=1.0):
    place(dst, gain * unit(x), at)
    return dst

def cplace(dst, x, at=0.0, gain=1.0):
    idx = (S(at) + np.arange(len(x))) % len(dst)
    np.add.at(dst, idx, gain * x)
    return dst

def noise(rng, dur, lo, hi, attack=0.001, decay=0.03):
    t = t_axis(dur)
    x = sos_filt(rng.standard_normal(len(t)), "bandpass", [lo, hi], 3)
    return fade_edges(unit(x) * env_ad(t, attack, decay), fin=0.0003, fout=min(0.01, dur / 4))

def tone(dur, freqs, attack=0.002, decay=0.1, harmonics=(1.0,), vib=0.0):
    t = t_axis(dur)
    u = np.linspace(0, 1, len(t))
    f = np.exp(np.interp(u, np.linspace(0, 1, len(freqs)), np.log(freqs)))
    if vib:
        f = f * (1 + vib * np.sin(2 * np.pi * 31 * t))
    ph = 2 * np.pi * np.cumsum(f) / SR
    x = sum(a * np.sin((k + 1) * ph) for k, a in enumerate(harmonics))
    return fade_edges(x * env_ad(t, attack, decay), fin=0.0003, fout=min(0.015, dur / 4))

def ring(rng, dur, base, decay=0.15, glass=False):
    ratios = [1.0, 1.73, 2.41, 3.17, 4.29] if glass else [1.0, 1.51, 2.13, 2.76, 3.62]
    amps = [1.0, 0.7, 0.5, 0.32, 0.2]
    r, dd, aa = [], [], []
    for ratio, a in zip(ratios, amps):
        if base * ratio < 18000:
            r.append(ratio); dd.append(decay / (1 + 0.25 * len(dd))); aa.append(a)
    x = metal_clang(rng, dur, base, r, dd, aa, shimmer=0.002)
    return fade_edges(x, fout=min(0.02, dur / 4))

def sparks(rng, dur, count, decay=0.3):
    out = buf(dur)
    for _ in range(count):
        at = min(rng.exponential(decay), max(0.0, dur - 0.015))
        d = rng.uniform(0.004, 0.014)
        lo = rng.uniform(2200, 4500)
        g = rng.uniform(0.2, 1.0) * np.exp(-at / (decay * 2.0))
        mix(out, noise(rng, d, lo, min(lo * 2.8, 16000), attack=0.0003, decay=d / 3), at, g)
    return out

def tail_reverb(x, rng, dur, decay=0.35, amount=0.25, cutoff=4500):
    out = buf(dur)
    place(out, x, 0)
    ir_t = t_axis(min(dur, decay * 5))
    ir = rng.standard_normal(len(ir_t)) * np.exp(-ir_t / decay)
    ir = sos_filt(ir, "lowpass", cutoff, 2)
    ir = sos_filt(ir, "highpass", 180, 2)
    ir[:S(0.012)] *= np.linspace(0, 1, S(0.012))
    ir /= np.sqrt(np.sum(ir ** 2)) + 1e-12
    wet = signal.fftconvolve(out, ir)[:len(out)]
    return out + amount * wet

def bass(dur, start, end, decay, hold=0.08, drive=2.8):
    return unit(sub_drop(dur, start, end, glide=0.055, attack=0.003, decay=decay,
                         hold=hold, drive=drive, harm=(0.42, 0.30, 0.16)))

def bell(dur, f, decay=0.18, ratios=((1, 1, 1), (2, 0.32, 0.65), (2.76, 0.22, 0.45), (4.07, 0.10, 0.25))):
    t = t_axis(dur)
    x = np.zeros(len(t))
    for ratio, a, d in ratios:
        if f * ratio < 19000:
            x += a * np.sin(2 * np.pi * f * ratio * t) * env_ad(t, 0.0015, decay * d)
    return fade_edges(x, fin=0.0005, fout=0.025)

def glide_tone(dur, f_from, f_to, attack, decay, harmonics=(1.0,), curve=1.0):
    """Tone gliding exponentially from f_from to f_to over the whole duration."""
    t = t_axis(dur)
    u = (t / max(dur, 1e-6)) ** curve
    f = f_from * (f_to / f_from) ** u
    ph = 2 * np.pi * np.cumsum(f) / SR
    x = sum(a * np.sin((k + 1) * ph) for k, a in enumerate(harmonics))
    return fade_edges(x * env_ad(t, attack, decay), fin=0.0005, fout=min(0.03, dur / 4))

def swell_env(t, dur, peak_at):
    u = t / dur
    rise = np.sin(0.5 * np.pi * np.clip(u / peak_at, 0, 1)) ** 1.5
    fall = np.sin(0.5 * np.pi * np.clip((1 - u) / (1 - peak_at), 0, 1)) ** 1.8
    return np.where(u < peak_at, rise, fall)

E4, G4, B4, E5, FS5, G5, B5, E6, B6, E7 = [440 * 2 ** ((m - 69) / 12) for m in [64, 67, 71, 76, 78, 79, 83, 88, 95, 100]]

# ---------------------------------------------------------------- telegraphs
def telegraph_white(seed, variant):
    """Bright, clean rising bell chime: 'parry this'."""
    rng = np.random.default_rng(seed)
    dur = 0.36
    out = buf(dur)
    if variant == 0:
        mix(out, bell(0.30, E6, 0.10, ((1, 1, 1), (2.0, 0.25, 0.6), (3.0, 0.08, 0.4))), 0, 0.8)
        mix(out, bell(0.26, B6, 0.10, ((1, 1, 1), (2.0, 0.2, 0.6))), 0.07, 1.0)
    else:
        mix(out, bell(0.30, G5 * 2, 0.10, ((1, 1, 1), (2.0, 0.25, 0.6))), 0, 0.8)
        mix(out, bell(0.26, E7, 0.09, ((1, 1, 1), (2.0, 0.18, 0.6))), 0.065, 1.0)
    mix(out, noise(rng, 0.02, 5000, 12000, 0.0005, 0.004), 0, 0.12)
    return sos_filt(out, "highpass", 600, 3)

def telegraph_white_long(seed):
    """Long rising tone for delayed cuts (Blade combo 3, final thrust)."""
    rng = np.random.default_rng(seed)
    dur = 0.62
    t = t_axis(dur)
    out = buf(dur)
    rise = glide_tone(0.46, E6, B6, 0.03, 0.40, (1.0, 0.25, 0.08))
    rise *= 0.6 + 0.4 * np.linspace(0, 1, len(rise))
    mix(out, rise, 0, 0.7)
    mix(out, bell(0.16, B6 * 1.0, 0.05), 0.46, 0.8)
    mix(out, noise(rng, 0.02, 6000, 13000, 0.0005, 0.004), 0.46, 0.08)
    return sos_filt(out, "highpass", 600, 3)

def telegraph_red(seed, variant):
    """Low, harsh two-note alarm with a buzz: 'dodge or jump'."""
    rng = np.random.default_rng(seed)
    dur = 0.52
    out = buf(dur)
    f1, f2 = (311.13, 233.08) if variant == 0 else (293.66, 220.00)
    h = (1.0, 0.7, 0.5, 0.35, 0.25, 0.18, 0.12)
    a = tone(0.17, [f1], 0.004, 0.16, h)
    b = tone(0.30, [f2], 0.004, 0.22, h)
    # tremolo buzz
    ta = t_axis(len(a) / SR); tb = t_axis(len(b) / SR)
    a = a * (0.8 + 0.2 * np.sign(np.sin(2 * np.pi * 38 * ta)))
    b = b * (0.8 + 0.2 * np.sign(np.sin(2 * np.pi * 34 * tb)))
    mix(out, a, 0, 0.9)
    mix(out, b, 0.19, 1.0)
    mix(out, noise(rng, 0.03, 1500, 5000, 0.0005, 0.006), 0, 0.25)
    mix(out, noise(rng, 0.03, 1500, 5000, 0.0005, 0.006), 0.19, 0.25)
    out = sos_filt(out, "highpass", 150, 3)
    return np.tanh(1.6 * unit(out)) / np.tanh(1.6)

# ---------------------------------------------------------------- glaive swings
def glaive_swing(seed, variant):
    """Heavier, longer blade whoosh than the katana whiff; no sub."""
    rng = np.random.default_rng(seed)
    durs = [0.36, 0.42, 0.33]
    centers = [[500, 900, 1500, 900, 450], [420, 700, 1200, 800, 380], [650, 1100, 1900, 1100, 600]]
    dur = durs[variant]
    t = t_axis(dur)
    x = sweep_air(rng, dur, centers[variant], width=0.6)
    x *= swell_env(t, dur, 0.55 if variant != 2 else 0.45)
    # heavier blade body: a low-mid air band
    body = sweep_air(rng, dur, [c * 0.55 for c in centers[variant]], width=0.5)
    x = x + 0.55 * body * swell_env(t, dur, 0.55)
    # faint blade whistle
    x += 0.05 * glide_tone(dur, centers[variant][0] * 2.2, centers[variant][2] * 1.6, 0.05, dur) * swell_env(t, dur, 0.55)
    x = sos_filt(x, "lowpass", 5200, 3)
    x = sos_filt(x, "highpass", 260, 4)
    return x

# ---------------------------------------------------------------- boss states
def boss_stagger(seed):
    rng = np.random.default_rng(seed)
    dur = 0.95
    out = buf(dur)
    mix(out, noise(rng, 0.05, 800, 4000, 0.0005, 0.01), 0, 0.5)
    mix(out, ring(rng, 0.7, 520, 0.16), 0, 0.55)
    mix(out, ring(rng, 0.6, 780, 0.12), 0.01, 0.3)
    # servo slipping: descending buzz
    sv = tone(0.55, [420, 300, 210], 0.01, 0.35, (1.0, 0.6, 0.4, 0.25, 0.15))
    ts = t_axis(len(sv) / SR)
    sv *= 0.75 + 0.25 * np.sin(2 * np.pi * 42 * ts)
    mix(out, sv, 0.04, 0.35)
    # two stumbling metallic clanks
    mix(out, ring(rng, 0.4, 340, 0.09), 0.22, 0.35)
    mix(out, ring(rng, 0.4, 290, 0.10), 0.41, 0.28)
    mix(out, low_punch(0.2, 120, 0.05, 2.5), 0, 0.35)
    return tail_reverb(out, rng, dur, decay=0.25, amount=0.2)

def deathblow_prompt(seed):
    """Clear rising prompt cue: posture broken, deathblow available."""
    rng = np.random.default_rng(seed)
    dur = 0.85
    out = buf(dur)
    mix(out, bell(0.5, E5, 0.16), 0, 0.7)
    mix(out, bell(0.45, B5, 0.16), 0.09, 0.8)
    mix(out, bell(0.65, E6, 0.24, ((1, 1, 1), (2, 0.3, 0.6), (2.76, 0.15, 0.4))), 0.18, 1.0)
    mix(out, bell(0.6, B6, 0.22), 0.18, 0.35)
    mix(out, noise(rng, 0.03, 4000, 11000, 0.0005, 0.006), 0.18, 0.12)
    mix(out, low_punch(0.2, 130, 0.05, 2.0), 0, 0.2)
    return tail_reverb(out, rng, dur, decay=0.3, amount=0.25, cutoff=6000)

def phase_transition(seed):
    """2.67 s (exactly 8/3 s, 2 bars at 180 BPM) stinger for the Boss #1 non-final deathblow
    plus phase transition, measured from the start of the deathblow (GDD v0.5).
    Timeline inside the file: 0.40 s deathblow impact, 0.90 s lock ends and the transition
    animation starts, 1.333 s bar 2 downbeat, 2.667 s Phase 2 starts."""
    rng = np.random.default_rng(seed)
    n = 128000  # 8/3 s at 48 kHz
    dur = n / SR
    bar = 4.0 / 3.0
    beat = 1.0 / 3.0
    t = t_axis(dur)
    out = np.zeros(n)
    # low tension bed from the deathblow start, kept quiet under the deathblow impact
    bed = sweep_air(rng, dur, [250, 400, 700, 1200, 2000, 2600, 2000], width=0.7)[:n]
    env = np.interp(t, [0, 0.40, 0.90, bar, 2.0, 2.45, dur], [0.05, 0.15, 0.30, 0.55, 0.85, 1.0, 0.0])
    mix(out, bed * env, 0, 0.45)
    # soft pulse on each beat, stronger on bar downbeats
    for k in range(8):
        at = k * beat
        g = 0.30 if k % 4 == 0 else 0.16
        if at < 0.35:
            g *= 0.6
        mix(out, tone(0.25, [E4 / 2, E4 / 2], 0.003, 0.08, (1.0, 0.3)), at, g)
    # deathblow impact accent at 0.40 s: short metallic hit, no sub (the deathblow SFX carries the bass)
    mix(out, ring(rng, 0.5, B5, 0.10), 0.40, 0.22)
    # transition animation from 0.90 s: rising E minor arpeggio on eighth notes (1/6 s)
    notes = [E4, G4, B4, E5, G5, B5, E5, G5, B5]
    for k, f in enumerate(notes):
        at = 0.90 + k / 6.0
        if at < 2.40:
            mix(out, bell(min(0.6, dur - at), f, 0.16), at, 0.30 + 0.03 * k)
    # bar 2 downbeat at 1.333 s: E minor chord accent
    for f, g in [(E4, 0.45), (B4, 0.35), (E5, 0.3)]:
        mix(out, bell(dur - bar, f, 0.30), bar, g)
    # lead-in rise into the Phase 2 downbeat
    rise = glide_tone(0.55, B5, E6, 0.05, 0.5, (1.0, 0.3, 0.1))
    tr = t_axis(len(rise) / SR)
    mix(out, rise * (tr / tr[-1]) ** 1.5, 2.667 - 0.55, 0.35)
    # arrival on the Phase 2 downbeat at 2.667 s: place it 0.22 s before the end so the chord rings and fades out by the end
    arr = 2.667 - 0.22
    for f, g in [(E5, 0.8), (B5, 0.6), (E6, 0.5), (B6, 0.25)]:
        mix(out, bell(dur - arr, f, 0.09), arr, g)
    mix(out, sparks(rng, 0.2, 8, 0.06), arr, 0.12)
    mix(out, low_punch(0.2, 110, 0.05, 2.5), arr, 0.30)
    out = tail_reverb(out, rng, dur, decay=0.25, amount=0.25, cutoff=5000)[:n]
    out = sos_filt(out, "highpass", 70, 2)
    # end exactly at zero over the last 30 ms
    fo = S(0.03)
    out[-fo:] *= np.linspace(1, 0, fo)
    return out

def nameplate_slam(seed):
    """Nameplate slam: heavy metallic plate hit with a short low body and a bright ring. No voice."""
    rng = np.random.default_rng(seed)
    dur = 0.9
    out = buf(dur)
    mix(out, blade_transient(rng, decay=0.003, hp=2500, bright=1.0), 0, 0.6)
    mix(out, noise(rng, 0.08, 300, 2500, 0.0005, 0.015), 0, 0.6)
    mix(out, ring(rng, 0.8, 620, 0.20), 0, 0.7)
    mix(out, ring(rng, 0.7, 930, 0.14), 0, 0.35)
    mix(out, low_punch(0.35, 95, 0.09, 2.8), 0, 0.8)
    mix(out, bass(0.6, 80, 55, 0.12, hold=0.03, drive=2.2), 0, 0.45)
    mix(out, bell(0.6, E6, 0.18), 0.01, 0.18)
    out = tail_reverb(out, rng, dur, decay=0.3, amount=0.25, cutoff=5000)
    return sos_filt(out, "highpass", 40, 2)

def boss_shutdown(seed):
    """Defeat: sparks, descending power-down, armor settling, final dim. No gore. Fits the 2.5 s defeat Timeline."""
    rng = np.random.default_rng(seed)
    dur = 2.5
    out = buf(dur)
    mix(out, sparks(rng, 1.4, 45, 0.35), 0, 0.45)
    # power-down whine falling over ~1.6 s
    wd = 1.7
    wh = tone(wd, [1300, 900, 520, 240, 120], 0.02, 1.2, (1.0, 0.45, 0.25, 0.12), vib=0.02)
    tw = t_axis(wd)
    wh *= 0.8 + 0.2 * np.sin(2 * np.pi * (16 * tw - 3 * tw ** 2))
    mix(out, wh, 0.05, 0.35)
    # servo sag
    mix(out, tone(0.6, [360, 240, 150], 0.02, 0.4, (1.0, 0.6, 0.4, 0.2)), 0.35, 0.2)
    # kneeling / armor settling clanks
    for at, f, g in [(0.9, 420, 0.35), (1.25, 330, 0.3), (1.6, 260, 0.28)]:
        mix(out, ring(rng, 0.5, f, 0.10), at, g)
        mix(out, noise(rng, 0.08, 200, 1500, 0.001, 0.02), at, g * 0.5)
    # glaive lowered to the floor
    mix(out, ring(rng, 0.7, 900, 0.18), 1.85, 0.22)
    # final dim: soft low tone fading
    mix(out, tone(0.6, [110, 90], 0.05, 0.3, (1.0, 0.3)), 1.9, 0.25)
    out = tail_reverb(out, rng, dur, decay=0.4, amount=0.25)
    return sos_filt(out, "highpass", 55, 2)

# ---------------------------------------------------------------- parries, guard, damage
def perfect_parry(seed, variant):
    """Bright, rewarding perfect parry: sharp transient, long glassy ring, rising shimmer."""
    rng = np.random.default_rng(seed)
    dur = 1.15
    out = buf(dur)
    bases = [1500, 1700, 1350, 1900]
    base = bases[variant]
    mix(out, blade_transient(rng, decay=0.0022, hp=4000, bright=1.3), 0, 0.7)
    ratios = [1.0, 2.756, 5.404, 8.933, 13.34]
    r = [x for x in ratios if base * x < 19000]
    dec = [0.42, 0.34, 0.26, 0.18, 0.12][:len(r)]
    amps = [1.0, 0.75, 0.55, 0.4, 0.25][:len(r)]
    cl = metal_clang(rng, dur, base, r, dec, amps, shimmer=0.0025)
    mix(out, cl, 0, 1.0)
    # rising shimmer: bell chord E6 B6 E7 staggered
    for k, f in enumerate([E6, B6, E7]):
        mix(out, bell(dur - 0.02 * k, f, 0.30), 0.02 * k, 0.28 - 0.05 * k)
    mix(out, sparks(rng, 0.25, 8, 0.06), 0, 0.25)
    mix(out, low_punch(0.12, 160, 0.025, 2.0), 0, 0.18)
    out = tail_reverb(out, rng, dur, decay=0.3, amount=0.18, cutoff=8000)
    return sos_filt(out, "highpass", 300, 3)

def guard_block(seed, variant):
    """Dull, solid block: short thud with a muted metallic clack, no ring, no sub."""
    rng = np.random.default_rng(seed)
    dur = 0.32
    out = buf(dur)
    f = [520, 610, 460][variant]
    mix(out, noise(rng, 0.03, 900, 3500, 0.0005, 0.006), 0, 0.5)
    mix(out, ring(rng, 0.25, f, 0.035), 0, 0.6)
    mix(out, ring(rng, 0.2, f * 1.6, 0.02), 0, 0.25)
    mix(out, tone(0.15, [[260, 300, 230][variant], 170], 0.002, 0.035, (1.0, 0.3)), 0, 0.7)
    mix(out, noise(rng, 0.12, 250, 1200, 0.001, 0.03), 0, 0.35)
    out = sos_filt(out, "lowpass", 5000, 3)
    return sos_filt(out, "highpass", 120, 3)

def player_damage(seed, variant):
    """Player takes a hit: dull armor impact with a short low thump, no bright ring."""
    rng = np.random.default_rng(seed)
    dur = 0.5
    out = buf(dur)
    mix(out, noise(rng, 0.04, 500, 2500, 0.0005, 0.008), 0, 0.5)
    mix(out, mid_crunch(rng, 0.2, 250, [2200, 1800, 2600][variant], decay=0.03, drive=3.5, crackles=4), 0, 0.55)
    mix(out, tone(0.25, [[150, 135, 165][variant], 95], 0.002, 0.06, (1.0, 0.35)), 0, 0.8)
    mix(out, bass(0.4, 85, 62, 0.07, hold=0.02, drive=2.0), 0, 0.45)
    mix(out, ring(rng, 0.3, [700, 640, 760][variant], 0.03), 0, 0.18)
    out = sos_filt(out, "lowpass", 6000, 3)
    return out

def heartbeat_loop():
    """Subtle low-HP pulse: two soft thumps per beat at about 75 BPM, 3.2 s = 4 beats."""
    rng = np.random.default_rng(7301)
    dur = 3.2
    n = S(dur)
    out = np.zeros(n)
    def thump(d, f0, f1, decay):
        t = t_axis(d)
        f = f1 + (f0 - f1) * np.exp(-t / 0.03)
        x = np.sin(2 * np.pi * np.cumsum(f) / SR) * env_ad(t, 0.012, decay)
        return fade_edges(x, fin=0.004, fout=0.05)
    beat = 0.8
    for i in range(4):
        at = i * beat
        g = 1.0 if i % 2 == 0 else 0.9
        cplace(out, unit(thump(0.30, 95, 70, 0.07)), at, 0.9 * g)
        cplace(out, unit(thump(0.26, 85, 65, 0.06)), at + 0.26, 0.6 * g)
    # faint filtered breath-like air between beats
    f = np.fft.rfftfreq(n, 1 / SR)
    z = rng.standard_normal(len(f)) + 1j * rng.standard_normal(len(f))
    ff = np.maximum(f, 1)
    z *= 1 / np.sqrt((1 + (300 / ff) ** 6) * (1 + (ff / 1400) ** 6))
    z[0] = 0
    air = np.fft.irfft(z, n=n)
    air /= np.std(air) + 1e-12
    t = np.arange(n) / SR
    air *= 0.5 + 0.5 * np.sin(2 * np.pi * t / dur - np.pi / 2) ** 2
    out += 0.05 * air
    out = sos_filt(out, "highpass", 50, 2)
    return out

def player_death(seed):
    """Player death: heavy dull impact, falling tone, power fading. No voice."""
    rng = np.random.default_rng(seed)
    dur = 1.6
    out = buf(dur)
    mix(out, noise(rng, 0.06, 300, 2000, 0.0005, 0.012), 0, 0.5)
    mix(out, mid_crunch(rng, 0.25, 200, 1800, decay=0.04, drive=3.5, crackles=5), 0, 0.5)
    mix(out, bass(1.2, 90, 48, 0.22, hold=0.08, drive=2.4), 0, 0.9)
    mix(out, tone(1.3, [330, 247, 165, 110], 0.02, 0.7, (1.0, 0.4, 0.2)), 0.08, 0.35)
    mix(out, ring(rng, 0.6, 480, 0.12), 0.02, 0.25)
    mix(out, noise(rng, 0.9, 200, 900, 0.05, 0.3), 0.15, 0.2)
    out = tail_reverb(out, rng, dur, decay=0.45, amount=0.3, cutoff=2500)
    return sos_filt(out, "highpass", 40, 2)

# ---------------------------------------------------------------- traversal and UI
def jump(seed, variant):
    rng = np.random.default_rng(seed)
    dur = 0.24 if variant == 0 else 0.27
    t = t_axis(dur)
    out = buf(dur)
    air = sweep_air(rng, dur, [500, 1100, 1600, 900] if variant == 0 else [600, 1300, 1800, 1000], width=0.6)
    out += air * env_ad(t, 0.012, 0.06)
    mix(out, contact(rng, 200, 0.012, True, [400, 2000]), 0, 0.35)
    out = sos_filt(out, "highpass", 120, 3)
    return out

def wall_jump(seed, variant):
    rng = np.random.default_rng(seed)
    dur = 0.30
    t = t_axis(dur)
    out = buf(dur)
    # kick off the wall: short scrape then push
    mix(out, noise(rng, 0.06, 700, 3000, 0.004, 0.02), 0, 0.45)
    air = sweep_air(rng, dur, [700, 1600, 2200, 1100] if variant == 0 else [800, 1800, 2500, 1300], width=0.6)
    seg = air * env_ad(t, 0.015, 0.07)
    place(out, seg, 0.02)
    mix(out, contact(rng, 230, 0.012, True, [500, 2400]), 0.0, 0.4)
    mix(out, ring(rng, 0.15, 650, 0.03), 0.0, 0.15)
    return sos_filt(out, "highpass", 130, 3)

def mantle(seed):
    rng = np.random.default_rng(seed)
    dur = 0.40
    out = buf(dur)
    # grab, pull up, plant: three soft contacts across the 0.35 s mantle
    mix(out, contact(rng, 260, 0.012, True, [500, 2200]), 0.0, 0.6)
    mix(out, noise(rng, 0.12, 600, 2600, 0.02, 0.04), 0.04, 0.35)
    mix(out, contact(rng, 210, 0.014, True, [400, 2000]), 0.17, 0.5)
    mix(out, noise(rng, 0.10, 500, 2200, 0.02, 0.035), 0.20, 0.3)
    mix(out, contact(rng, 190, 0.015, True, [400, 1800]), 0.33, 0.55)
    return sos_filt(out, "highpass", 110, 3)

def respawn(seed):
    rng = np.random.default_rng(seed)
    dur = 0.9
    out = buf(dur)
    # reverse-like swell into a soft arrival chime
    t = t_axis(0.3)
    sw = sweep_air(rng, 0.3, [400, 900, 1800], width=0.7) * (t / 0.3) ** 2
    mix(out, sw, 0, 0.5)
    mix(out, bell(0.6, E5, 0.2), 0.30, 0.7)
    mix(out, bell(0.55, B5, 0.2), 0.30, 0.5)
    mix(out, contact(rng, 200, 0.014, True, [400, 2000]), 0.30, 0.3)
    return tail_reverb(out, rng, dur, decay=0.25, amount=0.2)

def checkpoint(seed):
    rng = np.random.default_rng(seed)
    dur = 1.1
    out = buf(dur)
    for k, f in enumerate([E5, G5, B5, E6]):
        mix(out, bell(dur - 0.08 * k, f, 0.28), 0.08 * k, 0.7 + 0.08 * k)
    mix(out, bell(0.7, B6, 0.25), 0.24, 0.2)
    return tail_reverb(out, rng, dur, decay=0.35, amount=0.25, cutoff=6000)

def ui_error(seed):
    out = buf(0.26)
    h = (1.0, 0.5, 0.3, 0.15)
    mix(out, tone(0.09, [311.13], 0.003, 0.08, h), 0, 0.9)
    mix(out, tone(0.15, [233.08], 0.003, 0.10, h), 0.10, 1.0)
    return sos_filt(out, "highpass", 150, 2)

# ---------------------------------------------------------------- selected set
sounds = {}
def add(name, x, peak, desc, event, loop=False):
    sounds[name] = (x, peak, desc, event, loop)

add("telegraph_white_01", telegraph_white(8001, 0), -6.0,
    "Bright rising two-note bell chime, E6 to B6, clean and short.",
    "OnTelegraphStarted with white/parryable (Blade combo, Thrust flurry); optional lighter repeat on OnTelegraphFlash")
add("telegraph_white_02", telegraph_white(8002, 1), -6.0,
    "Bright rising two-note bell chime variant, G6 to E7.",
    "OnTelegraphStarted with white/parryable; alternate variant")
add("telegraph_white_long_01", telegraph_white_long(8003), -6.0,
    "Long rising tone from E6 to B6 ending in a short bright ping, for delayed cuts.",
    "OnTelegraphStarted for Blade combo 3 (delayed cut) and Thrust flurry 5 (final thrust)")
add("telegraph_red_01", telegraph_red(8101, 0), -4.0,
    "Low, harsh two-note alarm, E-flat 4 down to A-sharp 3, with a buzzy tremolo.",
    "OnTelegraphStarted with red/unparryable (Dash charge, Low spinning sweep, Leaping overhead cut)")
add("telegraph_red_02", telegraph_red(8102, 1), -4.0,
    "Low, harsh two-note alarm variant, D4 down to A3.",
    "OnTelegraphStarted with red/unparryable; alternate variant")

for i in range(3):
    add(f"glaive_swing_{i+1:02d}", glaive_swing(8201 + i, i), -8.0,
        ["Heavy glaive swing: longer, lower whoosh with a low-mid body.",
         "Heavy glaive swing variant, lowest and longest.",
         "Glaive swing variant, slightly shorter and higher, for quicker follow-up hits."][i],
        "OnHitboxChanged when the boss hitbox is enabled (swing audio)")

add("boss_stagger_01", boss_stagger(8301), -4.0,
    "Metallic clang with a slipping servo buzz and two stumbling clanks.",
    "OnBossStaggered (3 perfect parries in a row, 1.5 s stagger)")
add("deathblow_prompt_01", deathblow_prompt(8401), -5.0,
    "Clear rising three-note prompt chime, E5, B5, E6, with a light shimmer.",
    "OnBossBroken (normal or forced), when the deathblow prompt appears")
add("phase_transition_stinger_01", phase_transition(8501), -4.0,
    "2.667 s (2 bars at 180 BPM) stinger: quiet tension bed and beat pulses from the deathblow start, small metallic accent at the 0.40 s impact, rising E minor arpeggio from 0.90 s, E minor chord on the bar 2 downbeat at 1.333 s, and an arrival chord just before the Phase 2 downbeat at 2.667 s.",
    "OnDeathblowStarted for a non-final deathblow (segment 1); the file covers the deathblow and the transition and ends when Phase 2 starts. Do not play on the final deathblow")
add("nameplate_slam_01", nameplate_slam(9701), -3.0,
    "Nameplate slam: heavy metallic plate hit with a short low body, a bright ring and a light E6 shimmer. No voice.",
    "OnBossNameplate, first intro at 2.67 s (downbeat of bar 3); retry intro shows the nameplate at its start (proposed)")
add("boss_shutdown_01", boss_shutdown(8601), -3.0,
    "Defeat: electrical sparks, descending power-down whine, armor settling clanks as she kneels, glaive set down, soft final dim. No gore.",
    "OnBossShutdown (2.5 s defeat Timeline)")

for i in range(4):
    add(f"perfect_parry_{i+1:02d}", perfect_parry(8701 + i, i), -1.5,
        ["Bright perfect parry: sharp transient, long glassy ring around 1.5 kHz, rising E6-B6-E7 shimmer.",
         "Perfect parry variant with a higher ring around 1.7 kHz.",
         "Perfect parry variant with a fuller ring around 1.35 kHz.",
         "Perfect parry variant with the highest, most glassy ring around 1.9 kHz."][i],
        "Player-side OnParryResolved with result Perfect")

for i in range(3):
    add(f"guard_block_{i+1:02d}", guard_block(8801 + i, i), -5.0,
        ["Dull solid block: short muted metallic clack and low thud.",
         "Guard block variant, slightly higher clack.",
         "Guard block variant, lower and heavier."][i],
        "Player-side OnParryResolved with result Guard")

for i in range(3):
    add(f"player_damage_{i+1:02d}", player_damage(8901 + i, i), -3.0,
        ["Player hit: dull armor impact with a short low thump.",
         "Player hit variant, lower and heavier.",
         "Player hit variant, slightly brighter crunch."][i],
        "Player-side OnParryResolved with result Hit (player takes damage), including red attacks")

add("player_low_hp_loop", heartbeat_loop(), -16.0,
    "Subtle heartbeat: two soft low thumps per beat at about 75 BPM, four beats per loop, with faint air.",
    "Player HP below the low-HP threshold (assumption: 30% of max HP); fade in and loop until healed or dead", True)
add("player_death_01", player_death(9001), -2.5,
    "Player death: heavy dull impact, falling tone and power fading out. No voice.",
    "Player HP reaches 0 (enter Dead)")

add("jump_01", jump(9101, 0), -10.0, "Short jump: light push-off and air.", "Enter JumpRise from ground, coyote jump or double jump")
add("jump_02", jump(9102, 1), -10.0, "Jump variant, slightly higher and longer.", "Enter JumpRise; alternate variant")
add("wall_jump_01", wall_jump(9201, 0), -9.0, "Wall jump: short scrape and kick off the wall, then air.", "Wall jump from WallRun (JumpRise via wall jump)")
add("wall_jump_02", wall_jump(9202, 1), -9.0, "Wall jump variant, brighter kick.", "Wall jump from WallRun; alternate variant")
add("mantle_01", mantle(9301), -10.0, "Mantle: grab, pull-up and plant contacts across about 0.35 s.", "Enter Mantle (automatic ledge grab, 0.35 s)")
add("respawn_01", respawn(9401), -7.0, "Respawn: short rising swell into a soft two-note chime and landing.", "Respawn state completes (fall respawn 0.30 s transition, or checkpoint respawn)")
add("checkpoint_01", checkpoint(9501), -7.0, "Checkpoint: rising four-note chime, E5, G5, B5, E6.", "Checkpoint activated (CP0, CP1, CP2)")
add("ui_error_01", ui_error(9601), -10.0, "UI error: two short falling tones, E-flat 4 to B-flat 3.", "Invalid UI action, e.g. printing without enough scrap (assumption)")

def finish_one_shot(x, peak):
    x = np.asarray(x, dtype=np.float64)
    x = sos_filt(x, "highpass", 25, 2)
    return smooth_finish(x, peak, fin=0.001, fout=min(0.08, len(x) / SR / 5))

if __name__ == "__main__":
    outdir = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(os.path.abspath(__file__))
    os.makedirs(outdir, exist_ok=True)
    rows = []
    script = os.path.basename(__file__)
    for name, (x, peak, desc, event, loop) in sounds.items():
        if name.startswith(("glaive_swing", "telegraph")):
            x = sos_filt(x, "highpass", 250 if name.startswith("glaive") else 150, 3)
        if loop:
            x = x - np.mean(x)
            y = norm_peak(x, peak)
        else:
            y = finish_one_shot(x, peak)
        sf.write(os.path.join(outdir, name + ".wav"), y, SR, subtype="PCM_24")
        rows.append((name + ".wav", len(y) / SR, desc, event, loop, script))
    globals()["ROWS"] = rows
