# Sector 1 Greybox Layout Spec — Skybridge Causeway to Boss Gate

> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

*Unity URP · Sources: GDD v0.3 (`GDD.md`, source of truth), `overview-2027-01-01.md`, `player-controller-tuning.md`, and the World Artist's Sector 1 kit. Level geometry not specified by these sources is proposed. All characters are clearly adult and the content is livestream-safe.*

**Summary:** **648 m** horizontal length from Sector 1 start to the boss gate, descending **26 m**. First-run target **5.0 min**: 2.5 min traversal + 2.5 min squad combat. The 24 m boss arena lies beyond the gate. **Boss retries start at the boss gate checkpoint, CP2**, directly outside the boss gate.

> **GDD v0.6.1:** Sector 1 is a linear corridor before boss slot 1. The player has only the **single jump and air dash** here. No double jump, wall run, wall jump or cliff dive is required or available. T0 uses two 4 m jumps across its final gap, and the home-base K1 printer room is flat. Enable the intermediate platforms at G09, G10 and G11 in **both MVP and Target**.

## 1. Coordinates and measurement

- Unity coordinates: **+Z forward, +X right, +Y up**. Origin = center of the Sector 1 entrance at floor level.
- Platform sizes are **width X × length Z**. Unless stated otherwise, platforms are centered on X = 0.
- **2 m module adopted.** All platform sizes, main platform heights, gap distances and arena dimensions are multiples of **2 m**. All Z boundaries also fall on the 2 m grid.
- **1 m half-step exceptions:** car roofs are **1 m** high, and raised squad-arena pads are **+1 m**. Both are below the 2.2 m jump height. A 2 m step would be above the controller's suggested 1.8 m climb and would reduce level jump reach to 3.80 m, making car boarding less forgiving. No critical-path gap or main platform elevation uses a half-step.
- Y is the walkable top surface. Decks are **0.5 m thick** to match the art kit; floating buildings are **10 m tall** below their roofs (kit B1).
- Gaps are measured **edge to edge**. Moving-building coordinates below are reference positions; their motion is defined in §4.2.

## 2. Shared movement assumptions and derived gaps

Retune this table together with `player-controller-tuning.md`; reach values below use its §9. **Baseline:** running speed, one air dash, full-height jumps. No double jump, sprint, grind rails, ledge grabs or post-boss Twin Thrusters are required anywhere.

| Parameter | Value | Source | Layout consequence |
|---|---|---|---|
| Run speed | 8.0 m/s; accel 40 m/s² | GDD | Give at least 3 m of run-up before every required jump; 0.2 s reaches full speed |
| Jump | Height 2.2 m; apex 0.38 s; gravity down 45 m/s² | GDD; controller preserves height and apex time | Level jump reach **5.54 m** |
| Air dash | 5.0 m in 0.18 s; cooldown 0.45 s; 1 charge | GDD | One air dash per gap |
| Air-dash vertical behavior | Gravity suspended during the dash; adds the full **5.0 m** | Proposed in controller spec | Level jump + air dash reach **10.54 m** |
| Wall-run | 8.5 m/s for up to 1.6 s | GDD | Maximum **13.6 m**; controller suggests 10 m of actual wall-running |
| Wall-run drift | Controller §5: 0.35 m down after 1.0 s; about 0.57 m after 1.18 s; 1.40 m after 1.60 s | Proposed in controller spec | The initial jump gives enough height to land on a level deck |
| Wall jump | 6 m/s away from wall + jump height | GDD | Not required on the critical path |
| Ledge grab / coyote time / jump buffer | Mantle 0.35 s; coyote 0.12 s; buffer 0.12 s | GDD | Forgiveness only; not counted in reach |
| Player capsule | Radius 0.35 m; height 1.8 m | Proposed in controller spec | Used for traffic clearance |

**Derived reach**, where ΔY = landing height − takeoff height:
`J = 8 × (0.38 + sqrt(2 × (2.2 − ΔY) / 45))`; `A = J + 5`.

| ΔY | Jump reach | Jump + air dash reach | Gaps used | Margin at aligned / normal gap |
|---|---:|---:|---|---|
| +1 m (car roof) | 4.89 m | 9.89 m | 1 m lateral gap from adjacent sidewalk/median to car | 3.89 m |
| 0 m | **5.54 m** | **10.54 m** | 4 m jumps; 8 m air-dash jumps; 12 m wall-runs | 4 m: **1.54 m (28%)**; 8 m: **2.54 m (24%)** |
| −2 m | 6.50 m | 11.50 m | 4 m jump; 8 m air-dash jump | 4 m: **2.50 m (38%)**; 8 m: **3.50 m (30%)** |

- The controller suggests a 7.5 m maximum for air-dash gaps. This layout uses **8 m**, as requested for the modular layout: 6 m is only 0.46 m beyond a level plain jump and 0.50 m shorter than a plain jump dropping 2 m. At 8 m, the player still has 2.54 m to spare.
- **Former wall-run gaps (v0.6.1):** G09, G10 and G11 each use their intermediate platform, creating two **4 m** single jumps. Walls are decorative.
- Timed gaps at their farthest point are **12 m**, beyond the corresponding jump + air dash reach.
- Reapply these checks if the controller changes.

## 3. Beat map

Individual minute values are rounded to two decimals; the seconds columns are exact. Traversal time includes waiting, first-run mistakes and an allowance for optional detours (about 8 s in beat 3 and 8 s in beat 11). Running 648 m uninterrupted takes 81 s.

