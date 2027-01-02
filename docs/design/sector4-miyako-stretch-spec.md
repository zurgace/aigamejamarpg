> **SUPERSEDED — v0.7.7, Jan 1, 2027.** **DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss. She is the hero's bodyguard and healer, the champion of his own House (`docs/lore.md:64-68`, `:112-116`). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Sector 4 is **cut entirely**, and the cut is final; the pick is 1 of 8. This document is kept as history only; do not build from it. Current design: GDD v0.7.7 §6.5 and §8.5, and `unity-brief-miyako-companion.md` for retiring the Sector 4 and Miyako boss code.

# APPROVED — Stretch Sector 4 and Miyako (G9), Pickable Ninth Boss — Build Spec

> **APPROVED — REX MODE, relayed by coordinator, Jan 1, 2027, 1:37 PM ET.**
>
> | # | Decision |
> |---|---|
> | 1 | Miyako is **added** and **pickable**. The intro becomes **pick 1 of 9**. |
> | 2 | Picking Miyako **skips Sector 4** and **lights plinth 5** with **Kaede, Mireille, Rhea, Noa and Vela**. |
> | 3 | **Placement:** Sector 3 post-boss printer → **Sector 4 Lantern Ward** → drop shaft to the Bottom. |
> | 4 | Her heal's curse damage **can kill** the player, with no 1 HP floor. REX MODE: "she's the most malicious one." |
>
> HP and posture were not mentioned, so they stay **3 × 340** and **120 / 150 / 160**. Sector 4 stays stretch content built after Target; MVP and Target scope are unchanged until it is built. GDD §11 names the stretch Sector 4 as the preferred larger addition if playtests fall under our own 30-minute floor: "If playtests fall under 30, add the stretch Sector 4 (~8 min) rather than padding."
>
> **Considered and not chosen:** adding Miyako as a boss who is not pickable, and placing Sector 4 between Sector 2 and the Crown Spire (the earlier GDD §7.2 and §8.5 placement).
> **Engine:** Unity URP. **Sources:** GDD v0.6.7 (§2.2, §2.3, §4, §6.1–§6.6, §7.2, §7.4, §8.4, §8.5, §9, §10, §11, §12), the Sector 1–3 greybox and encounter specs, `boss-sector3-astra.md`, `boss-final-heptarch.md`, `heptarch-build-order.md`, `animation-clip-list.md`, `fifteen-minute-check.md`, `levelup-unlocks-lv3-6.md` and `cinematic-spec.md` §11. Read on `claude-mode` at **`e7719e4`**, Jan 1, 2027, 1:25 PM ET. Unity was not run.
> **Values:** the four decisions above are approved. Every other new number, placement, line and rule here is **PROPOSED** unless it cites the GDD or a decision. Where this spec and GDD v0.6.8 disagree, this spec records the newer decision; GDD v0.6.9 folds it in.
> **Content:** Miyako is clearly adult and original. Outfits stay full-coverage and livestream-safe. No real people, copyrighted characters or borrowed quotes. Nothing from `zurgace/placeholder-mmo`.
> **Jam rules:** the only gameplay-length rule quoted here is the official FAQ's. Our 30+ minute floor and 45–60 minute target are our own internal targets, not jam rules.

*Written with Grok Bot, Jan 1, 2027; approved revision the same day. Log Grok Bot in AI_DISCLOSURE.md.*

**Summary:** Sector 4 is a straight **Lantern Ward** corridor, **220 m** from entry to exit, with **3** locked robot squads and Miyako's **36 m** arena. It sits **between the Sector 3 post-boss printer and the drop shaft to the Bottom** (approved, §1.1). Miyako is the **staff healer** from GDD §6.1 and §6.5: white staff strikes, red curse bolts that stack a curse, and a heal channel that hurts a cursed player. She has **3 × 340 HP** and posture **120 / 150 / 160**, and dies only by deathblow. She grants **Lantern Exchange** and **120 XP/scrap**. Estimated added time when she is fought: **+5.4 min skilled** and **+8.3 min first-timer**. Estimated cost: **6.0 person-days** on top of the 21, plus about **0.3** for the curse-death fairness cue (§4.10).

## Build readiness

**BUILD-DONE** means the gameplay exists in code at `e7719e4`. **BUILD-READY** means the rules are settled enough to code now. **NEEDS ART** means the logic can be built but the finished look needs new or adapted art. **OPEN** means a decision remains. Fairness floor: white `#FFFFFF` warnings at least **0.33 s (20f)**; red `#E0402F` warnings at least **0.80 s (48f)**.

| Part | Status | Current build at `e7719e4` and what to do |
|---|---|---|
| Sector 4 scene and corridor | **BUILD-READY** | No Sector 4 scene exists. Build it from the Sector 2 corridor pieces and the reused K1/K2 printer rooms (§3) |
| Squads | **BUILD-READY** | Reuse `SquadTrigger`, `SquadDirector` and the existing Striker, Gunner, Lancer, Bulwark and Captain. Copy the barrier locking that `e7719e4` added to Sector 2 and the final approach |
| Miyako boss | **BUILD-READY** | No Miyako controller or data asset exists. Build `MiyakoBossController` on the shared boss framework (§8) |
| Curse stacks and heal channel | **BUILD-READY** | New status effect on the player. Rules in §4.3 |
| Gear-tear | **NEEDS ART** | The shared `GearTearSequence` can run for her. It needs the detachable armored staff housing and her full-coverage plug suit. Placeholder art exists: `concept-art/placeholders/2027-01-01/turnarounds/miyako/miyako_turnaround.png` and `plugsuits/miyako_plugsuit.png` |
| Lantern Exchange | **BUILD-READY** | Not coded. Values are in GDD §10.2 (§4.8) |
| Plinth 5 | **BUILD-DONE (partial)** | `CradleChamberBootstrap.BuildPlinths()` already lights plinth 5 when `pickedId == "G9"`, but nothing can set G9 as the pick today, and no G9 `GirlData` exists. Rechecked at `629bd34` |
| Pick 1 of 9 | **BUILD-READY** | Approved. The pick screen (`FlowScene.cs`) lists the eight girls in `BossRoster.asset` and shows "Pick 1 of 8". Add G9 `GirlData`, a ninth portrait and mark |
| Curse stack HUD | **BUILD-READY** | New. 1–3 curse pips in curse chartreuse `#B6FF3B` with a stack count, beside the player's HP bar (§4.10) |
| Lethal-curse warning | **BUILD-READY** | New. Projected-damage overlay on the HP bar, lethal pulse, and `miyako_curse_lethal_warning_01`, shown at least 1.0 s before the heal resolves (§4.10) |
| Ward lantern cleanse | **BUILD-READY** | New. Two arena ward lanterns; dodging through a lit one removes 1 stack (§4.10) |
| Curse death-screen tip | **BUILD-READY** | New. Shown only when the curse damage from a heal killed the player (§4.10) |
| Animation | **NEEDS ART** | `animation-clip-list.md` lists 7 Miyako clips and 1 hero ability clip, all P4 (§7.1) |
| Audio | **BUILD-READY** | No Miyako sounds exist. Most cues can reuse existing sounds (§7.2) |
| Music | **OPEN** | REX MODE and Elf still need to decide who owns music. Use fixed-second timers meanwhile |

