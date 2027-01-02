# Boss #2 — Sector 2 Foundry: Rhea, Slot 2 First Substitute — Unique Kit

> **GDD v0.6.7 (Grok Bot, Jan 1, 2027):** this is Rhea's own fight. **Iris** is the default slot 2 boss ([boss-sector2-iris.md](boss-sector2-iris.md)). **Rhea fights when the player picks Iris.** Noa is the second substitute and has her own fight ([boss-slot2-noa.md](boss-slot2-noa.md)). If this spec and the current GDD disagree, the GDD wins.
> **Engine:** Unity URP. **Values:** decided values are labelled. Earlier implementation defaults marked **proposed** remain tuning values; every new value in this revision is **PROPOSED**. Unity names below were checked read-only against `claude-mode` at `9490059`.
> **Builds:** both MVP and Target include this fight. MVP uses the shortened route in [sector2-greybox-spec.md](sector2-greybox-spec.md). Boss pacing budget: **5.5 min Target / 4.0 min MVP (PROPOSED)**, including learning and retries (GDD §11). Full scope, no cuts.
> **XP/scrap:** scrap is XP (**1 scrap = 1 XP**). Defeating Rhea gives **100 XP/scrap**, once. Printer refinements are free.

## Build readiness

**BUILD-READY** means the rules are settled enough to code and test now; it does not mean the code already exists. **NEEDS ART** means the logic can be built, but its finished look needs new or adapted art or animation; use the listed fallback meanwhile. **OPEN** means a decision or unresolved question remains.

| Part | Status | Current build at `9490059` and what to do |
|---|---|---|
| Stats | **BUILD-READY** | **2 × 280 HP MVP / 2 × 360 HP Target (decided)**, posture 120. `Resources/Boss/Sector2.asset` has 280; add selection of 360 for Target (§2) |
| Piston jab → hook | **NEEDS ART** | New two-hit punch animation; temporary: Lian's thrust flurry with Rhea's hands, or the tinted capsule. White, minimum 20f after variants |
| Piston uppercut | **NEEDS ART** | New uppercut; temporary: Lian's blade combo 3 delayed cut, retimed. White, minimum 0.80 s |
| Ground slam | **NEEDS ART** | New two-fist slam; temporary: Lian's leaping overhead landing or Iris's overhead ring-trap pose, retimed. Red, minimum 0.90 s |
| Grab and toss | **NEEDS ART** | New Rhea and paired hero clips; temporary: Lian's dash-charge startup pose and a procedural lift. Red, minimum 0.80 s |
| Charging shoulder ram | **BUILD-READY** | Reuse Lian's three dash-charge clips with fist guard and Rhea's shoulder lead. Red, minimum 0.90 s |
| Overdrive flurry | **NEEDS ART** | New punches; reuse Rhea's jab mirrored for the repeated hits. White, minimum 20f |
| Vent burst | **NEEDS ART** | New kneeling furnace burst; temporary: Lian's break-enter pose, held, with the red floor circle. Red, minimum 0.80 s |
| Armor | **BUILD-READY** | Rules in §12.1. The stub only has the separate 1.0 s armor, which ignores all posture; implement Rhea's move-based super armor separately |
| Swing timing and stop-time | **BUILD-READY** | §13. Reuse attack clips and hold the cocked pose. Add the stop-time events, which do not exist yet |
| Phase transition | **NEEDS ART** | Timing is ready: 3.00 s total. The stub transitions after 1.2 s following the deathblow. Reuse Lian's transition, retimed, until Rhea's furnace transition exists |
| Arena use | **BUILD-READY** | Shared 28 m Foundry arena from `sector2-greybox-spec.md` §5. Floor, walls, platforms and vent sockets are placed by `Sector2FoundryBootstrap.BuildArena()`; add Rhea's navigation and active Phase 2 vents (§8) |
| Gear-tear | **NEEDS ART** | Logic is in `Game.Flow.GearTearSequence` and already grants the right rewards for `G2`. Needs Rhea's two detachable pile-driver gauntlets, furnace armor plates and full-coverage stripped state. The usable Foundry Piston hero attack still has to be coded (§7.3) |
| Character model | **NEEDS ART** | The stub is a tinted capsule. Needs Rhea's adult character model |
| Banter | **BUILD-READY** | All four lines and the gear-tear reaction are already in `Resources/Girls/Rhea.asset`. Show intro and phase-change subtitles; play the rest through `GearTearSequence`. Subtitles are sufficient |
| Audio events | **BUILD-READY** | Existing events and additions are listed in §10.3. `PrototypeAudio` already plays generic telegraph, swing, contact and armored-hit sounds. Rhea-specific piston and furnace sounds can replace them later |
| Music | **OPEN** | REX MODE and Elf still need to decide who owns music production. Any existing Sector 2 music, or silence, works meanwhile; 160 BPM is only an ambience target |

### Stub-replacement order for Unity

After every step, run a fight from start through both deathblows, the gear-tear and the exit, and test one retry. Keep Iris and Noa on `IrisBossController`; only `G2` changes controller.

1. **Make the existing Sector 2 fight finishable.** At `9490059`, the deathblow candidate scan in `KatanaCombatController` includes test dummies, `DuelistBossController`, `ConductorBossController`, `HeptarchBossController` and squad robots, but not `IrisBossController`. Add Sector 2 deathblow discovery for both controllers, and connect parries through `ParryResolver.OnParryResolved` as `DuelistBossController` does. Introduce a shared interface, **`ISector2Boss` (PROPOSED)**, and move the lookups in `Sector2Flow`, `ThirdPersonPlayerController`, `ThirdPersonCameraRig` and `DeathScreen` to it. This step leaves the Iris stub fighting as before.
2. **Create Rhea's data and controller, unspawned.** Add `Resources/Boss/RheaArchetype.asset` and `RheaBossController` (§10.1). Copy the stub's intro, break, deathblow, transition, shutdown and retry behavior. Confirm MVP and Target HP.
3. **Switch `G2` to a minimal Rhea kit.** In `Sector2FoundryBootstrap.SpawnBoss()`, spawn `RheaBossController` only when `ResolveGirl(run).id == "G2"`. Start with straight **Piston jab → hook** and **Grab and toss**, enabled in **both phases** during this interim stage, on the existing capsule or shared rig. Keep all existing gear-tear rewards. Put the switch behind a debug flag, and spawn the old stub if the new asset is missing, so the change can be reverted. Never attach both controllers to one object.
4. **Verify and finish the rewards.** Confirm the acrobatics pack, 100 XP/scrap and `FoundryPiston` event, including skip and reload. Implement the usable **Foundry Piston** hero attack. Until that attack exists, the acrobatics pack still lets the player continue.
5. **Add the remaining Phase 1 attacks and armor.** Add **Piston uppercut** and **Ground slam**, then enable super armor for every move already present.
6. **Add the Phase 2 attacks.** Add **Charging shoulder ram**, **Overdrive flurry** and **Vent burst**, with their armor, then enable §5 weights, links and anti-turtle. Restrict interim move availability to the phases in §4.
7. **Add arena behavior.** Enable platform routing, wall and platform stops for the ram, and the Phase 2 steam vents.
8. **Set Rhea's intro and transition timing.** Change the stub's placeholder timings to Rhea's 6.00 s / 3.00 s / 3.00 s sequences and add her banter subtitles.
9. **Enable swing timing, then stop-time.** Keep the first string of each phase straight. Run the fairness validation in §13.2.
10. **Swap in final presentation.** Attach Rhea's model, gauntlets, final animations, stripped state, VFX and Rhea-specific audio. Remove the debug fallback only after the full run passes.

### Animation clip list — details in §9

Reuse the shared adult humanoid rig through an Animator Override Controller. Clip ids below are from `animation-clip-list.md`; at `9490059` no standalone boss `.anim` files were found, only the protagonist controllers, and the Sector 2 stub is a capsule. Until a source clip exists, use the capsule and floor telegraphs.

