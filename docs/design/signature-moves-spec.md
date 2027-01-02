# Stolen signature moves — spec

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
> - **Lantern Exchange (`LanternExchange`) is retired with no replacement (v0.7.8).** §3.9, its row in the move table, its cost and refund rows, its clip and its two open questions (mark colour; storage) are history. Do not fix its bugs (findings 5 and 10–13); remove or disable the move instead. See `unity-brief-miyako-companion.md`.
> - **Slots:** a run grants at most three abilities, from Sector 1, Sector 2 and Sector 3, in acquisition order. Slots stay **1 (MVP) / 3 (Target)**; storage is only needed if a later addition brings a fourth ability. The "4 (Miyako fought, stretch)" row is history.
> - **Miyako's healing** now happens only through the rest-stop refill, where she stands as the checkpoint healer and speaks voiced lines (v0.7.8).
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

> **Status:** PROPOSED tuning for review by REX MODE (REX MODE) and the coordinator. The build itself is **DECIDED by REX MODE, 4:25 PM ET, Jan 1, 2027**: "yes" to building the stolen signature moves as real moves.
> **Written by:** Jam Game & Boss Designer (Grok Bot), Jan 1, 2027, about 4:30 PM ET.
> **Code checked:** `claude-mode` at **`96dd68d`** (Jan 1, 4:25 PM ET) and re-checked at **`58a5f9b`** (4:28 PM ET) and **`f716ecc`** (4:33 PM ET); the ability routing, grants and input bindings are identical in all three, read from read-only exports. Paths below are under `Assets/_Game/Scripts/` unless noted.
> **Docs checked:** `(local)` GDD v0.7.2 (§3, §4.4, §4.7, §4.8, §6.4, §8, §10.2, §13.1), all nine boss specs, `animation-clip-list.md`, `levelup-unlocks-lv3-6.md`, `player-controller-tuning.md`, `camera-spec.md`, `robot-arsenal-spec.md`, `home-base-spec.md`.
> **Companions:** `unity-brief-signature-moves.md` (build order) and `signature-moves-patches.md` (record of the patches applied to GDD.md v0.7.3 and resources-spec.md).
> Original designs only. Nothing is reused from `zurgace/placeholder-mmo`.

## 0. Summary

- **QA's finding is confirmed.** `Player/KatanaCombatController.cs:521-545` (`TryStartSignature`) routes only `FoundryPiston` (:524), `PocketAstrolabe` (:529), `FieldPrism` (:534) and `LanternExchange` (:539) to their own code. `FoldstepDraw`, `SecondStep`, `CommandSweep`, `CatchlineDraw` and `WheelstepRhythm` fall through to `TryStartQuickDraw()` at **:544**.
- **What the fall-through does:** those five abilities play the starter **Reversed Tide** quick draw. The only difference is that the quick draw's damage and posture are multiplied by the ability's refinement level (`FallbackSignatureScale`, :1229-1244, added in `96dd68d`). So Command Sweep, for example, is a 20 / 22 forward cut (24 / 26.4 at level 2, 28 / 30.8 at level 3) with Reversed Tide's cooldown (4 s in code; 2.0 s at every level after the coordinator's 4:36 PM call), not a 150° sweep.
- **Abilities share the quick-draw button.** Every signature is started from the quick-draw input, **V / D-pad Right** (`Input/GameInputReader.cs:148`; buffer 0.20 s at `KatanaCombatController.cs:138-139`). The ability slots **F / RT, R / LT and C / D-pad Down** (GDD §3, §10.2) are **not bound** in `GameInputReader.cs`. Pressing V with a signature equipped never plays Reversed Tide.
- **Sector 3 granting is fixed in code.** `Flow/GearTearSequence.cs:148-153` grants and announces `FieldPrism` (G7) or `PocketAstrolabe`. GDD §10.2 still describes the old `4774a77` state; GDD §13.1 already marks it FIXED (`b5ecd6c`).
- **Names match the GDD.** The code IDs are `CommandSweep`, `FoldstepDraw`, `SecondStep`, `WheelstepRhythm`, `FoundryPiston`, `CatchlineDraw`, `PocketAstrolabe`, `FieldPrism` and `LanternExchange`. "Field Prism" (Vela) and "Pocket Astrolabe" (Astra) are spelled as in GDD §8 and §10.2.
- **The three implemented Sector 2/3 moves are partial.** Foundry Piston works but tags its hit `TelegraphKind.RedUnparryable` (:741). Pocket Astrolabe fires instantly with no startup, animation or visible lance (:650-682). Field Prism applies six instant hits to the nearest target (:684-722) instead of deploying a turret.
- **Lantern Exchange is implemented** (:547-617) but has bugs (§3.9), and it silently replaces the equipped Sector 3 ability (`GearTearSequence.cs:159`).
- **One slot only.** `RunState.SignatureAbility` holds one equipped ability (`Flow/RunState.cs:432`). Owned abilities are kept in `_ownedAbilities` (:33, :434-441) and can be re-equipped at the printer (`TryEquipAbility` :469-474, `PrinterStation.cs:301-302`).

