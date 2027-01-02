# Sector structure spec: hallway → rest → hallway → jump quest → printer + boss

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
> - **Route (v0.7.8: Sector 4 cut is final):** Title → Pairing Lounge (**pick 1 of 8**) → kidnapping → T0 → home base → Sector 1 → Sector 2 → Sector 3 → Sector 3 post-boss printer → drop shaft → final approach (hallway → rest → Cradle). **Sector 4 is cut** from the route, as the lore asks (`docs/lore.md:114`). §4.4 (Sector 4 — Lantern Ward) is superseded, including the Lantern Span jump quest and the S4-RC rest room.
> - **Rest rooms:** four rest stops remain: S1-RC, S2-RC, S3-RC and FINAL-RC. Miyako stands in each one as a stationary healer (v0.7.8). The rest refill already heals the hero; she adds a gesture and one voiced line, with no follow AI and no combat presence.
> - **Checkpoints (§3, item 6):** drop S4-CP2 from the boss-retry list.
> - **On-hold picked-Miyako squads (§4.5):** retired. The two previously held final-approach squads are now required (§4.5, v0.7.8).
> - **XP/scrap:** **842** on every route in both builds (was 1,129 when Miyako was fought).
> - **Run time in v0.7.7, history (skilled / first-timer, min):** MVP **31.3 / 51.2**, Target **31.3 / 51.1**, plus about +0.1 / +0.3 if players stop to read her rest lines. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The 30+ minute floor and 45–60 minute target are our own.
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

> **Status:** the structure is **DECIDED by REX MODE, Jan 1, 2027, 4:19 PM ET**: every sector runs **hallway map → rest checkpoint → hallway map → jump-quest map → printer + boss**, "rinse and repeat, with liberties on size of hallway maps and jump quest maps". Robots fight only in the hallways. Every size, placement and minute is **PROPOSED** for REX MODE's review.
> **Coordinator calls, 4:36 PM ET, each DECIDED (coordinator), open to change if REX MODE objects:** (1) S2 gets a temporary wall-run and wall-jump trial inside the S2 jump-quest map only, never saved, from a salvaged gear shard picked up at the quest entrance that burns out at the exit; (2) the final approach is hallway → rest → Cradle; (3) S1's skybridge moves after the city; (4) keep the current lengths.
> **Written by:** Jam Game & Boss Designer (Grok Bot), Jan 1, 2027, America/New_York.
> **Checked against:** `(local)` v0.7.1, the Sector 1–3 greybox and encounter specs, `sector4-miyako-stretch-spec.md`, `sector4-handoff.md`, `home-base-spec.md`, `robot-arsenal-spec.md`, `camera-spec.md`, `fifteen-minute-check.md`, `player-controller-tuning.md`, and `zurgace/aigamejamarpg` `claude-mode` at **`58a5f9b`** (read-only export; Unity not run). World's kits: `handoff/s1-kit3d-v2`, `handoff/s2-kit3d`, `handoff/world-s3-crown-spire`, `handoff/world-s4-lantern-ward`.
> **Companion:** [resources-spec.md](resources-spec.md) (rest replenishment, stamina in jump quests). Briefs: [unity-brief-sector-structure.md](unity-brief-sector-structure.md), [world-brief-sector-structure.md](world-brief-sector-structure.md).
> **Art:** every kit piece named here is a placeholder. Elf owns final art.
> **Content:** all characters clearly adult and livestream-safe; archetypes only; nothing from `zurgace/placeholder-mmo`.

## 0. Summary

