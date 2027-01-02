# Heptarch Engine — Build Order for the Current Lineup

> **Based on:** GDD v0.6.6, [`boss-final-heptarch.md`](boss-final-heptarch.md), [`cinematic-spec.md`](cinematic-spec.md), [`integration-checklist.md`](integration-checklist.md) and [`parallel-work-breakdown.md`](parallel-work-breakdown.md). Code checked read-only on `claude-mode` at **`9490059`** (9490059717760608ab585cbd343eb3884936ee9a), Jan 1, 2027. Findings come from reading the code and assets; Unity was not run for this document.
> **Final boss:** the Heptarch Engine is the final boss for every pick, as in GDD v0.6.0 §8.4 and the current §8.4. Miyako remains an optional stretch boss in Sector 4. **Scope:** full scope, no cuts (REX MODE, Jan 1). MVP and Target below follow the existing tiers; Target extras are built last, not dropped.
> **References:** **IC** = `integration-checklist.md`, so **IC §1 #13** is row 13 of its default run. **HS** = `boss-final-heptarch.md`. New tuning values are **PROPOSED**.

## 1. Current state in code

A greybox finale already runs from the Sector 3 victory to an ending card and back to the title. Extend it; do not replace it with a separate final-boss scene that breaks the route.

Unity paths below are relative to `Assets/_Game/` unless they start with `ProjectSettings/`.