| Beat | Name | Purpose | Z range (m) | Traversal (s) | Combat (s) | Target min | Mechanics introduced |
|---|---|---|---|---:|---:|---:|---|
| 1 | Skybridge Causeway | Spectacle | 0–48 | 9 | 0 | 0.15 | Loudspeaker taunt; run along the causeway |
| 2 | Broken causeway | Teach | 48–88 | 10 | 0 | 0.17 | Running jump; jump + air dash |
| 3 | Floating buildings | Teach / Test | 88–196 | 33 | 0 | 0.55 | Moving platforms; timed jumps; optional scrap detour |
| 4 | Facade stepping platforms | Teach / Test | 196–304 | 23 | 0 | 0.38 | Single jumps across intermediate platforms; descent to city |
| 5 | City traffic lesson | Teach | 304–350 | 15 | 0 | 0.25 | Traffic hazards; crossing signals; car-roof boarding |
| 6 | Squad 1: Overpass plaza | Test | 350–368 | 0 | 45 | 0.75 | 3× Striker |
| 7 | Collapsed highway | Test / Spectacle | 368–428 | 15 | 0 | 0.25 | Riding car roofs across a gap |
| 8 | Squad 2: Parking deck | Test | 428–448 | 0 | 50 | 0.83 | 2× Striker + 1× Gunner; cover |
| 9 | Oncoming traffic | Test | 448–476 | 9 | 0 | 0.15 | Crossing faster lanes and oncoming traffic |
| 10 | Squad 3: Interchange | Test | 476–498 | 0 | 55 | 0.92 | 2× Lancer + 1× Striker |
| 11 | Underground tunnels | Test | 498–622 | 29 | 0 | 0.48 | Scripted drop; broken slabs and pipes; optional cache |
| 12 | Printer and boss gate | Rest | 622–648 | 7 | 0 | 0.12 | Printer; boss gate checkpoint; boss arena entrance |
| | **Total to boss gate** | | **0–648** | **150** | **150** | **5.00** | |
| — | Sector 1 Duelist (beyond gate) | Test | 648–672 | — | 330 | 5.50 | Boss fight; separate from the 5.00 min above |

## 4. Per-beat layout

### 4.1 Beats 1–2 — Skybridge Causeway and broken spans

| Element | Z (m) | Size X × Z (m), or gap | Top Y (m) | Traversal / notes |
|---|---|---|---|---|
| A1 Skybridge Causeway | 0–48 | 12 × 48 | 0 | — |
| **G01** A1 → A2 | 48–52 | **4 m gap** | — | Jump; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| A2 Broken deck | 52–64 | 8 × 12 | 0 | — |
| **G02** A2 → A3 | 64–72 | **8 m gap** | — | Jump + air dash; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| A3 Launch deck | 72–88 | 8 × 16 | 0 | — |

- **CP0**, sector-start checkpoint, at (0, 0, 2). A back wall at Z = 0 prevents leaving the sector backward.
- A1 has 1 m side rails (proposed). At **Z = 6**, trigger the assigned boss's loudspeaker taunt and subtitles without stopping movement. Use the saved `RunLineup`; support Lian, Kaede and Mireille.
- Show a jump prompt at Z = 40 and an air-dash prompt on A2 at Z = 54.
- Background floating buildings frame the end of A3.

### 4.2 Beat 3 — Floating buildings

| Element | Z (m) | Size X × Z (m), or gap | Top Y (m) | Traversal / notes |
|---|---|---|---|---|
| **G03** A3 → FB1 | 88–92 | **4 m gap** | — | Jump; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| FB1 Lateral floating building | 92–100 | 8 × 8 | 0 | Reference position; motion below |
| **G04** FB1 → M1 | 100–108 | **8 m gap** | — | Jump + air dash; ΔY -2 m; reach 6.50 m jump / 11.50 m with air dash |
| M1 Rest deck | 108–120 | 12 × 12 | -2 | — |
| **G05** M1 → FB2 | 120–128 | **8 m gap** | — | Jump + air dash; timed; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| FB2 Z shuttle building | 128–136 | 8 × 8 | -2 | Reference position; motion below |
| **G06** FB2 → M2 | 136–148 | **12 m gap** | — | Jump + air dash; timed; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| M2 Optional-route junction | 148–162 | 8 × 14 | -2 | — |
| **G07** M2 → FB3 | 162–166 | **4 m gap** | — | Jump; timed; ΔY -2 m; reach 6.50 m jump / 11.50 m with air dash |
| FB3 Z shuttle building | 166–174 | 8 × 8 | -4 | Reference position; motion below |
| **G08** FB3 → M3 | 174–186 | **12 m gap** | — | Jump; timed; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| M3 Sky landing | 186–196 | 8 × 10 | -4 | — |

**Motion (proposed):** each building pauses so the player can read it. `offset` is displacement from the reference position. Shuttle transfers use smoothstep interpolation, `s(u) = 3u² − 2u³`. **Amplitude** is half the distance between the two extremes; total travel is twice the amplitude.

| Building | Axis | Amplitude | Period | Cycle |
|---|---|---:|---:|---|
| FB1 | X | 4 m | 6 s | Hold X = 0 for 1.5 s → excursion to +4 m and back in 1.5 s → hold X = 0 for 1.5 s → excursion to −4 m and back in 1.5 s. Each excursion uses `offset = ±amplitude × sin²(πu)` |
| FB2 | Z | 2 m | 7 s | Hold offset 0 for 1.5 s → move to +4 m in 2.0 s → hold +4 m for 1.5 s → return in 2.0 s |
| FB3 | Z | 4 m | 8 s | Hold offset 0 for 1.75 s → move to +8 m in 2.25 s → hold +8 m for 1.75 s → return in 2.25 s |

| Jump | Gap at reference position | Gap at opposite extreme | When to jump |
|---|---|---|---|
| G03 / G04, FB1 | 4 m / 8 m | Lateral offset ±4 m; forward gaps unchanged | While FB1 is centered. This first lesson is forgiving: the player can steer diagonally to correct |
| G05, M1 → FB2 | 8 m | 12 m | FB2 at **near** end; air dash |
| G06, FB2 → M2 | 12 m | 8 m | FB2 at **far** end; air dash |
| G07, M2 → FB3 | 4 m | 12 m | FB3 at **near** end; plain jump |
| G08, FB3 → M3 | 12 m | 4 m | FB3 at **far** end; plain jump |

