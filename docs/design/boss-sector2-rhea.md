# Boss #2 — Sector 2 Foundry: Rhea and Noa, Slot 2 Substitutes for Iris — Build Spec

> **Updated for GDD v0.6.2 (Grok Bot, Jan 1, 2027):** scrap is XP, printer refinements are free, and both MVP and Target include Sector 2 and the acrobatics pack.

> **Engine:** Unity URP. **Source:** GDD v0.5.5, especially §4, §6, §7, §8.2, §8.6 and §13. If this spec and GDD v0.5.5 disagree, the GDD wins.
> **Values:** Unmarked numbers come from GDD v0.5.5. Values marked **proposed** are new implementation defaults. Whole tables or bullets marked **proposed** contain proposed values except where a value is identified as GDD. Steam-vent values are reused exactly from GDD §8.6, where that section marks them proposed.
> **Updated for GDD v0.5.9:** §13 defines Rhea's jazz timing. Fixed-second intro and transition timings are in §6.3 and §7.1.
> **Scope (GDD v0.6.2):** this document is the **slot 2 substitute build spec for Rhea and Noa**. **Iris is the default Sector 2 boss**. Rhea replaces Iris if the player picks Iris; Noa is the next reserve (§1.2). §1.2 retains only a short Iris summary; her dedicated spec, `boss-sector2-iris.md`, is the default slot 2 spec (GDD §8.2).
> **Builds:** Sector 2 is in **both MVP and Target**; MVP uses the shortened route in `sector2-greybox-spec.md`. Boss pacing budget: **5.5 min Target / 4.0 min MVP (PROPOSED)**, including learning and retries (GDD §11). Where this document's arena description differs from `sector2-greybox-spec.md` §5, use that greybox layout.
> **XP/scrap:** scrap is XP (**1 scrap = 1 XP**). `OnScrapIntake` credits the slot 2 boss reward of **100 XP/scrap**. Printer refinements are free.

## 1. Modular framework

| Layer | Data | What it holds for Rhea |
|---|---|---|
| Sector stats and rewards | `SectorData` for Sector 2 | HP, segments, posture, scrap, slot acrobatics reward |
| Fighting style | `BossArchetypeData` → `BossMoveData[]` | Brawler attacks, timing, hitboxes, damage, AI, telegraph colors |
| Girl presentation | `GirlData` → Rhea | Model, gauntlets and furnace core, palette, cosmetic VFX/audio, portraits, banter |

- Spawn the Sector 2 boss resolved by `BossSlotResolver`: **Iris → Rhea → Noa**, skipping the picked girl. Retries and reloads keep the saved girl.
- Keep Rhea's presentation in `GirlData`, separate from the Brawler moveset. Presentation data cannot change gameplay timings, hitboxes, damage or telegraph colors (GDD §7.1).
- Rhea is a clearly adult original woman on the shared adult humanoid rig: a forge-brawler powerhouse who is loud and loves a good fight. Original design only. No gore: damage and shutdown show sparks, broken armor parts and dimming lights. Livestream-safe throughout.
- Rhea's silhouette is built around her furnace chest core and hydraulic pile-driver gauntlets. She has visible cropped copper hair and wears a heavy plated exosuit. **She must not resemble Senator Armstrong:** she is not bald, wears no suit, and has no political imagery, symbols, slogans or borrowed catchphrases.
- GDD §6.1 names the palette colors but gives no hex values for Rhea or Noa. The named colors below are from §6.1; every palette and VFX hex in §1.1 and §1.3 is **proposed**.

### 1.1 Rhea presentation

| Field | Rhea (G2) |
|---|---|
| Weapon | Hydraulic pile-driver gauntlets + furnace chest core |
| Weapon sockets (**proposed**) | One gauntlet on each of `Weapon_L` and `Weapon_R`; furnace core on the chest socket |
| Palette (GDD §6.1) | Charcoal `#30343B` and furnace orange `#FF9F1C` |
| Look | Cropped copper hair, heavy plated exosuit. **Proposed:** copper hair `#B87333`, full armored trousers and heavy boots |
| VFX tint (**proposed**) | Furnace orange `#FF9F1C`: small embers, translucent amber steam and a thin orange shockwave. Phase 2 intensifies the furnace and exhaust |
| Cosmetic audio (**proposed**) | Heavy furnace roar, hydraulic pistons, metal anvil clank |
| Intro staging (**proposed**) | Walks in, ignites the furnace core and knocks her gauntlets together |
| Phase-change staging (**proposed**) | Furnace core opens and vents; she shifts into a wider stance |
| Defeat staging (**proposed**) | Kneels; furnace core dims; gauntlets lower |
| `kidnapping` | "Seize her. I'll warm up the foundry." |
| `bossIntro` | "Built anything for {chosen}? Let's test it." |
| `phaseChange` | "Still standing? Good. I hate short fights." |
| `defeat` | "Fine. Take the scrap. Ask her what she promised us." |
| `finalOperator` (not used in this fight) | "You really made it all the way down here!" |
| Nameplate and gear label | **Rhea — Sector 2**; **"Salvaged from Rhea"** |

- Rhea's orange is kept toward yellow-orange (hue about 35°, versus about 6° for red `#E0402F`). She uses neither interaction purple `#8E5BD8` nor the chosen girl's magenta.
- Rhea's gauntlets must not cover the fist or core telegraph overlays.

### 1.2 Fixed boss assignment (decided, GDD v0.6.1)

Peter decided on fixed boss slots with replacement. Default run: **Lian → Iris → Astra → Heptarch Engine**.

| Slot 2 chain | Reward |
|---|---|
| **Iris** (default) | Acrobatics pack + **Wheelstep Rhythm**, a capoeira-inspired kick style |
| **Rhea** (if Iris is picked) | Acrobatics pack flavoured as Rhea's furnace vents + **Foundry Piston** |
| **Noa** (next reserve) | Acrobatics pack flavoured as Noa's rig stabilizers + **Catchline Draw** |

The acrobatics pack is **wall run, wall jump, cliff dive and mid-air self-catch**. It always comes from slot 2. Rhea and Noa remain together as Sector 2 reserves; Noa appears in Option A or through the debug override under the normal one-pick rule.

#### Iris — default Sector 2 fight, interim summary only (PROPOSED)

- **Presentation:** adult airborne acrobat; sky blue and silver (**PROPOSED** sky blue `#6FB7E8`, silver `#C8CDD4`); twin hovering rings and back thruster fins. Gear label: **"Salvaged from Iris"**.
- **Stats:** Sector 2 slot stats, **2 × 360 HP**, posture **120**, **100 XP/scrap**. **No Titan phase.** MVP health for every slot 2 boss: **2 × 280 HP** (**decided by Peter, Jan 1**); Target is **2 × 360 HP**.
- **Phase 1:** white boomerang ring throws, both passes parryable; red thruster dive kick with a 3 m landing circle.
- **Phase 2:** add the red ring trap (2.5 m radius, closes after 1.2 s) and a white capoeira-inspired spinning kick launched from a perimeter wall. Iris lands within melee reach after aerial attacks.
- **Banter:** intro "{chosen} sends her love. Just kidding. I do!"; phase change "New trick! Watch closely."; defeat "Okay, okay! {chosen} said you'd be fun."
- **Defeat:** gear-tear starts at **0.90 s** after the final deathblow begins, with no Titan shrink (GDD §2.2).
- **Arena (PROPOSED):** keep the 28 m Foundry floor and open central 16 m. Add four **8 m × 6 m** marked perimeter wall panels and two **4 × 4 m**, **1 m** high side platforms with ramps. Iris demonstrates leaps from these walls; the player unlocks wall movement only after defeating her. Keep vents, entrance and exit clear. Rhea and Noa use the same arena.
- **Route before the arena (PROPOSED):** see `sector2-greybox-spec.md`. Sector 2 requires double jump for at least one **12 m level gap** and offers an optional **5 m** high cache platform. It must not require wall run, wall jump or cliff dive.
- Load the saved lineup; there is no seed display. Eight picks give eight lineups for QA.

### 1.3 Archetype reuse: Noa (optional override)

Noa (G4) can reuse this entire Brawler fight with cosmetic overrides only. She is a clearly adult original woman, and her weapons share Rhea's hitboxes.

