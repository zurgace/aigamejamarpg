# Sector 3 Enemy Encounter Spec — Inverted Crown Spire

> **Engine:** Unity URP. **Sources:** GDD v0.6.6, [sector3-greybox-spec.md](sector3-greybox-spec.md) and [sector1-encounters-spec.md](sector1-encounters-spec.md). Layout, compositions, XP/scrap and gates follow the greybox. New waves, AI assignments, added combat geometry and timings are **PROPOSED**.
> **Content:** all robots are clearly adult-proportioned, fully armored and original. Defeats are stylized sparks and shutdowns. Livestream-safe; no copyrighted characters; nothing from zurgace/placeholder-mmo.

**Summary:** both builds have **3** fights and give **162 XP/scrap**, taking the player from **445** to **607**. S1 follows the **S3-A cliff dive**, S2 follows the **S3-B double jump**, and S3 follows the **S3-C wall run and wall jump**. **S4 remains open passage in both builds**, with no enemies, barriers or rewards (**decided by REX MODE, Jan 1**).

## 1. Archetypes

Reuse Striker, Gunner and Lancer from [sector1-encounters-spec.md](sector1-encounters-spec.md) §1. All Strikers here use their full move set: white Slash 1 → Slash 2, white Delayed cut and red Low sweep. No Lancer in this sector cloaks. MVP has only Strikers and Gunners.

| Type | HP | Posture | XP/scrap | Visor base |
|---|---:|---:|---:|---|
| R-1 Striker | 40 | 40 | 8 | Teal-cyan #1FC79A |
| R-2 Lancer | 50 | 50 | 10 | Gold #E8C35A |
| R-3 Gunner | 30 | 30 | 10 | Cyan-blue #25AEF5 |
| R-4 Bulwark (Target) | 80 | 80 | 15 | Amber #E6A23C **(PROPOSED)** |
| R-6 Captain (Target) | 120 | 90 | 30 | Violet #9B7BEA **(PROPOSED)** |

Telegraphs follow **GDD §8 and §9.1**: **white #FFFFFF**, with a diamond and bright chime, is parryable; **red #E0402F**, with a triangle and low alarm, is unparryable. Visors switch to the telegraph color during attacks. Cyan spawn pillars and cyan traversal markings are not attack telegraphs. All timing uses 60 FPS.

### 1.1 R-4 Bulwark (Target only)

Broad robot carrying a tower shield, **2.8 m/s** approach, **180°/s** turning **(PROPOSED)**. HP, posture, drops and basic shield rules come from GDD §9.1; other details here are **PROPOSED**.

Its shield blocks light attacks, Dash strike and Reversed Tide across a **120° frontal arc**. Blocked hits deal no HP damage and **25%** posture damage. **One Heavy or Charged heavy** breaks its guard for **2.0 s**, as does an Aerial plunge or parrying Shield bash. Side and rear hits deal normal damage. The shield rises again after 2.0 s. It does not flinch from a blocked light attack.

| Attack (PROPOSED) | Telegraph and tell | Startup / Active / Recovery | Range | Counter | HP / player posture | Cooldown |
|---|---|---|---|---|---|---|
| **Shield bash** | **White #FFFFFF.** Pulls shield back | 48f / 6f / 54f (0.80 / 0.10 / 0.90 s) | 2.2 m, 90° | Parry to break guard for 2.0 s | 12 / 18 | 2.5 s |
| **Shield charge** | **Red #E0402F.** Lowers shield; red floor lane | 60f / 18f / 72f (1.00 / 0.30 / 1.20 s) | 5.0 × 1.8 m lane | Dash sideways, then Heavy or Reversed Tide into its side | 18 / 24 | 5.0 s |
| **Shield slam** | **Red #E0402F.** Raises shield overhead; red circle | 54f / 8f / 66f (0.90 / 0.13 / 1.10 s) | Radius 2.8 m; height 0–0.6 m | Jump, double jump or dash out | 14 / 20 | 4.5 s |

Prefer Shield bash when the player is in front. Alternate red moves and never use two red moves in a row. Shield charge stops at cover and arena boundaries. The Bulwark tries to stand between the player and the nearest living ally, attacking from 1.8 m.

### 1.2 R-6 Captain (Target only)