- Entry and exit edge strips turn **cyan with a check-shaped icon** during the corresponding hold, and amber while waiting. Play a soft cue when a window opens. Each signaled window lasts 1.5–1.75 s.
- FB2 and FB3 carry the player forward between the entry and exit windows. At the farthest end of each gap, the stationary building is beyond the baseline kit's reach: 12 m versus 10.54 m on level ground or 11.50 m when dropping 2 m.
- FB2 starts its cycle at 0 s; FB3 starts **2 s** into its cycle (proposed). Cycles are deterministic and use scaled game time.
- Refresh the air dash on landing. **M1** is a safe rest deck; no healing is implied.

```text
Top view, beat 3 (not to scale; +Z to the right)

[A3] -4m- [FB1 ↔X] -8m- [M1] -8..12m- [FB2 ↔Z] -12..8m- [M2]

M2 continuation:  [M2] -4..12m- [FB3 ↔Z] -12..4m- [M3]
O1 branch (-X):   [M2] -4m- [O1a] -8m- [O1b cache 30]   (return the same way)
```

### 4.3 Beat 4 — Wall-run facades

| Element | Z (m) | Size X × Z (m), or gap | Top Y (m) | Traversal / notes |
|---|---|---|---|---|
| **G09** M3 → W1 | 196–208 | **12 m gap** | — | Two 4 m single jumps via intermediate platform; ΔY +0 m |
| W1 Wall-run landing | 208–218 | 8 × 10 | -4 | — |
| **G10** W1 → W2 | 218–230 | **12 m gap** | — | Two 4 m single jumps via intermediate platform; ΔY +0 m |
| W2 Transfer platform | 230–240 | 8 × 10 | -4 | — |
| **G11** W2 → W3 | 240–252 | **12 m gap** | — | Two 4 m single jumps via intermediate platform; ΔY +0 m |
| W3 Descent deck | 252–264 | 8 × 12 | -4 | — |
| R1 City descent ramp | 264–304 | 12 × 40 | -4 | Ends at Y = -10 |

| Gap | Wall side and surface X | Wall Z extent | Wall Y extent | MVP intermediate platform |
|---|---|---|---|---|
| G09 | Right, X = +4 | 194–210 (16 m) | -6 to 0 | Z 200–204, X −3 to +3, Y -4; two 4 m gaps |
| G10 | Left, X = −4 | 216–232 (16 m) | -6 to 0 | Z 222–226, X −3 to +3, Y -4; two 4 m gaps |
| G11 | Right, X = +4 | 238–254 (16 m) | -6 to 0 | Z 244–248, X −3 to +3, Y -4; two 4 m gaps |

- Each wall consists of two kit B2 panels, **0.5 m thick**, built outward from the listed surface. The 2 m lead-in beside each takeoff deck guides the player toward the wall; the 2 m extension beside the landing deck keeps the wall available through touchdown. Alternate sides to teach both directions.
- **Intended sequence (v0.6.1):** jump 4 m to the intermediate platform, land, then jump 4 m to the next deck. Repeat at all three gaps.
- A jump plus one air dash cannot cross these gaps: level reach is 10.54 m, while the gap is 12 m.
- **All builds (v0.6.1):** disable wall-running on these three walls and enable the intermediate platforms listed above in both MVP and Target.
- **R1** descends from Y = −4 to Y = −10 over 40 m (**8.5°**) and reveals the city traffic below. No grind rail is used here; the GDD introduces rails in Sector 2.

### 4.4 Beats 5–10 — City traffic and squad decks

| Element | Z (m) | Size X × Z (m), or gap | Top Y (m) | Traversal / notes |
|---|---|---|---|---|
| C1 City arrival plaza | 304–314 | 24 × 10 | -10 | — |
| C2a Connector apron | 314–316 | 24 × 2 | -10 | — |
| C2 Traffic lesson | 316–348 | 24 × 32 | -10 | — |
| C2b Connector apron | 348–350 | 24 × 2 | -10 | — |
| S1 Overpass plaza | 350–368 | 18 × 18 | -10 | — |
| C3a Connector apron | 368–370 | 24 × 2 | -10 | — |
| C3 Boarding approach | 370–386 | 24 × 16 | -10 | — |
| **G12** C3 → C4 | 386–410 | **24 m gap** | — | Ride car roof; too far to jump |
| C4 Car exit deck | 410–426 | 24 × 16 | -10 | — |
| C4b Connector apron | 426–428 | 24 × 2 | -10 | — |
| S2 Parking deck | 428–448 | 20 × 20 | -10 | — |
| C5a Connector apron | 448–450 | 24 × 2 | -10 | — |
| C5 Oncoming traffic crossing | 450–474 | 24 × 24 | -10 | — |
| C5b Connector apron | 474–476 | 24 × 2 | -10 | — |
| S3 Interchange deck | 476–498 | 22 × 22 | -10 | — |

**Road cross-section (proposed):** all surfaces are flush at Y = −10; distinguish them by material.

| Strip | X range (m) | Center X | Use |
|---|---|---:|---|
| Left sidewalk | −12 to −8 | −10 | Safe |
| **Lane 1** | −8 to −4 | −6 | +Z, **6 m/s**; main car-roof lane |
| Median A | −4 to −2 | −3 | Safe |
| **Lane 2** | −2 to +2 | 0 | +Z, **8 m/s** |
| Median B | +2 to +4 | +3 | Safe |
| **Lane 3** | +4 to +8 | +6 | −Z, **10 m/s**; oncoming traffic |
| Right sidewalk | +8 to +12 | +10 | Safe |