| Sector | Hallway A | Rest | Hallway B | Jump quest | Printer + boss | Length now → after |
|---|---|---|---|---|---|---|
| **S1 Skybridge** | City traffic, squads S1 + S2, ~150 m | **S1-RC** (new) | City traffic, squad S3, drop D1, ~80 m | **Skybridge gaps**: beats 2–4 and the tunnels, moved after the city, ~420 m | K1 + K2 + Duelist arena | 648 m → ~690 m |
| **S2 Foundry** | Entry, squad S2-S1, ~60 m | **S2-RC** (new) | Squad S2-S2 (+ Target S2-S3), ~50 m MVP / ~80 m Target | **New wall-run course** with a trial (§3), ~90 m, includes the 12 m double-jump gap G1 | K1 + K2 + Foundry arena; post-boss K1 and acrobatics exit kept | 230 / 260 m → ~330 / ~360 m |
| **S3 Crown Spire** | **New** Crown Anchor hall, squad S3-S1, ~80 m | **S3-RC** (new) | **New** hall, squads S3-S2 + S3-S3, ~90 m | **Spiral descent**, three tiers, squad decks become open passage, 300 m | Tip K1 + K2 + Titan arena | 434 m route → ~490 m |
| **S4 Lantern Ward** (stretch) | Arrival, squad S4-S1, ~60 m | **S4-RC** (new) | Squads S4-S2 + S4-S3, ~70 m | **New Lantern Span**: double jump, wall run + wall jump, cliff dive, ~100 m | K1 + K2 + Miyako arena | 220 m → ~320 m |
| **Final approach** | Drop landing, FINAL_S1 + FINAL_S2, ~44 m | **FINAL-RC** = the existing final-approach printer, upgraded to a rest stop | — | — | Cradle vestibule + Heptarch | unchanged |

- **XP/scrap unchanged:** **1,129** when Miyako is fought, **842** when she is picked. No squad is added, removed or recomposed; squads only move between decks.
- **Run estimates (§7):** MVP **37.6 / 60.7** min skilled / first-timer with Miyako fought, **31.3 / 51.0** with Miyako picked. Target **37.7 / 60.8** and **31.4 / 51.0**.
- **S2 wall run (§3):** a **trial** of wall run and wall jump that works only inside the S2 jump quest, from a salvaged gear shard (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM). It is a temporary exception to "wall run unlocks at slot 2".

## 1. Rules of the new structure

1. **Order (DECIDED):** hallway A → rest checkpoint → hallway B → jump-quest map → printer + boss. Sizes may vary ("liberties on size").
2. **Robots only in hallways (DECIDED).** Jump quests, rest rooms, printer rooms and the post-boss routes have no robots. Squad decks that today sit inside a traversal section move into a hallway; the deck they leave becomes open passage.
3. **Required moves in a jump quest** must be guaranteed for every pick and every boss swap at that point (§2). Signature abilities may only open optional shortcuts or caches.
4. **Rest checkpoint (DECIDED, 4:19 and 4:24 PM):** a safe room with no enemies. It sets the route checkpoint, **replenishes mana, stamina and health** to full (and resets posture to 0, PROPOSED), and has the **same instant base link** as the post-boss printers, with the one-button return to the rest room. Details in [resources-spec.md](resources-spec.md) §4.
5. **Printers** keep their role. Pre-boss printers still do not link to the base; post-boss printers and the final-approach printer still do. Every printer also refills HP, mana and stamina (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM; resources spec §4).
6. **Checkpoints:** sector start, rest checkpoint, jump-quest start, pre-boss printer, boss gate. Boss retries still start at the boss-gate checkpoint (CP2 / S4-CP2 / FINAL_GATE). Jump-quest falls return to the last safe platform or the jump-quest start checkpoint, as today.
7. **Jump quests are not combat spaces.** The camera uses exploration/parkour framing there ([camera-spec.md](camera-spec.md) §1.1).

## 2. Guaranteed moves and what each jump quest may require

Traversal unlocks come only from boss slots (GDD §5.1): **slot 1 → double jump**; **slot 2 → wall run, wall jump, cliff dive and self-catch**. Levels never unlock traversal (GDD §10.5). Signature abilities differ per girl, so they never gate a required route (GDD §10.2).

| Jump quest | Comes after | Guaranteed moves for every pick | May require | Must not require |
|---|---|---|---|---|
| **S1** | T0, home base | Single jump, air dash, ledge grab | Single jump, air dash | Double jump, wall run, wall jump, cliff dive |
| **S2** | Slot 1 boss | + double jump | Single jump, air dash, double jump. **Wall run / wall jump only through the §3 trial** | Cliff dive, self-catch, any signature ability |
| **S3** | Slot 2 boss and its acrobatics exit | + wall run, wall jump, cliff dive, self-catch | Any of the above | Signature abilities |
| **S4** | Slot 3 boss | Same as S3 | Any of the above | Signature abilities, Lantern Exchange |