## 1. Placement in the route

### 1.1 Where Sector 4 sits

**Approved (REX MODE, 1:37 PM ET):** Sector 3 post-boss printer → **Sector 4 Lantern Ward** → drop shaft to the Bottom.

- The player arrives with every traversal power and the level 3–6 moves.
- Her HP fits the escalation from S3 (**3 × 320**) to the Heptarch (**3 × 360**).
- It adds a boss just before the finale, where the run is thinnest.
- The Sector 3 tip already ends in a post-boss printer and a drop shaft, so the corridor slots in without moving existing geometry.

The earlier GDD placement, between Sector 2 and the Crown Spire (GDD v0.6.8 §7.2 and §8.5), was considered and not chosen.

Route with Sector 4:

`Sector3_Arena` (Astra or Vela, gear-tear) → post-boss K1 printer → **Sector4_LanternWard** (corridor, 3 squads, pre-boss printer, Miyako, post-boss printer) → **30 m** drop shaft → final approach → Cradle Chamber → Heptarch Engine → ending.

Today `Sector3Flow` loads `Cradle_Chamber` straight after Astra's gear-tear (`fifteen-minute-check.md` §2). The Sector 3 post-boss bridge and printer are planned but may not be on the route yet. Sector 4 should attach to whichever Sector 3 exit exists when it is built, so it never blocks the run. **If Sector 4 is unfinished, the route must skip it** (`integration-checklist.md` row 9).

### 1.2 Approved setup: added and pickable

| Topic | Approved rule |
|---|---|
| Intro | **Pick 1 of 9**, with Miyako as the ninth portrait and mark |
| Who kidnaps the chosen girl | Main girl picked: the other seven main girls, unchanged. Miyako picked: all eight main girls kidnap her, with eight rival marks at 180° + (i + 0.5) × 360° / 8 (`cinematic-spec.md` §11) |
| Main lineups | Unchanged when a main girl is picked. When Miyako is picked, no main-list girl is removed: the default bosses are **Lian, Iris, Astra** |
| Sector 4 boss | **Miyako**, unless she is picked. If she is picked, **Sector 4 is skipped** |
| Heptarch operators | **4** when a main girl is picked. **5** when Miyako is picked: **Kaede, Mireille, Rhea, Noa and Vela** in roster order, and **the 5th plinth lights** |
| Final intro line | "All seven of us built this. Let's see you break it." When Miyako is picked: **"We built this together. Let's see you break it."** (`cinematic-spec.md` §11) |
| Ending | Adds Miyako's chosen-girl lines if she is picked (`cinematic-spec.md` §6.3) |
| Lineups to test | 9 |
| Added time | Every run except a Miyako pick |
| Cost | **6.0 person-days** on top of the 21 (§7.5) |

The not-pickable option was considered and not chosen.

### 1.3 Fixed slots and the skip rule

- Sector 4 is a **fixed slot with one girl and no replacement chain**. Miyako has no substitute.
- **Miyako picked:** she is skipped and **nobody fills her slot**. Sector 4 is bypassed, and the Sector 3 post-boss printer leads straight to the drop shaft, as it does today. This differs from the main slots, where the next girl in line fills a skipped slot, because Sector 4 has no second girl.
- **Any other pick:** Miyako is fought in Sector 4.
- Resolve this once per run together with the rest of the lineup, and save it. Retries and reloads never change it (GDD §7.2).
- Interim fallback, as in GDD §7.2: if Sector 4 or Miyako is not ready when a run starts, skip Sector 4 for that run and save the result.

### 1.4 Story and comm beats (PROPOSED lines)

The protagonist stays silent. Every line is a subtitle.

| Beat | Main girl picked | Miyako picked |
|---|---|---|
| Lounge | Pick 1 of 9 | Pick 1 of 9. Sweet line: "You picked me? ...Well. Stay close, then." (`cinematic-spec.md` §2.4). Abduction: "Well? Are you coming?" (§3.2) |
| Sector 3 post-boss printer | Operator comm from the next operator in roster order: "She patches up everyone we break. Turn back while you still can." Chosen girl: "Don't let her touch you. Please." | Sector 4 is skipped. Keep the current final-approach comms |
| Sector 4 entry | Chosen girl: "She's only helping them. That's what she says." | — |
| After Miyako's gear-tear | Operator comm: "That's the last one before us. You'll find us at the bottom." This line moves here from after the Sector 3 boss | — |
| Drop shaft | Chosen girl, foreshadowing: "Almost here. I've kept your seat warm." | Current line |
| Ending | Chosen girl is one of the eight; unchanged | Reunion: "You came all the way down for me. Now hold still; let me look." Mask slip: "Doctor's orders. You're under my care indefinitely." (`cinematic-spec.md` §6.3) |

The chosen girl's comm lines stay shared text shown with her portrait, and they never name a rival (GDD §6.3).

### 1.5 Boss banter (original, PROPOSED)

Miyako is a **staff healer, disagreeable and taunting** (GDD §6.1). She follows the four-line pattern in GDD §6.3, and no line names another rival.

| Kidnapping | Boss intro | Phase change | Defeat |
|---|---|---|---|
| None needed (`cinematic-spec.md` §3.2) | "You look terrible. Let me fix that. Permanently." | "Stop squirming. This is for your own good." | "Fine. Go get {chosen}. Don't come crying to me when it hurts." |

Optional Phase 3 line: "You're still standing? How annoying. Hold still." Gear-tear reaction (GDD §2.2): "Hey, that's mine! It's also medical equipment."

## 2. Character

| Item | Value |
|---|---|
| Working name | **Miyako** (G9), a placeholder for REX MODE and Elf to replace |
| Archetype and style | **Staff healer; disagreeable and taunting** (GDD §6.1). The GDD already gives her kit in §6.5, so no new style is proposed |
| Weapon | Staff (GDD §6.1). Its head holds a small **lantern housing**, the source of **Lantern Exchange** |
| Palette and look | **PROPOSED in GDD §6.1:** pale jade and white, long dark hair, layered healer robes over armor |
| Underlayer | Original full-coverage plug suit: opaque, neck to gloves and boots (GDD §2.3). Placeholder: `miyako_plugsuit.png` |
| Colour rules | Her pale jade and white clothing stays **matte and non-emissive**, so it never reads as a white telegraph (the same rule as Kaede, GDD §6.1). Her curse effects are red only while they warn of an attack. Her heal glow is soft jade, never white or red (GDD §6.5) |
| Gear torn free | **Armored staff housing** (GDD §2.2) |

## 3. Greybox: Sector 4, the Lantern Ward (PROPOSED)

This is an FF13-style linear corridor: one way, with squads before the boss, printer checkpoints and no required backtracking (GDD §7.2).

### 3.1 Coordinates

- Unity: **+X right, +Y up, +Z forward**. The origin is the centre of the arrival deck's entry edge. **2 m module**, **4 m** lanes, decks **0.5 m** thick, as in Sector 2.
- The arrival floor is at **Y = −48**, the same as the Sector 3 tip, so the Sector 3 post-boss printer exit joins it level. The exit drop shaft falls **30 m**, from the lip at Y −50 to the Bottom at **Y = −80** (coordinator's intentional trim, Jan 1 2027; Sector 3's own drop on Miyako-picked runs stays 32 m, `sector3-greybox-spec.md` §9).