Leader with a shoulder banner and one blade; **3.8 m/s** approach **(PROPOSED)**. HP, posture, drops and basic behavior come from GDD §9.1. Other details are **PROPOSED**. It never summons adds.

**Support aura (PROPOSED):** living robots within **6 m** recover posture at **12/s instead of 8/s**, after the normal 2 s delay. A thin violet floor ring marks the aura and deals no damage. The aura pauses while the Captain is broken and ends when it dies. Killing the Captain first weakens the remaining squad.

The Captain uses the Striker's white Slash 1 → Slash 2, white Delayed cut and red Low sweep, plus the three-hit string below. Light attacks do not flinch it; Heavy and Aerial plunge interrupt it outside the final 12 startup frames and active frames.

| Attack (PROPOSED) | Telegraph and tell | Startup / Active / Recovery | Range | Counter | HP / player posture | Cooldown |
|---|---|---|---|---|---|---|
| **Command slash 1** | **White #FFFFFF.** Blade at right shoulder | 42f / 6f / 0f | 2.6 m, 110° | Parry | 10 / 14 | whole string 3.0 s |
| **Command slash 2** | **White #FFFFFF.** Reverse draw | 36f / 6f / 0f | 2.6 m, 110° | Parry again | 10 / 14 | same |
| **Command slash 3** | **White #FFFFFF.** Holds blade overhead | 48f / 8f / 72f | 3.0 m, 90° | Parry, then Reversed Tide | 16 / 22 | same |
| **Sweeping order** | **Red #E0402F.** Blade lowered; red ring | 54f / 10f / 60f | Radius 3.5 m; height 0–0.6 m | Jump, double jump or dash away | 16 / 22 | 5.0 s |

Command slash impacts are **42f (0.70 s)** and **54f (0.90 s)** apart. Bulwarks and Captains shut down normally at 0 HP; a posture break allows a deathblow like any regular robot.

### 1.3 Player counters

- **Parry:** white melee creates a punish window. A perfect parry reflects a Gunner's shot at its shooter.
- **Dash:** avoid red attacks or move behind a Bulwark. From level 2, Dash strike closes 4 m.
- **Quick draw:** Reversed Tide hits up to 3 enemies in a **3.0 × 1.5 m** area for **20 damage / 22 posture**. Initial cooldown **4.0 s**; **3.0 s** from level 7. Use it when two or more robots line up after a missed attack. A Bulwark's frontal shield blocks it.
- Every fight can be completed without stolen signature abilities. Jumping over a red low attack does not require air attacks.

## 2. Squad AI and common trigger rules (PROPOSED additions)

Reuse [sector1-encounters-spec.md](sector1-encounters-spec.md) §2 spacing, tokens and off-screen indicators.

- **At most 2 attackers at once**, counting Gunner projectiles in flight. At most one red attack in startup or active frames. Attacks from different robots start at least the fight's minimum gap apart.
- The named opener gets the first token. If it dies first, the next robot uses its normal selection.
- One Striker or Lancer may flank. Only one robot may attack from outside the camera view, and every off-screen attack shows an edge indicator and plays a directional cue.

**Coordinates:** local **(x, z)** relative to the **centre of each deck**, as in this sector's greybox. +x is right and +z points toward the exit. This differs from the Sector 1 encounter spec, whose local origin is the arena entrance. Heights below are relative to the deck floor.

**Trigger:** a full-width volume, 2 m deep, centred **2 m inside the entrance**, tall enough to include a jumping or diving player, from the floor to +6 m. A separate trigger on the optional dive platform starts the same encounter when the player dives. It closes the entry and exit barriers, shows cyan spawn warnings for **0.8 s**, then spawns wave 1. A cleared squad never retriggers. Robots do not aggro before the trigger.

**Waves (PROPOSED):** wave 2 starts when the condition in that fight's table is met. Wave 2 uses the same 0.8 s cyan warning. Existing robots continue fighting during it. Pending waves prevent clearing; both barriers reopen only after every robot in every wave is down.

If the player is within **3 m** of a spawn point or another robot occupies it, choose the free fallback point farthest from the player, preferring points at least 3 m away. Do not spawn behind the player if a forward fallback is free. Robots stop at edges and cover and never leave their arena.

### 2.1 XP/scrap, death and persistence