Every lane remains **4 m wide**. Self-driving cars are the art kit's original hovering pods, given a greybox collider **2 m wide × 4 m long × 1 m high**, with a flat walkable roof **2 × 4 m**. (All proposed.) The 1 m roof is a **half-step exception** so boarding and jumping onto cars remain forgiving; the art can use a shallow rounded shell over this collider.

```text
City cross-section, looking along +Z (X increases to the right)

X: -12    -8       -4    -2      +2   +4       +8       +12
    | walk | L1 ↑6  |MedA| L2 ↑8 |MedB| L3 ↓10 |  walk  |
```

**Spawn pattern (proposed):** deterministic, repeating platoons of three cars. Headway = time from one car's spawn to the next car's spawn. Two shorter headways are followed by one long headway, which creates the signed safe gap.

| Lane | Speed | Repeating headways | Center spacing | Bumper-to-bumper gap | Time lane is clear at a fixed point |
|---|---:|---|---|---|---|
| Lane 1 | 6 m/s | 2.0 / 2.0 / **4.0 s** (cycle 8 s) | 12 / 12 / **24** m | 8 / 8 / **20** m | 1.33 / 1.33 / **3.33** s |
| Lane 2 | 8 m/s | 1.5 / 1.5 / **3.5 s** (cycle 6.5 s) | 12 / 12 / **28** m | 8 / 8 / **24** m | 1.00 / 1.00 / **3.00** s |
| Lane 3 | 10 m/s | 1.2 / 1.2 / **3.2 s** (cycle 5.6 s) | 12 / 12 / **32** m | 8 / 8 / **28** m | 0.80 / 0.80 / **2.80** s |

- **Crossing time:** crossing a 4 m lane plus the player's 0.7 m width = 4.7 m. From standstill this takes about **0.69 s** at run speed; a dash covers it in about 0.17 s.
- **Crossing signals:** marked crossings show cyan only after a car has passed into a **long** gap and only while at least **1.2 s** remains before the next car. This gives cyan windows of about **2.13 s (L1), 1.80 s (L2) and 1.60 s (L3)**. Otherwise show amber. Each crossing crosses one lane to the next safe median or sidewalk.
- Prewarm every lane on load so cars already occupy the road. Use separate deterministic schedules per lane; offset Lane 2 by 1.0 s and Lane 3 by 2.0 s within their cycles. Do not use combat RNG.
- There are three independent traffic segments: **C2**, **C3–G12–C4**, and **C5**. The first and last **2 m** of each lane in a segment are enclosed by portal housings, 4 m high. Sidewalks and medians pass beside them. Cars spawn 4 m behind the upstream boundary, hidden and harmless until they emerge; they despawn in the downstream portal. Flash amber portal lights **0.75 s** before emergence.
- The 2 m connector aprons before and after each traffic segment are full-width and free of cars, connecting the road to the narrower squad arenas.
- **Car hit (proposed, matching parallel controller):** front, rear and sides deal **10 HP** and **20 posture**, unparryable; knockback **5 m/s**. Same car can hit again after **0.50 s**. If knocked into the collapsed gap, apply fall recovery. Dash i-frames avoid the hit.
- **Car roof:** landing on top causes no damage. Carry the player at car speed and inherit the car's horizontal velocity when jumping off. Air dash refreshes on the roof.
- If a rider is still aboard **2 m** before the car enters its downstream portal, automatically place the rider on the nearest permitted safe sidewalk/median within that segment, without damage (proposed).

**Routing:** use kit B4 low barriers (1 m tall) with invisible collision up to 4 m, or kit B5 tall barricades.

- **Beat 5, C2 (Z 316–348):** entry is open only on the **left sidewalk**. At Z = 320, prompt the player to optionally practice boarding a Lane 1 car. Block the left sidewalk from **Z = 334** to the end of C2. The player crosses Lane 1 at the marked crossing **Z = 328–332** to Median A, then continues forward. Median A, Median B and the right sidewalk are open at the exit.
- **Beat 7, C3–C4:** enter via the left sidewalk or Median A. Board a Lane 1 car within **Z = 372–386**. Cars hover along glowing guide strips across the **24 m** collapsed gap, **Z = 386–410**, covering it in **4.0 s**. Leave the car in C4, **Z = 410–426**. Lanes 2 and 3 also run across this gap; they are optional alternatives. All sidewalks and medians end at the collapsed gap, and a 24 m gap cannot be jumped.
- **Beat 9, C5 (Z 450–474):** entry is open only on **Median A**. Cross Lane 2 to Median B, then cross oncoming Lane 3 to the **right sidewalk**. Only the right sidewalk exits to C5b. Mark crossings at **Z = 458–462**. Riders deposited automatically in C5 return to Median A inside C5.

### 4.5 Beat 11 — Drop and underground tunnels

