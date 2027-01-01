# Level 3–6 unlocks — build specification

Written with Grok Bot, Jan 1, 2027. Sources: GDD v0.6.7 (§2–§5, §10), `animation-clip-list.md`, `player-controller-tuning.md`, `integration-checklist.md` and `schedule-check.md`. Unity checked read-only on `claude-mode`, comparing `ff1656e` with the newer **`1eaa523`**; all file and line references below are to `1eaa523`.

The GDD §10.5 progression is authoritative. The display names here are new labels for the same GDD moves. Values or rules marked **PROPOSED** fill gaps that the GDD leaves open. The clip list already assigns clips to the same four unlocks, so the GDD ordering and these clips agree.

## 1. Rules and controls

- Levels run from 1 to 10. 1 scrap = 1 XP. Each threshold automatically grants the next level and its fixed move, in order. No choice menu and no printer cost.
- Each level adds +10 max HP and +5 max posture, and restores the HP gained. Level-ups never pause combat.
- The starter kit stays as specified: single jump (2.2 m, apex 0.38 s), lights 10/8, 10/8, 14/12 (damage/posture), heavy 25/30, Reversed Tide (0.20 s startup, 20/22, 3 m, 4 s cooldown), and the 5 m dodge (0.18 s, i-frames 0.00–0.20 s, 0.45 s cooldown).
- Boss slot 1 alone grants double jump. Boss slot 2 alone grants wall run, wall jump, cliff dive and self-catch. Levels grant no traversal power.
- F / RT (R2), R / LT (L2) and C / D-pad Down remain stolen-ability slots 1–3. V / D-pad Right remains Reversed Tide. Following GDD §3 and §10.5, levels 3–6 extend the existing Light and Heavy controls contextually instead of taking any of those four bindings.
- Enemy telegraphs remain white (parryable, at least 0.33 s) or red (unparryable, at least 0.80 s). These hero moves show only cyan or pale-gold effects, never a red glow. None of them grants i-frames, changes parry windows or changes enemy telegraphs.
- Attacks can be cancelled into dash or parry after active frames, not during startup or active frames. Incoming damage during charging interrupts the charge (**PROPOSED**). Normal hit reactions also interrupt the other moves.
- Only a deathblow kills a boss. Any of these moves that reduces a boss to 0 HP forces a posture break.

## 2. Unlock table

Timings are **startup / active / recovery in seconds**. Damage and posture are per hit against each target, before levels 9–10. All eight clips below are marked **needed** in the clip list.