### 3.2 Route

| Z (m) | Element | Width × length (m) | Y | Notes |
|---|---|---|---:|---|
| 0–8 | Arrival deck; **S4-CP0** | 8 × 8 | −48 | From the Sector 3 post-boss printer. Respawn (0, −48, 4) |
| 8–20 | Entry lane | 4 × 12 | −48 | Chosen-girl comm line |
| 20–40 | **S4-S1** squad deck | 20 × 20 | −48 | Barriers lock until the squad is cleared |
| 40–52 | Lane; **S4-C1** | 4 × 12 | −48 | Checkpoint |
| 52–60 | Double-jump gap **S4-G1** | 4 × 8 | −48 → −50 | ΔY −2 m. Jump + air dash reaches 11.50 m (`sector3-greybox-spec.md` §2) |
| 60–68 | Landing | 4 × 8 | −50 | |
| 68–90 | **S4-S2** squad deck | 22 × 22 | −50 | Locked |
| 90–102 | Lane; **S4-C2** | 4 × 12 | −50 | Checkpoint |
| 102–124 | **S4-S3** squad deck | 22 × 22 | −50 | Locked |
| 124–136 | Final breather | 4 × 12 | −50 | No enemies |
| 136–152 | **K1** pre-boss printer; **S4-CP1** | 14 × 16 | −50 | Reused K1 room |
| 152–162 | **K2** approach and vestibule; **S4-CP2** | 6 × 10 | −50 | The last 4 m are the vestibule, where boss retries start |
| 162–164 | Arena entry connector | 6 × 2 | −50 | Boss gate |
| 164–200 | **Lantern Ward arena** | 36 × 36 | −50 | 36 m diameter |
| 200–202 | Arena exit connector | 6 × 2 | −50 | Opens after the gear-tear |
| 202–218 | Post-boss **K1** printer; **S4-CP3** | 14 × 16 | −50 | Free refinement charge |
| 218–220 | Drop shaft lip | 8 × 2 | −50 | 30 m controlled drop to the final approach, no fall damage |

Optional cache **S4-O1** (**30 XP/scrap**) sits on a 4 × 4 m side platform off the S4-C1 lane, reached by a double jump. It can be cut without changing main-path XP.

### 3.3 Arena, lock-on and checkpoints

| Item | Value |
|---|---|
| Floor | Circular, **36 m diameter** (radius 18 m), flat, with no pits, cover or hazards. Miyako stays human scale, so she needs less room than the 48 m Titan arena, but more than the 28 m Foundry because her curse bolts are ranged |
| Entry / exit | Entry at 180°, exit at 0°, both 6 m wide |
| Starts | The hero starts 8 m inside the entry; Miyako starts at the centre |
| Lock-on | Release beyond **40 m** (`lockOnReleaseDistance`), so lock-on holds anywhere in the arena |
| Ceiling | At least 12 m, or open |
| Lantern posts | Four matte jade lantern posts outside the floor edge, cosmetic only. One dims as each of her segments falls. Never white, red or purple |
| Boss retries | Always at **S4-CP2** in the vestibule. Reset her fully, keep the saved lineup, and return control within 1.5 s |
| Falls | Fall volume 12 m below the lowest deck. Return the player to the last safe platform at −10% max HP, as in Sector 3 §7 |

### 3.4 Robot-mob squads

The rules follow the Sector 3 encounters: a full-width trigger 2 m inside the entrance, up to +6 m tall; locking barriers; a 0.8 s cyan spawn warning; at most 2 attackers; cleared squads stay cleared. Sector 4 is stretch, so it is built after Target. The **Target** column uses the Target robot types. The **Striker/Gunner** column is for a build that has only MVP robots.

| Squad | Target composition | Target XP/scrap | Striker/Gunner composition | Striker/Gunner XP/scrap |
|---|---|---:|---|---:|
| **S4-S1** | 2× Lancer + 2× Gunner | 40 + 10 = **50** | 4× Striker + 2× Gunner | 52 + 0 clear = **52** |
| **S4-S2** | 1× Bulwark + 2× Striker + 1× Gunner | 41 + 10 = **51** | 3× Striker + 2× Gunner | 44 + 5 = **49** |
| **S4-S3** | 1× Captain + 2× Striker + 1× Gunner | 56 + 10 = **66** | 5× Striker + 2× Gunner | 60 + 6 = **66** |
| **Squads** | | **167** | | **167** |

Both columns give the same **167 XP/scrap**, so the level curve in §5 is the same either way. Spawn layouts reuse the Sector 2 and Sector 3 deck layouts, with two B5 barricades at (±6, −4) from each deck centre.

## 4. Boss moveset and phases

### 4.1 Stats (PROPOSED)

| Stat | Value |
|---|---|
| Health segments | **3** |
| HP per segment | **340** (nominal total 1,020). Between S3's 3 × 320 and the Heptarch's 3 × 360 |
| Posture max | **120** (P1), **150** (P2), **160** (P3) |
| Posture regen | 6/s after 3.0 s; ×0.5 below 30% of the current segment; never while broken (GDD §4.3) |
| Break | Normal break 2.5 s; forced break at HP 0 with no timeout (GDD §4.3) |
| Death | **Deathblow only** |
| Reward | **120 XP/scrap** (GDD §10.5), **Lantern Exchange**, one free refinement charge |
| Tempo | **145 BPM, 4/4** as a timing target (bar ≈ 1.655 s), between Sector 3's 150 and the Heptarch's proposed 140. Her intro, retry and transitions use **fixed seconds**, like Sector 2 |
| Movement | Approach 4.5 m/s, strafe 3.5 m/s, turn 540°/s. She prefers to stay **6–10 m** from the player |

### 4.2 Timing and parry rules

- 60 gameplay frames = 1 s. Timings are startup / active / recovery.
- White `#FFFFFF` = parryable, at least **0.33 s** of warning. Red `#E0402F` = unparryable, at least **0.80 s**. Perfect parry 0–0.10 s, normal parry >0.10–0.20 s (GDD §4.2).
- **Curse bolts are red projectiles.** They cannot be parried, guarded or reflected. Dodge them, or sidestep if the bolt is not homing. A perfect parry does nothing to a curse bolt.
- **Projectile rule for her staff wave (P3):** the wave is white, so it can be parried. A perfect parry reflects it; a normal parry or guard destroys it.
- Player damage reference: Light 1–3 10/10/14, Light 4 16, Heavy 25, Charged heavy 35, Riposte 18 (GDD §4.1, §10.5).

### 4.3 Curse and heal rules (from GDD §6.5, additions PROPOSED)

