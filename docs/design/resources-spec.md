# Resources spec: mana for special moves, stamina for parkour

> **v0.7.8 — REX MODE's decisions (Jan 2, 2027).** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**:
>
> 1. Sector 4 is **cut entirely**: Lantern Ward, Lantern Span, its three squads and the fight. The cut is final.
> 2. Miyako is a **stationary healer at the rest stops and the infirmary, with voiced lines**.
> 3. Her kit is **retired with no replacement**.
> 4. **Ending A:** Miyako stays out, and the bride's mask slip is unchanged.
> 5. **Add the two held final-approach squads now.** `FINAL_P1` and `FINAL_P2` are in every run and every build: 18 robots, about **+2.0 min skilled / +3.2 min first-timer**, **no XP and no scrap**. Total stays **842**.
> 6. The Pairing Lounge is the **engagement setting**; picking a girl means picking the House the hero marries into (`docs/lore.md:117`).
>
> **Run time (skilled / first-timer, min):** MVP **33.3 / 54.4**, Target **33.3 / 54.3**. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The 30+ minute floor and 45–60 minute target are our own, not jam rules.
>
> **This v0.7.8 block overrides any older line in this document, including the v0.7.7 block.** GDD v0.7.8 is the main reference.

> **v0.7.7 — Miyako companion (Jan 1, 2027).** **DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss. She is the hero's bodyguard and healer, the champion of his own House (`docs/lore.md:64-68`, `:112-116`; `docs/boss-art-answers.md:35-40`). GDD v0.7.7.
>
> - **Lantern Exchange (35 mana, 45 HP heal cap) is retired** with Miyako's fight. Its rows in the cost table and the heal-cap note are history. The mana refund rule for a cancelled cast no longer applies to it.
> - **Miyako's curse** is retired, so the curse and mana/stamina note is history.
> - **Stamina table, S4 rows:** the Lantern Span legs are cut with Sector 4. The S2, S3 and other jump quests are unchanged.
> - **Rest stops:** the four rest stops (S1-RC, S2-RC, S3-RC, FINAL-RC) still refill HP, posture, mana and stamina. Miyako stands there as a healer and speaks voiced lines (v0.7.8), but the refill rules and amounts do not change. Her presence is presentation only.
> - Signature slots stay **1 (MVP) / 3 (Target)**. No new ability replaces Lantern Exchange.
> - **Final-approach squads (v0.7.8):** `FINAL_P1` and `FINAL_P2` give no XP or scrap. Perfect parries and optional bonus deathblows still give mana, and clearing `FINAL_P2` restores 30 HP once.
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

> **Status:** the resource rules are **DECIDED by REX MODE, Jan 1, 2027, 4:24 PM ET**: rest stops "replenish mana, stamina, health"; "special moves should cost some mana, and stamina is used for the 'parkour' moves". HUD colours are **DECIDED (coordinator), open to change if REX MODE objects**. Other numbers and refill gains are **PROPOSED** unless marked otherwise.
> **Coordinator calls, 4:36 PM ET, each DECIDED (coordinator), open to change if REX MODE objects:** the ground dodge stays free; Reversed Tide's cooldown drops to **2.0 s** so mana is the main gate, and the level-7 cooldown reduction is removed; printers refill **HP** too, along with mana and stamina.
> **Written by:** Jam Game & Boss Designer (Grok Bot), Jan 1, 2027, America/New_York.
> **Checked against:** GDD v0.7.1 (§3, §4.2, §4.4, §4.7, §5, §5.1, §10.2, §10.5, §10.6), `player-controller-tuning.md` §10.3, `levelup-unlocks-lv3-6.md`, `home-base-spec.md` §4, `camera-spec.md`, `sector4-miyako-stretch-spec.md` §4, and `claude-mode` at **`58a5f9b`** (read-only).
> **Signature moves:** REX MODE approved building the stolen signature moves as real moves (4:25 PM). This spec defines the mana system and **cost bands**; the per-move costs are assigned in `signature-moves-spec.md` §4 and repeated in §1.2 below so both stay in sync.
> **Companion:** [sector-structure-spec.md](sector-structure-spec.md). Build brief: [unity-brief-resources.md](unity-brief-resources.md).

