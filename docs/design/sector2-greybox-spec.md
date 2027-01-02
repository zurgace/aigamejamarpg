# Sector 2 Greybox Layout Spec — Foundry Stacks to the Crown Spire

> **Extra MVP squads (decided by REX MODE, Jan 1, v0.6.4):** the former extra MVP squads in Sector 1, Sector 3 and the final approach are removed now that Sector 2 ships. This shortened Sector 2 still has two squads in MVP.

*Unity URP · **GDD v0.6.2** is the source of truth. Shared conventions come from `sector1-greybox-spec.md` and `sector3-greybox-spec.md`. All layout values here are **PROPOSED**. All characters are clearly adult and the content is livestream-safe.*

**Summary:** one straight Foundry corridor, **260 m** in Target and **230 m** in MVP, measured from entry to the Sector 3 portal and including the arena and post-boss teaching route. Both builds fight slot 2: **Iris → Rhea → Noa**. First-run estimates: **12 min Target**, **8.5 min MVP**.

## 1. Coordinates and K1 → Sector 2 entry

- Unity: **+X right, +Y up, +Z forward**. Origin is the centre of the entry deck's starting edge. **2 m module**, **4 m** lanes, decks **0.5 m** thick; named rooms and squad decks are wider. Y is the walkable top. Wall thickness and polar arena placements are exceptions, as in Sector 1.
- After the Sector 1 boss, the hero uses Sector 1's **post-boss K1 printer**. Save XP/scrap, levels, lineup, cleared rewards and double jump there. Its exit starts the existing safe scripted descent, which loads **Sector2_Foundry**. The descent deals no fall damage.
- **CP0** activates automatically on arrival. Respawn at **(0, 0, 4)**, facing +Z; this checkpoint is identical in both builds. If the player quits during the transition, load Sector 2 at CP0 with the saved state. Reload does not repeat the Sector 1 reward.
- The hero enters with single jump, air dash, ledge grab and double jump. Wall run, wall jump, cliff dive and self-catch unlock only after the Sector 2 boss.

## 2. Route

MVP removes the contiguous **Target Z = 94–124** section (**30 m**: 8 m breather + 22 m S3 deck) and joins the remaining decks. Every later MVP element keeps its local layout and moves **−30 m** along Z.

| Target Z (m) | MVP Z (m) | Element | Width × length (m) | Y (m) | Notes |
|---|---|---|---|---:|---|
| 0–8 | 0–8 | Entry arrival deck; **CP0** | 8 × 8 | 0 | CP0 trigger Z=2; respawn (0, 0, 4) |
| 8–16 | 8–16 | Entry lane | 4 × 8 | 0 | Safe double-jump prompt; no reward gate |
| 16–34 | 16–34 | **S1** squad deck | 18 × 18 | 0 | First robot encounter |
| 34–46 | 34–46 | Breather and takeoff; **CP-G1** | 4 × 12 | 0 | CP-G1 at the takeoff side; preview of later wall-run route to the right (+X) |
| 46–58 | 46–58 | **G1 double-jump gap** | 4 × 12 | — | ΔY = 0; no walls, rails or intermediate platform |
| 58–66 | 58–66 | G1 landing | 4 × 8 | 0 | Full landing for double jump + air dash |
| 66–86 | 66–86 | **S2** squad deck | 20 × 20 | 0 | Second robot encounter |
| 86–94 | 86–94 | Breather lane | 4 × 8 | 0 | Entrance to optional gold-scrap route on the left |
| 94–102 | — (removed) | Extended breather (Target only) | 4 × 8 | 0 | Removed in MVP; continue looking toward preview wall |
| 102–124 | — (removed) | **S3** squad deck (Target only) | 22 × 22 | 0 | Third robot encounter; removed in MVP |
| 124–136 | 94–106 | Final breather | 4 × 12 | 0 | No enemies; calm approach to printer |
| 136–152 | 106–122 | **K1** pre-boss printer; **CP1** | 14 × 16 | 0 | CP1 2 m inside entrance; printer at local X=−4 |
| 152–162 | 122–132 | **K2** approach and vestibule | 6 × 10 | 0 | First 6 m approach; last **4 m** is the boss vestibule |
| 162–164 | 132–134 | Arena entry connector | 6 × 2 | 0 | Boss gate at start of connector; **CP2** in vestibule |
| 164–192 | 134–162 | **Foundry arena** | 28 × 28 | 0 | 28 m diameter circular floor |
| 192–194 | 162–164 | Arena exit connector | 6 × 2 | 0 | Exit opens after the gear-tear |
| 194–210 | 164–180 | Post-boss **K1** printer; **CP3** | 14 × 16 | 0 | Free refinement; **CP3** at room entrance |
| 210–218 | 180–188 | Acrobatics teaching deck; **CP-A1** | 8 × 8 | 0 | CP-A1; show wall-run and wall-jump prompts |
| 218–238 | 188–208 | **G2 wall-run and wall-jump gap** | 4 × 20 | — | Two facing marked walls; divider forces a wall jump |
| 238–246 | 208–216 | G2 landing; **CP-A2** | 6 × 8 | 0 | CP-A2; show cliff-dive and self-catch prompts |
| 246–254 | 216–224 | **G3 cliff dive** | 6 × 8 | 0 → −8 | Walk off to start dive; lower hard floor fills Z span at Y=−8 |
| 254–260 | 224–230 | Lower exit deck; **CP4** | 6 × 6 | −8 | CP4; 4 × 4 m portal loads Sector 3 transfer lift |