| Area | Exists at `9490059` | Still needed |
|---|---|---|
| Scenes | `Scenes/Cradle_Chamber.unity` and `Scenes/Ending.unity` are enabled in `ProjectSettings/EditorBuildSettings.asset`. Both contain only a main camera; content is generated at runtime. The disabled leftover `Scenes/Final_Placeholder.unity` is not in the build | The bootstrap below generates the rest |
| Arena | `Scripts/Greybox/CradleChamberBootstrap.cs`, created by `Scripts/Flow/FlowBootstrap.cs`. 40 m floor; 24 invisible ring-wall segments, 8 m tall (`GreyboxPlay.RingWalls`); five plinths at the correct coordinates; a cradle box; player spawn at (0, 0.9, −17.5) | 6 × 6 m sealing door at (0, −20); vestibule Z −20 to −24; octagonal plinths (now square boxes); cradle on a 1 m dais with separate doors and a 10 m arch; visible walls and dome (24 m center, 16 m rim). The cradle is currently a 3 m-tall box |
| Route in | `Scripts/Flow/Sector3Flow.cs` starts the Titan gear-tear with destination `GameFlow.FinalScene`; `Scripts/Flow/GearTearSequence.cs` loads it | The two **final-approach squads** (54 + 61 XP/scrap) and a printer before the finale. The Sector 3 boss currently goes straight to the Cradle Chamber. A main-path player arrives with **727 XP, level 8**, and needs **840** for level 10 |
| Engine | `Scripts/Bosses/HeptarchBossController.cs` (695 lines). Runtime capsule named `HeptarchEngine`, about **12 m tall and 4 m wide**, with a separate `HeptarchCore` sphere. Runtime `SectorData` (`"final"`): 3 × 360 HP, posture 150, lock-on 44 m, 0 scrap | Four-armed model, 8 m footprint, leg and lower-torso hurtboxes. Save the stats and moves to `SectorData` and `BossArchetypeData` assets if wanted |
| Prefabs | Only `Characters/Protagonist/Protagonist.prefab`, `Resources/Protagonist.prefab` and `Prefabs/PrinterStation.prefab` exist. No Heptarch, Cradle Chamber or operator prefab | Engine and hologram prefabs. Existing art: `concept-art/world/2027-01-01/key-locations/03_heptarch_engine_arena_cradle_chamber.jpg` and its `_v2` |
| Phase 1 | Twin blade combo: 4 white hits, 12 damage / 18 posture, 9 m, 160° arc. Laser sweep: red, 1.1 s startup, 20 damage / 25 posture | **Parrying the twin blades does nothing to the engine.** `HeptarchBossController` does not subscribe to `ParryResolver.OnParryResolved`, and its `NotifyParried()` is empty. Today only player attacks and the spectacle parry build its posture. No floor decals; the whole body is tinted instead. `TickBlades()` re-fires the attack-start event at each hit |
| Phase 2 | Charge: red, 1.0 s startup, 24 m/s, 6 m-wide path, 26 damage / 35 posture | Engine walking and returning toward the player. The charge stops when its next position is 16 m or more from center, and the engine does not walk back |
| Phases and deathblow | Three segments; core exposed after 0.50 s at 1.5 m; forced break at 0 HP has no timeout; three deathblows required. `Scripts/Player/KatanaCombatController.cs` applies the impact at 0.40 s and ends the lock at 0.90 s | `ConsiderDeathblow()` measures 3D distance to the core, while HS §7.2 specifies horizontal distance. The exposed core is not clamped to 2 m from the rim. The transition timer starts **after** the 0.90 s deathblow and then runs 6.86 s, about **7.76 s** total; HS §6.3 specifies 6.86 s from the start of the deathblow |
| AI | `PickMove()` uses distance rules and alternates blades and laser by frame count | Weighted selection from HS §5.2, the 12 s punch cooldown, anti-turtle rule and neutral intervals. In Phase 3, any time the player is beyond 16 m the engine picks the punch |
| Giant punch | `HeptarchBossController.BeginSpectacle()`, `TickSpectacle()` and `EndSpectacle()` implement 0.20× slow-mo, 0.60 s / 0.90 s windows and 40 posture. `Scripts/Bosses/ConductorBossController.cs` has a separate, similar implementation, including a double punch | There is **no shared set-piece controller**. Extract one and bind both bosses to it. Add camera, audio ducking, punch knockback and an undodgeable missed punch: the current miss goes through `PlayerVitals.ReceiveAttack()`, which ignores damage during dodge i-frames. Assisted slow-mo currently lasts the full 0.90 s instead of 0.60 s plus ramp and grace |
| Retry | `Scripts/Player/ThirdPersonPlayerController.cs` → `RetryAfterDeath()` calls `HeptarchBossController.RetryEncounter()`, which restores Phase 1. `Scripts/Flow/DeathScreen.cs` reads the engine | Checkpoint `FINAL_GATE` is inside the arena at Z −17.5; move it to the vestibule. Reset the door, adds, abilities and projectiles. In-place retry should restore the core's visual scale too |
| Lineup | `Scripts/Flow/BossSlotResolver.cs`; `Scripts/Flow/LineupRoller.cs` holds `RunLineup` (`rosterVersion`, `pickedId`, `sectorIds`, `bossIds`, `operatorIds`); `Scripts/Data/GirlData.cs`; eight assets in `Resources/Girls/`; `Resources/Boss/BossRoster.asset` has all eight girls and Sector 1–3 active | Operator order and fallback readiness (§2). `RunState` survives scene loads, but I found no persisted quit/continue save for the lineup |
| Operators | Hologram cylinders, 2 m × 2 m, colliders disabled, tinted from the stored `operatorIds` | **A hologram is created on every plinth**, including the fifth, with a neutral tint. Also missing: character models or portraits, idle and speak loops, portrait strip, flicker-out, and Target assists |
| Banter | `LastBanter` shows shared lines in `Scripts/UI/CombatHud.cs` through `Scripts/Flow/Banter.cs`. Phase 3 repeats the intro line | Per-hook speakers from the saved operators. `GirlData` has no `finalOperator` line |
| Ending | `Scripts/Flow/EndingBeat.cs` plays a cradle change, a tinted capsule for the chosen girl, shared reunion and mask-slip lines and a red shift, then loads `Ending`. `Scripts/Flow/FlowScene.cs` shows the ending card, clears the run and returns to `Title` | Every beat is about **0.9 s late**, because the clock starts at `EndingReady`, when the deathblow lock ends. Needs personal lines, per-girl models or portraits, staging, 1.0 s red shift, hard cut at 18.0 s, title card, credits, results with chosen girl and roster version, and skip rules. The current card shows the run seed. No ending events are raised |
| Abilities | Traversal unlocks and levels 1–10 for max HP and posture; Reversed Tide upgrades. `RunState.SignatureAbility` stores one signature string | No controller reads `SignatureAbility`, so stolen abilities are not usable. No Heptarch ability reduction or 90 HP cap (GDD §13.1 #16) |
| Audio | Files `Audio/ambience/2027-01-01/ambience_cradle_chamber_loop.wav`, `sfx_plinth_hologram_loop.wav`, and `Audio/sfx/2027-01-01-set6/ending_ceramic_crack_01.wav` and `ending_red_shift_01.wav`. The two ending clips are assigned in `Resources/Audio/AudioClipBank.asset` | Wire these to the chamber and ending; no playback of those fields was found. Music owner is still undecided |
| Target extras | Reusable pieces: `Scripts/Enemies/EnemyContentFactory.cs`, `SquadRobot.cs`, `SquadDirector.cs`, `GunnerProjectile.cs`, `Scripts/Bosses/ConductorProjectile.cs`, Conductor's double punch | Heptarch missiles, summons, operator assists and double punch |

## 2. Operator resolution

### 2.1 Rule and table

GDD §7.2, Option B: **every unpicked girl who was not a boss**, in the ordered list **Lian, Kaede, Mireille, Iris, Rhea, Noa, Astra, Vela**, operates the engine in her normal outfit. The chosen girl is never an operator. Each slot takes the first girl in its chain who was not picked:

- Slot 1: Lian (G1) → Kaede (G5) → Mireille (G8)
- Slot 2: Iris (G6) → Rhea (G2) → Noa (G4)
- Slot 3: Astra (G3) → Vela (G7)

Only picking a slot's default girl changes that slot. Picking a reserve leaves the default boss in place. There is no wrap-around.

| Picked | Slot 1 | Slot 2 | Slot 3 | Count | Operators in GDD order, plinth 1 → | Plinths | Order produced by code at `9490059` |
|---|---|---|---|---:|---|---|---|
| Lian | Kaede | Iris | Astra | **4** | Mireille, Rhea, Noa, Vela | 1–4 lit; 5 dark | Rhea, Noa, Vela, Mireille |
| Kaede | Lian | Iris | Astra | **4** | Mireille, Rhea, Noa, Vela | 1–4 lit; 5 dark | Rhea, Noa, Vela, Mireille |
| Mireille | Lian | Iris | Astra | **4** | Kaede, Rhea, Noa, Vela | 1–4 lit; 5 dark | Rhea, Noa, Kaede, Vela |
| Iris | Lian | Rhea | Astra | **4** | Kaede, Mireille, Noa, Vela | 1–4 lit; 5 dark | Noa, Kaede, Vela, Mireille |
| Rhea | Lian | Iris | Astra | **4** | Kaede, Mireille, Noa, Vela | 1–4 lit; 5 dark | Noa, Kaede, Vela, Mireille |
| Noa | Lian | Iris | Astra | **4** | Kaede, Mireille, Rhea, Vela | 1–4 lit; 5 dark | Rhea, Kaede, Vela, Mireille |
| Astra | Lian | Iris | Vela | **4** | Kaede, Mireille, Rhea, Noa | 1–4 lit; 5 dark | Rhea, Noa, Kaede, Mireille |
| Vela | Lian | Iris | Astra | **4** | Kaede, Mireille, Rhea, Noa | 1–4 lit; 5 dark | Rhea, Noa, Kaede, Mireille |
| Miyako (hypothetical) | Lian | Iris | Astra | **5** | Kaede, Mireille, Rhea, Noa, Vela | 1–5 lit | Rhea, Noa, Kaede, Vela, Mireille |

Every row ends with the **Heptarch Engine**. The table is the same for MVP and Target.

### 2.2 Verification and anomalies

**Four operators holds for all eight normal picks.** Eight girls − one picked girl − three distinct bosses = four. Both the GDD and `LineupRoller.Roll()` give the same four people in each of those eight rows.

Anomalies:

1. **Operator order differs for all eight picks.** `LineupRoller` sorts by `GirlData.order`, which is G1 through G8. The GDD uses chain order. This changes who speaks the intro and each phase line, and which hologram stands on which plinth. For example, picking Rhea should put Kaede on plinth 1; the code puts Noa there.
2. **Miyako pickable gives five operators.** Picking her leaves Lian, Iris and Astra as bosses and five operators. GDD §7.2 proposes five holograms, with the fifth using plinth 5. Use the alternate intro line in `cinematic-spec.md` §11. Miyako is not in the code today; if she were absent from the roster, `LineupRoller.Roll()` would throw on an attempt to pick her.
3. **Miyako added but not pickable:** if she is placed directly into `BossRoster.girls` and is not added as a resolved sector boss, the current remainder calculation can include her as a fifth operator. Keep her out of the main operator pool, per GDD §8.5. Adding an unknown `sector4` to `activeSectors` would also make `LineupRoller` draw a random girl matching that sector's style. Resolve optional Sector 4 explicitly in the central resolver.
4. **Rhea bug is fixed in the current code.** At `132d539`, `Sector2FoundryBootstrap.ResolveGirl()` explicitly returned Noa when the player picked Rhea. Since `eb4072c`, it reads the saved lineup first and falls back to `BossSlotResolver.Resolve("sector2", ...)`, so picking Rhea gives Iris. Before that fix, the saved operators were Kaede, Mireille, Noa and Vela: Noa appeared **both as the Sector 2 boss and as a hologram**, while Iris, who was actually fought, appeared nowhere in the finale. Keep this pick as a regression test and retest it on older builds.
5. **Fallback changes identities, not the count.** Readiness-based skipping is designed but not implemented. If Lian is picked and Mireille fights because Kaede is unavailable, operators are Kaede, Rhea, Noa and Vela. If Iris is picked and Noa fights because Rhea is unavailable, operators are Kaede, Mireille, Rhea and Vela. Both still have four.
6. **Incomplete or extra sector lists change the count.** `LineupRoller.Roll()` skips null sectors and only fights sectors listed in `activeSectors`. Omitting Sector 2 gives **five** operators; omitting two sectors gives six. An extra sector removes another girl. The Cradle Chamber displays at most five, silently dropping any sixth.
7. **Option A is not implemented.** Fighting all seven remaining girls would use the first five defeated girls as operators, with the other two in the portrait strip. The current run has five plinths, which is enough for that case. Do not build a second Option A path unless it is adopted.
8. **Direct scene testing:** opening `Cradle_Chamber` without a run gives no saved lineup. The current script still shows five tinted cylinders.

Assist mix also varies: picking Astra or Vela leaves no Conductor operator, so there are no bolt-pair assists. This is cosmetic to the operator count and does not block the fight.

### 2.3 Resolver API

`RunState.BeginRun()` already calls `LineupRoller.Roll()`, which calls `BossSlotResolver.Resolve()`, and stores the result in `RunState.Lineup`. Keep that single stored lineup.

**What the finale calls now:**

```csharp
var run = RunState.Ensure();
RunLineup lineup = run.Lineup;              // created once by LineupRoller.Roll()
// lineup.operatorIds[i] -> plinth i + 1
GirlData speaker = run.FindGirl(lineup.operatorIds[i]);
GirlData chosen   = run.FindGirl(lineup.pickedId);   // ending only
int rosterVersion = lineup.rosterVersion;
```

**Centralize creation in the existing resolver (PROPOSED additions).** Add these to `BossSlotResolver`:

```csharp
// Public read call: returns the saved operators; never recomputes them.
public static IReadOnlyList<string> GetFinalOperators(RunLineup lineup) => lineup.operatorIds;

// Run-start only: builds all slots, applies readiness fallback, derives operators once.
public static RunLineup CreateLineup(BossRoster roster, string pickedId,
                                     Func<string, bool> isReady = null);
```

- `RunState.BeginRun()` should reach `BossSlotResolver.CreateLineup()`. Until that switch, make `LineupRoller.Roll()` a thin wrapper around it, and delete the unused duplicate chains in `LineupRoller.FixedSlot()`. Keep the existing array chains in `BossSlotResolver` until GDD §13.1 #9–10 moves them to data; never keep both as active sources.
- Derive the operator order from the same three chains: concatenate `Slot1`, `Slot2` and `Slot3`. Exclude the picked girl and the **actual** bosses saved in `bossIds`. Exclude optional Miyako from the operator pool.
- Apply fallback **before** computing operators, and save once. Sector arenas read the saved `bossIds`, as `Sector2FoundryBootstrap.ResolveGirl()` does now.
- Do **not** add a final sector to `BossRoster.activeSectors`; the finale is always the Heptarch Engine.
- Holograms, portraits, banter, assists, retry and the ending all read the saved lineup. A retry or reload must not call `CreateLineup()`.
- Before release, bump `rosterVersion` if the operator order changes. Existing runs keep their saved lineup. If older saved lineups need correction, do one explicit migration in the resolver and save the result.
- Validate at run start: exactly three main bosses, no duplicates, picked girl absent from bosses and operators. If a later mismatch is found, log it; do not silently resolve a different lineup in the Cradle Chamber.
- For a development shortcut that opens the finale directly, start a run through `RunState.BeginRun()` with a chosen girl. Do not invent a fallback lineup inside `CradleChamberBootstrap`.

## 3. Ordered build steps

**Every step keeps the existing route to the ending working.** After each step, finish one fight from Sector 3 through all three deathblows to the title, and die once to check retry. Keep new features behind a toggle until they pass. Keep the existing `Ending` text card until its replacement passes. Art and audio can start in parallel on placeholders, following `parallel-work-breakdown.md`: M1 Jan 2, M2 Jan 8 (steps 1–4), M3 Jan 14–17 (operators, ending and art), Target extras by the Jan 24 freeze.

### Step 1 — Greybox Cradle Chamber, door, vestibule and plinths

- **Owner:** **World** (layout), with **Unity agent** (door, checkpoint and route); **Audio** connects ambience later.
- **Inputs / dependencies:** existing `CradleChamberBootstrap`, GDD §8.4, HS §8; `BossGate`, `RunCheckpoint`, `SquadTrigger`.
- **Work:** build the 40 m arena, visible walls, vestibule, sealing 6 × 6 m door, five octagonal 1 m plinths, and a closed cradle with two doors. Start the existing engine intro when the player crosses the door, then seal it. Respawn in the vestibule at retry. Hide holograms on plinths without an operator now, so the fifth is dark. Then insert the final approach: two squads and a printer, between the Sector 3 gear-tear and the vestibule. Until the approach is ready, keep the current direct connection.
- **Acceptance:** walk from the vestibule through the door; the door seals and only one intro starts. Jump onto all five plinths; double jump and acrobatics cannot leave the arena. Die and retry in the vestibule, then win and reach the title. After the approach is added, a clean main-path run has 842 XP and level 10, and no reward repeats after death.
- **Integration checklist:** IC §1 #12, #13 (retry), #14; §2 G9, G10; §4 XP table; §5.

### Step 2 — Engine placeholder with Phase 1 attacks

- **Owner:** **Unity agent**; **Character Artist** starts the engine concept; **Elf** approves direction; **Audio** supplies basic telegraph and impact SFX.
- **Inputs / dependencies:** Step 1; existing `HeptarchBossController`, `DuelistBossController` parry handling, `CombatEvents`; HS §2–5.
- **Work:** subscribe to `ParryResolver.OnParryResolved` for twin-blade hits: normal parry gives 18 engine posture, perfect parry 27, and three perfect parries stagger for 1.5 s. Add white and red telegraph icons, floor decals for red attacks, and off-screen indicators. Add lower-body hurtboxes and walking. Keep Phases 2 and 3 available as they are now; do not disable them to build Phase 1.
- **Acceptance:** six perfect blade parries with no other damage break a fresh engine (27 × 6 > 150). Normal parries give 18 each. A single jump clears the laser; standing on a 1 m plinth does not protect the player from it. A player using only starter moves can still hit the legs. The three-segment fight still completes.
- **Integration checklist:** IC §1 #13; IC §1 #3 for telegraph readability; §5.

### Step 3 — Deathblow and phase flow

- **Owner:** **Unity agent**; **Character Artist** and **3D Modeler** block out kneel, core exposure and shutdown; **Elf** reviews the core-down; **Audio** adds deathblow and transition stings.
- **Inputs / dependencies:** Step 2; `KatanaCombatController`, `DeathblowFeedback`; HS §6.1–6.3, §7.2–7.3.
- **Work:** keep three segments and deathblow-only kills. Use horizontal distance for deathblow range, clamp the core inside the rim, clear all attacks and telegraphs on breaks, and make each transition 48/7 s from the start of the deathblow. Reset ability cooldowns only on retry. Use a plain timer until music is confirmed.
- **Acceptance:** deal 360 damage directly to each segment: the engine reaches a forced break and survives until a deathblow. One posture break and one forced break each remove exactly one segment. A normal break expires after 2.5 s of exposure and then gives 1.0 s armor. Pressing deathblow repeatedly removes only one segment. The cradle stays closed until the third deathblow. Die in each phase: retry starts at Phase 1 with the same lineup and time scale 1.
- **Integration checklist:** IC §1 #13; §2 G9; §5. The Heptarch must **not** run the sector-boss gear-tear from IC §2.

### Step 4 — Phases 2–3 and the shared giant-punch slow-mo

- **Owner:** **Unity agent**; **Elf** directs the spectacle; **Character Artist** and **3D Modeler** provide the fist and punch animation; **Audio** adds rumble, muffling and impact.
- **Inputs / dependencies:** Step 3; Astra's Titan giant punch in `ConductorBossController`; GDD §8.3, §12 and §13; HS §4.1.
- **Work:** extract one shared giant-punch controller from the existing two implementations and bind Astra/Vela and the Heptarch to it. Then use the HS §5.2 weights: Charge in Phases 2–3, Core overdrive punch in Phase 3 with a 12 s cooldown.
- **Acceptance:** the punch never appears before Phase 3. Success: 40 posture, 1.0 s stagger. Miss: 35 damage and 50 posture even during a dodge. After two misses the window is 0.90 s. Death, pause, break or scene change during slow-mo never leaves time stuck. Retest Astra's giant punch after the extraction. Win the whole fight.
- **Integration checklist:** IC §1 #11 (Astra regression) and #13; §5.

### Step 5 — Operator holograms wired to the resolver, and banter slots

- **Owner:** **Unity agent**; **Character Artist** supplies portraits and hologram look; **3D Modeler** supplies normal-outfit models and idle/speak loops; **World** dresses plinths; **Elf** approves the look; **Audio** connects hologram loops.
- **Inputs / dependencies:** Step 4; §2 of this document; `BossSlotResolver`, `LineupRoller`, `RunState`, `GirlData`, `Banter`, `CombatHud`; HS §6.4.
- **Work:** centralize lineup creation, save operators in GDD order, and bind holograms, portraits and `finalIntro`, `finalPhase2`, `finalPhase3`, `finalMid` and `finalExtra` to that saved list. MVP holograms do not attack. Use neutral or cyan tint with each girl's palette, avoiding reserved interaction purple, pending Elf's decision. Use portrait cards or tinted capsules if a model is missing.
- **Acceptance:** run all eight picks and compare bosses, operators, plinths and speakers with §2.1. Picking Rhea: Iris fights in Sector 2 and Rhea never appears as boss or operator. Each normal run lights plinths 1–4 only. No `{chosen}` text remains. Retry keeps the same operators. Adding a fallback in a debug test changes operators to match the actual bosses in a new run only.
- **Integration checklist:** IC §1 #1, #2, #8, #13; **IC §3**, all rows and additional checks; §5.

### Step 6 — Ending hand-off: reunion and mask slip

- **Owner:** **Unity agent**; **Character Artist** supplies sweet and possessive portraits; **3D Modeler** supplies expressions and movement; **World** does cradle opening and lighting; **Audio** connects SFX; **Elf** approves staging.
- **Inputs / dependencies:** Step 5; `cinematic-spec.md` §6–10; `EndingBeat`, `FlowScene`, `GameFlow`.
- **Work:** start the ending clock when the **final** deathblow starts. Build portrait cards first, then the shared Timeline. At 0.90 s, remove adds and projectiles and restage the characters. Play reunion, red shift at 12.0 s, mask slip, crack at 17.0 s, hard cut at 18.0 s, title card, credits and results. Bind only `RunLineup.pickedId`, in her normal outfit.
- **Acceptance:** for all eight picks, the chosen girl appears and none of the operator holograms remains. Beats match `cinematic-spec.md` §6.2 in real time apart from the 0.12 s hit-stop pause. A first and repeat view follow the skip rules. Results show the chosen girl and roster version, and `OnEndingFinished` fires once. Return to title and start a new run with no carried abilities or XP. The ending works with music disabled.
- **Integration checklist:** IC §1 #1 and #14; IC §3 lineup agreement check; §4 final XP row; §5.

### Step 7 — Target extras: missiles, adds, assists and double punch

Add one extra at a time, each behind the `mvpSimplified` flag, and finish a full fight after each.

- **Owner:** **Unity agent**; **Character Artist** and **3D Modeler** make missile pods, hatch and assist casts; **World** checks spawn clearance; **Audio** adds SFX; **Elf** approves.
- **Inputs / dependencies:** Steps 1–6; existing robot factory, projectiles and shared giant punch; HS §4 and §6.4.
- **Work order:** (7a) missile volley; (7b) one Phase 2 summon of one Striker and one Gunner, with no XP; (7c) operator assists keyed by the actual operator's `GirlData.style`; (7d) double core overdrive punch, available after the first successful spectacle parry or after 20 s in Phase 3.
- **Acceptance:** reflected missiles hit the engine or adds and never kill the engine. Adds drop no XP. Assists never overlap a red engine telegraph, spectacle or break, and picking Astra or Vela still runs assists without errors. Death or break clears missiles, adds and assists. Turning the Target flag off restores the MVP fight. Both MVP and Target reach the ending.
- **Integration checklist:** IC §1 #13, #14; IC §3; §4 summoned-add XP check; §5 Target sign-off.

## 4. Balance check

### 4.1 Player kit at the finale

By design the player enters at **level 10**: **190 HP, 145 posture**, +10% basic katana damage and +10% basic katana posture damage. The player has double jump from slot 1 and wall run, wall jump, cliff dive and self-catch from slot 2, plus one stolen signature ability per defeated girl: three in a normal run. MVP equips one stolen ability; Target equips all three. If MVP has not built the Sector 3 ability, the player still owns two. There are three free refinement charges, for example one ability at level 3 (+40%) and another at level 2 (+20%).

| Level 10 attack | HP damage | Posture |
|---|---:|---:|
| Light 1–4 | 11 / 11 / 15.4 / 17.6 = **55** | 8.8 / 8.8 / 13.2 / 15.4 = **46.2** |
| Heavy | 27.5 | 33 |
| Charged heavy (0.60 s charge) | 38.5 | 44 |
| Aerial plunge | 24.2 | 27.5 |
| Reversed Tide, every 3.0 s | 28, or 30.8 if treated as basic katana | 30, or 33 if treated as basic katana |
| Riposte after perfect parry | 18, or 19.8 if scaled | 22, or 24.2 if scaled |
| Stolen abilities | 60% of normal damage; **90 HP maximum per segment** across all stolen abilities | 50% of normal posture; **no posture cap** |

GDD §10.5 does not say whether levels 9 and 10 apply to Reversed Tide or riposte. The calculations below use unscaled values for those two unless stated.

The engine has **3 × 360 HP = 1,080** and **150 posture per phase**. A deathblow removes the whole current segment, so 150 posture is the shorter route.

### 4.2 Combos that can make the fight trivial

| Combo | Result | Assessment |
|---|---|---|
| **Three perfect blade parries + three ripostes** | 3 × (27 + 22) = **147** posture; 153 if riposte gets +10%. This requires cancelling each riposte into the next parry | One blade combo, possibly plus one small hit, ends a phase. Even ripostes are not needed for a fast break: six perfect parries break it |
| **Opening burst with three Target abilities** | Default Iris/Lian/Astra trio: Command Sweep, Wheelstep Rhythm and Pocket Astrolabe give **41** posture, or 48 HP. Add Light 1–4 (46.2) and Reversed Tide (30) = **117.2**. Iris picked: Foundry Piston (20 posture, 28 at level 3) makes the ability total 46–54 | About 2–3 seconds can remove most of one phase's posture |
| **Combined parry example** | Two perfect parries = 54; default refined abilities ≈ 46.6 (Command Sweep at level 3); Reversed Tide = 30; Light 1–2 = 17.6. Total **148.2** | A capable player can end each phase in roughly one engine attack cycle |
| **Perfect-parry staggers** | Every third perfect parry staggers the engine for 1.5 s and cancels its current attack in the current controller. Spectacle parries also count | The player gets free attack windows, and the engine may show few of its moves |
| **No ability reduction in the current design** | If stolen abilities land before GDD §13.1 #16, the strongest reachable trio (Second Step, Foundry Piston, Pocket Astrolabe) gives **86 HP and 94 posture** in one opening volley | Implement the reduction and cap **before or with** the ability controller |
| **Pure HP damage** | Light 1–4 chained in about 1.24 s deals 55 HP, about 44 HP/s. With Reversed Tide every 3 s and 90 ability HP, a passive engine would still need roughly 6–7 s per segment | Slower than posture, but still short if the engine stays staggered |
| **Level 10 health** | 190 HP absorbs 15 blade hits of 12, 9 lasers of 20, or 5 giant punches of 35 | Survivability is high: the sixth missed giant punch is the lethal one |

Also check the arena itself. Blades and the charge test horizontal distance only, so double jump does not avoid them. The engine's current capsule is only 4 m wide, and after a charge it stays where it stopped. A player who circles behind gets time for free hits. Don't mark the chamber walls as wall-run surfaces by accident; only marked walls are runnable.

The current code is the opposite problem in one respect: twin-blade parries add no engine posture, and stolen abilities cannot be used. Fix those first, then measure with the full kit.

### 4.3 Tuning hooks (PROPOSED)

Keep **3 × 360 HP and posture 150** until playtests show a problem. Put Heptarch-only multipliers in one ScriptableObject, `HeptarchBalance`, with a development overlay showing damage and posture by source and time per phase.

| Hook | Starting value | Change if playtests are too easy |
|---|---|---|
| `stolenHpScale`, `stolenPostureScale`, `stolenHpCapPerSegment` | 0.60, 0.50, 90 (existing proposal) | Cap applies to every hit, including Second Step's echo and Vela's turret. Count only actual damage |
| `stolenPostureCapPerSegment` | 60 | Stop stolen abilities from adding posture after 60 in one segment; reset per segment and on retry |
| `bladePerfectPosture` / `bladeNormalPosture` | 27 / 18 (existing) | 21 / 15 if parry-only play ends phases in one or two combos |
| `ripostePostureScale`, `ripostePerCombo` | 1.0, no limit | 0.5, or one riposte per blade combo, or allow riposte only after the combo ends |
| `staggerCooldown`, `spectacleCountsTowardStagger` | 0 s, true (existing behavior) | 6 s between three-perfect staggers; spectacle parry keeps its own 1.0 s stagger |
| `phasePosture` | 150 / 150 / 150 | Phase 3 only: 180. Phase 1 stays familiar |
| `playerDamageScale` for engine attacks | 1.0 | 1.15 for normal attacks only, if level 10 players take almost no meaningful damage |
| Minimum spectacle | Not guaranteed | Force the first punch in Phase 3 within 6 s of combat, after a full telegraph, so even a fast player sees the callback |

**Target:** median first-play finale within the **6 minute** budget including retries, and each phase showing at least **two different engine attacks** to a typical player. Record time per phase, whether each segment ended by posture or HP, deaths, and the share of posture from parries, katana and stolen abilities. Test the default trio, the Iris-picked trio (Foundry Piston), an Astra pick, and Miyako if she ships. Fix the definition of which moves receive the level 9 and 10 bonuses before comparing results.

## 5. Risks and open questions

1. **Level 10 depends on the missing final approach.** Without its 115 XP, the finale starts at level 8 on the main path. Build the approach as part of Step 1.
2. **Regression from extracting the giant punch.** Astra, Vela and the Heptarch will share it. Retest both Astra and Vela.
3. **Old saves and roster version.** Changing operator order affects saved lineups. Decide whether to migrate existing test runs or keep them unchanged until a new run.
4. **Miyako:** will she be added, and can she be picked? GDD §7.2 would give five operators if she is picked. Confirm that she never joins the operator list when she is only an optional boss.
5. **Roster rules marked PROPOSED:** GDD §7.2 still marks the replacement order and interim fallback as proposed. Confirm them, including what happens to saved runs when a substitute kit becomes ready.
6. **Art choices for Elf:** four-arm motifs, which arm forms the giant fist, how the core lowers to 1.5 m, hologram tint, and ending staging.
7. **Music:** who owns it? 140 BPM is proposed. Use timers and subtitles meanwhile.
8. **MVP versus Target:** HS §13 still asks whether cutting missiles, adds and assists from MVP is acceptable. The full-scope decision means Target extras are still built.
9. **Rewards:** should the final boss remain at 0 XP and no gear? Current design says yes.
10. **Transition length:** decide whether to use 6.86 s from the deathblow start (spec) or the current longer timing. This plan uses the spec.
11. **Performance and readability:** a 12 m engine, holograms and adds share one camera. Keep telegraphs white and red, and keep the chamber free of red lighting until the ending.

## 6. Suggested documentation changes

These were not edited as part of this document.

- `boss-final-heptarch.md`: §1.1 says MVP has **5** holograms; change to 4. Remove the "4 or 5" wording in §13 that describes the normal count, or limit five to optional cases. Update the source version from GDD v0.5.7, and link this build order.
- `GDD.md` §7.2: define a single operator-order key and note that `GirlData.order` currently stores G-number order. Exclude Miyako explicitly from operators unless picked.
- `GDD.md` §13.1 #24 and the following notes, plus `parallel-work-breakdown.md`: mark the Rhea spawn bug as fixed in code at `eb4072c`, pending a play test.
- `GDD.md` §8.4 and §13.1: add the missing twin-blade parry posture, the fifth hologram, and the late ending to the Unity change list.
- `GDD.md` §10.5: state whether levels 9 and 10 apply to Reversed Tide, riposte, charged heavy and aerial attacks.
- `integration-checklist.md` §1 #13: add checks for plinth 5 being dark, operator order, and pick-Rhea regression.

Written with Grok Bot, Jan 1, 2027.