## 1. Code findings at `96dd68d`, `58a5f9b` and `f716ecc`

| # | Finding | Where | Impact |
|---|---|---|---|
| 1 | Five abilities fall through to the quick draw | `Player/KatanaCombatController.cs:544`; cases listed in `FallbackSignatureScale` :1235-1239 | Command Sweep, Wheelstep Rhythm, Foldstep Draw, Second Step and Catchline Draw do not exist as moves |
| 2 | Signatures use the quick-draw input | `KatanaCombatController.cs:138-139`, `:202`; `Input/GameInputReader.cs:148` | V / D-pad Right is overloaded; F, R and C are unbound |
| 3 | One equipped ability; a new grant replaces it | `Flow/RunState.cs:432-441`; `GearTearSequence.cs:136-159` | MVP behaviour matches GDD §10.2 (auto-equip newest). Target needs three slots |
| 4 | Sector 3 grants Pocket Astrolabe or Field Prism | `Flow/GearTearSequence.cs:148-153` | Fixed. Keep |
| 5 | Sector 4 grants Lantern Exchange and equips it | `Flow/GearTearSequence.cs:155-159` | Replaces the Sector 3 ability in the single slot. GDD §10.2 says the extra ability goes to storage for a printer choice |
| 6 | Foundry Piston, Pocket Astrolabe and Field Prism share one cooldown field `_pistonCooldown` | :63, :174-175, :626, :655, :689 | Harmless with one slot; wrong once several abilities can be equipped. Needs per-ability cooldowns |
| 7 | Foundry Piston hit is tagged `TelegraphKind.RedUnparryable` | :741 | Player hits should use `TelegraphKind.None`. `StolenAbility = true` is set, so the Heptarch scaling still applies |
| 8 | Pocket Astrolabe: no startup, no active window, no projectile; hits resolve on the press frame | :650-682 | Instant 26 / 24 lance; no readable cast |
| 9 | Field Prism: six hits of 4 / 3 applied in one frame to the nearest `DeathblowTargets` entry within 10 m; no turret, no line-of-sight check, no lifetime | :684-722 | 24 / 18 burst instead of a 6 s turret |
| 10 | Lantern Exchange heal cap `_lanternHealed` resets only in `ResetForRetry()` (:1283), which runs on death retry (`ThirdPersonPlayerController.cs:619`) | :67, :591-598, :1283 | The 45 HP cap is per life, not per boss encounter. GDD §13.1 says it is never reset; that is now partly out of date |
| 11 | Lantern Exchange counts the nominal heal, not the HP actually restored | :595-597 | Healing at full HP still uses up the cap |
| 12 | Lantern mark picks the nearest `DeathblowTargets` entry, with no visibility check | :600-612 | Can mark an enemy behind a wall |
| 13 | Lantern Exchange startup runs in `TickLanternExchange` (:178), which is not blocked while the piston or quick draw is active | :178, :186-193 | Minor overlap; fold into the shared ability state |
| 14 | Refinement levels work: level 2 ×1.2, level 3 ×1.4 | `Flow/RunState.cs:459-464`; printer calls `TryRefineAbility` at `PrinterStation.cs:43`, :313 | Matches the boss specs' +20% / +40% |
| 15 | `OnAbilityUsed` does not exist; `OnAbilityAcquired(abilityId, girlId, slot)` does | `Combat/CombatEvents.cs:48`, :117 | GDD §13.1 row 11 asks for `OnAbilityUsed` |
| 16 | No mana or stamina exists in code | `rg` for mana/stamina in `Assets/_Game/Scripts` finds nothing | Resources are new work |

## 2. Shared rules for every signature move (PROPOSED unless cited)

These extend the GDD §10.2 shared ability rules. They do not change them.

