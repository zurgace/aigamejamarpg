# Sector 2 Enemy Encounter Spec — Foundry Stacks

> **Engine:** Unity URP. **Sources:** GDD v0.6.6, [sector2-greybox-spec.md](sector2-greybox-spec.md) and [sector1-encounters-spec.md](sector1-encounters-spec.md). Layout, compositions, XP/scrap and gates follow the greybox. New waves, AI assignments, added combat geometry and timings are **PROPOSED**.
> **Content:** all robots are clearly adult-proportioned, fully armored and original. Defeats are stylized sparks and shutdowns. Livestream-safe; no copyrighted characters; nothing from zurgace/placeholder-mmo.

**Summary:** Target has **3** fights and MVP has **2**. Both builds give **127 XP/scrap**, taking the player from **218** to **345**. Cross the required **G1 double-jump gap** between S1 and S2.

## 1. Archetypes

Reuse Striker, Gunner and Lancer from [sector1-encounters-spec.md](sector1-encounters-spec.md) §1. All Strikers here use their full move set: white Slash 1 → Slash 2, white Delayed cut and red Low sweep. No Lancer in this sector cloaks. MVP has only Strikers and Gunners.

| Type | HP | Posture | XP/scrap | Visor base |
|---|---:|---:|---:|---|
| R-1 Striker | 40 | 40 | 8 | Teal-cyan #1FC79A |
| R-2 Lancer | 50 | 50 | 10 | Gold #E8C35A |
| R-3 Gunner | 30 | 30 | 10 | Cyan-blue #25AEF5 |
| R-4 Bulwark (Target) | 80 | 80 | 15 | Amber #E6A23C **(PROPOSED)** |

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

**Trigger:** a full-width volume, 2 m deep, centred **2 m inside the entrance**, tall enough to include a jumping or diving player, from the floor to +12 m. It closes the entry and exit barriers, shows cyan spawn warnings for **0.8 s**, then spawns wave 1. A cleared squad never retriggers. Robots do not aggro before the trigger.

**Waves (PROPOSED):** wave 2 starts when the condition in that fight's table is met. Wave 2 uses the same 0.8 s cyan warning. Existing robots continue fighting during it. Pending waves prevent clearing; both barriers reopen only after every robot in every wave is down.

If the player is within **3 m** of a spawn point or another robot occupies it, choose the free fallback point farthest from the player, preferring points at least 3 m away. Do not spawn behind the player if a forward fallback is free. Robots stop at edges and cover and never leave their arena.

### 2.1 XP/scrap, death and persistence

**1 scrap = 1 XP.** Credit each robot's scrap automatically on shutdown. Grant the clear bonus once, when the last robot dies. No wave bonuses. Refills remain ~25% per robot: HP +30 or Focus +30.

Save kills under stable slot IDs such as S2_S1_Striker_A. On player death or quitting mid-fight, destroy active robots, projectiles and tokens and reopen the entry barrier. Already killed robots stay dead and never pay twice. On re-entry, restart the earliest wave with surviving robots; if wave 2 had started, restore all surviving robots from both started waves. If wave 1 is entirely dead and wave 2 had not started, start wave 2. Cleared squads remain cleared after death, reload and quitting. No XP is lost on death.

**Fall during a fight (PROPOSED clarification):** return the player to the same deck's entrance point at local **(0, floor, −half-length + 1)** inside the same arena, apply the existing fall penalty (**10% max HP**, 0.50 s protection), and keep the fight state. The player is protected during the transition and the 0.50 s afterward. If the fall kills the player, use normal death. The gate traversals before and after the arenas keep their existing fall recovery.

## 3. The fights

All decks are at **Y = 0**. Each has the two existing **B5** barricades at **(±6, −4)**, each **4 m along X × 1 m along Z × 2 m high**, blocking Gunner shots. Keep the centre line clear.