| Element | Z (m) | Size X × Z (m), or gap | Top Y (m) | Traversal / notes |
|---|---|---|---|---|
| D1 Drop shaft | 498–506 | 8 × 8 | -24 | Shaft floor; 14 m drop from Y = -10 |
| T1 Tunnel intake | 506–518 | 12 × 12 | -24 | — |
| **G13** T1 → T2 | 518–522 | **4 m gap** | — | Jump; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| T2 Broken slab | 522–528 | 6 × 6 | -24 | — |
| **G14** T2 → T3 | 528–532 | **4 m gap** | — | Jump; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| T3 Pipe P1 | 532–540 | 2 × 8 | -24 | Pipe; Y is the top surface |
| **G15** T3 → T4 | 540–544 | **4 m gap** | — | Jump; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| T4 Broken slab | 544–554 | 6 × 10 | -24 | — |
| **G16** T4 → T5 | 554–562 | **8 m gap** | — | Jump + air dash; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| T5 Broken slab | 562–568 | 6 × 6 | -24 | — |
| **G17** T5 → T6 | 568–572 | **4 m gap** | — | Jump down; ΔY -2 m; reach 6.50 m jump / 11.50 m with air dash |
| T6 Pipe P2 | 572–580 | 2 × 8 | -26 | Pipe; Y is the top surface |
| **G18** T6 → T7 | 580–584 | **4 m gap** | — | Jump; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| T7 Junction slab | 584–592 | 8 × 8 | -26 | — |
| **G19** T7 → T8 | 592–596 | **4 m gap** | — | Jump; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| T8 Broken slab | 596–602 | 6 × 6 | -26 | — |
| **G20** T8 → T9 | 602–610 | **8 m gap** | — | Jump + air dash; ΔY +0 m; reach 5.54 m jump / 10.54 m with air dash |
| T9 Final tunnel deck | 610–622 | 8 × 12 | -26 | — |

- **D1:** walk off the end of S3 into the shaft. Funnel walls at the end of S3 direct the player into X = −4 to +4. The shaft floor is at Y = −24 and connects directly to T1.
- Inside the shaft, cap downward speed at **12 m/s** (proposed); the 14 m drop takes about 1.2–1.4 s and deals **no damage**. A wall above the tunnel entrance at Z = 506, from Y = −16 to Y = −4, prevents jumping out over the tunnel.
- Tunnel interior: **X = −6 to +6** (12 m wide), ceiling **Y = −16**. Coolant below is a fall-recovery surface at **Y = −30**.
- Pipes run along Z and are **2 m** in diameter. Add a flat walkable collider along the top, inset to **1.6 m** wide so the player does not slide off the curved surface (proposed; collision detail only).
- No squads in the target-build tunnels. Keep the route readable with lit cyan landing edges.

```text
Side view, tunnels (not to scale; +Z to the right)

S3---+   [ceiling Y=-16 ===============================================================]
     | D1 drop 14 m
     +--[T1]-[T2]-[pipe T3]-[T4]==8m==[T5]-[pipe T6]-[T7]-[T8]==8m==[T9]-[printer]
         Y=-24                               Y=-26      side cache          Y=-26
~~~~~~~~~~~~~~ coolant / fall recovery Y=-30 ~~~~~~~~~~~~~~
```

### 4.6 Optional detours

**v0.6.1:** both existing detours remain reachable with single jump and air dash. Do not add a later traversal requirement to either cache.

| Detour | From | Route along X, with platform bounds | Return | Scrap |
|---|---|---|---|---:|
| **O1: floating cache** | M2, left edge X = −4, Y = −2 | **4 m** jump → **O1a**, X −14 to −8, Z 152–158 (6 × 6 m) → **8 m** air-dash jump → **O1b**, X −28 to −22, Z 152–158 (6 × 6 m). Both Y = −2 | Same route back to M2 | **30**, at (−25, −2, 155) |
| **O2: tunnel cache** | T7, right edge X = +4, Y = −26 | **4 m** jump → **O2a**, X 8 to 12, Z 586–590 (4 × 4 m) → **8 m** air-dash jump → **O2b**, X 20 to 24, Z 586–590 (4 × 4 m). Both Y = −26 | Same route back to T7 | **35**, at (22, −26, 588) |

- O2 occupies a side alcove **X = 6 to 26, Z = 582–594**, with the same ceiling and coolant heights as the main tunnel.
- Both detours are static. Mark their entrances with green edge strips and a visible gold cache. Each cache is inside the GDD's **25–40 XP/scrap** range.

### 4.7 Beat 12 — Printer checkpoint and boss gate

| Element | Z (m) | Size X × Z (m), or gap | Top Y (m) | Traversal / notes |
|---|---|---|---|---|
| K1 Printer room | 622–638 | 14 × 16 | -26 | — |
| K2 Approach corridor to boss gate | 638–648 | 6 × 10 | -26 | — |

- **K1:** enclosed safe room, ceiling 8 m high (proposed). **CP1** trigger spans the room at **Z = 624**; respawn point **(0, −26, 626)**. Printer at **(−4, −26, 630)**, facing +X.
- No enemies or hazards in K1 or K2. Activating the checkpoint does not add an unspecified heal.
- K2 is **6 m wide**, with 6 m clearance.
- **CP2, boss gate checkpoint:** respawn point **(0, −26, 646)**, facing +Z. It activates when the player crosses the boss gate. **Every boss retry starts here, at the boss gate**, not at the printer.
- **Boss gate at Z = 648:** opening **6 m wide × 6 m high** (proposed).

## 5. Squad placements

Arena floors are at **Y = −10**. Arenas are centered on **X = 0**. Each trigger is a full-width volume **2 m inside the entrance**. On activation, close entry and exit barriers and spawn enemies with a **0.8 s** warning (proposed). Clear all robots to reopen both gates.

| Squad | Location and Z | Arena X × Z | Composition | Trigger Z | Enemy spawn positions (X, Z) | Cover and verticality |
|---|---|---|---|---:|---|---|
| **S1** | Overpass plaza, 350–368 | **18 × 18 m** | **3× Striker** | 352 | Striker (−4, 360); Striker (0, 362); Striker (4, 360) | Mostly flat teaching arena. Two cover blocks at (−6, 356), (6, 356). One raised pad **4 × 2 m, +1 m**, centered (0, 366) |
| **S2** | Parking deck, 428–448 | **20 × 20 m** | **2× Striker + 1× Gunner** | 430 | Striker (−4, 436); Striker (4, 436); Gunner (0, 444) on raised deck | Three cover blocks at (−6, 434), (6, 434), (−6, 442). Gunner deck **6 × 4 m, +1 m**, centered (0, 444), with a side ramp for NavMesh |
| **S3** | Interchange deck, 476–498 | **22 × 22 m** | **2× Lancer + 1× Striker** | 478 | Lancer (−4, 488); Lancer (4, 488); Striker (0, 492) | Three cover blocks at (−6, 482), (6, 482), (0, 484). Two raised pads **4 × 4 m, +1 m**, centered (−6, 494) and (6, 494), each with a ramp. Keep the center open for thrusts |