| Level and move | Input | Startup / active / recovery | Damage / posture | Range | Cooldown | Combat and traversal | Clips and priority |
|---|---|---|---|---|---|---|---|
| **3 — Closing Current** (GDD: Light 4) | Grounded: after Light 3, press **Left mouse / X (Square)** again | **0.10 / 0.10 / 0.35** (0.55 s total) | **16 / 14** | **2.2 m**, 100° front arc, plus the GDD's **0.4 m** forward step (**range and arc PROPOSED**, same as other lights) | None (**PROPOSED**) | Four-light string: 50 damage / 42 posture, up from 34 / 28. Gives the player a longer combo before the first boss. No traversal change | `hero_light_4` — **P0**, 0.55 s, one-shot |
| **4 — Anvil Rise** (GDD: Charged heavy) | Grounded: hold **Right mouse / Y (Triangle)** for **0.60 s**, then **release**. Release before 0.60 s for a normal heavy | Charge **≥0.60 s**, then **0.00 / 0.12 / 0.45** after release (**PROPOSED**, matches the clip). Normal early release: **0.35 / 0.12 / 0.45** | **35 / 40**. Early release: **25 / 30** | **2.5 m**, 100° front arc, 0.5 m forward step (**PROPOSED**, inherited from heavy) | None (**PROPOSED**); each attack needs a fresh press | A committed single hit for high posture damage. Breaks Bulwark frontal shields like the normal heavy (**PROPOSED**). Can be practiced on the post-boss target and used against Bulwarks in Target Sector 2. No traversal change | `hero_charge_hold` — **P1**, 0.60 s loop; `hero_heavy_charged` — **P1**, 0.57 s, one-shot. Early release: existing `hero_heavy_rising` — **P0** |
| **5 — Crosswind Pair and Drop Anchor** (GDD: air attacks) | In air: **Left mouse / X (Square)** for two aerial lights. **Right mouse / Y (Triangle)** press for plunge, with no charge. Requires **Level ≥ 5 and `DoubleJumpUnlocked`** | Each aerial light **0.08 / 0.08 / 0.20**. Plunge **0.20 / until landing / 0.30** | Each aerial light **8 / 6**. Plunge **22 / 25** | Aerial lights **2.2 m**, 100° front arc (**PROPOSED**). Plunge descends at **24 m/s**; landing shockwave **2.5 m** radius. Descent contact uses the 2.2 m frontal range (**PROPOSED**) | None. Maximum **2 aerial lights per airtime** | Reach Iris or drones on perches and airborne targets. Each aerial light holds height for its 0.16 s startup and active time, then vertical velocity is 0 and gravity resumes. Plunge lets the player drop quickly onto a safe floor; it adds no jump, air-dash charge or new route. Also unlocks the cosmetic combo counter (GDD §4.8) | `hero_air_light_1`, `hero_air_light_2` — **P1**, 0.36 s each; `hero_air_plunge` — **P1**, 0.20 s; `hero_air_plunge_land` — **P1**, 0.30 s |
| **6 — Backcurrent** (GDD: parry → riposte) | First parry with **Q**, side mouse button or **LB / L1**. After a **perfect** parry, press **Left mouse / X (Square)** within **0.60 s**, including exactly 0.60 s | **0.08 / 0.08 / 0.24** (0.40 s total; active and recovery **PROPOSED** to fit the 0.40 s clip) | **18 / 22**, additional to the parry's own posture damage | **2.2 m**, 100° front arc, no required forward step; face the parried attacker if alive (**PROPOSED**) | None. One riposte per perfect parry | Rewards perfect parries against white attacks and gives a fast counter. No traversal change. Ground-only (**PROPOSED**); in the air, normal aerial Light behavior applies | `hero_riposte` — **P1**, 0.40 s, one-shot. Parry itself: existing `hero_parry` and `hero_parry_perfect` — **P0** |

Hit-stop: Light 4, aerial lights and riposte 0.04 s; charged heavy and plunge 0.07 s. Charged heavy uses the heavy screen shake, 0.08 m / 120 ms. Forward steps stop at walls, ledges and 1.0 m before an enemy.

### Input priority

1. Death, stagger, deathblow and cutscenes keep their existing priority.
2. A grounded fresh Light press during an open perfect-parry window starts Backcurrent and consumes the window.
3. A ground Light during a dash remains the level 2 dash strike.
4. Airborne Light and Heavy start Crosswind Pair or Drop Anchor if level 5 and double jump are both available. If either requirement is missing, airborne attack presses do nothing (**PROPOSED**; buffer for 0.20 s only so a press just before landing can become a ground attack).
5. Do not start new aerial attacks during wall running, mantling or an active cliff dive; complete the cliff dive or self-catch first. After a wall jump or self-catch, aerial attacks are allowed. Entering a wall run, dying or starting a dive cancels an attack as needed (**PROPOSED**).
6. GDD §4.8 synergies stay unchanged. Reversed Tide remains ground-only except within 0.50 s after a wall jump. Equipped stolen abilities may cancel Light 2 or Light 3 recovery; Light 4 is not added to that synergy.

## 3. XP thresholds and route positions

Main-path values exclude optional caches. Time estimates are the GDD §10.5 illustrative estimates and do not trigger anything.

