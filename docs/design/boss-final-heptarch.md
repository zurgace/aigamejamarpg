# Final Boss — Heptarch Engine Build Spec (Cradle Chamber)

> **Final approach (decided by REX MODE, Jan 1, v0.6.4):** the former extra MVP squads are removed now that Sector 2 ships; the final approach has two squads in both builds (GDD §9.2).

> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

> **Engine:** Unity URP. **Source:** GDD v0.6.7, especially §4, §6.2, §6.3, §7.2, §7.4, §8, §8.4, §9.1, §10.1, §11, §12, §13 and §14. If this spec and GDD v0.6.7 disagree, the GDD wins.
> **Implementation plan:** [`heptarch-build-order.md`](heptarch-build-order.md) lists the gaps in the current Unity build and the order for closing them.
> **Values:** Unmarked numbers come from GDD v0.5.7. Values marked **proposed** are new implementation defaults. Whole tables or bullets marked **proposed** contain proposed values except where a value is identified as GDD.
> **Scope:** The shared final boss, fought in the Cradle Chamber at the Bottom. It is the same fight for every pick and lineup (GDD §7.4). This doc covers the **MVP simplified version** (GDD §12: "Simplified Heptarch Engine final boss, reusing the giant-punch sequence") and the **target version** ("Full Heptarch Engine"). Pacing budget: 6 min for the final boss and 2.5 min for the ending, including learning and retries (GDD §11).
> **Jam rules:** the only jam requirement quoted here is the official FAQ's "Provide at least 15 minutes of gameplay with a clear start and finish." The final boss and ending are what give the run its clear finish.

## 1. Overview

| Layer | Data | Notes |
|---|---|---|
| Final-slot stats and arena | `SectorData` for the final slot (**proposed** asset use) | 3 × 360 HP, posture 150, 40 m arena, `lockOnReleaseDistance` 44 m, core `deathblowAnchor` |
| Engine moveset | `BossArchetypeData` (Heptarch) → `BossMoveData[]` | Attacks, timing, hitboxes, damage, AI, telegraph colors. Identical for every pick |
| Operators | Saved `RunLineup.operatorIds` (GDD §7.2, §7.4) | 4 in both MVP and Target. Drive holograms, portraits, banter and (target) assist attacks |
| Chosen girl | Saved `RunLineup.pickedId` | Appears only in the ending, inside the cradle |

- **Archetype (GDD §8.4):** a large four-armed war machine built by the rivals together, with a glowing core and operator comms. Proposed height about 12 m (GDD §8.4, proposed there), footprint about 8 m (World modeler notes).
- **Design goal (GDD §8.4):** a remix of everything learned: strings to parry, red-glow charges to dodge, and one giant-punch callback using the same slow-mo sequence.
- **Operators (GDD §6.2 beat 6, §7.2):** the unpicked rivals not assigned as sector bosses this run operate the engine under Option B as holograms on the plinths: **4 in both MVP and Target**. They are never the chosen girl.
- **Death (GDD §4.3, §8):** the engine dies only to a deathblow on its final segment. HP 0 forces a posture break. Deathblow impact at **0.40 s** (`OnDeathblowImpact`); both sides stay locked until **0.90 s**.
- **Content:** original design only, no real people or existing characters, quotes or catchphrases. Outfits are personality-based and Twitch-streamable. Midriff, shoulders, shorts and tasteful cleavage are fine; no nudity, no sheer or see-through clothing, and all characters are clearly adult (GDD §14). Damage is sparks, armor parts and dimming lights, with no gore. Livestream-safe throughout.

### 1.1 MVP simplified version (smallest build scope)

The MVP keeps the three segments, the deathblow-only kill, the arena and the giant-punch callback, and cuts everything that needs new systems beyond Boss #1 and the Sector 3 giant punch.

| Item | MVP | Target |
|---|---|---|
| Phases | 3 (segments 1–3) | 3 |
| Engine attacks | Twin blade combo, Laser sweep, Charge, Core overdrive punch (single) | Adds Missile volley, Summon 2 adds, Double core overdrive punch |
| Giant punch | One Core overdrive punch in Phase 3, reusing the §8.3 / §13 set-piece controller | Phase 3 single punch, plus a Double core overdrive punch after the first successful spectacle parry or after 20 s |
| Adds | None | 2 robot adds once in Phase 2 (Striker + Gunner) |
| Operators | **4** holograms on plinths P1–P4, idle loops, portraits and banter only; **P5 stays dark**. No assist attacks | **4** holograms, plus archetype-keyed assist attacks (§6.4) |
| Banter | Shared intro line and one shared mid-fight line "She's watching, you know." (GDD §6.3 MVP allowance) | Personal final-operator lines, rotated |
| Music timing | Proposed 140 BPM values (§7.1); a plain timer is acceptable if the final track is not ready | Music-synced |
| Ending | Shared reunion + mask-slip Timeline; the existing `Ending` text card is the fallback (§11) | Full Timeline with cameras |

**MVP build order (proposed):** (1) engine greybox with posture, breaks and core-down deathblow; (2) Twin blade combo and Laser sweep; (3) Charge; (4) Core overdrive punch bound to the existing giant-punch controller; (5) phase transitions; (6) 4 static operator holograms and shared banter; (7) ending hand-off.

### 1.2 Target version

