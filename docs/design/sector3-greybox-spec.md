# Sector 3 Greybox Layout Spec — Inverted Crown Spire Descent to the Titan Arena

> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

*Unity URP · Sources: GDD v0.5.8 (`GDD.md`, source of truth), `boss-sector3-astra.md`, `sector1-greybox-spec.md` (template and reused K1/K2 printer checkpoint), `player-controller-tuning.md`, and the World Artist's Sector 3 blockout (`concept-art/world/2027-01-01/sector3/blockout/LEGEND.md`, `make_sector3_blockout.py`). Level geometry not fixed by these sources is **PROPOSED**. All characters are clearly adult and the content is livestream-safe.*

**Summary:** Sector 3 is the **inverted Crown Spire**, a descent. From the Crown Anchor the hero rides a **12 m** transfer lift down, then spirals down **three tiers of 100 m and 16 m each (300 m, 48 m down)** to the tip at **Y = −48**. The tip holds the former S4 deck, now an open passage, the pre-boss printer, the **48 m Titan arena** (lock-on 52 m, no hazards) and the exit to the post-boss printer and drop shaft. The drop shaft falls **32 m** to the Bottom's final approach. First-run target **5.5 min** before the boss: 2.5 min traversal + 3 min squads (GDD §11, segments 11–12). **Boss retries start at CP2, the boss-gate checkpoint**, in the last 4 m of K2.

## 1. Coordinates and measurement