- **Curse bolts** deal **8 HP** damage. Each hit applies **1 curse stack**, up to **3 stacks**. Stacks last **10 s**, and each new stack refreshes the timer.
- While the player has at least 1 stack, each of her **completed heals** damages the player for **6 HP per stack** (up to 18). A heal she does not complete deals nothing.
- **Each perfect parry on a white staff strike strips 1 curse stack.** Normal parries and guards do not.
- **Heal channel:** **2.5 s**, with a visible jade heal glow that is not white or red. **Any player hit interrupts it.**
- **PROPOSED additions:**
  - A completed heal restores **60 HP** of her current segment, never above that segment's maximum. It never restores a segment already removed by a deathblow.
  - She starts a heal only when her current segment is **below 60% HP**, at most once every **12 s**, and never during a break, stagger or transition.
  - **Curse damage from a heal can kill** (REX MODE, 1:37 PM ET: "she's the most malicious one"). There is no 1 HP floor. It ignores guard. The fairness cue in §4.10 makes a curse death readable.
  - Curse stacks show as 1–3 curse-chartreuse `#B6FF3B` pips with a count beside the player's HP bar (§4.10), with the rising tone from GDD §6.6. Stacks clear on death, retry and the end of the fight.
  - The heal's curse damage is not an attack with a telegraph. Its warnings are the jade heal glow, which lasts 2.5 s (2.0 s for M9), the stack pips and, when lethal, the §4.10 warning.

### 4.4 Attack table (PROPOSED)

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | Parry windows | Correct response | HP damage | Posture damage | Range | Follow-up |
|---|---|---|---|---|---|---|---|---|---|
| **M1 Staff strike combo (2)** | 1+ | **White `#FFFFFF`.** Staff drawn back across her body; white arc on each swing | Hit 1 S 30f (0.50 s); hit 2 S 24f (0.40 s); A 6f (0.10 s) each; R 48f (0.80 s) | Perfect 0–6f; normal 7–12f, per hit | Parry each hit. A perfect parry strips 1 curse stack | 12 ×2 | **Player:** perfect 0; normal 4; guard 9.6; hit 16 per hit. **Boss:** perfect 24; normal 16; guard/hit 0 | 3.2 m, 120° arc | → M2 or back off |
| **M2 Curse bolt** | 1+ | **Red `#E0402F`.** Lantern flares red; red ring on the bolt; low alarm and curse hiss | S 51f (0.85 s); A until contact; R 42f (0.70 s) | None | Dodge or sidestep | 8, +1 curse stack | **Player:** hit 12. **Boss:** 0 | Straight, 14 m/s, up to 24 m | None |
| **M3 Heal channel** | 1+ | **No telegraph colour.** Jade glow around her staff; heal chime | Channel 150f (2.50 s); R 30f (0.50 s) if completed, 0 if interrupted | None | Hit her to interrupt. If cursed, interrupt before it completes | 0; on completion, 6 per curse stack on the player | 0 | Self | Leaves her open for 0.50 s after a completed heal |
| **M4 Curse bolt pair** | 2+ | **Red `#E0402F`.** Two bolts form, 18f (0.30 s) apart | First bolt S 54f (0.90 s); second S 18f (0.30 s) after the first launch; R 48f (0.80 s) | None | Dodge twice, sideways | 8 each, +1 stack each | **Player:** hit 12 each | Straight, 14 m/s | None |
| **M5 Staff sweep** | 2+ | **White `#FFFFFF`.** Staff spins overhead; wide white ring | S 36f (0.60 s); A 8f (0.13 s); R 54f (0.90 s) | Perfect 0–6f; normal 7–12f | Parry. A perfect parry strips 1 stack | 16 | **Player:** perfect 0; normal 5.5; guard 13.2; hit 22. **Boss:** perfect 33; normal 22 | 360°, radius 3.6 m | None |
| **M6 Lantern burst** | 2+ | **Red `#E0402F`.** She plants the staff; red circle on the floor fills inward | S 60f (1.00 s); A 12f (0.20 s); R 60f (1.00 s) | None | Leave the circle or dash out. Jumping does not clear it | 18, +1 curse stack | **Player:** hit 24 | Radius 4 m around her, 0–3 m high | None |
| **M7 Curse bolt fan (3)** | 3 | **Red `#E0402F`.** Three bolts spread in a fan | S 57f (0.95 s); A until contact; R 54f (0.90 s) | None | Dodge through a gap or dash sideways with i-frames | 8 each, +1 stack per bolt that hits | **Player:** hit 12 each | Fan 50° wide, 14 m/s; outer bolts 25° apart | None |
| **M8 Staff wave** | 3 | **White `#FFFFFF`.** She sweeps the staff low; a white crescent travels along the floor | S 42f (0.70 s); A until contact; R 48f (0.80 s) | Perfect 0–6f; normal 7–12f, timed to arrival | Parry; a perfect parry reflects it. A perfect parry strips 1 stack | 14 | **Player:** perfect 0; normal 5; guard 12; hit 20. **Boss:** perfect 30; normal 20 | Crescent 3 m wide, 12 m/s, up to 20 m, 0–1.2 m high | None |
| **M9 Desperate heal** | 3 | **No telegraph colour.** Same jade glow as M3, brighter | Channel 120f (2.00 s) | None | Interrupt with any hit | As M3; restores 60 HP | 0 | Self | Only below 40% of the Phase 3 segment |

**Fairness check:** shortest white warning **0.40 s** (M1 hit 2). Shortest red warning **0.85 s** (M2). The second bolt of M4 forms when the first launches, so its red ring shows for 0.30 s before launch plus its flight time. At 8 m or more that is at least 0.87 s before arrival. She uses M4 only when the player is at least 8 m away.

### 4.5 Posture summary

| Source | Boss posture |
|---|---|
| Perfect parry on M1, M5 or M8 | 1.5× the attack's posture |
| Normal parry | 1.0× |
| Guard or hit | 0 |
| Player hits | As the player damage reference |
| Reflected M8 hitting her | Normal hit reaction; never kills her |
| Three perfect parries in a row | Stagger 1.5 s, as other bosses |

### 4.6 Phases, intro and transitions (PROPOSED)

| Moment | Timing | Content |
|---|---|---|
| First intro | **6.00 s** | She stands among the lantern posts, taps her staff once, intro line |
| Retry intro | **3.00 s**, skippable on repeat | Short tap and ready pose |
| Phase 1 | Segment 1, posture 120 | M1, M2, M3 |
| P1→P2 transition | **3.00 s** from the start of the non-final deathblow | Phase-change line; one lantern post dims |
| Phase 2 | Segment 2, posture 150 | Adds M4, M5, M6 |
| P2→P3 transition | **3.00 s** | Optional Phase 3 line |
| Phase 3 | Segment 3, posture 160 | Adds M7, M8; M3 becomes M9 |
| Final deathblow | Impact 0.40 s, lock ends 0.90 s | Then the gear-tear |

Non-final deathblows go straight to the phase transition, with no gear-tear (GDD §2.2).

### 4.7 Defeat and gear-tear

After the final deathblow, the shared **2.50 s gear-tear** runs from 0.90 s (GDD §2.2). The astral left hand tears free the **armored staff housing**; she swaps to her full-coverage plug suit and says "Hey, that's mine! It's also medical equipment." At 1.30 s the gear-tear grants **Lantern Exchange**, then **120 XP/scrap**, then fires the gear and reward events, in the code's current order. Her defeat line plays at 1.80 s. The 2.5 s shutdown sound overlaps the gear-tear, ducked under it, as agreed for Astra and Vela.

### 4.8 Reward ability: Lantern Exchange (GDD §10.2)

