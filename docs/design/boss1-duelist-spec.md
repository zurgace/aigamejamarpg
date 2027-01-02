# Boss #1 — Sector 1 Duelist Build Spec

> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

> **GDD v0.6.1:** fixed boss order **Lian → Iris → Astra → Heptarch Engine**, with replacement chains in GDD §7.2. The hero starts with the minimal kit in GDD §4.7; dash strike, air attacks and other extra moves unlock through levels or boss steals (GDD §10.5). Robots still drop scrap.

> **Engine:** Unity URP. **Source:** GDD v0.5, especially §4, §6, §7, §8.1 and §13. If this spec and GDD v0.5 disagree, the GDD wins.
> **Values:** Unmarked numbers come from GDD v0.5. Values marked **proposed** are new implementation defaults. Whole tables or bullets marked **proposed** contain proposed values except where a value is identified as GDD.
> **Scope (v0.6.6):** this document defines **Lian's moveset** and the shared Sector 1 framework. Kaede uses [`boss-slot1-kaede.md`](boss-slot1-kaede.md) and `KaedeArchetype.asset`; Mireille uses [`boss-slot1-mireille.md`](boss-slot1-mireille.md) and `MireilleArchetype.asset`. The three girls share the arena, slot stats, rewards and controller framework, not one moveset. Pacing budget: 5.5 min for the Sector 1 boss, including learning and retries (GDD §11).

## 1. Modular framework

| Layer | Data | Shared by all Duelists? |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 1 | Yes: HP, segments, posture, scrap, slot traversal reward |
| Fighting style | `BossArchetypeData` → `BossMoveData[]` | No: separate assets for Lian (`DuelistArchetype`), Kaede (`KaedeArchetype`) and Mireille (`MireilleArchetype`); only telegraph color rules are shared |
| Girl presentation | `GirlData` | No: model, weapon mesh, palette, cosmetic VFX/audio, portraits, banter |

- Read the boss from the saved `RunLineup`. The lineup is rolled once at character selection from the seven girls not picked, filtered to Duelists. Retries and reloads keep the same girl.
- Per-girl data cannot change gameplay timings, hitboxes, damage or telegraph colors (GDD §7.1).
- Lian is a clearly adult former cavalry commander: crimson and bronze armored coat, long braid, crescent glaive. She fights **on foot**. The horse fight is cut; a mechanical horse entrance is stretch-only and must not be needed to build this encounter.
- Original design only. No gore: damage and shutdown show sparks, broken armor parts and dimming lights.

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **2** |
| HP per segment | **300** (Phase 1 and Phase 2). Nominal total 600; a deathblow removes whatever remains in the current segment |
| Posture max | **100** in both phases; fills toward a break |
| Posture regen | **6/s**, starting after **3.0 s (180f)** without gaining posture |
| Low-HP regen | **3/s** (×0.5) while current segment HP is **below 30%**, i.e. below 90 HP. At exactly 90 HP, still 6/s |
| Regen paused | For 3.0 s after any posture gain; never regenerates while Broken or ForcedBroken. **Proposed:** also paused during Deathblow, PhaseTransition, Intro and after player death |
| Posture break | 2.5 s (150f); timeout resets posture to 0 and grants 1.0 s (60f) armor |
| Forced break | At HP 0: clamp HP, cancel attack and hitboxes, set posture to 100, show deathblow prompt. **No timeout** |
| Movement speed (**proposed**) | Strafe/walk 3.0 m/s; approach run 6.5 m/s; turn rate 540°/s |
| Armor (**proposed definition**) | 1.0 s. No flinch and no 3-perfect stagger; posture gain is ignored. HP damage still applies, and reaching 0 HP still forces a break |

Player (base): 100 HP, 100 posture. Player posture recovers at 15/s after 1.5 s without gaining posture. At 100, the player is staggered for 1.2 s. The hit that causes the break deals its own HP damage normally. The next hit that deals HP damage gets +25%, consuming the vulnerability; a perfect or normal parry does not consume it. Unused vulnerability expires 2.0 s after the stagger ends. Ignore posture gain during stagger; posture resets to 0 when the 1.2 s stagger ends.

### Player posture by defense result

| Defense | Player HP | Player posture | Boss posture |
|---|---|---|---|
| Perfect parry | 0 damage; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0 damage; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard (hold Parry) | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 (**proposed**) |
| Red attack, any parry or guard | Full damage if the hitbox connects | 100% of attack posture | 0 |
| Successful dodge or jump | 0 | 0 | 0 |

**Proposed:** only dodge i-frames or leaving the hitbox avoids a red attack.

### Player damage reference (GDD)

| Player move | HP damage | Posture damage to boss |
|---|---|---|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy (Rising Cut) | 25 | 30 |
| Aerial light (each of 2) | 8 | 6 |
| Aerial plunge | 22 | 25 |
| Dash strike | 12 | 10 |
| Iaido Draw (stretch) | 35 | 40 |

Upgrades apply on top. Aerial parry is target tier (GDD §4.2 and §12) and disabled in MVP; gate it behind the existing feature flag and do not require it to finish this fight.

## 3. Timing and parry rules

- 60 gameplay frames = 1 s. All attack timings below are **game time**. Hitstop (light 0.04 s, heavy 0.07 s, perfect parry 0.10 s, normal parry 0.06 s) uses unscaled real time, excluding pause, and pauses gameplay time. Perfect and normal parry windows use scaled gameplay time.
- **Sequence (proposed):** each hit runs Startup → Active → Recovery. The next hit of a combo starts its Startup immediately after the previous hit's Active frames, so non-final hits have no separate recovery. Each hit damages the player at most once.
- **Perfect parry:** 0 ≤ elapsed ≤ 0.10 s after pressing Parry, frames 1–6.
- **Normal parry:** 0.10 < elapsed ≤ 0.20 s, frames 7–12.
- **Guard:** holding beyond 0.20 s. Releasing ends guard unless a parry window is still active (**proposed:** a tapped parry completes its window; guard requires holding).
- **Boundary:** `0 ≤ elapsed ≤ 0.10` = perfect; `0.10 < elapsed ≤ 0.20` = normal; `elapsed > 0.20` = guard if held. Exactly 0.10 s is perfect; exactly 0.20 s is normal.
- Parry covers a **140° frontal arc**. Attacks from behind cannot be parried.
- **Spam penalty:** each press within 0.30 s of the previous press, including exactly 0.30 s, shortens the total window opened by that repeated press by 30%, minimum 0.08 s. The window recovers after 0.60 s without pressing. A press more than 0.30 s but less than 0.60 s after the previous one keeps the existing penalty without adding another. These timers use scaled gameplay time.
  - Total window: 0.20 → 0.14 → 0.098 → 0.08 s.
  - Scale both sub-windows by the same factor, keeping perfect at half of the total. At the minimum, perfect is 0–0.04 s (inclusive) and normal is >0.04–0.08 s.