Level-ups are sequential and do not change this table. Optional caches may use any unlocked move, or a signature ability if the cache is truly optional and visible as optional.

## 3. Sector 2 wall-run problem and decision

**Problem:** the S2 jump quest comes **before** the S2 boss, and wall run, wall jump, cliff dive and self-catch unlock only at the slot 2 boss (GDD §5.1 table, "Locked until boss slot 2"). REX MODE asked for an S2 wall-run quest. A required wall run there would block every player.

| Option | What it does | Pros | Cons |
|---|---|---|---|
| **A. Double jump required, wall-run routes optional** | The S2 jump quest requires double jump; wall-run lanes are built but unreachable until after slot 2 | No rule change | The wall-run lanes are dead on the first visit, because the player never returns to S2. It is not really a wall-run quest |
| **B. Trial in the S2 jump quest (DECIDED)** | A salvaged gear shard at the jump-quest entrance lets the hero wall-run and wall-jump **only inside the S2 jump-quest map**. The trial ends at the exit gate before the pre-boss printer. Cliff dive is not included | Delivers REX MODE's S2 wall-run quest; teaches wall run before the boss; the permanent unlock still comes from slot 2, so S3 and later gating is unchanged | A temporary power that is taken away can confuse; needs clear UI text |
| **C. Move the wall-run quest to S3** | S2 jump quest requires double jump; S3 spiral keeps its wall-run gate | No rule change | Ignores REX MODE's S2 request; S3 already has a wall-run gate |

**Decision: B** (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM). Rules for the trial (PROPOSED details):
- **Scope:** `WallRunTrial` is true only while the hero is inside the S2 jump-quest volume. Wall run and wall jump work as in GDD §5.1 (8.5 m/s, up to 1.6 s, wall jump 2.2 m / 6 m/s away). Cliff dive and self-catch stay locked.
- **Start (diegetic reason: DECIDED (coordinator), open to change if REX MODE objects):** the hero picks up a **salvaged gear shard** at the jump-quest entrance with the astral left hand; it seats into his rig and lets him wall-run and wall-jump. Prompt: **"Salvaged gear shard: wall run and wall jump until the exit."**
- **End:** at the exit gate before the pre-boss printer room, the shard **burns out** in a small shower of sparks and the trial clears. Falling out of the course and respawning inside keeps it. Death and Retry inside the course restore it on respawn at the jump-quest checkpoint.
- **Save:** the trial is never saved as an unlock. `AcrobaticsUnlocked` is unchanged and still set only at the slot 2 gear-tear. Quit/continue inside the course re-grants the trial on load.
- **Boss reward:** the slot 2 gear-tear still presents wall run, wall jump, cliff dive and self-catch as the permanent acrobatics pack. Line (PROPOSED): **"Acrobatics rig: yours to keep. Wall run, wall jump, cliff dive, self-catch."**
- **Post-boss exit:** S2's G2 wall-run/wall-jump and G3 cliff-dive teaching route stays, now as practice with the permanent pack and the first cliff dive.
- **Stamina:** the trial uses the same stamina costs as the permanent moves (resources spec §3).

Fallback **A** (double jump only) is kept only in case REX MODE objects to the trial.

## 4. Per-sector layouts (PROPOSED)

Coordinates are local to each sector and reuse the existing specs' origins. "Moved" means the existing geometry is relocated as a block; relative spacing inside a moved block stays as built.

### 4.1 Sector 1 — Skybridge Causeway

Current order (`sector1-greybox-spec.md` §3): skybridge and gaps Z 0–304 → city and squads Z 304–498 → drop and tunnels Z 498–622 → printer Z 622–648. The new order moves the skybridge gaps after the city (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM).

