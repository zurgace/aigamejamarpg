#!/usr/bin/env python3
"""Set 6: original procedural SFX for the MVP flow outside combat, plus infiltrator foley.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SR = 48000
rng = np.random.default_rng(14000)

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
    """Smoothly morph between band-limited noise bands."""
    u = U(d)
    pos = np.linspace(0, 1, len(centers))
    x = np.zeros(N(d))
    for c in centers:
        lo = max(40, c * 2 ** -width)
        hi = min(18000, c * 2 ** width)
    bands = [noise(d, max(40, c * 2 ** -width), min(18000, c * 2 ** width)) for c in centers]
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

# ---------- selection ----------
for i, m in enumerate([76, 71, 79, 72, 74, 83, 78, 76]):
    # E5, B4, G5, C5, D5, B5, F#5, E5; slot 8 also has a distinct upper overtone.
    d = .16 + .01*(i % 3)
    x = np.zeros(N(d))
    t = T(d)
    b = tone(d, m, .006, .045, (1, .18 + .03*(i % 4), .06))
    b *= .85 + .15*np.sin(2*np.pi*(35+3*i)*t + .5)
    put(x, b, 0, .8)
    put(x, tone(.08, m+12 if i == 7 else m+(7 if i % 2 else 12), .004, .018, (1,)), .028, .22)
    put(x, noise(d, 2500, 6500)*ad(d, .004, .018), 0, .035)
    names = ["Lian","Rhea","Astra","Noa","Kaede","Iris","Vela","Mireille"]
    notes = ["E5","B4","G5","C5","D5","B5","F#5","E5"]
    add(f"select_hover_{i+1:02d}", x, -16,
        f"G{i+1} {names[i]}: subtle hologram hover blip on {notes[i]} with a faint upper flicker.",
        f"OnSelectionHover(girlId) (proposed), girl G{i+1}; instead of ui_hover")

d = .95
x = np.zeros(N(d))
put(x, tone(.65, 40, .006, .19, (1, .55, .3, .12), end=40), 0, .48)
put(x, tone(.4, 52, .003, .09, (1,.4,.15)), 0, .35)
put(x, noise(.12, 300, 2200)*ad(.12,.002,.025), 0, .15)
for k, m in enumerate([64, 71, 76, 79]):
    put(x, tone(.75, m, .008, .22, (1,.22,.1,.035)), .025+k*.065, .30 if k < 3 else .22)
put(x, sweep_noise(.65,[700,1800,3200])*swell(.65,.25), 0, .06)
add("select_confirm_01", room(x,.18,.45), -6,
    "Weighty selection confirmation: warm E2 body and a rising E-minor chord with hologram shimmer. Longer and lower than ui_confirm.",
    "OnGirlSelected(girlId) (proposed), when the player confirms one of the eight women and the lineup is locked")

# ---------- kidnapping ----------
d = 2.0
t = T(d)
x = np.zeros(N(d))
for f, a in [(82.4069,.5),(164.8138,.38),(247.0,.16),(329.6276,.12)]:
    ff=q(f,d)
    ph=2*np.pi*ff*t
    x += a*(np.sin(ph)+.3*np.sin(2*ph+.3)+.12*np.sin(3*ph))
rotor = .65 + .25*np.sin(2*np.pi*18*t) + .10*np.sin(2*np.pi*22*t+.8)
x *= rotor
x += .20*pnoise(d,250,2200)*(.7+.3*np.sin(2*np.pi*22*t))
x += .06*np.sin(2*np.pi*q(987.767,d)*t)*(.5+.5*np.sin(2*np.pi*1.5*t))
x *= .9+.1*np.sin(2*np.pi*.5*t)
add("capture_drone_hover_loop", x, -13,
    "Capture drone hover: E-based motor hum, pulsing rotors and a faint electronic flutter. Fade in for the approach.",
    "OnCaptureDroneHover (proposed), kidnapping Timeline signal when the capture drone approaches", True)

d=1.2
t=T(d); u=U(d)
f=np.interp(t,[0,.18,.55,1.2],[midi(52),midi(59),midi(64),midi(65)])
ph=2*np.pi*np.cumsum(f)/SR
x=(np.sin(ph)+.45*np.sin(2*ph)+.2*np.sin(3*ph))*(.65+.35*np.sin(2*np.pi*np.cumsum(9+12*u)/SR))
x=.45*x+ .30*tone(d,76,.12,.7,(1,.3,.1),end=77)
x += .18*sweep_noise(d,[500,1200,2400,1600])
x *= np.minimum(t/.08,1)**.8
# Two soft mechanical latch closures at the end of the beam.
for at, base in [(.88,620),(1.00,480)]:
    put(x, tone(.12,69+12*np.log2(base/440),.002,.025,(1,.55,.3)),at,.45)
    put(x,noise(.08,700,4000)*ad(.08,.002,.016),at,.22)
add("capture_drone_tractor_01",x,-9,
    "Tractor beam: rising pulsing electronic field, ending in two mechanical clamp latches.",
    "OnCaptureDroneGrab (proposed), kidnapping Timeline signal when the drone closes around the chosen girl")

d=.85
x=np.zeros(N(d))
put(x,tone(.8,43,.004,.18,(1,.7,.45,.2),end=40),0,.75)
put(x,noise(.35,150,3000)*ad(.35,.002,.055),0,.3)
for m,g in [(64,.28),(67,.25),(70,.18),(71,.16)]:
    put(x,tone(.75,m,.004,.16,(1,.35,.18,.08)),.006,g)
add("capture_impact_01",room(x,.16,.35),-6,
    "Short capture sting SFX: low falling E impact and an uneasy E, G, B-flat and B metallic cluster. Not music.",
    "OnCaptureLocked (proposed), kidnapping Timeline signal when the capture drone locks onto the chosen girl")

d=1.5
t=T(d);u=U(d)
f=midi(52)*(2.0**(u*1.0))
ph=2*np.pi*np.cumsum(f)/SR
rph=2*np.pi*np.cumsum(18+24*u)/SR
x=(.5*np.sin(ph)+.25*np.sin(2*ph)+.13*np.sin(3*ph)+.08*np.sin(4*ph))*(.7+.3*np.sin(rph))
x += .28*sweep_noise(d,[900,2200,1400,500])
x *= np.minimum(t/.10,1)*(1-u)**1.25
add("capture_drone_flyoff_01",x,-9,
    "Capture drone accelerates: motor pitch rises while the sound fades away, with a receding air rush.",
    "OnCaptureDroneDepart (proposed), kidnapping Timeline signal when the drone carries the chosen girl away")

# ---------- printer ----------
d=.42
x=np.zeros(N(d))
put(x,sweep_noise(d,[450,1200,2600])*swell(d,.45),0,.22)
for k,m in enumerate([64,71]):
    put(x,tone(.28,m,.005,.09,(1,.2,.08)),.04+k*.075,.35)
add("printer_ui_open_01",x,-12,"Printer interface opens: short rising air sweep and two electronic notes, E4 to B4.",
    "OnPrinterOpened(printerId) (proposed), when the printer UI opens")

d=.36
x=np.zeros(N(d))
put(x,sweep_noise(d,[2400,1100,400])*swell(d,.35),0,.22)
for k,m in enumerate([71,64]):
    put(x,tone(.24,m,.004,.07,(1,.2,.08)),k*.07,.35)
add("printer_ui_close_01",x,-13,"Printer interface closes: falling air sweep and two electronic notes, B4 to E4.",
    "OnPrinterClosed(printerId) (proposed), when the printer UI closes without starting another action")

d=.5
x=np.zeros(N(d))
for at,m in [(0,76),(.065,83),(.13,88)]:
    put(x,tone(.3,m,.003,.065,(1,.3,.12)),at,.3)
put(x,noise(.08,1200,4500)*ad(.08,.002,.015),0,.12)
put(x,tone(.3,52,.003,.08,(1,.4,.1)),0,.4)
add("printer_purchase_01",x,-10,"Purchase accepted: quick ascending E-minor chime over a soft mechanical latch.",
    "OnPrinterPurchaseAccepted(upgradeId) (proposed), after the scrap cost is confirmed and deducted")

d=2.0
t=T(d);u=U(d)
motor=midi(52)+.0*t
motor=motor*(1+.025*np.sin(2*np.pi*1.5*t))
ph=2*np.pi*np.cumsum(motor)/SR
x=.22*(np.sin(ph)+.5*np.sin(2*ph)+.25*np.sin(3*ph)+.12*np.sin(4*ph))
# Alternating print-head passes.
pass_env=.55+.45*np.sin(2*np.pi*3*t-.7)**2
x += .22*sweep_noise(d,[900,1600,1100,1900,1300,1700,1000])*pass_env
x += .08*np.sin(2*np.pi*np.cumsum(midi(76)*(1+.5*u))/SR)*(.5+.5*np.sin(2*np.pi*6*t))
for k,at in enumerate([.08,.40,.72,1.04,1.36,1.68]):
    put(x,noise(.07,1000,3500)*ad(.07,.003,.012),at,.10)
    put(x,tone(.07,71+(k%3)*2,.003,.018,(1,.2)),at,.08)
x *= np.minimum(t/.08,1)*np.minimum((d-t)/.10,1)
add("printer_print_01",x,-14,
    "Exactly 2.0 s printing whir: motor, six print-head passes and a gradually rising electronic tone. Stop early if printing is skipped.",
    "OnPrinterStarted(upgradeId) (proposed), start of the 2 s printing animation in GDD §10.3")

d=1.15
x=np.zeros(N(d))
put(x,noise(.09,500,2500)*ad(.09,.002,.02),0,.18)
put(x,tone(.1,60,.002,.025,(1,.4)),0,.3)
for k,m in enumerate([72,76,79,83,88]):
    put(x,tone(.8,m,.005,.25,(1,.18,.08)),.06+k*.075,.27)
put(x,tone(1.0,48,.01,.3,(1,.35)),.05,.3)
add("printer_complete_01",room(x,.2,.45),-8,
    "Print complete and upgrade equipped: soft eject latch followed by a warm ascending chime resolving toward E.",
    "OnPrinterCompleted(upgradeId) (proposed), when printing finishes or is skipped and the new stats are shown")

# ---------- pause ----------
d=.38
x=sweep_noise(d,[1800,1100,600,300],.7)*swell(d,.35)
put_x=.18*tone(d,64,.07,.16,(1,.1),end=57)
x=.35*filt(x,"lowpass",1800)+put_x
add("pause_in_01",x,-14,"Pause enters: soft whoosh whose tone darkens, with a faint descending tone.",
    "OnPauseChanged(paused) (proposed), paused = true")
d=.34
x=sweep_noise(d,[300,600,1100,2000],.7)*swell(d,.6)
x=.35*x+.16*tone(d,57,.10,.18,(1,.1),end=64)
add("pause_out_01",x,-14,"Pause exits: soft low-pass whoosh that opens back up, with a faint rising tone.",
    "OnPauseChanged(paused) (proposed), paused = false")

# ---------- ending ----------
d=.85
x=np.zeros(N(d))
# Several small filtered bursts rather than single-sample clicks.
for at, dur, lo, hi, g in [
    (0,.025,1100,4200,.30),(.035,.018,1600,4800,.18),(.078,.045,850,3800,.48),
    (.145,.025,1300,3500,.22),(.235,.020,1500,4000,.12),(.31,.018,1000,3000,.08)]:
    put(x,noise(dur,lo,hi)*ad(dur,.0015,dur/4),at,g)
for m,g in [(88,.10),(83,.08),(75,.045)]:
    put(x,tone(.5,m,.003,.07,(1,.12)),.075,g)
put(x,sweep_noise(.55,[1800,1400,1000])*swell(.55,.3)*(.7+.3*np.sin(2*np.pi*31*T(.55))),.12,.08)
add("ending_ceramic_crack_01",room(x,.15,.3),-12,
    "Subtle ceramic mask crack: a few soft, close porcelain ticks and a faint sliding scrape, with a quiet E/B/D# ring.",
    "OnEndingMaskSlip (proposed), ending Timeline signal on the mask slip")

d=1.8
t=T(d);u=U(d)
x=np.zeros(N(d))
for m,g in [(52,.4),(59,.25),(67,.16),(75,.19),(77,.10)]:
    f=midi(m)
    ph=2*np.pi*f*t
    x += g*(np.sin(ph)+.18*np.sin(2*ph))*(.8+.2*np.sin(2*np.pi*(1.5+m%3)*t+m))
x += .12*sweep_noise(d,[250,500,900,600])
env=np.sin(.5*np.pi*np.minimum(t/.65,1))**2*np.cos(.5*np.pi*np.clip((t-.65)/(d-.65),0,1))**2
x*=env
add("ending_red_shift_01",room(x,.18,.5),-16,
    "Quiet red-light shift: slow swelling electronic tone and filtered air using E harmonic minor notes E, F, G, B and D#.",
    "OnEndingRedShift (proposed), ending Timeline signal when the lights turn red")

# ---------- infiltrator foley ----------
for run in [False,True]:
 for i in range(4):
  d=[.18,.19,.17,.185][i] if not run else [.13,.14,.125,.135][i]
  x=np.zeros(N(d))
  f=[1450,1620,1320,1530][i] * (1.08 if run else 1)
  fmidi=69+12*np.log2(f/440)
  put(x,tone(.12,fmidi,.0015,.018 if not run else .014,(1,.48,.22)),0,.42)
  put(x,noise(.06,1800,6500)*ad(.06,.0015,.008),0,.28)
  put(x,tone(.15,58 if not run else 55,.002,.035,(1,.55,.3)),0,.22 if not run else .38)
  put(x,tone(.15,fmidi-9,.002,.045,(1,.3)),0,.15)
  toe=[.065,.071,.058,.068][i] if not run else [.025,.030,.022,.028][i]
  put(x,noise(.06,700,3000)*ad(.06,.002,.014),toe,.16 if not run else .22)
  put(x,tone(.06,fmidi-5,.002,.012,(1,.3)),toe,.12)
  kind="run" if run else "walk"
  desc=(f"R-2 Lancer infiltrator run step {i+1}: firmer, shorter heel click on metal with a close toe contact."
        if run else f"R-2 Lancer infiltrator walk step {i+1}: crisp heel click on metal, short plate resonance and a lighter toe contact.")
  add(f"infiltrator_{kind}_{i+1:02d}",x,-13 if run else -16,desc,
      "Anim_InfiltratorFootLeft / Anim_InfiltratorFootRight (proposed), foot contact in the infiltrator "+kind+" clip")

def finish(x,peak,loop):
 x=x.copy()
 if loop:
  x-=x.mean()
  # Rotate to a low-amplitude point with a gentle step; the loop stays periodic.
  cost=x*x+4*(x-np.roll(x,1))**2
  w=N(.25)
  e=np.r_[0,np.cumsum(np.r_[x[-w:],x,x[:w]]**2)]
  best=None
  for c in range(0,len(x),480):
   c0=c
   seg=np.arange(c,min(c+480,len(x)))
   c=int(seg[np.argmin(cost[seg])])
   left=e[c+w]-e[c]
   right=e[c+2*w]-e[c+w]
   score=3*abs(10*np.log10(left/right))+10*cost[c]/np.mean(x*x)
   if best is None or score<best[0]: best=(score,c)
  x=np.roll(x,-best[1])
 else:
  x=filt(x,"highpass",30,2)
  fi=min(N(.0015),len(x)//8)
  fo=min(N(.025),len(x)//5)
  x[:fi]*=np.sin(np.linspace(0,np.pi/2,fi))**2
  x[-fo:]*=np.cos(np.linspace(0,np.pi/2,fo))**2
  x[0]=x[-1]=0
 return x/np.max(np.abs(x))*10**(peak/20)

def main():
 outdir=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
 os.makedirs(outdir,exist_ok=True)
 script=os.path.basename(__file__)
 rows=[]
 for name,x,peak,desc,event,loop in sounds:
  y=finish(x,peak,loop)
  sf.write(os.path.join(outdir,name+".wav"),y,SR,subtype="PCM_24")
  rows.append(f"| {name}.wav | {len(y)/SR:.3f} s | {desc} | {event} | {'yes' if loop else 'no'} | procedural, generated by {script}, original work |")
 text=f"""# MVP flow and infiltrator placeholder SFX — set 6, 2027-01-01