**1 scrap = 1 XP.** Credit each robot's scrap automatically on shutdown. Grant the clear bonus once, when the last robot dies. No wave bonuses. Refills remain ~25% per robot: HP +30 or Focus +30.

Save kills under stable slot IDs such as S3_S1_Striker_A. On player death or quitting mid-fight, destroy active robots, projectiles and tokens and reopen the entry barrier. Already killed robots stay dead and never pay twice. On re-entry, restart the earliest wave with surviving robots; if wave 2 had started, restore all surviving robots from both started waves. If wave 1 is entirely dead and wave 2 had not started, start wave 2. Cleared squads remain cleared after death, reload and quitting. No XP is lost on death.

**Fall during a fight (PROPOSED clarification):** return the player to the same deck's entrance point at local **(0, floor, −half-length + 1)** inside the same arena, apply the existing fall penalty (**10% max HP**, 0.50 s protection), and keep the fight state. The player is protected during the transition and the 0.50 s afterward. If the fall kills the player, use normal death. The gate traversals before and after the arenas keep their existing fall recovery.

## 3. The fights

Use deck-local coordinates rotated to each deck's heading in the greybox §4.2. MVP and Target have identical geometry.

**(PROPOSED) Cover:** the greybox defines B5 barricades but gives no positions. Use Sector 2's placement: two **B5** barricades per active deck at **(±6, −4)**, each **4 m along X × 1 m along Z × 2 m high**. They block Gunner shots and leave the centre line clear. Existing perimeter barriers are 1 m tall, with invisible collision to 4 m; the combat access openings below are the only openings.

### Shared acrobatic access (PROPOSED, both builds)

Let **H** be the deck's half-width: S1 **9 m**, S2 **10 m**, S3 **11 m**.

**Cliff-dive entry on the right, before the deck:**
- Beside the preceding 4 m landing, add a **4 × 4 m** lift platform whose left edge touches the landing: centre **(4, floor, −H − 2)**. It raises the player **8 m in 1.0 s**.
- At the top, the player walks forward onto a fixed **4 × 4 m** dive platform at **(4, +8, −H + 2)**, above the arena's entrance area.
- A marked cyan edge on the inner side of that platform, **x = 2**, starts a cliff dive toward the centre line (−x), landing in the clear entrance area. Walking off, or starting the dive there, activates the squad and closes the barriers, using the same 0.8 s warning.
- Self-catch with Jump before landing. A successful catch is safe; a missed catch deals the existing **25 HP**. Self-catch grants no combat i-frames, so hold the first enemy attack until **0.8 s after the player lands**.
- The normal ground entrance remains available and requires only the preceding traversal gates.

**Wall-run route and flank platform on the left:**
- Build a cyan combat wall outside the left edge, parallel to local Z, at **x = −H − 4**, from **z = −8** to **z = +6**, height **0 to +8 m**, facing the deck.
- Place a **4 × 4 m** flank platform beside that wall: **x = −H − 4 to −H**, **z = +2 to +6**, top **+3 m**. The space between the deck and the wall from z = −8 to +2 is open.
- The player jumps from the deck toward the outer wall, wall-runs forward and lands on the platform. This reaches the flanker from the side, behind the enemy front line. Double jump also reaches this platform directly from the deck, but exposes the player on the front side. 
- Only the designated flanker uses this platform. It spawns there, attacks from the platform while the player is within its reach, and after **6.0 s** jumps down to its listed ground fallback. It remains visible during descent over **0.6 s** and cannot attack while descending. A Bulwark or Captain never occupies this platform.
- The player may ignore the platform and wait for the flanker, or attack it after it descends. Reaching it early puts the player behind the front line. Jumping back toward the deck is safe; falling into the gap uses arena fall recovery.
- Enclose both additions with invisible outer boundaries. They must not connect to another tier, bypass a gate, or overlap the optional **S3-D** dive beside S3. If S3-D occupies the same side, place S3-D farther along that side or move these combat additions so the two routes remain separate.

No energy rings or other environmental hazards are inside squad arenas. R1 is before S1; R2 is before S3.

| Deck | Route | Floor Y | Size | Heading | Ground trigger |
|---|---|---:|---|---:|---|
| **S1** | 68–86 | −14 | **18 × 18 m** | 171.5° | Route **70** |
| **S2** | 166–186 | −30 | **20 × 20 m** | 292.6° | Route **168** |
| **S3** | 264–286 | −46 | **22 × 22 m** | 53.6° | Route **266** |
| **S4** | 300–320 | −48 | **20 × 20 m** | 0° | None; disabled |

