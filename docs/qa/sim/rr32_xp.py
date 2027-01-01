LevelXp = [0, 0, 60, 135, 210, 290, 440, 550, 720, 780, 840]

def level_for(xp):
    level = 1
    while level < 10 and xp >= LevelXp[level + 1]:
        level += 1
    return level

squads = {
    "S1 S1": 24 + 10,
    "S1 S2": 26 + 10,
    "S1 S3": 36 + 2,
    "S2 S1": 52 + 7,
    "S2 S2": 60 + 8,
    "S3 S1": 42 + 3,
    "S3 S2": 62 + 2,
    "S3 S3": 50 + 3,
    "S4 S1": 52 + 0,
    "S4 S2": 44 + 5,
    "S4 S3": 60 + 6,
    "Final S1": 52 + 2,
    "Final S2": 54 + 7,
}
boss = {"S1": 80, "S2": 100, "S3": 120, "Miyako": 120}
caches = {"home": 30, "S1 O1": 30, "S1 O2": 35, "S2 O1": 30, "S4 O1": 30}

def route(s4, optional):
    xp = caches["home"]
    xp += squads["S1 S1"] + squads["S1 S2"] + squads["S1 S3"] + boss["S1"]
    xp += squads["S2 S1"] + squads["S2 S2"] + boss["S2"]
    xp += squads["S3 S1"] + squads["S3 S2"] + squads["S3 S3"] + boss["S3"]
    if s4:
        xp += squads["S4 S1"] + squads["S4 S2"] + squads["S4 S3"] + boss["Miyako"]
    xp += squads["Final S1"] + squads["Final S2"]
    if optional:
        xp += caches["S1 O1"] + caches["S1 O2"] + caches["S2 O1"]
        if s4:
            xp += caches["S4 O1"]
    return xp

print("LevelXp", LevelXp)
for s4 in (False, True):
    for optional in (False, True):
        xp = route(s4, optional)
        print(f"S4={s4} optional={optional}: XP {xp}, level {level_for(xp)}")

# old S4_S1 bonus fallback added 10
old = route(True, False) + 10
print(f"old S4_S1 bonus fallback: XP {old}, level {level_for(old)}")

# pacing checkpoints, main path no optional
def walk(s4):
    xp = caches["home"]
    points = [("home", xp)]
    seq = [
        ("S1 S1", squads["S1 S1"]), ("S1 S2", squads["S1 S2"]), ("S1 S3", squads["S1 S3"]), ("S1 boss", boss["S1"]),
        ("S2 S1", squads["S2 S1"]), ("S2 S2", squads["S2 S2"]), ("S2 boss", boss["S2"]),
        ("S3 S1", squads["S3 S1"]), ("S3 S2", squads["S3 S2"]), ("S3 S3", squads["S3 S3"]), ("S3 boss", boss["S3"]),
    ]
    if s4:
        seq += [("S4 S1", squads["S4 S1"]), ("S4 S2", squads["S4 S2"]), ("S4 S3", squads["S4 S3"]), ("Miyako", boss["Miyako"])]
    seq += [("Final S1", squads["Final S1"]), ("Final S2", squads["Final S2"])]
    for name, add in seq:
        xp += add
        points.append((name, xp))
    return points

for s4 in (False, True):
    print("--- pacing", "with S4" if s4 else "Miyako picked")
    prev = 1
    for name, xp in walk(s4):
        lv = level_for(xp)
        mark = f" -> level {lv}" if lv != prev else ""
        print(f"  {name}: {xp} level {lv}{mark}")
        prev = lv