| Level | Cumulative XP | XP since previous level | Max HP / posture | Main-path position, MVP | Main-path position, Target | Illustrative time | Effect of optional caches |
|---|---:|---:|---|---|---|---|---|
| **3** | **135** | 75 (from 60) | 120 / 110 | **Sector 1 S3** (Interchange deck, Z 476–498), on its **10 XP clear bonus**. Start S3 at 100; all robot drops reach 128; clearing reaches **138** | Same | 11.4 min in both builds | Sector 1 **O1 (30)** is before S1. After Sector 1 S2, a player with O1 has **130**, so the **first robot of Sector 1 S3** gives 138 or 140. Sector 1 **O2 (35)** comes after S3, so on the main path level 3 is already unlocked |
| **4** | **210** | 75 | 130 / 115 | **Boss slot 1 gear-tear at 1.30 s**, when its 80 XP is credited: 138 → **218**. Default Lian; otherwise Kaede or Mireille. Double jump is granted in the same beat | Same | 17.5 min in both builds | Even with both S1 caches the player has at most **203** before the boss, so level 4 always arrives with the slot 1 reward |
| **5** | **290** | 80 | 140 / 120 | **Sector 2 S2**, Casting deck, on the **second robot destroyed**. S2 starts at 277; first kill gives 285 or 287; two kills give **293 or 295**. Available for the rest of S2 and the Iris fight | Same S2, but **on the 10 XP clear bonus**: S2 starts at 258, the Bulwark and two Strikers give 31 → 289, clearing gives **299** | MVP 21.0 min; Target 21.6 min | Sector 1 caches can unlock it earlier. With both S1 caches, the player leaves boss 1 with 283 and reaches level 5 on the **first robot of Sector 2 S1** |
| **6** | **440** | 150 | 150 / 125 | **Boss slot 2 gear-tear at 1.30 s**, when its 100 XP is credited: 345 → **445**. Default Iris; otherwise Rhea or Noa. Acrobatics are granted separately in the same beat | Same | MVP 25.5 min; Target 29.0 min | Collecting **all three** earlier caches (65 + 30) gives exactly **440** before boss 2: in MVP on collecting Sector 2 O1 after S2; in Target on clearing Sector 2 S3. With any one of those caches missing, the maximum is 410, so level 6 still arrives at boss 2 |

Earlier level 5 unlocks, depending on Sector 1 caches (S1 O2 is in the tunnel before boss 1):

| Sector 1 optional caches | XP after boss 1 | MVP level 5 | Target level 5 |
|---|---:|---|---|
| None | 218 | Sector 2 S2, second robot | Sector 2 S2, clear bonus |
| O1 only (30) | 248 | Sector 2 S1, fifth and final robot → 292 | Sector 2 S2, first robot → 296 or 303 |
| O2 only (35) | 253 | Sector 2 S1, fifth and final robot → 297 | Sector 2 S1, clear bonus → 293 |
| Both (65) | 283 | Sector 2 S1, first robot | Sector 2 S1, first robot |

Sector 2 **O1 (30)** is after Sector 2 S2, so it never advances level 5. Sector 3 caches come after level 6's normal unlock. No optional cache is required. The same slot-based rewards apply to every substitute boss.

## 4. Unity: current state

Paths below are relative to the Unity repository root.

