#!/usr/bin/env python3
"""Set 8: original procedural SFX for Rhea, the Sector 2 brawler.
No third-party samples and no voices. Writes 48 kHz, 24-bit mono WAV and README.md.
"""
import os, sys
import numpy as np
import soundfile as sf
from scipy import signal

SR = 48000
rng = np.random.default_rng(18000)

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


import json

sounds = []
def add(short, x, peak, desc, event, kind="fx", loop=False, group="boss"):
    prefix = "sfx_world_" if group == "world" else "sfx_boss_"
    # short contains the action and optional variant
    name = prefix + "brawler_" + short
    sounds.append(dict(name=name, x=np.asarray(x, dtype=float), peak=peak, desc=desc,
                       event=event, kind=kind, loop=loop, group=group))

def Z(d):
    return np.zeros(N(d))

def osc(d, f0, f1=None, curve=1.0):
    u = U(d)
    f1 = f0 if f1 is None else f1
    f = f0 * (f1/f0) ** (u ** curve)
    return 2*np.pi*np.cumsum(f)/SR

def sub(d, f=48, dec=.13, g=1.0):
    t=T(d)
    # Brief onset, then settle at a punchy 40-65 Hz fundamental.
    freq=f+38*np.exp(-t/.012)
    ph=2*np.pi*np.cumsum(freq)/SR
    return g*np.sin(ph+.15)*ad(d,.0015,dec)

def plate(d=.16, f=520, dec=.035):
    """Damped gauntlet plate: thick low-mid clank, not a ringing blade."""
    t=T(d)
    x=np.zeros(N(d))
    for r,a,k in [(1,1,1),(1.47,.65,.8),(2.13,.42,.6),(2.91,.22,.4),(4.17,.1,.25)]:
        x += a*np.sin(2*np.pi*f*r*t+.2*r)*np.exp(-t/(dec*k))
    return x*np.minimum(t/.001,1)*np.clip((d-t)/.015,0,1)

def anvil(d=.7, f=midi(76), dec=.18):
    t=T(d)
    x=np.zeros(N(d))
    for r,a in [(1,1),(1.5,.48),(2,.35),(2.76,.28),(3.71,.16)]:
        x += a*np.sin(2*np.pi*f*r*t)*np.exp(-t/(dec/(1+.18*r)))
    return x*np.minimum(t/.0015,1)*np.clip((d-t)/.03,0,1)

def click(f=700, d=.07):
    return .65*plate(d,f,.014)+.35*noise(d,700,4500)*ad(d,.001,.009)

def hiss(d, a=.025, fall=True):
    u=U(d)
    n=sweep_noise(d,[4200,3100,1800,1000] if fall else [900,1600,2800,4500],.7)
    if fall:
        e=np.minimum(T(d)/a,1)*np.exp(-2.3*u)
    else:
        e=.12+.88*u**1.6
    return n*e*np.clip((1-u)/.08,0,1)

def crackle(d, rate=35, lo=700, hi=5500):
    x=Z(d)
    count=max(1,int(rate*d))
    for _ in range(count):
        at=rng.uniform(0,max(.001,d-.025))
        cd=rng.uniform(.008,.025)
        put(x,noise(cd,lo,hi)*ad(cd,.001,cd/4),at,rng.uniform(.2,1))
    return x

def fire(d, mod=11):
    t=T(d)
    flutter=.72+.16*np.sin(2*np.pi*mod*t+.4)+.12*np.sin(2*np.pi*(mod*1.71)*t+1.1)
    return (noise(d,90,700)*.65+noise(d,700,2600)*.22)*flutter + .10*crackle(d,45)

def whoosh(d, centers, peak=.18):
    u=U(d)
    e=swell(d,peak)
    # Air fades like a deflating release after the peak.
    return sweep_noise(d,centers,.65)*e

def punch(d, f=52, body=175, plates=510, dec=.13, heavy=1.0):
    x=Z(d)
    put(x,sub(d,f,dec),0,1.15)
    t=T(d)
    # Broad, blunt body: heavy gauntlet meeting armor.
    bf=body*(1+.65*np.exp(-t/.018))
    put(x,np.sin(2*np.pi*np.cumsum(bf)/SR)*ad(d,.001,.045*heavy),0,.85)
    put(x,noise(d,180,1100)*ad(d,.001,.038*heavy),0,.62)
    put(x,noise(d,900,3800)*ad(d,.0008,.012),0,.38)
    put(x,plate(min(d,.22),plates,.035*heavy),0,.38)
    # Piston bottoms out just after the fist connects.
    put(x,click(plates*1.32,.06),.028,.24)
    put(x,hiss(min(.18,d-.04),.008),0.04,.12)
    return np.tanh(1.35*x)

S="OnEnemyAttackStarted(enemyId, attackId, telegraphColor)"
A="OnEnemyAttackActive(enemyId, attackId)"
P="OnParryResolved(result, attacker, defender, attackId)"