- Cover: kit **B5 tall barricades**, oriented with their length along X: **4 m wide × 1 m deep × 2 m high**; block Gunner shots. Add NavMesh ramps of about 20° or less to raised pads.
- Raised combat pads use the **+1 m half-step** called out in §1, so the player can jump onto them comfortably.
- Perimeter barriers: kit B4 low barriers, 1 m tall, with invisible collision to 4 m. No traffic enters squad arenas. At most **2 robots attack at once**; off-screen attacks use the GDD audio cue and indicator.
- All spawn positions are within the **25 m** lock-on range of their trigger.
- **Persistence (proposed):** cleared squads stay cleared. If the player dies mid-fight, the uncleared squad resets; robots already killed in that squad do not drop scrap again.
- **Two-squad variant:** disable S3's enemies and barriers, leaving its deck as open passage.
- **MVP:** replace S3 with **2× Gunner + 1× Striker** (proposed substitution; MVP has only Strikers and Gunners). **Decided by REX MODE, Jan 1 (v0.6.4):** disable and omit the former extra MVP squad **S4** now that Sector 2 ships. Both builds use the same three squads and the same printer and boss-gate coordinates.

## 6. Scrap totals

The GDD economy defines scrap from robots, optional caches and bosses. Main-path scrap therefore comes from squad drops; there are no extra loose pickups.

| Source | Main path XP/scrap | Detour XP/scrap | Total XP/scrap |
|---|---:|---:|---:|
| S1: 3 × Striker (8) | 24 | — | 24 |
| S2: 2 × Striker (8) + 1 × Gunner (10) | 26 | — | 26 |
| S3: 2 × Lancer (10) + 1 × Striker (8) | 28 | — | 28 |
| O1 floating cache | — | 30 | 30 |
| O2 tunnel cache | — | 35 | 35 |
| **Before boss** | **78** | **65** | **143** |
| Sector 1 boss | 80 | — | 80 |
| **After boss** | **158** | **65** | **223** |

- **Two-squad variant:** remove S3 → **50** main-path scrap before the boss, or **115** with both detours.
- **MVP:** S3 substitution gives the same **78 XP/scrap** from main-path robot drops before the boss, or **143** with both detours.
- Tutorial scrap carried in from before Sector 1 is additional and not counted here.
- Scrap persists through death. Collected caches stay collected. Robot refills remain the GDD's ~25% chance and are not counted as scrap.

## 7. Checkpoints and fall recovery

| ID | Location | Behavior |
|---|---|---|
| **CP0** | (0, 0, 2) | Sector start; death respawn |
| **CP1** | K1 printer room; respawn (0, −26, 626) | Pre-boss printer checkpoint; respawn for deaths before entering the boss arena |
| **CP2 — boss gate** | K2, directly outside the boss gate; (0, −26, 646), facing +Z | **Boss retries always start at CP2, the boss gate checkpoint**, following GDD §4.3 |

- On death before entering the boss arena, respawn at CP0 or CP1, whichever was last activated, and keep scrap.
- On entering the boss arena, activate CP2. If the player dies during the boss fight, respawn at **CP2 at the boss gate**. Do not respawn at the CP1 printer.
- **Fall respawn (GDD):** return to the last safe platform and lose **10% HP**.
- **Proposed interpretation:** deduct 10% of maximum HP. If that reduces HP to 0, handle it as a normal death and respawn at the last checkpoint.
- **Safe platforms (proposed):** register a static main-path platform, optional-detour platform or floating building after the player has stood on it for **0.50 s**. Respawn at that platform's center anchor. Floating-building anchors move with the building.
- **Cars and narrow pipes do not register** as safe platforms (proposed). Falling from the collapsed highway returns the player to a safe deck before the gap; falling from a pipe returns to the preceding slab.
- Fall volumes (proposed): **Y = −16** for Z 0–304; **Y = −18** for city Z 304–498; tunnel coolant **Y = −30** for Z 498–648 and the O2 alcove. Exclude the D1 shaft and the boss arena.
- Recovery sequence (proposed): **0.30 s** transition, reset velocity, then **0.50 s** protection. Prevent repeat triggers during recovery.
- Do not penalize the scripted D1 drop.

## 8. Camera notes

- Default (GDD): Cinemachine third-person orbit, **4.5 m** behind, collision pull-in; FOV **70 → 78** with speed; combat lock-on releases beyond **25 m**.
- **Beat 1 (proposed):** start camera behind the hero facing +Z. The loudspeaker taunt does not take camera control.
- **Beats 3–4 (proposed):** pull back to **5.5 m** and raise by **0.5 m** to show the next floating building. During wall-runs, offset the camera **1 m** away from the active wall.
- **City (proposed):** default distance, pitched down slightly so the player can see traffic in both directions. Keep crossing lights visible.
- **Squads:** enable lock-on; release it when the squad is cleared.
- **Tunnels (proposed):** return to 4.5 m; use collision pull-in near the ceiling and alcove walls. During D1, keep the camera behind and above the hero.
- All camera blends **0.4 s** (proposed). Restore normal gameplay camera after fall recovery.

## 9. Critical path vs optional

**Critical path**
1. CP0 → A1–A3 → FB1 → FB2 → FB3.
2. Three pairs of single jumps across stepping platforms → R1 → city.
3. C2 traffic lesson → S1 → car-roof crossing → S2 → C5 crossing → S3.
4. D1 drop → T1–T9 tunnels → CP1 printer → CP2 boss gate checkpoint.