| File | Current behavior at `1eaa523` | Required change |
|---|---|---|
| `Assets/_Game/Scripts/Flow/RunState.cs` | Lines 298–331: `CreditScrap()` and `CollectCache()` credit once and call `AddXp()`. `LevelXp` is 0, 60, 135, 210, 290, 440, 550, 720, 780, 840, with an offset index. A while loop grants every crossed level. `BeginRun()` and `ClearRun()` reset level and traversal | Keep this XP path. There are two counters, `Scrap` and `Xp`; treat `Scrap` and `Xp` as the existing implementation of GDD `totalXp`, and do not credit an additional counter from the intake animation. Add a level-up event to `AddXp()`, raised once per level |
| `Assets/_Game/Scripts/Player/KatanaCombatController.cs` | Lines 260–299: `BufferInputs()` queues a heavy while `HeavyHeld` and idle; `StartAttack()` supports light or heavy. Lines 384–460: combos stop at `_comboIndex < 2` (Light 3), and timings fall through to Light 3. Only levels 7 and 8 are checked, for quick draw | Add a move enum and all four unlocks. None of the level 3–6 moves is implemented |
| `Assets/_Game/Scripts/Input/GameInputReader.cs` | Lines 131–145 bind Light, Heavy, Parry and Quick Draw. It exposes `LightPressed`, `HeavyPressed`, `HeavyHeld`. No ability bindings for F, R or C exist here yet | Add a latched `HeavyReleased` event. Still add only the reserved F / RT, R / LT and C / D-pad Down bindings for stolen abilities when those abilities are wired |
| `Assets/_Game/Scripts/Data/CombatTuning.cs` | Stores Light 1–3, normal heavy, `lightRange = 2.2`, `heavyRange = 2.5`, `attackRadius = 0.7` | Extend this existing class; do not replace it with the different example class in `player-controller-tuning.md` §10.1 |
| `Assets/_Game/Scripts/Flow/GearTearSequence.cs` | `Acquire()`, lines 118–154, grants traversal and signature abilities, then credits boss scrap, then raises gear and reward events | Preserve this order. Boss 1 therefore grants double jump before the level 4 notification |
| `Assets/_Game/Scripts/Combat/ParryResolver.cs`, `Assets/_Game/Scripts/Player/PlayerVitals.cs` | `ParryResolver.OnParryResolved(ContactResult, attacker, defender, attackId)` fires from `PlayerVitals.ReceiveAttack()`. Vitals already scale max HP and posture with level | Subscribe to this event for the riposte. Do not add another HP or posture increase |
| `Assets/_Game/Scripts/Flow/UpgradeApplier.cs`, `Assets/_Game/Scripts/Flow/PrinterStation.cs` | Printer uses free refinement charges. Legacy independent upgrades remain: Tempered Edge, Posture Breaker, Reinforced Plating and Twin Thrusters; `UpgradeApplier` applies them only through the printer | Never require the printer for levels 3–6. Keep legacy upgrades out of the level-up path |
| `Assets/_Game/Scripts/Player/ProtagonistVisual.cs` | Loads `Assets/_Game/Resources/Protagonist.controller`, which has only Idle, and sets root motion off | Extend both that controller and `Assets/_Game/Characters/Protagonist/Protagonist.controller` |
| `Assets/_Game/Scripts/UI/CombatHud.cs` | Line 44 shows level, XP and scrap | Add the unlock notice and control prompt |

## 5. Unity implementation

### Shared

- Add derived read-only properties to `RunState`:
  - `Light4Unlocked => Level >= 3`
  - `ChargedHeavyUnlocked => Level >= 4`
  - `AirAttacksUnlocked => Level >= 5 && DoubleJumpUnlocked`
  - `RiposteUnlocked => Level >= 6`
  - Derive these from the saved level so death, retry, scene changes and continued runs keep them. If `RunState.Instance` is missing or not in a run, use locked starter behavior.
- The existing `ScrapIntake.Play()` in `Assets/_Game/Scripts/Greybox/ScrapIntake.cs` is presentation only. Keep crediting through `RunState`, once per reward.
- Add `public static event Action<int> OnLevelUp` to `RunState`. In `AddXp()`, loop over every crossed level and raise it once per level after updating state. `CombatHud` shows, for example, **"Level 3 — Closing Current. Light ×4."** During a gear-tear, queue the HUD notice until control returns. Use the GDD §4.8 cyan burst; skip slow motion during combat or cinematics. If a move unlocks mid-attack, finish the current attack with its original values; the next input uses the new unlock.
- In `KatanaCombatController`, add `enum HeroMove { Light1, Light2, Light3, Light4, Heavy, ChargedHeavy, AirLight1, AirLight2, Plunge, Riposte }`. Store the current move explicitly and switch on it in `StartAttack()`, `TickAttack()`, `GetCurrentTimings()` and `TryHit()`. Keep existing combat clock timing from `Assets/_Game/Scripts/Combat/CombatClock.cs` (60 Hz scaled steps). Store durations in seconds and carry leftover time across phase boundaries.
- Extend `StepForward()` so every forward step also stops at ledges and 1.0 m before an enemy. Currently it only checks a forward raycast.
- Current `TryHit()` stops after one target. Keep Light 4, charged heavy, aerial lights and riposte to one target per swing for this build (**PROPOSED**). Make the plunge landing shockwave hit every valid target in its radius once, deduplicating colliders by `ICombatTarget`. Preserve existing invulnerability and forced-break checks.
- `TryHit()` currently tests only the frontal overlap sphere. Add the 2.2 m or 2.5 m distance and 100° front-arc filter for these moves, and use a separate radial query for the plunge shockwave.
- Connect dash cancellation in `Assets/_Game/Scripts/Player/ThirdPersonPlayerController.cs`, `TryStartDash()`: reject and buffer a dash during attack startup or active frames; end the attack when a dash starts during recovery or charging. The motor should perform all movement, with Animator root motion off.
- At levels 9 and 10, apply the GDD bonuses to Light 4, charged heavy, aerial lights and plunge. Do not apply them to the riposte. Apply at hit time from base values; do not repeatedly multiply the shared asset. At level 10: Light 4 **17.6/15.4**, charged heavy **38.5/44**, aerial light **8.8/6.6**, plunge **24.2/27.5**, riposte **18/22**.
- Set `IsAttacking` to include charging, and clear charge, riposte and buffers in `CancelCombat()` and `ResetForRetry()`. Clear transient combat state on death, scene change and new run without removing earned levels.
- Visual effects: use cyan or pale gold for hero trails and the plunge shockwave. Add an optional move identifier to `AttackInfo` in `Assets/_Game/Scripts/Combat/CombatTypes.cs` so shield-breaking heavy variants can be distinguished from lights.