1. **Katana first.** The hero always fights with his own katana. Stolen gear is the flavour: a glaive guard fitted along the blade, a tether from the astral left hand, a hand-sized disc beside it. No move gives the hero a girl's weapon stance or her spectral effects beyond what §3 lists.
2. **Inputs.** Ability 1 **F / RT**, Ability 2 **R / LT**, Ability 3 **C / D-pad Down**. **V / D-pad Right** is always **Reversed Tide**, whether or not a signature is owned. Ability presses use the existing **0.20 s** buffer (`KatanaCombatController.cs:138-139`), the same as the quick draw.
3. **Start conditions.** From idle, or by cancelling Light 2 or Light 3 recovery (GDD §4.8 synergy 2). Not during deathblows, cutscenes, stagger, printer UI or gear-tear. Parry, deathblow and the giant-punch spectacle parry keep priority; the spectacle parry cancels an ability startup without refunding cooldown (GDD §10.2).
4. **One ability action at a time, at least 0.75 s between ability starts** (GDD §10.2). Vela's turret does not count as an active action.
5. **Cooldowns are per ability** and persist when slots are swapped. Reset on death retry. Do not reset between Heptarch phases (GDD §10.2).
6. **Targeting.** Locked enemy first, otherwise the nearest visible enemy in front (GDD §10.2). Moves and blinks stop at walls and never end over a void.
7. **Telegraph tags.** Every player ability hit uses `TelegraphKind.None`. Enemies do not parry hero abilities (GDD §10.2). Mireille's counter stance still counters them in her own fight.
8. **Colours.** Player move VFX never use telegraph white `#FFFFFF` or red `#E0402F`. Reserved and not used for move VFX: astral hand `#00F0FF` is allowed only as thin cyan astral traces, as GDD §10.2 allows ("source girl's palette mixed with cyan astral traces"); printer purple `#8E5BD8`, curse chartreuse `#B6FF3B` and chosen magenta `#E83BD0` are never used. Lian's crimson is darkened toward bronze so it cannot read as a red warning. Kaede's ivory is matte and never emissive.
9. **Parries stay the core.** No ability reflects projectiles, opens a parry window, widens parry timing or breaks a boss's posture guard outside the normal posture rules. Abilities are burst damage on a cooldown, not a substitute for reading white and red.
10. **Fairness floors are untouched.** No ability changes enemy warning lengths (white ≥ 0.33 s, red ≥ 0.80 s). No ability stuns or interrupts a boss during a red attack, a phase transition or the giant-punch spectacle (GDD §10.2).
11. **Boss death rule.** Abilities never kill a boss without a deathblow (GDD §10.2).
12. **Heptarch.** 60% HP and 50% posture damage, inside the 90 HP per segment cap (`Bosses/HeptarchBossController.cs:691-697`). Every ability hit sets `StolenAbility = true`.
13. **Bulwark.** Abilities not listed as breaking or bypassing its frontal shield are blocked and fire `OnPlayerAttackResolved(Blocked)` (GDD §10.2).
14. **Safe and livestream-friendly.** Robots spark, vent and shed plating. No gore, no dismemberment.
15. **Mana.** Signature and special moves cost mana (REX MODE, 4:24 PM). Costs use the bands in `resources-spec.md` §1.2 (§4). Mana is spent when the ability starts. A use refused because there is no target never starts and spends nothing. A use that is refused for lack of mana plays a short "not enough mana" HUD flash and sound and spends nothing.

## 3. The moves

Frames are at 60 fps (the combat clock steps at 1/60 s, `Combat/CombatClock.cs:12`). "f" means frames. All numbers are **PROPOSED** unless they quote GDD §10.2. Damage / posture are level-1 values; refinement multiplies both (§5).

### 3.0 Overview