## 0. Summary

| Resource | Used by | Max | Refill |
|---|---|---|---|
| **Mana** | Reversed Tide quick draw, every stolen signature move | **100** at level 1, **+5 per level**, **145** at level 10 | Rest checkpoints, printers, respawn; **+6** per perfect parry, **+15** per deathblow |
| **Stamina** | Double jump, air dash, wall run, wall jump, cliff dive, self-catch | **100**, fixed | Grounded regeneration **50/s** after **0.25 s**; rest checkpoints, printers, respawn, landing pads |

**Free and unchanged:** basic katana attacks (light string, heavy, charged heavy, dash strike, air attacks, riposte), parry and guard, the single jump, and the **ground dodge**.

## 1. Mana

### 1.1 Maximum and growth (PROPOSED)

| Level | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Max mana | 100 | 105 | 110 | 115 | 120 | 125 | 130 | 135 | 140 | 145 |

- A level-up raises max mana by 5 and adds 5 mana, like the HP rule (GDD §10.5).
- Mana starts full at the start of a run, after T0 and at the home base.

### 1.2 Costs (PROPOSED)

| Move | Cost | Cooldown |
|---|---:|---|
| **Reversed Tide** quick draw (V / D-pad Right) | **15** | **2.0 s** at every level (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM; was 4.0 s, 3.0 s from level 7) |
| Signature move, **light** band | **15** | Its own cooldown, unchanged |
| Signature move, **medium** band | **25** | Its own cooldown, unchanged |
| Signature move, **heavy** band | **35** | Its own cooldown, unchanged |
| Level-up moves (Dash strike, Closing Current, Anvil Rise, Crosswind Pair, Drop Anchor, Backcurrent) | **0** | — |

- **Per-move band assignment and exact costs live in `signature-moves-spec.md` §4.** Bands are a guide: a cheap, frequent move is light; a standard attack is medium; a strong or lasting effect is heavy. Assigned costs (PROPOSED):

| Move (ID) | Girl | Band | Mana |
|---|---|---|---:|
| Command Sweep (`CommandSweep`) | Lian | Medium | 25 |
| Wheelstep Rhythm (`WheelstepRhythm`) | Iris | Medium | 25 |
| Pocket Astrolabe (`PocketAstrolabe`) | Astra | Medium | 25 |
| Foldstep Draw (`FoldstepDraw`) | Kaede | Medium | 25 |
| Second Step (`SecondStep`) | Mireille | Medium | 25 |
| Foundry Piston (`FoundryPiston`) | Rhea | Heavy | 35 |
| Catchline Draw (`CatchlineDraw`) | Noa | Light | 15 |
| Field Prism (`FieldPrism`) | Vela | Heavy | 35 |
| Lantern Exchange (`LanternExchange`) | Miyako | Heavy | 35 |
- **Why Reversed Tide keeps a short cooldown (**DECIDED (coordinator), open to change if REX MODE objects**: 2.0 s, 4:36 PM):** mana is the main gate on how often specials can be chained across a fight, and the short cooldown only stops back-to-back presses inside one combo. A full level-1 bar gives at most 6 quick draws (90 mana) before refills, and never faster than one per 2 s. Removing the cooldown entirely would let a player dump the bar in a few seconds.
- **Level 7 (removing the reduction and its replacement: DECIDED (coordinator), open to change if REX MODE objects):** the level-7 reduction to 3.0 s is removed, so the cooldown is 2.0 s at every level. Replacement for the level-7 grant: **Quick-draw upgrade I — mana refund:** each Reversed Tide that hits at least one enemy refunds **5 mana**. Level 8 (28 / 30 damage) is unchanged.
- **Not enough mana:** the move does not start, no cooldown starts, and the mana bar flashes once with a short dry "empty" click. Buffered presses follow the existing buffers and are dropped if mana is still short when they would execute.
- Mana is spent when the move starts. If the move is cancelled before its active frames by a hit, stagger or the giant-punch spectacle, refund **half** the cost (PROPOSED). Lantern Exchange already cancels without cooldown if hit during startup (GDD §10.2); it also refunds all mana in that case.
- Ability refinements (levels 2–3) raise damage only (GDD §10.2) and do not change mana cost.