## 3. Robot encounters and XP/scrap

**1 scrap = 1 XP.** Every amount below is XP/scrap. Striker drops **8**, Gunner **10**, Lancer **10**, Bulwark **15**. Squad triggers are 2 m inside each deck; spawn warning **0.8 s**; at most **2 attackers**. Close barriers until the squad is cleared. Cleared squads persist; dead robots never drop twice.

| Encounter | Target composition | Target drops | Target clear bonus | Target total | MVP composition | MVP drops | MVP clear bonus | MVP total |
|---|---|---:|---:|---:|---|---:|---:|---:|
| **S1** | 2× Lancer + 1× Gunner | 30 | 10 | **40** | 3× Striker + 2× Gunner | 44 | **15** | **59** |
| **S2** | 1× Bulwark + 2× Striker | 31 | 10 | **41** | 4× Striker + 2× Gunner | 52 | **16** | **68** |
| **S3** | 2× Gunner + 2× Striker | 36 | 10 | **46** | — | — | — | — |
| **Squads** | | 97 | 30 | **127** | | 96 | 31 | **127** |
| **Slot 2 boss** | Iris / Rhea / Noa | | | **100** | Iris / Rhea / Noa | | | **100** |
| **Main path** | | | | **227** | | | | **227** |
| **O1 optional cache** | | | | **30** | | | | **30** |

- The MVP clear bonuses are slightly higher than the standard **10** so both builds enter and leave the Sector 2 boss with **345** and **445** XP/scrap on the main path.
- Main-path cumulative totals: start Sector 2 **218**; Target S1/S2/S3 **258 / 299 / 345**; MVP S1/S2 **277 / 345**. Level 5 unlocks at **290**, level 6 at **440**.
- **Spawns (X, Z relative to deck centre):**
  - **S1 Target:** Lancer (−4, +2), Lancer (+4, +2), Gunner (0, +6). **S1 MVP:** Striker (−4, +2), Striker (0, +2), Striker (+4, +2), Gunner (−6, +6), Gunner (+6, +6).
  - **S2 Target:** Bulwark (0, +2), Striker (−4, +4), Striker (+4, +4). **S2 MVP:** Striker (−6, +2), Striker (−2, +2), Striker (+2, +2), Striker (+6, +2), Gunner (−4, +8), Gunner (+4, +8).
  - **S3 Target:** Striker (−4, +2), Striker (+4, +2), Gunner (−6, +8), Gunner (+6, +8).
- Place two **B5** barricades at each squad deck, (±6, −4) relative to its centre. No cover blocks the centre line. Breathers have no enemies.

