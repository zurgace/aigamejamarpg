# Unity brief — stolen signature moves

> **Status:** PROPOSED build order for the Unity agent. Building the stolen signature moves as real moves is **DECIDED by REX MODE, 4:25 PM ET, Jan 1, 2027**. All tuning is PROPOSED.
> **Spec:** `docs/design/signature-moves-spec.md` (staged as `signature-moves-spec.md`).
> **Base:** `claude-mode` at `96dd68d`, re-checked at `58a5f9b` and `f716ecc` (ability code unchanged). Paths are under `Assets/_Game/`.
> **Written by:** Jam Game & Boss Designer (Grok Bot), Jan 1, 2027.
> **Coordinator Unity build order (4:36 PM ET):** resources first, then the sector structure with Sector 4 deferred, then the signature moves. Start this brief after the sector-structure brief.

## Why

`Scripts/Player/KatanaCombatController.cs:521-545` sends `FoldstepDraw`, `SecondStep`, `CommandSweep`, `CatchlineDraw` and `WheelstepRhythm` to `TryStartQuickDraw()` (:544). All signatures are fired from the quick-draw button **V / D-pad Right** (`Scripts/Input/GameInputReader.cs:148`). The ability slots **F / RT, R / LT, C / D-pad Down** are not bound.

## Build order

| Step | Title | Priority |
|---|---|---|
| 0 | Route each ability to its own move, bind the ability slots, keep V as Reversed Tide | Blocker |
| 1 | Per-ability cooldowns, shared start rules and mana hook | Blocker |
| 2 | Command Sweep (Lian) | MVP 1 |
| 3 | Wheelstep Rhythm (Iris) | MVP 2 |
| 4 | Pocket Astrolabe (Astra), with Sector 3 granting kept | MVP 3 |
| 5 | Foldstep Draw (Kaede) | Swap |
| 6 | Second Step (Mireille) | Swap |
| 7 | Foundry Piston (Rhea) cleanup | Swap |
| 8 | Catchline Draw (Noa) | Swap |
| 9 | Field Prism (Vela) turret | Swap |
| 10 | Lantern Exchange (Miyako) fixes | Stretch |
| 11 | Target slots 2 and 3, storage and printer slot UI | Target |

### Step 0 — Route each ability to its own move, bind the ability slots, keep V as Reversed Tide

**Files:**
- `Scripts/Input/GameInputReader.cs`: add `Ability1Pressed`, `Ability2Pressed`, `Ability3Pressed`. Bind Ability 1 to `<Keyboard>/f` and `<Gamepad>/rightTrigger`, Ability 2 to `<Keyboard>/r` and `<Gamepad>/leftTrigger`, Ability 3 to `<Keyboard>/c` and `<Gamepad>/dpad/down`. Leave QuickDraw on V / D-pad Right (:148).
- `Scripts/Player/KatanaCombatController.cs`: add a 0.20 s buffer per ability slot, like `_quickDrawBuffer` (:138-139). In `TickCombat` (:202), call the signature start for buffered ability slots, and call `TryStartQuickDraw()` for the V buffer.
- `Scripts/Player/KatanaCombatController.cs:521-545`: replace the string chain with a dispatch on the ability equipped in that slot. Until a move is built, an unbuilt ability does **nothing** and shows "Ability not built" in `LastCombatEvent`; it must not play Reversed Tide. Keep `FallbackSignatureScale` (:1229-1244) only for Reversed Tide itself, and return 1 there.
- `Scripts/Flow/RunState.cs`: add `EquippedAbilityAt(int slot)`. For MVP, slot 0 is `SignatureAbility`.

**Acceptance tests:**
- With Command Sweep, Wheelstep Rhythm, Foldstep Draw, Second Step or Catchline Draw equipped, pressing V plays Reversed Tide (20 / 22, 4 s cooldown), and pressing F does not play Reversed Tide.
- With no ability owned, F does nothing and V plays Reversed Tide.
- EditMode test: for each of the nine IDs, the dispatch returns that ID's own handler, never `TryStartQuickDraw`.

**Placeholder fallback:** unbuilt abilities show a 0.3 s cyan pulse on the astral hand and the HUD text, with no damage.