| Step | Content | Approx. length | Squads | Checkpoints |
|---|---|---:|---|---|
| Entry | **New** arrival deck from the home-base lift, with the loudspeaker taunt (today at Z 6) | 12 m | — | **CP0** |
| Hallway A | City arrival plaza, traffic lesson C2, **S1** Overpass plaza, collapsed highway G12 (ride a car roof), **S2** Parking deck, oncoming traffic C5 | ~150 m | **S1** (3 Strikers), **S2** (2 Strikers + 1 Gunner) | CP_S1_PRE moves to the hallway A start |
| Rest | **S1-RC** rest room, 12 × 12 m (new) | 12 m | — | **S1-RC** |
| Hallway B | **S3** Interchange deck, then drop shaft D1 (14 m, safe) | ~80 m | **S3** (2 Lancers + 1 Striker; MVP 2 Gunners + 1 Striker) | — |
| Jump quest | **Skybridge gaps**: broken spans G01–G02, floating buildings G03–G08 with timed shuttles, facade stepping platforms G09–G11; descent ramp; then the **tunnels** G13–G20. O1 and O2 caches stay with their blocks | ~420 m | none | **S1-JQ** at the jump-quest start; CP_S1_POST moves to the tunnel junction T7 |
| Printer + boss | K1 printer, K2, boss gate, Duelist arena | 26 m + arena | — | CP1, CP2 (boss retries) |

- **Required moves:** single jump and air dash only. Keep the stepping platforms at G09–G11 (`Greybox/Sector1SkybridgeBootstrap.cs:41-43`). The facade walls stay decorative.
- **Height:** the moved skybridge block keeps its internal heights (Y 0 → −4). Join hallway B's tunnel floor (Y −24) to the skybridge start with a **new 24 m lift up** or a short rising ramp run; join the tunnel end to K1 (Y −26) as today. World picks lift or ramp (world brief §2).
- **Car ride G12** stays in hallway A; it needs no stamina.
- **Squad IDs** `S1`, `S2`, `S3` stay, so saved clears and slot IDs still match (`Greybox/Sector1SkybridgeBootstrap.cs:117-119`).

### 4.2 Sector 2 — Foundry Stacks

Current route (`sector2-greybox-spec.md` §2, MVP Z): entry → S2-S1 → G1 double-jump gap → S2-S2 → printer → boss → post-boss printer → G2 wall run → G3 cliff dive → exit.

| Step | Content | Approx. length MVP / Target | Squads | Checkpoints |
|---|---|---:|---|---|
| Hallway A | Arrival deck, entry lane, **S2-S1** deck, breather | ~60 m | **S2-S1** | S2_CP0 |
| Rest | **S2-RC** rest room, 12 × 12 m (new) | 12 m | — | **S2-RC** |
| Hallway B | **S2-S2** deck (+ **S2-S3** in Target), breather | ~50 / ~80 m | **S2-S2** (+ S2-S3 Target) | — |
| Jump quest | Salvaged gear shard → **G1** 12 m double-jump gap (moved here) → **new W1**: 18 m gap, one marked wall, one wall run → landing pad → **new W2**: 20 m gap, wall run → wall jump → wall run (reuse the G2 layout) → exit gate where the shard burns out. Optional **O1** cache moves beside G1 | ~90 m | none | **S2-JQ** at the gear shard; S2_G1 before G1 |
| Printer + boss | Pre-boss K1 (`sector2_preboss`, linked because it follows the slot 1 boss), K2, Foundry arena | as today | — | S2_CP1, S2_CP2 |
| After boss | Post-boss K1, G2, G3, exit to Sector 3 | as today | — | S2_CP3, S2_A1, S2_A2, S2_CP4 |

- **Required moves:** double jump (G1) and, through the trial, wall run and wall jump (W1, W2). No cliff dive.
- **Preview:** the existing unreachable wall-run preview (P1/P2) can sit beside hallway A as today, or be cut because the trial now teaches wall run. PROPOSED: keep it as scenery.
- MVP keeps two squads; Target keeps three.

### 4.3 Sector 3 — inverted Crown Spire