| Priority | Girl | Move (ID) | Input | Startup / active / recovery | Damage / posture | Mana | Cooldown | Code today |
|---|---|---|---|---|---|---|---|---|
| 1 | Lian | Command Sweep (`CommandSweep`) | Equipped slot (F / RT in MVP) | 0.20 / 0.12 / 0.38 s (12 / 7 / 23 f) | 24 / 28 per enemy, up to 5 | 25 | 6 s | Falls through to quick draw (:544) |
| 2 | Iris | Wheelstep Rhythm (`WheelstepRhythm`) | Equipped slot | 0.15 / 0.08 / 0.12 s (9 / 5 / 7 f), second kick at 0.45 s, recovery ends 0.90 s | 14 / 12 + 16 / 18 = 30 / 30 per enemy, up to 4 | 25 | 6 s | Falls through (:544) |
| 3 | Astra | Pocket Astrolabe (`PocketAstrolabe`) | Equipped slot | 0.20 / 0.10 / 0.30 s (12 / 6 / 18 f) | 26 / 24 per enemy, up to 3 | 25 | 7 s | Implemented, instant (:650-682) |
| 4 | Kaede | Foldstep Draw (`FoldstepDraw`) | Equipped slot | 0.15 / 0.08 / 0.12 s (9 / 5 / 7 f), total 0.35 s | 28 / 30, one target | 25 | 7 s | Falls through (:544) |
| 5 | Mireille | Second Step (`SecondStep`) | Equipped slot | 0.15 / 0.10 / 0.25 s (9 / 6 / 15 f); echo 0.40 s after the first hit | 15 / 15 + 15 / 15 = 30 / 30 | 25 | 6 s | Falls through (:544) |
| 6 | Rhea | Foundry Piston (`FoundryPiston`) | Equipped slot | 0.25 / 0.10 / 0.25 s (15 / 6 / 15 f) | 30 / 40 | 35 | 8 s | Implemented (:619-648, :724-748) |
| 7 | Noa | Catchline Draw (`CatchlineDraw`) | Equipped slot | 0.15 / 0.20 / 0.25 s (9 / 12 / 15 f) | Light robot 16 / 16; boss or heavy 24 / 24 | 15 | 7 s | Falls through (:544) |
| 8 | Vela | Field Prism (`FieldPrism`) | Equipped slot | 0.25 / 0.05 / 0.20 s (15 / 3 / 12 f) deploy; turret 6 s, 1 shot/s | 4 / 3 per shot × 6 = 24 / 18 | 35 | 10 s from deploy | Implemented as instant burst (:684-722) |
| 9 | Miyako | Lantern Exchange (`LanternExchange`) | Equipped slot | 0.30 / — / 0.30 s (18 / — / 18 f) | Heal up to 15; mark 5 / 4 per tick × 3 | 35 | 12 s | Implemented (:547-617) |

### 3.1 Lian — Command Sweep (`CommandSweep`) — MVP priority 1

- **Style:** Lian's crescent-glaive sweep, a proud general's wide arc. The archetype is a Guan Yu-style polearm general, drawn as an original design: no likeness of any real or copyrighted figure, and no quotes. The hero keeps his katana; the refitted glaive guard extends a bronze energy edge along the blade for one sweep.
- **Input:** equipped ability slot.
- **Timing:** startup **0.20 s (12 f)**, active **0.12 s (7 f)**, recovery **0.38 s (23 f)**; total 0.70 s, matching clip `hero_ability_command_sweep` (0.70 s).
- **Shape:** 150° arc in front, **3.5 m** reach, up to **5** enemies. The hero turns up to 30° toward the locked target during startup.
- **Damage / posture:** **24 / 28** per enemy hit.
- **I-frames / armour:** none.
- **Cooldown:** **6 s** from the press.
- **Rules:** breaks a Bulwark's frontal shield. Pushes light robots **0.5 m** toward the front of the hero, which sets up Reversed Tide (GDD §4.8 synergy 3).
- **Refine:** level 2 ×1.2, level 3 ×1.4 on damage and posture. Level 3 also widens the arc to 180° (PROPOSED, cosmetic-plus-reach only).
- **VFX:** bronze crescent trail with thin cyan astral traces along the blade. No white or red.
- **SFX / events:** raise `OnAbilityUsed("CommandSweep", slot)` (new) at the press; each hit raises the existing `OnPlayerAttackResolved` (`CombatEvents.cs:27`) and `GameFeel.Impact(point, true)` (`Combat/GameFeel.cs:24`).
- **Animation:** `hero_ability_command_sweep`, UNIQUE, P0, needed (`animation-clip-list.md:133`). Placeholder: `hero_heavy_rising.fbx` (exists in Unity) retimed to 0.70 s with the arc trail.

### 3.2 Iris — Wheelstep Rhythm (`WheelstepRhythm`) — MVP priority 2