**(PROPOSED) Double-jump perches:** attach one **4 × 4 m** perch outside the **left** edge of each deck, centred at **x = −(half-width + 2), z = −1**, with its top **3 m** above the floor. A single jump reaches only 2.2 m, so the player needs double jump. The perch is player-only; robots cannot use it. Invisible outer collision keeps the player inside the encounter, and the player can jump back onto the deck at any point along the inner edge. The perch gives a safe moment above red low sweeps and a direct angle onto robots behind the front line. No reward is placed on it. Include the perch in the arena bounds and close its outer sides while the fight is active.

Existing greybox spawn positions are unchanged. Gunners spawn on the floor in this design. Wall run, wall jump and cliff dive remain locked in Sector 2 before its boss.

| Deck | Target / MVP floor | Bounds | Centre Z | Trigger Z |
|---|---|---|---:|---|
| **S1** | Z 16–34 in both; **18 × 18 m** | X −9 to 9; local z −9 to 9 | 25 | **18** in both |
| **S2** | Z 66–86 in both; **20 × 20 m** | X −10 to 10; local z −10 to 10 | 76 | **68** in both |
| **S3** | Target Z 102–124; **22 × 22 m**. Removed in MVP | X −11 to 11; local z −11 to 11 | 113 | **104**, Target only |

### 3.1 S1 — Assembly deck: use double jump in combat

- **Required abilities:** double jump, granted by the slot 1 boss.
- **Lesson:** jump over red sweeps and stay mobile while a Gunner fires. Parry white attacks; dash across reach attacks; quick draw when two melee robots close together.
- **Target duration:** 45 s Target / 55 s MVP.

**Target**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Lancer A | (−4, +2) | 10 |
| 1 | Arena trigger | Gunner A | (0, +6) | 10 |
| 2 | First wave-1 robot down | Lancer B | (+4, +2) | 10 |

**MVP**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Striker A | (−4, +2) | 8 |
| 1 | Arena trigger | Striker B | (0, +2) | 8 |
| 1 | Arena trigger | Gunner A | (−6, +6) | 10 |
| 2 | First wave-1 robot down | Striker C | (+4, +2) | 8 |
| 2 | First wave-1 robot down | Gunner B | (+6, +6) | 10 |

- **AI:** Target Lancer A opens with white Long thrust, then uses red Spear sweep as its second attack. Gunners hold the rear and use only Aimed shot, plus Carbine shove at close range. Lancer B or Striker C takes the right flank. MVP Striker B opens with red Low sweep. MVP enables the red Striker sweep even in this sector's S1 because Sector 1 already taught it.
- **Counters:** parry the white thrust or slash; jump or double jump over red sweeps; dash sideways from a Lancer's red lunge; reflect white shots with a perfect parry. Wait until two melee robots recover, then use Reversed Tide.
- **Hint:** "Double jump to cross over low sweeps or reach the side perch."
- **Rewards:** Target **30 + 10 clear = 40 → 258**. MVP **44 + 15 clear = 59 → 277**. Both remain level 4 unless optional caches were collected.
- **Death respawn:** **CP0 (0, 0, 4)**. Turnaround is a short walk across the safe entry lane.
- **Fallbacks:** (−6, +4), (+6, +4), (0, 0).
- **Release:** the exit opens onto Z 34–46. Register **CP-G1 (0, 0, 42)** and see the unreachable wall-run preview on the right. Cross **G1**, Z 46–58, with double jump and air dash. A failed G1 crossing returns to CP-G1.

### 3.2 S2 — Casting deck: cross the front line

- **Required abilities:** double jump; the player must have crossed G1.
- **Lesson:** Target introduces the **Bulwark**. MVP uses a larger mixed squad with more pressure. Unlock air attacks during this fight on the main path.
- **Target duration:** 50 s Target / 60 s MVP.

**Target**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Bulwark A | (0, +2) | 15 |
| 2 | Bulwark A reaches 50% HP (40), is posture-broken, or dies | Striker A | (−4, +4) | 8 |
| 2 | Same | Striker B | (+4, +4) | 8 |