### Step 1 — Per-ability cooldowns, shared start rules and mana hook

**Files:** `Scripts/Player/KatanaCombatController.cs` (`_pistonCooldown` :63 is shared by Foundry Piston, Pocket Astrolabe and Field Prism), `Scripts/Flow/RunState.cs`, `Scripts/Combat/CombatEvents.cs`.

- Store one cooldown per ability ID.
- Enforce one ability action at a time and at least 0.75 s between ability starts (GDD §10.2).
- Block starts during deathblows, stagger, cutscenes, printer UI and gear-tear. Let abilities cancel Light 2 or Light 3 recovery.
- Add `CombatEvents.OnAbilityUsed(string abilityId, int slot)` and raise it when an ability starts.
- Add a mana hook: `bool TrySpendMana(float cost)` and `void RefundMana(float cost)`. Until the mana system from `resources-spec.md` exists, the hook always succeeds. Costs (PROPOSED, spec §4): Command Sweep 25, Wheelstep Rhythm 25, Pocket Astrolabe 25, Foldstep Draw 25, Second Step 25, Foundry Piston 35, Catchline Draw 15, Field Prism 35, Lantern Exchange 35. Not enough mana: no start, no cooldown, mana bar flash and dry click. Refund half if cancelled before active frames; Lantern Exchange refunds all if hit during startup (resources-spec §1.2).
- Every ability hit sets `Telegraph = TelegraphKind.None` and `StolenAbility = true`.
- Reset cooldowns on death retry (`ResetForRetry`, :1254).

**Acceptance tests:** using Pocket Astrolabe does not put Foundry Piston or Field Prism on cooldown when they are owned; an ability cannot start within 0.75 s of another; `OnAbilityUsed` fires once per start.

### Step 2 — Command Sweep (Lian)

**Files:** new `Scripts/Player/Abilities/CommandSweep.cs` (or a partial class of `KatanaCombatController`), `Scripts/UI/CombatHud.cs` for the slot icon.

- 0.20 / 0.12 / 0.38 s; 150° arc, 3.5 m, up to 5 enemies; 24 / 28 each; cooldown 6 s; breaks a Bulwark frontal shield; pushes light robots 0.5 m forward.
- Scale by `run.AbilityMultiplier("CommandSweep")`.
- VFX: bronze crescent trail with cyan traces. Never white or red.

**Acceptance tests:** F after Lian deals 24 / 28 to each of up to 5 robots in the arc; V still plays Reversed Tide; cooldown reads 6 s; level 2 deals 28.8 / 33.6.

**Placeholder fallback:** `hero_heavy_rising.fbx` retimed to 0.70 s plus a bronze arc trail.

### Step 3 — Wheelstep Rhythm (Iris)

- First kick 0.15 s startup, second kick at 0.45 s, end at 0.90 s; 2.5 m radius, up to 4 enemies; 14 / 12 then 16 / 18; cooldown 6 s.
- First kick blocked by a Bulwark frontal shield; second breaks it. Second kick pushes light robots 0.70 m.

**Acceptance tests:** two hits land 0.30 s apart; a Bulwark facing the hero takes only the second kick's full posture; V still plays Reversed Tide.

**Placeholder fallback:** `hero_light_3.fbx` played twice with sky-blue ring arcs.

### Step 4 — Pocket Astrolabe (Astra), with Sector 3 granting kept

- Keep `Scripts/Flow/GearTearSequence.cs:148-153` granting `PocketAstrolabe` or `FieldPrism`.
- Add startup 0.20 s, active 0.10 s, recovery 0.30 s; lance 12 m × 0.9 m, up to 3 enemies; 26 / 24; cooldown 7 s. A Bulwark frontal shield stops the lance.

**Acceptance tests:** after Astra's gear-tear the ability is owned and equipped; the lance does not hit before 0.20 s; it pierces at most 3 enemies.

**Placeholder fallback:** `hero_quickdraw.fbx` upper body, a gold line renderer for the lance.

### Step 5 — Foldstep Draw (Kaede)