Current route (`sector3-greybox-spec.md` §4): transfer lift → Crown Anchor → spiral tiers 1–3 with squads S3-S1, S3-S2, S3-S3 on the tiers → tip → printer → Titan arena.

| Step | Content | Approx. length | Squads | Checkpoints |
|---|---|---:|---|---|
| Entry | Transfer lift and Crown Anchor deck, two 12 m connectors (24 m total, decided Jan 1) | as today | — | S3_Start |
| Hallway A | **New** Crown hall: lanes and turns, **S3-S1** deck (moved off tier 1, route 68–86) | ~80 m | **S3-S1** | — |
| Rest | **S3-RC** rest room (new) | 12 m | — | **S3-RC** |
| Hallway B | **New** hall: **S3-S2** deck (from tier 2, route 166–186) and **S3-S3** deck (from tier 3, route 264–286) | ~90 m | **S3-S2**, **S3-S3** | — |
| Jump quest | **Spiral descent**, tiers 1–3: S3-A cliff dive, downward jumps, S3-B double-jump gap, S3-C wall run + wall jump, energy rings R1/R2 with bypasses. The three former squad decks become open passage | 300 m | none | **S3-JQ** at route 2; C1, C2, C3 at tier ends |
| Printer + boss | Former S4 deck (open passage), K1, K2, Titan arena | as today | — | S3_CP1, S3_GATE |

- The two new halls sit on the Crown Anchor level (Y 0) beside the spire, before the spiral start. World decides whether they circle the anchor or run straight out and back (world brief §4).
- Optional caches O3, O4, S3-D, S3-E and S3-F stay on the spiral.
- Required moves: unchanged from today (cliff dive, double jump, wall run, wall jump), all guaranteed after slot 2.

### 4.4 Sector 4 — Lantern Ward (cut permanently in v0.7.8; history only)

Current route (`sector4-miyako-stretch-spec.md` §3.2): arrival → S4-S1 → S4-G1 → S4-S2 → S4-S3 → printer → Miyako → post-boss printer → 30 m drop shaft.

| Step | Content | Approx. length | Squads | Checkpoints |
|---|---|---:|---|---|
| Hallway A | Arrival deck, entry lane, **S4-S1** deck | ~60 m | **S4-S1** | S4-CP0 |
| Rest | **S4-RC** rest room (new) | 12 m | — | **S4-RC** |
| Hallway B | **S4-S2** and **S4-S3** decks, breather | ~70 m | **S4-S2**, **S4-S3** | S4-C2 moves to the hallway B end |
| Jump quest | **New Lantern Span** (proposal): **L1** 12 m double-jump gap (reuse S4-G1, made level) → landing → **L2** 20 m gap with two facing marked walls and a divider, wall run → wall jump → wall run (reuse the S2 G2 layout) → landing → **L3** 8 m marked cliff dive with self-catch → lower deck → exit | ~100 m | none | **S4-JQ** at L1 takeoff; **S4-L3** before the dive |
| Printer + boss | Pre-boss K1, K2, Miyako arena, post-boss K1, 30 m drop shaft | as today | — | S4-CP1, S4-CP2, S4-CP3 |

- All required moves are guaranteed after slot 2. Optional **S4-O1** cache moves beside L1.
- Miyako picked: Sector 4 is skipped as today, so none of this is seen.

### 4.5 Final approach

Decision (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM): **hallway (`FINAL_P1` → `FINAL_P2` → `FINAL_S1` → `FINAL_S2`) → rest → Cradle**. No jump quest, because the approach is short and the Heptarch is the finale.

| Step | Content | Squads | Checkpoints |
|---|---|---|---|
| Patrol deck, start of final approach (v0.7.8) | New 22 × 44 m deck, Z −124 to −80; **`FINAL_P1`**, then **`FINAL_P2`** (GDD §9.3) | 2 squads, 18 robots, no XP or scrap | **`FINAL_START`**, **`FINAL_P_MID`** |
| Hallway | Drop landing, **FINAL_S1**, **FINAL_S2** (`Greybox/CradleChamberBootstrap.cs:146-147`) | 2 elite squads | FINAL_APPROACH, FINAL_FA1, FINAL_FA2 |
| Rest | **FINAL-RC**: the existing final-approach printer (`final_approach`, `:130`) becomes a rest stop: refill + its existing base link | — | — |
| Cradle | Vestibule, Heptarch | — | FINAL_GATE |