**Optional**
- O1 floating cache (**30 XP/scrap**) and O2 tunnel cache (**35 XP/scrap**).
- Practice boarding a car in C2.
- Using Lane 2 or Lane 3 cars during the highway crossing.
- Using the printer before entering the boss gate.

Both builds follow the same Sector 1 critical path; the former MVP-only S4 is removed (**decided by REX MODE, Jan 1**).

## 10. Greybox colors and materials

Use URP Lit materials with a **2 m grid** on walkable surfaces (proposed). Reserve **white** and **red** for combat telegraphs: white = parryable, red = unparryable.

| Use | Material | Color |
|---|---|---|
| Main walkable floor | `GB_Main` | Medium gray #777D85 |
| Moving platforms / car roofs | `GB_Moving` | Blue #2878D0 |
| Wall-run surfaces / safe crossing cues | `GB_WallRun` | Cyan #20C8D8, emissive strips |
| Optional route | `GB_Optional` | Green #35A853 |
| Scrap cache | `GB_Scrap` | Gold #F2C94C, emissive |
| Hazards / car bodies / waiting cues | `GB_Hazard` | Orange #F28C28 with black stripes |
| Checkpoint, printer, boss gate | `GB_Checkpoint` | Purple #8E5BD8 |
| Squad arena floor | `GB_Squad` | Blue-gray #52677D with darker boundary |
| Cover / raised combat pads | `GB_Cover` | Brown #8B6B4A |
| Background, solid walls | `GB_Background` | Dark charcoal #30343B |
| Triggers / fall volumes | Editor gizmo only | Transparent; no renderer at runtime |

Pair color cues with shapes or icons so routes remain readable without relying on color alone.

## 11. Art kit alignment

Reviewed `concept-art/world/2027-01-01/sector1-skybridge/` on `claude-mode`. The folder contains only image files stored in Git LFS; kit details come from the filenames, the committed `AI_DISCLOSURE.md` prompts, and labels on matching local copies of the kit sheets. **The layout adopts the kit's 2 m module and confirms 4 m traffic lanes.** Wide decks are assembled by tiling 4 m lane pieces, with 2 × 2 m filler tiles for remaining strips. FB1–FB3 match the 8 × 8 m floating-building footprint, each wall-run uses two 8 × 6 m wall panels, and the **24 m boss arena** remains unchanged.

**Kit pieces the layout needs that may be missing:**
- **2 × 2 m deck filler**, plus rail-free or removable-rail lane variants: the listed lane pieces are 4 m wide and several have side rails, which must not block connections or boarding.
- **Gentle descent ramp** without a launch lip, and smaller **1 m ramps** for squad-arena pads.
- **Underground pieces:** drop shaft, tunnel floor, walls and ceiling, side alcove, walkable **2 m diameter pipes**, and coolant surface.
- **City pieces:** road and sidewalk surfaces, 2 m medians, traffic portals, suspended guide strips over the collapsed highway, crossing signals, and a rideable version of the **original hovering pod**.
- **Combat and progression props:** 1 m raised combat pads, squad-arena closure barriers, loudspeakers, scrap cache, 3D printer, checkpoint marker, and **24 m circular boss arena** with perimeter and exit.

The curved lane (A2), jump ramp (A3) and grind rail (B3) are not required by this layout.

**Art-side assumptions overridden:**
- **Boss gate placement:** the boss-gate concept shows the gate at the end of an open skybridge, with a small printer alcove directly beside it. Keep the gate underground at the end of the tunnel route, with a separate printer room and a 6 m wide corridor before it, following the level flow and leaving room for CP2.
- **Boss gate seal color:** change the crimson-red seal to purple or another non-telegraph color, because red is reserved for unparryable combat telegraphs.
- The warm rust-red sky and kit palette can otherwise remain as final art; greybox colors below are for blockout readability only.

## 12. Unity hierarchy and prefabs

```text
Sector1_Skybridge
├── Environment
│   ├── B01_Causeway ... B12_PrinterGate
│   └── MVP_Only / Target_Only
├── Traversal
│   ├── MovingPlatforms
│   ├── WallRunSurfaces
│   └── Traffic (CarLane_C2, CarLane_C3C4, CarLane_C5; one lane per child)
├── Encounters (SquadTrigger_S1..S3)
├── Pickups
├── Checkpoints
├── FallVolumes
├── BossGate_S1
├── BossArena_S1
└── Cameras
```