| Rhea clip | Source | New clips |
|---|---|---:|
| Combat idle, forward walk, backward walk, strafe left/right, run, backstep | Shared locomotion used by Lian and Iris; lower the stance slightly. Clip ids: `girl_shared_idle_combat`, `girl_shared_walk`, `girl_shared_walk_back`, `girl_shared_strafe_l`, `girl_shared_strafe_r`, `girl_shared_run`, `girl_shared_backstep` | 0 |
| Intro: walk-in, ignite furnace, knock gauntlets together | Walk-in reused; new furnace ignition and gauntlet clash. Clip ids: `rhea_intro`, with walk-in `girl_shared_walk` | 1 |
| Piston jab | New; temporary: Lian's repeated thrust. Clip ids: `rhea_piston_jab` | 1 |
| Hook | New; temporary: Lian's blade combo 2 reverse slash. Clip ids: `rhea_hook` | 1 |
| Piston uppercut | New; reuse its cocked pose for the stop-time hold. Clip ids: `rhea_uppercut` | 1 |
| Ground slam | New. Clip ids: `rhea_ground_slam` | 1 |
| Grab and toss: startup and miss recovery; successful lift and toss | New. Clip ids: `rhea_grab_start`, `rhea_grab_toss` | 2 |
| Charging shoulder ram: startup, charge loop, recovery | Lian's dash charge, retimed, with both fists held to her chest. Clip ids: `lian_charge_start`, `lian_charge_loop`, `lian_charge_recover` | 0 |
| Overdrive flurry: first punch, repeated punch, final delayed punch | Reuse Rhea's jab, mirrored for alternating hits; final punch new, and its cocked pose serves as the stop-time hold. Clip ids: `rhea_piston_jab` mirrored in Unity for alternating hits; final punch `rhea_overdrive_final` | 1 |
| Vent burst | New. Clip ids: `rhea_vent_burst` | 1 |
| Perfect-parry recoil, additive hit flinch, 3-perfect stagger | Lian's shared reactions. Clip ids: `girl_shared_parry_recoil`, `girl_shared_hitreact_light`, `girl_shared_stagger` | 0 |
| Break enter, broken loop, recover from break | Lian's shared breaks, also used by Iris. Clip ids: `girl_shared_break_enter`, `girl_shared_break_loop`, `girl_shared_break_recover` | 0 |
| Non-final and final deathblow victim | Lian's two victim clips, also used by Iris. Clip ids: `girl_shared_deathblow_victim`, `girl_shared_deathblow_victim_final` | 0 |
| Phase transition | New: hop back, open furnace core, vent and raise fists; temporary: Lian's transition, retimed. Clip ids: `rhea_phase_transition` | 1 |
| Kneel and power down, shutdown loop | Lian's defeat clips, also used by Iris. Clip ids: `girl_shared_defeat_kneel`, `girl_shared_defeat_loop` | 0 |
| Hero deathblow | Shared hero deathblow. Clip ids: `hero_deathblow` | 0 |
| Hero grabbed and tossed | New. Clip ids: `hero_rhea_grabbed` | 1 |
| Gear-tear reaction | Reuse Rhea's broken loop or final deathblow pose, then kneel; no new clip required. Clip ids: `girl_shared_gear_tear_victim`, a shared clip counted separately; the reuse described here is its fallback | 0 |
| Facial poses: confident grin, defeated expression | Shared facial blend shapes, as for Iris | 0 |
| **Total** | | **11** |

Clip list synced to animation-clip-list.md (ff1656e), Jan 1 2027

## 1. Rhea framework

| Layer | Data | What it holds for Rhea |
|---|---|---|
| Sector stats and rewards | `SectorData` → `Resources/Boss/Sector2.asset` | HP, segments, posture, scrap, slot acrobatics reward |
| Fighting style | `BossArchetypeData` → new `Resources/Boss/RheaArchetype.asset` (**PROPOSED**) | Rhea's attacks, timing, hitboxes, damage, AI and telegraph colors |
| Girl presentation | `GirlData` → `Resources/Girls/Rhea.asset` | Rhea `G2`, palette, gear and banter |
| Roster | `BossRoster` → `Resources/Boss/BossRoster.asset` | `girls` and `activeSectors` |

- There is no Iris archetype asset and no Rhea archetype asset at `9490059`. `IrisBossController` hard-codes its moves; its comment says Rhea and Noa reuse Iris's slot fight until their own kits land. Existing archetype assets are `Boss/DuelistArchetype` and `Boss/KaedeArchetype`.
- Keep Rhea's presentation separate from her gameplay. Presentation data cannot change gameplay timings, hitboxes, damage or telegraph colors (GDD §7.1).
- Rhea is a clearly adult original woman on the shared adult humanoid rig: a forge-brawler powerhouse who is loud and loves a good fight. Original design only. No gore: damage and shutdown show sparks, broken armor parts and dimming lights. Livestream-safe throughout.
- Rhea's silhouette is built around her furnace chest core and hydraulic pile-driver gauntlets. She has visible cropped copper hair and wears a heavy plated exosuit. **She must not resemble Senator Armstrong:** she is not bald, wears no suit, and has no political imagery, symbols, slogans or borrowed catchphrases.
- GDD §6.1 names Rhea's palette colors but gives no hex values. Palette and VFX hex values below are **PROPOSED**.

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
- The current `Resources/Girls/Rhea.asset` uses darker brown and orange placeholder colors. Set its `palettePrimary` and `paletteAccent` to the palette above when final art is attached (**PROPOSED**).

### 1.2 Fixed boss assignment (decided)

The boss order is fixed: **Lian → Iris → Astra → Heptarch Engine**. Slot 2 is **Iris → Rhea → Noa**.

| Condition | Slot 2 boss |
|---|---|
| Picked girl is Iris | **Rhea** |
| Picked girl is Iris, and Rhea is unavailable under the interim fallback (GDD §7.2) | Noa, from [boss-slot2-noa.md](boss-slot2-noa.md) |
| Picked girl is anyone other than Iris, including Rhea | Iris |

A new run saves its lineup. Retries and reloads keep the same girl. There is no Titan phase in Rhea's fight.

## 2. Stats