- Unity coordinates: **+X right, +Y up, +Z forward**; 1 unit = 1 m. Angles increase clockwise from +Z toward +X.
- **Origin (adopted from World's PROPOSED datum):** (0, 0, 0) is on the central spire axis at the Crown Anchor floor. Y is the walkable top surface. Decks are **0.5 m thick**.
- **2 m module adopted**, as in Sector 1. All platform sizes, gaps, drops and arena dimensions are multiples of 2 m. The only half-step is the **+1 m** raised combat pad in squad decks, as in Sector 1.
- Lanes are **4 m wide**. Straight rectangular modules meet at flush 4 m joints.
- Gravity is normal. Keep every deck, printer and character upright; only the outer silhouette of the hanging spire tapers downward.
- Route distance is measured along the centreline from the start of the spiral (route 0) to the far edge of the drop shaft (route 434).

## 2. Shared movement assumptions and derived gaps

Baseline: run 8.0 m/s, jump height 2.2 m, apex 0.38 s, downward gravity 45 m/s², one air dash of 5.0 m (GDD §5, controller tuning). **v0.6.1:** §15 adds traversal gates. **Both MVP and Target** require double jump and the slot-2 acrobatics pack. No grind rail is required.

Downward-landing reach: `J = 8 × (0.38 + √(2 × (2.2 − ΔY) / 45))`; `A = J + 5`.

| Gap | Count | ΔY | Jump reach | Jump + air dash | Margin |
|---|---:|---:|---:|---:|---|
| 4 m jump | 3 | −2 m | 6.50 m | 11.50 m | 2.50 m with a plain jump |
| 8 m jump + air dash | 3 | −2 m | 6.50 m | 11.50 m | 3.50 m with air dash |

Every gap is straight and 4 m wide, with at least 6 m of flat deck before and after it, or the 8 m ramp before the first jump of each tier. Falling into the void returns the player to the last safe platform and removes 10% of maximum HP (GDD §5).

## 3. Decisions on World's PROPOSED values

| Item | World blockout (PROPOSED) | Decision |
|---|---|---|
| Origin and datum | Spire axis at Crown Anchor floor | **Adopted** |
| Transfer lift | 12 m drop, Y = +12 → 0; 6 × 6 m platform; 12 × 12 m anchor deck; **two 4 × 12 m connectors (24 m total)** | **Adopted.** Not part of the 48 m descent. Connector corrected Jan 1 2027 (World NOTES: route 0 is 24 m from the axis) |
| Route centreline | Joints on a 24 m radius circle | **Adopted** |
| Central spire radius | 9 → 7 → 5 m | **Adopted** (tier 1 → tier 3). Decorative; the inner lane edge stays about 22 m from the axis |
| Route lengths | 100 m per tier; 300 m descent; 134 m tip; 434 m total | **Adopted** |
| Per-tier descent | One 8 m CR2 lift, two 2 m ramps (8 m long, 14.0°), one 4 m and one 8 m downward jump | **Adopted.** Replaces the earlier art-note idea of two lifts and a wall-run per tier |
| Energy rings | R1 tier 1, route 18–30, Y = −8; R2 tier 3, route 214–226, Y = −40; outer bypass | **Adopted** (§6) |
| Squad decks | S1 18 × 18, S2 20 × 20, S3 22 × 22, S4 20 × 20 at the tip | **Adopted** |
| MVP squad mixes | S1 3 Strikers + 1 Gunner; S2 3 Strikers + 3 Gunners; S3 4 Strikers + 1 Gunner | **PROPOSED v0.6.2** (§5) |
| Checkpoints C1–C3 | End of each tier | **Adopted** (§7) |
| Printer checkpoint | K1 14 × 16, K2 6 × 10 | **Adopted**, with K1 entry 4 m wide and 2 m printer interaction radius (GDD v0.5.7) |
| Vestibule | Last 4 m of K2 = F9 vestibule | **Adopted** (§8) |
| Arena position | Beside the spire, centre (23.812, −48, 77) | **Adopted**, rounded to **(23.81, −48, 77)** |
| Exit side | 90° (+X), CR10 6 × 6 m arch | **Adopted** |
| Post-boss printer | K1 without K2 | **Adopted** |
| Drop to the Bottom | Depth not defined | **Defined here: 32 m (PROPOSED)** (§9) |
| S4 deck | Remove or bypass | **v0.6.2:** keep the deck in both builds as open passage; disable S4 enemies and barriers in both (**decided by REX MODE, Jan 1**), so the route geometry is identical |
| Boss asset | Scrap 90, posture 100/100/100 at the time of the plan | **Corrected:** `Sector3.asset` on `claude-mode` now has **120 XP/scrap** and posture **100 / 140 / 160** |

## 4. Route layout

### 4.1 Transfer lift and Crown Anchor

| Element | Size (m) | Y | Notes |
|---|---|---|---|
| Transfer lift | 6 × 6 platform | +12 → 0 | **12 m** drop (**PROPOSED**, adopted). Arrives from the previous sector's post-boss printer (Sector 2 Foundry in both MVP and Target, after its acrobatics exit route). Speed **4 m/s (PROPOSED)**, so 3.0 s |
| Crown Anchor deck | 12 × 12 | 0 | Exit through the **6 × 6 m** gate (GDD §6.2) |
| Connectors | 2 × (4 × 12), 24 m total | 0 | From the spire axis out to route 0, which is **24 m** from the axis. Connector A runs axis → 12 m (overlapping the deck's 6 m half-width); the **6 × 6 m anchor gate** stands at the A/B joint, 12 m from the axis; connector B runs 12 → 24 m and meets route 0 flush. **Decided Jan 1 2027** (was one 12 m connector, which fell 12 m short). Rejected alternative: one 18 m connector from the deck edge (non-standard piece) |
| CP0 | — | 0 | Sector-start checkpoint at the start of the spiral, route 0 + 2 m (**PROPOSED**) |

### 4.2 Spiral tiers

Route elements, adopted from World's table. Coordinates are rounded to 0.01 m.

| Tier | Element | Route (m) | Width × length (m) | Y start → end | Start centre (X, Y, Z) | Heading (°) |
|---|---|---|---|---|---|---:|
| T1 | Start | 0–8 | 4 × 8 | 0 → 0 | (23.96, 0, 1.41) | 347.0 |
| T1 | L1 CR2 lift | 8–12 | 4 × 4 | 0 → −8 | (22.16, 0, 9.21) | 332.7 |
| T1 | Landing | 12–18 | 4 × 6 | −8 → −8 | (20.33, −8, 12.76) | 320.7 |
| T1 | **R1 energy ring** | 18–30 | 12 × 12 | −8 → −8 | (16.53, −8, 17.40) | 299.0 |
| T1 | Merge | 30–34 | 4 × 4 | −8 → −8 | (6.04, −8, 23.23) | 279.8 |
| T1 | Ramp | 34–42 | 4 × 8 | −8 → −10 | (2.09, −8, 23.91) | 265.4 |
| T1 | Jump gap | 42–46 | 4 × 4 | −10 → −12 | (−5.88, −10, 23.27) | 251.0 |
| T1 | Landing | 46–54 | 4 × 8 | −12 → −12 | (−9.66, −12, 21.97) | 236.7 |
| T1 | Jump gap | 54–62 | 4 × 8 | −12 → −14 | (−16.35, −12, 17.57) | 217.5 |
| T1 | Landing | 62–68 | 4 × 6 | −14 → −14 | (−21.21, −14, 11.22) | 200.7 |
| T1 | **S1 squad** | 68–86 | 18 × 18 | −14 → −14 | (−23.33, −14, 5.61) | 171.5 |
| T1 | Ramp | 86–94 | 4 × 8 | −14 → −16 | (−20.67, −14, −12.19) | 139.9 |
| T1 | **C1 checkpoint** | 94–100 | 4 × 6 | −16 → −16 | (−15.52, −16, −18.31) | 123.1 |
| T2 | Lane | 100–106 | 4 × 6 | −16 → −16 | (−10.49, −16, −21.59) | 108.7 |
| T2 | L2 CR2 lift | 106–110 | 4 × 4 | −16 → −24 | (−4.81, −16, −23.51) | 96.8 |
| T2 | Landing | 110–116 | 4 × 6 | −24 → −24 | (−0.84, −24, −23.99) | 84.8 |
| T2 | Lane | 116–132 | 4 × 16 | −24 → −24 | (5.14, −24, −23.44) | 58.2 |
| T2 | Ramp | 132–140 | 4 × 8 | −24 → −26 | (18.73, −24, −15.00) | 29.1 |
| T2 | Jump gap | 140–144 | 4 × 4 | −26 → −28 | (22.62, −26, −8.01) | 14.7 |
| T2 | Landing | 144–152 | 4 × 8 | −28 → −28 | (23.64, −28, −4.15) | 0.4 |
| T2 | Jump gap | 152–160 | 4 × 8 | −28 → −30 | (23.69, −28, 3.85) | 341.2 |
| T2 | Landing | 160–166 | 4 × 6 | −30 → −30 | (21.11, −30, 11.43) | 324.4 |
| T2 | **S2 squad** | 166–186 | 20 × 20 | −30 → −30 | (17.61, −30, 16.30) | 292.6 |
| T2 | Ramp | 186–194 | 4 × 8 | −30 → −32 | (−0.85, −30, 23.98) | 258.4 |
| T2 | **C2 checkpoint** | 194–200 | 4 × 6 | −32 → −32 | (−8.69, −32, 22.37) | 241.6 |
| T3 | Lane | 200–204 | 4 × 4 | −32 → −32 | (−13.97, −32, 19.52) | 229.6 |
| T3 | L3 CR2 lift | 204–208 | 4 × 4 | −32 → −40 | (−17.01, −32, 16.93) | 220.1 |
| T3 | Landing | 208–214 | 4 × 6 | −40 → −40 | (−19.59, −40, 13.87) | 208.1 |
| T3 | **R2 energy ring** | 214–226 | 12 × 12 | −40 → −40 | (−22.42, −40, 8.57) | 186.5 |
| T3 | Merge | 226–230 | 4 × 4 | −40 → −40 | (−23.76, −40, −3.35) | 167.2 |
| T3 | Ramp | 230–238 | 4 × 8 | −40 → −42 | (−22.88, −40, −7.25) | 152.8 |
| T3 | Jump gap | 238–242 | 4 × 4 | −42 → −44 | (−19.22, −42, −14.37) | 138.4 |
| T3 | Landing | 242–250 | 4 × 8 | −44 → −44 | (−16.57, −44, −17.36) | 124.1 |
| T3 | Jump gap | 250–258 | 4 × 8 | −44 → −46 | (−9.94, −44, −21.84) | 104.9 |
| T3 | Landing | 258–264 | 4 × 6 | −46 → −46 | (−2.21, −46, −23.90) | 88.1 |
| T3 | **S3 squad** | 264–286 | 22 × 22 | −46 → −46 | (3.78, −46, −23.70) | 53.6 |
| T3 | Ramp | 286–294 | 4 × 8 | −46 → −48 | (21.50, −46, −10.66) | 16.8 |
| T3 | **C3 checkpoint** | 294–300 | 4 × 6 | −48 → −48 | (23.81, −48, −3.00) | 0.0 |

- CR2 lifts drop **8 m in 2.0 s** (GDD §6.2). Lifts carry the player; they are not fall hazards.
- Each tier drops 8 + 2 + 2 + 2 + 2 = **16 m**; three tiers drop **48 m**: Y = 0 → −16 → −32 → −48.
- Tier 2 has no energy ring; a 16 m lane replaces the ring deck and merge.

### 4.3 Spire tip

| Element | Route (m) | Width × length (m) | Y | Start centre (X, Y, Z) | Heading (°) |
|---|---|---|---|---|---:|
| **Former S4 deck** (open passage) | 300–320 | 20 × 20 | −48 | (23.81, −48, 3.00) | 0.0 |
| Link | 320–324 | 4 × 4 | −48 | (23.81, −48, 23.00) | 0.0 |
| K1 pre-boss printer room | 324–340 | 14 × 16 | −48 | (23.81, −48, 27.00) | 0.0 |
| K2 approach corridor (last 4 m = vestibule) | 340–350 | 6 × 10 | −48 | (23.81, −48, 43.00) | 0.0 |
| **Titan arena** | 350–398 | 48 × 48 | −48 | (23.81, −48, 53.00) | 0.0 |
| Exit bridge | 398–406 | 4 × 8 | −48 | (47.81, −48, 77.00) | 90.0 |
| Post-boss K1 printer | 406–422 | 14 × 16 | −48 | (55.81, −48, 77.00) | 90.0 |
| Link | 422–426 | 4 × 4 | −48 | (71.81, −48, 77.00) | 90.0 |
| Drop shaft | 426–434 | 8 × 8 | −48 | (75.81, −48, 77.00) | 90.0 |

- **Both builds:** S4's enemies and barriers are disabled and its deck stays open passage (**decided by REX MODE, Jan 1**). The geometry does not change between builds.
- K1 local coordinates (origin at the centre of the K1 entrance): CP1 trigger at local Z = 2, respawn (0, 0, 4), printer (−4, 0, 8) facing +X, **4 m** wide entry, **2 m** printer interaction radius around (−1, 0, 8), ceiling 8 m. Sector position = local + (23.81, −48, 27).
- K1 has **no scrap cache**; only the home-base printer room has one (GDD §10.1).

## 5. Squad placements

Squad rules follow Sector 1: trigger 2 m inside the entrance, barriers close, **0.8 s** spawn warning (PROPOSED), at most **2 robots attack at once**, clear all robots to reopen. Cleared squads stay cleared; scrap is never dropped twice.

| Squad | Deck | Target composition | Target XP/scrap drops | MVP composition (PROPOSED) | MVP XP/scrap drops |
|---|---|---|---:|---|---:|
| **S1** tier 1, Y = −14 | 18 × 18 | 1× Bulwark + 2× Lancer | 15 + 10 + 10 = **35** | **3× Striker + 1× Gunner** | 24 + 10 = **34** |
| **S2** tier 2, Y = −30 | 20 × 20 | 1× Captain + 3× Striker | 30 + 24 = **54** | **3× Striker + 3× Gunner** | 24 + 30 = **54** |
| **S3** tier 3, Y = −46 | 22 × 22 | 2× Gunner + 1× Bulwark + 1× Striker | 20 + 15 + 8 = **43** | **4× Striker + 1× Gunner** | 32 + 10 = **42** |
| **S4** tip, Y = −48 | 20 × 20 | Disabled (open passage) | 0 | Disabled (open passage) | 0 |
| **Squad drops** | | | **132** | | **130** |

- MVP uses only **R-1 Striker** (visor teal-cyan `#1FC79A`) and **R-3 Gunner** (visor cyan-blue `#25AEF5`), because MVP has only those two robot types (GDD §12).
- **Target keeps the Lancer** (R-2, visor gold `#E8C35A`), the Bulwark and the Captain, which are Target-tier robot types (GDD §12). No Sector 3 Lancer cloaks (**PROPOSED**); cloaking stays a Sector 1 S3 feature.
- **Spawn points (PROPOSED)**, local to each deck with +Z toward the exit: reuse the Sector 1 layouts. S1 as Sector 1 S1: Strikers at (−4, +2), (0, +4), (4, +2) from the deck centre. S2 as Sector 1 S2, with the Gunner on a 6 × 4 m raised deck (+1 m). For v0.6.2 MVP spawns, use coordinates relative to the deck centre: S1 Strikers (−4, +2), (0, +2), (+4, +2), Gunner (0, +6); S2 Strikers (−4, +2), (0, +2), (+4, +2), Gunners (−6, +8), (0, +8), (+6, +8); S3 Gunner (−6, +8), Strikers (−6, +2), (−2, +2), (+2, +2), (+6, +2). S4 has no spawns.
- Cover: B5 barricades 4 × 1 × 2 m. Perimeter barriers 1 m tall with invisible collision to 4 m.

## 6. Energy rings (traversal only)

The two energy rings are **Sector 3 traversal hazards**. They are **never placed in the Titan arena**, in any phase (GDD §8.6).

| Ring | Tier | Route (m) | Deck | Y | Cycle offset (PROPOSED) |
|---|---|---|---|---:|---|
| **R1** (teaching ring) | 1 | 18–30 | 12 × 12 | −8 | 0.0 s |
| **R2** | 3 | 214–226 | 12 × 12 | −40 | 0.0 s |

- Damage radius **4 m**, floor to 3 m high. **10 HP / 15 posture**, once per cycle. Cycle **4.0 s**: 1.2 s warning → 0.8 s active → 2.0 s idle; starts idle (GDD §8.6, proposed there).
- Unparryable red `#E0402F` outline; cannot be parried or guarded. Leave the circle, take the bypass, or dash through with i-frames. Jumping does not clear it.
- **Bypass:** a separate **4 m** lane on the outer side, with 3 m connecting wedges at each end (World). 2 m margin from the circle to each side midpoint.
- Neither ring shares a deck with a squad or a required landing run-up. No rings in printer rooms, checkpoints or K2.
- Audio events (implemented in commit `edb48ee`): `OnEnergyRingWarning(ringId)`, `OnEnergyRingActivated(ringId)`, `OnEnergyRingDeactivated(ringId)`, `OnEnergyRingPassBy(ringId)`. Ring IDs: `S3_R1`, `S3_R2` (**PROPOSED**).

## 7. Checkpoints and fall recovery

| ID | Location | Respawn | Behavior |
|---|---|---|---|
| **CP0** | Start of the spiral, route 2 | Start deck | Sector start; death respawn |
| **C1** | End of tier 1, route 94–100, Y = −16 | Deck centre | Death respawn |
| **C2** | End of tier 2, route 194–200, Y = −32 | Deck centre | Death respawn |
| **C3** | End of tier 3, route 294–300, Y = −48 | (23.81, −48, 0) (**PROPOSED**) | Death respawn |
| **CP1** | K1 printer room | Local (0, −48, 4) → (23.81, −48, 31) | Pre-boss printer checkpoint |
| **CP2 — boss gate** | Last 4 m of K2, 2 m before the gate | Local (0, −48, 24) → (23.81, −48, 51), facing +Z | **Boss retries always start here** |
| **CP3** | Post-boss K1 | Local respawn of that room | After the boss |

- Death before entering the arena respawns at the last activated checkpoint and keeps scrap.
- Entering the arena activates CP2. Death during the boss fight respawns at **CP2**, not at the printer.
- Fall respawn: last safe platform, −10% max HP. Safe-platform registration after 0.50 s, 0.30 s transition, 0.50 s protection, as Sector 1 §7.
- Fall volumes (**PROPOSED**): 12 m below the lowest deck of each tier: tier 1 Y = −28, tier 2 Y = −44, tier 3 and tip Y = −60. Exclude lift shafts while riding and the arena.
- Lifts do not register as safe platforms while moving (**PROPOSED**).

## 8. Printer checkpoint, vestibule and boss gate

**Vestibule conflict resolved: adopted World's solution.** The Astra spec placed a separate 4 m F9 vestibule outside the arena (local Z −24 to −28), while the reused printer template has a 10 m K2 corridor. This spec treats the **last 4 m of K2 (local Z 22–26, route 346–350) as the F9 vestibule**. It holds **CP2** at local Z = 24, 2 m before the gate. Nothing breaks: CP2 keeps its 2 m clearance to the gate, K2 keeps its 6 m width and clearance, and the arena entry stays at local (0, 0, −24). The separate vestibule is dropped, so the printer-to-gate distance stays 10 m instead of 14 m.

- **Boss gate C23:** 6 × 6 m at local Z = 26 (route 350), purple `#8E5BD8` seal.
- No enemies or hazards in K1 or K2.

## 9. Titan arena and exit

Arena-local coordinates; sector position = local + (23.81, −48, 77).

| Item | Value |
|---|---|
| Floor | **48 m diameter** flat circle (radius 24 m), Y = −48. Centre **(23.81, −48, 77)** |
| Entry | C23 at local (0, 0, −24), 180°. Player start (0, 0, −18); boss start (0, 0, 0) |
| Growth marker | (0, 0, 12) for the first growth (Astra spec, proposed) |
| CR8 Titan Core housing | Behind the back rim at 0°, Z 24–28 |
| Hazards | **None in any phase.** No cover, pits or decorative rings. The energy rings stay on the route (§6) |
| Lock-on | **52 m** release and reacquisition in every phase |
| Headroom | Open above for at least 30 m. The arena is offset beside the spire so the hanging shaft does not enter this space |
| Perimeter | CR7, 4 m tall, invisible collision to 8 m |
| Exit | CR10 arch, 6 × 6 m, at 90° (+X), opens after defeat |

**Arena position:** the arena is **not directly under the spiral shaft**. Its centre is about 81 m horizontally from the spire axis (√(23.81² + 77²) ≈ 80.6 m), reached by the level tip route from C3.

**Drop to the Bottom (PROPOSED):** the 8 × 8 m shaft lip is at Y = −48. The hero drops **32 m** to the Bottom's final-approach floor at **Y = −80**. The drop is controlled: fade, braking field, no fall damage (GDD §6.2). 32 m is twice the 16 m tier drop and keeps the Bottom clearly below the tip. The Cradle Chamber is entered later from the final approach through its vestibule (Z −20 to −24, door at (0, −20)); its ceiling is 24 m at the centre and 16 m at the rim (GDD §8.4). The final approach layout is not part of this spec.

## 10. XP/scrap

**Decided:** 1 XP/scrap = 1 XP. The **120** in `Sector3.asset` is the **Sector 3 boss reward** and credits **120 XP** through `OnScrapIntake` (GDD §10.1), not the whole sector's XP/scrap. Squad drops, clear bonuses and caches are additional.

| Source XP/scrap | Target | MVP |
|---|---:|---:|
| S1: drops + clear bonus | 35 + 10 = **45** | 34 + 11 = **45** |
| S2: drops + clear bonus | 54 + 10 = **64** | 54 + 10 = **64** |
| S3: drops + clear bonus | 43 + 10 = **53** | 42 + 11 = **53** |
| S4 | 0 (disabled) | 0 (disabled) |
| **Squad total including clear bonuses** | **162** | **162** |
| O3 tier 2 cache, optional (**PROPOSED**, 30) | 30 | 30 |
| O4 tier 3 bypass cache, optional (**PROPOSED**, 35) | 35 | 35 |
| **Before boss, main path** | **162** | **162** |
| **Before boss, with both caches** | **227** | **227** |
| **Sector 3 boss (`Sector3.asset`)** | **120** | **120** |
| **Sector 3 total, main path** | **282** | **282** |
| **Sector 3 total, with caches** | **347** | **347** |

- **Cache placement (PROPOSED):** O3 on a 4 × 4 m side ledge off the tier 2 lane at route 116–132, reached by a 4 m jump; move its access as described in §15. O4 at the far end of the R2 energy-ring bypass on tier 3, so taking the safe bypass rewards the player. Both persist once collected.
- Boss XP/scrap is granted once on defeat, with the Titan Core fragment.

## 11. Camera notes (PROPOSED)

- Default third-person orbit 4.5 m behind, FOV 70 → 78.
- Lifts: keep the camera behind and slightly above the hero; do not cut.
- Spiral lanes: pull back to 5.5 m so the next gap and the drop below read clearly.
- Energy rings: keep the ring outline and the bypass entrance in frame.
- Squads: enable lock-on; release when cleared.
- Arena: giant-scale framings from the Astra spec (P2 6 m, P3 8 m).
- Drop shaft: keep the camera behind and above the hero through the fade.

## 12. Greybox colors

Use the Sector 1 greybox palette (§10 there), plus World's Sector 3 material swap for printer rooms: midnight blue `#1B2A4A`, floor `#1C273A`, steel `#C8CBD0` / `#7C8086`. Lifts blue `#2878D0`; bypass lanes green `#35A853`; red `#E0402F` only for the energy-ring telegraphs and boss red attacks. Purple `#8E5BD8` for checkpoints, printers and the boss-gate seal.

## 13. Unity hierarchy and prefabs

```text
Sector3_CrownSpire
├── Environment (TransferLift, CrownAnchor, Tier1, Tier2, Tier3, Tip)
├── Traversal (Lifts_L1..L3, EnergyRings_R1_R2, Bypasses, DropShaft)
├── Encounters (SquadTrigger_S1..S3, S4 [disabled in both builds])
├── Pickups (Cache_O3, Cache_O4)
├── Checkpoints (CP0, C1, C2, C3, CP1, CP2, CP3)
├── FallVolumes
├── BossGate_S3
├── BossArena_S3
└── Cameras
```

- Reuse `GreyboxBlock`, `SafePlatform`, `SquadTrigger` (with `mvpComposition`), `Checkpoint`, `FallVolume`, `DropShaft`, `ScrapCache`, `Printer`, `BossGate` and `CameraVolume` from Sector 1 §12.
- **Lift (new prefab, PROPOSED):** `dropDistance`, `speed = 4`, `carryPlayer = true`, `oneWay = true`.
- **EnergyRing (existing):** `ringId`, `radius = 4`, `height = 3`, `warning = 1.2`, `active = 0.8`, `idle = 2.0`, `damage = 10`, `postureDamage = 15`.
- The current `Sector3_Approach` scene is a short flat prototype with two rings; replace it with this layout.

## 14. Greybox validation checklist

- [ ] All sizes, gaps and drops are on the 2 m module, except +1 m combat pads; lanes are 4 m wide.
- [ ] Descend all three tiers in Target using double jump, wall run, wall jump and cliff dive with self-catch; verify that each gate blocks a player missing its required move.
- [ ] Descend both the MVP and Target routes with double jump, wall run, wall jump, cliff dive and self-catch.
- [ ] Each tier drops exactly 16 m; the tip is at Y = −48.
- [ ] Cross R1 and R2 through the timed cycle and through the bypass.
- [ ] No energy ring exists in the Titan arena.
- [ ] Trigger each squad in MVP and Target mixes; check XP/scrap totals in §10.
- [ ] Die before the arena and respawn at the last of CP0, C1, C2, C3 or CP1.
- [ ] Enter the arena and confirm every boss death respawns at **CP2** in the last 4 m of K2.
- [ ] Lock-on holds anywhere in the 48 m arena.
- [ ] Drop shaft lands at Y = −80 without fall damage.

## 15. v0.6.1 traversal gates (PROPOSED)

These replacements preserve route endpoints, the **16 m** descent per tier and the final tip at **Y = −48**. Where this section differs from §§2–4, this section applies. World should rebuild the listed segments as straight modules.

| Gate | Location | Target replacement | Required move |
|---|---|---|---|
| **S3-A cliff dive** | Tier 1, route **6–14** | Remove L1. Takeoff deck ends at route 6, **Y = 0**. Put a **6 m wide** marked hard-landing floor across route **6–14 at Y = −8**, connected to the remaining landing at route 14–18. Keep CP0 at route 2 | Cliff dive and self-catch. Walking off starts the dive; press Jump before impact |
| **S3-B double jump** | Tier 2, route **110–132** | Deck **110–116** at Y = −24; **12 m** level gap **116–128**; deck **128–132** at Y = −24. No walls beside the gap | Double jump + air dash. Base jump + air dash reaches 10.54 m; with double jump, 13.92 m |
| **S3-C wall run and wall jump** | Tier 3, route **238–264** | **22 m** gap from route **238**, Y = −42, to route **260**, Y = −46; landing deck **260–264**. First marked wall on the left runs beside route **239–249**. A divider covering the left half of the crossing at route **249** blocks continuing along that wall; the right-hand side remains open. The opposing right marked wall is **4 m** across, beside route **245–260**. Wall-jump from the first wall to the second, then run to the landing | Wall run and wall jump. Double jump + air dash reaches only about **15.34 m** with this 4 m drop |
| **S3-D optional dive** | Tier 3, beside route **264–286** | Optional side branch: an **8 m** marked dive from a side platform at Y = −38 onto a 4 × 4 m cache platform at Y = −46, then a 4 m jump back to S3. Keep O4's existing bypass access | Cliff dive and self-catch, optional |
| **S3-E optional double jump** | Tier 2, C2 deck at route **194–200** | Optional side cache platform **5 m** above C2, at **Y = −27**. Return by walking off onto the safe C2 deck | Double jump, optional |


- O3 is currently off the tier 2 lane at route 116–132. Move O3's access to C2 or to the landing at route **128–132**, retaining its original 4 m access jump, unless using it as S3-E.
- Disable ledge grabbing on the faces of divider walls and gate side walls so the player cannot bypass a gate. Do not add intermediate platforms to Target gates.
- **Both builds (v0.6.2):** use S3-A, S3-B and S3-C. **Remove the former MVP acrobatics bypass**; MVP receives the acrobatics pack from the slot 2 boss before entering Sector 3. The local bypasses around R1 and R2 energy rings remain.
- Keep the existing post-boss **32 m** scripted drop shaft safe; it does not require self-catch.
- **XP/scrap:** §10 includes squad-clear bonuses. MVP and Target squads each give **45 + 64 + 53 = 162 XP/scrap**. The boss reward in `Sector3.asset` remains **120 XP/scrap**.

## 16. v0.6.1 optional wall-run cache (PROPOSED)

Add optional **S3-F**, a **30 XP-scrap** gold cache on a **4 × 4 m** side platform off the **tier 3 C3 checkpoint (route 294–300, Y = −48)**. Separate it from C3 by a **16 m** level gap with a marked wall along the side, requiring wall run. Provide return wall segments for the trip back. Enable this optional branch in Target; **PROPOSED:** keep it omitted from MVP to limit optional content. The required acrobatics gates are present in both builds. Show its gold marker from C3. All optional side routes show the cache before entry and leave the main corridor unchanged (GDD §4.8).

*Written with Grok Bot, Jan 1, 2027.*