### 1.3 Gains and refills (PROPOSED)

| Source | Mana |
|---|---:|
| Perfect parry | **+6** |
| Normal parry | 0 |
| Deathblow (any fodder robot R-1–R-10, optional; or boss segment) | **+15** |
| Fodder robot dies at 0 HP | 0 direct mana |
| Rest checkpoint | full |
| Any printer, including the home base | full |
| Respawn after death or Retry | full |
| Home base arrival | full |

- Gains never exceed max mana.
- **Focus:** the old target-tier Focus resource (GDD §4.4; `Player/PlayerVitals.cs:39`, `Data/CombatTuning.cs:27-30`) is **superseded by mana** for special moves. Keep the Focus field in saves for compatibility, hide it from the HUD, and do not spend it.

### 1.4 Combat flow check

A typical squad fight: 3–5 perfect parries (+18 to +30) and 3 optional deathblows (+45) give about **+63 to +75** mana, so a player who parries well can keep using specials. Every fodder robot also dies at 0 HP (**DECIDED**, REX MODE, 4:48 PM ET), giving the same scrap and no direct mana. With 3–5 perfect parries and only 1 deathblow, the player gains **+33 to +45**. A player who never parries relies on optional deathblows and rest stops. Mana never blocks basic attacks, parry or dodge, so an empty bar never stops the core combat loop.

## 2. Stamina

### 2.1 Costs (PROPOSED)

| Move | Cost | Notes |
|---|---:|---|
| Single jump | **0** | Free |
| Ground dodge | **0** | §2.3 |
| Air dash | **15** | Same button as dodge, used in the air |
| Double jump | **12** | |
| Wall run | **6** on attach + **8 per second** on the wall | A full 1.6 s wall run costs 18.8 |
| Wall jump | **8** | |
| Cliff dive | **6** | |
| Self-catch | **6** | |
| Ledge grab / mantle, grind rail, lifts, car rides | **0** | |

### 2.2 Regeneration (PROPOSED)

- **Grounded:** regeneration starts **0.25 s** after landing or after the last stamina spend on the ground, at **50 per second**. Empty to full takes 2.0 s.
- **Airborne, not on a wall:** no regeneration.
- **Wall-running:** no regeneration; the wall-run drain applies.
- **Coyote time:** while coyote time runs, the hero counts as grounded for regeneration.
- Regeneration uses scaled gameplay time and pauses during hit-stop and pause.

### 2.3 Dodge decision: ground dodge stays free (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM)

- The dodge is the answer to **red** attacks, which must be dodged or jumped (GDD §4.2). If dodging cost stamina, a player who spent stamina on parkour, or who dodged several times in a row, could be unable to answer a red attack. That would make a fair hit feel unfair and blur the white/red reading.
- Dodge i-frames (0.00–0.20 s) and the 0.45 s cooldown already limit dodge spam (GDD §4.7).
- REX MODE said stamina is for the "parkour" moves. The ground dodge is a combat move; the **air dash** is the parkour use of the same button, so only the air dash costs stamina.
- Fallback if REX MODE wants the dodge to cost something: **5 stamina, with a floor**: the dodge always works if stamina is above 0, and stamina never drops below 0. Not recommended.

### 2.4 Not enough stamina

- A parkour move that costs more than the current stamina does not start, except under the soft-lock guard (§3).
- The stamina bar flashes once. No sound louder than the mana click.

## 3. Soft-lock guard (PROPOSED)

Stamina must never trap the player in a jump quest. Four layers:

1. **Full at the start:** entering a jump quest (its start checkpoint) sets stamina to full. Rest checkpoints and printers before it also refill.
2. **Landing pads refill:** every safe landing deck inside a jump quest is a **landing pad**. Standing on it for **0.25 s** refills stamina to full. Every jump-quest gap in the layouts lands on such a deck, so each required gap starts from full stamina.
3. **Required moves never refused:** a traversal move that the current gap requires is never blocked by low stamina. If stamina is short, the move still happens and stamina drops to 0. This covers edge cases such as a double jump used in combat just before a gap.
4. **Respawn refills:** fall recovery, death and Retry refill stamina to full.