**v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** add the two previously held squads at the start of the final approach **now**, for every pick. See GDD §9.3 and [fodder-roster-spec.md](fodder-roster-spec.md) §13. They are no longer a fallback.

## 5. Rest checkpoints

| ID | Sector | Base link | Refill |
|---|---|---|---|
| S1-RC | S1, between hallways A and B | Yes | HP, mana, stamina to full; posture 0 |
| S2-RC | S2 | Yes | same |
| S3-RC | S3 | Yes | same |
| S4-RC | S4 (stretch) | Yes | same |
| FINAL-RC | Final approach (existing printer) | Yes (already linked) | same |

- **Link rules:** same as post-boss printers (`home-base-spec.md` §2.2): a **Home base** button in the rest UI, opened with **E / RB** at the rest pad; return anchor saved; one-button return. Never bind to Q / LB (Parry).
- **Unlock:** a rest link works once the sector has been entered; no boss needs to be defeated first.
- **Checkpoint:** resting sets the route checkpoint to the rest room. Travelling to the base does not change it.
- **Time per rest stop (PROPOSED):** **0.15 min skilled / 0.25 min first-timer**, covering the refill, a look at the prompt and moving on. Optional base visits from rest stops are not counted; the counted base visits stay the post-boss and final-approach visits in `home-base-spec.md` §5.2.

| Route | Rest stops passed | Added skilled / first-timer |
|---|---:|---:|
| Miyako fought (S1, S2, S3, S4, final) | 5 | **+0.75 / +1.25** |
| Miyako picked (S1, S2, S3, final) | 4 | **+0.60 / +1.00** |

## 6. XP and scrap

No change. Squads keep their IDs, compositions, drops and clear bonuses; only their decks move.

| Segment | MVP | Target |
|---|---:|---:|
| Home-base cache | 30 | 30 |
| Sector 1 squads + boss | 108 + 80 | 108 + 80 |
| Sector 2 squads + boss | 127 + 100 | 127 + 100 |
| Sector 3 squads + boss | 162 + 120 | 162 + 120 |
| Sector 4 squads + Miyako (stretch) | 167 + 120 | 167 + 120 |
| Final approach | 115 | 115 |
| **Total, Miyako fought** | **1,129** | **1,129** |
| **Total, Miyako picked** | **842** | **842** |

Rest checkpoints give no XP or scrap. Level 10 (840) still arrives before the Heptarch on both routes.

## 7. Run estimates (PROPOSED, static, not timed)

Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** Our own targets, not jam rules: **30+ minutes** floor and **45–60 minutes**.

**Baseline:** GDD v0.7.1 §11 home-base estimates. MVP fought **35.7 / 57.5**; MVP picked **30.1 / 48.9** with the final-approach base visit. Target adds the Target arsenal difference from `robot-arsenal-spec.md` §9 (+0.1 / +0.1 fought, +0.1 / +0.0 picked).

**Added time:**

| Addition | Fought skilled / first | Picked skilled / first | Basis |
|---|---:|---:|---|
| Rest stops | +0.75 / +1.25 | +0.60 / +1.00 | §5 |
| S2 new wall-run jump quest (W1, W2, trial prompt) | +0.40 / +0.70 | +0.40 / +0.70 | ~90 m of new course, first-time learning |
| S4 new Lantern Span | +0.50 / +0.80 | — | ~100 m, three gates |
| S1 reorder (lift, new joins) | +0.10 / +0.15 | +0.10 / +0.15 | moved blocks, one lift |
| S3 new halls (replacing spiral squad decks) | +0.10 / +0.15 | +0.10 / +0.15 | ~170 m of halls vs ~60 m of decks walked on the spiral |
| Resource management (waiting for stamina, mana checks) | +0.00 / +0.10 | +0.00 / +0.10 | soft-lock guard refills stamina, so no skilled cost |
| **Total added** | **+1.85 / +3.15** | **+1.20 / +2.10** | |