**MVP**

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Striker A | (−6, +2) | 8 |
| 1 | Arena trigger | Striker B | (−2, +2) | 8 |
| 1 | Arena trigger | Gunner A | (−4, +8) | 10 |
| 2 | All wave-1 robots down | Striker C | (+2, +2) | 8 |
| 2 | All wave-1 robots down | Striker D | (+6, +2) | 8 |
| 2 | All wave-1 robots down | Gunner B | (+4, +8) | 10 |

- **AI:** the Bulwark enters alone and opens with white Shield bash, then Shield charge. When the Strikers arrive, the Bulwark holds the centre and they circle to opposite sides, one Striker at a time taking a flank. MVP wave 1 Striker A opens with Slash 1 → Slash 2; wave 2 Striker C opens with Delayed cut. Gunners use Aimed shot only. Allow only one attacker during the solo Bulwark opening.
- **Counters:** parry Shield bash or use Heavy to break the shield. Dash or double jump around the Bulwark for rear hits. Double jump over Shield slam and Striker sweeps. MVP players use B5 cover against Gunners and Reversed Tide against pairs of Strikers.
- **Hints:** "Shield in front: parry its bash, use Heavy, or jump behind it." On reaching level 5: "Air attacks unlocked."
- **Rewards:** Target **31 + 10 clear = 41 → 299**. MVP **52 + 16 clear = 68 → 345**. Both reach **level 5 at 290** during S2 on the main path. If the player kills robots before that, jumping still avoids red sweeps; air attacks become available immediately at level 5.
- **Death respawn:** **CP-G1 (0, 0, 42)**. The player must cross G1 again. S1 stays cleared.
- **Fallbacks:** (−6, 0), (+6, 0), (0, +6).
- **Release:** Z 86–94 is a safe breather and the entrance to optional **O1**, worth **30 XP/scrap** once. O1 uses double jump. MVP continues directly to the printer at Z 106–122, **CP1 (0, 0, 110)**.

### 3.3 S3 — Upper Foundry deck: crossfire with air attacks (Target only)

- **Required abilities:** double jump. On the main path the player now also has level 5 air attacks.
- **Lesson:** combine double jump with aerial attacks while two Gunners alternate fire.
- **Target duration:** 55 s.

| Wave | Trigger | Enemy | Local (x, z) | XP/scrap |
|---|---|---|---|---:|
| 1 | Arena trigger | Striker A | (−4, +2) | 8 |
| 1 | Arena trigger | Gunner A | (−6, +8) | 10 |
| 2 | First wave-1 robot down | Striker B | (+4, +2) | 8 |
| 2 | First wave-1 robot down | Gunner B | (+6, +8) | 10 |

- **AI:** Striker A opens with Delayed cut. Gunner A opens with Twin shot; Gunner B uses Twin shot as well. Only one Gunner may hold an attack token at a time, so the player never faces two simultaneous firing lines. Striker B takes the right flank.
- **Counters:** parry Twin shots individually or break line of sight behind B5. Reflect into the shooting Gunner. Jump over red sweeps and use aerial attacks or plunge to land near a Gunner. Reversed Tide punishes two Strikers that line up.
- **Rewards:** **36 + 10 clear = 46 → 345**. No new level.
- **Death respawn:** **CP-G1 (0, 0, 42)**; cross G1 again. S1 and S2 stay cleared.
- **Fallbacks:** (−6, 0), (+6, 0), (0, +6).
- **Release:** Z 124–136 is combat-free, followed by the pre-boss printer and **CP1 (0, 0, 140)**.

**MVP:** the whole S3 section is removed, as in the greybox. Do not build substitute S3 enemies or triggers.

### 3.5 XP/scrap totals