## 4. Double jump, preview and optional route

### 4.1 G1 — required double jump

| Item | Target and MVP |
|---|---|
| Takeoff | Z **34–46**, Y **0**; 12 m runway, **4 m** wide (X −2 to 2) |
| Gap | Z **46–58**, **12 m** long and **4 m** wide |
| Landing | Z **58–66**, **4 m wide × 8 m long**, Y **0** |
| Height difference | **ΔY = 0** |
| Required input | Run, Jump at the edge, double jump near the apex, and air dash. Jump + air dash reaches **10.54 m**; with double jump, **13.92 m** (**1.92 m** margin) |
| Fail-safe | **CP-G1** at the takeoff, respawn **(0, 0, 42)**, facing +Z |

No wall-run surfaces, intermediate platforms or rails within **8 m** of either side of G1. Disable ledge grabbing on the underside and side faces; the front face of the landing allows the normal ledge grab.

**Fall recovery for G1, O1 and G2:** a fall volume at **Y = −6** covers X −32 to 32 from the entry to the end of G2's landing, excluding the boss arena. Decorative molten metal at **Y = −10** causes no additional damage. Return to the gate's takeoff checkpoint for G1 or G2, or to the O1 breather for O1. For any other fall, return to the last registered safe platform or the latest checkpoint. Use a **0.30 s** transition, subtract **10% of maximum HP**, then give **0.50 s** protection. If HP reaches 0, handle a normal death. Keep all XP/scrap.

### 4.2 Preview of a later wall-run route

- On the **right (+X)** side, visible from S1 and the G1 takeoff: ledge **P1**, X **24–28**, Z **36–40**, Y **+8**; cyan marked wall at X **28**, Z **40–52**, Y **+6 to +14**; ledge **P2**, X **24–28**, Z **52–56**, Y **+8**.
- At Z **36**, gently look ahead toward P1 for **1.5 s** without removing control. Show: **"Wall-run route — unlock this power later."** No cache is placed on the preview.
- The preview is decorative and unreachable. Invisible side boundaries keep the hero within the playable decks and active gaps. The same cyan wall markings return on Iris's arena walls and on G2, where the hero uses them. The post-boss G2 is the first playable wall run.

### 4.3 O1 — optional risky gold-scrap route

Both builds include this cheap detour; it can be cut without changing main-path XP.

1. From breather Z **86–94**, look left (−X). Green strips mark the entrance at Z **88–92**; the gold cache is visible from the main lane.
2. Jump **4 m** left from main edge X **−2** to staging platform X **−10 to −6**, Z **88–92**, Y **0** (**4 × 4 m**).
3. Double jump and grab the adjacent cache platform X **−14 to −10**, Z **88–92**, Y **+5** (**4 × 4 m**). Collect **30 XP/scrap**, once.
4. Return by walking **+X** onto the staging platform, then jumping the 4 m gap back to the main lane. The +5 m drop is safe. Missing either side gap uses fall recovery back to the breather at **(0, 0, 90)**. The main lane bypasses the detour entirely.

## 5. Boss checkpoint, vestibule and Foundry arena

| Element | Target Z | MVP Z | Notes |
|---|---:|---:|---|
| **CP1 / pre-boss K1** | K1 136–152 | K1 106–122 | Respawn **4 m** after K1 entrance: Target **140**, MVP **110**. Printer at X **−4**, **8 m** after entrance. Preload the saved slot 2 boss |
| K2 approach | 152–158 | 122–128 | **6 × 6 m**, first part of K2 |
| **Vestibule / CP2** | 158–162 | 128–132 | **6 × 4 m**, last 4 m of K2 |
| **CP2 respawn** | **160** | **130** | **(0, 0, Z)**, facing +Z, **2 m** before the boss gate |
| Boss gate | 162 | 132 | **6 × 6 m**; closes when the fight starts |
| Arena centre | **178** | **148** | Y **0** |
| Post-boss K1 / **CP3** | K1 194–210; respawn **198** | K1 164–180; respawn **168** | Free refinement charge |