Everything in MVP, plus Missile volley (parry to reflect, including into adds), the Phase 2 summon, the Double core overdrive punch, and operator assist attacks keyed by the operating girl's archetype (§6.4). Personal operator lines replace the shared mid-fight line.

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **3** (GDD §4.3, §8.4) |
| HP per segment | **360** (GDD §8.4). Nominal total 1,080; a deathblow removes whatever remains in the current segment |
| Posture max | **150** in every phase (GDD §8.4) |
| Posture regen (**proposed**, boss default GDD §4.3) | **6/s**, starting after **3.0 s (180f)** without gaining posture; **3/s** while current segment HP is below 30% (below 108 HP). Never regenerates while Broken or ForcedBroken, and **proposed:** paused during Intro, Deathblow, PhaseTransition, spectacle slow-mo and after player death |
| Posture break | Broken for **2.5 s** after the core is exposed (§7.2). Timeout resets posture to 0 and grants 1.0 s armor |
| Forced break | At HP 0: clamp HP, cancel attack and hitboxes, set posture to 150, show the deathblow prompt. **No timeout** |
| Armor (**proposed**, as Boss #1) | 1.0 s after a phase transition or a timed-out break. No flinch; posture gain ignored; HP damage still applies |
| Lock-on | `lockOnReleaseDistance` **44 m**, reacquisition **44 m** (**proposed**), measured horizontally to the engine root |
| Movement (**proposed**) | Walk 3.5 m/s, turn 180°/s. Repositions rarely; reach comes from arm length |
| Body collider (**proposed**) | 8 m diameter capsule matching the footprint |
| Rewards | None listed: GDD §10.1 gives the final boss XP/scrap "—" and §10.2 lists no final stolen ability. The fight hands off to the ending |

Player (base): 100 HP, 100 posture. Player posture recovers at 15/s after 1.5 s without gaining posture. At 100, the player is staggered for 1.2 s (GDD §4.3).

### Player posture by defense result

| Defense | Player HP | Player posture | Engine posture |
|---|---|---|---|
| Perfect parry | 0 damage; +10 Focus | 0 | 1.5× attack posture |
| Normal parry | 0 damage; +2 Focus | 25% of attack posture | 1.0× attack posture |
| Guard (hold Parry) | 0 damage from white attacks; −5 Focus/s | 60% of attack posture | 0 |
| Unblocked hit | Full damage | 100% of attack posture | 0 (**proposed**) |
| Red attack, any parry or guard | Full damage if the hitbox connects | 100% of attack posture | 0 |
| Successful dodge or jump | 0 | 0 | 0 |
| Spectacle parry on the Core overdrive punch | 0 damage | 0 (**proposed**) | **40** (GDD §8.3 value, reused) |
| Core overdrive punch missed | 35 | 50 | 0 (**proposed**) |

### Player damage reference (GDD §4.1)

| Player move | HP damage | Posture damage to engine |
|---|---|---|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy (Rising Cut) | 25 | 30 |
| Aerial light (each of 2) | 8 | 6 |
| Aerial plunge | 22 | 25 |
| Dash strike | 12 | 10 |

Upgrades apply on top. **Engine hurtboxes (proposed):** the player hits the legs, lower torso and any arm resting on the floor after a combo, charge or punch. No attack needs the player to reach the upper body.

## 3. Timing, parry rules and attack warnings

- 60 gameplay frames = 1 s. Attack timings are game time, except the spectacle prompt, which uses unscaled real time (GDD §13).
- **Perfect parry:** 0 ≤ t ≤ 0.10 s (frames 1–6). **Normal parry:** 0.10 < t ≤ 0.20 s (frames 7–12). **Guard:** holding after 0.20 s (GDD §4.2).
- Parry spam penalty and the 140° frontal arc apply as in GDD §4.2.
- **Contact authority:** the player-side `ParryResolver` fires the single `OnParryResolved(result: Perfect|Normal|Guard|Hit, attacker, defender, attackId)`. Audio and VFX for defensive contacts hook only this event. Player hits on the engine fire `OnPlayerAttackResolved(Hit|Blocked|Armored)`.
- **Telegraphs (existing design, GDD v0.5.7 §8 and §9.1):** telegraphs are always **white `#FFFFFF` (parryable)** or **red `#E0402F` (unparryable)**, and personal colors never replace them. Red attacks must be dodged or jumped. Purple `#8E5BD8` is interaction only. Only the per-attack assignments below are new.
- **Projectile parry (GDD §4.2):** a perfect parry reflects a missile at the shooter. **Proposed (as the Astra spec):** a normal parry or guard destroys it; a reflected missile travels at 18 m/s and deals 2× its HP damage (20). Reflected damage can force a break but never kills.
- **Giant-punch exception (GDD §4.2):** any fresh Parry press within **0.60 s** unscaled real time succeeds, or **0.90 s** with assist. It overrides the normal window and ignores the spam penalty.

### 3.1 Attack warnings (**proposed** presentation, except the GDD colors and 0.5 s red minimum)

- On startup frame 0 of every hit, fire `OnEnemyAttackStarted(bossId, attackId, telegraphColor)`; on the first active frame, fire `OnEnemyAttackActive(bossId, attackId)`.
- **White:** `#FFFFFF`, diamond icon, bright chime. Blades and missiles get a white flash 12f (0.20 s) before impact or arrival (`OnTelegraphFlash`).
- **Red:** `#E0402F`, triangular icon, low two-note alarm. Visible at least **30f (0.50 s)** before impact (GDD). Build minimum here is **60f (1.00 s)**, because the engine is large and its limbs travel far.
- Every red engine attack also draws a red floor decal of its exact hit area from frame 0 (lane for the laser sweep, path for the charge, circle for an operator pulse). The decal is the main cue when the limb is above the frame.
- **Core overdrive punch:** the fist glows during the 1.2 s wind-up, with a white parry flash at the end, as the Titan giant punch (GDD §8.3). The engine core glow must stay distinct from white and red.
- **Off-screen:** edge indicator with the same color and icon.
- Clear telegraphs on break, stagger, player death or reset. Never change a hit's color after it starts.

## 4. Attack table

Damage and player posture come from GDD §8.4. **All timings, ranges, shapes and engine posture values are proposed.** GDD §8.4 names the Laser sweep and Charge as red ("red glow"); **proposed:** Twin blade combo and Missile volley are white, and the Core overdrive punch uses the white parry flash, matching the listed responses.

| Attack | Tier | Phase | Telegraph and tell | Startup / Active / Recovery | Response | HP damage | Posture damage | Range |
|---|---|---|---|---|---|---|---|---|
| **Twin blade combo (4)** | MVP + Target | 1+ | **White.** Arms cross; blades glow white. Hit 4 is a delayed overhead cut | Hit 1 S 42f (0.70 s); hits 2–3 S 30f (0.50 s) each; hit 4 S 51f (0.85 s), delayed. A 6f each. R 54f (0.90 s) after hit 4 | Parry each hit; hit 4 is the best perfect-parry chance | 12 ×4 | **Player:** perfect 0; normal 4.5; guard 10.8; hit 18 per hit. **Engine:** perfect 27; normal 18 per hit | 160° front arc, 9 m from engine center |
| **Laser sweep** | MVP + Target | 1+ | **Red.** Red line on the floor, emitter glows red | S 66f (1.10 s). A: beam sweeps 120° over 36f (0.60 s). R 54f | Jump | 20 | Player hit 25 | Beam from engine to 18 m, 0–1.2 m high; a 2.2 m jump clears it |
| **Charge** | MVP + Target | 2+ | **Red.** Crouches, red glow, red path decal | S 60f (1.00 s). A: travels up to 22 m at 24 m/s. R 66f (1.10 s) | Dodge sideways | 26 | Player hit 35 | Path 6 m wide |
| **Core overdrive punch** | MVP + Target | 3 | **White parry flash.** Giant-scale fist pulls back, energy gathers 1.2 s, deep rumble | Wind-up 72f (1.20 s); approach in slow-mo up to 0.60 s real time (0.90 s assist); R 72f | **Slow-mo spectacle parry** (§4.1) | 35 if missed | Player: success 0, miss 50. Engine: success 40 | Reaches the player anywhere in the arena |
| **Missile volley** | Target | 2+ | **White.** Shoulder pods open; each missile has a white ring | S 60f (1.00 s); 4 missiles launched 18f apart. R 48f | Parry to reflect, or dodge | 10 each | Player: perfect 0; normal 3; guard 7.2; hit 12. Engine: perfect 18; normal 12 per missile | Missiles 14 m/s, light homing until 6 m |
| **Summon 2 robot adds** | Target | 2, once | Hatch opens on the engine's back; no telegraph color (no damage) | 90f (1.50 s) hatch animation | Clear quickly, or reflect missiles into them | — | — | Adds land 6 m either side of the engine |
| **Double core overdrive punch** | Target | 3 | Two wind-ups in a row, each with the white flash | Each wind-up 72f; second starts 36f (0.60 s) after the first outcome; R 84f | Two slow-mo parries | 35 each | As single punch, per strike | As single punch |
| **Operator assist** (3 archetype variants) | Target | 2+ | See §6.4 | See §6.4 | See §6.4 | See §6.4 | See §6.4 | From the operator's plinth |

**Adds (proposed):** one R-1 Striker and one R-3 Gunner with their GDD §9.1 stats (40/40 and 30/30 HP/posture), no scrap drops. During a forced break they stop attacking, and on the final deathblow they shut down (GDD §4.3). Only one summon per fight.

### 4.1 Core overdrive punch: giant-punch slow-mo parry sequence (reused from GDD §8.3, §12, §13)

1. **Telegraph:** 1.2 s wind-up, rumble, fist glow, white parry flash at the end. Fire `OnEnemyAttackStarted` and `OnGiantPunchWindupStarted` at wind-up frame 0.
2. **Slow-mo:** when the fist starts moving, time drops to **0.20×** for up to **0.60 s real time**. Music muffles through the `SlowMo` snapshot. Cinemachine blends to the low side angle framing the hero, katana and fist.
3. **Prompt:** parry prompt on the unscaled UI, normal parry input.
4. **Success:** a fresh press in the prompt = spectacle parry; `ParryResolver` fires `OnParryResolved` with `Perfect`. White-gold spark burst, shockwave, camera kick; the fist is knocked aside; the engine staggers **1.0 s (proposed)** and takes **40 posture**. Ramp back over 0.15 s. If posture fills, it breaks normally.
5. **Miss:** 35 damage, 50 posture, knockback (**proposed** 6 m, clamped inside the arena); `OnParryResolved` with `Hit`.
6. **Cancel:** HP 0 during the wind-up cancels the punch and forces a break. The punch never kills.
7. **Assist:** after two missed spectacle parries in a row, the prompt lasts **0.90 s**. **v0.5.8 rule (GDD §8.3):** prompt open 0.00–0.90 s from slow-mo start = slow-mo 0.00–0.60 s + 0.15 s ramp 0.60–0.75 s + 0.15 s grace at normal speed 0.75–0.90 s. Without assist the prompt lasts 0.60 s and the ramp follows (0.75 s tail). The fist is held short of impact until the prompt closes.
8. **Interruptions:** restore time scale 1 and the gameplay camera on death, scene change or reset.
9. **Fist (proposed):** the punch uses the engine's upper-right arm, which unfolds into a giant-scale fist. Elf decides the look.
10. **Reuse:** bind the engine, its fist target and the hero into the existing set-piece controller (GDD §13). No new slow-mo code.

### Tracking (**proposed**)

- Twin blades: the engine turns toward the player until 12f before each hit's active frames.
- Laser sweep: the start angle locks 18f before the beam fires.
- Charge: the path locks 18f before the charge starts.
- Core overdrive punch: the fist aims at the hero during slow-mo and cannot be dodged (as the Astra spec).

<!-- posture-matrix:start -->

### 4.2 Posture summary — player and Heptarch Engine

| Engine attack (each hit) | Normal parry → engine | Perfect parry → engine | Guarded → player | Hit → player |
|---|---|---|---|---|
| Twin blade hit | 18 | 27 | 10.8 | 18 |
| Missile | 12 | 18 | 7.2 | 12 |
| Laser sweep (red) | 0 | 0 | 25 | 25 |
| Charge (red) | 0 | 0 | 35 | 35 |
| Core overdrive punch | — | Spectacle: 40 | — | 50 |
| Operator blade arc / bolts (white, target) | 15 | 22.5 | 9 | 15 |
| Operator pulse (red, target) | 0 | 0 | 20 | 20 |

**Clean perfect parries to break a fresh phase** (posture 0, no other damage, no regeneration): perfect twin-blade hits give 27 each, so 27 → 54 → 81 → 108 → 135 → **150 on the sixth**. Spectacle parries give 40 each, so 40 → 80 → 120 → **150 on the fourth**. Player hits shorten both.

<!-- posture-matrix:end -->

## 5. AI behavior (**proposed**)

### 5.1 Spacing

| Band | Distance (player to engine root) | Behavior |
|---|---|---|
| Close | 0–9 m | Twin blade combo; Laser sweep if the player circles behind |
| Mid | 9–16 m | Walk toward player; Charge (P2+) |
| Far | 16 m+ | Charge or Missile volley (target); Core overdrive punch in P3 |

### 5.2 Selection weights

| Phase | Twin blades | Laser sweep | Charge | Missiles | Summon | Core punch |
|---|---|---|---|---|---|---|
| 1 | 60 | 40 | — | — | — | — |
| 2 | 40 | 25 | 20 | 15 (target) | Once at phase start + 3 s (target) | — |
| 3 | 30 | 20 | 20 | 10 (target) | — | 20, cooldown 12 s |

- Neutral interval 1.2 s (P1), 1.0 s (P2), 0.8 s (P3).
- **Anti-turtle:** if the player stays beyond 18 m for 3 s, use Charge (P2+) or Core overdrive punch (P3). Always show the full telegraph.
- Never start a red attack while an operator assist is telegraphing, and never start an assist during a red engine telegraph (§6.4).

## 6. Phases, operators and stagger

### 6.1 Phase triggers

- The fight starts in Phase 1. **Each next phase starts only after a deathblow removes the current segment**, from a posture break or from HP 0.
- **Phase 1:** Twin blade combo and Laser sweep. Operators idle.
- **Phase 2:** adds Charge; target adds Missile volley, one summon, and operator assists.
- **Phase 3:** adds the Core overdrive punch; target adds the Double core overdrive punch. Operator assists continue (target).
- Phase 3 ends only with a deathblow on segment 3.

### 6.2 Three perfect parries in a row

- **Proposed:** reuse Boss #1's rule. 3 perfect parries in a row stagger the engine for 1.5 s. Spectacle parries count as `Perfect`. Counting rules as Boss #1 §6.2.

### 6.3 Phase transitions

See §7.1 for the music grid. Each transition lasts **4 bars (6.86 s at proposed 140 BPM)** from the start of the non-final deathblow, because the engine kneels to expose its core for the deathblow and must stand again.

| Item | Behavior |
|---|---|
| Deathblow | Core-down deathblow (§7.2), 0–0.90 s |
| Rise | After 0.90 s the engine lifts its core housing, stands and re-arms over the rest of the transition; cosmetic armor plates shift and accent lights brighten |
| Operators | The next operator in rotation speaks her phase line as the engine rises |
| Invulnerability | Both sides invulnerable for the whole transition; no engine hitboxes |
| Reset | Posture 0, next segment 360 HP, perfect-parry counter 0, cooldowns cleared |
| Music | Transition section starts at the **start** of the non-final deathblow; the sting still plays at 0.40 s. Next phase music starts on the downbeat at the end |
| End | Fire `OnPhaseChanged`; start 1.0 s armor |

### 6.4 Operator holograms

**Placement (GDD §8.4):** fill plinths 1 → 5 in roster order from `RunLineup.operatorIds`. MVP and Target: 4 operators light plinths 1–4 and plinth 5 stays dark. Holograms are 2 m diameter × 2 m tall, non-colliding, life-size.

**MVP:** holograms play idle loops and flicker while speaking. They never attack. Portraits in a horizontal UI strip highlight the current speaker (GDD §7.4).

**Target assist attacks (proposed).** From Phase 2, every **14 s** the next operator in rotation performs one assist from her plinth. The assist depends on her **archetype**, so it works for any girl assigned as an operator:

| Operator archetype | Girls | Assist | Telegraph | Startup | Response | HP / player posture |
|---|---|---|---|---|---|---|
| Duelist | Lian, Kaede, Mireille | **Blade arc:** a projected arc travels from her plinth toward the player | **White** arc | 54f (0.90 s) | Parry; perfect parry reflects it into the engine for 20 HP (**proposed**) | 15 / 15 |
| Conductor | Astra, Iris, Vela | **Bolt pair:** two bolts from her hologram, 24f apart | **White** ring on each bolt | 54f (0.90 s) | Parry or reflect | 15 / 15 each |
| Brawler | Rhea, Noa | **Pulse:** a shock ring spreads from her plinth | **Red** ring decal | 66f (1.10 s) | Leave the ring or dodge | 18 / 20 |

- **Rules:** at most one assist at a time. An assist never starts during an engine red telegraph, the spectacle sequence, a break, a deathblow or a transition, and is cancelled by any break. Reflected or parried assists never kill the engine.
- **Posture credit:** parrying an assist adds posture to the **engine**, because the operators are projections and cannot be broken.
- **Outfit state (v0.6.0, PROPOSED):** under Option B, operators were not bosses, so their holograms show their normal personality outfits. If a future lineup includes a defeated girl as an operator, her hologram shows the gear-stripped plug-suit state (GDD §2.3). The Heptarch Engine itself has no gear-tear beat.

**Tint:** assists use the operator's palette as a quiet cosmetic layer; the white or red telegraph stays primary. Vela's assists use indigo `#2F55D4`. Magenta stays reserved for the chosen girl, who is never an operator.
- **Plinths:** assists come from the hologram, not the base. Standing on a plinth gives no protection (GDD §8.4).

**Banter hooks (slot-based, GDD §6.3).** Speakers come from the saved operator list in GDD §7.2 order, the same order used for plinths P1–P4; never hard-code a speaker. Each hook is keyed by slot index, and the line comes from that slot's girl.

| Hook | When | Speaker | Line |
|---|---|---|---|
| `finalIntro` | First intro, bar 3 | Operator 1 | "All seven of us built this. Let's see you break it." (shared) |
| `finalPhase2` | P1→P2 transition | Operator 2 | Her `finalOperator` line |
| `finalPhase3` | P2→P3 transition | Operator 3 | Her `finalOperator` line |
| `finalAssist` (target) | Each assist | The assisting operator | Her `finalOperator` line, at most once per operator per fight (**proposed**) |
| `finalMid` (MVP) | Once in P2 | Operator 2 | "She's watching, you know." (shared fallback) |
| `finalExtra` | If more beats are needed | Cycle back to operator 1 | Her `finalOperator` line |
| `finalDefeat` | After the final deathblow | Silence, then chosen girl | "You did it..." |

With 4 operators, both builds use the same rotation; operator 4 speaks only if extra beats are needed. Missing personal lines fall back to "She's watching, you know." (GDD §7.4).

| Girl | Archetype | `finalOperator` line (GDD §6.3) |
|---|---|---|
| Lian | Duelist | "Hold formation. {chosen} stays where she is." |
| Kaede | Duelist | "Please turn back. It isn't too late." |
| Mireille | Duelist | "So close to {chosen}. And yet so far." |
| Rhea | Brawler | "You really made it all the way down here!" |
| Noa | Brawler | "If I can't stop you myself, this thing will!" |
| Astra | Conductor | "Every route led you to us. {chosen} knew it would." |
| Iris | Conductor | "Surprise! Did you miss us?" |
| Vela | Conductor | "Careful, that arm is still under warranty." |

## 7. Intro, music, deathblow and defeat

### 7.1 Music and intro timing (**proposed**, pending Audio)

No final-boss tempo is set. The cue sheet's soundtrack grid is 150 BPM, and M10 is the shared boss fallback. **Proposed:** final-boss music at **140 BPM, 4/4**, heavy and slower than the sector bosses so the machine feels massive. One beat = **3/7 s ≈ 0.4286 s**, and **one bar = 4 × 60 / 140 = 12/7 s ≈ 1.7143 s (about 102.9f)**. Store exact fractions. If Audio picks another tempo, recalculate to whole bars.

| Sequence (**proposed**) | Bars | Duration | Timing |
|---|---|---|---|
| First intro | 4 | **48/7 s ≈ 6.86 s** | Nameplate at **24/7 s ≈ 3.43 s**, downbeat of bar 3 |
| Retry intro | 2 | **24/7 s ≈ 3.43 s** | Nameplate at start; skippable after 0.5 s |
| Non-final deathblow + phase transition | 4 | **48/7 s ≈ 6.86 s** | From the start of the non-final deathblow; 4 bars because of the core-down kneel and rise |
| Core overdrive punch wind-up | — | 1.20 s (GDD) | Not beat-aligned |

**First intro staging (proposed):**
1. The player enters through the 6 × 6 m doorway at (0, −20); the door seals. Place the player on the clear floor between the doorway and plinth 1, **proposed (0, 0, −17.5)**, facing +Z. The engine is docked at (0, 12).
2. Start the intro music and Timeline together. **0–3.43 s:** the lit operator holograms flicker on in plinth order, and the engine powers up and steps to the center (0, 0).
3. **3.43 s:** `OnBossNameplate`: **Heptarch Engine**. Operator 1 says "All seven of us built this. Let's see you break it."
4. **3.43–6.86 s:** the engine spreads its four arms; the cradle behind it stays closed.
5. Blend to lock-on over the last 0.4 s; enable combat and Phase 1 music on the downbeat.
6. Both sides take no damage during the intro. Drive the sequence from the music clock, paused only by the pause menu.

### 7.2 Break and core-down deathblow (**proposed**, following GDD §8.4)

GDD §8.4: the engine kneels and exposes its core at hero height when broken, so the same deathblow rules and ranges apply. The Titan gauntlet-down timing (GDD §8.3) is reused.

| Time | Action |
|---|---|
| 0.00 s from break | Cancel the current attack and all hitboxes, including adds and assists. Start `Heptarch_KneelCoreDown`: the engine turns toward the player and lowers its chest core housing |
| 0.50 s (frame 30) | The housing rests with the core **1.5 m** above the floor. The core is exposed and the deathblow prompt appears at the core |
| Exposure | **2.5 s** from the slam on a normal break; **indefinitely** on a forced break |
| Placement | Lower the housing on the player's side, about 1.5 m short of the player, inside the arena and at least 2 m from the rim. No damage; gently move the player out of the footprint |
| Range | Horizontal distance to the core's `deathblowAnchor`. Normal **2.2 m**; forced **6.0 m** with the **0.12 s** approach dash ending 1.0 m from the core |
| Deathblow | The hero strikes only the mechanical core. `OnDeathblowImpact` at **0.40 s** removes the segment once; lock ends at **0.90 s** |
| Normal break expires | Prompt hides; the engine raises the housing and stands over 0.60 s, within 1.0 s armor |
| Camera | Blend in 0.3 s to a framing of hero and core; deathblow side shot 4 m from the core, 1.8 m high |

Segment 1 and 2 deathblows lead to the phase transition (§6.3). The segment 3 deathblow leads to defeat and the ending (§11).

**Final kill.** Only a deathblow on segment 3 shuts the engine down. Direct damage, reflected projectiles, assists and falls only reduce HP to 0 and force a break.

### 7.3 Player death and retry

- Respawn at the boss-gate checkpoint in the vestibule (Z −20 to −24). Keep scrap.
- Reset: all three segments 360 HP, posture 0, Phase 1, engine docked at (0, 12), cradle closed, adds and assists cleared, same operators and plinth lighting, assist miss count 0, time scale 1, same lineup.

## 8. Arena requirements (GDD §8.4)

| Element | Layout |
|---|---|
| Floor | Circular, **40 m diameter** (radius 20 m), flat. No pits or hazards |
| Axis | Cradle at 0° (+Z, back); entry at 180° (−Z, front) |
| Plinths | **5**, polar placement at radius **14 m**, 72° apart: P1 (0.00, −14.00), P2 (13.31, −4.33), P3 (8.23, 11.33), P4 (−8.23, 11.33), P5 (−13.31, −4.33). Not snapped to the world grid |
| Plinth bases | Octagons **4 m across, 1 m tall**, solid collision at visible height, jumpable and standable, **not cover**: missiles, sweeps, the laser and assists still hit a player on or behind them |
| Holograms | **2 m diameter × 2 m tall**, non-colliding, excluded from camera collision |
| Cradle | **8 × 6 m** on a **1 m dais**, recessed into the back alcove, front face at **Z = 20**, arch 10 m tall. Closed during the fight; opens on the final deathblow |
| Engine start | (0, 12); steps to center when the fight starts |
| Entry | Door **6 × 6 m** at (0, −20); vestibule Z −20 to −24 with the retry checkpoint. **4 m** clear floor between the doorway and plinth 1 |
| Ceiling | Dome, **24 m** at center, **16 m** at the rim |
| Lock-on | 44 m |
| Add spawns (target, **proposed**) | Two points 6 m either side of the engine's position when it summons |
| Lighting | Neutral cool fill; no red room lighting during the fight, so red telegraphs stay readable. The ending's red shift is the only red lighting (§11) |

The brief's arena values match GDD v0.5.7 §8.4 exactly; no conflict found.

## 9. Animation list (**proposed**)

| Group | Clips | MVP | Target |
|---|---|---|---|
| Locomotion | Idle, walk, turn left/right, step to center. Clip ids: `heptarch_idle`, `heptarch_walk`, `heptarch_turn_l`, `heptarch_turn_r`, `heptarch_step_center` | 5 | 5 |
| Intro | Power up, arms spread. Clip ids: `heptarch_intro_powerup`, `heptarch_intro_arms_spread` | 2 | 2 |
| Twin blade combo | Ready, 4 strikes, recover. Clip ids: `heptarch_blades_ready`, `heptarch_blade_1`, `heptarch_blade_2`, `heptarch_blade_3`, `heptarch_blade_4`, `heptarch_blades_recover` | 6 | 6 |
| Laser sweep | Aim, sweep, recover. Clip ids: `heptarch_laser_aim`, `heptarch_laser_sweep`, `heptarch_laser_recover` | 3 | 3 |
| Charge | Crouch, charge, skid recover. Clip ids: `heptarch_charge_crouch`, `heptarch_charge`, `heptarch_charge_skid` | 3 | 3 |
| Core overdrive punch | Wind-up, approach, knocked aside, impact, recover. Clip ids: `heptarch_punch_windup`, `heptarch_punch_approach`, `heptarch_punch_parried`, `heptarch_punch_impact`, `heptarch_punch_recover` | 5 | 5 |
| Double punch link | Reuses punch clips | — | 0 |
| Missile volley | Pods open, launch, close. Clip ids: `heptarch_missile_open`, `heptarch_missile_launch`, `heptarch_missile_close` | — | 3 |
| Summon | Back hatch open/close. Clip ids: `heptarch_summon_hatch` | — | 1 |
| Reactions | Flinch, 3-perfect stagger. Clip ids: `heptarch_hitreact`, `heptarch_stagger` | 2 | 2 |
| Core-down break | Kneel core down (0.50 s), hold loop, stand (0.60 s). Clip ids: `heptarch_kneel_core_down`, `heptarch_kneel_loop`, `heptarch_stand` | 3 | 3 |
| Deathblow victim | Non-final core hit, final core open (0.90 s). Clip ids: `heptarch_deathblow_victim`, `heptarch_deathblow_victim_final` | 2 | 2 |
| Phase transition | Rise and re-arm after a non-final deathblow (§6.3). Clip ids: `heptarch_phase_transition`; can stretch `heptarch_stand` instead | 1 | 1 |
| Shutdown | Collapse, lights dim. Clip ids: `heptarch_shutdown` | 1 | 1 |
| Operator hologram | Idle loop, speak gesture, assist cast (target), flicker out. Clip ids: `girl_shared_operator_idle`, `girl_shared_speak`, `girl_shared_operator_assist`, counted under shared girl clips | 2 | 4 |
| Hero | Core deathblow, spectacle success, spectacle miss. Clip ids: `hero_deathblow_titan`, `hero_spectacle_parry`, `hero_spectacle_knockback`, counted under Hero | 3 | 3 |

Engine clips: **33 MVP** and **37 Target** (33 MVP plus 4 Target). Operator and hero clips are counted separately.

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

## 10. Unity implementation notes

### 10.1 ScriptableObjects (**proposed** fields)

| Asset | Fields |
|---|---|
| `SectorData` (final) | `archetype = Heptarch`, `arenaDiameter = 40`, `healthSegments = 3`, `hpPerSegment = 360`, `posturePerPhase = [150,150,150]`, `lockOnReleaseDistance = 44`, `deathblowAnchor = HeptarchCoreAnchor`, `scrap = 0`, `blueprint = none` |
| `BossArchetypeData` (Heptarch) | Moves, phases, `musicBpm = 140`, intro Timelines (first 48/7 s, retry 24/7 s), `transitionBars = 4`, `mvpSimplified` flag |
| `FinalOperatorData` (**proposed**) | Per archetype: assist move id, telegraph color; per girl: `finalOperator` line from `GirlData` |
| `CombatTuning` | Existing spectacle values reused unchanged |

### 10.2 State machine

Reuse the Astra states, including `SpectacleWindup`, `SpectacleSlowMo`, `SpectacleSuccess/Fail`. Add **proposed** `CoreDown` (kneel, 0.50 s) before the prompt in Broken and ForcedBroken, and `EndingHandoff` after Shutdown. Breaks cancel assists, adds and the punch.

### 10.3 Unity and audio events

| Event | Status | Payload | Hook up |
|---|---|---|---|
| `OnBossIntroStarted` | Existing | boss id, isRetry | Intro music, operator power-on; retry nameplate at start |
| `OnBossNameplate` | Existing | boss id | ≈3.43 s on first intro |
| `OnBossCombatStarted` | Existing | phase | Lock-on, HUD |
| `OnEnemyAttackStarted` | Existing | `bossId`, `attackId`, `telegraphColor` | Startup frame 0: telegraph, decal, chime or alarm |
| `OnEnemyAttackActive` | Existing | `bossId`, `attackId` | First active frame: swing, beam, charge sounds |
| `OnTelegraphFlash` | Existing | hit index | White flash 12f before impact |
| `OnProjectileFired` / `OnProjectileEnded` | Existing | projectile id, shooter id, result | Missiles, operator bolts and arcs |
| `OnParryResolved` | Existing | result, attacker, defender, attackId | Sole source for contact audio and VFX, including reflections and spectacle |
| `OnPlayerAttackResolved` | Existing | result, target, attackId | Player hits on the engine or adds |
| `OnBossHealthChanged` / `OnBossPostureChanged` | Existing | segment, HP / posture, max | HUD |
| `OnPerfectParryCountChanged` | Existing | count | HUD pips |
| `OnBossStaggered` | Existing | duration | Stagger audio |
| `OnBossBroken` | Existing | normal or forced | Break; start core-down |
| `OnBossRecovered` | Existing | armor duration | Stand up |
| `OnDeathblowStarted` | Existing | segment, forced | Timeline; non-final transition music starts here |
| `OnDeathblowImpact` | Existing | segment, isFinal | 0.40 s; remove segment; final: core opens |
| `OnPhaseTransitionStarted` | Existing | upcoming phase | After the 0.90 s lock |
| `OnPhaseChanged` | Existing | new phase | End of transition; armor |
| `OnBossShutdown` | Existing | boss id | Engine collapse |
| `OnEncounterReset` | Existing | reason | Stop audio and VFX, restore time |
| `OnGiantPunchWindupStarted` / `OnGiantPunchSlowMoStarted` / `OnGiantPunchPromptShown` / `OnGiantPunchEnded` | Proposed in the Astra spec; reuse | strike index, window, success | Core overdrive punch |
| `OnHeptarchCoreLanded` | **New (proposed)** | normal or forced | 0.50 s; show core prompt |
| `OnOperatorSpeak` | **New (proposed)** | slot index, girl id, hook | Hologram speak gesture, portrait highlight, subtitle |
| `OnOperatorAssistStarted` | **New (proposed, target)** | slot index, girl id, archetype, attackId | Assist cast gesture and telegraph |
| `OnAddsSummoned` | **New (proposed, target)** | count | Hatch sound, add spawn |
| `OnCradleOpened` | **New (proposed)** | — | Cradle doors open after the final deathblow |
| `OnEndingStarted` | **New (proposed)** | picked girl id | Ending Timeline begins |
| `OnEndingReunion` | **New (proposed)** | picked girl id | Reunion music M13 |
| `OnEndingRedShift` | Proposed by Audio | — | Lights turn red |
| `OnEndingMaskSlip` | Proposed by Audio | — | Ceramic crack |
| `OnEndingFinished` | **New (proposed)** | chosen girl, roster version | Fires once when the results screen opens, after credits. Results show the chosen girl and roster version |

**Audio cues (proposed mapping):** `telegraph_white`, `telegraph_red`, `player_guard` (Guard result), `enemy_block` (only if the engine ever blocks; it does not in this spec), `deathblow_standard` / `deathblow_final`, `phase_transition_stinger` (needs a 4-bar 140 BPM version), Cradle Chamber ambience loop and per-plinth hologram loops (Audio integration doc), `boss_shutdown`, ending `ending_red_shift_01` and `ending_ceramic_crack_01`. Player low-HP heartbeat at ≤ 30% HP.

## 11. Ending hand-off: reunion and mask slip (**proposed** timings)

One shared ending Timeline (GDD §7.4), binding the chosen girl's existing prefab with her sweet and possessive expressions. Budget 2.5 min including credits (GDD §11). Livestream-safe: no violence, no gore, nothing sexual; the threat is implied by expression, lighting and words (GDD §6.2).

| Time from start of final deathblow | Beat | Camera and audio |
|---|---|---|
| 0.00 s | Final deathblow starts | Side shot on hero and core |
| 0.40 s | `OnDeathblowImpact` (`isFinal = true`): core opens with sparks and light; engine begins to shut down | `deathblow_final`, hit-stop 0.12 s |
| 0.90 s | Lock ends. `OnBossShutdown`: engine kneels and collapses, lights dim; operator holograms flicker out one by one in plinth order over 1.5 s; adds shut down | Pull back to a wide shot of the chamber |
| 2.5 s | `OnCradleOpened`: cradle doors split and open over 2.0 s; warm light spills out | Slow push toward the cradle |
| 4.5 s | Chosen girl steps out onto the dais, unharmed, in her normal outfit | `OnEndingStarted` |
| 5.0–11.0 s | **Reunion:** she runs to the hero and stops about 1.2 m away, gentle smile; her personal reunion line from [`cinematic-spec.md`](cinematic-spec.md) §6.3 (fallback: "You came all the way down for me."). `OnEndingReunion` | M13; two-shot at eye level, 3 m |
| 11.0–12.0 s | Hold on the warm two-shot | Music thins |
| 12.0 s | `OnEndingRedShift`: chamber lights shift to red over 1.0 s | `ending_red_shift_01` |
| 13.0–17.0 s | **Mask slip:** close-up; her smile changes to a calm, possessive one. Subtitle: her personal mask-slip line from [`cinematic-spec.md`](cinematic-spec.md) §6.3 (fallback: "Now nobody else gets to choose. Not them. Not you."). Unsettling and slightly comedic in its sudden calm; no threat is acted on | Slow push-in to close-up; M14 detuned motif |
| 17.0 s | `OnEndingMaskSlip`: soft ceramic-crack sound; hold 1.0 s | `ending_ceramic_crack_01` |
| 18.0 s | Cut to black | — |
| 18.5 s | Title card, then credits | M15 |
| After credits | **Results screen** opens: shows the chosen girl and roster version (GDD §7.2). Fire `OnEndingFinished(chosenId, rosterVersion)` once, when this screen opens | — |

- The ending is skippable only after the first viewing (**proposed**), and skipping goes to the title card.
- Magenta accents on the chosen girl are allowed here; the red light is the ending's own cue (GDD §14).
- **MVP fallback:** if the Timeline is not ready, use the existing `Ending` text card with the reunion and mask-slip lines (GDD §11.1).

## 12. Tuning and playtest checklist

- [ ] MVP: three segments of 360 HP, posture 150, deathblow-only kill, core-down at 0.50 s with core at 1.5 m.
- [ ] Twin blade combo: four white hits, hit 4 delayed; Laser sweep and Charge red with ≥ 1.0 s warning and floor decals.
- [ ] Core overdrive punch reuses the giant-punch controller: 0.20× slow-mo, 0.60 s prompt, 0.90 s assist, 40 posture on success.
- [ ] Plinths are standable and give no protection; holograms never collide.
- [ ] MVP and Target light 4 plinths and leave plinth 5 dark.
- [ ] Target: assists keyed by archetype, never overlapping red engine telegraphs; reflected assists never kill.
- [ ] Banter speakers always come from `RunLineup.operatorIds`.
- [ ] Lock-on holds anywhere in the 40 m chamber (44 m).
- [ ] Music sync at proposed 140 BPM once Audio confirms.
- [ ] Ending: cradle opens only after the final deathblow; reunion, red shift, mask slip, cut to black, credits, results screen.
- [ ] Retry restores Phase 1 and the same lineup.

## 13. Open questions

### For REX MODE (REX MODE)
1. MVP scope: is cutting missiles, adds and operator assists acceptable for the simplified Heptarch?
2. Target operator assists: should operators attack at all, or stay banter-only?
3. Final-boss tempo: 140 BPM proposed; Audio to confirm.
4. Should the final boss drop any scrap or gear? GDD lists none.
5. Closed: fixed boss slots with replacement (below).

### For Elf (The Nose Knows) — art and spectacle
1. Heptarch Engine: four arms, and should it visually include motifs from the rivals (GDD §15)?
2. Which arm becomes the giant-scale fist for the Core overdrive punch?
3. Core-down kneel: how the chest housing lowers to 1.5 m.
4. Operator hologram look and flicker, and the cradle opening.
5. Ending staging: reunion two-shot and mask-slip close-up.

### Conflicts and notes found
- **Plinth color:** World modeler notes say purple `#8E5BD8` marks the operator plinths and holograms, but GDD §14 reserves purple for interaction. Plinths are not interactable. **Proposed:** use a neutral steel or cyan hologram tint, with each operator's own palette; Elf to decide.
- **Name:** "Heptarch" means rule of seven, matching the intro line "All seven of us built this." Every normal pick has **4** operators, on P1–P4 in GDD §7.2 order, which is fine because the line refers to the seven rivals who built it. Only the hypothetical case in which Miyako is picked gives 5 operators.
- Arena numbers in the brief match GDD v0.5.7 §8.4.

## 14. Fixed boss assignment (decided, GDD v0.6.1)

The **Heptarch Engine remains the final boss** for every pick. Its stats, moves and arena are unchanged. Miyako remains an optional ninth boss in optional stretch Sector 4.

- **Default lineup:** Lian → Iris → Astra → Heptarch Engine. If the player picks one of these girls, the next girl in that slot replaces her (GDD §7.2).
- **Operators, Option B:** the unpicked rivals who are not sector bosses: **4 in both MVP and Target**. Build plinths from the saved list length.
- **Operators, Option A:** the first five defeated girls appear as holograms in their gear-stripped plug suits; the others appear in the portrait strip (**PROPOSED**).
- **Ability balance (PROPOSED):** stolen abilities deal **60% HP damage and 50% posture damage** to the engine, capped at **90 HP per health segment**. See GDD §10.2.
- The results screen shows the chosen girl and roster version. The ending always uses the chosen girl.

*Written with Grok Bot, Jan 1, 2027.*
