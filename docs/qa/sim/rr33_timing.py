#!/usr/bin/env python3
"""Static picked-Miyako run-time estimate for rr33. Not a played run.

Picked Miyako (G9) skips Sector 4 (RunState.BeginRun).
MVP build uses mvpHpPerSegment when set: Sector 2 Iris/Rhea 280, not 360.
"""

SPEED = {"skilled": 7.2, "first": 4.8}  # run 8.0, sprint 10.5; averages include turns

TRAVEL = {
    "tutorial": 80,
    "home": 30,
    "sector1": 646,
    "sector2": 250,
    "sector3": 360,
    "final": 90,
}

SQUAD_HP = {
    "tutorial": 40,
    "sector1": 3*40 + (2*40 + 30) + (2*40 + 2*50),  # 410
    "sector2": (4*40 + 2*30) + (5*40 + 2*30),        # 480
    "sector3": (4*40 + 30) + (4*40 + 3*30) + (5*40 + 30),  # 670
    "final": (4*40 + 2*30) + (3*40 + 3*30),          # 430
}
WAVES = {"tutorial": 1, "sector1": 3, "sector2": 2, "sector3": 3, "final": 2}
SPAWN_DELAY = 0.8 + 0.8  # trigger wait plus spawn

BOSS_HP = {"lian": 300*2, "iris": 280*2, "astra": 320*3, "heptarch": 360*3}
# intros + transitions + shrink, seconds
BOSS_SCRIPTED = {
    "lian": 5.33 + 2.67,
    "iris": 6.0 + 1.2,
    "astra": 6.4 + 6.4*2 + 1.2,
    "heptarch": 6.86 + 6.86*2,
}
DEATHBLOWS = 0.9 * (2 + 2 + 3 + 3)

RAW_DPS = {"skilled": {"robot": 16.0, "boss": 14.0}, "first": {"robot": 9.0, "boss": 8.0}}
# Fraction of time the player is actually dealing damage. Bosses spend time in
# telegraphs, recoveries, and invulnerable transitions; squads are capped at two attackers.
UPTIME = {"skilled": {"robot": 0.70, "boss": 0.32}, "first": {"robot": 0.45, "boss": 0.22}}

OPENING = 27.0
PICK = {"skilled": 20.0, "first": 45.0}
GEAR_TEARS = 3 * 2.5
ENDING = 18.0 + 12.0
OVERHEAD = {"skilled": 70.0, "first": 160.0}  # printers and route locks
DEATHS = {"skilled": 20.0, "first": 8 * 28.0}
HOME_VISITS = {"skilled": 1.5 * 60.0, "first": 2.6 * 60.0}  # designer +1.5 / +2.6 with final-approach visit

DESIGNER_SKILLED = 30.133
DESIGNER_FIRST = 48.9

def run(kind, adjusted):
    rows = []
    rows.append(("travel", sum(TRAVEL.values()) / SPEED[kind]))
    squad = 0.0
    for name, hp in SQUAD_HP.items():
        dps = RAW_DPS[kind]["robot"] * (UPTIME[kind]["robot"] if adjusted else 1.0)
        squad += hp / dps + WAVES[name] * SPAWN_DELAY
    rows.append(("squads", squad))
    boss = 0.0
    for name, hp in BOSS_HP.items():
        dps = RAW_DPS[kind]["boss"] * (UPTIME[kind]["boss"] if adjusted else 1.0)
        boss += hp / dps + BOSS_SCRIPTED[name]
    boss += DEATHBLOWS + GEAR_TEARS
    rows.append(("bosses, intros, gear-tears", boss))
    rows.append(("opening, pick, ending", OPENING + PICK[kind] + ENDING))
    rows.append(("printers and locks", OVERHEAD[kind]))
    rows.append(("deaths and retries", DEATHS[kind]))
    base = sum(v for _, v in rows)
    rows.append(("home-base visits (designer allowance)", HOME_VISITS[kind]))
    return rows, base, base + HOME_VISITS[kind]

print("Picked-Miyako static timing estimate, main ab4bf66")
print("Squad HP", SQUAD_HP, "total", sum(SQUAD_HP.values()))
print("Boss HP MVP", BOSS_HP, "total", sum(BOSS_HP.values()))
print("Travel metres", sum(TRAVEL.values()))
for adjusted in (False, True):
    print("===", "uptime-adjusted" if adjusted else "continuous-DPS lower bound", "===")
    for kind in ("skilled", "first"):
        rows, base, with_home = run(kind, adjusted)
        print(f"--- {kind}")
        for name, sec in rows:
            print(f"  {name}: {sec:.1f} s ({sec/60:.2f} min)")
        print(f"  TOTAL without home visits: {base:.1f} s ({base/60:.2f} min)")
        print(f"  TOTAL with home visits: {with_home:.1f} s ({with_home/60:.2f} min)")
        target = DESIGNER_SKILLED if kind == "skilled" else DESIGNER_FIRST
        print(f"  vs designer {target:.2f} min: {(with_home/60) - target:+.2f} min")