# ---------- cosmetic startup layers ----------
for i,(d,cs) in enumerate([(.26,[3800,2700,1500]),(.29,[3200,2300,1200])],1):
    x=Z(d)
    put(x,click(850 if i==1 else 1050),0,.45)
    put(x,.32*whoosh(d,cs,.18),0,1)
    t=T(.18)
    put(x,np.sin(osc(.18,330,480))*swell(.18,.35),0,.12)
    add(f"hydraulic_hiss_{i:02d}",x,-17,
        "Quiet hydraulic valve click and short deflating hiss under the shared telegraph.",
        f"{S}, Piston jab, hook, Piston uppercut and Overdrive flurry 1 and 4; along with the primary telegraph",
        "high")

d=.22; x=Z(d)
put(x,click(1150,.05),0,.4)
put(x,.3*whoosh(d,[3000,2200,1300],.15))
add("flurry_hiss_01",x,-19,
    "Very short, quiet hydraulic puff for the rapid middle punches of the flurry.",
    f"{S}, Overdrive flurry 2 and 3; along with telegraph_white", "high")

d=.80; t=T(d); u=U(d)
x=.35*hiss(.80,fall=False)
x += .22*np.sin(osc(d,330,660))*(.2+.8*u)*(.75+.25*np.sin(2*np.pi*24*t))
for at,f in [(0,600),(.20,680),(.40,760),(.58,840),(.70,920)]:
    put(x,click(f,.06),at,.28)
put(x,plate(.18,430,.04),0,.25)
add("vent_pressure_01",x,-14,
    "Furnace valves open and pressure builds for 0.80 s; quiet cosmetic layer under the red alarm.",
    f"{S}, Vent burst; along with telegraph_red", "high")

# ---------- swings ----------
for i,(d,cs,lat) in enumerate([
    (.27,[1500,1100,650,450],420),
    (.29,[1750,1250,750,480],480)],1):
    x=Z(d)
    put(x,.55*whoosh(d,cs,.16))
    put(x,click(lat*1.8,.07),0,.55)
    put(x,.30*hiss(.20,.006),.005)
    put(x,.10*np.sin(osc(d,lat*1.6,lat))*swell(d,.15))
    add(f"jab_swing_{i:02d}",x,-10,
        "Heavy piston jab in the air: pneumatic burst, blunt mechanical latch and a broad deflating whoosh.",
        f"{A}, Piston jab", "high")

d=.38; x=Z(d)
put(x,.60*whoosh(d,[650,1200,1700,900,450],.28))
put(x,click(650),0,.45)
ph=osc(d,620,340)
put(x,.13*(np.sin(ph)+.3*np.sin(2*ph))*swell(d,.3))
add("hook_swing_01",x,-10,
    "Wide hook: longer sweeping air across the arc with a heavy gauntlet rattle at launch.",
    f"{A}, Hook", "high")
put(sounds[-1]["x"],click(880,.06),.045,.25)

d=.38; x=Z(d)
put(x,.55*whoosh(d,[480,750,1200,1900,900],.40))
put(x,.20*np.sin(osc(d,380,820))*swell(d,.42))
put(x,click(720),0,.5)
put(x,.20*hiss(.24),.08)
add("uppercut_swing_01",x,-10,
    "Uppercut: upward-sweeping pneumatic rush that lifts, then loses air.",
    f"{A}, Piston uppercut", "high")

for i,(d,cs) in enumerate([(.21,[1800,1300,750]),(.22,[1400,1100,600])],1):
    x=Z(d)
    put(x,.50*whoosh(d,cs,.15))
    put(x,click(950+150*i,.05),0,.45)
    put(x,.22*hiss(.14,.005))
    add(f"flurry_swing_{i:02d}",x,-12,
        "Rapid overdrive punch: tight pneumatic chuff and short falling air burst.",
        f"{A}, Overdrive flurry 1-3", "high")

d=.42; x=Z(d)
put(x,.60*whoosh(d,[550,1100,1450,700,400],.20))
put(x,click(620,.09),0,.6)
put(x,click(780,.08),.035,.35)
put(x,.25*hiss(.32,.008))
add("flurry_finish_swing_01",x,-9.5,
    "Final delayed overdrive punch: double piston release and a broad, longer air rush.",
    f"{A}, Overdrive flurry 4", "high")

# ---------- landed hits ----------
for i,(d,f,b,p) in enumerate([
    (.52,52,180,500),(.52,57,200,560)],1):
    add(f"punch_hit_{i:02d}",room(punch(d,f,b,p,.105), .08,.22,2200),-3,
        f"Piston jab connects: blunt armored fist, {f} Hz sub-bass thump, damped gauntlet clank and piston bottom-out.",
        f"{P} with result Hit, Piston jab; replaces player_damage", "hit")

for i,(d,f,b,p) in enumerate([
    (.66,46,155,420),(.64,49,165,460)],1):
    x=punch(d,f,b,p,.15,1.3)
    put(x,.18*noise(.25,300,1800)*ad(.25,.003,.07),.012)
    put(x,.20*plate(.15,p*1.6,.03),.055)
    add(f"hook_hit_{i:02d}",room(x,.10,.28,2000),-2.5,
        f"Hook connects: wider body impact, {f} Hz sub-bass and a second damped plate rattle.",
        f"{P} with result Hit, Hook; replaces player_damage", "hit")