### By level

| Level | Implementation |
|---|---|
| **3** | In `TickAttack()`, allow the next light while `_comboIndex < (light4Unlocked ? 3 : 2)`, starting 0.05 s into recovery. Add `light4*` fields to `CombatTuning`. Press Light during Light 3 within the 0.20 s buffer. If Light 3 has already returned to idle, allow Light 4 for **0.30 s** after it ends (**PROPOSED** from the tuning spec's combo reset); currently `CancelAttack()` resets `_comboIndex`, so store a separate combo-expiry timer. Cancelling into dash or parry clears that continuation. Light 4 steps **0.4 m**, not the current 0.5 m given to `comboIndex >= 2`. Cancel into dash or parry from 0.20 s. Below level 3, Light 3 remains the ender |
| **4** | Below level 4, keep the immediate normal heavy on press. From level 4, a grounded press enters a new **Charging** state. Add `HeavyReleased` to `GameInputReader`; latch press and release in order in `Update()`, including a tap whose press and release happen in the same render frame, and consume them only on the first combat step. Remove the level ≥4 path that queues a heavy whenever `_input.HeavyHeld && _phase == AttackPhase.Idle`, or holding will repeat attacks. Release at **<0.60 s** starts normal heavy; release at **≥0.60 s** starts charged heavy. Holding beyond 0.60 s keeps the charged pose and does not auto-fire. Dash, parry, incoming damage or death cancels the charge without an attack; require the button to be released before charging again (**PROPOSED**). Pause freezes the charge timer; opening the printer or pausing clears the charge and requires release. Use scaled time. If charged heavy releases at 0.00 s startup, activate its hitbox on that same step. Cancel into dash or parry after the 0.12 s active period. If the player reaches level 4 during an attack, change only subsequent presses. The separate Left mouse hold of 0.25 s may queue only a **normal** heavy, never a charged one. From level 5, an airborne Heavy press immediately starts the plunge |
| **5** | Check `RunState.AirAttacksUnlocked` when the attack starts, using `ThirdPersonPlayerController.IsGrounded`. Add a motor flag so aerial-light startup and active frames set gravity to 0 for 0.16 s; at the end set vertical velocity to 0. Count both aerial lights per airtime and reset only on landing or completed mantle (**PROPOSED** reset detail); double jump, wall run and air dash do not reset the count. A third aerial Light does nothing. Second aerial light can start 0.05 s into the first one's recovery. Plunge: hover for 0.20 s, then drive straight down at 24 m/s with horizontal speed 0 (**PROPOSED** horizontal rule). Apply damage once per target across descent and landing, so the same plunge cannot hit a target twice (**PROPOSED**). Sweep downward with a collision cast to avoid tunneling. On landing, apply the 2.5 m radius shockwave and hold plunge recovery for 0.30 s; dash or parry can cancel from the start of that recovery. Landing during an aerial light ends it (**PROPOSED**). A void still uses normal void respawn and applies no shockwave. Plunge does not replace the Left Ctrl / L3 cliff dive and does not prevent marked-floor fall damage. Require double jump again in `RunState` checks; do not call `UnlockDoubleJump()` here. Enable the cosmetic combo counter in `CombatHud` and its prompt, "Air attacks unlocked." |
| **6** | Subscribe `KatanaCombatController` to `ParryResolver.OnParryResolved` in OnEnable and unsubscribe in OnDisable. Open the window only if `Level >= 6`, `result == ContactResult.Perfect`, and `defender` is this player. Store the attacker and a timestamp from the scaled gameplay clock. Normal parry, guard, dodge and red hits do not open it. A later perfect parry refreshes one window; it does not stack. The 0.60 s counter starts at the perfect-parry event and pauses during hit-stop because hit-stop sets time scale to 0. A fresh Light press within that time, including a press retained during hit-stop, starts the riposte. If the parry broke the enemy, leave E / RB available for deathblow. When the riposte starts, clear parry and guard flags and set `_vitals.IsGuarding = false`; suppress restoring guard from a still-held Parry button until the riposte ends (**PROPOSED**), otherwise `UpdateParry()` can cancel the counter. Do not add extra posture from the parry event itself. After 0.60 s, Light starts normal Light 1. Clear the window on consuming it, taking damage, dashing, deathblow, retry or death. Parry windows stay at 0.10 s perfect and 0.20 s normal, including spam penalties |

## 6. Stub fallbacks

A missing clip must never lock an earned move. Enable the gameplay at the normal XP threshold. The integrated Unity animation is only `hero_idle_unarmed` (**P4**). The P0 attack clips below exist in the mockup but are not yet integrated. For every row, if the reuse clip is also unavailable, rotate only the visual model or katana procedurally over `hero_idle_unarmed` or the capsule, and draw a cyan trail during active frames. Do not rotate or resize the CharacterController.

| Level | Preferred stub | If no starter attack clip is integrated |
|---|---|---|
| **3** | Play `hero_light_3` (**P0**, mockup `Attack_Light3`) at normal speed; its 0.10 / 0.10 / 0.35 timing is identical. Use a wider cyan trail to distinguish the fourth hit | Swing the visual katana horizontally from right to left, with a different downward angle for the fourth hit |
| **4** | Take the opening pose of `hero_heavy_rising` (**P0**, mockup `Attack_Heavy`) and freeze it while charging; show a cyan glow on the blade at 0.60 s. On a charged release, play the heavy from the start of its active segment (source 0.35 s), so it does not add another 0.35 s wind-up. Early release plays the full normal heavy | Lower the visual torso and katana while charging, then tilt the katana upward for the cut |
| **5** | Aerial lights: `hero_light_1` and `hero_light_2` (**P0**, mockup `Attack_Light1`, `Attack_Light2`), retimed by segment to 0.08 / 0.08 / 0.20. Plunge: hold `hero_heavy_rising` or `hero_fall` (**P0**) with a cyan downward trail; on landing use `hero_land` (**P0**) and a cyan 2.5 m ring | Lean the visual model forward 20°, sweep the katana sideways, and tilt it downward for the plunge. Reset the visual rotation on landing |
| **6** | Play `hero_light_1` (**P0**, mockup `Attack_Light1`), retimed by segment to 0.08 / 0.08 / 0.24. Show a small cyan HUD icon during the 0.60 s window | Use a short forward thrust of the katana. Keep the HUD icon so the window remains readable |

Never mirror any hero clip: the katana stays on his left hip, his right hand draws it, and his left hand is the astral hand. Author the second aerial light separately.

Drive hitboxes from gameplay timers in both stub and final versions. Switch a finished clip in by replacing the Animator Override Controller entry; keep the same state names. `schedule-check.md` keeps the full 21 person-day scope and says stubs do not reduce that scope. These fallbacks are temporary production aids, not cuts. Keep delivering `hero_light_4` in P0 and the other seven clips in P1, because all are needed before or during Sector 2.

## 7. Conflicts and clip-list changes

**Conflict between clip-list unlocks and the GDD: none.** The clip list uses the same levels: Light 4 at level 3, charged heavy at level 4, aerial attacks at level 5 and riposte at level 6.

**Clip-list renames: none required.** The new display names are HUD labels only. Keep all eight clip ids unchanged so the modeler can continue.

Related discrepancies and clarifications:

| # | Issue | Resolution |
|---|---|---|
| 1 | The user request lists F/RT, R/LT, C/D-pad Down and V/D-pad Right. GDD §3 reserves those for stolen abilities and Reversed Tide, while GDD §10.5 puts levels 3–6 on Light and Heavy | Follow the GDD: contextual Light and Heavy inputs. Preserve the four listed bindings |
| 2 | GDD §3 and §4.5 say Right mouse / Y starts Heavy immediately. GDD §10.5 changes it to release-to-attack from level 4 | Use immediate press below level 4 and press/release charging from level 4. State this in the level 4 HUD notice. Current Unity also repeats a heavy when the button is held from idle; remove that repetition from level 4 onward |
| 3 | GDD does not give charged-heavy post-release timing or riposte active/recovery times. The clip list sets charged release to 0 s startup + 0.12 s active + 0.45 s recovery, and riposte to 0.08 s startup within a 0.40 s clip | Adopt those as proposed values. This adds the missing values without changing the GDD |
| 4 | Clip-list rows for `hero_air_light_1` and `hero_air_light_2` do not mention level 5 or the double-jump requirement | Add to both usage notes: **"Level 5; requires DoubleJumpUnlocked. 0.08 / 0.08 / 0.20."** No rename |
| 5 | `integration-checklist.md` §2 describes boss gear-tear events with boss XP credited before gear acquisition; current code unlocks abilities, then credits scrap, then raises gear acquisition | Preserve current code order as noted above. In normal play, traversal is available before the corresponding level notification |
| 6 | The GDD timeline shows every main-path player reaching level 6 after boss 2. XP thresholds still allow an earlier level 6 with all three optional caches | Keep XP as the only trigger. Level 6 grants only the riposte; wall run and the rest of the acrobatics still wait for boss 2 |
| 7 | `player-controller-tuning.md` still lists red warnings as 0.5 s (line 219) and older dodge i-frames in its code example (lines 454–455) | Use the locked values: white ≥0.33 s, red ≥0.80 s, dodge i-frames 0.00–0.20 s |
| 8 | Unity uses `RunState.Scrap` and `RunState.Xp`, while the GDD describes one saved `totalXp`. Legacy printer upgrades also remain | Do not create a third XP counter. Levels 3–6 read `RunState.Level` only |

## 8. Acceptance checks

- [ ] For each level, verify the move is locked at 134, 209, 289 and 439 XP and unlocks at 135, 210, 290 and 440 respectively. A single reward crossing multiple thresholds grants each level in order.
- [ ] Run both MVP and Target main routes and confirm the four unlock positions in §3. Repeat with all optional caches.
- [ ] Light 4 requires level 3 and ends after the fourth hit. Charged heavy at 0.59 s release gives 25/30; at 0.60 s and later gives 35/40. Holding never auto-repeats.
- [ ] Debug cases: level 5 without double jump, and double jump without level 5, both leave aerial attacks unavailable. Both together enable two aerial lights and plunge attacks.
- [ ] Riposte works after a perfect parry at 0.00 and 0.60 s, fails as a riposte after 0.60 s, and never triggers from normal parry, guard or a red attack. Parrying without releasing the Parry button does not cancel the riposte.
- [ ] None of these levels grants traversal. F/RT, R/LT, C/D-pad Down and V/D-pad Right retain their bindings.
- [ ] Death and retry retain unlocks; a new run clears them. The printer does not reduce XP.
- [ ] Remove each of the eight clips in turn and confirm the stub still deals the same damage at the same times.