Rotating spawn points with the deck is required because the route spirals.

### 3.1 S1 — Tier 1: dive entry and first flank

- **Required route:** **S3-A**, cliff dive from Y 0 to Y −8 and self-catch, followed by the tier's remaining route.
- **Lesson:** land from a dive, then use the left wall to reach a flanker. All players have level 6 parry riposte.
- **Target duration:** **55 s**.

**Target**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Bulwark A | (0, +2) | 15 |
| 1 | Arena trigger | Lancer A | (+4, +2) | 10 |
| 2 | First wave-1 robot down | Lancer B, flanker | **Left flank platform (+3 m)**; ground fallback (−4, +2) | 10 |

**MVP**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Striker A | (0, +2) | 8 |
| 1 | Arena trigger | Striker B | (+4, +2) | 8 |
| 2 | First wave-1 robot down | Striker C, flanker | **Left flank platform (+3 m)**; ground fallback (−4, +2) | 8 |
| 2 | First wave-1 robot down | Gunner A | (0, +6) | 10 |

- **AI:** Target Bulwark A opens with white Shield bash and shields Lancer A, which seeks the right side. MVP Striker A opens with white Slash 1 → Slash 2. The wave-2 flanker uses the platform for up to 6 s; its first attack is a white Long thrust or white Slash, and it starts an attack from the platform only if the player is within reach. Otherwise it descends after 6 s. Gunner A uses Aimed shot.
- **Counters:** parry the opening white attack and use the level 6 riposte. Dash sideways from red Lancer lunges or Bulwark charges. Use Heavy on the Bulwark or go around it. Use Reversed Tide when the flanker descends beside another robot. Wall-run to the flanker to isolate it before it joins the group.
- **Hint on wave 2:** "Wall-run left to reach the flanker."
- **Rewards:** Target **35 + 10 clear = 45 → 490**. MVP **34 + 11 clear = 45 → 490**.
- **Death respawn:** **CP0**, route 2. The player must repeat S3-A and the remaining tier 1 route.
- **Fallbacks:** (−4, 0), (+6, 0), (0, +4).
- **Release:** route 86–100 leads to **C1**, route 94–100, Y −16.

### 3.2 S2 — Tier 2: defeat the leader

- **Required route:** **S3-B**, route 116–128, double jump and air dash. Earlier S3-A and S1 must also be completed.
- **Lesson:** Target introduces the **Captain**. MVP tests projectile parries against three Gunners.
- **Target duration:** **65 s**.

**Target**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Captain A | (0, +2) | 30 |
| 2 | Captain A reaches 75% HP (90), is posture-broken, or dies | Striker A | (+4, +2) | 8 |
| 2 | Same | Striker B | (−2, +6) | 8 |
| 2 | Same | Striker C, flanker | **Left flank platform (+3 m)**; ground fallback (−4, +2) | 8 |

**MVP**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Striker A | (−4, +2) | 8 |
| 1 | Arena trigger | Gunner A | (+6, +8) | 10 |
| 1 | Arena trigger | Gunner B | (0, +8) | 10 |
| 2 | All wave-1 robots down | Striker B | (+4, +2) | 8 |
| 2 | All wave-1 robots down | Striker C, flanker | **Left flank platform (+3 m)**; ground fallback (−4, +2) | 8 |
| 2 | All wave-1 robots down | Gunner C | (−6, +8) | 10 |