d=.78; x=punch(d,43,140,380,.19,1.6)
put(x,anvil(.45,midi(64),.10),.008,.13)
put(x,.22*hiss(.35),.07)
put(x,.22*plate(.18,620,.04),.075)
add("heavy_punch_hit_01",room(x,.12,.32,2200),-2,
    "Uppercut or final flurry punch connects: piledriver impact, 43 Hz sub-bass, muted anvil knock and exhaust blast.",
    f"{P} with result Hit, Piston uppercut or Overdrive flurry 4; replaces player_damage", "hit")

for i,(f,b,p) in enumerate([(60,215,620),(63,235,680)],1):
    d=.36
    add(f"flurry_hit_{i:02d}",punch(d,f,b,p,.070,.7),-4.5,
        f"Rapid flurry punch connects: compact blunt fist impact, {f} Hz sub-bass and short gauntlet tick.",
        f"{P} with result Hit, Overdrive flurry 1-3; replaces player_damage", "hit")

# ---------- ground slam ----------
d=1.20; x=Z(d)
put(x,sub(1.0,41,.27),0,1.15)
put(x,sub(.65,45,.16),.025,.65)
put(x,.8*noise(.5,120,1300)*ad(.5,.001,.075))
put(x,.55*plate(.35,310,.08))
put(x,.45*plate(.32,365,.075),.028)
# Expanding shockwave lasts 0.40 s from the first active frame.
put(x,.35*sweep_noise(.55,[1400,1000,650,380])*swell(.55,.25),.005)
put(x,.30*noise(1.0,70,320)*ad(1.0,.015,.30))
for k in range(14):
    at=.12+k*.045+rng.uniform(0,.02)
    put(x,plate(.10,rng.uniform(350,1200),.018),at,.22*(1-k/16))
put(x,.15*crackle(.8,35,400,3000)*np.exp(-T(.8)/.4),.08)
add("ground_slam_01",room(x,.16,.4,1800),-2,
    "Both gauntlets strike the floor: double impact, 41 Hz sub-bass, 0.40 s expanding shockwave and falling metal debris.",
    f"{A}, Ground slam; plays once whether or not the player is hit", "hit")

d=.72; x=punch(d,42,135,350,.17,1.5)
put(x,.25*noise(.45,300,1600)*ad(.45,.004,.12))
add("ground_slam_hit_01",room(x,.08,.25,2000),-3,
    "Ground slam or its shockwave hits the player: crushing blunt blow, 42 Hz sub-bass and armor crunch.",
    f"{P} with result Hit, Ground slam, inner circle or shockwave; replaces player_damage; only once per slam", "hit")

# ---------- grab ----------
d=.32; x=Z(d)
put(x,.50*whoosh(d,[800,1200,900,450],.2))
put(x,.18*np.sin(osc(.25,360,540))*swell(.25,.3))
put(x,.16*np.sin(osc(.25,371,556))*swell(.25,.3))
put(x,.45*click(780),0,1)
put(x,.40*click(920),.19,1)
add("grab_reach_01",x,-10,
    "Grab reach: two open gauntlet joints, a short servo sweep and air that collapses away.",
    f"{A}, Grab and toss", "high")

d=.55; x=punch(d,55,190,560,.09,.9)
put(x,.55*plate(.18,720,.035),.035)
put(x,.40*plate(.18,610,.03),.075)
put(x,.20*noise(.28,400,2400)*ad(.28,.01,.09),.08)
add("grab_capture_01",x,-3,
    "Grab captures the player: double locking gauntlet clamp, 55 Hz sub-bass and a strained metal grip.",
    f"{P} with result Hit, Grab and toss; replaces player_damage", "hit")

d=.50; t=T(d); u=U(d)
ph=osc(d,320,720)
x=.22*(np.sin(ph)+.35*np.sin(2*ph)+.15*np.sin(3*ph))*swell(d,.45)
x+=.45*sweep_noise(d,[450,700,1300,2100,1500])*swell(d,.72)
add("grab_toss_01",x,-11,
    "Exactly 0.50 s lift and toss: hydraulic servo rises into a sweeping rush of air.",
    "OnBossGrabChanged(bossId, playerId, state) (proposed), state Captured", "high")

d=.42; x=Z(d)
put(x,.45*click(680),0)
put(x,.45*sub(d,61,.065))
put(x,.35*noise(d,150,1100)*ad(d,.003,.055))
put(x,.16*noise(.20,500,2200)*ad(.20,.004,.04),.045)
add("grab_release_01",x,-8,
    "Player release: gauntlet unlatches, followed by a soft body landing and a puff of air. No additional damage.",
    "OnBossGrabChanged(bossId, playerId, state) (proposed), state Released; normal release and early release", "fx")