**Budget rule:** each required chain between two landing pads must cost **at most 60** stamina, leaving a 40 margin on a full 100 bar.

### 3.1 Worst-case chains per jump quest

Costs: air dash 15, double jump 12, wall run 6 + 8/s, wall jump 8, cliff dive 6, self-catch 6.

| Jump quest | Required chain between pads | Cost | Margin from 100 |
|---|---|---:|---:|
| **S1** skybridge gaps | Longest air-dash gap (G02, G04, G05, G06, G16, G20): jump + air dash | 15 | 85 |
| S1 | Timed shuttle gap with a correction: jump + air dash, and a second air dash is impossible in one airtime anyway (1 charge) | 15 | 85 |
| S1 | Facade stepping platforms G09–G11: single jumps | 0 | 100 |
| **S2** | G1: jump + double jump + air dash | 27 | 73 |
| S2 | W1: jump + wall run ~1.2 s (6 + 9.6) + air dash to be safe | 30.6 | 69.4 |
| S2 | W2: jump + wall run ~0.9 s (13.2) + wall jump (8) + wall run ~1.2 s (15.6) | 36.8 | 63.2 |
| **S3** | S3-A: cliff dive + self-catch | 12 | 88 |
| S3 | S3-B: jump + double jump + air dash | 27 | 73 |
| S3 | S3-C: jump + wall run ~1.2 s (15.6) + wall jump (8) + wall run ~1.3 s (16.4) | 40 | 60 |
| **S4** | L1 double jump + air dash | 27 | 73 |
| S4 | L2 wall run + wall jump + wall run | ~37 | ~63 |
| S4 | L3 cliff dive + self-catch | 12 | 88 |

Every chain is within the 60 budget. Optional caches may cost more; a player who runs dry on an optional route can drop back, and fall recovery refills stamina.

**Air dash in combat:** air dashes in squad fights cost stamina too. Squad decks are flat, so this never blocks progress; landing restores stamina within about 2 s.

## 4. Rest checkpoints and printers

- **Rest checkpoint:** on entering the rest room, or on touching the rest pad, set **HP, mana and stamina to full** and posture to 0. Show "Rested" for 1.5 s. REX MODE: rest stops "replenish mana, stamina, health".
- **Printers (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM):** opening any printer UI, on the route or in the base, refills **HP**, mana and stamina to full. This makes the printer tier perks P1 (+15 HP per visit) and P3 (full HP and posture per visit) redundant; replacement perks in home-base-spec.md §4.2 are P1 +10 max mana and P3 posture reset per visit plus +5% posture damage from signature moves (**DECIDED (coordinator), open to change if REX MODE objects**).
- **Home base:** arriving at the base refills HP, mana and stamina.
- Rest stops give no XP or scrap.

## 5. Consistency checks

| Rule | Check | Result |
|---|---|---|
| **Lantern Exchange 45 HP heal cap** (`Player/KatanaCombatController.cs:594`) | Mana pays for the cast; the heal amount and the 45 HP cap per boss encounter are unchanged. Rest-stop healing is separate and does not count toward the cap | Consistent |
| **0.12 s input buffers** (jump buffer `Data/MovementTuning.cs:23`; parry and dash 0.12 s proposed in `player-controller-tuning.md` §10.3) | Resource checks happen when a buffered move executes, not when it is pressed. Buffers are not shortened or lengthened. Note: the dash currently uses `actionBuffer` **0.20 s** (`Data/MovementTuning.cs:31`); this spec does not change it | Consistent |
| **Miyako's curse and heal** | Curse damage and healing ignore mana and stamina. Rest stops are outside her arena, so curse stacks (10 s) expire before any rest. Retry refills mana and stamina and clears curse as today | Consistent |
| **Home-base printer and caster perks** | Printers now refill HP to full (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM), so P1 (+15 HP) and P3 (full HP and posture) are redundant. `home-base-spec.md` §4.2 replacements: P1 +10 max mana; P3 posture reset per visit plus +5% posture damage from signature moves (**DECIDED (coordinator), open to change if REX MODE objects**); tier costs stay 100 / 160 / 310 | Changed |
| **Level 7 quick-draw cooldown** | Reduction removed (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM): 2.0 s at every level; replacement is a 5 mana refund when a Reversed Tide hits at least one enemy (**DECIDED (coordinator), open to change if REX MODE objects**); mana cost stays 15 | Changed |
| **Giant-punch spectacle parry** | Costs nothing | Consistent |
| **Camera HUD** | §6 | Consistent |