MVP retains two greybox Striker positions, (−4, +2) and (+4, +2). The flanker replaces the middle Striker at (0, +2), which becomes an additional fallback. Gunners keep their greybox positions on the floor.
- **AI:** the Captain enters alone and opens with its white three-hit Command slash. When its Strikers join, they try to stay inside its 6 m aura. Striker B takes the right side; Striker C uses the left flank platform. MVP Striker A opens with Delayed cut. MVP Gunners use Aimed shot and Twin shot, with at most one Gunner attacking at a time.
- **Counters:** parry all three Captain cuts or parry and riposte after the third. Dash or double jump away from its red Sweeping order. Killing the Captain first removes its support aura. Alternatively, use Reversed Tide on clustered Strikers after a red attack misses. In MVP, use B5 cover, reflect shots, and reach the flanker by wall run.
- **Hint:** Target: "The Captain supports nearby robots. Break its rhythm with parries." MVP: "Use the barricades, then punish the Gunners."
- **Rewards:** Target **54 + 10 clear = 64 → 554**. MVP **54 + 10 clear = 64 → 554**. Both reach **level 7 at 550** during or at the end of S2: Reversed Tide cooldown becomes **3.0 s**.
- **Death respawn:** **C1**, centre of route 94–100, Y −16. Repeat tier 2 traversal. S1 remains cleared.
- **Fallbacks:** (+6, 0), (0, −2), (−2, +4).
- **Release:** route 186–200 leads to **C2**, Y −32. Optional O3 and S3-E can be visited there without changing squad rewards.

### 3.3 S3 — Tier 3: combined acrobatics test

- **Required route:** **S3-C**, route 238–260, wall run and wall jump.
- **Lesson:** combine wall-run flanking, double jump and the faster level 7 quick draw. This is the last squad before the slot 3 boss.
- **Target duration:** **60 s**.

**Target**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Bulwark A | (0, +2) | 15 |
| 1 | Arena trigger | Gunner A | (+6, +8) | 10 |
| 2 | First wave-1 robot down | Striker A, flanker | **Left flank platform (+3 m)**; ground fallback (+4, +2) | 8 |
| 2 | First wave-1 robot down | Gunner B | (−6, +8) | 10 |

**MVP**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Striker A | (−2, +2) | 8 |
| 1 | Arena trigger | Striker B | (+2, +2) | 8 |
| 1 | Arena trigger | Gunner A | (−6, +8) | 10 |
| 2 | First wave-1 robot down | Striker C | (+6, +2) | 8 |
| 2 | First wave-1 robot down | Striker D, flanker | **Left flank platform (+3 m)**; ground fallback (−6, +2) | 8 |

- **AI:** Target Bulwark A opens with Shield bash and stays in front of the Gunners. MVP Striker A opens with Delayed cut. Gunners use Twin shot and Aimed shot, one Gunner token at a time. The flanker starts on the left platform. MVP Striker C moves to the right side; only the designated flanker may move behind the player.
- **Counters:** the player who wall-runs through S3-C can use the same move to reach this flanker. Parry white attacks, reflect Gunner shots or hide behind B5, dash around the Bulwark or break it with Heavy, and double jump over red sweeps. Reversed Tide's 3.0 s cooldown allows another quick draw when enemies regroup.
- **Rewards:** Target **43 + 10 clear = 53 → 607**. MVP **42 + 11 clear = 53 → 607**.
- **Stretch Drone:** GDD §9.2 allows a Drone to replace the Target Striker if built. A Drone drops **6**, while a Striker drops **8**. If that substitution is enabled, raise this Target clear bonus from **10 to 12**; total remains **53**. Keep the Striker by default.
- **Death respawn:** **C2**, centre of route 194–200, Y −32. Repeat tier 3 traversal. S1 and S2 remain cleared.
- **Fallbacks:** (−6, 0), (+6, 0), (0, +6).
- **Release:** route 286–300 leads to **C3**, Y −48. Optional S3-D beside S3 and S3-F near C3 remain separate from the fight.

### 3.4 Former S4 deck

Route **300–320**, Y −48, **20 × 20 m**. Both builds: no trigger, enemies, cover additions, barriers or XP/scrap. This is a quiet walk to the pre-boss printer at **CP1**. C3 is kept separate from CP1 and from the boss-retry checkpoint **CP2**.

### 3.5 XP/scrap totals

| Fight | Target drops + clear | Target total | Target cumulative | MVP drops + clear | MVP total | MVP cumulative |
|---|---:|---:|---:|---:|---:|---:|
| Start | — | — | **445** | — | — | **445** |
| S1 | 35 + 10 | **45** | **490** | 34 + 11 | **45** | **490** |
| S2 | 54 + 10 | **64** | **554** | 54 + 10 | **64** | **554** |
| S3 | 43 + 10 | **53** | **607** | 42 + 11 | **53** | **607** |
| S4 | Disabled | **0** | — | Disabled | **0** | — |
| **Squads** | | **162** | | | **162** | |
| Slot 3 boss | | 120 | **727** | | 120 | **727** |