# ---------- charging shoulder ram ----------
d=.90; t=T(d); u=U(d)
ph=osc(d,300,600)
x=.16*(np.sin(ph)+.4*np.sin(2*ph))*u**1.2*(.7+.3*np.sin(osc(d,12,28)))
x+=.28*sweep_noise(d,[500,800,1400,2200])*(.15+.85*u**1.5)
put(x,.40*click(550),0)
# Direction locks at 36f = 0.60 s.
put(x,.65*plate(.14,850,.025),.60)
add("ram_windup_01",x,-14,
    "Shoulder-ram startup: rising furnace drive for 0.90 s, with a locking clack at 0.60 s when the lane locks.",
    f"{S}, Charging shoulder ram; along with telegraph_red", "high")

d=.62; x=Z(d)
put(x,.35*click(650),0)
put(x,.45*whoosh(d,[700,1600,1200,700,400],.22))
ph=osc(d,520,390)
put(x,.16*(np.sin(ph)+.4*np.sin(2*ph)+.2*np.sin(3*ph))*swell(d,.2)*(.75+.25*np.sin(2*np.pi*35*T(d))))
for k,at in enumerate([.015,.14,.265,.39]):
    put(x,.30*noise(.08,350,1500)*ad(.08,.002,.018),at)
add("ram_charge_01",x,-9,
    "Shoulder ram: furnace-driven rush over the 0.40 s charge, rapid armored strides and a deflating tail.",
    f"{A}, Charging shoulder ram", "high")

d=.80; x=punch(d,40,125,340,.19,1.6)
put(x,.35*noise(.4,250,2000)*ad(.4,.004,.10),.02)
put(x,.35*plate(.22,470,.05),.045)
add("ram_hit_01",room(x,.1,.3,1800),-2,
    "Shoulder ram connects: full-body armored collision, 40 Hz sub-bass, plate crunch and scraping follow-through.",
    f"{P} with result Hit, Charging shoulder ram; replaces player_damage", "hit")

d=.55; t=T(d); u=U(d)
x=.35*noise(d,400,2800)*swell(d,.15)*(.7+.3*np.sin(2*np.pi*43*t))
x+=.10*np.sin(osc(d,1100,650))*swell(d,.2)
put(x,.35*hiss(.40),.12)
put(x,.40*click(600),.10)
add("ram_brake_01",x,-13,
    "Ram recovery: boots scrape to a stop and hydraulics vent as she loses momentum.",
    "OnBossRamStopped(bossId) (proposed), when Charging shoulder ram enters Recovery", "high")

# ---------- vent burst ----------
d=.95; t=T(d)
x=Z(d)
put(x,.65*sub(.5,44,.10))
put(x,.45*fire(d)*ad(d,.008,.28))
put(x,.40*sweep_noise(d,[3500,2800,1800,1000,600])*ad(d,.006,.25))
put(x,.35*plate(.2,390,.04))
put(x,.15*crackle(d,50)*np.exp(-t/.35))
add("vent_burst_01",room(x,.12,.3,2500),-4,
    "Vent burst: explosive furnace roar and radial steam blast at the start of the 0.20 s active window.",
    f"{A}, Vent burst; plays whether or not the player is hit", "fx")

d=.60; x=Z(d)
put(x,sub(d,47,.14))
put(x,.55*noise(d,200,1800)*ad(d,.002,.07))
put(x,.35*noise(d,1800,7000)*ad(d,.006,.15))
put(x,.20*crackle(.5,60)*np.exp(-T(.5)/.2))
add("vent_burst_hit_01",np.tanh(x),-3,
    "Vent burst hits the player: pressure thump at 47 Hz followed by a searing steam and spark burst.",
    f"{P} with result Hit, Vent burst; replaces player_damage", "hit")

# ---------- armor and overdrive ----------
d=1.0; t=T(d); u=U(d)
x=Z(d)
for k,at in enumerate([0,.07,.14]):
    put(x,.45*plate(.20,480+110*k,.045),at)
put(x,.25*hiss(.45,.01),.05)
sh=np.zeros(N(d))
for k,m in enumerate([64,71,76]):
    sh+=np.sin(2*np.pi*midi(m)*t+.6*k)*(.7+.3*np.sin(2*np.pi*(7+k)*t))
x+=.10*sh*np.minimum(t/.06,1)*np.clip((.88-t)/.12,0,1)
put(x,.25*click(900,.08),.90)
add("armor_engage_01",x,-11,
    "1.00 s armor: three plates lock into place, a muted E-minor protective hum holds, and a small latch releases at the end.",
    "OnBossRecovered(armor duration); also OnPhaseChanged(new phase) for the 1.0 s Phase 2 armor", "high")

d=.85; t=T(d)
x=Z(d)
put(x,.85*sub(.6,49,.12))
put(x,.45*plate(.25,400,.06))
put(x,.40*fire(d)*ad(d,.015,.25))
put(x,.25*hiss(.55),.03)
for k,m in enumerate([52,55,59,64]):
    put(x,.16*tone(.55,m,.01,.18,(1,.5,.25,.12)),.04+.045*k)