- **Style:** Iris's boomerang-ring capoeira. The hero spins low on one hand with the katana held in the right hand, then whips a rising heel kick; the stolen thruster fins add a sky-blue ring arc around each kick. Playful and rhythmic, two beats.
- **Input:** equipped ability slot.
- **Timing:** first kick startup **0.15 s (9 f)**, active **0.08 s (5 f)**; second kick lands **0.30 s** after the first, at **0.45 s (27 f)**, active 0.08 s; recovery ends at **0.90 s (54 f)**.
- **Shape:** **2.5 m** radius around the hero, up to **4** enemies per kick.
- **Damage / posture:** **14 / 12**, then **16 / 18**; total **30 / 30** per enemy.
- **I-frames / armour:** none.
- **Cooldown:** **6 s**.
- **Rules:** the first kick is blocked by a Bulwark's frontal shield; the second breaks it. The second kick pushes light robots back **0.70 m** (GDD §4.8 synergy 5).
- **Refine:** ×1.2 / ×1.4. Level 3 adds a third, lighter spin at 0.75 s for 6 / 6 (PROPOSED, optional).
- **VFX:** sky-blue and silver ring arcs, cyan traces on the fins.
- **Events:** `OnAbilityUsed`; `OnPlayerAttackResolved` per kick hit.
- **Animation:** `hero_ability_wheelstep_1` and `hero_ability_wheelstep_2`, REUSED-WITH-RETARGET from `iris_cartwheel_palm_spin` and `iris_cartwheel_rising_heel`, P1 (`animation-clip-list.md:163-164`). Placeholder: `hero_light_3.fbx` twice, retimed.

### 3.3 Astra — Pocket Astrolabe (`PocketAstrolabe`) — MVP priority 3 (Sector 3 girl)

- **Style:** Astra's floating astrolabe disc and lance, as a cool star-navigator. A hand-sized copy of her disc unfolds beside the astral left hand and fires one straight lance. The hero does **not** grow giant.
- **Input:** equipped ability slot.
- **Timing:** startup **0.20 s (12 f)** while the disc unfolds, active **0.10 s (6 f)**, recovery **0.30 s (18 f)**; total 0.60 s, matching clip `hero_ability_pocket_astrolabe`.
- **Shape:** straight lance **12 m** long, **0.9 m** wide, piercing up to **3** enemies.
- **Damage / posture:** **26 / 24** per enemy.
- **I-frames / armour:** none.
- **Cooldown:** **7 s**.
- **Rules:** a Bulwark's frontal shield blocks the lance and stops it. Code today resolves the hit on the press frame with a 0.45 m sphere cast (:658); add the startup and a visible lance.
- **Refine:** ×1.2 / ×1.4. Level 3 pierces up to 4 enemies (PROPOSED).
- **VFX:** midnight-blue disc rings with gold ticks, gold lance core with cyan traces. Gold `#C9A45C` is not a reserved colour.
- **Events:** `OnAbilityUsed`; `OnPlayerAttackResolved` per pierced enemy.
- **Animation:** `hero_ability_pocket_astrolabe`, REUSED-WITH-RETARGET from `conductor_lance_fire`, P4, placeholder OK (`animation-clip-list.md:321`). Placeholder: `hero_quickdraw.fbx` upper body with the disc VFX.

### 3.4 Kaede — Foldstep Draw (`FoldstepDraw`) — swap variant

- **Style:** Kaede's calm iaido: a quiet teleport step, then one precise draw cut with the hero's own katana. **No spectral blades.**
- **Input:** equipped ability slot.
- **Timing:** blink **0.15 s (9 f)**, cut active **0.08 s (5 f)**, recovery **0.12 s (7 f)**; total **0.35 s (21 f)**.
- **Shape:** blink up to **5 m** to a safe point behind the targeted enemy, turn to face it, one cut on that target.
- **Damage / posture:** **28 / 30**.
- **I-frames:** **0.15 s** during the blink only; not a replacement for dodging red attacks.
- **Cooldown:** **7 s**.
- **Rules:** requires a target; with no target in range it does not fire and spends no cooldown or mana. If there is no safe point behind the target, the hero stays put and cuts only if the target is within 2 m; otherwise cancel with no cooldown or mana. Reaches behind a Bulwark's shield. After the cut the hero can start a normal heavy from behind the target (GDD §4.8 synergy 4).
- **Refine:** ×1.2 / ×1.4.
- **VFX:** indigo fold shimmer at the departure and arrival points, cyan trace line; matte, no ivory glow.
- **Events:** `OnAbilityUsed`; `OnPlayerAttackResolved` on the cut.
- **Animation:** `hero_ability_foldstep`, REUSED-WITH-RETARGET from `hero_quickdraw` (cut portion), P3 (`animation-clip-list.md:263`). `hero_quickdraw.fbx` exists in Unity.

### 3.5 Mireille — Second Step (`SecondStep`) — swap variant