- Blink 0.15 s with 0.15 s i-frames, cut 0.08 s, recovery 0.12 s; up to 5 m behind the target; 28 / 30; cooldown 7 s.
- No target: no start, no cooldown, no mana. No safe point behind: stay and cut only within 2 m, otherwise cancel free.

**Acceptance tests:** the hero ends behind the target; no blink ends inside a wall or over a void; with no target, cooldown and mana are unchanged.

**Placeholder fallback:** `hero_quickdraw.fbx` cut portion plus an indigo shimmer.

### Step 6 — Second Step (Mireille)

- 0.15 / 0.10 / 0.25 s; 3 m thrust, 15 / 15; echo 0.40 s after the first hit if the target is within 4 m, 15 / 15; cooldown 6 s.
- Clear the echo on death, target death, range loss or loadout change.

**Acceptance tests:** the echo lands 0.40 s after the thrust; killing the target before the echo cancels it.

**Placeholder fallback:** `hero_light_2.fbx` thrust with a plum afterimage.

### Step 7 — Foundry Piston (Rhea) cleanup

- Keep :619-648 and :724-748. Change :741 from `TelegraphKind.RedUnparryable` to `TelegraphKind.None`. Move it to its own cooldown. Move it to the ability slot input.

**Acceptance tests:** F starts Foundry Piston; V plays Reversed Tide; super armour lasts 0.60 s; 30 / 40.

### Step 8 — Catchline Draw (Noa)

- 0.15 s startup, 0.20 s pull, 0.25 s recovery; tether 10 m; light robot pulled to 1.5 m, 16 / 16; boss or heavy stays and takes 24 / 24; cooldown 7 s.

**Acceptance tests:** a light robot ends 1.5 m in front; a boss is not moved; no pull through walls.

**Placeholder fallback:** `hero_quickdraw.fbx` with a green tether line.

### Step 9 — Field Prism (Vela) turret

- Replace the instant six-hit burst (:684-722) with one turret: deploy 0.25 / 0.05 / 0.20 s, lasts 6 s, one shot per second at the nearest visible enemy within 10 m, 4 / 3 per shot, 20 HP, cooldown 10 s from deployment.

**Acceptance tests:** six shots over 6 s, not one burst; only one turret exists; the turret does not block other abilities.

**Placeholder fallback:** a small indigo cube turret with lime bolt lines.

### Step 10 — Lantern Exchange (Miyako) fixes

- Reset `_lanternHealed` at each boss encounter start, not only in `ResetForRetry` (:1283).
- Count only HP actually restored toward the 45 HP cap (:595-597).
- Mark only a visible enemy (:600-612).
- Store Lantern Exchange instead of replacing the equipped Sector 3 ability (`GearTearSequence.cs:159`), per GDD §10.2, unless the coordinator decides otherwise.

**Acceptance tests:** after healing 45 HP in one boss fight, the next boss fight allows healing again; healing at full HP does not use the cap.

### Step 11 — Target slots 2 and 3, storage and printer slot UI

- Add saved equipped slots 1–3 and storage. Fill the lowest empty slot in acquisition order. A fourth ability goes to storage.
- Printer: assign owned abilities to slots, free.
- HUD: show each equipped slot with its key prompt and cooldown sweep (GDD §13.1 row 12).

**Acceptance tests:** with three abilities, F, R and C each fire their own move; a fourth goes to storage; swapping keeps cooldowns.

## QA checks

1. Press V with every one of the nine abilities equipped: Reversed Tide plays every time.
2. Press F with each ability equipped: that ability's own move plays, with its own damage, posture and cooldown.
3. Sector 3 gear-tear grants Pocket Astrolabe or Field Prism.
4. No player ability VFX uses `#FFFFFF`, `#E0402F`, `#8E5BD8`, `#B6FF3B` or `#E83BD0`.
5. Enemy white warnings stay at least 0.33 s and red warnings at least 0.80 s; abilities do not change them.
6. No ability kills a boss without a deathblow.
7. Heptarch: ability damage is 60% HP and 50% posture, capped at 90 HP per segment.
8. Mana is spent only when an ability starts, and refunded on a no-target cancel.
9. Refinement levels 2 and 3 give ×1.2 and ×1.4.
10. Retry resets cooldowns; acquired abilities and levels are kept.
