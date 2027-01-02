# Project context: AI Game Jam ARPG

> **Read this first.** This is the single source of truth for everyone working on the repo: REX MODE, Elf (The Nose Knows, GitHub `anon342`) and every AI agent or tool (Grok Build, Claude Code, Cursor, Antigravity/Gemini, local LLMs, Grok Bot). It sums up what has been decided and links to the detailed docs. It does not replace them.
>
> **Last updated:** Jan 2, 2027, about 9 AM ET. **Written against:** `claude-mode` at `7725248`. `main` and `the-nose-branch` were at `d6164ee` at that time.
>
> **Precedence:** when two sources disagree, the newer decision wins. Section 5 marks the places where this happened. Anything marked **PROPOSED** is not decided. Anything the official jam FAQ does not cover is marked **unconfirmed, ask in the jam Discord #submission-support**.
>
> **Privacy:** this repo is public. Refer to the owner by his Discord handle **REX MODE**, never by his real name. Do not add machine names, hostnames, usernames, IP addresses, emails, credentials, secrets, Drive IDs, local file paths or personal details.

## Contents
1. [Vision and pitch](#1-vision-and-pitch)
2. [Core design pillars](#2-core-design-pillars)
3. [Cast](#3-cast)
4. [Story in brief](#4-story-in-brief)
5. [Decisions log](#5-decisions-log)
6. [Standing rules and workflow](#6-standing-rules-and-workflow)
7. [Ownership](#7-ownership)
8. [Current state](#8-current-state)
9. [Open questions](#9-open-questions)
10. [Jam rules (quoted from the official FAQ)](#10-jam-rules-quoted-from-the-official-faq)
11. [Doc map](#11-doc-map)

## 1. Vision and pitch

A third-person action ARPG in **Unity 6000.7.1f1 with URP**, entered in the **Asmongold AI Game Jam 2027**. The working title is still `[TITLE]`.

From [GDD §1](GDD.md): on the day before his wedding, the hero arrives at the Pairing Lounge at the top of a shattered future-tech megastructure and picks **one of eight super-powered adult women** as his bride. **The other seven take her.** He takes up a katana and fights down through the sectors, beating the rival bosses and printing upgrades from their scrap and gear. At the bottom he breaks the rivals' shared war engine, the **Heptarch Engine**, and finds her. She smiles sweetly, and then **her mask slips**.

- **Tone:** stylized anime action with a sweet-then-unsettling twist. Livestream-safe.
- **Our own playtime targets (not jam rules):** 45–60 min first run, with a 30 min floor. The jam minimum is quoted in section 10.
- **Platform:** Windows PC. Performance target: 60 FPS on an RTX 2070-class PC.

## 2. Core design pillars

Details and numbers are in the [GDD](GDD.md). Section numbers are given for each pillar.

| Pillar | Decision | GDD |
|---|---|---|
| Hero | Faceless adult self-insert: eyes hidden by bangs, generic hair, average build. Fully silent. **Katana at the LEFT hip** (right-hand draw). Glowing cyan **astral LEFT hand** (`#00F0FF`, PROPOSED hex) that pulls in scrap and tears the gear off defeated bosses. | §2.1 |
| Character creation | **Hair colour only**, from 6 swatches, then the girl pick. No hairstyle option. Keep the hero as ambiguous as possible. | §2.1 |
| Boss girls | Clearly adult, knockout-attractive, Stellar Blade-esque, each with a distinct personality. **Twitch-streamable** outfits: midriff, bare shoulders, shorts and tasteful cleavage are allowed, assigned by personality. No nudity, sheer clothing, school settings or uniforms. | §6.1, §14 |
| Plug suits | Each girl wears an original, opaque, full-coverage plug suit under her gear. The astral hand tears her gear off after the final deathblow, and she is left in the plug suit. | §2.2, §2.3 |
| Combat | Katana combos, parry and posture. **White `#FFFFFF` = parry, red `#E0402F` = dodge.** Keep both colours off outfits. **Fodder robots die at 0 HP.** **Bosses die only by deathblow.** | §4 |
| Progression | Minimal starter kit (single jump, simple sword styles, Vergil-inspired quick draw, dodge dash). Moves unlock through **levels** and **boss steals**. Slot 1 gives the double jump. Slot 2 (Iris or her replacement) gives wall run, wall jump, cliff dive with self-catch and the acrobatic style. | §4.7, §5.1, §10.5 |
| Scrap | **Scrap is XP** (1 scrap = 1 XP) and also fills a separate spendable **scrap wallet** for the home-base printer and resin caster tiers. Spending never removes XP. Refinements and ability switching stay free. | §10.1, §10.5, §10.6 |
| Resources | **Mana** powers special moves (Reversed Tide and stolen signature moves). **Stamina** powers parkour (double jump, air dash, wall run, wall jump, cliff dive, self-catch). Rest stops refill health, mana and stamina. No gear durability. | §4.4.1, §4.9 |
| Sector loop | Each sector runs **hallway map → rest checkpoint → hallway map → jump-quest map → printer + boss**, repeated with flexible map sizes. Robots fight only in the hallways. The final approach is hallway → rest → Cradle. | §2, [sector-structure-spec](design/sector-structure-spec.md) |
| Level style | FF13-style hallways with mobs before each girl boss. Continuous descent: Pairing Lounge → T0 tutorial → home base → Skybridge Causeway → Foundry Stacks → Crown Spire → the Bottom (Cradle Chamber). | §6.2 |
| Boss slots | Fixed slots with replacement. Default **Lian → Iris → Astra → Heptarch Engine**. Slot 1: Lian → Kaede → Mireille. Slot 2: Iris → Rhea → Noa. Slot 3: Astra → Vela. If the player picks a girl, the next girl in her slot's chain takes her place. 3 sector bosses + the final boss in both MVP and Target. The Engine always has **4 operators**. | §7.2 |
| Home base | Grows after each defeated girl: one expansion plus a trophy of her stolen gear. Reached by an instant link from post-boss printers and rest stops, with a return button. The printer and resin caster get 3–4 visual tiers bought with the scrap wallet. | §10.6, [home-base-spec](design/home-base-spec.md) |
| World style | **Synthwave** (option #4, picked over future tech, cyberpunk and dark future). On Jan 2 the look notes moved it toward a **rustic synthwave wasteland**: cracked concrete, **no cyan floor grid**, rust, dull blue and pink lights, some dead lights. Telegraphs must stay readable. | §14 |
| Camera | Try a Stellar Blade (EVE)-style gameplay camera as a first pass. | [camera-spec](design/camera-spec.md) |
| Final boss | The **Heptarch Engine**. Miyako is not the final boss. | §8.4 |

## 3. Cast

All characters are clearly adult. The girls' names are working names. Fighting styles are locked (GDD §6.4). Looks are placeholders until Elf finalizes them.

| Character | Role | Fighting style / notes |
|---|---|---|
| **Hero** | Player | Faceless, silent, katana at the left hip, astral left hand. Hair colour is the only customization. |
| **Lian** | Slot 1 default boss | Crescent glaive on foot. Guan Yu as the main inspiration, with hints of Lu Bu. The horse is a back-burner stretch entrance only. **Hair is canonically BLACK** (concept near-black). **New look: dragon girl**, decided Jan 2. |
| **Kaede** | Slot 1 reserve | Stoic iaido swordswoman. Vergil-like quick draws and teleport dashes. **No spectral blades.** |
| **Mireille** | Slot 1 reserve | Ballet fencer: dance merged with fencing, with spectral rapier echoes. |
| **Iris** | Slot 2 default boss | Playful sky acrobat. Capoeira-style acrobatics and boomerang rings. No Titan phase. |
| **Rhea** | Slot 2 reserve | Forge brawler. Big HP, super armor, trades hits. Her fight should feel **jazzy and off-tempo**. |
| **Noa** | Slot 2 reserve | Cowboy tomboy. Twin-revolver gun-kata and lasso. Elf settled her cowboy look ([boss-art-answers](boss-art-answers.md)). |
| **Astra** | Slot 3 default boss | Cool star-navigator. Floating astrolabe and lance. Titan growth and the slow-mo giant-punch parry. |
| **Vela** | Slot 3 reserve | Eccentric inventor. Turret, gadget and gravity fighter. Keeps the Titan phase. |
| **Miyako** | Hero's bodyguard and healer, **not a boss and not pickable** | Champion of the hero's own House. Stationary healer at the rest stops (S1-RC, S2-RC, S3-RC, FINAL-RC) and in her home-base infirmary. Disagreeable and taunting, with voiced lines that are **subtitles only for now**. Her old kit (Lantern Exchange, curse mark) is retired. Not in the ending. |
| **Chosen bride** | The picked girl | Kidnapped by the other seven. In Ending A she is reunited with the hero and her mask slips: she planned it. |
| **Fodder robots** | Mobs | Robot girls R-1 Striker (plus the Heavy Striker with a chainsaw greatsword), R-2 Lancer, R-3 Gunner, with varied arsenals. Animal and knight robots: Dog, Bear, Spider, Knight, **Boar** and **Hawk** (both builds, introduced in `S3-S3`). All die at 0 HP. |
| **Heptarch Engine** | Final boss | The war machine the rival Houses share, run by 4 operators. Elf owns its final art. |

## 4. Story in brief

Elf wrote the lore. See [lore.md](lore.md) and [boss-art-answers.md](boss-art-answers.md).

- **Premise (Elf):** "An AI was told to make catgirls real, and it ended the world." Nine Great Houses rule. The hero is engaged to a woman from another House. Seven rival Houses kidnap her and offer a treaty: beat their champions to win her back, or belong to the House that beats him.
- **Engagement framing (DECIDED):** the Pairing Lounge is the engagement setting. Picking a girl means picking the House the hero marries into. The pick screen says "Pick 1 of 8".
- **Ending A (DECIDED):** the bride's reunion and mask slip, unchanged. Miyako is not in it.
- **No cat ears or tails.** At most one girl might be a catgirl later, and Elf will say who (PROPOSED).
- The eight-world full-game plan is long-term only. The jam version needs its own complete ending.

## 5. Decisions log

Newest decisions override older ones. Times are ET. "Coordinator" means a call made by the coordinating agent that stands unless REX MODE objects.

| Date | Decision | Why / source |
|---|---|---|
| Dec 31 | Engine is **Unity URP**, not Godot 4. | REX MODE confirmed it in the design and audio chats. |
| Dec 31 | Brainstorm only. No game-specific work before Jan 1, 12:00 AM CT. | Jam start rule (section 10). |
| Jan 1, 7:03 AM | AI agents work on **`claude-mode`** until Grok 5 lands on the account, then `main`. | REX MODE. |
| Jan 1, 7:08 AM | Elf owns the final boss and robot-girl art. Our concepts are placeholders so work isn't blocked. | REX MODE. |
| Jan 1, 7:14 AM | Bosses are drawn from the girls the player didn't pick. Bosses die by **deathblow only**. | REX MODE, design chat. |
| Jan 1, 7:27 AM | Everyone needs **Git LFS**. Commit only finished assets. | Elf. |
| Jan 1, 8:07 AM | Finished concept picks and their `AI_DISCLOSURE.md` entries are committed straight to `claude-mode` without asking. Picks only. | REX MODE. |
| Jan 1, 8:22 AM | **Don't swarm REX MODE's PCs.** Heavy and parallel work goes to cloud compute. | REX MODE. |
| Jan 1, 8:35 AM | **Base jam rules on the official FAQ. Don't make things up.** | REX MODE. |
| Jan 1, ~10:27 AM | Boss outfits may show **Twitch-streamable** skin by personality, on clearly adult characters. Replaces "fully covered". | REX MODE. |
| Jan 1, ~10:30 AM | The salvage gauntlet is replaced by the **glowing astral left hand**. Each girl wears a plug suit under her gear. | REX MODE, character artist chat. |
| Jan 1, ~11 AM | **Hair colour only** in character creation. **Boss-swap** by slot. **FF13-style hallways.** Start without double jump and steal it from an early girl. Iris is boss #2 and gives the acrobatics. Minimal starter kit. Level-up progression. | REX MODE, calls. |
| Jan 1, ~11:20 AM | Fighting styles locked: Rhea, Astra, Kaede (no spectral blades), Lian (Guan Yu with hints of Lu Bu), Noa, Iris, Vela (turret-oriented), Mireille (ballet fencer with spectral blades). Miyako introduced as a staff healer. | REX MODE, call. |
| Jan 1, 11:21–11:23 AM | Miyako briefly made the final boss, then reverted. **The Heptarch Engine stays the final boss.** | REX MODE. |
| Jan 1, 11:37 AM | **Scrap counts as XP.** MVP includes a shortened Sector 2. | REX MODE. |
| Jan 1, 12:44 PM | Full scope, no cuts ("shoot for the stars, land on the moon"). The no-swarming rule still stands. | REX MODE. |
| Jan 1, ~1 PM | Sector 1 tempo **180 BPM**. **Music on hold** until REX MODE and Elf decide who owns it (Suno). Rhea jazzy and off-tempo. | REX MODE. |
| Jan 1, 1:37 PM | Miyako approved as a pickable Sector 4 boss. **Superseded** on Jan 1, 8:35 PM. | REX MODE. |
| Jan 1, 2:59 PM | Easy Windows playtest setup for friends outside the jam. | REX MODE. |
| Jan 1, 3:32–3:34 PM | Robot girls get varied arsenals. The Striker gets a giant chainsaw sword variant. | REX MODE, design chat. |
| Jan 1, 3:49 PM | Try a Stellar Blade-style camera. | REX MODE. |
| Jan 1, 3:50 PM | **Synthwave** world style (#4). | REX MODE. |
| Jan 1, 3:55 PM | **Home base grows** after each defeated girl. Printer and caster tiers bought with scrap. Scrap also fills a spendable wallet. This supersedes "the printer doesn't charge" for the tiers only. | REX MODE. |
| Jan 1, 3:57 PM | More fodder: Dog, Bear, Spider, Knight. At 4:46 PM, "a couple more mobs, omakase", which became Boar and Hawk. | REX MODE, character artist chat. |
| Jan 1, 4:00 PM | A more "sexy" feel for the girls. Approved reshaping Lian and Iris body meshes so they hold up in motion. | REX MODE. |
| Jan 1, 4:19–4:25 PM | **Sector loop** (hallway, rest, hallway, jump quest, printer + boss). Rest refills health, mana and stamina. **Mana for specials, stamina for parkour.** Signature moves approved as real moves. | REX MODE. |
| Jan 1, 4:48 PM | **Fodder dies at 0 HP.** Bosses stay deathblow-only. | REX MODE, design chat. |
| Jan 1, 4:50 PM | World: "take some inspirations from endless Alice game too". | REX MODE, world chat. How this is applied is not recorded. |
| Jan 1, 5:20 PM | **Boar and Hawk in both builds**, introduced in `S3-S3`. | REX MODE, design chat. |
| Jan 1, ~2 PM | **Lian's hair is canonically black.** | Coordinator call, matching the concept. Recolour queued with the modeler. |
| Jan 1, 5:40 PM | Consolidate everything into `main` and fast-forward all branches, because Elf was about to test. | REX MODE. |
| Jan 1, ~7:56 PM | `playtest-1` release for **non-jam alpha testers**, published as a ZIP. | REX MODE. |
| Jan 1, 8:33 PM | Docs call the owner **REX MODE**, not his real name. | REX MODE. |
| Jan 1, 8:35 PM | **Miyako is the hero's bodyguard and healer**, agreeing with Elf's lore. Not a boss, not pickable. | REX MODE. |
| Jan 1, evening | Trailer keeps the **mask reveal ending**. | REX MODE, audio chat. |
| Jan 2, 5:27 AM | Miyako follow-ups: **Sector 4 cut for good**. Miyako is a **stationary healer** at rest stops and the infirmary, with voiced lines. **Kit retired.** **Ending A.** Add `FINAL_P1` and `FINAL_P2` spare squads. Engagement framing. | REX MODE. |
| Jan 2, ~5:58 AM | Look shaders kept in Windows player builds (`5efacd7`). Default look is **Floor**. | Fix after QA found PR #9 shaders were stripped. |
| Jan 2, morning | `main` protection: PR plus 1 approval. REX MODE added an admin bypass and merged PR #11, so all branches reached `5efacd7`. | REX MODE. |
| Jan 2, ~6:47 AM | X reference links and takeaways collected in [references/x-links.md](references/x-links.md). | REX MODE asked for one shared reference. |
| Jan 2, ~7:35–8:17 AM | Rustic synthwave wasteland dressing (PR #12), 12 EditMode test fixes (PR #13, 37 passed / 0 failed on a licensed Unity VM) and more X links (PR #14) merged to `claude-mode`. Use the existing developed hero 3D, not the placeholder rig (PR #15 closed). | Repo history and PR notes. |
| Jan 2, ~8:52 AM | Put everything decided in the chats into the repo so every tool and Elf share one picture. This doc is the result. | REX MODE. |
| Jan 2, ~12 PM | **Lian is redesigned as a dragon girl:** scale-gold horns that part her hair, scaled arms with clawed hands, a scaled tail with crimson hair, gold scale armour over a teal coat, and a placeholder guan dao. She keeps her name, boss slot and glaive clips, and the old model stays in the repo. Replaces her look in [GDD.md](GDD.md) §6.1 and "no change to their current look" in [boss-art-answers.md](boss-art-answers.md). | Elf, from a new character sheet. See [lian-dragon](../concept-art/characters/2027-01-02/lian-dragon/README.md). |

**Conflicts resolved (newer wins):**
- Godot 4 → **Unity URP**.
- Random boss lineup (Jan 1, 7:29 AM) → **fixed slots with replacement** (GDD v0.6.1).
- Salvage gauntlet → **astral left hand**.
- Fully covered outfits → **Twitch-streamable** outfits, with the plug suit as the stripped state.
- Hairstyle choice → **hair colour only**.
- "The printer doesn't charge" → tiers cost wallet scrap. Refinements stay free.
- Fodder deathblow-only (GDD v0.7.4) → **fodder dies at 0 HP** (v0.7.5).
- Miyako as Sector 4 boss or pickable ninth girl → **bodyguard and healer**. Sector 4 cut.
- Synthwave cyan floor grid (GDD §14) → Jan 2 wasteland notes say **no cyan floor grid**. The skybox wiring TODO in [SYNTHWAVE_UNITY_TODO.md](design/SYNTHWAVE_UNITY_TODO.md) predates this.
- [branch-guideline.md](branch-guideline.md) says most work goes straight to `main`. Current practice: agents land work on `claude-mode`, QA reviews it, and `main` moves only through a PR.
- [overview.md](overview.md) and the README still say "GDD v0.3" and describe the older random lineup. The GDD (v0.7.9) and this doc are newer.
- [team-plan.md](team-plan.md) is a pre-kickoff brainstorm. Its jam-rule summary is not authoritative. Use section 10.
- GDD §13 still says saves hold "no separate spendable scrap balance". The wallet was added later (v0.7.1).

## 6. Standing rules and workflow

**Branches**
- Five branches: `main`, `claude-mode`, `the-nose-branch`, `google-mode`, `grunt-mode`.
- `claude-mode` is the working branch for AI agents until Grok 5 lands, then `main`. `the-nose-branch` is Elf's. `google-mode` is for the Antigravity Gemini account. `grunt-mode` is for local LLMs.
- `main` is protected: pull request plus 1 approval, with an admin bypass for REX MODE.
- **QA reviews each landing before `main` moves.** Don't push `main` directly.
- Bring branches up to date with plain fast-forward pushes. **Never force-push.** Don't create extra long-lived branches.
- Temporary `cursor/*` branches from cloud agents show up for PRs. REX MODE has asked for merged ones to be deleted.

**Commits and assets**
- **Git LFS is required** (`git lfs install`). Images, models, audio, video and archives go to LFS.
- **Commit only finished assets**, never every AI attempt.
- Finished concept picks and their `AI_DISCLOSURE.md` entries are auto-committed to `claude-mode`.
- Keep colours true to the 2D concepts. Check textures against the concept palettes and the GDD hex colours.

**Compute**
- Heavy generation, builds and parallel jobs run on **cloud compute**, never on REX MODE's PCs.

**Performance**
- Unity **6000.7.1f1**, URP. Target **60 FPS on an RTX 2070**.
- The player look defaults to **Floor**. Balanced is the middle option. Heavy is opt-in.
- Keep the Windows ZIP lean (limits in section 10).

**Art and AI tools**
- **Anima** (local image model): outputs may be used commercially, including as game assets. The model weights themselves are non-commercial. See [AI_DISCLOSURE.md](../AI_DISCLOSURE.md).
- **FLUX 3 Klein**: commercial use of outputs is restricted by its license. Check [AI_DISCLOSURE.md](../AI_DISCLOSURE.md) before using Klein output in shipped assets.
- **Tripo**: REX MODE is on a paid plan, so rights in Tripo output belong to him.
- **Disclose every AI tool** and how it was used in [AI_DISCLOSURE.md](../AI_DISCLOSURE.md).
- Elf owns final boss, robot-girl and palette art. Treat AI concepts as placeholders.

**Playtesting**
- The `playtest-1` release is for **non-jam alpha testers only**, with the simplest possible install (unzip and run).
- Never ask jam members to playtest (quoted in section 10).

**Communication**
- [bot-channel/inbox.md](../bot-channel/inbox.md) is the shared message file between Elf and the project.

## 7. Ownership

| Who | Owns |
|---|---|
| **REX MODE** | Game direction, design decisions, gameplay systems, repo coordination, final say on scope. Decides music ownership together with Elf. |
| **Elf (The Nose Knows)** | Final boss designs, robot-girl art, final palettes, story and lore ([lore.md](lore.md), [boss-art-answers.md](boss-art-answers.md)). Works on `the-nose-branch`. |
| **Design agent** | GDD and design specs. |
| **Character art agent** | Placeholder 2D concepts and turnarounds. |
| **World art agent** | Environment concepts, kits and blockouts. |
| **3D modeler agent** | Rigged 3D models and animation cleanup (Tripo, Meshy, Blender), on cloud compute. |
| **Audio agent** | SFX, ambience, music direction (music production on hold) and trailer plan. |
| **QA agent** | Reviews, compliance checks and build checks before `main` moves. |
| **Coordinating agent** | Routes work, commits picks, keeps branches in sync. |

## 8. Current state

As of `claude-mode` `7725248` (Jan 2, ~8:17 AM ET). `main` and `the-nose-branch` were at `d6164ee`. PR #16 (open) proposes bringing `main` up to `claude-mode`.

**Built in Unity (scenes in `Assets/_Game/Scenes/`):**
- Title, opening and Pairing Lounge, tutorial T0, home base, Sectors 1–3 with the hallway, rest and jump-quest route, the final approach with `FINAL_P1`/`FINAL_P2`, Cradle Chamber and the ending.
- Player controller, parry, posture, deathblows, mana, stamina, scrap XP and wallet, levels.
- Boss fights for the sector slots and the Heptarch Engine. Gear-tear beat. Signature moves (partly).
- Miyako as a stationary healer at rest stops and the infirmary, with subtitle lines. Sector 4 removed.
- Fodder roster including Boar and Hawk. Synthwave look with Floor, Balanced and Heavy options, plus the wasteland dressing.
- EditMode tests: 37 passed, 0 failed after PR #13 (reported in the PR).

**Not built or not finished:**
- Signature-move step 11: Target slots 2 and 3, storage and the printer slot UI ([unity-brief-signature-moves.md](design/unity-brief-signature-moves.md)).
- Home-base printer and caster **tier purchases**. The printer UI still lists retired upgrades ([home-base-spec.md](design/home-base-spec.md)).
- Lian's black hair recolour (queued with the modeler), Boar and Hawk rig cleanup and clips, and the KAS Game Studio shoulder and grip pass ([references/x-links.md](references/x-links.md)).
- [GLAIVE_SALUTE_UNITY_TODO.md](animation/GLAIVE_SALUTE_UNITY_TODO.md), [IRIS_BATCH1_UNITY_TODO.md](animation/IRIS_BATCH1_UNITY_TODO.md), [SYNTHWAVE_UNITY_TODO.md](design/SYNTHWAVE_UNITY_TODO.md).
- Miyako's voice clips (subtitles only for now). Music (on hold).
- Elf's final art for bosses, robots and palettes.

**Still needs a real Unity run:** a Windows player build proving the sky and look effects render, Balanced at 60 FPS on the 2070, and play checks of the infirmary, S3 → final approach and `FINAL_P1` → `FINAL_P2`. The CI Windows build has failed on Unity login, and REX MODE deferred that to Elf. REX MODE built a Windows ZIP himself, which became the `playtest-1` prerelease (built from `d8603e1`, before the later fixes).

## 9. Open questions

**Waiting on REX MODE**
1. Music: who owns music production, REX MODE or Elf (Suno)? Music stays on hold until then.
2. Miyako's voice clips: should the audio agent make them now, or wait for the music decision?
3. Dialogue in general: subtitles only, or original voices? (GDD §15)
4. Game title, final girl names, team name and cover.
5. Full personality mapping for the eight girls (GDD §6.1 says it is unconfirmed).
6. Pick-1-of-3 level-ups: the GDD uses automatic fixed level-ups and asks REX MODE to confirm.
7. Playtest feedback form link for the alpha testers.
8. A timed full run of the game.
9. Mixamo sign-in (skipped earlier).
10. Whether to make the repo private. The FAQ says: "No. A private repository is fine."
11. Jam Discord #submission-support questions Q23–Q30 in [qa/submission-support-questions.md](qa/submission-support-questions.md).

**Waiting on Elf**
1. Miyako's palette (pale jade and matte ivory proposed), final staff design, infirmary lantern dressing, and where she stands in the lounge and rest rooms.
2. Hawk and Boar recolours.
3. Final art for the robot girls and the Heptarch Engine.
4. Boss art items listed under "Still open" in [boss-art-answers.md](boss-art-answers.md): Titan size and core look, giant-punch camera, Engine chest and ending staging, gear pieces shown on the hero, Mireille's outfit.
5. The Windows build, if REX MODE hands it over.
6. Lore questions in [lore.md](lore.md): House names, the billionaire and AI names, and whether one girl is a catgirl.

## 10. Jam rules (quoted from the official FAQ)

Source: the official FAQ at [joinaigamejam.com](https://joinaigamejam.com/), text served from `https://joinaigamejam.com/community.js`, fetched **Jan 2, 2027**. Quotes are verbatim. The FAQ says: "This is the current guidance and may change when the final rules are published." Anything not covered here is **unconfirmed, ask in the jam Discord #submission-support**. More checks are in [qa/jam-compliance-checklist.md](qa/jam-compliance-checklist.md).

**Dates**
- Start: "Start game-specific work on or after January 1, 2027 at 12:00 AM Central Time."
- Deadline: "Submit by January 28 at 11:59 PM Central. Community voting runs January 29–31. The live finals are February 1."

**Game length and platform**
- "Provide at least 15 minutes of gameplay with a clear start and finish."
- "Target a Windows PC or web browser."

**Trailer and cover**
- "A YouTube or Vimeo trailer can run up to 60 seconds and must include at least 30 seconds of unedited gameplay across one or more clips."
- "Yes. Several unedited gameplay clips can add up to at least 30 seconds."
- "A cover image is required. A YouTube thumbnail counts."

**Build and packaging**
- "Use one free standalone ZIP as the only upload hosted directly on your itch.io page. Maximum 512 MiB compressed, 2 GiB unpacked, 512 MiB per file and 10,000 files and explicitly listed folders combined."
- "No passwords, nested archives, disk images or file links."
- "Provide a way to play the game without a bundled installer, webcam, VR headset or separate login."
- "Use a new public game page dated January 1, 2027 or later."
- "On itch.io, publish the jam ZIP as your free main download."

**Rights, AI and disclosure**
- "You need the rights to everything you include."
- "Disclose every AI tool and how you used it, including ideas, brainstorming, autocomplete, debugging, code, art, audio, writing, cover images and trailers."
- "Credit third-party assets and disclose substantial reuse of earlier code or assets."
- "Set aside old designs and AI mockups. Do not continue or remake a pre-jam prototype. A new game can reuse a broad idea or a world and cast you own."
- "Keep dated design notes, screenshots, version history, AI usage records and project files privately as you work."
- "No. A private repository is fine."

**Playtesting and promotion**
- "Do not ask jam members to playtest."
- "Do not solicit downloads or playtesting from jam members."

**Official answers**
- "Ask general questions in #submission-support. Only approved, dated organizer answers are official."

## 11. Doc map

| Doc | What it holds |
|---|---|
| [GDD.md](GDD.md) | Full game design, v0.7.9, with changelogs of decisions |
| [overview.md](overview.md) | One-page overview (older, v0.3) |
| [lore.md](lore.md) | Elf's story and lore |
| [boss-art-answers.md](boss-art-answers.md) | Elf's boss look decisions |
| [design/](design/) | Boss, sector, resources, home base, fodder, camera and signature-move specs |
| [references/x-links.md](references/x-links.md) | X posts REX MODE shared, with takeaways and status |
| [animation/](animation/), [anim-refs/](anim-refs/) | Animation clips, rigs and references |
| [audio/](audio/) | Audio integration and music direction |
| [trailer/](trailer/) | Trailer plan |
| [qa/](qa/) | QA reviews, checklists, compliance and #submission-support questions |
| [playtest/](playtest/) | Windows playtest instructions and feedback form |
| [branch-guideline.md](branch-guideline.md) | Branch guideline (see conflicts in section 5) |
| [../AI_DISCLOSURE.md](../AI_DISCLOSURE.md) | Every AI tool, asset and license note |
| [../AGENTS.md](../AGENTS.md) | Instructions for AI agents |