- **Style:** Mireille's ballet fencing. A poised lunge thrust, then a spectral echo of the same thrust follows on her fixed 0.40 s beat. The echo is the only spectral blade in the set.
- **Input:** equipped ability slot.
- **Timing:** startup **0.15 s (9 f)**, active **0.10 s (6 f)**, recovery **0.25 s (15 f)**; echo **0.40 s** after the first hit.
- **Shape:** one target, thrust up to **3 m**; echo if the target is within **4 m**.
- **Damage / posture:** **15 / 15** plus echo **15 / 15**; total **30 / 30**.
- **I-frames / armour:** none.
- **Cooldown:** **6 s**.
- **Rules:** a Bulwark's shield blocks the first hit's posture by half; the echo follows the first hit. If the target dies, leaves range or the loadout changes before the echo, the echo fades. Clear the echo on death. Does not copy her counter stance.
- **Refine:** ×1.2 / ×1.4; no cooldown reduction (`boss-slot1-mireille.md`).
- **VFX:** plum-and-rose afterimage of the katana with cyan traces; rose kept desaturated so it reads neither as red nor as chosen magenta.
- **Events:** `OnAbilityUsed`; `OnPlayerAttackResolved` for the thrust and the echo.
- **Animation:** `hero_ability_second_step`, REUSED-WITH-RETARGET from `hero_dash_strike`, P3 (`animation-clip-list.md:283`).

### 3.6 Rhea — Foundry Piston (`FoundryPiston`) — swap variant

- **Style:** Rhea's big, off-tempo armoured hits. The hero plants his feet, draws the astral left hand back a beat longer than expected, and drives a straight piston punch. Heavy and deliberate.
- **Input:** equipped ability slot.
- **Timing:** startup **0.25 s (15 f)**, active **0.10 s (6 f)**, recovery **0.25 s (15 f)**; total 0.60 s. Code: strike at 0.25 s, end at 0.60 s (:634-646).
- **Shape:** **2 m** straight punch, box 1.4 × 2.0 × 2.0 m in front (:728).
- **Damage / posture:** **30 / 40**.
- **Armour:** **super armour for 0.60 s** from the start (:630): full HP damage and 50% posture damage, no flinch. Red attacks still damage him. No i-frames.
- **Cooldown:** **8 s**.
- **Rules:** breaks a Bulwark's shield. Change the hit tag from `RedUnparryable` to `None` (:741).
- **Refine:** ×1.2 / ×1.4.
- **VFX:** furnace-orange piston flare on the astral fist with cyan traces; charcoal smoke puff.
- **Events:** `OnAbilityUsed`; `OnPlayerAttackResolved`; `GameFeel.Impact(point, true)`.
- **Animation:** `hero_ability_foundry_piston`, REUSED-WITH-RETARGET from `rhea_piston_jab`, P3 (`animation-clip-list.md:275`).

### 3.7 Noa — Catchline Draw (`CatchlineDraw`) — swap variant

- **Style:** Noa's lasso and revolver gun-kata. The astral left hand whips out a tether like a lasso, and the hero finishes with a quick katana draw as the target arrives, like a gunslinger's draw.
- **Input:** equipped ability slot.
- **Timing (PROPOSED, `boss-slot2-noa.md`):** startup **0.15 s (9 f)**, tether contact at 0.15 s, pull **0.20 s (12 f)**, recovery **0.25 s (15 f)**; total 0.60 s, matching clip `hero_ability_catchline`.
- **Shape:** tether up to **10 m**; a light robot is pulled to **1.5 m** in front of the hero. A boss, heavy robot or Bulwark stays put and takes a stronger pulse.
- **Damage / posture:** light robot **16 / 16**; boss or heavy **24 / 24**.
- **I-frames / armour:** none.
- **Cooldown:** **7 s**.
- **Rules:** the pulse bypasses a Bulwark's shield. No valid target: do not fire, no cooldown or mana. Never pull through walls or over a void.
- **Refine:** ×1.2 / ×1.4.
- **VFX:** forest-green tether line with cyan traces.
- **Events:** `OnAbilityUsed`; `OnPlayerAttackResolved`.
- **Animation:** `hero_ability_catchline`, REUSED-WITH-RETARGET from `hero_scrap_intake`, P3 (`animation-clip-list.md:293`).

### 3.8 Vela — Field Prism (`FieldPrism`) — swap variant