No enemies or hazards in K1, K2 or the vestibule. **Every boss retry starts at CP2**, not CP1. Reset the same girl, HP, posture, projectiles and vents; reopen the gate. Return control within **1.5 s**, maximum **2.0 s**. Read the girl from the saved lineup and never reroll.

**Arena-local coordinates:** add **(0, 0, 178)** in Target or **(0, 0, 148)** in MVP. Angles increase clockwise from +Z toward +X.

- **Floor:** circular, **28 m diameter**, ceiling **at least 12 m** or open. Central **16 m diameter** stays flat and empty. Entry at local **(0, 0, −14)**, exit at **(0, 0, 14)**, both **6 m** wide.
- **Starts:** hero **(0, 0, −6)**, boss **(0, 0, 2)**.
- **Lock-on:** use the existing lock-on acquisition range; release beyond **30 m** (`lockOnReleaseDistance`). Camera 4.5 m behind, FOV 70, collision pull-in around the walls.

| Addition | Arena-local placement |
|---|---|
| **Four perimeter wall panels** | Each **8 m long × 6 m high**. Tangent to the circular edge at **30°, 150°, 210°, 330°**; centres **(7.00, 0, 12.12)**, **(7.00, 0, −12.12)**, **(−7.00, 0, −12.12)**, **(−7.00, 0, 12.12)**. Place the **0.5 m** thickness outside the circle. Add small flush floor aprons between the circle and each wall (maximum **0.57 m** deep) and extend the boundary collision around them |
| **Two low platforms** | Each **4 × 4 m**, **+1 m** high. P1 at **55°**, radius **11 m**: **(9.01, 0, 6.31)**; P2 at **235°**: **(−9.01, 0, −6.31)**. Rotate each platform so one side faces the centre |
| **Platform ramps** | One **2 m wide × 4 m long** ramp on the side of each platform toward the nearer entrance or exit, rising from Y **0** to **+1** (about **14°**). Bake platforms and ramps into NavMesh |

**Keep from Rhea's old arena:** the two flush **steam vents** at local **(±10, 0, 0)**, each **4 × 4 m** and **3 m** high. Phase 2 only; **10 HP / 15 posture**; cycle **1.2 s warning → 1.0 s active → 3.0 s idle**, first warning **3.0 s** into Phase 2. Delay warnings during any slot 2 boss's red attack, including Iris's red moves. Keep the gold/charcoal curb, invisible perimeter collision, background furnaces outside the floor, entry and exit, and warm lighting. Keep the old arena free of cover and extra hazards; there are no molten pits, adds or grind rails.

- **Iris:** leaps between the perimeter walls and lands in melee reach. She demonstrates wall movement; the player cannot wall-run during the fight.
- **Rhea and Noa:** fight mainly on the central floor. Noa can use the low platforms for gun-kata. Their charges stop at platform edges or route around them through NavMesh; they do not get stuck. The same arena, stats, hazards and rewards apply.
- Wall panels and platforms must not hide white **#FFFFFF** or red **#E0402F** telegraphs. Fade a wall if it blocks the camera.
- After the final deathblow, play the gear-tear, unlock acrobatics, and allow the player to try the arena walls before leaving through the exit.

## 6. Post-boss acrobatics teaching route

Identical in both builds apart from the **−30 m** MVP offset. Let **d** = distance from the start of G2: Target Z **218 + d**, MVP Z **188 + d**.

1. **Teaching deck:** CP-A1 respawn at d **−6**. Show **"Jump toward the cyan wall to wall-run. Hold forward and press Jump to wall-jump across."**
2. **G2:** **20 m** gap, **4 m** wide, landing **ΔY = 0**. Base jump + double jump + air dash reaches only **13.92 m**.
   - **Left marked wall:** inner face X **−2**, d **−2 to 10**, Y **−2 to 8**.
   - **Divider 1:** d **+2**, X **0 to +2**, blocks the right half and directs the hero to the left wall.
   - **Divider 2:** d **+10**, X **−2 to 0**, blocks the left half and forces a wall jump to the right wall.
   - **Right marked wall:** inner face X **+2**, d **+6 to 20**, Y **−2 to 8**.
   - Dividers extend from Y **−6 to 12**. Disable ledge grabbing on dividers and side boundaries at X **±2**, so the player cannot pass around the dividers. Show a wall-jump prompt as the hero reaches d **+5**.
   - Sequence: left wall run for about **7 m** → wall jump across → right wall run for the remainder. Each wall run is below the **13.6 m** limit.