| Field | Noa override |
|---|---|
| Archetype | American cowboy tomboy (v0.5.8); blunt, athletic, friendly trash talk |
| Weapon | Twin revolvers (v0.5.8; formerly heavy round shield-fists). Gun-kata kit in §12.2 |
| Palette (GDD §6.1) and look | Forest green `#2E6B4E` and matte ivory `#E8DFC8`; tied-back hair, armored athletic gear. **Proposed:** dark brown hair `#3B2A22` |
| VFX and audio (**proposed**) | Green `#55C98A` pressure pulses and steam from forearm vents; compressed-air bursts and metallic disc clanks |
| `kidnapping` | "Oh, come on. You picked {chosen}? Really?" |
| `bossIntro` | "You picked {chosen}? You didn't even spar with me first!" |
| `phaseChange` | "Okay, that one stung. Do it again." |
| `defeat` | "Ha! Fair win. Weird that {chosen} wasn't even scared, though." |
| `finalOperator` | "If I can't stop you myself, this thing will!" |
| Nameplate and gear label | **Noa — Sector 2**; **"Salvaged from Noa"** |

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **2** |
| HP per segment | **360** in Target (Phase 1 and Phase 2), nominal total 720. **MVP: 280 (decided by Peter, Jan 1)**, nominal total 560; a deathblow removes whatever remains in the current segment |
| Posture max | **120** in both phases; fills toward a break |
| Posture regen | **6/s**, starting after **3.0 s (180f)** without gaining posture |
| Low-HP regen | **3/s** (×0.5) while current segment HP is **below 30%**, i.e. below 108 HP in Target or **84 HP in MVP**. At exactly that threshold, still 6/s |
| Regen paused | For 3.0 s after any posture gain; never regenerates while Broken or ForcedBroken. **Proposed:** also paused during Deathblow, PhaseTransition, Intro and after player death |
| Overdrive | All of Phase 2: the boss takes **+20% posture damage** (×1.2). **Proposed:** applies to player attacks, parries and blocked player hits; does not change damage or posture given to the player. Move damage remains as listed |
| Posture break | 2.5 s (150f); timeout resets posture to 0 and grants 1.0 s (60f) armor |
| Forced break | At HP 0: clamp HP, cancel attack and hitboxes, set posture to 120, show deathblow prompt. **No timeout** |
| Movement speed (**proposed**) | Strafe/walk 2.5 m/s; approach run 6.0 m/s; turn rate 420°/s |
| Armor (**proposed definition**, same as Boss #1) | 1.0 s. No flinch and no 3-perfect stagger; posture gain is ignored. HP damage still applies, and reaching 0 HP still forces a break |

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

The boss posture column is before the Phase 2 ×1.2 overdrive multiplier. **Proposed:** only dodge i-frames or leaving the hitbox avoids a red attack.

### Player damage reference (GDD)

| Player move | HP damage | Posture damage to boss |
|---|---|---|
| Light 1 / Light 2 / Light 3 | 10 / 10 / 14 | 8 / 8 / 12 |
| Heavy (Rising Cut) | 25 | 30 |
| Aerial light (each of 2) | 8 | 6 |
| Aerial plunge | 22 | 25 |
| Dash strike | 12 | 10 |
| Iaido Draw (stretch) | 35 | 40 |

Upgrades apply on top, and Phase 2 overdrive multiplies the resulting posture damage by 1.2 (**proposed** order: base → upgrades → overdrive). Aerial parry is target tier (GDD §4.2 and §12) and disabled in MVP; gate it behind the existing feature flag and do not require it to finish this fight.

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
- **Telegraphs (existing design, GDD v0.5.5 §8 and §9.1):** white `#FFFFFF` = parryable, red `#E0402F` = unparryable, must dodge or jump. Only the per-attack colour assignments below marked proposed are new. Red telegraphs are visible at least **0.5 s before impact**. All red startups below are at least 0.8 s and show red from their first frame. Purple `#8E5BD8` is for interaction only and is never a telegraph.

### 3.1 Attack warnings (**proposed** presentation, except the GDD minimums and colors above)

- **Start:** on startup frame 0 of every hit, including each follow-up hit, fire `OnEnemyAttackStarted(bossId, attackId, telegraphColor)`. Show the colored overlay on the boss's fists and core, the matching floor decal, and an icon above the boss. Play the primary warning audio on the same frame.
- **White:** `#FFFFFF`, diamond icon, bright chime (`telegraph_white`). Delayed white attacks (Piston uppercut and Overdrive flurry 4) use the rising `telegraph_white_long`. The primary audio lead equals the chosen startup. Base values: shortest is 26f (0.43 s) for Overdrive flurry 2–3, and the longest white startup is 54f (0.90 s). With Rhea's §13 variants, white startups range from 20f (0.33 s) to 90f (1.50 s); adjust the warning audio to the chosen startup without delaying its start.
- **Red:** `#E0402F`, triangular icon, low two-note alarm (`telegraph_red`). The hard minimum is **30f (0.50 s)** of visible and audible warning before impact. Build minimum for this Brawler is **48f (0.80 s)**; linked and anti-turtle red attacks use the same full startup. Grabs are always red.
- **Pre-impact flash:** on every white hit, `OnTelegraphFlash` fires **12f (0.20 s)** before impact with a sharp white flash. An optional quieter white chime may play here. Red attacks may flash their triangle at the same lead, but do not play a white chime.
- **Cosmetic layers:** girl-colored trails and the hydraulic hiss are quieter layers on the same event and never replace the primary cue. The telegraph overrides the core color without blending (GDD §9.1). Rhea's orange glow must not appear as a floor outline.
- **Off-screen:** add an edge-of-screen indicator with the same color and icon if the boss is off-screen, and play that warning in 2D. Telegraph audio is never ducked.
- **Hold and clear:** keep the telegraph until the hit's active frames end. Clear it immediately on break, stagger, player death or reset, and fade interrupted tells. If interrupted before active frames, do not play the swing.
- **Clock and fairness:** warning timers use scaled gameplay time and pause with the game. Do not shorten startup to align an attack with music, and never change a hit's color after it starts.
- **Steam vents:** separate red floor outlines with inward-filling triangles and a rising hiss, **72f (1.20 s)** before the steam becomes active (§8.1).

## 4. Shared attack table

The startup values below are **base values**. For Rhea, apply the §13 variants at startup frame 0. Active and recovery times do not change.

HP damage, player posture and base tells come from GDD §8.2, except for the **proposed** Piston uppercut. Ground slam startup is also GDD (0.9 s), and Vent burst requires the player to stay beyond 3 m. Parry windows are GDD. **All other timing, audio cues, ranges, shapes and follow-ups in this table are proposed.** Boss posture is calculated from the GDD attack posture values. The GDD colors only Grab and toss and Charging shoulder ram explicitly as red; **proposed:** Piston jab → hook, Piston uppercut and Overdrive flurry are white, and Ground slam and Vent burst are red, matching their listed responses.

Overdrive boss values below include ×1.2. Keep fractional values; do not round. Each overdrive punch uses the same 18 base posture.

| Attack | Phase | Telegraph and tell | Startup / Active / Recovery | Perfect and normal parry windows | Correct response | HP damage | Posture damage | Range | Combo follow-up |
|---|---|---|---|---|---|---|---|---|---|
| **Piston jab → hook 1** — piston jab | 1, 2 | **White `#FFFFFF`.** Shoulder pulls back; white glint on the fist. Jab: short hydraulic hiss. | S: 42f (0.70 s)<br>A: 6f (0.10 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry | 15 | **Player:** perfect 0; normal 6.25; guard 15; hit 25<br>**Boss:** P1 perfect 37.5, normal 25; P2 perfect 45, normal 30; guard/hit 0 | Forward step 0.8 m; straight line 2.8 m long, 1.4 m wide, 0–2.2 m high | → Hook |
| **Piston jab → hook 2** — hook | 1 | **White `#FFFFFF`.** Elbow swings out; second white glint and hydraulic hiss. | S: 36f (0.60 s)<br>A: 8f (0.13 s)<br>R: 60f (1.00 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry again (fresh press) | 18 | **Player:** perfect 0; normal 7.5; guard 18; hit 30<br>**Boss:** P1 perfect 45, normal 30; guard/hit 0 | Forward step 0.6 m; 140° arc, 2.8 m, 0–2.2 m high | None; end string |
| **Piston jab → hook 2** — hook | 2 | **White `#FFFFFF`.** Same as Phase 1. | S: 33f (0.55 s)<br>A: 8f (0.13 s)<br>R: 60f (1.00 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry again (fresh press) | 18 | **Player:** perfect 0; normal 7.5; guard 18; hit 30<br>**Boss:** P2 perfect 54, normal 36; guard/hit 0 | Forward step 0.6 m; 140° arc, 2.8 m, 0–2.2 m high | 25% link roll: Grab and toss or Vent burst (§5.3); otherwise end |
| **Piston uppercut** (**proposed** move) | 1, 2 | **White `#FFFFFF`.** Dips her knees, lowers one fist and holds; white glint; long rising tone. | S: 54f (0.90 s)<br>A: 6f (0.10 s)<br>R: 54f (0.90 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Wait, then parry | 20 | **Player:** perfect 0; normal 5.5; guard 13.2; hit 22<br>**Boss:** P1 perfect 33, normal 22; P2 perfect 39.6, normal 26.4; guard/hit 0 | Forward step 1.0 m; 80° arc, 2.6 m, 0–2.8 m high | None |
| **Ground slam** | 1, 2 | **Red `#E0402F`.** Both fists overhead, **0.9 s (GDD)**; inner red circle and outer red ring on the floor; low alarm. | S: 54f (0.90 s)<br>A: 24f (0.40 s)<br>R: 72f (1.20 s) | None | Dodge away from the inner circle; jump over the shockwave ring | 28 | **Player:** hit 40<br>**Boss:** 0 | Inner 360°, radius 2.5 m, 0–2.5 m high; then expanding ring to 6.0 m, 0–0.6 m high. At most one hit per slam | None |
| **Grab and toss** | 1, 2 | **Red `#E0402F`.** Red glow, arms open, steps in; red wedge on the floor; low alarm. | S: 48f (0.80 s)<br>A: 8f (0.13 s)<br>R: 66f (1.10 s) | None | Dodge sideways, or leave the wedge; unparryable | 30 | **Player:** hit 20<br>**Boss:** 0 | Step 1.2 m before capture; 70° arc, 2.4 m, 0–2.2 m high | On capture: 30f (0.50 s) toss, then recovery; on miss: recovery |
| **Charging shoulder ram** | 2 | **Red `#E0402F`.** Crouches; core is overridden with red telegraph; red lane on floor; low alarm. | S: 54f (0.90 s)<br>A: 24f (0.40 s)<br>R: 72f (1.20 s) | None | Dodge sideways | 26 | **Player:** hit 35<br>**Boss:** 0 | Charge up to 10 m; hitbox 2.0 m wide, 2.6 m high | None |
| **Overdrive flurry 1** | 2 | **White `#FFFFFF`.** Core opens and vents cosmetic steam; fists glow white; hydraulic hiss. | S: 42f (0.70 s)<br>A: 4f (0.07 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry | 10 | **Player:** perfect 0; normal 4.5; guard 10.8; hit 18<br>**Boss:** P2 perfect 32.4, normal 21.6; guard/hit 0 | Forward step 0.5 m; thrust line 2.8 m long, 1.4 m wide, 0–2.2 m high | → Overdrive flurry 2 |
| **Overdrive flurry 2–3** | 2 | **White `#FFFFFF`.** Alternating fists pull back; white flash and short chime before each punch. | S: 26f (0.43 s)<br>A: 4f (0.07 s)<br>R: — | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Parry each punch to the rhythm | 10 | **Player:** perfect 0; normal 4.5; guard 10.8; hit 18<br>**Boss:** P2 perfect 32.4, normal 21.6; guard/hit 0 | Forward step 0.4 m per hit; thrust line 2.8 m long, 1.4 m wide, 0–2.2 m high | → next punch; after hit 3 → hit 4 |
| **Overdrive flurry 4** — delayed punch | 2 | **White `#FFFFFF`.** Plants back foot and holds the fist cocked back; bright white flash; longer rising tone. | S: 54f (0.90 s)<br>A: 8f (0.13 s)<br>R: 66f (1.10 s) | **Perfect:** 0–6f (0–0.10 s)<br>**Normal:** 7–12f (>0.10–0.20 s) | Wait, then perfect parry | 10 | **Player:** perfect 0; normal 4.5; guard 10.8; hit 18<br>**Boss:** P2 perfect 32.4, normal 21.6; guard/hit 0 | Forward step 1.2 m; thrust line 3.2 m long, 1.6 m wide, 0–2.2 m high | None; end string |
| **Vent burst** | 2 | **Red `#E0402F`.** Kneels, core opens; red 3 m circle centered on her; low alarm and rising pressure hiss. | S: 48f (0.80 s)<br>A: 12f (0.20 s)<br>R: 60f (1.00 s) | None | Leave the circle: stay beyond 3 m. Dodge through the burst with i-frames | 20 | **Player:** hit 25<br>**Boss:** 0 | 360°, radius 3.0 m inclusive, 0–3.0 m high | None |

### Tracking and movement during attacks (**proposed**)

- During startup, the boss turns toward the player until the last **12f (0.20 s)** before the active frames, except the grab and ram noted below. After lock, direction is fixed.
- Combo follow-up hits track only up to 45° per hit during their startup, then lock for the final 6f (0.10 s).
- Forward steps occur evenly over the active frames, using swept movement. Clamp every movement to the arena boundary, keeping the boss root within **13.4 m** of the center.
- **Ground slam:** the inner circle is centered on the boss and shows the whole outer 6.0 m ring during startup. The marker stays centered on her; she does not step. Inner hitbox is active for the first **6f (0.10 s)**. The shockwave runs for all **24f (0.40 s)**, expanding linearly from 2.5 m to 6.0 m. Use a swept radial test. The inner hit and shockwave share one hit record, so a player takes 28 HP and 40 posture at most once. A player whose feet are above 0.6 m clears the shockwave. Player jump height is 2.2 m; a jump does not clear the inner hit.
- **Grab and toss:** tracks for the first 30f, then locks for the final **18f (0.30 s)**. She steps 1.2 m during those final 18f; this replaces the default active-frame step for this move. On capture, close the hitbox and resolve 30 HP and 20 posture once through `OnParryResolved`. Lift the player and toss them over **30f (0.50 s)**, releasing them **3.0 m** from the boss along her forward direction, clamped inside the arena. The toss deals no additional damage and is followed by the normal 66f recovery. If the landing point is inside a steam vent, release the player 3.0 m from the boss toward the arena center instead. If no player is captured, go directly to recovery.
- If the boss is broken during the toss, or either fighter dies, release the player immediately on the floor without further damage.
- **Charging shoulder ram:** lane follows the player for the first 36f, then locks for the final **18f (0.30 s)**. She travels along that lane during the 24 active frames, stopping at the arena boundary. The ram is 2.6 m high, above the 2.2 m basic jump, so the player must dodge sideways.
- **Vent burst:** centered on the boss and fixed in place. The player at exactly 3.0 m is hit; beyond 3.0 m is safe. Jumping does not clear its 3.0 m height.
- **Gap between combo impacts (base values; see §13.2 for variants):** Piston jab → hook is 42f (0.70 s) in Phase 1 and 39f (0.65 s) in Phase 2. Overdrive hits 1→2 and 2→3 are 30f (0.50 s) apart; hit 3→4 is 58f (≈0.97 s). These exceed the 0.30 s spam threshold when the player parries close to each impact.
- Dodge (GDD): 5.0 m in 0.18 s, cooldown 0.45 s starting at dash start, i-frames 0.00–0.20 s (protection continues for 0.02 s after dash movement ends at 0.18 s).

### Perfect-parry recoil inside combos (**proposed resolution**)

The boss starts these reactions and applies parry posture only by listening to `OnParryResolved`.

- GDD §4.2 gives every perfect parry a 0.4 s (24f) attacker recoil. GDD §8.2 asks the player to parry each hit of a string. To satisfy both:
  - **Non-final hit:** close that hit's hitbox immediately. Play the 0.4 s recoil on an upper-body layer while the legs and root begin the next hit. The next hit still starts on its listed schedule.
  - **Final or single hit:** enter Recoil for 0.4 s. This counts as the first 0.4 s of recovery; the remaining recovery follows, so total recovery does not change.
  - **Third consecutive perfect parry:** overrides both and causes the stagger in §6.2.

<!-- posture-matrix:start -->

### 4.1 Posture damage matrix — player and Sector 2 Brawler

Posture starts at **0** and fills toward a break. Values are per hit, for base characters without upgrades. **(proposed)** marks new values or behavior. Keep fractional values; do not round. Apply upgrades afterward; overdrive then applies in Phase 2.

**(a) Player attacks on the boss**

| Player attack | Clean hit → boss posture | Blocked by boss → boss posture | Player posture from either | Boss HP damage if blocked |
|---|---|---|---|---|
| Light 1 | P1 8; P2 9.6 | P1 4; P2 4.8 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Light 2 | P1 8; P2 9.6 | P1 4; P2 4.8 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Light 3 | P1 12; P2 14.4 | P1 6; P2 7.2 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Heavy (Rising Cut) | P1 30; P2 36 | P1 15; P2 18 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Aerial light (each of 2) | P1 6; P2 7.2 | P1 3; P2 3.6 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Aerial plunge | P1 25; P2 30 | P1 12.5; P2 15 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Dash strike | P1 10; P2 12 | P1 5; P2 6 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |
| Iaido Draw (stretch) | P1 40; P2 48 | P1 20; P2 24 **(proposed)** | 0 **(proposed)** | 0 **(proposed)** |

**Proposed:** a boss block reduces the player's posture damage to 50% before overdrive and prevents HP damage. The Brawler's current AI has no blocking state, so this defines blocked hits without changing attack selection. If a boss block is added to her AI, add its animation and audio then. Deathblow removes the current segment and adds 0 posture damage **(proposed)**. During armor, all posture gain to the boss is 0.

**(a, continued) Player parries on the Brawler, and (b) Brawler attacks on the player**

All boss-posture calculations below use the GDD multipliers; the Piston uppercut itself is **proposed**. Phase 2 values include overdrive.

| Brawler attack (each hit) | Normal parry → boss | Perfect parry → boss | Boss if guarded or hit lands | Guarded → player | Normal parry → player | Perfect parry → player | Hit lands → player | Avoided → both |
|---|---|---|---|---|---|---|---|---|
| Piston jab → hook 1 — piston jab (phase 1) | 25 | 37.5 | 0 | 15 | 6.25 | 0 | 25 | 0 |
| Piston jab → hook 1 — piston jab (phase 2) | 30 | 45 | 0 | 15 | 6.25 | 0 | 25 | 0 |
| Piston hook (phase 1) | 30 | 45 | 0 | 18 | 7.5 | 0 | 30 | 0 |
| Piston uppercut (phase 1) | 22 | 33 | 0 | 13.2 | 5.5 | 0 | 22 | 0 |
| Piston uppercut (phase 2) | 26.4 | 39.6 | 0 | 13.2 | 5.5 | 0 | 22 | 0 |
| Ground slam (red, phases 1, 2) | 0 | 0 | 0 | 40 | 40 | 40 | 40 | 0 |
| Grab and toss (red, phases 1, 2) | 0 | 0 | 0 | 20 | 20 | 20 | 20 | 0 |
| Charging shoulder ram (red, phases 2) | 0 | 0 | 0 | 35 | 35 | 35 | 35 | 0 |
| Overdrive flurry 1 (phase 2) | 21.6 | 32.4 | 0 | 10.8 | 4.5 | 0 | 18 | 0 |
| Overdrive flurry 2–3 (phase 2) | 21.6 | 32.4 | 0 | 10.8 | 4.5 | 0 | 18 | 0 |
| Overdrive flurry 4 — delayed punch (phase 2) | 21.6 | 32.4 | 0 | 10.8 | 4.5 | 0 | 18 | 0 |
| Vent burst (red, phases 2) | 0 | 0 | 0 | 25 | 25 | 25 | 25 | 0 |
| Steam vent (red, phase 2) | 0 | 0 | 0 | 15 | 15 | 15 | 15 | 0 |

Red attacks cannot be guarded or parried: a parry attempt or guard counts as a full hit, deals full HP damage and the listed posture, and ends guard. The table fills those cells with the actual result. Red attacks deal 0 posture to the boss because they cannot be parried. Avoided means a successful dodge, i-frames, jump or miss.

**(c) Regeneration and breaks**

| Rule | Player | Sector 2 Brawler |
|---|---|---|
| Maximum posture | 100 | 120 in both phases |
| Regeneration in combat | 15/s | 6/s at current-segment HP ≥108 (30% of 360); 3/s below 108 |
| Regeneration out of combat | 30/s (×2); out of combat after 4.0 s with no active encounter and no damage or posture dealt or received **(proposed definition)** | Boss fight is always in combat; 6/s or 3/s as above **(proposed)** |
| Delay before regeneration | 1.5 s after last posture gain | 3.0 s after last posture gain |
| What restarts the delay | Any posture gain >0; perfect parries and avoided attacks do not restart it **(proposed)** | Any posture gain >0, including a blocked player hit **(proposed clarification)** |
| Regeneration pauses | Player stagger, pause menu, cutscenes and hit-stop **(proposed)**; guarding alone does not pause regeneration | Broken and ForcedBroken; also stagger, Deathblow, PhaseTransition, Intro, after player death, pause menu and hit-stop **(proposed)** |
| Posture break threshold and duration | 100 → staggered 1.2 s (72f) | 120 → broken 2.5 s (150f), open to deathblow |
| Posture during and after break | Hold at 100 and ignore further posture gain during stagger **(proposed hold value)**; reset to 0 when stagger ends | Hold at 120 and ignore further posture gain **(proposed)**; reset to 0 if the break times out or a deathblow advances to the next phase |
| After the break | +25% damage on the next HP-damaging hit; expires 2.0 s after stagger ends | 1.0 s armor after timeout recovery or after a phase transition; armor ignores posture gain but HP damage still applies **(armor definition proposed)** |
| Other stagger | 1.2 s posture stagger only; no separate stagger | 3 consecutive perfect parries → 1.5 s (90f) stagger; posture is retained and normal hits add posture; regeneration is paused during stagger and resumes afterward once the 3.0 s delay has elapsed **(proposed)** |
| Forced break at HP 0 | Player dies at 0 HP; no forced-break state | Set posture to 120 immediately; no timeout, lasts until deathblow; regeneration 0 |
| Timer clock | Scaled gameplay time | Scaled gameplay time |

**Clean perfect parries to break a fresh Brawler** (posture meter at 0, no other damage, no armor, no regeneration):

| Sequence | Boss posture progression | Count to reach 120 |
|---|---|---|
| Phase 1: jab, hook, then jab | 37.5 → 82.5 → 120 | **3 perfect parries**; the third is a break, not a stagger |
| Phase 2: jab, hook, then jab | 45 → 99 → 144, clamped to 120 | **3 perfect parries** |
| Phase 2: Overdrive flurry, then a later overdrive punch | 32.4 → 64.8 → 97.2 (1.5 s stagger) → 120 on the fourth | **4 perfect parries** |
| Normal parries on repeated jab → hook strings, for comparison | P1: 25 → 55 → 80 → 110 → 125. P2: 30 → 66 → 96 → 132 | Phase 1: **5**; Phase 2: **4** |
| Phase 2 normal parries on Overdrive flurry | 21.6 × 5 = 108, then 120 on the sixth | **6 normal parries** |

**Scripted timing (calculated):** in Phase 1, perfect-parry the jab and hook (0 s, 0.70 s). The hook's recovery is 1.00 s, followed by the combo's 1.20 s cooldown (longer than the 0.90 s neutral interval) and the next jab's 0.70 s startup: **3 perfect parries, 3.60 s of gameplay time**. In Phase 2: 0.65 s + 1.00 s recovery + 0.80 s cooldown + 0.70 s = **3.15 s**. Add 0.20 s real time for the two earlier perfect-parry hit-stops if none overlap. The gap before the third parry is 2.90 s in Phase 1 and 2.50 s in Phase 2, both under the 3.0 s regeneration delay. Random AI or player positioning can make a normal playthrough longer.

**Audio and Unity (proposed):** emit `OnBossPostureChanged` with the resulting posture and maximum after every nonzero change. Enemy attacks contacting the player play their contact audio and VFX only from `OnParryResolved` (§10.3). Player attacks on the boss emit `OnPlayerAttackResolved`. Use distinct sounds for a clean player hit, a blocked player hit, an armored hit, a normal parry, a perfect parry, a player guard, a hit on the player, and a posture break. If the boss blocks, play only the boss-block sound; if an attack is avoided, play no posture-impact sound. Store these values as per-move and per-hit data in Rhea's Brawler archetype.

<!-- posture-matrix:end -->

## 5. AI behavior (**proposed**)

### 5.1 Spacing

Distance is measured horizontally between the centers of the two character roots.

| Band | Distance | Behavior |
|---|---|---|
| Close | 0–1.5 m | Hold ground or short backstep; can attack normally |
| Preferred | 1.5–2.6 m | Strafe around the player, face them, choose attacks |
| Mid | 2.6–5.0 m | Walk in, or use an attack valid at that distance |
| Far | 5.0 m+ | Run toward the player, or use Charging shoulder ram in Phase 2 |

- Strafe for a short neutral interval before each attack: **Phase 1: 54f (0.90 s); Phase 2: 36f (0.60 s)**. If no attack is valid, keep repositioning and recheck every 10f.
- Reverse strafe direction every 1.0–2.0 s. Near the arena edge (within 2 m), strafe toward the center.
- First attack of each phase: if the player is within 3.0 m, use **Piston jab → hook**; otherwise approach until it is valid. This gives a readable white opener.
- The Brawler summons no adds.

### 5.2 Selection weights and cooldowns

Weights are relative. Filter out moves that are on cooldown, out of range, or unavailable in the current phase, then roll among the rest. Cooldown starts when the move ends or is interrupted.

| Move | Selection range | Phase 1 weight | Phase 2 weight | Cooldown |
|---|---|---|---|---|
| Piston jab → hook | 0–3.0 m | 50 | 30 | Phase 1: 1.2 s; Phase 2: 0.8 s |
| Piston uppercut | 0–2.8 m | 25 | 15 | 3.0 s |
| Ground slam | 0–3.5 m | 15 | 15 | 5.0 s |
| Grab and toss | 0–2.8 m | 15 | 12 | 5.0 s |
| Charging shoulder ram | 4.0–10.0 m | 0 | 25 | 5.0 s |
| Overdrive flurry | 0–3.0 m | 0 | 30 | 4.0 s |
| Vent burst | 0–2.0 m | 0 | 10 | 6.0 s |

- Do not use the same move more than twice in a row, unless it is the only valid move.
- Do not start two red moves in a row unless the only valid moves are red; this includes linked moves. If a white move is valid, use the remaining white moves after a red move.
- Use a dedicated combat RNG for Rhea's attack selection.
- Phase 2 speed-up comes from the shorter neutral interval, shorter jab cooldown and shorter hook startup. Damage and parry windows stay the same. Ground slam remains 0.9 s.

### 5.3 Linking moves in Phase 2

- After the hook, if the player did not perfect-parry that hit, roll **25%** to link instead of playing the full recovery.
- After 12f (0.20 s) of recovery: if the player is within 2.0 m, choose Vent burst; if the player is beyond 2.0 m and within 2.8 m, choose Grab and toss; provided the chosen move is off cooldown and not blocked by the steam-vent rule. Otherwise finish normal recovery.
- The linked move plays its **full red startup**. No link can start another link.
- A perfect parry on the final hit, any stagger, or any break cancels the link.

### 5.4 Punish windows

| Opportunity | Safe punish time | Notes |
|---|---|---|
| Piston jab → hook ends | 60f / 1.00 s | After the hook, unless linked in Phase 2 |
| Piston uppercut ends | 54f / 0.90 s | |
| Ground slam ends | 72f / 1.20 s | |
| Grab and toss ends | 66f / 1.10 s | After the 0.50 s toss if it captured the player |
| Charging shoulder ram ends | 72f / 1.20 s | |
| Overdrive flurry ends | 66f / 1.10 s | |
| Vent burst ends | 60f / 1.00 s | |
| 3-perfect stagger | 90f / 1.50 s (GDD) | Free hits |
| Posture break | 150f / 2.50 s (GDD) | Deathblow available |
| Forced break | Until deathblow (GDD) | Deathblow available |

- Player attacks do **not** interrupt an active boss move or its recovery, except when they cause a posture break or HP 0. Show a small additive flinch and play hit feedback only. Rhea also has super armor on the moves in §12.1, separate from the 1.0 s armor after a phase transition or a normal break timeout; Noa has no super armor.
- Ground slam, Grab and toss and Charging shoulder ram leave her exposed; do not let her cancel recovery into another attack.

### 5.5 Anti-turtle

- **Guarding:** if the player holds guard continuously for **1.5 s** and is within 6 m, queue a red punish. Within 2.8 m, use **Grab and toss**; between 2.8 and 3.5 m, use **Ground slam**; beyond 3.5 m, use **Charging shoulder ram** in Phase 2 if at least 4.0 m away, otherwise approach until Ground slam is valid.
- **Passive distancing:** if the player stays beyond 8 m for **3.0 s** without the boss attempting a long-range attack, queue Charging shoulder ram in Phase 2 if within 10 m. In Phase 1, or beyond 10 m, run toward the player.
- Anti-turtle attacks never interrupt the boss's current move or a punish/stagger/break window. They take priority at the next selection point and reuse existing red moves, so no new attack animation is needed.
- Anti-turtle cooldown: **6.0 s**. It may bypass the selected move's own cooldown and the no-consecutive-red rule. Always show the full red telegraph. It still respects the steam-vent warning rule.
- Guarding also drains the player's posture normally; the anti-turtle rule adds pressure before that.

### 5.6 Steam-vent behavior

- The Brawler **does not exploit** the steam vents. Her selection weights do not depend on whether the player is in a vent, she cannot trigger or extend a vent, and her attacks do not push the player toward one. Grab and toss avoids releasing the player into a vent (§4).
- The boss is **immune** to steam vents and can walk or charge across them.
- During Idle and Approach in Phase 2, she steers around vents that are warning or active, and if standing in one she moves toward the center, so her silhouette and telegraphs stay readable. This does not alter an attack already started.
- While the vents are in their **warning** state, filter red moves out of selection, links and anti-turtle. Select a white move or reposition. This reduces overlapping red warnings. If a red move has already started, the vent controller delays its new warning instead (GDD §8.6).

## 6. Phases and stagger

### 6.1 Phase trigger

- The fight starts in Phase 1. **Phase 2 starts only after a deathblow removes segment 1**, whether that deathblow came from a posture break or from reaching 0 HP.
- Reaching 0 HP alone does not change phase.
- Phase 2 enables overdrive (+20% posture damage taken), Charging shoulder ram, Overdrive flurry, Vent burst, faster chaining, stronger personal VFX and the two steam vents. Overdrive lasts until the end of the fight or a retry. During the following 1.0 s armor, the boss still takes 0 posture damage.

### 6.2 Three perfect parries in a row

- **3 perfect parries in a row → stagger for 1.5 s (90f), free hits** (GDD §8.1; **proposed:** reuse this rule for the Brawler).
- **Proposed counting rules:**
  - Count consecutive perfect parries across moves and across the gap between moves.
  - A normal parry, guard or received hit, including steam-vent damage, resets the count to 0.
  - Successfully dodging or jumping over an attack, or an attack that misses, leaves the count unchanged.
  - Reset to 0 when the stagger starts, on any break, on phase change and on retry.
  - Apply posture damage first. If that same parry fills posture to 120, enter Broken instead of the normal stagger.
  - During armor, perfect parries still protect the player and give Focus, but do not add to the count.
- Stagger cancels remaining hits and disables boss hitboxes. It is not itself a deathblow opening. If player damage during the stagger fills posture or reduces HP to 0, convert to the corresponding break.

### 6.3 Phase transition event

**v0.5.9:** the intro, retry and phase transition use **fixed seconds** and no longer depend on 160 BPM bars. The music may keep a **160 BPM swing groove** (4/4, loose long-short swing percussion) as ambience (**PROPOSED**). This replaces the earlier industrial percussion and heavy-guitar direction. Music production is on hold while Peter and Elf decide who owns it, so 160 BPM is a timing target, not a final track.

| Sequence | Duration (**fixed seconds**, v0.5.9) | Timing |
|---|---|---|
| First intro | **6.00 s** (360f) | Nameplate at **3.00 s** |
| Retry intro | **3.00 s** (180f) | Nameplate at start |
| Non-final deathblow + phase transition | **3.00 s** (180f) | From the start of the deathblow |

| Item | Behavior |
|---|---|
| Duration (**proposed**) | **3.00 s total (180f, fixed seconds)**, measured from the **start of the non-final deathblow** to the start of Phase 2. The deathblow and its lock take 0–0.90 s (plus its 0.12 s hit-stop); the **PhaseTransition Timeline is the remaining portion, ending at 3.00 s** |
| Clock (v0.5.9) | Drive intro and non-final deathblow/phase-transition sequences from a **fixed-seconds timer**, paused only by the pause menu. The timer does not depend on the music being present. The 0.12 s deathblow hit-stop still freezes the characters at impact; keep the deathblow animation and lock at its own 0.90 s of animation time, then absorb that 0.12 s into the following phase-transition animation so Phase 2 still starts at 3.00 s. The phase-transition animation therefore lasts **49/25 s = 1.98 s** with the standard hit-stop (21/10 s = 2.10 s if no hit-stop occurs). Music stays at pitch 1 during hit-stop |
| Invulnerability | **Invulnerable for the whole 3.00 s**, covering the deathblow and the transition, for both fighters. No boss hitboxes. Ends when Phase 2 starts |
| Action (**proposed**) | Boss hops back 2.0 m toward the arena center, opens her core or vents and raises both fists. Both fighters' damage is disabled; the player can move but cannot attack |
| Banter slot | `phaseChange`. Rhea: **"Still standing? Good. I hate short fights."** Subtitle and portrait from Rhea's `GirlData` |
| Arena change | Steam vents are safe throughout the transition and remain disabled until `OnPhaseChanged`. No geometry change. Boss cosmetic VFX intensify. No Titan growth in Sector 2 |
| Reset | Posture 0; segment 2 filled to 360 HP; perfect-parry counter 0; cooldowns cleared (**proposed** for counters and cooldowns) |
| Music (**proposed**) | At the **start** of the non-final deathblow, not on impact, begin a new 3.00 s transition section and fade out Phase 1 over 0.375 s. The deathblow sting still plays immediately on `OnDeathblowImpact` at 0.40 s. At 3.00 s, start Phase 2 music. Cancel the scheduled start on encounter reset |
| End | At **3.00 s**: enable Phase 2, fire `OnPhaseChanged`, and start **1.0 s armor** (GDD), ending at **4.00 s**. Then neutral spacing and the Phase 2 opener |

## 7. Intro, deathblow and defeat

### 7.1 Intro (**proposed** staging)

1. Player crosses the boss gate after the printer checkpoint. The gate closes, squad combat is disabled in the arena, and the encounter initializes with Rhea.
2. Place the player at the entrance marker **(0, 0, −6)** and Rhea at the boss marker **(0, 0, 2)**, **8 m apart**.
3. On the first encounter, fade Sector 2 music out over **fixed 0.50 s** (outside the intro Timeline). Then start the Brawler intro music and the shared intro Timeline together, bound to Rhea. **First-encounter Timeline: fixed 6.00 s (360f).** Fire `OnBossIntroStarted` at the start.
   - **0–3.00 s:** Rhea walks forward and her furnace core builds to a glow.
   - **3.00 s (180f):** fire `OnBossNameplate` and slam the nameplate onto the screen: **Rhea — Sector 2**.
   - **3.00–6.00 s:** Rhea knocks her gauntlets together and takes her fighting stance.
4. Play `bossIntro`: **"Built anything for {chosen}? Let's test it."** If the subtitle is still displayed when control returns, let it continue over gameplay.
5. Blend to the lock-on Cinemachine camera over the last **0.4 s** of the Timeline (first intro: 5.60–6.00 s; retry: 2.60–3.00 s). At the end of the fixed duration, enable combat, start Phase 1 music and face both fighters toward each other.
6. The first intro is skippable only after the first viewing. On **retry**, play a shortened **fixed 3.00 s (180f)** Timeline with the 3.00 s retry intro sting, without repeating the line. Show the nameplate at the start of this short version. It becomes **skippable after the first 0.5 s**. Skipping places both fighters in their final poses and starts Phase 1 music and combat immediately, once, with a direct cut to the lock-on camera.
7. Both fighters take no damage during the intro: **6.00 s** for the first encounter and **3.00 s** for a retry. A permitted skip ends this protection when combat starts.
8. Intro Timelines use the pause-aware fixed-seconds timer, unaffected by hit-stop. Pause the music and Timeline together.
9. **Audio follow-up (v0.5.9):** music production is on hold while Peter and Elf decide who owns it. Later, create a loose swing track for Rhea with a 160 BPM timing target (**PROPOSED**), a **6.00 s** first-intro sting with an accent on the nameplate slam at 3.00 s and a drum fill into Phase 1 at 6.00 s, a **3.00 s** retry intro, and a **3.00 s** phase transition. If Audio chooses another tempo, fit the music to these fixed gameplay seconds.

### 7.2 Break and deathblow

1. **Trigger.**
   - **Posture break:** posture reaches 120 while HP > 0. Boss cancels her attack, disables hitboxes and enters **Broken for 2.5 s**. HP damage during this state still counts. If the player deals no deathblow before time runs out, she recovers, posture resets to 0 and she gains 1.0 s armor.
   - **Forced break:** any non-deathblow damage that reduces HP to 0 clamps HP at 0, cancels the current attack and hitboxes, sets posture to 120 and enters **ForcedBroken**. This includes damage during a normal break: convert immediately to ForcedBroken. She takes no further damage and cannot recover. **The prompt never expires.**
2. **Prompt.** Show Deathblow input (**E** / RB / R1). Interaction purple `#8E5BD8` may mark this prompt; it is not an attack warning.
   - Normal break: available within **2.2 m**.
   - Forced break: prompt is visible across the arena. Within **6.0 m**, pressing Deathblow dashes the hero to her. Beyond 6.0 m, an on-screen marker points toward her.
   - **Proposed:** normal-break prompt shows a draining ring; forced-break prompt has no timer.
3. **Input.** Only a **fresh Deathblow press** after the prompt appears triggers it. Discard buffered or held input from before the break. If the player is dead, do not accept a deathblow.
4. **Start.** Enter Deathblow. Lock the segment index, disable all combat hitboxes and make the hero invulnerable. Total duration **0.9 s (54f)**, including the approach dash. Both player and boss stay locked until this ends. For a non-final deathblow, also start the 3.00 s music-synced sequence in §6.3.
5. **Cinematic (proposed staging).** Play the shared deathblow PlayableDirector, binding hero and Rhea at runtime.
   - **0–0.12 s (0–7.2f):** hero aligns to a point in front of the boss; for a forced break, this is the **player's approach dash**. [`player-controller-tuning.md`](player-controller-tuning.md) §7.4 owns this movement: `deathblowApproachTime` = **0.12 s** and `deathblowStandDistance` = **1.0 m**. Use a short trail.
   - **0.12–0.40 s (7.2–24f):** side-angle Cinemachine shot. At **24f (0.40 s)**, the hero's `OnDeathblowImpact` animation event fires the cut through Rhea's furnace-core lock, with white-gold flash and sparks.
   - **24–42f (0.40–0.70 s):** hero passes beside the boss; she buckles.
   - **42–54f (0.70–0.90 s):** hero sheathes; blend back to gameplay camera.
   - Use a low, stable camera with no more than one small Cinemachine Impulse at impact. Respect the game's camera-shake setting if present.
6. **Remove segment.** The cut applies at **0.40 s (frame 24)**, the impact frame, through the hero's animation event `OnDeathblowImpact`. That event removes the HP segment exactly once and fires the 0.12 s hit-stop, camera shake and audio sting together. The animation continues from 0.40 s to **0.90 s (frame 54)** as follow-through and recovery. Player and target stay locked until 0.90 s. Ending the animation only releases the lock; it must not apply the cut. Only the hero's clip carries this animation event; the encounter controller forwards it once with the locked segment and `isFinal`. Do not apply damage math to kill her.
   - Do not remove the segment or replay impact effects at 0.90 s.
   - **Segment 1:** play PhaseTransition (§6.3) after the deathblow ends.
   - **Segment 2:** play the final defeat sequence below.
7. **Final kill.** Only a deathblow on the final segment can lead to Shutdown. Direct damage, reflected projectiles, Focus moves, hazards and falls only reduce HP to 0 and force a break.

**Same-frame resolution (proposed):** if a player hit brings both posture to max and HP to 0, use ForcedBroken. If the player and boss reach 0 HP in the same tick, process the boss's hit on the player first; if the player dies, the encounter ends in player death. Process hazards after boss attacks and before breaks on the same tick; once a break starts, cancel hazard damage.

### 7.3 Defeat and gear (**proposed** staging)

1. Final deathblow moves the boss to **Shutdown**. Disable AI and all hitboxes. Shut down any remaining hostile effects, including both steam vents.
2. **v0.6.0:** after the final deathblow lock ends at **0.90 s**, play the **2.5 s** gear-tear beat in GDD §2.2, which replaces the previous 2.5 s defeat Timeline. Her furnace core dims. Afterwards she is in her full-coverage plug suit with her signature gear removed (GDD §2.3) and kneels. No gore.
3. Play `defeat`: **"Fine. Take the scrap. Ask her what she promised us."**
4. **v0.6.0:** award the following rewards once through the GDD §2.2 gear-tear timeline (0.90 s tear, 1.30 s acquisition), without spawning a second collectable. The previous fallback spawn point was 1.5 m in front of her, clamped inside the arena:
   - **v0.6.1:** refit the defeated girl's gear onto the hero immediately → **acrobatics pack** + Iris **Wheelstep Rhythm**, Rhea **Foundry Piston**, or Noa **Catchline Draw**. No printing cost. Label: **"Salvaged from {girl}"**.
   - **100 XP/scrap**.
5. **Proposed collection:** auto-collect rewards when the defeat sequence ends, so the player cannot leave without them. Write `claimed_gear` and scrap to run state idempotently.
6. Open the exit to the post-boss printer and create the post-boss checkpoint. Restore time scale and gameplay camera. Then show the shared operator comm and the chosen girl's foreshadowing message (GDD §6.3). After the printer, the hero takes the downward transfer lift to the **Crown Anchor** at the top of the inverted Crown Spire.

**v0.6.0 events (PROPOSED):** `OnBossGearTearStarted(bossId, gearId)`, `OnBossGearTear(bossId, gearId)` at the tear frame, `OnBossStrippedState(bossId, stripped)`, `OnBossGearAcquired(bossId, gearId)` and `OnBossGearTearEnded(bossId, skipped)`. Timings, skipping and framing follow GDD §2.2. The gear-tear beat never runs after a non-final deathblow.

### 7.4 Player death and retry

- Respawn at the **boss gate checkpoint**. Keep scrap.
- Reset the boss completely: both segments **360 HP in Target / 280 HP in MVP (decided by Peter, Jan 1)**, posture 0, Phase 1, the same resolved slot 2 girl, no rewards. Both steam vents are disabled and dark. **Proposed:** clear all AI counters, cooldowns, held grabs, telegraphs and time effects. Restore her normal fight outfit and signature gear.

## 8. Arena requirements (**proposed**)

| Item | Requirement |
|---|---|
| Layout | Open circular platform, **28 m diameter** (14 m radius, GDD), built on the **2 m module**, flat floor. Keep the central **16 m** free of obstacles; place the four perimeter wall panels and two low platforms as in `sector2-greybox-spec.md` §5. Origin at arena center; +Z toward the exit at 0°, +X to the right when facing the exit |
| Entries | Entry at **180°**, (0, 0, −14), from the Foundry Stacks boss gate; exit at **0°**, (0, 0, 14), opening after defeat (GDD §8.2, proposed there). Doorways 6 m wide. Player start **(0, 0, −6)**; boss start **(0, 0, 2)**, 8 m apart. Boss retries start at the **boss gate checkpoint** outside the entry |
| Edges | Physical gold and charcoal curb plus invisible collision wall, 4 m high. No pit falls during this fight |
| Hazards | **Steam vents in Phase 2 only** (§8.1). No molten pits, other damaging floor or adds. Background furnaces stay outside the walkable area |
| Cover | **None** beyond the two low side platforms. Platforms and perimeter decoration must not hide telegraphs |
| Wall-run | Iris demonstrates wall movement during the fight. The player unlocks wall run and wall jump after defeating the slot 2 boss and can then practice on the perimeter walls |
| Traversal | Enough open space for several 5 m player dashes and a 10 m boss charge |
| Lighting | Warm, even light on a neutral floor so white and red telegraphs are readable. Avoid strong emissive red or orange floor decoration |
| Camera | Third-person orbit, **4.5 m** behind, with collision pull-in; lock-on releases only beyond **30 m** (`lockOnReleaseDistance`, GDD v0.5.6; larger than the 28 m arena). Base FOV 70. Use a shared Cinemachine Target Group during deathblows |
| Camera clearance | Keep cutscene camera positions inside the arena; choose the side with more free space. Ceiling **at least 12 m**, or open (GDD) |
| Reset | Encounter controller resets gate, boss, vents, pickups and camera on retry |

### 8.1 Steam vents

Values in this table are reused exactly from GDD §8.6.

| Item | Requirement |
|---|---|
| Placement | Exactly two flush grates, centered at **(10, 0, 0)** and **(−10, 0, 0)**, firing together as one hazard. Each damage area is **4 × 4 m**, from the floor to **3 m** high: X from 8 to 12 or −12 to −8, Z from −2 to 2. Grates are part of the floor collider, with separate damage triggers |
| When | **Phase 2 only.** Disabled in Phase 1, intro and transition |
| Damage | **10 HP / 15 posture**, once per cycle. No push |
| Cycle | **5.2 s (312f)** = **1.2 s (72f) warning → 1.0 s (60f) active → 3.0 s (180f) idle** |
| First warning | **3.0 s (180f)** after Phase 2 combat starts, subject to the delay rule below |
| Warning | Unparryable red `#E0402F`: exact floor outline with triangular marks, filling inward, plus a rising hiss |
| Active | Translucent grey-beige steam; the red outline remains |
| Idle | Dark black-hex housings with no red |

- Without interruption, first warning is at 3.0 s, first steam at 4.2–5.2 s, idle at 5.2–8.2 s, and the next warning at 8.2 s after Phase 2 starts.
- The vents cannot be parried or guarded; leave the area or use dash i-frames. Jumping alone does not clear their 3 m height.
- Vents never start a warning while any slot 2 boss, including Iris, Rhea or Noa, is telegraphing or performing a red attack; delay the warning until that attack ends. **Proposed:** "performing" includes the red move's recovery and the toss; the delayed warning starts on the first tick after that move ends or is interrupted, and the rest of the cycle shifts with it.
- If the Brawler breaks or enters a transition, cancel any warning or active burst immediately and turn the vents safe. Keep them safe for the duration of the break or transition. After a normal break, restart their cycle with **3.0 s idle**. Disable them on the final deathblow and reset them on retry.
- **Proposed additional states:** a 3-perfect stagger does not cancel the vents, because GDD §8.6 names only breaks and transitions. If the player dies, disable the vents immediately. Vent timers use scaled gameplay time and pause during pause and hit-stop.
- **Proposed:** damage occurs on the first active tick when the player is inside, or on entering during the active period. If the player avoids it with i-frames during one tick and is still inside without i-frames later in the same active period, the vent deals its one hit then.

## 9. Animation list (**proposed**)

All clips use the shared adult humanoid rig and one two-fist grip. Author attacks with separate timing segments or let the runtime warp each segment to move data. Counts are planning estimates.

| Shared Brawler group | Clips | Count |
|---|---|---|
| Locomotion | Combat idle, forward walk, backward walk, strafe left, strafe right, run, backstep | 7 |
| Intro | Walk-in is shared locomotion; intro fist clash. Reuse for the 6.00 s first intro and 3.00 s retry intro | 1 |
| Piston jab → hook | Jab, hook (each includes its startup; hook includes recovery) | 2 |
| Piston uppercut | Full move | 1 |
| Ground slam | Full move | 1 |
| Grab and toss | Arms-open startup and capture/miss recovery; successful lift and toss | 2 |
| Charging shoulder ram | Startup, charge loop, recovery | 3 |
| Overdrive flurry | First punch, repeated punch (hits 2–3, alternate by mirroring), final delayed punch + recovery | 3 |
| Vent burst | Full move | 1 |
| Reactions | Perfect-parry recoil, additive hit flinch, 3-perfect stagger | 3 |
| Breaks | Break enter, broken loop, recover from break | 3 |
| Deathblow and phases | Non-final deathblow victim, final deathblow victim (both 0.90 s), phase transition (fits the remainder of the 3.00 s sequence) | 3 |
| Defeat | Kneel and power down, shutdown loop | 2 |
| **Shared Brawler total** | | **32** |
| Hero paired clips | Deathblow with approach; reuse Boss #1's hero clip; 0.90 s, approach ends at 0.12 s, `OnDeathblowImpact` at 0.40 s | 1 reused |
| Hero grabbed | Grabbed, lifted and tossed, then recover; 30f toss plus a short landing | 1 |

| Rhea-specific | Clips / assets | Count |
|---|---|---|
| Default intro override | Furnace ignition and gauntlet clash; replaces shared intro fist clash | 1 |
| Default phase override | Furnace core opens and vents before raising fists; same duration as the PhaseTransition Timeline (§6.3) | 1 |
| Facial poses | Loud/confident grin, defeated expression | 2 |
| **Rhea gameplay-build total** | | **4** |

- **Animation budget:** 32 shared Brawler clips + 1 reused hero deathblow + 1 hero grabbed clip + 4 Rhea-specific clips/poses = **38**, of which 37 are new. If the optional Noa override is built, she reuses the shared clips; four Noa-specific overrides would bring the total to **42**.
- **Cut order:** drop both Rhea-specific body animations and use the shared ones; drop backward walk and one strafe (mirror the other), or use a reduced blend tree; drop the proposed Piston uppercut and its clip. Facial poses can be blend shapes.
- Rhea props: two hydraulic pile-driver gauntlets fitted to the shared hand sockets, plus furnace core, orange embers and steam. Optional Noa reuse is listed in §1.3.
- Keep hair and armor attachments as secondary motion. Check that they do not cover the fists or core during telegraphs.

## 10. Unity implementation notes

### 10.1 ScriptableObjects (**proposed** fields; asset types follow GDD §13)

| Asset | Fields |
|---|---|
| `CombatTuning` | Existing parry windows, spam settings, posture fractions, regen delays, deathblow ranges and durations. Read these; do not duplicate them per move |
| `SectorData` | `archetype = Brawler`, `arenaDiameter = 28`, `healthSegments = 2`, `hpPerSegment = 360`, `posturePerPhase = [120,120]`, `scrap = 100`, `slotReward = AcrobaticsPack`, plus `GirlData.stolenAbility`, `arenaScene`, `lockOnReleaseDistance = 30`, `deathblowAnchor = boss center`, `hazards = [FD2]` |
| `BossArchetypeData` | `animatorController`, `moves: BossMoveData[]`, `phases: BossPhaseData[]`, movement speeds, spacing bands, anti-turtle settings, `perfectParryStaggerCount = 3`, `perfectParryStaggerSeconds = 1.5`, `musicBpm = 160`, intro Timelines (first 6 s, retry 3 s)/deathblow (0.90 s)/transition (ends 3 s after non-final deathblow starts)/defeat Timelines |
| `BossPhaseData` | Phase index, neutral interval frames, selection entries `{move, weight, minRange, maxRange, cooldownSeconds}`, cosmetic intensity, `postureTakenMultiplier` (Phase 1: 1.0; Phase 2: 1.2) |
| `BossMoveData` | `id`, `animatorState`, `hits: BossHitData[]`, `linkRules`, tracking lock settings |
| `BossHitData` | `startupFrames`, `startupFramesPhase2`, `activeFrames`, `recoveryFrames`, `parryable`, `damage`, `playerPosture`, `bossPosture`, hitbox shape/dimensions, forward displacement, telegraph SFX, VFX id. Additional: `sharedHitGroup` for Ground slam, expanding-ring settings, and `isGrab` with toss duration and distance |
| `HazardData` | `id = FD2`, active phase 2, damage 10, posture 15, area 4 × 4 m, height 3 m, centers (±10, 0, 0), `initialDelay = 3.0`, `warning = 1.2`, `active = 1.0`, `idle = 3.0`, delay while boss performs a red attack |
| `GirlData` | `id`, `order`, display name, `style`, character prefab, weapon prefab, `weaponSocket`, optional second weapon socket for the left fist, palette, cosmetic trail/VFX, cosmetic audio, portraits, `kidnapping`, `bossIntro`, `phaseChange`, `defeat`, `finalOperator`, optional Animator Override Controller |

- Derive telegraph color from `parryable`: true → white `#FFFFFF`, false → red `#E0402F`.
- Store base posture values in `BossHitData`; apply the phase multiplier once when posture is dealt.
- Runtime boss instance stores current HP, posture, segment, phase, state, counters and cooldowns. Never write runtime state into ScriptableObjects.
- On spawn, attach both weapons, apply the palette with a MaterialPropertyBlock, and keep telegraph materials on a separate renderer or shader channel so girl tints cannot recolor them.
- **Validation (Editor):** every red startup ≥ 30f, and ≥ 48f for this Brawler; every phase has at least one white and one red attack; Rhea's presentation does not alter move data; every resolved Rhea white startup ≥ 20f after §13 variants; only final deathblow can shut down the boss; exactly two steam vents, active only in Phase 2.

### 10.2 State machine

| State | Enter / exit |
|---|---|
| Dormant | Waiting for gate trigger → Intro |
| Intro | Timeline ends or is skipped → Idle |
| Idle | Neutral interval and strafing → Approach or Telegraph |
| Approach | Move into range → Idle or Telegraph |
| Telegraph | Startup; show telegraph → Attack; break → Broken / ForcedBroken |
| Attack | Active hitboxes → next hit's Telegraph, Toss on successful grab, or Recovery / Recoil |
| **Toss (proposed)** | 30f lift and toss after a successful grab; no damage → Recovery; break → release player and enter Broken / ForcedBroken |
| Recoil | 0.4 s after perfect parry on a final hit → remaining Recovery → Idle |
| Recovery | Punish window → Idle, or one Phase 2 link → Telegraph |
| Staggered | 1.5 s after 3 perfect parries → Idle |
| Broken | Posture break; deathblow → Deathblow; HP 0 → ForcedBroken; timeout → Approach with armor |
| ForcedBroken | HP 0; only exit is Deathblow (or encounter reset on player death) |
| Deathblow | Lock both fighters; resolve segment once on `OnDeathblowImpact` at 0.40 s; unlock at 0.90 s → PhaseTransition or Shutdown |
| PhaseTransition | Invulnerable until 3.00 s after the non-final deathblow started → Idle with 1.0 s armor |
| Shutdown | Final segment removed; terminal |

- Implement as a C# state machine driving Animator states.
- **Single timing authority (proposed):** the combat clock in fixed 60 Hz steps opens and closes hitboxes from move data. Animation Events trigger cosmetic cues only, **except the hero's `OnDeathblowImpact`**, which applies the deathblow at 0.40 s (§7.2). Use swept hit tests for Charging shoulder ram, Grab and toss and the Ground slam shockwave.
- Breaks take priority over every combat state. Transition and deathblow states ignore incoming damage.
- Reset: destroy/disable telegraphs, release any grab and restore time through the central `TimeController`.

### 10.3 Events for audio, VFX, UI and camera

| Event | Status | Payload | Hook up |
|---|---|---|---|
| `OnBossIntroStarted` | Existing | girl id, isRetry | Music start, intro subtitle on first encounter; retry nameplate at start |
| `OnBossNameplate` | Existing | girl id | First-intro nameplate slam at 3.00 s |
| `OnBossCombatStarted` | Existing | phase | Lock-on, HUD health and posture |
| `OnEnemyAttackStarted` | Existing, v0.5.3 | `bossId`, `attackId`, `telegraphColor` | Startup frame 0, once per hit: white or red overlay, floor decal, primary chime or alarm, cosmetic hiss, off-screen indicator. Do not also play these from `OnTelegraphStarted` |
| `OnTelegraphStarted` | Existing, legacy visual hook | move id, hit index, white/red, duration | Compatibility only if Boss #1's controller still emits it. Do not subscribe Brawler audio or a second telegraph display to it |
| `OnTelegraphFlash` | Existing | hit index | Pre-impact flash, 12f before impact; optional quiet white chime |
| `OnEnemyAttackActive` | Existing, v0.5.3 | `bossId`, `attackId` | First active frame, once per hit: piston punch, ram, slam, grab whoosh or burst sound. Ground-slam shockwave VFX also starts here |
| `OnHitboxChanged` | Existing | hit index, enabled | Weapon trail on/off; disable on break. No duplicate swing audio |
| `OnParryResolved` | Existing | `result: Perfect, Normal, Guard or Hit`, attacker, defender, attackId | Emitted only by the player-side `ParryResolver`. Boss and player reactions; sole source for contact impact VFX, parry ring, hitstop, camera impulse and contact audio |
| `OnBossParried` | Existing | attacker, defender, attackId | Optional internal, non-audio reaction hook, derived only from a `Perfect` or `Normal` `OnParryResolved`. Boss reacts directly to `OnParryResolved` by default. Audio and VFX must not subscribe here |
| `OnPlayerAttackResolved` | Existing, v0.5.3 | `result: Hit, Blocked or Armored`, target, attackId | Player hit on boss: `Hit` → `katana_hit` (heavy: `katana_hit_02`); `Blocked` → `enemy_block`; `Armored` → `enemy_armored_hit`. Deathblows use only `OnDeathblowImpact` |
| `OnBossHealthChanged` | Existing | segment, HP | HUD |
| `OnBossPostureChanged` | Existing | posture, max | HUD; always send max 120 |
| `OnPerfectParryCountChanged` | Existing | count | Optional subtle HUD pips |
| `OnBossStaggered` | Existing | duration | Stagger audio and sparks |
| `OnBossBroken` | Existing | normal or forced | Break flash, deathblow prompt, marker; cancel steam vents |
| `OnBossRecovered` | Existing | armor duration | Hide prompt, armor shimmer; restart vents with 3.0 s idle |
| `OnDeathblowStarted` | Existing | segment, forced | Timeline, hide prompt, approach-dash sound; **starts the phase-transition music section immediately for a non-final deathblow** |
| `OnDeathblowImpact` | Existing | segment, isFinal | Hero animation event at **0.40 s (frame 24)**. Remove segment once; hit-stop, flash, sparks, deathblow audio sting, Cinemachine Impulse |
| `OnPhaseTransitionStarted` | Existing | upcoming phase | Fires when PhaseTransition begins after the deathblow lock: transition subtitle, intensified girl VFX. Does not restart transition music |
| `OnPhaseChanged` | Existing | new phase | Fires at the **end** of the transition, 3.00 s after the non-final deathblow started: Phase 2 HUD, 1.0 s armor, enable overdrive, start vent delay timer; music scheduled to start at this fixed time |
| `OnBossStopTimeStart` | **New (PROPOSED)** | `bossId`, `attackId`, `holdSeconds`, `telegraphColor` | §13.3: hold pose, telegraph pulse, drop music |
| `OnBossStopTimeRelease` | **New (PROPOSED)** | `bossId`, `attackId`, `cancelled`, `secondsToImpact` | §13.3: white glow peak and audio tick, restore music; if cancelled, restore music and clear VFX only |
| `OnBossTimingVariant` | **New (PROPOSED), optional** | `bossId`, `attackId`, `variant`, `startupSeconds` | §13.1: select body animation. Does not replace `OnEnemyAttackStarted` |
| `OnBossShutdown` | Existing | girl id | Dimming lights, shutdown audio, defeat subtitle; disable vents |
| `OnBossRewardsGranted` | Existing | armor core, scrap | Same event as Boss #1, passing the Sector 2 armor core. Pickup VFX and UI |
| `OnEncounterReset` | Existing | reason | Stop all boss audio/VFX and cinematics; clear vents and grabs |
| `OnHazardStateChanged` | **New (proposed)** | `hazardId`, `state: Disabled, Idle, Warning or Active`, cycle index | One event for both steam vents together. Warning: red outline and rising hiss. Active: steam burst loop. Idle or Disabled: stop loop and clear outline. Cancellation fades the hiss or loop |
| `OnBossGrabChanged` | **New (proposed)** | `bossId`, `playerId`, `state: Captured, Released` | Visual attachment for the lift and toss, and the landing puff. Capture damage and contact audio still come only from `OnParryResolved` |

- **Single contact authority:** a player-side `ParryResolver` decides the result of every parry, guard or hit contact between an enemy attack and the player, and fires a single `OnParryResolved(result: Perfect|Normal|Guard|Hit, attacker, defender, attackId)` event per contact. `attacker` is the boss or enemy, `defender` is the player, and `attackId` identifies the individual hit. The resolver first applies the player's damage, posture and Focus changes, then fires the event. Bosses and enemies listen to it and apply their own recoil and posture changes exactly once. Audio and VFX for these contacts hook only `OnParryResolved`; bosses and enemies do not fire their own parry audio event. A red attack that connects resolves as `Hit`. A dodge, jump or miss with no contact fires no contact event and plays no impact sound. The separate hits the player lands on enemies use `OnPlayerAttackResolved`, and deathblows use `OnDeathblowImpact`. Do not use the removed `OnBossAttackResolved` and `OnEnemyHitResolved` events.
- **Proposed:** steam-vent damage also goes through `ParryResolver` as one `OnParryResolved` with result `Hit`, the vent controller as `attacker`, and an `attackId` unique to that cycle. The boss ignores this event. Use `player_damage` for that contact, without a boss recoil or posture change.
- Player low-HP heartbeat starts when player HP is **≤ 30%** of max (≤ 30 of 100 base) and stops when HP rises above 30%. It uses the existing player-health audio hook; no new boss event.
- Subscribe/unsubscribe with encounter lifetime. Emit each event once per occurrence.
- Pause and time: use the central `TimeController`. Pause cinematics explicitly with the pause menu. Keep UI on unscaled time.

## 11. Tuning and playtest checklist

- [ ] Greybox the fight with Rhea. If the optional Noa override is built, confirm the same timings, hitboxes and damage.
- [ ] Confirm Rhea appears for every pick other than Rhea; test the Rhea-picked case once §1.2 is decided.
- [ ] Verify every hit at 60 FPS against the table, and check that timing stays consistent at lower render rates.
- [ ] Verify perfect (0–0.10 s), normal (>0.10–0.20 s), guard and spam-shortened parries, including exact boundaries and attacks from behind.
- [ ] Check that every red attack shows its warning for at least 0.80 s, and that white and red warnings start with their audio on frame 0.
- [ ] Check that Rhea's furnace orange is distinguishable from red telegraphs, that Noa's ivory and white telegraphs are distinguishable, and that purple appears only on interaction prompts.
- [ ] Check camera and movement: jumping clears only the ground-slam shockwave; the slam damages at most once; side dodge avoids the ram; grab captures only inside its wedge; moving beyond 3 m avoids Vent burst.
- [ ] Break the boss during a toss and confirm the player is released without extra damage. Confirm tosses never release the player outside the arena or into a vent.
- [ ] Check 3 consecutive perfect parries on Overdrive flurry cause a 1.5 s stagger; a normal parry between them resets the count. Check that a third perfect parry that fills posture causes a break instead.
- [ ] Check Phase 2 overdrive multiplies all posture damage taken by 1.2, while armor still ignores posture.
- [ ] Check armor and posture regen at 108 HP and below, and that no posture regenerates during breaks.
- [ ] Hold guard and stay at range to verify anti-turtle attacks remain fully telegraphed.
- [ ] Confirm vents are inactive in Phase 1. In Phase 2, check first warning at 3.0 s and the 1.2 / 1.0 / 3.0 s cycle, 10 HP / 15 posture once per cycle, delays during red attacks, cancellation on breaks, and restart after 3.0 s idle.
- [ ] Confirm lock-on never releases anywhere inside the 28 m arena (release distance 30 m).
- [ ] Remove segment 1 both by posture break and by forced break. Repeat for segment 2. Confirm no other damage kills the boss.
- [ ] Wait 30+ seconds in a forced break: prompt remains. Test deathblow ranges at 2.2 m and 6.0 m, and confirm held input does not trigger it.
- [ ] Confirm each deathblow removes one segment and fires hit-stop, camera shake and audio at 0.40 s, with no second application at 0.90 s; both fighters unlock at 0.90 s.
- [ ] Confirm the forced-break approach dash takes 0.12 s, and each parry plays exactly one sound.
- [ ] Check fixed-second sequences (v0.5.9), with and without music: first intro 6.00 s with nameplate at 3.00 s; retry intro 3.00 s with nameplate at start, skippable only after 0.5 s; non-final deathblow plus transition 3.00 s including hit-stop, starting its music at the deathblow start, followed by 1.0 s armor.
- [ ] Die during an attack and during a forced break; retry starts at the boss gate checkpoint and restores full boss state for Rhea with disabled vents.
- [ ] Confirm rewards are granted once, pause works during every cinematic, and time scale returns to 1.
- [ ] Target (**proposed**): a completed active fight takes about 2.5–4.5 min for a first-time player. Tune HP and posture per sector only, never per girl.



## 12. Locked fighting styles (GDD v0.5.8)

Telegraphs keep the existing design: white `#FFFFFF` = parryable, red `#E0402F` = dodge / unparryable (GDD §8 top and §9.1). All numbers here are **PROPOSED**.

### 12.1 Rhea super armor

Rhea has big HP, trades hits and has super armor: she absorbs hits and hits back. Slot stats stay 2 × 360 HP and posture 120.

| Rule | Value |
|---|---|
| Armored moves | Startup and active frames of Piston uppercut, Ground slam, Grab and toss, Charging shoulder ram, and every Overdrive flurry hit |
| Not armored | Recovery, idle, approach, stagger, Broken, ForcedBroken |
| Player hit while armored | Full HP damage; **50% posture damage**; no flinch; move not interrupted; `OnPlayerAttackResolved` result `Armored` (`enemy_armored_hit`) |
| Breaks armor | Posture break or forced break at HP 0 cancels the move. Parry posture counts in full, so perfect parries are the main way through |
| Bypasses armor | Hits during her recovery; deathblows |
| Separate armor | The 1.0 s armor after a transition or break timeout still ignores all posture gain |

### 12.2 Noa gun-kata kit

Noa stays force-paired with Rhea in the Sector 2 slot and keeps the slot stats, arena and rewards, but replaces the shared Brawler moveset and does not use super armor. §1.3's cosmetic-only override is superseded for moves.

| Move | Telegraph | Response | Notes |
|---|---|---|---|
| Quick-draw shot | White | Perfect parry deflects it back; normal parry or guard destroys it | Projectile, GDD §4.2 |
| Pistol-whip / kick string | White | Parry each hit | Close range |
| Fan-the-hammer spray | Red | Dodge sideways | Cone 6 m, 60° |
| Lasso yank | Red | Dodge sideways or dash with i-frames | Pulls the player 4 m, then a point-blank shot |
| Reload | None | Hit her | 1.5 s opening after a spray or 6 shots |

## 13. Rhea jazz timing (GDD v0.5.9)

Rhea's fight should feel **loose and jazzy**. **Her attacks are not locked to the beat.** The music may keep a **160 BPM swing groove** for ambience (**PROPOSED**), but the player reads attack timing from her animation and telegraph. Music production is on hold while Peter and Elf decide who owns it, so 160 BPM is a timing target, not a final track. **All new values in this section are PROPOSED.** This section applies to Rhea only; Noa keeps her own kit (§12.2).

### 13.1 Swing variants

At startup frame 0, the dedicated combat RNG rolls one variant and fixes that hit's startup. It never changes during the hit. Store the result as whole frames at 60 FPS, rounding up if needed.

| Variant | Offset from the listed §4 startup | Body tell |
|---|---|---|
| **Straight** | **0.00 s** | Normal animation |
| **Swung / syncopated** | **Long:** +0.10 s ± 0.05 s (**+0.05, +0.10 or +0.15 s**). **Short:** −0.075 s ± 0.025 s (**−0.05 or −0.10 s**). Choose uniformly within each group. The first swung hit in a string is short or long with equal chance. Each following hit in that string is also swung and takes the **opposite** sign, alternating short-long or long-short | Long: she rolls her hips back and her shoulder bounces once before the punch. Short: she bounces forward on the lead foot and throws the punch early. The alternating lengths make the string feel syncopated |
| **Delayed swing** | **+0.35 s ± 0.15 s**, range **+0.20 to +0.50 s**, uniform in steps of **0.05 s** | She reaches the cocked pose, **leans back and visibly hitches**. Her fist trembles slightly and the hydraulic hiss stretches out. For the final **0.20 s** she snaps forward |
| **Rushed swing** | **−0.20 s ± 0.05 s**, range **−0.25 to −0.15 s**, uniform in steps of **0.05 s**, clamped to §13.2 | From frame 0 she **pitches her torso forward** and steps in with the lead foot. The wind-up is compressed and the hiss is short and sharp; there is no hold |

**Syncopated pause between strings:** Rhea's neutral interval (§5.1) becomes **Phase 1: 0.90 s ± 0.30 s (0.60–1.20 s)** and **Phase 2: 0.60 s ± 0.20 s (0.40–0.80 s)**, uniform in steps of 0.10 s. She sways or shuffles her feet during this interval, with no telegraph. Punish and recovery times are unchanged.

### 13.2 Resolved startups and fairness

| Attack | Base | Swung | Delayed | Rushed |
|---|---|---|---|---|
| Piston jab | 0.70 s | 0.60–0.65 or 0.75–0.85 s | 0.90–1.20 s | 0.45–0.55 s |
| Hook, Phase 1 | 0.60 s | 0.50–0.55 or 0.65–0.75 s | 0.80–1.10 s | 0.35–0.45 s |
| Hook, Phase 2 | 0.55 s | 0.45–0.50 or 0.60–0.70 s | 0.75–1.05 s | **0.333 s (20f)** to 0.40 s; −0.25 s is clamped |
| Overdrive flurry 1 | 0.70 s | 0.60–0.65 or 0.75–0.85 s | 0.90–1.20 s | 0.45–0.55 s |
| Overdrive flurry 2–3 | 26f (0.43 s) | **20–23f (0.333–0.383 s)** or 29–35f (0.483–0.583 s) | Not allowed | Not allowed |
| Piston uppercut; Overdrive flurry 4 | 0.90 s | 0.80–0.85 or 0.95–1.05 s | 1.10–1.40 s | Not allowed |
| Ground slam; Charging shoulder ram | 0.90 s | Not allowed | **Phase 2 only:** 1.10–1.40 s | Not allowed |
| Grab and toss; Vent burst | 0.80 s | Not allowed | **Phase 2 only:** 1.00–1.30 s | Not allowed |

If a rolled variant is not allowed for a hit, use **straight** for that hit.

- Every attack shows **white `#FFFFFF` (parryable)** or **red `#E0402F` (unparryable)** at **startup frame 0** through `OnEnemyAttackStarted`, including every follow-up hit (existing design, GDD §8 top and §9.1). If the optional `OnBossTimingVariant` is used, fire it on the same frame before `OnEnemyAttackStarted`. The colour never changes after it starts.
- **Minimum readable startup:** white hits **20f = 0.333 s**, the fastest white attack in Boss #1 (`boss1-duelist-spec.md` §4, Thrust flurry 2–4). Red hits keep the Brawler minimum of **48f (0.80 s)**, above the GDD minimum of 0.50 s. Measure from the telegraph's first frame to the hit's active frames, including stop-time attacks.
- `OnTelegraphFlash` still fires **0.20 s before the actual impact**, except during a stop-time attack, which uses the release cue in §13.3.
- **Combo gaps:** keep at least **24f (0.40 s)** between consecutive combo impacts, measured from the start of one hit's active frames to the start of the next. If a variant would make the gap shorter, lengthen the next startup to meet it.
- At most **one delayed swing or stop-time hold per string**. Never use rushed swings on **two consecutive hits**. If a roll breaks either rule, use straight.
- **Weights:** Phase 1: straight **50%**, swung **25%**, delayed **20%**, rushed **5%**. Phase 2: straight **30%**, swung **30%**, delayed **25%**, rushed **15%**. Both phases use the same minimums.
- The first string of each phase is entirely **straight**, so the player can learn the base timing.
- Tracking keeps the existing lock durations, measured backward from the **actual** active frames: final 12f by default, final 6f for combo follow-ups, final 18f for grab and ram. Ground slam keeps its existing fixed-position behaviour.
- Reuse existing attack clips and warp only the startup segment, adding the body tells above. Active frames, recovery, damage, hitboxes and parry windows stay the same. If a perfect-parry upper-body recoil overlaps the next hit, the next hit's telegraph still fires on time. Arena steam vents are environmental hazards and do not use these variants.

### 13.3 Stop-time before the big super-armor punch

The big super-armor punches are the **Piston uppercut** (Phases 1 and 2) and **Overdrive flurry 4** (Phase 2). At that hit's startup, roll **50%** for a stop-time hold before rolling other variants. If the string already used a delayed swing, do not use stop-time. Stop-time replaces the other variants for that hit.

| Time | Action |
|---|---|
| **0.00 s** | Startup frame 0. Fire `OnEnemyAttackStarted` and show **white `#FFFFFF`**. Super armor is on (§12.1) |
| **0.30 s** | She plants both feet and holds the cocked pose, leaning back. Fire **`OnBossStopTimeStart`**. Drop only the music to a muffled hold. Telegraph audio is never ducked. The white telegraph stays visible and pulses slowly |
| Hold | Random **0.40–0.90 s**, uniform in steps of **0.05 s** (24–54f) |
| **Release** | Fire **`OnBossStopTimeRelease`**. The white glow **peaks** in one sharp flash and a distinct **audio tick** plays. Restore the music |
| **Release + 0.30 s** | She snaps forward and the punch becomes active |

- **Total startup: 1.00–1.50 s.** The release replaces the separate 0.20 s `OnTelegraphFlash` for this hit, so the player gets one final flash. No other variant uses this release tick.
- Timers use scaled gameplay time and pause with hitstop and the pause menu.
- A posture break, the forced break at HP 0, a stagger, player death or an encounter reset cancels the hold. Fire `OnBossStopTimeRelease` with **`cancelled = true`**; restore the music, clear the telegraph and do not play the punch. Every start is followed by exactly one release.
- **Super armor is unchanged (§12.1).** During startup, including the hold, and during active frames, player hits deal full HP damage and **50% posture damage**, cause no flinch and fire `OnPlayerAttackResolved` with `Armored`. Parry posture counts in full. A posture break or forced break cancels the move. Recovery hits deal full posture damage. Deathblows bypass armor. The separate 1.0 s armor after a transition or break timeout still ignores all posture gain.

### 13.4 Data

Add to `BossHitData`: `timingVariants` (allowed variants) and `stopTimeAllowed`. Enable jazz timing for Rhea through a per-girl gameplay override, separate from cosmetic presentation data, and leave it off for Noa. Keep `musicBpm = 160` as an ambience target only. Events are listed in §10.3.

**Checklist:**
- [ ] Rhea's attack timing distribution is the same with music playing, muted or absent.
- [ ] Every variant shows white or red at frame 0; no white startup is below 20f, no red startup below 48f, and no combo gap below 24f.
- [ ] Delayed, rushed and long/short swings are distinguishable from her body without sound.
- [ ] Stop-time holds last 0.40–0.90 s; release glow and tick occur 0.30 s before impact; interruption restores music and cancels the punch.
- [ ] Super armor values and events match §12.1 during every variant and stop-time.

*Written with Grok Bot, Jan 1, 2027.*