- **Style:** Vela's turret and gravity gadgets. The hero tosses a small prism puck from the astral left hand; it unfolds into a turret that fires prism bolts. No gravity pull is given to the hero.
- **Input:** equipped ability slot.
- **Timing:** deploy startup **0.25 s (15 f)**, release **0.05 s (3 f)**, recovery **0.20 s (12 f)**; total 0.50 s, matching clip `hero_ability_field_prism`.
- **Shape:** one turret at the hero's position for **6 s**; fires at the nearest visible enemy within **10 m** once per second (6 shots). Maximum one turret; **20 HP**.
- **Damage / posture:** **4 / 3** per shot; total **24 / 18**.
- **I-frames / armour:** none.
- **Cooldown:** **10 s** from deployment.
- **Rules:** the turret does not block other abilities and does not draw mandatory boss attacks. Shots are blocked by a Bulwark's frontal shield. Destroyed at each Heptarch phase transition. Code today deals all six shots instantly (:708-720); replace with the turret.
- **Refine:** ×1.2 / ×1.4 on shot damage.
- **VFX:** indigo turret body, lime bolts, cyan traces.
- **Events:** `OnAbilityUsed` on deploy; `OnPlayerAttackResolved` per shot.
- **Animation:** `hero_ability_field_prism`, REUSED-WITH-RETARGET from `vela_puck_toss`, P3, placeholder OK (`animation-clip-list.md:279`).

### 3.9 Miyako — Lantern Exchange (`LanternExchange`) — stretch

- **Status:** implemented in code (:547-617) and granted by Sector 4 (`GearTearSequence.cs:155-159`). `sector4-miyako-stretch-spec.md:35` still says "Not coded"; that line is out of date.
- **Style:** Miyako's staff-healer lantern housing. The hero raises the astral hand, the stolen lantern flares, and life is traded back while a curse mark settles on the nearest enemy.
- **Fits the framework?** Yes, as a support ability in an ability slot, with the same start rules, cooldown and mana cost. It differs in being the only healing ability.
- **Input:** equipped ability slot.
- **Timing:** startup **0.30 s (18 f)**; a hit during startup cancels the use with no cooldown (:561-564). Recovery **0.30 s (18 f)** (PROPOSED).
- **Effect:** heal up to **15 HP**; mark the nearest visible enemy within **8 m**; the mark deals **5 / 4** once per second for 3 s (total 15 / 12).
- **Healing cap:** **45 HP per boss encounter**. Fix: reset `_lanternHealed` at the start of each boss encounter, and count only HP actually restored.
- **Cooldown:** **12 s**.
- **Refine:** ×1.2 / ×1.4 on heal and curse.
- **VFX:** soft jade heal glow; the mark uses Miyako's pale jade, **not** curse chartreuse `#B6FF3B`, which is reserved for the curse she puts on the player (open question for Elf).
- **Animation:** `hero_ability_lantern_exchange`, REUSED-WITH-RETARGET from `hero_scrap_intake`, P4, placeholder OK (`animation-clip-list.md:351`).

## 4. Mana costs

Read from `(local)` (written 4:33 PM ET). That spec sets mana at **100** at level 1, +5 per level, up to **145** at level 10, and defines three signature cost bands: **light 15**, **medium 25**, **heavy 35** (resources-spec §1.2). It leaves the per-move band assignment to this spec.

| Move | Band | Mana cost | Why |
|---|---|---:|---|
| Command Sweep | Medium | **25** | Standard area attack, 6 s cooldown |
| Wheelstep Rhythm | Medium | **25** | Standard two-beat area attack, 6 s cooldown |
| Pocket Astrolabe | Medium | **25** | Standard ranged lance, 7 s cooldown |
| Foldstep Draw | Medium | **25** | Single target; the blink is repositioning, not extra damage |
| Second Step | Medium | **25** | Standard single-target attack with an echo |
| Foundry Piston | Heavy | **35** | Highest posture (40) plus 0.60 s super armour, 8 s cooldown |
| Catchline Draw | Light | **15** | Control and pull; lowest damage on light robots (16 / 16) |
| Field Prism | Heavy | **35** | Lasting 6 s turret, 10 s cooldown |
| Lantern Exchange | Heavy | **35** | Heal plus a 3 s mark, 12 s cooldown |

Uses from a full level-1 bar (100): 4 medium, 2 heavy plus 1 medium, or 6 light. Perfect parries (+6) and deathblows (+15) refill mana (resources-spec §1.3), so parrying well keeps abilities available. That supports the parry loop instead of replacing it.

**Rules taken from resources-spec §1.2:**
- Not enough mana: the move does not start, no cooldown starts, the mana bar flashes and a dry click plays.
- Mana is spent when the move starts. If the move is cancelled before its active frames by a hit, stagger or the giant-punch spectacle, refund **half**.
- Lantern Exchange, if hit during its startup, cancels without cooldown and refunds **all** mana.
- Refinements do not change mana cost.
- A no-target refusal (Foldstep Draw, Catchline Draw) happens before the start, so nothing is spent.