| Item | Value |
|---|---|
| Effect | Restore up to **15 HP** and mark the nearest visible enemy within 8 m. The mark deals damage once per second for 3 s |
| Healing cap | **45 HP per boss encounter**; the curse still works after that |
| Input | Equipped ability slot |
| Cooldown | **12 s** |
| Damage / posture | Curse 5 / 4 per tick × 3 (total 15 / 12) |
| Startup | Healing begins only if the **0.30 s** startup completes; a hit during startup cancels the use without starting the cooldown |
| Colour | Recolour the curse so it is not red, which stays an enemy warning (GDD §10.2) |
| Slots | Target has three ability slots. With a fourth ability, the newest goes to storage and the player chooses at the next printer (GDD §10.2) |
| Heptarch | 60% HP and 50% posture damage, inside the 90 HP per segment cap (GDD §10.2) |

### 4.9 AI behaviour (PROPOSED)

- At 6–10 m she prefers M2; from 8 m she may use M4. Inside 4 m she prefers M1 or M5, then backsteps.
- She starts a heal only under §4.3. If the player is cursed, she is more likely to heal: weight ×1.5.
- Never start a red attack while a heal is running. Never use two red attacks in a row in Phase 1.
- Anti-turtle: if the player stays beyond 14 m for 4 s, she uses M2 or M7.
- Punish windows: M1 recovery 0.80 s, M5 recovery 0.90 s, interrupted heal, and 0.50 s after a completed heal.

### 4.10 Death-by-curse fairness cue (PROPOSED)

Because a completed heal can now kill a cursed player, the player must be able to see the danger coming, hear it, and answer it. The cue never uses red `#E0402F`, which stays reserved for attack telegraphs, or white `#FFFFFF`, which means parryable.

**Curse colour: curse chartreuse `#B6FF3B`** (hue 82°, PROPOSED). Checked against the existing palette (CIE76 colour difference, ΔE):

| Existing colour | Hex | Hue | Hue gap | ΔE |
|---|---|---:|---:|---:|
| Astral hand | `#00F0FF` | 184° | 101° | 100 |
| Chosen-girl magenta | `#E83BD0` | 308° | 134° | 178 |
| Printer / interaction purple | `#8E5BD8` | 265° | 177° | 172 |
| Vela indigo | `#2F55D4` | 226° | 144° | 177 |
| Telegraph red | `#E0402F` | 6° | 77° | 122 |
| White | `#FFFFFF` | — | — | far; chartreuse is saturated |
| Striker teal-cyan | `#1FC79A` | 164° | 82° | 71 |
| Lancer gold | `#E8C35A` | 44° | 38° | 57 |
| Cache gold | `#F2C94C` | 45° | 37° | 53 |
| Heal glow, soft jade (PROPOSED) | `#7FE0B0` | 150° | 68° | — |

Chartreuse is the widest gap in the hue wheel between the golds and the greens. Its nearest neighbours are the gold cache and Lancer colours, which are props and visors, not UI warnings. The curse pips also use a **hooked-barb icon shape**, so they read by shape as well as colour. Miyako's heal glow stays soft jade, so a heal and a curse never share a colour. Elf owns the final colour.

**1. Curse stack count on the HUD**
- Three pip slots sit just under the player's HP bar. Filled pips are curse chartreuse with the hooked-barb icon; empty slots are dark outlines.
- A small count, **"Curse 1"**, **"Curse 2"** or **"Curse 3"**, sits beside the pips.
- Each new stack plays its rising tone (`miyako_curse_stack_01`–`_03`). A stripped or cleansed stack plays `miyako_curse_strip_01` or `miyako_ward_cleanse_01`.
- A thin 10 s timer ring around the pips shows when the stacks expire.

**2. Lethal-threshold warning**
- **Trigger:** while Miyako is channelling a heal (M3 or M9) and the player has at least 1 stack, compute **curse damage = 6 × stacks**. If curse damage **≥ current player HP**, the heal would kill.
- **HP bar overlay:** draw a curse-chartreuse hatched segment over the HP bar, starting at the current HP and extending left by the curse damage. When lethal, the segment covers all remaining HP and pulses, and a small hooked-barb icon with **"CURSE LETHAL"** appears above the bar.
- **Audio:** `miyako_curse_lethal_warning_01`, a dry double knock followed by a thin rising tone, distinct from `telegraph_red_*` and `player_low_hp_loop`. It plays once when the warning starts and repeats every 0.5 s while it stays lethal.
- **Lead time:** the warning appears when the channel starts, so the lead is the full channel: **2.5 s** for M3 and **2.0 s** for M9. If the situation becomes lethal later in the channel (for example, a bolt adds a stack or another hit lowers HP), the warning starts at once. **The heal cannot resolve until the lethal warning has been visible for at least 1.0 s**; if less than 1.0 s remains, the channel holds at its end, glow still visible, until the 1.0 s has passed. If the player removes the danger, the warning clears.
- **Non-lethal curse damage:** show the same overlay without the pulse, icon or lethal sound, so the player can still read how much HP the heal will take.

**3. Interrupts and counters**

| Counter | Effect | Notes |
|---|---|---|
| **Hit her during the channel** | Interrupts the heal: no curse damage, no healing | Any player hit works, including ranged hits, a reflected M8 staff wave and stolen abilities. Close the gap with Dash strike or Reversed Tide |
| **Perfect-parry a white staff strike** (M1, M5, M8) | Strips **1** curse stack | GDD §6.5. Normal parries and guards do not strip |
| **Dodge through a lit ward lantern** | Cleanses **1** curse stack | **PROPOSED.** Two ward lanterns stand inside the arena, at 90° and 270°, radius 14 m from the centre, on 1 m stands. A lantern lights curse chartreuse only while the player has at least 1 stack. A dodge whose path passes within **2.0 m** of a lit lantern removes 1 stack; walking through does nothing, so the cleanse is deliberate. That lantern then goes dark for **8 s**. Lanterns deal no damage and are never white or red |
| **Curse bolts** | Cannot be parried | Curse bolts are red and unparryable (GDD §6.5), so parrying a curse bolt is **not** a counter. Dodge them instead |

**4. Death-screen tip**

Shown only when the curse damage from a completed heal reduced the player to 0 HP:

> **Miyako's heal fed on your curse.** Watch the chartreuse mark on your HP bar: if it covers your remaining HP, her heal will kill you. Hit her to break the heal, perfect-parry her staff strikes to strip a curse, or dodge through a lit ward lantern to cleanse one.

Other deaths in her fight keep the normal death screen.

## 5. Level curve (PROPOSED)

Scrap is XP (decided by REX MODE). Thresholds stay as in GDD §10.5 and `RunState.LevelXp`: 60, 135, 210, 290, 440, 550, 720, 780, 840. Main path, no optional caches.

| Run point | Added XP/scrap | Total | Level |
|---|---:|---:|---|
| After Sector 3 boss | 120 | **727** | 8 |
| S4-S1 | 50 | 777 | 8 |
| S4-S2 | 51 | 828 | **9** (+10% basic katana damage) |
| S4-S3 | 66 | 894 | **10** (+10% basic katana posture damage) |
| Miyako | 120 | **1,014** | 10 |
| Final approach, 2 squads | 115 | **1,129** | 10 |
| Heptarch Engine | 0 | 1,129 | 10 |