add("overdrive_start_01",room(x,.1,.3,2200),-6,
    "Overdrive ignites: furnace whoomp, closing core latch and a rough rising E-minor chord.",
    "OnPhaseChanged(new phase), at 3.00 s after the non-final deathblow started", "fx")

d=3.0; t=T(d)
x=Z(d)
for f,a in [(82.4069,.30),(164.8138,.30),(246.9417,.13),(329.6276,.10),(391.9954,.06)]:
    ph=2*np.pi*q(f,d)*t
    x+=a*(np.sin(ph)+.25*np.sin(2*ph+.2)+.1*np.sin(3*ph))
pulse=.68+.20*np.sin(2*np.pi*(2/3)*t)+.12*np.sin(2*np.pi*(8/3)*t+.7)
x*=pulse
x+=.22*pnoise(d,100,900)*(.75+.25*np.sin(2*np.pi*4*t))
x+=.06*pnoise(d,1200,4000)*(.6+.4*np.sin(2*np.pi*(8/3)*t+1))
# Periodic spark texture using wrapped placement.
for k in range(24):
    at=int(rng.uniform(0,N(d)))
    cd=.018
    c=.06*rng.uniform(.3,1)*noise(cd,1000,5000)*ad(cd,.001,.004)
    idx=(at+np.arange(len(c)))%N(d)
    np.add.at(x,idx,c)
add("overdrive_loop",x,-21,
    "3.00 s seamless Phase 2 furnace loop: low E-based roar, rhythmic pressure pulses and faint embers.",
    "OnPhaseChanged(new phase); loop until OnBossShutdown, OnEncounterReset or player death", "loop", True)

# ---------- phase transition ----------
d=1.98; t=T(d); u=U(d)
x=Z(d)
put(x,.55*plate(.25,350,.06),0)
put(x,.40*plate(.20,520,.045),.10)
put(x,.45*hiss(.85,.025),.12)
x+=.30*fire(d)*(.25+.35*u+.40*np.sin(np.pi*np.minimum(u*1.2,1)))
f=np.interp(t,[0,.6,1.3,1.98],[midi(52),midi(55),midi(59),midi(64)])
ph=2*np.pi*np.cumsum(f)/SR
x+=.13*(np.sin(ph)+.4*np.sin(2*ph)+.18*np.sin(3*ph))*np.minimum(t/.2,1)*(.4+.6*u)
# Industrial pulses on the remaining 160 BPM beats:
# transition starts 1.02 s after deathblow; beats at 1.125, 1.50, 1.875, 2.25, 2.625 s.
for beat in range(3,8):
    at=beat*.375-1.02
    put(x,.22*plate(.16,440 if beat%2 else 360,.035),at)
put(x,.30*np.sin(osc(.40,300,700))*swell(.40,.8),1.58)
add("phase_core_vent_01",room(x,.10,.3,2200),-8,
    "Phase transition: core unlatches and opens, vents a long furnace blast, then builds across 160 BPM accents into Phase 2.",
    "OnPhaseTransitionStarted(upcoming phase), non-final deathblow only; in addition to the reused phase_transition_stinger", "fx")

# ---------- intro and defeat ----------
d=3.0; t=T(d); u=U(d)
x=Z(d)
put(x,.35*click(500),0)
x+=.28*fire(d)*(.12+.88*u**1.4)
f=midi(40)*(1+.0*u)
ph=2*np.pi*np.cumsum(np.interp(t,[0,3],[midi(40),midi(52)]))/SR
x+=.20*(np.sin(ph)+.5*np.sin(2*ph)+.25*np.sin(3*ph)+.1*np.sin(4*ph))*(.1+.9*u**1.3)
for k in range(8):
    at=k*.375
    put(x,(.10+.025*k)*plate(.15,380+25*k,.03),at)
put(x,.18*hiss(1.2,fall=False),1.8)
add("intro_furnace_01",x,-12,
    "First intro: furnace core builds from a weak flicker to a steady roar over 3.00 s, ending at the nameplate slam.",
    "OnBossIntroStarted(girl id, isRetry), isRetry false", "fx")

d=1.0; t=T(d)
x=Z(d)
put(x,.45*click(520),0)
put(x,.40*fire(d)*ad(d,.04,.35))
put(x,.20*tone(.8,52,.03,.25,(1,.5,.2)))
put(x,.20*hiss(.6),.02)
add("intro_retry_ignite_01",x,-12,
    "Retry intro: quick furnace ignition and a short burst of steam.",
    "OnBossIntroStarted(girl id, isRetry), isRetry true", "fx")

d=1.0; x=Z(d)
put(x,sub(.7,45,.16),0,.85)
put(x,.55*plate(.4,440,.09))
put(x,.40*anvil(.9,midi(64),.23))
put(x,.35*noise(.2,300,3000)*ad(.2,.001,.025))
put(x,.20*hiss(.55),.06)
put(x,.12*crackle(.4,40),.02)
add("intro_gauntlet_clash_01",room(x,.14,.4,3000),-4,
    "Intro gauntlet clash: heavy armored knuckles collide, with a 45 Hz thump, an anvil ring on E and a steam release.",
    "Anim_RheaGauntletClash (proposed), contact frame in the intro fist-clash animation; 3.00-6.00 s on first intro", "hit")

