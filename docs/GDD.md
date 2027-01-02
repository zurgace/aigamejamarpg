# [TITLE] — Game Design Document v0.7.9 (revised draft)

> **Status:** Revised draft for review by REX MODE and Elf (The Nose Knows). Written and revised Jan 1–2, 2027 (America/Detroit), after the jam start. v0.5 resolves audio and animation timing conflicts, adds the Sector 1 enemy updates and proposes the Cradle Chamber arena.
> **Engine:** Unity with the Universal Render Pipeline (URP), confirmed.
> **Sources used:** `zurgace/aigamejamarpg` `main` (README, docs/branch-guideline.md, AI_DISCLOSURE.md, bot-channel/), REX MODE's pre-kickoff "AI Game Jam — Team & AI Alignment Plan", the pre-kickoff trailer/audio planning notes, and the public jam page (joinaigamejam.com).
> **Conventions:** All times are in seconds unless marked frames or ms. Frames assume 60 FPS (1 frame ≈ 16.7 ms). Every number in this doc is a starting value for tuning, not a final balance. Names in `code` are suggested data keys.

## Changelog v0.7.9 (Jan 2, 2027)

1. **Sector 3 caches split by build (PROPOSED, matches claude-mode `8a83849`):** the S3 optional cache pickups are S3-E 30, O4 35 and S3-D 30 in both builds, plus **S3-F 30 in Target only** (the wall-run cache, as home-base-spec §1.4 already listed in parentheses). Wallet ceilings are **MVP 842 / 937 / 1,032** and **Target 842 / 937 / 1,062** (no optional caches / optional caches / plus S3 pickups). Both stay under the 1,140 needed for all six tiers, so **5 of 6 tiers holds on both builds** and on every pick. v0.7.8 listed 1,032 for both builds; that was an error for Target.
2. **Cleanup:** the kidnapping now always has four remaining rivals, because Miyako is no longer pickable; the stale "or five when Miyako is picked" wording is removed.

## Changelog v0.7.8 (Jan 2, 2027)

All six answers below are **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**.

1. **Sector 4 is cut entirely:** Lantern Ward, Lantern Span, its three squads and the fight. The cut is final (§8.5). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**
2. **Miyako** is a stationary healer at the rest stops and the infirmary, **with voiced lines** (§6.5). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**
3. **Her kit is retired with no replacement** (§6.5). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**
4. **Ending A is final:** Miyako stays out of the ending, and the bride's mask slip is unchanged (§6.2, §6.5). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**
5. **Two final-approach squads are added now**, in both builds: `FINAL_P1` and `FINAL_P2`, 18 robots, about +2.0 min skilled / +3.2 min first-timer. They are part of every run, not a fallback (§9.3). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**
6. **The Pairing Lounge is the engagement setting**, and picking a girl means picking the House the hero marries into (`docs/lore.md:117`). Treaty dialogue follows `docs/lore.md:118` (§1, §6.2). **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**

- **XP/scrap:** the new squads drop no scrap and give no XP. The total stays **842**.
- **Run time (skilled / first-timer):** MVP **33.3 / 54.4** min, Target **33.3 / 54.3** min. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The 30+ minute floor and 45–60 minute target are our own (§11).
- **Docs:** updated the related design docs and `unity-brief-miyako-companion.md`. The previous version is backed up in `backup-v077/`. Elf's four Miyako art questions remain open (§15).

## Changelog v0.7.7 (Jan 1, 2027)

- **Miyako's new role — DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss and no longer pickable. She is the hero's bodyguard and healer, the champion of his own House. Sources: `docs/lore.md` on `main` at `3c48325` (lines 64–68 and 112–116) and `docs/boss-art-answers.md` (lines 35–40). This replaces the v0.6.9 decision that made her the stretch Sector 4 boss and ninth pick.
- **Pick pool (lore, DECIDED):** nine Great Houses, one of them the hero's own, leave **eight possible brides**. The intro is **pick 1 of 8** again. Miyako has no portrait on the pick screen (§6.2, §6.5).
- **Slots:** the fixed boss slots and replacement chains are unchanged: slot 1 Lian → Kaede → Mireille, slot 2 Iris → Rhea → Noa, slot 3 Astra → Vela. The Heptarch Engine **always has four operators**, and plinth 5 always stays dark (§7.2).
- **Sector 4 — PROPOSED:** cut the Lantern Ward, the Lantern Span, its three squads and Miyako's fight from the route. Sector 3 leads straight to the drop shaft and the final approach, as the lore asks (`docs/lore.md:114`). The home-base **lantern annex (E4)** becomes **Miyako's infirmary**, open from the first home-base visit (§6.5, §8.5, §10.6).
- **Her kit — PROPOSED:** Miyako is a **stationary checkpoint healer**, not an AI companion. She stands in the four rest rooms (S1-RC, S2-RC, S3-RC, FINAL-RC) and in her infirmary, and says one short line each time the hero rests. The existing rest refill does the healing. **Lantern Exchange is retired**, the signature slots stay at three (Target) or one (MVP), and the **curse mark is retired** (§6.5, §10.2).
- **Progression:** there is now one route. XP/scrap and the wallet end at **842** in MVP and Target, down from 1,129 on the old Miyako-fought route. Level 9 arrives at final-approach squad 1 and level 10 at squad 2, as on the old picked route. Without optional caches the wallet still buys **5 of 6** tiers (§10.5, §10.6).
- **Run time (PROPOSED estimates, skilled / first-timer):** MVP **31.3 / 51.2** min and Target **31.3 / 51.1** min, the old picked-route figures, plus about **+0.1 / +0.3** if players stop to read Miyako's rest lines. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** Both builds clear it. The 30+ minute floor and 45–60 minute target are our own (§11).
- **Story:** the kidnapping always has seven rivals. Miyako's boss lines are retired and replaced by checkpoint lines. The ending stays the chosen bride's mask slip; whether Miyako appears in it is REX MODE's call, and options are listed in §6.5 (§6.2, §6.3, §7.4).
- **Trailer:** no beat changes. The beat sheet already shows eight portraits and "CHOOSE ONE OF EIGHT", and Miyako is in no beat ([trailer-beat-sheet.md](trailer-beat-sheet.md)).
- **Palette — PROPOSED for Elf:** pale jade **#BFE3CF** and matte ivory **#D8D6CC** replace her pink. Heal VFX stay soft jade **#7FE0B0**. Curse chartreuse **#B6FF3B** is retired with the curse (§6.5, §14).
- **Docs:** updated sector-structure, resources, signature-moves, home-base, fodder-roster, cinematic, trailer, animation-clip-list and fifteen-minute-check docs. The two Sector 4 docs are marked SUPERSEDED. New Unity brief: `unity-brief-miyako-companion.md`. The previous version is backed up in `backup-v076/`.
- AI tools: **Grok Bot**.

## Changelog v0.7.6 (Jan 1, 2027)

- **More fodder robots (requested by REX MODE; tuning PROPOSED):** added R-11 Boar and R-12 Hawk in [fodder-roster-spec.md](fodder-roster-spec.md) §12 and [unity-brief-fodder-roster.md](unity-brief-fodder-roster.md) §7, folded into §4.3, §9.1, §11 and [robot-arsenal-spec.md](robot-arsenal-spec.md). Both are in MVP and Target, and both are introduced in `S3-S3`. **DECIDED (REX MODE, 5:20 PM, via designer chat).** They follow the v0.7.5 death rules (§4.3).
- **Placement:** six slot swaps in each build replace existing fodder robots. XP/scrap remains **1,129 / 842**.
- **Run time:** revised estimates, skilled / first-timer: MVP **37.5 / 60.9** min with Miyako fought and **31.3 / 51.2** with Miyako picked; Target **37.4 / 60.7** and **31.3 / 51.1** (§11). The previous version is backed up in `backup-v075/GDD.md`.
- AI tools: **Grok Bot**.

## Changelog v0.7.5 (Jan 1, 2027)

- **Fodder deaths — DECIDED (REX MODE, 4:48 PM ET, and the coordinator):** every fodder robot, R-1–R-10 and all arsenal variants, dies at **0 HP** and breaks apart mechanically, with no gore. REX MODE: they are mobs, and requiring a deathblow on each one would be annoying. A deathblow on a broken robot is an optional bonus, with the cut unchanged at **0.40 s**; it gives the same scrap and **+15 mana**. Only bosses remain deathblow-only (§0, §2, §4.3, §6.2, §9.1; [fodder-roster-spec.md](fodder-roster-spec.md) §5).
- **Coordinator calls, v0.7.5:** each of the following is **DECIDED (coordinator), open to change if REX MODE objects**. The Spider stays hallway-only and the jump-quest Spider is kept as a documented but disabled option; all four new robots are in MVP; the added run time is fine; the dimmer accent colours go to Elf as proposals (§9.1, §11). Related questions are closed in §15.
- **Run time:** revised estimates, skilled / first-timer: MVP **37.4 / 60.7** min with Miyako fought and **31.2 / 51.0** with Miyako picked; Target **37.5 / 60.7** and **31.3 / 51.0** (§11). XP/scrap remains **1,129 / 842**. The previous version is backed up in `backup-v074/GDD.md`.
- AI tools: **Grok Bot**.

## Changelog v0.7.4 (Jan 1, 2027)

- **Fodder robots (requested by REX MODE; tuning PROPOSED):** added R-7 Dog, R-8 Bear, R-9 Spider and R-10 Knight in [fodder-roster-spec.md](fodder-roster-spec.md) and [unity-brief-fodder-roster.md](unity-brief-fodder-roster.md), folded into §9.1, §9.2, §10.1 and [robot-arsenal-spec.md](robot-arsenal-spec.md). They replace existing hallway robots. These four die only to a deathblow (§4.3; superseded by v0.7.5). XP/scrap remains **1,129 / 842**. Estimated run times increase slightly (§11).
- **Coordinator calls, v0.7.4, each **DECIDED (coordinator), open to change if REX MODE objects**:** printer P1 gives **+10 max mana**; printer P3 resets **posture to 0 per visit** and gives **+5% posture damage from signature moves** (§10.6); from level 7, a Reversed Tide that hits at least one enemy refunds **5 mana**, replacing the level-7 cooldown reduction (§4.4.1, §10.5); HUD colours are mana **#4F7CFF** and stamina **#FF9F1C** (§4.9). Their questions are closed in §15.
- AI tools: **Grok Bot**.

## Changelog v0.7.3 (Jan 1, 2027)

- **Stolen signature moves (REX MODE approved building them as real moves, 4:25 PM ET):** added [signature-moves-spec.md](signature-moves-spec.md) and [unity-brief-signature-moves.md](unity-brief-signature-moves.md). §10.2 now lists the per-move mana costs (Command Sweep 25, Wheelstep Rhythm 25, Pocket Astrolabe 25, Foldstep Draw 25, Second Step 25, Foundry Piston 35, Catchline Draw 15, Field Prism 35, Lantern Exchange 35; PROPOSED), the build status at `f716ecc`, and the slot fill order. §4.4.1 points to the assigned costs. §10.2 now records that Sector 3 granting is fixed.
- **Unity integration (§13.1):** row 11 adds the signature-move routing fix. The current status adds two OPEN rows: five signature abilities fall through to the quick draw (`Player/KatanaCombatController.cs:544`) and all signatures fire from V / D-pad Right; Field Prism is an instant burst. The Miyako reward row now says the Lantern Exchange heal cap resets only on death retry.
- **Coordinator calls, 4:36 PM ET, each DECIDED (coordinator), open to change if REX MODE objects:** (1) S2 gets a temporary wall-run and wall-jump trial inside the S2 jump-quest map only, never saved, from a salvaged gear shard picked up at the quest entrance that burns out at the exit (§5.1); (2) the final approach is hallway → rest → Cradle; (3) S1's skybridge moves after the city; (4) keep the current lengths (§11); (5) the ground dodge stays free (§4.9); (6) Reversed Tide's cooldown drops to **2.0 s**, so mana is the main gate, and the level-7 cooldown reduction is removed, with a replacement grant, a 5 mana refund when a Reversed Tide hits at least one enemy: **DECIDED (coordinator), open to change if REX MODE objects** (v0.7.4; §4.4.1, §10.5); (7) printers refill HP too, along with mana and stamina, which makes printer tier perks P1 and P3 redundant; replacement perks P1 +10 max mana and P3 posture reset per visit plus +5% posture damage from signature moves are **DECIDED (coordinator), open to change if REX MODE objects** (v0.7.4; [home-base-spec.md](home-base-spec.md) §4.2), with costs unchanged (§10.6). The coordinator's Unity build order is resources first, then the sector structure with Sector 4 deferred, then the signature moves (§13.1).
- AI tools: **Grok Bot**.

## Changelog v0.7.2 (Jan 1, 2027)

- **Sector structure — DECIDED by REX MODE, 4:19 PM ET:** every sector runs **hallway map → rest checkpoint → hallway map → jump-quest map → printer + boss**, "rinse and repeat, with liberties on size of hallway maps and jump quest maps". Robots fight only in the hallways. S1's skybridge gaps become S1's jump quest (jump and dash only), S3's spiral stays S3's jump quest, S2 gets a new wall-run and wall-jump jump quest, and S4 follows the same pattern. The final approach becomes hallway → rest → Cradle (§2, §5, §8.5, §11). Full layout: [sector-structure-spec.md](sector-structure-spec.md).
- **Resources — DECIDED by REX MODE, 4:24 PM ET:** rest stops "replenish mana, stamina, health"; "special moves should cost some mana, and stamina is used for the 'parkour' moves". Adds a **mana** bar for Reversed Tide and stolen signature moves, and a **stamina** bar for double jump, air dash, wall run, wall jump, cliff dive and self-catch (§3, §4.4.1, §4.9, §5, §10.1). Full spec: [resources-spec.md](resources-spec.md).
- **Rest checkpoints** get the same instant base link and one-button return as the post-boss printers (§10.1).
- **PROPOSED tuning:** sector sizes, squad placement, rest-stop minutes, the S2 wall-run **trial** (recommended, flagged for REX MODE), mana and stamina numbers, the free ground dodge and the soft-lock guard. HUD colours mana **#4F7CFF** and stamina **#FF9F1C**: **DECIDED (coordinator), open to change if REX MODE objects** (v0.7.4).
- **Pacing (§11):** rest stops and new jump quests add about **+1.85 / +3.15 min** skilled / first-timer when Miyako is fought and **+1.20 / +2.10** when she is picked. MVP estimates: **37.6 / 60.7** fought, **31.3 / 51.0** picked. XP unchanged at **1,129 / 842**.
- **Signature moves:** REX MODE approved building the 8 stolen signature moves as real moves (4:25 PM). Per-move mana costs live in the separate signature-moves-spec.md; this GDD gives cost bands only.
- AI tools: **Grok Bot**.

## Changelog v0.7.1 (Jan 1, 2027)

- **Home base — decided by REX MODE, 3:55 PM ET ("go with your default"):** each collected scrap gives 1 XP and also fills a spendable **scrap wallet**; spending never removes XP. Every post-boss printer has an instant link to the home base, plus a one-button return to where the player left. Each defeated girl adds one base expansion and a trophy of her stolen gear (gear only). The 3D printer and the resin caster each get 3–4 visual tiers, tied to scrap upgrades (§2.1, §10.1, §10.3, §10.6).
- **Flag — change to the 11:37 AM decision:** REX MODE decided at 11:37 AM: "scrap counts as XP, and the printer doesn't charge." The 3:55 PM decision supersedes "the printer doesn't charge" **for the new printer and caster tiers only**. Free refinement charges and free ability switching stay free (§10.1, §10.2, §10.5).
- **PROPOSED tuning:** wallet rules, travel timings, base layout, growth states, UI, minutes and scope cuts. See [home-base-spec.md](home-base-spec.md).
- **Unity integration (§13.1):** marked the 1,139 XP bug fixed in `686cd99` and recorded the printer's remaining retired upgrades as open.
- **Coordinator calls — DECIDED (coordinator), open to change if REX MODE objects:** accepted the tier costs and perks; the final-approach printer links to the base; the resin caster is a separate machine used only in the base; no refunds on tier purchases; no extra picked-Miyako squads are needed (§10.6, §11). Camera calls recorded in §5.2.
- AI tools: **Grok Bot**.

## Changelog v0.7.0 (Jan 1, 2027)

- **Gameplay camera and Synthwave world style (Jan 1, 2027):** added the proposed close third-person camera, combat framing, punctuation and comfort settings (§5.2, [camera-spec.md](design/camera-spec.md)); recorded REX MODE's choice of Synthwave as the world style and its readability rules (§14).

- **Robot squad arsenal (PROPOSED tuning):** following REX MODE's requests at 3:32 PM and 3:34 PM ET, R-1, R-2 and R-3 receive energy blades, plasma pistols, plasma rifles, chakrams and techno-sorcery, and R-1 gains a Heavy Striker with an oversized chainsaw greatsword (§9.1–9.2). Full spec: [robot-arsenal-spec.md](robot-arsenal-spec.md).
- **Progression and pacing:** XP/scrap is unchanged at **1,129** when Miyako is fought and **842** when she is picked; level 10 is still reached before the Heptarch. Estimated run time increases by about 0.3–0.9 min (§11).
- This is a minor version bump because it adds seven robot loadouts, new attack types and new squad token rules.
- AI tools: **Grok Bot**.

## Changelog v0.6.9 (Jan 1, 2027)

- **Miyako — decided by REX MODE, relayed by coordinator, 1:37 PM ET:** Miyako (G9) is **added** and **pickable**. The intro becomes **pick 1 of 9**, with Miyako as the ninth portrait. Picking her skips Sector 4, with no replacement, and lights plinth 5 with **Kaede, Mireille, Rhea, Noa and Vela**. Her heal's curse damage **can kill**, with no 1 HP floor. HP stays **3 × 340** and posture **120 / 150 / 160** (§6.2, §6.5, §7.2).
- **Placement — REX MODE's decision follows the recommendation:** Sector 3 post-boss printer → **Sector 4 Lantern Ward** → drop shaft to the Bottom. This replaces the earlier placement between Sector 2 and the Crown Spire (§7.2, §8.5, §11).
- **Curse-death fairness cue (PROPOSED):** curse chartreuse **#B6FF3B** stack pips and count, a projected-damage overlay on the HP bar with a lethal warning at least **1.0 s** before the heal resolves, heal interrupt, perfect-parry strip, ward-lantern cleanse and a curse death-screen tip (§6.5).
- **Story, comms and banter:** updated the opening, kidnapping, comm and ending lines for the ninth pick, and added Miyako's boss banter (§6.2, §6.3, §6.6).
- **Progression and pacing:** with Sector 4 the main path ends at **1,129 XP/scrap**; a Miyako pick ends at **842**. Level 9 arrives at the second Sector 4 squad and level 10 at the third. Static run estimates: **32.9 min skilled / 52.6 min first-timer** when she is fought, **27.5 / 44.3** when she is picked (§10.5, §11). These estimates were superseded by the in-place update below.
- **Cost:** Sector 4 and Miyako add about **6.0 person-days** for the pickable version, on top of the 21, plus about 0.3 for the fairness cue (§7.3).
- **Unity, animation and AI log:** rechecked Unity read-only at **71f01fe** (§13.1); recorded clip totals, including two proposed Miyako additions (§14); closed the Miyako decisions in §15; added the AI log entry (§16).
- Spec: [sector4-miyako-stretch-spec.md](sector4-miyako-stretch-spec.md) is now **APPROVED**; build handoff: [sector4-handoff.md](sector4-handoff.md).
- **In-place update at `ee93c44`:** folded in the `e7719e4` squad locks and eight added Strikers, estimated at **+0.8 min skilled / +1.3 min first-timer**. Run estimates are now **33.7 / 53.9 min** when Miyako is fought and **28.3 / 45.6 min** when she is picked (§11). Added five existing hero parkour clips and two flagged Miyako clips to the animation list, now **278 clips** (§14). The Miyako cinematic spec now follows the approved decision.
- **In-place update at `6c0b4da` (newer than `c17d05b`):** rechecked §13.1, including the Sector 4 fixes, kits and curse warnings; found Sector 4 robots spawning below the level and 10 extra XP on the Sector 4 route. Added a PROPOSED extra-time option for the picked-Miyako route in [sector4-miyako-stretch-spec.md](sector4-miyako-stretch-spec.md) §6.1.
- AI tools: **Grok Bot**.

## Changelog v0.6.8 (Jan 1, 2027)

- **Heavy input — agreed with the coordinator:** levels 1–3 fire Heavy on press; from level 4 it fires on release, with a release under 0.15 s giving the normal heavy and a release at or after 0.60 s giving Anvil Rise. Holding never auto-repeats. Controls, combat tuning and progression now agree (§3, §4.1, §4.5, §4.7, §10.5).
- **Level 3–6 unlocks:** linked and summarized [levelup-unlocks-lv3-6.md](levelup-unlocks-lv3-6.md), including the early level 6 from all three optional caches (§4.1, §10.5).
- **Gear-tear and bosses:** recorded the implemented gear-tear order and timings (§2.2, §13.1); extended the telegraph compliance check (§4.2); added Noa's debug spawn and availability checks (§7.2), Iris's HP (§8.2), Vela's Phase 2 attacks (§8.3) and the signature ability list (§8, §10.2).
- **Unity:** rechecked known issues against the latest `claude-mode` tip, **`4774a77`**, and marked each fixed or open (§13.1). Corrected stale values in [player-controller-tuning.md](player-controller-tuning.md).
- **Audio and animation:** recorded the shutdown, Rhea overdrive, Mireille echo and Noa fan-burst audio decisions. Stingers now route to `SFX/Stingers`; the Music bus contains only `Music_Sector` and `Music_Boss` (§4.3, §4.5, §6.6, §8.1, §13). Linked the 271-clip animation list (§14).
- **Ending capture option (PROPOSED):** added **"Hide ending subtitles"** for trailer capture, toggled by F9 and the pause menu, default off (§3, §7.4, §11.2).
- **Trailer — decided by REX MODE:** the trailer ends on the mask reveal, with the optional line "The masquerade ends." (§7.4, §11.2).
- AI tools: **Grok Bot**.

## Changelog v0.6.7 (Jan 1, 2027)

- **Lian's low spinning sweep — decided:** the red warning and startup are now **0.80 s (48f)**, up from 0.70 s (42f). Closed the fairness flag; Unity is changing the code (§4.2, §6.4, §8.1).
- **Rhea:** refreshed [`boss-sector2-rhea.md`](boss-sector2-rhea.md) as Rhea's unique kit, with build readiness, the order for replacing her Iris stub, and animation reuse (§8.2).
- **Heptarch operators and Unity:** linked [`heptarch-build-order.md`](heptarch-build-order.md). Defined operator order for plinths and speakers; MVP and Target both have four operators for every normal pick (§7.2, §8.4). Marked the Rhea spawn fix as pending a playtest and added Unity fixes (§13.1).
- **Levels 9 and 10:** clarified which attacks receive the basic katana bonuses (§10.5). Updated the integration checklist and parallel work breakdown.
- New values are **PROPOSED**. AI tools: **Grok Bot**.

## Changelog v0.6.6 (Jan 1, 2027)

- **Sector 2 and 3 encounters:** added [`sector2-encounters-spec.md`](sector2-encounters-spec.md) and [`sector3-encounters-spec.md`](sector3-encounters-spec.md), with waves, traversal use and Bulwark/Captain attacks (§9). Existing default rewards are unchanged; proposed compensating clear bonus for the optional stretch Drone.
- **Substitute bosses:** linked and integrated the completed Kaede, Vela, Mireille and Noa specs: kits, gear, assets and events (§2.2, §6, §7, §8, §10, §13, §14).
- **Telegraphs:** minimum warnings are now **0.33 s white** and **0.80 s red**; Lian's 0.70 s low sweep is flagged (§4.2, §8).
- **Cinematics:** integrated [`cinematic-spec.md`](cinematic-spec.md), including C4, repeat-view skipping, silent protagonist, per-girl lines and results screen. Updated the integration checklist and parallel work breakdown.
- New values are **PROPOSED**. Written with **Grok Bot**.

## Changelog v0.6.5 (Jan 1, 2027)

- **Parallel work refreshed:** updated `parallel-work-breakdown.md` for the finished hero, Lian's cleanup, committed Sector 1 and 2 environment kits, and playable Sector 2 with Iris and acrobatics at `45da707`. Moved M1 to **Jan 2** and M2 to **Jan 8**, and compressed the Designer queue (§12).
- **Integration checklist:** added `integration-checklist.md` with end-to-end checks, substitute fallbacks, traversal gates and scrap-as-XP tests (§7.2, §13.1).
- **Upcoming specs:** added placeholder links for `cinematic-spec.md`, `boss-slot1-kaede.md` and `boss-slot3-vela.md`, which are being written in parallel (§6.2, §8.1, §8.3).

## Changelog v0.6.4 (Jan 1, 2027)

- **MVP decisions (REX MODE, Jan 1):** accepted removal of the extra MVP squads now that Sector 2 ships, and slot 2 boss health of **2 × 280 HP in MVP / 2 × 360 HP in Target**. Updated the GDD and related specs and closed these items in §15.
- **Schedule (REX MODE, Jan 1):** full scope, no cuts. Keep **21 person-days** and parallelize across bots and cloud agents. The previous 18-day cuts are now only an ordered late fallback (§7.3, `schedule-check.md`).
- **Parallel work:** added `parallel-work-breakdown.md` with complete-run milestones, owner queues, substitute fallbacks and missing specs (§7.2, §12).
- Reconciled against `claude-mode` at `f3ef876`: the committed v0.6.3 GDD and design specs matched the working copies.

## Changelog v0.6.3 (Jan 1, 2027)

- **Iris boss spec:** added `boss-sector2-iris.md` for the default slot 2 boss, with two phases, no Titan phase, boomerang rings, wall-kick rebounds, platform perches and Cobalt Cartwheel kicks. Updated the short Iris summaries to match (§8.2, §15).
- **Schedule check:** added `schedule-check.md`, breaking down 21 person-days against the Jan 28 deadline and proposing cuts to **18 person-days** (§7.3, §15).
- **Unity acrobatics grant:** added an explicit instruction from the check of run #28, commit `18f59f5`, to grant acrobatics through the Sector 2 gear-tear in MVP and gate Sector 2 and Sector 3 on it (§13.1).
- The v0.6.2 proposals remain **PROPOSED**: removal of the extra MVP squads, and MVP slot 2 health of **2 × 280 HP**.

## Changelog v0.6.2 (Jan 1, 2027)

- **Scrap is XP — decided by REX MODE:** adopted Option 1. Every collected scrap unit gives 1 XP; printer refinements are free. Retired the separate-currency option and printer purchases (§2.1, §10).
- **MVP Sector 2 — decided by REX MODE:** MVP now includes a shortened Foundry, Iris in slot 2 and the acrobatics pack. Removed the MVP Sector 3 acrobatics bypass. Added `sector2-greybox-spec.md` (§5.1, §6.2, §7, §8.2, §12, §13.1).
- **Run length corrected:** 20–33 minutes is QA's current run estimate (about 20.5 min skilled, about 33 min first clear), not a target. Kept the 30+ minute floor and 45–60 minute target; updated pacing estimates (§10.5, §11, §15).
- **Boss documentation:** labelled `boss-sector2-rhea.md` as the slot 2 substitute spec and added a dedicated Iris boss spec as the next document (§15).

## Changelog v0.6.1 (Jan 1, 2027)

- **Starter moveset:** defined the minimal protagonist kit for an immediate playtest build: single jump, three light attacks, one heavy, Reversed Tide quick draw and dodge dash, with existing parry/guard unchanged (§4.7).
- **Fixed boss progression:** fixed slots replace random lineups. Default **Lian → Iris → Astra → Heptarch Engine**. Iris moves to Sector 2; Astra retains the Titan phase (§7, §8).
- **Stolen abilities and traversal:** boss gear now grafts onto the hero and grants abilities. Slot 1 grants double jump; slot 2 grants Iris's acrobatics pack (§5.1, §10.2).
- **Level progression (PROPOSED):** levels 1–10 unlock stats and moves. Recommended single currency: scrap is XP, pending REX MODE's decision (§10.5).
- **Game feel and hooks (PROPOSED):** added combat feedback, collection and unlock presentation adapted from REX MODE's two reference threads (§4.8).
- **Character creation:** decided: colour only. The hero keeps one ambiguous, faceless design and the existing six hair colours (§2.1).
- Unity changes are in §13.1; conflicts and decisions are in §15.

## Changelog v0.6.0 (Jan 1, 2027)

- **Astral left hand (REX MODE's protagonist change):** replaces the hero's mechanical salvage gauntlet with a glowing, translucent cyan astral left hand with constellation lines, ending at a tech cuff on the wrist. Scrap intake VFX are now constellation threads; the event, radius and pull time are unchanged. The clipping flag is closed because the hand is about the same size as his right hand (§2.1, §5, §6.1, §10).
- **Boss gear-tear and stripped state (PROPOSED timings):** after each sector boss's final deathblow, the astral hand removes her signature armor and tech to unlock the printer blueprint. She remains fully clothed in an original full-coverage plug suit (§2.2, §2.3). Unity changes are listed in §13.1.
- **Outfit guidance changed:** the earlier requirement that all characters wear fully clothed combat outfits now allows personality-based, Twitch-streamable outfits. Midriff, shoulders, shorts and tasteful cleavage are allowed; nudity and sheer or see-through clothing are not, and all characters remain clearly adult (§0, §14). The gear-stripped state still uses the full-coverage plug suit.

## Changelog v0.5.9 (Jan 1, 2027)

- **Tempo flag closed:** Sector 1 and the Lian (Boss #1) fight stay at **180 BPM**, with the existing **5.33 s** first intro, **2.67 s** retry and **2.67 s** transition. The v0.5.8 line that put MVP Sector 1 and Sector 3 both at 150 BPM is corrected: Sector 3 (Astra) stays at 150 BPM, with the Titan phases in half time (75 BPM feel). Music production is on hold while REX MODE and Elf decide who owns it, so every tempo in these docs is a timing target, not a final track (§8.1, §8.3).
- **Rhea jazz timing:** Rhea's attacks are no longer tied to the beat. The 160 BPM swing groove stays only as PROPOSED ambience. Added swung and syncopated timing, delayed and rushed swings, and a stop-time hold before her big super-armor punch, with new events `OnBossStopTimeStart` and `OnBossStopTimeRelease`. Her intro, retry and transition become fixed seconds (6.00 / 3.00 / 3.00 s). Super armor rules are unchanged (§8.2, `boss-sector2-rhea.md` §13).
- **Protagonist (REX MODE's spec):** faceless self-insert with a 6-swatch hair-colour picker, katana at the left hip and an original salvage gauntlet on the left arm. Scrap intake pulls scrap from defeated enemies; "tech parts" is a cosmetic term, not a second currency. Conflicts and recommended resolutions are listed in §2.1.

## Changelog v0.5.8 (Jan 1, 2027)

- **Sector 3 greybox:** new [`sector3-greybox-spec.md`](design/sector3-greybox-spec.md) adopts the World blockout's inverted Crown Spire descent: 12 m transfer lift, three 100 m tiers on a 24 m route radius, spire radius 9 → 7 → 5 m, arena centre (23.81, −48, 77), and a 32 m drop to the Bottom. The last 4 m of K2 is the boss-gate vestibule (§6.2, §9.2).
- **Sector 3 squads:** MVP mixes use only Strikers and Gunners; the Target keeps the Lancer, Bulwark and Captain (§9.2). The 120 scrap in `Sector3.asset` is the boss reward; squad drops and caches are listed separately (§10.1).
- **Stomp and shockwave (Audio):** the giant stomp is a local red circle only. The traveling shockwave belongs only to the finger flick (§8.3).
- **Energy rings:** traversal hazards on tiers 1 and 3 only, never in the Titan arena (§8.6).
- **Titan Core absorb:** `OnTitanCoreAbsorbed` fires at **1.72 s** into the 6.40 s P1→P2 growth transition. P2→P3 has no second absorb (§8.3).
- **Spectacle assist window:** normal prompt 0.60 s, then a 0.15 s ramp (0.75 s tail). With assist the prompt lasts 0.90 s = 0.60 s slow-mo + 0.15 s ramp + 0.15 s real-time grace (§8.3).
- **Tempo (Audio):** Astra stays at 150 BPM, with the Titan phases in half time (75 BPM feel). In MVP, Sector 1 and Sector 3 are both at 150 BPM. This conflicts with Boss #1's 180 BPM timings, which stay unchanged until Audio and REX MODE decide (§8.1, §8.3). **Superseded in v0.5.9:** Sector 1 and Boss #1 stay at 180 BPM.
- **Locked fighting styles (REX MODE's roster list):** each girl now has her own kit inside her sector slot (§6.1, §6.4). Rhea gains super armor (§8.2). Noa keeps the Sector 2 slot with a twin-revolver gun-kata kit. Kaede, Lian and Mireille get separate Duelist kits; Kaede has no spectral blades. Iris and Vela get separate Conductor kits and keep the Titan phase. Miyako (G9) is an optional stretch ninth boss, out of MVP (§6.5). Added a per-girl audio hook list (§6.6). Fixed vs random draw and the full personality mapping stay open.
- **Lounge and home base:** adopted the hatch mechanism, shaft depth, boss step-back beats, home-base lift, cache size and home-base materials from World's v0.5.7 blockouts; removed the proposed marks from the drone exit, hero exit, lift and cache (§6.2.1, §10.1, §10.3).

## Changelog v0.5.7 (Jan 1, 2027)

- **Opening flow:** Title → Pairing Lounge (pick 1 of 8) → kidnapping cutscene → T0 tutorial lane → home-base printer room → Sector 1 Skybridge Causeway (§6.2, §10.1, §11). T0 is the new tutorial lane; K1 keeps its existing meaning as the printer room. Added the Unity hand-off from commit 4f55c04 (§6.2.3).
- **Pairing Lounge:** adopted the World blockout's 24 m lounge, portrait and character marks, cameras and katana rack; defined the drone's exit through a floor hatch and the hero's smash cut into T0 (§6.2.1). The optional walk out of the lounge was not adopted. The kidnapping is 26 s in Target and 22 s in MVP.
- **Pacing:** intro segment is 3 + 3 + 1 = 7 min. First-run Target total is 54.5 min; MVP is about 47 min (§11).
- **Printer room:** 4 m K1 entry, 2 m interaction radius, UI camera with an overlay, and a one-time 30-scrap starter cache in the home base only (§10.1, §10.3). The tutorial now uses one training Striker with no scrap drop (§9.2).
- **Gameplay-length risk:** added the Path to 15 minutes (§11.1). Basic wall-run is available from the tutorial in every build (§12).

## Changelog v0.5.6 (Jan 1, 2027)

- **New boss fight specs:** `boss-sector2-rhea.md` (Sector 2 Brawler, Rhea primary, Noa reuse) and `boss-sector3-astra.md` (Sector 3 Conductor and Titan module, Astra primary, Iris and Vela reuse). Both follow the Boss #1 spec's structure, and their new values are marked proposed.
- **Per-boss music timing (proposed):** Sector 2 at 160 BPM (bar 1.5 s): first intro 4 bars (6 s), retry 2 bars (3 s), deathblow plus transition 2 bars (3 s). Sector 3 at 150 BPM (bar 1.6 s): first intro 4 bars (6.4 s), retry 2 bars (3.2 s), each growth transition **4 bars (6.4 s)** from the deathblow start. The longer transition gives the scale change time and overrides the Boss #1 default for this boss only. Audio hasn't set either tempo yet.
- **Brawler lock-on:** `lockOnReleaseDistance` is 30 m, so lock-on never drops inside the 28 m arena (§8).
- **Giant stomp (proposed):** a red Phase 2–3 Titan move, added in the Astra spec. It's listed here so §8.3 and the spec agree.
- **Telegraph colours:** both new specs cite the existing scheme (white `#FFFFFF` parryable, red `#E0402F` unparryable; §8, §9.1). Only their per-attack assignments are new.
- **Open decision, fixed vs random bosses (REX MODE and Elf):** on the Jan 1 call REX MODE floated assigning the girls to fixed roles. §7.2's seeded random draw stays in force until he and Elf decide. The Rhea and Astra specs are written as fixed sector bosses, and each has a section on what changes if fixed assignment is adopted.

## Changelog v0.5.5 (Jan 1, 2027)

- **Cradle plinths are not cover:** §8.4 no longer calls them cover. They're standable 4 m octagons, 1 m tall, with collision at visible height, and engine missiles and sweeps still hit a player on or behind them.

## Changelog v0.5.4 (Jan 1, 2027)

- **Lancer reveal timing:** keeps the 0.40 s reveal before the telegraph. Cloak-out audio and VFX hook the existing `OnEnemyCloakChanged(enemyId, Revealing)` at the start of the 24f Reveal state, at least 0.40 s before `OnEnemyAttackStarted`. No new event was added, and `OnEnemyAttackStarted` must not play cloak-out (§9).

## Changelog v0.5.3 (Jan 1, 2027)

- **Audio naming and events:** "blocked player hit" means a boss or enemy blocking the player's attack (`enemy_block`, from the new `OnPlayerAttackResolved`). The player guarding is `player_guard` (the `Guard` result of `OnParryResolved`). New `OnEnemyAttackStarted` (startup frame 0, equal to entering the Attack state) and `OnEnemyAttackActive` (first active frame) (§13).
- **Final arena lock-on:** the Heptarch Engine's `lockOnReleaseDistance` is 44 m so lock-on never drops inside the 40 m Cradle Chamber (§8).

- **Sectors 2–3 arenas and camera:** confirmed the 28 m Brawler arena and 48 m Titan arena; added per-boss `lockOnReleaseDistance` (default 25 m, Titan 52 m) and giant-scale camera framing (§4.5, §5, §8, §13).
- **Titan deathblow:** the Titan Core sits in her right gauntlet/bracer, which she slams to the floor on a break; the deathblow strikes that core (§8.3).
- **Hazards:** kept and cut environmental hazards for Sectors 2 and 3, with proposed values (§8.6).
- **Inverted Crown Spire:** Sector 3 now descends from the underside of the megastructure to the spire's tip, keeping the whole campaign a descent (§6.2).
- **Cradle plinths:** confirmed plinth collision (§8.4).
- **Robot visors:** adopted the Character Artist's base colors with proposed hexes and distinct shapes: Striker teal-cyan `#1FC79A`, Lancer gold `#E8C35A`, Gunner cyan-blue `#25AEF5`. White and red telegraphs override them; the cloaked Lancer shows a faint gold glint (§9.1).
- **Vela's color:** changed from deep violet to indigo `#2F55D4`, including her Sector 3 accents and Titan Core tint when she holds Sector 3 (§6.1, §8.3, §14).

## Changelog v0.5.2 (Jan 1, 2027)

- **Audio confirmations:** the phase-transition music section starts at the **start** of the non-final deathblow (the impact sting still fires at 0.40 s); on retries the nameplate shows at the **start** of the 2.67 s retry intro; new tuning value `player_low_hp_heartbeat_threshold` = player HP ≤ 30%.

## Changelog v0.5.1 (Jan 1, 2027)

- **Cradle Chamber grid fix (§8.4):** plinths use **polar placement** from the arena center, not world-grid snapping, with exact X/Z given. The plinth radius moves from 16 m to **14 m** so the front plinth leaves **4 m** clear inside the entry, and a **6 m × 4 m** entry vestibule is added outside the door. Holograms go from 2.4 m to **2 m** tall so they sit on the module. The 1 m plinth bases and 1 m cradle dais stay as documented half-module prop heights.

## Changelog v0.5 (Jan 1, 2027)

- **1. Deathblow timing:** the cut, segment removal, hit-stop, camera shake and audio sting now fire from `OnDeathblowImpact` at 0.40 s; both fighters remain locked until the 0.90 s animation ends (§4.1, §4.3, §4.5).
- **2. Approach dash:** the player's deathblow approach dash is 0.12 s, owned by `player-controller-tuning.md` (§4.3).
- **3. Parry event authority:** the player-side `ParryResolver` and its single `OnParryResolved` event are the only source for contact results, audio and VFX (§4.2, §13).
- **4. Music sync:** Boss #1 intro and phase transition are aligned to 180 BPM music: first intro 5.33 s (4 bars), retry intro 2.67 s (2 bars), and deathblow plus phase transition 2.67 s (2 bars, trimmed from 2.9 s) (§8, §8.1).
- **5. Sector 1 enemies:** added the art-name mapping, the Striker's delayed white cut and red low sweep, and the second S3 Lancer's cloaking from the encounters spec (§9).
- **Cradle Chamber:** added the proposed final-boss arena layout (§8.4).
- Updated the AI tools log (§16).

## Changelog v0.4 (Jan 1, 2027)

- Resolved all nine controller-spec recommendations: jump physics, parry boundaries, spam penalty, air parry tier, dash cooldown and i-frames, timing clocks, player posture breaks, and shared light/heavy input (§3–§5, §12–§13).
- Recorded the 15-minute jam minimum from the current official rules and the conflicting 30-minute sources (§11). The design floor remains 30+ minutes and the target remains 45–60 minutes.
- Added the complete posture damage matrix for the player and Boss #1 (§4.6), identical to the Boss #1 spec, including regeneration, breaks and perfect-parry counts.
- Updated the AI tools log (§16).

---

## 0. Summary of key decisions

| Topic | Decision in this draft |
|---|---|
| Core loop | Traverse a shattered megastructure → fight robot squads → collect scrap to level up → boss duel → steal and refit her gear → refine stolen abilities at a 3D printer → next sector. |
| Boss count | **3 sector bosses + 1 shared final boss** per run in both MVP and Target. MVP uses a shortened Sector 2. The former stretch Sector 4, the Lantern Ward with Miyako (G9), is **cut for good** (v0.7.8): Miyako is now the hero's bodyguard and healer, not a boss (**DECIDED (REX MODE, relayed by coordinator 8:35 PM)**; §6.5). |
| 8-girl problem | **Modular boss framework with fixed slots.** Default Lian → Iris → Astra; the next girl in the picked girl's slot replaces her (§7). Estimated boss and main-cast cost before v0.6.1 additions: 25 person-days (MVP 18, previously). The shared final boss is the rivals' war engine, the Heptarch Engine. |
| Giant-punch spectacle | **Owned by the Sector 3 slot (Crown Spire).** Whoever guards Sector 3 draws power from the spire's Titan Core, grows and throws the slow-mo giant punch. It happens for every pick, and the final boss repeats it. The core sits in her right gauntlet/bracer. |
| Campaign direction | **Continuous descent:** Pairing Lounge → T0 tutorial lane → home-base printer room → Skybridge Causeway → Foundry Stacks (shortened in MVP) → inverted Crown Spire → the Bottom (Cradle Chamber). See §6.2. |
| Fodder death | **0 HP.** Every fodder robot dies at 0 HP. A deathblow on a broken robot is an optional bonus. Only bosses are deathblow-only. |
| Boss death | **Deathblow only.** A boss reaching 0 HP is forced into a posture break with a deathblow prompt that does not expire. |
| Powerhouse boss | Rebuilt as an original **industrial forge-brawler** archetype. No resemblance to any real person or existing character, and no borrowed quotes. |
| Pacing | **~54.5 min** first-run target (range 45–60). Fast, skilled run ≈ 35 min, still above the 30-min floor. |
| Progression | Levels 1–10 plus stolen abilities and slot-based traversal packs (§10.5). Scrap is XP (REX MODE, 11:37 AM) and also fills a spendable wallet for the home-base printer and resin caster tiers (REX MODE, 3:55 PM; §10.6). No "pick 1 of 3" level-ups. |
| Content | Personality-based, Twitch-streamable outfits (§14), stylized non-gory violence (sparks, parts, shutdown), stream-safe. |

---

## 1. Pitch

On the day before your wedding, you arrive at the Pairing Lounge at the top of a shattered future-tech megastructure and choose one of **eight super-powered adult women** as your bride. **v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** the lounge is the setting for the hero's engagement, and picking a girl means picking which Great House he marries into; his bodyguard Miyako, champion of his own House, stands with him and is not a choice (`docs/lore.md:117`). The moment you choose, **the other seven take her**. You take up a katana and race down through the megastructure's sectors, cutting through squads of faceless combat-doll robots, beating the rival bosses who rule each sector, and printing upgrades from their scrap and gear. At the bottom you break the rivals' shared war engine and find her. She smiles sweetly, and then her mask slips.

- **Genre:** Third-person action ARPG with parry-focused katana combat and fast traversal.
- **Tone:** Stylized anime action with a sweet-then-unsettling romance twist. Livestream-safe.
- **Feel references (mechanics only, nothing copied):** tight deflect combat with posture breaks; stylish air combos; momentum-based platforming across broken structures.
- **Target playtime (our own target, not a jam rule):** 45–60 min first run, internal floor of 30 min. The jam minimum is 15 min (§11).
- **Platform:** Windows PC (itch.io), 60 FPS target on Ryzen 7 2700X / RTX 2070.

---

## 2. Core loop

```
EXPLORE (traversal lane: starter jump and dash; later stolen traversal)
   ↓
FIGHT robot-girl squads (parry → reduce HP to 0; optional deathblow on a broken robot)
   ↓
COLLECT scrap + HP/Focus refills (astral left hand pulls scrap from defeated robots)
   ↓
BOSS duel (multi-phase, parry spectacle, banter)
   ↓
FINAL DEATHBLOW → astral hand takes boss gear → refit gear and gain her ability
   ↓
3D/RESIN PRINTER (sector checkpoint hub): switch and refine stolen abilities; post-boss printers link to the HOME BASE (printer and resin caster tiers, trophies), then return
   ↓
NEXT SECTOR ... → FINAL BOSS → RESCUE → MASK-SLIP ENDING
```

**Moment-to-moment goals**
- Traversal: keep momentum, reach the next platform, grab optional scrap caches off the main line.
- Combat: read telegraphs, parry instead of dodging when safe, reduce fodder robots to 0 HP, and use deathblows to kill bosses.
- Progression: gain levels from collected scrap and refine stolen abilities before the next boss.

**Session structure:** linear sectors connected by traversal lanes. **v0.7.2 — DECIDED (REX MODE, 4:19 PM):** each sector runs **hallway map → rest checkpoint → hallway map → jump-quest map → printer + boss**; robots fight only in the hallways. Each sector ends at a boss gate with a printer checkpoint just before it. Death respawns at the last checkpoint (printer, rest checkpoint, jump-quest start or sector start) with scrap kept; deaths during a boss fight respawn at the boss gate checkpoint (§4.3).


### 2.1 Protagonist, astral left hand and scrap intake (v0.6.0)

Source: REX MODE's protagonist spec. The v0.5.9 placeholder sheets at `concept-art/placeholders/2027-01-01/turnarounds/protagonist/` on `claude-mode` remain the references for his face, build and hair colours only. His left hand now follows the v0.6.0 description below; the v2 art shows the astral hand. All new UI and values below are **PROPOSED**.

**Look**
- Faceless self-insert: eyes hidden by his bangs, generic medium-short hair, average build. Clearly adult. Livestream-safe.
- **The protagonist is fully silent:** he has no voice and no dialogue or inner-thought text. He acts through posture, head turns, steps and his astral left hand. Neutral objective text such as "Find {chosen}." is UI, not his speech.
- **Katana at the left hip.** A plain sheathed katana, worn diagonally. A left-hip scabbard implies a **right-hand draw**: his right hand reaches across to the hilt while the left hand steadies the scabbard. The `hero-animation-mockup` rig already puts the sword in the right hand and the left hand on the scabbard. Keep the right-hand draw; his right hand wears an ordinary glove. The turnaround sheet mirrors the katana between some views: **ignore that mirroring**. In the game the katana is always on his **left** hip.
- **Astral left hand (v0.6.0).** A glowing cyan, translucent left hand with constellation lines, ending at a **tech cuff on the wrist**. It is about the same size as his right hand. Cyan is **`#00F0FF` (PROPOSED)**, hue 180°, between Striker teal-cyan `#1FC79A` (164°) and Gunner cyan-blue `#25AEF5` (201°), and far from interaction purple `#8E5BD8` and the chosen girl's magenta. **Overlap:** it is still in the same broad cyan family as the robot visors and the `#20C8D8` traversal cues. Distinguish it with its translucent starfield hand and dotted constellation threads; it is never a combat telegraph. **PROPOSED:** he already has it when T0 begins; no new acquisition scene is needed.

- **Animation:** no clipping flag remains. The astral hand is about the same size as his right hand and ends at a thin wrist cuff, so it rests on the scabbard in the guard and parry poses and fits the two-handed grip in the existing animations.

**Hair-colour picker (minimal UI, PROPOSED)**
- **Decided (v0.6.1): colour only.** Hair colour is the **only** customization. Keep the protagonist faceless and as ambiguous as possible. Creation flow: choose one of the six colours → pick a girl.
- **Where:** the title screen, on the existing "quick hero setup" step before the Pairing Lounge (§6.2 beat 1), so the chosen hair appears throughout the intro. It can also be changed from the pause menu's settings (**PROPOSED**).
- **Layout:** one row of **6 swatches**, each a 48 × 48 px circle, with the selected colour's name beneath the row. Left/right or D-pad previews a colour on the hero; Confirm applies it and continues.
- **Swatches:** the sheet lists no hex codes. These **PROPOSED** hexes are approximate mid-tones sampled from its six shaded hair colours, in reading order.

| # | Name | Hex (PROPOSED) |
|---|---|---|
| 1 | Black | `#313035` |
| 2 | Brown | `#583D2C` |
| 3 | Blonde | `#D1AE80` |
| 4 | Silver-white | `#CDCCCF` |
| 5 | Red | `#93342F` |
| 6 | Blue | `#40547B` |

- Default: Black. Save the choice in run state and keep it across scenes and retries. Recolour hair only.

**Scrap intake and refining**
- When an enemy is defeated, the astral left hand pulls its scrap and tech parts out of the wreckage along glowing constellation threads. Scrap is XP: every collected scrap unit immediately adds 1 XP to the hero's XP bar (§10.5).
- **Pull radius: 8 m (PROPOSED)** from the hero. Drops farther away are still credited and play a short pull streak toward him, so nothing is lost behind gates.
- **Pull time: 0.40 s (PROPOSED).** Credit scrap immediately when the pull starts, preserving the automatic credit in `sector1-encounters-spec.md` §3.4.
- **Event (PROPOSED):** `OnScrapIntake(sourceId, amount, kind)`, where `kind` is `Enemy`, `Cache` or `BossGear`; v0.6.1 appends `SquadClear` and `ProgressionBonus` (§13.1). **`OnScrapIntake` feeds XP:** `Enemy`, `Cache`, `SquadClear` and `ProgressionBonus` add their `amount` to `totalXp`, at **1 XP/scrap = 1 XP**. `BossGear` gives no XP. Fire once per reward when the pull starts. VFX draws thin `#00F0FF` constellation threads, with small star points, from the astral left hand to the fragments; the fragments travel along the threads into his hand (**PROPOSED**). Audio plays a soft rising chime followed by a faint metallic tick as they arrive (**PROPOSED**). Boss gear uses `amount = 1` during the gear-tear beat (§2.2), as a separate event from that boss's scrap reward.
- **Presentation only:** intake never blocks or cancels movement, attacks, parry or guard, and parry and guard poses take priority over any intake arm animation (**PROPOSED**). Intake VFX uses cyan constellation threads and grey metal, not the red `#E0402F` telegraph colour (**PROPOSED**).
- Caches use the same pull when collected. The home-base starter cache keeps its automatic 1 m collection (**PROPOSED** presentation change only). Zero-scrap kills, such as the T0 training Striker, fire no scrap intake. HP and Focus refills keep their existing pickup behaviour.

**Conflicts and recommended resolutions (all recommendations PROPOSED)**

| # | Conflict | Recommendation |
|---|---|---|
| 1 | "He brings them back to base" vs printers at in-sector checkpoints (K1 printer rooms with K2 exit corridors, and post-boss printers) | **Keep the in-sector printers.** The home base is where he learns the printer after T0. Later printers are forward outposts of the same network. Every printer refines stolen abilities. **Decided (REX MODE, 3:55 PM):** every post-boss printer offers an instant link back to the home base, plus a one-button return to the spot the player left. No return trips on foot: the campaign is a continuous descent and the §11 pacing has no room for them (§10.6) |
| 2 | Boss-gear drops vs astral-hand intake | Boss gear is separate from scrap. After the final deathblow, the astral hand takes the boss's signature gear in §2.2 and the hero refits it onto his own equipment, gaining her ability (§10.2). It is not converted into XP or scrap. A boss's reward fires once and stays granted across deaths and loads |
| 3 | "Tech parts" as a possible second currency | **No second currency.** Scrap is XP. "Tech parts" is a cosmetic term for scrap fragments. Boss gear is stored as refitted equipment (§10.5) |
| 4 | The earlier quick hero setup also offered an **optional name** (§6.2 beat 1) | Removed in v0.5.9 because hair colour is the only customization. REX MODE can restore the name field if he considers it separate from appearance |
| 5 | Earlier "hair-color toggle (3–4 colors)" and hair-color polish listed under Stretch (§12) | **PROPOSED:** ship the basic 6-swatch picker and basic scrap-intake VFX in MVP; keep extra polish as stretch |
| 6 | Wrist cuff vs v2 protagonist art | REX MODE's text puts the tech cuff **on the wrist**, which is the game spec. The v2 protagonist sheet places the cuff below the elbow and extends the astral effect over the forearm. Recommend moving the cuff to the wrist in the model |

---

### 2.2 Boss gear-tear beat (v0.6.0; shared events exist in Unity as of v0.6.8)

**Only after the final deathblow** of a Sector 1, 2 or 3 boss fight. Non-final deathblows go straight to the existing phase transition, so phases stay tight. This is the fiction for the existing boss-gear drop: the hero's astral left hand grabs the boss's signature gear and pulls it free, and that gear is refitted onto the hero's equipment and grants her ability (§10.2). The final Heptarch Engine has no gear-tear beat and goes directly to the existing ending.

**Sequence, measured from the start of the final deathblow in animation time:**
- **0.40 s:** existing `OnDeathblowImpact`. **0.90 s:** existing deathblow lock ends. Neither changes.
- **Sectors 1 and 2:** start the gear-tear beat at **0.90 s**.
- **Sector 3, Astra or Vela:** the existing **1.2 s** shrink runs from **0.90 s to 2.10 s**. Start the gear-tear beat at **2.10 s**, after the shrink completes, cutting directly from the side shot. The deathblow and shrink cannot be skipped.
- The 0.12 s deathblow hit-stop still pauses animation time; it does not move the impact or shorten the lock.

**Gear-tear timeline: 2.50 s (150f at 60 FPS).** This replaces the existing 2.5 s defeat Timeline, so it adds no time.

| Time in beat | Action |
|---|---|
| **0.00 s** | Fire **`OnBossGearTearStarted(bossId, gearId)`**. Both fighters enter a separate cinematic lock. The hero extends his astral left hand, and constellation threads connect it to her signature gear. Cut to a fixed close-up of the hand and the gear |
| **0.50 s** | The astral hand closes around the gear: grip cue. Replay skips are also allowed from this point |
| **0.90 s** | Fire **`OnBossGearTear(bossId, gearId)`**. The hand tears the gear free in a mechanical burst of metal parts, sparks and cyan light. In the same burst, all remaining outer armor and gear break away. Swap her to the **stripped state** (§2.3) and fire **`OnBossStrippedState(bossId, true)`**. Start the boss-gear intake: `OnScrapIntake(sourceId, 1, BossGear)`, with the gear travelling to his left hand along constellation threads over **0.40 s** |
| **1.00 s** | She says her short in-character reaction subtitle (table below), heard over the shot of the hand and gear |
| **1.30 s** | The gear reaches his hand and grafts onto the hero. `GearTearSequence.Acquire()` writes the reward once, in this order: **1. abilities**, granting slot traversal and then her signature ability and firing their `OnAbilityAcquired` events; **2. scrap**, crediting the boss scrap once and firing its `OnScrapIntake` (`Enemy`); **3. gear acquired**, firing **`OnBossGearAcquired(bossId, gearId)`**, followed by the existing **`OnBossRewardsGranted`** |
| **1.30–2.00 s** | Keep a fixed close-up on the hero's hand as the gear dissolves into star points. She kneels (existing defeat animation) or steps back in retreat |
| **1.80 s** | Play her existing `defeat` banter line. It may continue as a subtitle after control returns |
| **2.00–2.50 s** | Blend back to the gameplay camera |
| **2.50 s** | Fire **`OnBossGearTearEnded(bossId, skipped)`**. Release the cinematic lock, open the exit, create the post-boss checkpoint and continue with the existing operator comm. |

**Existing events (v0.6.8):** the gear-tear timeline exists at **0.00 s** (`OnBossGearTearStarted`), **0.50 s** (hand closes; grip cue), **0.90 s** (`OnBossGearTear`, then `OnBossStrippedState`), **1.30 s** (abilities, scrap, then gear acquired) and **2.50 s** (`OnBossGearTearEnded`). At `4774a77`, `CombatEvents` defines the shared events for 0.00, 0.90, 1.30 and 2.50 s; the 0.50 s grip has no separate `CombatEvents` event. Keep the code's reward order. Because scrap is credited after the abilities, a level gained from the boss reward always follows the Sector 1 or 2 traversal grant.

**Astra and Vela shutdown audio:** their 2.5 s shutdown sound overlaps the gear-tear and is ducked under it (§6.6).

The existing reward spawn point is replaced by the gear itself during this beat; do not spawn a second collectable copy. `OnBossShutdown` keeps its existing timing but only plays shutdown audio and dims lights. Move its defeat subtitle to **1.80 s** in this beat.

**Framing (required):** only armor and tech come off: weapon rigs, armored plates and signature gear. Never depict or describe this as removing or tearing fabric. The camera frames **the hand and the gear**, not her body. Use fixed shots and cuts: no lingering camera, no slow pan over her, and no reaction framed as embarrassment. She reacts in character.

| Girl | Signature gear torn free | Reaction (PROPOSED) |
|---|---|---|
| Lian | **Glaive guard**, with the outer armored weapon rig | Defiant: "Take the guard. You haven't taken my command." |
| Kaede | **Sheath rig and teleport sash**: mechanical sheath rig and rigid segmented teleport sash come free as one assembly, with her blade inside the locked sheath. Internal gear id remains **`sword_guard`** for save compatibility; display name **"Sheath Rig and Teleport Sash"** | Calm defiance: "Keep it. A weapon is only a weapon." |
| Mireille | **Mechanical fencing bracer and armored blade rig**: right-forearm bracer, metal rail over her right shoulder and echo projector on her upper back, with her rapier attached. Keep gear id **`fencing_bracer`**. Refit the compact echo projector to the hero's **left-hip scabbard**, with a small section of petal guard around its mouth | Teasing: "Careful with that. It cost more than your jacket." |
| Rhea | **Pile-driver gauntlets** and furnace armor plates | Annoyed: "Hey! Those were finally calibrated!" |
| Noa | **Gun rig**: both revolvers, the mechanical holster rig and its **lasso spool**, as one assembly. Keep gear id **`gun_rig`** | Comedic: "Hey, that's mine!" |
| Astra | **Astrolabe disc** and the remaining Titan armor plates | Annoyed: "That disc wasn't part of the calculation." |
| Iris | Back thruster fins and armored ring launcher | Teasing: "Wow, you really took my thrusters." |
| Vela | Prism lantern housing and hip turret rig | Annoyed: "Hey, that's mine! Do you know how many hours that took?" |

The torn gear identifies the source of the new ability and appears as a modified attachment on the hero's equipment. The hero gains the ability immediately; there is no separate blueprint unlock. For Vela and Astra in Sector 3, any remaining Titan armor still shrinks with her; if a Titan component was already removed by an earlier step, do not recreate it for the tear.

**Skipping (PROPOSED):** play the first viewing for each girl in full. After that, it is skippable once **0.50 s** of the beat has passed, in a retry, replay, boss rush or later run. Store `seenGearTear` per girl and set it when the beat ends. Pause freezes the beat. A skip jumps to the end state: stripped state, every reward granted once, camera and control restored. Fire any of `OnBossGearTear`, `OnBossStrippedState`, the 1.30 s ability grants, the scrap credit, `OnBossGearAcquired` and `OnBossRewardsGranted` that have not fired, in order, exactly once; skip may omit the intake VFX. An unexpected scene unload or quit after the final deathblow must restore the same completed reward state on continue, so the reward cannot be lost. Each event fires at most once per boss defeat in a run.

### 2.3 Gear-stripped boss state (v0.6.0)

Each girl has an **original full-coverage plug suit** as her underlayer: opaque, from the neck to the gloves and boots, with **no cut-outs**. The **stripped state** shows her in that plug suit with her signature gear, weapons and outer armor removed. She is always fully clothed in this state. Art sheets come from the Character Artist.

**Where it shows up (PROPOSED):**
- **After the tear:** from `OnBossGearTear` until the hero leaves that arena, or earlier if she retreats out of view.
- **Heptarch operator holograms:** the current operators are the unpicked girls who were **not** assigned as bosses (§7.2), so none of them has been defeated. They keep their normal personality outfits. If a future lineup puts a defeated girl in an operator hologram, that hologram shows her stripped state (**PROPOSED**). Don't add holograms or change the lineup for this.
- **Ending:** the chosen girl was never a boss. She keeps her normal personality outfit and existing prefab.
- Retries reset the boss to her normal fight appearance. Save `gearStripped` per defeated girl in run state so reloading a cleared arena restores the stripped state.

During a fight, her normal personality-based outfit is visible (§14). The plug suit replaces that whole outfit in one swap, hidden by the burst of parts and light at the tear frame. This keeps the allowed midriff and shoulder designs visible during normal play.

---

## 3. Controls (default)

| Action | Keyboard/Mouse | Gamepad |
|---|---|---|
| Move | WASD | Left stick |
| Camera | Mouse | Right stick |
| Jump | Space | A / Cross |
| Dash / Dodge | Left Shift | B / Circle |
| Light attack | Left mouse (starts on press) | X / Square |
| Heavy attack | Right mouse: levels 1–3 on press; level 4+ on release. Or hold left mouse for 0.25 s (queues one normal heavy) | Y / Triangle: levels 1–3 on press; level 4+ on release |
| Parry / Guard | Q, or side mouse button | LB / L1 |
| Deathblow / Interact | E | RB / R1 |
| Quick draw — Reversed Tide | **V** | **D-pad Right** |
| Ability 1 | **F** | **RT / R2** |
| Ability 2 (Target) | **R** | **LT / L2** |
| Ability 3 (Target) | **C** | **D-pad Down** |
| Sprint; cliff dive in air after slot 2 | Left Ctrl | L3 |
| Lock-on | Middle mouse | R3 |
| Printer / Pause | Tab / Esc | View / Menu |
| Hide ending subtitles — capture option (**PROPOSED**) | Hidden debug key **F9**, or pause-menu setting; default off | Pause-menu setting; default off |

**Shared left-mouse input:** pressing left mouse starts a Light attack immediately. Holding it for 0.25 s queues one Heavy after the current light; releasing before 0.25 s queues nothing. This keeps light attacks responsive while retaining both bindings. The queued left-mouse attack is always a normal heavy (25 damage / 30 posture).

**Heavy input — decided (v0.6.8, agreed with the coordinator):** for Right mouse / Y / Triangle on the ground:
- **Levels 1–3:** Heavy fires **on press** as the normal heavy, **25 damage / 30 posture**.
- **Level 4 onward:** Heavy fires **on release**. A release in **under 0.15 s** gives the normal heavy, **25 / 30**. Holding for **0.60 s** and then releasing gives **Anvil Rise**, **35 / 40**. A release from 0.15 s up to, but not including, 0.60 s is an unfinished charge and also gives the normal heavy (25 / 30). A release at exactly 0.60 s gives Anvil Rise.
- **No auto-repeat:** each attack needs a fresh press. Holding Heavy from idle, or continuing to hold it after an attack returns to idle, must not start another attack, at any level.
- From level 5, an airborne Heavy press starts **Drop Anchor** immediately if double jump is unlocked; it does not charge.

The same rule applies in §4.1, §4.5 and §10.5.

Rebinding in settings (target tier).

**Resources (v0.7.2, DECIDED by REX MODE, 4:24 PM; costs PROPOSED):** no new buttons. **Mana** powers Reversed Tide (V / D-pad Right) and the stolen-ability slots (F, R, C). **Stamina** powers double jump, air dash, wall run, wall jump, cliff dive and self-catch on the existing movement buttons. Basic katana attacks, parry, guard, single jump and the ground dodge stay free. See §4.4.1 and §4.9.

---

## 4. Katana combat

### 4.1 Player attacks

| Move | Input | Startup | Active | Recovery | Damage | Posture dmg to enemy | Notes |
|---|---|---|---|---|---|---|---|
| Light 1 | Light | 0.10 | 0.08 | 0.22 | 10 | 8 | Combo starter |
| Light 2 | Light | 0.08 | 0.08 | 0.22 | 10 | 8 | |
| Light 3 | Light | 0.10 | 0.10 | 0.35 | 14 | 12 | Combo ender below level 3, small knockback |
| Light 4 — Closing Current | Light after Light 3 | 0.10 | 0.10 | 0.35 | 16 | 14 | Level 3 |
| Heavy (Rising Cut) | Heavy (§3) | 0.35 | 0.12 | 0.45 | 25 | 30 | Breaks guards of shielding robots; launches light robots slightly |
| Charged heavy — Anvil Rise | Heavy held ≥0.60 s, then released | 0.00 after release | 0.12 | 0.45 | 35 | 40 | Level 4; the charge comes before startup (**PROPOSED** timing) |
| Aerial light (×2) — Crosswind Pair | Light in air | 0.08 | 0.08 | 0.20 | 8 | 6 | Holds height briefly |
| Aerial plunge — Drop Anchor | Heavy in air, on press | 0.20 | until land | 0.30 | 22 | 25 | Small shockwave on landing |
| Backcurrent riposte | Light within 0.60 s after a perfect parry | 0.08 | 0.08 | 0.24 | 18 | 22 | Level 6; additional to the parry posture damage |
| Dash strike | Dash + Light | 0.06 | 0.10 | 0.25 | 12 | 10 | Gap closer, 4 m |
| Deathblow | Interact near broken enemy | Impact at 0.40 s | — | 0.9 total | Optional bonus kill on a broken squad robot; removes the boss's current health segment | — | Invulnerable during animation; the only way to kill a boss |

- **Unlock gating (v0.6.1):** only Light 1–3 and the uncharged Heavy in the table above are starter attacks; deathblow remains available. Dash strike unlocks at level 2, Closing Current at level 3, Anvil Rise at level 4, aerial light and aerial plunge at level 5 after double jump, and Backcurrent at level 6 (§10.5). See §4.7 for the complete starter kit.
- Combo input buffer: **0.20 s**. Attacks can be cancelled into dash or parry after the active frames.
- Hitstop on hit: 0.04 s (light, including Light 4, aerial light, riposte and dash strike), 0.07 s (heavy, including charged heavy and plunge), 0.10 s (perfect parry). Additional values: 0.06 s (normal parry), 0.03 s (guard), 0.05 s (player takes a hit), 0.12 s (player or enemy posture break), 0.12 s (deathblow impact). All hit-stop durations use unscaled real time, excluding pause. Overlapping hit-stops use the longest remaining duration rather than adding together.

### 4.2 Parry

Pressing Parry opens a parry window. Holding Parry after the window becomes **Guard**. Normal and perfect parry windows use **scaled gameplay time**. At exact boundaries, the player gets the better result: exactly 0.10 s is a perfect parry, and exactly 0.20 s is a normal parry. Frame 1 starts at the press.

| Outcome | Timing (from parry press) | Effect on player | Effect on attacker |
|---|---|---|---|
| **Perfect parry** | 0 ≤ t ≤ 0.10 s (frames 1–6) | No damage, no posture gain. Restores 10 Focus. | Takes **1.5×** the attack's posture damage. Attacker recoils 0.4 s. Bright white-gold spark, sharp ring SFX, 0.10 s hitstop. |
| **Normal parry** | 0.10 < t ≤ 0.20 s (frames 7–12) | No HP damage. Gains **25%** of the attack's posture damage. | Takes **1.0×** posture damage. Small spark. |
| **Late (guard)** | Holding, t > 0.20 s (frames 13+) | No HP damage from parryable attacks. Gains **60%** of posture damage. Loses Focus slowly while holding. | None |
| **Mistimed / hit** | Not parrying or guarding | Full HP damage + posture damage | — |

Rules:
- **Parry spam penalty:** each parry press within 0.30 s of the previous press, including exactly 0.30 s, shortens **the total parry window opened by that repeated press** by 30%, down to a minimum of **0.08 s**. The perfect window scales proportionally and remains half of the total: total windows go **0.20 → 0.14 → 0.098 → 0.08 s**, with perfect windows of 0.10 → 0.07 → 0.049 → 0.04 s. A press more than 0.30 s but less than 0.60 s after the previous one keeps the existing penalty without adding another. The full window recovers after **0.60 s** without pressing. The same inclusive boundary rule applies to shortened windows. Spam and recovery timers use scaled gameplay time.
- **Unparryable attacks** show a **red glow** on the attacker for at least **0.80 s (48f)** before impact. White parryable attacks show at least **0.33 s (20f)** of warning. These minimums replace the former 0.50 s red warning (**PROPOSED**, v0.6.6). Red attacks must be dodged or jumped. Grabs are unparryable.
  - **Compliance check (v0.6.8, Unity `4774a77`):** the robot attacks in [sector1-encounters-spec.md](sector1-encounters-spec.md), [sector2-encounters-spec.md](sector2-encounters-spec.md) and [sector3-encounters-spec.md](sector3-encounters-spec.md) meet both minimums; the shortest robot white warning is 0.50 s and the shortest red warning is 0.80 s.
    - **Boss specs:** Lian, Kaede, Mireille, Iris, Rhea, Noa, Astra and Vela meet the floor. Shortest white / red warnings: Lian **0.33 / 0.80 s**, Kaede **0.35 / 1.00 s**, Mireille **0.40 / 0.90 s** (counter 0.40 s), Noa **0.40 / 1.00 s**, Astra **0.45 / 0.90 s**, Vela **0.60 / 0.80 s**. Rhea's attacks and all her timing variants meet the floor. Iris's initial white warnings are 0.60–1.00 s and her red warnings are 1.00–1.20 s. Vela's gravity slam lands 1.80 s after its red warning starts.
    - **Closed:** Lian's red Low spinning sweep in [boss1-duelist-spec.md](boss1-duelist-spec.md) §4 is **0.80 s (48f)** in both phases, in `DuelistArchetype.asset` and `DuelistContentFactory.cs`, since **`d5d180c`**. The serialized attacks in the Duelist, Rhea and Kaede assets all meet the floor at `4774a77`.
    - **Remaining Unity readability gaps (a long enough timer is not a visible warning):** since **`21fa2eb`**, `CombatHud` shows white and red warnings for every boss, including the Iris controller that Noa still uses. Iris's cartwheel still raises only one warning event for its three hits, and her returning ring and second Phase 2 ring have no separate warning. Kaede is still missing rear cues, and Astra and Vela are missing floor decals. The Heptarch's first blade hit has a 0.70 s warning; `TickBlades()` raises its attack-start event on the same frame as each blade hit. Add a separate warning at least 0.33 s before each follow-up blade hit (§13.1).
- **Projectile parry:** projectiles can be parried; a perfect parry reflects them at the shooter.
- Parry works in the air (target tier). Disabled in MVP.
- **Giant-punch exception:** the spectacle parry uses unscaled real time: any fresh Parry press within **0.60 s** succeeds, or **0.90 s** with assist. It overrides the normal window and ignores the spam penalty (§8.3, §13).
- Facing: parry covers a 140° frontal arc. Attacks from behind cannot be parried.

**Single contact authority:** a player-side `ParryResolver` decides the result of every parry, guard or hit contact between an enemy attack and the player, and fires a single `OnParryResolved(result: Perfect|Normal|Guard|Hit, attacker, defender, attackId)` event per contact. `attacker` is the boss or enemy (the shooter for a projectile), `defender` is the player, and `attackId` identifies the individual hit. The resolver first applies the player's damage, posture and Focus changes, then fires the event. Bosses and enemies listen to it and apply their own recoil and posture changes exactly once. Audio and VFX for these contacts hook only `OnParryResolved`; bosses and enemies do not fire their own parry audio event. A red attack that connects resolves as `Hit`. A dodge, jump or miss with no contact fires no contact event and plays no impact sound. The separate hits the player lands on enemies keep their own damage events, and deathblows use `OnDeathblowImpact`. This replaces the former `OnBossAttackResolved` and `OnEnemyHitResolved` events; the prototype's `PlayerVitals.AttackResolved` must be migrated to the resolver too.

### 4.3 Posture and deathblows

Both the player and every enemy have a **posture meter** that fills toward a break.

| Rule | Player | Squad robots | Bosses |
|---|---|---|---|
| Max posture | 100 | 30–90 by type | Per sector (see §8) |
| Gain posture from | Being hit, guarding, normal parry | Being hit, being parried, being deflected | Same |
| Recovery | 15/s after 1.5 s without gaining posture; ×2 while not in combat | 8/s after 2 s | 6/s after 3 s; ×0.5 while current segment HP is below 30%; no recovery while broken |
| Break result | **Staggered** 1.2 s, cannot act; next hit that deals HP damage gets +25% damage | **Broken** 3.0 s, open to optional deathblow or further damage | **Broken**, open to deathblow (see below) |
| After break | Posture resets to 0 at the end of the 1.2 s stagger | — | See below |

**Player posture break:** the hit that causes the break deals its own HP damage normally (0 if guarded or parried). The +25% applies to the following hit that deals HP damage and is consumed by that hit. A perfect or normal parry does not consume it. If unused, vulnerability expires **2.0 s after the stagger ends**. During stagger, ignore further posture gain and clear buffered actions. At the end of the 1.2 s stagger, posture resets to **0**. These timers use scaled gameplay time.

**Boss health:** each boss phase has one health segment with its own HP. Sector 1 and 2 bosses have 2 segments; Sector 3 and the final boss have 3. Values come from the sector slot, so every girl fighting in that slot uses the same numbers.

**Two ways to break a boss**
1. **Posture break:** posture reaches max while the current segment still has HP. The boss is broken for **2.5 s** and shows a deathblow prompt. If the player does not use the deathblow in time, the boss recovers, posture resets to 0, and she gets 1.0 s of armor. Damage dealt during this break still counts; if it reduces HP to 0, the break becomes a forced break.
2. **Forced break (HP 0):** HP clamps at **0**. The boss immediately cancels her current attack and hitboxes, her posture is set to max, and she enters a forced break. The deathblow prompt appears at once and stays visible across the arena. **This break never times out.** The boss takes no further damage and cannot recover.

**Deathblow timing:** The cut applies at **0.40 s (frame 24)**, the impact frame, through the hero's animation event `OnDeathblowImpact`. That event removes the HP segment (or kills the squad robot) exactly once and fires the 0.12 s hit-stop, camera shake and audio sting (`SFX/Stingers`, §6.6) together. The animation continues from 0.40 s to **0.90 s (frame 54)** as follow-through and recovery. Player and target stay locked until 0.90 s. Ending the animation only releases the lock; it must not apply the cut. The prototype's call to `ReceiveDeathblow()` at 0.90 s must move to this impact event.

**Deathblow result**
- A deathblow removes the boss's **current health segment**, whether the break came from posture or from HP 0.
- If segments remain: play a short phase transition (§8.1), with the phase-transition stinger on `SFX/Stingers` (§6.6), reset posture to 0, fill the next segment's HP, and give the boss 1.0 s of armor after the transition.
- If it was the **final segment**: the boss shuts down. **No boss, including the final boss, can die any other way.** Direct damage, reflected projectiles, Focus moves, hazards and falls only reduce HP and never kill a boss.
- During a forced break, summoned adds stop attacking until the deathblow resolves. On the final deathblow they shut down too.
- **Prompt and range:** normal deathblows require the player to be within 2.2 m (in Titan Phases 2–3, measured to the gauntlet core; §8.3). For a forced break, pressing Deathblow within 6.0 m dashes the hero to the boss in **0.12 s**, reading `deathblowApproachTime` from [`player-controller-tuning.md`](design/player-controller-tuning.md) §7.4, which owns player movement values; beyond that, an on-screen marker points to her. Only a fresh Deathblow press triggers it.
- Every deathblow is stylized: a flash, a cut through armor or a core lock, sparks and a shutdown. No gore.

**Robots — DECIDED (REX MODE, 4:48 PM ET, and the coordinator):** **every fodder robot dies immediately at 0 HP**, including R-1–R-6 Striker, Lancer, Gunner, Bulwark, Drone and Captain, all arsenal variants, R-7–R-10 Dog, Bear, Spider and Knight, and R-11 Boar and R-12 Hawk. It breaks apart into mechanical plates, grey metal chips and warm-white sparks, with no gore. Fodder robots never enter a forced break.

A **bonus deathblow** is optional while a fodder robot is in its 3.0 s posture break. The cut remains at **0.40 s** and the whole deathblow at **0.90 s**; it has the existing hit-stop and camera shake plus a larger spark burst. Both kills give the same scrap. A fodder deathblow gives **+15 mana**; death at 0 HP gives no direct mana. There is no bonus scrap ([fodder-roster-spec.md](fodder-roster-spec.md) §5; [resources-spec.md](resources-spec.md) §1.3). **Only bosses are deathblow-only.**

**Player death:** HP 0. Show the death screen in §4.8. Respawn at last checkpoint. Boss retries restart at the boss gate; the boss resets fully (every segment at full HP, posture 0) and keeps the same girl assignment.

### 4.4 Focus (resource for special moves, target tier)

- Focus 0–100. Gain: +10 per perfect parry, +4 per hit landed, +2 per normal parry.
- **v0.6.1:** the former stretch **Iaido Draw** is superseded by the starter quick draw **Reversed Tide** (§4.7), which costs no Focus. No Focus move is required for the MVP.

### 4.4.1 Mana (v0.7.2, PROPOSED tuning)

Mana replaces Focus as the resource for special moves. Full spec: [resources-spec.md](resources-spec.md) §1.

- **Max mana:** **100** at level 1, **+5 per level**, **145** at level 10.
- **Costs:** Reversed Tide **15**, with a **2.0 s** cooldown at every level (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM; was 4.0 s, 3.0 s from level 7). Mana is the main gate. The level-7 reduction is removed; replacement (**DECIDED (coordinator), open to change if REX MODE objects**): a Reversed Tide that hits at least one enemy refunds **5 mana**. Signature moves use bands: **light 15**, **medium 25**, **heavy 35**; per-move costs live in [signature-moves-spec.md](signature-moves-spec.md) §4: Command Sweep 25, Wheelstep Rhythm 25, Pocket Astrolabe 25, Foldstep Draw 25, Second Step 25, Foundry Piston 35, Catchline Draw 15, Field Prism 35, Lantern Exchange 35 (PROPOSED). Level-up moves cost no mana.
- **Gains:** **+6** per perfect parry, **+15** per deathblow (fodder robot or boss segment). A fodder robot killed at 0 HP gives no direct mana. Full at rest checkpoints, printers, respawn and Retry.
- Not enough mana: the move does not start and no cooldown starts.
- Focus stays in saves for compatibility but is hidden and not spent.

### 4.5 Combat tuning table (single place for implementers)

| Key | Value |
|---|---|
| `parry_perfect_window` | 0.10 s (scaled); 0 ≤ elapsed ≤ this value is perfect |
| `parry_normal_window_end` | 0.20 s (scaled); after perfect window and up to and including this value is normal; after it, guard if held |
| `parry_spam_window` | 0.30 s (scaled, inclusive), compared with the previous press |
| `parry_spam_shrink` | 0.30 per repeat; applies to the total window opened by the repeated press; perfect remains half of total |
| `parry_min_window` | 0.08 s total (perfect 0.04 s) |
| `parry_spam_recovery` | 0.60 s (scaled) without pressing; full window restored |
| `air_parry_tier` | Target; disabled in MVP |
| `heavy_hold_threshold` | 0.25 s; left mouse press starts Light, holding queues one **normal** Heavy at every level |
| `heavy_input_rule` | Right mouse / Y: levels 1–3 fire on press; level 4+ fires on release (§3, §10.5). One fresh press per attack; holding never auto-repeats |
| `heavy_tap_threshold` | 0.15 s; from level 4, releasing before this gives the normal heavy, 25 damage / 30 posture. Releases from 0.15 s to under 0.60 s also give the normal heavy |
| `charged_heavy_hold` | 0.60 s; from level 4, releasing at or after this gives Anvil Rise, 35 damage / 40 posture. Holding longer does not auto-fire |
| `telegraph_min_white` / `telegraph_min_red` | 0.33 s (20f) / 0.80 s (48f) |
| `parry_arc_degrees` | 140 |
| `perfect_parry_posture_mult` | 1.5 |
| `normal_parry_player_posture_frac` | 0.25 |
| `guard_player_posture_frac` | 0.60 |
| `guard_focus_drain_per_s` | 5 |
| `player_posture_max` | 100 |
| `player_posture_recover_per_s` | 15 |
| `player_posture_recover_delay` | 1.5 s |
| `player_stagger_time` | 1.2 s (scaled); posture resets to 0 at the end; posture gain ignored during stagger |
| `player_break_damage_mult` | 1.25 (+25%); consumed by the next hit that deals HP damage; parries do not consume it |
| `player_break_vulnerability_after_stagger` | 2.0 s (scaled) after stagger ends |
| `robot_broken_time` | 3.0 s |
| `boss_broken_time` | 2.5 s (posture break only) |
| `boss_forced_broken_time` | No timeout; lasts until deathblow |
| `boss_dies_only_to_deathblow` | true |
| `boss_hp_min` | 0 (HP 0 → forced posture break + deathblow prompt) |
| `boss_posture_recover_per_s` | 6 |
| `boss_posture_recover_delay` | 3.0 s |
| `boss_low_hp_recover_threshold` | 30% of current segment HP |
| `player_low_hp_heartbeat_threshold` | Player HP ≤ 30% of max (≤ 30 of 100 base). Audio-only cue; stops when HP rises above 30% (v0.5.2) |
| `boss_low_hp_recover_mult` | 0.5 |
| `boss_post_break_armor` | 1.0 s |
| `boss_nonfinal_deathblow` | Remove current segment; advance one phase |
| `boss_final_deathblow` | Shut down boss |
| `boss_hp_per_segment` | Sector 1: 300; Sector 2: **360 Target / 280 MVP** (Iris, Rhea and Noa; 2 segments); Sector 3: 320; Final: 360 |
| `deathblow_range` | 2.2 m |
| `forced_deathblow_range` | 6.0 m (hero dashes to boss) |
| `deathblow_duration` | 0.9 s |
| `deathblow_impact_time` | 0.40 s (frame 24), via `OnDeathblowImpact` |
| `deathblowApproachTime` | 0.12 s, within the 0.90 s deathblow; owned by `player-controller-tuning.md` |
| `boss_intro_first` | Boss #1: 5.33 s (4 bars, exactly 16/3 s); nameplate at 2.67 s |
| `boss_intro_retry` | Boss #1: 2.67 s (2 bars, exactly 8/3 s); skippable after 0.5 s |
| `boss_deathblow_and_phase_transition` | Boss #1: 2.67 s total (2 bars, exactly 8/3 s) from the start of a non-final deathblow to the next phase. `phase_transition_stinger_01` (2.667 s, `SFX/Stingers`) starts at the same point: the start of the non-final deathblow (§6.6) |
| `spectacle_success_posture` | 40 |
| `spectacle_fail_damage` | 35 |
| `spectacle_assist_window` | 0.90 s (real time), after 2 consecutive misses |
| `lockOnReleaseDistance` | Per boss in `SectorData`: default **25 m**; Sector 2 Brawler **30 m**; Sector 3 Titan **52 m** in all phases; Heptarch Engine **44 m**. Release only beyond this distance (§5) |
| `titanCameraDistance` | Sector 3 lock-on camera: P1 default 5.0 m; P2 **6 m**; P3 **8 m** **(proposed)** |
| `titanCameraTargetHeight` | Sector 3 boss framing point above her feet: P1 default human target; P2 **5 m**; P3 **10 m** (upper body) **(proposed)** |
| `titanCameraAimHeight` | Sector 3 camera aim height above the player's floor: P1 default; P2 **3 m**; P3 **4.5 m** **(proposed)** |
| `titanCameraBlend` | **0.8 s** between phase framings; **0.3 s** to the gauntlet-down framing or deathblow camera; **0.4 s** back **(proposed)** |
| `titanGauntletDownTime` | **0.50 s** (30 frames), from break to gauntlet hitting the floor **(proposed)** |
| `titanCoreExposedHeight` | **1.5 m** above the floor |
| `titanCoreExposedTime` | **2.5 s** normal break (`boss_broken_time`); no timeout for a forced break |
| `titanShrinkTime` | **1.2 s** after the final deathblow animation, back to human scale **(proposed)** |
| `deathblowAnchor` | Per boss: default boss center; Titan P2–P3 the Titan Core anchor on the right gauntlet/bracer |
| `combo_buffer` | 0.20 s |
| `spectacle_slowmo_scale` | 0.20 |
| `spectacle_prompt_window` | 0.60 s (unscaled real time); fresh press succeeds, overrides normal parry and ignores spam penalty |
| `parry_clock` | Normal and perfect parries: scaled (`Time.time`, `Time.deltaTime`) |
| `spectacle_clock` | Giant-punch spectacle parry: unscaled real time |
| `hitstop_clock` | Unscaled real time, excluding pause; hit-stop sets `Time.timeScale = 0` |
| `hitstop_light` / `hitstop_heavy` | 0.04 s / 0.07 s |
| `hitstop_perfect_parry` / `hitstop_normal_parry` | 0.10 s / 0.06 s |
| `hitstop_guard` / `hitstop_player_hurt` | 0.03 s / 0.05 s |
| `hitstop_posture_break` / `hitstop_deathblow` | 0.12 s / 0.12 s |

All combat values live in one Unity **ScriptableObject**, `CombatTuning` (e.g. `Assets/Data/CombatTuning.asset`), so they can be tuned in the Inspector without code changes. Per-sector boss HP and posture live in `SectorData` ScriptableObjects.

<!-- posture-matrix:start -->

### 4.6 Posture damage matrix — player and Boss #1

Posture starts at **0** and fills toward a break. Values are per hit, for base characters without upgrades, in both Boss #1 phases. **(proposed)** marks new values or behavior. Keep fractional values; do not round. Apply upgrades afterward.

**(a) Player attacks on the boss**

| Player attack | Clean hit → boss posture | Blocked by boss → boss posture | Player posture from either | Boss HP damage if blocked |
|---|---|---|---|---|
| Light 1 | 8 | 4 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Light 2 | 8 | 4 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Light 3 | 12 | 6 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Heavy (Rising Cut) | 30 | 15 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Aerial light (each of 2) | 6 | 3 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Aerial plunge | 25 | 12.5 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Dash strike | 10 | 5 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Iaido Draw (stretch) | 40 | 20 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |

**Proposed:** a boss block reduces the player's posture damage to 50% and prevents HP damage. Boss #1's current AI has no blocking state, so this defines blocked hits without changing its existing attack selection. If a boss block is added to her AI, add its animation and audio then. Deathblow removes the current segment and adds 0 posture damage **(proposed)**.

**(a, continued) Player parries on Boss #1, and (b) Boss #1 attacks on the player**

| Boss #1 attack (each hit) | Normal parry → boss | Perfect parry → boss | Boss if guarded or hit lands | Guarded → player | Normal parry → player | Perfect parry → player | Hit lands → player | Avoided → both |
|---|---|---|---|---|---|---|---|---|
| Blade combo 1 (phases 1, 2) | 20 **(proposed)** | 30 **(proposed)** | 0 **(proposed)** | 12 | 5 | 0 | 20 | 0 **(proposed)** |
| Blade combo 2 (phases 1, 2) | 20 **(proposed)** | 30 **(proposed)** | 0 **(proposed)** | 12 | 5 | 0 | 20 | 0 **(proposed)** |
| Blade combo 3 (phases 1, 2) | 20 **(proposed)** | 30 **(proposed)** | 0 **(proposed)** | 12 | 5 | 0 | 20 | 0 **(proposed)** |
| Dash charge (red, phases 1, 2) | 0 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** | 35 **(proposed)** | 35 **(proposed)** | 35 **(proposed)** | 35 | 0 **(proposed)** |
| Low spinning sweep (red, phases 1, 2) | 0 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** | 25 **(proposed)** | 25 **(proposed)** | 25 **(proposed)** | 25 | 0 **(proposed)** |
| Thrust flurry 1–4 (phase 2) | 12 **(proposed)** | 18 **(proposed)** | 0 **(proposed)** | 7.2 | 3 | 0 | 12 | 0 **(proposed)** |
| Thrust flurry 5, final thrust (phase 2) | 24 **(proposed)** | 36 **(proposed)** | 0 **(proposed)** | 7.2 | 3 | 0 | 12 | 0 **(proposed)** |
| Leaping overhead cut (red, phase 2) | 0 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** | 30 **(proposed)** | 30 **(proposed)** | 30 **(proposed)** | 30 | 0 **(proposed)** |

Red attacks cannot be guarded or parried: a parry attempt or guard counts as a full hit, deals full HP damage and the listed posture, and ends guard. The table fills those cells with the actual result. Red attacks deal 0 posture to the boss because they cannot be parried. Avoided means a successful dodge, i-frames, jump or miss.

For other bosses, use the same base multipliers on that attack's posture value: normal parry gives the boss 1.0× and the player 0.25×; perfect parry gives the boss 1.5× and the player 0; guard gives the player 0.60×; a hit gives the player 1.0×. Guarded and landed hits give the boss 0. Exceptions already defined in the GDD remain: Sector 2 overdrive (+20% posture damage taken), and the giant-punch spectacle parry (40 to the boss, 0 to the player **(proposed)**); a failed spectacle parry gives the player 50 and the boss 0 **(proposed)**.

**(c) Regeneration and breaks**

| Rule | Player | Boss #1 |
|---|---|---|
| Maximum posture | 100 | 100 in both phases |
| Regeneration in combat | 15/s | 6/s at current-segment HP ≥90 (30% of 300); 3/s below 90 |
| Regeneration out of combat | 30/s (×2); out of combat after 4.0 s with no active encounter and no damage or posture dealt or received **(proposed definition)** | Boss fight is always in combat; 6/s or 3/s as above **(proposed)** |
| Delay before regeneration | 1.5 s after last posture gain | 3.0 s after last posture gain |
| What restarts the delay | Any posture gain >0; perfect parries and avoided attacks do not restart it **(proposed)** | Any posture gain >0, including a blocked player hit **(proposed clarification)** |
| Regeneration pauses | Player stagger, pause menu, cutscenes and hit-stop **(proposed)**; guarding alone does not pause regeneration | Broken and ForcedBroken; also stagger, Deathblow, PhaseTransition, Intro, after player death, pause menu and hit-stop **(proposed)** |
| Posture break threshold and duration | 100 → staggered 1.2 s (72f) | 100 → broken 2.5 s (150f), open to deathblow |
| Posture during and after break | Hold at 100 and ignore further posture gain during stagger **(proposed hold value)**; reset to 0 when stagger ends | Hold at 100 and ignore further posture gain **(proposed)**; reset to 0 if the break times out or a deathblow advances to the next phase |
| After the break | +25% damage on the next HP-damaging hit; expires 2.0 s after stagger ends | 1.0 s armor after timeout recovery or after a phase transition; armor ignores posture gain but HP damage still applies **(armor definition proposed)** |
| Other stagger | 1.2 s posture stagger only; no separate stagger | 3 consecutive perfect parries → 1.5 s (90f) stagger; posture is retained and normal hits add posture; regeneration is paused during stagger and resumes afterward once the 3.0 s delay has elapsed **(proposed)** |
| Forced break at HP 0 | Player dies at 0 HP; no forced-break state | Set posture to 100 immediately; no timeout, lasts until deathblow; regeneration 0 |
| Timer clock | Scaled gameplay time | Scaled gameplay time |

**Clean perfect parries to break a fresh Boss #1** (posture meter at 0, no other damage, no armor, no regeneration):

| Sequence | Boss posture progression | Count to reach 100 |
|---|---|---|
| Perfect parries on Blade combo hits | 30 → 60 → 90 (1.5 s stagger) → 100 on the next perfect parry | **4 perfect parries** |
| Perfect parries on Thrust flurry hits 1–4 only | 18 → 36 → 54 (1.5 s stagger) → 72 → 90 → 100 on the sixth | **6 perfect parries** |
| Perfect parries on Thrust flurry hits 3–5, then a later Blade hit | 18 → 36 → 72 (1.5 s stagger) → 100 on the later Blade hit | **4 perfect parries**; the later parry gives 30 |
| Normal parries on Blade combo hits, for comparison | 20 → 40 → 60 → 80 → 100 | 5 normal parries |
| Normal parries on Thrust flurry hits 1–4, for comparison | +12 each; 8 × 12 = 96, then 100 on the ninth | 9 normal parries |

**Trailer timing (calculated, assuming the next attack is scripted as Blade combo):** in Phase 1, perfect-parry the whole first blade combo (0 s, 0.50 s, 1.40 s; hit 3 is the delayed cut with 0.80 s startup), then the first hit of the next blade combo after 1.5 s stagger + 0.80 s neutral + 0.60 s startup. That is **4 perfect parries, 4.30 s of gameplay time** from first parry to break. In Phase 2, the first three are at 0 s, 0.45 s and 1.30 s (hit 3 startup 0.75 s), followed by 1.5 s stagger + 0.50 s neutral + 0.60 s startup = **3.90 s**. Add 0.30 s real time for the three earlier perfect-parry hit-stops if none overlap. The gap before the fourth parry is 2.90 s in Phase 1 and 2.60 s in Phase 2, both under the 3.0 s regeneration delay. Random AI or player positioning can make a normal playthrough longer; script the fourth attack for a trailer.

**Audio and Unity (proposed):** emit `OnBossPostureChanged` with the resulting posture and maximum after every nonzero change. Use distinct sounds for a clean player hit, a blocked player hit, a normal parry, a perfect parry, a player guard, a hit on the player, and a posture break. **Naming (v0.5.3):** "blocked player hit" means **the player's attack is blocked by a boss or enemy**. It's not the player guarding. Audio names: `player_guard` for the `Guard` result of `OnParryResolved` (the player blocks an enemy attack), and `enemy_block` for a player attack that a boss or enemy blocks, fired from `OnPlayerAttackResolved` (§13). No Sector 1 enemy or Boss #1 blocks yet, so `enemy_block` is only needed once a blocking AI ships. Enemy attacks contacting the player play their parry, guard and hit audio and VFX only from `OnParryResolved` (§4.2). If the boss blocks, play only the boss-block sound; if an attack is avoided, play no posture-impact sound. Store these values as per-move and per-hit data shared by all Duelist girls.

<!-- posture-matrix:end -->

### 4.7 Starter moveset (v0.6.1, high priority for playtesting)

**Minimal kit:** at level 1 the hero has a single jump, a three-hit light string, one heavy attack, one quick-draw and the dodge dash. The existing parry, guard and deathblow remain available because the tutorial teaches them. Air dash is the same dodge dash used in the air; it stays because T0 and Sector 1 already contain 8 m gaps. All other combat moves unlock through §10.5 levels or boss steals. The existing aerial light, aerial plunge and dash strike in §4.1 are no longer starter moves.

Status below refers to **Unity commit 4f55c04**. New or changed values are **PROPOSED**. Times are seconds from the start of each move. Dodge-cancel windows are inclusive of their start; the end of the window is the end of the move.

| Move | Status at 4f55c04 | Input | Startup / active / recovery | Damage / posture | Dodge cancel window | Forward step |
|---|---|---|---|---|---|---|
| Single jump | **EXISTS** | Space / A | 2.2 m high, apex at 0.38 s | — | — | — |
| Light 1 | **EXISTS** | Left mouse / X | 0.10 / 0.08 / 0.22 | 10 / 8 | 0.18–0.40 s | 0.3 m (**NEW**, PROPOSED) |
| Light 2 | **EXISTS** | Left mouse / X again | 0.08 / 0.08 / 0.22 | 10 / 8 | 0.16–0.38 s | 0.3 m (**NEW**, PROPOSED) |
| Light 3 | **EXISTS** | Left mouse / X again | 0.10 / 0.10 / 0.35 | 14 / 12 | 0.20–0.55 s | 0.5 m (**NEW**, PROPOSED) |
| Heavy — Rising Cut | **EXISTS** | Right mouse / Y | 0.35 / 0.12 / 0.45 | 25 / 30 | 0.47–0.92 s | 0.5 m (**NEW**, PROPOSED) |
| Quick draw — **Reversed Tide** | **NEW** | **V / D-pad Right (PROPOSED)** | 0.20 sheathe / 0.10 draw cut / 0.35 | 20 / 22 | 0.30–0.65 s | 1.5 m during active frames |
| Dodge dash | **EXISTS**; changed i-frames **PROPOSED** | Left Shift / B | 5.0 m in 0.18 s; cooldown 0.45 s from dash start | — | — | — |
| Parry / guard | **EXISTS**, unchanged | Q or side mouse / LB | Unchanged (§4.2) | Unchanged | Unchanged | — |

- **Light string:** existing 0.20 s input buffer; the next light starts 0.05 s into recovery. Light range 2.2 m, heavy range 2.5 m. Forward steps stop at walls, ledges and 1.0 m before an enemy. The light and heavy timings and damage match `CombatTuning.cs`; add the fixed forward steps to `KatanaCombatController.cs`.
- **Heavy:** one hit, fired on press with no charge at levels 1–3. It breaks Bulwark frontal shields. A second heavy hit is not needed for this build. From level 4, Heavy fires on release: **Anvil Rise** after holding 0.60 s, otherwise the normal heavy (§3, §10.5). Holding never auto-repeats.
- **Quick draw — Reversed Tide:** on the ground, one press sheathes the katana (0.20 s), returns it in one fast horizontal cut across a **3.0 m long, 1.5 m wide** area in front of the hero, and recovers. The 20 damage and 22 posture apply once to each enemy in that area, up to 3. **Cooldown 2.0 s from the press** (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM; was 4.0 s), plus **15 mana** (§4.4.1). No Focus cost and no charge. The hero gets **no i-frames**. A Bulwark's frontal shield **blocks** it. Ordinary enemies do not parry it; **Mireille's existing counter stance still counters it**, as it counters other attacks. It does not show a white or red enemy telegraph. An incoming hit during startup interrupts it; the cooldown still runs. Starts only from idle, running or attack recovery. Stop at walls and ledges.
- **Dodge dash:** keep 5.0 m, 0.18 s, and the **0.45 s cooldown measured from dash start**, shared by ground and air. Change only the i-frames to **0.00–0.20 s (PROPOSED)**. Previously, and in Unity at 4f55c04, they were **0.05–0.22 s**: 0.17 s total, including **0.04 s after** movement ended. The new window starts immediately, lasts 0.20 s and ends 0.02 s after movement ends. It avoids red and white attacks. Cancelling the dash or hitting a wall does not extend it. The **0.12 s deathblow approach dash** is part of the existing invulnerable deathblow (§4.3); it does not use or reset the dodge cooldown.
- **Difference from Kaede's Foldstep Draw:** Reversed Tide is a forward draw-cut with no teleport, a fixed 1.5 m step, 3.0 m hit area and 2.0 s cooldown (v0.7.3). Foldstep Draw **blinks up to 5 m behind a targeted enemy**, then makes a stronger cut for 28 damage / 30 posture on a 7.0 s cooldown. Kaede's blink gets behind Bulwark shields and targets up to 5 m away.
- **Dodge and Kaede:** the dodge moves in a straight line, stops at enemies and walls, and deals no damage. It does not reposition behind a target. Kaede's ability remains useful for closing distance and reaching an enemy's back. Neither the dodge nor the starter quick draw is a traversal teleport.
- **Input check:** starter inputs do not use **F / RT, R / LT or C / D-pad Down**, which are the stolen-ability slots. V and D-pad Right are unused by the gameplay bindings at 4f55c04.

#### Playtest build, minimum

- [ ] **Starter kit:** single jump, three-hit light string, one heavy, Reversed Tide quick draw, dodge dash with i-frames, and unchanged parry/guard. All other moves start locked.
- [ ] **T0 tutorial lane:** teach single jump, jump + air dash, light and heavy attacks, quick draw, dodge and parry. Replace the former tutorial wall-run gap with the single-jump route in §6.2.2.
- [ ] **Sector 1 mobs:** at least S1 and S2 (Strikers and Gunners), dropping XP/scrap. Add a basic XP bar and levels 2–3 if time allows; otherwise keep only the starter kit in this first friends build.
- [ ] **Boss #1:** Lian in the Skybridge arena, with the gear-tear on defeat. Show the double jump and her stolen ability if implemented; end on a short completion card that returns to the title.

The first four items are the **minimum first friends playtest: introduce the starter kit, then play Sector 1 only**. Build and test those first. The following items are later checks for the full MVP, not prerequisites for that first playtest:

- [ ] **Sector 2 transition and route:** Sector 1 post-boss K1 → Sector 2 CP0; two Striker/Gunner squads; 12 m double-jump gap and fall recovery; wall-run preview.
- [ ] **Boss #2:** Iris, plus Rhea when Iris is picked; free printer refinement and the Sector 2 exit teaching wall run, wall jump, cliff dive and self-catch.
- [ ] **Sector 3 and ending:** connect to Sector 3, use the acrobatics gates in Sector 3, and reach the Heptarch Engine and ending. Record the full run time.

### 4.8 Game feel and hooks (v0.6.1, PROPOSED)

Source: **`mapping.md`**, the card-by-card review of REX MODE's three reference threads. **D** = design-thread card; **F** = game-feel card. This section includes the Designer-owned USE items and related implementation items. New values are **PROPOSED**. Preserve white and red for enemy telegraphs, magenta for the chosen girl, purple for interactions and gold for scrap caches.

**Fixed progression:** levels advance **sequentially from 1 to 10** with the fixed unlocks in §10.5. There is **no pick-one-of-three** and no upgrade choice during combat (D5).

#### Exploration, combat and pacing hooks

| Hook | Implementation | Source |
|---|---|---|
| **Risky side routes with gold scrap** | The main corridor always remains available. Show optional gold caches before the player commits. Sector 1 **O1 (30)** and **O2 (35)** use starter jumps and air dashes. After slot 1, Sector 2 has a **5 m** high double-jump cache, and Sector 3 has optional double-jump cache **S3-E**. After slot 2, Sector 3 offers **S3-F**, a wall-run cache, and **S3-D**, a cliff-dive cache. No optional cache is needed to reach a level milestone | D1, D19 |
| **Show ledges before they can be reached** | In Sector 1, show a **5 m** high side ledge and marked wall-run facades as previews. Do not put an unreachable, permanently missable cache there. Place the first required double-jump gate early in Sector 2. Show a wall-run preview in Sector 2 as well; Iris's arena walls repeat its markings. Teach the first required wall run, wall jump and cliff dive on the Sector 2 exit, before Sector 3. | D19 |
| **Synergies** | See the optional combinations below. Every stolen ability still works alone | D6 |
| **Mixed enemy counters** | **Striker:** parry its white close-range string. **Lancer:** use Reversed Tide to reach it during recovery, or dodge its red thrust. **Gunner:** dash sideways out of its firing line and close in; a perfect parry reflects its shot. **Bulwark:** break its shield with heavy. Introduce each type with a clear cue, then use the mixed squads in §9.2; MVP uses Strikers and Gunners. Rhea retains readable, off-beat jazz timing | D7, D9 |
| **Tension and release** | Each corridor runs: short quiet traversal → robot squad → **15–30 s** breather with scrap intake, traversal or a side-route view → next robot squad → quiet approach → printer checkpoint → boss. After the boss, the gear-tear and ability practice prompt provide another calm moment. No enemy spawns at printers or in breathers. The **Heptarch Engine** remains the largest fight | D18 |
| **Death screen** | Show **0.5 s** after death. For bosses, display the boss name, **phase reached**, a snapshot of all remaining HP segments, the **best attempt** this run, and a focused **Retry** button directly below. This is display only; retry resets the boss. Non-boss deaths show the checkpoint name and Retry | D13 |
| **Instant retry** | Press **Enter** or **A / Cross** to retry in place without reloading the scene. Return control at **CP2, the boss gate checkpoint, within 1.5 s**, **2.0 s maximum**. Keep the same girl, levels, scrap and stolen abilities; reset boss HP, posture, hazards and projectiles. Do not replay seen scenes. On re-entering the arena, automatically skip the previously seen retry intro and start combat after **0.3 s**. Non-boss deaths return to the last checkpoint within the same time limit | D14 |

#### Synergies (PROPOSED)

1. **Wall jump → quick draw:** after slot 2, Reversed Tide can start within **0.50 s** after a wall jump, carrying horizontal momentum. Otherwise the starter quick draw is ground-only.
2. **Light string → stolen ability:** an equipped stolen ability can cancel Light 2 or Light 3 recovery. If it hits within **1.0 s**, add **+5 posture**, except against the Heptarch Engine.
3. **Command Sweep → Reversed Tide:** Lian's **Command Sweep** groups light robots in front of the hero for a follow-up Reversed Tide. The pushed robot can also block the next white Gunner projectile.
4. **Foldstep Draw → heavy:** after Kaede's **Foldstep Draw** cut, the hero can immediately start a normal heavy from behind the target, getting past a Bulwark's frontal shield.
5. **Iris kicks → quick draw:** the second kick of **Wheelstep Rhythm** pushes light robots back **0.70 m**, placing them at a useful distance for Reversed Tide.

No synergy is required, and none bypasses the Heptarch ability cap.

#### Combat and reward feedback

**Built hit feedback (Jan 2, 2027).** `Assets/_Game/Scripts/Combat/HitFeedback.cs` runs one hit package whenever a target accepts damage. Where it differs from rows 1, 3 and 5 below and from the hit-stop values in §4.1, this paragraph describes the build. The timings are first-pass values and have not been tuned in play.

- **Hit lag:** only the attacker holds still. `Time.timeScale` is untouched, so the rest of the fight and giant-punch slow motion keep running. Light 50 ms, Reversed Tide and signature moves 70 ms, heavy and plunge 100 ms. An enemy that hits the player holds 50 ms, or 80 ms from 14 damage up. These sit a little above the §4.1 values, which were written for a global freeze. Overlaps keep the longest time. Presses made during the hold are kept, and a dash already under way continues. Projectiles, beams, shockwaves, turrets and ranged abilities do not hold their owner.
- **Visible hold:** until swing clips are wired, the hero's stand-in tilt sweeps with the combat timer, so the hold catches it mid-swing. Fodder shows its strike lean on the contact frame. Other code that animates an actor can follow the hold through `HitLag.DeltaTime(actor)`.
- **Bass rumble:** a quiet, generated 0.55 s rumble plays under every hit. It is separate from the sub-bass thump already inside the hit sounds.
- **Body flash:** mobs and the player turn flat white for 80 ms, or 100 ms on heavier hits. Bosses do not flash. Telegraph markers keep their colour. A Striker, Lancer or Gunner that is still showing a red telegraph on its body skips the flash.
- **Player hit flash:** when the player takes a hit, one 120 ms burst of light covers the view behind the HUD. It peaks at 70% opacity near the edges (85% on heavier hits) and about a third of that in the middle. Bursts are at least 350 ms apart. The pause menu has a **Hit flash: On/Off** switch.
- Misses, dodges, parries, guards and fully blocked hits get none of this. A blocked katana hit on a robot plays the existing enemy block sound. Deathblows keep their own 0.12 s global hit-stop. Death rules are unchanged.

| # | Item | Implementation | Source |
|---:|---|---|---|
| 1 | **Hit-stop by hit type** | Light **40 ms**, heavy **70 ms**, Reversed Tide **60 ms**, normal parry **60 ms**, perfect parry **100 ms (existing)**, deathblow **120 ms**. Light, heavy, normal parry, perfect parry and deathblow reuse existing values; keep buffering input during the freeze. Overlapping freezes use the longest remaining time | D4, F1 |
| 2 | **Screen shake** | Light none, heavy and Reversed Tide **0.08 m / 120 ms**, perfect parry **0.10 m / 150 ms**, deathblow and gear tear **0.15 m / 250 ms**. Fade to zero; add an off switch. Use the strongest active shake rather than adding them | F2 |
| 3 | **Hit flash and impact sparks** | Flash the struck enemy pale gold for **60 ms** and emit **8–12** sparks at the contact point, lasting **250 ms**. Use a wider fan for Light 3 and Reversed Tide. No full-screen flashing | F7 |
| 4 | **Knockback** | After hit-stop, push light robots **0.15 m** on Light 1–2, **0.45 m** on Light 3 (existing 3 m/s for 0.15 s), **0.70 m** on heavy, and **0.50 m** on Reversed Tide. Stop before ledges and walls. Bosses and super-armored enemies do not move | F10 |
| 5 | **Layered hit and parry sounds** | Combine a sharp blade transient, a metallic body and, for heavy hits, a low thump. Vary normal hit pitch by **±5%**. Duck music by **3 dB for 200 ms** on deathblows and gear tears | F8 |
| 6 | **Near-miss dodge reward** | If an enemy hit would have connected during the dodge's **0.00–0.20 s** i-frames, show a cyan afterimage and a short "Close!" cue once per dash. Reduce Reversed Tide's remaining cooldown by **1.0 s**; no extra XP. Keep the existing perfect-parry reward and windows unchanged | D4; near-miss reward additionally proposed |
| 7 | **Combo counter** | **Unlock with air attacks at level 5.** Count landed hits and successful parries; reset after **2.5 s** without either or when the hero is hit. At **5, 10 and 20**, enlarge the counter and add a small spark burst. Cosmetic only, so it does not change XP totals | D3; cosmetic version |
| 8 | **Scrap-intake magnet pops** | Split each scrap reward into **3–5 visual fragments**, pop them outward for **80 ms**, then pull them to the astral hand within the existing **0.40 s** pull. Each arrival raises the pickup pitch by **1 semitone**, capped at **+6**; reset after **1.0 s** without pickups. Credit the reward once at pull start | F7, F8 |
| 9 | **Level-up burst** | Cyan ring around the hero, **20** particles, and a HUD notice naming the unlocked move. Out of combat, slow time to **0.5× for 150 ms real time**. During combat or a cinematic, show only the burst and HUD notice so parry timing stays readable | F12; level-up presentation additionally proposed |
| 10 | **Boss-steal card and test prompt** | After the gear-tear, show a nonblocking **"New ability"** card with her gear, ability name and binding for **3 s**. Immediately prompt **Try it now**. Place a harmless practice target or a safe double-jump ledge before the next corridor; for slot 2, use a safe wall-run and dive practice area. The first successful use dismisses the prompt | D19 |
| 11 | **Damage numbers** | Small floating numbers for **0.6 s**; merge hits on the same enemy within **0.2 s**. Heavy hits are **25%** larger and pale gold. Use pale gold; **off by default** and omitted from the first playtest build | F11; off by default |
| 12 | **Responsive controls and UI** | Keep **0.12 s** coyote time, **0.12 s** jump buffer and **0.20 s** combo buffer. Extend the **0.20 s** input buffer to double jump, wall jump, quick draw and dodge dash; dodge still waits for the attack's cancel window. Title, selection, hair-colour, printer and retry buttons get a **0.95× / 80 ms** press animation and click | F3, F5, F12 |
| 13 | **Camera** | Smooth follow and look ahead about **1.0 m** along corridors and wall runs. Keep lock-on stable in narrow corridors and show the landing during cliff dives. Preserve Titan camera rules | F9 |

Perfect parry keeps its existing **0.10 s** window, white-gold sparks and effects (D4). Every enemy attack has a distinct pose and sound, taught in T0 (D9, F6). Limit player knockback near edges to **0.3 m** and stop it before the hero leaves a ledge (F10).

#### Top 10 for the friend playtest build

From `mapping.md`, in priority order:

1. Verify **0.12 s coyote time** on the first Skybridge gaps. Unity.
2. Extend **input buffering** to double jump, wall jump, quick draw and dodge dash. Unity.
3. Give every white and red attack a readable **telegraph pose and sound**, starting in T0. Unity.
4. Verify **hit-stop** on sword strings and quick draw, capturing input during freezes. Unity.
5. Add pooled **impact sparks** and gold scrap pulled along cyan threads. Unity.
6. Layer **hit, parry, gear-tear and scrap-intake sounds**. Audio.
7. Add **screen shake** to heavy hits and deathblows, with an off switch. Unity.
8. Add the **death screen** showing boss progress and best attempt. Unity.
9. Add **one-button retry** to the boss gate. Unity.
10. Tune **smooth camera**, look-ahead and wall collision. Unity.

**Skipped or deferred, following `mapping.md`:** bank-or-lose rewards (D2), shrinking arenas (D12), and ghost racing (D16). Deferred MAYBE items: combo multipliers (D3), pick-one-of-three upgrades (D5), Focus healing (D8), temporary post-steal power surges (D10), additional comeback assistance (D11), random bonus scrap (D15), extra shortcuts (D17), broader interacting systems (D20), and squash-and-stretch (F4). Daily rewards, energy timers, loot boxes and monetization do not fit this short jam game. Art-thread items remain with the World and Character artists.

---

### 4.9 Stamina (v0.7.2, PROPOSED tuning)

Full spec: [resources-spec.md](resources-spec.md) §2–3.

| Item | Value |
|---|---|
| Max stamina | **100**, fixed |
| Double jump / air dash | **12 / 15** |
| Wall run | **6** on attach + **8 per second** |
| Wall jump / cliff dive / self-catch | **8 / 6 / 6** |
| Single jump, ground dodge, ledge grab, rails, lifts | **0** |
| Regeneration | Grounded, after **0.25 s**, **50 per second**; none in the air or on a wall |

- **Dodge:** the ground dodge stays **free** (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM), because it answers red attacks and already has i-frames and a 0.45 s cooldown. Only the air dash, the parkour use of the same button, costs stamina.
- **Soft-lock guard:** jump-quest starts, landing pads (after 0.25 s standing), fall recovery and respawn refill stamina to full; a move required by the current gap is never refused for low stamina. Each required chain between pads costs at most **60**.
- **HUD:** colours mana **#4F7CFF** and stamina **#FF9F1C** (**DECIDED (coordinator), open to change if REX MODE objects**); labelled placement under posture in the top-left panel remains **PROPOSED**.

---

## 5. Movement and traversal

Target feel: fast, momentum-friendly, forgiving landings, readable arcs. Reference feel only; build from scratch.

| Move | Input | Tuning | Notes |
|---|---|---|---|
| Run | Move | Max speed 8.0 m/s; accel 40 m/s²; decel 50 m/s²; turn rate high | Slight camera FOV increase with speed (70 → 78) |
| Sprint (optional) | Hold Left Ctrl / L3 | 10.5 m/s | Cut if dash covers the need |
| Jump | Jump | Height 2.2 m; time to apex 0.38 s; derived launch velocity 2 × 2.2 / 0.38 = **11.579 m/s**; derived gravity up 2 × 2.2 / 0.38² = **30.47 m/s²** (30.471 m/s²); gravity down 45 m/s² | Calculate rising physics from height and apex time rather than using a rounded constant. Variable height: releasing early cuts upward velocity by 50% |
| Double jump | Jump in air | +1.6 m, 0.324 s to apex, once per airtime (**PROPOSED**) | Locked until boss slot 1; MVP (§5.1) |
| Coyote time | — | 0.12 s | |
| Jump buffer | — | 0.12 s | |
| Dash / dodge | Dash | Distance 5.0 m in 0.18 s (27.78 m/s); cooldown 0.45 s, starting **at dash start** and shared by ground and air dash; i-frames **0.00–0.20 s** after dash start (**PROPOSED**, v0.6.1) | Ground and air. 0.27 s of cooldown remains when dash movement ends at 0.18 s. i-frames retain their original end time if the dash is cancelled or hits a wall. Air dash once per airtime, refreshed on wall-run or landing |
| Air dash charges | — | 1 | Same dodge dash in the air; part of the starter kit |
| Wall-run / wall jump | Move into marked wall while airborne; Jump to leave wall | Up to 1.6 s; speed 8.5 m/s; slight downward drift | **Locked until boss slot 2.** Wall jump off: 6 m/s away + 2.2 m jump height |
| Grind rail | Land on rail | 11 m/s; jump off allowed | Rails marked with glowing strips |
| Ledge grab / mantle | Auto near ledge | 0.35 s mantle | |
| Slide (stretch) | Dash while sprinting | — | Stretch only |
| Fall respawn | Fall into void | Respawn at last safe platform, lose 10% HP | No long runbacks |
| Cliff dive / self-catch | Left Ctrl / L3 in air, or walk off marked dive cliff; Jump to catch | See §5.1 | **Locked until boss slot 2** |

Camera: third-person orbit, 4.5 m behind, collision pull-in, lock-on for combat. Lock-on auto-releases beyond the target's `lockOnReleaseDistance`: **25 m by default**, squad robots included, and **52 m for the Sector 3 Titan** in every phase. The 52 m value exceeds the 48 m Titan arena diameter. **(proposed)** Measure this as horizontal distance between the player and the boss root, so the raised giant camera target does not shorten the range. Titan reacquisition also uses 52 m, instead of the normal 15 m, so the player can lock on again anywhere in that arena. Manual release, target death and other release rules are unchanged.

**Titan camera (proposed):** Phase 1 uses the normal camera. In Phase 2 the lock-on camera pulls back to **6 m** and targets a point 5 m above her feet; in Phase 3 it pulls back to **8 m** and targets her upper body, **10 m** above her feet. The camera's aim point rises to **3 m** in Phase 2 and **4.5 m** in Phase 3, between the hero and that target, so the hero and floor telegraphs remain visible while her upper body stays readable. These override the earlier 7 m Titan framing proposed in the controller tuning. Blend over **0.8 s** during growth transitions. The giant-punch spectacle camera keeps priority; the deathblow camera is in §8.3.

**Traversal and the astral hand (v0.6.0):** wall-run and ledge-grab animations reuse the existing left-hand placement, because the astral hand is about the same size as his right hand. Movement values are unchanged.

- **External pull input (PROPOSED):** the player controller accepts one **external horizontal velocity** vector, used by Vela's gravity well (§6.4). Add it after normal movement integration, then resolve collisions and clamp to the arena. Ignore it during the 0.18 s dodge or air dash; apply it in the air without changing vertical physics; during a wall run apply only its component along the wall. Within 1.0 m of the arena perimeter, Vela's well applies no pull. Clear the input when the well ends and on break, stagger, misfire, deathblow, player death or reset. It does not change facing, lock inputs, consume dashes or reset jumps.

**Traversal lanes:** each sector is a linear corridor (2–3 min) with 1–2 optional side caches. **v0.7.2 (DECIDED, REX MODE, 4:19 PM):** each sector is split into hallway A → rest checkpoint → hallway B → jump-quest map → printer + boss ([sector-structure-spec.md](sector-structure-spec.md)). Each later sector teaches the traversal power stolen from the previous boss (§5.1).

### 5.1 Traversal unlocks and gating (v0.6.1)

Traversal powers come only from boss steals and are **permanently available in passive traversal slots**; they do not occupy an active ability slot. They persist through death and reloads.

| Unlock | Source | Event IDs | Controller values |
|---|---|---|---|
| **Double jump** | Whoever fills **slot 1** | `OnAbilityAcquired(DoubleJump, girlId, 1)` | **1.6 m** upward from the current position, once per airtime (**PROPOSED**). Launch velocity **9.875 m/s**, apex **0.324 s**. Resets on landing or completed mantle only |
| **Wall run** | Whoever fills **slot 2** | `OnAbilityAcquired(WallRun, girlId, 2)` | Marked walls only; **8.5 m/s**, maximum **1.6 s / 13.6 m**. Existing values |
| **Wall jump** | Whoever fills **slot 2** | `OnAbilityAcquired(WallJump, girlId, 2)` | Jump during a wall run: **2.2 m** high, **6 m/s** away from the wall. Without along-wall input, launch angle is **62.6° above horizontal**. With along-wall input, also **8.0 m/s** tangent. Up to 3 wall runs per airtime |
| **Cliff dive and self-catch** | Whoever fills **slot 2** | `OnAbilityAcquired(CliffDiveSelfCatch, girlId, 2)` | **PROPOSED:** dive from an edge when solid ground is at least **6 m** below. Walking off a marked dive cliff starts the dive after coyote time; elsewhere, press **Left Ctrl / L3** while airborne. After a **0.10 s** tuck, descend at **10 m/s** and move forward at up to **4 m/s**. Press **Jump** from **0.10 s after the dive starts until 0.2 m above the ground** to self-catch |

- **Sector 2 jump-quest trial** (DECIDED (coordinator), open to change if REX MODE objects, 4:36 PM): the S2 jump quest comes before the slot 2 boss, so wall run is not yet unlocked. The hero picks up a **salvaged gear shard** at the jump-quest entrance, which allows wall run and wall jump **only inside the S2 jump-quest map**; the shard burns out at the exit. The trial ends at the exit gate before the pre-boss printer, never grants cliff dive, and is never saved as an unlock. The permanent acrobatics pack still comes from slot 2. Fallback: the S2 jump quest requires double jump only.
- **Double-jump flavours:** Lian's command-seal step, Kaede's quick turning step, or Mireille's ballet-like second leap. Same physics for all three. Slot 1 also fires `OnAbilityAcquired` for her signature ability.
- **Flags:** `DoubleJumpUnlocked` and `AcrobaticsUnlocked` default to false. Set them only at the 1.30 s acquisition point in §2.2, once. The acrobatics flag covers wall run, wall jump, cliff dive and self-catch.
- **Coyote time and buffer:** keep **0.12 s** coyote time and **0.12 s** jump buffer. A press during coyote time after walking off a normal ledge is the ground jump. After that, a fresh press uses double jump if unlocked. Before double jump unlocks, an early air press is buffered only if landing occurs within 0.12 s.
- **Air dash:** double jump and air dash can be used in either order. Double jump ends an active air-dash movement only after its 0.18 s; a jump pressed during the dash is buffered until the dash ends. Double jump does **not** restore air dash. Starting a wall run restores air dash but **not** double jump. Neither wall jumps nor self-catches require a remaining double jump.
- **Jump priority:** during a cliff dive, Jump always performs self-catch. During a wall run, Jump performs wall jump. Otherwise, an airborne Jump performs double jump if available.
- **Normal falls:** once acrobatics are unlocked, a normal fall of at least 6 m also allows self-catch if double jump has already been used and the hero is descending within **5.0–0.2 m** above solid ground. If double jump is still available, the first press uses double jump, and a later press can self-catch.
- **Self-catch effect:** one per airtime. Stop downward speed, move **3 m forward over 0.30 s**, then descend at no more than **6 m/s** until landing. The next landing causes **no fall damage**. No combat i-frames.
- **Fall damage (PROPOSED):** on the new marked hard-landing floors, a drop of **6–12 m** without self-catch deals **25 HP**; a drop **greater than 12 m** is fatal. Earlier existing drops, lifts and scripted drop shafts remain safe. A marked cliff must be at least **8 m** high to leave a usable catch window.
- **Void:** self-catch can help glide toward a nearby ledge, but it creates no floor. Crossing a void volume still uses the existing void respawn. Missed catches on marked hard floors deal the damage above; if the hero survives, continue from that floor.
- **Failure tuning for the first dive:** an **8 m** marked dive gives about **0.7 s** to self-catch at 10 m/s. Show a large catch prompt on the first one.

#### Routes by stage

| Stage | Available traversal | Critical path | Optional routes |
|---|---|---|---|
| T0, home-base K1, Sector 1, before boss 1 | Single jump, air dash, ledge grab | 4 m jumps, 8 m jumps + air dash, stepping platforms across former wall-run gaps. No double jump, wall run or cliff dive | Existing O1 and O2 remain reachable with starter movement |
| After boss 1, Sector 2 | Add double jump | At least one **12 m level gap**, beyond jump + air dash (**10.54 m**) and within jump + double jump + air dash (**13.92 m**), with no wall | A **5 m** raised cache platform, beyond jump + ledge grab (**4.2 m**) and within jump + double jump + ledge grab (**5.8 m**) |
| After boss 2, Sector 2 exit, Sector 3 and final approach | Add wall run, wall jump, cliff dive and self-catch | Sector 2 exit teaching route (§8.2), then Sector 3: a **20 m** wall-run gap, a wall-jump crossing, and an **8 m** cliff dive + self-catch | Raised or side caches using wall run or a second dive |

Calculate reach without Twin Thrusters. Kaede's blink requires a target and cannot cross traversal gates. Before boss 2, keep drops safe. **Both MVP and Target include Sector 2** (`sector2-greybox-spec.md`). The post-boss Sector 2 exit teaches the acrobatics pack; Sector 3 requires the same double jump and acrobatics in both builds.

### 5.2 Gameplay camera (v0.7.0, PROPOSED tuning)

Full spec: [camera-spec.md](design/camera-spec.md). **DECIDED (coordinator), open to change if REX MODE objects:** exploration keeps 3.3 m back with the right shoulder; Camera motion intensity defaults to 100%; Skybridge lock-on release stays 25 m; the mask reveal uses the fixed E4 face-and-shoulders shot from 13.00 to 18.00 s, not a slow push-in; the Titan grows from 8 m to 15 m, with giant-camera distances of 7.0 m (max 10 m) and 10.0 m (max 14 m). Extend the existing `ThirdPersonCameraRig` and the Cinemachine camera already in the project. The proposed values below supersede the earlier camera framing values once implemented; lock-on release distances stay unchanged.

- **Exploration:** 3.3 m behind the hero, pivot 1.35 m, vertical FOV 60°, right shoulder offset 0.45 m. Idle pulls in to 2.8 m; sprint pulls out to 4.1 m, and parkour pulls out further. Gentle corridor auto-framing yields immediately to player input.
- **Combat:** 3.8–4.6 m and 62° for one or two enemies, with soft lock-on framing the hero and target. Pull back to 5.0 m and 70° for three or more enemies, and up to 6.2 m and 78° for an off-screen ranged attacker or other visibility needs. White `#FFFFFF` and red `#E0402F` telegraphs must remain visible; keep off-screen edge cues.
- **Punctuation:** perfect-parry and posture-break push-ins, deathblow cut on impact at 0.40 s (animation frame 13 at 30 fps), fixed boss intro shots, giant-punch slow-mo camera, gear-tear and a fixed E4 mask reveal. The hero remains faceless; shots of the girls use fixed shots and cuts.
- **Comfort:** pause-menu **Camera motion intensity**, 0–100% (default 100%), and **Hit-stop zoom** (default On), next to **Hide ending subtitles**.
- Estimated Unity work: **6.25 person-days**, starting with the exploration rig.

---

## 6. Story

### 6.1 Cast

- **Hero (v0.6.0, REX MODE's protagonist spec):** adult, **faceless self-insert**: eyes hidden by his bangs, generic medium-short hair, average build. **Hair colour is the only customization**: a hair-colour picker with **6 swatches** (§2.1). Light self-insert, no full character creator. He wears a **katana at his left hip** and a glowing cyan **astral left hand**, translucent with constellation lines and ending at a tech cuff on the wrist.

- **The protagonist is fully silent:** he has no voice and no dialogue or inner-thought text. He acts through posture, head turns, steps and his astral left hand. Neutral objective text such as "Find {chosen}." is UI, not his speech.
- **Eight women (all clearly adult, original designs):** every girl can be the chosen girl or a boss. Miyako (G9) is a ninth adult woman, but she is neither (§6.5). Each belongs to one sector slot (§7). **v0.5.8:** REX MODE's roster list locks each girl's fighting style (§6.4). Girls in the same slot share sector stats, arena, rewards and the deathblow rules, but no longer have to share one moveset. Inspiration references stay internal; no names, moves or looks copied.
- **Open decision:** the full personality mapping is still unconfirmed. Personality words below that came with the style list are working notes only.

| # | Working name | Character archetype | Fighting style (locked, v0.5.8) | Signature weapon | Palette and look |
|---|---|---|---|---|---|
| G1 | **Lian** | Proud general; formal and competitive | Duelist slot (Sector 1): heavy polearm sweeps, spinning combos, charging thrust; fights on foot | Crescent glaive | Crimson and bronze; long braided hair, armored coat |
| G2 | **Rhea** | Forge-brawler powerhouse; loud, loves a good fight | Sector 2 first reserve behind Iris; Brawler: big HP, trades hits, super armor; absorbs hits and hits back | Hydraulic pile-driver gauntlets + furnace chest core | Charcoal and furnace orange; cropped copper hair, heavy plated exosuit |
| G3 | **Astra** | Cool star-navigator; sees everything from a distance | Conductor slot (Sector 3), unchanged: ranged bolts and lance; absorbs the Titan Core and grows giant | Floating astrolabe disc | Midnight blue and gold; tall collar, long silver-blue hair |
| G4 | **Noa** | American cowboy tomboy; blunt, athletic, friendly trash talk | Sector 2 second reserve behind Iris and Rhea; Brawler classification: close-range twin-revolver gun-kata | Twin revolvers (**PROPOSED** replacement for the earlier shield-fists) | Forest green and ivory; tied-back hair, armored athletic gear. **Flag for Elf:** current art shows a **short bob, cowboy hat and western outfit**, which differs from this description; Elf to decide which look is final. Her **red bandana** could read as a red telegraph; consider a muted or different color |
| G5 | **Kaede** | Stoic iaido swordswoman; polite and precise | Duelist slot (Sector 1): calm quick draws and teleport dashes | Long curved blade, drawn from the sheath | **Matte ivory `#D8D6CC`** and indigo **`#343A78`** (PROPOSED); straight dark hair, split-tail coat. Clothing stays matte and non-emissive so it does not read as a white telegraph |
| G6 | **Iris** | Airborne sky acrobat; playful and showy, taunting | **Sector 2 default boss (v0.6.1):** boomerang ring throws, thruster dive kick, ring trap; **no Titan phase** | Twin hovering rings | Sky blue and silver; short swept hair, small thruster fins |
| G7 | **Vela** | Eccentric inventor and gravity caster; talkative nerd | Conductor slot (Sector 3): prism beams, gravity well and slam, turrets and drones, misfiring inventions; keeps the Titan phase | Prism lantern | Indigo `#2F55D4` and lime; round glasses, work apron over armor. When Vela holds Sector 3, her Sector 3 accents and the Titan Core tint are indigo `#2F55D4` |
| G8 | **Mireille** | Ballet fencer; charming, teasing streak | Duelist slot (Sector 1): dance merged with fencing; pirouettes into rapier thrusts, rapier echoes, en garde riposte | Slender rapier | Plum and rose; wavy hair, tailored armored jacket |
| G9 | **Miyako** (the hero's bodyguard and healer, v0.7.7) | Staff healer; disagreeable and taunting | Not a boss and not pickable. Champion of the hero's own House; heals him at rest checkpoints and in her infirmary (§6.5) | Staff | **PROPOSED for Elf:** pale jade **#BFE3CF** and matte ivory **#D8D6CC** replace her pink; long dark hair, layered healer robes over armor (§14) |

Names are placeholders for REX MODE and Elf to replace. G5–G8 fill the remaining roster slots from the team plan, and G9 is Miyako. **v0.7.7:** she is the hero's bodyguard and healer, not a boss and not pickable (**DECIDED (REX MODE, relayed by coordinator 8:35 PM)**; §6.5). v0.5.8: weapons no longer have to share one grip within a slot; Noa uses twin revolvers, and each girl's kit is in §6.4.

### 6.2 Beats

**Cinematics:** [`cinematic-spec.md`](cinematic-spec.md) covers the opening, kidnapping, boss intros and ending.

**Skipping (PROPOSED):** first views play in full; repeat views can be skipped by holding Enter / gamepad A (Cross) for 0.8 s. Seen flags persist across runs. Details are in [`cinematic-spec.md`](cinematic-spec.md) §7.

**Opening flow (v0.5.7; pick 1 of 8 again from v0.7.7):** Title → Pairing Lounge (pick 1 of 8) → kidnapping cutscene → T0 tutorial lane → home-base printer room → Sector 1 Skybridge Causeway. The tutorial lane and home-base printer room are cheap greybox content that teach the core verbs and add real play time (§11.1). The World blockout labels the lounge lift "home base / tutorial" and does not fix the order between them, so this flow uses the tutorial first. Both new areas sit below the lounge and above Sector 1.

**Naming:** **K1** remains the reusable **printer-room** ID from `sector1-greybox-spec.md` §4.7 and the World blockout. The tutorial lane is **T0**, so existing K1 references keep their meaning.

1. **Setup.** Title → quick hero setup (6-swatch hair-colour picker, the only customization; §2.1). The hero arrives at the "Pairing Lounge" atop the megastructure in a **4 s** arrival shot. **v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** the Pairing Lounge is the setting for his engagement. The location card reads **"Pairing Lounge"**, with **"The top of the tower. Tomorrow is the wedding."** beneath.
2. **Pick 1 of 8 (player-paced; v0.7.7, was pick 1 of 9 in v0.6.9).** Eight portraits on a circular display, one per bride. Miyako is not a portrait; **PROPOSED:** she stands behind the hero's shoulder at the edge of the lounge as his bodyguard, in pale jade and ivory, and says nothing during the pick. **v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** picking a girl means picking the House the hero marries into (`docs/lore.md:117`). The prompt reads **"Choose the House you will marry into."** Hovering shows her name, House ("House {name}"), fighting style and a one-line intro. The confirm button reads **"Become engaged to {name}"**. Confirming plays a **5 s** short engagement scene, formerly called the sweet scene: she smiles, the card **"Engaged to {name} of House {name}"** appears, and she says her personal line from §6.3. Timings are unchanged. The run's fixed bosses are resolved from the chosen girl and locked in at confirmation (§7.2). Skipping a main slot works as before: the next girl in that slot replaces the picked girl.
   - **v0.7.7:** there is no Miyako pick. Every pick removes one bride from the boss pool, and the other seven brides are the rivals.
3. **Kidnapping (26 s in MVP and Target).** The other seven brides surround the chosen girl. **v0.7.7 (lore, DECIDED in `docs/lore.md:48-52`):** the seven rival Houses take the bride, not the hero, because his bodyguards protect him; they then offer the treaty. **PROPOSED:** Miyako stays at the hero's side through the kidnapping and does not intervene, because the treaty bars her from fighting. The **bosses assigned for this run** (three in both builds) step forward one at a time, in sector order, say their kidnapping line, and claim their sector with a shared sector-title card. The **remaining rivals** (four in both builds) close the capture drone around the chosen girl and take her to the bottom. The first of them, in roster order, says the shared operator line: **"We'll take {chosen} to the cradle. Fight alone; the treaty says so."** (v0.7.8) The drone carries her down through the floor hatch as she calls out her personal abduction line (§6.3). The hero's katana drops from a wall rack. In Target, optional camera **C4** shows the hero's silent reaction from 24.2 to 26.0 s. Smash cut.
   - **T0 tutorial lane → home-base printer room.** The hero arrives in T0 already holding the katana, completes the tutorial (§6.2.2), then inspects the printer in the home-base printer room (§10.3) and takes its downward lift to Sector 1.
4. **Descent.** **v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** Miyako waits at each sector's rest checkpoint and at the final-approach rest stop, heals the hero and insults him in voiced lines (§6.5). The hero goes steadily downward: **Pairing Lounge (top) → T0 tutorial lane → home-base printer room → Sector 1, Skybridge Causeway → Sector 2, Foundry Stacks (shortened in MVP) → Sector 3, inverted Crown Spire → the Bottom (final approach and Cradle Chamber)**. Both builds use this route. There is no Sector 4 (§8.5). The final approach now starts with squads `FINAL_P1` and `FINAL_P2` (§9.3). Each sector is guarded by the rival assigned to it for this run. She speaks through sector loudspeakers and during her boss intro (**boss banter**), always naming or referring to the chosen girl. Between sectors, one operator may send a single comm line; the game picks operators by cycling through the saved operator list.
5. **Foreshadowing (subtle).** Between sectors, short comm messages from the kidnapped girl: sweet, but with one odd phrase each time ("I'm keeping track of how long you've been gone." / "Don't talk to them too much."). Optional: one sour note in the music-box motif.
6. **Final confrontation.** The rivals who were not assigned as sector bosses this run, four in both builds, operate their shared war engine at the bottom. After the final deathblow, the chosen girl is freed.
7. **Reunion.** She runs to the hero, gentle smile, and says her personal reunion line (§6.3). Shared fallback line: "You came all the way down for me."
8. **Mask slip (ending).** **Ending A is final — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** Miyako does not appear or speak during the ending, and the bride's mask slip is unchanged. Lights shift to red. Close-up: her smile changes to a calm, possessive one. She says her personal mask-slip line (§6.3). Shared fallback line: "Now nobody else gets to choose. Not them. Not you." A soft ceramic-crack sound, the motif returns distorted, cut to black. Title card, credits.
   - Stream-safe: no violence shown, no gore, no explicit content. The threat is implied by expression, lighting and words.

**Story consistency check (v0.6.1):** the other seven girls kidnap the chosen girl, and the hero descends through linear corridors to find her. This works for all eight picks. In Option B, the three assigned bosses hold the sectors and the other four unpicked girls operate the Heptarch Engine This applies to both MVP and Target. In Option A, every other girl is fought before the engine. The hero steals gear only from defeated rivals, never from the chosen girl. After the **Heptarch Engine** falls, the chosen girl is freed and performs the reunion and mask-slip ending. **v0.7.7:** Miyako is no longer a boss or a pick (**DECIDED (REX MODE, relayed by coordinator 8:35 PM)**). The other seven brides kidnap the chosen girl on every pick, Sector 4 is cut, and the chosen bride performs the reunion and mask-slip ending (§6.5).

#### 6.2.1 Pairing Lounge layout, cameras and cutscene timing (v0.5.7)

Full shot list, dialogue and skip rules: [`cinematic-spec.md`](cinematic-spec.md).

Adopted from the World Artist's `key-locations/blockout/MODELER_NOTES_blockouts.md` (2027-01-01). Additions are marked **(proposed)**. Local origin is the centre of the main floor; Y = 0 is the walkable top. Unity axes: +X right, +Y up, +Z forward. Angles start at +Z and increase toward +X: X = r sin(angle), Z = r cos(angle).

- **Room:** circular floor **24 m** in diameter, 0.5 m thick, with a flush **12 m** black-hex display inlay and a **10 m** ceiling. Walls are 0.5 m thick. Architectural sizes follow the 2 m module. Portraits and character marks use polar placement, and cameras keep their framing positions; these, and small props, are exceptions to the grid.
- **Hero and portraits:** hero starts at **H (0, 0, −8)**, facing +Z. Eight portrait frames P1–P8, each 1 × 0.2 × 2.4 m and standing on the floor, form a circle of radius **5 m** at 0°, 45°, 90°, 135°, 180°, 225°, 270° and 315°, facing inward. Shrink or fade out the portrait display when the kidnapping begins. P5 (0, 0, −5) and the hero lie on C1's centre line; during the sweet scene, fade both out for C1 only **(proposed)**.
- **Kidnapping marks:** chosen girl G at **(0, 0, 0)**, facing −Z. Seven rivals surround her at radius **3.6 m**, angles **180° + (i + 0.5) × 360° / 7**, i = 0–6, facing inward. R1–R3 are bosses and R4–R7 operators in both MVP and Target. Each boss steps inward to radius **2.25 m** to speak, then steps back to **3.6 m** before the hatch opens (v0.5.8, see the hatch beats below).
- **Katana:** rack 2 × 0.25 × 1.5 m built into the +X wall, centred at **(11.875, 1.5, 0)**. The katana drops to **(10, 0, 0)**.

Unity cameras use vertical FOV by default; the vertical values below are converted for 16:9.

| Camera | Use | Position | Look at | Horizontal FOV | Vertical FOV (16:9) |
|---|---|---|---|---:|---:|
| **C1** | Arrival, pick screen and sweet scene | (0, 1.8, −11.2) | (0, 1.3, 0) | 70° | 43.0° |
| **C2** | Kidnapping wide shot, capture and drone exit | (−7.5, 4, −6.5) | (0, 1, 0) | 60° | 36.0° |
| **C3** | Katana drop | (6.5, 2, 5) | (11.8, 1.2, 0) | 50° | 29.4° |
| **C4** | Optional Target hero reaction, 24.2–26.0 s; fixed eye-level front three-quarter shot (**PROPOSED**) | (2.2, 1.65, −5.6) | (0, 1.5, −8) | 54.0° | 32° |

The pick screen stays on C1. A screen overlay with eight selectable portrait buttons shows names, fighting styles and intros, so every girl is readable even when her 3D frame is seen edge-on or from behind **(proposed)**. Use purple `#8E5BD8` for the selected-frame interaction cue.

- **Drone exit (v0.5.8, adopted):** the capture drone starts on the **6 m** docking ring at Y = 6 m and descends to the centre, closing to radius **1.2 m** and covering Y = 0–2.2 m. The bosses step back to radius 3.6 m. A **4 m** diameter hatch at the centre of the display opens, and the drone carries her straight down from **(0, 0, 0)** to **(0, −4, 0)**; then the hatch closes. This follows the operator line and keeps the descent direction. The drone encloses her in a light field without striking her. It has no gameplay collision.
- **Floor hatch (v0.5.8, adopted from World's PROPOSED construction):** circular, **4 m diameter**, centred at **(0, 0, 0)**, cutting the floor and the display inlay. **Two sliding leaves** retract beneath the display inlay along ±Z. Leaf tops are black hex `#232429` to match the inlay, with a thin gold `#C9A45C` rim. Each leaf travels **2 m** and opens or closes in **0.6 s**. Disable the floor collider while the hatch is open. This is a cutscene prop only.
- **Hatch shaft (v0.5.8):** a 4 m diameter shaft runs from the floor down to **Y = −6 m**, with a dark interior and a closed dark bottom at Y = −6 m. The drone stops at **Y = −4 m**, leaving **2 m** of dark shaft below it. Below Y = −4 the drone and the chosen girl fade into the dark before the hatch closes. Nothing is playable below the hatch, and **the hero never drops through it**; the hero leaves by the smash cut below.
- **Hero exit (v0.5.8, adopted):** at the end of C3, or after optional C4 in Target, smash cut directly to the hero standing at the start of T0, **(0, 0, 2)**, facing +Z and holding the katana. The pickup happens between shots. The lounge is a cutscene set: the player does not walk through it. Do not build the optional walking route (4 m exit at (0, 0, 12), descending bridge, lower landing and lift).
- **Content:** Outfits are personality-based and Twitch-streamable. Midriff, shoulders, shorts and tasteful cleavage are fine; no nudity, no sheer or see-through clothing, and all characters are clearly adult. (§14). The capture is non-gory and livestream-safe, with no injury shown.

**Cutscene timing (proposed).** The previous §6.2 labels ran from 0:00 to 0:05 in m:ss notation without saying what clock they used. Five seconds cannot contain the pick or the kidnapping dialogue. Those labels are replaced by the cutscene times below. §11 measures the whole first-run segment in minutes, including the time the player spends choosing.

| Shot | Camera | Target time | MVP time |
|---|---|---:|---:|
| Arrival | C1 | 0–4 s (4 s) | same |
| Pick 1 of 8 (v0.7.7; was 1 of 9 in v0.6.9) | C1 | Player-paced, budget 100 s | same |
| Sweet scene after confirmation | C1 | 5 s | same |
| Kidnapping: seven surround her | C2 | 0–3 s | 0–3 s |
| Bosses speak, 4 s each; sector card overlaps each line | C2 | 3–15 s (3 bosses) | same |
| Operator line; drone descends and closes | C2 | 15–20 s | same |
| Drone exits through the floor | C2 | 20–23 s | same |
| Katana drops; optional hero reaction at 24.2–26.0 s; smash cut to T0 | C3, then C4 in Target | 23–26 s | C3 throughout |

**Hatch beats (v0.5.8).** Kidnapping times restart after the sweet scene. The bosses stand at radius 2.25 m while speaking, only **0.25 m** outside the 2 m hatch edge, so they step back **1.35 m** to radius 3.6 m **before** the hatch opens. The step-back takes **1.0 s** and happens at the start of the operator line, inside the existing shot boundaries.

| Beat | Target | MVP |
|---|---:|---:|
| Bosses begin stepping back from 2.25 m to 3.6 m; operator line starts | 15.0 s | 15.0 s |
| Bosses reach 3.6 m | 16.0 s | 16.0 s |
| Drone has descended and closed; operator shot ends | 20.0 s | 20.0 s |
| Hatch leaves start opening (0.6 s) | 20.0 s | 20.0 s |
| Hatch fully open; drone starts down | 20.6 s | 20.6 s |
| Drone reaches (0, −4, 0) and fades into the dark | 22.4 s | 22.4 s |
| Hatch closed | 23.0 s | 23.0 s |
| Katana drops; smash cut to T0 | 23–26 s | same |

The hatch never opens while a boss is inside radius 3.6 m. Skipping a repeat viewing skips these beats.

Kidnapping times restart after the sweet scene. Total scripted opening, arrival + sweet scene + kidnapping: **4 + 5 + 26 = 35 s** in both MVP and Target. **First views play in full; repeat views can be skipped (PROPOSED).** Skipping still equips the katana, keeps the locked lineup and loads T0.

**Intro segment:** the first-run intro segment covers the lounge pick, kidnapping, T0 and the home-base printer room, plus title and hero setup.
- Pairing Lounge intro: **3 min** (180 s) = title and hero setup 40 s + arrival 4 s + pick 100 s + sweet scene 5 s + kidnapping 26 s + transitions and allowance 5 s.
- T0 tutorial lane: **3 min**.
- Home-base printer room: **1 min**.
- **Total intro segment: 7 min.** MVP's 4 s shorter kidnapping does not change the rounded estimate.

#### 6.2.2 T0 tutorial lane (proposed)

An **80 m** greybox lane on the 2 m module. Local origin is the entrance centre; all decks are level in this scene. Spawn at **(0, 0, 2)**, facing +Z, with the katana equipped.

| Z (m) | Element | Lesson | Time |
|---|---|---|---:|
| 0–12 | 8 × 12 m start deck | Run and move the camera | |
| 12–16 | 4 m gap | Jump | |
| 16–24 | 8 × 8 m deck | Run-up | |
| 24–32 | 8 m gap | Jump + air dash | 45 s for Z 0–32 |
| 32–48 | 16 × 16 m combat deck | One training Striker at (0, 0, 42) | 90 s |
| 48–60 | 8 × 12 m run-up deck | Reversed Tide quick-draw prompt: V / D-pad Right | |
| 60–72 | 12 m gap with a **4 m** stepping platform at Z 64–68 | Two **4 m** single jumps. The former wall is decorative; wall run is locked | |
| 72–80 | 8 × 8 m landing deck, **4 m** wide exit at (0, 0, 80) | Walk into the exit to load the home-base printer room | 45 s for Z 48–80 |

- **Training Striker:** reuse R-1, which avoids building the stretch R-5 Drone. It first repeats its basic white `#FFFFFF` slash until the player parries once. Then it repeats the red `#E0402F` low sweep (§9.1) until the player dodges once; the tutorial is the only exception to that move's "S2 onward" rule. During these two lessons it loses no HP or posture. Afterward it fights normally and dies at 0 HP. If the player breaks its posture, show the optional deathblow prompt and explain that a deathblow is required to kill bosses. If the training Striker dies without one, show the same short explanation at the home base before the first boss (**PROPOSED**). Prompts: "White: parry" and "Red: dodge".
- The training Striker drops no scrap; the home-base cache gives the first 30 XP/scrap (§10.1). Show the light string, heavy, Reversed Tide and dodge prompts during or after this lesson.
- Checkpoint at the start and at **(0, 0, 34)** before combat. Use normal fall recovery.
- **v0.6.1:** no wall run or double jump is available in T0, the home base or Sector 1, in any build. Use the stepping platform in every build.

#### 6.2.3 Unity hand-off for the opening

Unity at `4f55c04` goes **Title → Opening (pick card → kidnapping card) → Greybox_Arena (Sector 1, Lian)**. It skips T0 and the home-base printer room. Add **(new scene names proposed)**:
1. Keep `Title` → `Opening`. Turn `Opening` into the 3D Pairing Lounge with C1 and the pick overlay, then the kidnapping Timeline, skippable only on repeat views, using C2 and C3 with optional Target C4 and binding the saved lineup.
2. Add `Assets/_Game/Scenes/Tutorial.unity` (T0) and `Assets/_Game/Scenes/HomeBase_Printer.unity` (home-base instance of K1), and enable both in Build Settings.
3. Change the end of the kidnapping, including skip, to load `Tutorial` instead of `Greybox_Arena`. Wire T0's exit → `HomeBase_Printer`, and the home-base lift → `Greybox_Arena`, spawning at Sector 1 **CP0 (0, 0, 2)** facing +Z on Skybridge Causeway. Start the hero with the katana equipped.
4. Carry the chosen girl, locked lineup, scrap, upgrades, HP, collected-cache flag and first-print flag across scenes in persistent run state. Set checkpoints at T0 and at the home base; never reroll the lineup or grant the cache twice.
5. Build the full Sector 1 route so the entry is actually the start of Skybridge Causeway. Keep direct opening of `Greybox_Arena` for development tests only; the normal run must not bypass T0 or the printer.

### 6.3 Boss banter (sample lines, original)

**v0.6.0:** the optional short gear-tear reaction lines are listed in §2.2 and do not replace these four lines.

Each girl has **four personal lines**, used whenever she is one of the assigned bosses. {chosen} is replaced with the chosen girl's name. Because any combination of girls can appear together, **no line names or depends on another specific rival**. Lines may refer to the chosen girl through {chosen}, to the current speaker, or to the rivals as a group. Subtitles and portraits always come from the speaking girl's `GirlData`.

| Girl | Kidnapping | Boss intro | Phase change | Defeat |
|---|---|---|---|---|
| Lian | "Take {chosen} below. I'll make sure nobody follows." | "You came all this way for {chosen}. Show me your discipline." | "Keep your guard up. I won't ask twice." | "Go on. But ask her how she knew you'd win." |
| Rhea | "Seize her. I'll warm up the foundry." | "Built anything for {chosen}? Let's test it." | "Still standing? Good. I hate short fights." | "Fine. Take the scrap. Ask her what she promised us." |
| Astra | "Take {chosen}. Nothing will get past me." | "{chosen} was never going to leave this tower with you." | "I recalculate. You are harder to predict." | "She told us exactly when you'd arrive..." |
| Noa | "Oh, come on. You picked {chosen}? Really?" | "You picked {chosen}? You didn't even spar with me first!" | "Okay, that one stung. Do it again." | "Ha! Fair win. Weird that {chosen} wasn't even scared, though." |
| Kaede | "Forgive us. This is how it must be." | "I will stand between you and {chosen}. Please draw." | "A fine blade. Now show me more." | "She asked us to be gentle with you. I wonder why." |
| Iris | "Come on, {chosen}, we're taking you downstairs!" | "{chosen} sends her love. Just kidding. I do!" | "New trick! Watch closely." | "Okay, okay! {chosen} said you'd be fun." |
| Vela | "Capture prototype, mark seven. Activate!" | "Does {chosen} know you're testing my equipment without a permit?" | "Fascinating. Adding that to my notes." | "{chosen} designed half these locks herself. Odd, isn't it?" |
| Mireille | "Darling {chosen}, you're coming with us." | "For {chosen}, you climb down the whole tower? How devoted." | "Mm. You're better than you look." | "Run along. She's been counting the minutes." |

**Miyako lines (v0.7.7):** her v0.6.9 boss, sweet, abduction, reunion and mask-slip lines are **retired** with her boss fight and pick. Her new checkpoint lines are voiced (§6.5).


**Kaede optional combat banter (PROPOSED):** first perfect parry: **"Well timed."** First avoided Held Breath: **"You saw it coming. Good."** First non-final posture break: **"Then finish the exchange."** Each plays once per attempt.

- **Sector context line:** at the start of the Sector 3 fight only, whichever girl guards it says: "The Titan Core answers to whoever guards this spire." No girl needs individual giant-growth lore.
- **Between-sector operator comm:** after each sector boss, show one short comm from the next operator in the saved list, cycling in roster order: "You got past {defeated}? We're still waiting at the bottom." After the last sector boss, use: "That's the last sector. You'll find us at the bottom." **v0.7.8 (treaty dialogue, `docs/lore.md:118`; wording PROPOSED):** at the Sector 1 boss intro, the operator comm adds **"Remember the treaty: defeat our champions, and she comes back to you."** Defeat lines stay unchanged, and the bride's mask-slip line stays unchanged for ending A. The Sector 4 comm lines from v0.6.9 are **retired** with Sector 4 (v0.7.7). The chosen girl's foreshadowing message follows. Her own messages never name a rival.
- **Final engine banter (data-driven):** build all final-fight speakers from the saved `operatorIds` list: **the four unpicked girls who were not bosses this run** under Option B, in both MVP and Target (§7.2). Never hard-code a speaker.
  - **Intro:** operator 1 says "All seven of us built this. Let's see you break it." The v0.6.9 picked-Miyako variant, "We built this together. Let's see you break it.", is retired (v0.7.7).
  - **Phase changes and mid-fight:** rotate through the operators in order. Each operator uses her own final-operator line from the table below. With four operators, use operators 2, 3 and 4 for the next three beats; cycle back to operator 1 if more banter is needed.
  - **Defeat:** silence, then the chosen girl's portrait and line: "You did it..."

| Girl | Final-operator line |
|---|---|
| Lian | "Hold formation. {chosen} stays where she is." |
| Rhea | "You really made it all the way down here!" |
| Astra | "Every route led you to us. {chosen} knew it would." |
| Noa | "If I can't stop you myself, this thing will!" |
| Kaede | "Please turn back. It isn't too late." |
| Iris | "Surprise! Did you miss us?" |
| Vela | "Careful, that arm is still under warranty." |
| Mireille | "So close to {chosen}. And yet so far." |

**Per-girl opening and ending lines (PROPOSED wording; engagement scene lines updated in v0.7.8):** from [`cinematic-spec.md`](cinematic-spec.md). Used when that girl is chosen.

| Chosen girl | Sweet scene | Abduction (20.6–22.4 s) | Reunion | Mask slip |
|---|---|---|---|---|
| Lian | "I accept. Tomorrow, you marry into my House. Stand with me." | "Remember this route!" | "You came all the way down for me. Stand at ease; you've earned it." | "Excellent discipline. From now on, you answer only to me." |
| Rhea | "Ha! Engaged to me, then. My House will fix whatever you break." | "Hey! Let me go!" | "You came all the way down for me! Knew you were tough." | "I'm welding the doors shut. I'll make us matching chairs." |
| Astra | "Of all the alliances here, I'm glad you chose my House." | "Follow me down." | "You came all the way down for me. I watched for you." | "I erased every other route. Isn't that peaceful?" |
| Noa | "All right, fiancé. Let's see how our Houses get along." | "Come find me, partner!" | "You came all the way down for me. Took you long enough, partner." | "Permanent partners, remember? Sorry, no returns." |
| Kaede | "Thank you. My House welcomes you, and I will stand beside you." | "Please come after me." | "You came all the way down for me. Please, rest now." | "Please stay. I've planned your schedule for next year." |
| Iris | "My House! Our wedding view will be the best in the tower." | "I'll be downstairs!" | "You came all the way down for me! Best entrance ever!" | "I checked every window. No flying off without me!" |
| Vela | "Oh, wonderful! My House has so much to show its newest member." | "This wasn't my design!" | "You came all the way down for me! Just as I calculated." | "I built you a room with no exits. Very efficient!" |
| Mireille | "A lovely union. Save me the first dance tomorrow." | "Save me a dance!" | "You came all the way down for me. Right on time for our dance." | "The others have left. We'll keep dancing forever." |

If a personal ending line is missing, use the shared fallback: **"You came all the way down for me."** or **"Now nobody else gets to choose. Not them. Not you."**

- **Dialogue budget (v0.6.6):** 8 girls × 4 boss lines = 32, plus 8 final-operator lines = 40. Add 8 girls × 4 chosen-girl lines (sweet scene, abduction, reunion, mask slip) = **32**, for **72 personal lines**. Kaede's 3 optional combat lines bring the total to **75**. **v0.6.9:** Miyako added 3 boss lines, 1 optional Phase 3 line and 4 chosen-girl lines; **v0.7.7:** those are retired, and she adds the checkpoint lines in §6.5 instead; other dedicated boss docs may add optional banter. Shared extras: 1 kidnapping operator line, 2 between-sector comm lines, 1 sector line and 2 final-fight lines (intro and chosen girl's defeat reaction), plus 2 shared ending fallback lines. The chosen girl's between-sector comm messages remain shared text shown with her portrait. MVP uses the same data; it can ship with the shared intro and one shared mid-fight line ("She's watching, you know.") if the personal operator lines are not wired yet. The protagonist adds no dialogue.

**Campaign connections (v0.5.3).** Sector-to-sector transfer details below are **(proposed)**.

- **Skybridge Causeway → Foundry Stacks:** after the Sector 1 boss and post-boss printer, the hero takes a downward drop shaft to the Foundry Stacks.
- **Entering the Crown Spire:** the Crown Spire hangs downward from the underside of the megastructure. Its **base is its top**, where it attaches to that underside. From the previous sector's post-boss printer (**Foundry Stacks** in both MVP and Target), the hero rides a downward transfer lift through the megastructure's lower hull. It stops at the **Crown Anchor**, a deck inside the attachment point. The hero walks horizontally through the Anchor's 6 m × 6 m gate onto the first outer deck of the spire.
- **Descending the Crown Spire:** three tiers spiral around the hanging spire, each descending **16 m**, for **48 m** in total. Use downward CR2 lifts (8 m in 2.0 s, the same lift running in reverse), descending 4 m lanes and jumps down to lower platforms. The Crown Spire Target route requires double jump, wall run, wall jump, and cliff dive with self-catch after the corresponding bosses. Both MVP and Target use these traversal gates; there is no MVP acrobatics bypass (§5.1). Keep gravity normal and keep every walkable deck, printer and character upright. Only the outer silhouette tapers downward: rebuild or reorient the decorative shaft and outer spires, and place the tower segments from wide at the Anchor to narrow at the tip. Reuse the CR1–CR4 pieces rather than rotating whole rooms upside down. No extra traversal time is needed; §11 keeps 2.5 min.
- **Sector 3 greybox (v0.5.8):** layout, coordinates, squads, checkpoints, energy-ring placement, vestibule and drop depth are in [`sector3-greybox-spec.md`](design/sector3-greybox-spec.md). Adopted values: transfer lift **12 m** (Y +12 → 0); route centreline radius **24 m**; central spire radius **9 → 7 → 5 m**; **100 m** per tier, **300 m** descent; tip at **Y = −48**; arena centre **(23.81, −48, 77)**, offset beside the spire; the last 4 m of the 10 m K2 corridor is the boss-gate vestibule with CP2; drop shaft **32 m** down to the Bottom's final approach at **Y = −80** (PROPOSED depth).
- **The tip:** the Titan arena is the 48 m platform at the lowest tip of the spire, after the pre-boss printer and boss gate (§8.3). Keep the arena open above it for at least 30 m; the underside of the megastructure is visible far above.
- **Exiting to the Bottom:** after the Titan's final deathblow, shrink and defeat banter, the player collects the boss gear and leaves through the exit arch onto a short bridge attached to the tip. This bridge reaches the **post-boss printer** platform for final upgrades (§11, segment 14). Beyond the printer is an **8 m × 8 m** controlled drop shaft with a cyan edge. The hero steps in and drops straight down; a fade covers the scene load, and the braking field lands the hero without damage at the start of **the Bottom's final approach** (§11, segment 15). After the final approach, the hero enters the **Cradle Chamber** through its 180° vestibule and doorway (§8.4). This drop never triggers fall damage.
- **Art update:** World's concept images and skybox prompts show an upright Crown Spire, and the skybox prompts place Sector 1 lowest and Sector 3 highest. Only concept images and proposed modular pieces exist, so the change is cheap. For final backdrops, show the hanging spire and make each later sector visibly deeper than the one before it.

### 6.4 Locked fighting styles and per-girl kits (v0.5.8)

Source: REX MODE's roster list, relayed Jan 1, 2027. The styles are locked. **Every timing, damage and placement number in this section is PROPOSED** unless it cites the GDD. Telegraphs keep the existing design: **white `#FFFFFF` = parryable, red `#E0402F` = dodge / unparryable** (GDD §8 top and §9.1). Personal colors never replace them.

**Shared slot rules:** girls in one sector slot keep that slot's HP, segments, posture, arena, lock-on, scrap, slot traversal reward and deathblow rules. Per-girl kits change moves, not slot stats. Only the Sector 3 boss, Astra or Vela, has Titan growth and giant punch. **v0.6.1: fixed boss assignment is decided** (§7.2).

| Girl | Kit | White (parry) | Red (dodge) | Openings and notes |
|---|---|---|---|---|
| **Rhea** | Heavy gauntlet brawler | Piston jab → hook, uppercut, overdrive flurry | Ground slam, grab and toss, shoulder ram, vent burst | **Super armor** on listed moves (§8.2). Slot HP: **2 × 280 MVP / 2 × 360 Target (decided)** |
| **Noa** ([`boss-slot2-noa.md`](boss-slot2-noa.md)) | Twin-revolver gun-kata: pistol-whips, kicks, point-blank shots | **Quick-draw shots**: projectiles; a **perfect parry deflects** them back at her (GDD §4.2 projectile rule); a normal parry or guard destroys them | **Fan-the-hammer spray**: short cone, 6 m, 60°; dodge sideways. **Lasso yank**: pulls the player 4 m toward her; dodge sideways or dash with i-frames. The follow-up is a **white point-blank shot** (**0.70 s** warning), which can be parried and counts toward her **6-shot** reload | **Reload opening:** after a spray, or after 6 shots, she reloads for **1.5 s** and is open to hits. No super armor |
| **Astra** | Unchanged Conductor | Energy bolt volley, energy lance | Pull wave | Titan growth unchanged |
| **Kaede** ([`boss-slot1-kaede.md`](boss-slot1-kaede.md)) | Stoic iaido swordswoman, teleport dashes | **Quick-draw slashes**: narrower white cuts, **90–120°**, up to **3.0 m**, including a two-slash draw string in Phase 1 | **Delayed area slash**: she sheathes, a red circle of radius 3.5 m forms around her, and the slash lands after **1.0 s**; leave the circle | **Teleport dash:** shows a **0.30–0.40 s** warning (**0.40 s** in Phase 1; **0.30 s** in Phase 2, **0.40 s** for rear teleports), marking an indigo destination diamond. Then she vanishes and reappears up to 6 m away in **0.25 s**, with no hitbox; only after arrival does the full attack warning start. **No spectral blades** anywhere in her kit |
| **Lian** | Proud general, crescent glaive, on foot | **Sweeping arcs**: wide glaive combo, 150° arcs, 4 m reach. **Spinning combo**: three white spins | **Charging thrust** (the slot's red dash charge, 0.8 s tell). **Spinning low sweep** (red, **0.80 s** tell, jump) | The horse stays a back-burner stretch entrance only; the fight is on foot |
| **Mireille** ([`boss-slot1-mireille.md`](boss-slot1-mireille.md)) | Ballet fencer: pirouettes flow into rapier thrusts | **Thrust flurry** and **pirouette cuts**. **Rapier echoes** repeat each hit of her **white thrust and pirouette attacks** **a fixed 0.40 s later**. Red attacks, her stance and her counter create no echoes. Perfect-parrying the **final echo** extends her recovery by **0.20 s**, unless that parry causes a stagger or break. Each echo is white and is parried on its own beat with a fresh press | **Leaping lunge**. **Rapier-echo volley**: three red echoes in a line, 0.40 s apart; dodge through or away | **Riposte (en garde counter stance):** the tell is a low en garde pose, blade tip level, held **1.2 s**, with a soft chime and **no telegraph color**, because it is not an attack. If the player hits her during the stance, the countered hit deals **no damage or posture** to her, and she counters with a white thrust (**0.40 s** startup) that can be parried. **Punish:** do not attack during the stance; when it ends she recovers for **0.8 s**, open to hits |
| **Iris** | Airborne acrobat, playful taunting | **Boomerang ring throws**: rings fly out and return; both passes are white and parryable | **Thruster dive kick**: red landing circle, radius 3 m. **Ring trap**: a ring drops around the player, red circle radius 2.5 m, and closes after **1.2 s**; dash out | Taunts between strings are cosmetic. **Sector 2; no Titan phase.** Add a white capoeira-inspired spinning kick after a wall leap (**PROPOSED**) |
| **Vela** | Gadget and gravity fighter built around turrets; talkative | **Prism beams**: straight white beams, parry or sidestep | **Gravity well**: red **#E0402F** circle, radius **4 m**. Warning **0.80 s**: center follows the player for 0.40 s, then locks. Pull lasts **1.0 s** at **2.5 m/s** in Phases 1–2 and **3.0 m/s** in Phase 3. The **gravity slam** follows in the same circle at **1.80 s**, hitting every height; dash out before the slam | **Turrets and drones:** up to 2 small turrets, 20 HP each, firing white bolts; turrets last 16 s. **Drones (Target):** none in Phase 1, **1** in Phase 2, **2** in Phase 3; **10 HP** each, hover at 1.3 m, last **12 s**, and fire white bolts (0.70 s warning) every 3.5 s. Only one gadget fires at a time, during Vela's recovery or idle. Gadgets drop no XP/scrap or refills. **Misfire opening:** every **12 s** one invention misfires and she spends **2.0 s** fixing it, open to hits. Indigo `#2F55D4` stays |

- **Kaede spectral blades:** none are present in the current docs, and none are added. Her kit uses only her own blade and teleport dashes.
- **Echo timing and tempo:** 0.40 s is a fixed delay (v0.5.9). Sector 1 stays at 180 BPM, where one beat is 0.333 s; the echo is not tied to the beat unless Audio asks otherwise.

### 6.5 Miyako (G9), the hero's bodyguard and healer (v0.7.7)

- **Role — DECIDED (REX MODE, relayed by coordinator 8:35 PM):** Miyako is no longer a boss and no longer pickable. She is the hero's bodyguard and healer, the champion of his own House. The lore agrees: `docs/lore.md:64-68` ("Miyako is the champion of the hero's own House: his bodyguard and healer"; "She is not a love interest or a possible bride, because she belongs to his own House") and `docs/lore.md:112-116` ("She is no longer pickable and no longer a boss. The pick screen goes from nine girls to eight, and the Engine always has four operators."). Elf's art note agrees (`docs/boss-art-answers.md:35-40`). This replaces the v0.6.9 decision (added and pickable, stretch Sector 4 boss).
- **Retired with the boss fight** (**DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**; no replacement): her boss stats (3 × 340 HP, posture 120 / 150 / 160), curse bolts, curse stacks, the lethal curse heal, ward lanterns, the curse-death fairness cue, her gear-tear, the 120 XP/scrap reward and **Lantern Exchange**. The curse could kill; that rule goes with the fight. [sector4-miyako-stretch-spec.md](sector4-miyako-stretch-spec.md) and [sector4-handoff.md](sector4-handoff.md) are **SUPERSEDED**.
- **Where she is — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** a **stationary checkpoint healer**, not an AI companion that follows the hero. The treaty bars her from fighting but "says nothing about medicine. She waits at the checkpoints, heals him and insults him while she does it" (`docs/lore.md:52`, `:67`).
  - **Rest checkpoints:** she stands in S1-RC, S2-RC, S3-RC and FINAL-RC, beside the rest pad. Resting already refills HP, mana and stamina (GDD §10.1), so her healing is shown, not a new rule: she raises her staff, a soft jade **#7FE0B0** heal glow plays, and she says one voiced line.
  - **Home base:** the lantern annex (E4) becomes **Miyako's infirmary** and is open from the first home-base visit, including the visit after T0 (§10.6).
  - **Not in combat, jump quests or boss arenas.** She never fights, never draws enemy attacks and never needs navigation AI. This keeps AI risk low before the Jan 28 deadline.
  - **Presentation:** reuse her outfit and staff models (`docs/lore.md:115`), recoloured to pale jade and matte ivory (§14). She is clearly adult and stays in her full outfit; there is no gear-stripped state for her now.
- **What the player gets from her — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** no stolen ability, because there is no fight to steal from. The player gets the checkpoint healing that already exists, plus her lines. Lantern Exchange (15 HP heal, 45 HP cap per boss encounter, 35 mana) is **retired**; the hero has no healing ability. Signature slots stay **one in MVP and three in Target**, filled by sector bosses 1–3. The curse mark is **retired**; no enemy applies curse stacks.
- **Checkpoint lines (wording PROPOSED, original; voiced — **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**; always subtitled; the hero stays silent).** Voice clips, in table order: `vo_miyako_s1_rest`, `vo_miyako_s2_rest`, `vo_miyako_s3_rest`, `vo_miyako_final_rest`, `vo_miyako_infirmary_first`, `vo_miyako_infirmary_again` and `vo_miyako_after_death`. If a clip is missing, the subtitle still shows. Resting again or leaving the rest area stops her previous line. One line per rest, in this order, then cycle. Lines play over gameplay and never lock input.

| Rest | Line |
|---|---|
| S1-RC | "Already bleeding? Sit down. And stop looking at me like that." |
| S2-RC | "Hold still. I've patched up soldiers with more sense." |
| S3-RC | "You're still alive. Annoying, but convenient." |
| FINAL-RC | "Last one. Go and get her, then. Try not to make me do this again." |
| Home-base infirmary, first visit | "Your House sends its champion to carry bandages. Wonderful." |
| Home-base infirmary, later visits | "Back again. Sit." |
| After a death, at the respawn rest (optional) | "You died. I noticed. Everyone noticed." |

- **Pick, slots and operators:** pick 1 of 8. The slot chains are unchanged (§7.2). The Heptarch Engine always has **four** operators, and plinth 5 always stays dark.
- **Sector 4 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** cut entirely, and the cut is final. Sector 3's post-boss printer leads to the drop shaft and the final approach on every route (`docs/lore.md:114`). See §8.5 for the options weighed.
- **Ending — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** **Ending A** is final. Miyako stays out of the ending: she is not shown and has no lines in it. The chosen bride's reunion and mask slip play unchanged. Options B (Miyako reacts at the door) and C (Miyako in the plan) are dropped. Miyako is not a love interest or possible bride (`docs/lore.md:68`).
- **Death screen (lore, PROPOSED, `docs/lore.md:54-62`):** the line depends on what beat the hero, for example "You now belong to House {boss}." This is a lore proposal, not part of the Miyako role change; listed here so it is not lost.

### 6.6 Audio hooks per girl (v0.5.8, PROPOSED)

| Girl | Signature sounds |
|---|---|
| Lian | Heavy polearm whoosh, long sweeping arc, armor clink on spins, boot stomp on the charging thrust |
| Rhea | Furnace roar, hydraulic piston hiss, irregular overdrive loop with no regular pulse, heavy armor thud on armored hits (`enemy_armored_hit`), gauntlets knocked together |
| Astra | Bell-like chimes, orbital whir, crystalline disc hum, Titan Core lock pulse |
| Noa | Revolver cock and hammer click, sharp gunshot, one combined fan-burst clip preceded by a red alarm, bullet deflect ping, lasso rope whip, cylinder reload spin |
| Kaede | Sheath click, fast draw ring, teleport whoosh with a short air snap, delayed slash release |
| Iris | Ring spin whir, boomerang return flutter, thruster burst, light taunt sting |
| Vela | Prism chime, gravity hum, turret deploy clack, drone buzz, misfire sputter and wrench clank |
| Mireille | Ballet shoe tap, rapier swish, echo shimmer when the echo is created, flash tick 0.20 s before impact, en garde stance chime, riposte ring |
| Miyako (bodyguard and healer, v0.7.7) | Voiced rest-stop and infirmary lines (`vo_miyako_*`, §6.5); staff knock `miyako_staff_knock_01` and heal chime `miyako_heal_complete_01` at rest stops; the curse, lethal-warning and ward-lantern sounds are retired with the fight (§6.5) |


**Audio decisions (v0.6.8):**
- **Astra and Vela shutdown:** the 2.5 s shutdown sound starts with the shrink and **overlaps the gear-tear**; during the gear-tear it is **ducked** under the gear-tear sounds. Play it once and do not restart it. The gear-tear sounds are not ducked.
- **Rhea overdrive:** her overdrive loop is irregular hydraulic hiss and throb with **no regular pulse**, matching her off-tempo fight. Attack warnings stay clearly audible above it.
- **Mireille echo shimmer:** `mireille_echo_shimmer` plays **when the white echo is created**. The flash tick plays at **−0.20 s**, 0.20 s before impact. The audio notes at the end of [boss-slot1-mireille.md](boss-slot1-mireille.md) §10.3 are the canonical timing. The 0.40 s delay remains the gameplay delay of the hero's Second Step echo.
- **Noa fan-the-hammer:** the burst stays **one combined cosmetic sound clip**, not separate per-shot clips. A **red alarm** warns the player during the red warning before the burst.

**Audio Mixer routing (v0.6.8, decided; audio request agreed by the coordinator):**
- All stingers, including **`phase_transition_stinger_01`**, go under **`SFX/Stingers`**, not the former `Music/Music_Stings`.
- The **Music** bus contains only **`Music_Sector`** and **`Music_Boss`**. Muting the Music bus during capture therefore does not silence the phase-transition stinger.
- **Phase-transition timing:** the 2.667 s (exactly 8/3 s) transition timer and `phase_transition_stinger_01` both measure from the **same point, the start of the non-final deathblow**, and both end when the next phase starts (§8.1). Do not start a second full 2.667 s timer after the deathblow lock ends.
- **Unity at `4774a77`:** `e7719e4` routes deathblow, nameplate and phase-transition stingers through `SFX/Stingers`. The alignment of the 2.667 s transition timer is still in progress in Unity (§13.1).

Music production remains on hold while REX MODE and Elf decide who owns it.

---

## 7. The 8-girl structure problem

**Problem:** The player picks any of the 8 girls. The bosses must come from the **seven girls the player did not pick**. The ending must work for every pick. Building eight fully unique boss fights is too much for the jam.

### 7.1 Approved solution: modular boss framework, all eight girls eligible

Build **three fighting-style archetypes** and **eight distinct character presentations**. Each girl keeps her locked fighting style (§6.4). Iris is now the default second boss while keeping her own acrobat kit on the Conductor presentation base.

| Sector slot | Boss chain (PROPOSED order) | Slot reward |
|---|---|---|
| 1 — Skybridge Causeway | **Lian → Kaede → Mireille** (Duelists) | **Double jump** + her signature ability |
| 2 — Foundry Stacks | **Iris → Rhea → Noa** | **Acrobatics pack** (wall run, wall jump, cliff dive and self-catch) + Iris's capoeira-inspired kick style, or the replacement girl's own signature ability |
| 3 — Crown Spire | **Astra → Vela** (Conductors) + shared Titan growth module | Her signature ability |

1. **Coverage:** the player removes only one girl. Every slot has at least two girls, so at least one remains in every slot for every pick.
2. **Each girl is herself in combat.** She uses her own face, hair, outfit, palette, weapon, VFX tint, nameplate, banter and locked kit. The picked girl never appears as a boss in that run.
3. **Shared rig:** all eight girls use one adult humanoid rig. Weapons no longer have to share one grip within an archetype (§6.4).
4. **Rewards (v0.6.1):** traversal packs belong to the **slot**. Signature abilities belong to the **defeated girl** (§10.2).
5. **Duelist assets (PROPOSED):** the Sector 1 arena, stats and controller framework are shared, but each girl loads her own moveset. Unity currently loads one shared Duelist moveset through `GreyboxArenaBootstrap.LoadBossArchetype()`. Keep `DuelistArchetype.asset` for Lian and create **`Assets/_Game/Resources/Boss/KaedeArchetype.asset`** and **`MireilleArchetype.asset`**. Route by saved lineup. Kaede emits **`OnKaedeTeleport`** (Warning, Departed, Arrived, Cancelled), **`OnKaedeSheathed`** and **`OnKaedeBanter`** ([`boss-slot1-kaede.md`](boss-slot1-kaede.md) §10).
6. **Giant punch:** the Crown Spire's Titan Core gives giant growth to Astra, or to Vela if Astra is picked (§8.3). Iris no longer has a Titan phase.

### 7.2 Selection rule: fixed boss slots with replacement (v0.6.1)

**Decided by REX MODE:** fixed boss assignments replace the former random lineup. Each girl has an assigned boss slot; if the player picks her, the next girl in line fills it. The default order is **Lian → Iris → Astra → Heptarch Engine**. REX MODE's latest decision places Iris in slot 2. The replacement order inside each slot is **PROPOSED**.

Resolve the lineup **once per run**, when the player confirms the chosen girl. The same pick always gives the same lineup.

**Ordered list (PROPOSED):** `[Lian, Kaede, Mireille, Iris, Rhea, Noa, Astra, Vela]`.
1. Remove the picked girl from a copy of this list.
2. **Option B (recommended for MVP and Target):** fill each active slot with the first remaining girl assigned to that slot. Picking a girl changes only her own slot.
3. **Option A:** fight all remaining girls, grouped by slot. For the last two, fight Vela before Astra so that Astra, when available, is the last girl boss and receives the Titan phase.
4. **End of a chain:** there is no wrap-around and no duplicate.
5. **Rhea and Noa:** both remain in Sector 2, the Foundry, as the reserves behind Iris. **Picking Rhea keeps Iris** in slot 2, as does picking any girl other than Iris. Picking Iris gives Rhea. **Noa fills slot 2 only when Iris is picked and Rhea is unavailable.** In Option A, Noa follows Rhea.
6. Save the picked girl, resolved lineup, operators and roster version. Death, boss retry, scene reload and quit/continue restore the saved lineup.

| Picked girl | Slot 1 — Skybridge | Slot 2 — Foundry | Slot 3 — Crown Spire | Final | Target Heptarch operators | Target rewards, slot 1 → 2 → 3 |
|---|---|---|---|---|---|---|
| Lian | **Kaede** | Iris | Astra | Heptarch Engine | Mireille, Rhea, Noa, Vela | Double jump + Foldstep Draw → acrobatics pack + Wheelstep Rhythm → Pocket Astrolabe |
| Kaede | Lian | Iris | Astra | Heptarch Engine | Mireille, Rhea, Noa, Vela | Double jump + Command Sweep → acrobatics pack + Wheelstep Rhythm → Pocket Astrolabe |
| Mireille | Lian | Iris | Astra | Heptarch Engine | Kaede, Rhea, Noa, Vela | Double jump + Command Sweep → acrobatics pack + Wheelstep Rhythm → Pocket Astrolabe |
| Iris | Lian | **Rhea** | Astra | Heptarch Engine | Kaede, Mireille, Noa, Vela | Double jump + Command Sweep → acrobatics pack + Foundry Piston → Pocket Astrolabe |
| Rhea | Lian | Iris | Astra | Heptarch Engine | Kaede, Mireille, Noa, Vela | Double jump + Command Sweep → acrobatics pack + Wheelstep Rhythm → Pocket Astrolabe |
| Noa | Lian | Iris | Astra | Heptarch Engine | Kaede, Mireille, Rhea, Vela | Double jump + Command Sweep → acrobatics pack + Wheelstep Rhythm → Pocket Astrolabe |
| Astra | Lian | Iris | **Vela** | Heptarch Engine | Kaede, Mireille, Rhea, Noa | Double jump + Command Sweep → acrobatics pack + Wheelstep Rhythm → Field Prism |
| Vela | Lian | Iris | Astra | Heptarch Engine | Kaede, Mireille, Rhea, Noa | Double jump + Command Sweep → acrobatics pack + Wheelstep Rhythm → Pocket Astrolabe |

**Bold** marks a replacement for the picked default girl. Every row grants double jump from slot 1 and wall run, wall jump, cliff dive and self-catch from slot 2. The replacement girl's gear supplies the visual flavour: Rhea's furnace vents or Noa's revolver-rig stabilizers replace Iris's thruster fins. Only Iris gives **Wheelstep Rhythm**, the capoeira-inspired kick style. Rhea gives **Foundry Piston** and Noa gives **Catchline Draw** instead.

| Picked girl | Option A order (PROPOSED) | MVP operators under Option B |
|---|---|---|
| Lian | Kaede → Mireille → Iris → Rhea → Noa → Vela → Astra → Heptarch Engine | Mireille, Rhea, Noa, Vela |
| Kaede | Lian → Mireille → Iris → Rhea → Noa → Vela → Astra → Heptarch Engine | Mireille, Rhea, Noa, Vela |
| Mireille | Lian → Kaede → Iris → Rhea → Noa → Vela → Astra → Heptarch Engine | Kaede, Rhea, Noa, Vela |
| Iris | Lian → Kaede → Mireille → Rhea → Noa → Vela → Astra → Heptarch Engine | Kaede, Mireille, Noa, Vela |
| Rhea | Lian → Kaede → Mireille → Iris → Noa → Vela → Astra → Heptarch Engine | Kaede, Mireille, Noa, Vela |
| Noa | Lian → Kaede → Mireille → Iris → Rhea → Vela → Astra → Heptarch Engine | Kaede, Mireille, Rhea, Vela |
| Astra | Lian → Kaede → Mireille → Iris → Rhea → Noa → Vela → Heptarch Engine | Kaede, Mireille, Rhea, Noa |
| Vela | Lian → Kaede → Mireille → Iris → Rhea → Noa → Astra → Heptarch Engine | Kaede, Mireille, Rhea, Noa |

**Arena consistency:** each girl fights in her assigned slot under Option B. If a slot is ever filled by a girl from another slot, load **her own assigned arena** at the end of that corridor (**PROPOSED**). For Option A, reuse the three arenas, with each girl in her assigned arena. The Foundry needs the acrobatic changes in §8.2.

**Interim substitute fallback (v0.6.4, PROPOSED):** if a substitute is not ready when a new run starts, skip to the next ready unpicked girl in that slot. If none is ready, keep the assigned substitute and give her the slot's default moves as a placeholder kit. Preserve the slot's traversal reward and recalculate operators for the actual lineup. Save the result for retries and reloads. Full rules: [`parallel-work-breakdown.md`](parallel-work-breakdown.md) §c; per-pick matrix: [`integration-checklist.md`](integration-checklist.md) §3. At `45da707`, Rhea and Noa reuse Iris's fight as a stub.

**Noa debug spawn and availability checks (v0.6.8, PROPOSED):** from [boss-slot2-noa.md](boss-slot2-noa.md) §1.1 and its build order.
- **Availability:** decide availability once, when a new run resolves its lineup. If the player picked anyone other than Iris, slot 2 is Iris. If the player picked Iris, slot 2 is **Rhea** when Rhea is available and **Noa** when Rhea is unavailable. Never choose the picked girl. In Option A, Noa follows Rhea.
- **Debug spawn:** add a development-only override that spawns Noa (`G4`) in slot 2. Allow it **only if Noa was not picked**. Noa is a Target reserve and is available in MVP through this debug override.
- **Save the result:** for either case, recalculate operators from the actual bosses: all girls except the picked girl and the actual bosses, in roster order. Save the overridden or resolved lineup so retry, scene reload and quit/continue keep the same girl.
- **Spawn:** `Sector2FoundryBootstrap.SpawnBoss()` should attach the separate `NoaBossController` only for `G4`, behind a debug flag at first; use the old stub if her asset is missing, and never attach both controllers. Leave Iris and Rhea unchanged.
- **Acceptance checks:** pick each of the eight girls and confirm the table above; pick Iris with Rhea available → Rhea; pick Iris with Rhea unavailable → Noa; the debug override to Noa succeeds unless Noa was picked; retry keeps the saved choice. Run Noa through both deathblows, the gear-tear (acrobatics, 100 XP/scrap and Catchline Draw) and the exit.
- **Unity at `4774a77`:** `BossSlotResolver.Resolve()` only skips the picked girl. It has no availability check, and there is no debug override, so Noa is reachable only through an existing saved lineup that names her.

**MVP:** uses Slots 1, 2 and 3, then the Heptarch Engine, with the same lineup as Target. Sector 2 is shortened; Iris, or Rhea if Iris is picked, grants the acrobatics pack (§11, §15).

**Miyako (v0.7.7) — DECIDED (REX MODE, relayed by coordinator 8:35 PM):** she is not in this ordered list, not pickable and not a boss. The intro is **pick 1 of 8**. The route is **Sector 3 post-boss printer → drop shaft to the Bottom → final approach** on every pick. The boss-swap rule is unchanged: each girl has an assigned slot, and if the player picks her, the next girl in that slot's chain fills it (slot 1 Lian → Kaede → Mireille; slot 2 Iris → Rhea → Noa; slot 3 Astra → Vela). The eight rows above are the complete lineup table.

**Heptarch operators:** in Option B, every **unpicked girl who was not a boss**, in ordered-list order, operates the engine in her normal outfit: **4 in both MVP and Target**. In Option A, every unpicked girl has been fought; the **first five defeated girls in fight order** appear as holograms in their gear-stripped plug suits, and the other defeated girls speak through the portrait strip (**PROPOSED**). The chosen girl never operates the engine. The **Heptarch Engine remains the final boss**.

**Operator order on plinths and for speakers (v0.6.7, PROPOSED):** use the roster order above, **Lian → Kaede → Mireille → Iris → Rhea → Noa → Astra → Vela**, keeping only the girls who are operators in this run. Do not sort by girl ID. Save this order in `RunLineup.operatorIds`.

- **Plinths:** `operatorIds[0]` → **P1**, `operatorIds[1]` → **P2**, `operatorIds[2]` → **P3**, `operatorIds[3]` → **P4**. **P5 stays dark** for all eight picks, in both MVP and Target (v0.7.7). The portrait strip uses the same order.
- **Speakers:** use the same list. **P1** speaks the final intro, **P2** speaks the Phase 2 transition and the MVP mid-fight line, and **P3** speaks the Phase 3 transition. Target assists rotate from P1 through P4; the assisting operator speaks her assist line. Extra lines cycle from P1 again. Between-sector operator comms cycle through the same list.
- Example: picking Rhea gives **P1 Kaede, P2 Mireille, P3 Noa, P4 Vela**, with P5 dark. Retries and reloads keep the saved order.
- If an interim fallback changes a boss, rebuild the operator list from the actual bosses when the run starts, using this same order.
- **Miyako (v0.7.7):** she is never an operator, never a boss and never the chosen girl. Operators are always **4**.
- **Unity flag — fixed in code:** at `9490059`, `LineupRoller.Roll()` sorted operators by `GirlData.order`, which follows girl IDs. Since **`bf13ad8`**, `LineupRoller.OrderOperators()` sorts by roster order, and `CradleChamberBootstrap` applies that order to saved lineups too. The same four girls remain operators.
- Build and test details: [`heptarch-build-order.md`](heptarch-build-order.md) §2.

#### Linear corridor progression (v0.6.1)

Each run is **linear corridor progression**: a one-way corridor with robot mob encounters before each girl boss, then that girl boss, then a printer checkpoint and the next corridor. There is no required backtracking. Skybridge Causeway, Foundry Stacks and Crown Spire become these corridors; optional caches may sit on short side branches. The last corridor leads to the Heptarch Engine.

#### How many boss fights (v0.6.1, PROPOSED)

Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The internal floor is 30+ minutes and the internal target is 45–60 minutes. For comparison, QA estimates the current run at about 20.5 minutes for a skilled player and about 33 minutes for a first clear (§10.5). Minutes below are first-run estimates.

| Option | Fights in a run | Time breakdown | Total |
|---|---|---|---:|
| **A. Every remaining girl** | **7 girl bosses + Heptarch Engine = 8 fights**. With eight girls and one picked, eight girl bosses would require adding another girl | Intro 7 + 7 × 5.5 (1.0 corridor, 1.0 robot mob, 3.0 short boss fight, 0.5 printer) = 38.5 + final approach 2.0 + Heptarch 6 + ending 2.5 | **56 min** |
| **A with a ninth girl boss** (historical comparison) | 8 girl bosses + Heptarch = 9, or 7 + Heptarch if that girl is picked | Add one 5.5 min encounter to Option A | **61.5 min** |
| **B. Target** | **3 girl bosses + Heptarch Engine = 4 fights**; 4 other girls are reserves and operators | Existing §11 route | **54.5 min** |
| **B. MVP** | **3 girl bosses + Heptarch Engine = 4 fights**; 4 other girls are reserves and operators | §11 route with shortened Sector 2 | **51 min** |

Option A needs shortened girl fights and all eight girls fightable. Both options are planned against the internal 45–60 minute target.

**Recommendation (PROPOSED):** **Option B for MVP and Target**. It reuses the current sectors, arenas and pacing. Switch to Option A only if REX MODE confirms that every other girl must be fought.

#### Unity implementation sketch

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public static class BossSlotResolver
{
    // ordered: BossRoster.girls in the fixed v0.6.1 order.
    // activeSlots: Target = 1, 2, 3; MVP = 1, 2, 3.
    public static List<string> Resolve(IList<GirlData> ordered, string pickedId,
                                       IList<int> activeSlots, out List<string> operators)
    {
        var remaining = ordered.Where(g => g.id != pickedId && !g.isOptionalSector4).ToList();
        var bosses = new List<string>();
        foreach (var slot in activeSlots)
        {
            var girl = remaining.FirstOrDefault(g => g.bossSlot == slot && !bosses.Contains(g.id));
            if (girl == null) throw new InvalidOperationException("No boss available for slot " + slot);
            bosses.Add(girl.id);
        }
        operators = remaining.Where(g => !bosses.Contains(g.id)).Select(g => g.id).ToList();
        return bosses;
    }
}
```

Keep the existing `RunLineup` saved structure so kidnapping, encounters and holograms still read `bossIds` and `operatorIds`. Remove lineup selection by seed; an old saved seed field may be ignored for compatibility. Combat randomness, such as Rhea's timing variants, keeps its separate combat RNG. The results screen and pause menu show the chosen girl and roster version. In the Editor and development builds, a debug override may force individual slots to any eligible unpicked girl for testing; reject the picked girl and duplicates. Validate unique IDs and eight main girls on the roster.

### 7.3 Build cost

Rough estimates in person-days, to be checked after the vertical slice. They cover the boss and main-cast work only, not levels, robots or the hero.

| Work item | Target | MVP |
|---|---|---|
| Shared boss framework (controller, posture, deathblow, data) | 2 | 2 |
| Fighting-style archetypes, including animation and telegraphs (2.5 each) | 3 × 2.5 = 7.5 | 3 × 2.5 = 7.5 |
| Eight distinct girl presentations on one shared rig: hair, outfit, palette, 2 portraits or facial expressions (0.75 each; MVP 0.5) | 8 × 0.75 = 6 | 8 × 0.5 = 4 |
| Signature weapons and VFX tints (0.25 each) | 8 × 0.25 = 2 | 8 × 0.25 = 2 |
| Shared Titan growth + slow-mo giant-punch sequence | 2 | 1.5 |
| Banter, fixed lineup resolver, debug override, validation | 2 | 1.5 |
| Shared final boss, including data-driven operator banter and portraits | 3.5 | 2.5 |
| **Total** | **25 person-days** | **21 person-days — full scope, no cuts (REX MODE, Jan 1)** |

These are the previous estimates; stolen abilities, level-ups and the acrobatics pack need an additional estimate.

**Miyako companion (v0.7.7, PROPOSED):** the former stretch Sector 4 and Miyako boss were estimated at about **6.0 person-days**, plus about 0.3 for the curse-death fairness cue. That work is dropped. Placing Miyako at four rest stops and in the infirmary, with her lines and the pick, route and operator cleanup, is estimated at about **1.0–1.5 person-days**, mostly reuse of her existing model. See `unity-brief-miyako-companion.md`. Final-boss portraits reuse the existing selection-screen portraits.

Target asset count: **1 shared humanoid rig, 3 archetype Animator Controllers, 8 girl prefabs, 8 weapons, 1 giant-growth module, 1 final boss**. Iris reuses the Conductor controller as a base for her own clips. MVP builds 3 archetype controllers (Duelist, Brawler and Conductor); Iris uses her own clips on the Conductor base.

**Schedule check: full scope, no cuts (REX MODE, Jan 1).** See [`schedule-check.md`](schedule-check.md). Keep all 21 person-days and parallelize across bots and cloud agents ([`parallel-work-breakdown.md`](parallel-work-breakdown.md)). It is acceptable if some work remains unfinished, as long as a complete run ships. The dropped 18-day plan survives only as a labelled list, **"Fallback if we fall short, in this order"**. The submission deadline is **Jan 28, 2027, 11:59 PM Central** (**Jan 29, 12:59 AM ET**).

**Vela turret fallback (PROPOSED, inactive):** only if REX MODE approves a late fallback, disable only Vela's **turret module** (`VelaGadgetModule.enableTurrets = false`). She keeps her own prism beams, gravity well, wrench strike, misfire openings, Titan phases and rewards, with no HP or damage compensation. Drones have a separate flag, and the hero's Field Prism ability is independent. Use Astra's kit only as an interim placeholder if Vela's core fight is missing. The planned scope remains full.

### 7.4 Kidnapping, final fight and ending

- **Kidnapping:** timing, cameras and the drone's downward exit are in §6.2.1. One Timeline sequence with binding slots for the chosen girl, the active sector bosses and the operators. At runtime, read the saved lineup and bind each slot from `GirlData`. The assigned bosses speak their kidnapping lines in sector order, followed by a title card naming that sector. The operators activate the capture drone.
- **MVP kidnapping:** the same Timeline builder uses three boss slots and four operator slots (v0.7.7). Build the operator holograms and positions from the list length rather than from fixed character tracks; provide five operator marker positions and show only the ones needed.
- **Final fight:** always the **Heptarch Engine**, a large war machine built by the rivals. Its mechanics are identical for every pick and lineup.
- **Final-boss portraits and holograms:** under Option B, operators were not boss fights in this run, so they wear their normal personality outfits (§2.3). A `FinalOperatorPanel` reads `RunLineup.operatorIds`, looks up each `GirlData`, and spawns one portrait in a horizontal UI layout and one hologram at the arena's operator markers. Tint the engine's accent lights with those girls' colors; this is cosmetic only. Highlight the current speaker's portrait while her subtitle is shown.
- **Final-fight dialogue:** the subtitle controller receives a speaker ID from the operator rotation and displays that girl's name, portrait and line. If a personal line is missing, show the shared fallback line "She's watching, you know." with the same speaker, and log a warning in development builds.
- **Ending:** one shared reunion and mask-slip Timeline. Bind the **chosen girl's** existing prefab, which already has a sweet expression and a possessive expression. No separate ending models are needed. Use the chosen girl's personal reunion and mask-slip lines (§6.3), with the shared lines only as fallbacks. Timeline: [`cinematic-spec.md`](cinematic-spec.md) §6.2, measured from the **start of the final deathblow**; title card at 18.5 s, then credits. Afterward, the results screen shows the **chosen girl and roster version**, never a lineup seed (§7.2). **`OnEndingFinished(chosenId, rosterVersion)`** fires once, when the results screen opens.
- **Trailer — decided by REX MODE (v0.6.8):** the trailer runs through the Heptarch Engine and **ends on the mask reveal**, with the optional line **"The masquerade ends."** It includes Astra's Titan giant-punch slow-mo parry (§11.2). For trailer capture, the proposed **"Hide ending subtitles"** option hides only the chosen girl's subtitle during `TL_Ending` (below).
- **Hide ending subtitles — capture option (v0.6.8, PROPOSED):** hides the **chosen girl's subtitle** during the ending cinematic (**`TL_Ending`**) for trailer capture. Toggle it with the **hidden debug key F9** or the **pause-menu setting**; keep both controls in sync. Unity has queued this work. **Default: off**, so normal play shows the subtitle. The option affects **only that subtitle**: the HUD, other captions and audio remain unchanged. Turn it off to show the subtitle again.
  - The trailer uses **13.0–15.5 s** of the ending, between **`ending_red_shift_01` at 12.0 s** and **`ending_ceramic_crack_01` at 17.0 s**. Enable the option before capturing this segment.

### 7.5 QA plan for fixed lineups

There are **8 lineups** in Target and **8** in MVP, one per pick.

| Test | Coverage | Method |
|---|---|---|
| Automated lineup validation | Enumerate all 8 picks in Target and MVP and compare with §7.2. Check that the picked girl is never a boss or operator, every girl appears once across the three roles, and slot rewards are correct | EditMode tests |
| Chosen-girl scenes | All **8** picks: hair colour, selection, sweet scene, kidnapping, reunion and ending | Manual or PlayMode with debug jumps |
| Boss encounters | Each girl once in her own sector: **8** target boss tests. Use the debug override for girls that Option B does not normally assign | Manual playthrough of each fight |
| Replacement | Pick Lian, Iris and Astra; confirm Kaede, Rhea and Vela replace them. Pick Iris and confirm Rhea grants the acrobatics pack plus Foundry Piston | Automated + manual |
| Final-boss operators | Check every operator's name, portrait, hologram and line. Check 4 operators in both Target and MVP, with plinth 5 dark on every pick (v0.7.7) | Force lineups and jump to final arena |
| Persistence | The same pick reproduces the same lineup; death and reload keep it, along with levels and stolen abilities | Automated + manual |

- **Manual minimum:** roughly **8 chosen-girl scene checks + 8 boss fights + 2–3 final-arena checks**, using debug jumps. Do **two complete first-to-end playthroughs**, one with Iris picked and one with another girl, and at least one full MVP playthrough.
- Add one lineup to the release checklist in which the longest girl name is used in {chosen}, to check subtitle wrapping.

### 7.6 Previous alternatives

The former alternatives compared shared archetypes with fully unique boss kits. REX MODE has decided on **fixed boss slots with replacement**, so the earlier fixed-versus-random decision is closed. The remaining choice is the number of fights: Option A or Option B in §7.2.

---

## 8. Boss roster

General boss rules:
- Bosses use the shared posture and deathblow system (§4.3). **Every boss dies only to a deathblow on her final health segment.**
- HP, posture, phase count and traversal-pack rewards belong to the **sector slot**; signature stolen abilities belong to the defeated girl. The girl determines appearance, weapon, VFX tint and banter.
- Every boss has at least one clearly telegraphed **parry opportunity** per combo string, and at least one **red-glow unparryable** attack to force dodges. Telegraphs are always **white (parryable)** or **red (unparryable)**; personal colors never replace them.
- Phase transitions happen after a deathblow removes a non-final segment: short invulnerable animation + the girl's phase-change line. The timed sequence for Boss #1 is in §8.1. **(proposed)** Use the same durations for the other bosses as a default, checking their own music tempos and the Sector 3 Titan growth before locking their Timelines.
- Checkpoints at the printer just before each boss gate, and at the boss gate itself for boss retries.
- Defeat: stylized shutdown (sparks, lights dimming, kneeling), no gore. Drop **boss gear** + scrap.
- Arenas are wide and open, with clear space for dashes. Weapons within an archetype share the same hitbox dimensions unless a girl's dedicated kit specifies otherwise: **Kaede uses narrower draw cuts**, 90–120° and up to 3.0 m.
- **Telegraph minimums (PROPOSED, v0.6.6):** for bosses and robots, white attacks give at least **0.33 s (20f)** and red attacks at least **0.80 s (48f)** of warning (§4.2). Kaede's **matte ivory `#D8D6CC`** clothing is non-emissive and must remain distinct from white **`#FFFFFF`** telegraphs.

- **Signature abilities:** the defeated girl grants her own ability: **Kaede — Foldstep Draw**, **Mireille — Second Step**, **Iris — Wheelstep Rhythm**, **Noa — Catchline Draw**, **Vela — Field Prism**, **Astra — Pocket Astrolabe**. Lian grants **Command Sweep** and Rhea grants **Foundry Piston**. Full values: §10.2.

- **Arena sizes and lock-on:** diameters are snapped to the 2 m module.

| Boss arena | Diameter | `lockOnReleaseDistance` | Environmental hazards (§8.6) |
|---|---|---|---|
| Sector 1 — Duelist | 24 m | 25 m | None specified |
| Sector 2 — Iris, or Rhea/Noa replacements | **28 m** (radius 14 m) | **30 m** | Steam vents, Phase 2 only |
| Sector 3 — Titan | **48 m** (radius 24 m) | **52 m** | None in any phase |
| Final — Heptarch Engine | 40 m (radius 20 m) | **44 m** | None |

### 8.1 Sector 1 — Duelist (Skybridge Causeway)

**Substitute fights:** Kaede — [`boss-slot1-kaede.md`](boss-slot1-kaede.md); Mireille — [`boss-slot1-mireille.md`](boss-slot1-mireille.md).

- **Girls:** Lian (crescent glaive), Kaede (long curved blade), Mireille (**slender rapier**).
- **Fighting style:** disciplined melee duelist; fast multi-hit strings and dashes.
- **Health:** 2 segments × 300 HP. **Posture:** 100.
- **Tempo (v0.5.9, flag closed):** Sector 1 and the Lian (Boss #1) fight stay at **180 BPM**, with the existing seconds: first intro **5.33 s**, retry **2.67 s**, transition **2.67 s**. Sector 3 (Astra) stays at 150 BPM, with the Titan phases in half time. **Music production is on hold** while REX MODE and Elf decide who owns it, so these tempos are timing targets, not final tracks.
- **Teaches:** parrying multi-hit strings; dodging charges (red glow).

**Lian's moves:** the following table and Phase 2 description are **Lian's kit**. Kaede and Mireille use their own kits below.

| Move | Phase | Telegraph | Response | Damage | Posture to player |
|---|---|---|---|---|---|
| Blade combo (3 hits) | 1+ | Blade raised to the side | Parry each hit; last hit is slower and best for perfect parry | 12 ×3 | 20 ×3 |
| Dash charge | 1+ | Low stance, weapon tip glows red, 0.8 s | Dodge sideways or jump | 25 | 35 |
| Low spinning sweep | 1+ | Weapon lowered to ground level; red **#E0402F**, **0.80 s (48f)** | Jump | 18 | 25 |
| Thrust flurry (5 hits) | 2 | Weapon pulled back, tip glows | Parry rhythm; final thrust can be perfect-parried for big posture | 8 ×5 | 12 ×5 |
| Leaping overhead cut | 2 | Jumps high, shadow under landing point | Dodge away | 22 | 30 |

- **Phase 2 (Lian):** adds thrust flurry and leaping overhead cut; attacks chain slightly faster, personal VFX intensify.

**Kaede — Sector 1, slot 1 (PROPOSED):** [`boss-slot1-kaede.md`](boss-slot1-kaede.md).
- **Kit:** white **K1 Low Reed** (100°, 3.0 m), **K2 Paired Draw** (90–120°, 2.8–3.0 m), and **K3 Sidefold Draw**, a front or side teleport followed by a 100°, 3.0 m cut. Red **K4 Held Breath**: she sheathes, and a **3.5 m** circle strikes after **1.0 s**. No spectral blades.
- **Teleport:** show the destination warning for **0.30–0.40 s** before the **0.25 s** transit: 0.40 s in Phase 1, 0.30 s for Phase 2 front/side teleports, and 0.40 s for rear teleports. The attack warning starts only when she arrives. No damage during transit.
- **Phase 2:** Paired Draw becomes a three-hit string; front and side teleport cooldown drops from **4.0 s to 2.5 s**; adds **K5 Backstep Draw**, a rear teleport with a double sheath click and HUD arrow. Target adds **K6 Patient Edge**, a delayed white draw.

**Mireille — Sector 1, slot 1 (PROPOSED):** [`boss-slot1-mireille.md`](boss-slot1-mireille.md). She uses a **slender rapier** for white thrust flurries and pirouette cuts with delayed white echoes, the red leaping lunge, the red rapier-echo volley and her en garde counter stance (§6.4). Phase 2 adds a third hit to both white strings.
**Intro and phase-transition timing (Boss #1)**

- Boss #1 music is **180 BPM, 4/4**: one beat = 1/3 s ≈ 0.333 s, and **one bar = 4 × 60 / 180 = 4/3 s ≈ 1.333 s**. **2.67 s is two bars** (exactly 8/3 s) and **5.33 s is four bars** (exactly 16/3 s). Store the exact fractions; do not accumulate rounded values. At 60 FPS these are exactly 160 and 320 frames.
- **First intro:** **5.33 s (4 bars)**. The nameplate slams onto the screen at **2.67 s**, the downbeat of **bar 3**. Phase 1 music and combat start at 5.33 s, the next downbeat.
- **Retry intro:** **2.67 s (2 bars)**, skippable after the first **0.5 s**, without repeating the intro line.
- **Intro invulnerability:** both fighters take no damage for the whole intro: 5.33 s on first encounter or 2.67 s on retry, ending early only if the intro is skipped.
- **Phase transition:** **2.67 s (2 bars)** from the start of the non-final deathblow to Phase 2, trimmed from 2.9 s (formerly 0.9 s + 2.0 s). The deathblow occupies 0–0.90 s, with its impact at 0.40 s; the phase-transition animation starts when the deathblow lock ends and fills the rest of the 2.67 s. **Stinger:** play `phase_transition_stinger_01` (2.667 s) through **`SFX/Stingers`** at the start of the non-final deathblow. Unity is aligning its offset so the transition timer and the audio file both measure from this same point and end together at 2.667 s (§6.6).
- **Transition invulnerability and armor:** both fighters are invulnerable for the full 2.67 s and no boss hitboxes are active. The **1.0 s armor starts at 2.67 s**, when Phase 2 combat and its music begin, and ends at **3.67 s**.
- **Music-synced clock (proposed):** drive intro and non-final deathblow/phase-transition sequences from a start time on the music clock, paused only by the pause menu. The 0.12 s deathblow hit-stop still freezes the characters at impact; keep the deathblow animation and lock at its own 0.90 s of animation time, then absorb that 0.12 s into the following phase-transition animation so Phase 2 still starts on the scheduled downbeat. The phase-transition animation therefore lasts about **1.65 s** with the standard hit-stop (1.77 s if no hit-stop occurs). Music stays at pitch 1 during hit-stop.
- **Audio follow-up:** the current music direction has a 2-bar (2.67 s) intro sting. Use it for retries and extend it to 4 bars for the first intro, with an accent at the nameplate slam. Route intro and nameplate stingers to **`SFX/Stingers`**; the Music bus contains only `Music_Sector` and `Music_Boss` (§6.6).

- **Parry payoff:** 3 perfect parries in a row stagger her for 1.5 s (free hits). See §4.6 for every posture value.
- **Gear drop (v0.6.1):** the defeated girl's gear → **double jump + her signature ability**.

### 8.2 Sector 2 — Iris, with Rhea and Noa as replacements (Foundry Stacks)

- **Girls (v0.6.1):** **Iris** is the default Sector 2 boss. If Iris is picked, **Rhea** replaces her; **Noa** is the next reserve. Rhea keeps her hydraulic pile-driver gauntlets and Noa her twin revolvers (§7.2). Iris does not grow into a Titan.
- **Iris fight (v0.6.3, PROPOSED):** full spec in [`boss-sector2-iris.md`](boss-sector2-iris.md). Phase 1: white boomerang rings, partly thrown from platform perches, the grounded Cobalt Cartwheel kick string, the red thruster dive kick and the white wall-kick rebound. Phase 2: add a second boomerang and the red ring trap. Parrying a ring sends it back to Iris. Every aerial move ends in a grounded recovery, and a posture break knocks her down. She is beatable with the grounded starter kit without the level 5 air attacks. **No Titan phase.** Use the Sector 2 health and posture below.
- **Rhea fighting style:** [`boss-sector2-rhea.md`](boss-sector2-rhea.md), her own unique kit. Rhea is the slot 2 first substitute and fights when Iris is picked, in the shared 28 m Foundry arena. Tear off her pile-driver gauntlets to gain the acrobatics pack and **Foundry Piston**. The spec's **Build readiness** section gives Unity the order for replacing her Iris stub. Original heavy powerhouse and industrial forge-brawler. She strikes with two heavy fist weapons; the glowing core, steam and shockwaves take her color, while telegraphs stay white or red. **Design guardrail:** no suits, political imagery or borrowed catchphrases; Rhea is an original woman whose silhouette is built around her fist weapons. Since **`9a3813f`**, Rhea spawns with her own `RheaBossController` when her kit asset is available.
- **Noa fighting style:** [`boss-slot2-noa.md`](boss-slot2-noa.md). Close-range **twin-revolver gun-kata**, mostly grounded. White pistol-whips and roundhouse kicks lead into point-blank shots; perfect-parrying a white shot sends it back. Red fan-the-hammer spray and lasso yank must be dodged. She reloads for **1.5 s** after a spray or **6 shots**, giving the player an opening. Phase 2 adds paired white quick-draw shots. Target adds a wall kick, a longer close-quarters string and a sliding kick. No super armor and no Titan phase.
- **Health:** Iris has **2 × 360 HP in Target (720 total)** and **2 × 280 HP in MVP (560 total)**. Rhea and Noa use the same slot values (**decided by REX MODE, Jan 1**) (§11). At `4774a77`, `Resources/Boss/Sector2.asset` stores only 280 HP per segment, so the Target value is still missing in Unity (§13.1). **Posture:** 120.
- **Teaches:** with Iris, parrying returning projectiles and dodging dive attacks; with Rhea, guarding against or dodging heavy hits and punishing long recoveries; with Noa, parrying close-range gun-kata and shots and punishing reloads. Show wall-run markings in the arena before the player receives that power.

**Rhea base moves** (Iris uses §6.4; Noa uses [`boss-slot2-noa.md`](boss-slot2-noa.md)):

| Move | Phase | Telegraph | Response | Damage | Posture to player |
|---|---|---|---|---|---|
| Piston jab → hook | 1+ | Shoulder pulls back, gauntlet hisses | Parry both | 15, 18 | 25, 30 |
| Ground slam | 1+ | Both fists overhead, 0.9 s | Dodge away; shockwave ring can be jumped | 28 | 40 |
| Grab and toss | 1+ | Red glow, arms open, steps in | Dodge; unparryable | 30 | 20 |
| Charging shoulder ram | 2 | Crouches, body core flares red | Dodge sideways | 26 | 35 |
| Overdrive flurry (4 punches) | 2 | Core flares, vents steam | Parry; last punch slow | 10 ×4 | 18 ×4 |
| Vent burst | 2 | Kneels, core opens | Stay beyond 3 m; punishes greed | 20 | 25 |

- **Rhea super armor (v0.5.8, PROPOSED):** Rhea absorbs hits and hits back.
  - **Armored moves:** startup and active frames of the Piston uppercut, Ground slam, Grab and toss, Charging shoulder ram, and every Overdrive flurry hit. Not during recovery, idle, stagger or breaks.
  - **While armored:** a connecting player attack deals full HP damage, deals **50% posture damage**, does not flinch or interrupt her, and fires `OnPlayerAttackResolved` with `Armored` (audio: `enemy_armored_hit`).
  - **Breaks it:** a posture break or the forced break at HP 0 ends the armored move. Parry posture counts at full value, because parries are not player attacks, so perfect parries are the main way to break through.
  - **Bypasses it:** hits during her recovery, and deathblows.
  - The existing 1.0 s armor after a transition or break timeout is separate and still ignores all posture gain. Noa does not use super armor.
- **Phase 2:** overdrive; she takes +20% posture damage while in overdrive. Move damage remains as listed above; overdrive also enables the three phase-2 moves.
- **Rhea jazz timing (v0.5.9, all values PROPOSED):** Rhea's fight should feel loose and jazzy. Her attacks are **not locked to the beat**. The music may keep a **160 BPM swing groove** as ambience, but attack timing is read from her animation and telegraph, never from the beat grid. Details are in `boss-sector2-rhea.md` §13.
  - **Swung and syncopated timing (PROPOSED):** long offsets **+0.10 s ± 0.05 s** (+0.05 to +0.15 s) and short offsets **−0.05 or −0.10 s** alternate within a string. The neutral pause between strings is **0.60–1.20 s** in Phase 1 and **0.40–0.80 s** in Phase 2.
  - **Delayed swing (PROPOSED):** **+0.35 s ± 0.15 s** (+0.20 to +0.50 s). She leans back and visibly hitches in a cocked pose, then snaps forward.
  - **Rushed swing (PROPOSED):** **−0.20 s ± 0.05 s** (−0.25 to −0.15 s), clamped to the minimum below. She pitches her torso forward from the first frame.
  - Straight attacks keep the listed startup. Every attack shows white `#FFFFFF` or red `#E0402F` at startup frame 0 through `OnEnemyAttackStarted`, and the delay or rush shows in her body.
  - **Minimum readable startup:** no white hit starts faster than **0.33 s** (20f). Red attacks need at least **0.80 s** (48f). Every Rhea attack and timing variant meets both minimums (checked v0.6.7).
  - **Stop-time:** before her big super-armor punch (Piston uppercut, and Overdrive flurry 4 in Phase 2), she freezes in a held pose for a random **0.40–0.90 s**. The telegraph stays visible and pulses; on release the glow peaks and an audio tick plays. `OnBossStopTimeStart` fires when the hold begins and `OnBossStopTimeRelease` when she releases.
  - **Super armor unchanged:** 50% posture damage from player hits while armored, `OnPlayerAttackResolved(Armored)`, full parry posture, and recovery hits, posture breaks and the forced break getting through.
  - **Fixed seconds:** first intro **6.00 s** (nameplate 3.00 s), retry **3.00 s**, non-final deathblow plus transition **3.00 s**. These no longer depend on 160 BPM bars.
- **Arena:** **28 m** circular floor (radius 14 m). Entry at 180° and exit at 0° **(proposed)**; ceiling at least 12 m or open. The only environmental hazard is the Phase 2 steam vents in §8.6.
- **Foundry changes for Iris (v0.6.1, PROPOSED):** keep the central **16 m** flat and open. Add four marked perimeter wall panels, each **8 m long and 6 m high**, outside the main floor, and two **4 × 4 m** side platforms **1 m** high with ramps. Iris uses the walls for leaps; the player can watch the marked walls but cannot use wall run or wall jump until defeating her. Keep entry, exit and steam vents clear. The same arena works for Rhea and Noa. After the fight, unlock the perimeter walls for practice before leaving.
- **Route (v0.6.2, PROPOSED):** `sector2-greybox-spec.md` defines a **260 m** Target corridor and a **230 m** MVP corridor. Target has three squads; MVP has two Striker/Gunner squads. Both require a **12 m** level double-jump gap. After the gear-tear and free printer refinement, both teach wall run, wall jump, cliff dive and self-catch before Sector 3. Iris's full fight is in `boss-sector2-iris.md`; `boss-sector2-rhea.md` covers **Rhea only**; [`boss-slot2-noa.md`](boss-slot2-noa.md) covers Noa.

**Gear drop (v0.6.1):** whoever fills slot 2 grants **wall run, wall jump, cliff dive and self-catch**. Iris also grants **Wheelstep Rhythm**; Rhea or Noa grant their own signature ability instead.

### 8.3 Sector 3 — Conductor + Titan growth (Crown Spire) — spectacle set-piece

**Vela substitute:** [`boss-slot3-vela.md`](boss-slot3-vela.md) — full fight spec. Vela keeps Astra's three shared Titan phases and the giant-punch parry. Her gadgets escalate inside those phases (**PROPOSED**):

| Phase | Vela |
|---|---|
| **1 — normal size** | Prism beams, gravity well and slam, wrench strike; up to **2 turrets** |
| **2 — first growth, 8 m** | Shared Titan moves plus up to **2 turrets**; Target adds **1 drone** and the forked prism beam |
| **3 — final growth, 15 m** | Shared Titan moves, including double giant punch; up to **2 turrets**, firing every **2.5 s** instead of 3.0 s; Target adds a second drone. Gravity pull increases from **2.5 to 3.0 m/s** |

Each deathblow clears her gadgets; deployment restarts after her first attack in the next phase.

**Vela Phase 2 attacks (v0.6.8, PROPOSED):** from [boss-slot3-vela.md](boss-slot3-vela.md) §4. Phase 2 is Vela at first growth (8 m), with **320 HP** and **140 posture**. Timings are startup / active / recovery in seconds. Posture is base posture: player posture on an unblocked hit, and Vela's posture on a normal parry; a perfect parry multiplies Vela's posture by 1.5.

| Attack | Telegraph | Startup / Active / Recovery (s) | HP damage | Posture | Hit area | Counterplay |
|---|---|---|---|---|---|---|
| **V1 Prism beam** | **White `#FFFFFF`**. Lantern opens; thin white line on the floor; prism chime | **0.90 / 0.15 / 0.90** | 18 | 25 (perfect 37.5) | Straight beam, 40 m long, 1.2 m wide, 0–2.0 m high | Parry as it fires; perfect parry reflects. Sidestep, or jump over it |
| **V2a Paired prism — first** | **White `#FFFFFF`**. Lantern tilts left; white line | **0.90 / 0.15 / —** | 12 | 18 (perfect 27) | As V1 | Parry or sidestep. A parry on the first beam does not cover the second |
| **V2b Paired prism — second** | **White `#FFFFFF`**. Lantern tilts right; new white line | **0.60 / 0.15 / 1.00** | 12 | 18 (perfect 27) | As V1, re-aimed | Fresh parry, or sidestep again |
| **V3 Forked prism** | **White `#FFFFFF`**. Lantern splits into three lenses; three white lines | **1.10 / 0.15 / 1.10** | 20 | 26 (perfect 39) | Three simultaneous straight beams at **−30°, 0°, +30°**; each 40 m long, 1.2 m wide, 0–2.0 m high. The center beam aims at the player. Overlapping beams count as one hit | Parry, which reflects one beam; stand in a gap between lines after they lock; dash across; or jump over |
| **V4a Gravity well** | **Red `#E0402F`**. Vela tosses a small gravity puck; red circle; inward chevrons; gravity hum | **0.80 / 1.00 / —** | 0 | 0 | Circle **radius 4 m**; pulls during the 1.00 s active period (§4.2) | Run or dash out. The well itself deals no damage |
| **V4b Gravity slam** | **Red `#E0402F`**, same circle from V4a's first frame; fills inward | **No additional startup; fires immediately after V4a, 1.80 s after the red warning began / 0.20 / 1.00** | 20 | 28 | The same 4 m circle, at **every height** | Leave the circle before impact, or dash through the impact with i-frames. Jumping does not clear it |
| **T1 Turret bolt** | **White `#FFFFFF`**. Turret barrel and white ring on the bolt | **0.80 / flight, max 2.50 / 0.40** | 10 | 12 (perfect 18) | 14 m/s, straight, radius 0.3 m, range 24 m | Parry toward the turret; perfect parry reflects. Sidestep or destroy the turret |
| **T2 Drone bolt** | **White `#FFFFFF`**. Drone dips; white ring; rising buzz | **0.70 / flight, max 2.50 / 0.40** | 6 | 10 (perfect 15) | 12 m/s, straight, radius 0.3 m, range 20 m | Parry, sidestep, or cut the drone down |
| **Titan: giant palm sweep** | **Red `#E0402F`** | **1.10 / 0.30 / 1.00** | 22 | 30 | 140° arc; 10 m in P2, 16 m in P3; 0–1.6 m high | Jump or dash through |
| **Titan: giant stomp** | **Red `#E0402F`** | **1.20 / 0.20 / 1.10** | 24 | 32 | Local circle only; radius 4 m in P2, 5 m in P3; 0–3.0 m high | Leave the circle or dash out; jumping does not clear it |
| **Titan: giant punch** | Indigo fist glow, then **white `#FFFFFF`** parry flash | **1.20 / slow-mo prompt / 1.20** | 35 if missed | 50 | Right fist reaches the player anywhere | Spectacle parry within 0.60 s real time, or 0.90 s with assist |

In Phase 2, Vela has up to **2 turrets**; **V3 Forked prism** and **1 drone (T2)** are **Target tier**. In MVP, V3's selection weight moves to V1 and V2. Only one gadget attacks at a time, and only while Vela is idle or recovering. The Phase 1 **V5 Wrench strike** does not return in Phase 2; the Phase 3 finger flick and double giant punch are not yet available. The gravity slam is a local hit with no traveling shockwave.

- **Girls (v0.6.1):** **Astra** (astrolabe disc, default), replaced by **Vela** (prism lantern) if Astra is picked.
- **Arena:** **48 m** flat circular floor (radius 24 m), with no cover, pits or environmental hazards, used for all three phases at the tip of the inverted Crown Spire. A 15 m giant needs this space. Entry at 180°; the CR8 Titan Core housing stands behind the back rim at 0° **(proposed)**. Lock-on release is **52 m**.
- **Fighting style:** mid-range energy caster who launches parryable projectiles. Phase 1 is at human scale. At the start of Phase 2 she absorbs the Crown Spire's **Titan Core** and grows to ~8 m; Phase 3 grows to ~15 m, towering over the arena.
- **Titan Core absorb timing (v0.5.8):** each growth transition lasts **6.40 s** (4 bars at 150 BPM) from the start of the non-final deathblow. In **P1→P2**, the deathblow runs 0.00–0.90 s and growth starts at **0.90 s** (`OnTitanGrowthStarted`). The core leaves CR8 at 0.90 s and locks into the right gauntlet **0.82 s later**, at **1.72 s**, where `OnTitanCoreAbsorbed` fires (the lock point of the 1.40 s absorb sound). The 2.40 s growth animation ends at **3.30 s** (`OnTitanGrowthEnded`); the rest of the transition settles, and the next phase starts at **6.40 s**. In **P2→P3** the core is already in the gauntlet, so there is **no second absorb** and `OnTitanCoreAbsorbed` does not fire; the core pulses in the gauntlet at the same 1.72 s point.
- **Titan Core location:** on absorption, the core transfers from the CR8 housing into her **right gauntlet/bracer**, and CR8 dims. The shared Titan module equips this gauntlet on Astra and Vela. It is the same fist that throws every giant punch, including both strikes of the double giant punch. The core, mounted on the outer back of the gauntlet/bracer, glows and is readable at hero scale. **Elf decides its appearance.** Keep its glow distinct from white and red attack telegraphs.
- **Sector 3 personal tint:** a small accent on the neutral Titan Core and the Sector 3 boss-specific accents take the color of whichever Conductor holds Sector 3. For Vela this is indigo `#2F55D4`; Astra uses her own palette (§6.1). This never changes white or red telegraphs or purple interactions.
- **Ownership of the set-piece:** the Crown Spire sector owns the giant-growth module and the giant punch. It is a shared add-on, tinted and voiced by the girl assigned to Sector 3. Only Astra and Vela need to be checked against it in the target build, but its animation clips are authored on the shared humanoid rig.
- **Health:** 3 segments × 320 HP. **Posture:** 100 (P1), 140 (P2), 160 (P3).
- **Signature:** **giant punch** → in-game slow-mo → parry prompt.
- **Tempo (v0.5.8, Audio):** Sector 3 boss music stays at **150 BPM** (bar 1.60 s). The Titan phases (P2–P3) play in **half time**, a 75 BPM feel, on the same 150 BPM grid, so the 6.40 s growth transitions stay 4 bars. Sector 1 and Boss #1 stay at 180 BPM (v0.5.9). Tempos are timing targets while music production is on hold (§8.1).

| Move | Phase | Telegraph | Response | Damage | Posture to player |
|---|---|---|---|---|---|
| Energy bolt volley (3) | 1 | Focus glows, bolts form in a row | Parry or reflect | 12 ×3 | 18 ×3 |
| Energy lance | 1 | Focus aims a straight line | Parry or sidestep | 18 | 25 |
| Pull wave | 1 | Red ring around her feet | Dodge out of the ring | 15 | 20 |
| Growth burst | 1→2 transition | Kneels, Titan Core light erupts and flows into her right gauntlet/bracer | Move away; no damage during transition | — | — |
| Giant palm sweep | 2+ | Arm draws across body | Jump or dash through | 22 | 30 |
| Giant stomp (proposed) | 2, 3 | Foot lifts; red circle on the floor | Leave the circle or dash out; jumping does not clear it | 24 | 32 |
| **Giant punch** | 2, 3 | Right fist pulls back behind her, energy gathers 1.2 s, deep rumble, fist glows | **Slow-mo parry** (below) | 35 if missed | 50 |
| Finger flick shockwave | 3 | Flicks finger, ring expands | Jump | 18 | 25 |
| Double giant punch | 3 | Two right-fist wind-ups in a row | Two slow-mo parries | 35 each | 50 |

- **Stomp and shockwave (v0.5.8, Audio's mapping confirmed):** the **giant stomp is a local circle only**. Its red circle appears under the landing point (radius 4 m in P2, 5 m in P3) and does **not** send a traveling shockwave. The **traveling shockwave belongs only to the finger flick** (Phase 3), an expanding red ring that the player jumps over.
- **Energy rings** are Sector 3 traversal hazards on tiers 1 and 3, not part of the arena (§8.6).

**Giant-punch slow-mo parry sequence**
1. Telegraph: 1.2 s wind-up, audio rumble, fist glow in the girl's color with a white parry flash at the end.
2. When the fist starts moving toward the player, time drops to **0.20×** for up to **0.60 s real time** (≈0.12 s game time). Music muffles. Cinemachine blends to a low side angle that frames the hero, the katana and the incoming fist.
3. A **parry prompt** appears on the unscaled UI. Use the normal parry input.
4. A fresh parry press anywhere during the **0.60 s unscaled real-time** prompt = **spectacle parry** (resolved by `ParryResolver`, which fires `OnParryResolved` with `Perfect`; it overrides the normal parry window and ignores the spam penalty): huge white-gold spark burst, shockwave ring, camera kick, the fist is knocked aside, the boss staggers and takes **40 posture damage**. Slow-mo ends with a short 0.15 s real-time ramp back to normal speed. If this fills her posture, she breaks normally (§4.3).
5. No parry = full hit (35 damage, 50 posture) and knockback; `ParryResolver` fires `OnParryResolved` with `Hit`; slow-mo ends.
6. If the boss reaches 0 HP during the wind-up, cancel the giant punch and enter the forced break immediately. The giant punch never replaces or triggers the final kill by itself. Every Sector 3 fight still ends with the player's deathblow.
7. Assist option (settings): if the player misses the spectacle parry twice in a row, slow-mo and the prompt last **0.90 s unscaled real time**.
   - **Assist window rule (v0.5.8):** time is counted in unscaled real time from the slow-mo start. **Normal:** the prompt is open **0.00–0.60 s** at 0.20×; after the outcome, time ramps back over **0.15 s**, so the full normal tail is **0.75 s**. **Assist:** the prompt stays open **0.00–0.90 s**. Slow-mo still runs **0.00–0.60 s**, the **0.15 s ramp** runs **0.60–0.75 s**, and **0.75–0.90 s** is a **0.15 s grace at normal speed**. A fresh press anywhere in 0.00–0.90 s is a spectacle parry. The fist is held short of impact until the prompt closes, so a miss lands at 0.90 s. On an early success the ramp starts right after the press. The Heptarch Engine's core overdrive punch reuses this rule.
8. On player death, scene change or interruption, restore normal time scale and gameplay camera.

**Titan gauntlet-down deathblow (Phases 2–3).** This applies to both a normal posture break and the forced break at 0 HP. Phase 1, at human scale before she absorbs the core, uses the standard boss deathblow. New timings are **(proposed)**.

| Time | Action |
|---|---|
| 0.00 s from break | Cancel her current attack and all hitboxes. Start `Titan_KneelGauntletDown`: she turns toward the player, collapses onto one knee and brings her right gauntlet down |
| 0.50 s (frame 30) | The gauntlet slams into the floor and the core rests **1.5 m** above the floor, the same hero-height rule as the Heptarch Engine (§8.4). The core is now exposed, and the deathblow prompt appears at the core |
| Exposure | The core stays exposed for **2.5 s** from the slam on a normal break, the same usable window as other bosses, or **indefinitely** on a forced break. If a normal break becomes a forced break because HP reaches 0, she stays down; if this happens during the collapse, finish the collapse and then hold |
| Normal break expires | Prompt hides. She lifts the gauntlet and stands over **0.60 s** (`Titan_StandFromKneel`), within her normal 1.0 s post-break armor |

- **Placement (proposed):** pick the landing point on the player's side of her body during the turn. In Phase 3 the core lands up to 10 m from her center; in Phase 2, up to 6 m. If the player is within that reach, land the core about 1.5 m short of the player, but outside her body collider. If the player is farther away, land at maximum reach toward the player. Keep the whole gauntlet inside the arena and at least 2 m from the rim. The slam deals no damage; before it lands, gently move the player out of the gauntlet's footprint.
- **Prompt and range:** measure horizontal distance from the player to the floor projection of the core's `deathblowAnchor`, **not** to her body's center. Normal break: **2.2 m**. Forced break: **6.0 m**, with the 0.12 s approach dash ending 1.0 m from the core; beyond that, an on-screen marker points to the core. No deathblow can start before the core is exposed at 0.50 s.
- **Deathblow animation:** the hero strikes **only the gauntlet core** with a diagonal cut, using the existing impact at **0.40 s** and total **0.90 s**. She holds the gauntlet down throughout. On a non-final deathblow in Phase 2, the core flashes and holds; she then rises and grows to ~15 m during the normal phase transition.
- **Final deathblow:** at 0.40 s the core cracks with a burst of sparks and light. After the hero's animation ends at 0.90 s, she **shrinks back to human scale over 1.2 s**, still kneeling. Then play the **gear-tear beat** (§2.2): her signature gear comes off, her **defeat banter** plays, boss gear (Titan Core fragment) and scrap are awarded, and the exit opens.
- **Camera:** when the gauntlet lands, blend in **0.3 s** to a framing that shows the hero and the core, with the camera at **6 m** and the aim height lowered to about **2 m**. If the break expires, blend back to that phase's giant framing in **0.4 s**. During the deathblow, use a three-quarter side shot **4 m** from the core and **1.8 m** high, framing the hero, the katana and the gauntlet core. After a non-final deathblow, blend over 0.8 s to the next phase's framing. On the final deathblow, keep the side shot through the shrink, adjusting to keep both characters in frame, then return to the normal gameplay camera in 0.4 s.
- **Livestream-safe:** every Titan deathblow targets the mechanical gauntlet core. No strike targets her body. Use a neutral, balanced kneeling pose.

- **Gear drop:** **v0.6.1:** the defeated girl's gear → **Pocket Astrolabe** from Astra or **Field Prism** from Vela.

### 8.4 Final boss — the Heptarch Engine (The Bottom: Cradle Chamber)

- **Implementation plan (v0.6.7):** [`heptarch-build-order.md`](heptarch-build-order.md) lists the current Unity gaps and the build order for the final boss.

- **Archetype:** large four-armed war machine built by the rivals together, with a glowing core and operator comms. Shared by all picks and lineups; operator banter, portraits and holograms are generated from the run's saved operator list (§7.4).
- **Health:** 3 segments × 360 HP. **Posture:** 150.
- **Design goal:** a remix of everything learned: strings to parry, red-glow charges to dodge, and one giant-punch callback using the same slow-mo sequence.

| Move | Phase | Telegraph | Response | Damage | Posture to player |
|---|---|---|---|---|---|
| Twin blade combo (4) | 1+ | Arms cross | Parry | 12 ×4 | 18 ×4 |
| Laser sweep | 1+ | Line on floor, red glow | Jump | 20 | 25 |
| Missile volley | 2+ | Shoulder pods open | Parry to reflect, or dodge | 10 each | 12 each |
| Charge | 2+ | Crouches, red glow | Dodge | 26 | 35 |
| Core overdrive punch (giant-scale fist) | 3 | Fist pulls back, rumble | Slow-mo spectacle parry | 35 | 50 |
| Summon 2 robot adds | 2 | Hatch opens | Clear quickly or parry-reflect missiles into them | — | — |

- **Phases:** phase 1 = twin blades and laser; phase 2 adds missiles, charge and one summon; phase 3 adds the core overdrive punch.
- **Deathblow placement:** the engine kneels and exposes its core at hero height when broken, so the same deathblow rules and ranges apply.
- **Ending:** final deathblow opens the core; the chosen girl is freed. Full timeline: [`cinematic-spec.md`](cinematic-spec.md) §6, starting when the final deathblow starts. After credits, results show the **chosen girl and roster version**; **`OnEndingFinished(chosenId, rosterVersion)`** fires once when that screen opens.

**Cradle Chamber arena (proposed)**

| Element | Layout |
|---|---|
| Floor | Circular, **40 m diameter** (radius 20 m), flat. Walls rise at the rim. No pits or hazards |
| Axis | Cradle at **0°** (back); entry at **180°** (front) |
| Operator plinths | **5** plinths at a radius of **14 m** from center, evenly spaced **72°** apart: plinth 1 at **180°** (front, between the entry and center), then plinth 2 at **108°**, plinth 3 at **36°**, plinth 4 at **324°** and plinth 5 at **252°**. The 36° and 324° plinths flank the cradle. Each base is an octagon **4 m across and 1 m tall**, with solid collision. They're standable props, **not cover**: a 1 m base blocks no missiles or sweeps. Above it is a non-colliding hologram cylinder **2 m in diameter and 2 m tall**, containing a life-size operator hologram |
| Operators | Fill plinths 1 → 5 in roster order from `RunLineup.operatorIds`. **MVP and Target:** 4 operators light plinths 1–4; plinth 5 stays dark. These are the five operator marker positions in §7.4 |
| Cradle | **8 m wide × 6 m deep** on a **1 m dais**, recessed into a back-wall alcove so its front face sits at the rim (**20 m** from center) and takes no floor space. Arch **10 m tall**. Stays closed during the fight and opens on the final deathblow |
| Engine start | Docked in front of the cradle at a radius of **12 m** on the **0°** axis; steps to center when the fight starts |
| Entry | Doorway **6 m wide × 6 m tall** at **180°** in the rim wall; seals behind the player. Outside it is a **6 m wide × 4 m deep** vestibule holding the boss-gate checkpoint; retries start there, as with other bosses. The front plinth's base spans radius 12–16 m, so there's **4 m** of clear floor between the doorway and the plinth, plus the 4 m vestibule run-up |
| Ceiling | Dome, **24 m** high at center and **16 m** at the rim wall, leaving headroom for the engine (proposed ~12 m tall) and the giant-punch slow-mo camera |

**Placement rule (v0.5.1):** this room is **polar**. Plinths, the cradle, the engine start and the entry are placed by angle and radius from the arena center, and are **not** snapped to world-grid points; no set of 2 m grid points forms an even pentagon. The **2 m module** applies to the pieces themselves (4 m plinth bases, 8 × 6 m cradle, 6 m doorway, 2 m holograms) and to the floor pattern: concentric rings every 2 m of radius, with wall segments sized to the rim. The **1 m** plinth bases and **1 m** cradle dais are intentional half-module prop heights, the same exception the greybox allows for car roofs and combat pads. They're non-traversal props, so this doesn't affect movement metrics.

Plinth centers (origin at arena center; +Z toward the cradle, +X to the right when facing the cradle; angle measured from +Z toward +X; radius 14 m):

| Plinth | Angle | X (m) | Z (m) |
|---|---|---|---|
| 1 (front) | 180° | 0.00 | −14.00 |
| 2 | 108° | 13.31 | −4.33 |
| 3 | 36° | 8.23 | 11.33 |
| 4 | 324° | −8.23 | 11.33 |
| 5 | 252° | −13.31 | −4.33 |

Other anchors: engine start (0, 12); cradle front face at Z = 20, recessed beyond it; doorway centered at (0, −20); vestibule from Z = −20 to −24. Clearances: rear plinth bases to the docked engine's ~8 m footprint ≈ 2.2 m; every plinth base to the rim wall ≥ 4 m; adjacent plinth centers are 16.5 m apart.

**Plinth collision (v0.5.3):** the 1 m octagon base colliders match their visible height and are jumpable and standable with the 2.2 m jump, as intended footing and vantage points (**not cover**; v0.5.5); the 2 m hologram cylinders remain non-colliding, and standing on a plinth gives no protection or advantage, because the engine's sweeps and missiles still hit a player there.

Top view (sketch, not to scale):

```text
                 [ CRADLE 0° ]
            .-'''-------------'''.-
        .'       4           3       '.
      .'              E                '.
     /                                   \
     |                 +                 |
     \                                   /
      '.       5               2       .'
        '.                             .'
          '-..          1          ..-'
              ''----[ ENTRY ]----''
                  outside: vestibule + checkpoint

E = engine start; + = center; 1–5 = operator plinths.
```

### 8.5 Former stretch Sector 4 — Lantern Ward (cut permanently in v0.7.8)

- **Status — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** Sector 4 is **cut entirely**: the Lantern Ward, the Lantern Span jump quest, its three squads (S4-S1, S4-S2, S4-S3) and the Miyako fight. **The cut is final.** The Sector 3 post-boss exit leads to the final approach on every pick.
- **Assets:** remove the Sector 4 scene from the build settings, and delete the Sector 4 scene, scripts, boss code, kit and tests; git history at `25d76a9` is the archive. Keep Miyako's outfit and staff models and convert her visual loader for the healer. The separate home-base lantern annex (E4) stays as Miyako's infirmary (§10.6). See `unity-brief-miyako-companion.md`.
- The **Heptarch Engine remains the final boss**.

### 8.6 Sector 2–3 environmental hazards (proposed)

**Every value in this section is (proposed).** At most **one** environmental hazard type exists in any boss arena. The Titan arena has none in any phase, including Phase 3, where the giant herself is the hazard. Traversal hazards appear only in the named beats below.

| Hazard | Where and when | HP damage / posture damage | Telegraph | Period and timing | Safe window |
|---|---|---|---|---|---|
| **Steam vents (FD2)** | **Brawler arena only, Phase 2.** Two grates at **(10, 0, 0)** and **(−10, 0, 0)**, firing together as one hazard. Each damage area is **4 × 4 m**, from the floor to 3 m high | **10 HP / 15 posture**, once per cycle | Unparryable red `#E0402F`: exact floor outline with triangular marks, filling inward, plus a rising hiss. Active steam is translucent grey-beige; the red outline remains | **5.2 s**: 1.2 s warning → 1.0 s active → **3.0 s idle**. First warning starts 3.0 s after Phase 2 combat begins | **3.0 s idle**, plus the 1.2 s warning before damage (4.2 s total without damage). Spatially, the entire arena outside the two 4 × 4 m squares is safe, including the center, entry and exit |
| **Molten pits (FD3)** | **Sector 2 traversal only**, in the deeper **tunnel-hop** beat below the gaps. Surface is 4 m below the walkable floor. Never in a boss arena | **10% of max HP / 0 posture**; respawn at the last safe platform (§5). 0.30 s transition and 0.50 s protection | Permanent fall hazard, so no timed red telegraph. Always visible as amber `#D98A2B` with dark crust, below decks with cyan route edges or raised lips | Permanent; no cycle | No timed safe window. Every deck, platform and C8 walkable pipe above it is safe. Hops use the standard 4 m jumps or 8 m jump + air dash, with at least 3 m of safe landing run-up |
| **Energy rings (CR4)** | **Sector 3 traversal only** (v0.5.8: never in the Titan arena; placement in `sector3-greybox-spec.md` §6): one teaching ring on **tier 1** and one on **tier 3**, each on a 12 × 12 m deck. Damage radius **4 m**, floor to 3 m high. Not placed with squads or on required landing run-ups | **10 HP / 15 posture**, once per cycle | Unparryable red `#E0402F`: circular outline at 4 m radius, triangular marks, filling outward, plus a rising hum. Active ring rises within the same circle | **4.0 s**: 1.2 s warning → 0.8 s active → **2.0 s idle**. Starts idle | **2.0 s idle**, plus the 1.2 s warning (3.2 s total without damage). Spatially, there is a **2 m** margin from the circle to each side midpoint and a separate **4 m** bypass lane beside both rings |

- Idle timed hazards show dark black-hex housings with no red. Neither timed hazard can be parried or guarded; leave the area or use dash i-frames. Jumping alone does not clear their 3 m height. They do not push the player off a platform.
- Brawler steam vents never start a warning while the Brawler is telegraphing or performing a red attack; delay the warning until that attack ends. If the Brawler breaks or enters a transition, cancel any warning or active burst immediately and turn the vents safe. After a normal break, restart their cycle with 3.0 s idle. Disable them on the final deathblow and reset them on retry.
- Never place hazards in printer rooms, checkpoints or boss-gate corridors.

**Cut hazards (World: remove from models or gameplay):**
- **Sector 2 steam vents on traversal paths:** cut from the open foundry platforms, grind rails, tunnel hop and landing areas. The only gameplay vents are the two in the Brawler arena.
- **Forward-firing steam vents:** cut World's 2 × 4 m directional variant; keep only the vertical 4 × 4 m variant.
- **Molten pits in boss arenas and outside the Sector 2 tunnel hop:** cut. **Timed molten eruptions:** cut.
- **Brawler arena glowing orange boundary channel:** cut; use a physical gold and charcoal curb.
- **Sector 3 sweeping energy beams:** cut.
- **Sector 3 tilting or drifting hazard platforms:** cut; keep those decks static.
- **Sector 3 energy rings in the Titan arena:** cut in **all phases**. Cut any additional traversal rings beyond the two listed above.
- **CR5 hazard control consoles and vent shutoff switches:** cut as hazard controls. Optional caches use the existing cache routes.
- Background FD1 furnaces, ambient steam and similar scenery may remain **outside walkable areas only**, with no damage and no red markings. They are not hazards.

---

## 9. Robot-girl squad encounters

Faceless combat-doll robots, clearly adult-proportioned, fully armored plating, stylized, joined by the mechanical Dog, Bear, Spider and adult male Knight (§9.1). Defeated robots spark, drop parts and shut down (no gore). Squads are small (2–6), not hordes.

### 9.1 Enemy types

| Type | Role | HP | Posture | Behavior | Drops (scrap) |
|---|---|---|---|---|---|
| **R-1 Striker** | Basic melee | 40 | 40 | **Shardline Edge** energy blade; 2-hit slash string, parryable; slow. From S2 onward, adds a delayed white cut and a red low sweep **(proposed)**. Sidearm and Heavy variants below | 8 |
| **R-2 Lancer** | Reach melee | 50 | 50 | **Returnwheel** chakram throw (white outbound, red return), plus close thrust and lunge; only the second Lancer in S3 cloaks **(proposed)**. Techno-sorcery variant below | 10 |
| **R-3 Gunner** | Ranged | 30 | 30 | **Longspur Projector** plasma rifle: white bolts, perfect parry reflects; red charged beam from Sector 2. Twin-pistol variant below | 10 |
| **R-4 Bulwark** | Shield | 80 | 80 | Frontal shield blocks light attacks; shield bash (parry to break guard); heavy attack breaks shield | 15 |
| **R-5 Drone** (stretch) | Flying harasser | 20 | 20 | Dives, drops small bombs | 6 |
| **R-6 Captain** (target) | Elite leader | 120 | 90 | Striker moveset + 3-hit string + buffs nearby robots' posture recovery | 30 |
| **R-7 Dog** (v0.7.4, PROPOSED) | Fast flanker | 30 | 30 | White two-bite chain and pounce; red low rush from Sector 3 | 8 |
| **R-8 Bear** (v0.7.4, PROPOSED) | Armoured tank | 60 | 60 | Frontal armour halves light attacks; white paw swipe and rearing slam; red shoulder charge | 8 |
| **R-9 Spider** (v0.7.4, PROPOSED) | Wall and ceiling harasser | 35 | 35 | Hallway walls and ceilings; white filament bolt and foreleg stab; red drop. No displacement or stamina drain | 10 |
| **R-10 Knight** (v0.7.4, PROPOSED) | Shielded duelist | 50 | 50 | Adult male armoured robot; shield blocks frontal light attacks; white two cuts and shield bash; red thrust | 8 |
| **R-11 Boar** (v0.7.6, PROPOSED) | Momentum charger | 45 | 45 | White two-pass charge and bumper toss; red vent stamp from Sector 3 | 8 |
| **R-12 Hawk** (v0.7.6, PROPOSED) | Flying diver | 30 | 30 | White talon dive and wing swipe; red crashing stoop. Hittable only while diving or landed; hallways only | 8 |

#### Robot arsenal (v0.7.0, PROPOSED tuning)

Requested by REX MODE on Jan 1, 2027. Full frame data, squad placements, VFX/SFX, animation and build order: [robot-arsenal-spec.md](robot-arsenal-spec.md). All weapons and robot bodies remain placeholder art; Elf owns the final art.

| Robot | Base weapon | Variants |
|---|---|---|
| **R-1 Striker** | **Shardline Edge**, segmented energy blade. Keeps the 2-hit white string, delayed white cut and red low sweep | **Flickerpump P35** sidearm: mid-range 3-shot white burst, 0.60 s apart. **Heavy Striker**, **Gristmill Saw**: 2.6 m chainsaw greatsword; slow bruiser, 60 HP / 60 posture; white overhead slam whose parry staggers her, red low grind sweep and red grab lunge. Armour prevents flinching during windups; posture breaks still interrupt |
| **R-3 Gunner** | **Longspur Projector**, plasma rifle. White plasma bolts and a red charged beam up to 24 m; the sight sweeps, then the straight beam locks | **Skipjack Pair**, twin plasma pistols: close-range 4-shot white burst, 0.50 s apart |
| **R-2 Lancer** | **Returnwheel**, chakram. White outbound throw; parry knocks it down and cancels the return. If not knocked down, a red return follows a fixed low lane, with an off-screen indicator. Keeps cloak and close moves | **Tessera Loom**, techno-sorcery gauntlet: one red floor glyph, or slow white homing orbs. Idle magic is gold #E8C35A; telegraphs override to white or red |

- White #FFFFFF remains parryable (minimum 0.33 s) and red #E0402F unparryable (minimum 0.80 s). No new colour meanings.
- **At most one ranged attacker at a time**, holding the ranged token from the start of its telegraph until its last hostile effect ends. The rifle beam, pistol bursts, chakrams, glyphs and orbs all use it. The Heavy Striker uses a melee token.
- Perfect parries reflect pistol shots, rifle bolts and orbs into robots, damaging them.
- Every Sector 1 Striker uses only the plain Shardline Edge. The existing Sector 1 Gunner and Lancers keep their old teaching moves; no new attacks appear before Sector 2. New threats enter one at a time, all before the end of Sector 3. MVP includes the Striker and Gunner arsenal; chakrams and techno-sorcery are Target features with the Lancer.
- Variants keep their base robot's XP/scrap. Total is **842** on every route (v0.7.7; it was 1,129 when Miyako was fought).

#### Fodder robots (v0.7.4, PROPOSED tuning)

REX MODE requested four new non-human fodder robots. Full movesets, timings, counters, deathblows, camera framing, colours and animation clips: [fodder-roster-spec.md](fodder-roster-spec.md). Build order and tests: [unity-brief-fodder-roster.md](unity-brief-fodder-roster.md). They use the existing attack tokens and white **#FFFFFF** (≥0.33 s) and red **#E0402F** (≥0.80 s) telegraphs. All four are introduced in hallway squads before the end of Sector 3. All four are in MVP (**DECIDED (coordinator), open to change if REX MODE objects**). The Spider stays in hallways, and the jump-quest Spider is a documented but disabled option (**DECIDED (coordinator), open to change if REX MODE objects**). All four die at 0 HP like other fodder robots (§4.3). Placeholder models are in `Assets/_Game/Art/Characters/Placeholders/Fodder/`; the Bear and Spider rigs need cleanup before animation. Dimmer accent colours for the Knight's visor and chest core and the Bear's and Dog's eyes go to Elf as proposals, because the current colours are too close to astral cyan #00F0FF (**DECIDED (coordinator), open to change if REX MODE objects**). Elf owns final art.

**v0.7.6 addendum:** R-11 Boar and R-12 Hawk add two more hallway robots in both builds ([fodder-roster-spec.md](fodder-roster-spec.md) §12). **DECIDED (REX MODE, 5:20 PM, via designer chat):** both are in MVP and Target, and both are introduced in `S3-S3` wave 1 and wave 2. The Hawk never dives across jump-quest gaps or off hallway edges. Its current cyan-blue **#25AEF5** is visually close to astral cyan and mana HUD blue; matte slate blue **#3F647D** is proposed to Elf. Both placeholder models are in `Assets/_Game/Art/Characters/Placeholders/Fodder/Boar` and `.../Hawk` on `claude-mode` at **`8fd54a9`**, and are not yet wired into squads.

**Robot visor base colors (proposed)**

Based on the Character Artist's visor-state sheets. The sheets specify color names but no hex values, so the hexes and the Gunner's split-visor adjustment below are **(proposed)**.

| Robot | Base visor color (sRGB) | Visor shape and silhouette |
|---|---|---|
| **R-1 Striker** | **Teal-cyan `#1FC79A`** (hue 164°) | One continuous, wide, smoothly curved arc on a large black face plate, framed by the rounded white bob helmet |
| **R-2 Lancer** | **Gold `#E8C35A`** (hue 44°) | Angular shallow V below the non-emissive gold brow trim, on the narrow tapered black helmet with swept-back fins |
| **R-3 Gunner** | **Cyan-blue `#25AEF5`** (hue 201°) | Two separate horizontal cyan-blue bars with a clear dark gap in the center, on the narrow pointed crimson mask with the cable ponytail. This splits the single line shown on the current Gunner visor sheet |

- Striker and Gunner are **37°** apart in hue (minimum 30°), and their visor shapes differ as well.
- **Idle and alert:** idle visors are dim; alert visors are brighter and slightly narrower. Both keep the same base hue. These base lights are identification only.
- **Telegraph override:** during a telegraph, the whole visor switches immediately to **white `#FFFFFF`** for a parryable attack or **red `#E0402F`** for an attack to dodge, and the weapon or attack shows the same telegraph. The override lasts until the attack's active frames end or the attack is interrupted; then the visor returns to its base color for the current state. Each following hit in a combo uses its own telegraph color. Do not blend a telegraph color with the base color.
- **Hurt / stunned:** broken, flickering segments in the base color. Entering Broken clears any telegraph. The Gunner's crimson plating stays matte and never glows.
- **Cloaked Lancer:** a faint gold `#E8C35A` visor glint, in addition to the existing shimmer, dotted cyan outline and looping electronic warble. The glint is faint and never white or red. A cloaked Lancer still reveals fully for 0.40 s before any telegraph. **Reveal timing (v0.5.4):** the reveal starts a 24f (0.40 s) Reveal state and fires `OnEnemyCloakChanged(enemyId, Revealing)` on its first frame. That's the cloak-out audio and VFX hook, not `OnEnemyAttackStarted`. It always lands **at least** 0.40 s before `OnEnemyAttackStarted`, or longer if the Lancer then waits for an attack token. A player hit also reveals it through the same event, with no attack following.

**Art-name mapping for Sector 1 (proposed)**

Art files are in `concept-art/placeholders/2027-01-01/robot-girls/`. Use the GDD names in gameplay, data and UI.

| Name used here and in GDD | Data ID | Art folder file | Reason |
|---|---|---|---|
| **R-1 Striker** | `r1_striker` | `combat-android_r3_pick.jpg` (combat android) | Standard unit → basic melee |
| **R-3 Gunner** | `r3_gunner` | `assault-robot_r3_pick.jpg` (assault) | Broad-shouldered unit → carbine and ranged pressure |
| **R-2 Lancer** | `r2_lancer` | `infiltrator_final_r2v2.jpg` (infiltrator) | Flanker → reach attacks and the GDD Lancer's red moves |

**Sector 1 enemy additions (proposed)**

Copied from [`sector1-encounters-spec.md`](design/sector1-encounters-spec.md). **S1, S2 and S3 here are Sector 1's first, second and third squad fights**, not sectors. The tutorial uses the basic Striker pattern too.

S1 Strikers use only the two-hit Slash string. From S2 onward, Strikers add these two moves. Do not use Low sweep twice in a row. Timings are at 60 FPS.

| Attack (**proposed**) | Telegraph and tell | Startup / Active / Recovery | Range | Player response | HP damage | Posture damage | Cooldown |
|---|---|---|---|---|---|---|---|
| **Delayed cut** | **White.** Holds blade overhead, then downward cut; rising tone. S2 onward | 60f / 8f / 60f<br>1 / 0.133 / 1 s | 2.6 m, 80° arc | Wait, then parry | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Robot:** perfect 30; normal 20; guard/hit 0 | 240f (4.00 s) |
| **Low sweep** | **Red.** Crouches, blade near floor; red ring and low alarm. S2 onward | 48f / 10f / 54f<br>0.8 / 0.167 / 0.9 s | 360°, radius 2.5 m; height 0–0.6 m | Dash sideways or jump | 12 | **Player:** 20 if hit, including parry/guard attempt<br>**Robot:** 0 | 300f (5.00 s) |

**Lancer cloaking (proposed):** only the second Lancer in S3, Lancer B in wave 2, cloaks. Lancer A never cloaks and opens with Long thrust, followed by Lunging stab. Lancer B starts visible and cloaks after its first 3.0 s.

1. After at least **3.0 s** visible and without a token, the Lancer may cloak while moving to a flank.
2. Cloaking lasts up to **3.0 s**. The tell is a **faint gold `#E8C35A` visor glint** plus the existing distorted shimmer, dotted cyan outline and soft looping electronic warble. It is never fully invisible.
3. A cloaked Lancer cannot attack or hold a token. Any player hit reveals it immediately.
4. To attack, it first spends **24f (0.40 s)** becoming fully visible, with a rising synthetic chime. Only then may it request a token and begin a full white or red telegraph.
5. Cooldown between cloaks: **6.0 s**. Only one robot may be cloaked at a time. Show the same off-screen cue if it reveals behind the camera.
6. MVP has no Lancer and no cloaking.

Refill drops: ~25% chance of HP refill (+30 HP) or Focus refill (+30) from any robot.

**Encounter specs (v0.6.6):** [`sector1-encounters-spec.md`](sector1-encounters-spec.md), [`sector2-encounters-spec.md`](sector2-encounters-spec.md) and [`sector3-encounters-spec.md`](sector3-encounters-spec.md). The Sector 2 and 3 documents also define Bulwark and Captain attacks (**PROPOSED**).

### 9.2 Squad compositions and escalation

| Sector | Squads | Compositions |
|---|---|---|
| T0 tutorial lane | 1 | 1× training Striker; white parry lesson, then red dodge lesson (§6.2.2); no scrap drop **(proposed)** |
| Sector 1 | 2–3 | 3× Striker; 2× Striker + 1× Gunner; 2× Lancer + 1× Striker |
| Sector 2 | Target 3; MVP 2 | 2× Lancer + 1× Gunner; 1× Bulwark + 2× Striker; 2× Gunner + 2× Striker. **MVP:** 3× Striker + 2× Gunner; 4× Striker + 2× Gunner |
| Sector 3 | 3 | 1× Bulwark + 2× Lancer; 1× Captain + 3× Striker; 2× Gunner + 1× Bulwark + 1× Striker (Drone replaces Striker if built; because a Drone drops 6 instead of 8, raise that clear bonus from 10 to **12**, keeping **53**; **PROPOSED**). **MVP (v0.6.2, PROPOSED):** 3× Striker + 1× Gunner; 3× Striker + 3× Gunner; 4× Striker + 1× Gunner |
| Final approach | **4** (v0.7.8) | `FINAL_P1` and `FINAL_P2`, 9 robots each, no XP or scrap (§9.3); then `FINAL_S1` and `FINAL_S2`, mixed elite squads |

**Decided by REX MODE, Jan 1 (v0.6.4):** remove the former extra MVP squads from Sector 1, Sector 3 and the final approach, which compensated for skipping Sector 2. MVP and Target now have the same squad counts except in Sector 2.

Rules: at most 2 robots attack at once (attack tokens), and at most one of them is ranged; others circle. Off-screen attacks get an audio cue + indicator. The MVP and Target weapon distribution for every squad is in [robot-arsenal-spec.md](robot-arsenal-spec.md) §6; where that table differs from this summary table, it takes precedence. From v0.7.4, that table also includes the fodder substitutions in [fodder-roster-spec.md](fodder-roster-spec.md) §6.

---

### 9.3 Final-approach patrol squads (v0.7.8)

**DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** add the two previously held squads now, at the start of the final approach, in **both MVP and Target** for every pick. They are a required part of every run. IDs, composition, placement and coordinates below are **PROPOSED** tuning. Slot-by-slot mapping: [fodder-roster-spec.md](fodder-roster-spec.md) §13.

| Squad ID | Wave 1 — starts 0.8 s after the player enters the arena trigger | Wave 2 — starts when every wave-1 robot is defeated | Total |
|---|---|---|---:|
| **`FINAL_P1`** | 1 Dog + 3 Strikers + 1 Gunner (5) | 1 Spider + 1 Knight + 1 Dog + 1 Gunner (4) | 9 robots, 325 HP |
| **`FINAL_P2`** | 1 Bear + 1 Dog + 2 Strikers + 1 Gunner (5) | 1 Boar + 1 Hawk + 1 Dog + 1 Striker (4) | 9 robots, 345 HP |

- **Composition limits:** at most one Bear, one Spider, one Knight, one Boar and one Hawk per squad. Together the two squads use all six new fodder types. Every one of them has already been introduced by the end of Sector 3, so no new introduction is needed.
- **Tokens:** both waves use `maxAttackers` 2 and a 30-frame gap, with one attack pool per squad across both waves. At most **2** attackers at once; at most **1** ranged attacker and at most **1** red attack, both scene-wide. A Spider Filament bolt takes a normal token and the ranged token. Each red attack takes a normal token and the red slot. No robot uses two red moves in a row. At most one token holder may be outside the camera view.
- **Travelling attacks:** only one at a time among Boar Pass, Hawk Talon dive and Crashing stoop, Dog Pounce and Low rush, and Bear Shoulder charge. The Boar holds its token across both passes. The Hawk must be visible before it receives a token.
- **Cleanup:** clearing a squad, player death and reset release all tokens and clear hostile effects. The two squads never run at the same time.
- **Death:** every robot dies at 0 HP. A posture-broken robot still offers the optional bonus deathblow.

- **Deck:** extend the approach backward in `Cradle_Chamber`, for every pick and both builds. Add a flat deck **22 × 44 m**, X −11 to 11 and **Z −124 to −80**, floor top Y = 0; it joins the existing approach floor at Z −80 (`Greybox/CradleChamberBootstrap.cs:124`). Close the back at Z −124 and close the two shoulder gaps where the 22 m deck meets the existing 16 m corridor. Side walls are 8 m tall. There are no open edges and no traversal requirement.
- **Start:** the player now starts at **(0, 0.9, −120.5)**, checkpoint **`FINAL_START`**.

| Squad | Arena (entry → exit barrier) | Arena trigger centre (size 22 × 12 × 3 m) | Spawn origin |
|---|---|---|---|
| `FINAL_P1` | Z −117 → −101 (16 m) | (0, 4, −113.5) | (0, 0, −111) |
| `FINAL_P2` | Z −97 → −81 (16 m) | (0, 4, −93.5) | (0, 0, −91) |

- **Spider anchors:** two wall anchors in the `FINAL_P1` arena, at X −10.8 and +10.8, Y 2.8, Z −106 and −103 respectively, visible from its entrance.
- **Triggers:** each squad's exit barrier is closed before the fight starts, so the squad cannot be skipped. Entering the full-width arena trigger closes the entry barrier and starts wave 1 after 0.8 s. Wave 2 uses `OnWaveCleared`. Clearing wave 2 opens both barriers and records the squad as cleared. `FINAL_P2` also requires `FINAL_P1` to be cleared before it can latch.
- **Between the squads:** checkpoint **`FINAL_P_MID`** at Z −99.5, with the player respawning at (0, 0.9, −99.5). Use 22 m-wide checkpoint triggers on this deck.
- **After `FINAL_P2`:** restore **30 HP** once, capped at max HP, with no XP. Then the player walks onto the existing approach at Z −80 and continues through `FINAL_S1` → `FINAL_S2` → FINAL-RC (Miyako) → Cradle. The existing checkpoint `FINAL_APPROACH` at Z −74 stays as it is.
- **Retry:** death restarts only an uncleared squad, from `FINAL_START` or `FINAL_P_MID`. A cleared squad stays cleared and is not respawned.
- **Story:** no new cutscene. The old Miyako lines about her ward patrols are retired. The squads are patrols of the seven rival Houses.

**Rewards**

- **No XP and no scrap.** Neither squad drops scrap, and neither gives a clear bonus, on a normal 0-HP kill or on a bonus deathblow. Use `SquadDirector.SuppressScrap`, because the game credits scrap and XP together (`Flow/RunState.cs:402-408`).
- **Total unchanged: 842 XP/scrap** on every route in MVP and Target. The player enters the final approach with 727, stays at 727 after both new squads, reaches level 9 at `FINAL_S1` (781) and level 10 at `FINAL_S2` (842).
- **Hypothetical:** if these squads paid normal scrap, they would add **172** (78 + 74 from robots, plus two clear bonuses of 10), for **1,014**. This is not used.
- **Wallet and tiers unchanged:** 842 without optional caches, 937 with optional caches, 1,032 with the Sector 3 pickups too (Target 1,062, because S3-F is Target-only; v0.7.9). Printer tiers cost 100 / 160 / 310 and resin caster tiers 90 / 150 / 330, 1,140 for all six. The player can still buy **5 of 6**, not all six.
- **Other combat drops:** perfect parries (+6 mana), bonus deathblows (+15 mana) and the existing ~25% refill drop stay as for other fodder. None of these is XP or scrap.

## 10. Upgrade loop: scrap, levels, stolen gear and 3D printer

### 10.1 Economy

**Decided by REX MODE (v0.6.2): scrap is XP. 1 XP/scrap = 1 XP.** There is one saved counter, `totalXp`. Every reward below, plus squad-clear bonuses, feeds that counter through `OnScrapIntake`. The printer never charges scrap for refinements or ability switching. **Decided (REX MODE, 3:55 PM):** each scrap also fills a spendable wallet, which pays only for the new home-base printer and resin caster tiers (§10.6); spending never removes XP. In the tables, **XP/scrap** means this single unit.

| Source | XP/scrap |
|---|---:|
| Striker / Lancer / Gunner / Bulwark / Drone / Captain | 8 / 10 / 10 / 15 / 6 / 30 |
| Dog / Bear / Spider / Knight (PROPOSED) | 8 / 8 / 10 / 8 |
| Squad-clear bonus | **10**, once per squad; adjusted for some MVP squads as listed in §10.5. Target Sector 2 squad 1: **12**, compensating for the Dog that replaces a Lancer (PROPOSED) |
| Optional traversal cache | 25–40 |
| Sector 1 / Sector 2 / Sector 3 boss / Final | 80 / 100 / 120 / — |
| Home-base starter cache (one time) | 30 |
| Main-path total at end of run | **842**, both MVP and Target |

| Main-path segment | MVP XP/scrap | Target XP/scrap |
|---|---:|---:|
| Home-base cache | 30 | 30 |
| Sector 1 squads | 34 + 36 + 38 = 108 | 108 |
| Sector 1 boss (`Sector1.asset`) | 80 | 80 |
| Sector 2 squads | 59 + 68 = 127 | 40 + 41 + 46 = 127 |
| Sector 2 boss (`Sector2.asset`) | 100 | 100 |
| Sector 3 squads | 45 + 64 + 53 = 162 | 162 |
| Sector 3 boss (`Sector3.asset`) | 120 | 120 |
| Final approach | 54 + 61 = 115 | 115 |
| **Total** | **842** | **842** |

**Sector 3 XP/scrap:** the **120** in `Sector3.asset` is the Sector 3 boss reward, credited as 120 XP. Target squad drops are **132** (35 + 54 + 43), plus **30** clear bonuses = **162**. MVP squad drops are **130** (34 + 54 + 42), plus **32** clear bonuses (11 + 10 + 11) = **162**. Two optional caches add 30 + 35 (PROPOSED). See `sector3-greybox-spec.md` §10. Keep the serialized Unity field name `scrap`; label it **XP/scrap** in the Inspector and credit its value to XP.

- XP/scrap and levels are kept on death.
- **Collecting and refining:** the astral left hand collects scrap and tech-part fragments (§2.1), which immediately become XP. "Tech parts" is a cosmetic term, not a second currency. The printer refines stolen abilities using free charges granted by defeated sector bosses. Printer locations are unchanged.
- **Opening flow:** Title → Pairing Lounge (pick 1 of 8) → kidnapping cutscene → T0 tutorial lane → home-base printer room → Sector 1 Skybridge Causeway. The home-base printer is used after T0 and before Sector 1.
- **Home-base starter cache (v0.5.8, adopted):** one gold **#F2C94C** cache at local **(−4, 0, 3)** in the home-base printer room only, with **30 XP/scrap**. Cache body **0.8 × 0.8 × 0.8 m** (World's PROPOSED size, adopted). It is collected automatically within 1 m and does not reset on death or scene load. It adds **30 XP** and does not yet cause a level-up. The home-base printer shows how stolen abilities will be refined; the player interacts once to unlock the exit. The T0 training Striker drops no XP/scrap.
- **Sector 1:** in both builds, main-path robot drops give **78 XP/scrap**, plus **30** from squad clears = **108**. Optional detours add up to **65 XP/scrap**, and the boss gives **80 XP/scrap**.
- Printers: the home base after T0 and before Sector 1, and one checkpoint before each boss gate (and after each boss). No other printer room has a scrap cache.
- **Rest checkpoints (v0.7.2, DECIDED, REX MODE, 4:19 and 4:24 PM):** each sector's rest checkpoint links instantly to the home base with the one-button return, and replenishes mana, stamina and health. Rest stops give no XP or scrap.
- **Home-base link — decided (REX MODE, 3:55 PM):** every post-boss printer links instantly to the home base, with a one-button return to the same spot. The final-approach printer also links (**DECIDED (coordinator), open to change if REX MODE objects**). Details in §10.6.

### 10.2 Stolen boss gear and abilities (v0.6.1)

After the **final deathblow**, the hero's astral hand takes the defeated girl's signature armor and tech (§2.2). She remains in her full-coverage plug suit (§2.3). The hero immediately modifies that gear and attaches it to his own equipment and **gains her ability at level 1, for free**. This replaces the former boss-gear blueprint system. The signature ability belongs to **the defeated girl**; traversal packs belong to the **boss slot** (§7.2). Robots still drop scrap (§10.1). Boss scrap awards are unchanged.

**Signature abilities by girl:** **Kaede — Foldstep Draw** (`FoldstepDraw`), **Mireille — Second Step** (`SecondStep`), **Iris — Wheelstep Rhythm** (`WheelstepRhythm`), **Noa — Catchline Draw** (`CatchlineDraw`), **Vela — Field Prism** (`FieldPrism`), **Astra — Pocket Astrolabe** (`PocketAstrolabe`). Also **Lian — Command Sweep** and **Rhea — Foundry Piston**. Sector 3 granting is **FIXED** since `b5ecd6c`: at `f716ecc`, `GearTearSequence.Acquire()` grants and announces Pocket Astrolabe or Field Prism (`Flow/GearTearSequence.cs:148-153`).

**Every ability value and input below is PROPOSED.** A target run gives **3 abilities**, one from each sector boss; MVP gives the Sector 1 and Sector 2 abilities, plus the Conductor ability if built. Each ability works on its own, and any combination of three works without requiring a synergy.

| Girl | Hero ability | Function | Input | Cooldown | Damage / posture | White/red interaction | Tier |
|---|---|---|---|---|---|---|---|
| **Lian** | **Command Sweep** | The refitted glaive guard extends along the katana for one 150° sweep, 3.5 m reach, up to 5 enemies. Startup 0.20 s | Equipped ability slot | 6 s | 24 / 28 per enemy hit | No hero telegraph. Enemies cannot parry it; breaks a Bulwark's frontal shield | **MVP** |
| **Kaede** | **Foldstep Draw** | Blink up to 5 m to a safe point behind the targeted enemy, then make one quick-draw cut with the katana. Total 0.35 s. No spectral blades. With no target in range, it does not fire and uses no cooldown | Equipped ability slot | 7 s | 28 / 30 | No hero telegraph. Enemies cannot parry it. Kaede-origin hit reaches behind a Bulwark's shield. Only 0.15 s of invulnerability during the blink; not a replacement for dodging red attacks | **MVP** |
| **Mireille** | **Second Step** | A 3 m thrust, then an echo of the same thrust **0.40 s later** at the same target if it is within 4 m. **Defaults (PROPOSED):** startup **0.15 s**, active **0.10 s**, recovery **0.25 s**; one target up to **3 m** away; no i-frames. If the target dies, leaves range or the hero changes loadout before the echo, the echo fades; clear it on death. The echo never copies another ability, and Second Step does not copy her counter stance | Equipped ability slot | 6 s | 15 / 15, plus echo 15 / 15 (total 30 / 30) | No hero telegraph. Enemies cannot parry either hit. A Bulwark's shield blocks the first hit's posture by half; the echo follows the first hit | **MVP** |
| **Rhea** | **Foundry Piston** | A 2 m straight punch with the astral left hand. Startup 0.25 s. **Super armor** for 0.60 s from the start: the hero takes full HP damage and 50% posture damage but does not flinch. Red attacks still damage him | Equipped ability slot | 8 s | 30 / 40 | No hero telegraph. Enemies cannot parry it; breaks a Bulwark's shield | **MVP** |
| **Noa** | **Catchline Draw** | Fire a tether up to 10 m and pull one light robot to 1.5 m in front of the hero. Against a boss, heavy robot or Bulwark, the target stays put and the tether delivers a stronger pulse instead | Equipped ability slot | 7 s | Light robot: 16 / 16. Boss or heavy: 24 / 24 | No hero telegraph. Enemies cannot parry it. The pulse bypasses a Bulwark's shield | Target; **MVP whenever Noa's kit is ready** (PROPOSED) |
| **Astra** | **Pocket Astrolabe** | A hand-sized copy of her disc floats beside the astral hand and fires one straight lance, 12 m long, piercing up to 3 enemies. The hero does **not** grow giant | Equipped ability slot | 7 s | 26 / 24 per enemy | No hero telegraph. Enemies cannot parry it. A Bulwark's shield blocks the lance and stops it | Target; next priority after MVP |
| **Iris** | **Wheelstep Rhythm** | Capoeira-inspired kick style: two flowing spinning kicks around the hero, 2.5 m radius, up to 4 enemies. The second kick lands **0.30 s** after the first. First startup 0.15 s. Also grants the slot-2 acrobatics pack when she fills slot 2 | Equipped ability slot | 6 s | 14 / 12, plus 16 / 18 (total 30 / 30) per enemy | No hero telegraph. Enemies cannot parry it. The first kick is blocked by a Bulwark's frontal shield; the second breaks that shield | **MVP** |
| **Vela** | **Field Prism** | Deploy one small turret at the hero's position for **6 s**. It fires at the nearest visible enemy within 10 m once per second (6 shots). Maximum one turret. It has 20 HP and does not draw mandatory boss attacks | Equipped ability slot | 10 s from deployment | 4 / 3 per shot (total 24 / 18) | No hero telegraph. Enemies cannot parry its shots. A Bulwark's frontal shield blocks them | Target; next priority after MVP |
| **Miyako** (former stretch Sector 4; retired v0.7.7) | **Lantern Exchange** (retired) | Restore up to **15 HP** and mark the nearest visible enemy within 8 m. The mark deals damage once per second for 3 s. Healing is limited to **45 HP per boss encounter**; the curse still works after that | Equipped ability slot | 12 s | Curse 5 / 4 per tick × 3 (total 15 / 12) | No hero telegraph. Enemies cannot parry the curse. Healing begins only if the 0.30 s startup completes; taking a hit during startup cancels the use without starting the cooldown | Stretch |
| **Slot 1 — Lian, Kaede or Mireille** | **Double jump** | One extra jump in the air, 1.6 m (§5.1). Visual effect follows the defeated girl's gear | Space / A in air | Once per airtime | — / — | No combat i-frames | **MVP** |
| **Slot 2 — Iris, Rhea or Noa** | **Acrobatics pack** | Wall run, wall jump, cliff dive and mid-air self-catch (§5.1). Rhea or Noa grant the same traversal, flavoured by their gear, but give their own signature ability instead of Iris's kicks | Move into marked wall; Jump during wall run; Left Ctrl / L3 in air to dive; Jump to self-catch | Wall run 1.6 s; self-catch once per airtime | — / — | No combat i-frames. Self-catch negates fall damage | **MVP** |

**Shared ability rules (PROPOSED):**
- Abilities use **cooldowns only**, so they work in MVP without the target-tier Focus resource. Cooldown starts when the ability is used. Cooldowns are per ability and persist when swapping slots.
- Only one active ability action at a time, and at least **0.75 s** between uses of any abilities. Vela's deployed turret does not block other abilities. No ability resets, refunds or repeats another ability.
- Target the locked enemy first, otherwise the nearest visible enemy in front. Blinks and dashes stop at walls and never end over a void; if the hero uses Foldstep Draw and has no safe point behind the target, the hero stays where he is and cuts only if the target is within 2 m, otherwise the use is cancelled without cooldown.
- Abilities never gate required traversal. They cannot be used during deathblows, cutscenes, stagger or printer UI. Parry, deathblow and the giant-punch spectacle parry keep their existing priority; the spectacle parry cancels an ability startup without refunding its cooldown. An ability can start from idle or from attack recovery.
- White `#FFFFFF` and red `#E0402F` remain **enemy** telegraphs only. Hero abilities use the source girl's palette mixed with cyan astral traces. **Enemies, including robots and bosses, do not parry hero abilities.** Mireille's counter stance is the exception only in her own fight: if the player hits her counter, she still counters as before.
- Against a Bulwark, abilities not listed as breaking or bypassing its frontal shield are blocked and fire `OnPlayerAttackResolved(Blocked)`. Other hits use the existing player-hit resolution. Rhea's boss super armor still applies: full HP damage and 50% posture. Abilities follow the boss death rule and never kill a boss without a deathblow.
- No ability stuns or interrupts a boss during a red attack, a phase transition or the giant-punch spectacle.
- **Mana (REX MODE, 4:24 PM; costs PROPOSED):** each signature move costs mana from the bands in [resources-spec.md](resources-spec.md) §1.2: Command Sweep 25, Wheelstep Rhythm 25, Pocket Astrolabe 25, Foldstep Draw 25, Second Step 25, Foundry Piston 35, Catchline Draw 15, Field Prism 35. Lantern Exchange (35) is retired in v0.7.7 (§6.5). Cooldowns stay. Full values and frame data: [signature-moves-spec.md](signature-moves-spec.md).
- **Build status (REX MODE approved building the stolen signature moves as real moves, 4:25 PM):** at `f716ecc`, Foldstep Draw, Second Step, Command Sweep, Catchline Draw and Wheelstep Rhythm fall through to the Reversed Tide quick draw (`Player/KatanaCombatController.cs:544`), and every signature is fired from **V / D-pad Right** because F, R and C are not bound. Foundry Piston, Pocket Astrolabe and Lantern Exchange are implemented (Lantern Exchange is retired in v0.7.7); Field Prism applies six instant hits instead of deploying a turret. Build order: [unity-brief-signature-moves.md](unity-brief-signature-moves.md).

**Input model (PROPOSED):**
- **MVP: one slot.** A newly stolen ability **auto-equips**, replacing the current one. All acquired abilities remain owned, and the player can switch for free at any printer.
- **Target: three slots.** Each new ability fills the lowest empty slot, in acquisition order: Sector 1, Sector 2, Sector 3. A run gives at most three abilities, so storage is only needed if a later addition brings a fourth; the player may also swap abilities for free at any printer. Cooldowns belong to the ability, not the slot. **V / D-pad Right** never holds a signature; it always plays Reversed Tide.

| Slot | Keyboard | Gamepad | Tier |
|---|---|---|---|
| Ability 1 | **F** | **RT / R2** | MVP and Target |
| Ability 2 | **R** | **LT / L2** | Target |
| Ability 3 | **C** | **D-pad Down** | Target |

The starter quick draw uses **V / D-pad Right**, which is separate from all three ability slots. Traversal unlocks reuse movement keys. None of these ability controls is used by the existing gameplay controls in GDD §3 or `player-controller-tuning.md`, or by the current Unity `GameInputReader`. The D-pad navigates the hair picker only inside that menu. Unity also uses Left Ctrl and L3 for sprint, which remain unchanged.

**MVP scope (PROPOSED):** build the **three Duelist abilities**: Lian, Kaede and Mireille, because Lian is the default Sector 1 boss and Kaede replaces her when Lian is picked; keep Mireille available for testing and Option A. Also build **Iris's Wheelstep Rhythm** and **Rhea's Foundry Piston**, because Rhea replaces Iris when Iris is picked, and both traversal packs. **Enable Noa's Catchline Draw in MVP whenever Noa's kit is ready** (PROPOSED). MVP also has a Sector 3 Conductor fight. If the Conductor abilities are not yet built, defeating the MVP Sector 3 boss still plays the gear-tear and gives **120 XP/scrap**; her gear is stored cosmetically, and the player keeps the Sector 1 and Sector 2 abilities for the Heptarch. The Sector 3 Conductor abilities are the **first addition** if time allows. Target adds the remaining abilities for all eight girls. Lantern Exchange is retired (v0.7.7).

**Balance and the Heptarch (PROPOSED):**
- Every offensive ability deals roughly **24–30 HP** per use to a single target at level 1, comparable to a heavy attack (25), but only every 6–12 s. Rhea trades timing risk for 40 posture.
- Against the **Heptarch Engine**, all stolen abilities deal **60% HP damage and 50% posture damage**. The engine cannot be pulled, blinked through or interrupted by them. Ability damage from all sources is capped at **90 HP per Heptarch health segment** (25% of 360); after the cap, abilities deal no HP damage until the next segment. They obey the same cap at upgraded levels.
- Abilities cannot damage operator holograms. Vela's turret is destroyed during each Heptarch phase transition.
- Cooldowns do not reset between Heptarch phases. Clear active projectiles, echoes and turrets on death, and reset cooldowns when a retry starts. Acquired abilities and upgrade levels are kept on death.
- Test every possible trio once in automated validation, and play the Heptarch with at least three different trios, (the former Miyako trio test is retired in v0.7.7).

#### Printer upgrades and former boss gear (v0.6.1, PROPOSED)

- The printer **refines stolen abilities** and lets the player switch equipped abilities for free. Each defeated sector girl boss grants **one free refinement charge**, collected at her post-boss printer. Refinements never cost XP/scrap or wallet scrap. The wallet pays only for the separate printer and resin caster tiers in §10.6.
- Ability level 2: **+20%** damage and posture. Ability level 3: **+40%** damage and posture relative to level 1, and no cooldown reduction. For healing or turrets, scale the numeric damage only; (the former rule for Miyako's healing cap is retired in v0.7.7). Traversal packs are always passive and are not upgraded.
- **Former boss-gear blueprints:** Twin Thrusters, Core Plate and Titan Knuckle Servo are retired as new unlocks. Skill and stat growth now come from levels and stolen abilities. The former generic Blade, Body and Mobility purchases (§10.4) are also retired.
- The former stretch **Iaido Draw** Focus move and **Iaido Sheath** are superseded by the starter **Reversed Tide** quick draw (§4.7), so there is only one basic quick-draw move. Focus is not required for MVP.

**Reusing boss art (PROPOSED):** the hero and the girls are on humanoid rigs, but the hero's katana is in his right hand. Reuse effects before reusing whole animations.

| Girl | Reusable from her boss kit | Change for the hero |
|---|---|---|
| Lian | Glaive-arc VFX, swing sound | Retimed hero katana sweep; scale the arc from 4 m to 3.5 m |
| Kaede | Teleport VFX and sound, draw motion idea | Existing hero draw animation plus a short blink; no spectral blades |
| Mireille | Echo trail and shimmer, 0.40 s timing | Hero thrust; the echo is an afterimage of the hero's katana, emitted by Mireille's compact echo projector on the hero's left-hip scabbard |
| Rhea | Uppercut or punch VFX, hydraulic sound, armor feedback | Shorter left-arm punch; do not show Rhea's super-armor effect as an enemy telegraph |
| Noa | Lasso tether VFX and sound | Fire the tether from the astral left hand |
| Astra | Astrolabe disc mesh, lance VFX, sound | Shrink the disc to hand size; do not reuse Titan growth |
| Iris | Thruster VFX, ring flutter sound, acrobatic spin | Hero capoeira-inspired spinning kicks with sky-blue thruster traces; reuse her thruster effect for wall runs and self-catches |
| Vela | Turret or lantern mesh, bolt VFX, sound | Friendly turret; remove enemy white/red telegraph overlays from its bolts |
| Miyako (bodyguard and healer, v0.7.7) | Heal VFX, staff | Heal glow stays soft jade #7FE0B0 at rest stops. Curse chartreuse #B6FF3B is retired with the curse (§6.5, §14) |

### 10.3 Printer UI

- Left: **Stolen Gear** (passive traversal and signature abilities).
- Center: rotating 3D preview of the hero, showing the stolen gear refitted onto his equipment.
- Right: ability name, source girl, description, ability level, **Equip** and **Refine (free charge)** buttons. Refining uses one free refinement charge and does not deduct XP/scrap (§10.2, §10.5).
- **Home base only (PROPOSED):** tabs **Printer tiers** and **Resin caster**, each tier showing its wallet cost, benefit and Buy / Locked / Owned. Show the wallet balance top right. Linked route printers add a **Home base** button (§10.6).
- Printing: 2 s printer animation (optional skip), whir SFX, stat change shown. **PROPOSED (v0.5.9):** the 3D/resin printer shows the hero holding the astral left hand over the printer while it reshapes the selected stolen gear, without feeding or deducting collected scrap; the duration is unchanged.
- Controller and keyboard navigable. Show **level, XP/scrap total and XP bar, and free refinement charges** top-right. There is no separate scrap balance or price display.

**Printer room and interaction (v0.5.7):** reuse the K1 printer-room blockout for the home base and every later printer. Local origin is the centre of the K1 entrance at floor level. K1 is **14 × 16 m** (X −7 to 7, Z 0–16), with an **8 m** ceiling. Opening flow: Title → Pairing Lounge (pick 1 of 8) → kidnapping cutscene → T0 tutorial lane → home-base printer room → Sector 1 Skybridge Causeway.
- **K1 entry:** **4 m wide**, centred at (0, 0, 0), on the 2 m module. Height **4 m (proposed)**. K1 exit is **6 × 6 m** at (0, 0, 16). CP1 trigger spans Z = 2; respawn (0, 0, 4).
- **Home-base exit (v0.5.8, adopted):** replace K2 and the boss gate with a **6 × 6 m** downward transfer lift, **centred on X = 0**, occupying **X −3 to 3, Z 16 to 22**, centre **(0, 0, 19)**. It travels **12 m** down at **4 m/s**, so **3.0 s**, then fades to Sector 1 CP0. It unlocks after the first printer interaction: inspect the printer; no XP/scrap is spent. The lift is 8 m beyond the printer interaction point U (−1, 0, 8) along Z, well outside the 2 m interaction radius, and 16 m from the 4 × 4 m K1 entry at (0, 0, 0), so neither overlaps it. The cache at (−4, 0, 3) is clear of the lift and the entry. Leave the pre-boss K1 rooms connected to K2 and their boss gates.
- **Printer:** 4 × 4 m footprint (X −6 to −2, Z 6–10), 6 m tall, centre (−4, 0, 8), facing +X. Interaction point U = **(−1, 0, 8)**, facing −X; set `Printer.interactionPoint` to U.
- **Interaction radius:** **2 m**, horizontal distance from U, excluding the area inside the printer collider. Show a purple prompt and open with E / RB. Lock player movement and combat while the UI is open.
- **Printer UI camera:** at **(3, 2, 11)**, aimed at **(−2.2, 1.4, 8)**, **55° horizontal FOV** (32.6° vertical at 16:9). Blend in over 0.4 s. The three-column printer UI is a translucent screen overlay on top of this view **(proposed)**, leaving the hero and printer visible around its panels. On closing, blend 0.4 s back to the gameplay camera 4.5 m behind the player.
- **Scrap cache:** only the home-base instance has the one-time **30 XP/scrap** starter cache at (−4, 0, 3), a 0.8 m gold cube; see §10.1. Keep X = 1 to 7 free of fixed props.
- **Home-base materials (v0.5.8):** the MVP home base reuses the **Sector 1 materials**: steel walls `#C8CBD0`, floor `#7C8086`, black hex `#232429`, gold trim `#C9A45C`. A home-base accent is a Target-build extra only. Use interaction purple `#8E5BD8` only on the printer and its prompt; the cache body is gold (a purple interaction cue is allowed on the cache, but not required), and the lift uses a non-purple cue such as the blue lift color `#2878D0` (**PROPOSED**).

### 10.4 Former printer upgrades

Retired in v0.6.2. Level-ups and stolen abilities replace the former generic purchases, and printer refinements are free (§10.2, §10.5). Do not create purchase data for the retired upgrades. The home-base printer and resin caster tiers (§10.6) are new purchases paid from the wallet; they are not the retired upgrades.

### 10.5 Progression: levels, XP and stolen powers (v0.6.1, PROPOSED)

The player starts with only the starter moveset (§4.7) and grows through level-ups and boss steals. The level curve depends on **placed encounters**, not elapsed time. All values in this subsection are **PROPOSED**.

**Run-length reference:** our own internal design floor remains **30+ minutes**, and our own design target remains **45–60 minutes**. §11 estimates **54.5 minutes** for Target and **51 minutes** for MVP. Separately, **QA estimates the current run at about 20.5 minutes for a skilled player and about 33 minutes for a first clear**. That 20–33 minute range describes QA's estimate of the current run; it is not a design target. The skilled QA estimate is below our floor, and both QA estimates are below our target, so playtests should measure whether the planned content closes that gap. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** The same encounter-based level curve applies regardless of run time.

#### Currency — decided by REX MODE

**Scrap is XP (Option 1, adopted).** Each astral-hand intake fills the XP bar, and the hero levels up automatically in the field without interrupting combat. The printer remains a checkpoint where the hero views and switches stolen gear and refines stolen abilities **for free**: each defeated sector girl boss gives one free refinement charge at her post-boss printer. Use a charge on one owned stolen ability to raise it one level, up to ability level 3. Gear grafts onto the hero immediately at the gear-tear, so the printer's first view only displays it.

Rejected: Option 2, which would have kept XP and spendable scrap as separate currencies.

**Updated (REX MODE, 3:55 PM):** scrap still gives 1 XP, and the same amount also goes into a spendable **scrap wallet**. The wallet pays only for the home-base printer and resin caster tiers (§10.6). Spending never removes XP or levels, and free refinements stay free. This supersedes the 11:37 AM rule "scrap counts as XP, and the printer doesn't charge" for those new tiers only.

#### XP sources

| Source | XP/scrap (1 XP/scrap = 1 XP) |
|---|---:|
| R-1 Striker | 8 |
| R-2 Lancer | 10 |
| R-3 Gunner | 10 |
| R-4 Bulwark | 15 |
| R-5 Drone | 6 |
| R-6 Captain | 30 |
| Squad-clear bonus | **10**, once per cleared squad, in addition to robot drops |
| Sector 1 boss | **80**, plus double jump and her stolen ability |
| Sector 2 boss | **100**, plus acrobatics and her stolen ability |
| Sector 3 boss | **120**, plus her stolen ability |
| Heptarch Engine | 0; leads to the ending |
| Home-base starter cache | 30, existing one-time cache |
| Optional traversal cache | 25–40, existing |

- T0 training Striker still gives 0. Each robot, squad bonus, cache and boss reward is granted once per run. Summoned adds and respawning enemies give 0 unless explicitly listed.
- No XP or levels are lost on death. Show an XP bar next to the level number; a level-up adds the new maximum HP and also restores the **amount of HP gained**, rather than fully healing.
- Boss rewards, steals and level-ups happen during the existing reward beat and appear as HUD notices after control returns. Never pause the game for a level-up.

#### Level curve

Levels **1–10**. Each level above 1 adds **+10 max HP** and **+5 max posture**: level 10 has **190 HP** and **145 posture**. Level-ups unlock moves automatically; there is no choice menu.

| Level | Cumulative XP/scrap | Grant |
|---:|---:|---|
| 1 | 0 | Starter moveset only (§4.7) |
| 2 | 60 | **Dash strike:** existing 12 damage / 10 posture, 4 m; unlocked for Light during a dash |
| 3 | 135 | **Closing Current (Light 4):** after Light 3, press Light again; 0.10 / 0.10 / 0.35 s, 16 damage / 14 posture, 0.4 m step |
| 4 | 210 | **Anvil Rise (charged heavy):** Heavy changes to firing on release; hold Right mouse / Y for **0.60 s**, then release for 35 damage / 40 posture. A release under 0.15 s, or any release before 0.60 s, gives the normal heavy, 25 / 30 |
| 5 | 290 | **Crosswind Pair and Drop Anchor:** existing two aerial lights and aerial plunge. Requires `DoubleJumpUnlocked` as well |
| 6 | 440 | **Backcurrent (parry → riposte):** after a perfect parry, press Light within **0.60 s** for one 0.08 s startup counter, 18 damage / 22 posture. Parry and guard windows themselves stay unchanged |
| 7 | 550 | **Quick-draw upgrade I:** level-7 cooldown reduction removed (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM). Replacement (**DECIDED (coordinator), open to change if REX MODE objects**): a Reversed Tide that hits at least one enemy refunds **5 mana** |
| 8 | 720 | **Quick-draw upgrade II:** Reversed Tide **28 damage / 30 posture**, still no teleport |
| 9 | 780 | **+10% basic katana damage**, beyond the HP and posture increase |
| 10 | 840 | **+10% basic katana posture damage** |

- **Mana growth (v0.7.2, PROPOSED):** max mana is 100 at level 1 and grows by 5 per level to 145 at level 10 (§4.4.1). No level unlocks traversal or changes stamina.
**Level 9 and 10 bonuses (v0.6.7, PROPOSED):** level 9 adds **10% HP damage** and level 10 adds **10% posture damage** to every included attack below. Level 9 changes damage only; level 10 keeps that damage bonus and adds the posture bonus.

| Attack | Receives level 9 and 10 bonuses | Level 10 values: damage / posture |
|---|---|---|
| Light 1 / Light 2 / Light 3 / Light 4 | **Yes** | 11 / 8.8; 11 / 8.8; 15.4 / 13.2; 17.6 / 15.4 |
| Heavy (Rising Cut) | **Yes** | 27.5 / 33 |
| Charged heavy | **Yes**, it is a variant of Heavy | 38.5 / 44 |
| Dash strike | **Yes**, it is a Light attack during a dash | 13.2 / 11 |
| Aerial light (each hit) | **Yes** | 8.8 / 6.6 |
| Aerial plunge | **Yes** | 24.2 / 27.5 |
| Reversed Tide | **No**; it has its own upgrades at levels 7 and 8 | 28 / 30 |
| Parry → riposte | **No**; it is a separate counter | 18 / 22 |
| Stolen boss abilities, Focus moves and stretch Iaido Draw | **No**; stolen abilities scale only through free refinement | Unchanged by these levels |
| Posture from parries; reflected projectiles | **No** | Unchanged |
| Deathblows | **No** | Still remove the current segment |

Apply each bonus once to the base attack value, before target-specific modifiers such as super armor, and keep fractional values.

**Level 3–6 unlocks (v0.6.8):** full implementation is in [levelup-unlocks-lv3-6.md](levelup-unlocks-lv3-6.md). Timings are startup / active / recovery in seconds.

| Level | Cumulative XP | Unlock | Result | Main-path position, MVP / Target | Clips and priority |
|---:|---:|---|---|---|---|
| 3 | **135** | **Closing Current** | Fourth light: 0.10 / 0.10 / 0.35 s, 16 damage / 14 posture, 0.4 m step | Sector 1 S3 / same | `hero_light_4` — P0 |
| 4 | **210** | **Anvil Rise** | Charged heavy on release after holding 0.60 s: 0.00 / 0.12 / 0.45 s, 35 / 40 | Boss slot 1 gear-tear / same | `hero_charge_hold`, `hero_heavy_charged` — P1 |
| 5 | **290** | **Crosswind Pair and Drop Anchor** | Two aerial lights, 8 / 6 each, and a plunge, 22 / 25, with a 2.5 m landing shockwave. **Requires double jump** (`DoubleJumpUnlocked`) | Sector 2 S2 / same | `hero_air_light_1`, `hero_air_light_2`, `hero_air_plunge`, `hero_air_plunge_land` — P1 |
| 6 | **440** | **Backcurrent** | Riposte: Light within 0.60 s after a perfect parry; 0.08 / 0.08 / 0.24 s, 18 / 22 | Boss slot 2 gear-tear / same | `hero_riposte` — P1 |

- These XP thresholds **match `RunState.cs`** at `4774a77`: `LevelXp` gives levels 3, 4, 5 and 6 at 135, 210, 290 and 440. Unlocks stay automatic and sequential, with no choice menu and no printer cost.
- **Optional caches:** on the main path the player has **345 XP** before boss 2 in both builds. Collecting **all three optional caches** before boss 2 — Sector 1 O1 (30), Sector 1 O2 (35) and Sector 2 O1 (30) — adds 95 XP and reaches **exactly 440 XP, level 6, just before boss 2**: in MVP on collecting Sector 2 O1 after S2, and in Target on clearing Sector 2 S3. With any one missing, the maximum is 410 and level 6 arrives at boss 2. Only the riposte unlocks early; wall run and the rest of the acrobatics still wait for boss 2.
- Unity added these level 3–6 unlocks and a level-up toast in **`4fd6905`**, and moved Drop Anchor recovery to the combat clock in **`fe80b3a`**. The eight clips above are still needed; use the stub fallbacks in the unlock spec until they are integrated.
- Since **`e7719e4`**, Unity moves 8 XP from the clear bonus of several squads to an additional Striker. Each squad's total is unchanged, so the cumulative totals and thresholds below still apply; a level can arrive on an earlier kill within the same squad than the per-kill points in the unlock spec.

**Charged heavy implementation:** at **levels 1–3**, Heavy fires **on press** as the normal heavy, **25 damage / 30 posture**. **From level 4**, Right mouse / Y charges while held and fires **on release**: a release in **under 0.15 s** gives the normal heavy (**25 / 30**), and holding for **0.60 s** then releasing gives **Anvil Rise** (**35 / 40**). Any other release before 0.60 s also gives the normal heavy. Holding beyond 0.60 s keeps the charged pose and does not fire until release. **Holding must not auto-repeat from idle**, at any level; every attack needs a fresh press. Dash, parry, incoming damage or death cancels a charge without an attack (§3).

#### Combined unlock timeline

Levels unlock only when the player collects the XP/scrap placed along the route. The minute marks below are **illustrative estimates derived from the §11 per-sector plan**, assuming squads are spread through each corridor; they are not triggers. The Target and MVP columns use our design estimates. The last two columns scale the MVP points proportionally to QA's current run estimates **for comparison only**.

| Run point | Target added XP/scrap | Target total XP/scrap | Unlock in order | Target design (54.5 min) | MVP design (51 min) | QA skilled, scaled (20.5 min) | QA first clear, scaled (33 min) |
|---|---:|---:|---|---:|---:|---:|---:|
| Start | 0 | 0 | **Level 1:** single jump, Light 1–3, heavy, Reversed Tide, dodge dash; parry/guard and deathblow remain | 0.0 | 0.0 | 0.0 | 0.0 |
| Home-base cache | 30 | 30 | No level yet | 6.5 | 6.5 | 2.6 | 4.2 |
| Sector 1 S1 | 24 + 10 | 64 | **Level 2:** dash strike | 8.9 | 8.9 | 3.6 | 5.7 |
| Sector 1 S2 | 26 + 10 | 100 | — | 10.1 | 10.1 | 4.1 | 6.6 |
| Sector 1 S3 | 28 + 10 | 138 | **Level 3:** Light 4 | 11.4 | 11.4 | 4.6 | 7.4 |
| **Boss slot 1** | 80 | 218 | **Steal: DoubleJump + slot-1 girl's signature ability; Level 4:** charged heavy | 17.5 | 17.5 | 7.0 | 11.3 |
| Sector 2 S1 | 30 + 10 | 258 | — | 20.4 | 20.0 | 8.0 | 12.9 |
| Sector 2 S2 | 31 + 10 | 299 | **Level 5:** air attacks | 21.6 | 21.0 | 8.4 | 13.6 |
| Sector 2 S3 | 36 + 10 | 345 | — (Target only) | 22.9 | — | — | — |
| **Boss slot 2** | 100 | 445 | **Steal: WallRun + WallJump + CliffDiveSelfCatch + Iris's capoeira-inspired kicks**, or the replacement girl's own signature ability; **Level 6:** parry riposte | 29.0 | 25.5 | 10.2 | 16.5 |
| Sector 3 S1 | 35 + 10 | 490 | — | 32.6 | 29.1 | 11.7 | 18.8 |
| Sector 3 S2 | 54 + 10 | 554 | **Level 7:** quick-draw upgrade I | 33.9 | 30.4 | 12.2 | 19.7 |
| Sector 3 S3 | 43 + 10 | 607 | — | 35.3 | 31.8 | 12.8 | 20.6 |
| **Boss slot 3** | 120 | 727 | **Steal: slot-3 girl's signature ability; Level 8:** quick-draw upgrade II | 42.5 | 39.0 | 15.7 | 25.2 |
| Final approach new squads `FINAL_P1` and `FINAL_P2` (v0.7.8) | 0 | 727 | None | — | — | — | — |
| Final approach squad 1 | 44 + 10 | 781 | **Level 9:** +10% basic katana damage | 44.5 | 41.0 | 16.5 | 26.5 |
| Final approach squad 2 | 51 + 10 | 842 | **Level 10:** +10% basic katana posture damage | 45.5 | 42.0 | 16.9 | 27.2 |
| Heptarch Engine → ending | 0 | 842 | Level 10 for the final fight | 54.5 | 51.0 | 20.5 | 33.0 |

MVP Sector 2 uses two squads: **S1 = 44 + 15 clear = 59**, reaching **277 XP/scrap**, and **S2 = 52 + 16 clear = 68**, reaching **345 XP/scrap**. All other sectors end at the same cumulative totals in both builds.

**Final approach compositions used for this calculation (PROPOSED):** squad 1 = 3 Strikers + 1 Lancer + 1 Gunner (44 + 10); squad 2 = 2 Strikers + 1 Bulwark + 2 Gunners (51 + 10). For MVP, which has only Strikers and Gunners, use **3 Strikers + 2 Gunners = 44 + 10 clear = 54 XP/scrap** and **2 Strikers + 3 Gunners = 46 + 15 clear = 61 XP/scrap**.

**Route rules:**
- The main Target route has **three Sector 1 squads**. If the two-squad variant is used, add the missing 38 XP to the Sector 1 boss reward or to the second squad, so the player still reaches level 3 before Boss #1.
- Optional caches can grant a level slightly early. Sector 1's two optional caches total 65; collecting both still leaves the player below level 5 before Boss #1. Collecting all three optional caches before boss 2 reaches level 6 just before that boss; see the level 3–6 unlocks above. Air attacks always also require double jump. No traversal power unlocks from levels.
- **MVP includes shortened Sector 2.** MVP Sector 1 gives 108 XP/scrap, Sector 2 gives 59 + 68 = 127, and Sector 3 gives 45 + 64 + 53 = 162. Each sector's squad total matches Target, as do the boss and final-approach rewards. Both builds end at **842 XP/scrap**. There is no MVP transition award.

**Former stretch Sector 4 (v0.6.9; cut permanently in v0.7.8):** with Sector 4 the run used to end at **1,129**, with level 9 at the second Sector 4 squad and level 10 at the third. With Sector 4 cut, every route follows the combined unlock timeline above and ends at **842**: level 9 at final-approach squad 1 (781) and level 10 at final-approach squad 2 (842). Levels stay 1–10. Both builds grant the acrobatics pack after slot 2.
- **Option A:** use the same level thresholds and scale each reward by **842 / (sum of that route's main-path rewards)**, or award fixed checkpoint XP. Prefer this simpler version: each of the 7 short girl fights gives **40 XP**, and the 7 squads before them each give a fixed **70 XP** total including robot drops (490), plus home-base 30 = **800**; add **42 XP** across the final approach = **842**. Slot rewards still come from the first and second fights.
- At level 10, further scrap still triggers the intake VFX and grants no additional level, but it still adds to the spendable wallet (§10.6).

### 10.6 Home base: growth, scrap wallet, printer and resin caster tiers

Full spec: [home-base-spec.md](home-base-spec.md). Structure **decided by REX MODE, 3:55 PM**; coordinator calls marked as such; remaining tuning **PROPOSED**.

- **Wallet (decided):** every XP reward, including squad-clear bonuses, caches and boss rewards (80 / 100 / 120), adds the same amount to the wallet. The wallet ends at **842** on every route (v0.7.7; it was 1,129 on the old Miyako-fought route), without optional caches. **v0.7.8:** `FINAL_P1` and `FINAL_P2` add no wallet scrap (§9.3). Spending never lowers XP.
- **Tier costs (DECIDED (coordinator), open to change if REX MODE objects):** printer 100 / 160 / 310; resin caster 90 / 150 / 330; all six 1,140. A player who skips optional caches can buy 5 of 6 tiers (83%), but not all six. **With optional caches (v0.7.7):** 842 + 95 = **937**; with the Sector 3 pickups too, **1,032** in MVP and **1,062** in Target (S3-F 30 is Target-only; v0.7.9). All still buy five of six, not all six (1,140) ([home-base-spec.md](home-base-spec.md) §1.4).
- **Printers refill HP, mana and stamina** on opening the UI (**DECIDED (coordinator), open to change if REX MODE objects**, 4:36 PM).
- **Printer tiers (DECIDED (coordinator), open to change if REX MODE objects):** P2 one bonus free refinement charge. P1 (15 HP per visit) and P3 (full HP and posture per visit) are redundant now that every printer refills HP. **Replacements (**DECIDED (coordinator), open to change if REX MODE objects**):** P1 **Mana cell**, +10 max mana; P3 **Posture service**, posture reset to 0 per printer visit and +5% posture damage from stolen signature moves. Costs stay 100 / 160 / 310 ([home-base-spec.md](home-base-spec.md) §4.2).
- **Resin caster (DECIDED (coordinator), open to change if REX MODE objects):** a separate machine, a bench used only in the base, that pours tinted resin coats onto the hero's katana fittings. C1 Grid Cyan, +5% posture damage on basic katana attacks; C2 Sunset Amber, +10 max posture; C3 Deep Chrome, +5% posture damage from parries. No tier changes parry windows or telegraph timing. **No refunds** on printer or caster tier purchases (**DECIDED (coordinator), open to change if REX MODE objects**).
- **Travel (decided):** instant link from every post-boss printer to the base and one-button return. The final-approach printer also links (**DECIDED (coordinator), open to change if REX MODE objects**). PROPOSED: 0.35 s fades, route checkpoint unchanged, Retry unchanged.
- **Growth (decided):** one expansion and one gear trophy per defeated girl. PROPOSED: four slot modules (E1 gallery, E2 caster bay, E3 portrait lounge, E4 lantern annex), per-girl trophy plinths, Synthwave style with no magenta except the chosen girl's portrait ring. **v0.7.8 — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):** three boss expansions (E1–E3); E4, the lantern annex, becomes **Miyako's infirmary**, open from the first home-base visit, with no trophy. The base ends at E1–E3 plus the infirmary on every route.

---

## 11. Pacing: 45–60 min target

**v0.7.2 sector structure (DECIDED, REX MODE, 4:19 PM):** each sector runs hallway A → rest checkpoint → hallway B → jump quest → printer + boss; the final approach runs hallway → rest → Cradle. Layouts: [sector-structure-spec.md](sector-structure-spec.md) §4.

| Route | Before v0.7.2 (skilled / first-timer) | After v0.7.2 (skilled / first-timer) |
|---|---:|---:|
| MVP, Miyako fought | 35.7 / 57.5 | **37.6 / 60.7** |
| MVP, Miyako picked | 30.1 / 48.9 | **31.3 / 51.0** |
| Target, Miyako fought | 35.8 / 57.6 | **37.7 / 60.8** |
| Target, Miyako picked | 30.2 / 48.9 | **31.4 / 51.0** |

- Added time when Miyako is fought: rest stops 5 × 0.15 / 0.25 = +0.75 / +1.25; S2 jump quest +0.40 / +0.70; S4 Lantern Span +0.50 / +0.80; S1 reorder +0.10 / +0.15; S3 halls +0.10 / +0.15; resources +0.00 / +0.10. Total **+1.85 / +3.15**. When Miyako is picked: 4 rest stops +0.60 / +1.00, no S4, total **+1.20 / +2.10**. PROPOSED estimates.
- Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** All four estimates clear it. The 30+ minute floor and 45–60 minute target are our own. First-timer runs with Miyako fought sit at about 60–61 min, at the top of our target.
- XP/scrap unchanged: **1,129** fought, **842** picked.
- **Fodder robots (v0.7.5, PROPOSED estimates):** with the substitutions and savings from making fodder deathblows optional ([fodder-roster-spec.md](fodder-roster-spec.md) §6.5), skilled / first-timer estimates are MVP **37.4 / 60.7** min with Miyako fought and **31.2 / 51.0** with Miyako picked; Target **37.5 / 60.7** and **31.3 / 51.0**. First-timer runs with Miyako fought remain slightly above our own 45–60 target. The added run time is fine (**DECIDED (coordinator), open to change if REX MODE objects**).
- **Boar and Hawk (v0.7.6, PROPOSED estimates):** current skilled / first-timer estimates are MVP **37.5 / 60.9** min with Miyako fought and **31.3 / 51.2** with Miyako picked; Target **37.4 / 60.7** and **31.3 / 51.1** ([fodder-roster-spec.md](fodder-roster-spec.md) §12.8). First-timer runs with Miyako fought remain slightly above our own 45–60 target.

**v0.7.8 run times — current (static estimates, not timed):** the two new squads add about **+2.0 min skilled / +3.2 min first-timer** in both builds. Each build has one route for all eight picks.

| Build | v0.7.7 skilled / first-timer (min) | **v0.7.8 skilled / first-timer (min)** | v0.7.8 if players stop for Miyako's rest lines (+0.1 / +0.3) |
|---|---:|---:|---:|
| **MVP, every pick** | 31.3 / 51.2 | **33.3 / 54.4** | 33.4 / 54.7 |
| **Target, every pick** | 31.3 / 51.1 | **33.3 / 54.3** | 33.4 / 54.6 |

- The two squads are included in every run (§9.3). Miyako's voiced lines play over the existing rest refill and add no required time.
- Calculation: the new squads have the same 18 robots and **670 HP** as the previously held proposal: 11 Strikers × 40 + 6 Gunners × 30 + 1 Lancer × 50 = 670. That proposal took 120 s skilled (108 s fighting + 12 s for triggers and waves) and about 192 s first-timer (172.8 s + 19 s). The Hawk adds 1 s skilled / 2 s first-timer, giving 121 / 194 s, which still rounds to **+2.0 / +3.2 min**. All new-roster robots here are repeats, so no learning time is added.
- Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."** Every route clears it: skilled estimates are about 18 min above it and first-timer estimates about 39 min above it.
- **Our own targets, not jam rules:** a **30+ minute** floor and a **45–60 minute** target. Skilled runs are about 3.3 min above the floor. First-timer runs sit inside 45–60.
- XP/scrap: **842** on every route.

**Full flow for MVP and Target:** Title → Pairing Lounge (pick 1 of 8) → kidnapping cutscene → T0 tutorial lane → home-base printer room → Sector 1 Skybridge Causeway → Sector 2 Foundry Stacks (shortened in MVP) → Sector 3 Crown Spire → final approach → Heptarch Engine → ending. There is no Sector 4; the Sector 3 post-boss printer leads to the drop shaft and the final approach, which starts with `FINAL_P1` and `FINAL_P2` (**v0.7.8**). Segments 1, 2 and 2a are the **intro segment, 7 min** in total (§6.2.1).

First-run estimates include learning, deaths and retries. **Every pick and its fixed lineup uses the same timeline**: bosses in a given sector share health, phases and rewards, so changing the lineup does not change the expected length. Boss banter (intro, phase change, defeat) plays during combat or scripted moments and needs no extra dialogue time.

| # | Segment | Content | Minutes |
|---|---|---|---|
| 1 | Pairing Lounge intro | Title, hero setup, arrival (4 s), pick 1 of 8, sweet scene (5 s), kidnapping by the other seven (26 s in both builds) | 3 |
| 2 | T0 tutorial lane | Run, single jump, air dash, 1 training Striker (white parry, red dodge, posture, optional deathblow), quick draw | 3 |
| 2a | Home-base printer room | Collect 30 XP/scrap, inspect printer and resin caster, lift down to Sector 1 | 1 |
| 3 | Sector 1 traversal | Skybridge lane, single jumps and air dashes, 1 optional cache | 2.5 |
| 4 | Sector 1 squads | 2–3 squads | 2.5 |
| 5 | Sector 1 boss | Lian, or Kaede if Lian is picked → steal double jump and her ability | 5.5 |
| 6 | Printer + story beat | Refine stolen ability, comm message from chosen girl | 1 |
| 7 | Sector 2 traversal | Foundry corridor, wall-run preview, 12 m double-jump gap; includes the post-boss acrobatics exit | 2.5 |
| 8 | Sector 2 squads | 3 squads incl. Bulwark | 3 |
| 9 | Sector 2 boss | Iris, or Rhea if Iris is picked → steal acrobatics and her ability | 5.5 |
| 10 | Printer + story beat | Second odd comm message | 1 |
| 11 | Sector 3 traversal | Inverted Crown Spire descent, wall runs, wall jumps and cliff dive | 2.5 |
| 12 | Sector 3 squads | 3 squads incl. Captain | 3 |
| 13 | Sector 3 boss | Astra, or Vela if Astra is picked, Titan growth, giant-punch slow-mo parry | 6.5 |
| 14 | Printer + descent | Final free refinements at the spire's tip, foreshadowing beat, drop shaft to the Bottom | 1 |
| 15 | Final approach | The Bottom: 2 elite squads, traversal to the Cradle Chamber | 2.5 |
| 16 | Final boss | Heptarch Engine | 6 |
| 17 | Ending | Reunion with chosen girl, mask slip, credits | 2.5 |
| | **Total** | | **54.5** |

Target range after playtest tuning: **48–56 min**. If early playtests run long, shorten squads and printer stops first; never cut the ending. Tune boss HP per sector, not per girl, so all eight routes stay within the same range.

**Run-length reference (corrected in v0.6.2):** QA estimates the **current run** at about **20.5 minutes skilled** and about **33 minutes for a first clear**. These figures are QA's current estimate, not a target set by REX MODE. Our design floor remains **30+ minutes** and our target remains **45–60 minutes**. The table above is the Target pacing plan.

**Per-sector estimates (v0.6.2, PROPOSED):**

| Segment | Target calculation (min) | Target | MVP calculation (min) | MVP |
|---|---|---:|---|---:|
| Intro | 3 lounge + 3 tutorial + 1 home-base printer | **7** | Same | **7** |
| Sector 1 | 2.5 traversal + 2.5 squads + 5.5 boss + 1 printer | **11.5** | Same | **11.5** |
| Sector 2 | 2.5 traversal including acrobatics exit + 3 squads (3 encounters) + 5.5 boss + 1 printer | **12** | 1.5 traversal including acrobatics exit + 2 squads (2 encounters) + 4 boss + 1 printer | **8.5** |
| Sector 3 | 2.5 traversal + 3 squads + 6.5 boss + 1 printer | **13** | Same, including acrobatics gates | **13** |
| Final approach | 2 elite squads and traversal | **2.5** | Same route with Strikers and Gunners | **2.5** |
| Heptarch Engine | Final fight | **6** | Same budget | **6** |
| Ending | Reunion, mask slip, credits | **2.5** | Same | **2.5** |
| **Total** | **7 + 11.5 + 12 + 13 + 2.5 + 6 + 2.5** | **54.5** | **7 + 11.5 + 8.5 + 13 + 2.5 + 6 + 2.5** | **51** |
| **QA current run estimate** | Not broken down by sector | **≈20.5 skilled / ≈33 first clear** | Not broken down by sector | **≈20.5 skilled / ≈33 first clear** |

**MVP route (3 sector bosses + final):** **54.5 − 12 + 8.5 = 51 min**. The former extra MVP squads, added to compensate for skipping Sector 2, are removed now that Sector 2 ships (**decided by REX MODE, Jan 1**). For the 4.0 min MVP slot 2 fight, MVP health is **2 × 280 HP**, compared with Target **2 × 360 HP**, also **decided by REX MODE, Jan 1**; keep both phases, all moves and posture 120, and tune after playtesting.

Compared with QA's current estimates, the MVP first-run plan is **51 − 33 = 18 min** longer, and Target is **54.5 − 33 = 21.5 min** longer. QA's skilled estimate of **20.5 min** is **9.5 min** below our 30-minute floor. Time full playtests of the expanded build before changing content.

**30-min floor check (PROPOSED fast runs):**

| Segment | Target fast run (min) | MVP fast run (min) |
|---|---:|---:|
| Intro | 2 lounge + 2.5 tutorial + 0.5 home base = **5** | **5** |
| Sector 1 | **7** | **7** |
| Sector 2 | **7** | **5** |
| Sector 3 | **7.5** | **7.5** |
| Final approach + Heptarch Engine | **1.5 + 4** | **1.5 + 4** |
| Ending | **2** | **2** |
| **Total** | **5 + 7 + 7 + 7.5 + 5.5 + 2 = 34** | **5 + 7 + 5 + 7.5 + 5.5 + 2 = 32** |

These fast-run estimates are design estimates for the completed planned routes, separate from QA's current 20.5 min skilled estimate. The current estimates above already include the two v0.7.8 final-approach squads; do not add their time a second time. This fast-run table is the earlier planning table. Never cut the ending.

**Stretch Sector 4 baseline run estimates (v0.6.9; history only, superseded by the v0.7.0 estimates below and by v0.7.7):** static estimates from `fifteen-minute-check.md`, not timed runs. Sector 4 adds about **+5.4 min skilled** and **+8.3 min first-timer**.

| Route | Skilled (min) | First-timer (min) |
|---|---:|---:|
| Without Sector 4 | 28.3 | 45.6 |
| **Main girl picked: Miyako fought** | **33.7** | **53.9** |
| **Miyako picked** (Sector 4 skipped) | **28.3** | **45.6** |

- Official [FAQ](https://joinaigamejam.com/#/faq): "Provide at least 15 minutes of gameplay with a clear start and finish." Every route above clears it on these estimates.
- The **30+ minute** floor and **45–60 minute** target are our own, not jam rules. When Miyako is fought, the skilled estimate is 3.7 min above the floor and the first-timer estimate is inside the target. A Miyako pick stays 1.7 min short of the floor on the skilled estimate; its first-timer estimate is 0.6 min inside the target.

- These estimates include **+0.8 min skilled / +1.3 min first-timer** on both routes for `e7719e4`, checked at **`ee93c44`**: eight added 40 HP Strikers (320 HP) at the previous rate of 6.0 / 9.6 s each. The four newly locked squads add no time to the main estimates, which already assumed every squad is fought. This replaces the earlier rough guess of +1.0 / +1.5. See [fifteen-minute-check.md](fifteen-minute-check.md) §3. XP is unchanged: **1,129** with Sector 4 and **842** when Miyako is picked.

**Robot arsenal run estimates (v0.7.0, PROPOSED):** current estimates, adding the learning time and Heavy Striker HP from [robot-arsenal-spec.md](robot-arsenal-spec.md) §9 to the v0.6.9 baseline above.

| Route | MVP skilled / first-timer (min) | Target skilled / first-timer (min) |
|---|---:|---:|
| **Main girl picked: Miyako fought** | **34.1 / 54.7** | **34.2 / 54.8** |
| **Miyako picked** (Sector 4 skipped) | **28.6 / 46.3** | **28.7 / 46.3** |

**Home base (PROPOSED estimates):** base visits add about **+1.6 min skilled / +2.8 first-timer** on the main route and **+1.2 / +2.1** when Miyako is picked, giving **35.7 / 57.5** and **29.8 / 48.4**. With a visit from the final-approach printer: **36.0 / 58.0** and **30.1 / 48.9**. See [home-base-spec.md](home-base-spec.md) §5.2. The final-approach link is **DECIDED (coordinator), open to change if REX MODE objects**. Exact picked-route skilled estimate: 28.3 + 20/60 + 4 × 0.3 + 3 × 0.1 = **30.133 min**, so **no extra picked-Miyako squads** are un-held; both [sector4-miyako-stretch-spec.md](sector4-miyako-stretch-spec.md) §6.1 squads stay on hold.


### 11.1 Path to 15 minutes (v0.5.7)

QA estimates only **3–6 minutes** of reachable gameplay in the current build. Official [FAQ](https://joinaigamejam.com/#/faq): **"Provide at least 15 minutes of gameplay with a clear start and finish."**

Build these in the order below, cheapest reuse first. Minutes come from the pacing table above, except the minimal ending. The running total counts each planned segment once; do not add it to QA's current 3–6 minutes. Status refers to Unity commit `4f55c04`.

| Build order | Piece | Adds (min) | Running total (min) | Status at `4f55c04` |
|---|---|---:|---:|---|
| 1 | Minimal ending after Boss #1 | 0.5 **(proposed)** | 0.5 | **Partial:** `Ending` is an existing text card with the reunion and mask-slip lines, credits and return to `Title`. Connect Boss #1 directly to it for this route, bypassing `Sector3_Placeholder` and `Final_Placeholder`. |
| 2 | Boss #1, Sector 1 Duelist | 5.5 | 6.0 | **Built** as the Lian prototype in `Greybox_Arena`, reachable from the normal flow. |
| 3 | T0 tutorial lane | 3.0 | 9.0 | **Missing.** Reuses the existing controller and Striker. |
| 4 | Home-base printer room | 1.0 | 10.0 | **Missing.** |
| 5 | Sector 1 squads | 2.5 | 12.5 | **Partial:** squad scripts and three prototype squad pads exist in `Greybox_Arena`; the squads still need to be placed along the full Sector 1 route. |
| 6 | Sector 1 traversal | 2.5 | 15.0 | **Mostly missing:** only test platforms and a wall-run wall exist; the 648 m Skybridge route is not built. |
| 7 | Title, Pairing Lounge pick and kidnapping | 3.0 | **18.0** | **Partial:** `Title` and the `Opening` pick and kidnapping cards are built. The 3D lounge and kidnapping Timeline are missing; keep the cards until that art is ready. The 3.0 min includes time already spent on those cards. |

**Clear start and finish:** the run starts at `Title` with the pick and must reach an ending. Even a short placeholder end card after Boss #1 is required for the 15-minute route; a build that stops when the boss dies is not complete. The existing `Ending` card can serve as that placeholder.

The play order remains Title → lounge → kidnapping → T0 → home-base printer → Sector 1 traversal and squads → Boss #1 → ending. The 18.0 min estimate leaves **3 min** of margin. Without the opening and ending, the playable segments alone total **14.5 min**. Whether time spent in menus and cutscenes counts toward the minimum is **unconfirmed (check Discord #submission-support)**. If a measured run is under 15 minutes, add one Striker/Gunner squad to this early Sector 1 milestone build only (+1.5 min), bringing the route to 19.5 min, or 16.0 min without the opening and ending. Time a complete run from start to ending before considering this milestone done.

**Later milestones (internal targets, not jam rules):** reach the **30+ minute** floor next, then the **45–60 minute** target. After this route, build the shortened Sector 2 and Iris fight with the acrobatics pack, then Sector 3 traversal, squads and Conductor boss, then the Heptarch Engine and full ending (§12).

### 11.2 Jam requirement and internal targets

**Jam requirement (quoted, checked Jan 1, 2027):**
- Official [FAQ](https://joinaigamejam.com/#/faq): "Provide at least 15 minutes of gameplay with a clear start and finish."
- Official [rules](https://joinaigamejam.com/#/rules): "The game must offer at least 15 minutes of gameplay."
- Older sources (the pre-kickoff team plan and cached search results) say 30 minutes. They are superseded by the current official site. Recheck before submitting.
- **Trailer (official FAQ):** "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips." Also: "Keep the entire YouTube or Vimeo trailer, including titles and credits, at 60 seconds or less."
- **Trailer story content — decided by REX MODE (v0.6.8):** follow [trailer-beat-sheet.md](trailer-beat-sheet.md) through the Heptarch Engine, include Astra's Titan giant-punch slow-mo parry, and **end on the mask reveal**, with the optional line **"The masquerade ends."** This replaces the earlier trailer plan that avoided the ending. Character names in our trailer plans are placeholders.
- **Trailer capture option (v0.6.8, PROPOSED):** **"Hide ending subtitles"** (§7.4), toggled by hidden debug key **F9** or the pause-menu setting, default **off**. It hides only the chosen girl's subtitle in `TL_Ending` for the trailer segment at **13.0–15.5 s**, between `ending_red_shift_01` (12.0 s) and `ending_ceramic_crack_01` (17.0 s). The HUD, other captions and audio are unchanged.
- **Trailer FAQ coverage:** the official [FAQ](https://joinaigamejam.com/#/faq) does not define exactly what counts as "unedited" gameplay; that is **unconfirmed** (check Discord #submission-support). Whether a trailer may show the ending is also not covered by the FAQ: **unconfirmed** (check Discord #submission-support).
- **Deadline (official site):** "Submit the finished game, trailer and cover image by 11:59 PM CT." (Jan 28); the FAQ says to submit "by January 28 at 11:59 PM Central."

**Our own targets (internal, not jam rules):** a design floor of **30+ minutes** and a target of **45–60 minutes** on a first run.

**MVP margin:** a fast MVP run of ≈ **32 min** is about **17 min above the 15-minute jam minimum**, but only **2 min above our 30-minute design floor**. Both estimates remain subject to playtesting; QA's current estimate is about 20.5 min skilled and 33 min for a first clear.

**Clear beginning and ending:** begins at title → pick; ends on the mask slip → credits → results screen showing the chosen girl → title (with "play again" using the fixed lineup for the same or another girl).

---
## 12. Scope tiers

**Production order (v0.6.5):** [`parallel-work-breakdown.md`](parallel-work-breakdown.md) builds a complete greybox run first, then fills in the default bosses, substitutes and art. Proposed milestones: **M1 Jan 2**, **M2 Jan 8**, substitutes **Jan 11–15**, **M3 Jan 14–17**, **M4 and content freeze Jan 24**. Verify each integrated build with [`integration-checklist.md`](integration-checklist.md).

### MVP (must ship)
- Unity URP project with hero controller: run, single jump, dash/dodge, coyote time, jump buffer, air dash. **Double jump unlocks after boss slot 1; the acrobatics pack (wall run, wall jump, cliff dive and self-catch) unlocks after boss slot 2** (§5.1).
- Starter moveset (§4.7): three-hit katana light combo, one heavy, Reversed Tide quick draw; existing parry (perfect/normal), guard, posture for player and enemies, posture break, and **deathblow-only boss kills** including the forced break at 0 HP.
- 2 robot types (Striker, Gunner) in small squads; **scrap is XP** for levels 1–10 (§10.5).
- T0 tutorial lane and home-base printer room before Sector 1; only starter traversal before boss slot 1 (§6.2.2).
- **Home base (decided structure, REX MODE 3:55 PM; MVP cut PROPOSED, about 3.6 person-days):** scrap wallet, base link and return on post-boss printers and the final-approach printer, greybox expansions with gear trophies, printer and resin caster tiers (§10.6).
- **3 sector slots + shared final boss:** Sector 1 (Lian → Kaede → Mireille), **shortened Sector 2** (Iris → Rhea → Noa; Noa also supports debug overrides), and Sector 3 Conductor with the Titan growth and slow-mo giant punch (Astra → Vela). Apply the fixed selection rule in §7.2.

- **Vela turret fallback (PROPOSED, inactive):** only if REX MODE approves a late fallback, disable only Vela's **turret module** (`VelaGadgetModule.enableTurrets = false`). She keeps her own prism beams, gravity well, wrench strike, misfire openings, Titan phases and rewards, with no HP or damage compensation. Drones have a separate flag, and the hero's Field Prism ability is independent. Use Astra's kit only as an interim placeholder if Vela's core fight is missing. The planned scope remains full.
- Shortened Foundry: **230 m**, 2 Striker/Gunner encounters, required 12 m double-jump gap, wall-run preview, shared Foundry arena, and post-boss acrobatics teaching route (`sector2-greybox-spec.md`). Sector 3 uses the acrobatics gates with no MVP bypass.
- All 8 brides selectable and present as characters for the kidnapping and ending. Miyako appears as the hero's bodyguard and checkpoint healer (§6.5).
- Simplified Heptarch Engine final boss, reusing the giant-punch sequence; four operators.
- Fixed lineup resolver, debug override and automated validation; data-driven kidnapping, final-boss banter and operator portraits.
- One stolen-ability slot; double jump, acrobatics, and the Sector 1 and Sector 2 girls' signature abilities. **Enable Catchline Draw in MVP whenever Noa's kit is ready** (PROPOSED). Sector 3 Conductor abilities are the next priority (§10.2). Printer switches stolen abilities and **refines them for free**.
- **PROPOSED (v0.5.9):** faceless protagonist with the 6-swatch hair-colour picker, left-hip katana, astral left hand and basic constellation-thread scrap-intake VFX (§2.1).
- **PROPOSED (v0.6.0):** one shared gear-tear sequence and stripped-state swap for the three MVP sector bosses, reused by every girl (§2.2, §2.3).
- Shared reunion + mask-slip ending for all 8 girls, credits.
- 30+ min playtime floor (**our own target**); estimated first run **51 min**. Estimated boss and main-cast build cost **21 person-days**, **full scope, no cuts (REX MODE, Jan 1)**, before additional estimates for traversal and abilities.

### Target (jam ship goal)
- Everything in MVP, plus:
- Full Sector 2: **260 m** and a third robot squad; Noa as the Sector 2 second reserve; grind rails and three stolen-ability slots.
- Aerial parry (disabled in MVP).
- 4 robot types (add Lancer, Bulwark) + Captain elite.
- Full Heptarch Engine.
- All eight main girls' stolen abilities and refinements; all 32 personal banter lines and final-engine operator holograms.
- Foreshadowing comm messages; music and SFX pass; gamepad support.
- **Home base Target cut (PROPOSED, about +3.2 person-days):** Synthwave base kit, detailed trophy props, portrait art, animated printer and caster tiers, dedicated upgrade screen (§10.6).
- 45–60 min playtime (**our own target**); estimated first run **54.5 min**; estimated boss and main-cast build cost **25 person-days**.

### Stretch
- ~~Sector 4, the Lantern Ward (Miyako)~~: **cut permanently in v0.7.8** (§8.5). Allow girls to use additional archetypes.
- Lian's mechanical horse as a Sector 1 entrance for Lian only (confirmed: her fight stays on foot).
- R-5 Drone; slide; boss rush / replay mode; hair-color picker polish; difficulty assist options; unique signature move per girl.

---

## 13. Implementation notes (Unity URP, for Claude Code / Grok Build)

- **Layout:** suggested folders under `Assets/`: `Prefabs/Player`, `Prefabs/Characters`, `Prefabs/Enemies`, `Prefabs/Bosses`, `Scenes/Levels`, `UI`, `Data`, `Scripts`, `Timelines`. Nothing exists in the repo yet, so this is a proposal. Keep gameplay reads from data assets separate from runtime state.
- **ScriptableObjects:**
  - `CombatTuning` and `MovementTuning` hold the tuning tables (§4.5, §5).
  - `GirlData` (8 assets): ID, roster order, boss slot, stolen ability, name, fighting style, character prefab, weapon prefab, palette, portraits, four banter lines and one final-operator line.
  - `BossArchetypeData` (3 base assets, plus per-girl assets such as `KaedeArchetype.asset` and `MireilleArchetype.asset`): Animator Controller and a list of `BossMoveData` (telegraph time, parryable flag, damage, posture, hitbox timing, VFX).
  - `SectorData`: arena scene, archetype, arena diameter, health segments and HP, posture per phase, scrap, slot traversal rewards, and per-boss fields `lockOnReleaseDistance` (float, default 25), `deathblowAnchor` (socket name; default boss center, Titan P2–P3 right-gauntlet core), and per-phase camera settings (`titanCameraDistance`, `titanCameraTargetHeight`, `titanCameraAimHeight`, Titan P2–P3 only).
  - `HazardData`: damage, area, phase and cycle timings for the hazards in §8.6.
  - `BossRoster`: the eight girls in fixed order and the active sectors, read by `BossSlotResolver` (§7.2).
  - `UpgradeData`: ability refinement effects; refinements use free charges and have no XP/scrap cost. `ProgressionTable`: level thresholds and unlocks (§10.5).
  - Treat these assets as configuration. Keep current HP, posture and inventory in runtime objects, because editing ScriptableObject values during Editor play mode can persist after play mode ends.
- **Spawning a boss:** instantiate the girl's prefab, attach her weapon to a named hand or focus socket, assign the archetype's Animator Controller, apply palette tints with a MaterialPropertyBlock or material variants, and initialize stats from SectorData. Enable the shared Titan module only in Sector 3.

- **Per-girl boss implementation (PROPOSED, v0.6.6):**
  - **Kaede:** add **`KaedeArchetype.asset`** by copying `DuelistArchetype.asset` without changing Lian's data. Update both `GreyboxArenaBootstrap.LoadBossArchetype()` and the main spawner, and make `DuelistContentFactory` produce the same data. Add a **Teleport** state: 0.30–0.40 s warning → 0.25 s transit → attack startup. Events: **`OnKaedeTeleport(bossId, state, isRear, from, to)`**, **`OnKaedeSheathed(bossId, moveId, hitIndex)`** and **`OnKaedeBanter(girlId, hookId, subtitle)`**.
  - **Mireille:** add **`Assets/_Game/Resources/Boss/MireilleArchetype.asset`** and `MireilleEchoController`. Add states **EchoWait** (after the final original hit, wait for its last echo, then Recovery) and **CounterStance** (player hit → 0.40 s white counter M5c; 1.20 s expiry → 0.80 s Recovery). `echoDelayFrames = 24`, `stanceFrames = 72`, `counterStartupFrames = 24`. Events: **`OnMireilleEcho(bossId, sourceAttackId, echoAttackId, state)`** with Created, Active, Ended, Cancelled; **`OnMireilleStance(bossId, state)`** with Started, Triggered, Expired, Cancelled; and **`OnMireilleBanter(girlId, hookId, subtitle)`** ([`boss-slot1-mireille.md`](boss-slot1-mireille.md) §10).
- **State and animation:** a C# state machine per fighter (Intro, Idle, Approach, Telegraph, Attack, Recovery, Broken, ForcedBroken, Deathblow, PhaseTransition, Shutdown) drives **Animator** states. Use Animator Controller sub-state machines for attack combos, and open/close hitboxes through Animation Events or the move data. Only the final-segment deathblow state may transition a boss to Shutdown. Fodder robots transition to Shutdown at 0 HP or through an optional deathblow. Store the saved run lineup separately from checkpoint combat state.
- **Contact resolution:** the player-side `ParryResolver` emits the single `OnParryResolved` event defined in §4.2. Bosses and enemies subscribe for recoil and posture; audio and VFX subscribe only to that event for defensive contacts.
- **Player attacks (v0.5.3):** `OnPlayerAttackResolved(result: Hit|Blocked|Armored, target, attackId)` fires once per player hit that connects with a boss or enemy. Audio plays the clean hit for `Hit`, `enemy_block` for `Blocked`, and the armor clank for `Armored`.
- **Enemy attack timing (v0.5.3):** `OnEnemyAttackStarted(enemyId, attackId, telegraphColor)` fires on startup frame 0, the same frame the enemy enters its Attack state, for the tell sound and the white or red telegraph. `OnEnemyAttackActive(enemyId, attackId)` fires on the first active frame, for the swing whoosh. Bosses use the same pair with `bossId`.
- **Character and camera:** use Unity's Input System for keyboard and gamepad, CharacterController for the player, NavMeshAgent or direct steering for enemies, and Cinemachine for gameplay, lock-on and cutscene cameras. Use URP materials and Shader Graph for the toon look.
- **Giant punch (Timeline + Cinemachine):** use one reusable set-piece controller. Bind the current girl, her fist target (the right fist for the Sector 3 Titan) and the hero at runtime.
  1. The boss state machine starts the 1.2 s wind-up through the Animator.
  2. An **approach Timeline** on a PlayableDirector drives the Cinemachine track to the punch camera and fires signals for VFX and the start of slow-mo.
  3. At the slow-mo signal, set `Time.timeScale = 0.20` and show the prompt. The controller waits in unscaled time for a parry press or the end of the 0.60 s window (0.90 s with assist), then stops the approach Timeline.
  4. Play a short **success** or **failure** Timeline for the impact, sparks and camera impulse, then blend back to the gameplay Cinemachine camera.
  5. Keep the camera PlayableDirectors on **Unscaled Game Time** so camera shots last the intended real-time duration, and pause them explicitly with the pause menu. Keep character Animators on normal scaled time during the approach so the fist visibly slows down; align the fist with an aim target on the hero. For the short success and failure shots, trigger the matching Animator states after restoring time scale.
- **Time control:** use one `TimeController` for slow-mo, hitstop, transitions and pause, so overlapping effects never leave `Time.timeScale` stuck. It sets `Time.timeScale` and adjusts `Time.fixedDeltaTime` proportionally to the base fixed timestep when time is slowed (leave physics unchanged while paused). Ramps and giant-punch prompt timers use unscaled time.
  - **Scaled gameplay time** (`Time.time`, `Time.deltaTime`): normal and perfect parry windows, parry spam and recovery, movement, dash i-frames, cooldowns, attacks, posture and deathblow windows. If a parry starts before slow-mo or continues through the return ramp, keep accumulating scaled time without restarting or resizing the window.
  - **Unscaled real time:** giant-punch spectacle parry (0.60 s, or 0.90 s with assist), hit-stop, and the 0.15 s ramp back from slow-mo. Hit-stop sets global `Time.timeScale = 0` and freezes scaled gameplay clocks.
  - Use a pause-aware real clock for spectacle timing and hit-stop: `RealClock += paused ? 0 : Time.unscaledDeltaTime`. Pause freezes both clocks. Freeze the spectacle countdown during hit-stop and resume it afterward. Priority: pause → hit-stop → slow-mo → normal. Restore time to 1 and reset the fixed timestep on death, scene unload, interruption and when the encounter ends.
- **Unscaled UI:** the parry prompt, deathblow prompt, subtitles and menus must remain responsive during slow-mo. Set UI Animators to **Unscaled Time**, run UI countdowns and fades with unscaled time, and use the pause state to pause unscaled cinematics explicitly. Muffle music through an Audio Mixer snapshot. The Music bus contains only `Music_Sector` and `Music_Boss`; stingers, including `phase_transition_stinger_01`, go under `SFX/Stingers` (§6.6).
- **Cutscenes:** kidnapping, boss intros, growth transition, deathblows and the ending use Timeline with Cinemachine. The kidnapping and ending are single reusable Timelines whose bindings are assigned from the saved lineup before playing.
- **Story state:** a runtime run-state object saved to JSON holds the `RunLineup` (roster version, picked girl, sector bosses, final operators, forced flag), `claimed_gear`, `totalXp`, `level`, traversal flags, abilities, ability levels and refinement charges. Save scrap only as `totalXp`; there is no separate spendable scrap balance.
- **Greybox first:** capsule hero, primitive bosses, readable telegraph colors (white = parryable, red = unparryable). Build the vertical slice with one girl, then add a second girl of the same archetype to verify the modular framework before producing all eight.

### 13.2 Sector structure and resources (v0.7.2, PROPOSED build notes)

- **Coordinator Unity build order (4:36 PM):** resources first ([unity-brief-resources.md](unity-brief-resources.md)), then the sector structure with Sector 4 deferred ([unity-brief-sector-structure.md](unity-brief-sector-structure.md)), then the signature moves ([unity-brief-signature-moves.md](unity-brief-signature-moves.md)). **v0.7.7:** the Miyako companion cleanup (`unity-brief-miyako-companion.md`) can run alongside; it deletes Sector 4 and adds the two final-approach squads (v0.7.8), so the deferred Sector 4 structure work is dropped.
- **Sector structure:** [unity-brief-sector-structure.md](unity-brief-sector-structure.md). Order: rest checkpoint prefab → Sector 2 with the wall-run trial → Sector 1 → Sector 3 → final-approach rest → ~~Sector 4 (stretch)~~ (cut permanently, v0.7.8) → checkpoint/Retry/save pass. About **5.9 person-days**. World layout list: [world-brief-sector-structure.md](world-brief-sector-structure.md).
- **Resources:** [unity-brief-resources.md](unity-brief-resources.md). Order: stamina bar + soft-lock guard → mana bar + Reversed Tide cost → signature move mana costs → gains and refills → level growth, save and HUD polish. About **2.4 person-days**. New Player/PlayerResources.cs.
- **HUD:** mana bar **#4F7CFF** and stamina bar **#FF9F1C** under posture in the top-left panel, with labels and icons, on a dark panel.
- **Current placements at 58a5f9b:** Sector 1 squads Greybox/Sector1SkybridgeBootstrap.cs:117-119; Sector 2 squads Greybox/Sector2FoundryBootstrap.cs:313-314; Sector 3 squads on the spiral Greybox/Sector3ApproachBootstrap.cs:280-282; Sector 4 squads Greybox/Sector4LanternWardBootstrap.cs:349-351; final approach Greybox/CradleChamberBootstrap.cs:130,146-147. Base links Flow/HomeBaseTravel.cs:31-38.

### 13.1 Unity changes for v0.6.0–v0.6.3 (PROPOSED)

This list is based on the `claude-mode` build as of Jan 1, 2027.

| # | Area | Required change |
|---|---|---|
| 1 | Left-palm VFX | Restyle the scrap-intake VFX in `ScrapIntake.cs` from the salvage gauntlet to constellation threads `#00F0FF` ending at the astral left hand. Keep using `HeroLook.LeftPalm`, the **8 m** radius and the **0.40 s** pull |
| 2 | `OnScrapIntake` | Keep `OnScrapIntake(sourceId, amount, kind)` and the current `ScrapIntakeKind` values `Enemy`, `Cache` and `BossGear`. **`OnScrapIntake` feeds XP:** `Enemy`, `Cache`, `SquadClear` and `ProgressionBonus` add their amount directly to `totalXp` (**1 XP/scrap = 1 XP**) and check for level-ups. **`BossGear` (amount 1) remains an item and gives no XP.** Append `SquadClear` = 3 and `ProgressionBonus` = 4; do not renumber existing values. Grant each reward ID once |
| 3 | Existing gear-tear events | **Exists in code** since `ade8255`; keep them. `CombatEvents` has `OnBossGearTearStarted(bossId, gearId)` at 0.00 s, `OnBossGearTear(bossId, gearId)` and `OnBossStrippedState(bossId, stripped)` at 0.90 s, `OnBossGearAcquired(bossId, gearId)` at 1.30 s and `OnBossGearTearEnded(bossId, skipped)` at 2.50 s. The 0.50 s point is the hand-close grip cue (§2.2) |
| 4 | Gear-tear hook | Add one shared defeat Timeline that starts after the final deathblow lock ends at **0.90 s**, or after the Sector 3 shrink at **2.10 s**. Do not change deathblow impact or lock, and do not run it for non-final deathblows or the Heptarch. Replace the existing 2.5 s defeat Timeline, gate boss rewards through §2.2 so they fire once, and add skipping and save recovery |
| 5 | Stripped-state swap | Give each girl prefab separate outer-gear renderers (weapons, armor plates, signature gear) and a plug-suit underlayer or swappable material set. On `OnBossGearTear`, hide or detach the outer gear and show the plug suit. Reset to normal on retry; restore from saved `gearStripped` on load |
| 6 | Character Artist model change | Replace the hero's gauntlet mesh with a translucent astral left-hand mesh and a wrist tech cuff, using a URP transparent emissive astral material. In greybox, replace the `SalvageGauntlet` cube in `HeroLook.cs` with an astral-hand placeholder and keep `LeftPalm`. Make each boss's signature gear a separate detachable piece with a socket |
| 7 | Data and UI | Add to `GirlData`: signature `gearId`, gear socket, removable-gear renderers, plug-suit mesh or materials, and the optional gear-tear reaction line. Save `gearStripped` and `seenGearTear`. Keep the printer's "Salvaged from {girl}" label. Update QA and test references to the salvage gauntlet |
| 8 | **Starter kit — playtest priority** | Reuse existing light, heavy, single jump, dash and parry/guard from 4f55c04. Add fixed forward steps and **Reversed Tide** on **V / D-pad Right**. Set dash i-frames to **0.00–0.20 s**. Keep cooldown 0.45 s from dash start and deathblow approach 0.12 s. Lock all non-starter moves at level 1 (§4.7) |
| 9 | **BossSlotResolver** | Replace the lineup roller with `BossSlotResolver` and an ordered `BossRoster` list: **Lian, Kaede, Mireille, Iris, Rhea, Noa, Astra, Vela**. Resolve by `GirlData.bossSlot`. Remove seed display from results and pause screens. Keep saved `RunLineup` |
| 10 | **GirlData and slots** | Add `bossSlot`, `isOptionalSector4` (Miyako, G9; retired in v0.7.7), `stolenAbility`, hero attachment socket and `unlockedAbilityPrefab`. Set Iris to slot 2, Rhea and Noa to slot 2, Astra and Vela to slot 3. Resolve Titan growth from the **sector slot**, not from Iris's fighting style. Do not renumber the existing `FightingStyle` enum; Iris may retain Conductor as her animation base while `bossSlot = 2` |
| 11 | **Ability system** | Add an ability inventory and controller with cooldowns, passive traversal slots, one MVP active slot and three Target active slots. Bind **F / RT, R / LT, C / D-pad Down**. Add `OnAbilityAcquired(abilityId, girlId, slot)` and `OnAbilityUsed(abilityId, slot)`. The 1.30 s gear-tear point attaches the stolen gear to the hero and grants abilities instead of unlocking a blueprint. Keep the implemented order in `GearTearSequence.Acquire()`: **abilities first** (slot traversal, then signature ability), **then scrap credit**, **then `OnBossGearAcquired(bossId, gearId)`** and `OnBossRewardsGranted` (§2.2). Add the missing Sector 3 abilities. Make all grants idempotent by boss ID. **Signature moves (4:25 PM):** route each equipped ability to its own move instead of `TryStartQuickDraw()` (`Player/KatanaCombatController.cs:544`), move signatures off V / D-pad Right onto the ability slots, give each ability its own cooldown, and charge mana per [resources-spec.md](resources-spec.md) §1.2 |
| 12 | **Ability slot UI** | Show equipped signature abilities, cooldown sweeps and key/gamepad prompts. Show passive traversal unlocks in a small notification and in the pause menu. Empty MVP slots are hidden |
| 13 | **Traversal** | Add saved `DoubleJumpUnlocked` and `AcrobaticsUnlocked`, false by default. Existing wall run and wall jump in `ThirdPersonPlayerController.cs` must check `AcrobaticsUnlocked`. Add double jump, cliff dive, self-catch and marked hard-landing damage. IDs: `DoubleJump`, `WallRun`, `WallJump`, `CliffDiveSelfCatch`. Update greybox routes |
| 14 | **XP and levels** | Add saved total XP and level, an **XP bar** and level number on the HUD, and `OnLevelUp(previousLevel, newLevel)`. Create a `ProgressionTable` ScriptableObject containing cumulative thresholds and unlocks for levels 1–10, plus robot, squad-clear and boss rewards. Check unlocks before every level-gated attack. Set cumulative XP/scrap thresholds to **0, 60, 135, 210, 290, 440, 550, 720, 780, 840**. Retain the serialized `scrap` fields and label their values **XP/scrap**; `Sector3.asset.scrap = 120` credits 120 XP. Remove the former MVP transition award; retain support for the optional short-route bonus in §10.5 **At `4774a77`:** `RunState.LevelXp` matches these thresholds; level 3–6 moves and the level-up toast were added in `4fd6905`. |
| 15 | **Printer and saves** | Change printer UI to **Stolen Gear**: graft preview, equip/switch and **free ability refinement**. Remove scrap prices and purchases, and use free refinement charges. Unlock the home-base exit after inspecting the printer. Migrate any existing saved spendable scrap into `totalXp` only if that amount was not already counted; otherwise keep `totalXp` and remove the separate balance. Save level, XP, reward IDs, abilities, ability levels, equipped slots, traversal flags and refinement charges |
| 16 | **Heptarch balance** | Apply §10.2 ability damage reduction and per-segment cap during the Heptarch Engine fight |
| 17 | **Game feel controller** | Add one `GameFeelController` driven by a ScriptableObject for §4.8. Reuse the existing `TimeController` (§13) for hit-stop and level-up slow-motion, preserving giant-punch slow-motion and pause priority. Use unscaled time and restore normal time on scene changes |
| 18 | **Combat feedback VFX and audio** | Use `MaterialPropertyBlock` or a pooled overlay for the 60 ms hit flash; pool spark particles and damage-number UI. Apply camera shake as an offset on a camera child, with an accessibility toggle. Add knockback to light robots only. Play layered one-shots through pooled `AudioSource` components and an Audio Mixer for music ducking **Mixer (v0.6.8):** route all stingers, including `phase_transition_stinger_01`, to **`SFX/Stingers`**, not `Music/Music_Stings`. The Music bus contains only **`Music_Sector`** and **`Music_Boss`** (§6.6). |
| 19 | **Progression feedback UI** | Subscribe to `OnScrapIntake`, `OnLevelUp`, `OnBossGearTearEnded` and `OnAbilityAcquired` for scrap pops, rising-pitch audio, level-up bursts and the new-ability card. Visual scrap fragments must not grant additional XP. Add `OnNearMissDodge` once per dash when an incoming attack is avoided by dodge i-frames, and a cosmetic combo counter |

| 20 | **Death screen and instant retry** | Save a death snapshot containing boss ID, phase, remaining health of each segment and best attempt. Build the §4.8 death screen with Retry focused. Add one-button in-place reset to **CP2** for bosses and the last checkpoint otherwise; target **≤1.5 s**, maximum **2.0 s** to control. Skip seen intros |
| 21 | **Traversal previews and synergies** | Place gold cache markers, Sector 1 preview ledges and walls, and the gated optional caches in §4.8. Add the optional synergies through existing attack and ability controllers. Add animated button feedback and camera look-ahead |
| 22 | **Sector 2 scene and flow** | Create `Assets/_Game/Scenes/Sector2_Foundry.unity` from `sector2-greybox-spec.md`, with the corridor, arena and post-boss teaching route. Add it to Build Settings. Connect **Sector1_Skybridge → Sector2_Foundry → Sector3_Approach** in both MVP and Target; retire the direct Sector 1 → Sector 3 MVP path and `Sector3_Placeholder` from the full MVP flow. Save at Sector 1 post-boss K1 and activate Sector 2 CP0 on arrival. The early §4.7 Sector 1-only playtest can still end after Boss #1 |
| 23 | **Sector 2 variants and data** | Create `Assets/_Game/Resources/Boss/Sector2.asset` and a Sector 2 `SectorData` entry: **2 segments**, **360 HP per segment Target / 280 MVP (**decided by REX MODE, Jan 1**)**, posture **120**, `scrap` **100** XP/scrap, `lockOnReleaseDistance = 30`, `arenaDiameter = 28`, slot reward `AcrobaticsPack`. If one asset is shared, add an MVP health override rather than overwriting Target health. MVP removes the **30 m** Target-only section and S3; store encounter compositions and clear bonuses in squad data **Open at `4774a77`:** `Sector2.asset` still stores only 280 HP per segment. |
| 24 | **Sector 2 bosses and acrobatics** | Set `BossSlotResolver` active slots to **1, 2, 3** in both builds. Build Iris as the default Sector 2 boss from `Girls/Iris.asset`, Rhea as substitute from `Girls/Rhea.asset`, and Noa from [`boss-slot2-noa.md`](boss-slot2-noa.md) as a separate gun-kata fight for Target or debug override, with Catchline Draw enabled whenever her kit is ready. **Fixed in code since `eb4072c`, pending a playtest:** `Sector2FoundryBootstrap.ResolveGirl()` now reads the saved lineup, so picking Rhea gives Iris. Build Rhea's unique kit using the **Build readiness** order in [`boss-sector2-rhea.md`](boss-sector2-rhea.md). Create Iris's twin hovering rings and VFX, aerial and wall-launch clips, signature outer gear and gear-tear attachments, and hero Wall run, Wall jump, Cliff dive and self-catch clips. Enable acrobatics in MVP after the slot 2 steal |
| 25 | **Foundry arena and greybox assets** | Reuse Sector 1 greybox prefabs, Striker and Gunner prefabs, K1 printer prefab and `ambience_foundry_loop.wav`. Add Foundry corridor materials, four **8 × 6 m** wall panels, two **4 × 4 m**, **1 m** platforms with ramps, two steam vents, fall volumes and checkpoints CP0–CP4 plus traversal checkpoints. Bake NavMesh across arena platforms and ramps. Existing concept art is in `concept-art/world/2027-01-01/sector2/` |
| 26 | **Remove old MVP routes and update intro** | Remove the MVP acrobatics bypass geometry or switching for Sector 3 S3-A and S3-C; both builds use the gated route. Disable the former extra MVP squads now that Sector 2 ships (**decided by REX MODE, Jan 1**). Use the same **26 s** kidnapping Timeline and **3 bosses + 4 operators** in both builds; light Heptarch plinths 1–4 and leave plinth 5 dark in both |
| 27 | **Required MVP acrobatics grant and gates (v0.6.3)** | Enable the slot 2 acrobatics pack through the Sector 2 boss gear-tear in MVP and Target. Fire `OnAbilityAcquired` for `WallRun`, `WallJump` and `CliffDiveSelfCatch`, gate the Sector 2 exit and Sector 3 routes on them, and remove any MVP bypass. Files and acceptance checks are below |
| 28 | **Vela gravity and events (v0.6.6)** | Add the external horizontal pull input to the player controller (§5) and clear it on every exit. Add **`OnVelaGadgetDeployed(bossId, gadgetId, type, position)`**, **`OnVelaGadgetRemoved(bossId, gadgetId, reason)`**, **`OnVelaGravityChanged(bossId, state, center, radius)`**, **`OnVelaMisfireWarning(bossId, deviceId)`**, **`OnVelaMisfireStarted` / `OnVelaMisfireEnded(bossId, deviceId, interrupted)`** and **`OnVelaBanter(girlId, hookId, subtitle)`**. Reuse shared Titan events ([`boss-slot3-vela.md`](boss-slot3-vela.md) §10) |
| 29 | **Kaede and Mireille kits (v0.6.6)** | Replace the single shared Duelist lookup with per-girl assets, states and events (§13) Kaede and Iris deathblows and parries are connected since `1f6d8de`. Follow the build-readiness order in [boss-slot1-mireille.md](boss-slot1-mireille.md) for Mireille. |
| 30 | **Cinematics (v0.6.6)** | Replace the 22 s, two-boss kidnapping in `PairingLoungeBootstrap` with the 26 s, three-boss sequence. Start the ending clock with the final deathblow; `EndingBeat` currently starts about **0.9 s** late. Show chosen girl and roster version on results ([`cinematic-spec.md`](cinematic-spec.md) §8) **Queued (v0.6.8, PROPOSED):** add **"Hide ending subtitles"**, toggled by F9 and a pause-menu setting, default off (§7.4). |
| 31 | **Sector 2 and 3 encounters (v0.6.6)** | Implement waves and compositions from [`sector2-encounters-spec.md`](sector2-encounters-spec.md) and [`sector3-encounters-spec.md`](sector3-encounters-spec.md) |

| 32 | **Rhea unique kit (v0.6.7)** | **Partly implemented:** `9a3813f` added `RheaBossController` and `Boss/RheaArchetype` with Rhea's jab, hook and grab, plus Foundry Piston; `21fa2eb` shows every boss on the HUD. Continue with the remaining stub-replacement order in [boss-sector2-rhea.md](boss-sector2-rhea.md) |
| 33 | **Lian low spinning sweep (v0.6.7)** | **Fixed in `d5d180c`.** Both `startupFrames` and `startupFramesPhase2` of `low_sweep` are **48** in `Resources/Boss/DuelistArchetype.asset`, and the `DuelistContentFactory.cs` red hit is 48. Both were 42 at `9490059` |
| 34 | **Heptarch twin-blade parries (v0.6.7)** | **Fixed in `154d610`.** `HeptarchBossController` subscribes to `ParryResolver.OnParryResolved`; each parried Twin blade hit adds **27** posture for a perfect parry and **18** for a normal parry, outside armor and breaks |
| 35 | **Heptarch plinths and operator order (v0.6.7)** | **Fixed in `154d610` and `bf13ad8`.** `154d610` lit P1–P4 and left **P5 dark**; `bf13ad8` sorts operators by the §7.2 roster order and names the speakers |
| 36 | **Restore the final approach (v0.6.7)** | **Fixed in `154d610`; entrance opened in `21fa2eb`.** `Sector3Flow` still loads the Cradle Chamber, but `CradleChamberBootstrap` now starts the player on the final approach inside that scene, with both squads (**54 + 61 = 115 XP/scrap**) and the printer before the final gate. A main-path player reaches the engine with **842 XP/scrap, level 10** |
| 37 | **Mireille spawn (v0.6.8)** | **Open.** In `GreyboxArenaBootstrap.EnsureDuelist()`, spawn a Mireille stub for `G8` with her own gear and Second Step, then follow the stub-replacement order in [boss-slot1-mireille.md](boss-slot1-mireille.md) |
| 38 | **Noa selection and kit (v0.6.8)** | **Open.** Add the debug spawn and availability checks in §7.2, then follow the 11-step stub-replacement order in [boss-slot2-noa.md](boss-slot2-noa.md): finishable, readable fight → debug spawn → data and controller → minimal kit → rewards → core attacks → ammo and interrupts → arena behavior → intro and transition → Target attacks → final presentation. The first step's deathblows, parries and initial HUD warnings are done |
| 39 | **Astra and Vela Titan fixes and Vela kit (v0.6.8)** | **Open.** Fix the shared transitions and other Titan issues listed in [boss-sector3-astra.md](boss-sector3-astra.md), then follow the nine-step stub-replacement order in [boss-slot3-vela.md](boss-slot3-vela.md): keep fallback → fix shared Titan controller → make Conductor data-driven → minimal Vela kit → rest of core kit and misfire → turrets → Target content (§8.3) → banter and audio → final presentation |
| 40 | **Heavy input (v0.6.8)** | Implement §3. Until `3edf250`, `KatanaCombatController.BufferInputs()` queued a Heavy whenever the button was held while idle, so holding Heavy **auto-repeated**. **Removed in `4fd6905`**, which fires Heavy on press below level 4 and on release from level 4. Keep holding from auto-repeating at every level, and verify it in a playtest |
| 41 | **Phase-transition stinger (v0.6.8)** | Route all stingers to `SFX/Stingers`; done in `e7719e4`. The Music bus contains only `Music_Sector` and `Music_Boss`. **Open:** align the 2.667 s `phase_transition_stinger_01` offset with `DuelistBossController`, which at `4774a77` still starts its full 8/3 s transition timer when `PhaseTransition` begins, after the deathblow lock. Both must measure from the start of the non-final deathblow (§6.6) |

#### Miyako companion status — `main` at `3c48325` (v0.7.7)

Checked read-only on `main` at **`3c48325`**; `claude-mode` is at the same commit. Unity was not run. The rows below replace the Sector 4 and Miyako rows in the older status tables, which are kept as history.

| Item | State at `3c48325` | v0.7.7 action |
|---|---|---|
| Pick screen lists every roster girl, including G9 | `Flow/FlowScene.cs:98-106` builds the list from `Girls()`; `Resources/Boss/BossRoster.asset` lists nine girls | Remove G9 from the pick list |
| 3D lounge builds 8 portraits | `Greybox/PairingLoungeBootstrap.cs:246` | Keep 8; optionally place Miyako as a bodyguard |
| Sector 4 route flag | `Flow/RunState.cs:176` sets `Sector4Enabled = Sector4Route.Ready && chosen.id != "G9"`; `Flow/Sector4Route.cs:8` has `Ready = true` | Turn Sector 4 off for every pick |
| Sector 3 exit | `Greybox/Sector3ArenaBootstrap.cs:56-57` routes through `Sector4Route.AfterSector3()` | Always go to the final scene |
| Plinth 5 and five operators | `Greybox/CradleChamberBootstrap.cs:183-192`; `Bosses/HeptarchBossController.cs:880` picked-G9 intro line | Plinth 5 always dark; one intro line |
| Lantern Exchange | `Flow/GearTearSequence.cs:155-162`; `Player/KatanaCombatController.cs:579`, `:662-740` | Retire |
| Curse | `Player/PlayerVitals.cs:40-177`; `UI/CombatHud.cs:89-93`, `:212-218` | Retire |
| Home-base E4 annex | `Greybox/HomeBaseGrowth.cs:18`, `:29` opens it when `MiyakoDefeated` | Open from the first visit as the infirmary |
| Rest checkpoints | `Greybox/RestCheckpoint.cs:21-61`; placed in S1, S2, S3 and the final approach | Add Miyako and her line |
| Route totals test | `Editor/Tests/FodderRosterTests.cs:76-81` expects 1,129 with Miyako fought and 842 without | Expect 842 |

Full list, build order and acceptance tests: `unity-brief-miyako-companion.md`.

#### Previous integration status — `6c0b4da` (v0.6.9)

Checked read-only on `claude-mode` at **`6c0b4da`**, newer than **`c17d05b`**; `6c0b4da` only adds the Heptarch concept image to `03522cc`. Unity was not run for this check. **FIXED** means fixed in code and still subject to playtesting; **OPEN** covers missing or incomplete work. Script paths are relative to `Assets/_Game/Scripts/`. The previous `71f01fe` and `4774a77` tables are kept below. Fix first: the Sector 4 robot spawn height, which blocks every route that enters Sector 4.

| Known issue | Status at `6c0b4da` | Commit | Evidence and remaining work |
|---|---|---|---|
| Mireille assigned as boss spawns Lian | **FIXED** | `a7c3375` | `Greybox/GreyboxArenaBootstrap.cs:293-294` and `:323-331` load Mireille for `G8` and name the boss after her. She still uses `DuelistBossController`, which has no Mireille-specific moves, so her own kit remains separate work |
| Vela runs Astra's fight | **FIXED** | `30a075d` | `Greybox/Sector3ArenaBootstrap.cs:152-158` selects Vela's archetype; `Bosses/ConductorContentFactory.cs:103-127` gives her Prism beam and Gravity well. Her Phases 2 and 3 still use the shared Titan moves (§8.3) |
| Astra's transitions last 7.30 s instead of 6.40 s | **FIXED** | `c28c047` | The clock starts at the deathblow (`Bosses/ConductorBossController.cs:1116`, `:250-252`) and ends at 6.40 s (`:272`, `:1484`; `Resources/Boss/TitanModule.asset`). Growth starts at 0.90 s, core absorb at 1.72 s and growth ends at 3.30 s (`:329-350`) |
| Follow-up warnings for Iris and the Heptarch | **FIXED** | `e5cbc73` | `Bosses/IrisBossController.cs:287-292` (cartwheel, 0.35 s), `:346-356` (returning ring), `:376-381` (second ring, 0.80 s); `Bosses/HeptarchBossController.cs:490` warns 0.35 s or more before each twin-blade follow-up |
| Sector 2 Target HP missing | **FIXED** | `ab10d47`, `ac82335` | `Assets/_Game/Resources/Boss/Sector2.asset:17-19` stores 360 Target and 280 MVP HP per segment; `Data/SectorData.cs:14` selects by `Flow/BuildProfile.cs:12-29`. The default profile is still MVP; enable `TARGET_BUILD` or `Resources/BuildProfile` for Target |
| Noa debug spawn and availability checks | **FIXED** | `43227fb`, `4e9f7db` | `Flow/BossSlotResolver.cs:12-36` checks Rhea and Noa availability; development-only F7 and pause override at `Greybox/Sector2FoundryBootstrap.cs:59-66`, `:334-338` and `Flow/PauseMenu.cs:187-196`, refused when Noa was picked; cleared at `Flow/RunState.cs:167` and `:203`. Noa still uses `IrisBossController` (`Sector2FoundryBootstrap.cs:368`), and `NoaAvailable` defaults to false |
| Sector 3 signature abilities not granted | **FIXED** | `b5ecd6c` | `Flow/GearTearSequence.cs:148-153` grants and announces Pocket Astrolabe or Field Prism; `Player/KatanaCombatController.cs:529-537` starts them |
| Stolen signature moves fall through to the quick draw | **OPEN** | checked `f716ecc` | `Player/KatanaCombatController.cs:521-545`: Foldstep Draw, Second Step, Command Sweep, Catchline Draw and Wheelstep Rhythm reach `TryStartQuickDraw()` at `:544`. They play Reversed Tide, scaled by the ability's refinement level (`FallbackSignatureScale`, `:1229-1244`). All signatures start from V / D-pad Right (`Input/GameInputReader.cs:148`); F, R and C are not bound |
| Field Prism is an instant burst | **OPEN** | checked `f716ecc` | `Player/KatanaCombatController.cs:684-722` applies six hits of 4 / 3 in one frame to the nearest target within 10 m, with no turret, lifetime or visibility check. Foundry Piston, Pocket Astrolabe and Field Prism share `_pistonCooldown` (`:626`, `:655`, `:689`), and Foundry Piston tags its hit `RedUnparryable` (`:741`) |
| Phase-transition timer and stinger offset differ | **FIXED** | `629bd34`, `1b5d6f8` | `Bosses/DuelistBossController.cs:149-151`, `:351` and `:168-171` count the 8/3 s from the deathblow press, excluding pause time; `Audio/PrototypeAudio.cs:495-504` starts the stinger at the same point. Scope is Sector 1, as before |
| Hide ending subtitles | **FIXED** | `db595cb` | `Flow/CaptureSettings.cs:20`, `Flow/PauseMenu.cs:144-146`, `Flow/EndingBeat.cs:84` |
| Sector 4 never entered from Sector 3 (handoff step 1) | **FIXED** | `2832175`, `c8ff672` | `Flow/RunState.cs:137` sets `Sector4Enabled` and the old overwrite is gone (`:151-152`); `Flow/Sector4Route.cs:8-17` routes to `Cradle_Chamber` when the flag is off. Both routes go there directly after the Sector 3 gear-tear (`Flow/Sector3Flow.cs:35-42`), without stopping at the Sector 3 post-boss printer |
| Arena walls and drop shaft blocked; cleared squad locks stayed closed | **FIXED** | `c8ff672`, `34c4984`, `c9058ab` | Arena perimeter skips entrance and exit (`Greybox/Sector4LanternWardBootstrap.cs:83-90`); exit opens after the gear-tear (`:207-212`); cleared squad locks reopen (`:345-353`) |
| Sector 4 drop shaft and Retry from S4-CP3 | **FIXED** | `c8ff672`, `c9058ab` | Teleport toggles the CharacterController (`Greybox/Sector4LanternWardBootstrap.cs:215-224`); bottom trigger loads the final scene (`:295-300`, `:427-436`); no fall damage (`Player/ThirdPersonPlayerController.cs:88-92`, `:578`); defeat persists (`RunState.cs:426-429`; `Sector4LanternWardBootstrap.cs:323-325`). The drop is **30 m**, from Y −50 to −80, matching `sector4-miyako-stretch-spec.md` (30 m is the coordinator's intentional trim; spec corrected) |
| Pick 1 of 9 and G9 data (handoff step 2) | **FIXED** | `6ed59e6` | `Assets/_Game/Resources/Girls/Miyako.asset:15-28` is G9, Healer, with her banter, `staff_housing` and gear-tear line; `Resources/Boss/BossRoster.asset:16-25` lists nine girls; `Flow/FlowScene.cs:234-268` shows "Pick 1 of 9" and all nine entries; confirming starts the run (`:153-161`). Hover shows name and style only, not her intro, and entries are text buttons, not portraits. Lounge and kidnapping gaps are in the next row |
| Miyako-picked lounge and kidnapping | **OPEN** | `0084702` (last change to the portrait count) | The lounge builds only **8** portraits (`Greybox/PairingLoungeBootstrap.cs:246`), so Miyako, ninth in order, has none. The kidnapping always shows **7** rivals (`:21`, `:284-286`) and says "The other seven surround…" (`:130`; `Flow/FlowScene.cs:287`). A Miyako pick needs all **eight** main girls (`sector4-miyako-stretch-spec.md` §1.2) |
| Picked-Miyako skip and plinth 5 (handoff step 3) | **FIXED** | `b47671f` | `Flow/RunState.cs:137` skips Sector 4 for `G9`; `Flow/LineupRoller.cs:51-65` and `Flow/BossSlotResolver.cs:8-10` give Lian, Iris and Astra and five operators; `Greybox/CradleChamberBootstrap.cs:180-190` lights plinth 5 only for G9; `Bosses/HeptarchBossController.cs:877-883` uses the shared intro line |
| Sector 4 corridor and checkpoints (handoff step 4) | **FIXED** | `f76f65d`, `34c4984` | `ProjectSettings/EditorBuildSettings.asset:35-37` enables the scene; `Flow/FlowBootstrap.cs:102-108` creates the route and flow; `Greybox/Sector4LanternWardBootstrap.cs:49-110` builds from the arrival deck at Y −48 through the corridor to both printers, with checkpoints S4-CP0, C1, C2, CP1, CP2 and CP3 and rank protection (`Flow/RunState.cs:250-255`) |
| Sector 4 squads (handoff step 5) | **OPEN** | Introduced `f001725`; locks `3374d76`, `4816ddd` | **Blocker.** All 18 robots spawn below the level. `Greybox/Sector4LanternWardBootstrap.cs:332-334` passes origin heights −47.1 and −49.1, and `Enemies/SquadTrigger.cs:250-293` passes `origin.y` again; `:351-357` adds it to the origin, giving **Y −94.2** for S4-S1 and **−98.2** for S4-S2 and S4-S3. `Enemies/SquadDirector.cs:177` and `Enemies/SquadRobot.cs:132`, `:615-620` keep them there. The exits stay locked, so the player cannot reach Miyako. Fix: pass `0` as the height offset. The locks themselves cover the full decks and sides. XP is wrong as well (XP row) |
| Miyako boss data and deathblows (handoff step 6) | **FIXED** | `9f71a8d`, `cb4d40b`, `c8ff672` | `Assets/_Game/Resources/Boss/Sector4.asset:17-26`: 3 × 340 HP, posture 120 / 150 / 160, 120 scrap, lock-on 40 m. HP 0 forces a break (`Bosses/MiyakoBossController.cs:517-518`); only deathblows advance segments (`:553-587`) |
| Miyako death Retry | **OPEN** | Introduced `9f71a8d` | `Bosses/MiyakoBossController.cs:97` places her at `_arenaCenter + 0.9 m`, but the arena centre passed by `Greybox/Sector4LanternWardBootstrap.cs:322` is already 0.9 m above the floor. After a death Retry she floats at Y −48.2. Her curse bolts then fly at Y −47.0 while the hit check is around Y −48.1, a 1.1 m difference against a 0.8 m radius (`MiyakoBossController.cs:404`; `Bosses/MiyakoBolt.cs:43-46`), so they can pass over a grounded player. Fix: reset to `_arenaCenter` |
| Miyako parry, curse on hit and heal warnings | **FIXED** | `8f20152` | `Bosses/MiyakoBossController.cs:131-150` and `:525-540` route parries; a perfect parry strips one stack. Curse applies only when the hit lands (`:307-308`, `:467-468`). Heals show "JADE — INTERRUPT" (`:250-254`; `UI/CombatHud.cs:176-177`); any hit interrupts (`MiyakoBossController.cs:509-513`) |
| Miyako full kit (handoff step 7) | **OPEN** | `cb4d40b`, `8f20152` | M1–M9 exist with the specified startup times, 3.00 s transitions measured from the deathblow, and lethal curse damage with no floor (`Bosses/MiyakoBossController.cs:258-385`). Remaining against `sector4-miyako-stretch-spec.md` §4: when the player is cursed she heals below **85%** HP, not below 60% (`:219-224`); interrupted heals start no 12 s cooldown (`:509-512`); normal parries give 16 posture for every strike instead of 16 / 22 / 20 (`:535-538`); a perfect parry on M8 does not reflect it (`Bosses/MiyakoBolt.cs:63-67`), and an M8 wave arriving after she enters recovery at 1.50 s gives no posture or strip (`MiyakoBossController.cs:318`, `:527`; possible from about 9.6 m); she never moves, and has no posture regeneration or three-perfect-parry stagger |
| Curse pips | **FIXED** | `8f20152` | `UI/CombatHud.cs:84`, `:191-200` draws chartreuse pips at RGB (0.714, 1, 0.231), which rounds to #B6FF3B. Placeholder: no count, hooked-barb icon or timer ring, and the empty pips show in every sector |
| Curse-lethal warning and death tip (handoff step 8) | **OPEN** | `d6c4b0e`, `8f20152` | The lead time works: `Bosses/MiyakoBossController.cs:323-324` and `:357-375` hold the heal until the warning has lasted **1.0 s**. The visual is only a flashing chartreuse HP bar (`UI/CombatHud.cs:80-83`): **no hatched overlay** and no "CURSE LETHAL" text. There is no `miyako_curse_lethal_warning_01` or other Miyako audio. `Flow/DeathScreen.cs:73-93` has no curse death tip and shows only the checkpoint for Miyako. Curse stacks are not cleared at the end of the fight; they expire after up to 10 s (`Player/PlayerVitals.cs:119-124`) |
| Ward lantern cleanse | **OPEN** | `34c4984`, `635e317` | Dodging through a lit lantern cleanses one stack (`Greybox/Sector4LanternWardBootstrap.cs:416-424`). Differences: one **static** 8 s cooldown darkens both lanterns (`:386`, `:423`); lanterns stand at radius **10 m** (`:103-104`) instead of 14 m; only an entry into the small collider counts (`:416-420`), not a dodge passing within 2.0 m; starting a dodge while already inside does nothing |
| Miyako gear-tear (handoff step 9) | **FIXED** | `f5df3a4` | `Flow/Sector4Flow.cs:31-43` starts the shared 2.50 s gear-tear and stays in Sector 4. `Flow/GearTearSequence.cs:105-114` detaches the gear, `:259-264` applies the plug-suit colour, and `:155-168` grants Lantern Exchange, then scrap, then gear acquired |
| Miyako reward ability (handoff step 10) | **OPEN** | `4a76935` | Lantern Exchange is usable: 15 HP heal, 12 s cooldown, three ticks of 5 / 4 (`Player/KatanaCombatController.cs:547-617`). `_lanternHealed` is reset only in `ResetForRetry()` (`:1283`), which runs on death retry (`ThirdPersonPlayerController.cs:619`), so the 45 HP cap lasts across boss encounters until the player dies. It also counts overhealing and silently replaces the Sector 3 signature ability (`Flow/GearTearSequence.cs:159`); the spec stores the extra ability for a printer choice |
| XP ending at 1,129, or 842 when Miyako is picked | **FIXED** | `686cd99`; originally `f001725`, fallback from `45da707` | **Miyako picked: 842. Miyako fought: 1,129.** At `71fb5d9`, `Enemies/SquadDirector.cs:187-188` awards `ClearBonusXp` as set, and S4-S1 keeps its 0 (`Greybox/Sector4LanternWardBootstrap.cs:347`); the old fallback of 10, which gave **1,139**, is removed. The same commit made `Xp` keep counting past level 10 (`Flow/RunState.cs:364-370`) and gave S4-O1 its 30 XP pickup (`Sector4LanternWardBootstrap.cs:66-76`). Remaining display and wallet work: clear bonuses still add XP only, so the HUD's `Scrap` counter is **65** below XP on the main route and **54** below when Miyako is picked. The new wallet must credit them (§10.6). |
| Camera step 1 and related fixes | **IN PROGRESS** | reported by coordinator, Jan 1, 2027 | Unity has started camera step 1, the exploration rig (§5.2), plus three fixes: add Miyako to the lock-on search, measure lock-on release from the boss root, and set Iris’s intro to **6 s** instead of 2.67 s. Verify after completion that Miyako can be locked on, Iris releases beyond 30 m, and Iris’s intro lasts 6 s. |
| Printer still offers retired upgrades | **OPEN** | checked at `71fb5d9` | `Flow/PrinterStation.cs:22-31` and `:152-163` still list the retired Tempered Edge, Posture Breaker, Reinforced Plating and Twin Thrusters, and spending a refinement charge raises those (`PrinterStation.cs:247`, `Flow/RunState.cs:305-311`). The GDD says refinements raise stolen abilities (§10.2); the generic purchases were retired in §10.4. Unused legacy prices remain in `PrinterStation.NextCost` (`:304-311`). Switch refinement charges to stolen abilities, and do not wire the new home-base tiers to these legacy upgrades (§10.6). |
| Sector 4 presentation (handoff step 11) | **OPEN** | `ee93c44`, `607e8f9` | Lantern posts and comm lines exist (`Greybox/Sector4LanternWardBootstrap.cs:232-279`). Miyako is still a capsule in play: `Bosses/MiyakoVisual.cs:11` keeps `UseModel` false. Elf owns the final art; placeholders do not need to block play |
| Sector 3 Crown Spire kit wired in | **FIXED** | `acb34ec`, `c9058ab`, `3374d76` | `Greybox/Sector3ApproachBootstrap.cs:111-122` and `Greybox/Sector3ArenaBootstrap.cs:41-57` place the kit; `Resources/Boss/Sector3Kit.asset` resolves 50 entries and contains all 44 pieces referenced by those scripts. Later fixes removed the sealed squad decks, lift jumps and fall-plane soft-lock (`Sector3ApproachBootstrap.cs:97-109`, `:293-300`, `:416-429`). Known non-blocking leftover from QA rr30: the permanent right seal blocks the optional S3-D side dive |
| Sector 3 connector layout | **FIXED** | `acb34ec` | `Greybox/Sector3ApproachBootstrap.cs:115-122` places two `s3_connector_4x12` pieces (4 × 12 m each), the first at the axis and the second halfway out, with `s3_anchor_gate_6x6` at the halfway point. Route 0, (23.96, 0, 1.41) (`:26`), is 24.0 m from the axis, so the total is 24 m and the gate is at 12 m |
| Sector 4 Lantern Ward kit wired in | **FIXED** | `34c4984`, `c9058ab`, `3374d76`, `4816ddd` | `Greybox/Sector4LanternWardBootstrap.cs:29`, `:49-109`, `:142-174` builds the route from `Resources/Boss/Sector4Kit.asset` (39 resolved entries; all 21 referenced pieces present). The Sector 3 link is hidden on a skip (`:51-55`). QA rr31 found the squad locks closed to bypasses at `4816ddd`; the barriers and side walls remain invisible (`:119-121`, `:135-138`) |

**Compared with QA rr27:** that review covered up to `ee93c44`, and all of its Sector 4 route and Miyako parry blockers are fixed. QA rr28–rr31 covered the later kit and squad-lock problems; rr31 rated `4816ddd` READY on a static review. None of rr27–rr31 reported the Sector 4 robot spawn height, the extra 10 XP, Miyako's height after a death Retry, the missing curse UI and death tip, the lantern differences, the seven-rival kidnapping or the Lantern Exchange cap.

#### Previous integration status — `71f01fe` (v0.6.9)

#### Previous integration status — `4774a77` (v0.6.8)

| Known issue | Status at `4774a77` | Commit | Evidence and remaining work |
|---|---|---|---|
| Kaede and Iris missing from deathblow scan and parry events | **Fixed** | `1f6d8de` | `KatanaCombatController` checks all live `IDeathblowTarget` components (registered in `CombatRegistry` since `1f25fec`); Kaede and Iris subscribe to `ParryResolver` |
| Mireille assigned as boss spawns Lian | **Open** | Last change `eb4072c` | `GreyboxArenaBootstrap.EnsureDuelist()` spawns Kaede for `G5` and Lian otherwise. This happens when the lineup assigns **Mireille** as the boss. Picking Mireille in the intro correctly makes Lian the default boss (§7.2) |
| Vela runs Astra's fight | **Open** | Checked `4774a77` | `Sector3ArenaBootstrap` puts every Sector 3 girl on `ConductorBossController` |
| Noa's stub has no telegraphs | **Fixed** for initial attacks | `21fa2eb` | `CombatHud` shows white and red warnings for every boss. Noa still uses `IrisBossController` |
| Follow-up warnings for Iris, Noa and the Heptarch | **Open** | Checked `4774a77` | Iris's cartwheel raises one warning for three hits; her returning ring and second Phase 2 ring have no separate warnings. `HeptarchBossController.TickBlades()` raises attack-start on the same frame as each blade hit (§4.2) |
| Astra's transitions last 7.30 s instead of 6.40 s | **Open** | Checked `4774a77` | `EndDeathblowLock()` starts a full 6.40 s transition after the 0.90 s deathblow; `OnTitanCoreAbsorbed` also fires early |
| Lian's sweep warning too short | **Fixed** | `d5d180c` | 48 frames (0.80 s) in both the asset and factory |
| Final approach missing | **Fixed** | `154d610`; entrance `21fa2eb` | `CradleChamberBootstrap` builds the approach with both squads (54 + 61) and the printer |
| Heptarch twin-blade parries give no posture | **Fixed** | `154d610` | 27 posture for a perfect parry, 18 for a normal parry |
| Heptarch plinths and operator order | **Fixed** | `154d610`, `bf13ad8` | P5 stays dark; operators follow roster order |
| Sector 2 Target HP missing | **Open** | Checked `4774a77` | `Sector2.asset` stores only 280 HP per segment; Target needs 360 |
| Noa debug spawn and availability checks | **Open** | Checked `4774a77` | See §7.2 |
| Sector 3 signature abilities not granted | **Open** | Checked `4774a77` | `GearTearSequence` does not grant Pocket Astrolabe or Field Prism (§10.2) |
| Heavy auto-repeats while held from idle | **Fixed** | `4fd6905` | The previous behavior existed through `3edf250`. Keep the no-repeat rule in §3 |
| Phase-transition stinger routing | **Fixed** | `e7719e4` | Stingers route through `SFX/Stingers` |
| Phase-transition timer and stinger offset differ | **Open**, in progress in Unity | Checked `4774a77` | `DuelistBossController` still starts its 8/3 s transition after the deathblow lock. Both must measure from the start of the non-final deathblow (§6.6) |

#### Previous integration status — `45da707` (v0.6.5)

Sector 2, Iris and the acrobatics grant are now playable, with QA pending. Run the full [`integration-checklist.md`](integration-checklist.md). **Fixed in code since `eb4072c`, pending a playtest:** `Sector2FoundryBootstrap.ResolveGirl()` now reads the saved lineup, so picking Rhea gives Iris. Other remaining items found in the code: `Sector2.asset` stores 280 HP and still needs the Target value of 360 HP. Check the final-approach squads, because `Sector3Flow` loads the Cradle Chamber directly. The original requirements below remain the acceptance criteria.

#### Iris and the acrobatics pack — Unity run #28 (v0.6.3)

Build Iris from `boss-sector2-iris.md`.

Checked read-only at commit **`18f59f5`** (Unity agent's run #28): the starter kit, boss gating and scrap-as-XP exist, but the MVP never grants the acrobatics pack. `GearTearSequence.Acquire()` already calls `RunState.UnlockAcrobatics()` when the sector is `"sector2"`, but nothing starts that sequence for Sector 2. `Sector1Flow.cs` sends the player directly to `GameFlow.Sector3Scene`, `LineupRoller.cs` excludes Sector 2, and `Assets/_Game/Resources/Boss/BossRoster.asset` has no Sector 2 entry in `activeSectors`.

**Required in both MVP and Target:**

1. **Connect Sector 2.** Create `Assets/_Game/Resources/Boss/Sector2.asset` (`id = sector2`) and add it between Sector 1 and Sector 3 in `BossRoster.asset` `activeSectors`. Replace the seeded draw in `Assets/_Game/Scripts/Flow/LineupRoller.cs` with the fixed slots in §7.2; slot 2 is Iris (**G6**, `Assets/_Game/Resources/Girls/Iris.asset`), then Rhea, then Noa, skipping the picked girl. Add `GameFlow.Sector2Scene = "Sector2_Foundry"` in `Assets/_Game/Scripts/Flow/GameFlow.cs` for `Assets/_Game/Scenes/Sector2_Foundry.unity`, and pass it as `nextScene` from `Assets/_Game/Scripts/Flow/Sector1Flow.cs` instead of `GameFlow.Sector3Scene`.
2. **Enable the slot 2 acrobatics pack grant through the Sector 2 boss gear-tear.** On the final deathblow of the Sector 2 boss, Iris or her substitute, call `GearTearSequence.Begin("sector2", ...)` in `Assets/_Game/Scripts/Flow/GearTearSequence.cs` with **100 XP/scrap**. At **1.30 s**, `Acquire()` must call `RunState.UnlockAcrobatics()` and set `RunState.AcrobaticsUnlocked` in `Assets/_Game/Scripts/Flow/RunState.cs`. Use `OnAbilityAcquired(abilityId, girlId, slot)` in `Assets/_Game/Scripts/Combat/CombatEvents.cs`; it exists at `4774a77`. Before crediting scrap and firing `OnBossGearAcquired`, fire, in order:
   - `OnAbilityAcquired(WallRun, girlId, 2)` — wall run
   - `OnAbilityAcquired(WallJump, girlId, 2)` — wall jump
   - `OnAbilityAcquired(CliffDiveSelfCatch, girlId, 2)` — cliff dive and self-catch
   - then the defeated boss's signature ability: **`WheelstepRhythm`** for Iris, **`FoundryPiston`** for Rhea or **`CatchlineDraw`** for Noa.

   Skipping and `RecoverAndAdvance()` must grant the same abilities exactly once. Keep all three traversal abilities through death and scene loads, include them in any saved run, and clear them when a new run starts. Keep the existing `AcrobaticsUnlocked` checks for wall run and wall jump in `Assets/_Game/Scripts/Player/ThirdPersonPlayerController.cs`, implement cliff dive and self-catch there under the same flag, and grant `WheelstepRhythm` to the ability inventory when Iris is defeated.
3. **Gate the Sector 2 exit.** In `Sector2_Foundry`, keep the post-boss route and **CP4** exit portal closed until `AcrobaticsUnlocked` is true. Build **G2** (wall run and wall jump) and **G3** (cliff dive and self-catch) from `sector2-greybox-spec.md` §6. CP4 may load `Sector3_Approach` only if the player has acquired all three abilities.
4. **Gate the Sector 3 routes.** In `Assets/_Game/Scripts/Greybox/Sector3ApproachBootstrap.cs` and `GameFlow.cs`, require all three acrobatics abilities before a normal run can enter **S3-A** cliff dive and **S3-C** wall run and wall jump. S3-B continues to require double jump. Build these routes as specified in `sector3-greybox-spec.md`. If a check fails, keep the player before the gate; never auto-grant the pack to let the route continue.
5. **Remove any MVP bypass.** Remove the Sector 1 → Sector 3 shortcut, including a previously saved `PendingGearTearScene` that would skip Sector 2, and remove every MVP route or switch that avoids the Sector 2 exit, S3-A or S3-C. Rework the existing lifts **L1** and **L3** in `Sector3ApproachBootstrap.BuildRoute()` where they allow skipping those required traversal gates. Remove `RunState.GrantMvpSector3Bonus()` and its call in `Sector3ApproachBootstrap.Awake()`: the **191 XP** compensation for skipping Sector 2 is replaced by scrap earned in Sector 2. The existing **`R1_Bypass`** and **`R2_Bypass`** decks only go around the energy rings and may remain, provided they cannot skip S3-A or S3-C.

**Acceptance check:** in a fresh MVP run, confirm all three abilities are locked before the Sector 2 gear-tear and unlocked once afterwards; repeat for Iris picked → Rhea and for a skipped or recovered gear-tear. Before the grant, the Sector 2 exit and Sector 3 gated routes must be unavailable. After it, the player must be able to complete G2, G3, S3-A, S3-B and S3-C.

---
## 14. Art direction notes (for Elf and art bots)

- **Animation clip list (v0.6.9):** [animation-clip-list.md](animation-clip-list.md) lists **278 clips** for the hero and bosses: **214 new** clips to author, **58** that can be adapted (37 derived from other clips and 21 from the existing hero mockup), and **6** already in Unity. By tier: **P0 69, P1 38, P2 74, P3 33, P4 64**. The six Unity clips are the hero idle (P4) and five **P1** parkour clips from **`71f01fe`**: `Hero_WallRun`, `Hero_WallJump`, `Hero_CliffDive`, `Hero_CliffDive_Loop` and `Hero_SelfCatch`. The parkour clips are not yet wired to an Animator Controller and overlap five of the earlier P1 traversal entries; folding them into those entries would leave 273 clips. The later P0 batch in `16113e7` is noted in the list but not reflected in these status counts. Miyako owns **7** clips (4 new, 3 adapted), plus the hero ability `hero_ability_lantern_exchange`; all are P4. **v0.7.7:** her boss clips (`miyako_curse_bolt`, `miyako_staff_strike`, `miyako_lantern_burst`, `miyako_intro`), her chosen-girl clips (`miyako_sweet`, `miyako_reunion`) and `hero_ability_lantern_exchange` are retired. `miyako_heal` is **repurposed** as her rest-stop healing gesture, and one new optional idle, `miyako_rest_idle`, is proposed ([animation-clip-list.md](animation-clip-list.md)). Deliver in priority order from P0 to P4; the fifteen starting P0 clips support the first friends playtest. The eight level 3–6 hero clips are also listed in §10.5.

- Style: stylized 3D anime, clean silhouettes, not chibi, not photoreal. Unity URP toon materials.

- **World style — Synthwave (chosen by REX MODE, Jan 1, 2027, 3:50 PM ET):** a cyan-dominant grid that dims near combat, a sunset skybox, chrome and low bloom. This applies within the stylized anime direction; Elf still owns final art.
  - **Combat dimming and backgrounds:** dim the grid when combat starts, and bias the camera so combat floors and enemies sit against dimmer backgrounds. Do not frame bright grid lines or the sunset directly behind a telegraphing enemy.
  - **Telegraphs:** unchanged, white `#FFFFFF` for parry and red `#E0402F` for dodge. Keep bloom low so white telegraphs stay crisp.
  - **Chrome:** chrome reflections must not create white-looking highlights that could be mistaken for telegraphs.
  - **Astral hand:** keep the astral hand cyan `#00F0FF` distinct from the cyan grid, for example with a thin dark edge (**PROPOSED**).
  - **Magenta:** the chosen girl's magenta `#E83BD0` stays off combat floors, including grid lines, decals and reflections.
  - Details: [camera-spec.md](design/camera-spec.md) §4. Reference: `concept-art/world/2027-01-01/style-directions/PICK.md`.

- Palette: cool cyan/steel city, magenta **`#E83BD0`** (**PROPOSED**) / crimson accents for the chosen girl (magenta is reserved for her), white-gold parry sparks, red for danger telegraphs and the ending.
- **Reserved accent colors:** the chosen girl uses magenta **`#E83BD0`** (**PROPOSED**) for a thin rim light, a line under her subtitle name and a ring on her portrait, without tinting her whole outfit. Interaction purple `#8E5BD8` marks checkpoints, printers, boss gates and other interactables. Vela uses indigo `#2F55D4` and lime, **38°** of hue away from interaction purple; magenta remains reserved for the chosen girl. The Titan Core's accent tint and the Sector 3 boss accents follow whichever Conductor holds Sector 3 (§8.3).
- **Home base (REX MODE picked Synthwave, 3:50 PM):** cyan-dominant grid, sunset skybox, chrome, low bloom. The base is not a combat floor, but it uses no magenta except the chosen girl's portrait ring `#E83BD0`. Trophies show stolen gear only, never a girl. Placeholder art; Elf owns the final look (§10.6).
- The Gunner's cyan-blue visor `#25AEF5` (**201°**) and Vela's indigo `#2F55D4` (**226°**) are **26°** of hue apart. Vela's indigo is also darker and deeper. This is acceptable because the Gunner and Vela never share the spotlight.
- **Miyako palette (v0.7.7, PROPOSED for Elf):** Elf asks to replace Miyako's pink with pale jade and matte ivory (`docs/boss-art-answers.md:39-40`). Proposed values:
  - **Pale jade `#BFE3CF`** (hue 147°, saturation 0.16) for the cape lining, skirt hem, bows, trim and staff gem. It is a muted cloth colour, not emissive.
  - **Matte ivory `#D8D6CC`** for the dress, cape outside and boots, the same matte ivory already used for Kaede.
  - **Heal VFX stay soft jade `#7FE0B0`** (saturation 0.43) and keep their glow. Her cloth is paler and less saturated, so a glowing heal still reads as the effect and her outfit as clothing. Sharing the jade family is a deliberate fit for a healer.
  - Checked against the reserved colours: telegraph white `#FFFFFF` (ΔE 21), telegraph red `#E0402F`, astral `#00F0FF` (ΔE 37), chosen magenta `#E83BD0`, printer purple `#8E5BD8`, mana `#4F7CFF`, stamina `#FF9F1C`. None is close enough to confuse, and nothing on her glows except the heal effect.
  - **Curse chartreuse `#B6FF3B` is retired** with the curse. The staff model's chartreuse wisps (about `#ABED5F` in `miyako_staff_basecolor.png`) should go too, or become a faint jade.
  - The placeholder body texture still has dusty pink areas (about `#CDB7B3` and `#927774`); recolour them with the turnaround.
- **Outfits (v0.6.0):** outfits are personality-based and Twitch-streamable. Midriff, shoulders, shorts and tasteful cleavage are fine; no nudity, no sheer or see-through clothing, and all characters are clearly adult. No school settings or uniforms. This replaces the earlier rule requiring fully clothed combat outfits. Each girl's gear-stripped state is her original full-coverage plug suit (§2.3).
- Original designs only: no real people, no recognizable characters, no lookalikes. Neither Brawler should resemble any existing character.
- **Astral hand color (v0.6.0, PROPOSED):** `#00F0FF`, with pale cyan constellation lines. See §2.1 for the overlap with nearby cyan colors.
- All eight girls share one adult humanoid rig and use matching weapon sockets. Distinguish them by hair silhouette, outfit silhouette and weapon, not only by color. Weapons within one fighting style may share base animations and default hitboxes, but each girl's locked kit sets her actual hitboxes; **Kaede's draw cuts are narrower** (90–120°, up to 3.0 m). Keep **Kaede's clothing matte ivory `#D8D6CC`** with indigo **`#343A78`** (PROPOSED), with no emission, so it does not resemble a white telegraph.
- Boss readability at gameplay camera distance: long blades (Duelist), heavy fist weapons (Brawler), floating focus (Conductor) → giant.
- Astra and Vela must look good and animate cleanly when scaled to giant size. Their models need enough texture and mesh detail for close-up giant shots.
- The shared Titan module needs a right gauntlet/bracer holding the Titan Core for both Sector 3 Conductors, Astra and Vela, plus kneel-and-slam, hold, stand-up, core-crack and shrink animations (§8.3).
- Each girl needs a sweet and a possessive facial expression for the ending.
- **Story and rewards art (v0.6.1):** the kidnapping scene includes all other girls surrounding the chosen girl. Each stolen gear piece needs a modified attachment for the hero. Iris's Sector 2 presentation uses sky-blue thruster traces and does not need giant-scale assets. Vela's normal appearance also remains an operator hologram when she is not fought.
- Nothing reused from `zurgace/placeholder-mmo`.

---

## 15. Open questions

### v0.6.1 open conflicts

| # | Current v0.6.0 doc | New note | Recommendation |
|---|---|---|---|
| 1 | Character creation offered hair colour only | Earlier v0.6.1 note considered expanding creation; REX MODE then chose colour only | **Closed — decided: colour only.** Keep the existing six swatches, then the pick |
| 2 | Seeded random lineup; fixed versus random was open | Fixed boss slots, with the next girl replacing the picked girl | **Closed — decided: fixed slots.** Use the per-slot chains in §7.2 so each girl stays in a suitable arena |
| 3 | Three sector bosses plus final, or two plus final in MVP | Option A fights every remaining girl; Option B keeps three sector slots | **Closed — decided (v0.6.2): Option B for MVP and Target**, with three sector bosses plus the Heptarch Engine in both builds. Option A remains an alternative with 7 girl bosses + Heptarch Engine |
| 4 | Boss gear unlocks sector-owned printer blueprints | Defeating a girl steals her gear and gives her ability immediately | Refit stolen gear at acquisition. Retire Twin Thrusters, Core Plate and Titan Knuckle Servo as separate unlocks. Twin Thrusters already exists in Unity; removing it also protects double-jump gates |
| 5 | Double jump was an optional Target move; wall run started in T0 | Start with a single jump; slot 1 grants double jump; slot 2 grants acrobatics | Use stepping platforms in T0 and Sector 1. Gate later routes as in §5.1 |
| 6 | Rhea was the default Sector 2 boss, paired with Noa; Iris was a Sector 3 Conductor with a Titan phase | Iris is the second boss; Astra keeps Titan | Default **Lian → Iris → Astra**. Slot 2 chain **Iris → Rhea → Noa**; slot 3 **Astra → Vela**. Add perimeter walls and low platforms to the Foundry |
| 7 | MVP skipped Sector 2 | Slot 2 grants acrobatics required in later routes | **Closed — decided (v0.6.2):** MVP includes a shortened Sector 2 with Iris and the acrobatics pack. Drop the MVP Sector 3 acrobatics bypass |
| 8 | Every girl could be randomly selected as a boss | Fixed chains usually show only the default and the first replacement | Mireille and Noa do not appear as bosses in normal Option B runs. They remain kidnappers, operators and Option A bosses. REX MODE may reorder chains or add more slots if he wants every girl to appear |
| 9 | Dodge i-frames were 0.05–0.22 s | Define a clear starter dodge window | Use **0.00–0.20 s**; keep 5 m, 0.18 s and 0.45 s cooldown |
| 10 | Stretch Focus move Iaido Draw; Kaede also uses a draw-slash | Add one starter quick draw | Replace the stretch Focus move with **Reversed Tide**. Keep Kaede's teleport ability distinct (§4.7) |
| 11 | Internal floor 30+ min, target 45–60 min | **Corrected:** 20–33 min was QA's current run estimate (about 20.5 min skilled, about 33 min first clear), not a REX MODE target | **Closed as a design conflict.** Keep the 30+ min floor and 45–60 min target and the encounter-based level curve. New design estimates: **51 min MVP**, **54.5 min Target**. Continue measuring playtests because QA's current estimate is shorter |
| 12 | Scrap was previously spent at the printer | Level-up progression | **Closed — decided (v0.6.2): Option 1.** Scrap is XP; printer refinements are free. Option 2, separate XP and scrap, was rejected. `OnScrapIntake` feeds XP except for `BossGear`. **Updated (REX MODE, 3:55 PM):** scrap also fills a spendable wallet for the new home-base printer and resin caster tiers only; refinements stay free (§10.6) |
| 13 | Existing controller docs and some level descriptions allow aerial attacks, dash strike and wall run from the start | Starter kit must be minimal | Lock those moves behind levels or boss steals. Keep air dash as the airborne form of the starter dodge because existing early 8 m gaps require it. If REX MODE wants no air dash at the start, convert those early gaps to stepping platforms |
| 14 | Earlier notes in this revision could have been read as changing the final boss | **Correction:** Heptarch Engine remains the final boss | **Closed.** The Heptarch Engine remains the final boss. **v0.6.9:** Miyako is added and pickable as the stretch Sector 4 boss (§6.5). **v0.7.7:** superseded; she is the bodyguard and healer |
| 15 | Existing falls into voids already respawn the hero; ordinary landings had no separate fall damage | Slot 2 adds cliff dive and self-catch | Add fall damage only to new marked hard-landing floors after slot 2. Keep earlier drops and scripted shafts safe |
| 16 | Boss retries use the existing retry intro after returning to CP2 | Death screen and instant retry from `mapping.md` | Return control at CP2 within 1.5 s, maximum 2.0 s; automatically skip an already viewed retry intro when re-entering the arena |
| 17 | Iris has only a fight summary in GDD §6.4 and §8.2 and a short subsection in `boss-sector2-rhea.md` §1.2 | Iris is now the default slot 2 boss in MVP | **Closed (v0.6.3):** written as [`boss-sector2-iris.md`](boss-sector2-iris.md), the default slot 2 spec. `boss-sector2-rhea.md` is now **Rhea only**; Noa has [`boss-slot2-noa.md`](boss-slot2-noa.md) (v0.6.6) |
| 18 | Earlier MVP scope excluded the second sector and was estimated at 18 person-days | MVP now needs Iris, Rhea, acrobatics and Sector 2 | **Closed — decided by REX MODE, Jan 1 (v0.6.4):** full scope, no cuts; keep **21 person-days** and parallelize across bots and cloud agents. MVP slot 2 health is **2 × 280 HP** (**2 × 360 HP** in Target). The extra MVP squads are removed now that Sector 2 ships |

### For REX MODE (REX MODE)

**v0.7.2 open questions — closed by the coordinator at 4:36 PM, each DECIDED (coordinator), open to change if REX MODE objects:**
1. Sector 2 wall run: the jump-quest trial, from a salvaged gear shard (§5.1).
2. Final approach: hallway → rest → Cradle, with the existing final-approach printer as the rest stop.
3. Sector 1: the skybridge gaps move after the city.
4. Lengths: keep the current lengths.
5. Ground dodge stays free.
6. Reversed Tide: cooldown 2.0 s, mana 15; level-7 reduction removed.
7. Printers refill HP too, along with mana and stamina.

**v0.7.6 Boar and Hawk questions — closed:**
1. **Closed:** both R-11 Boar and R-12 Hawk are in MVP and Target. **DECIDED (REX MODE, 5:20 PM, via designer chat).**
2. **Closed:** both are introduced in the two waves of `S3-S3`, in both builds. **DECIDED (REX MODE, 5:20 PM, via designer chat).**

**v0.7.4 fodder questions — closed in v0.7.5:**
1. **Closed:** every fodder robot dies at 0 HP; fodder deathblows are optional bonuses. Only bosses are deathblow-only (§4.3). **DECIDED (REX MODE, 4:48 PM ET, and the coordinator).**
2. **Closed:** the Spider stays hallway-only; the jump-quest Spider remains documented but disabled. **DECIDED (coordinator), open to change if REX MODE objects.**
3. **Closed:** all four new robots are in MVP. **DECIDED (coordinator), open to change if REX MODE objects.**
4. **Closed:** the added run time is fine (§11). **DECIDED (coordinator), open to change if REX MODE objects.**
5. **Closed as a routing question:** the dimmer accent colours go to Elf as proposals (§9.1); Elf owns the final art. **DECIDED (coordinator), open to change if REX MODE objects.**

**v0.7.3 questions — closed by the coordinator in v0.7.4, each **DECIDED (coordinator), open to change if REX MODE objects**:**
1. **Closed:** level 7 replacement is a 5 mana refund when a Reversed Tide hits at least one enemy (§10.5).
2. **Closed:** printer P1 gives +10 max mana; P3 resets posture per visit and gives +5% posture damage from signature moves (§10.6).
3. **Closed:** HUD colours are mana **#4F7CFF** and stamina **#FF9F1C** (§4.9).

0. **v0.5.8 open decisions:** fixed vs random boss assignment: **closed, fixed slots with replacement (v0.6.1)**; the full personality mapping; whether Miyako (G9) is added, and whether she is selectable: **superseded in v0.7.7 — DECIDED (REX MODE, relayed by coordinator 8:35 PM):** she is the hero's bodyguard and healer, not a boss and not pickable (§6.5); Boss #1 tempo: closed in v0.5.9 (Sector 1 stays at 180 BPM). Music production ownership is still open between REX MODE and Elf.
1. **Boss count:** **closed (v0.6.2):** 3 sector bosses + final in both MVP and Target, with a shortened Sector 2 in MVP.
2. **Focus meter:** optional remaining target feature; the starter Reversed Tide quick draw uses a cooldown (§4.7).
3. **Double jump vs air dash:** **closed for v0.6.1:** air dash is part of the starter dodge; double jump unlocks after slot 1.
4. **Pick-1-of-3 level-ups:** this draft uses automatic fixed level-ups (§10.5). Confirm.
5. **Title and final girl names.**
6. **Dialogue:** subtitles only, or original voices?
7. **Home base:** **closed — DECIDED (coordinator), open to change if REX MODE objects.** Tier costs and perks accepted; the final-approach printer links to the base; the resin caster is a separate machine used only in the base; no refunds; no extra picked-Miyako squads ([home-base-spec.md](home-base-spec.md) §5.2, §7).

**Miyako companion questions — all six closed — DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator):**
1. **Sector 4:** **closed.** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Cut entirely: Lantern Ward, Lantern Span, its three squads and the fight (§8.5).
2. **Her role:** **closed.** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Stationary healer at the rest stops and the infirmary, with voiced lines (§6.5).
3. **Kit:** **closed.** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Retired, with no replacement (§6.5).
4. **Ending:** **closed.** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Ending A: Miyako stays out, and the bride's mask slip is unchanged (§6.5).
5. **Run time:** **closed.** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Add the two held final-approach squads now, `FINAL_P1` and `FINAL_P2` (§9.3).
6. **Lore framing:** **closed.** **DECIDED (REX MODE, Jan 2 5:27 AM, relayed by coordinator)**: Adopt the engagement framing for the lounge and the treaty dialogue (§6.2).

### For Elf (The Nose Knows) — boss art and spectacle direction

- **Noa art mismatch (v0.6.6):** decide between the GDD §6.1 look (tied-back hair, armored athletic gear) and the current art (short bob, cowboy hat, western outfit). Check her red bandana, which could be mistaken for a red attack telegraph.
1. Can one shared adult humanoid rig support eight distinct girls, and is roughly 0.75 person-day per girl realistic for the level of detail you want?
2. Are the eight looks in §6.1 distinct enough, especially the weapons within each fighting style?
3. Titan transformation: is ~8 m → ~15 m right, and what should the Titan Core look like in the right gauntlet/bracer shared by both Sector 3 Conductors? Its location is fixed in §8.3; the appearance is Elf's decision.
4. Giant-punch staging: is a low, three-quarter side angle right for the slow-mo camera, or would you prefer over-shoulder or straight low angle?
5. Heptarch Engine: four arms, and should it visually include motifs from the rivals?
6. Robot-girl designs: how many variants can be modeled/rigged in time, and can they share the same humanoid rig as the eight girls?

**v0.7.7 Miyako questions for Elf — open:**
1. Palette: pale jade `#BFE3CF` and matte ivory `#D8D6CC`, with heal VFX staying `#7FE0B0` (§14)?
2. Staff: remove the chartreuse wisps and the pink gem, and what is her final staff design (`docs/boss-art-answers.md:65`)?
3. Infirmary: should the lantern annex keep its lantern dressing for Miyako's room?
4. Where should she stand in the lounge and in the rest rooms?

---

## 16. AI tools used

| Tool | What it produced | Date |
|---|---|---|
| Grok Bot (Jam Game & Boss Designer) | GDD v0.1 first draft, based on the repo, REX MODE's pre-kickoff team plan and pre-kickoff planning notes | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.3: stolen signature moves, and the coordinator calls of 4:36 PM (S2 gear-shard trial, final approach, S1 skybridge order, lengths, free dodge, Reversed Tide 2.0 s, printer HP refill and replacement tier perks) | Jan 1, 2027 (America/New_York) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.2: sector structure (hallway → rest → hallway → jump quest → printer + boss), rest checkpoints, mana and stamina | Jan 1, 2027 (America/New_York) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.2 revision: Unity URP implementation, modular boss structure drawing bosses from the seven unpicked girls, and deathblow-only boss kills | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.3 revision: seeded random boss selection, seed display and debug override, data-driven final-boss banter and portraits, and updated QA plan | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | Player controller tuning spec (source of the v0.4 tuning decisions) and Boss #1 Duelist spec; alignment of the Boss #1 retry and combat rules with GDD v0.4 | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.4 revision: resolved nine controller tuning inconsistencies, updated tuning tables, checked jam playtime rules against repository documents and the public jam site, and added the changelog | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.4 and Boss #1 posture damage matrix, including proposed blocked-hit values and trailer timing calculations | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | Sector 1 enemy encounter spec, including proposed enemy moves, squad placements, scrap drops and the art-name mapping for robot-girl placeholders | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.5 revision and alignment of the Boss #1, player controller and Sector 1 encounter specs: deathblow and approach-dash timing, single parry event authority, music-synced intros and transitions, folded-in enemy updates, and the proposed Cradle Chamber arena | Jan 1, 2027 (America/Detroit) |

| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.0 revision: astral left hand, boss gear-tear beat, stripped state, outfit guidance and Unity change list | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.5.9 revision: tempo flag closed, Rhea jazz timing, protagonist and salvage-gauntlet spec | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.5.8 revision: Sector 3 greybox spec, Audio's Sector 3 notes, locked per-girl fighting styles, Miyako proposal, audio hooks, and lounge and home-base blockout decisions | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.5.7 revision: Pairing Lounge, opening flow, tutorial lane, printer room, pacing and Path to 15 minutes | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.5.3 revision: Sector 2–3 arenas, Titan lock-on, camera and deathblow, environmental hazards, inverted Crown Spire, Cradle plinth collision, robot visor colors and Vela's indigo | Jan 1, 2027 (America/Detroit) |

Add these entries to `AI_DISCLOSURE.md` when the doc is committed.
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.1 revision: starter moveset, fixed boss lineup, stolen abilities, level progression, traversal gating and game feel | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.2 revision: scrap as XP, MVP shortened Sector 2, corrected run-time framing, and the new Sector 2 greybox spec | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.3 revision: Iris boss spec, boss and main-cast schedule check, and Unity acrobatics grant and gating instructions based on a read-only check of commit 18f59f5 | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.4 revision: accepted MVP squad and health decisions, full-scope schedule update, and parallel work breakdown | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.5 revision: refreshed parallel work breakdown against commit 45da707, end-to-end integration checklist, and links to upcoming specs | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.6 revision; Sector 2 and Sector 3 encounter specs; cinematic spec; Kaede, Vela, Mireille and Noa boss specs | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.7 revision: Rhea unique-kit refresh, Lian sweep timing fix, Heptarch operator order and level 9/10 clarification, based on a read-only check of commit 9490059 | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.6.8 revision and player-controller tuning corrections: Heavy input, level 3–6 unlocks, boss and audio updates, trailer ending and capture option, based on a read-only check of commit 4774a77 | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | Approved revision of the Sector 4 Miyako stretch spec, curse-death fairness cue, GDD v0.6.9 revision folding in REX MODE's Miyako decisions, and Sector 4 handoff, based on a read-only check of commit 71f01fe | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | In-place v0.6.9 update: approved Miyako cinematics, animation clip additions, and squad-lock run-time estimates, based on a read-only check of commit ee93c44 | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | In-place v0.6.9 update: Unity integration status recheck, and proposed extra time for the picked-Miyako route, based on a read-only check of commit 6c0b4da | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.0 robot arsenal update and robot-arsenal spec, including the Heavy Striker, based on a read-only check of commit 6c0b4da | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.0 gameplay camera section, camera spec and Synthwave world-style note, based on a read-only check of commit 556f613 and the style choice in d78093a | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | Hero home base spec and GDD patch: scrap wallet, base link, growth and trophies, printer and resin caster tiers, based on a read-only check of commit 71fb5d9 | Jan 1, 2027 (America/Detroit) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.4 fodder robot roster, Unity brief and coordinator decision updates, based on a read-only check of commit f716ecc | Jan 1, 2027 (America/New_York) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.5 fodder deaths at 0 HP, optional deathblows, coordinator decisions and revised run times, based on a read-only check of commit 86fc257 | Jan 1, 2027 (America/New_York) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.6 Boar and Hawk fodder addendum, based on staged art and a read-only check of commit c485b09 | Jan 1, 2027 (America/New_York) |
| Grok Bot (Jam Game & Boss Designer) | GDD v0.7.7 Miyako companion reconciliation, updates to the sector, resources, signature, home-base, fodder, cinematic, trailer, clip-list and 15-minute docs, and the Unity brief, based on a read-only check of `main` at 3c48325 and `docs/lore.md`; GDD v0.7.8 recording REX MODE's Miyako decisions, the two new final-approach squads and the engagement framing, with updates to the related docs and the Unity brief, based on a read-only check of `main` at 25d76a9 | Jan 1–2, 2027 (America/Detroit) |