- Without Sector 4, level 9 arrives at final-approach squad 1 (781) and level 10 at squad 2 (842). With Sector 4, both arrive inside Sector 4, so the player enters the final approach and the Heptarch at level 10 either way.
- **Miyako picked:** Sector 4 is skipped, so the curve stays at the current **842**.
- Levels stay 1–10. XP above 840 gives no further level (GDD §10.5).
- Sector 4 adds one free refinement charge, so a run has up to 4 instead of 3.
- Optional caches can move level 9 earlier by one squad; no cache is required.

**Heptarch operator count**

| Case | Operators | Plinths lit |
|---|---:|---|
| Main girl picked (8 picks) | 4 | P1–P4; P5 dark |
| **Miyako picked** | **5**: Kaede, Mireille, Rhea, Noa, Vela | **P1–P5; the 5th plinth lights** |

The Cradle Chamber has five plinths, so five is the limit without a new plinth (GDD §6.5).

## 6. Added play time

Baseline from `fifteen-minute-check.md` §3: **28.3 min skilled** and **45.6 min first-timer**, a static estimate, not a timed run. Previous baseline: 27.5 / 44.3. The current baseline includes **+0.8 skilled / +1.3 first-timer** for the eight 40 HP Strikers and four squad locks from `e7719e4`, checked against the encounter configs at **`ee93c44`**. This replaces the earlier rough guess of +1.0 / +1.5. The added robots are on the route shared by both picks, so both routes receive this increase. Sector 4's own time is unchanged.

| Sector 4 part | Skilled (min) | First-timer (min) | Basis |
|---|---:|---:|---|
| Traversal, 220 m with one gap | 0.8 | 1.3 | Sector 2 traversal share |
| 3 squads | 1.6 | 2.5 | Sector 3 squads, 3.7 / 6.3 including traversal, scaled to squads alone |
| Miyako, including intro, transitions and gear-tear | 2.7 | 4.0 | Between Iris (2.6 / 4.2) and Astra (4.0 / 6.0); 1,020 HP, no Titan |
| Printers and comms | 0.3 | 0.5 | Two printer rooms |
| **Added** | **+5.4** | **+8.3** | |

| Route | Skilled | First-timer |
|---|---:|---:|
| Current route, without Sector 4 | 28.3 | 45.6 |
| **Main girl picked: Miyako fought** | **33.7** | **53.9** |
| **Miyako picked** (Sector 4 skipped) | **28.3** | **45.6** |

- Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** Every route above clears it on these estimates.
- **Our own 30+ minute floor:** the skilled estimate is **3.7 min above** the floor when Miyako is fought. A Miyako pick stays **1.7 min short**.
- **Our own 45–60 minute target:** the first-timer estimate is **53.9** when Miyako is fought and **45.6** when she is picked, both inside the target. The skilled estimates stay below 45.
- GDD §11's "~8 min" for stretch Sector 4 sits between these two estimates.
- Whether menus, cutscenes and retries count toward the 15 minutes is **unconfirmed (check Discord #submission-support)**.

### 6.1 Extra time for the picked-Miyako route only (PROPOSED — do not build)

> **v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** the two Option A squads are now **required in every run**, as `FINAL_P1` and `FINAL_P2`. Current composition, placement and triggers: GDD §9.3. The Miyako-only condition and her ward-patrol lines below are not used. Options B and C remain unused.


**Status: PROPOSED, Jan 1, 2027.** Nothing here is approved or built. The picked-Miyako route is **28.3 min skilled / 45.6 min first-timer**, 1.7 min under **our own** 30+ minute skilled floor. Each option below is built only when `RunState.ChosenId == "G9"`; the other eight picks, which take 33.7 / 53.9 min, are unchanged. Times and costs are design estimates at `6c0b4da`. Robots use the existing rate of **6.0 s skilled / 9.6 s first-timer** per robot (`fifteen-minute-check.md` §3).

**Location:** the Sector 3 gear-tear loads the next scene directly (`Flow/Sector3Flow.cs:35-42`), so the Sector 3 post-boss printer and a Sector 3 drop shaft are not stops on this route today. The cheapest place for all three options is the start of the final approach in `CradleChamberBootstrap`, before `FINAL_S1`. Extend the approach floor backward only for a Miyako pick and start the player at the new end. This needs no change to the Sector 3 exit.

| Option | Added skilled / first-timer (min) | Resulting skilled / first-timer (min) | Person-days | XP effect |
|---|---|---|---:|---|
| **A. Ward patrol epilogue squad — recommended.** One extended 22 × 32 m deck holding **two consecutive locked squads**, **18 robots** in total. Each squad uses the existing two-wave logic in `Enemies/SquadDirector.cs:130-142`:
- First squad: 3 Strikers and 2 Gunners, then 3 Strikers and 1 Gunner (9).
- Second squad: 2 Strikers, 2 Gunners and 1 Lancer, then 3 Strikers and 1 Gunner (9).

Keep the existing limit of two attackers. Time: 18 × 6.0 s = 108 s, plus 12 s for the triggers and wave changes = **120 s = 2.0 min** skilled. First-timer: 18 × 9.6 s = 172.8 s, plus about 19 s = **3.2 min**.
- **Story:** while fighting, subtitles only; the hero stays silent. Miyako: "My ward patrols never liked being left out." At the end: "That's enough. Come down to me." No new cutscene.
- **Reuse:** existing Striker, Gunner and Lancer, `SquadTrigger` and `SquadDirector`, `PlaceSquad()` in `CradleChamberBootstrap.cs:148-159`, and its cleared-squad state. Use side and end barriers at least 8 m tall so neither squad can be skipped. Pass height offsets, not absolute heights (the Sector 4 spawn error in GDD §13.1). Death Retry restarts an uncleared squad; a cleared squad stays cleared.
- **Cost:** 0.10 for the conditional deck and spawn, 0.20 for the squads and XP suppression, 0.05 for subtitles, 0.15 for QA of both routes and Retry.
- **XP:** set `SquadDirector.SuppressScrap` for both squads; it already suppresses robot drops and clear bonuses (`Enemies/SquadDirector.cs:121`, `:150-151`). Normal drops would add **168 XP/scrap** (11 Strikers × 8 + 6 Gunners × 10 + 1 Lancer × 10 + two clear bonuses of 10), taking the player from 727 to 895 and reaching level 10 before the two final-approach squads. Suppressing the reward keeps level 9 and level 10 at the final-approach squads and the end at **842**. After the second squad, restore 30 HP as a non-XP reward.
- Why recommended: cheapest option that guarantees the time, reuses a working encounter pattern, and adds no new mechanics.

**B. Optional lantern cache circuit.** A side loop beside the start of the final approach, with three jade lanterns to light in sequence by interacting with each, two small double-jump or wall-run gaps, and a gold cache at the end, guarded by **4 Strikers and 2 Gunners**. The main path stays open.
- Time if completed: 6 robots = 36 s, plus about 84 s of traversal and interactions = **2.0 min** skilled. First-timer: 58 s + about 122 s = **3.0 min**. A skilled player who skips it gains **0**, so this option does not secure the floor.
- Reuse: `s4_ward_lantern`, `s4_lane_4x12`, `s4_cache_o1`, `ScrapPickup`, and Striker and Gunner.
- Cost: 0.35 for the side geometry and fall return, 0.20 for lantern interaction and cache, 0.20 for QA.
- XP: suppress robot drops and clear bonuses. To keep exactly **842**, the recommended cache reward is a full heal and one free refinement charge, with no XP. If the cache instead pays **60 XP/scrap**, the route ends at **902**, still level 10; opening it first would bring the player to 787, level 9, one squad early.

**C. Miyako-absent story beat and challenge room.** A locked room before `FINAL_S1`. Miyako says over comms that she is waiting below and wants to see how the hero handles himself. Three rounds: light two ward lanterns by dodging through them; defeat **8 robots** (5 Strikers, 3 Gunners); then successfully parry **6** white attacks from respawning Strikers or repeat until done, with a 45 s cap that opens the exit anyway. A final line from Miyako leads out.
- Time: 8 robots = 48 s, lanterns 20 s, parry round 40 s, opening and closing lines 12 s = **2.0 min** skilled. First-timer: 77 + 35 + 56 + 12 = 180 s = **3.0 min**.
- Reuse: a greybox or Crown Spire deck, `s4_ward_lantern`, existing Strikers, Gunners, parry events and comm subtitles.
- Cost: 0.25 for the room, 0.45 for the round controller and failure handling, 0.10 for lines, 0.20 for QA.
- XP: no drops and no clear bonus, using the same suppression as A; reward is a 30 HP heal. Ends at **842**, level 10.

**Acceptance if one option is approved:** run a Miyako pick and one main-girl pick from the Sector 3 gear-tear to the Heptarch; confirm the addition appears only for the Miyako pick, survives death Retry without duplicating robots, and ends at level 10 with 842 XP/scrap. Time the run; these figures are not measurements.

## 7. Build readiness details

### 7.1 Animation clips (reuse first)

| Clip | Source | New or adapted |
|---|---|---|
| Combat idle, run, strafe, backstep | `girl_shared_*` locomotion | Reuse |
| Hit flinch, parry recoil, stagger, breaks, deathblow victim | `girl_shared_*` | Reuse |
| Gear-tear victim | `girl_shared_gear_tear_victim` | Reuse |
| `miyako_staff_strike` | Adapted from `lian_glaive_combo_1`; M1, and M5 and M8 with retiming | Adapt (in clip list) |
| `miyako_curse_bolt` | Adapted from `conductor_bolt_charge` + `conductor_bolt_launch`; M2, M4, M7 | Adapt (in clip list) |
| `miyako_heal` | Unique, 2.50 s; M3 and M9 | New (in clip list) |
| `hero_ability_lantern_exchange` | Adapted from `hero_scrap_intake` | Adapt (in clip list) |
| `miyako_sweet`, `miyako_reunion` | Unique; needed because she is pickable | New (in clip list) |
| `miyako_lantern_burst` (**PROPOSED** addition) | Staff plant; can reuse `miyako_heal` start pose | Adapt, or placeholder (in clip list, flagged) |
| `miyako_intro` (**PROPOSED** addition) | Staff tap; can reuse `girl_shared_idle_combat` | Placeholder OK (in clip list, flagged) |

The clip list now counts **7** Miyako clips (4 new, 3 adapted) plus the hero ability, within its **278**-clip total. Because she is pickable, `miyako_sweet` and `miyako_reunion` are needed. M5, M6 and M8 add no required new clips if retiming is accepted.

### 7.2 Audio IDs (PROPOSED)

GDD §6.6 gives her sounds: staff knock, curse bolt hiss, rising tone per curse stack, and a heal chime that turns sour when it damages a marked player.

| ID | Use | Source |
|---|---|---|
| `miyako_staff_knock_01` | Staff tap, intro | New |
| `miyako_staff_swing_01`, `_02` | M1, M5 | Adapt `glaive_swing_*` |
| `miyako_curse_bolt_launch_01` | M2, M4, M7 launch | New |
| `miyako_curse_bolt_hit_01` | Curse bolt hits the player | New |
| `miyako_curse_stack_01`, `_02`, `_03` | Rising tone per stack | New, pitched variants |
| `miyako_curse_strip_01` | Perfect parry strips a stack | Adapt `perfect_parry_*` tail |
| `miyako_heal_channel_loop` | Heal glow | New |
| `miyako_heal_complete_01` | Completed heal, no curse | New |
| `miyako_heal_sour_01` | Completed heal damages a cursed player | New |
| `miyako_heal_interrupt_01` | Heal interrupted | Adapt `boss_stagger_01` |
| `miyako_lantern_burst_01` | M6 | Adapt `sfx_telegraph_red_slam_01` tail |
| `miyako_staff_wave_01` | M8 | Adapt `sfx_telegraph_white_lance_01` tail |
| `sfx_telegraph_white_*`, `telegraph_red_*` | Warnings | Reuse existing |
| `boss_shutdown_01`, `sfx_boss_gear_tear_*` | Defeat and gear-tear | Reuse existing |
| `ambience_lantern_ward_loop` (**PROPOSED**) | Sector 4 ambience | Adapt `ambience_foundry_loop` or `ambience_crown_spire_loop` |
| `miyako_curse_lethal_warning_01` | Lethal-curse warning (§4.10) | New; dry double knock and thin rising tone, not the red alarm |
| `miyako_curse_lethal_tick_01` | Repeat every 0.5 s while lethal | New, or reuse the warning tail |
| `miyako_curse_kill_01` | Curse damage reduces the player to 0 HP | New; sour heal chime with a falling tail |
| `miyako_ward_lit_01` | Ward lantern lights while the player is cursed | New |
| `miyako_ward_cleanse_01` | Dodge through a lit ward lantern | New |
| `music_miyako_boss` | Boss music, 145 BPM timing target | **Placeholder / TBD**; music production is on hold |

### 7.3 Art needs

- Miyako model from the placeholder turnaround, staff with lantern housing, detachable housing for the gear-tear, and her plug suit.
- Curse bolt, curse stack pips and hooked-barb icon, lethal HP-bar overlay, jade heal glow, ward lanterns, lantern burst decal and staff wave VFX. Curse chartreuse `#B6FF3B` (PROPOSED).
- Sector 4 kit: reuse Sector 2 corridor and deck pieces with a jade and dark-wood palette, lantern posts, reused K1/K2 rooms and drop shaft.
- Ninth pick portrait and mark, sweet and possessive portraits, kidnapping marks for eight rivals.

### 7.4 Unity stub-replacement order

After each step, run Sector 4 from entry through all three deathblows, the gear-tear and the drop shaft, plus one retry.

1. **Add the skip path first.** Add a Sector 4 flag to run state. When the flag is off, or Sector 4 is unfinished, the Sector 3 exit keeps loading the Cradle Chamber.
2. **Greybox the corridor.** Create `Sector4_LanternWard.unity` with the §3 route, checkpoints and drop shaft. Link it between Sector 3 and the Cradle Chamber only when the flag is on.
3. **Place the squads** with locking barriers and the §3.4 compositions. Check the 167 XP/scrap total.
4. **Add a capsule Miyako** with `MiyakoBossController`, `Resources/Boss/Sector4.asset` (3 × 340 HP, posture 120 / 150 / 160, 120 XP/scrap, lock-on 40 m) and `MiyakoArchetype.asset`. Add the controller to the deathblow scan and the HUD.
5. **Core kit:** M1, M2 and M3, with curse stacks and heal interrupt.
6. **Phases 2 and 3:** M4–M9, transitions and the three-perfect stagger.
7. **Gear-tear and rewards:** staff housing, 120 XP/scrap, refinement charge, and Lantern Exchange stored. Then make Lantern Exchange usable.
8. **Pick 1 of 9 and operators:** add G9 to the pick, the Miyako-picked skip, five operators with P5 lit, and the alternate final intro line. Confirm 4 operators and P5 dark for the other picks.
9. **Curse fairness cue:** stack HUD, lethal overlay and warning sound, ward lanterns and the death-screen tip (§4.10).
10. **Presentation:** model, animations, VFX, audio and banter.

### 7.5 Person-day estimate (PROPOSED)

Rates follow `schedule-check.md`: a girl presentation is 0.5 day and a signature weapon and VFX tint 0.25 day. A new kit on the shared framework is estimated below a full 2.5-day archetype because the framework exists.

| Work | Person-days |
|---|---:|
| Sector 4 greybox, checkpoints, skip path | 1.00 |
| Squads | 0.25 |
| Miyako controller, curse and heal | 1.50 |
| Lantern Exchange | 0.40 |
| Presentation: model, staff, plug suit, VFX, ninth portrait set | 0.90 |
| Animation adaptation, including sweet and reunion | 0.50 |
| Audio | 0.25 |
| Pick 1 of 9, skip, operators, plinth 5 | 0.60 |
| Banter, comms, ending lines | 0.30 |
| QA, 9 lineups | 0.30 |
| **Total, pickable version** | **6.00** |
| Curse-death fairness cue: HUD, overlay, warning sound, ward lanterns, death tip | **+0.30** |

These are extra days on top of the 21 person-day scope, not part of it.

### 7.6 Cut lines

| Tier | Contents |
|---|---|
| **Minimum** | Skip path; corridor with 2 squads (S4-S1 and S4-S3, XP rebalanced to keep the level 9 and 10 points); capsule Miyako with M1, M2, M3 and all three segments; deathblow-only kill; gear-tear with 120 XP/scrap; Lantern Exchange stored |
| **Target** | 3 squads; full kit M1–M9; curse stack UI and lethal-curse warning; Lantern Exchange usable; banter and comms; audio; refinement charge |
| **Full** | Final model, animations and VFX; optional cache; Sector 4 ambience; pick 1 of 9, the skip, five operators and P5 lit; ward lanterns; Miyako's chosen-girl scenes |

## 8. Unity implementation notes (PROPOSED)

- `RunState`: add `sector4Enabled` and `sector4Skipped`, saved with the lineup.
- `LineupRoller`: add G9 to the pick list. `RosterOrder` stays the eight main girls; when Miyako is picked, operators are the five unpicked main girls who were not bosses.
- `MiyakoBossController` implements `IDeathblowTarget` and listens to `ParryResolver.OnParryResolved` for stack stripping.
- Player curse: `PlayerVitals` holds `curseStacks` and `curseTimer`.
- Events: `OnCurseStackChanged(stacks)`, `OnCurseStackStripped(stacks)`, `OnMiyakoHealStarted`, `OnMiyakoHealCompleted(stacksHit)`, `OnMiyakoHealInterrupted`, `OnCurseLethalWarning(projectedDamage, lethal)`, `OnCurseLethalWarningCleared`, `OnWardLanternCleansed(lanternId, stacks)`, `OnPlayerKilledByCurse`.
- Keep `GearTearSequence.Acquire()` order: abilities, then scrap, then gear acquired.

## 9. Validation checklist

- [ ] Sector 4 skipped cleanly when disabled or unfinished; the run still reaches the ending.
- [ ] Every white warning ≥ 0.33 s and every red warning ≥ 0.80 s.
- [ ] Curse bolts cannot be parried or guarded; perfect parries on staff strikes strip one stack each.
- [ ] Heal interrupted by any hit deals no curse damage and restores nothing.
- [ ] Miyako dies only by deathblow; gear-tear runs 2.5 s.
- [ ] XP totals: 1,014 after Miyako, 1,129 at the Heptarch; level 9 at S4-S2 and level 10 at S4-S3.
- [ ] 9 picks. Main girl picked: Miyako in Sector 4, 4 operators, P5 dark.
- [ ] Miyako picked: Sector 4 skipped, 5 operators (Kaede, Mireille, Rhea, Noa, Vela), P5 lit.
- [ ] Curse damage from a heal can kill; no 1 HP floor.
- [ ] Lethal warning appears at channel start and at least 1.0 s before the heal resolves, including when lethality starts late.
- [ ] Lethal overlay, icon and sound use curse chartreuse, never red or white.
- [ ] Hitting her interrupts the heal; a perfect parry on a staff strike strips 1 stack; dodging through a lit ward lantern cleanses 1 stack.
- [ ] The curse death-screen tip appears only after a curse kill.
- [ ] Boss retries start at S4-CP2 with the same lineup.

## 10. Open questions for REX MODE and Elf

### For REX MODE (REX MODE) — closed
1. ~~Add Miyako, and pickable or not?~~ **Closed:** added and pickable; pick 1 of 9.
2. ~~Placement?~~ **Closed:** Sector 3 post-boss printer → Sector 4 Lantern Ward → drop shaft to the Bottom.
3. HP **3 × 340** and posture **120 / 150 / 160**: not mentioned, so kept.
4. Level thresholds unchanged, levels 9 and 10 in Sector 4, XP ending at 1,129: not mentioned, so kept as proposed.
5. ~~Skipping Sector 4 on a Miyako pick?~~ **Closed:** picking her skips Sector 4 and lights plinth 5.
6. ~~Can curse damage from a heal kill?~~ **Closed:** yes, no 1 HP floor.

Still open for REX MODE: confirm the curse-death fairness cue in §4.10, including the ward-lantern cleanse.

### For Elf (The Nose Knows) — open
1. Miyako's final look: confirm pale jade and white, long dark hair and layered healer robes, and keep the clothing matte.
2. Staff and lantern housing design, and how the housing detaches in the gear-tear.
3. Curse and heal VFX colours: confirm curse chartreuse `#B6FF3B` and the soft jade heal glow, keeping red only for attack warnings.
4. Lantern Ward look and palette, and the ward lantern design.
5. Ninth portrait and mark, and her sweet and possessive portraits.

### Conflicts and notes found
- **Placement:** GDD v0.6.8 §7.2 and §8.5 place Sector 4 between Sector 2 and the Crown Spire. REX MODE chose after Sector 3; GDD v0.6.9 updates those sections.
- **GDD §6.5** also allowed "a Sector 3 alternate only if REX MODE and Elf want one". Not used.
- **Plinth 5:** the code already lights it for `pickedId == "G9"`, but G9 cannot be picked yet.
- **Baseline — resolved:** `fifteen-minute-check.md` now includes the `e7719e4` squad changes, checked at `ee93c44`.
- **Spec file formatting:** the proposed version had stray backslashes before backticks; they were removed in this revision.

*Written with Grok Bot, Jan 1, 2027.*