| Fight | Target drops + clear | Target total | Target cumulative | MVP drops + clear | MVP total | MVP cumulative |
|---|---:|---:|---:|---:|---:|---:|
| Start | — | — | **218** | — | — | **218** |
| S1 | 30 + 10 | **40** | **258** | 44 + 15 | **59** | **277** |
| S2 | 31 + 10 | **41** | **299** | 52 + 16 | **68** | **345** |
| S3 | 36 + 10 | **46** | **345** | — | — | — |
| **Squads** | | **127** | | | **127** | |
| Slot 2 boss | | 100 | **445** | | 100 | **445** |

Optional O1 adds **30** once and is excluded above. These values match sector2-greybox-spec.md §3 and GDD §10.5.

## 4. Difficulty ramp and pacing (PROPOSED)

| Fight | Max attackers | Minimum gap | Tension | Release |
|---|---:|---|---|---|
| S1 | 2 | 45f (0.75 s) | Learn double jump against melee and Gunner fire | Walk to CP-G1, then cross G1 |
| S2 | Target wave 1: 1; otherwise 2 | 36f (0.60 s) | Bulwark introduction or larger MVP squad; level 5 unlock | Optional O1 breather |
| S3 Target | 2 | 30f (0.50 s) | Twin shots and air attacks | Quiet approach to CP1 printer and boss |

MVP ends its squad combat after S2 and goes directly through the breather to the printer.

Keep GDD HP and posture values. If median first-time fight durations are below half the targets, review spacing before changing stats. No Sector 1 optional stat multiplier is enabled.

## 5. Unity notes (PROPOSED)

- Reuse Sector 1-style EnemyData, EncounterData, SquadDirector and SquadTrigger from [sector1-encounters-spec.md](sector1-encounters-spec.md) §5. Store separate Target and MVP wave lists under squad IDs S2_S1, S2_S2 and S2_S3.
- Transform local spawn positions by the deck centre and heading. Add wave triggers for the HP condition used by wave 2 where specified.
- Reuse Sector 1 events for squad start, wave warning, spawn, telegraphs, parries, damage, breaks and deathblow. Add OnBulwarkGuardChanged(enemyId, broken) and, in Sector 3, OnCaptainAuraChanged(captainId, active, radius). Derive telegraph colors from the move's parryable flag.
- Make encounter triggers full deck width and extend them upward to +12 m so jumping or diving players activate them.
- On clear, remove remaining projectiles and tokens, open both barriers, fade out combat music and release lock-on.

### Current build at claude-mode 132d539

- BuildS2MvpS1 and BuildS2MvpS2 already contain the correct MVP compositions and X/Z positions, with clear bonuses **15** and **16**. Both currently spawn every robot in one wave; split them into the waves above.
- Gunners are placed **1 m** above the floor there (y = 1.9 versus 0.9). Put both Gunners on the floor, or add matching raised pads later if the greybox is revised.
- Triggers are **16 m** wide. Make S1 **18 m** and S2 **20 m**. Trigger centres Z 18 and 68 already match.
- Add Target compositions and Target S3.

## 6. Playtest checklist

- [ ] Clear every squad in MVP and Target; verify composition, spawn positions, waves and cover.
- [ ] Never exceed two attackers or one red attack at a time. White attacks are parryable; red attacks are not.
- [ ] Use each squad arena's traversal feature and confirm it cannot bypass a required gate.
- [ ] Verify drops, clear bonuses, cumulative XP and level unlocks.
- [ ] Die during wave 1 and wave 2; respawn at the stated checkpoint, keep XP and do not receive duplicate drops.
- [ ] Fall from an active arena; return safely inside it. Fall during a traversal gate; use that gate's existing recovery.
- [ ] Quit and continue after clearing; the squad stays cleared and its barriers stay open.

## 7. Changes and implementation notes for other documents

- No existing reward, composition, checkpoint or traversal gate changes.
- Proposed additions to sector2-greybox-spec.md: double-jump perches in §3, and the in-arena fall return in §2.1.

*Written with Grok Bot, Jan 1, 2027.*