3. **G2 landing:** CP-A2 respawn at d **+22**, Target Z **240**, MVP Z **210**.
4. **G3 cliff dive:** walk off the marked edge at Target Z **246**, MVP Z **216**. The dive starts after the **0.12 s** coyote time. The opening is **6 m wide × 8 m long**, with a continuous marked hard-landing floor at **Y = −8**. Show a large **"Jump to self-catch"** prompt. If the player misses the catch, apply **25 HP** and continue if alive; death returns to CP-A2. Exclude G3 and the lower deck from fall volumes.
5. **Lower exit deck:** Y **−8**. The CP4 trigger covers this entire deck at Y **−8**, from Target Z **254–260**, MVP Z **224–230**. **CP4** respawn at Target Z **255**, MVP Z **225**; its vertical end-wall portal is a **4 × 4 m** blue **#2878D0** doorway across the final edge, Target Z **260**, MVP Z **230**. Walking into it saves and loads **Sector3_Approach**, starting on the existing **12 m** transfer lift (Y **+12 → 0**). Both builds use this connection.

## 7. Checkpoints summary

| Checkpoint | Target respawn | MVP respawn | Use |
|---|---|---|---|
| **CP0** | (0, 0, 4) | (0, 0, 4) | Entry from Sector 1 post-boss K1 |
| **CP-G1** | (0, 0, 42) | (0, 0, 42) | Before G1 |
| **CP1** | (0, 0, 140) | (0, 0, 110) | Pre-boss printer |
| **CP2** | (0, 0, 160) | (0, 0, 130) | Boss vestibule and boss retries |
| **CP3** | (0, 0, 198) | (0, 0, 168) | Post-boss printer |
| **CP-A1** | (0, 0, 212) | (0, 0, 182) | Before wall run and wall jump |
| **CP-A2** | (0, 0, 240) | (0, 0, 210) | Before cliff dive |
| **CP4** | (0, −8, 255) | (0, −8, 225) | Exit to Sector 3 |

## 8. Unity and validation

- Scene: **`Assets/_Game/Scenes/Sector2_Foundry.unity`**, containing the corridor, arena and exit route. Add it to Build Settings between **Sector1_Skybridge** and **Sector3_Approach**.
- Create **`Assets/_Game/Resources/Boss/Sector2.asset`** from the shared boss data format: **2 × 360 HP Target / 2 × 280 HP MVP** (**decided by REX MODE, Jan 1**), posture **120**, **scrap = 100** XP/scrap, lock-on release **30 m**, arena diameter **28 m**. Use **Iris.asset** by default, with **Rhea.asset** or **Noa.asset** as substitutes.
- Reuse Sector 1 prefabs and greybox colours. Group geometry under **Route**, **TargetOnly**, **Encounters**, **Checkpoints**, **FallVolumes**, **BossGate_S2**, **BossArena_S2** and **PostBossRoute**. Enable wall-run surfaces in both builds; the player's **AcrobaticsUnlocked** flag controls access.

- [ ] Cross G1 with double jump in both builds; confirm it fails without double jump and that a fall returns to CP-G1.
- [ ] See the wall-run preview before G1; confirm the preview cannot be reached.
- [ ] Clear every squad and verify XP/scrap with and without O1.
- [ ] Run Iris, Rhea and Noa in the arena; check lock-on, vents, ramps and CP2 retries.
- [ ] Complete G2 and G3 after each possible slot 2 boss; fall and missed-catch recovery must work.
- [ ] Load Sector 2 from Sector 1, quit and continue, then reach Sector 3 in both builds.

*Written with Grok Bot, Jan 1, 2027.*