- **Telegraphs:** white = parryable, red = unparryable, must dodge or jump. White telegraphs need at least **0.33 s** and red telegraphs at least **0.80 s** before impact (GDD §4.2). All attacks below show their color from the first frame. **Closed (v0.6.7):** the red **Low spinning sweep** now has **0.80 s (48f)**, as decided. Unity is changing the code.
- **Proposed cue design:** white flash plays 12f (0.20 s) before impact on every white hit; red uses a triangular warning icon and a low alarm, white uses a diamond icon and a bright chime. Add an edge-of-screen indicator if the boss is off-screen.
- Girl-colored trails are separate from telegraphs and never replace them.

## 4. Lian's attack table

**This table is Lian's kit.** Kaede's and Mireille's attacks are in [`boss-slot1-kaede.md`](boss-slot1-kaede.md) §4 and [`boss-slot1-mireille.md`](boss-slot1-mireille.md) §4. Use this table for either substitute only as an interim placeholder if her own kit is missing.

HP damage, player posture and base tells come from GDD §8.1. The dash charge startup is also GDD (0.8 s). Parry windows are GDD. **All other timing, audio cues, ranges, shapes, follow-ups and boss posture values in this table are proposed.** The GDD colors only the dash charge explicitly; **proposed:** blade combo and thrust flurry are white, and low spinning sweep and leaping overhead cut are red, matching their listed responses.

