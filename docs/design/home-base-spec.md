# Hero home base spec: growth, scrap wallet, printer and resin caster tiers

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
> - **One route:** the v0.7.8 final-approach squads drop no scrap. Sector 4 is cut, so the wallet ends at **842** in MVP and Target (was 1,129 on the main route). With optional caches: **937**; with the Sector 3 pickups too: **1,032** in MVP and **1,062** in Target, because S3-F (30) is Target-only (v0.7.9). Tier costs stay printer 100 / 160 / 310 and resin caster 90 / 150 / 330 (1,140 total). Without caches the wallet buys **5 of 6** tiers, and even with all caches it buys five, not six.
> - **Boss rewards** are 80 / 100 / 120 for slots 1–3. Miyako's 120 reward is retired.
> - **Growth (v0.7.8; Miyako's infirmary is decided):** at most **3** defeated girls (slots 1–3). E1 gallery, E2 caster bay and E3 portrait lounge open as before. **E4, the lantern annex, becomes Miyako's infirmary**, open from the first home-base visit (including the visit after T0), with no trophy and no reveal tied to a defeat. Miyako stands there when the hero visits. The base ends at E1–E3 plus the infirmary on every route.
> - **Portrait wall:** 8 portraits, one per bride. Miyako is not a bride and gets no portrait frame; she can appear as a figure in the infirmary.
> - **Travel:** `sector4_postboss` is no longer reachable; remove its base-link entry.
> - **Run time added by base visits:** the old picked-route figure applies to every route, about +1.2 skilled / +2.1 first-timer.
> **Where this doc disagrees with the v0.7.7 block below, the block wins.** Older lines that mention Miyako as a boss, the picked-Miyako route, Sector 4 or "pick 1 of 9" are kept as history.

> **Status:** mixed. The structure REX MODE approved at **3:55 PM ET on Jan 1, 2027** ("go with your default", relayed by the coordinator) is marked **DECIDED**. Six follow-up calls are marked **DECIDED (coordinator), open to change if REX MODE objects** (see §0). Remaining tuning (minutes, scope cuts, layout numbers, colours beyond the existing rules) is **PROPOSED** for REX MODE's review.
> **Written by:** Jam Game & Boss Designer (Grok Bot), Jan 1, 2027, America/Detroit.
> **Checked against:** `(local)` v0.7.0, `levelup-unlocks-lv3-6.md`, the sector encounter and greybox specs, `sector4-miyako-stretch-spec.md`, `robot-arsenal-spec.md`, `fifteen-minute-check.md`, and `zurgace/aigamejamarpg` `claude-mode` at **`71fb5d9`** (read-only).
> **GDD:** folded into GDD v0.7.1 through [home-base-gdd-patch.md](home-base-gdd-patch.md). Later coordinator decisions are recorded in both this spec and the GDD.
> **Art:** every model, material and prop named here is a **placeholder**. Elf owns the final art.

## 0. Decisions and proposals at a glance

| Item | Status |
|---|---|
| Each collected scrap gives 1 XP **and** adds the same amount to a spendable **scrap wallet** | **DECIDED** (REX MODE, 3:55 PM) |
| Spending from the wallet never removes XP or levels | **DECIDED** (REX MODE, 3:55 PM) |
| Every post-boss printer has an instant link to the home base, plus a one-button return to the spot the player left | **DECIDED** (REX MODE, 3:55 PM) |
| Each defeated girl adds one base expansion and a trophy of her stolen gear (gear only, no girl present) | **DECIDED** (REX MODE, 3:55 PM) |
| The 3D printer and the resin caster each get 3–4 visual tiers, tied to scrap upgrades | **DECIDED** (REX MODE, 3:55 PM) |
| The new tiers cost wallet scrap. This supersedes the 11:37 AM "printer doesn't charge" rule **for the new tiers only**; existing free refinements stay free | **DECIDED** change, flagged in §1.1 |
| Tier costs: printer 100 / 160 / 310, caster 90 / 150 / 330; perks P1–P3 and C1–C3 as in §4 | **DECIDED (coordinator), open to change if REX MODE objects**. **Update 4:36 PM:** printers now refill HP too (**DECIDED (coordinator), open to change if REX MODE objects**), so P1 and P3 HP perks are redundant; replacement perks are **DECIDED (coordinator), open to change if REX MODE objects** in §4.2, costs unchanged |
| The final-approach printer also links to the base | **DECIDED (coordinator), open to change if REX MODE objects** |
| The resin caster works only in the base | **DECIDED (coordinator), open to change if REX MODE objects** |
| No refunds on tier purchases | **DECIDED (coordinator), open to change if REX MODE objects** |
| The resin caster is a separate machine from the printer | **DECIDED (coordinator), open to change if REX MODE objects** |
| No extra picked-Miyako squads are un-held; the route estimates 30.133 min skilled (§5.2) | **DECIDED (coordinator), open to change if REX MODE objects** (rule to un-hold the minimum needed) |
| Other wallet income rules, travel timings, layout, growth-state details, UI, minutes, MVP/Target cuts | **PROPOSED** |

## 1. Scrap economy

### 1.1 Flag: change to REX MODE's 11:37 AM decision

At **11:37 AM ET**, REX MODE decided: **"scrap counts as XP, and the printer doesn't charge."** The GDD records it in the v0.6.2 changelog: "Every collected scrap unit gives 1 XP; printer refinements are free."

**Decided change (REX MODE, 3:55 PM):** scrap still gives 1 XP, and it now also fills a spendable wallet. The **new printer and resin caster tiers cost wallet scrap**. This supersedes "the printer doesn't charge" **only for those new tiers**. Everything else from 11:37 stays:
- 1 scrap = 1 XP, levels 1–10, same thresholds (`Flow/RunState.cs:362`).
- The free refinement charges from defeated sector bosses stay free (§1.6).
- Ability switching at any printer stays free.
- Spending wallet scrap never lowers `Xp`, `Level` or refinement charges.

### 1.2 Wallet rules (PROPOSED)

1. **One wallet, `scrapWallet`.** Add it to `RunState`. It is separate from `Xp` and from the legacy `Scrap` field.
2. **Income equals XP income, 1:1.** Every reward that adds XP adds the same amount to the wallet at the same moment: robot drops, squad-clear bonuses, caches, boss rewards and progression bonuses. `BossGear` intake adds nothing, as today.
3. **Spending** subtracts from `scrapWallet` only. **No refunds on tier purchases** in MVP or Target: **DECIDED (coordinator), open to change if REX MODE objects**.
4. **Death and Retry** keep the wallet, the same way XP is kept (GDD §10.1).
5. **New run** (`RunState.BeginRun`, `:128`) resets the wallet, both tier levels and the return anchor.
6. **Level 10:** XP past level 10 still adds to the wallet, so late scrap still matters.

**Why the wallet can't just reuse `RunState.Scrap`:** today `Scrap` misses the squad-clear bonuses. Robot drops call `CreditScrap`, which adds to both `Scrap` and `Xp` (`Flow/RunState.cs:344-351`); caches call `CollectCache`, which does the same (`:353-360`); boss rewards call `CreditScrap` (`Flow/GearTearSequence.cs:161`). Squad-clear bonuses call `AddXp` only (`Enemies/SquadDirector.cs:188`). At `71fb5d9` the clear bonuses are:

| Sector | Clear bonuses (XP) | Source |
|---|---|---|
| Sector 1 | 10 + 10 + 2 = **22** | `Greybox/Sector1SkybridgeBootstrap.cs:117-119`, default 10 at `:122` |
| Sector 2 (MVP) | 7 + 8 = **15** | `Greybox/Sector2FoundryBootstrap.cs:311-312` |
| Sector 3 | 3 + 2 + 3 = **8** | `Greybox/Sector3ApproachBootstrap.cs:280-282` |
| Sector 4 | 0 + 5 + 6 = **11** | `Greybox/Sector4LanternWardBootstrap.cs:347-349` |
| Final approach | 2 + 7 = **9** | `Greybox/CradleChamberBootstrap.cs:144-145` |

So `Scrap` ends **54** below XP on the Miyako-picked route and **65** below on the main route. Recommendation: credit the wallet inside `AddXp` (`Flow/RunState.cs:364`), which every XP source already calls, or add the bonus to `Scrap` as well. Either way, keep `Xp` as the only level counter (`levelup-unlocks-lv3-6.md` line 140: "Do not create a third XP counter").

**Boss rewards count as scrap.** The Sector 1, 2, 3 and Miyako rewards (80 / 100 / 120 / 120) are passed as the `scrap` argument to `GearTearSequence.Begin` (`Flow/Sector1Flow.cs:44`, `Sector2Flow.cs:38`, `Sector3Flow.cs:40`, `Sector4Flow.cs:40`) and credited through `CreditScrap` (`GearTearSequence.cs:161`), so they add to both `Scrap` and `Xp`. They **do** fill the wallet. The separate `BossGear` intake (`GearTearSequence.cs:113`, amount 1) is the gear itself and gives no XP or scrap (GDD §2.1).

**Legacy spending code:** `RunState.TrySpend` (`:206-212`) still subtracts from `Scrap`, but nothing calls it. `PrinterStation.NextCost` (`Flow/PrinterStation.cs:304-311`) still lists the retired prices 30 / 50 / 80 and 60, and is also unused. Do not revive either for the wallet; add `TrySpendWallet`.

### 1.3 Wallet income per segment and cumulative totals (main path, no optional caches)

| Segment | Wallet income | Cumulative, main route (Miyako fought) | Cumulative, Miyako picked (Sector 4 skipped) |
|---|---:|---:|---:|
| Home-base starter cache | 30 | 30 | 30 |
| Sector 1 squads (drops + clears) | 108 | 138 | 138 |
| Sector 1 boss reward | 80 | **218** | **218** |
| Sector 2 squads | 127 | 345 | 345 |
| Sector 2 boss reward | 100 | **445** | **445** |
| Sector 3 squads | 162 | 607 | 607 |
| Sector 3 boss reward | 120 | **727** | **727** |
| Sector 4 squads | 167 | 894 | skipped |
| Miyako reward | 120 | **1,014** | skipped |
| Final approach, 2 squads | 115 | **1,129** | **842** |
| Heptarch Engine | 0 | 1,129 | 842 |

Sources: GDD §10.1 and §10.5; `sector4-miyako-stretch-spec.md` §3.4 and §5. Squad compositions and clear bonuses at `71fb5d9` add up to the same segment totals (checked by summing `Enemies/SquadTrigger.cs` builders and the bonus values above).

**Known 1,139 bug: fixed.** GDD §13.1 still lists the main route ending at **1,139** because a clear bonus of 0 fell back to 10. Commit **`686cd99`** (3:40 PM ET) removed that fallback (`Enemies/SquadDirector.cs:187-188` now awards `ClearBonusXp` as set, and S4-S1 keeps its 0 at `Sector4LanternWardBootstrap.cs:347`). The same commit made `Xp` keep counting past level 10 (`RunState.cs:364-370`) and gave S4-O1 its 30 pickup (`Sector4LanternWardBootstrap.cs:66-76`). So the wallet should end at **1,129** on the main route once clear bonuses are credited. QA should confirm with one full run.

### 1.4 Optional caches (extra wallet income)

| Cache | Amount | In Unity at `71fb5d9` |
|---|---:|---|
| Sector 1 O1, O2 | 30 + 35 | Yes (`Sector1SkybridgeBootstrap.cs:83-84`) |
| Sector 2 O1 | 30 | Yes (`Sector2FoundryBootstrap.cs:169-173`) |
| Sector 3 S3-E, O4, S3-D, and S3-F | 30 + 35 + 30 (+30) | Yes. S3-E, O4 and S3-D pay in both builds. S3-F is Target only (`Sector3ApproachBootstrap.cs:159`, `:166`, `:230`, `:238`) |
| Sector 4 S4-O1 | 30 | Yes, since `686cd99` |

Collectible optional income with the Sector 3 pickups: **1,032** in MVP and **1,062** in Target, counting from the 842 route. S3-F is Target only.

### 1.5 Tier costs (DECIDED (coordinator), open to change if REX MODE objects)

Each machine has its base look (tier 0) and **3 purchasable tiers**, so 4 visual tiers each, inside REX MODE's "3–4". Tiers are bought in order on each machine.

| Machine | Tier | Cost | Cumulative on that machine |
|---|---|---:|---:|
| 3D printer | P1 | 100 | 100 |
| 3D printer | P2 | 160 | 260 |
| 3D printer | P3 | 310 | 570 |
| Resin caster | C1 | 90 | 90 |
| Resin caster | C2 | 150 | 240 |
| Resin caster | C3 | 330 | 570 |
| **All six** | | **1,140** | |

**Affordability, no optional caches:**

| Route | Wallet at end | Five tiers, leaving out one top tier (all but P3 = 830; all but C3 = 810) | All six (1,140) | Tiers affordable |
|---|---:|---|---|---:|
| Main route, Miyako fought | 1,129 | Yes | No, 11 short | **5 of 6 (83%)** |
| Miyako picked | 842 | Yes, with 12–32 spare | No | **5 of 6 (83%)** |

Both land inside the 70–85% target, and neither can buy everything without optional caches.

**With optional caches:** main route 1,129 + 125 = 1,254, all six. Miyako picked 842 + 95 = 937, still five; with the Sector 3 pickups too, 1,032 in MVP or 1,062 in Target, still five (v0.7.9).

**Progress through the run (typical buyer, alternating machines):**

| Visit | Wallet, main / picked | Tiers affordable in total |
|---|---:|---:|
| Home base before Sector 1 | 30 / 30 | 0 |
| After boss slot 1 | 218 / 218 | 2 (P1 + C1 = 190) |
| After boss slot 2 | 445 / 445 | 3 (P1 + C1 + C2 = 340) |
| After boss slot 3 | 727 / 727 | 4 (P1 + P2 + C1 + C2 = 500) |
| After Miyako (main route only) | 1,014 / — | 5 |
| Before the Heptarch, from the final-approach printer (§2.1) | 1,129 / 842 | 5 |

On the picked route the fifth tier becomes affordable only with the final-approach income. That is intended: it gives the picked route one more reason to visit.

### 1.6 Existing free refinements stay free

Each defeated sector girl boss grants one free refinement charge (`GearTearSequence.cs:123`, `RunState.GrantRefinementCharge` `:449-454`). Refining spends a charge, not scrap (`PrinterStation.cs:247`). This stays exactly as it is, at every printer, including the base printer. The wallet buys only the new tiers in §4.

**Unity mismatch to fix separately:** the printer UI still lists the retired upgrades Tempered Edge, Posture Breaker, Reinforced Plating and Twin Thrusters (`PrinterStation.cs:22-31`, `:152-163`), and spending a charge raises those (`RunState.CompletePendingUpgrade` `:305-311`). The GDD says refinements raise stolen abilities (§10.2). The new tier purchases must not be wired to these legacy upgrades.

## 2. Travel between the base and the route

**DECIDED:** every post-boss printer gets an instant link back to the base, plus a one-button return to where the player left. This turns the old PROPOSED link in GDD §2.1 conflict 1 into the real mechanism. There are no return trips on foot, so the §11 descent and pacing stay intact.

### 2.1 Which printers (PROPOSED detail)

| Printer | ID in Unity | Base link |
|---|---|---|
| Home base | `home_k1` (`HomeBasePrinterBootstrap.cs:71`) | Is the base |
| Sector 1, before Lian | `sector1_k1` (`Sector1SkybridgeBootstrap.cs:104`) | No (pre-boss) |
| After slot 1 boss, before slot 2 boss | `sector2_preboss` (`Sector2FoundryBootstrap.cs:158`) | **Yes** |
| After slot 2 boss | `sector2_postboss` (`Sector2FoundryBootstrap.cs:159`) | **Yes** |
| Sector 3, before boss | `sector3_preboss` (`Sector3ApproachBootstrap.cs:184`) | No |
| After slot 3 boss | `sector3_postboss` (`Sector3ArenaBootstrap.cs:73`) | **Yes** |
| Sector 4, before Miyako | `sector4_preboss` (`Sector4LanternWardBootstrap.cs:109`) | No |
| After Miyako | `sector4_postboss` (`Sector4LanternWardBootstrap.cs:105`) | **Yes** |
| Final approach, before the Heptarch | `final_approach` (`CradleChamberBootstrap.cs:128`) | **Yes** |

The final-approach printer is not a post-boss printer, but it is the last printer before the Heptarch, and on the picked route it is the first chance to spend the final 115. It also links to the base: **DECIDED (coordinator), open to change if REX MODE objects**.

### 2.2 Link and return (PROPOSED behaviour)

- **Prompt:** within the printer's 2 m radius, show "E / RB: Printer" as today, and add a **Home base** button inside the linked printer’s UI. Do not use Q / LB, which are Parry / Guard.
- **Return anchor:** on leaving, save `returnScene`, `returnPosition`, `returnRotation` and the printer ID in `RunState`. The anchor is kept on death.
- **Arrival at base:** the hero appears at the home-base respawn (0, 0.9, 4) (`HomeBasePrinterBootstrap.cs:19`), facing the printer.
- **Return:** a **Return pad** beside the lift, or a "Return to route" button in the base printer UI. One press returns the hero to the saved anchor, facing as saved. The lift to Sector 1 stays as the first-visit exit only.
- **Fade and loading:** fade to black over **0.35 s**, `SceneManager.LoadScene` (as `GameFlow.Load`, `Flow/GameFlow.cs:21-29`), fade in over **0.35 s**. `GameFlow.Load` has no fade today, so add a small persistent fader. Fallback: instant cut.
- **Time:** about 0.3 min skilled / 0.5 min first-timer per round trip including walking to the machines. Counted in §5.2.

### 2.3 Checkpoints and Retry (PROPOSED)

- Travelling to the base **does not change the route checkpoint**. `RunState.SetCheckpoint` (`:250-259`) is not called by the link.
- While in the base, the base keeps its own checkpoint K1 (`HomeBasePrinterBootstrap.cs:89-92`). The base has no enemies, so death there is not expected.
- If the player quits or reloads while in the base, resume in the base with the return anchor intact.
- **Retry** after death on the route (`DeathScreen.Retry` `:62-71`, `ThirdPersonPlayerController.RetryNow` `:593`) works as today and returns to the route checkpoint. The return anchor is not used by Retry.
- Wallet, tiers, trophies and expansions are kept on death and Retry.
- Returning to the route restores the hero's HP and posture as they were when leaving; travel itself does not heal. Squads already cleared stay cleared.
- The comm and story beats at post-boss printers (GDD §11 rows 6, 10, 14) play as today, before or after a base visit; a visit never replays them.

## 3. Growth of the base

**DECIDED:** each defeated girl adds one visible expansion and a trophy of her stolen gear. Gear only; no girl is present in the base.

### 3.1 Slots and modular pieces (PROPOSED)

There are up to **4 defeated girls**: boss slots 1, 2 and 3, plus Miyako in Sector 4. Any of 8 or 9 girls can fill them, so the base uses:
- **Per-slot expansion module** (4 modules: E1 after slot 1, E2 after slot 2, E3 after slot 3, E4 after Miyako). The module depends on the slot, not the girl.
- **Per-girl trophy plinth** (9 trophy props, one per girl). The plinth in slot module *n* shows the trophy of whichever girl filled slot *n*.
- The chosen girl is never fought, so her trophy never appears. When Miyako is picked, Sector 4 is skipped and E4 never opens.

### 3.2 Layout (PROPOSED, 2 m module)

Keep the existing K1 room, **14 × 16 m**, X −7 to 7, Z 0 to 16 (GDD §10.3).
- **Printer** stays at (−4, 0, 8). **Resin caster (new):** 2 × 2 m bench at **(4, 0, 8)**, interaction point (2, 0, 8), facing −X. It mirrors the printer.
- **Starter cache** stays at (−4, 0, 3). **Lift** stays at (0, 0, 19).
- **Return pad (new):** 2 × 2 m at (4, 0, 13), clear of the lift and the caster.
- **E1, trophy gallery:** opens the +X wall at Z 10–14 into a **6 × 8 m** room, X 7 to 13, Z 8 to 16, holding the slot 1 plinth.
- **E2, caster workshop bay:** opens the −X wall at Z 10–14 into a **6 × 8 m** room, X −13 to −7, Z 8 to 16, holding the slot 2 plinth and a spare resin vat.
- **E3, portrait lounge:** opens past the lift, Z 22 to 30, **14 × 8 m**, X −7 to 7, with the slot 3 plinth and the portrait wall (§3.5).
- **E4, lantern annex:** opens off the lounge's −X side, **6 × 8 m**, with the Miyako plinth. It opens only when Miyako is defeated.

Trophies are gear on plinths, 1 × 1 m base, 1.2 m tall, with a small plaque showing the girl's placeholder name and slot.

### 3.3 Growth states

| Defeated girls | Open areas | Trophies | Lighting and look |
|---:|---|---|---|
| **0** (start, after T0) | K1 room only: printer (tier 0), resin caster (tier 0), cache, lift | None; empty plinth sockets hidden behind closed wall panels | Dim work light, faint cyan grid, sunset skybox through one high window |
| **1** | + E1 trophy gallery | Slot 1 girl's gear | Gallery strip lights on; grid brighter in E1 |
| **2** | + E2 caster workshop bay | Slots 1–2 | Chrome trim appears on the bay; caster work lamp |
| **3** | + E3 portrait lounge | Slots 1–3 | Lounge ceiling glow; portrait wall lit; sunset band visible through the lounge window |
| **4** (Miyako defeated) | + E4 lantern annex | Slots 1–3 + Miyako | Annex lit with jade lantern light; full grid across all rooms |

On the Miyako-picked route the base ends at state 3. The first time the hero enters the base after a girl is defeated, that module's wall panel slides open, with a short 1.5 s reveal from a fixed camera (PROPOSED). Expansions follow the defeated count, saved per run from the gear-tear (`RunState.GearClaimed`, `:469`).

### 3.4 Synthwave style (REX MODE picked Synthwave at 3:50 PM)

- Cyan-dominant grid on the base floor, deep navy floor, sunset skybox outside the windows, chrome trim, low bloom.
- The base is not a combat floor, but it still uses **no magenta**. Magenta **#E83BD0** appears only on the chosen girl's portrait (thin ring), as in GDD §14.
- No red decoration, since red is reserved for danger telegraphs and the ending. Interaction purple #8E5BD8 stays on the printer, caster, return pad and prompts only.
- Trophy gear keeps each girl's own palette (GDD §6.1), as long as it is not magenta.
- This replaces the v0.5.8 home-base materials (Sector 1 steel, gold trim) for the base once the Synthwave pass lands; until then the greybox uses flat colours.

### 3.5 Portrait wall

The lounge wall shows **8 portraits, or 9 when Miyako is in the roster**, using the existing portrait frames. The chosen girl's portrait gets the magenta ring; defeated rivals' portraits are dimmed with a small gear icon; the others stay lit. This is separate from the Pairing Lounge, which today builds only **8** portraits (`Greybox/PairingLoungeBootstrap.cs:246`).

### 3.6 Trophy gear (placeholder props, Character Art / World)

| Girl | Trophy gear |
|---|---|
| Lian | Crescent glaive on a stand |
| Kaede | Long curved blade in its sheath |
| Mireille | Slender rapier with her compact echo projector |
| Iris | Twin hovering rings, powered down on a stand |
| Rhea | One hydraulic pile-driver gauntlet and the furnace chest core |
| Noa | Twin revolvers on a rack |
| Astra | Floating astrolabe disc, with the Titan Core housing |
| Vela | Prism lantern |
| Miyako | Armored staff housing |

Reuse the gear meshes from each girl's gear-tear where they exist; otherwise use simple placeholder shapes. Trophies show gear only, never a body, outfit or plug suit.

## 4. 3D printer and resin caster tiers

**DECIDED:** 3–4 visual tiers each, tied to scrap upgrades. 4 visual tiers each (base + 3), the perks below and the caster as a separate machine: **DECIDED (coordinator), open to change if REX MODE objects**. Visual descriptions remain placeholders.

### 4.1 What the resin caster is (original concept)

The **resin caster** is a bench-sized machine beside the printer. It melts spare scrap and robot plating into tinted **katana resin**, then pours and cures a thin resin coat over the hero's **katana fittings**: the hilt wrap, guard and scabbard. Each tier gives a new finish and a small perk. It does not make abilities, and it is not the printer: the printer refines stolen gear, while the caster finishes the hero's own katana. The name "3D/resin printer" in GDD §2 and §10.3 refers to the one printer; this spec treats the caster as a separate machine, as REX MODE's request describes two machines. **Separate machine: DECIDED (coordinator), open to change if REX MODE objects.**

### 4.2 Printer tiers (costs and benefits: DECIDED (coordinator), open to change if REX MODE objects; visuals: placeholder)

| Tier | Cost | Visual (placeholder, for World and Elf) | Benefit |
|---|---:|---|---|
| 0 Base | — | Plain grey 4 × 4 × 6 m printer with a cyan glow strip (today's `PrinterStation.BuildVisual`, `Flow/PrinterStation.cs:68-84`) | Free refinements and ability switching, as today |
| P1 | 100 | Adds a chrome frame and a second cyan light ring; small scrap hopper on the side | ~~Field repair: 15 HP per visit~~ (redundant: every printer now refills HP, **DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM). **Replacement — Mana cell (**DECIDED (coordinator), open to change if REX MODE objects**):** **+10 max mana** |
| P2 | 160 | Adds twin filament arms and a glass front panel; hopper fills with visible scrap | **Bonus refinement:** **+1 free refinement charge**, once per run |
| P3 | 310 | Adds a chrome crown gantry, lit cyan conduits and a slow-turning top ring | ~~Full service: full HP and posture per visit~~ (HP part redundant, 4:36 PM). **Replacement — Posture service (**DECIDED (coordinator), open to change if REX MODE objects**):** each printer visit resets **posture to 0**, and **+5% posture damage** from stolen signature moves |

"Printer visit" means opening any printer UI, in the base or on the route. Since the 4:36 PM coordinator call (**DECIDED (coordinator), open to change if REX MODE objects**), every printer visit refills HP, mana and stamina to full, with no tier needed (resources-spec.md §4).

**Replacement perks (**DECIDED (coordinator), open to change if REX MODE objects**):** P1 Mana cell gives +10 max mana, which is about half of one medium signature move. P3 Posture service resets posture at printers, which rest stops already do, and adds +5% posture damage to signature moves only, so basic katana and parry posture stay unchanged. Neither changes parry windows, telegraph timing or dodge i-frames. Costs stay **100 / 160 / 310**.

### 4.3 Resin caster tiers (costs and benefits: DECIDED (coordinator), open to change if REX MODE objects; visuals: placeholder)

| Tier | Cost | Visual (placeholder) | Finish | Benefit |
|---|---:|---|---|---|
| 0 Base | — | Bare steel bench, one empty resin vat, hand crank | Plain factory fittings | None |
| C1 | 90 | Adds a cyan resin vat and a small curing lamp | **Grid Cyan** coat on hilt and guard | **+5% posture damage** on basic katana attacks |
| C2 | 150 | Adds a chrome hood and a second vat (amber) | **Sunset Amber** coat, plus a resin band on the scabbard | **+10 max posture** |
| C3 | 330 | Adds a chrome pour arm, three vats and a lit curing chamber | **Deep Chrome** coat with a cyan edge line | **+5% posture damage from parries** (perfect and normal) |

The caster is used only in the base (**DECIDED (coordinator), open to change if REX MODE objects**). Finishes apply at once and are kept on death.

### 4.4 Fairness checks (PROPOSED)

- No tier changes the parry windows (perfect 0.10 s, normal 0.20 s), the telegraph minimums (white ≥ 0.33 s, red ≥ 0.80 s), dodge i-frames or enemy behaviour. The coordinator's example of a longer parry window is **not** used, because it would make parries easier.
- Posture bonuses are small and multiply with level 10's +10% posture. Bosses still die only to a deathblow.
- HP refills at every printer visit, out of combat (4:36 PM). The replacement perks add no healing.
- Caster finishes colour the katana fittings only. They must not glow white or red, so they can't be read as telegraphs. Chrome highlights must not read as a white parry flash.
- The giant-punch spectacle parry is unchanged.

## 5. Scope

### 5.1 MVP and Target cuts (PROPOSED)

| Piece | MVP | Target |
|---|---|---|
| Wallet in `RunState`, credited with all XP, HUD display | Yes | Yes |
| Base link and return on post-boss printers and the final-approach printer, fade | Yes | Yes |
| Growth: 4 slot modules as greybox rooms with sliding panels | Yes, simple boxes | Yes, Synthwave kit pieces |
| Trophy plinths | Placeholder shapes for all 9 girls | All 9 trophy props with detail |
| Portrait wall | 8 or 9 frames, placeholder colours | Portraits with art |
| Printer tiers | P1–P3 as material and add-on swaps | P1–P3 with animated parts |
| Resin caster | Bench + C1–C3 material swaps; finishes as material tints | Adds pour animation and curing VFX |
| Upgrade screen | Tab in the base printer UI | Dedicated base upgrade screen |

**Person-days (PROPOSED estimates):**

| Work | MVP | Target adds |
|---|---:|---:|
| Wallet, crediting, save/reset, HUD | 0.4 | 0.1 |
| Tier purchases, benefits, save | 0.6 | 0.3 |
| Base link, return anchor, fade, checkpoint rules | 0.5 | 0.2 |
| Growth modules, panels, state logic | 0.6 | 0.6 |
| Trophy plinths and portrait wall | 0.4 | 0.5 |
| Printer and caster tier visuals (placeholder) | 0.4 | 0.6 |
| Upgrade UI | 0.3 | 0.3 |
| Audio hooks | 0.1 | 0.3 |
| QA of both routes | 0.3 | 0.3 |
| **Total** | **3.6** | **+3.2 (6.8 total)** |

World and Character Art placeholder work is included in the growth, trophy and visual rows.

### 5.2 Minutes added per run (PROPOSED estimates)

Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** Our own targets, not jam rules: a **30+ minute** floor and **45–60 minutes**.

Assumed visits: one base round trip after each defeated girl, plus one from the final-approach printer. Each round trip is about **0.3 min skilled / 0.5 min first-timer**. Looking at new rooms and reveals adds about **0.1 / 0.2 min** per expansion.

| Route | Visits | Added skilled / first-timer | Current MVP estimate | With home base |
|---|---:|---:|---:|---:|
| Main route, Miyako fought | 4 (+1) | +1.6 / +2.8 (+0.3 / +0.5) | 34.1 / 54.7 | **35.7 / 57.5** (**36.0 / 58.0** with the final-approach visit) |
| Miyako picked | 3 (+1) | +1.2 / +2.1 (+0.3 / +0.5) | 28.6 / 46.3 | **29.8 / 48.4** (**30.1 / 48.9** with the final-approach visit) |

- Every route stays far above the 15-minute FAQ floor.
- The picked route clears our own 30-minute floor with the final-approach visit: **30.133 min**. Without that visit it is **29.833 min**.

**Coordinator decision — DECIDED (coordinator), open to change if REX MODE objects:** no extra squad is un-held. Both Option A squads (9 + 9 robots), and Options B and C, were held. **Overridden in v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** both Option A squads are added now for every pick as `FINAL_P1` and `FINAL_P2` (GDD §9.3). Options B and C are dropped.

| Picked-Miyako route, skilled | Calculation | Minutes |
|---|---|---:|
| Before robot arsenal | Section 4 timing table | 28.3 |
| MVP robot arsenal | 20 s / 60 | +0.333 |
| **Current estimate** | | **28.633** (shown as 28.6) |
| Three post-boss base visits | 3 × 0.3 | +0.9 |
| Three new rooms and reveals | 3 × 0.1 | +0.3 |
| **Without final-approach visit** | | **29.833** (shown as 29.8) |
| Final-approach base visit | 1 × 0.3 | +0.3 |
| **With final-approach visit, 0 extra squads** | | **30.133** (shown as **30.1**) |
| If the first Option A squad were added | 9 × 6 s + 6 s = 60 s | 31.133 |
| If both Option A squads were added | 120 s | 32.133 |

First-timer: 45.6 + 39.2 / 60 = 46.253; plus 4 × 0.5 base visits and 3 × 0.2 for rooms = **48.853**, or **48.9** from the rounded 46.3. With no extra squads the picked route still ends at **842 XP**.

Base visits are optional, so the 0.133 min (8 s) margin depends on the player making all four visits. **v0.7.8:** both Option A squads are now built into every run, with no XP or wallet scrap; this paragraph is otherwise history. These are static estimates, not timed runs.
- First-timer estimates stay inside 45–60 on both routes.

### 5.3 Unity build order (cheapest first, PROPOSED)

| # | Step | Done when | Placeholder fallback |
|---:|---|---|---|
| 1 | **Wallet:** add `scrapWallet` to `RunState`, credit it wherever XP is credited (including clear bonuses), reset on new run, keep on death | Full main route ends with wallet **1,129**; picked route **842**; clear bonuses included; HUD shows the wallet | Show wallet as a text label |
| 2 | **Base link and return:** post-boss printer prompt, return anchor, fade, return pad | From each post-boss printer, link to base and return to the same spot and facing; route checkpoint unchanged; Retry still goes to the route checkpoint | Instant cut instead of fade; return button in the printer UI instead of a pad |
| 3 | **Tier purchases:** printer P1–P3 and caster C1–C3 with costs, benefits, saved tiers | Costs match §1.5; spending lowers only the wallet; XP and level unchanged; free refinements still free | Benefits as stat changes only, no visuals |
| 4 | **Resin caster bench** in the base with its own interaction | Caster UI opens within 2 m; tiers buy in order | Grey cube bench |
| 5 | **Growth modules:** E1–E4 open by defeated count, slot-based | States 0–4 match §3.3 on both routes; picked route ends at state 3 | Boxes and sliding cube panels |
| 6 | **Trophy plinths and portrait wall** | Each slot plinth shows the defeated girl's gear; chosen girl never shown; 8 or 9 portraits | Coloured primitive gear shapes |
| 7 | **Tier visuals** for printer and caster | Each tier changes the look; finish tint on katana fittings | Material colour swaps and extra cubes |
| 8 | **Upgrade screen polish and Synthwave pass** (Target) | Synthwave palette, no magenta except chosen portrait | Greybox colours |

### 5.4 Asset lists (all placeholder; Elf owns final art)

**World**
- E1 trophy gallery, E2 caster workshop bay, E3 portrait lounge, E4 lantern annex modules, with sliding wall panels.
- Resin caster bench, tier 0–3 add-ons (vats, lamp, hood, pour arm, curing chamber).
- Printer tier 1–3 add-ons (chrome frame, light ring, filament arms, glass panel, crown gantry).
- Return pad.
- Trophy plinth (1 × 1 × 1.2 m) and plaque.
- Portrait wall frame set for 8 or 9 portraits.
- Synthwave base materials: cyan grid floor shader, navy floor, sunset skybox, chrome trim; low bloom volume.

**Audio** (route to SFX bus)
- Base link depart and arrive whoosh; return whoosh.
- Wall panel slide open; expansion reveal sting.
- Trophy placed clink.
- Tier purchase: printer upgrade and caster pour/cure.
- Wallet gain tick (reuse `scrap_pickup_01-03` if it fits); purchase denied.
- Base ambience layers per growth state (reuse `ambience_printer_hub_idle_loop`).

**Character Art** (trophy gear props, gear only)
- Lian crescent glaive; Kaede curved blade and sheath; Mireille rapier and echo projector; Iris twin rings; Rhea gauntlet and furnace core; Noa twin revolvers; Astra astrolabe disc and Titan Core housing; Vela prism lantern; Miyako armored staff housing.
- Katana fitting finishes: Grid Cyan, Sunset Amber, Deep Chrome.

### 5.5 UI (PROPOSED)

- **Wallet HUD:** add "Scrap N" as the wallet next to level and XP in the existing progress label (`UI/CombatHud.cs:87`, which today shows `Scrap`, the legacy counter). Show a "+N" tick on gain. Hide the legacy `Scrap` value or make it equal the wallet before spending.
- **Upgrade screen:** in the base, the printer UI gets tabs **Stolen Gear** (existing, free), **Printer tiers** and **Resin caster**. Each tier row shows name, cost, benefit, and Buy / Locked (previous tier needed) / Owned. Show wallet balance at top right. Purchases use the existing 2 s print animation.
- **Route printers:** keep the existing free refinement UI; add the Home base button on linked printers. Tier purchases happen only in the base, so the route printers stay quick stops.
- Controller and keyboard navigable, as the printer UI is today.

## 6. Pushback on the defaults

1. **Wallet source:** agreed, but the wallet must include squad-clear bonuses, which the current `Scrap` counter misses (§1.2).
2. **Final-approach printer:** adds the base link there too, so the last income can be spent before the Heptarch (§2.1). **DECIDED (coordinator), open to change if REX MODE objects**.
3. **Caster benefit "longer parry window":** not used; it would make parries easier. Caster perks change posture only (§4.4).
4. **Trophy "per defeated girl":** agreed, implemented per slot so any lineup works (§3.1).
5. **Lounge portraits:** read as a portrait wall in the base's E3 lounge; the Pairing Lounge stays a cutscene set.

## 7. Open questions for REX MODE

The previous six questions were closed by the coordinator. Each answer is **DECIDED (coordinator), open to change if REX MODE objects**:

1. **Closed:** tier costs (§1.5) and benefits (§4.2–4.3) accepted as proposed.
2. **Closed:** the final-approach printer also links to the base.
3. **Closed:** the resin caster works only in the base.
4. **Closed:** no refunds on tier purchases.
5. **Closed:** the resin caster is a separate machine from the printer.
6. **Closed:** no extra picked-Miyako squads are un-held; the estimated skilled run is 30.133 min (§5.2).

No home-base questions for REX MODE remain open here. Scope cuts and the remaining layout and UI details are still proposals.

**Closed in v0.7.4 (**DECIDED (coordinator), open to change if REX MODE objects**):** printers refill HP too, along with mana and stamina. P1 Mana cell gives +10 max mana; P3 Posture service resets posture to 0 per printer visit and gives +5% posture damage from stolen signature moves. Costs stay 100 / 160 / 310 (§4.2).

## AI tools used

- Grok Bot (Jam Game & Boss Designer): wrote this spec. Log in AI_DISCLOSURE.md.