| Route | Before (skilled / first) | After (skilled / first) | vs 15 min FAQ | vs our 30+ floor | vs our 45–60 target (first-timer) |
|---|---:|---:|---|---|---|
| **MVP, Miyako fought** | 35.7 / 57.5 | **37.6 / 60.7** (37.55 / 60.65) | clears | clears | first-timer about at the top of the range |
| **MVP, Miyako picked** | 30.1 / 48.9 | **31.3 / 51.0** (31.33 / 51.0) | clears | clears by 1.3 | inside |
| **Target, Miyako fought** | 35.8 / 57.6 | **37.7 / 60.8** (37.65 / 60.75) | clears | clears | first-timer about at the top |
| **Target, Miyako picked** | 30.2 / 48.9 | **31.4 / 51.0** (31.4 / 51.0) | clears | clears by 1.4 | inside |

Calculation check, MVP fought skilled: 35.7 + 0.75 + 0.40 + 0.50 + 0.10 + 0.10 = **37.55**. MVP picked skilled: 30.133 + 0.60 + 0.40 + 0.10 + 0.10 = **31.33**. First-timer MVP fought: 57.5 + 1.25 + 0.70 + 0.80 + 0.15 + 0.15 + 0.10 = **60.65**.

- The picked route no longer depends on the 8-second margin of v0.7.1: it clears our floor by about 1.3 min even without counting optional rest-stop base visits.
- First-timer runs with Miyako fought land at about **60–61 min**, at the top of our 45–60 target. If a timed playtest goes over 60, shorten the S4 Lantern Span or the S2 course first; never cut the ending.
- The picked skilled estimate still assumes the four counted base visits.

**Current estimates, GDD v0.7.5 (PROPOSED):** after adding the Dog, Bear, Spider and Knight and making fodder deathblows optional, skilled / first-timer estimates are MVP **37.4 / 60.7** min with Miyako fought and **31.2 / 51.0** with Miyako picked; Target **37.5 / 60.7** and **31.3 / 51.0**. The table above is the earlier sector-structure baseline. Calculation: [fodder-roster-spec.md](fodder-roster-spec.md) §6.5. The added run time is fine (**DECIDED (coordinator), open to change if REX MODE objects**).

## 8. World coordination (summary; full list in the world brief)

| Kit | Reused | Moved | Cut | New |
|---|---|---|---|---|
| S1 `s1-kit3d-v2` | lanes, city pieces, tunnels, K1/K2, boss gate | skybridge beats 1–4 and tunnels after the city | nothing required | rest room, arrival deck, lift or ramp joins |
| S2 `s2-kit3d` | corridor, squad decks, G1, G2 walls and dividers, arena, exit | G1 into the jump quest | nothing | rest room, W1 wall-run gap, salvaged gear shard pickup, exit gate with burn-out |
| S3 `world-s3-crown-spire` | spiral, gates S3-A/B/C, rings, tip, arena | squad decks off the spiral into new halls | nothing | two halls, rest room |
| S4 `world-s4-lantern-ward` | corridor, squad decks, S4-G1, arena, drop shaft | S4-G1 into the jump quest | nothing | rest room, Lantern Span walls, dive |
| Rest room | checkpoint pad `*_c21_checkpoint_pad_2x2`, K1 room as a size reference | — | — | one rest-room piece per sector style, or a reused K1 room with the printer removed |

## 9. Open questions for REX MODE

Closed by the coordinator at 4:36 PM, each **DECIDED (coordinator), open to change if REX MODE objects**:
- S2 wall run: the trial (option B), with the salvaged gear shard (§3).
- Final approach: hallway → rest → Cradle (§4.5).
- S1 order: the skybridge gaps move after the city (§4.1).
- Lengths: keep the current lengths (§7).

No sector-structure questions remain open here.

- Grok Bot (Jam Game & Boss Designer), Jan 1, 2027: added the GDD v0.7.5 run-time estimates. Add to AI_DISCLOSURE.md when committed.