Player posture is calculated from GDD percentages. Boss posture uses the same base value as player posture, except the final thrust (**proposed** 24 base) to give it the GDD's "big posture" payoff.

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | Perfect and normal parry windows | Correct response | HP damage | Posture damage | Range | Combo follow-up |
|---|---|---|---|---|---|---|---|---|---|
| **Blade combo 1** — horizontal slash | 1, 2 | **White.** Blade raised to her right side; white glint on blade; bright rising chime. | S: 36f (0.60 s)<br>A: 6f (0.10 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Forward step 1.0 m; 110° arc, 3.2 m | → Blade combo 2 |
| **Blade combo 2** — reverse slash | 1 | **White.** Blade sweeps back across her body; second white flash; chime. | S: 24f (0.40 s)<br>A: 6f (0.10 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry again (fresh press) | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Forward step 0.8 m; 120° arc, 3.2 m | → Blade combo 3 |
| **Blade combo 2** — reverse slash | 2 | Same as Phase 1. | S: 21f (0.35 s)<br>A: 6f (0.10 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry again (fresh press) | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Forward step 0.8 m; 120° arc, 3.2 m | → Blade combo 3 |
| **Blade combo 3** — delayed cut | 1 | **White.** Lowers into a hold with blade cocked back, then a sharp white flash just before the cut; long rising tone. | S: 48f (0.80 s)<br>A: 8f (0.13 s)<br>R: 48f (0.80 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Wait, then parry; slowest hit, best for perfect parry | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Forward step 1.2 m; 120° arc, 3.4 m | None; end string |
| **Blade combo 3** — delayed cut | 2 | Same as Phase 1. | S: 45f (0.75 s)<br>A: 8f (0.13 s)<br>R: 48f (0.80 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Wait, then parry | 12 | **Player:** perfect 0; normal 5; guard 12; hit 20<br>**Boss:** perfect 30; normal 20; guard/hit 0 | Forward step 1.2 m; 120° arc, 3.4 m | 25% link roll: Low spinning sweep or Dash charge (§5.3); otherwise end |
| **Dash charge** | 1, 2 | **Red.** Low stance, weapon tip glows red; red lane on floor; low two-note alarm. Lasts 0.8 s (GDD). | S: 48f (0.80 s)<br>A: 18f (0.30 s)<br>R: 54f (0.90 s) | None | Dodge sideways, or jump | 25 | **Player:** hit 35<br>**Boss:** 0 | Charge up to 10 m; hitbox 1.8 m wide, 1.0 m high | None |
| **Low spinning sweep** | 1, 2 | **Red.** Weapon lowered to ground level; red ring on floor; low alarm plus scraping sound. | S: **48f (0.80 s)**<br>A: 12f (0.20 s)<br>R: 45f (0.75 s) | None | Jump | 18 | **Player:** hit 25<br>**Boss:** 0 | 360°, radius 4.0 m; hitbox height 0–0.6 m | None |
| **Thrust flurry 1–4** | 2 | **White.** Weapon pulled back, tip glows white; white flash and short chime before each thrust. | Hit 1: 42f / 0.70 s<br>Hits 2–4: 20f / 0.33 s each<br>Active: 4f / 0.07 s each<br>Recovery: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry each thrust to the rhythm | 8 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Boss:** perfect 18; normal 12; guard/hit 0 | Thrust line 3.6 m long, 1.2 m wide; step 0.5 m per hit | → next thrust; after hit 4 → hit 5 |
| **Thrust flurry 5** — final thrust | 2 | **White.** Back foot plants, blade pulls further back and holds; bright white flash; longer rising tone. | S: 48f (0.80 s)<br>A: 6f (0.10 s)<br>R: 60f (1.00 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Wait, then perfect parry | 8 | **Player:** perfect 0; normal 3; guard 7.2; hit 12<br>**Boss:** perfect 36; normal 24; guard/hit 0 | Step 1.5 m; thrust line 4.0 m long, 1.2 m wide | None; end string |
| **Leaping overhead cut** | 2 | **Red.** Crouches, jumps high; red outline and dark landing shadow inside a red circle; low alarm. | S: 54f (0.90 s)<br>A: 8f (0.13 s)<br>R: 66f (1.10 s) | None | Dodge away from the shadow | 22 | **Player:** hit 30<br>**Boss:** 0 | Leap up to 9 m; landing radius 3.0 m | None |

### Tracking and movement during attacks (**proposed**)

- During startup, the boss turns toward the player until the last **12f (0.20 s)** before the active frames, except the leaps and charges noted below. After lock, direction is fixed.
- Combo follow-up hits track only up to 45° per hit during their startup, then lock for the final 6f (0.10 s).
- **Dash charge:** lane follows the player for the first 30f, then locks for the final 18f (0.30 s). She travels along that lane during the 18 active frames, stopping at the arena boundary. A player whose feet are above 1.0 m clears the charge.
- **Low spinning sweep:** warning and startup are **0.80 s (48f)** in both phases (**decided**, v0.6.7); active 12f and recovery 45f are unchanged. Hitbox is 0–0.6 m high. Player jump height is 2.2 m. Use a visible gap under the blade so the jump reads clearly.
- **Leaping overhead cut:** 0–12f crouch; 12–54f airborne; landing shadow follows the player until frame 30, then locks for the final 24f (0.40 s). If already in the air when a break occurs, the boss drops immediately to the NavMesh at a safe point below (**proposed**: 0.15 s, no damage) and the forced-break prompt is available right away.
- **Gap between combo impacts:** Blade 1→2 is 30f (0.50 s) in Phase 1 and 27f (0.45 s) in Phase 2. Thrust hits are 24f (0.40 s) apart early in the flurry. These exceed the 0.30 s spam threshold when the player parries close to each impact.
- Dodge (GDD): 5.0 m in 0.18 s, cooldown 0.45 s starting at dash start, i-frames 0.00–0.20 s (protection continues for 0.02 s after dash movement ends at 0.18 s).

### Perfect-parry recoil inside combos (**proposed resolution**)

The boss starts these reactions and applies parry posture only by listening to `OnParryResolved`.

- GDD §4.2 gives every perfect parry a 0.4 s (24f) attacker recoil. GDD §8.1 asks the player to parry each hit of a string. To satisfy both:
  - **Non-final hit:** close that hit's hitbox immediately. Play the 0.4 s recoil on an upper-body layer while the legs and root begin the next hit. The next hit still starts on its listed schedule.
  - **Final or single hit:** enter Recoil for 0.4 s. This counts as the first 0.4 s of recovery; the remaining recovery follows, so total recovery does not change.
  - **Third consecutive perfect parry:** overrides both and causes the stagger in §6.2.

<!-- posture-matrix:start -->

### 4.1 Posture damage matrix — player and Boss #1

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

**Audio and Unity (proposed):** emit `OnBossPostureChanged` with the resulting posture and maximum after every nonzero change. Enemy attacks contacting the player play their contact audio and VFX only from `OnParryResolved` (§10.3). Use distinct sounds for a clean player hit, a blocked player hit, a normal parry, a perfect parry, a player guard, a hit on the player, and a posture break. If the boss blocks, play only the boss-block sound; if an attack is avoided, play no posture-impact sound. Store these values as per-move and per-hit data in each girl's archetype; the values here are Lian's.

<!-- posture-matrix:end -->

## 5. AI behavior (**proposed**)

### 5.1 Spacing

Distance is measured horizontally between the centers of the two character roots.

| Band | Distance | Behavior |
|---|---|---|
| Close | 0–1.5 m | Strafe or backstep; can attack normally |
| Preferred | 1.5–3.0 m | Strafe around the player, face them, choose attacks |
| Mid | 3.0–6.0 m | Walk in, or use a gap-closing attack |
| Far | 6.0 m+ | Run toward the player, or use Dash charge / Leaping overhead cut |

- Strafe for a short neutral interval before each attack: **Phase 1: 48f (0.80 s); Phase 2: 30f (0.50 s)**. If no attack is valid, keep repositioning and recheck every 10f.
- Reverse strafe direction every 1.0–2.0 s. Near the arena edge (within 2 m), strafe toward the center.
- First attack of each phase: if the player is within 3.5 m, use **Blade combo**; otherwise approach until it is valid. This gives a readable white opener.
- The Duelist summons no adds.

### 5.2 Selection weights and cooldowns

Weights are relative. Filter out moves that are on cooldown, out of range, or unavailable in the current phase, then roll among the rest. Cooldown starts when the move ends or is interrupted.

| Move | Selection range | Phase 1 weight | Phase 2 weight | Cooldown |
|---|---|---|---|---|
| Blade combo | 0–3.5 m | 50 | 30 | Phase 1: 1.5 s; Phase 2: 1.0 s |
| Dash charge | 4.0–10.0 m | 30 | 25 | 5.0 s |
| Low spinning sweep | 0–3.0 m | 20 | 15 | 4.0 s |
| Thrust flurry | 0–4.0 m | 0 | 25 | 4.0 s |
| Leaping overhead cut | 3.5–9.0 m | 0 | 20 | 6.0 s |

- Do not use the same move more than twice in a row, unless it is the only valid move.
- Use a combat RNG separate from the lineup RNG.
- Phase 2 speed-up comes from the shorter neutral interval, shorter blade cooldown and shorter blade combo startups. Damage, posture damage and parry windows stay the same. Dash charge remains 0.8 s.

### 5.3 Linking moves in Phase 2

- After Blade combo hit 3, if the player did not perfect-parry that hit, roll **25%** to link instead of playing the full recovery.
- After 12f (0.20 s) of recovery, choose Low spinning sweep if the player is within 3.0 m, or Dash charge if the player is 4.0–10.0 m away, provided the chosen move is off cooldown. Otherwise finish normal recovery.
- The linked move plays its **full red startup**. No link can start another link.
- A perfect parry on the final hit, any stagger, or any break cancels the link.

### 5.4 Punish windows

| Opportunity | Safe punish time | Notes |
|---|---|---|
| Blade combo ends | 48f / 0.80 s | After hit 3, unless linked in Phase 2 |
| Low spinning sweep ends | 45f / 0.75 s | |
| Dash charge ends | 54f / 0.90 s | |
| Thrust flurry ends | 60f / 1.00 s | |
| Leaping overhead cut ends | 66f / 1.10 s | Longest recovery |
| 3-perfect stagger | 90f / 1.50 s (GDD) | Free hits |
| Posture break | 150f / 2.50 s (GDD) | Deathblow available |
| Forced break | Until deathblow (GDD) | Deathblow available |

- Player attacks do **not** interrupt an active boss move or its recovery, except when they cause a posture break or HP 0. Show a small additive flinch and play hit feedback only.
- Dash charge and leaping overhead cut leave her exposed; do not let her cancel recovery into another attack.

### 5.5 Anti-turtle

- **Guarding:** if the player holds guard continuously for **1.5 s** and is within 6 m, queue a red punish. Use **Low spinning sweep** within 3.0 m; between 3.0 and 6.0 m, approach and use the sweep, or use **Dash charge** if the player is at least 4.0 m away.
- **Passive distancing:** if the player stays beyond 8 m for **3.0 s** without the boss landing or attempting a long-range attack, queue Dash charge (if within 10 m; Leaping overhead cut within 9 m in Phase 2). Beyond 10 m, run toward the player.
- Anti-turtle attacks never interrupt the boss's current move or a punish/stagger/break window. They take priority at the next selection point and reuse existing red moves, so no new attack animation is needed.
- Anti-turtle cooldown: **6.0 s**. It may bypass the selected move's own cooldown. Always show the full red telegraph.
- Guarding also drains the player's posture normally; the anti-turtle rule adds pressure before that.

## 6. Phases and stagger

### 6.1 Phase trigger

- The fight starts in Phase 1. **Phase 2 starts only after a deathblow removes segment 1**, whether that deathblow came from a posture break or from reaching 0 HP.
- Reaching 0 HP alone does not change phase.
- Phase 2 enables Thrust flurry, Leaping overhead cut, faster chaining and stronger personal VFX.

### 6.2 Three perfect parries in a row

- **3 perfect parries in a row → stagger for 1.5 s (90f), free hits** (GDD).
- **Proposed counting rules:**
  - Count consecutive perfect parries across moves and across the gap between moves.
  - A normal parry, guard or received hit resets the count to 0.
  - Successfully dodging or jumping over an attack, or an attack that misses, leaves the count unchanged.
  - Reset to 0 when the stagger starts, on any break, on phase change and on retry.
  - Apply posture damage first. If that same parry fills posture to 100, enter Broken instead of the normal stagger.
  - During armor, perfect parries still protect the player and give Focus, but do not add to the count.
- Stagger cancels remaining hits and disables boss hitboxes. It is not itself a deathblow opening. If player damage during the stagger fills posture or reduces HP to 0, convert to the corresponding break.

### 6.3 Phase transition event

Boss #1 music is **180 BPM, 4/4**: one beat = 1/3 s ≈ 0.333 s, and **one bar = 4 × 60 / 180 = 4/3 s ≈ 1.333 s**. **2.67 s is two bars** (exactly 8/3 s) and **5.33 s is four bars** (exactly 16/3 s). Store the exact fractions; do not accumulate rounded values. At 60 FPS these are exactly 160 and 320 frames.

| Item | Behavior |
|---|---|
| Duration | **2.67 s total (exactly 8/3 s, 160f, 2 bars)**, measured from the **start of the non-final deathblow** to the start of Phase 2. This trims the former 2.9 s total. The deathblow and its lock take 0–0.90 s (plus its 0.12 s hit-stop); the **PhaseTransition Timeline is the remaining portion, ending at 2.67 s** |
| Clock | Drive intro and non-final deathblow/phase-transition sequences from a start time on the music clock, paused only by the pause menu. The 0.12 s deathblow hit-stop still freezes the characters at impact; keep the deathblow animation and lock at its own 0.90 s of animation time, then absorb that 0.12 s into the following phase-transition animation so Phase 2 still starts on the scheduled downbeat. The phase-transition animation therefore lasts about **1.65 s** with the standard hit-stop (1.77 s if no hit-stop occurs). Music stays at pitch 1 during hit-stop. |
| Invulnerability | **Invulnerable for the whole 2.67 s**, covering the deathblow and the transition, for both fighters. No boss hitboxes. Ends when Phase 2 starts |
| Action (**proposed**) | Boss hops back 2.5 m toward the arena center, resets her stance and raises her weapon. Both fighters' damage is disabled; the player can move but cannot attack |
| Banter slot | `phaseChange`. Lian: **"Keep your guard up. I won't ask twice."** Subtitle and portrait from the active girl's `GirlData` |
| Arena change (**proposed**) | No new hazards and no geometry change. Perimeter lights switch to a brighter pulse; boss cosmetic VFX intensify. No Titan growth in Sector 1 |
| Reset | Posture 0; segment 2 filled to 300 HP; perfect-parry counter 0; cooldowns cleared (**proposed** for counters and cooldowns) |
| Music (**proposed**) | At the start of the non-final deathblow, begin a new two-bar transition section and fade out Phase 1 over one beat. The deathblow sting still plays immediately on `OnDeathblowImpact`. At 2.67 s, start Phase 2 music at its bar 1. Cancel the scheduled start on encounter reset |
| End | At **2.67 s**, on the next two-bar downbeat: enable Phase 2, fire `OnPhaseChanged`, and start **1.0 s armor** (GDD), ending at **3.67 s**. Then neutral spacing and the Phase 2 opener |

## 7. Intro, deathblow and defeat

### 7.1 Intro (**proposed** staging)

1. Player crosses the boss gate after the printer checkpoint. The gate closes, squad combat is disabled in the arena, and the encounter initializes from the saved lineup.
2. Place the player at the entrance marker and Lian at the boss marker, **8 m apart**.
3. On the first encounter, fade Sector 1 music out until its next downbeat (180 BPM; at most 1.33 s, outside the intro Timeline). On that downbeat, start the Duelist intro music and the shared intro Timeline together, bound to the active girl. **First-encounter Timeline: 5.33 s (exactly 16/3 s, 320f, 4 bars at 180 BPM).**
   - **0–2.67 s (bars 1–2):** Lian walks forward on foot and plants the glaive.
   - **2.67 s (exactly 8/3 s, downbeat of bar 3):** fire `OnBossNameplate` and slam the nameplate onto the screen: **Lian — Sector 1**.
   - **2.67–5.33 s (bars 3–4):** Lian salutes by holding the glaive upright.
4. Play `bossIntro`: **"You came all this way for {chosen}. Show me your discipline."** If the subtitle is still displayed when control returns, let it continue over gameplay.
5. Blend to the lock-on Cinemachine camera over the last **0.4 s** of the Timeline (first intro: 4.93–5.33 s; retry: 2.27–2.67 s). At the end, on the downbeat, enable combat, start Phase 1 music and face both fighters toward each other.
6. The first intro is skippable only after the first viewing. On **retry**, play a shortened **2.67 s (exactly 8/3 s, 160f, 2 bars)** Timeline with the 2-bar intro sting, without repeating the line. Show the nameplate at the start of this short version (**proposed**). It becomes **skippable after the first 0.5 s**. Skipping places both fighters in their final poses and starts Phase 1 music and combat immediately, once, with a direct cut to the lock-on camera.
7. Both fighters take no damage during the intro: **5.33 s** for the first encounter and **2.67 s** for a retry. A permitted skip ends this protection when combat starts.
8. Intro Timelines use the pause-aware music clock, unaffected by hit-stop. Pause the music and Timeline together.
9. **Audio follow-up:** reuse the existing 2-bar intro sting for retries. Audio needs a **4-bar** version for the first encounter, with an accent on the nameplate slam at 2.67 s and a drum fill into Phase 1 at 5.33 s.
10. **Stretch only:** Lian may ride in on a mechanical horse and dismount. The fight itself still starts on foot. Default build uses the walking intro for every Duelist.

### 7.2 Break and deathblow

1. **Trigger.**
   - **Posture break:** posture reaches 100 while HP > 0. Boss cancels her attack, disables hitboxes and enters **Broken for 2.5 s**. HP damage during this state still counts. If the player deals no deathblow before time runs out, she recovers, posture resets to 0 and she gains 1.0 s armor.
   - **Forced break:** any non-deathblow damage that reduces HP to 0 clamps HP at 0, cancels the current attack and hitboxes, sets posture to 100 and enters **ForcedBroken**. This includes damage during a normal break: convert immediately to ForcedBroken. She takes no further damage and cannot recover. **The prompt never expires.**
2. **Prompt.** Show Deathblow input (**E** / RB / R1).
   - Normal break: available within **2.2 m**.
   - Forced break: prompt is visible across the arena. Within **6.0 m**, pressing Deathblow dashes the hero to her. Beyond 6.0 m, an on-screen marker points toward her.
   - **Proposed:** normal-break prompt shows a draining ring; forced-break prompt has no timer.
3. **Input.** Only a **fresh Deathblow press** after the prompt appears triggers it. Discard buffered or held input from before the break. If the player is dead, do not accept a deathblow.
4. **Start.** Enter Deathblow. Lock the segment index, disable all combat hitboxes and make the hero invulnerable. Total duration **0.9 s (54f)**, including the approach dash. Both player and boss stay locked until this ends. For a non-final deathblow, also start the 2.67 s music-synced sequence in §6.3.
5. **Cinematic (proposed staging).** Play the shared deathblow PlayableDirector, binding hero and active girl at runtime.
   - **0–0.12 s (0–7.2f):** hero aligns to a point in front of the boss; for a forced break, this is the **player's approach dash**. [`player-controller-tuning.md`](player-controller-tuning.md) §7.4 owns this movement: `deathblowApproachTime` = **0.12 s** and `deathblowStandDistance` = **1.0 m**. Use a short trail.
   - **0.12–0.40 s (7.2–24f):** side-angle Cinemachine shot. At **24f (0.40 s)**, the hero's `OnDeathblowImpact` animation event fires the cut through the boss's armor lock, with white-gold flash and sparks.
   - **24–42f (0.40–0.70 s):** hero passes beside the boss; she buckles.
   - **42–54f (0.70–0.90 s):** hero sheathes; blend back to gameplay camera.
   - Use a low, stable camera with no more than one small Cinemachine Impulse at impact. Respect the game's camera-shake setting if present.
6. **Remove segment.** The cut applies at **0.40 s (frame 24)**, the impact frame, through the hero's animation event `OnDeathblowImpact`. That event removes the HP segment (or kills the squad robot) exactly once and fires the 0.12 s hit-stop, camera shake and audio sting together. The animation continues from 0.40 s to **0.90 s (frame 54)** as follow-through and recovery. Player and target stay locked until 0.90 s. Ending the animation only releases the lock; it must not apply the cut. The prototype's call to `ReceiveDeathblow()` at 0.90 s must move to this impact event. Only the hero's clip carries this animation event; the encounter controller forwards it once with the locked segment and `isFinal`. Do not apply damage math to kill her.
   - Do not remove the segment or replay impact effects at 0.90 s.
   - **Segment 1:** play PhaseTransition (§6.3) after the deathblow ends.
   - **Segment 2:** play the final defeat sequence below.
7. **Final kill.** Only a deathblow on the final segment can lead to Shutdown. Direct damage, reflected projectiles, Focus moves, hazards and falls only reduce HP to 0 and force a break.

**Same-frame resolution (proposed):** if a player hit brings both posture to max and HP to 0, use ForcedBroken. If the player and boss reach 0 HP in the same tick, process the boss's hit on the player first; if the player dies, the encounter ends in player death.

### 7.3 Defeat and gear (**proposed** staging)

1. Final deathblow moves the boss to **Shutdown**. Disable AI and all hitboxes. Shut down any remaining hostile effects.
2. **v0.6.0:** after the final deathblow lock ends at **0.90 s**, play the **2.5 s** gear-tear beat in GDD §2.2, which replaces the previous 2.5 s defeat Timeline. Armor lights dim. Afterwards she is in her full-coverage plug suit with her signature gear removed (GDD §2.3) and kneels. No gore.
3. Play `defeat`: **"Go on. But ask her how she knew you'd win."**
4. **v0.6.0:** award the following rewards once through the GDD §2.2 gear-tear timeline (0.90 s tear, 1.30 s acquisition), without spawning a second collectable. The previous fallback spawn point was 1.5 m in front of her, clamped inside the arena:
   - **v0.6.1:** refit the defeated girl's gear onto the hero immediately → **double jump + her signature ability**: Lian **Command Sweep**, Kaede **Foldstep Draw**, or Mireille **Second Step**. No printing cost. Label: **"Salvaged from {girl}"**.
   - **80 XP/scrap**.
5. **Proposed collection:** auto-collect rewards when the defeat sequence ends, so the player cannot leave without them. Write `claimed_gear` and scrap to run state idempotently.
6. Open the exit to the post-boss printer and create the post-boss checkpoint. Restore time scale and gameplay camera. Then show the shared operator comm and the chosen girl's foreshadowing message (GDD §6.3).

**v0.6.0 events (PROPOSED):** `OnBossGearTearStarted(bossId, gearId)`, `OnBossGearTear(bossId, gearId)` at the tear frame, `OnBossStrippedState(bossId, stripped)`, `OnBossGearAcquired(bossId, gearId)` and `OnBossGearTearEnded(bossId, skipped)`. Timings, skipping and framing follow GDD §2.2. The gear-tear beat never runs after a non-final deathblow.

### 7.4 Player death and retry

- Respawn at the **boss gate checkpoint**. Keep scrap.
- Reset the boss completely: both segments 300 HP, posture 0, Phase 1, same girl, no rewards. **Proposed:** clear all AI counters, cooldowns, telegraphs and time effects. Restore her normal fight outfit and signature gear.

## 8. Arena requirements (**proposed**)

Used by the Sector 1 layout spec as the interface at the end of Skybridge Causeway.

| Item | Requirement |
|---|---|
| Layout | Open circular platform, **24 m diameter** (12 m radius), flat floor. Keep the inner 20 m free of obstacles |
| Entries | Entrance from the Skybridge Causeway boss gate; exit on the opposite side, opening after defeat. Player start marker 6 m inside the entrance; boss start marker at center or 8 m from the player |
| Edges | Visual low rail plus invisible collision wall, 4 m high. No pit falls during this fight |
| Hazards | **None.** No damaging floor, traffic or adds. Floating buildings and city traffic remain distant background |
| Cover | A few nonblocking decorative pylons on the outer 2 m rim only; they must not hide telegraphs |
| Wall-run | Not required. If the perimeter allows wall-running, keep the floor fully reachable |
| Traversal | Enough open space for several 5 m player dashes and a 10 m boss charge |
| Lighting | Neutral cool floor so white and red telegraphs and the landing shadow are readable. Avoid strong emissive red floor decoration |
| Camera | Third-person orbit, **4.5 m** behind, with collision pull-in; lock-on releases beyond **25 m** (GDD). Base FOV 70. Use a shared Cinemachine Target Group during deathblows |
| Camera clearance | Keep cutscene camera positions inside the arena; choose the side with more free space. No ceiling required; if there is one, leave at least 8 m clearance |
| Reset | Encounter controller resets gate, boss, pickups and camera on retry |

## 9. Animation list (**proposed**)

Lian's clips use the shared adult humanoid rig and a two-handed glaive grip. Author attacks with separate timing segments or let the runtime warp each segment to move data. Counts are planning estimates.

| Shared Duelist group | Clips | Count |
|---|---|---|
| Locomotion | Combat idle, forward walk, backward walk, strafe left, strafe right, run, backstep | 7 |
| Intro | Walk-in is shared locomotion; intro salute. Reuse for the 5.33 s first intro and 2.67 s retry intro | 1 |
| Blade combo | Hit 1, hit 2, hit 3 (each includes its startup; hit 3 includes recovery) | 3 |
| Dash charge | Startup, charge loop, recovery | 3 |
| Low spinning sweep | Full move | 1 |
| Thrust flurry | Startup, repeated thrust (hits 1–4), final thrust + recovery | 3 |
| Leaping overhead cut | Crouch/jump, air loop, landing + recovery | 3 |
| Reactions | Perfect-parry recoil, additive hit flinch, 3-perfect stagger | 3 |
| Breaks | Break enter, broken loop, recover from break | 3 |
| Deathblow and phases | Non-final deathblow victim, final deathblow victim (both 0.90 s), phase transition (fits the remainder of the 2.67 s sequence) | 3 |
| Defeat | Kneel and power down, shutdown loop | 2 |
| **Shared Duelist total** | | **32** |
| Hero paired clips | Deathblow with approach, shared across Duelists; 0.90 s, approach ends at 0.12 s, `OnDeathblowImpact` at 0.40 s | 1 |

| Lian-specific | Clips / assets | Count |
|---|---|---|
| Default intro override | Formal upright glaive salute; replaces shared intro salute | 1 |
| Default phase override | Glaive flourish before raising guard; same duration as the PhaseTransition Timeline (§6.3) | 1 |
| Facial poses | Stern/determined expression, defeated expression | 2 |
| **Lian gameplay-build total** | | **4** |
| Stretch horse entrance, separate | Lian ride-in, Lian dismount; horse run, horse stop, horse leave. Estimate only | 5 |

- **Animation budget:** 32 shared Duelist clips + 1 hero clip + 4 Lian-specific clips/poses = **37**. Add 5 only if the stretch horse entrance is built.
- **MVP cut:** drop both Lian-specific body animations and use the shared ones; drop backward walk and one strafe (mirror the other), or use a reduced blend tree. Facial poses can be blend shapes.
- Lian props: crescent glaive fitted to the shared hand socket, plus crimson/bronze cosmetic trails and sparks. Kaede and Mireille may reuse shared locomotion and reactions, but use their own weapons and attack clips: Kaede's curved blade and Mireille's slender rapier.
- Keep braids and coat tails as secondary motion. Check that they do not cover the weapon tip during telegraphs.

## 10. Unity implementation notes

### 10.1 ScriptableObjects (**proposed** fields; asset types follow GDD §13)

| Asset | Fields |
|---|---|
| `CombatTuning` | Existing parry windows, spam settings, posture fractions, regen delays, deathblow ranges and durations. Read these; do not duplicate them per move |
| `SectorData` | `archetype`, `healthSegments = 2`, `hpPerSegment = 300`, `posturePerPhase = [100,100]`, `scrap = 80`, `slotReward = DoubleJump`, plus `GirlData.stolenAbility`, `arenaScene` |
| `BossArchetypeData` | `animatorController`, `moves: BossMoveData[]`, `phases: BossPhaseData[]`, movement speeds, spacing bands, anti-turtle settings, `perfectParryStaggerCount = 3`, `perfectParryStaggerSeconds = 1.5`, intro Timelines (first 16/3 s, retry 8/3 s)/deathblow (0.90 s)/transition (ends 8/3 s after non-final deathblow starts)/defeat Timelines |
| `BossPhaseData` | Phase index, neutral interval frames, selection entries `{move, weight, minRange, maxRange, cooldownSeconds}`, cosmetic intensity |
| `BossMoveData` | `id`, `animatorState`, `hits: BossHitData[]`, `linkRules`, tracking lock settings |
| `BossHitData` | `startupFrames`, `startupFramesPhase2`, `activeFrames`, `recoveryFrames`, `parryable`, `damage`, `playerPosture`, `bossPosture`, hitbox shape/dimensions, forward displacement, telegraph SFX, VFX id |
| `GirlData` | `id`, `order`, display name, `style`, character prefab, weapon prefab, `weaponSocket`, palette, cosmetic trail/VFX, cosmetic audio, portraits, `kidnapping`, `bossIntro`, `phaseChange`, `defeat`, `finalOperator`, optional Animator Override Controller, optional stretch intro disabled by default |

- Derive telegraph color from `parryable`: true → white, false → red.
- Runtime boss instance stores current HP, posture, segment, phase, state, counters and cooldowns. Never write runtime state into ScriptableObjects.
- On spawn, attach the weapon, apply the palette with a MaterialPropertyBlock, and keep telegraph materials on a separate renderer or shader channel so girl tints cannot recolor them.
- **Validation (Editor):** every red startup ≥ 30f; every phase has at least one white and one red attack; move data matches for all Duelist girls; only final deathblow can shut down the boss.

### 10.2 State machine

| State | Enter / exit |
|---|---|
| Dormant | Waiting for gate trigger → Intro |
| Intro | Timeline ends or is skipped → Idle |
| Idle | Neutral interval and strafing → Approach or Telegraph |
| Approach | Move into range → Idle or Telegraph |
| Telegraph | Startup; show telegraph → Attack; break → Broken / ForcedBroken |
| Attack | Active hitboxes → next hit's Telegraph, or Recovery / Recoil |
| Recoil | 0.4 s after perfect parry on a final hit → remaining Recovery → Idle |
| Recovery | Punish window → Idle, or one Phase 2 link → Telegraph |
| Staggered | 1.5 s after 3 perfect parries → Idle |
| Broken | Posture break; deathblow → Deathblow; HP 0 → ForcedBroken; timeout → Approach with armor |
| ForcedBroken | HP 0; only exit is Deathblow (or encounter reset on player death) |
| Deathblow | Lock both fighters; resolve segment once on `OnDeathblowImpact` at 0.40 s; unlock at 0.90 s → PhaseTransition or Shutdown |
| PhaseTransition | Invulnerable until 2.67 s after the non-final deathblow started → Idle with 1.0 s armor |
| Shutdown | Final segment removed; terminal |

- Implement as a C# state machine driving Animator states.
- **Single timing authority (proposed):** the combat clock in fixed 60 Hz steps opens and closes hitboxes from move data. Animation Events trigger cosmetic cues only, **except the hero's `OnDeathblowImpact`**, which applies the deathblow at 0.40 s (§7.2). Use swept hit tests for Dash charge.
- Breaks take priority over every combat state. Transition and deathblow states ignore incoming damage.
- Reset: destroy/disable telegraphs and restore time through the central `TimeController`.

### 10.3 Events for audio, VFX, UI and camera (**proposed**)

| Event | Payload | Hook up |
|---|---|---|
| `OnBossIntroStarted` | girl id, isRetry | Music start, intro subtitle on first encounter; retry nameplate |
| `OnBossNameplate` | girl id | First-intro nameplate slam at 2.67 s, downbeat of bar 3 |
| `OnBossCombatStarted` | phase | Lock-on, HUD health and posture |
| `OnTelegraphStarted` | move id, hit index, white/red, duration | White or red overlay, floor decal, chime or alarm, off-screen indicator |
| `OnTelegraphFlash` | hit index | Pre-impact flash |
| `OnHitboxChanged` | hit index, enabled | Weapon trail, swing audio; disable on break |
| `OnParryResolved` | `result: Perfect, Normal, Guard or Hit`, attacker, defender, attackId | Emitted only by the player-side `ParryResolver`. Boss and player reactions; sole source for contact impact VFX, parry ring, hitstop, camera impulse and contact audio |
| `OnBossParried` | attacker, defender, attackId | Optional internal, non-audio reaction hook, derived only from a `Perfect` or `Normal` `OnParryResolved`. Boss reacts directly to `OnParryResolved` by default. Audio and VFX must not subscribe here |
| `OnBossHealthChanged` | segment, HP | HUD |
| `OnBossPostureChanged` | posture, max | HUD |
| `OnPerfectParryCountChanged` | count | Optional subtle HUD pips |
| `OnBossStaggered` | duration | Stagger audio and sparks |
| `OnBossBroken` | normal or forced | Break flash, deathblow prompt, marker |
| `OnBossRecovered` | armor duration | Hide prompt, armor shimmer |
| `OnDeathblowStarted` | segment, forced | Timeline, hide prompt |
| `OnDeathblowImpact` | segment, isFinal | Hero animation event at **0.40 s (frame 24)**. Remove segment once; hit-stop, flash, sparks, deathblow audio sting, Cinemachine Impulse |
| `OnPhaseTransitionStarted` | upcoming phase | Fires when PhaseTransition begins after the deathblow lock: transition subtitle, intensified girl VFX |
| `OnPhaseChanged` | new phase | Fires at the **end** of the transition, 2.67 s after the non-final deathblow started: Phase 2 HUD; music already scheduled for this downbeat |
| `OnBossShutdown` | girl id | Dimming lights and shutdown audio; the defeat subtitle now plays at 1.80 s in the gear-tear beat (GDD §2.2) |
| `OnBossRewardsGranted` | mobility core, scrap | Pickup VFX and UI |
| `OnEncounterReset` | reason | Stop all boss audio/VFX and cinematics |

- **Single contact authority:** a player-side `ParryResolver` decides the result of every parry, guard or hit contact between an enemy attack and the player, and fires a single `OnParryResolved(result: Perfect|Normal|Guard|Hit, attacker, defender, attackId)` event per contact. `attacker` is the boss or enemy (the shooter for a projectile), `defender` is the player, and `attackId` identifies the individual hit. The resolver first applies the player's damage, posture and Focus changes, then fires the event. Bosses and enemies listen to it and apply their own recoil and posture changes exactly once. Audio and VFX for these contacts hook only `OnParryResolved`; bosses and enemies do not fire their own parry audio event. A red attack that connects resolves as `Hit`. A dodge, jump or miss with no contact fires no contact event and plays no impact sound. The separate hits the player lands on enemies keep their own damage events, and deathblows use `OnDeathblowImpact`. This replaces the former `OnBossAttackResolved` and `OnEnemyHitResolved` events; the prototype's `PlayerVitals.AttackResolved` must be migrated to the resolver too.
- Subscribe/unsubscribe with encounter lifetime. Emit each event once per occurrence.
- Pause and time: use the central `TimeController`. Pause cinematics explicitly with the pause menu. Keep UI on unscaled time.

## 11. Tuning and playtest checklist

- [ ] Greybox the fight with Lian, then swap in Kaede or Mireille: same slot stats, arena and rewards; each loads her own timings, hitboxes, weapon, palette and banter.
- [ ] Verify every hit at 60 FPS against the table, and check that timing stays consistent at lower render rates.
- [ ] Verify perfect (0–0.10 s), normal (>0.10–0.20 s), guard and spam-shortened parries, including exact boundaries and attacks from behind.
- [ ] Check that Lian's crimson palette is distinguishable from red telegraphs, and that white telegraphs read against the floor.
- [ ] Check camera and movement: jump clears the sweep; side dodge and jump avoid the charge; dodge leaves the leap marker after it locks.
- [ ] Check 3 consecutive perfect parries cause a 1.5 s stagger; a normal parry between them resets the count.
- [ ] Check armor and posture regen at 90 HP and below, and that no posture regenerates during breaks.
- [ ] Hold guard and stay at range to verify anti-turtle attacks remain fully telegraphed.
- [ ] Remove segment 1 both by posture break and by forced break. Repeat for segment 2. Confirm no other damage kills the boss.
- [ ] Wait 30+ seconds in a forced break: prompt remains. Test deathblow ranges at 2.2 m and 6.0 m, and confirm held input does not trigger it.
- [ ] Confirm each deathblow removes one segment and fires hit-stop, camera shake and audio at 0.40 s, with no second application at 0.90 s; both fighters unlock at 0.90 s.
- [ ] Confirm the forced-break approach dash takes 0.12 s, and each parry plays exactly one sound.
- [ ] Check music sync at 180 BPM: first intro 5.33 s with nameplate at 2.67 s; retry intro 2.67 s, skippable only after 0.5 s; non-final deathblow plus transition 2.67 s including hit-stop, followed by 1.0 s armor.
- [ ] Die during an attack and during a forced break; retry restores full boss state and the same girl.
- [ ] Confirm rewards are granted once, pause works during every cinematic, and time scale returns to 1.
- [ ] Target (**proposed**): a completed active fight takes about 2.5–4 min for a first-time player. Tune HP and posture per sector only, never per girl.

*Written with Grok Bot, Jan 1, 2027.*

## 12. Locked fighting styles (GDD v0.5.8)

Telegraphs keep the existing design: white `#FFFFFF` = parryable, red `#E0402F` = dodge / unparryable (GDD §8 top and §9.1). All new numbers are **PROPOSED**. Slot stats stay 2 × 300 HP and posture 100 for all three Duelists. The §4 table is **Lian's kit**; Kaede and Mireille use their own kits below and the full specs [`boss-slot1-kaede.md`](boss-slot1-kaede.md) and [`boss-slot1-mireille.md`](boss-slot1-mireille.md). Mireille fights with a **slender rapier**.

- **Lian:** proud general, crescent glaive, on foot. White sweeping arcs (wide glaive combo, 150° arcs, 4 m reach) and a white spinning combo of three spins. Red charging thrust (the dash charge, 0.8 s tell) and red spinning low sweep (0.80 s tell, jump). The horse stays a back-burner stretch entrance only.
- **Kaede:** stoic iaido swordswoman, teleport dashes. White quick-draw slashes, including a two-slash draw string. Red delayed area slash: she sheathes, a red circle of radius 3.5 m forms around her, and the slash lands after 1.0 s; leave the circle. Teleport dash: shows a 0.30–0.40 s warning, then reappears up to 6 m away in 0.25 s with no hitbox; her attack warning starts on arrival. **No spectral blades.**
- **Mireille:** ballet fencer. White thrust flurry and pirouette cuts. Rapier echoes repeat each hit of her white thrust and pirouette attacks **a fixed 0.40 s later**; each echo is white and is parried on its own beat with a fresh press. Red attacks, the stance and the counter do not echo. Perfect-parrying the final echo extends her recovery by **0.20 s**. Red leaping lunge and red rapier-echo volley (three red echoes, 0.40 s apart). **Riposte:** en garde stance held 1.2 s, blade tip level, soft chime, no telegraph color; a player hit during the stance deals no damage or posture and triggers a white counter thrust (**0.40 s** startup) that can be parried. If nobody attacks, the stance ends and she recovers for 0.8 s, open to hits.
- **Tempo (v0.5.9, closed):** Sector 1 and the Lian (Boss #1) fight stay at **180 BPM**: first intro **5.33 s**, retry **2.67 s**, transition **2.67 s**. Sector 3 (Astra) stays at 150 BPM, with the Titan phases in half time. Music production is on hold while REX MODE and Elf decide who owns it, so these tempos are timing targets, not final tracks (GDD §8.1).