{len(sounds)} original procedural sounds. All files are 48 kHz, 24-bit PCM, mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Source: GDD v0.5.5.

The GDD does not name events for most of this flow; events marked (proposed) are suggestions. Timeline sounds can also be placed directly on audio tracks.

| File | Duration | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- |
"""+"\n".join(rows)+f"""

## Reused sounds

- Scrap: keep set 2 scrap_pickup_01–03. GDD v0.5.5 describes no scrap magnet, vacuum or pickup combo; the Sector 1 encounter spec proposes crediting scrap automatically on each shutdown.
- Printer browsing and category selection: keep set 2 ui_hover and ui_confirm.
- Not-enough-scrap denial: keep set 3 ui_error_01.
- Pause-menu navigation: keep set 2 ui_hover; no separate menu tick is needed.

## Playback notes

- Selection hover: play one slot sound per newly hovered woman, with the same 50 ms limit as ui_hover.
- Capture drone: start the hover loop and fade it in during the approach. Crossfade from the loop to the fly-off sound. Stop all drone audio if the Timeline is skipped or ends.
- Printer: stop printer_print_01 with a short fade when the player skips the 2 s animation, then play printer_complete_01.
- Pause sounds use the UI mixer group so they remain audible while the game is paused.
- Ending: the lights shift to red before the mask-slip crack in GDD §6.2; the two sounds are separate so each can be placed on its own beat.
- capture_drone_hover_loop is exactly periodic; loop the whole file.
- Infiltrator: the GDD maps the infiltrator art to R-2 Lancer. Trigger one short file per foot contact; do not use a fixed timer.

Run python {script} (Python 3 with numpy, scipy and soundfile) to regenerate. The script writes into its own folder, or into the folder passed as its first argument. These are placeholder sounds awaiting a listening pass in game.
"""
 with open(os.path.join(outdir,"README.md"),"w") as fh:
  fh.write(text)

if __name__=="__main__":
 main()