Optional caches are excluded. These values match sector3-greybox-spec.md §10 and GDD §10.5. The main path still ends at **842 XP/scrap**.



## 4. Difficulty ramp and pacing (PROPOSED)

| Fight | Max attackers | Minimum gap | Tension | Release |
|---|---:|---|---|---|
| S1 | 2 | 36f (0.60 s) | First dive entries and wall-run flanker | C1; tier 2 begins with double jump |
| S2 | Target wave 1: 1; otherwise 2 | 30f (0.50 s) | Captain or three MVP Gunners; level 7 unlock | C2 and optional caches |
| S3 | 2 | 30f (0.50 s) | Combined counters after the wall-run gate | C3, open former S4 deck, CP1 printer and boss |

Keep GDD HP and posture values. If median first-time fight durations are below half the targets, review spacing before changing stats. No Sector 1 optional stat multiplier is enabled.

## 5. Unity notes (PROPOSED)

- Reuse Sector 1-style EnemyData, EncounterData, SquadDirector and SquadTrigger from [sector1-encounters-spec.md](sector1-encounters-spec.md) §5. Store separate Target and MVP wave lists under squad IDs S3_S1, S3_S2 and S3_S3.
- Transform local spawn positions by the deck centre and heading. Add wave triggers for the HP condition used by wave 2 where specified.
- Reuse Sector 1 events for squad start, wave warning, spawn, telegraphs, parries, damage, breaks and deathblow. Add OnBulwarkGuardChanged(enemyId, broken) and, in Sector 3, OnCaptainAuraChanged(captainId, active, radius). Derive telegraph colors from the move's parryable flag.
- Make encounter triggers full deck width and extend them upward to +6 m so jumping players activate them. Add the separate dive trigger described in §3.
- On clear, remove remaining projectiles and tokens, open both barriers, fade out combat music and release lock-on.

### Current build at claude-mode 132d539

- SquadTrigger.cs still has older, smaller MVP compositions: **S1** has 3 Strikers; **S2** has 2 Strikers and 1 Gunner; **S3** has 2 Strikers and 2 Gunners. Replace them with **3 Strikers + 1 Gunner**, **3 Strikers + 3 Gunners**, and **4 Strikers + 1 Gunner**.
- The existing S3 trigger is placed at the **start edge** of each deck, and sector coordinates are used there without the local forward offset. Move each trigger **2 m forward** along its deck heading to routes **70, 168 and 266**. Set clear bonuses to **11 / 10 / 11** in MVP and **10 / 10 / 10** in Target.
- Add Target compositions, including Bulwark and Captain. Keep BuildS3MvpS4 unused and S4 disabled.

## 6. Playtest checklist

- [ ] Clear every squad in MVP and Target; verify composition, spawn positions, waves and cover.
- [ ] Never exceed two attackers or one red attack at a time. White attacks are parryable; red attacks are not.
- [ ] Use each squad arena's traversal feature and confirm it cannot bypass a required gate.
- [ ] Verify drops, clear bonuses, cumulative XP and level unlocks.
- [ ] Die during wave 1 and wave 2; respawn at the stated checkpoint, keep XP and do not receive duplicate drops.
- [ ] Fall from an active arena; return safely inside it. Fall during a traversal gate; use that gate's existing recovery.
- [ ] Quit and continue after clearing; the squad stays cleared and its barriers stay open.

- [ ] Confirm S4 creates no enemies or barriers in either build.

## 7. Changes and implementation notes for other documents

- sector3-greybox-spec.md §5 begins by referring to older Sector 1 layouts; its explicit v0.6.2 MVP coordinates take priority. This document adds Target spawns and B5 cover positions.
- The designated flanker in each fight moves from a greybox ground spawn to the proposed wall-run platform. Its original ground position, or the listed fallback, remains available.
- Add the optional cliff-dive entrances and wall-run platforms only after checking clearances against S3-D and neighboring tiers.
- Resolve the optional stretch Drone discrepancy in GDD §9.2 by adding **2** to that Target clear bonus only if the Drone replaces the Striker.
- Default compositions, drops, rewards, checkpoints and traversal gates are unchanged.

*Written with Grok Bot, Jan 1, 2027.*