d=2.5; t=T(d); u=U(d)
x=.30*fire(d)*np.exp(-t/.85)
ph=osc(d,midi(52),midi(40))
x+=.17*(np.sin(ph)+.35*np.sin(2*ph)+.12*np.sin(3*ph))*np.exp(-t/1.1)
x+=.25*sweep_noise(d,[3000,2200,1300,700,400])*np.minimum(t/.08,1)*np.exp(-t/.7)
put(x,.35*sub(.45,50,.08),.75)
put(x,.30*plate(.22,390,.05),.75)
put(x,.28*plate(.22,330,.06),1.45)
put(x,.22*plate(.22,350,.06),1.55)
put(x,.08*crackle(1.8,18)*np.exp(-T(1.8)/.8),.1)
add("defeat_furnace_01",x,-13,
    "2.50 s defeat layer: furnace cools and dims, a knee drops at 0.75 s and both gauntlets settle near 1.50 s.",
    "OnBossShutdown(girl id), at the start of the 2.5 s defeat Timeline; quiet layer under boss_shutdown_01", "fx")

# ---------- arena steam vents ----------
d=1.2; t=T(d); u=U(d)
x=.35*sweep_noise(d,[500,800,1300,2200,3600])*(.08+.92*u**1.4)
x+=.12*np.sin(osc(d,midi(67),midi(79)))*(.1+.9*u)
for k in range(5):
    put(x,.20*click(1000+80*k,.05),k*.24)
add("steam_vent_warning_01",x,-13,
    "Arena steam-vent warning: 1.20 s rising hiss with five valve ticks and a faint rising tone.",
    "OnHazardStateChanged(hazardId, state, cycle index) (proposed), hazardId FD2, state Warning; once for both vents", "high", group="world")

d=2.0; t=T(d)
x=.45*pnoise(d,400,5500)
x+=.25*pnoise(d,150,700)
x+=.12*pnoise(d,5500,10000)
x*=.85+.10*np.sin(2*np.pi*3*t)+.05*np.sin(2*np.pi*7*t+.5)
x+=.08*np.sin(2*np.pi*q(329.6276,d)*t)
add("steam_vent_loop",x,-14,
    "2.00 s seamless pressurized steam rush for the arena vents; each active period lasts 1.00 s.",
    "OnHazardStateChanged(hazardId, state, cycle index) (proposed), hazardId FD2, state Active; stop on Idle or Disabled", "loop", True, "world")

# ---------- heavy boots ----------
for i,(f,p) in enumerate([(58,300),(62,340)],1):
    d=.26; x=Z(d)
    put(x,.55*sub(d,f,.045))
    put(x,.40*noise(d,120,900)*ad(d,.002,.030))
    put(x,.25*plate(.15,p,.035))
    put(x,.22*noise(.12,250,1500)*ad(.12,.002,.025),.065)
    add(f"footstep_{i:02d}",x,-17,
        "Heavy exosuit boot on a metal floor: blunt heel, muted armor rattle and a lighter toe.",
        "Anim_FootstepLeft / Anim_FootstepRight (proposed), foot contact in Rhea's walk and run animations", "fx", group="boss")