**Differences and notes against resources-spec:**
1. **No numeric disagreement.** Every cost above is one of its three band values.
2. **Reversed Tide costs 15 mana** in resources-spec §1.2, on top of its cooldown. This spec does not change that, but it matters here: once signatures move to F / R / C, V becomes Reversed Tide again, so players will use both. The coordinator decided at 4:36 PM (DECIDED (coordinator), open to change if REX MODE objects) that Reversed Tide's cooldown drops to 2.0 s, so mana is the main gate, and removed the level-7 reduction.
3. resources-spec says the per-move costs "live in signature-moves-spec.md". This table is now also in resources-spec §1.2, and in GDD §4.4.1 and §10.2, so they stay in sync.

## 5. Refine levels (printer)

| Level | Damage and posture | Cost | Source |
|---|---|---|---|
| 1 | ×1.0, granted free at the gear-tear | — | GDD §10.2 |
| 2 | ×1.2 | One free refinement charge | `RunState.AbilityMultiplier` :459-464 |
| 3 | ×1.4 | One free refinement charge | same |

Refinements stay free (home-base-spec §1.6). No refinement reduces cooldowns or mana costs, and none changes parry windows. Level 3 extras listed per move in §3 are PROPOSED and optional.

## 6. Slot rules

| Owned abilities | MVP (one slot) | Target (three slots) |
|---|---|---|
| 1 | Slot 1 (F / RT) | Slot 1 |
| 2 | Newest auto-equips to slot 1; the other stays owned and can be switched at any printer | Slots 1 and 2 (R / LT) |
| 3 | Same | Slots 1, 2 and 3 (C / D-pad Down) |
| 4 (Miyako fought, stretch) | Same; storage holds the rest | Newest goes to storage; choose at the next printer (GDD §10.2) |

- Each new ability fills the lowest empty slot in acquisition order: Sector 1, Sector 2, Sector 3, then Sector 4.
- Switching is free at any printer, including the home-base printer.
- Cooldowns belong to the ability, not the slot.
- V / D-pad Right never holds a signature.
- Empty slots are hidden in the HUD (GDD §13.1 row 12).

## 7. Animation summary

| Clip | Tier | Type | Status in clip list | Placeholder until delivered |
|---|---|---|---|---|
| `hero_ability_command_sweep` | P0 | UNIQUE | needed | `hero_heavy_rising.fbx` |
| `hero_ability_wheelstep_1`, `_2` | P1 | REUSED-WITH-RETARGET | needed | `hero_light_3.fbx` |
| `hero_ability_pocket_astrolabe` | P4 | REUSED-WITH-RETARGET | placeholder OK | `hero_quickdraw.fbx` |
| `hero_ability_foldstep` | P3 | REUSED-WITH-RETARGET | needed | `hero_quickdraw.fbx` |
| `hero_ability_second_step` | P3 | REUSED-WITH-RETARGET | needed | `hero_dash_strike` mockup or `hero_light_2.fbx` |
| `hero_ability_foundry_piston` | P3 | REUSED-WITH-RETARGET | needed | `hero_heavy_rising.fbx` |
| `hero_ability_catchline` | P3 | REUSED-WITH-RETARGET | needed | `hero_quickdraw.fbx` |
| `hero_ability_field_prism` | P3 | REUSED-WITH-RETARGET | placeholder OK | `hero_quickdraw.fbx` |
| `hero_ability_lantern_exchange` | P4 | REUSED-WITH-RETARGET | placeholder OK | `hero_quickdraw.fbx` |

**No new clip IDs are needed.** All nine hero ability clips are already in `animation-clip-list.md` (278 total). The work is retargeting and wiring.

## 8. Open questions

1. Mana band assignment per move (light 15, medium 25, heavy 35) is PROPOSED for REX MODE.
2. Should the level 3 extras (Command Sweep 180° arc, Wheelstep third spin, Pocket Astrolabe 4 pierces) be kept, or should refinement stay a pure ×1.2 / ×1.4?
3. Lantern Exchange mark colour: pale jade, or another non-reserved colour? Elf to confirm.
4. When Miyako is fought, should Lantern Exchange go to storage (GDD §10.2) instead of replacing the equipped ability?
5. MVP scope in GDD §10.2 lists the three Duelist abilities plus Iris and Rhea. This brief builds in REX MODE's priority order: Lian, Iris, Astra, then swaps.