| Prefab | Key inspector fields |
|---|---|
| **GreyboxBlock** | `snapModule = 2`, `size`, `material`, `beatIndex`, `buildTier` |
| **SafePlatform** | `platformId`, `safeAnchor`, `registerDelay = 0.50`, `isSafe = true`; set false for pipes and cars |
| **MovingPlatform** | `axis`, `motionMode` (lateral dwell / shuttle), `amplitude`, `period`, `dwellNear`, `dwellFar`, `startOffset`, `carryPlayer = true`, `entryIndicator`, `exitIndicator`, kinematic Rigidbody |
| **WallRunSurface** | `wallNormal`, `runDirection`, `movementTuning`, `mvpFallback`, `enabledInTarget` |
| **CarLane** | `laneStart`, `laneEnd`, `direction`, `laneWidth = 4`, `speed`, `headwayPattern`, `initialOffset`, `carPrefab`, `portalWarning = 0.75`, `prewarm = true`, `safeDepositPoint`, `poolSize` |
| **SelfDrivingCar** | `damage = 10`, `postureDamage = 20`, `knockback = 5`, `hitImmunity = 0.50`, `roofCollider`, `bodyHazardTrigger`, `inheritVelocity = true`, kinematic Rigidbody |
| **CrossingSignal** | `carLane`, `crossingPosition`, `minimumSafeTime = 1.2`, `signalRenderer` |
| **SquadTrigger** | `squadId`, `composition`, `mvpComposition`, `spawnPoints`, `entryBarrier`, `exitBarrier`, `spawnDelay = 0.8`, `maxAttackers = 2`, `persistCleared = true` |
| **Checkpoint** | `checkpointId`, `respawnPoint`, `facing`, `orderIndex`, `printer` (nullable) |
| **FallVolume** | `damagePercent = 0.10`, `transitionTime = 0.30`, `protection = 0.50`, `excludedVolumes` |
| **DropShaft** | `maxDownSpeed = 12`, `fallDamage = false`, `landingAnchor` |
| **ScrapCache** | `cacheId`, `amount` (25–40), `collectRadius`, `persistCollected = true` |
| **LoudspeakerTrigger** | `sectorIndex = 1`, `audioSource`, `subtitlePanel`, `playOnce = true`; reads saved lineup |
| **Printer** | `checkpoint`, `interactionPoint`, `upgradeCatalog`, `preloadArena` |
| **BossGate** | `requiredCheckpoint`, `bossGateCheckpoint`, `gateCollider`, `arenaScene` or `arenaRoot`, `entryTrigger`, `playerStart`, `bossStart`, `retryPoint`, `encounterController`, `preloadTrigger` |
| **CameraVolume** | `cinemachineCamera`, `distance`, `offset`, `blendTime = 0.4`, `priority` |

Store shared movement and level tuning in ScriptableObjects; keep collected pickups, cleared squads and checkpoint state in runtime run state.

## 13. Boss gate and arena hand-off

**Arena ~24 m; see boss1-duelist-spec.md.** This is a 24 m diameter circle, matching the parallel boss spec's proposed arena and the 2 m module.

- **Preload:** begin loading the boss arena when CP1 activates. Read the boss identity from the saved `RunLineup`; do not reroll.
- **Placement:** boss gate at **Z = 648**, Y = −26. Arena center **(0, −26, 660)**; far edge **Z = 672**. Use a **6 × 2 m** connecting floor from **Z = 648 to 650** to join the corridor to the circular floor.
- **Markers:** entry trigger at **Z = 650**, player start **(0, −26, 654)**, boss start **(0, −26, 662)**, 8 m apart and facing each other. Exit at **(0, −26, 672)**, closed until defeat.
- **On entry:** require CP1, finish loading the arena, activate **CP2 boss gate checkpoint**, close the gate, disable squad combat, clear traversal state, and start the boss intro. The boss encounter then owns spawning, intro, combat and deathblows.
- **Arena rules:** flat open floor, inner 20 m free of obstacles, 4 m perimeter collision, no traffic, hazards or adds. No ceiling, or at least 8 m clearance.
- **Boss retry:** **Boss retries start at CP2, the boss gate checkpoint, at (0, −26, 646), directly outside the gate**, following GDD §4.3. They do not start at the CP1 printer checkpoint. This supersedes any printer-respawn instruction in the parallel boss spec. Reopen the gate, reset the boss fully with the same girl, and keep scrap. The player may walk back to the nearby printer voluntarily.
- **After defeat:** only the final deathblow ends the fight. Award the boss rewards once, open the far exit to the post-boss printer, restore time scale and return control to the gameplay camera.
- If the boss arena size changes, keep the gate at Z = 648 and reposition the arena center to **Z = 648 + arena radius**, updating the connecting floor and markers.

## 14. Greybox validation checklist

- [ ] Confirm platform sizes, heights, gaps and arena dimensions are on the 2 m module, except the listed 1 m car roofs and combat pads; confirm all traffic lanes are 4 m wide.
- [ ] Traverse the full critical path with base movement, without double jump, sprint or ledge grab.
- [ ] Cross G09, G10 and G11 using the stepping platforms in both MVP and Target, with all stolen traversal locked.
- [ ] Confirm each timed building crossing works during its signal and that FB2/FB3 cannot be crossed at the opposite extreme.
- [ ] Cross every traffic lane on a cyan signal; ride a car across G12 and test automatic rider deposit.
- [ ] Trigger each squad, verify barriers and exits, and confirm scrap totals with and without detours.
- [ ] Test fall recovery in each section and death at CP0 and CP1.
- [ ] Test boss gate entry and confirm every boss death respawns the player at **CP2, the boss gate checkpoint**.

## 15. Progression and next sector

- **Decided:** scrap is XP. Keep all amounts above as **XP/scrap** and add **10 XP/scrap per cleared squad**. Sector 1 main path in both builds: S1 **34**, S2 **36**, S3 **38**, total **108**, plus boss **80**. Optional caches remain **65**. `OnScrapIntake` feeds XP.
- Defeating the Sector 1 boss grants **double jump + her signature ability**. Default Lian; Kaede replaces Lian if Lian is picked.
- **World changes after Sector 1:** in both MVP and Target, the Sector 1 post-boss K1 leads to **Sector2_Foundry CP0**. Build that route from `sector2-greybox-spec.md`: **260 m Target / 230 m MVP**, with a **12 m** level double-jump gap and an optional **5 m** high cache platform.

## 16. v0.6.1 side routes and previews (PROPOSED)

Keep O1 and O2 as optional gold-scrap detours reachable with the starter kit. Near the floating buildings, show a **5 m** high preview ledge, and retain the decorative facade walls as a preview of later wall running; do not place an uncollectable cache there. Later gated caches are in Sectors 2 and 3 (GDD §4.8). Keep stretches between squads free of enemy spawns. Boss retry returns to **CP2** within **1.5 s** of choosing Retry, maximum **2.0 s**.

*Written with Grok Bot, Jan 1, 2027.*