| Stat | Value |
|---|---|
| Health segments | **2** |
| HP per segment | **Decided: 2 × 280 HP in MVP / 2 × 360 HP in Target.** Target: **360** per segment (Phase 1 and Phase 2), nominal total 720. **MVP: 280**, nominal total 560; a deathblow removes whatever remains in the current segment |
| Posture max | **120** in both phases; fills toward a break |
| Posture regen | **6/s**, starting after **3.0 s (180f)** without gaining posture |
| Low-HP regen | **3/s** (×0.5) while current segment HP is **below 30%**, i.e. below 108 HP in Target or **84 HP in MVP**. At exactly that threshold, still 6/s |
| Regen paused | For 3.0 s after any posture gain; never regenerates while Broken or ForcedBroken. **Proposed:** also paused during Deathblow, PhaseTransition, Intro and after player death |
| Overdrive | All of Phase 2: the boss takes **+20% posture damage** (×1.2). **Proposed:** applies to player attacks, parries and blocked player hits; does not change damage or posture given to the player. Move damage remains as listed |
| Posture break | 2.5 s (150f); timeout resets posture to 0 and grants 1.0 s (60f) armor |
| Forced break | At HP 0: clamp HP, cancel attack and hitboxes, set posture to 120, show deathblow prompt. **No timeout** |
| Movement speed (**proposed**) | Strafe/walk 2.5 m/s; approach run 6.0 m/s; turn rate 420°/s |
| Separate armor after transition or break timeout (**proposed**, same as Boss #1) | 1.0 s. No flinch and no 3-perfect stagger; posture gain is ignored. HP damage still applies, and reaching 0 HP still forces a break |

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
- **Telegraphs (GDD §4.2, §8 and §9.1):** white `#FFFFFF` = parryable, red `#E0402F` = unparryable, must dodge or jump. **Fairness floor:** white warnings last at least **0.33 s (20f)** and red warnings at least **0.80 s (48f)** before impact, including every §13 variant, linked attack and anti-turtle attack. All attacks show their color from the first frame. Purple `#8E5BD8` is for interaction only and is never a telegraph.

### 3.1 Attack warnings (**proposed** presentation, except the GDD minimums and colors above)

- **Start:** on startup frame 0 of every hit, including each follow-up hit, fire `CombatEvents.RaiseEnemyAttackStarted(gameObject, attackId, telegraphColor)`. Show the colored overlay on the boss's fists and core, the matching floor decal, and an icon above the boss. Play the primary warning audio on the same frame.
- **White:** `#FFFFFF`, diamond icon, bright chime (`telegraph_white`). Delayed white attacks (Piston uppercut and Overdrive flurry 4) use the rising `telegraph_white_long`. The primary audio lead equals the chosen startup. Base values: shortest is 26f (0.43 s) for Overdrive flurry 2–3, and the longest white startup is 54f (0.90 s). With Rhea's §13 variants, white startups range from 20f (0.33 s) to 90f (1.50 s); adjust the warning audio to the chosen startup without delaying its start.
- **Red:** `#E0402F`, triangular icon, low two-note alarm (`telegraph_red`). The hard minimum is **48f (0.80 s)** of visible and audible warning before impact; linked and anti-turtle red attacks use the same full startup. Grabs are always red.
- **Pre-impact flash:** on every white hit, `OnTelegraphFlash` fires **12f (0.20 s)** before impact with a sharp white flash. An optional quieter white chime may play here. Red attacks may flash their triangle at the same lead, but do not play a white chime.
- **Cosmetic layers:** girl-colored trails and the hydraulic hiss are quieter layers on the same event and never replace the primary cue. The telegraph overrides the core color without blending (GDD §9.1). Rhea's orange glow must not appear as a floor outline.
- **Off-screen:** add an edge-of-screen indicator with the same color and icon if the boss is off-screen, and play that warning in 2D. Telegraph audio is never ducked.
- **Hold and clear:** keep the telegraph until the hit's active frames end. Clear it immediately on break, stagger, player death or reset, and fade interrupted tells. If interrupted before active frames, do not play the swing.
- **Clock and fairness:** warning timers use scaled gameplay time and pause with the game. Do not shorten startup to align an attack with music, and never change a hit's color after it starts.
- **Steam vents:** separate red floor outlines with inward-filling triangles and a rising hiss, **72f (1.20 s)** before the steam becomes active (§8.1).

## 4. Rhea's attack table

The startup values below are **base values**. Apply the §13 variants at startup frame 0. Active and recovery times do not change.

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
- **Ground slam:** the inner circle is centered on the boss and shows the whole outer 6.0 m ring during startup. The marker stays centered on her; she does not step. Inner hitbox is active for the first **6f (0.10 s)**. The shockwave runs for all **24f (0.40 s)**, expanding linearly from 2.5 m to 6.0 m. Use a swept radial test. The inner hit and shockwave share one hit record, so a player takes 28 HP and 40 posture at most once. A player whose feet are above 0.6 m clears the shockwave. Player jump height is 2.2 m; a jump does not clear the inner hit. **(PROPOSED)** Heights for the inner hit and shockwave are measured from the floor under Rhea. A hero standing on a 1 m platform clears the 0.6 m shockwave of a slam made on the arena floor.
- **Grab and toss:** tracks for the first 30f, then locks for the final **18f (0.30 s)**. She steps 1.2 m during those final 18f; this replaces the default active-frame step for this move. On capture, close the hitbox and resolve 30 HP and 20 posture once through `PlayerVitals.ReceiveAttack()`, which emits `ParryResolver.OnParryResolved`. Lift the player and toss them over **30f (0.50 s)**, releasing them **3.0 m** from the boss along her forward direction, clamped inside the arena. The toss deals no additional damage and is followed by the normal 66f recovery. If the landing point is inside a steam vent, outside the arena, or blocked by a platform side, release the player on clear floor toward the arena center instead. Never release the player inside a wall or platform. If no player is captured, go directly to recovery.
- If the boss is broken during the toss, or either fighter dies, release the player immediately on the floor without further damage.
- **Charging shoulder ram:** lane follows the player for the first 36f, then locks for the final **18f (0.30 s)**. She travels along that lane during the 24 active frames, stopping at the arena boundary, a wall panel or a platform side or ramp (§8). Clip the displayed locked lane at that stopping point. The ram is 2.6 m high, above the 2.2 m basic jump, so the player must dodge sideways.
- **Vent burst:** centered on the boss and fixed in place. The player at exactly 3.0 m is hit; beyond 3.0 m is safe. Jumping does not clear its 3.0 m height.
- **Gap between combo impacts (base values; see §13.2 for variants):** Piston jab → hook is 42f (0.70 s) in Phase 1 and 39f (0.65 s) in Phase 2. Overdrive hits 1→2 and 2→3 are 30f (0.50 s) apart; hit 3→4 is 58f (≈0.97 s). These exceed the 0.30 s spam threshold when the player parries close to each impact.
- Dodge (GDD): 5.0 m in 0.18 s, cooldown 0.45 s starting at dash start, i-frames 0.00–0.20 s (protection continues for 0.02 s after dash movement ends at 0.18 s).

### Perfect-parry recoil inside combos (**proposed resolution**)

The boss starts these reactions and applies parry posture only by listening to `ParryResolver.OnParryResolved`.

- GDD §4.2 gives every perfect parry a 0.4 s (24f) attacker recoil. GDD §8.2 asks the player to parry each hit of a string. To satisfy both:
  - **Non-final hit:** close that hit's hitbox immediately. Play the 0.4 s recoil on an upper-body layer while the legs and root begin the next hit. The next hit still starts on its listed schedule.
  - **Final or single hit:** enter Recoil for 0.4 s. This counts as the first 0.4 s of recovery; the remaining recovery follows, so total recovery does not change.
  - **Third consecutive perfect parry:** overrides both and causes the stagger in §6.2.

<!-- posture-matrix:start -->

### 4.1 Posture damage matrix — player and Rhea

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

**Proposed:** a boss block reduces the player's posture damage to 50% before overdrive and prevents HP damage. Rhea's current AI has no blocking state, so this defines blocked hits without changing attack selection. If a boss block is added to her AI, add its animation and audio then. Deathblow removes the current segment and adds 0 posture damage **(proposed)**. During Rhea's super armor, player attacks deal 50% posture damage and parries deal full posture damage (§12.1). During the separate 1.0 s armor after a transition or break timeout, all posture gain is 0.

**(a, continued) Player parries on Rhea, and (b) Rhea attacks on the player**

All boss-posture calculations below use the GDD multipliers; the Piston uppercut itself is **proposed**. Phase 2 values include overdrive.

| Rhea attack (each hit) | Normal parry → boss | Perfect parry → boss | Boss if guarded or hit lands | Guarded → player | Normal parry → player | Perfect parry → player | Hit lands → player | Avoided → both |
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

| Rule | Player | Rhea |
|---|---|---|
| Maximum posture | 100 | 120 in both phases |
| Regeneration in combat | 15/s | 6/s at current-segment HP ≥30% (108 in Target, 84 in MVP); 3/s below 30% |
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

**Clean perfect parries to break a fresh Rhea** (posture meter at 0, no other damage, no armor, no regeneration):

| Sequence | Boss posture progression | Count to reach 120 |
|---|---|---|
| Phase 1: jab, hook, then jab | 37.5 → 82.5 → 120 | **3 perfect parries**; the third is a break, not a stagger |
| Phase 2: jab, hook, then jab | 45 → 99 → 144, clamped to 120 | **3 perfect parries** |
| Phase 2: Overdrive flurry, then a later overdrive punch | 32.4 → 64.8 → 97.2 (1.5 s stagger) → 120 on the fourth | **4 perfect parries** |
| Normal parries on repeated jab → hook strings, for comparison | P1: 25 → 55 → 80 → 110 → 125. P2: 30 → 66 → 96 → 132 | Phase 1: **5**; Phase 2: **4** |
| Phase 2 normal parries on Overdrive flurry | 21.6 × 5 = 108, then 120 on the sixth | **6 normal parries** |

**Scripted timing (calculated):** in Phase 1, perfect-parry the jab and hook (0 s, 0.70 s). The hook's recovery is 1.00 s, followed by the combo's 1.20 s cooldown (longer than the 0.90 s neutral interval) and the next jab's 0.70 s startup: **3 perfect parries, 3.60 s of gameplay time**. In Phase 2: 0.65 s + 1.00 s recovery + 0.80 s cooldown + 0.70 s = **3.15 s**. Add 0.20 s real time for the two earlier perfect-parry hit-stops if none overlap. The gap before the third parry is 2.90 s in Phase 1 and 2.50 s in Phase 2, both under the 3.0 s regeneration delay. Random AI or player positioning can make a normal playthrough longer.

**Audio and Unity (proposed):** emit `OnBossPostureChanged` with the resulting posture and maximum after every nonzero change. Enemy attacks contacting the player play their contact audio and VFX only from `OnParryResolved` (§10.3). Player attacks on the boss emit `OnPlayerAttackResolved`. Use distinct sounds for a clean player hit, a blocked player hit, an armored hit, a normal parry, a perfect parry, a player guard, a hit on the player, and a posture break. If the boss blocks, play only the boss-block sound; if an attack is avoided, play no posture-impact sound. Store these values as per-move and per-hit data in Rhea archetype.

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

- Strafe for a short neutral interval before each attack: **Phase 1: 54f (0.90 s); Phase 2: 36f (0.60 s)** as base values; use the §13.1 ranges when swing timing is enabled. If no attack is valid, keep repositioning and recheck every 10f.
- Reverse strafe direction every 1.0–2.0 s. Near the arena edge (within 2 m), strafe toward the center.
- First attack of each phase: if the player is within 3.0 m, use **Piston jab → hook**; otherwise approach until it is valid. This gives a readable white opener.
- Rhea summons no adds.
- Approach and strafe on the NavMesh, going around P1 and P2 unless the hero is on a platform (§8).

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

- Player attacks do **not** interrupt an active boss move or its recovery, except when they cause a posture break or HP 0. Show a small additive flinch and play hit feedback only. Rhea also has super armor on the moves in §12.1, separate from the 1.0 s armor after a phase transition or a normal break timeout.
- Ground slam, Grab and toss and Charging shoulder ram leave her exposed; do not let her cancel recovery into another attack.

### 5.5 Anti-turtle

- **Guarding:** if the player holds guard continuously for **1.5 s** and is within 6 m, queue a red punish. Within 2.8 m, use **Grab and toss**; between 2.8 and 3.5 m, use **Ground slam**; beyond 3.5 m, use **Charging shoulder ram** in Phase 2 if at least 4.0 m away, otherwise approach until Ground slam is valid.
- **Passive distancing:** if the player stays beyond 8 m for **3.0 s** without the boss attempting a long-range attack, queue Charging shoulder ram in Phase 2 if within 10 m. In Phase 1, or beyond 10 m, run toward the player.
- Anti-turtle attacks never interrupt the boss's current move or a punish/stagger/break window. They take priority at the next selection point and reuse existing red moves, so no new attack animation is needed.
- Anti-turtle cooldown: **6.0 s**. It may bypass the selected move's own cooldown and the no-consecutive-red rule. Always show the full red telegraph. It still respects the steam-vent warning rule.
- Guarding also drains the player's posture normally; the anti-turtle rule adds pressure before that.

### 5.6 Steam-vent behavior

- Rhea **does not exploit** the steam vents. Her selection weights do not depend on whether the player is in a vent, she cannot trigger or extend a vent, and her attacks do not push the player toward one. Grab and toss avoids releasing the player into a vent (§4).
- The boss is **immune** to steam vents and can walk or charge across them.
- During Idle and Approach in Phase 2, she steers around vents that are warning or active, and if standing in one she moves toward the center, so her silhouette and telegraphs stay readable. This does not alter an attack already started.
- While the vents are in their **warning** state, filter red moves out of selection, links and anti-turtle. Select a white move or reposition. This reduces overlapping red warnings. If a red move has already started, the vent controller delays its new warning instead (GDD §8.6).

## 6. Phases and stagger

### 6.1 Phase trigger

- The fight starts in Phase 1. **Phase 2 starts only after a deathblow removes segment 1**, whether that deathblow came from a posture break or from reaching 0 HP.
- Reaching 0 HP alone does not change phase.
- Phase 2 enables overdrive (+20% posture damage taken), Charging shoulder ram, Overdrive flurry, Vent burst, faster chaining, stronger personal VFX and the two steam vents. Overdrive lasts until the end of the fight or a retry. During the following 1.0 s armor, the boss still takes 0 posture damage.

### 6.2 Three perfect parries in a row

- **3 perfect parries in a row → stagger for 1.5 s (90f), free hits** (GDD §8.1; **proposed:** reuse this rule for Rhea).
- **Proposed counting rules:**
  - Count consecutive perfect parries across moves and across the gap between moves.
  - A normal parry, guard or received hit, including steam-vent damage, resets the count to 0.
  - Successfully dodging or jumping over an attack, or an attack that misses, leaves the count unchanged.
  - Reset to 0 when the stagger starts, on any break, on phase change and on retry.
  - Apply posture damage first. If that same parry fills posture to 120, enter Broken instead of the normal stagger.
  - During armor, perfect parries still protect the player and give Focus, but do not add to the count.
- Stagger cancels remaining hits and disables boss hitboxes. It is not itself a deathblow opening. If player damage during the stagger fills posture or reduces HP to 0, convert to the corresponding break.

### 6.3 Phase transition event

**v0.5.9:** the intro, retry and phase transition use **fixed seconds** and no longer depend on 160 BPM bars. The music may keep a **160 BPM swing groove** (4/4, loose long-short swing percussion) as ambience (**PROPOSED**). This replaces the earlier industrial percussion and heavy-guitar direction. Music production is on hold while REX MODE and Elf decide who owns it, so 160 BPM is a timing target, not a final track.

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
| Reset | Posture 0; segment 2 filled to **280 HP in MVP / 360 HP in Target (decided)**; perfect-parry counter 0; cooldowns cleared (**proposed** for counters and cooldowns) |
| Music (**proposed**) | At the **start** of the non-final deathblow, not on impact, begin a new 3.00 s transition section and fade out Phase 1 over 0.375 s. The deathblow sting still plays immediately on `OnDeathblowImpact` at 0.40 s. At 3.00 s, start Phase 2 music. Cancel the scheduled start on encounter reset |
| End | At **3.00 s**: enable Phase 2, fire `OnPhaseChanged`, and start **1.0 s armor** (GDD), ending at **4.00 s**. Then neutral spacing and the Phase 2 opener |

## 7. Intro, deathblow and defeat

### 7.1 Intro (**proposed** staging)

1. Player crosses the boss gate from the CP2 vestibule. The gate closes, squad combat is disabled in the arena, and the encounter initializes with Rhea.
2. Place the player at the entrance marker **(0, 0, −6)** and Rhea at the boss marker **(0, 0, 2)**, **8 m apart**.
3. On the first encounter, fade Sector 2 music out over **fixed 0.50 s** (outside the intro Timeline). Then start Rhea's intro music and the shared intro Timeline together, bound to Rhea. **First-encounter Timeline: fixed 6.00 s (360f).** Fire `OnBossIntroStarted` at the start.
   - **0–3.00 s:** Rhea walks forward and her furnace core builds to a glow.
   - **3.00 s (180f):** fire `OnBossNameplate` and slam the nameplate onto the screen: **Rhea — Sector 2**.
   - **3.00–6.00 s:** Rhea knocks her gauntlets together and takes her fighting stance.
4. Play `bossIntro`: **"Built anything for {chosen}? Let's test it."** If the subtitle is still displayed when control returns, let it continue over gameplay.
5. Blend to the lock-on Cinemachine camera over the last **0.4 s** of the Timeline (first intro: 5.60–6.00 s; retry: 2.60–3.00 s). At the end of the fixed duration, enable combat, start Phase 1 music and face both fighters toward each other.
6. Follow [cinematic-spec.md](cinematic-spec.md) §5 for intro cameras. The first intro is skippable only after the first viewing. On **retry**, play a shortened **fixed 3.00 s (180f)** Timeline with the 3.00 s retry intro sting, without repeating the line. Show the nameplate at the start of this short version. It becomes **skippable after the first 0.5 s**. Skipping places both fighters in their final poses and starts Phase 1 music and combat immediately, once, with a direct cut to the lock-on camera.
7. Both fighters take no damage during the intro: **6.00 s** for the first encounter and **3.00 s** for a retry. A permitted skip ends this protection when combat starts.
8. Intro Timelines use the pause-aware fixed-seconds timer, unaffected by hit-stop. Pause the music and Timeline together.
9. **Audio follow-up (v0.5.9):** music production is on hold while REX MODE and Elf decide who owns it. Later, create a loose swing track for Rhea with a 160 BPM timing target (**PROPOSED**), a **6.00 s** first-intro sting with an accent on the nameplate slam at 3.00 s and a drum fill into Phase 1 at 6.00 s, a **3.00 s** retry intro, and a **3.00 s** phase transition. If Audio chooses another tempo, fit the music to these fixed gameplay seconds.

### 7.2 Break and deathblow

1. **Trigger.**
   - **Posture break:** posture reaches 120 while HP > 0. Boss cancels her attack, disables hitboxes and enters **Broken for 2.5 s**. HP damage during this state still counts. If the player deals no deathblow before time runs out, she recovers, posture resets to 0 and she gains 1.0 s armor.
   - **Forced break:** any non-deathblow damage that reduces HP to 0 clamps HP at 0, cancels the current attack and hitboxes, sets posture to 120 and enters **ForcedBroken**. This includes damage during a normal break: convert immediately to ForcedBroken. She takes no further damage and cannot recover. **The prompt never expires.**
2. **Prompt.** Show Deathblow input (**E** / RB / R1). Interaction purple `#8E5BD8` may mark this prompt; it is not an attack warning.
   - Normal break: available within **2.2 m**.
   - Forced break: prompt is visible across the arena. Within **6.0 m**, pressing Deathblow dashes the hero to her. Beyond 6.0 m, an on-screen marker points toward her.
   - **Proposed:** normal-break prompt shows a draining ring; forced-break prompt has no timer.
3. **Input.** Only a **fresh Deathblow press** after the prompt appears triggers it. Discard buffered or held input from before the break. If the player is dead, do not accept a deathblow.
4. **Start.** Enter Deathblow. Lock the segment index, disable all combat hitboxes and make the hero invulnerable. Total duration **0.9 s (54f)**, including the approach dash. Both player and boss stay locked until this ends. For a non-final deathblow, also start the 3.00 s fixed-seconds transition sequence in §6.3.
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

1. Final deathblow moves Rhea to **Shutdown**. Disable AI and all hitboxes. Shut down any remaining hostile effects, including both steam vents. There is no Titan shrink.
2. After the final deathblow lock ends at **0.90 s**, `Sector2Flow` calls `GearTearSequence.Ensure().Begin("sector2", "G2", girl, transform, 100, "sector2_boss", null)`. This plays the **2.5 s** gear-tear beat in GDD §2.2. Pass `SectorData.scrap` only while it remains 100.
3. The hero's astral left hand tears off Rhea's **pile-driver gauntlets**, together with her furnace armor plates. At the tear frame (**0.90 s** into the beat), both gauntlets and the armor plates break away as mechanical parts and sparks. Rhea changes to her opaque, full-coverage plug suit (GDD §2.3). No gore. Frame the hand and the gear.
4. At **1.00 s** into the beat, show `gearTearReaction`: **"Hey! Those were finally calibrated!"** At **1.80 s**, show `defeat`: **"Fine. Take the scrap. Ask her what she promised us."**
5. At **1.30 s** into the beat, grant these rewards once and write them to run state. The gauntlets are refitted to the hero immediately, with furnace vents as the visual flavour. Label: **"Salvaged from Rhea"**. No printing cost and no second collectable:
   - **Slot 2 acrobatics pack:** wall run, wall jump, cliff dive and mid-air self-catch.
   - **Foundry Piston**, Rhea's signature ability from GDD §10.2: a **2 m** straight punch with the astral left hand; startup **0.25 s**; **super armor for 0.60 s** from the start, during which the hero takes full HP damage and 50% posture damage but does not flinch; red attacks still damage him. Equipped ability slot; cooldown **8 s**; **30 damage / 40 posture**. No hero telegraph; enemies cannot parry it; it breaks a Bulwark's shield. **MVP and Target.**
   - **100 XP/scrap**, credited once by `RunState.CreditScrap("sector2_boss", 100)`.
6. Open the exit to the post-boss printer and create the **CP3** checkpoint. Restore time scale and gameplay camera, then show the operator comm and the chosen girl's foreshadowing message (GDD §6.3). The player may try the arena walls before leaving for the post-boss printer, the acrobatics teaching route and Sector 3.

| Time into gear-tear | Unity event and Rhea payload |
|---|---|
| 0.00 s | `CombatEvents.OnBossGearTearStarted("G2", "pile_driver_gauntlets")` |
| 0.90 s | `OnBossGearTear("G2", "pile_driver_gauntlets")` → `OnBossStrippedState("G2", true)` → `OnScrapIntake("pile_driver_gauntlets", 1, "BossGear")`. The `BossGear` event is visual and adds no XP |
| 1.30 s | Credit 100 XP/scrap → `OnAbilityAcquired("WallRun", "G2", 2)`, `OnAbilityAcquired("WallJump", "G2", 2)`, `OnAbilityAcquired("CliffDiveSelfCatch", "G2", 2)`, then `OnAbilityAcquired("FoundryPiston", "G2", 2)` → `OnScrapIntake("sector2_boss", 100, "Enemy")` → `OnBossGearAcquired("G2", "pile_driver_gauntlets")` → `OnBossRewardsGranted("G2", 100)` |
| 2.50 s | `OnBossGearTearEnded("G2", skipped)` |

- **XP:** scrap is XP, **1 scrap = 1 XP**. Credit the reward only through `GearTearSequence`; visual scrap fragments and duplicate events grant nothing.
- **Current gap at `9490059`:** `OnAbilityAcquired` fires `FoundryPiston`, and `RunState.UnlockAcrobatics()` unlocks traversal, but no script reads or implements a usable Foundry Piston attack. Save the ability and implement the hero attack before marking Rhea complete.
- Skipping and recovery follow GDD §2.2 and use the existing `GearTearSequence.RecoverAndAdvance()` path. Each reward is granted exactly once. The gear-tear never runs after a non-final deathblow.

### 7.4 Player death and retry

- Respawn at the **CP2 boss gate checkpoint**, 2 m before the boss gate: Z **160** in Target, Z **130** in MVP. Keep collected XP/scrap.
- Reset the boss completely: both segments **360 HP in Target / 280 HP in MVP (decided by REX MODE, Jan 1)**, posture 0, Phase 1, the same resolved slot 2 girl, no rewards. Both steam vents are disabled and dark. **Proposed:** clear all AI counters, cooldowns, held grabs, telegraphs, stop-time holds and time effects. Restore her normal fight outfit and signature gear.

## 8. Arena requirements (**proposed**)

Use the shared Foundry arena in [sector2-greybox-spec.md](sector2-greybox-spec.md) §5; that layout wins if anything differs. Iris, Rhea and Noa fight in the same geometry. Coordinates below are arena-local: add **(0, 0, 178)** in Target or **(0, 0, 148)** in MVP.

| Item | Requirement |
|---|---|
| Layout | Circular floor, **28 m diameter** (14 m radius). Central **16 m** stays flat and empty |
| Entries | Entry at **180°**, (0, 0, −14); exit at **0°**, (0, 0, 14), opening after defeat. Both 6 m wide. Hero starts at **(0, 0, −6)**; Rhea starts at **(0, 0, 2)**, 8 m apart. Boss retries start at **CP2** |
| Walls | Four perimeter wall panels, each **8 m long × 6 m high**, tangent to the edge at **30°, 150°, 210°, 330°**: centres **(±7.00, 0, ±12.12)**. Their 0.5 m thickness is outside the circle, with flush aprons between the floor and walls |
| Platforms | Two **4 × 4 m** platforms, **1 m** high: P1 at **55°**, **(9.01, 0, 6.31)**; P2 at **235°**, **(−9.01, 0, −6.31)**. Each has a **2 m wide × 4 m long** ramp toward the nearer entrance or exit. Bake platforms and ramps into the NavMesh |
| Edges | Physical gold and charcoal curb plus invisible collision wall. No pit falls during this fight |
| Hazards | **Steam vents in Phase 2 only** (§8.1). No molten pits, other damaging floor or adds. Background furnaces stay outside the walkable area |
| Visibility | Walls and platforms must not hide telegraphs. Fade a wall if it blocks the camera |
| Lighting | Warm, even light on a neutral floor. Avoid strong emissive red or orange floor decoration |
| Camera | Third-person orbit, **4.5 m** behind, with collision pull-in; lock-on releases only beyond **30 m**. Base FOV 70. Keep cutscene cameras inside the arena. Ceiling **at least 12 m**, or open |
| Reset | Reset gate, Rhea, vents and camera on retry |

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
- Vents never start a warning while Rhea is telegraphing or performing a red attack; delay the warning until that attack ends. **Proposed:** "performing" includes the red move's recovery and the toss; the delayed warning starts on the first tick after that move ends or is interrupted, and the rest of the cycle shifts with it.
- If Rhea breaks or enters a transition, cancel any warning or active burst immediately and turn the vents safe. Keep them safe for the duration of the break or transition. After a normal break, restart their cycle with **3.0 s idle**. Disable them on the final deathblow and reset them on retry.
- **Proposed additional states:** a 3-perfect stagger does not cancel the vents, because GDD §8.6 names only breaks and transitions. If the player dies, disable the vents immediately. Vent timers use scaled gameplay time and pause during pause and hit-stop.
- **Proposed:** damage occurs on the first active tick when the player is inside, or on entering during the active period. If the player avoids it with i-frames during one tick and is still inside without i-frames later in the same active period, the vent deals its one hit then.

### 8.2 Rhea's use of the arena (**PROPOSED**)

- **Floor:** Rhea fights mainly on the central floor. She swings toward the hero but does not leap between walls or stand on walls.
- **Walls:** before the fight ends, the hero can only double-jump, dash and jump onto the low platforms. The cyan wall markings preview wall run. After Rhea's gear-tear, the hero may practise on these walls.
- **Charging shoulder ram:** if the path to the hero crosses a platform or its ramp, choose another valid move or walk around it. Once the ram locks, stop Rhea at the first wall panel, platform side, ramp or arena edge, and disable her charge hitbox. Play her normal **72f (1.20 s)** recovery, with a burst of sparks; no extra damage or stun.
- **Hero on a platform:** if the hero stays on P1 or P2 for less than **2.0 s**, Rhea moves toward the base of that platform's ramp and attacks only if the hero is in range. After **2.0 s**, she walks up the ramp and fights on that platform, so it is not a permanent safe spot. When the hero returns to the floor, Rhea follows back down by the ramp. Measure hitbox heights from the floor directly under Rhea.
- **Melee movement:** sweep every forward step and grab step; stop before a platform side or wall rather than clipping through it.
- **Telegraphs:** project floor decals onto the floor, ramps and platform tops so they remain readable.
- **Transition:** the 2.0 m hop toward the centre is swept; Rhea ends on the NavMesh.

## 9. Animation list (**proposed**)

The **Build readiness** animation table at the top is Rhea's clip list: **11 new clips (PROPOSED)**, plus reused Lian, Iris and hero clips. The full scope remains; only temporary playback uses fallback clips while final ones are made.

- All clips use the shared adult humanoid rig. Author attacks with separate timing segments or let the runtime warp each segment to move data. Reused clips must land on the active frames in §4 and §13.
- Give each stop-time clip a hold pose. Swing variants use the existing body tells in §13.1 through additive offsets.
- Hero deathblow: reuse Lian's hero clip; 0.90 s, approach ends at 0.12 s, `OnDeathblowImpact` at 0.40 s.
- Hero grabbed: lifted and tossed over 30f, then a short landing.
- Rhea props: two hydraulic pile-driver gauntlets on `Weapon_L` and `Weapon_R`, plus furnace core, orange embers and steam. Both gauntlets and the furnace armor plates must detach during the gear-tear.
- Keep hair and armor attachments as secondary motion. They must not cover the fists or core during telegraphs.
- If any reused source clip is still missing, keep the gameplay timing and show the white or red floor telegraph.

## 10. Unity implementation notes

### 10.1 ScriptableObjects and current Unity classes

Checked at `claude-mode` `9490059`. Paths are under `Assets/_Game/`.

| Existing asset or class | Use for Rhea |
|---|---|
| `Scripts/Greybox/Sector2FoundryBootstrap.cs` | `ResolveGirl(RunState run)` reads the saved `sector2` lineup entry, accepting it if it is not the chosen girl; otherwise it calls `BossSlotResolver.Resolve("sector2", ...)`. At this commit, picking Iris resolves to Rhea and picking Rhea resolves to Iris. Keep this selection. `SpawnBoss()` currently creates a capsule named `Rhea_Slot2` and attaches `IrisBossController` for every girl |
| `Scripts/Flow/BossSlotResolver.cs` | `Slot2 = { "G6", "G2", "G4" }`: Iris, Rhea, Noa |
| `Scripts/Bosses/IrisBossController.cs` | Stub for Rhea's kit. `Configure(SectorData sector, GirlData girl, Transform player, Vector3 arenaCenter)` sets it up. Its moves are hardcoded: Boomerang, Cartwheel, Dive, WallKick and RingTrap. Its recovery is clamped to 1.10–1.30 s. Do not edit Iris's moves to make Rhea |
| `Resources/Boss/Sector2.asset` (`SectorData`) | Shared by all slot 2 girls: `id = sector2`, `style = Conductor` (2), `healthSegments = 2`, `hpPerSegment = 280`, `posturePerPhase = [120,120]`, `scrap = 100`, `blueprint = AcrobaticsPack`, `lockOnReleaseDistance = 30`, `arenaDiameter = 28`. Leave the shared sector's `style` unchanged and read Rhea's style from her archetype or `GirlData` |
| `Resources/Girls/Rhea.asset` (`GirlData`) | `id = G2`, `style = Brawler` (1), `gearId = pile_driver_gauntlets`, `gearSocket = SignatureGear`, banter fields, `overridesGameplayTimings = 0`. Keep cosmetic data from changing timings |
| `Resources/Boss/BossRoster.asset` (`BossRoster`) | Roster of girls and active sectors |
| `Resources/Boss/Sector2Kit.asset` (`Sector2KitCatalog`) | Arena and level kit |
| `Scripts/Data/BossArchetypeData.cs` | Existing data classes. New asset **`Resources/Boss/RheaArchetype.asset` (PROPOSED)** uses `FightingStyle.Brawler`, `moves: BossMoveData[]` and `aiWeights: BossAiWeight[]` |
| `Scripts/Flow/Sector2Flow.cs` | Detects boss shutdown and starts `GearTearSequence`. Currently finds only `IrisBossController` |
| `Scripts/Flow/GearTearSequence.cs` | Shared gear-tear and rewards; keep one owner for all rewards |

**New controller (PROPOSED):** `Game.Bosses.RheaBossController : MonoBehaviour, ICombatTarget, IDeathblowTarget`. Iris's methods are private and not virtual, so write a separate controller or extract a shared Sector 2 base. Expose the same `Configure` arguments plus the archetype, and the same public state used by the camera, HUD and retry: `Girl`, `IsAlive`, `Phase`, `Segment`, `Hp`, `MaxHp`, `Posture`, `MaxPosture`, `DisplayName`, `IsArmored`, `RetryEncounter()` and `OnBossPostureChanged`.

**Shared lookup (PROPOSED):** add `ISector2Boss` to both controllers. Update `Sector2Flow.Update()`, `ThirdPersonPlayerController` retry, `ThirdPersonCameraRig` lock-on and `DeathScreen` to accept either. Also update `KatanaCombatController`:
- its deathblow candidate scan must include Sector 2 bosses;
- its armored-hit result must include Rhea's `IsArmored`, otherwise an armored hit is reported as `PlayerAttackResult.Hit`;
- `OnDeathblowImpact()` currently reads segment and final-deathblow data only from Duelist, Conductor and Heptarch controllers; add the Sector 2 bosses to `DeathblowFeedback`.

**Data mapping:**

| Asset | Existing fields | Rhea settings |
|---|---|---|
| `BossArchetypeData` | `style`, `moves`, `aiWeights`, `walkSpeed`, `runSpeed`, `turnRate`, `phase1NeutralSeconds`, `phase2NeutralSeconds`, `perfectParryStaggerCount`, `perfectParryStaggerSeconds`, `postureBreakSeconds`, `armorSeconds`, `phaseTransitionSeconds`, `postureMax`, `postureRegenPerSecond`, `postureRegenDelay`, `lowHpRegenMultiplier`, `lowHpThreshold` | `Brawler`; speeds 2.5 / 6.0 m/s; turn 420°/s; neutral 0.90 / 0.60 s; 3 perfect parries → 1.5 s; break 2.5 s; separate armor 1.0 s; posture 120; regen 6/s after 3 s; ×0.5 below 30%. The 3.00 s transition includes the deathblow (§6.3) |
| `BossMoveData` | `id`, `displayName`, `minPhase`, `hits`, `proposedTimings` | One entry per move in §5.2 |
| `BossHitData` | `id`, `startupFrames`, `startupFramesPhase2`, `activeFrames`, `recoveryFrames`, `parryable`, `damage`, `playerPosture`, `bossPostureOnNormalParry`, `bossPostureOnPerfectParry`, `shape`, `range`, `arcDegrees`, `width`, `heightMin`, `heightMax`, `forwardStep` | Fill from §4. Hook: `startupFrames = 36`, `startupFramesPhase2 = 33`. Use `BossHitShape` `Arc`, `Line`, `Circle` or `Charge`; Ground slam and Vent burst use `Circle` |
| `BossAiWeight` | `moveId`, `minRange`, `maxRange`, `phase1Weight`, `phase2Weight`, `phase1Cooldown`, `phase2Cooldown`, `proposed` | Fill from §5.2 |
| `CombatTuning` | Existing combat tuning | Read shared parry windows, spam settings and deathblow ranges and durations |

**Fields to add (PROPOSED):**
- `BossHitData`: `superArmor`, `timingVariants`, `stopTimeAllowed`, `trackLockFrames`, `sharedHitGroup` for Ground slam, outer shockwave settings, and grab/toss settings.
- `BossArchetypeData` or `RheaBossController`: jazz timing enabled only for Rhea; `musicBpm = 160` as ambience; intro, transition and defeat presentation. Share one FD2 vent controller with Iris if possible (§8.1).
- Target HP: select **360** per segment in Target and **280** in MVP for every slot 2 boss. Do not overwrite the shared `Sector2` asset at runtime.

- Derive telegraph color from `parryable`: true → `TelegraphKind.WhiteParryable` and white `#FFFFFF`, false → `TelegraphKind.RedUnparryable` and red `#E0402F`.
- Store base posture values; apply the phase multiplier once when posture is dealt.
- Runtime boss instance stores current HP, posture, segment, phase, state, counters and cooldowns. Never write runtime state into ScriptableObjects.
- On spawn, attach both gauntlets and apply the palette with a MaterialPropertyBlock. Keep telegraph materials on a separate renderer or shader channel. `GearTearSequence.EnsureGear()` looks for a **direct child** named `SignatureGear`; keep that child as the tear target and also hide both hand gauntlets and furnace armor plates on `OnBossStrippedState`.
- **Validation (Editor):** every resolved white startup ≥ **20f** and every resolved red startup ≥ **48f**; every phase has at least one white and one red attack; Rhea's presentation does not alter move data; only the final deathblow can shut down the boss; exactly two steam vents, active only in Phase 2.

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
- Reset: destroy/disable telegraphs, release any grab, cancel any stop-time hold, restore music and restore normal time scale. No central `TimeController` class exists at `9490059`; use the existing `PauseMenu.IsPaused` and gameplay clock.

### 10.3 Events for audio, VFX, UI and camera

Checked against `9490059`. **Existing** events are declared in that build. **Not in build** means the event must be added with the listed proposed payload, or the behavior driven directly by `RheaBossController`. Subscribe to `PrototypeAudio`'s existing generic sounds until Rhea-specific sounds are ready.

| Event | Status | Payload | Hook up |
|---|---|---|---|
| `OnBossIntroStarted` | Not in build (PROPOSED) | girl id, isRetry | Music start, intro subtitle on first encounter; retry nameplate at start |
| `OnBossNameplate` | Not in build (PROPOSED) | girl id | First-intro nameplate slam at 3.00 s |
| `OnBossCombatStarted` | Not in build (PROPOSED) | phase | Lock-on, HUD health and posture |
| `OnEnemyAttackStarted` | Existing: `CombatEvents` | `GameObject enemy, int attackId, TelegraphKind telegraphColor` | Startup frame 0, once per hit, through `CombatEvents.RaiseEnemyAttackStarted`: white or red overlay, floor decal, primary chime or alarm, cosmetic hiss, off-screen indicator |
| `OnTelegraphFlash` | Not in build (PROPOSED) | hit index | Pre-impact flash, 12f before impact; optional quiet white chime |
| `OnEnemyAttackActive` | Existing: `CombatEvents` | `GameObject enemy, int attackId` | First active frame, once per hit: piston punch, ram, slam, grab whoosh or burst sound. Ground-slam shockwave VFX also starts here |
| `OnHitboxChanged` | Not in build (PROPOSED) | hit index, enabled | Weapon trail on/off; disable on break. No duplicate swing audio |
| `OnParryResolved` | Existing: `ParryResolver` | `ContactResult result, GameObject attacker, GameObject defender, int attackId`; `Perfect, Normal, Guard, Hit` | Emitted only by the player-side `ParryResolver`. Boss and player reactions; sole source for contact impact VFX, parry ring, hitstop, camera impulse and contact audio |
| `OnBossParried` | Existing: `DuelistBossController` only | `GameObject, GameObject, int` | Do not subscribe Rhea audio or VFX here; use `OnParryResolved` |
| `OnPlayerAttackResolved` | Existing: `CombatEvents` | `PlayerAttackResult result, GameObject target, int attackId`; `Hit, Blocked, Armored` | Player hit on boss: `Hit` → `katana_hit` (heavy: `katana_hit_02`); `Blocked` → `enemy_block`; `Armored` → `enemy_armored_hit`. Deathblows use only `OnDeathblowImpact` |
| `OnBossHealthChanged` | Not in build (PROPOSED) | segment, HP | HUD |
| `OnBossPostureChanged` | Existing: `IrisBossController`; add to Rhea | `float posture, float max` | HUD; always send max 120 |
| `OnPerfectParryCountChanged` | Not in build (PROPOSED) | count | Optional subtle HUD pips |
| `OnBossStaggered` | Not in build (PROPOSED) | duration | Stagger audio and sparks |
| `OnBossBroken` | Not in build (PROPOSED) | normal or forced | Break flash, deathblow prompt, marker; cancel steam vents |
| `OnBossRecovered` | Not in build (PROPOSED) | armor duration | Hide prompt, armor shimmer; restart vents with 3.0 s idle |
| `OnDeathblowImpact` | Existing: `DeathblowFeedback`; also `KatanaCombatController.OnDeathblowImpact()` | `int segment, bool isFinal` | Hero animation event at **0.40 s (frame 24)**. Remove segment once; hit-stop, flash, sparks, deathblow audio sting, Cinemachine Impulse |
| `OnPhaseTransitionStarted` | Not in build (PROPOSED) | upcoming phase | Fires when PhaseTransition begins after the deathblow lock: transition subtitle, intensified girl VFX. Does not restart transition music |
| `OnPhaseChanged` | Not in build (PROPOSED) | new phase | Fires at the **end** of the transition, 3.00 s after the non-final deathblow started: Phase 2 HUD, 1.0 s armor, enable overdrive, start vent delay timer; music scheduled to start at this fixed time |
| `OnBossStopTimeStart` | Not in build (PROPOSED) | `bossId`, `attackId`, `holdSeconds`, `telegraphColor` | §13.3: hold pose, telegraph pulse, drop music |
| `OnBossStopTimeRelease` | Not in build (PROPOSED) | `bossId`, `attackId`, `cancelled`, `secondsToImpact` | §13.3: white glow peak and audio tick, restore music; if cancelled, restore music and clear VFX only |
| `OnBossTimingVariant` | Not in build (PROPOSED) | `bossId`, `attackId`, `variant`, `startupSeconds` | §13.1: select body animation. Does not replace `OnEnemyAttackStarted` |
| `OnBossShutdown` | Not in build (PROPOSED) | girl id | Dimming lights, shutdown audio, defeat subtitle; disable vents |
| `OnBossRewardsGranted` | Existing: `CombatEvents` | `string bossId, int scrap` | Fired only by `GearTearSequence` as `('G2', 100)`. Pickup VFX and UI; does not credit XP again |
| `OnEncounterReset` | Not in build (PROPOSED) | reason | Stop all boss audio/VFX and cinematics; clear vents and grabs |
| `OnHazardStateChanged` | Not in build (PROPOSED) | `hazardId`, `state: Disabled, Idle, Warning or Active`, cycle index | One event for both steam vents together. Warning: red outline and rising hiss. Active: steam burst loop. Idle or Disabled: stop loop and clear outline. Cancellation fades the hiss or loop |
| `OnBossGrabChanged` | Not in build (PROPOSED) | `bossId`, `playerId`, `state: Captured, Released` | Visual attachment for the lift and toss, and the landing puff. Capture damage and contact audio still come only from `OnParryResolved` |
| `KatanaCombatController.DeathblowStarted` | Existing | `IDeathblowTarget target` | Deathblow start: hide prompt and start the non-final transition music. Use this instead of the former `OnDeathblowStarted` |
| `CombatEvents.OnScrapIntake` | Existing | `string sourceId, int amount, string kind` | Gear and scrap intake. The reward details are in §7.3 |
| `CombatEvents.OnAbilityAcquired` | Existing | `string abilityId, string girlId, int slot` | Three acrobatics notifications, `WallRun`, `WallJump` and `CliffDiveSelfCatch`, followed by `FoundryPiston` (§7.3) |

Gear-tear events are listed in §7.3. For each hit, generate one ID with `CombatEvents.NextAttackId()` and use it for `OnEnemyAttackStarted`, `AttackInfo.AttackId`, `OnEnemyAttackActive` and contact. The current Iris stub passes a constant `1` and does not emit `OnEnemyAttackActive` for its attacks; Rhea must emit both events for every hit.



- **Single contact authority:** a player-side `ParryResolver` decides the result of every parry, guard or hit contact between an enemy attack and the player, and fires a single `OnParryResolved(result: Perfect|Normal|Guard|Hit, attacker, defender, attackId)` event per contact. `attacker` is the boss or enemy, `defender` is the player, and `attackId` identifies the individual hit. The resolver first applies the player's damage, posture and Focus changes, then fires the event. Bosses and enemies listen to it and apply their own recoil and posture changes exactly once. Audio and VFX for these contacts hook only `OnParryResolved`; bosses and enemies do not fire their own parry audio event. A red attack that connects resolves as `Hit`. A dodge, jump or miss with no contact fires no contact event and plays no impact sound. The separate hits the player lands on enemies use `OnPlayerAttackResolved`, and deathblows use `OnDeathblowImpact`. Do not use the removed `OnBossAttackResolved` and `OnEnemyHitResolved` events.
- Rhea subscribes to `ParryResolver.OnParryResolved` like `DuelistBossController`, applies posture only when the attacker is Rhea, and does not also apply posture for the same contact through `NotifyParried()`. At `9490059`, `IrisBossController.NotifyParried()` exists, but no call into Iris's subscription was found; verify parry posture on the stub first.
- **Proposed:** steam-vent damage also goes through `ParryResolver` as one `OnParryResolved` with result `Hit`, the vent controller as `attacker`, and an `attackId` unique to that cycle. The boss ignores this event. Use `player_damage` for that contact, without a boss recoil or posture change.
- Player low-HP heartbeat starts when player HP is **≤ 30%** of max (≤ 30 of 100 base) and stops when HP rises above 30%. It uses the existing player-health audio hook; no new boss event.
- Subscribe/unsubscribe with encounter lifetime. Emit each event once per occurrence.
- Pause and time: pause gameplay and cinematics with `PauseMenu.IsPaused`. Keep UI on unscaled time.


## 11. Tuning and playtest checklist

- [ ] Greybox the fight with Rhea.
- [ ] Confirm Rhea appears in slot 2 when Iris is picked, and Iris appears when Rhea or any other girl except Iris is picked. Retries keep the same girl.
- [ ] Verify every hit at 60 FPS against the table, and check that timing stays consistent at lower render rates.
- [ ] Verify perfect (0–0.10 s), normal (>0.10–0.20 s), guard and spam-shortened parries, including exact boundaries and attacks from behind.
- [ ] Check every attack and variant: white warnings last at least 0.33 s (20f), red warnings at least 0.80 s (48f), and white and red warnings start with their audio on frame 0.
- [ ] Check that Rhea's furnace orange is distinguishable from red telegraphs, and that purple appears only on interaction prompts.
- [ ] Check camera and movement: jumping clears only the ground-slam shockwave; the slam damages at most once; side dodge avoids the ram; grab captures only inside its wedge; moving beyond 3 m avoids Vent burst.
- [ ] Break the boss during a toss and confirm the player is released without extra damage. Confirm tosses never release the player outside the arena or into a vent.
- [ ] Check 3 consecutive perfect parries on Overdrive flurry cause a 1.5 s stagger; a normal parry between them resets the count. Check that a third perfect parry that fills posture causes a break instead.
- [ ] Check Phase 2 overdrive multiplies posture damage taken by 1.2; super armor halves player-attack posture damage, while the separate 1.0 s armor ignores posture.
- [ ] Check armor and posture regen around 108 HP in Target and 84 HP in MVP, and that no posture regenerates during breaks.
- [ ] Fight near both platforms and all four walls: Rhea's ram stops or routes around platforms, she reaches a hero who stays on a platform, and tosses release the hero on clear floor.
- [ ] Defeat Rhea: tear off her pile-driver gauntlets, receive the acrobatics pack, a usable Foundry Piston and exactly 100 XP/scrap, including when skipping.
- [ ] Run Iris's fight after each replacement step to confirm her stub changes did not alter her kit.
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

Rhea has big HP, trades hits and has super armor: she absorbs hits and hits back. Slot stats stay **2 × 280 HP in MVP / 2 × 360 HP in Target (decided)** and posture 120.

| Rule | Value |
|---|---|
| Armored moves | Startup and active frames of Piston uppercut, Ground slam, Grab and toss, Charging shoulder ram, and every Overdrive flurry hit |
| Not armored | Recovery, idle, approach, stagger, Broken, ForcedBroken |
| Player hit while armored | Full HP damage; **50% posture damage**; no flinch; move not interrupted; `OnPlayerAttackResolved` result `Armored` (`enemy_armored_hit`) |
| Breaks armor | Posture break or forced break at HP 0 cancels the move. Parry posture counts in full, so perfect parries are the main way through |
| Bypasses armor | Hits during her recovery; deathblows |
| Separate armor | The 1.0 s armor after a transition or break timeout still ignores all posture gain |

## 13. Rhea jazz timing (GDD v0.5.9)

Rhea's fight should feel **loose and jazzy**. **Her attacks are not locked to the beat.** The music may keep a **160 BPM swing groove** for ambience (**PROPOSED**), but the player reads attack timing from her animation and telegraph. Music production is on hold while REX MODE and Elf decide who owns it, so 160 BPM is a timing target, not a final track. **All new values in this section are PROPOSED.** This section applies to Rhea only.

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
- **Minimum readable startup (GDD §4.2):** white hits **20f = 0.333 s**; red hits **48f (0.80 s)**. Measure from the telegraph's first frame to the hit's active frames, including stop-time attacks.
- `OnTelegraphFlash` still fires **0.20 s before the actual impact**, except during a stop-time attack, which uses the release cue in §13.3.
- **Combo gaps:** keep at least **24f (0.40 s)** between consecutive combo impacts, measured from the start of one hit's active frames to the start of the next. If a variant would make the gap shorter, lengthen the next startup to meet it.
- At most **one delayed swing or stop-time hold per string**. Never use rushed swings on **two consecutive hits**. If a roll breaks either rule, use straight.
- **Weights:** Phase 1: straight **50%**, swung **25%**, delayed **20%**, rushed **5%**. Phase 2: straight **30%**, swung **30%**, delayed **25%**, rushed **15%**. Both phases use the same minimums.
- The first string of each phase is entirely **straight**, with no stop-time hold (**PROPOSED** clarification), so the player can learn the base timing.
- Tracking keeps the existing lock durations, measured backward from the **actual** active frames: final 12f by default, final 6f for combo follow-ups, final 18f for grab and ram. Ground slam keeps its existing fixed-position behaviour.
- Reuse existing attack clips and warp only the startup segment, adding the body tells above. Active frames, recovery, damage, hitboxes and parry windows stay the same. If a perfect-parry upper-body recoil overlaps the next hit, the next hit's telegraph still fires on time. Arena steam vents are environmental hazards and do not use these variants.

**Fairness check (v0.6.7):** every attack complies.

| Attack or hazard | Color | Shortest warning across all variants and phases | Result |
|---|---|---|---|
| Piston jab | White | 0.45 s (27f) | Pass |
| Hook, Phase 1 | White | 0.35 s (21f) | Pass |
| Hook, Phase 2 | White | 0.333 s (20f) | Pass |
| Piston uppercut; Overdrive flurry 4 | White | 0.80 s; stop-time 1.00–1.50 s | Pass |
| Overdrive flurry 1 | White | 0.45 s (27f) | Pass |
| Overdrive flurry 2–3 | White | 0.333 s (20f) | Pass |
| Ground slam; Charging shoulder ram | Red | 0.90 s (54f) | Pass |
| Grab and toss; Vent burst | Red | 0.80 s (48f) | Pass |
| Arena steam vents | Red | 1.20 s (72f) | Pass |

Linked and anti-turtle attacks reuse these moves and their full warnings. The toss adds no damage.

### 13.3 Stop-time before the big super-armor punch

The big super-armor punches are the **Piston uppercut** (Phases 1 and 2) and **Overdrive flurry 4** (Phase 2). At that hit's startup, after the first straight string of each phase, roll **50%** for a stop-time hold before rolling other variants. If the string already used a delayed swing, do not use stop-time. Stop-time replaces the other variants for that hit.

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

Add to `BossHitData`: `timingVariants` (allowed variants) and `stopTimeAllowed`. Enable jazz timing only in Rhea's `Boss/RheaArchetype` asset, separate from cosmetic presentation data. Keep `musicBpm = 160` as an ambience target only. Events are listed in §10.3.

**Checklist:**
- [ ] Rhea's attack timing distribution is the same with music playing, muted or absent.
- [ ] Every variant shows white or red at frame 0; no white startup is below 20f, no red startup below 48f, and no combo gap below 24f.
- [ ] Delayed, rushed and long/short swings are distinguishable from her body without sound.
- [ ] Stop-time holds last 0.40–0.90 s; release glow and tick occur 0.30 s before impact; interruption restores music and cancels the punch.
- [ ] Super armor values and events match §12.1 during every variant and stop-time.

*Written with Grok Bot, Jan 1, 2027. Revised for GDD v0.6.7 with Grok Bot.*