def finish(s):
 x=s["x"].copy()
 x-=np.mean(x) if not s["loop"] else 0
 if s["loop"]:
   return x/np.max(np.abs(x))*10**(s["peak"]/20)
 if s["kind"]=="high":
   # Zero-phase spectral high-pass. Hard cut leaves no energy below 250 Hz.
   n=len(x)
   pad=N(.05)
   xp=np.pad(x,(pad,pad))
   X=np.fft.rfft(xp)
   f=np.fft.rfftfreq(len(xp),1/SR)
   g=np.ones_like(f)
   g[f<=280]=0
   m=(f>280)&(f<380)
   g[m]=np.sin(.5*np.pi*(f[m]-280)/100)**2
   x=np.fft.irfft(X*g,n=len(xp))[pad:pad+n]
 else:
   x=filt(x,"highpass",28,2)
 fi=min(N(.002 if s["kind"]=="hit" else .004),len(x)//8)
 fo=min(N(.04),len(x)//5)
 x[:fi]*=np.sin(np.linspace(0,np.pi/2,fi))**2
 x[-fo:]*=np.cos(np.linspace(0,np.pi/2,fo))**2
 x[0]=x[-1]=0
 return x/np.max(np.abs(x))*10**(s["peak"]/20)

def mapping(s):
 n=s["name"]
 if s["kind"]=="hit":
   mixer="SFX/SFX_Combat/SFX_Hit"; vol="0.90-1.00"; spat="Partial 3D, 0.35"
 elif s["kind"]=="loop":
   mixer="SFX/SFX_Enemy/SFX_Enemy_Boss"; vol="0.70"; spat="Partial 3D, 0.6"
 elif s["kind"]=="high":
   mixer="SFX/SFX_Combat/SFX_Miss"; vol="0.85-1.00"; spat="Partial 3D, 0.5"
 else:
   mixer="SFX/SFX_Enemy/SFX_Enemy_Boss"; vol="0.85-1.00"; spat="Partial 3D, 0.5"
 if any(k in n for k in ["hydraulic_hiss","flurry_hiss","vent_pressure","ram_windup"]):
   mixer="SFX/SFX_Enemy/SFX_Enemy_Boss"; vol="0.70-0.85"
 if any(k in n for k in ["ground_slam_01","vent_burst_01","armor_engage","overdrive_start","phase_core","intro_","defeat_"]):
   mixer="SFX/SFX_Enemy/SFX_Enemy_Boss"
 if "intro_" in n or "phase_core" in n:
   spat="Partial 3D, 0.25"
 if s["group"]=="world":
   mixer="SFX/SFX_World"; spat="2D, 0" if "warning" in n else "3D, 1"
 if "footstep" in n:
   mixer="SFX/SFX_Movement"; vol="0.75-0.90"; spat="3D, 1"
 timed=any(k in n for k in ["vent_pressure","ram_windup","grab_toss","armor_engage","phase_core","intro_furnace","intro_retry","defeat_","steam_vent_warning","_loop"])
 pitch="1.00" if timed or s["kind"]=="loop" else ("0.98-1.02" if s["kind"]=="hit" else "0.96-1.04")
 if "armor_engage" in n: vol="0.80"
 if "phase_core" in n or "overdrive_start" in n: vol="0.80"
 return mixer,pitch,vol,spat

NOTES = r"""## Reused sounds

Only Rhea-specific replacements are new. Do not also play the generic default when a Rhea replacement is listed.

| Existing clips | Use for Rhea |
| --- | --- |
| Set 3 telegraph_white_01–02 | OnEnemyAttackStarted, white: Piston jab, Hook, Overdrive flurry 1–3 |
| Set 3 telegraph_white_long_01 | OnEnemyAttackStarted, white delayed attacks: Piston uppercut and Overdrive flurry 4 |
| Set 3 telegraph_red_01–02 | OnEnemyAttackStarted, red: Ground slam, Grab and toss, Charging shoulder ram, Vent burst. Never ducked |
| Set 3 perfect_parry_01–04 | OnParryResolved, Perfect |
| Set 1 parry_clang_01–04 | OnParryResolved, Normal |
| Set 4 player_guard_01–03; fallback set 3 guard_block_01–03 | OnParryResolved, Guard |
| Set 4 player_posture_break_01 | Player posture breaks after a Rhea attack |
| Set 3 player_damage_01–03 | OnParryResolved, Hit, from an FD2 arena steam vent; fallback for Rhea contact |
| Set 1 katana_hit_01–04; katana_hit_02 for heavy | OnPlayerAttackResolved, Hit, when the player hits Rhea |
| Set 5 enemy_block_01–03 | OnPlayerAttackResolved, Blocked |
| Set 5 enemy_armored_hit_01–02 | OnPlayerAttackResolved, Armored |
| Set 3 boss_stagger_01 | OnBossStaggered |
| Set 2 posture_break_01–02; set 3 deathblow_prompt_01 | OnBossBroken; prompt 0.15–0.25 s after the break |
| Set 2 dash_01–02 | OnDeathblowStarted, forced-break approach dash |
| Set 2 deathblow_finisher_01 / deathblow_finisher_02 | OnDeathblowImpact at 0.40 s, non-final / final |
| Set 3 phase_transition_stinger_01 | Temporary use on OnDeathblowStarted, non-final, at pitch 1.00 and volume 0.55. It is 2.667 s long; the new furnace transition covers the rest of Rhea's 3.00 s |
| Set 3 nameplate_slam_01 | OnBossNameplate: 3.00 s on first intro, start of retry intro |
| Set 3 boss_shutdown_01 | OnBossShutdown; new defeat layer underneath |
| Set 2 scrap_pickup_01–03 | OnBossRewardsGranted, once |
| Foundry ambience and boss pre-fight drone | Foundry arena and boss gate |
| Set 6 select_hover_02 | Rhea's existing selection-screen hover; no change |

## Playback notes

- Rhea is a placeholder name. Every row applies only when the attacker or boss is Rhea (G2). Noa can share the mechanical attacks, but the furnace sounds are Rhea's cosmetic presentation; keep these overrides in GirlData or equivalent per-boss data.
- The spec defines no literal attackId strings. Select moves by their BossMoveData identifiers. No attack may play twice from OnTelegraphStarted or OnHitboxChanged.
- Contact audio comes only from the player-side OnParryResolved: exactly one contact sound per contact. A miss plays only the movement sound from OnEnemyAttackActive. Ground slam and Vent burst are environmental events and play on OnEnemyAttackActive regardless of contact; if either also hits the player, reduce its contact sound by 3–4 dB.
- Neither the Rhea spec nor GDD §8.2 gives Rhea a kick attack, so no kick sound was made.
- Rhea's Phase 2 overdrive is her intensified state. Armor exists only for 1.0 s after a phase transition or a normal break timeout. OnPhaseChanged starts overdrive ignition, the overdrive loop and armor; reduce the armor sound by 6 dB in that simultaneous case.
- Fade interrupted tells, grabs, charge sounds and the phase-transition SFX over 20–40 ms. OnBossStaggered, OnBossBroken, player death and OnEncounterReset cancel active attack sounds. On OnBossGrabChanged Released, stop the toss sound; an interrupted grab releases early.
- Loops: whole file is periodic and is not faded at its edges. Fade in the overdrive loop over 0.15 s. Use one steam-vent loop source per arena vent, or one centered source; the spec emits one event for both vents. Stop vents on Idle or Disabled over 30–50 ms.
- Pause all gameplay audio with the pause menu. Hit-stop does not change SFX pitch. Reference hit-stops: 40 ms light, 70 ms heavy, 100 ms perfect parry, 60 ms normal parry, 120 ms posture break and deathblow.
- Intro skipping: fade out any remaining intro furnace or gauntlet sounds.
- All files are mono because they are positional gameplay sounds or short accents.
- Intended repository folder: Assets/_Game/Audio/sfx/2027-01-01-set8/. Import: ADPCM, Decompress On Load, Force to Mono, Normalize off; PCM is an option for the loops and main impacts.

## Tempo

Keep **160 BPM**. See the tempo section below.

## Regeneration

Run /workspace/jam-audio/sfx/.venv/bin/python make_sfx_2027-01-01_set8.py (Python 3 with numpy, scipy and soundfile). The script writes into its own folder, or into the folder passed as its first argument. These are placeholder sounds awaiting a listening pass in game.
"""

TEMPO = r"""Keep **160 BPM, 4/4**. Rhea is a heavy powerhouse, and half-time industrial drums at 160 BPM give an 80 BPM weight while keeping eight- and sixteenth-note motion for her punches. This separates her from the Duelist's 180 BPM speed without matching the 150 BPM Sector 1 and proposed Sector 3 tracks. The existing 3.00 s and 6.00 s sequences are exact whole bars and whole 60 FPS frames: one bar is 1.50 s, 90 frames and 72,000 samples. Keeping 160 avoids retiming those sequences. The overdrive flurry is not beat-locked: its middle punches start 0.43 s after their tells and land 0.50 s apart, which does not line up with the 0.375 s beat, and the spec says never to shorten startup to align with music.

Keep this tempo through both phases and add synchronized layers in Phase 2. Fade the outgoing music out at its next downbeat before the first intro, as the spec already says (or over 0.50 s if Sector 2 music has no defined tempo). Start each Rhea cue on bar 1 and resolve transitions in E minor with a common E pedal or a B-dominant chord. After the fight, fade Rhea out and start the printer or Sector 3 music on its own downbeat. Do not crossfade two different tempos for longer than one beat, and do not pitch-shift existing music to change tempo. The ratios are awkward: 150:160 = 15:16 and 160:180 = 8:9, so use downbeat cuts or short fades rather than beat-matched overlap. Making Sector 2 music 160 BPM as well would allow an optional bar-aligned entry, but is not required."""

def main():
 outdir=sys.argv[1] if len(sys.argv)>1 else os.path.dirname(os.path.abspath(__file__))
 os.makedirs(outdir,exist_ok=True)
 script=os.path.basename(__file__)
 rows=[]; meta=[]
 for s in sounds:
  y=finish(s)
  fn=s["name"]+".wav"
  sf.write(os.path.join(outdir,fn),y,SR,subtype="PCM_24")
  rows.append(f"| {fn} | {len(y)/SR:.3f} s | {s['desc']} | {s['event']} | {'yes' if s['loop'] else 'no'} | procedural, generated by {script}, original work |")
  mixer,pitch,vol,spat=mapping(s)
  meta.append(dict(file=fn,event=s["event"],kind=s["kind"],loop=s["loop"],mixer=mixer,pitch=pitch,vol=vol,spat=spat))
 notes=NOTES.replace("Keep **160 BPM**. See the tempo section below.",TEMPO)
 text=f"""# Rhea brawler placeholder SFX — set 8, 2027-01-01

{len(sounds)} original procedural sounds. All files are 48 kHz, 24-bit PCM, mono WAV. No third-party samples, no real or synthesized voices, and no AI music tools were used. Sources: docs/design/boss-sector2-rhea.md on claude-mode (content matches /workspace/jam-design/boss-sector2-rhea.md apart from one relative link) and GDD v0.5.7. Events marked (proposed) are suggestions.

| File | Duration | Description | Event | Loop | Source / license |
| --- | --- | --- | --- | --- | --- |
"""+chr(10).join(rows)+chr(10)*2+notes
 with open(os.path.join(outdir,"README.md"),"w") as fh:
  fh.write(text)
 if len(sys.argv)>2:
  with open(sys.argv[2],"w") as fh:
   json.dump(meta,fh,indent=2)

if __name__=="__main__":
 main()