## 6. HUD placement (PROPOSED) and colours (DECIDED (coordinator), open to change if REX MODE objects)

Current HUD: a top-left prototype panel (`UI/CombatHud.cs:84`) with HP at y 44 (`:92`), curse pips at y 62 (`:93`), posture at y 78 (`:94`) and the level/XP/wallet line at y 100 (`:106`).

**Placement:**
- Expand the top-left panel downward.
- **Mana bar:** directly under posture, at y ≈ 100, same width as HP; move the level/XP/wallet line to y ≈ 122.
- **Stamina bar:** directly under mana, at y ≈ 118, same width; level line moves to y ≈ 140. Panel height grows from 184 to about 224.
- Stamina bar **fades to 40% opacity 2.0 s after it refills to full** while grounded, and returns at once when stamina is spent. Mana is always visible once Reversed Tide is available.
- Labels "MANA" and "STA" sit inside the bars, so colour is not the only cue. Mana gets a small diamond icon; stamina gets a chevron icon.
- Low mana or stamina: the bar outline pulses once when a move is refused.

**Colours:**

| Bar | Colour | Notes |
|---|---|---|
| **Mana** | **#4F7CFF** (periwinkle blue; **DECIDED (coordinator), open to change if REX MODE objects**) | Not white, red, astral cyan, printer purple, chartreuse or magenta |
| **Stamina** | **#FF9F1C** (orange; **DECIDED (coordinator), open to change if REX MODE objects**) | Same exclusions |
| Panel background | dark **#10141C** at 80% | Keeps both bars readable against the Synthwave cyan grid |

CIE76 distance (ΔE) to reserved and nearby colours:

| Colour | white | red #E0402F | astral #00F0FF | purple #8E5BD8 | chartreuse #B6FF3B | magenta #E83BD0 | HP bar | posture gold | grid cyan #20C8D8 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Mana #4F7CFF | 87 | 121 | 90 | **24** | 171 | 60 | 105 | 139 | 81 |
| Stamina #FF9F1C | 83 | 49 | 118 | 134 | 79 | 126 | 59 | **27** | 111 |

- Mana is closest to printer purple (ΔE 24), but purple is used on world interactables, not on HUD bars, and the mana bar carries its label and icon.
- Stamina is closest to the posture gold (ΔE 27) and cache gold; the label, icon and position separate them.
- Neither colour is used for telegraphs, and neither bar overlaps the safe frame rules in `camera-spec.md` §2.4, because the panel is a fixed HUD area.
- The mana and stamina bar colours above are coordinator decisions. Elf owns the remaining final UI colours.

## 7. Open questions for REX MODE

Closed by the coordinator at 4:36 PM, each **DECIDED (coordinator), open to change if REX MODE objects**:
- Ground dodge stays free (§2.3).
- Reversed Tide cooldown is 2.0 s, and the level-7 reduction is removed (§1.2).
- Printers refill HP too, along with mana and stamina (§4).

Closed in v0.7.4, each **DECIDED (coordinator), open to change if REX MODE objects**:
- Mana HUD **#4F7CFF** and stamina HUD **#FF9F1C** (§6).
- Level 7 replacement: a Reversed Tide that hits at least one enemy refunds 5 mana (§1.2).
- Printer P1 +10 max mana; P3 posture reset per visit plus +5% posture damage from signature moves (§4).

No resource questions for REX MODE remain open here.

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: clarified mana gains for fodder deaths at 0 HP and optional deathblows for GDD v0.7.5. Add to `AI_DISCLOSURE.md` when committed.
